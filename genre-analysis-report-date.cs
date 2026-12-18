using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.GenreAnalysisReport;

namespace CMM
{
    public class GenreAnalysisReportDate
    {
        /**************************************************************************/
        public const int MasterTableID = 624;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportDateID = 0;
        public int GenreAnalysisReportID = 0;
        public string StartDate = "";
        public string EndDate = "";
        public int GenreAnalysisReportDateOptionID = 1;
        public bool BreakoutWeekly = false;
        public bool MostRecentDateFirst = false;


        public int ShowOrder = 0;
        /**************************************************************************/

       

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion
        /************************************************************************************************/
        /**************************************************************************/
        public GenreAnalysisReportDate()
        {

        }
        public GenreAnalysisReportDate(int genreAnalysisReportDateID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysisReportDate()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReportDate_Process";
                data.AddParam("@Type", "genre-analysis-report-date-information");
                data.AddParam("@GenreAnalysisReportDateID", genreAnalysisReportDateID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "GenreAnalysisReportDate.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportDateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportDateID"));
                this.GenreAnalysisReportDateOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportDateOptionID"));
                this.StartDate = DatabaseConnect.DataRowField(row, "StartDate");
                this.EndDate = DatabaseConnect.DataRowField(row, "EndDate");
                this.GenreAnalysisReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportID"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.BreakoutWeekly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutWeekly"));
                this.MostRecentDateFirst = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MostRecentDateFirst"));

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        /**************************************************************************/

        /**************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportDate_Process";
                data.AddParam("@Type", "genre-analysis-report-date-add");
                data.AddParam("@GenreAnalysisReportID", this.GenreAnalysisReportID);
                data.AddParam("@GenreAnalysisReportDateOptionID", this.GenreAnalysisReportDateOptionID);
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                this.GenreAnalysisReportDateID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisReportDateID > 0)
            {
                this.Update("BreakoutWeekly", this.BreakoutWeekly); //7.29.25
                this.Update("MostRecentDateFirst", this.MostRecentDateFirst); //7.29.25
                CMM.GenreAnalysisReportDate.ReOrder(this.GenreAnalysisReportID);

                return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportDateID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }

        public static string AddForm()
        {
            int genreAnalysisReportID = CMM.Functions.FormDataNumber("GenreAnalysisReportID");
            int genreAnalysisReportDateOptionID = CMM.Functions.FormDataNumber("GenreAnalysisReportDateOptionID");
            string startDate = CMM.Functions.FormData("StartDate");
            string endDate = CMM.Functions.FormData("EndDate");
            bool breakoutWeekly = CMM.Functions.FormDataBool("BreakoutWeekly");
            bool mostRecentDateFirst = CMM.Functions.FormDataBool("MostRecentDateFirst");

            if (genreAnalysisReportDateOptionID == CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_CUSTOM)
            {
                if ((string.IsNullOrEmpty(startDate)) || (string.IsNullOrEmpty(endDate)))
                {
                    return CMM.JSON.jsonWrite(false, "Start and End Date can't be blank");
                }
            }


            CMM.GenreAnalysisReportDate addDate = new GenreAnalysisReportDate();
            addDate.GenreAnalysisReportID = genreAnalysisReportID;
            addDate.StartDate = startDate;
            addDate.EndDate = endDate;
            addDate.GenreAnalysisReportDateOptionID= genreAnalysisReportDateOptionID;
            addDate.BreakoutWeekly = breakoutWeekly;
            addDate.MostRecentDateFirst = mostRecentDateFirst;

            //reorder the group list
            return addDate.Add();

        }


        public static void ReOrder(int genreAnalysisReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportDate_Process";
                data.AddParam("@Type", "genre-analysis-report-date-reorder");
                data.AddParam("@GenreAnalysisReportDateOptionID", genreAnalysisReportID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void ReOrder(string genreAnalysisReportDateIDList)
        {
            string[] idArray = Functions.Split(genreAnalysisReportDateIDList);

            int showOrder = 0;
            for (int counter =0; counter < idArray.Length; counter++)
            {
                int genreAnalysisReportDateID = Functions.cmm_cint(idArray[counter]);

                if (genreAnalysisReportDateID > 0)
                {
                    showOrder++;
                    CMM.GenreAnalysisReportDate.Update(genreAnalysisReportDateID, "ShowOrder", showOrder);
                }
            }
                
        }
        public static CMM.Station[] BuildStationList()
        {
            CMM.Station[] stationList = CMM.Station.MediabaseStationlist();

            bool researchOnly = Functions.FormDataBool("FilterTypeResearchOnly");
            int marketID = Functions.FormDataNumber("MarketID");
            int ownerID = Functions.FormDataNumber("OwnerID");
            int formatID = Functions.FormDataNumber("FormatID");
            int evppID =  Functions.FormDataNumber("PersonnelID");
            int stationID = Functions.FormDataNumber("StationID");

            if (stationID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.StationID == stationID);
            }

            if (formatID > 0 )
            {
                stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            }

            if (ownerID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.OwnerID == ownerID);
            }

            if (marketID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            }

            if (researchOnly)
            {
                CMM.Station[] researchStationList = CMM.Station.ListWithResearch();

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    cmmStation.ValidRecord = false;

                    for (int researchCounter = 0; researchCounter < researchStationList.Length; researchCounter++)
                    {
                        CMM.Station researchStation = researchStationList[researchCounter];

                        if (cmmStation.StationID == researchStation.StationID)
                        {
                            cmmStation.ValidRecord = true;
                        }
                    }
                }

                stationList = Array.FindAll(stationList, x => x.ValidRecord);

            }

            if (evppID > 0)
            {
                CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.JobListByPersonnel(evppID);
                jobList = Array.FindAll(jobList, x => x.MarketID > 0);
                jobList = Array.FindAll(jobList, x => x.JobTitleID > 10); //10 = eVPP

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    cmmStation.ValidRecord = false;

                    for (int jobCounter = 0; jobCounter < jobList.Length; jobCounter++)
                    {
                        CMM.Personnel.PersonnelJobs personnelJob = jobList[jobCounter];

                        if (cmmStation.MarketID == personnelJob.MarketID)
                        {
                            cmmStation.ValidRecord = true;
                        }
                    }
                }

                stationList = Array.FindAll(stationList, x => x.ValidRecord);
            }

            return stationList;




        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisReportDate.MasterTableID, fieldName, this.GenreAnalysisReportDateID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportDateID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReportDate report = new GenreAnalysisReportDate(genreAnalysisReportDateID);
            report.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string Remove(int genreAnalysisReportDateID)
        {
            GenreAnalysisReportDate option = new GenreAnalysisReportDate(genreAnalysisReportDateID);
            return option.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "GenreAnalysisReportDate_Process";
                data.AddParam("@Type", "genre-analysis-report-date-remove");
                data.AddParam("@GenreAnalysisReportDateID", this.GenreAnalysisReportDateID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.GenreAnalysisReportDateOptionID.ToString());
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static GenreAnalysisReportDate[] List(int genreAnalysisReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReportDate[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReportDate.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReportDate_Process";
                data.AddParam("@Type", "genre-analysis-report-date-list");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReportDate[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReportDate();
                    theList[counter].LoadRecord(row, localFunction);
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
            return theList;
        }

        public static GenreAnalysisReportDate[] AutomatedTemplateList(CMM.GenreAnalysisReport genreAnalysisReport)
        {
            GenreAnalysisReportDate[] theList = new GenreAnalysisReportDate[2];

            theList[0] = new GenreAnalysisReportDate();
            theList[0].GenreAnalysisReportID = genreAnalysisReport.GenreAnalysisReportID;
            theList[0].StartDate = genreAnalysisReport.CompareWeek;
            theList[0].EndDate = CMM.Functions.FridaysDateFromMondaysDate(genreAnalysisReport.CompareWeek);
            theList[0].GenreAnalysisReportDateOptionID = CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_CUSTOM;
            theList[0].MostRecentDateFirst = true;

            theList[1] = new GenreAnalysisReportDate();
            theList[1].GenreAnalysisReportID = genreAnalysisReport.GenreAnalysisReportID;
            theList[1].StartDate = genreAnalysisReport.CurrentWeek;
            theList[1].EndDate = CMM.Functions.FridaysDateFromMondaysDate(genreAnalysisReport.CurrentWeek);
            theList[1].GenreAnalysisReportDateOptionID = CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_CUSTOM;
            theList[1].MostRecentDateFirst = true;


            return theList;
        }

        /************************************************************************************************/

        /************************************************************************************************/
        public void ExpandDateRange()
        {
            string endDate = Functions.Yesterday();
            string startDate = "";
            
            switch (this.GenreAnalysisReportDateOptionID)
            {
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_CUSTOM:
                    this.StartDate = Functions.cmm_date(this.StartDate);
                    this.EndDate = Functions.cmm_date(this.EndDate);
                    break;
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_30DAYS:
                    //get the start date, based on the end date
                    startDate = Functions.DateAdd(endDate, "d", -30);
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    break;
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_60DAYS:
                    //get the start date, based on the end date
                    startDate = Functions.DateAdd(endDate, "d", -60);
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    break;
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_90DAYS:
                    //get the start date, based on the end date
                    startDate = Functions.DateAdd(endDate, "d", -90);
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    break;
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_6_MONTHS:
                    //get the start date, based on the end date
                    startDate = Functions.DateAdd(endDate, "month", -6);
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    break;
                case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_12_MONTHS:
                    //get the start date, based on the end date
                    startDate = Functions.DateAdd(endDate, "year", -1);
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    break;

            }
        }

        public static GenreAnalysisReportDate[] ExpandDateRange(CMM.GenreAnalysisReportDate[] reportDateList)
        {

            for (int counter = 0; counter < reportDateList.Length; counter++)
            {
                CMM.GenreAnalysisReportDate reportDate = reportDateList[counter];
                reportDate.ExpandDateRange();
            }
           

            return reportDateList;
        }


    }

}
