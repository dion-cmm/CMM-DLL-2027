using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{
    public class StationMonitorXML
    {
        /*************************************************************************/
        /*  SETUP VAIRABLES TO USE
        /*************************************************************************/
        public string StartDate = "";
        public string EndDate = "";

        //list of schedules
        public CMM.StationMonitorXML.DataRecord[] RecordLog = null;

        /*************************************************************************/
        public StationMonitorXML() { }
        /*************************************************************************/

        /*************************************************************************/
        public static StationMonitorSubmission[] GetMonitorList(string startDate = "", string endDate = "")
        {           
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "StationMonitorXML.GetMonitorList()";
            StationMonitorSubmission[] monitorList = new StationMonitorSubmission[0];

            if (string.IsNullOrEmpty(startDate))
            {
                startDate = "1/1/2020";
            }

            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.Today();
            }
            try
            {

                data.StoredProcedure = "StationMonitorXML_Process";
                data.AddParam("@Type", "station-monitor-xml-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                monitorList = new StationMonitorSubmission[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    monitorList[counter] = new StationMonitorSubmission();
                    monitorList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


            return monitorList;
        }

        /*************************************************************************/

        public static string BuildReport(string startDate = "", string endDate = "")
        {
            //get reference to the report to build
            StationMonitorXML xmlReport = new StationMonitorXML();
            string finalXML = "";

            //make sure the dates are in date format
            startDate = Functions.cmm_date(startDate);
            endDate = Functions.cmm_date(endDate);
            CMM.Market[] marketList = CMM.Market.List();
            CMM.Format[] formatList = CMM.Format.List();

            if (string.IsNullOrEmpty(startDate))
            {
                startDate = "1/1/2020";
            }

            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.Today();
            }
            StationMonitorSubmission[] monitorList = GetMonitorList(startDate, endDate);

            //if we got this far, setup the resset of the report
            xmlReport.StartDate = startDate;
            xmlReport.EndDate = endDate;

            xmlReport.RecordLog = new StationMonitorXML.DataRecord[50000];
            for (int counter = 0; counter < xmlReport.RecordLog.Length; counter++)
            {
                xmlReport.RecordLog[counter] = new DataRecord();
                xmlReport.RecordLog[counter].ValidRecord = false;
            }

            int dataSetCounter = -1;

            //loop through the schedule log and create a report version
            for (int counter = 0; counter < monitorList.Length; counter++)
            {
                //get quick reference
                CMM.StationMonitorSubmission stationMonitor = monitorList[counter];
                CMM.Station cmmStation = new Station(stationMonitor.CMMStationID);
                CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);

                CMM.StationMonitorTemplate stationMonitorTemplate = new StationMonitorTemplate(stationMonitor.StationMonitorTemplateID);

                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP");
                if (string.IsNullOrEmpty(stationEVPP))
                {
                    stationEVPP = "N/A";
                }

                string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "SVPP");
                if (string.IsNullOrEmpty(stationSVPP))
                {
                    stationSVPP = "N/A";
                }
     
                string stationProgramDirector = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "Program Director");
                if (string.IsNullOrEmpty(stationProgramDirector))
                {
                    stationProgramDirector = "N/A";
                }

                stationMonitor.GetGroupQuestionList(true);


                IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(stationMonitor.IHeartProgrammingTypeID);
                string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;


                for (int groupCounter = 0; groupCounter < stationMonitor.GroupList.Length; groupCounter++)
                {
                    CMM.StationMonitorSubmission.Group submissionGroup = stationMonitor.GroupList[groupCounter];

                    CMM.StationMonitorGroup groupRecord = submissionGroup.StationMonitorGroup;

                    for (int questionCounter = 0; questionCounter < submissionGroup.QuestionList.Length; questionCounter++)
                    {
                        CMM.StationMonitorSubmission.Group.Question submissionQuestion = submissionGroup.QuestionList[questionCounter];

                        CMM.StationMonitorGroup.Question questionRecord = submissionQuestion.StationMonitorGroupQuestion;


                        StationMonitorXML.DataRecord dataRecord = new DataRecord();
                        dataRecord.StationName = cmmStation.StationName;
                        dataRecord.MarketName = cmmMarket.MarketName;
                        dataRecord.FormatName = cmmFormat.FormatName;
                        dataRecord.EVP = stationEVPP;
                        dataRecord.SVP = stationSVPP;
                        dataRecord.PD = stationProgramDirector;
                        dataRecord.TemplateName = stationMonitorTemplate.StationMonitorTemplateName ;
                        dataRecord.BroadcastStream = stationMonitor.GetBroadcastStreamName();
                        dataRecord.MonitoredDate = Functions.cmm_date(stationMonitor.MonitorDate);
                        dataRecord.SubmittedDate = Functions.cmm_date(stationMonitor.DateSubmitted);

                        dataRecord.MonitoredTime = stationMonitor.MonitorTime;
                        dataRecord.MonitoredBy = stationMonitor.MonitoredBy;
                        dataRecord.StationType = stationStatusType;

                        dataRecord.GroupID = groupRecord.StationMonitorGroupID;
                        dataRecord.GroupName = groupRecord.StationMonitorGroupName;

                        dataRecord.ElementID = questionRecord.StationMonitorGroupQuestionID;
                        dataRecord.ElementName = questionRecord.StationMonitorQuestion;

                        switch (submissionQuestion.Evaluation)
                        {
                            case 0:
                                dataRecord.Grade = 0;
                                break;
                            case 1://grren
                                dataRecord.Grade = 5;
                                break;
                            case 2: //yellow
                                dataRecord.Grade = 3;
                                break;
                            case 3://red
                                dataRecord.Grade = 1;
                                break;
                            case 4: //did not air
                                dataRecord.Grade = 0;
                                break;
                            default:
                                dataRecord.Grade = 0;
                                break;
                        }
                        dataRecord.Comment = submissionQuestion.EvaluationComments;

                        //add competitor
                        dataRecord.IsCompetitor = Functions.cmm_cint(Functions.CBoolToNumber(stationMonitor.IsCompetitorMonitor));
                        dataRecord.CompetitorStation = stationMonitor.CompetitorStation;

                        dataSetCounter++;
                        xmlReport.RecordLog[dataSetCounter] = dataRecord;
                        xmlReport.RecordLog[dataSetCounter].ValidRecord = true;

                    }
                }
           

            }

            xmlReport.RecordLog = Array.FindAll(xmlReport.RecordLog, x => x.ValidRecord == true);

            //write out the data
            System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
            using (StringWriter textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, xmlReport);
                finalXML = textWriter.ToString();
            }

            //return the restuls
            return finalXML;

        }


        /*************************************************************************/
        /*************************************************************************/
        /*  SUB CLASS to handle each station schedule
        /*************************************************************************/
        public class DataRecord
        {
            public string StationName = "";
            public string MarketName = "";
            public string FormatName = "";
            public string TemplateName = "";
            public string MonitoredDate = "";
            public string MonitoredTime = "";
            public string BroadcastStream = "";
            public string StationType = "";
            public string MonitoredBy = "";
            public string EVP = "";
            public string SVP = "";
            public string PD = "";

            public string SubmittedDate = "";

            public int ElementID = 0;
            public string ElementName = "";

            public int GroupID = 0;
            public string GroupName = "";

            public int Grade = 0;
            public string Comment;

            public int IsCompetitor = 0;
            public string CompetitorStation = "";

            public bool ValidRecord = false;

            /*************************************************************************/
            public DataRecord() { }
            /*************************************************************************/
        }
    }
}
