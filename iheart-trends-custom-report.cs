using CMM.TallyService;
using DocumentFormat.OpenXml.Wordprocessing;
using GrapeCity.Documents.DX.Direct2D;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.Mediabase;

namespace CMM
{
    public class iHeartTrendsCustomReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 164;
        public const int MasterTableID = 475;
        /*************************************************************************/

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        #region
        public int TallyReportID = 0;
        public CMM.TallyReport TallyReport = new TallyReport();
        #endregion

        /*************************************************************************/
        // LOADERS
        /*************************************************************************/
        #region
        public iHeartTrendsCustomReport() { }
        public iHeartTrendsCustomReport(int tallyReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "iHeartTrendsCustomReport(int)";
            try
            {
                data.StoredProcedure = "iHeartTrendsCustomReport_Process";
                data.AddParam("@Type", "iheart-trends-custom-report-information");
                data.AddParam("@TallyReportID", tallyReportID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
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
        }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "iHeartTrendsCustomReport.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportID", localFunction));
                this.TallyReport.LoadRecord(row, localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // ADD/Update/Remove/Copy/Reorder
        /*************************************************************************/
        #region

        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();


            if (string.IsNullOrEmpty(this.TallyReport.ReportName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1656));
            }
            try
            {
                data.StoredProcedure = "iHeartTrendsCustomReport_Process";
                data.AddParam("@Type", "iheart-trends-custom-report-add");
                data.AddParam("@ReportName", this.TallyReport.ReportName);
                data.AddParam("@PersonnelID", this.TallyReport.PersonnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
           


            //add a tab
            TallyReportGroup tallyReportGroup = new TallyReportGroup();
            tallyReportGroup.TabName = "Main";
            tallyReportGroup.TallyReportID = this.TallyReportID;
            tallyReportGroup.Add();

            return CMM.JSON.jsonWrite(true, this.TallyReportID.ToString());
        }
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReport.MasterTableID, fieldName, this.TallyReportID, fieldValue);
        }
        public static void Update(int tallyReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            iHeartTrendsCustomReport report = new iHeartTrendsCustomReport(tallyReportID);
            report.Update(fieldName, fieldValue, trackChanges);
        }
        public static string UpdateReportName(int tallyReportID, string reportName)
        {
            int criticalMassMediaAppID = 164;
            int personnelID = Functions.ConnectUserID();
            CMM.iHeartTrendsCustomReport iHeartTrendsCustomReport = new iHeartTrendsCustomReport(tallyReportID);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(reportName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1656));
            }

            //let's update the nam
            iHeartTrendsCustomReport.Update("ReportName", reportName);

            return CMM.JSON.jsonWrite(true, iHeartTrendsCustomReport.TallyReportID.ToString());

        }
        /*************************************************************************/

        /*************************************************************************/
        public static void Remove(int tallyReportID)
        {
            iHeartTrendsCustomReport iHeartTrendsCustomReport = new iHeartTrendsCustomReport(tallyReportID);
            iHeartTrendsCustomReport.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
      
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        // LIST
        /*************************************************************************/
        public static iHeartTrendsCustomReport[] ListByPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            iHeartTrendsCustomReport[] list = null;
            int counter = 0;
            string localFunction = "iHeartTrendsCustomReport.List()";

            try
            {
                data.StoredProcedure = "iHeartTrendsCustomReport_Process";
                data.AddParam("@Type", "iheart-trends-custom-report-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new iHeartTrendsCustomReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new iHeartTrendsCustomReport();
                    list[counter].LoadRecord(row, localFunction);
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        /*************************************************************************/
        // Process Reports
        /*************************************************************************/
        #region
        public static iHeartTrendsCustomReport[] ListOfReportsToProcess()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            iHeartTrendsCustomReport[] list = null;
            int counter = 0;
            string localFunction = "iHeartTrendsCustomReport.ListOfReportsToProcess()";

            try
            {
                data.StoredProcedure = "iHeartTrendsCustomReport_Process";
                data.AddParam("@Type", "iheart-trends-custom-reports-to-process");
                dt = data.GetData(true, localFunction);
                list = new iHeartTrendsCustomReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new iHeartTrendsCustomReport();
                    list[counter].LoadRecord(row, localFunction);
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static void ProcessReports(bool demoTest = false)
        {
            bool continueProcess = true;
            string awsServer = Functions.WebServer();
            string writeProcessingMessage = "";

            //****************************************************************************
            //Turn on the Download Proces
            //****************************************************************************
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();

            //if we don't allow processing then abort
            if ((!cmmProcessingApp.AllowProcessing()))
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }
            #endregion

            /*************************************************************************/
            //get a list of the master iHeartTrendsreports to Run
            //if there are, then abandon the process
            /*************************************************************************/
            #region
            CMM.NielsenMarket[] nielsenMarketList = CMM.IHeartTrendReports.MasterReports.GetListOfReportsToCreate();
            if ((nielsenMarketList.Length > 0) && (!demoTest))
            {
                writeProcessingMessage = "Master Trends Running (" + nielsenMarketList.Length + " reports)";
                cmmProcessingApp.AppendProcessingMessage = writeProcessingMessage;
                cmmProcessingApp.AppendProcessingLog();
                
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.AppendProcessingMessage = "Completed";
                cmmProcessingApp.AppendProcessingLog();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }
            #endregion

            //****************************************************************************
            //Get a complete list of reports to process (for counter purposes)
            //****************************************************************************
            CMM.iHeartTrendsCustomReport[] completeReportList = ListOfReportsToProcess();

            //****************************************************************************
            //if we don't have any reports to run then, we are doine
            //****************************************************************************
            if (completeReportList.Length == 0)
            {
                continueProcess = false;
                cmmProcessingApp.CurrentProcessingMessage = "No Reports To Run";
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }

            //****************************************************************************
            //Keep going until we don't want to
            //****************************************************************************
            while (continueProcess)
            {                               
                for (int reportCounter = 0; reportCounter < completeReportList.Length; reportCounter++) 
                {
                    CMM.iHeartTrendsCustomReport report = completeReportList[reportCounter];

                    //if multiple processes are running, we want to reload to make sure we have an updated version
                    report = new iHeartTrendsCustomReport(report.TallyReportID);

                    //write the message depending on the situation
                    if (report.TallyReport.ReportStatus == CMM.ReportStatus.REPORT_STATUS_BEING_CREATED)
                    {
                        writeProcessingMessage = DateTime.Now + " | Report " + (reportCounter + 1) + " of " + completeReportList.Length + " | Already Processing";
                    }
                    else
                    {
                        //Get the user of the report
                        CMM.Personnel personnel = new Personnel(report.TallyReport.PersonnelID);
                        writeProcessingMessage = DateTime.Now + " | Report " + (reportCounter + 1) + " of " + completeReportList.Length + " | " + personnel.Name + " (" + report.TallyReport.ReportName + ")";
                    }

                    //****************************************************************************
                    //Log Tracking
                    //****************************************************************************
                    cmmProcessingApp.AppendProcessingMessage = writeProcessingMessage;
                    cmmProcessingApp.AppendProcessingLog();

                    //****************************************************************************
                    //Mark the report as being created and run the creation process
                    //****************************************************************************
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_BEING_CREATED);
                    report.Update("ScheduleCreateNow", 0);
                    report.Update("PersonnelFileDownloadID", 0);

                    //****************************************************************************
                    //Create The Report
                    //****************************************************************************
                    TallyReport.GenerateReport.Create(report.TallyReportID);

                    //****************************************************************************
                    //if it's AWS2 then only run once
                    //****************************************************************************
                    if (awsServer == "AWS2")
                    {
                        continueProcess = false;
                        writeProcessingMessage = DateTime.Now + " | running on AWS - 1 Report Before Run";
                        cmmProcessingApp.AppendProcessingMessage = writeProcessingMessage;
                        cmmProcessingApp.AppendProcessingLog();
                        break;
                    }
                }

                continueProcess = false;
            }

            /*************************************************************************/
            //turn the APP process off
            /*************************************************************************/
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.AppendProcessingMessage = "Completed";
            cmmProcessingApp.AppendProcessingLog();
            cmmProcessingApp.UpdateProcessingLog(true, true);
        }

        public static iHeartTrendsCustomReport[] ListOfReportsByMarket(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            iHeartTrendsCustomReport[] list = null;
            int counter = 0;
            string localFunction = "iHeartTrendsCustomReport.ListOfReportsByMarket()";

            try
            {
                data.StoredProcedure = "iHeartTrendsCustomReport_Process";
                data.AddParam("@Type", "iheart-trends-custom-reports-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new iHeartTrendsCustomReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new iHeartTrendsCustomReport();
                    list[counter].LoadRecord(row, localFunction);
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        #endregion

        /*************************************************************************/
        // DOWNLOAD
        /*************************************************************************/
        public string DownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON)
        {
            string link = "";

            if (this.TallyReport.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.TallyReport.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, "Download Report", this.TallyReport.PersonnelID);
            }

            return link;
        }

        /*************************************************************************/
        // Schedule Next Date
        /*************************************************************************/
        public static void UpdateNextRunDate(int tallyReportID)
        {

        }
    }
}
