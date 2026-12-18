using Amazon.S3.Model;
using CMM.TallyService;
using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using GrapeCity.Documents.DX.Direct2D;
using GrapeCity.Documents.DX.Direct3D11;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Excel.Drawing;
using GrapeCity.Documents.Excel.Expressions;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.Security;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web.SessionState;
using System.Xml;
using static CMM.TallyPPMWeeklyReports.Schema;
using static CMM.TallyReportData;


namespace CMM
{
    public class TallyReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 164;
        public const int MasterTableID = 475;
        /*************************************************************************/

        /*************************************************************************/
        /* GLOBAL CONST */
        /*************************************************************************/
        #region
        public const int GROUP_BY_NONE = 0;
        public const int GROUP_BY_MARKET = 1;
        public const int GROUP_BY_OWNER = 2;
        public const int GROUP_BY_OWNER_IHEART = 3;
        public const int GROUP_BY_FORMAT = 4;
        public const int GROUP_BY_STATION = 5;
        public const int GROUP_BY_DEMO = 6;
        public const int GROUP_BY_DAYPART = 7;
        public const int GROUP_BY_ESTIMATE = 9;

        public const int SUMMARY_BY_NONE = 0;
        public const int SUMMARY_BY_OWNER = 1;
        public const int SUMMARY_BY_FORMAT = 2;

        public const int SEPERATE_TAB_BY_NONE = 0;
        public const int SEPERATE_TAB_BY_MARKET = 1;
        public const int SEPERATE_TAB_BY_FORMAT = 2;
        public const int SEPERATE_TAB_BY_OWNER = 3;
        public const int SEPERATE_TAB_BY_STATION = 4;
        public const int SEPERATE_TAB_BY_DEMO = 5;
        public const int SEPERATE_TAB_BY_DAYPART = 7;
        public const int SEPERATE_TAB_BY_ESTIMATE = 8;

        public const int CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS = 1;
        public const int CHART_TYPE_COMBINED_IHEART_ONLY = 2;
        public const int CHART_TYPE_COMBINED_ALL_STATIONS = 3;

        public const int DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH = 25;
        #endregion

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        #region
        public int TallyReportID = 0;
        public int PersonnelID = 0;
        public int ManagedByPersonnelID = 0;
        public string ReportName = "";
        public int ReportStatus = 0;

        /*************************************************************************/
        //frequency settings
        /*************************************************************************/
        public bool ScheduleCreateNow = false;
        public bool ScheduleNewNielsenData = false;

        public string FrequencyLastRunDate = "";
        public string LastDownloaded = "";
        public int TimesDownloaded = 0;
        public string ReportAvailableDateTime = "";
        public string FrequencyNextRunDate = "";

        //tally service
        public Tally.WebService webService = null;

        //for iheartTrendReports
        public bool IHeartTrendReport = false;
        public int IHeartTrendReportMarketID = 0;
        public int IHeartTrendReportNielsenCalendarID = 0;
        public bool IHeartTrendReportIsFullBook = false;

        public bool ReportValidated = false;
        public string ReportValidatedMessage = "";

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //load all the other items
        public TallyReportGroup[] GroupList = null;
        public CMM.TallyBookDataUniqueSet[] UniqueBookDataSets = new TallyBookDataUniqueSet[0];
        public CMM.TallyBookDataUniqueSet[] SummaryUniqueBookDataSets = new TallyBookDataUniqueSet[0];

        //for file generationg
        public string FileName = "";
        public string FullFilePath = "";
        public bool ProcessSuccess = true;
        public string ProcessErrorMessage = "";
        public int PersonnelFileDownloadID = 0;
        public string FolderName = "";
        public string CurrentProcessingLog = "";
        public bool ZipFilesOnCompletion = true;
        public int CurrentProcessingStep = 0;
        public int MaxProcessingSteps = 8;

        //for tracking CMM App
        public CMM.CriticalMassMediaApp FormatRollupApp = new CriticalMassMediaApp();

        //tag for scheduling
        public bool TagForScheduling = false;
        
        //for validation
        public bool ValidRecord = false;
        #endregion

        //REMOVE DATA - DIONX
        // public int SendToOption = 1;
        //public TallyReportSendTo[] SendToList = null;

        //List of availble Datasets
        //dionx - delete CMM.Tally.BookData[] AvailableTallyBookDataList = null;
        //dionx public bool IHeartTrendReportSendWeekly = false;
        //dionx public bool IHeartTrendReportSendFullBook = false;
        /*delete remove IncludeStationsOutsideMarket from TallyTab table */
        // public int FrequencyType = 0;
        //public bool FrequencyTypeCreateNow = false;


        //public int FrequencyTypeSub = 0;
        //        public string FrequencyTypeDayOfMonth = "";
        //      public string FrequencyTypeDayOfWeek = "";
        //    public string FrequencyTypeMonthDayOfWeek = "";
        //  public int FrequencyTypeEverWeekNum = 0;
        //        public string FrequencyTypeWeek = "";
        //      

        /*************************************************************************/

        /*************************************************************************/
        // LOADERS
        /*************************************************************************/
        #region
        public TallyReport() { }
        public TallyReport(int tallyReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDataPull(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-information");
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
            string localFunction = "TallyDataPull.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", localFunction);
                this.ManagedByPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ManagedByPersonnelID", localFunction));
                this.IHeartTrendReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReport", localFunction));
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus", localFunction));

                this.FrequencyLastRunDate = DatabaseConnect.DataRowField(row, "FrequencyLastRunDate", localFunction);
                this.FrequencyNextRunDate = DatabaseConnect.DataRowField(row, "FrequencyNextRunDate", localFunction);
                this.ReportAvailableDateTime = DatabaseConnect.DataRowField(row, "ReportAvailableDateTime", localFunction);

                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded", localFunction));
                this.LastDownloaded = DatabaseConnect.DataRowField(row, "LastDownloaded", localFunction);

                this.ReportValidated = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReportValidated", localFunction));
                this.ReportValidatedMessage = DatabaseConnect.DataRowField(row, "ReportValidatedMessage", localFunction);

                //frequency
                this.ScheduleNewNielsenData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScheduleNewNielsenData", localFunction));
                this.ScheduleCreateNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScheduleCreateNow", localFunction));

                //
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
        // Add/Update/Remove/Copy
        /*************************************************************************/
        #region
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReport.MasterTableID, fieldName, this.TallyReportID, fieldValue);
        }
        public static void Update(int tallyReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReport tallyReport = new TallyReport(tallyReportID);
            tallyReport.Update(fieldName, fieldValue, trackChanges);
        }
        public static string UpdateReportName(int tallyReportID, string reportName, bool isHeartTrendReport)
        {
            int criticalMassMediaAppID = 164;
            int personnelID = Functions.ConnectUserID();
            CMM.TallyReport tallyReport = new TallyReport();

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //make sure report name is valid
            if (string.IsNullOrEmpty(reportName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1656));
            }

            //if we don't have an ID, then create a new one
            if (tallyReportID == 0)
            {
                tallyReport.ReportName = reportName;
                tallyReport.PersonnelID = personnelID;
                //tallyReport.Add();
            }
            else
            {
                tallyReport = new TallyReport(tallyReportID);
            }

            //if we still can't find the report
            if (tallyReport.TallyReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1658));
            }

            //let's update the nam
            tallyReport.Update("ReportName", reportName);
            tallyReport.Update("IHeartTrendReport", isHeartTrendReport);


            return CMM.JSON.jsonWrite(true, tallyReport.TallyReportID.ToString());

        }
        /*************************************************************************/


       

        /*************************************************************************/
        public static int Copy(int tallyReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int newTallyReportID = 0;
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-copy");
                data.AddParam("@TallyReportID", tallyReportID);
                newTallyReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                data.Dispose();
            }

            return newTallyReportID;
        }
        public string Copy(string reportName, int forPersonnelID = 0)
        {
            int criticalMassMediaAppID = 164;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();


            if (forPersonnelID == 0)
            {
                if (Functions.LowerCase(reportName) == Functions.LowerCase(this.ReportName))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3098));
                }
            }
            else
            {
                reportName = this.ReportName;
            }

            //now start the process
            int newTallyReportID = Copy(this.TallyReportID);

            if (newTallyReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3099));
            }

            //we got the new number
            TallyReport.Update(newTallyReportID, "ReportName", reportName);

            //get the group list for 
            CMM.TallyReportGroup[] originalGroupList = CMM.TallyReportGroup.ListByReport(this.TallyReportID);

            for (int groupCounter = 0; groupCounter < originalGroupList.Length; groupCounter++)
            {
                CMM.TallyReportGroup tallyReportGroup = originalGroupList[groupCounter];

                //copy the group settings
                CMM.TallyReportGroup.CopyFromOtherReport(newTallyReportID, tallyReportGroup.TallyReportGroupID);
            }

            //otherwise 
            return CMM.JSON.jsonWrite(true, this.TallyReportID.ToString());

        }


        public string ScheduleWriteOutSelectedOptions()
        {
            //this is called from CONNECT and the Current Options setup

            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //If they haven't made any selections, then show message
            if ((!this.ScheduleCreateNow) && (!this.ScheduleNewNielsenData))
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\"><strong>" + cmmApp.GetHelpText(4662) + "</strong></div>";
                return writeOptions;
            }


            if (this.ScheduleCreateNow)
            {
                writeOptions = "<strong>" + cmmApp.GetHelpText(1735) + "</strong>";
            }

            if (this.ScheduleNewNielsenData)
            {
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<hr>";
                }
                writeOptions += "<strong>" + cmmApp.GetHelpText(4659) + "</strong>";
            }
           
            return writeOptions;

        }

       
        public void CheckKillReportStatus()
        {
            /*****************************************************/
            //if it's not a TREND report then nevermind
            /*****************************************************/
            #region
            if (!this.IHeartTrendReport)
            {
                return;
            }
            #endregion

            /*****************************************************/
            //Get the Market to see if anything has changed
            /*****************************************************/
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(this.IHeartTrendReportMarketID);

            /*****************************************************/
            //If it's been marked to be KILLED, then, stop the process
            /*****************************************************/
            if (nielsenMarket.KillTrendReportBuild)
            {
                string writeStatus = DateTime.Now.ToString() + " - CANCELLED";
                nielsenMarket.Update("TrendReportStatus", writeStatus);
                nielsenMarket.Update("IHeartTrendReportDownloadID", 0);
                nielsenMarket.Update("IHeartTrendReportBuildReport", false);
                nielsenMarket.Update("AWSTrendServerBuildOn", "");
                nielsenMarket.Update("KillTrendReportBuild", false); ///turn the Kill Process Settting back to Off
                this.ProcessSuccess = false;
            }
        }
        public static void ScheduleUpdate()
        {
            //called from Connect - API
            int tallyReportID = CMM.Functions.FormDataNumber("TallyReportID");
            CMM.TallyReport tallyReport = new TallyReport(tallyReportID);

            bool scheduleCreateNow = CMM.Functions.FormDataBool("ScheduleCreateNow");
            bool scheduleNewNielsenData = CMM.Functions.FormDataBool("ScheduleNewNielsenData");
            tallyReport.Update("ScheduleCreateNow", scheduleCreateNow);
            tallyReport.Update("ScheduleNewNielsenData", scheduleNewNielsenData);

            tallyReport.ValidateReportProcess();

            tallyReport = new TallyReport(tallyReportID);
            
            if (scheduleCreateNow)
            {
                tallyReport.Update("FrequencyNextRunDate", "getdate()");
                if (tallyReport.ReportValidated)
                {
                    tallyReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
                }
                else
                {
                    tallyReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_NONE);
                }
            }
            else
            {
                tallyReport.Update("FrequencyNextRunDate", "");
                tallyReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_NONE);
            }
            tallyReport.Update("ScheduleCreateNow", scheduleCreateNow);
            tallyReport.Update("ScheduleNewNielsenData", scheduleNewNielsenData);

        }
        #endregion
        /*************************************************************************/

            /*************************************************************************/
            // VALIDATE
            /*************************************************************************/
            #region

        public static void ValidateReportProcess(int tallyReportID)
        {
            CMM.TallyReport tallyReport = new TallyReport(tallyReportID);
            tallyReport.ValidateReportProcess();            
        }
        public void ValidateReportProcess()
        {
            //get a list of all the groups
            this.GroupList = CMM.TallyReportGroup.ListByReport(this.TallyReportID);

            this.Update("ReportValidated", false);
            this.Update("ReportValidatedMessage", "");

            //initialize a check
            bool invalidGroupExists = false;

            //loop through all the groups and see if any of the groups are not VALID
            for (int counter = 0; counter < this.GroupList.Length; counter++)
            {
                CMM.TallyReportGroup reportGroup = this.GroupList[counter];

                bool groupValid = reportGroup.ValidateReportGroup();

                if (!groupValid)
                {
                    invalidGroupExists = true;
                }
            }

            /*********************************************************************/
            // VALIDATE Scheduling
            /*********************************************************************/
            #region
            if ((!this.ScheduleCreateNow) && (!this.ScheduleNewNielsenData))
            {
                //we need to get any validation errors from the GROUP
                CMM.TallyReport tempTallyReport = new TallyReport(this.TallyReportID);
                string updateMessage = tempTallyReport.ReportValidatedMessage;

                updateMessage += "<div class=\"text-center\"><strong>Full Report Issues</strong></div>";
                updateMessage += "- You haven't selected any Schedule Options.  Report won't be created.<br>";

                this.Update("ReportValidatedMessage", updateMessage);

                invalidGroupExists = true;
            }

            #endregion

            if (!invalidGroupExists)
            {
                this.Update("ReportValidated", true);
                this.Update("ReportValidatedMessage", "This Report Is Validated and Ready To Run");

            }

        }

        public int GetNielsenMarketID()
        {
            CMM.TallyReportGroup[] reportGroupList = this.GroupList;

            if (reportGroupList == null)
            {
                reportGroupList = CMM.TallyReportGroup.ListByReport(this.TallyReportID);
            }
            int nielsenMarketID = 0;
            int maxGroupNumber = 0;
            for (int counter = 0; counter < reportGroupList.Length; counter++)
            {
                CMM.TallyReportGroup tallyReportGroup= reportGroupList[counter];
                int findNielsenMarketID = tallyReportGroup.GetNielsenMarketID();

                CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(findNielsenMarketID);
                if (nielsenMarket.GroupNumber > maxGroupNumber)
                {
                    maxGroupNumber = nielsenMarket.GroupNumber;
                    nielsenMarketID = nielsenMarket.NielsenMarketID;
                }

                if (maxGroupNumber == 0)
                {
                    nielsenMarketID = nielsenMarket.NielsenMarketID;
                }
            }

            return nielsenMarketID;
        }
        public bool HasWeeklyData()
        {
            bool hasWeeklyData = false;

            CMM.TallyReportGroup[] reportGroupList = this.GroupList;

            if (reportGroupList == null)
            {
                reportGroupList = CMM.TallyReportGroup.ListByReport(this.TallyReportID);
            }

            for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
            {
                CMM.TallyReportGroup reportGroup = reportGroupList[groupCounter];
                CMM.TallyReportGroupBook[] reportGroupBookList = CMM.TallyReportGroupBook.ListByTab(reportGroup.TallyReportGroupID);

                for (int bookCounter = 0; bookCounter < reportGroupBookList.Length; bookCounter++)
                {
                    CMM.TallyReportGroupBook groupBook = reportGroupBookList[bookCounter];

                    switch (groupBook.WeeklyDataOption)
                    {
                        case CMM.TallyReportGroupBook.WEEKLY_DATA_OPTION_NONE:
                            break;
                        default:
                            hasWeeklyData = true;
                            break;
                   }

                    //if we found one case, then we don't need to continue
                    if (hasWeeklyData)
                    {
                        break;
                    }
                }
            }

            return hasWeeklyData;
        }
        public string NextAvailableDate()
        {
            //some variables
            string nextAvailableDate = "";
            CMM.NielsenCalendar currentNielsenCalendar = new CMM.NielsenCalendar();
            string currentCalendarGroupDateTime = "";
            string currentCalendarGroupDate = "";
            string lastBuildDate = "";
            string todaysDate = Functions.Today();
            int dateDiff = 0;

            //let's load the group list
            this.GroupList = CMM.TallyReportGroup.ListByReport(this.TallyReportID);

            //this will get the nielsen market id that is they latest (Group 3 vs Group 1)
            int nielsenMarketID = this.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);

            //see if there is weekly data
            bool hasWeeklyData = this.HasWeeklyData();

            //if it's not PPM, then whenever the next Diary Report Releases
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                nextAvailableDate = "When Next Diary Releases";
                return nextAvailableDate;
            }

            //get teh current calendar
            currentNielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

            //get the release date of that group
            currentCalendarGroupDateTime = currentNielsenCalendar.GetGroupDate(nielsenMarket.GroupNumber);
            currentCalendarGroupDate = CMM.Functions.cmm_date(currentCalendarGroupDateTime);

            //get the last build date of the report, if applicable
            //if we don't have one, make it a week from today
            //this will make other computations easier
            lastBuildDate = Functions.cmm_cstr(this.FrequencyLastRunDate);
            if (string.IsNullOrEmpty(lastBuildDate))
            {
                lastBuildDate = Functions.DateAdd(todaysDate, "d", -1);
            }

            //get the difference in days
            //if the report was create today or before, then get the next calendar
            dateDiff = Functions.cmm_dateDiff(lastBuildDate, currentCalendarGroupDate);

            //if the report is a after today, then return the date
            if (dateDiff <= 0)
            {
                return currentCalendarGroupDate;
            }

            //otherewise we need to get the next calendar and the release date for that group
            CMM.NielsenCalendar nextNielsenCalendar = currentNielsenCalendar.GetNextNielsenCalendar(hasWeeklyData);
            currentCalendarGroupDateTime = nextNielsenCalendar.GetGroupDate(nielsenMarket.GroupNumber);
            currentCalendarGroupDate = CMM.Functions.cmm_date(currentCalendarGroupDateTime);
            return currentCalendarGroupDate;


        }
        #endregion

        /*************************************************************************/
        public static string GroupByName(int groupByOption)
        {
            /*************************************************************************/
            // This is used on CONNECT WEBSITE
            /*************************************************************************/

            string groupByName = "";

            switch (groupByOption)
            {
                case TallyReport.GROUP_BY_NONE:
                    groupByName = "None";
                    break;
                case TallyReport.GROUP_BY_MARKET:
                    groupByName = "Market";
                    break;
                case TallyReport.GROUP_BY_OWNER:
                    groupByName = "Owner";
                    break;
                case TallyReport.GROUP_BY_OWNER_IHEART:
                    groupByName = "Owner - iHM First";
                    break;
                case TallyReport.GROUP_BY_FORMAT:
                    groupByName = "Format";
                    break;
                case TallyReport.GROUP_BY_STATION:
                    groupByName = "Station";
                    break;
                case TallyReport.GROUP_BY_DEMO:
                    groupByName = "Demo";
                    break;
                case TallyReport.GROUP_BY_DAYPART:
                    groupByName = "DayPart";
                    break;                
                case TallyReport.GROUP_BY_ESTIMATE:
                    groupByName = "Estimate";
                    break;
            }


            return groupByName;
        }
        public static string SummaryByName(int summaryByOption)
        {
            /*************************************************************************/
            // This is used on CONNECT WEBSITE
            /*************************************************************************/

            string summaryByName = "";

            switch (summaryByOption)
            {
                case TallyReport.SUMMARY_BY_NONE:
                    summaryByName = "None";
                    break;
                case TallyReport.SUMMARY_BY_FORMAT:
                    summaryByName = "Format";
                    break;
                case TallyReport.SUMMARY_BY_OWNER:
                    summaryByName = "Owner";
                    break;
            }


            return summaryByName;
        }
        /*************************************************************************/

        /*************************************************************************/
        // OTHER
        /*************************************************************************/
        #region
        public static void ListOfReportsToProcess()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReport[] reportList = null;
            int counter = 0;
            string localFunction = "TallyReport.ListOfReportsToProcess()";

            //get the list
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-list-to-process");
                dt = data.GetData(true, localFunction);
                reportList = new TallyReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new TallyReport();
                    reportList[counter].LoadRecord(row, localFunction);

                    //update to show it's waiting to be created
                    reportList[counter].Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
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


            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                TallyReport tallyReport = reportList[reportCounter];

                //reload the report to make sure it's not already in process
                tallyReport = new TallyReport(tallyReport.TallyReportID);
                switch (tallyReport.ReportStatus)
                {
                    case CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED:
                        tallyReport.ReportStatus = CMM.ReportStatus.REPORT_STATUS_BEING_CREATED;
                        tallyReport.Update("ReportStatus", tallyReport.ReportStatus);
                       // TallyReport.GenerateReport.Create(tallyReport);
                        break;
                }
            }
        }
        public static string TransferOwnership()
        {
            int criticalMassMediaAppID = 164;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int tallyReportID = Functions.FormDataNumber("TallyReportID");
            int managedType = Functions.FormDataNumber("ManagedType");
            int transferPersonnelID = Functions.FormDataNumber("TransferPersonnelID");

            if (tallyReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3091));
            }

            if (transferPersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3092));
            }

            CMM.TallyReport tallyReport = new TallyReport(tallyReportID);

            switch (managedType)
            {
                case 1: //Manage the Report
                    int currentUserID = Functions.ConnectUserID();
                    tallyReport.Update("ManagedByPersonnelID", currentUserID);
                    tallyReport.Update("PersonnelID", transferPersonnelID);

                    break;
                case 2: //Transfer The Report
                    tallyReport.Update("ManagedByPersonnelID", 0);
                    tallyReport.Update("PersonnelID", transferPersonnelID);
                    tallyReport.Update("SendtoOption", 1);  //to Just Them
                    break;
                case 3: //copy the report
                    tallyReport.Copy(tallyReport.ReportName, transferPersonnelID);
                    break;
            }

            return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(3093));
        }
        public static string UpdateManagedUserOptions(int tallyReportID, int managerUserOptionID, int personnelID)
        {
            CMM.TallyReport tallyReport = new TallyReport(tallyReportID);
            int currentUserID = Functions.ConnectUserID();

            if (managerUserOptionID == 0)
            {
                tallyReport.Update("ManagedByPersonnelID", 0);
                return CMM.JSON.jsonWrite(true, "success1");
            }

            //take ownership
            if (managerUserOptionID == 1)
            {
                tallyReport.Update("PersonnelID", currentUserID);
                tallyReport.Update("ManagedByPersonnelID", 0);
                return CMM.JSON.jsonWrite(true, "success1");
            }

            if ((managerUserOptionID == 2) && (personnelID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You Need To Select A Name");
            }

            if ((managerUserOptionID == 2) && (personnelID > 0))
            {
                tallyReport.Update("PersonnelID", personnelID);
                tallyReport.Update("ManagedByPersonnelID", currentUserID);
                return CMM.JSON.jsonWrite(true, "success - kindof " + personnelID + " | " + currentUserID);
            }

            return CMM.JSON.jsonWrite(false, "There Was Another Problem");

        }
        public static void TagReportsToProcessAfterNewData(int nielsenMarketID, int nielsenCalendarID)
        {
            //get some variagles
            string todaysDate = CMM.Functions.Today();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            //get the market to work with 
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

            //get the calendar of the data
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(nielsenCalendarID);

            //for PPM, we'll make sure it's the newest book
            //otherwise, just move on
            if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                string releaseDate = nielsenCalendar.GetGroupDate(nielsenMarket.GroupNumber);
                int dateDiff = Functions.cmm_dateDiff(releaseDate, todaysDate);

                //if group1's date isn't today or in the future, then 
                //we don't need to trigger anything
                if (dateDiff < 0)
                {
                    return;
                }
            }

            //get a list of reports that have the market in their report
            CMM.iHeartTrendsCustomReport[] reportList = CMM.iHeartTrendsCustomReport.ListOfReportsByMarket(nielsenMarketID);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.iHeartTrendsCustomReport report = reportList[reportCounter];
                CMM.TallyReport tallyReport = report.TallyReport;
                bool hasPPM = false;
                string maxReleaseDateDate = "";

                CMM.TallyReportGroup[] reportGroupList = CMM.TallyReportGroup.ListByReport(tallyReport.TallyReportID);

                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.TallyReportGroup reportGroup = reportGroupList[groupCounter];
                    int groupNielsenMarketID = reportGroup.GetNielsenMarketID();

                    CMM.NielsenMarket findNielsenMarket = NielsenMarket.Find(nielsenMarketList, groupNielsenMarketID);
                    if (findNielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                    {
                        hasPPM = true;
                        string releaseDateTime = findNielsenMarket.iHeartTrendReportSendTime;
                        if (string.IsNullOrEmpty(maxReleaseDateDate))
                        {
                            maxReleaseDateDate = releaseDateTime;
                        }
                        else
                        {
                            int dateDiff = Functions.cmm_dateDiff(releaseDateTime, maxReleaseDateDate, "s");
                            if (dateDiff > 0)
                            {
                                maxReleaseDateDate = releaseDateTime;
                            }

                        }
                    }
                }
                if (!hasPPM)
                {
                    //if there are no PPM markets then we have new data and we can go ahead and create the report
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
                    report.Update("FrequencyNextRunDate", "getdate()");
                }
                else
                {
                    //if there are no PPM markets then we have new data and we can go ahead and create the report
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
                    report.Update("FrequencyNextRunDate", maxReleaseDateDate);
                }
            }


        }
       
        public static NielsenStation[] GetAvailableListBasedOnSettings(TallyReportGroup tallyReportGroup, TallyReportGroupStation[] tabStationList, int marketOption, int formatOption, int ownerOption, int stationOption, int nielsenPPMDiaryTypeID)
        {
            //this will get the full list of stations in the system with Tally Market, Format, Owner
            NielsenStation[] completeList = NielsenStation.GetCompleteStationList();
            CMM.Personnel personnel = null;


            TallyReport tallyReport = new TallyReport(tallyReportGroup.TallyReportID);
            if (tallyReport.IHeartTrendReport)
            {
                //this isn't coming in
                personnel = new Personnel();
            }
            else
            {
                personnel = new Personnel(tallyReport.PersonnelID);
            }

            CMM.Station[] stationPermissionList = TallyReport.Connect.StationPermissionList(personnel);

            completeList = NielsenStation.ResetValidRecord(completeList, false);
            for (int tallyCounter = 0; tallyCounter < completeList.Length; tallyCounter++)
            {
                NielsenStation nielsenStation = completeList[tallyCounter];

                if (nielsenStation.CMMStationID == 0)
                {
                    nielsenStation.ValidRecord = true;
                }
                else
                {
                    for (int cmmCounter = 0; cmmCounter < stationPermissionList.Length; cmmCounter++)
                    {
                        CMM.Station cmmStation = stationPermissionList[cmmCounter];
                        if (cmmStation.StationID == nielsenStation.CMMStationID)
                        {
                            nielsenStation.ValidRecord = true;
                            break;
                        }
                    }
                }

            }

            completeList = Array.FindAll(completeList, x => x.ValidRecord == true);


            //if we are doing specific markets (or groups)
            #region
            if (marketOption != 1)
            {
                CMM.Station[] cmmStationCompleteList = CMM.Station.CompleteList();
                CMM.Market[] cmmMarketList = CMM.Market.List();


                //initialize them
                completeList = NielsenStation.ResetValidRecord(completeList, false);


                //now loop through the options to find the markets
                for (int tabStationCounter = 0; tabStationCounter < tabStationList.Length; tabStationCounter++)
                {
                    TallyReportGroupStation tabStation = tabStationList[tabStationCounter];

                    //only check ones where we have market
                    if (tabStation.NielsenMarketID > 0)
                    {
                        for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                        {
                            NielsenStation nielsenStation = completeList[stationCounter];

                            CMM.Station cmmStation = CMM.Station.FindStation(cmmStationCompleteList, nielsenStation.CMMStationID);
                            CMM.Market tempMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);


                            //if we have a match, then tag it.
                            if (nielsenStation.NielsenMarketID == tabStation.NielsenMarketID)
                            {
                                nielsenStation.ValidRecord = true;
                            }
                        }
                    }

                    //now check the market ghroups
                    if (tabStation.TallyMarketGroupID > 0)
                    {
                        CMM.TallyMarketGroupOption[] marketGroupList = CMM.TallyMarketGroupOption.List(tabStation.TallyMarketGroupID);
                        for (int groupCounter = 0; groupCounter < marketGroupList.Length; groupCounter++)
                        {
                            TallyMarketGroupOption marketGroup = marketGroupList[groupCounter];

                            for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = completeList[stationCounter];
                                //if we have a match, then tag it.
                                if (nielsenStation.CMMMarket.NielsenMarketID == marketGroup.NielsenMarketID)
                                {
                                    nielsenStation.ValidRecord = true;
                                }
                            }
                        }
                    }
                }

                //filter out the bad
                completeList = Array.FindAll(completeList, x => x.ValidRecord == true);
            }
            else
            {
                //get only the NielsenPPMDiaryTypeID
                //now loop through the options to find the markets
                NielsenMarket[] nielsenMarketList = NielsenMarket.List();
                CMM.Market[] cmmMarketList = CMM.Market.List();

                //initialize them
                completeList = NielsenStation.ResetValidRecord(completeList, false);

                for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = completeList[stationCounter];
                    CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);
                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

                    NielsenMarket nielsenMarket = NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                    //if we have a match, then tag it.
                    if (nielsenMarket.NielsenPPMDiaryTypeID == nielsenPPMDiaryTypeID)
                    {
                        nielsenStation.ValidRecord = true;
                    }
                }


                //filter out the bad
                completeList = Array.FindAll(completeList, x => x.ValidRecord == true);


            }
            #endregion

            //if we are doing specific formats
            #region
            if (formatOption != 1)
            {
                //let's filter out just the formats we want to deal with
                TallyReportGroupStation[] formatList = Array.FindAll(tabStationList, x => x.FormatID > 0);

                for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = completeList[stationCounter];
                    nielsenStation.ValidRecord = false;

                    for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                    {
                        TallyReportGroupStation formatTabOption = formatList[formatCounter];
                        //if we have a match, then tag it.
                        if (nielsenStation.CMMFormat.FormatID == formatTabOption.FormatID)
                        {
                            nielsenStation.ValidRecord = true;
                        }
                    }
                }
                //filter out the bad
                completeList = Array.FindAll(completeList, x => x.ValidRecord == true);
            }
            #endregion

            //if we are doing specific owner
            #region
            if (ownerOption != 1)
            {
                //initilalize stations
                for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = completeList[stationCounter];
                    nielsenStation.ValidRecord = false;
                }

                //now loop through the station tab options and find owner and owner groups
                for (int tabStationCounter = 0; tabStationCounter < tabStationList.Length; tabStationCounter++)
                {
                    TallyReportGroupStation tabStation = tabStationList[tabStationCounter];

                    //only check ones where we have owner
                    if (tabStation.OwnerID > 0)
                    {
                        for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                        {
                            NielsenStation nielsenStation = completeList[stationCounter];
                            if (nielsenStation.CMMOwner.OwnerID == tabStation.OwnerID)
                            {
                                nielsenStation.ValidRecord = true;
                            }
                        }
                    }

                    //check the owner groups
                    if (tabStation.TallyOwnerGroupID > 0)
                    {
                        CMM.TallyOwnerGroupOption[] ownerGroupOptionList = CMM.TallyOwnerGroupOption.List(tabStation.TallyOwnerGroupID);

                        for (int groupCounter = 0; groupCounter < ownerGroupOptionList.Length; groupCounter++)
                        {
                            TallyOwnerGroupOption ownerGroupOption = ownerGroupOptionList[groupCounter];

                            for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = completeList[stationCounter];
                                if (nielsenStation.CMMOwner.OwnerID == ownerGroupOption.OwnerID)
                                {
                                    nielsenStation.ValidRecord = true;
                                }
                            }
                        }
                    }
                }

                //filter out the bad
                completeList = Array.FindAll(completeList, x => x.ValidRecord == true);
            }

            #endregion

            //if we are doing specific station
            #region
            switch (stationOption)
            {
                case 1: //all
                    break;
                case 2:
                    #region
                    for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = completeList[stationCounter];
                        nielsenStation.ValidRecord = false;
                    }

                    for (int tabStationCounter = 0; tabStationCounter < tabStationList.Length; tabStationCounter++)
                    {
                        TallyReportGroupStation tabStation = tabStationList[tabStationCounter];

                        //only check ones where we have owner
                        if (tabStation.NielsenStationID > 0)
                        {
                            for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = completeList[stationCounter];

                                //if we have a match, then tag it.
                                if (nielsenStation.NielsenStationID == tabStation.NielsenStationID)
                                {
                                    nielsenStation.ValidRecord = true;
                                }
                            }
                        }

                        if (tabStation.TallyStationGroupID > 0)
                        {
                            CMM.TallyStationGroupOption[] groupOptionList = CMM.TallyStationGroupOption.List(tabStation.TallyStationGroupID);
                            for (int groupCounter = 0; groupCounter < groupOptionList.Length; groupCounter++)
                            {
                                TallyStationGroupOption groupOption = groupOptionList[groupCounter];

                                //specific stations
                                if (groupOption.StationGroupOptionType == 1)
                                {
                                    for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                                    {
                                        NielsenStation nielsenStation = completeList[stationCounter];

                                        //if we have a match, then tag it.
                                        if (nielsenStation.NielsenStationID == groupOption.NielsenStationID)
                                        {
                                            nielsenStation.ValidRecord = true;
                                        }
                                    }
                                }


                                //programming type
                                if (groupOption.StationGroupOptionType == 2)
                                {
                                    int iheartProgrammingTypeID = groupOption.IHeartMediaProgrammingTypeID;

                                    if (iheartProgrammingTypeID > 0)
                                    {

                                        NielsenStation[] programmingTypeStationLIst = NielsenStation.ListByIHeartProgrammingType(iheartProgrammingTypeID);
                                        for (int programmingCounter = 0; programmingCounter < programmingTypeStationLIst.Length; programmingCounter++)
                                        {
                                            CMM.NielsenStation nielsenStationCheck = programmingTypeStationLIst[programmingCounter];

                                            for (int stationCounter = 0; stationCounter < completeList.Length; stationCounter++)
                                            {
                                                NielsenStation nielsenStation = completeList[stationCounter];

                                                //if we have a match, then tag it.
                                                if (nielsenStation.NielsenStationID == nielsenStationCheck.NielsenStationID)
                                                {
                                                    nielsenStation.ValidRecord = true;
                                                }
                                            }
                                        }

                                    }
                                }

                            }

                        }
                    }

                    //filter out the bad
                    completeList = Array.FindAll(completeList, x => x.ValidRecord == true);
                    #endregion
                    break;
                case 3:
                case 4:
                case 5:
                    #region
                    //nned to reset ValidRecord
                    for (int counter = 0; counter < completeList.Length; counter++)
                    {
                        NielsenStation nielsenStation = completeList[counter];
                        nielsenStation.ValidRecord = false;
                    }

                    for (int counter = 0; counter < completeList.Length; counter++)
                    {
                        NielsenStation nielsenStation = completeList[counter];
                        CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);

                        if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            switch (cmmStation.IHeartProgrammingTypeID)
                            {
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_MUSIC:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_SPOKEN_WORD:
                                    if (stationOption == 3)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC:
                                    if (stationOption == 4)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM:
                                    if (stationOption == 5)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;


                            }


                        }

                    }

                    completeList = Array.FindAll(completeList, x => x.ValidRecord == true);
                    #endregion
                    break;
            }

            #endregion


            return completeList;
        }
        public static NielsenStation[] GetAvailableListBasedOnSettingsNEW(TallyReportGroup tallyReportGroup, TallyReportGroupStation[] tabStationList, int marketOption, int formatOption, int ownerOption, int stationOption, int nielsenPPMDiaryTypeID)
        {
            TallyReportGroupStation[] marketOptionList = new TallyReportGroupStation[0];
            TallyReportGroupStation[] formatOptionList = new TallyReportGroupStation[0];
            TallyReportGroupStation[] ownerOptionList = new TallyReportGroupStation[0];
            TallyReportGroupStation[] stationOptionList = new TallyReportGroupStation[0];

            /*************************************************************************/
            //this will get the full list of Nielsen Stations, and se the Valid
            //Status to False
            /*************************************************************************/
            NielsenStation[] nielsenStationMasterList = NielsenStation.GetCompleteStationList();
            nielsenStationMasterList = NielsenStation.ResetValidRecord(nielsenStationMasterList, false);

            /*************************************************************************/
            //Load the full CMM Station List and CMM Market List
            /*************************************************************************/
            CMM.Station[] cmmStationCompleteList = CMM.Station.CompleteList();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            /*************************************************************************/
            //create a reference to the personnel for the report
            /*************************************************************************/
            CMM.Personnel personnel = null;

            /*************************************************************************/
            //get reference to the master Report and see if it's an iHeartTrend Report
            /*************************************************************************/
            #region
            TallyReport tallyReport = new TallyReport(tallyReportGroup.TallyReportID);
            if (tallyReport.IHeartTrendReport)
            {
                /*************************************************************************/
                //for trend reports, it's no specific user
                /*************************************************************************/
                personnel = new Personnel();
                personnel.iHeartTrendsCustomReportsAllAccess = true;
            }
            else
            {
                /*************************************************************************/
                //if there is a specific user, then load that users information
                /*************************************************************************/
                personnel = new Personnel(tallyReport.PersonnelID);
                personnel.iHeartTrendsCustomReportsAllAccess = true;

            }
            #endregion

            /*************************************************************************/
            //currently don't need this, because everyone has permissions to ALL
            /*************************************************************************/
            //dionx CMM.Station[] stationPermissionList = TallyReport.Connect.StationPermissionList(personnel);

            /*************************************************************************/
            //currently we will set all Nielsen Stations to True
            //but if we wanted to filter out based on User Settings, then we would 
            //filter out stations here
            /*************************************************************************/
            #region
            for (int nielsenStationCounter = 0; nielsenStationCounter < nielsenStationMasterList.Length; nielsenStationCounter++)
            {
                NielsenStation nielsenStation = nielsenStationMasterList[nielsenStationCounter];
                nielsenStation.ValidRecord = true;
            }
            nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);
            #endregion

            /*************************************************************************/
            //if we are doing specific markets/format/owner/stations
            //then create individidual lists for those
            /*************************************************************************/
            #region
            if (marketOption != 1)
            {
                marketOptionList = Array.FindAll(tabStationList, x => x.NielsenMarketID > 0);
            }
            else
            {
                int nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
                marketOptionList = Array.FindAll(tabStationList, x => x.NielsenMarketID == nielsenMarketID);
            }
            if (formatOption != 1)
            {
                formatOptionList = Array.FindAll(tabStationList, x => x.FormatID > 0);
            }
            if (ownerOption != 1)
            {
                ownerOptionList = Array.FindAll(tabStationList, x => x.OwnerID > 0);
            }
            if (stationOption != 1)
            {
                stationOptionList = Array.FindAll(tabStationList, x => x.NielsenStationID > 0);
            }
            #endregion

            /*************************************************************************/
            //If we have specific markets that we want to work with, then let's
            //filter out those stations
            /*************************************************************************/
            #region
            if (marketOptionList.Length > 0)
            {
                /*************************************************************************/
                //re-initialize the Nielsen Station List back to False for All Stations
                /*************************************************************************/
                nielsenStationMasterList = NielsenStation.ResetValidRecord(nielsenStationMasterList, false);

                /*************************************************************************/
                //loop through all the markets and pull a list of Stations from Tally Data
                //for that Market
                /*************************************************************************/
                for (int marketOptionCounter = 0; marketOptionCounter < marketOptionList.Length; marketOptionCounter++)
                {
                    TallyReportGroupStation groupStationRecord = marketOptionList[marketOptionCounter];
                    int nielsenMarketID = groupStationRecord.NielsenMarketID;

                    /*************************************************************************/
                    //loop through the group Nielsen Market List and see if we can find
                    //the Nielsen Market and if so.....Set it to Valid
                    /*************************************************************************/
                    for (int nielsenMarketCounter = 0; nielsenMarketCounter < tallyReportGroup.NielsenMarketList.Length; nielsenMarketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = tallyReportGroup.NielsenMarketList[nielsenMarketCounter];
                        if (nielsenMarket.NielsenMarketID == nielsenMarketID)
                        {
                            nielsenMarket.ValidRecord = true;
                        }
                    }

                    /*************************************************************************/
                    //pull all the stations that have data for the Nielsen Market ID
                    /*************************************************************************/
                    CMM.NielsenStation[] marketNielsenStationList = CMM.TallyBookData.NielsenStationListByMarket(nielsenMarketID);

                    /*************************************************************************/
                    //loop through the MASTER STATION list and see if we can't find it in 
                    //the market list.  If we can, then we want to mark it as valid
                    /*************************************************************************/
                    for (int masterStationCounter = 0; masterStationCounter < nielsenStationMasterList.Length; masterStationCounter++)
                    {
                        CMM.NielsenStation nielsenStation = nielsenStationMasterList[masterStationCounter];

                        /*************************************************************************/
                        //see if we find it in the MARKET LIST
                        //if we find it mark it VALID
                        /*************************************************************************/
                        CMM.NielsenStation findNielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(marketNielsenStationList, nielsenStation.InternalNielsenStationID);
                        if (findNielsenStation.NielsenStationID > 0)
                        {
                            nielsenStation.ValidRecord = true;
                        }
                    }
                }

                /*************************************************************************/
                //After processing all possible markets, filter out and keep the 
                //GOOD ONES
                /*************************************************************************/
                nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);
            }
            else
            {
                //get only the NielsenPPMDiaryTypeID
                //now loop through the options to find the markets
                NielsenMarket[] nielsenMarketList = NielsenMarket.List();

                //initialize them
                nielsenStationMasterList = NielsenStation.ResetValidRecord(nielsenStationMasterList, false);

                for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];
                    CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);
                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

                    NielsenMarket nielsenMarket = NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                    //if we have a match, then tag it.
                    if (nielsenMarket.NielsenPPMDiaryTypeID == nielsenPPMDiaryTypeID)
                    {
                        nielsenStation.ValidRecord = true;
                    }
                }


                //filter out the bad
                nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);


            }
            #endregion

            //if we are doing specific owner
            #region
            if (ownerOption != 1)
            {
                //initilalize stations
                for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];
                    nielsenStation.ValidRecord = false;
                }

                //now loop through the station tab options and find owner and owner groups
                for (int tabStationCounter = 0; tabStationCounter < tabStationList.Length; tabStationCounter++)
                {
                    TallyReportGroupStation tabStation = tabStationList[tabStationCounter];

                    //only check ones where we have owner
                    if (tabStation.OwnerID > 0)
                    {
                        for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                        {
                            NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];
                            if (nielsenStation.CMMOwner.OwnerID == tabStation.OwnerID)
                            {
                                nielsenStation.ValidRecord = true;
                            }
                        }
                    }

                    //check the owner groups
                    if (tabStation.TallyOwnerGroupID > 0)
                    {
                        CMM.TallyOwnerGroupOption[] ownerGroupOptionList = CMM.TallyOwnerGroupOption.List(tabStation.TallyOwnerGroupID);

                        for (int groupCounter = 0; groupCounter < ownerGroupOptionList.Length; groupCounter++)
                        {
                            TallyOwnerGroupOption ownerGroupOption = ownerGroupOptionList[groupCounter];

                            for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];
                                if (nielsenStation.CMMOwner.OwnerID == ownerGroupOption.OwnerID)
                                {
                                    nielsenStation.ValidRecord = true;
                                }
                            }
                        }
                    }
                }

                //filter out the bad
                nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);
            }

            #endregion

            //if we are doing specific station
            #region
            switch (stationOption)
            {
                case 1: //all
                    break;
                case 2:
                    #region
                    for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];
                        nielsenStation.ValidRecord = false;
                    }

                    for (int tabStationCounter = 0; tabStationCounter < tabStationList.Length; tabStationCounter++)
                    {
                        TallyReportGroupStation tabStation = tabStationList[tabStationCounter];

                        //only check ones where we have owner
                        if (tabStation.NielsenStationID > 0)
                        {
                            for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];

                                //if we have a match, then tag it.
                                if (nielsenStation.NielsenStationID == tabStation.NielsenStationID)
                                {
                                    nielsenStation.ValidRecord = true;
                                }
                            }
                        }

                        if (tabStation.TallyStationGroupID > 0)
                        {
                            CMM.TallyStationGroupOption[] groupOptionList = CMM.TallyStationGroupOption.List(tabStation.TallyStationGroupID);
                            for (int groupCounter = 0; groupCounter < groupOptionList.Length; groupCounter++)
                            {
                                TallyStationGroupOption groupOption = groupOptionList[groupCounter];

                                //specific stations
                                if (groupOption.StationGroupOptionType == 1)
                                {
                                    for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                                    {
                                        NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];

                                        //if we have a match, then tag it.
                                        if (nielsenStation.NielsenStationID == groupOption.NielsenStationID)
                                        {
                                            nielsenStation.ValidRecord = true;
                                        }
                                    }
                                }


                                //programming type
                                if (groupOption.StationGroupOptionType == 2)
                                {
                                    int iheartProgrammingTypeID = groupOption.IHeartMediaProgrammingTypeID;

                                    if (iheartProgrammingTypeID > 0)
                                    {

                                        NielsenStation[] programmingTypeStationLIst = NielsenStation.ListByIHeartProgrammingType(iheartProgrammingTypeID);
                                        for (int programmingCounter = 0; programmingCounter < programmingTypeStationLIst.Length; programmingCounter++)
                                        {
                                            CMM.NielsenStation nielsenStationCheck = programmingTypeStationLIst[programmingCounter];

                                            for (int stationCounter = 0; stationCounter < nielsenStationMasterList.Length; stationCounter++)
                                            {
                                                NielsenStation nielsenStation = nielsenStationMasterList[stationCounter];

                                                //if we have a match, then tag it.
                                                if (nielsenStation.NielsenStationID == nielsenStationCheck.NielsenStationID)
                                                {
                                                    nielsenStation.ValidRecord = true;
                                                }
                                            }
                                        }

                                    }
                                }

                            }

                        }
                    }

                    //filter out the bad
                    nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);
                    #endregion
                    break;
                case 3:
                case 4:
                case 5:
                    #region
                    //nned to reset ValidRecord
                    for (int counter = 0; counter < nielsenStationMasterList.Length; counter++)
                    {
                        NielsenStation nielsenStation = nielsenStationMasterList[counter];
                        nielsenStation.ValidRecord = false;
                    }

                    for (int counter = 0; counter < nielsenStationMasterList.Length; counter++)
                    {
                        NielsenStation nielsenStation = nielsenStationMasterList[counter];
                        CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);

                        if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            switch (cmmStation.IHeartProgrammingTypeID)
                            {
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_MUSIC:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_SPOKEN_WORD:
                                    if (stationOption == 3)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER:
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC:
                                    if (stationOption == 4)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;
                                case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM:
                                    if (stationOption == 5)
                                    {
                                        nielsenStation.ValidRecord = true;
                                    }
                                    break;


                            }


                        }

                    }

                    nielsenStationMasterList = Array.FindAll(nielsenStationMasterList, x => x.ValidRecord == true);
                    #endregion
                    break;
            }

            #endregion

            /*************************************************************************/
            //we have now marked all the Nielsen Markets that we want to work with
            //so filter them out
            /*************************************************************************/
            tallyReportGroup.NielsenMarketList = Array.FindAll(tallyReportGroup.NielsenMarketList, x => x.ValidRecord == true);

            /*************************************************************************/
            //return the finished Master Station List
            /*************************************************************************/
            return nielsenStationMasterList;
        }
        #endregion

        public static CMM.Format[] GetFormatListFromNielsenStationList(CMM.NielsenStation[] filteredNielsenStationList)
        {
            // List with duplicate elements.
            List<int> list = new List<int>();

            Format[] formatList = new Format[0];

            //loop through each station
            for (int stationCounter = 0; stationCounter < filteredNielsenStationList.Length; stationCounter++)
            {
                NielsenStation nielsenStation = filteredNielsenStationList[stationCounter];
                CMM.Format cmmFormat = nielsenStation.CMMFormat;

                //add the format to the list
                list.Add(cmmFormat.FormatID);
            }

            // no get the distinct list
            List<int> distinctList = list.Distinct().ToList();

            formatList = new Format[distinctList.Count];

            int formatCounter = 0;
            foreach (int formatID in distinctList)
            {
                for (int stationCounter = 0; stationCounter < filteredNielsenStationList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = filteredNielsenStationList[stationCounter];
                    if (nielsenStation.CMMFormat.FormatID == formatID)
                    {
                        formatList[formatCounter] = nielsenStation.CMMFormat;
                        formatCounter++;
                        break;
                    }
                }
            }

            //sort by format name
            Array.Sort(formatList, delegate (Format x, Format y) { return x.FormatName.CompareTo(y.FormatName); });

            return formatList;

        }
        public static NielsenMarket[] AvailableMarketList(int tallyReportGroupID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);
            TallyReport tallyReport = new TallyReport(tallyReportGroup.TallyReportID);
            CMM.Personnel personnel = new Personnel(tallyReport.PersonnelID);

            //get list of all Markets they have permissions to
            CMM.NielsenMarket[] nielsenMarketList = Connect.TallyMarketPermissionList(personnel);

            //set them to true
            for (int tallyMarketCounter = 0; tallyMarketCounter < nielsenMarketList.Length; tallyMarketCounter++)
            {
                NielsenMarket nielsenMarket = nielsenMarketList[tallyMarketCounter];
                nielsenMarket.ValidRecord = true;
            }

            for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
            {
                TallyReportGroupStation tabStation = tallyReportGroupStation[tabCounter];

                //loop thorugh each market
                if (tabStation.NielsenMarketID > 0)
                {
                    for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                    {
                        NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];
                        if (tabStation.NielsenMarketID == nielsenMarket.NielsenMarketID)
                        {
                            //nielsenMarket.ValidRecord = false;
                        }
                    }
                }

                //if it's part of a group 
                if (tabStation.TallyMarketGroupID > 0)
                {
                    TallyMarketGroup tallyMarketGroup = new TallyMarketGroup(tabStation.TallyMarketGroupID);
                    tallyMarketGroup.GetOptionList();

                    for (int optionCounter = 0; optionCounter < tallyMarketGroup.OptionList.Length; optionCounter++)
                    {
                        TallyMarketGroupOption marketOption = tallyMarketGroup.OptionList[optionCounter];

                        for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                        {
                            NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];
                            if (marketOption.NielsenMarketID == nielsenMarket.NielsenMarketID)
                            {
                                nielsenMarket.ValidRecord = false;
                            }
                        }
                    }
                }
            }

            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == true);

            return nielsenMarketList;

        }
        public static TallyMarketGroup[] AvailableMarketGroupList(int tallyReportGroupID, int personnelID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);

            CMM.TallyMarketGroup[] marketGroupList = TallyMarketGroup.ListGlobalAndPersonnel(personnelID);


            //now filter out current records
            for (int groupCounter = 0; groupCounter < marketGroupList.Length; groupCounter++)
            {
                TallyMarketGroup marketGroup = marketGroupList[groupCounter];
                marketGroup.ValidRecord = true;
                for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
                {
                    TallyReportGroupStation tabStation = tallyReportGroupStation[tabCounter];
                    if (tabStation.TallyMarketGroupID > 0)
                    {
                        if (tabStation.TallyMarketGroupID == marketGroup.TallyMarketGroupID)
                        {
                            marketGroup.ValidRecord = false;
                        }
                    }
                }

            }
            marketGroupList = Array.FindAll(marketGroupList, x => x.ValidRecord == true);

            return marketGroupList;

        }
        public static CMM.Format[] AvailableFormatList(int tallyReportGroupID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);

            //get a list of all the tally stations available
            CMM.NielsenStation[] filteredNielsenStationList = GetAvailableListBasedOnSettings(tallyReportGroup, tallyReportGroupStation, tallyReportGroup.MarketOption, 1, 1, 1, tallyReportGroup.NielsenPPMDiaryTypeID);


            CMM.Format[] formatList = GetFormatListFromNielsenStationList(filteredNielsenStationList);
            //now filter out current records
            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
            {
                Format format = formatList[formatCounter];
                format.ValidRecord = true;
                for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
                {
                    TallyReportGroupStation tabStation = tallyReportGroupStation[tabCounter];
                    if (tabStation.FormatID > 0)
                    {
                        if (tabStation.FormatID == format.FormatID)
                        {
                            format.ValidRecord = false;
                        }
                    }
                }

            }
            formatList = Array.FindAll(formatList, x => x.ValidRecord == true);


            return formatList;
        }
        public static CMM.Owner[] AvailableOwnerList(int tallyReportGroupID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);

            //get a list of all the tally stations available
            CMM.NielsenStation[] filteredNielsenStationList = GetAvailableListBasedOnSettings(tallyReportGroup, tallyReportGroupStation, tallyReportGroup.MarketOption, tallyReportGroup.FormatOption, 1, 1, 0);

            //get a list of all the owners based on the station list
            CMM.Owner[] ownerList = GetOwnerListFromnielsenStationList(filteredNielsenStationList);

            //initialize
            for (int ownerCounter = 0; ownerCounter < ownerList.Length; ownerCounter++)
            {
                Owner owner = ownerList[ownerCounter];
                owner.ValidRecord = true;
            }

            //filter out the owner groups
            for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
            {
                TallyReportGroupStation tabOwner = tallyReportGroupStation[tabCounter];

                if (tabOwner.TallyOwnerGroupID > 0)
                {
                    TallyOwnerGroupOption[] optionList = TallyOwnerGroupOption.List(tabOwner.TallyOwnerGroupID);

                    for (int optionCounter = 0; optionCounter < optionList.Length; optionCounter++)
                    {
                        TallyOwnerGroupOption groupOption = optionList[optionCounter];

                        for (int ownerCounter = 0; ownerCounter < ownerList.Length; ownerCounter++)
                        {
                            Owner owner = ownerList[ownerCounter];
                            if (groupOption.OwnerID == owner.OwnerID)
                            {
                                owner.ValidRecord = false;
                            }
                        }
                    }

                }
            }
            ownerList = Array.FindAll(ownerList, x => x.ValidRecord == true);


            for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
            {
                TallyReportGroupStation tabOwner = tallyReportGroupStation[tabCounter];

                if (tabOwner.OwnerID > 0)
                {
                    for (int ownerCounter = 0; ownerCounter < ownerList.Length; ownerCounter++)
                    {
                        Owner owner = ownerList[ownerCounter];
                        if (tabOwner.OwnerID == owner.OwnerID)
                        {
                            owner.ValidRecord = false;
                        }
                    }
                }


            }

            ownerList = Array.FindAll(ownerList, x => x.ValidRecord == true);

            return ownerList;
        }
        public static TallyOwnerGroup[] AvailableOwnerGroupList(int tallyReportGroupID, int personneLID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);

            CMM.TallyOwnerGroup[] ownerGroupList = TallyOwnerGroup.ListGlobalAndPersonnel(personneLID);


            //now filter out current records
            for (int groupCounter = 0; groupCounter < ownerGroupList.Length; groupCounter++)
            {
                TallyOwnerGroup ownerGroup = ownerGroupList[groupCounter];
                ownerGroup.ValidRecord = true;
                for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
                {
                    TallyReportGroupStation tabStation = tallyReportGroupStation[tabCounter];
                    if (tabStation.TallyOwnerGroupID > 0)
                    {
                        if (tabStation.TallyOwnerGroupID == ownerGroup.TallyOwnerGroupID)
                        {
                            ownerGroup.ValidRecord = false;
                        }
                    }
                }

            }
            ownerGroupList = Array.FindAll(ownerGroupList, x => x.ValidRecord == true);



            return ownerGroupList;

        }
        public static CMM.Owner[] GetOwnerListFromnielsenStationList(CMM.NielsenStation[] filteredNielsenStationList)
        {
            // List with duplicate elements.
            List<int> list = new List<int>();

            Owner[] ownerList = new Owner[0];

            //loop through each station
            for (int stationCounter = 0; stationCounter < filteredNielsenStationList.Length; stationCounter++)
            {
                NielsenStation nielsenStation = filteredNielsenStationList[stationCounter];
                CMM.Owner cmmOwnwer = nielsenStation.CMMOwner;

                //add the format to the list
                list.Add(cmmOwnwer.OwnerID);
            }

            // no get the distinct list
            List<int> distinctList = list.Distinct().ToList();

            ownerList = new Owner[distinctList.Count];

            int ownerCounter = 0;
            foreach (int ownerID in distinctList)
            {
                for (int stationCounter = 0; stationCounter < filteredNielsenStationList.Length; stationCounter++)
                {
                    NielsenStation nielsenStation = filteredNielsenStationList[stationCounter];
                    if (nielsenStation.CMMOwner.OwnerID == ownerID)
                    {
                        ownerList[ownerCounter] = nielsenStation.CMMOwner;
                        ownerCounter++;
                        break;
                    }
                }
            }

            //sort by format name
            Array.Sort(ownerList, delegate (Owner x, Owner y) { return x.OwnerName.CompareTo(y.OwnerName); });

            return ownerList;

        }
        public static CMM.NielsenStation[] AvailableStationList(int tallyReportGroupID)
        {
            //this is used on the connect side to show list of stations

            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStationList = TallyReportGroupStation.ListByTab(tallyReportGroupID);

            CMM.NielsenStation[] nielsenStationList = GetAvailableListBasedOnSettings(tallyReportGroup, tallyReportGroupStationList, tallyReportGroup.MarketOption, tallyReportGroup.FormatOption, tallyReportGroup.OwnerOption, 1, tallyReportGroup.NielsenPPMDiaryTypeID);


            //initialize to true
            NielsenStation.ResetValidRecord(nielsenStationList, true);

            //now loop through the llist of stations/groups and eliminate them from the list
            for (int tabCounter = 0; tabCounter < tallyReportGroupStationList.Length; tabCounter++)
            {
                TallyReportGroupStation tabStation = tallyReportGroupStationList[tabCounter];

                if (tabStation.NielsenStationID > 0)
                {
                    for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = nielsenStationList[stationCounter];
                        if (tabStation.NielsenStationID == nielsenStation.NielsenStationID)
                        {
                            nielsenStation.ValidRecord = false;
                        }
                    }
                }

                if (tabStation.TallyStationGroupID > 0)
                {
                    TallyStationGroupOption[] optionList = TallyStationGroupOption.List(tabStation.TallyStationGroupID);

                    for (int optionCounter = 0; optionCounter < optionList.Length; optionCounter++)
                    {
                        TallyStationGroupOption groupOption = optionList[optionCounter];

                        for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                        {
                            NielsenStation nielsenStation = nielsenStationList[stationCounter];
                            if (groupOption.NielsenStationID == nielsenStation.NielsenStationID)
                            {
                                nielsenStation.ValidRecord = false;
                            }
                        }
                    }

                }


            }

            //filter them out
            nielsenStationList = Array.FindAll(nielsenStationList, x => x.ValidRecord == true);

            ///return the list
            return nielsenStationList;
        }
        public static TallyStationGroup[] AvailableStationGroupList(int tallyReportGroupID, int personnelID)
        {
            //get reference to the report and the staiotn/market/format options
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReportGroupStation[] tallyReportGroupStation = TallyReportGroupStation.ListByTab(tallyReportGroupID);


            CMM.TallyStationGroup[] stationGroupList = TallyStationGroup.ListGlobalAndPersonnel(personnelID);


            //now filter out current records
            for (int groupCounter = 0; groupCounter < stationGroupList.Length; groupCounter++)
            {
                TallyStationGroup stationGroup = stationGroupList[groupCounter];
                stationGroup.ValidRecord = true;
                for (int tabCounter = 0; tabCounter < tallyReportGroupStation.Length; tabCounter++)
                {
                    TallyReportGroupStation tabStation = tallyReportGroupStation[tabCounter];
                    if (tabStation.TallyStationGroupID > 0)
                    {
                        if (tabStation.TallyStationGroupID == stationGroup.TallyStationGroupID)
                        {
                            stationGroup.ValidRecord = false;
                        }
                    }
                }

            }
            stationGroupList = Array.FindAll(stationGroupList, x => x.ValidRecord == true);

            return stationGroupList;

        }

        public string GetReportStatus()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(CMM.iHeartTrendsCustomReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();
           
            string reportStatus = "";

            //if it's a trend template report
            if (this.IHeartTrendReport)
            {
                reportStatus = cmmApp.GetHelpText(4771);
                return reportStatus;
            }

            //if there are issues with the report
            if (!this.ReportValidated)
            {
                reportStatus = cmmApp.GetHelpText(4772);
                return reportStatus;
            }

            //do it immediately
            if (this.ScheduleCreateNow)
            {
                reportStatus = cmmApp.GetHelpText(4773);
                return reportStatus;
            }

            //if there is a date
            if (this.ScheduleNewNielsenData)
            {
                string nextAvailableDate = this.NextAvailableDate();

                reportStatus = cmmApp.GetHelpText(4774, false, "[RUN_DATE]", nextAvailableDate);
                return reportStatus;
            }


            return reportStatus;
        }
        public static TallyReport[] ListByIHeartTrendReport()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReport[] list = null;
            int counter = 0;
            string localFunction = "TallyDataPull.List()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-list-by-iheartmedia-trend");
                dt = data.GetData(true, localFunction);
                list = new TallyReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReport();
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
        public static TallyReport[] ListAllReports()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReport[] list = null;
            int counter = 0;
            string localFunction = "TallyDataPull.ListAllReports()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-list-all");
                dt = data.GetData(true, localFunction);
                list = new TallyReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReport();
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
        public void UpdateProcessingLog(string message, bool writeToConsole = true)
        {
            this.CurrentProcessingStep++;


            string newMessage = "Step " + this.CurrentProcessingStep + " of " + this.MaxProcessingSteps + ": " + message;

            newMessage = Functions.cmm_datetime(Functions.Now(), true) + ": " + newMessage;

            newMessage += "<br>";
            newMessage += this.CurrentProcessingLog;

            this.Update("CurrentProcessingLog", newMessage);

            //only update activity if it's a TRENDS Report
            if ((this.IHeartTrendReportMarketID > 0) && (this.IHeartTrendReport))
            {
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(this.IHeartTrendReportMarketID);
                nielsenMarket.Update("LastTrendReportActivity", "getdate()");
            }
        }

        /*******************************************************************************************************/


        /*******************************************************************************************************/
        public static CMM.Market[] ListOfAvailableMarkets()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Market[] list = null;
            int counter = 0;
            string localFunction = "TallyDataPull.ListOfAvailableMarkets()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-market-list");
                dt = data.GetData(true, localFunction);
                list = new CMM.Market[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Market();
                    list[counter].LoadRecord(row);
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
        public static TallyBook[] ListOfAvailableBooksByMarket(int cmmMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyBook[] list = null;
            int counter = 0;
            string localFunction = "TallyDataPull.ListOfAvailableBooksByMarket()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-book-list");
                data.AddParam("@CMMMarketID", cmmMarketID);
                dt = data.GetData(true, localFunction);
                list = new TallyBook[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyBook();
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
        /*******************************************************************************************************/


        /*******************************************************************************************************/
        /*******************************************************************************************************/
        //for final downloading
        /*******************************************************************************************************/
        /*******************************************************************************************************/
        #region
        public void GetFolderPath()
        {
            /*create teh folder/file structure for the report*/
            string folderPath = "";

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp();

            if (this.IHeartTrendReport)
            {
                cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendReports.CriticalMassMediaAppID);

                if (this.TallyReportID == IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID)
                {
                    //get the connect/trends folder
                    folderPath = GlobalSettings.GetValue(460);
                    Functions.DirectoryCreate(folderPath);
                }
                else
                {
                    //get the connect/trends folder
                    folderPath = GlobalSettings.GetValue(399);

                    folderPath += this.IHeartTrendReportMarketID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += Functions.DateTimeStamp(true) + "\\";
                    Functions.DirectoryCreate(folderPath);
                }
            }
            else
            {
                cmmApp = new CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);

                folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += this.TallyReportID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += Functions.DateTimeStamp(true) + "\\";
                Functions.DirectoryCreate(folderPath);
            }


            this.FolderName = folderPath;
        }
        public string GetZipFolderPath()
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp();

            /*create teh folder/file structure for the report*/
            string folderPath = "";


            if (this.IHeartTrendReport)
            {
                cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendReports.CriticalMassMediaAppID);

                folderPath = GlobalSettings.GetValue(399);
                Functions.DirectoryCreate(folderPath);

                folderPath += this.IHeartTrendReportMarketID + "\\";
                Functions.DirectoryCreate(folderPath);

            }
            else
            {
                cmmApp = new CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);

                folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += this.TallyReportID + "\\";
                Functions.DirectoryCreate(folderPath);
            }

            return folderPath;
        }
        public void GetFullPath(string groupName, string marketName, bool includeReportName = true)
        {
            try
            {
                string fileName = "";

                if (includeReportName)
                {
                    if (!string.IsNullOrEmpty(groupName))
                    {
                        fileName = this.ReportName + "_" + groupName;
                    }

                    if (!string.IsNullOrEmpty(marketName))
                    {
                        fileName += "_" + marketName;
                    }

                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = this.ReportName;
                    }

                }
                else
                {
                    fileName = groupName;
                }


                //do some more cleaning
                fileName = Functions.cmm_replace(fileName, "/", " ");

                fileName += ".xlsx";

                this.FileName = fileName;
                this.FullFilePath = this.FolderName + this.FileName;
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the folder structure";
            }


        }
        public string DownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON)
        {
            string link = "";

            if ((this.PersonnelFileDownloadID > 0) && (this.ReportStatus == CMM.ReportStatus.REPORT_STATUS_DOWNLOAD))
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, "Download Report", this.PersonnelID);

            }

            return link;
        }

        public void SendReportEmail()
        {
            string disclaimerText = GlobalSettings.GetValue(323);

            //build the new email
            Email email = null;
            email = new CMM.Email(Email.CONNECT, 197); 

            //and who to send it to
            Personnel personnel = new Personnel(this.PersonnelID);
            email.To = personnel.Email;

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[DISCLAIMER]", disclaimerText);
            
            //get the download log
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report", this.PersonnelID));
            email.CriticalMassMediaAppID = TallyReport.CriticalMassMediaAppID;

            email.Send();
        }
        #endregion
        /*******************************************************************************************************/
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class TallySortBy
        {
            public const int SORT_BY_NONE = 1;
            public const int SORT_BY_BOOK = 2;
            public const int SORT_BY_STATION = 4;
            public const int SORT_BY_MARKET = 5;
            public const int SORT_BY_FORMAT = 6;
            public const int SORT_BY_OWNER = 7;
            public const int SORT_BY_OWNER_IHEART_FIRST = 8;
            public const int SORT_BY_DAYPART = 9;
            public const int SORT_BY_ESTIMATE = 11;
            public const int SORT_BY_DEMO = 12;

            //book Options
            public const int SORT_BY_BOOK_VALUE = 1;
            public const int SORT_BY_BOOK_AVG = 2;
            public const int SORT_BY_BOOK_DIFF_PERC = 3;
            public const int SORT_BY_BOOK_DIFF_VALUE = 4;
            public const int SORT_BY_SUMMARY_VALUE = 5;

            //dion search for SORT_BY_BOOK_NONE

            public int TallyReportSortByID = 0;
            public string SortByName = "None";
            public int ShowOrder = 0;

            public TallySortBy()
            {

            }

            public TallySortBy(int tallyReportSortByID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "TallySortBy(int)";

                try
                {
                    data.StoredProcedure = "TallyReportSortBy_Process";
                    data.AddParam("@Type", "tally-report-sortby-information");
                    data.AddParam("@TallyReportSortByID", tallyReportSortByID);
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
                    log.AddNote("tallyReportSortByID", tallyReportSortByID);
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
                string localFunction = "TallySortBy.LoadRecord(" + function + ")";

                try
                {
                    this.TallyReportSortByID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportSortByID", localFunction));
                    this.SortByName = DatabaseConnect.DataRowField(row, "SortByName", localFunction);
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static TallySortBy[] List()
            {
                string localFunction = "TallySortBy.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                TallySortBy[] list = null;

                try
                {

                    data.StoredProcedure = "TallyReportSortBy_Process";
                    data.AddParam("@Type", "tally-report-sortby-list");
                    dt = data.GetData(true, localFunction);
                    list = new TallySortBy[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new TallySortBy();
                        list[rowCounter].LoadRecord(row, localFunction);
                        rowCounter++;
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

                return list;
            }
            public static string GetSortByName(int sortByTypeID)
            {
                TallyReport.TallySortBy sortBy = new TallySortBy(sortByTypeID);

                if (sortBy.TallyReportSortByID == 0)
                {
                    return "None";
                }
                else
                {
                    return sortBy.SortByName;
                }


            }
            public bool ShowOption(TallyReportGroup reportGroup, int optionNumber)
            {
                bool showOption = true;

                switch (this.TallyReportSortByID)
                {
                    case TallyReport.TallySortBy.SORT_BY_OWNER:
                        #region
                        if (reportGroup.OwnerOption != 1)
                        {
                            CMM.TallyReportGroupStation[] selectedOwnerList = CMM.TallyReportGroupStation.OwnerListByTab(reportGroup.TallyReportGroupID);
                            if (selectedOwnerList.Length <= 1)
                            {
                                showOption = false;
                            }
                        }

                        if (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER)
                        {
                            showOption = false;
                        }

                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_FORMAT:
                        #region
                        if (reportGroup.FormatOption != 1)
                        {
                            CMM.TallyReportGroupStation[] selectedFormatList = CMM.TallyReportGroupStation.FormatListByTab(reportGroup.TallyReportGroupID);
                            if (selectedFormatList.Length <= 1)
                            {
                                showOption = false;
                            }
                        }

                        if ((reportGroup.FormatSeperateFile) || (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT))

                        {
                            showOption = false;
                        }
                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_MARKET:
                        #region
                        if (reportGroup.MarketOption != 1)
                        {
                            CMM.TallyReportGroupStation[] selectedMarketList = CMM.TallyReportGroupStation.MarketListByTab(reportGroup.TallyReportGroupID);
                            if (selectedMarketList.Length <= 1)
                            {
                                showOption = false;
                            }
                        }

                        if ((reportGroup.MarketSeperateFile) || (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_MARKET))
                        {
                            showOption = false;
                        }
                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_STATION:
                        #region
                        if (reportGroup.StationOption != 1)
                        {
                            CMM.TallyReportGroupStation[] selectedStationList = CMM.TallyReportGroupStation.StationListByTab(reportGroup.TallyReportGroupID);
                            if (selectedStationList.Length <= 1)
                            {
                                showOption = false;
                            }
                        }

                        if (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE)
                        {
                            showOption = false;
                        }
                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_DAYPART:
                        #region
                        CMM.TallyReportGroupDayPart[] dayPartList = CMM.TallyReportGroupDayPart.ListByTab(reportGroup.TallyReportGroupID);
                        if (dayPartList.Length == 1)
                        {
                            showOption = false;
                        }
                        if (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DAYPART)
                        {
                            showOption = false;
                        }
                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_DEMO:
                        #region
                        CMM.TallyReportGroupDemo[] selectedDemoList = CMM.TallyReportGroupDemo.ListByTab(reportGroup.TallyReportGroupID);
                        if (selectedDemoList.Length == 1)
                        {
                            showOption = false;
                        }

                        if (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DEMO)
                        {
                            showOption = false;

                        }
                        break;
                    #endregion
                    case TallyReport.TallySortBy.SORT_BY_ESTIMATE:
                        #region
                        CMM.TallyReportGroupEstimate[] estimateList = CMM.TallyReportGroupEstimate.ListByTab(reportGroup.TallyReportGroupID);
                        if (estimateList.Length == 1)
                        {
                            showOption = false;
                        }
                        if (reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE)
                        {
                            showOption = false;
                        }
                        break;
                    #endregion

                    case TallyReport.TallySortBy.SORT_BY_BOOK:
                        break;
                }

                if (!showOption)
                {
                    switch (optionNumber)
                    {
                        case 1:
                            if (reportGroup.SortByOption1 == this.TallyReportSortByID)
                            {
                                reportGroup.Update("SortByOption1", TallyReport.TallySortBy.SORT_BY_NONE);
                            }
                            break;
                        case 2:
                            if (reportGroup.SortByOption2 == this.TallyReportSortByID)
                            {
                                reportGroup.Update("SortByOption2", TallyReport.TallySortBy.SORT_BY_NONE);
                            }
                            break;
                    }
                }
                return showOption;
            }
        }

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class GenerateReport
        {
            /*************************************************************************************/
            //CREATE
            /*************************************************************************************/
            #region
            public static void Create(int tallyReportID, bool turnOffIheartReport = false, int tallyReportGroupID = 0, int nielsenMarketID = 0)
            {
                TallyReport tallyReport = new TallyReport(tallyReportID);
                tallyReport.IHeartTrendReportMarketID = nielsenMarketID;
                if (turnOffIheartReport)
                {
                    tallyReport.IHeartTrendReport = false;
                    tallyReport.IHeartTrendReportMarketID = 0;
                }
                Create(tallyReport, tallyReportGroupID);
            }
            public static void Create(TallyReport tallyReport, int tallyReportGroupID = 0, bool isFullBook = false)
            {
                /*****************************************************************************/
                //variables 
                /*****************************************************************************/
                bool fullBook = false;
                CMM.NielsenMarket nielsenMarket = new NielsenMarket();
                string writeProcessStatus = "";

                /*****************************************************************************/
                //blank out the processing log
                /*****************************************************************************/
                tallyReport.Update("CurrentProcessingLog", "");

                /*****************************************************************************/
                //If it's a trend report, make sure it's valid Market
                /*****************************************************************************/
                #region
                if (tallyReport.IHeartTrendReport)
                {
                    switch (tallyReport.TallyReportID)
                    {
                        case CMM.IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID:
                            tallyReport.ZipFilesOnCompletion = false;
                            break;
                        case CMM.IHeartTrendReports.TALLY_IHEART_TREND_REPORT_ID:
                            #region

                            /*****************************************************************************/
                            //Make sure we have a Market ID
                            /*****************************************************************************/
                            if (tallyReport.IHeartTrendReportMarketID == 0)
                            {
                                tallyReport.ProcessSuccess = false;
                                tallyReport.UpdateProcessingLog("Error: No Nielsen Market ID");
                                return;
                            }

                            /*****************************************************************************/
                            //Let's Get The NielsenMarket and validate to process
                            /*****************************************************************************/
                            nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);

                            //bool validationSuccess = CMM.IHeartTrendReports.Validate.ValidateReportBeforeProcessing(nielsenMarket, isFullBook);
                            bool validationSuccess = true;
                            if (tallyReport.IHeartTrendReportNielsenCalendarID > 0)
                            {
                                validationSuccess = true;
                            }
                            if (!validationSuccess)
                            {
                                tallyReport.ProcessSuccess = false;
                                tallyReport.UpdateProcessingLog("Error: Didn't Pass Validation");
                                return;
                            }
                            #endregion
                            break;
                        default:
                            /*****************************************************************************/
                            //Let's Get The NielsenMarket and validate to process
                            /*****************************************************************************/
                            nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);

                            break;
                    }
                }
                #endregion

                /*****************************************************************************/
                //Otherwise we are good to start, so write to the processing log
                /*****************************************************************************/
                tallyReport.UpdateProcessingLog("Report Creation Started");

                /*****************************************************************************/
                //load any groups for this report, if we are asking to do a certain
                //Group then filter it out
                /*****************************************************************************/
                #region
                tallyReport.GroupList = TallyReportGroup.ListByReport(tallyReport.TallyReportID);
                if (tallyReportGroupID > 0)
                {
                    tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID == tallyReportGroupID);
                }
                #endregion

                /*****************************************************************************/
                //decide if it's a FULL BOOK
                /*****************************************************************************/
                #region
                if (tallyReport.IHeartTrendReport)
                {
                    fullBook = tallyReport.IHeartTrendReportIsFullBook;

                    if (!fullBook)
                    {
                        //see if the last set of data we have is full book
                        CMM.NielsenCalendar lastCalendarData = CMM.TallyBookData.MostRecentCalendarByMarket(tallyReport.IHeartTrendReportMarketID);
                        if (lastCalendarData.BookWeek == 99)
                        {
                            tallyReport.IHeartTrendReportIsFullBook = true;
                            tallyReport.IHeartTrendReportNielsenCalendarID = lastCalendarData.NielsenCalendarID;
                        }
                    }

                }
                else
                {

                    fullBook = NielsenCalendar.IsFullBook();
                }



                /*****************************************************************************/
                //if it's weekly, then we don't want to do the OWNER report or the QUARTER REPORT
                /*****************************************************************************/
                //dionx
                if ((!fullBook) && (tallyReport.TallyReportID == IHeartTrendReports.TALLY_IHEART_TREND_REPORT_ID))
                {
                    tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID != IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID);
                    tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID != IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID);

                                
                }
                else
                {
                    switch (nielsenMarket.NielsenPPMDiaryTypeID)
                    {
                        case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                            //do nothing
                            break;
                        default:
                            tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID != IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID);
                            
                            break;
                    }
                }

                
                #endregion

                /*****************************************************************************/
                //process each group
                /*****************************************************************************/
                #region
                tallyReport.UpdateProcessingLog("Begin Group Building");
                for (int groupCounter = 0; groupCounter < tallyReport.GroupList.Length; groupCounter++)
                {
                    /*****************************************************************************/
                    //Update Processing Log
                    /*****************************************************************************/
                    tallyReport.UpdateProcessingLog("-- Begin Group " + (groupCounter + 1) + " of " + tallyReport.GroupList.Length);

                    /*****************************************************************************/
                    //Get Refereence to the Group
                    /*****************************************************************************/
                    TallyReportGroup reportGroup = tallyReport.GroupList[groupCounter];

                    /*****************************************************************************/
                    //Get Refereence to the Market For this group
                    /*****************************************************************************/
                    NielsenMarket groupNielsenMarket = new NielsenMarket();
                    if (tallyReport.IHeartTrendReport)
                    {
                        groupNielsenMarket = new CMM.NielsenMarket(nielsenMarket.NielsenMarketID);
                    }
                    else
                    {
                        groupNielsenMarket = new CMM.NielsenMarket(reportGroup.GetNielsenMarketID());
                    }

                    //dionx
                    reportGroup.IncludePUMM = true;
                    reportGroup.IncludePUMMPercentage = true;

                    /*****************************************************************************/
                    //Check to see if we want to kill the process, if so break from the look
                    /*****************************************************************************/
                    #region
                    tallyReport.CheckKillReportStatus();
                    if (!tallyReport.ProcessSuccess)
                    {
                        break;
                    }
                    #endregion

                    /*****************************************************************************/
                    //Load all the GROUP Specific Lists
                    /*****************************************************************************/
                    #region
                    reportGroup.EstimateDefinitionList = TallyEstimateDefinition.List();
                    reportGroup.ColumnList = TallyReportGroupColumn.ListByGroup(reportGroup.TallyReportGroupID);
                    reportGroup.DayPartList = TallyReportGroupDayPart.ListByTab(reportGroup.TallyReportGroupID);
                    reportGroup.EstimateList = TallyReportGroupEstimate.ListByTab(reportGroup.TallyReportGroupID);
                    reportGroup.DemoList = TallyReportGroupDemo.ListByTab(reportGroup.TallyReportGroupID);
                    reportGroup.StationList = TallyReportGroupStation.ListByTab(reportGroup.TallyReportGroupID);
                    reportGroup.BookDataList = TallyReportGroupBook.ListByTab(reportGroup.TallyReportGroupID);
                    reportGroup.ChartList = TallyReportGroupChart.ListByGroup(reportGroup.TallyReportGroupID);
                    reportGroup.NielsenMarketList = NielsenMarket.List();
                    reportGroup.NielsenMarketList = CMM.NielsenMarket.ResetValidRecord(reportGroup.NielsenMarketList, false);

                    switch (tallyReport.TallyReportID)
                    {
                        case CMM.IHeartTrendReports.TALLY_IHEART_TREND_REPORT_ID:
                        case CMM.IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID:
                        default:
                            nielsenMarket = groupNielsenMarket;
                            break;
                    }
                    #endregion

                    /*****************************************************************************/
                    //If it's NOT PPM, then we want to remove Estimates/Demos that aren't available
                    /*****************************************************************************/
                    if ((groupNielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM) && (tallyReport.TallyReportID != IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID))
                    {
                        /*****************************************************************************/
                        //Estimate
                        /*****************************************************************************/
                        for (int counter = 0; counter < reportGroup.EstimateList.Length; counter++)
                        {
                            CMM.TallyReportGroupEstimate reportGroupEstimate = reportGroup.EstimateList[counter];
                            reportGroupEstimate.ValidRecord = false;

                            CMM.TallyEstimateDefinition tallyEstimateDefinition = new CMM.TallyEstimateDefinition(reportGroupEstimate.TallyEstimateDefinitionID);
                            if (tallyEstimateDefinition.Diary)
                            {
                                reportGroupEstimate.ValidRecord = true;

                            }


                        }
                        reportGroup.EstimateList = Array.FindAll(reportGroup.EstimateList, x => x.ValidRecord);

                        /*****************************************************************************/
                        //Demo
                        /*****************************************************************************/
                        for (int counter = 0; counter < reportGroup.DemoList.Length; counter++)
                        {
                            CMM.TallyReportGroupDemo reportGroupDemo = reportGroup.DemoList[counter];
                            reportGroupDemo.ValidRecord = false;

                            CMM.TallyDemoStandard demoStandard = new CMM.TallyDemoStandard(reportGroupDemo.TallyDemoStandardID);
                            if (demoStandard.AllowDiary)
                            {
                                reportGroupDemo.ValidRecord = true;

                            }

                            //dionx
                            reportGroupDemo.ValidRecord = true;

                        }
                        reportGroup.DemoList = Array.FindAll(reportGroup.DemoList, x => x.ValidRecord);

                        /*****************************************************************************/
                        //Remove Weeklies and track the new SORT to use
                        /*****************************************************************************/
                        int initialReportGroupBookID = 0;
                        for (int counter = 0; counter < reportGroup.BookDataList.Length; counter++)
                        {
                            CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[counter];
                            reportGroupBook.ValidRecord = true;

                            if (reportGroupBook.WeeklyDataOption != TallyReportGroupBook.WEEKLY_DATA_OPTION_NONE)
                            {
                                reportGroupBook.ValidRecord = false;
                            }
                            else
                            {
                                //get the first option of Last Year Book
                                if (reportGroupBook.GroupTypeID == TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS)
                                {
                                    if (initialReportGroupBookID == 0)
                                    {
                                        initialReportGroupBookID = reportGroupBook.TallyReportGroupBookID;
                                    }
                                }
                            }
                        }
                        reportGroup.BookDataList = Array.FindAll(reportGroup.BookDataList, x => x.ValidRecord);

                        /*****************************************************************************/
                        //Update The SORT option
                        /*****************************************************************************/
                        switch (reportGroup.TallyReportGroupID)
                        {
                            case CMM.IHeartTrendReports.TALLY_CUME_DAYPART_REPORT_GROUP_ID:
                            case CMM.IHeartTrendReports.TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID:
                            case CMM.IHeartTrendReports.TALLY_DAYPART_DEMO_REPORT_GROUP_ID:
                            case CMM.IHeartTrendReports.TALLY_RANKER_SHARE_REPORT_GROUP_ID:
                            case CMM.IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID:
                                if (initialReportGroupBookID > 0)
                                {
                                    reportGroup.SortByTallyReportGroupBookID = initialReportGroupBookID;
                                }

                                //and make sure the group is update
                                CMM.TallyReportGroup.MarketSingleAdd(reportGroup.TallyReportGroupID, tallyReport.IHeartTrendReportMarketID);
                                break;
                            case CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID:
                                //and make sure the group is update
                                CMM.TallyReportGroup.MarketSingleAdd(reportGroup.TallyReportGroupID, tallyReport.IHeartTrendReportMarketID);
                                break;
                            case CMM.IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID:
                                //and make sure the group is update
                                CMM.TallyReportGroup.MarketSingleAdd(reportGroup.TallyReportGroupID, tallyReport.IHeartTrendReportMarketID);
                                break;
                        }

                    }

                    //for not full books, get rid of QUARTERS BOOK OPTION
                    if (tallyReport.IHeartTrendReport)
                    {
                        if ((!fullBook) && (tallyReport.TallyReportID == IHeartTrendReports.TALLY_IHEART_TREND_REPORT_ID))
                        {
                            for (int counter = 0; counter < tallyReport.GroupList.Length; counter++)
                            {
                                CMM.TallyReportGroup tallyReportGroup = tallyReport.GroupList[groupCounter];
                                tallyReportGroup.BookDataList = Array.FindAll(tallyReportGroup.BookDataList, x => x.GroupTypeID != CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS);
                            }
                        }
                        else
                        {
                            switch (nielsenMarket.NielsenPPMDiaryTypeID)
                            {
                                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                    //do nothing
                                    break;
                                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                                    tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID != IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID);
                                    for (int counter = 0; counter < tallyReport.GroupList.Length; counter++)
                                    {
                                        CMM.TallyReportGroup tallyReportGroup = tallyReport.GroupList[groupCounter];
                                        tallyReportGroup.BookDataList = Array.FindAll(tallyReportGroup.BookDataList, x => x.GroupTypeID != CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS);
                                    }
                                    break;
                                default:
                                    tallyReport.GroupList = Array.FindAll(tallyReport.GroupList, x => x.TallyReportGroupID != IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID);

                                    break;
                            }
                        }
                    }



                    /*****************************************************************************/
                    //Based on Report Group and Full Book, set the Sort Options
                    /*****************************************************************************/
                    #region
                    CMM.TallyReportGroupStation addMarketRecord = null;
                    switch (reportGroup.TallyReportGroupID)
                    {
                        case IHeartTrendReports.TALLY_DAYPART_DEMO_REPORT_GROUP_ID:  //dEMO
                        case IHeartTrendReports.TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID:  //Ranker Cume
                            #region
                            if (fullBook)
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_VALUE;
                            }
                            else
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_AVG;
                            }
                            reportGroup.Update("SortByScoreType", reportGroup.SortByScoreType);

                            //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            break;
                        #endregion
                        case IHeartTrendReports.TALLY_CUME_DAYPART_REPORT_GROUP_ID: //cume
                            #region
                            reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_VALUE;
                            reportGroup.Update("SortByScoreType", reportGroup.SortByScoreType);

                            //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();
                            break;
                        #endregion
                        case IHeartTrendReports.TALLY_RANKER_SHARE_REPORT_GROUP_ID://ranker share
                            #region
                            if (fullBook)
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_VALUE;
                            }
                            else
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_AVG;
                            }
                            reportGroup.Update("SortByScoreType", reportGroup.SortByScoreType);

                            //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();
                            break;
                        #endregion
                        case IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID: //Owner
                                                                             //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            break; //is sorted by summary
                        case IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID: //Quarter
                                                                               //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            break; //is sorted by summary
                        case IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID://news talk
                            #region
                            if (fullBook)
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_VALUE;
                            }
                            else
                            {
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_AVG;
                            }
                            reportGroup.Update("SortByScoreType", reportGroup.SortByScoreType);

                            //change the market
                            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);
                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.FormatID = 16;  //news
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            addMarketRecord = new TallyReportGroupStation();
                            addMarketRecord.FormatID = 17;  //news/talk
                            addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                            addMarketRecord.Add();

                            break;
                        #endregion
                        case IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_GROUP_ID: //format rollup
                            if (fullBook)
                            {

                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];
                                    reportGroupBook.ShowAverageGroupByMarketRank = false;
                                    reportGroupBook.ShowAverageGroupByReportRank = false;
                                    reportGroupBook.ShowBookAverage = false;
                                }

                                reportGroup.SortByOption2 = TallyReport.TallySortBy.SORT_BY_BOOK;
                                reportGroup.SortByScoreType = TallyReport.TallySortBy.SORT_BY_BOOK_VALUE;
                            }

                            break;
                        default: //Standard
                            break;
                    }
                    #endregion

                    /*****************************************************************************/
                    //make sure we don't have grouping for the same thing we are creating seperate tabs for
                    /*****************************************************************************/
                    #region
                    if (((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_MARKET) || (reportGroup.MarketSeperateFile)) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_MARKET))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if (((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT) || (reportGroup.FormatSeperateFile)) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_FORMAT))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_OWNER))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_OWNER_IHEART))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_STATION) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_STATION))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DEMO) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_DEMO))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_ESTIMATE))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DAYPART) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_DAYPART))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }
                    #endregion

                    /*****************************************************************************/
                    //If we have grouping for an option that we only have one of, then turn it off
                    /*****************************************************************************/
                    #region
                    if ((reportGroup.FormatOption == 2) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_FORMAT))
                    {
                        CMM.TallyReportGroupStation[] filterFormatGroup = Array.FindAll(reportGroup.StationList, x => x.FormatID > 0);
                        if (filterFormatGroup.Length < 2)
                        {
                            reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                            reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                        }
                    }

                    if ((reportGroup.OwnerOption == 2) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_OWNER))
                    {
                        CMM.TallyReportGroupStation[] filterOwnerGroup = Array.FindAll(reportGroup.StationList, x => x.OwnerID > 0);
                        if (filterOwnerGroup.Length < 2)
                        {
                            reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                            reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                        }
                    }

                    if ((reportGroup.OwnerOption == 2) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_OWNER_IHEART))
                    {
                        CMM.TallyReportGroupStation[] filterOwnerGroup = Array.FindAll(reportGroup.StationList, x => x.OwnerID > 0);
                        if (filterOwnerGroup.Length < 2)
                        {
                            reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                            reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                        }
                    }

                    if ((reportGroup.StationOption == 2) && (reportGroup.GroupByOption == TallyReport.GROUP_BY_STATION))
                    {
                        CMM.TallyReportGroupStation[] filterStationGroup = Array.FindAll(reportGroup.StationList, x => x.NielsenStationID > 0);
                        if (filterStationGroup.Length < 2)
                        {
                            reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                            reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                        }
                    }

                    if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_DEMO) && (reportGroup.DemoList.Length == 1))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_DAYPART) && (reportGroup.DayPartList.Length == 1))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }

                    if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_ESTIMATE) && (reportGroup.EstimateList.Length == 1))
                    {
                        reportGroup.GroupByOption = TallyReport.GROUP_BY_NONE;
                        reportGroup.Update("GroupByOption", reportGroup.GroupByOption);
                    }
                    #endregion

                    /*****************************************************************************/
                    //Make sure we dont' have the same sorts (unlesss both are none)
                    /*****************************************************************************/
                    #region
                    if (reportGroup.SortByOption1 != TallyReport.GROUP_BY_NONE)
                    {
                        if (reportGroup.SortByOption1 == reportGroup.SortByOption2)
                        {
                            reportGroup.SortByOption2 = TallyReport.GROUP_BY_NONE;
                            reportGroup.Update("SortByOption2", reportGroup.SortByOption2);
                        }
                    }

                    if ((reportGroup.SortByOption1 == TallyReport.GROUP_BY_NONE) && (reportGroup.SortByOption2 != TallyReport.GROUP_BY_NONE))
                    {
                        reportGroup.SortByOption1 = reportGroup.SortByOption2;
                        reportGroup.SortByOption2 = TallyReport.GROUP_BY_NONE;

                        reportGroup.Update("SortByOption1", reportGroup.SortByOption1);
                        reportGroup.Update("SortByOption2", reportGroup.SortByOption2);
                    }
                    #endregion

                    /*****************************************************************************/
                    //build the tab day part definitions
                    /*****************************************************************************/
                    #region
                    tallyReport.UpdateProcessingLog("Building Definitions");
                    CMM.TallyReportGroupDayPart.BuildDefinitions(reportGroup.DayPartList);
                    #endregion

                    /*****************************************************************************/
                    //get the final market list and station (Tally) list
                    /*****************************************************************************/
                    #region
                    tallyReport.UpdateProcessingLog("Build Station List");
                    BuildStationMarketList(tallyReport, reportGroup);
                    #endregion

                    /*****************************************************************************/
                    //if it's a Market Trend Report, then we want to update the Market Log
                    //so we know where we stand, and check to figure out what demos to user (Hisp)
                    /*****************************************************************************/
                    if (tallyReport.IHeartTrendReport)
                    {
                        if (tallyReport.TallyReportID != IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID)
                        {
                            /*****************************************************************************/
                            //Check to see if we want to kill the process, if so break out
                            /*****************************************************************************/
                            #region
                            tallyReport.CheckKillReportStatus();
                            if (!tallyReport.ProcessSuccess)
                            {
                                break;
                            }
                            #endregion

                            /*****************************************************************************/
                            //if a market doesn't have Hispanic, then we want to remove those demos from
                            //the report to be built
                            ////6.18.25
                            /*****************************************************************************/
                            if (!nielsenMarket.HasHispanicInTally)
                            {
                                for (int demoCounter = 0; demoCounter < reportGroup.DemoList.Length; demoCounter++)
                                {
                                    TallyReportGroupDemo reportGroupDemo = reportGroup.DemoList[demoCounter];
                                    reportGroupDemo.ValidRecord = true;

                                    TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(reportGroupDemo.TallyDemoStandardID);
                                    if (tallyDemoStandard.HasHispanic)
                                    {
                                        reportGroupDemo.ValidRecord = false;

                                    }
                                }
                                reportGroup.DemoList = Array.FindAll(reportGroup.DemoList, x => x.ValidRecord);

                            }
                        }
                    }

                    /*****************************************************************************/
                    //now that we have narrowed down the books that we need 
                    //let's assign the books to the dat
                    /*****************************************************************************/
                    tallyReport.UpdateProcessingLog("Assign Calendars To Use");
                    AssignCalendarsToDataSets(tallyReport, reportGroup);

                }

                /*****************************************************************************/
                //Only continue if there's not a bproblem
                /*****************************************************************************/
                if (tallyReport.ProcessSuccess)
                {
                    /*****************************************************************************/
                    //load the data for all the groups
                    /*****************************************************************************/
                    LoadBookData(tallyReport);

                    /*****************************************************************************/
                    //loop through each group and expand the data and such
                    /*****************************************************************************/
                    //load through
                    nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);
                    writeProcessStatus = nielsenMarket.TrendReportStatus;
                    for (int groupCounter = 0; groupCounter < tallyReport.GroupList.Length; groupCounter++)
                    {
                        /*****************************************************************************/
                        //Get Refereence to the Group
                        /*****************************************************************************/
                        TallyReportGroup reportGroup = tallyReport.GroupList[groupCounter];

                        string dateNow = DateTime.Now.ToString();
                        if ((tallyReport.IHeartTrendReport) && (tallyReport.FormatRollupApp.CriticalMassMediaAppID == 0))
                        {
                            writeProcessStatus = dateNow + " | Expanding Data Group #" + (groupCounter + 1) + " of " + tallyReport.GroupList.Length + " | " + reportGroup.TabName + System.Environment.NewLine + writeProcessStatus;
                            nielsenMarket.Update("TrendReportStatus", writeProcessStatus);
                        }
                        if (tallyReport.FormatRollupApp.CriticalMassMediaAppID > 0)
                        {
                            tallyReport.FormatRollupApp.AppendProcessingMessage = dateNow + " | Exanding Data Group #" + (groupCounter + 1) + " of " + tallyReport.GroupList.Length + " | " + reportGroup.TabName;
                            tallyReport.FormatRollupApp.AppendProcessingLog();

                        }
                        /*****************************************************************************/
                        //now that we have all the data, we want to expand it into one big array
                        /*****************************************************************************/
                        #region
                        tallyReport.UpdateProcessingLog("Expanding the Data");
                        Console.WriteLine("Expanding Data: #" + (groupCounter + 1) + " of " + tallyReport.GroupList.Length);
                        TallyReportData.ExpandData(tallyReport, reportGroup);
                        #endregion

                        /*****************************************************************************/
                        //If we want to remove songs that aren't analysis station
                        /*****************************************************************************/
                        if (reportGroup.HideRemoveFromAnalysisStations)
                        {
                            tallyReport.UpdateProcessingLog("Removing Stations From Analysis");
                            reportGroup.FinalStationList = Array.FindAll(reportGroup.FinalStationList, x => x.RemoveFromAnalysis == false);
                        }

                        /*****************************************************************************/
                        //now check to see if we  want ot reverse order
                        /*****************************************************************************/
                        CheckShowBookOrder(reportGroup);
                    }
                    #endregion
                }
                /*****************************************************************************/
                //check to see if we are still good to process and if so, continue on
                /*****************************************************************************/
                if (tallyReport.ProcessSuccess)
                {
                    //only update the status log, if it's a TEMPLATE TREND LOG
                    if ((tallyReport.IHeartTrendReportMarketID > 0) && (tallyReport.IHeartTrendReport))
                    {
                        //update the lastActivity - 10.20.25
                        nielsenMarket.Update("LastTrendReportActivity", "getdate()");
                    }

                    //get the folder path we want to work with
                    tallyReport.GetFolderPath();

                    //now build the excel file
                    tallyReport.UpdateProcessingLog("Creating Excel File");
                    if (tallyReport.FormatRollupApp.CriticalMassMediaAppID > 0)
                    {
                        tallyReport.FormatRollupApp.CurrentProcessingMessage = "<br>Creating Excel File(s)" + tallyReport.FormatRollupApp.CurrentProcessingMessage;
                        tallyReport.FormatRollupApp.UpdateProcessingLog();

                    }
                    TallyReport.Excel.CreateReport(tallyReport, 3);

                    //unload the Datasets
                    try
                    {
                        if (tallyReport.webService != null)
                        {
                            tallyReport.UpdateProcessingLog("Unload any remaing DataSets");
                        }
                    }
                    catch
                    {

                    }
                }

                /*****************************************************************************/
                //if we are still good, let's build the file download
                /*****************************************************************************/
                #region
                if (tallyReport.ProcessSuccess)
                {
                    /*****************************************************************************/
                    //update log
                    /*****************************************************************************/
                    tallyReport.UpdateProcessingLog("Begin File Download");

                    /*****************************************************************************/
                    //build file download
                    /*****************************************************************************/
                    #region
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(tallyReport.PersonnelID);

                    //if it's iHeartTrendReport, then tag it appropriately 5.12.24
                    if (tallyReport.IHeartTrendReport)
                    {
                        downloadLog.CriticalMassMediaAppID = CMM.IHeartTrendReports.CriticalMassMediaAppID;

                        string fileName = tallyReport.IHeartTrendReportMarketID + "\\" + tallyReport.FileName;

                        downloadLog.FileName = fileName;
                        downloadLog.Update("FileName", downloadLog.FileName);
                    }
                    else
                    {
                        tallyReport.Update("FrequencyLastRunDate", "getdate()");
                        tallyReport.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                        tallyReport.Update("ReportStatus", tallyReport.ReportStatus);

                        //turn of the Create Now process
                        tallyReport.Update("FrequencyTypeCreateNow", 0);

                        downloadLog.CriticalMassMediaAppID = CMM.TallyReport.CriticalMassMediaAppID;

                        downloadLog.FileName = tallyReport.FileName;
                        downloadLog.Update("FileName", downloadLog.FileName);

                        downloadLog.ReportID = tallyReport.TallyReportID;
                        downloadLog.Update("ReportID", downloadLog.ReportID);

                    }
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    tallyReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    tallyReport.Update("PersonnelFileDownloadID", tallyReport.PersonnelFileDownloadID);
                    #endregion

                    /*****************************************************************************/
                    //if it's not an iHeartTrendReprot, thne wew want to send it out
                    /*****************************************************************************/
                    if (!tallyReport.IHeartTrendReport)
                    {
                        //send out the email that it's finished
                        tallyReport.SendReportEmail();

                    }
                    return;

                }
                #endregion

                /*****************************************************************************/
                //if we had no success, the update log
                /*****************************************************************************/
                if (!tallyReport.ProcessSuccess)
                {
                    tallyReport.UpdateProcessingLog("Process Failed");
                    tallyReport.ReportStatus = CMM.ReportStatus.REPORT_STATUS_ERROR;
                    tallyReport.Update("ReportStatus", tallyReport.ReportStatus);

                    /*************************************************************************/
                    // Send out email
                    /*************************************************************************/
                    CMM.NielsenMarket errorNielsenMarket = new CMM.NielsenMarket(tallyReport.IHeartTrendReportMarketID);

                    CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 365);
                    cmmEmail.To = Globals.MASTER_EMAIL;
                    cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[REPORT_NAME]", tallyReport.ReportName);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_NAME]", tallyReport.ReportName);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_ID]", tallyReport.TallyReportID);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[ERROR_MESSAGE]", tallyReport.ProcessErrorMessage);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NIELSEN_MARKET_ID]", errorNielsenMarket.NielsenMarketID);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NIELSEN_MARKET_NAME]", errorNielsenMarket.NielsenMarketName);

                    cmmEmail.Send();

                }

                /*****************************************************************************/
                //regardless we are done
                /*****************************************************************************/
                return;
            }
            #endregion


            /*************************************************************************/
            public static void BuildStationMarketList(TallyReport tallyReport, TallyReportGroup tallyReportGroup)
            {
                //get cmm market list (will filter out later)
                CMM.Market[] cmmMarketList = CMM.Market.List();

                CMM.TallyReportGroupStation[] tallyReportGroupStationList = null;

                switch (tallyReportGroup.TallyReportGroupID)
                {
                    case IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID:
                        tallyReportGroupStationList = tallyReportGroup.SetupSpecialStationOptions(tallyReport.IHeartTrendReportMarketID);
                        break;
                    
                    default:
                        #region
                        //get the Market/Station/Owner/Format options for this group
                        if ((tallyReport.IHeartTrendReport) && (tallyReportGroup.MarketSeperateFile))
                        {
                            //if it's a trend report, then just get the market and reset it
                            tallyReportGroupStationList = new TallyReportGroupStation[1];
                            tallyReportGroupStationList[0] = new TallyReportGroupStation();
                            tallyReportGroupStationList[0].NielsenMarketID = tallyReport.IHeartTrendReportMarketID;
                        }
                        else
                        {
                            //otherwise, load them
                            tallyReportGroupStationList = TallyReportGroupStation.ListByTab(tallyReportGroup.TallyReportGroupID);
                        }
                        #endregion
                        break;
                }


                /*****************************************************************************/
                //Based on the Market/Station/Owner/Format options selected, filter out and
                //get all the stations that qualify
                //--This will also return within the tallyReportGroup, the Nnielsen Markets that we are
                //workign withty
                /*****************************************************************************/
                CMM.NielsenStation[] nielsenStationList = GetAvailableListBasedOnSettingsNEW(tallyReportGroup, tallyReportGroupStationList, tallyReportGroup.MarketOption, tallyReportGroup.FormatOption, tallyReportGroup.OwnerOption, tallyReportGroup.StationOption, tallyReportGroup.NielsenPPMDiaryTypeID);

                //now that we have all the tally stations, let's load the information
                tallyReportGroup.FinalStationList = NielsenStation.LoadCMMStationInformation(nielsenStationList);


                for (int marketCounter = 0; marketCounter < cmmMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = cmmMarketList[marketCounter];
                    cmmMarket.ValidRecord = false;

                    CMM.NielsenMarket findNielsenMarket = CMM.NielsenMarket.Find(tallyReportGroup.NielsenMarketList, cmmMarket.NielsenMarketID);
                    if (findNielsenMarket.NielsenMarketID > 0)
                    {
                        cmmMarket.ValidRecord = true;
                    }
                }

                //filter out the bad markets
                cmmMarketList = Array.FindAll(cmmMarketList, x => x.ValidRecord);

                //sort by marketname for the remaining markets
                Array.Sort(cmmMarketList, delegate (CMM.Market x, CMM.Market y) { return x.MarketName.CompareTo(y.MarketName); });

                tallyReportGroup.FinalMarketList = cmmMarketList;

            }
            public static void ValidateBooksToUseByStation(TallyReportGroup tallyReportGroup)
            {
                /****************************************************************************/
                /* this will find the books that we want to keep for the markets we want */
                /****************************************************************************/

                //Initialize
                TallyBook[] tallyBookList = TallyBook.List();

                //make sure the ValidRecord is false
                tallyBookList = CMM.TallyBook.SetValidStatus(tallyBookList, false);

                //loop through all the tally stations and find the books that match the market
                for (int stationCounter = 0; stationCounter < tallyReportGroup.FinalStationList.Length; stationCounter++)
                {
                    //quick reference to stations
                    NielsenStation nielsenStation = tallyReportGroup.FinalStationList[stationCounter];

                    //make sure we have a valid CMM Market
                    if (nielsenStation.CMMMarket != null)
                    {
                        //loop through each book  and see if the book market matches
                        for (int bookCounter = 0; bookCounter < tallyBookList.Length; bookCounter++)
                        {
                            TallyBook tallyBook = tallyBookList[bookCounter];

                            if (tallyBook.NielsenMarketID == nielsenStation.CMMMarket.NielsenMarketID)
                            {
                                tallyBook.ValidRecord = true;
                            }
                        }

                    }
                }

                //filter out the bad books
                tallyBookList = Array.FindAll(tallyBookList, x => x.ValidRecord == true);

                //set the Tally Book List to the Report Group
                tallyReportGroup.TallyBookList = tallyBookList;
            }
            public static NielsenCalendar[] NielsenCalendarListWithTallyBooks(CMM.NielsenCalendar[] nielsenCalendarList, TallyBook[] tallyBookList)
            {
                for (int calendarCounter = 0; calendarCounter < nielsenCalendarList.Length; calendarCounter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[calendarCounter];
                    nielsenCalendar.ValidRecord = false;

                    for (int bookCounter = 0; bookCounter < tallyBookList.Length; bookCounter++)
                    {
                        CMM.TallyBook tallyBook = tallyBookList[bookCounter];

                        if (tallyBook.NielsenCalendarID == nielsenCalendar.NielsenCalendarID)
                        {
                            nielsenCalendar.ValidRecord = true;
                        }
                    }
                }

                nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == true);

                return nielsenCalendarList;
            }
            public static NielsenCalendar[] GetAvailableNielsenCalendarList(TallyReportGroup tallyReportGroup)
            {
                CMM.NielsenCalendar[] fullNielsenCalendarList = CMM.NielsenCalendar.ListDescendingWeekDescending();

                for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];
                    CMM.NielsenCalendar[] marketNielsenCalendarList = null;

                    if (tallyReportGroup.TallyReportGroupID == IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID)
                    {
                        marketNielsenCalendarList = CMM.TallyBook.ListOfCalendarsByMarket(cmmMarket.NielsenMarketID); 
                    }
                    else
                    {
                        marketNielsenCalendarList = CMM.TallyBookData.ListOfCalendarsByMarket(cmmMarket.NielsenMarketID);
                    }

                    for (int masterCalendarCounter = 0; masterCalendarCounter < fullNielsenCalendarList.Length; masterCalendarCounter++)
                    {
                        CMM.NielsenCalendar masterNielsenCalendar = fullNielsenCalendarList[masterCalendarCounter];

                        for (int calendarCounter = 0; calendarCounter < marketNielsenCalendarList.Length; calendarCounter++)
                        {
                            CMM.NielsenCalendar nielsenCalendar = marketNielsenCalendarList[calendarCounter];
                            if (nielsenCalendar.NielsenCalendarID == masterNielsenCalendar.NielsenCalendarID)
                            {
                                masterNielsenCalendar.ValidRecord = true;
                            }
                        }
                    }
                }

                fullNielsenCalendarList = Array.FindAll(fullNielsenCalendarList, x => x.ValidRecord == true);
                return fullNielsenCalendarList;

            }
            
            public static void AssignCalendarsToDataSets(TallyReport tallyReport, TallyReportGroup tallyReportGroup)
            {
                /******************************************************************/
                //pre set some variables that will be used later
                /******************************************************************/
                #region
                int dataSetCounter = -1;
                CMM.TallyEstimateDefinition[] tallyEstimateDefinitionList = CMM.TallyEstimateDefinition.List();

                /******************************************************************/
                //we only want to filter out calendars that we have tallybook data for
                /******************************************************************/
                CMM.NielsenCalendar[]  masterNielsenCalendarList = GetAvailableNielsenCalendarList(tallyReportGroup);

                /******************************************************************/
                //Get NielsenMarket
                /******************************************************************/
                int nielsenMarketID = 0;

                if (tallyReport.IHeartTrendReport)
                {
                    nielsenMarketID = tallyReportGroup.NielsenMarketList[0].NielsenMarketID;
                }
                else
                {
                    nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
                }
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

                #endregion

                /******************************************************************/
                //initilaize 50000 datasets
                /******************************************************************/
                #region
                TallyReportData tallyReportData = new TallyReportData();
                tallyReportData.DataSetList = new TallyReportData.DataSet[50000];
                tallyReportData.DataSetList = TallyReportData.DataSet.InitializeList(tallyReportData.DataSetList);
                #endregion

                for (int counter = 0; counter < tallyReportGroup.BookDataList.Length; counter++)
                {
                    /******************************************************************/
                    //get reference to that dataset
                    /******************************************************************/
                    CMM.TallyReportGroupBook groupBook = tallyReportGroup.BookDataList[counter];

                    /******************************************************************/
                    //if it's full book, then we don't want to do WEEKLY AVERAGES
                    /******************************************************************/
                    if (tallyReport.IHeartTrendReportIsFullBook)
                    {
                        groupBook.ShowBookAverage = false;
                    }

                    /******************************************************************/
                    //if we have a summary option, then marke each group has summary
                    //has data
                    /******************************************************************/
                    bool hasSummaryData = false;
                    if (tallyReportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                    {
                        hasSummaryData = true;
                    }
                   
                    /******************************************************************/
                    //based on the Group Type
                    /******************************************************************/
                    #region
                    switch (groupBook.GroupTypeID)
                    {
                        case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                            #region
                            //get the last number of calendars
                            groupBook.NielsenCalenderList = CMM.NielsenCalendar.LastNumberOfCalendars(masterNielsenCalendarList, groupBook);
                            Array.Reverse(groupBook.NielsenCalenderList);
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS:
                            #region
                            //get the last number of calendars
                            groupBook.NielsenCalenderList = CMM.NielsenCalendar.LastNumberOfCalendars(masterNielsenCalendarList, groupBook);
                            Array.Reverse(groupBook.NielsenCalenderList);
                            groupBook.HasBookAverageData = true;
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_LAST_YEAR_BOOK:
                            groupBook.NielsenCalenderList = CMM.NielsenCalendar.GetLastYearCurrentBook(nielsenMarket, masterNielsenCalendarList);
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_SPECIFIC_BOOK:
                            #region
                            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(groupBook.NielsenCalendarID1);
                            groupBook.NielsenCalenderList = new NielsenCalendar[1];
                            groupBook.NielsenCalenderList[0] = nielsenCalendar;
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B:
                            #region
                            groupBook.NielsenCalenderList = CMM.NielsenCalendar.GetBackToBackBooks(nielsenMarket, masterNielsenCalendarList);
                            Array.Reverse(groupBook.NielsenCalenderList);
                            groupBook.CompareHasData = true;

                            if (groupBook.NielsenCalenderList.Length !=2)
                            {
                                tallyReport.ProcessSuccess = false;
                                tallyReport.ProcessErrorMessage = "Not enough books to do COMPARE values";
                            }
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                            #region
                            groupBook.NielsenCalenderList = CMM.NielsenCalendar.GetYearOverYearBooks(nielsenMarket, masterNielsenCalendarList, tallyReportGroup,  groupBook);
                            Array.Reverse(groupBook.NielsenCalenderList);
                            groupBook.CompareHasData = true;

                            if (groupBook.NielsenCalenderList.Length != 2)
                            {
                                tallyReport.ProcessSuccess = false;
                                tallyReport.ProcessErrorMessage = "Not enough books to do COMPARE values";
                            }
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_COMPARE_SPECIFIC_BOOKS:
                            #region
                            groupBook.NielsenCalenderList = new NielsenCalendar[2];
                            groupBook.NielsenCalenderList[0] = new CMM.NielsenCalendar(groupBook.NielsenCalendarID1);
                            groupBook.NielsenCalenderList[1] = new CMM.NielsenCalendar(groupBook.NielsenCalendarID2);
                            groupBook.CompareHasData = true;

                            if (groupBook.NielsenCalenderList.Length != 2)
                            {
                                tallyReport.ProcessSuccess = false;
                                tallyReport.ProcessErrorMessage = "Not enough books to do COMPARE values";
                            }
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS:
                            #region
                            //get the last number of calendars
                            groupBook.NielsenCalenderList = new NielsenCalendar[0];
                            groupBook.QuartersList = CMM.NielsenCalendar.LastNumberOfQuarters(masterNielsenCalendarList, groupBook);
                            Array.Reverse(groupBook.QuartersList);
                            groupBook.HasBookAverageData = false;
                            groupBook.HasQuarterData = true;
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B:
                            #region
                            groupBook.NielsenCalenderList = new NielsenCalendar[0];
                            groupBook.QuartersList = CMM.NielsenCalendar.GetBackToBackQuarters (masterNielsenCalendarList, groupBook);
                            Array.Reverse(groupBook.QuartersList);
                            groupBook.CompareHasData = true;
                            groupBook.HasBookAverageData = false;
                            groupBook.HasQuarterData = true;
                            #endregion
                            break;
                        case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY:
                            #region
                            groupBook.NielsenCalenderList = new NielsenCalendar[0];
                            groupBook.QuartersList = CMM.NielsenCalendar.GetYearOverYearQuarters(masterNielsenCalendarList, groupBook);
                            Array.Reverse(groupBook.QuartersList);
                            groupBook.CompareHasData = true;
                            groupBook.HasBookAverageData = false;
                            groupBook.HasQuarterData = true;
                            #endregion
                            break;
                    }
                    #endregion
                    
                    /******************************************************************/
                    //if one of the sorts is by book, then let's see if it's this group
                    /******************************************************************/
                    #region
                    if ((tallyReportGroup.SortByOption1 == TallySortBy.SORT_BY_BOOK) || (tallyReportGroup.SortByOption2 == TallySortBy.SORT_BY_BOOK))
                    {
                        if (tallyReportGroup.SortByTallyReportGroupBookID == groupBook.TallyReportGroupBookID)
                        {
                            if (groupBook.NielsenCalenderList.Length > 0)
                            {

                                CMM.NielsenCalendar nielsenCalendar = groupBook.NielsenCalenderList[groupBook.NielsenCalenderList.Length - 1];

                                if ((groupBook.HasBookAverageData) || (groupBook.HasQuarterData))
                                {
                                    tallyReportGroup.SortNielsenCalendarID = 53;
                                }
                                else
                                {
                                    tallyReportGroup.SortNielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                }
                            }
                        }
                    }
                    #endregion

                    /******************************************************************/
                    //based on all the markets, dayparts, estimates, demos, we need to build our dataset
                    /******************************************************************/
                    #region

                    for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];
                        CMM.NielsenMarket tempnNielsenMarket = new CMM.NielsenMarket(cmmMarket.NielsenMarketID);

                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            CMM.TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];

                            for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                            {
                                CMM.TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                                for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                {
                                    CMM.TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];
                                    CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.Find(tallyEstimateDefinitionList, estimate.TallyEstimateDefinitionID);

                                    if ((groupBook.HasQuarterData) && (groupBook.QuartersList.Length > 0))
                                    {
                                        for (int quarterCounter = 0; quarterCounter < groupBook.QuartersList.Length; quarterCounter++)
                                        {
                                            /******************************************************************/
                                            //Get Access To Quarter
                                            /******************************************************************/
                                            CMM.TallyReport.Quarters quarter = groupBook.QuartersList[quarterCounter];

                                            /******************************************************************/
                                            //if one of the sorts is by book, then let's see if it's this group
                                            /******************************************************************/
                                            dataSetCounter++;
                                            tallyReportData.DataSetList[dataSetCounter].ValidRecord = true;
                                            tallyReportData.DataSetList[dataSetCounter].TallyDemoStandardID = demo.TallyDemoStandardID;
                                            tallyReportData.DataSetList[dataSetCounter].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                            tallyReportData.DataSetList[dataSetCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                            tallyReportData.DataSetList[dataSetCounter].NielsenCalendar = new NielsenCalendar(0);
                                            tallyReportData.DataSetList[dataSetCounter].NielsenMarketID = tempnNielsenMarket.NielsenMarketID;
                                            tallyReportData.DataSetList[dataSetCounter].EstimateType = estimateDefinition.EstimateDefinitionCode;
                                            tallyReportData.DataSetList[dataSetCounter].TallyReportGroupBookID = groupBook.TallyReportGroupBookID;
                                            tallyReportData.DataSetList[dataSetCounter].CMMMarketID = cmmMarket.MarketID;
                                            tallyReportData.DataSetList[dataSetCounter].HasSummaryData = hasSummaryData;
                                            tallyReportData.DataSetList[dataSetCounter].HasBookAverageData = groupBook.HasBookAverageData ;
                                            tallyReportData.DataSetList[dataSetCounter].BookAverageNielseCalendarList = quarter.NielsenCalendarList;
                                            tallyReportData.DataSetList[dataSetCounter].BookQuarter = quarter.BookQuarter;
                                            tallyReportData.DataSetList[dataSetCounter].BookYear = quarter.BookYear;


                                            CMM.TallyBookDataUniqueSet addUniqueSet = new TallyBookDataUniqueSet();
                                            addUniqueSet.TallyDemoStandardID = demo.TallyDemoStandardID;
                                            addUniqueSet.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                            addUniqueSet.TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;

                                            addUniqueSet.NielsenCalendarID = quarter.ComputedNielsenCalendarID;
                                            addUniqueSet.BookWeek = 0;
                                            addUniqueSet.BookQuarter = quarter.BookQuarter;
                                            addUniqueSet.BookYear = quarter.BookYear;
                                            addUniqueSet.NielsenMarketID = tempnNielsenMarket.NielsenMarketID;
                                            addUniqueSet.AverageData = groupBook.HasBookAverageData;
                                            addUniqueSet.AverageDataBookList = quarter.NielsenCalendarList;

                                            CMM.TallyBookDataUniqueSet findDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.UniqueBookDataSets, addUniqueSet);
                                            if (findDataSet.TallyDemoStandardID == 0)
                                            {
                                                tallyReport.UniqueBookDataSets = CMM.TallyBookDataUniqueSet.Add(tallyReport.UniqueBookDataSets, addUniqueSet);
                                            }
                                        }

                                        if (groupBook.CompareHasData)
                                        {
                                            switch (groupBook.QuartersList.Length)
                                            {
                                                case 0:
                                                    break;
                                                case 1:
                                                    groupBook.CompareNielsenCalendarID1 = groupBook.QuartersList[0].ComputedNielsenCalendarID;
                                                    groupBook.CompareNielsenCalendarID2 = groupBook.QuartersList[0].ComputedNielsenCalendarID;
                                                    break;
                                                case 2:
                                                    groupBook.CompareNielsenCalendarID1 = groupBook.QuartersList[0].ComputedNielsenCalendarID;
                                                    groupBook.CompareNielsenCalendarID2 = groupBook.QuartersList[1].ComputedNielsenCalendarID;
                                                    break;
                                            }
                                        }
                                    }
                                    else
                                    {

                                        if ((groupBook.HasBookAverageData) && (groupBook.NielsenCalenderList.Length > 0))
                                        {
                                            /******************************************************************/
                                            //if one of the sorts is by book, then let's see if it's this group
                                            /******************************************************************/
                                            dataSetCounter++;
                                            tallyReportData.DataSetList[dataSetCounter].ValidRecord = true;
                                            tallyReportData.DataSetList[dataSetCounter].TallyDemoStandardID = demo.TallyDemoStandardID;
                                            tallyReportData.DataSetList[dataSetCounter].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                            tallyReportData.DataSetList[dataSetCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                            tallyReportData.DataSetList[dataSetCounter].NielsenCalendar = new NielsenCalendar(53);
                                            tallyReportData.DataSetList[dataSetCounter].NielsenMarketID = tempnNielsenMarket.NielsenMarketID;
                                            tallyReportData.DataSetList[dataSetCounter].EstimateType = estimateDefinition.EstimateDefinitionCode;
                                            tallyReportData.DataSetList[dataSetCounter].TallyReportGroupBookID = groupBook.TallyReportGroupBookID;
                                            tallyReportData.DataSetList[dataSetCounter].CMMMarketID = cmmMarket.MarketID;
                                            tallyReportData.DataSetList[dataSetCounter].HasSummaryData = hasSummaryData;
                                            tallyReportData.DataSetList[dataSetCounter].HasBookAverageData = groupBook.HasBookAverageData;
                                            tallyReportData.DataSetList[dataSetCounter].BookAverageNielseCalendarList = groupBook.NielsenCalenderList;


                                            CMM.TallyBookDataUniqueSet addUniqueSet = new TallyBookDataUniqueSet();
                                            addUniqueSet.TallyDemoStandardID = demo.TallyDemoStandardID;
                                            addUniqueSet.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                            addUniqueSet.TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                            addUniqueSet.NielsenCalendarID = 53;
                                            addUniqueSet.BookWeek = 0;
                                            addUniqueSet.NielsenMarketID = tempnNielsenMarket.NielsenMarketID;

                                            addUniqueSet.AverageData = groupBook.HasBookAverageData;
                                            addUniqueSet.AverageDataBookList = groupBook.NielsenCalenderList;

                                            CMM.TallyBookDataUniqueSet findDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.UniqueBookDataSets, addUniqueSet);
                                            if (findDataSet.TallyDemoStandardID == 0)
                                            {
                                                tallyReport.UniqueBookDataSets = CMM.TallyBookDataUniqueSet.Add(tallyReport.UniqueBookDataSets, addUniqueSet);
                                            }
                                        }

                                        if (!groupBook.HasBookAverageData)
                                        {
                                            for (int calendarCounter = 0; calendarCounter < groupBook.NielsenCalenderList.Length; calendarCounter++)
                                            {
                                                CMM.NielsenCalendar nielsenCalendar = groupBook.NielsenCalenderList[calendarCounter];

                                                /******************************************************************/
                                                //if one of the sorts is by book, then let's see if it's this group
                                                /******************************************************************/
                                                dataSetCounter++;
                                                tallyReportData.DataSetList[dataSetCounter].ValidRecord = true;
                                                tallyReportData.DataSetList[dataSetCounter].TallyDemoStandardID = demo.TallyDemoStandardID;
                                                tallyReportData.DataSetList[dataSetCounter].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                tallyReportData.DataSetList[dataSetCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                                tallyReportData.DataSetList[dataSetCounter].NielsenCalendar = nielsenCalendar;
                                                tallyReportData.DataSetList[dataSetCounter].NielsenMarketID = tempnNielsenMarket.NielsenMarketID;
                                                tallyReportData.DataSetList[dataSetCounter].EstimateType = estimateDefinition.EstimateDefinitionCode;
                                                tallyReportData.DataSetList[dataSetCounter].TallyReportGroupBookID = groupBook.TallyReportGroupBookID;
                                                tallyReportData.DataSetList[dataSetCounter].CMMMarketID = cmmMarket.MarketID;
                                                tallyReportData.DataSetList[dataSetCounter].HasSummaryData = hasSummaryData;

                                                CMM.TallyBookDataUniqueSet addUniqueSet = new TallyBookDataUniqueSet();
                                                addUniqueSet.TallyDemoStandardID = demo.TallyDemoStandardID;
                                                addUniqueSet.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                addUniqueSet.TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                                addUniqueSet.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                                addUniqueSet.BookWeek = nielsenCalendar.BookWeek;
                                                addUniqueSet.NielsenMarketID = tempnNielsenMarket.NielsenMarketID;

                                                CMM.TallyBookDataUniqueSet findDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.UniqueBookDataSets, addUniqueSet);
                                                if (findDataSet.NielsenMarketID == 0)
                                                {
                                                    tallyReport.UniqueBookDataSets = CMM.TallyBookDataUniqueSet.Add(tallyReport.UniqueBookDataSets, addUniqueSet);
                                                }
                                                if (groupBook.CompareHasData)
                                                {
                                                    switch (groupBook.NielsenCalenderList.Length)
                                                    {
                                                        case 0:
                                                            break;
                                                        case 1:
                                                            groupBook.CompareNielsenCalendarID1 = groupBook.NielsenCalenderList[0].NielsenCalendarID;
                                                            groupBook.CompareNielsenCalendarID2 = groupBook.NielsenCalenderList[0].NielsenCalendarID;
                                                            break;
                                                        case 2:
                                                            groupBook.CompareNielsenCalendarID1 = groupBook.NielsenCalenderList[0].NielsenCalendarID;
                                                            groupBook.CompareNielsenCalendarID2 = groupBook.NielsenCalenderList[1].NielsenCalendarID;
                                                            break;
                                                    }
                                                }                                            
                                            }
                                        }

                                        

                                        //if it's full book stuff
                                        if (groupBook.ShowBookAverage)
                                        {
                                            CMM.NielsenCalendar[] averageNielsenCalendarList = Array.FindAll(groupBook.NielsenCalenderList, x => x.BookWeek != 99);
                                            groupBook.AverageNielsenCalendarList = averageNielsenCalendarList;

                                            if (averageNielsenCalendarList.Length > 0)
                                            {

                                                dataSetCounter++;
                                                tallyReportData.DataSetList[dataSetCounter].ValidRecord = true;
                                                tallyReportData.DataSetList[dataSetCounter].CMMMarketID = cmmMarket.MarketID;
                                                tallyReportData.DataSetList[dataSetCounter].NielsenMarketID = cmmMarket.NielsenMarketID;
                                                tallyReportData.DataSetList[dataSetCounter].TallyDemoStandardID = demo.TallyDemoStandardID;
                                                tallyReportData.DataSetList[dataSetCounter].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                tallyReportData.DataSetList[dataSetCounter].EstimateType = estimateDefinition.EstimateDefinitionCode;
                                                tallyReportData.DataSetList[dataSetCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                                tallyReportData.DataSetList[dataSetCounter].ComputedAverageData = true;
                                                tallyReportData.DataSetList[dataSetCounter].HasSummaryData = true;
                                            }
                                        }
                                    }
                                }
                            }

                        }
                    }
                    #endregion
                }

                /******************************************************************/
                //make sure to only have valid datasets
                /******************************************************************/
                #region
                tallyReportData.DataSetList = Array.FindAll(tallyReportData.DataSetList, x => x.ValidRecord); //.NielsenCalendarID > 0);
                #endregion

                /******************************************************************/
                //Return the tallset
                /******************************************************************/
                tallyReportGroup.ReportData = tallyReportData;
            }
         
            public static void LoadBookData(TallyReport tallyReport)
            {
                int totalDataSets = 0;
                string dateNow = "";
                string writeStatus = "";

                CMM.NielsenMarket[] filteredNielsenMarket = CMM.NielsenMarket.List();
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();

                for (int marketCounter = 0; marketCounter < filteredNielsenMarket.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = filteredNielsenMarket[marketCounter];
                    nielsenMarket.ValidRecord = false;

                    for (int uniqueCounter = 0; uniqueCounter < tallyReport.UniqueBookDataSets.Length; uniqueCounter++)
                    {
                        CMM.TallyBookDataUniqueSet uniqueDataSet = tallyReport.UniqueBookDataSets[uniqueCounter];

                        if (uniqueDataSet.NielsenMarketID == nielsenMarket.NielsenMarketID)
                        {
                            nielsenMarket.ValidRecord = true;
                            break;
                        }
                    }
                }
                filteredNielsenMarket = Array.FindAll(filteredNielsenMarket, x => x.ValidRecord == true);


                for (int marketCounter = 0; marketCounter < filteredNielsenMarket.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = filteredNielsenMarket[marketCounter];
                    Console.WriteLine("-----LOADING " + (marketCounter + 1) + " of " + filteredNielsenMarket.Length + ": " + nielsenMarket.NielsenMarketName);

                    dateNow = DateTime.Now.ToString();
                    writeStatus = dateNow + " | Loading Data For: " + nielsenMarket.NielsenMarketName;
                    writeStatus += System.Environment.NewLine;
                    writeStatus += nielsenMarket.TrendReportStatus;
                    if ((tallyReport.IHeartTrendReport) && (tallyReport.FormatRollupApp.CriticalMassMediaAppID == 0))
                    {
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                    }

                    if (tallyReport.FormatRollupApp.CriticalMassMediaAppID > 0)
                    {
                        tallyReport.FormatRollupApp.AppendProcessingMessage = DateTime.Now.ToString() + " | LOADING " + (marketCounter + 1) + " of " + filteredNielsenMarket.Length + ": " + nielsenMarket.NielsenMarketName;
                        tallyReport.FormatRollupApp.AppendProcessingLog();

                    }

                    //load the data from the database for this market
                    nielsenMarket.TallyBookDataList = CMM.TallyBookData.GetDataByMarket(nielsenMarket.NielsenMarketID);


                    tallyReport.UniqueBookDataSets.OrderBy(t => t.NielsenMarketID).ThenBy(t => t.NielsenCalendar.NielsenCalendarID).ThenBy(t => t.TallyDemoStandardID).ThenBy(t => t.TallyDayPartStandardID).ThenBy(t => t.TallyEstimateDefinitionID);

                    //loop through each Data Set and load the data
                    int currentNielsenMarketID = 0;
                    int currentNielsenCalendarID = 0;
                    int currentDemoStandardID = 0;
                    int currentDaypartStandardID = 0;
                    int currentEstimateStandardID = 0;
                    CMM.TallyBookData[] marketTallyBookData = null;
                    CMM.TallyBookData[] calendarTallyBookData = null;
                    CMM.TallyBookData[] demoBookData = null;
                    CMM.TallyBookData[] dayPartBookData = null;
                    CMM.TallyBookData[] estimateBookData = null;

                    for (int filterCounter = 0; filterCounter < tallyReport.UniqueBookDataSets.Length; filterCounter++)
                    {
                        
                        //quick reference to the data set
                        CMM.TallyBookDataUniqueSet uniqueSet = tallyReport.UniqueBookDataSets[filterCounter];

                        if (currentNielsenMarketID != uniqueSet.NielsenMarketID)
                        {
                            marketTallyBookData = Array.FindAll(nielsenMarket.TallyBookDataList, x => x.NielsenMarketID == nielsenMarket.NielsenMarketID);
                            currentNielsenMarketID = uniqueSet.NielsenMarketID;
                            currentNielsenCalendarID = 0;
                            currentDemoStandardID = 0;
                            currentDaypartStandardID = 0;
                            currentEstimateStandardID = 0;
                        }

                        int findNielsenCalenderID = uniqueSet.NielsenCalendar.NielsenCalendarID;
                        if (findNielsenCalenderID == 0)
                        {
                            findNielsenCalenderID = uniqueSet.NielsenCalendarID;
                        }

                        if (currentNielsenCalendarID != findNielsenCalenderID)
                        {
                            calendarTallyBookData = Array.FindAll(marketTallyBookData, x => x.NielsenCalendarID == findNielsenCalenderID);
                            currentNielsenCalendarID = findNielsenCalenderID;
                            currentDemoStandardID = 0;
                            currentDaypartStandardID = 0;
                            currentEstimateStandardID = 0;
                        }

                        if (currentDemoStandardID != uniqueSet.TallyDemoStandardID)
                        {
                            demoBookData = Array.FindAll(calendarTallyBookData, x => x.TallyDemoStandardID == uniqueSet.TallyDemoStandardID);
                            currentDemoStandardID = uniqueSet.TallyDemoStandardID;
                            currentDaypartStandardID = 0;
                            currentEstimateStandardID = 0;
                        }

                        if (currentDaypartStandardID != uniqueSet.TallyDayPartStandardID)
                        {
                            dayPartBookData = Array.FindAll(demoBookData, x => x.TallyDayPartStandardID == uniqueSet.TallyDayPartStandardID);
                            currentDaypartStandardID = uniqueSet.TallyDayPartStandardID;
                            currentEstimateStandardID = 0;
                        }

                        if (currentEstimateStandardID != uniqueSet.TallyEstimateDefinitionID)
                        {
                            estimateBookData = Array.FindAll(dayPartBookData, x => x.TallyEstimateDefinitionID == uniqueSet.TallyEstimateDefinitionID);
                            currentEstimateStandardID = uniqueSet.TallyEstimateDefinitionID;
                        }

                        if (uniqueSet.NielsenMarketID == nielsenMarket.NielsenMarketID)
                        {

                            totalDataSets++;

                            if (Functions.GetModValue(totalDataSets, 500) == 0)
                            {
                                Console.WriteLine("-----------DATASET " + totalDataSets + " of " + tallyReport.UniqueBookDataSets.Length);

                                dateNow = DateTime.Now.ToString();
                                writeStatus = dateNow + " | Loading DataSet " + totalDataSets + " of " + tallyReport.UniqueBookDataSets.Length;
                                writeStatus += System.Environment.NewLine;
                                writeStatus += nielsenMarket.TrendReportStatus;
                                if ((tallyReport.IHeartTrendReport) && (tallyReport.FormatRollupApp.CriticalMassMediaAppID == 0))
                                {
                                    nielsenMarket.Update("TrendReportStatus", writeStatus);
                                }
                            }

                            if (!uniqueSet.SuccessFullData)
                            {
                                //initialize the tally data record
                                TallyData tallyData = new TallyData();

                                //set the values
                                tallyData.TallyDemoStandardID = uniqueSet.TallyDemoStandardID;
                                tallyData.TallyEstimateDefinitionID = uniqueSet.TallyEstimateDefinitionID;
                                tallyData.TallyDayPartStandardID = uniqueSet.TallyDayPartStandardID;
                                tallyData.NielsenMarketID = uniqueSet.NielsenMarketID;
                                tallyData.NielsenCalendar = uniqueSet.NielsenCalendar;

                                //for weeklies
                                tallyData.WeekNum = uniqueSet.BookWeek;
                                tallyData.MonthNum = uniqueSet.NielsenCalendar.BookMonth;
                                tallyData.Year = uniqueSet.NielsenCalendar.BookYear;
                                tallyData.IsFullBook = false;
                                if (uniqueSet.NielsenCalendar.BookWeek == 99)
                                {
                                    tallyData.IsFullBook = true;
                                }

                                if (uniqueSet.BookQuarter > 0)
                                {
                                    tallyData.HasQuarterData = true;
                                }

                                if ((nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A) && (tallyData.HasQuarterData))
                                {

                                    
                                    tallyData.NielsenCalendarAverageList = new NielsenCalendar[2];
                                    tallyData.NielsenCalendarAverageList[0] = uniqueSet.NielsenCalendar;

                                    int findMonth = 0;
                                    int findYear = uniqueSet.NielsenCalendar.BookYear;
                                    int bookMonth = uniqueSet.NielsenCalendar.BookMonth;

                                    if (tallyData.NielsenCalendarAverageList[0].NielsenCalendarID == 0)
                                    {
                                        if (uniqueSet.AverageDataBookList[0] != null)

                                        {
                                            tallyData.NielsenCalendarAverageList[0] = uniqueSet.AverageDataBookList[0];
                                            findYear = tallyData.NielsenCalendarAverageList[0].BookYear;
                                            bookMonth = tallyData.NielsenCalendarAverageList[0].BookMonth; 
                                        }
                                    }
                                    
                                    switch (bookMonth)
                                    {
                                        case 6:
                                            findMonth = 12;
                                            findYear--;
                                            break;
                                        case 12:
                                            findMonth = 6;
                                            break;
                                    }
                                    tallyData.NielsenCalendarAverageList[1] = new NielsenCalendar(findYear, findMonth);

                                    uniqueSet.TallyEstimateResults = tallyData.GetResults();

                                }
                                else
                                {
                                    if ((!uniqueSet.AverageData) && (!tallyData.HasQuarterData))
                                    {
                                        uniqueSet.TallyEstimateResults = tallyData.GetResultsFromTable(estimateBookData, nielsenStationList);

                                        if (uniqueSet.TallyEstimateResults.StationEstimateList.Length == 0)
                                        {
                                            if (uniqueSet.AverageDataBookList != null)
                                            {
                                                if (uniqueSet.AverageDataBookList.Length > 0)
                                                {
                                                    tallyData.NielsenCalendarAverageList = uniqueSet.AverageDataBookList;

                                                }
                                            }
                                            uniqueSet.TallyEstimateResults = tallyData.GetResults();
                                        }
                                    }


                                    if ((!uniqueSet.AverageData) && (tallyData.HasQuarterData))
                                    {

                                        if (uniqueSet.AverageDataBookList != null)
                                        {
                                            if (uniqueSet.AverageDataBookList.Length > 0)
                                            {
                                                tallyData.NielsenCalendarAverageList = uniqueSet.AverageDataBookList;

                                            }
                                        }
                                        uniqueSet.TallyEstimateResults = tallyData.GetResults();
                                    }

                                    if (uniqueSet.AverageData)
                                    {
                                        tallyData.NielsenCalendarAverageList = uniqueSet.AverageDataBookList;
                                        uniqueSet.TallyEstimateResults = tallyData.GetResults();

                                    }
                                }

                                if (!uniqueSet.TallyEstimateResults.HasError)
                                {
                                    uniqueSet.SuccessFullData = true;
                                }
                                else
                                {
                                    string writeMessagse = uniqueSet.TallyEstimateResults.ErrorEstimateList[0].Message;
                                    Console.WriteLine("---  - FAILED | " + writeMessagse);
                                    uniqueSet.SuccessFullData = false;

                                }
                            }

                        }
                    }

                    nielsenMarket.TallyBookDataList = null;
                }

                //now load the unique datasets
                for (int groupCounter = 0; groupCounter < tallyReport.GroupList.Length; groupCounter++)
                {
                    /*****************************************************************************/
                    //Get Refereence to the Group
                    /*****************************************************************************/
                    TallyReportGroup reportGroup = tallyReport.GroupList[groupCounter];


                    for (int dataSetCounter = 0; dataSetCounter < reportGroup.ReportData.DataSetList.Length; dataSetCounter++)
                    {
                        TallyReportData.DataSet dataSet = reportGroup.ReportData.DataSetList[dataSetCounter];

                        TallyBookDataUniqueSet findUniqueSet = new TallyBookDataUniqueSet();
                        findUniqueSet.NielsenMarketID = dataSet.NielsenMarketID;
                        findUniqueSet.NielsenCalendarID = dataSet.NielsenCalendar.NielsenCalendarID;
                        findUniqueSet.TallyDayPartStandardID = dataSet.TallyDayPartStandardID;
                        findUniqueSet.TallyDemoStandardID = dataSet.TallyDemoStandardID;
                        findUniqueSet.TallyEstimateDefinitionID = dataSet.TallyEstimateDefinitionID;
                        findUniqueSet.BookYear = dataSet.BookYear;
                        findUniqueSet.BookQuarter = dataSet.BookQuarter;

                        TallyBookDataUniqueSet tallyBookDataUniqueSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.UniqueBookDataSets, findUniqueSet);

                        TallyEstimate tallyEstimate = tallyBookDataUniqueSet.TallyEstimateResults;
                        findUniqueSet.TallyEstimateResults = tallyEstimate;
                    }
                }
            }
            public static void CheckShowBookOrder(TallyReportGroup tallyReportGroup)
            {

                //for those book groups that want to be shown in reverse
                for (int bookCounter = 0; bookCounter < tallyReportGroup.BookDataList.Length; bookCounter++)
                {
                    TallyReportGroupBook tallyReportGroupBook = tallyReportGroup.BookDataList[bookCounter];
                    if (tallyReportGroupBook.ShowBooksInReverseOrder)
                    {
                        Array.Reverse(tallyReportGroupBook.NielsenCalenderList);
                    }
                }
            }
            /*************************************************************************/
        }

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class Excel
        {
            public static CMM.CMMExcel AddTrendStyles(CMM.CMMExcel cmmExcelFile, int fontStyleID)
            {

                cmmExcelFile.CreateStyle("TALLY_HEADER", fontStyleID, false);
                cmmExcelFile.CreateStyle("TALLY_CHART_DATA", fontStyleID, false);
                cmmExcelFile.CreateStyle("TALLY_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_DIFFERENCE_BLACK", fontStyleID, true);

                cmmExcelFile.CreateStyle("TALLY_IHEARTMEDIA", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_IHEARTMEDIA_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_IHEARTMEDIA_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_IHEARTMEDIA_DIFFERENCE_BLACK", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_IHEARTMEDIA_GROUP", fontStyleID, true);


                cmmExcelFile.CreateStyle("TALLY_GROUPBY", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_GROUPBY_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_GROUPBY_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_GROUPBY_DIFFERENCE_BLACK", fontStyleID, true);

                cmmExcelFile.CreateStyle("TALLY_SUMMARY", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_DIFFERENCE_BLACK", fontStyleID, true);


                cmmExcelFile.CreateStyle("TALLY_STATION", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_NOTE", fontStyleID, false);

                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_EVEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_EVEN_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_EVEN_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_EVEN_DIFFERENCE_BLACK", fontStyleID, true);

                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_ODD", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_ODD_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_ODD_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_ALTERNATE_ROW_ODD_DIFFERENCE_BLACK", fontStyleID, true);

                cmmExcelFile.CreateStyle("TALLY_SUMMARY_ALTERNATE_ROW_EVEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_ALTERNATE_ROW_EVEN_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_ALTERNATE_ROW_EVEN_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_SUMMARY_ALTERNATE_ROW_EVEN_DIFFERENCE_BLACK", fontStyleID, true);

                cmmExcelFile.CreateStyle("TALLY_COMPARE_DATA", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_COMPARE_DATA_DIFFERENCE_RED", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_COMPARE_DATA_DIFFERENCE_GREEN", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_COMPARE_DATA_DIFFERENCE_BLACK", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_EXCEL_HEADER_1", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_EXCEL_HEADER_2", fontStyleID, true);


                cmmExcelFile.CreateStyle("TALLY_UNLINKED_STATION", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_AVERAGE", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_EXCEL_TAB_LINK", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_EXCEL_TAB_LINK_ACTIVE", fontStyleID, true);
                cmmExcelFile.CreateStyle("TALLY_EXCEL_HISTORICAL_NOTE", fontStyleID, true);

                //8.9.25 - added for date range
                cmmExcelFile.CreateStyle("TALLY_EXCEL_DATE_RANGE_HEADER", fontStyleID, true);


                cmmExcelFile.SetDirty();

                return cmmExcelFile;
            }
            public static System.Drawing.Color GetSeriesColor(int seriesCounter)
            {
                switch (seriesCounter)
                {
                    case 2:
                        return System.Drawing.Color.FromArgb(0, 255, 0); //green
                    case 3:
                        return System.Drawing.Color.FromArgb(0, 0, 0); //black
                    case 4:
                        return System.Drawing.Color.FromArgb(255, 165, 0); //orange
                    case 5:
                        return System.Drawing.Color.FromArgb(255, 0, 255); //magenta
                    default:
                        return System.Drawing.Color.FromArgb(0, 0, 255); //blue
                }

            }






            /*************************************************************************/
            /*   REPORT GENERATATION
            /*************************************************************************/
            #region
            public static void CreateReport(TallyReport tallyReport, int versionNumber = 0)
            {
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Market cmmMarket = new Market();
                string originalReportName = tallyReport.ReportName;

                //loop through all the groups and create a new Excel file, and if seperate file per market then crdate tha 
                for (int groupCounter = 0; groupCounter < tallyReport.GroupList.Length; groupCounter++)
                {
                    CMM.TallyReportGroup tallyReportGroup = tallyReport.GroupList[groupCounter];
                    CMM.Market[] marketList = new Market[0];
                    CMM.Format[] formatList = new Format[0];

                    if (tallyReport.IHeartTrendReport)
                    {
                        string tabName = "";

                        bool reportCreated = false;

                        if (tallyReport.TallyReportID == IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_ID)
                        {

                            CMM.NielsenCalendar currentNielsenCalendar = null;

                            if (tallyReport.IHeartTrendReportNielsenCalendarID > 0)
                            {
                                currentNielsenCalendar = new NielsenCalendar(tallyReport.IHeartTrendReportNielsenCalendarID);
                            }
                            else
                            {
                                currentNielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

                            }
                            //build file name for download
                            string writeBookName = currentNielsenCalendar.TallyReportDateFileName(3);
                            originalReportName = tallyReport.ReportName;
                            string tempReportName = originalReportName + " - [FORMAT] - " + writeBookName;


                            /*************************************************************************/
                            //get list of formats that we want to build for
                            /*************************************************************************/
                            formatList = CMM.Format.List();
                            formatList = Array.FindAll(formatList, x => x.IHeartMediaFormatRollupAllowBuild == true);

                            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                            {
                                CMM.Format cmmFormat = formatList[formatCounter];

                                CMM.Format[] reportFormatList = new Format[1];
                                reportFormatList[0] = cmmFormat;



                                string dateNow = DateTime.Now.ToString();
                                tallyReport.FormatRollupApp.AppendProcessingMessage = dateNow + " | Format #" + (formatCounter + 1) + " of " + tallyReportGroup.FinalFormatList.Length + " | " + cmmFormat.FormatName;
                                tallyReport.FormatRollupApp.AppendProcessingLog();


                                tallyReport.ReportName = cmmFormat.FormatID + "_" + tempReportName;
                                tallyReport.ReportName = Functions.cmm_replace(tallyReport.ReportName, "[FORMAT]", cmmFormat.FormatName);

                                tallyReportGroup.CurrentFormatList = formatList;
                                tallyReport.GetFullPath("", "");
                                CreateExcel(tallyReport, tallyReportGroup, marketList, reportFormatList);
                                reportCreated = true;

                            }
                        }
                        else
                        {

                            if (tallyReportGroup.MarketSeperateFile)
                            {
                                cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, tallyReport.IHeartTrendReportMarketID);

                                CMM.NielsenCalendar currentNielsenCalendar = null;

                                if (tallyReport.IHeartTrendReportNielsenCalendarID > 0)
                                {
                                    currentNielsenCalendar = new NielsenCalendar(tallyReport.IHeartTrendReportNielsenCalendarID);
                                }
                                else
                                {
                                    currentNielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

                                }

                                //build file name for download
                                string writeBookName = currentNielsenCalendar.TallyReportDateFileName(tallyReport.IHeartTrendReportMarketID);
                                tallyReport.ReportName = cmmMarket.MarketName + " " + originalReportName + " " + writeBookName;

                                if (!string.IsNullOrEmpty(tallyReportGroup.ExcelFileName))
                                {

                                    tabName = cmmMarket.MarketName + " " + tallyReportGroup.ExcelFileName + " " + writeBookName;
                                }
                                else
                                {
                                    tabName = tallyReportGroup.TabName;
                                    tabName = Functions.cmm_replace(tabName, "[MARKET]", cmmMarket.MarketName);
                                }

                                marketList = new Market[1];
                                if (tallyReportGroup.FinalMarketList.Length == 0)
                                {
                                    marketList[0] = new Market(cmmMarket.MarketID);
                                    tallyReportGroup.FinalMarketList = marketList;
                                }
                                else
                                {
                                    marketList[0] = tallyReportGroup.FinalMarketList[0];
                                }

                                tallyReport.GetFullPath(tabName, "", false);
                                CreateExcel(tallyReport, tallyReportGroup, marketList, formatList, versionNumber);
                                reportCreated = true;
                            }

                            if ((tallyReportGroup.FormatSeperateFile) && (!reportCreated))
                            {
                                //use the temp to get the name, so we don't keep adding on
                                TallyReport tempTallyReport = new TallyReport(tallyReport.TallyReportID);

                                for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                {
                                    formatList = new Format[1];
                                    formatList[0] = tallyReportGroup.FinalFormatList[formatCounter];

                                    CMM.Format cmmFormat = formatList[0];


                                    tallyReport.ReportName = cmmFormat.FormatID + "_" + tempTallyReport.ReportName;
                                    tabName = tallyReportGroup.TabName;
                                    tabName = Functions.cmm_replace(tabName, "[FORMAT]", cmmFormat.FormatName);
                                    tallyReportGroup.CurrentFormatList = formatList;
                                    tallyReport.GetFullPath(tallyReportGroup.TabName, formatList[0].FormatName);
                                    CreateExcel(tallyReport, tallyReportGroup, marketList, formatList);
                                    reportCreated = true;
                                }
                                tallyReport.ReportName = tempTallyReport.ReportName;
                            }

                            if (!reportCreated)
                            {
                                marketList = tallyReportGroup.FinalMarketList;
                                tallyReportGroup.CurrentMarketList = marketList;

                                tallyReport.GetFullPath(tallyReportGroup.TabName, "");
                                CreateExcel(tallyReport, tallyReportGroup, marketList, formatList);

                            }

                            //if we want to cancel the process
                            if (!tallyReport.ProcessSuccess)
                            {
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.MarketSeperateFile)
                        {
                            for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                            {
                                marketList = new Market[1];
                                marketList[0] = tallyReportGroup.FinalMarketList[marketCounter];

                                tallyReportGroup.CurrentMarketList = marketList;
                                tallyReport.GetFullPath(tallyReportGroup.TabName, marketList[0].MarketName);
                                CreateExcel(tallyReport, tallyReportGroup, marketList, formatList);
                            }
                        }
                        else
                        {
                            if (tallyReportGroup.FormatSeperateFile)
                            {
                                for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                {
                                    formatList = new Format[1];
                                    formatList[0] = tallyReportGroup.FinalFormatList[formatCounter];

                                    tallyReportGroup.CurrentFormatList = formatList;
                                    tallyReport.GetFullPath(tallyReportGroup.TabName, formatList[0].FormatName);
                                    CreateExcel(tallyReport, tallyReportGroup, marketList, formatList);
                                }
                            }
                            else
                            {
                                marketList = tallyReportGroup.FinalMarketList;
                                tallyReportGroup.CurrentMarketList = marketList;

                                tallyReport.GetFullPath(tallyReportGroup.TabName, "");
                                CreateExcel(tallyReport, tallyReportGroup, marketList, formatList, versionNumber);
                            }
                        }
                    }
                }

                //now that we are here, let's zip all the files in the folder
                if (tallyReport.ZipFilesOnCompletion)
                {
                    ZipFiles(tallyReport);
                }


            }
            public static void CreateExcel(TallyReport tallyReport, CMM.TallyReportGroup reportGroup, CMM.Market[] fileMarketList, CMM.Format[] fileFormatList, int versionNumber = 0)
            {
                CMM.Market cmmMarket = new Market();
                if (fileMarketList.Length > 0)
                {
                    cmmMarket = fileMarketList[0];
                }
                CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(cmmMarket.NielsenMarketID);
                string dateNow = DateTime.Now.ToString();
                string writeStatus = nielsenMarket.TrendReportStatus;
                if (!string.IsNullOrEmpty(writeStatus))
                {
                    writeStatus += System.Environment.NewLine;
                }

                /*****************************************************************************/
                //Check to see if we want to kill the process, if so break from the look
                /*****************************************************************************/
                #region
                tallyReport.CheckKillReportStatus();
                if (!tallyReport.ProcessSuccess)
                {
                    return;
                }
                #endregion


                //before each Report, setup the report ranks
                //first we want to set the market rank with all the data
                FinalData.SetMarketRanks(reportGroup);

                FinalData.SetRanks(reportGroup, fileFormatList);

                //then tag what fields should be shown
                ShowInExcel.SetShowOptions(reportGroup);

                switch (reportGroup.TallyReportGroupID)
                {
                    case CMM.IHeartTrendReports.TALLY_RANKER_SHARE_REPORT_GROUP_ID: //Ranker Share
                        Console.WriteLine("---CREATING EXCEL: RANKER SHARE----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 1. Ranker Share" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: RANKER SHARE-PDF----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 1. Ranker Share - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport, reportGroup);

                        break;
                    case CMM.IHeartTrendReports.TALLY_DAYPART_DEMO_REPORT_GROUP_ID: //Demo
                        Console.WriteLine("---CREATING EXCEL: DAYPART DEMO REPORT----");
                        
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 2. Daypart Demo Report" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: Daypart Demo Report-PDF----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 2. Daypart Demo Report - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport, reportGroup);                        
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID:
                        Console.WriteLine("---CREATING EXCEL: CUME PERSONS TSL----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 3. Cume Persons TSL" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: CUME PERSONS TSL-PDF ----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 3. Cume Persons TSL - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport,reportGroup);
                        
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_DAYPART_REPORT_GROUP_ID:
                        Console.WriteLine("---CREATING EXCEL: CUME DAYPART----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 4. Cume Daypart" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: CUME DAYPART-PDF----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 4. Cume Daypart - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport,reportGroup);
                        
                        break;
                    case CMM.IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID: 
                        Console.WriteLine("---CREATING EXCEL: NEWS TALK----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 5. News/Talk Report" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: NEWS TALK-PDF----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 5. News/Talk Report - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);

                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport, reportGroup);
                        break;
                    case CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID: 
                        Console.WriteLine("---CREATING EXCEL: OWNER REPORT----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 6. Owner Report" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        Console.WriteLine("---CREATING EXCEL: OWNER REPORT-PDF----");
                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 6. Owner Report - PDF" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        CMM.IHeartTrendReports.PDFConvert.Convert_StandardIHeartTrendsReport_ToPDF_Initialize(tallyReport, reportGroup);

                        break;
                    case CMM.IHeartTrendReports.TALLY_QUARTER_REPORT_GROUP_ID:
                        Console.WriteLine("---CREATING EXCEL: QUARTER REPORT----");

                        dateNow = DateTime.Now.ToString();
                        writeStatus = dateNow + " | 7. Quarter Report" + System.Environment.NewLine + writeStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);

                        break;
                    case CMM.IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_GROUP_ID: //Format Rolup
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);
                        break;
                    default: //the rest
                        Create_Standard_Report(tallyReport, reportGroup, fileMarketList, fileFormatList);
                        break;
                }
            }
            public static void Create_Standard_Report(TallyReport tallyReport, CMM.TallyReportGroup reportGroup, CMM.Market[] fileMarketList, CMM.Format[] fileFormatList)
            {

                /****************************************************************/
                //Update the Group We are working with
                /****************************************************************/
                #region
                tallyReport.UpdateProcessingLog("Creating Report Group: " + reportGroup.TabName);
                #endregion

                /****************************************************************/
                //setup variables that we might need to use
                /****************************************************************/
                #region
                int rowIndex = 0;
                int columnIndex = 0;
                int workSheetCounter = -1;
                int startColumn = 0;
                string headerColumnName = "";
                string footerText = GlobalSettings.GetValue(323);
                #endregion

                /****************************************************************/
                //setup variables to track the data filter option
                /****************************************************************/
                #region
                int dataFilterRowStart = 0;
                int dataFilterColStart = 0;
                int datafilterNumRows = 0;
                int dataFilterNumColumns = 0;
                bool HasBookAverage = false;
                #endregion

                /****************************************************************/
                //Get the Nielsen Market to workd with so we know how to display
                //the data
                /****************************************************************/
                #region
                if (tallyReport.IHeartTrendReportMarketID == 0)
                {
                    tallyReport.IHeartTrendReportMarketID = reportGroup.GetNielsenMarketID();
                }
                #endregion

                /****************************************************************/
                //figure out the tabs that we want to build, and if we want to 
                //build a Tab Selector
                /****************************************************************/
                #region
                Excel.TabBuilder[] tabBuilderList = Excel.TabBuilder.BuildTabList(reportGroup, fileMarketList, fileFormatList);
                if (tabBuilderList.Length > 1)
                {
                    if (reportGroup.IncludeTabSelectorList)
                    {
                        startColumn = 1;
                    }
                    else
                    {
                        startColumn = 0;
                    }
                }
                else
                {
                    //if we only have one TAB then there is not reason to 
                    //have the selector
                    reportGroup.IncludeTabSelectorList = false;
                    startColumn = 0;
                }
                #endregion

                try
                {
                    /****************************************************************/
                    //initializer the file
                    /****************************************************************/
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(tallyReport.FullFilePath, true, reportGroup.FontStyleID);
                    cmmExcelFile = AddTrendStyles(cmmExcelFile, reportGroup.FontStyleID);

                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);
                    string writeProcessingStatus = nielsenMarket.TrendReportStatus;

                    /****************************************************************/
                    //loop through the tabs to build, but not CHART ones
                    /****************************************************************/
                    #region
                    CMM.TallyReport.Excel.TabBuilder[] filteredTabBuilder = Array.FindAll(tabBuilderList, x => x.ChartTab == false);

                    for (int tabCounter = 0; tabCounter < filteredTabBuilder.Length; tabCounter++)
                    {
                        /*********************************************************************************/
                        //quick refrence to the tabBuilder and reinitialize starting files
                        /*********************************************************************************/
                        #region
                        Excel.TabBuilder tab = filteredTabBuilder[tabCounter];
                        int totalStationMergeColumns = 0;
                        int originalColumnIndex = 0;
                        int numGroupExcelHeader = 0;
                        columnIndex = -1;
                        rowIndex = -1;
                        #endregion
                        /************************************************************************/
                        //Build/Update the Tab List
                        /************************************************************************/
                        #region
                        workSheetCounter++;

                        /********************************************/
                        //Make sure there is a valid tab name
                        /********************************************/
                        #region
                        int worksheetTabCounter = workSheetCounter + 1;
                        string tabName = tab.TabName;
                        string dateNow = DateTime.Now.ToString();
                        writeProcessingStatus = dateNow + " | --- Tab (" + tab.TabName + ") #" + (tabCounter + 1) + " of " + tabBuilderList.Length + System.Environment.NewLine + writeProcessingStatus;
                        if ((tallyReport.IHeartTrendReport) && (tallyReport.FormatRollupApp.CriticalMassMediaAppID == 0))
                        {
                            nielsenMarket.Update("TrendReportStatus", writeProcessingStatus);
                        }
                        #endregion

                        /********************************************/
                        //Create or Add tab
                        /********************************************/
                        #region
                        if (string.IsNullOrEmpty(tabName))
                        {
                            tabName = "Main";
                        }

                        Console.WriteLine(tabName);

                        if (workSheetCounter == 0)
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }
                        else
                        {
                            cmmExcelFile.NewWorkSheet(workSheetCounter, tabName);
                        }
                        #endregion

                        /********************************************/
                        //Set the ZOOM
                        /********************************************/
                        cmmExcelFile.SetZoom(reportGroup.ZoomPercent);
                        #endregion

                        /************************************************************************/
                        //Create The Tab Selector if
                        /************************************************************************/
                        #region
                        if (reportGroup.IncludeTabSelectorList)
                        {
                            BuildTabSelector(cmmExcelFile, tabBuilderList, tabCounter);
                        }
                        #endregion

                        /************************************************************************/
                        //Write out the Summary Headers, and return the row
                        /************************************************************************/
                        #region
                        rowIndex = WriteSummaryHeader(cmmExcelFile, tab, reportGroup, rowIndex, columnIndex, startColumn);
                        #endregion

                        /************************************************************************/
                        //figure out what column to start at depening on the tabSelector
                        /************************************************************************/
                        #region
                        if (reportGroup.IncludeTabSelectorList)
                        {
                            columnIndex = -1 + startColumn;
                        }

                        #endregion

                        /************************************************************************/
                        //Write Standard Column Headers
                        /************************************************************************/
                        #region
                        WriteStandardColumnHeaders(cmmExcelFile, reportGroup, ref rowIndex, ref columnIndex, ref totalStationMergeColumns);
                        #endregion

                        /************************************************************************/
                        //Book Data Header Rows
                        /************************************************************************/
                        #region
                        WriteBookColumnHeaders(cmmExcelFile, tallyReport, reportGroup, ref rowIndex, ref columnIndex, ref totalStationMergeColumns, ref originalColumnIndex, ref numGroupExcelHeader);
                        #endregion

                        /************************************************************************/
                        //Write out iTrendReport Headers
                        /************************************************************************/
                        #region
                        if (tallyReport.IHeartTrendReport)
                        {
                            cmmExcelFile.MergeColumnData(0, 16, 4, "-->>>  Historical Data -->>>", "", "TALLY_EXCEL_HISTORICAL_NOTE");
                        }
                        #endregion

                        /************************************************************************/
                        //Track Excel Data filter Seettings
                        /************************************************************************/
                        dataFilterColStart = 0;
                        dataFilterNumColumns = columnIndex;

                        /******************************/
                        //Reset column and the new row
                        /******************************/
                        #region
                        if (reportGroup.IncludeTabSelectorList)
                        {
                            columnIndex = -1 + startColumn;
                        }
                        else
                        {
                            columnIndex = -1;
                        }
                        rowIndex++;
                        rowIndex++;
                        #endregion //data header row
                        /************************************************************************/

                        /************************************************************************/
                        //Track the Data Filter Row Start Tracker
                        /************************************************************************/
                        dataFilterRowStart = rowIndex;

                        /**********************************************/
                        //figure out the freeze column
                        /**********************************************/
                        #region
                        int freezeColumn = CMM.TallyReportGroupColumn.GetFreezeColumn(reportGroup.ColumnList);
                        freezeColumn += startColumn;
                        if (freezeColumn >= 0)
                        {
                            cmmExcelFile.FreezePane(rowIndex + 1, freezeColumn + 1);
                        }
                        else
                        {
                            cmmExcelFile.FreezePane(rowIndex + 1, 0);

                        }
                        #endregion

                        /***************************************************************************/
                        //now filter out data based on tab and figure out what order to show it
                        /***************************************************************************/
                        CMM.TallyReportData.ShowData[] stationShowOrderList = CMM.TallyReportData.ShowData.BuildShowOrder(reportGroup, tab, true);
                        CMM.TallyReportData.ShowData[] summaryShowOrderList = CMM.TallyReportData.ShowData.BuildShowOrder(reportGroup, tab, false);
                        CMM.TallyReportData.ShowData previousShowData = new TallyReportData.ShowData();

                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            WriteDataRow(cmmExcelFile, tallyReport, reportGroup, stationShowOrderList, tab, totalStationMergeColumns, true, false, ref previousShowData, ref rowIndex, ref columnIndex, 0, 0);
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {

                                //filter out Market/Format from station show order list
                                for (int summaryCounter = 0; summaryCounter < summaryShowOrderList.Length; summaryCounter++)
                                {
                                    CMM.TallyReportData.ShowData summaryData = summaryShowOrderList[summaryCounter];

                                    CMM.TallyReportData.ShowData[] fiilteredStationShowOrderList = stationShowOrderList;
                                    fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.CMMMarketID == summaryData.CMMMarketID);
                                    fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.StandardDayPartID == summaryData.StandardDayPartID);
                                    fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.EstimateDefinitionID == summaryData.EstimateDefinitionID);
                                    fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.StandardDemoID == summaryData.StandardDemoID);

                                    int ownerID = 0;
                                    int formatID = 0;
                                    switch (reportGroup.SummaryByOption)
                                    {
                                        case TallyReport.SUMMARY_BY_FORMAT:
                                            fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.CMMFormatID == summaryData.CMMFormatID);
                                            formatID = summaryData.CMMFormatID;
                                            break;
                                        case TallyReport.SUMMARY_BY_OWNER:
                                            fiilteredStationShowOrderList = Array.FindAll(fiilteredStationShowOrderList, x => x.CMMOwnerID == summaryData.CMMOwnerID);
                                            ownerID = summaryData.CMMOwnerID;
                                            break;
                                    }
                                    CMM.TallyReportData.ShowData[] finalSummaryData = new TallyReportData.ShowData[1];
                                    finalSummaryData[0] = summaryData;

                                    //smmary row, make a blank line
                                    if (fiilteredStationShowOrderList.Length > 0)
                                    {
                                        WriteDataRow(cmmExcelFile, tallyReport, reportGroup, finalSummaryData, tab, totalStationMergeColumns, false, true, ref previousShowData, ref rowIndex, ref columnIndex, ownerID, formatID);

                                        WriteDataRow(cmmExcelFile, tallyReport, reportGroup, fiilteredStationShowOrderList, tab, totalStationMergeColumns, true, false, ref previousShowData, ref rowIndex, ref columnIndex, 0, 0);
                                        rowIndex++;
                                    }
                                }

                            }
                            else
                            {
                                WriteDataRow(cmmExcelFile, tallyReport, reportGroup, summaryShowOrderList, tab, totalStationMergeColumns, false, false, ref previousShowData, ref rowIndex, ref columnIndex, 0, 0);
                            }
                        }


                        /***************************************************************************/
                        //if we want to add a filter to the Excel File
                        /***************************************************************************/
                        if (reportGroup.AddDataFilterInExcel)
                        {

                            datafilterNumRows = rowIndex;

                            if (tabBuilderList.Length > 1)
                            {
                                dataFilterColStart++;
                            }
                            else
                            {
                                dataFilterNumColumns++;

                            }
                            cmmExcelFile.SetFilter(dataFilterRowStart, rowIndex, dataFilterColStart, dataFilterNumColumns);
                        }

                        /***************************************************************************/
                        //see if any of the books has Average Data
                        /***************************************************************************/
                        HasBookAverage = false;
                        for (int groupBookCounter = 0; groupBookCounter < reportGroup.BookDataList.Length; groupBookCounter++)
                        {
                            CMM.TallyReportGroupBook tempReportGroup = reportGroup.BookDataList[groupBookCounter];
                            if (tempReportGroup.GroupTypeID == CMM.TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS)
                            {
                                HasBookAverage = true;
                            }
                        }

                        if (HasBookAverage)
                        {
                            string writeAverageMessage = "NOTE: Average Data is computed via Nielsen Software and not simply Add and Divide";
                            cmmExcelFile.WriteCellData(rowIndex + 3, freezeColumn + 1, writeAverageMessage, "", "TALLY_NOTE");

                        }

                    }

                    /***************************************************************************/
                    //if we want to show the stations at the bottom of the report
                    /***************************************************************************/
                    if (1 == 2)
                    {
                        if ((reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE) && (reportGroup.SummaryShowStationsBottomOfReport))
                        {
                            rowIndex++;
                            rowIndex++;
                            rowIndex++;
                            rowIndex++;

                            columnIndex = -1;

                            columnIndex++;
                            headerColumnName = "Market";
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, headerColumnName, "center", 0, "TALLY_HEADER");

                            columnIndex++;
                            headerColumnName = "Station";
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, headerColumnName, "center", 0, "TALLY_HEADER");

                            columnIndex++;
                            headerColumnName = "Owner";
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, headerColumnName, "center", 0, "TALLY_HEADER");

                            columnIndex++;
                            headerColumnName = "Format";
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, headerColumnName, "center", 0, "TALLY_HEADER");

                            for (int stationCounter = 0; stationCounter < reportGroup.FinalStationList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = reportGroup.FinalStationList[stationCounter];
                                if (nielsenStation.ValidRecord)
                                {
                                    rowIndex++;
                                    columnIndex = -1;

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.CMMMarket.MarketName);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.NielsenStationName);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.CMMOwner.OwnerName);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.CMMFormat.FormatName);


                                }
                            }
                        }
                    }
                    #endregion


                    /******************************/
                    //let's do the chart tab
                    /******************************/
                    workSheetCounter = Create_Chart_Tab(tallyReport, reportGroup, cmmExcelFile, workSheetCounter, tabBuilderList);

                    /******************************/
                    //let's do the chart tab
                    /******************************/
                    if (reportGroup.TallyReportGroupID == CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID)
                    {

                        workSheetCounter = Create_StationList_Tab(tallyReport, reportGroup, cmmExcelFile, workSheetCounter);
                    }

                    /******************************/
                    //save the file
                    /******************************/
                    cmmExcelFile.Save();

                    /******************************/
                    //set the processing essage
                    /******************************/
                    tallyReport.ProcessSuccess = true;
                }
                catch (Exception ex)
                {
                    Log log = new Log("CMM.TallyReport.Excel.CreateExcel", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.StackTrace);
                    log.AddNote("ReportID: ", tallyReport.TallyReportID);
                    log.AddNote("Report Group ID: ", reportGroup.TallyReportGroupID);
                    int nielsenMarketID = reportGroup.GetNielsenMarketID();
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);
                    log.AddNote("Nielsen Market ID: ", nielsenMarket.NielsenMarketID);
                    log.AddNote("Nielsen Market: ", nielsenMarket.NielsenMarketName);
                    log.sendEmail = true;
                    log.ErrorLog();


                    tallyReport.ProcessSuccess = false;
                    tallyReport.ProcessErrorMessage = ex.Message;
                }
            }
            public static int Create_Chart_Tab(TallyReport tallyReport, TallyReportGroup reportGroup, CMM.CMMExcel cmmExcelFile, int workSheetCounter, TabBuilder[] tabBuilderList)
            {
                int chartTabCounter = 0;


                /***************************************************************************************/
                //Update Processing Log
                /***************************************************************************************/
                tallyReport.UpdateProcessingLog("Creating Charts");

                /***************************************************************************************/
                //Pre-Load some variables
                /***************************************************************************************/
                int nielsenMarketID = reportGroup.GetNielsenMarketID();
                CMM.StationCompetitor[] masterCompetitorList = CMM.StationCompetitor.CompleteList();

                /***************************************************************************************/
                //Loopt thorugh all Chart Options and build charts
                /***************************************************************************************/
                for (int chartCounter = 0; chartCounter < reportGroup.ChartList.Length; chartCounter++)
                {

                    /***************************************************************************************/
                    //Variables
                    /***************************************************************************************/
                    #region
                    CMM.NielsenStation[] chartStationTabList = null;
                    string masterStationName = "";
                    CMM.Station cmmStation = null;
                    CMM.NielsenStation nielsenStation = null;
                    CMM.StationCompetitor[] stationCompetitorList = null;
                    CMM.NielsenStation[] chartNielsenStationList = null;
                    int nielsenStationCounter = -1;
                    string chartTabName = "";
                    string chartTitle = "";
                    int rowIndex = 0;
                    int columnIndex = 0;
                    string groupChartTitle = "";
                    #endregion

                    /***************************************************************************************/
                    //Get Refreence to char to build and get the title of the chart
                    /***************************************************************************************/
                    TallyReportGroupChart groupChart = reportGroup.ChartList[chartCounter];
                    groupChartTitle = groupChart.WriteChartTitle(reportGroup);

                    /***************************************************************************************/
                    //Load the data needed for the chart
                    /***************************************************************************************/
                    #region
                    CMM.TallyReportGroupBook groupBook = TallyReportGroupBook.Find(reportGroup.BookDataList, groupChart.TallyReportGroupBookID);
                    CMM.TallyReportGroupDemo groupDemo = new TallyReportGroupDemo(groupChart.TallyReportGroupDemoID);
                    CMM.TallyDemoStandard demoStandard = new TallyDemoStandard(groupDemo.TallyDemoStandardID);

                    CMM.TallyReportGroupEstimate groupEstimate = new TallyReportGroupEstimate(groupChart.TallyReportGroupEstimateID);
                    CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(groupEstimate.TallyEstimateDefinitionID);

                    CMM.TallyReportGroupDayPart groupDayPart = new TallyReportGroupDayPart(groupChart.TallyReportGroupDayPartID);
                    CMM.TallyDayPartStandard daypartStandard = new TallyDayPartStandard(groupDayPart.TallyDayPartStandardID);
                    #endregion

                    /***************************************************************************************/
                    //Get the list of stations we want a separate tab for
                    /***************************************************************************************/
                    chartStationTabList = GetChartStationTabList(reportGroup, groupChart);

                    /***************************************************************************************/
                    //For each of the iHM Stations, figure out which ones to keep
                    //this includes all the Competitor Stations for iHM Stations
                    /***************************************************************************************/
                    for (int stationCounter = 0; stationCounter < chartStationTabList.Length; stationCounter++)
                    {
                        /****************************************/
                        //For each station, get reference to Nielsen
                        //Station and CMM Station, and easy reference
                        // to station Name and reset variables
                        /****************************************/
                        nielsenStationCounter = -1; //reset
                        rowIndex = 0;
                        columnIndex = 0;
                        int maxChartRowIndex = 0;
                        int maxChartColumnIndex = 0;

                        switch (groupChart.ChartType)
                        {
                            case TallyReport.CHART_TYPE_COMBINED_IHEART_ONLY:
                                nielsenStation = chartStationTabList[stationCounter];
                                cmmStation = nielsenStation.CMMStation;
                                masterStationName = "iHM Stations";

                                /********************************************************************************/
                                //we'll setup the chart to be only the iHeart Stations
                                /********************************************************************************/
                                chartNielsenStationList = Array.FindAll(reportGroup.FinalStationList, x => x.CMMStation.OwnerID == Globals.OWNER_IHEARTMEDIA);

                                /****************************************/
                                //Get Chart Name
                                /****************************************/
                                chartTabCounter++;
                                chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " " + masterStationName;
                                chartTabName = Functions.cmm_left(chartTabName, 30);

                                chartTitle = masterStationName + " - " + groupChartTitle;

                                break;
                            case TallyReport.CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS:
                                nielsenStation = chartStationTabList[stationCounter];
                                cmmStation = nielsenStation.CMMStation;
                                masterStationName = cmmStation.StationName;

                                /********************************************************************************/
                                //Fromm the master competitor list, get a list of the competitor stations
                                //and their relative Nielsen Counter Parts, + the original
                                /********************************************************************************/
                                stationCompetitorList = CMM.StationCompetitor.GetCompetitorStationListByStation(masterCompetitorList, cmmStation.StationID);
                                chartNielsenStationList = new CMM.NielsenStation[1];

                                /****************************************/
                                //Add the ORIGINAL iHM Station
                                /****************************************/
                                nielsenStationCounter++;
                                chartNielsenStationList[nielsenStationCounter] = nielsenStation;

                                /****************************************/
                                //Add all the Competitors
                                /****************************************/
                                for (int counter = 0; counter < stationCompetitorList.Length; counter++)
                                {
                                    /***************************************************************************************/
                                    //Get Refrence tothe competitor Station
                                    /***************************************************************************************/
                                    CMM.StationCompetitor stationCompetitor = stationCompetitorList[counter];

                                    /***************************************************************************************/
                                    //Loop through all the competitor stations and add them to the chart list
                                    /***************************************************************************************/
                                    for (int nielsenCounter = 0; nielsenCounter < reportGroup.FinalStationList.Length; nielsenCounter++)
                                    {
                                        CMM.NielsenStation findStation = reportGroup.FinalStationList[nielsenCounter];
                                        if (findStation.CMMStation.StationID == stationCompetitor.CompetitorStationID)
                                        {
                                            Array.Resize(ref chartNielsenStationList, chartNielsenStationList.Length + 1);
                                            nielsenStationCounter++;
                                            chartNielsenStationList[nielsenStationCounter] = findStation;
                                        }
                                    }
                                }

                                /****************************************/
                                //Get Chart Name
                                /****************************************/
                                chartTabCounter++;
                                chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " " + masterStationName;
                                chartTabName = Functions.cmm_left(chartTabName, 30);

                                chartTitle = masterStationName + " w/Competitors - " + groupChartTitle;
                                break;
                            case TallyReport.CHART_TYPE_COMBINED_ALL_STATIONS:
                                nielsenStation = chartStationTabList[stationCounter];
                                masterStationName = "All Stations";

                                /****************************************/
                                //For this type, it's all stations
                                /****************************************/
                                chartNielsenStationList = Array.FindAll(reportGroup.FinalStationList, x => x.InternalNielsenStationID > 0);
                                
                                /****************************************/
                                //Get Chart Name
                                /****************************************/
                                chartTabCounter++;
                                chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " " + masterStationName;
                                chartTabName = Functions.cmm_left(chartTabName, 30);

                                chartTitle = masterStationName + " - " + groupChartTitle;

                                break;

                        }

                        /****************************************/
                        //Create New Worksheet
                        /****************************************/
                        workSheetCounter++;
                        cmmExcelFile.NewWorkSheet(workSheetCounter, chartTabName);

                        /************************************************************************/
                        //Create The Tab Selector if
                        /************************************************************************/
                        #region
                        if (reportGroup.IncludeTabSelectorList)
                        {
                            BuildTabSelector(cmmExcelFile, tabBuilderList, workSheetCounter);
                        }
                        #endregion

                        /****************************************/
                        //don't freeze anything, Hide Grid Lines
                        /****************************************/
                        cmmExcelFile.FreezePane(0, 0);
                        cmmExcelFile.HideGridLines();

                        /****************************************/
                        //get easy access to worksheet
                        /****************************************/
                        IWorksheet worksheet = cmmExcelFile.CMMWorkbook.Worksheets[workSheetCounter];

                        /****************************************/
                        // Add Chart at a specified position
                        // Assign Chart title
                        /****************************************/
                        #region
                        int chartStart = 20;
                        int chartWidth = 1000;

                        if ((reportGroup.IncludeTabSelectorList))
                        {
                            chartStart = 150;
                            chartWidth = 900;
                        }
                        IShape shape = worksheet.Shapes.AddChart(GrapeCity.Documents.Excel.Drawing.ChartType.LineMarkers, chartStart, 20, chartWidth, 500);
                        shape.Chart.ChartTitle.Text = chartTitle;
                        shape.Chart.ChartTitle.Font.Name = "Century Gothic";
                        shape.Chart.ChartTitle.Font.Bold = true;
                        shape.Chart.ChartTitle.Font.Size = 20;
                        #endregion

                        /****************************************/
                        // For the X (Horizontal Axis, set options
                        /****************************************/
                        #region
                        IAxis category_axis = shape.Chart.Axes.Item(AxisType.Category);
                        category_axis.HasMajorGridlines = true;
                        category_axis.TickLabels.Font.Name = "Century Gothic";
                        category_axis.TickLabels.Font.Size = 11;
                        category_axis.TickLabels.Font.Bold = true;

                        IAxis value_axis = shape.Chart.Axes.Item(AxisType.Value);
                        value_axis.HasMajorGridlines = true;
                        value_axis.TickLabels.Font.Name = "Century Gothic";
                        value_axis.TickLabels.Font.Size = 11;
                        value_axis.TickLabels.Font.Bold = true;

                        shape.Chart.Legend.Font.Name = "Century Gothic";
                        shape.Chart.Legend.Font.Size = 11;
                        shape.Chart.Legend.Font.Bold = true;
                        #endregion

                        /****************************************/
                        // This will create the 0 - 1 Cell to
                        // be blank
                        /****************************************/
                        rowIndex = 0;
                        columnIndex = 1;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "TALLY_CHART_DATA"); //TALLY_CHART_DATA

                        /****************************************/
                        // Write the Station Name Header
                        /****************************************/
                        for (int competitorCounter = 0; competitorCounter < chartNielsenStationList.Length; competitorCounter++)
                        {
                            NielsenStation tempNielsenStation = chartNielsenStationList[competitorCounter];
                            string writeStationName = tempNielsenStation.CMMStation.StationName;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeStationName, "", "TALLY_CHART_DATA"); //TALLY_CHART_DATA
                        }

                        /****************************************/
                        //write data for each book (and Station)
                        /****************************************/
                        for (int bookCounter = 0; bookCounter < groupBook.NielsenCalenderList.Length; bookCounter++)
                        {
                            /****************************************/
                            //get the book we are workgin with
                            //and the book anme
                            /****************************************/
                            CMM.NielsenCalendar nielsenCalendar = groupBook.NielsenCalenderList[bookCounter];

                            /****************************************/
                            //Reset Row/column Numbers
                            /****************************************/
                            rowIndex++; //One after the main row
                            columnIndex = 1; //Calendar name is always the first column

                            /****************************************/
                            //Write Column/Book Name
                            /****************************************/
                            string writeBookName = nielsenCalendar.WriteCalendarFullDate(tallyReport.IHeartTrendReportMarketID);
                            //writeBookName = Functions.cmm_replace(writeBookName, " ", "\n");

                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeBookName, "", "TALLY_CHART_DATA"); //TALLY_CHART_DATA

                            /****************************************/
                            //For each Calendar....write out the data
                            /****************************************/
                            for (int competitorCounter = 0; competitorCounter < chartNielsenStationList.Length; competitorCounter++)
                            {
                                /****************************************/
                                //Quick Access to the station
                                /****************************************/
                                NielsenStation tempNielsenStation = chartNielsenStationList[competitorCounter];

                                /****************************************/
                                //Set new column
                                /****************************************/
                                columnIndex++;

                                /****************************************/
                                //Get the data for that station
                                /****************************************/
                                FinalData[] filteredBookData = TallyReportData.FinalData.FilterOutBookData(reportGroup.ReportData.FinalDataList, nielsenCalendar.NielsenCalendarID);
                                CMM.TallyReportData.FinalData finalData = TallyReportData.FinalData.GetFinalData(filteredBookData, 0, tempNielsenStation.InternalNielsenStationID, estimateDefinition.TallyEstimateDefinitionID, daypartStandard.TallyDayPartStandardID, demoStandard.TallyDemoStandardID, 0, false);

                                /****************************************/
                                //Set Data Value
                                /****************************************/
                                double finalDataValue = finalData.Value;
                                if (finalDataValue < 0)
                                {
                                    finalDataValue = -.05;
                                }

                                /****************************************/
                                //Write the Value
                                /****************************************/
                                WriteEstimateValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, finalDataValue, groupEstimate.TallyEstimateDefinitionID, "TALLY_CHART_DATA", true); //TALLY_CHART_DATA
                            }

                        }

                        /****************************************/
                        //Set the MAX Column/Row Indexes
                        /****************************************/
                        maxChartRowIndex = rowIndex + 1;
                        maxChartColumnIndex = columnIndex + 1;

                        /****************************************/
                        //Create Chart Data based on all of the
                        //Stations and Calendars
                        /****************************************/
                        shape.Chart.SeriesCollection.Add(worksheet.Range[0, 1, maxChartRowIndex, chartNielsenStationList.Length + 1], RowCol.Columns, true, true);

                        /****************************************/
                        //Loop through all the stations and see
                        //if we can't find a station (iHMN) and 
                        //make special formation
                        /****************************************/
                        #region
                        int iHeartStationCounter = 0;
                        for (int chartStationCounter = 0; chartStationCounter < chartNielsenStationList.Length; chartStationCounter++)
                        {
                            /****************************************/
                            // Get the station we are working with
                            /****************************************/
                            NielsenStation tempNielsenStation = chartNielsenStationList[chartStationCounter];
                            string findStationName = tempNielsenStation.CMMStation.StationName;

                            /****************************************/
                            // Loop through all the pre-built series
                            // based on the range, and look to see if
                            //we can find iHM and make special formating
                            /****************************************/
                            for (int seriesCounter = 0; seriesCounter < shape.Chart.SeriesCollection.Count; seriesCounter++)
                            {
                                /****************************************/
                                // Quick Access to series
                                /****************************************/
                                ISeries iSeries = shape.Chart.SeriesCollection[seriesCounter];

                                /****************************************/
                                //Get the formula, which should have the 
                                //station name in it....DION HACK
                                /****************************************/
                                string cellName = iSeries.Name;

                                #region"
                                /****************************************/
                                //If we found the station string, check to 
                                //see if it's also an iHM Station
                                //and apply appropriate Formating
                                /****************************************/
                                if (cellName == findStationName)
                                {
                                    if (tempNielsenStation.CMMStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                                    {
                                        iHeartStationCounter++;
                                        switch (groupChart.ChartType)
                                        {
                                            case TallyReport.CHART_TYPE_COMBINED_ALL_STATIONS:
                                                iSeries.Format.Line.Weight = 2;
                                                iSeries.Format.Line.Color.RGB = System.Drawing.Color.Red;
                                                iSeries.MarkerFormat.Line.Weight = 4;
                                                iSeries.MarkerFormat.Line.Color.RGB = System.Drawing.Color.Red;
                                                break;
                                            case TallyReport.CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS:
                                                if (iHeartStationCounter == 1)
                                                {
                                                    iSeries.Format.Line.Weight = 6;
                                                    iSeries.Format.Line.Color.RGB = System.Drawing.Color.Red;
                                                    iSeries.MarkerFormat.Line.Weight = 8;
                                                    iSeries.MarkerFormat.Line.Color.RGB = System.Drawing.Color.Red;
                                                }
                                                else
                                                {
                                                    iSeries.Format.Line.Weight = 2;
                                                    iSeries.Format.Line.Color.RGB = System.Drawing.Color.Red;
                                                    iSeries.MarkerFormat.Line.Weight = 4;
                                                    iSeries.MarkerFormat.Line.Color.RGB = System.Drawing.Color.Red;
                                                }
                                                break;
                                            case TallyReport.CHART_TYPE_COMBINED_IHEART_ONLY:
                                                //iSeries.Format.Line.Weight = 2;
//                                                iSeries.Format.Line.Color.RGB = System.Drawing.Color.Red;
  //                                              iSeries.MarkerFormat.Line.Weight = 4;
    //                                            iSeries.MarkerFormat.Line.Color.RGB = System.Drawing.Color.Red;
                                                break;


                                        }
                                    }

                                }
                                #endregion
                            }
                        }
                        #endregion
                    }
                }

                /***************************************************************************************/
                //All Done, return worksheet counter
                /***************************************************************************************/
                return workSheetCounter;
            }
            public static NielsenStation[] GetChartStationTabList(TallyReportGroup reportGroup, TallyReportGroupChart groupChart)
            {
                CMM.NielsenStation[] chartStationList = null;

                /***************************************************************************************/
                //Based on Chart Type, get the information needed
                /***************************************************************************************/
                switch (groupChart.ChartType)
                {
                    case TallyReport.CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS:
                        #region

                        /***************************************************************************************/
                        //Based on Master Station List, filter out only the iHM Stations
                        /***************************************************************************************/
                        chartStationList = Array.FindAll(reportGroup.FinalStationList, x => x.CMMOwner.OwnerID == Globals.OWNER_IHEARTMEDIA);
                        #endregion
                        break;
                    case TallyReport.CHART_TYPE_COMBINED_ALL_STATIONS:
                    case TallyReport.CHART_TYPE_COMBINED_IHEART_ONLY:
                        chartStationList = new NielsenStation[1];
                        chartStationList[0] = new NielsenStation();
                        break;

                }

                return chartStationList;
            }

            public static int Create_StationList_Tab(TallyReport tallyReport, TallyReportGroup reportGroup, CMM.CMMExcel cmmExcelFile, int workSheetCounter)
            {

                /***************************************************************************************/
                //Update Processing Log
                /***************************************************************************************/
                tallyReport.UpdateProcessingLog("Creating Station List");

                #region
                workSheetCounter++;
                int rowIndex = 0; //reset the row counter
                int columnIndex = -1;
                cmmExcelFile.NewWorkSheet(workSheetCounter, "Station Log");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Nielsen\nStationID", "", 120);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 120);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "", 250);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Owner", "", 400);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "", 250);

                for (int counter = 0; counter < reportGroup.FinalStationList.Length; counter++)
                {
                    CMM.NielsenStation nielsenStation =reportGroup.FinalStationList[counter];

                    rowIndex++;
                    columnIndex = -1;
                    string stationName = "N/A";
                    string marketName = "N/A";
                    string ownerName = "N/A";
                    string formatName = "N/A";

                    if (nielsenStation.CMMStation !=null)
                    {
                        stationName = nielsenStation.CMMStation.StationName;
                    }

                    if (nielsenStation.CMMMarket != null)
                    {
                        marketName = nielsenStation.CMMMarket.MarketName;
                    }

                    if (nielsenStation.CMMOwner != null)
                    {
                        ownerName = nielsenStation.CMMOwner.OwnerName;
                    }

                    if (nielsenStation.CMMFormat != null)
                    {
                        formatName = nielsenStation.CMMFormat.FormatName;
                    }
                    //nielsen Stationid
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, nielsenStation.InternalNielsenStationID);

                    //Station
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationName);


                    //market
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex,marketName);

                    //owner
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex,ownerName);

                    //format
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, formatName);


                }

                cmmExcelFile.SetFilter(0, rowIndex, 0, columnIndex + 1);
                #endregion
                /***************************************************************************************/
                //All Done, return worksheet counter
                /***************************************************************************************/
                return workSheetCounter;
            }


            public static int Create_Error_Tab(TallyReport tallyReport, TallyReportGroup reportGroup, CMM.CMMExcel cmmExcelFile, int workSheetCounter)
            {
                return workSheetCounter;

                string writeProcessingMessage = "";
                int rowIndex = 0;
                int columnIndex = 0;

                #region
                workSheetCounter++;
                rowIndex = 0; //reset the row counter
                columnIndex = -1;
                cmmExcelFile.NewWorkSheet(workSheetCounter, "Error Log");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Error Code", "", 150);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Error Message", "", 500);
                #endregion

                return workSheetCounter;
            }
            public static void ZipFiles(TallyReport tallyReport)
            {
                //zip up all the files that were created

                string zipFileName = tallyReport.ReportName;
                zipFileName = Functions.CleanFileName(tallyReport.ReportName);
                zipFileName += ".zip";

                //build the final zip
                string zipPath = tallyReport.GetZipFolderPath();
                string zipCompletePathFileName = zipPath + zipFileName;

                try
                {
                    //delete the folder if it already exists
                    Functions.FileRemove(zipCompletePathFileName);

                    //get the files in the folder
                    FileInfo[] excelFileList = new DirectoryInfo(tallyReport.FolderName).GetFiles();

                    if (excelFileList.Length == 0)
                    {
                        //now remove the temp folder
                        tallyReport.FileName = "";
                        tallyReport.ProcessSuccess = false;
                        return;
                    }

                    //else
                    ZipFile.CreateFromDirectory(tallyReport.FolderName, zipCompletePathFileName);


                    tallyReport.FileName = zipFileName;

                    //make sure we have the folder clean
                    if (tallyReport.IHeartTrendReport)
                    {
                        CMM.IHeartTrendReports.MasterReports.CleanFolder(tallyReport);
                    }
                }
                catch
                {

                }


                //now delete the folder
                CMM.Functions.RemoveDirectory(tallyReport.FolderName, true);
            }
            #endregion

            /*******************************************************************************************************/
            /*  WRITE OUT DATA */
            /*******************************************************************************************************/
            #region
            public static void WriteEstimateValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, int rowIndex, int columnIndex, double estimateValue, int tallyEstimateDefinitionID, string writeStyle, bool isStationData)
            {
                string displayExcelType = "";
                bool wholeNumber = false;

                #region
                TallyEstimateDefinition estimateDefinition = TallyEstimateDefinition.Find(reportGroup.EstimateDefinitionList, tallyEstimateDefinitionID);
                displayExcelType = CMM.TallyEstimateDefintionDisplayType.ExcelType(estimateDefinition.DisplayFormat);
                #endregion


                if ((estimateValue < 0) || (double.IsNaN(estimateValue)))
                {

                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);

                    return;

                }

                if (isStationData)
                {

                    if (wholeNumber)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(estimateValue), displayExcelType, writeStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, displayExcelType, writeStyle);

                    }
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", writeStyle);
                }

            }
            public static void WriteRankValue(CMMExcel cmmExcelFile, double scoreValue, int rowIndex, int columnIndex, int rankValue, bool rankTie, bool showTies, string writeStyle, bool isStationData)
            {
                //scoreValue is only used to determine if we want to write anything
                if ((scoreValue < 0) || (double.IsNaN(scoreValue)))
                {
                    if (isStationData)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                    }
                    return;

                }

                //if we don't havea rank value
                if (rankValue == -1)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                    return;
                }

                //if we have good data
                if (isStationData)
                {
                    if (showTies)
                    {
                        if (rankTie)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank-tie", writeStyle);
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                        }

                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                    }
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                }

            }


            public static void WriteDifferenceValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, int rowIndex, int columnIndex, double estimateValue, int tallyEstimateDefinitionID, string writeStyle, bool isStationData)
            {
                string displayExcelType = "";
                bool wholeNumber = false;

                #region
                TallyEstimateDefinition estimateDefinition = TallyEstimateDefinition.Find(reportGroup.EstimateDefinitionList, tallyEstimateDefinitionID);
                displayExcelType = CMM.TallyEstimateDefintionDisplayType.ExcelType(estimateDefinition.DisplayFormat);

                #endregion

                //if we don't have a valid
                if (estimateValue == -999999)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    return;
                }

                if ((double.IsNaN(estimateValue)))
                {
                    estimateValue = 0;
                }

                if (wholeNumber)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(estimateValue), displayExcelType, writeStyle);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, displayExcelType, writeStyle);

                }

            }
            public static void WritePercentageValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, int rowIndex, int columnIndex, double percentageValue, string writeStyle, bool isStationData)
            {

                if (percentageValue == -999999)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    return;
                }
                if (isStationData)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageValue, "percent-one-decimal", writeStyle);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageValue, "percent-one-decimal", writeStyle);
                }
            }


            public static void WriteAverageEstimateValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, int rowIndex, int columnIndex, double estimateValue, int tallyEstimateDefinitionID, string writeStyle, bool isStationData)
            {
                string displayExcelType = "";
                bool wholeNumber = false;

                #region
                TallyEstimateDefinition estimateDefinition = TallyEstimateDefinition.Find(reportGroup.EstimateDefinitionList, tallyEstimateDefinitionID);
                displayExcelType = CMM.TallyEstimateDefintionDisplayType.ExcelType(estimateDefinition.DisplayFormat);

                #endregion


                if ((estimateValue < 0) || (double.IsNaN(estimateValue)) || (!estimateDefinition.AllowAverages))
                {
                    estimateValue = 0; // -0.001;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    return;
                }

                if (wholeNumber)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(estimateValue), displayExcelType, writeStyle);
                    cmmExcelFile.CellWidth(90);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, displayExcelType, writeStyle);
                    cmmExcelFile.CellWidth(90);

                }

            }
            public static void WriteAverageRankValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, double scoreValue, int rowIndex, int columnIndex, int rankValue, bool rankTie, bool showTies, string writeStyle, bool isStationData, int tallyEstimateDefinitionID)
            {
                #region
                TallyEstimateDefinition estimateDefinition = TallyEstimateDefinition.Find(reportGroup.EstimateDefinitionList, tallyEstimateDefinitionID);

                #endregion
                //scoreValue is only used to determine if we want to write anything
                if ((scoreValue < 0) || (double.IsNaN(scoreValue)) || (!estimateDefinition.AllowAverages))
                {
                    if (isStationData)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                    }
                    return;

                }

                //dion
                isStationData = true;

                //if we have good data
                if (isStationData)
                {
                    if (showTies)
                    {
                        if (rankTie)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank-tie", writeStyle);
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                        }

                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                    }
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                }

            }

            public static void WriteSummaryValue(TallyReportGroup reportGroup, CMMExcel cmmExcelFile, int rowIndex, int columnIndex, double estimateValue, int tallyEstimateDefinitionID, string writeStyle, bool isStationData)
            {
                string displayExcelType = "";
                bool wholeNumber = false;

                #region
                TallyEstimateDefinition estimateDefinition = TallyEstimateDefinition.Find(reportGroup.EstimateDefinitionList, tallyEstimateDefinitionID);
                displayExcelType = CMM.TallyEstimateDefintionDisplayType.ExcelType(estimateDefinition.DisplayFormat);

                #endregion

                if ((estimateValue < 0) || (double.IsNaN(estimateValue)))
                {
                    estimateValue = -0.1;
                }

                if (!isStationData)
                {

                    if (wholeNumber)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(estimateValue), displayExcelType, writeStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, estimateValue, displayExcelType, writeStyle);

                    }
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", writeStyle);
                }

            }
            public static void WriteSummaryRankValue(CMMExcel cmmExcelFile, double scoreValue, int rowIndex, int columnIndex, int rankValue, bool rankTie, bool showTies, string writeStyle, bool isStationData)
            {
                //scoreValue is only used to determine if we want to write anything
                if ((scoreValue < 0) || (double.IsNaN(scoreValue)))
                {
                    if (isStationData)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "~", "center", writeStyle);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                    }
                    return;

                }

                //if we have good data
                if (!isStationData)
                {
                    if (showTies)
                    {
                        if (rankTie)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank-tie", writeStyle);
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                        }

                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue, "rank", writeStyle);
                    }
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                }

            }

            #endregion

            /*******************************************************************************************************/
            /*  WRITE OUT HEADERS */
            /*******************************************************************************************************/
            #region
            public static int WriteSummaryHeader(CMM.CMMExcel cmmExcelFile, Excel.TabBuilder tab, CMM.TallyReportGroup reportGroup, int rowIndex, int columnIndex, int startColumn)
            {
                CMM.TallyEstimateDefinition estimate = new TallyEstimateDefinition();
                string estimateDisplayName = "";
                string headerColumnName = "";

                if (tab.CMMMarketID > 0)
                {
                    CMM.Market cmmMarket = new Market(tab.CMMMarketID);
                    headerColumnName = "Market: " + cmmMarket.MarketName + " (Home To Metro - Only)";
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.CMMFormatID > 0)
                {
                    CMM.Format cmmFormat = new Format(tab.CMMFormatID);
                    headerColumnName = "Format: " + cmmFormat.FormatName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.CMMOwnerID > 0)
                {
                    CMM.Owner cmmOwner = new Owner(tab.CMMOwnerID);
                    headerColumnName = "Owner: " + cmmOwner.OwnerName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.InternalNielsenStationID > 0)
                {
                    CMM.NielsenStation nielsenStation = NielsenStation.FindByInternalNielsenStationID(reportGroup.FinalStationList, tab.InternalNielsenStationID);
                    headerColumnName = "Station: " + nielsenStation.NielsenStationName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.CMMDemoID > 0)
                {
                    CMM.TallyDemoStandard demo = new TallyDemoStandard(tab.CMMDemoID);
                    headerColumnName = "Demo: " + demo.DemoStandardName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.CMMDayPartID > 0)
                {
                    CMM.TallyDayPartStandard dayPart = new TallyDayPartStandard(tab.CMMDayPartID);
                    headerColumnName = "Daypart: " + dayPart.DisplayName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }
                if (tab.CMMEstimateID > 0)
                {
                    estimate = new TallyEstimateDefinition(tab.CMMEstimateID);
                    estimateDisplayName = estimate.GetDisplayName(); ;
                    headerColumnName = "Estimate: " + estimateDisplayName;
                    rowIndex++;
                    columnIndex = startColumn;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                    cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");
                }

                /******************************************/
                //Write out the Report Ran Date Header
                /******************************************/
                rowIndex++;
                columnIndex = startColumn;
                headerColumnName = "Report Run: " + Functions.cmm_date(Functions.Today());
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, headerColumnName, "", "");
                cmmExcelFile.MergeColumnData(rowIndex, columnIndex, 3, headerColumnName, "", "");

                /**********************************************/
                //Couple blank rows between summary and data
                /**********************************************/
                rowIndex++;
                rowIndex++;


                return rowIndex;
            }

            public static void WriteStandardColumnHeaders(CMM.CMMExcel cmmExcelFile, CMM.TallyReportGroup reportGroup, ref int rowIndex, ref int columnIndex, ref int totalStationMergeColumns)
            {
                string headerColumnName = "";
                for (int standardColumnCounter = 0; standardColumnCounter < reportGroup.ColumnList.Length; standardColumnCounter++)
                {
                    CMM.TallyReportGroupColumn tallyReportGroupColumn = reportGroup.ColumnList[standardColumnCounter];
                    CMM.TallyColumnStandard tallyColumnStandard = tallyReportGroupColumn.StandardColumn;

                    if (ShowColumn(reportGroup, null, tallyColumnStandard.ColumnDataType))
                    {
                        columnIndex++;
                        totalStationMergeColumns++;
                        headerColumnName = tallyColumnStandard.GetExcelColumnName();
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "center", tallyColumnStandard.ColumnWidth, "TALLY_HEADER");
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "", "center", tallyColumnStandard.ColumnWidth, "TALLY_HEADER");
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", tallyColumnStandard.ColumnWidth, "TALLY_HEADER");
                    }
                }
            }

            public static void WriteBookColumnHeaders(CMM.CMMExcel cmmExcelFile, CMM.TallyReport tallyReport, CMM.TallyReportGroup reportGroup, ref int rowIndex, ref int columnIndex, ref int totalStationMergeColumns, ref int originalColumnIndex, ref int numGroupExcelHeader)
            {
                string mergeHeaderColumnName = "";
                int mergeColumns = 0;
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);
                if (nielsenMarket.NielsenMarketID == 0)
                {
                    nielsenMarket = new NielsenMarket(3); //PPM
                }
                for (int groupBookCounter = 0; groupBookCounter < reportGroup.BookDataList.Length; groupBookCounter++)
                {
                    /*********************************************************/
                    //get the book to work with and initialize some values
                    /*********************************************************/
                    #region
                    TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[groupBookCounter];
                    string headerBookName = reportGroupBook.AverageBookHeaderName;

                    int groupExcelHeaderColumns = 0;
                    int originalExcelHeaderColumnIndex = columnIndex + 1;
                    #endregion

                    /*********************************************************/
                    //now loop through each one of those books
                    /*********************************************************/
                    if (reportGroupBook.HasQuarterData)
                    {
                        for (int quarterCounter = 0; quarterCounter < reportGroupBook.QuartersList.Length; quarterCounter++)
                        {
                            CMM.TallyReport.Quarters quarter = reportGroupBook.QuartersList[quarterCounter];

                            /*********************************************************/
                            //Sort It by Month and then Year
                            /*********************************************************/
                            CMM.NielsenCalendar[] quarterNielsenCalendarList = quarter.NielsenCalendarList;
                            quarterNielsenCalendarList = quarterNielsenCalendarList.OrderBy(t => t.BookYear).ThenBy(t => t.BookMonth).ToArray();

                            /*********************************************************/
                            //based on the calendar list, get the start and end calendars and then create the HEADER NAME
                            /*********************************************************/
                            #region
                            CMM.NielsenCalendar startNielsenCalendar = quarterNielsenCalendarList[0];
                            CMM.NielsenCalendar endNielsenCalendar = quarterNielsenCalendarList[quarterNielsenCalendarList.Length - 1];

                            string mergeColumnName = startNielsenCalendar.WriteCalendarQuarterDate();
                            string mergeDateRange = Functions.cmm_date_NoYear(startNielsenCalendar.WeekStartDate) + " - " + Functions.cmm_date_NoYear(endNielsenCalendar.WeekEndDate);
                            #endregion

                            /*********************************************************/
                            //Write out the Header
                            /*********************************************************/
                            mergeColumns = 0;
                            originalColumnIndex = columnIndex + 1;

                            cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, mergeColumnName, "", "TALLY_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex + 1, 200);
                            cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex + 1, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");


                            /*********************************************************/
                            //Estatime/Market Rank/Report Rank Options
                            /*********************************************************/
                            #region
                            WriteStandardValueHeader(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            WriteHeaderMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            WriteHeaderReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            #endregion

                            /*********************************************************/
                            //create a merge for that book with the book name
                            /*********************************************************/
                            if (mergeColumns > 0)
                            {
                                cmmExcelFile.MergeColumnData(rowIndex, originalColumnIndex, mergeColumns, mergeColumnName, "", "TALLY_HEADER");
                                cmmExcelFile.MergeColumnData(rowIndex + 1, originalColumnIndex, mergeColumns, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");
                            }
                        }
                    }
                    else
                    {
                        if (reportGroupBook.HasBookAverageData)
                        {
                            /*********************************************************/
                            //based on the calendar list, get the start and end calendars and then create the HEADER NAME
                            /*********************************************************/
                            #region
                            CMM.NielsenCalendar startNielsenCalendar = reportGroupBook.NielsenCalenderList[0];
                            CMM.NielsenCalendar endNielsenCalendar = reportGroupBook.NielsenCalenderList[reportGroupBook.NielsenCalenderList.Length - 1];

                            string mergeColumnName = "AVG | " + startNielsenCalendar.WriteCalendarDate() + " - " + endNielsenCalendar.WriteCalendarDate();
                            string mergeDateRange = Functions.cmm_date_NoYear(startNielsenCalendar.WeekStartDate) + " - " + Functions.cmm_date_NoYear(endNielsenCalendar.WeekEndDate);
                            #endregion

                            /*********************************************************/
                            //Write out the Header
                            /*********************************************************/
                            mergeColumns = 0;
                            originalColumnIndex = columnIndex + 1;

                            cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, mergeColumnName, "", "TALLY_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex + 1, 200);
                            cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex + 1, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");


                            /*********************************************************/
                            //Estatime/Market Rank/Report Rank Options
                            /*********************************************************/
                            #region
                            WriteStandardValueHeader(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            WriteHeaderMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            WriteHeaderReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                            #endregion

                            /*********************************************************/
                            //create a merge for that book with the book name
                            /*********************************************************/
                            if (mergeColumns > 0)
                            {
                                cmmExcelFile.MergeColumnData(rowIndex, originalColumnIndex, mergeColumns, mergeColumnName, "", "TALLY_HEADER");
                                cmmExcelFile.MergeColumnData(rowIndex + 1, originalColumnIndex, mergeColumns, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");
                            }
                        }
                        else
                        {
                            for (int bookCounter = 0; bookCounter < reportGroupBook.NielsenCalenderList.Length; bookCounter++)
                            {
                                CMM.NielsenCalendar nielsenCalendar = reportGroupBook.NielsenCalenderList[bookCounter];

                                string mergeColumnName = nielsenCalendar.WriteCalendarDate(tallyReport.IHeartTrendReportMarketID, true, false, true);
                                string mergeDateRange = nielsenCalendar.WriteDateRange(tallyReport.IHeartTrendReportMarketID, false);

                                mergeColumns = 0;
                                originalColumnIndex = columnIndex + 1;

                                cmmExcelFile.WriteCellData(rowIndex, columnIndex + 1, mergeColumnName, "", "TALLY_HEADER");
                                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex + 1, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");


                                /*********************************************************/
                                //Estatime/Market Rank/Report Rank Options
                                /*********************************************************/
                                #region
                                WriteStandardValueHeader(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                                WriteHeaderMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                                WriteHeaderReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                                #endregion

                                /*********************************************************/
                                //create a merge for that book with the book name
                                /*********************************************************/
                                if (mergeColumns > 0)
                                {
                                    cmmExcelFile.MergeColumnData(rowIndex, originalColumnIndex, mergeColumns, mergeColumnName, "", "TALLY_HEADER");
                                    cmmExcelFile.MergeColumnData(rowIndex + 1, originalColumnIndex, mergeColumns, mergeDateRange, "", "TALLY_EXCEL_DATE_RANGE_HEADER");
                                }
                            }
                        }
                    }

                    /*********************************************************/
                    //if this is the second book and has Difference Data
                    /*********************************************************/
                    #region
                    //reset merge columns
                    mergeColumns = 0;
                    originalColumnIndex = columnIndex + 1;

                    WriteHeaderCompareDifference(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferenceMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferenceReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);

                    WriteHeaderCompareDifferencePercent(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferencePercentMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferencePercentReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferenceGroupByMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferenceGroupByReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);

                    WriteHeaderCompareDifferencePercentageGroupByMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);
                    WriteHeaderCompareDifferencePercentageGroupByReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns);

                    /*********************************************************/
                    //Write out the "Compare Data Header Column"
                    /*********************************************************/
                    if (mergeColumns > 0)
                    {
                        if (reportGroupBook.HasQuarterData)
                        {

                        }
                        else
                        {
                            NielsenCalendar tempCompareCalendar1 = new NielsenCalendar(reportGroupBook.CompareNielsenCalendarID1);
                            NielsenCalendar tempCompareCalendar2 = new NielsenCalendar(reportGroupBook.CompareNielsenCalendarID2);

                            mergeHeaderColumnName = tempCompareCalendar1.WriteCalendarDate(tallyReport.IHeartTrendReportMarketID, true, false, true) + " vs " + tempCompareCalendar2.WriteCalendarDate(tallyReport.IHeartTrendReportMarketID, true, false, true);
                        }

                        cmmExcelFile.MergeColumnData(rowIndex, originalColumnIndex, mergeColumns, mergeHeaderColumnName, "", "TALLY_HEADER");
                        cmmExcelFile.MergeColumnData(rowIndex + 1, originalColumnIndex, mergeColumns, "", "", "TALLY_HEADER");
                    }
                    #endregion

                    /*********************************************************/
                    //if we want to show book averages
                    /*********************************************************/
                    #region
                    WriteHeaderAverageValue(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns, ref originalColumnIndex);
                    WriteHeaderAverageValueMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns, ref originalColumnIndex);
                    WriteHeaderAverageValueReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns, ref originalColumnIndex);

                    WriteHeaderAverageValueGroupbyMarketRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns, ref originalColumnIndex);
                    WriteHeaderAverageValueGroupbyReportRank(cmmExcelFile, reportGroup, reportGroupBook, ref rowIndex, ref columnIndex, ref mergeColumns, ref totalStationMergeColumns, ref groupExcelHeaderColumns, ref originalColumnIndex);

                    //merge columns
                    if (reportGroupBook.ShowInExcel.ShowBookAverage)
                    {
                        mergeHeaderColumnName = reportGroupBook.AverageBookHeaderName;

                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, mergeHeaderColumnName, "", "TALLY_HEADER");
                        cmmExcelFile.MergeColumnData(rowIndex, originalColumnIndex, mergeColumns, mergeHeaderColumnName, "", "TALLY_HEADER");

                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "TALLY_HEADER");
                        cmmExcelFile.MergeColumnData(rowIndex + 1, originalColumnIndex, mergeColumns, "", "", "TALLY_HEADER");
                    }
                    #endregion

                    /*********************************************************/
                    //If we want to write a GROUP HEADER LABEL
                    /*********************************************************/
                    #region
                    if (!string.IsNullOrEmpty(reportGroupBook.GroupExcelHeader))
                    {
                        numGroupExcelHeader++;
                        string writeGroupExcelHeader = reportGroupBook.GroupExcelHeader;
                        
                        //update for PPM....BOOKS to MONTHS
                        if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                        {
                            writeGroupExcelHeader = Functions.cmm_replace(writeGroupExcelHeader, "BoB", "MoM");
                            writeGroupExcelHeader = Functions.cmm_replace(writeGroupExcelHeader, "Book", "Month");
                        }
                        /*********************************************************/
                        //Decide if we want to use the Even or Odd Style
                        /*********************************************************/
                        if (Functions.GetModValue(numGroupExcelHeader, 2) == 0)
                        {
                            cmmExcelFile.MergeColumnData(rowIndex - 1, originalExcelHeaderColumnIndex, groupExcelHeaderColumns, writeGroupExcelHeader, "center", "TALLY_EXCEL_HEADER_1");
                        }
                        else
                        {
                            cmmExcelFile.MergeColumnData(rowIndex - 1, originalExcelHeaderColumnIndex, groupExcelHeaderColumns, writeGroupExcelHeader, "center", "TALLY_EXCEL_HEADER_2");
                        }
                    }
                    #endregion

                    /*********************************************************/
                    //if we want a blank column
                    /*********************************************************/
                    #region
                    if (reportGroupBook.BlankColumnAfter)
                    {
                        int blankColumnWidth = 10;
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "center", blankColumnWidth, "TALLY_HEADER");
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "", "center", blankColumnWidth, "TALLY_HEADER");
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, "", "center", blankColumnWidth, "TALLY_HEADER");

                        totalStationMergeColumns++;
                    }
                    #endregion

                    /*********************************************************/
                    //Mark The End of The Book Group
                    /*********************************************************/
                    reportGroupBook.LastColumnOfBookGroup = columnIndex;
                }
            }
            public static void WriteStandardValueHeader(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Est";
                int columnWidth = 75;

                if (reportGroupBook.ShowInExcel.StandardValue)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    //if we don't have a RANK Column we can expand it a bit
                    if (!reportGroupBook.ShowInExcel.MarketRank)
                    {
                        columnWidth = 85;
                    }

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Rnk";
                int columnWidth = 50;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Mkt\nRnk";
                }

                if (reportGroupBook.ShowInExcel.MarketRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Rpt\nRnk";
                int columnWidth = 50;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;

                }
                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderCompareDifference(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Est Diff";
                int columnWidth = 80;

                if (reportGroupBook.ShowInExcel.DisplayScoreDifference)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "", "center", columnWidth, "TALLY_HEADER");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }

            }
            public static void WriteHeaderCompareDifferenceMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Diff Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth += CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Mkt\nDiff Rnk";
                }
                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");

                }

            }
            public static void WriteHeaderCompareDifferenceReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Rpt\nDiff Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");

                }

            }

            public static void WriteHeaderCompareDifferencePercent(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Est Diff %";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }
                if (reportGroupBook.ShowInExcel.DisplayPercentDifference)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferencePercentMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Diff % Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Mkt\nDiff % Rnk";
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferencePercentageMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferencePercentReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Rpt\nDiff % Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferencePercentageReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderCompareDifferenceRankChangeMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Diff Rnk Chg";
                int columnWidth = 100;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Mkt\nDiff Rnk Chg";
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceChangeMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferenceRankChangeReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {

                string headerColumnName = "Rpt\nDiff Rnk Chg";
                int columnWidth = 100;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceChangeReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderCompareDifferenceGroupByMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nRnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Group\nMkt Rnk";
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceGroupByMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferenceGroupByReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nRpt Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceGroupByReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderCompareDifferencePercentageGroupByMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nDiff % Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Group\nMkt Diff % Rnk";
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferencePercentageGroupByMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferencePercentageGroupByReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nRpt Diff % Rnk";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferencePercentageGroupByReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderCompareDifferenceRankChangeGroupByMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nDiff Rnk Chg";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Group\nMkt Diff Rnk Chg";
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceChangeGroupByMarketRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderCompareDifferenceRankChangeGroupByReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns)
            {
                string headerColumnName = "Group\nRpt Diff Rnk Chg";
                int columnWidth = 80;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + CMM.TallyReport.DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;
                }

                if (reportGroupBook.ShowInExcel.ShowCompareDifferenceChangeGroupByReportRank)
                {
                    mergeColumns++;
                    columnIndex++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }

            }

            public static void WriteHeaderAverageValue(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns, ref int originalColumnIndex)
            {
                string headerColumnName = "Avg";
                int columnWidth = 180;

                if (reportGroupBook.ShowInExcel.ShowBookAverage)
                {

                    columnIndex++;
                    originalColumnIndex = columnIndex;
                    mergeColumns = 1;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;


                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderAverageValueMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns, ref int originalColumnIndex)
            {
                string headerColumnName = "Rnk";
                int columnWidth = 50;

                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;

                }

                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Mkt\nRnk";
                }

                if (reportGroupBook.ShowInExcel.ShowAverageMarketRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderAverageValueReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns, ref int originalColumnIndex)
            {
                string headerColumnName = "Rpt\nRnk";
                int columnWidth = 65;
                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;

                }
                if (reportGroupBook.ShowInExcel.ShowAverageReportRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }

            public static void WriteHeaderAverageValueGroupbyMarketRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns, ref int originalColumnIndex)
            {
                string headerColumnName = "Group\nRnk";
                int columnWidth = 50;
                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;

                }
                if (reportGroupBook.ShowInExcel.ReportRank)
                {
                    headerColumnName = "Group\nMkt Rnk";
                }
                if (reportGroupBook.ShowInExcel.ShowAverageGroupByMarketRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }
            public static void WriteHeaderAverageValueGroupbyReportRank(CMM.CMMExcel cmmExcelFile, TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, ref int rowIndex, ref int columnIndex, ref int mergeColumns, ref int totalStationMergeColumns, ref int groupExcelHeaderColumns, ref int originalColumnIndex)
            {
                string headerColumnName = "Grp\nRpt\nRnk";
                int columnWidth = 65;
                if (reportGroup.AddDataFilterInExcel)
                {
                    columnWidth = columnWidth + DATA_FILTER_EXCEL_COLUMN_EXTENSION_WIDTH;

                }
                if (reportGroupBook.ShowInExcel.ShowAverageGroupByReportRank)
                {
                    columnIndex++;
                    mergeColumns++;
                    totalStationMergeColumns++;
                    groupExcelHeaderColumns++;

                    cmmExcelFile.WriteCellDataHeader(rowIndex + 2, columnIndex, headerColumnName, "center", columnWidth, "TALLY_HEADER");
                }
            }




            #endregion





            public static string GetStandardColumnStyle(TallyReportGroup reportGroup, bool isIHeartMediaStation, bool summaryStyle)
            {
                string writeStyle = "";


                if (reportGroup.GroupByOption != TallyReport.GROUP_BY_STATION)
                {

                    if (isIHeartMediaStation)
                    {
                        writeStyle = "TALLY_IHEARTMEDIA";
                    }
                }

                if (summaryStyle)
                {
                    writeStyle = "TALLY_SUMMARY";
                }



                return writeStyle;
            }
            public static string GetDataColumnStyle(TallyReportGroup reportGroup, bool isIHeartMediaStation, bool summaryStyle, int bookGroupCounter)
            {
                string writeStyle = "";

                if (summaryStyle)
                {
                    writeStyle = "TALLY_SUMMARY";
                    if (!Functions.IsOddNumber(bookGroupCounter))
                    {
                        writeStyle = "TALLY_SUMMARY_ALTERNATE_ROW_EVEN";
                    }
                }
                else
                {
                    writeStyle = "TALLY_ALTERNATE_ROW_EVEN";



                    if (Functions.IsOddNumber(bookGroupCounter))
                    {
                        writeStyle = "TALLY_ALTERNATE_ROW_ODD";

                        if (reportGroup.GroupByOption != TallyReport.GROUP_BY_STATION)
                        {

                            if (isIHeartMediaStation)
                            {
                                writeStyle = "TALLY_IHEARTMEDIA";
                            }
                        }
                    }
                }

                return writeStyle;
            }
            public static void WriteRankChangeValue(CMMExcel cmmExcelFile, double scoreValue, int rowIndex, int columnIndex, int rankChangeValue, string writeStyle, bool isStationData)
            {
                //if we have good data
                if (isStationData)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankChangeValue, "rank", writeStyle);

                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                }

            }
            public static string GetDifferenceDataStyle(bool stationData, string writeStyle)
            {

                if (stationData)
                {
                    writeStyle = "TALLY_COMPARE_DATA";
                }

                return writeStyle;
            }
            public static FinalData GetFinalData(TallyReportGroup reportGroup, TabBuilder tab, CMM.TallyReportData.ShowData showData, int nielsenCalendarID, bool stationData)
            {
                FinalData finalData = new FinalData();
                FinalData[] filteredBookData = TallyReportData.FinalData.FilterOutBookData(reportGroup.ReportData.FinalDataList, nielsenCalendarID);
                finalData = TallyReportData.FinalData.GetFinalData(filteredBookData, tab.CMMMarketID, showData.InternalNielsenStationID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID, 0, showData.TotalRecord);

                return finalData;
            }
            public static FinalData GetSummaryFinalData(TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, TabBuilder tab, CMM.TallyReportData.ShowData showData, string bookHeader, bool stationData, int nielsenCalendarID)
            {
                FinalData finalData = new FinalData();

                switch (reportGroup.SummaryByOption)
                {
                    case TallyReport.SUMMARY_BY_FORMAT:
                        finalData = TallyReportData.FinalData.GetSummaryDataByFormat(reportGroupBook.SummaryDataList, showData.CMMMarketID, showData.CMMFormatID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID, nielsenCalendarID);
                        break;
                    case TallyReport.SUMMARY_BY_OWNER:
                        finalData = TallyReportData.FinalData.GetSummaryDataByOwner(reportGroupBook.SummaryDataList, showData.CMMMarketID, showData.CMMOwnerID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID, nielsenCalendarID);
                        break;

                }


                return finalData;
            }
            public static void WriteSummaryStationTotal(CMMExcel cmmExcelFile, int rowIndex, int columnIndex, int numRecords, bool stationData, string writeStyle)
            {
                if (stationData)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", writeStyle);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, numRecords, "center", writeStyle);
                }
            }
            public static bool ShowColumn(TallyReportGroup reportGroup, TallyReportGroupBook reportGroupBook, string headerName, bool optionValue = true)
            {
                bool showColumn = false;

                switch (headerName)
                {


                    case "DisplayScoreDifference":
                        #region


                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        showColumn = reportGroupBook.DisplayScoreDifference;

                        //summary value, only show if we are showing individual stations
                        if ((reportGroupBook.DisplayScoreDifference) && (reportGroup.SummaryShowStations))
                        {
                            showColumn = true;
                        }


                        #endregion
                        break;

                    case "DisplayPercentDifference":
                        #region


                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }


                        showColumn = reportGroupBook.DisplayPercentDifference;

                        //summary value, only show if we are showing individual stations
                        if ((reportGroupBook.DisplayPercentDifference) && (reportGroup.SummaryShowStations))
                        {
                            showColumn = true;
                        }

                        #endregion
                        break;

                    case "SummaryTotalNumStations":
                        #region
                        showColumn = false;


                        #endregion
                        break;
                    case "SummaryTotalValue":
                        #region
                        showColumn = false;

                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }
                        //only if it is a summary option to we want to check                     
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = reportGroup.SummaryShowTotalValue;
                        }
                        break;
                    #endregion
                    case "SummaryTotalRank":
                        #region

                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }
                        showColumn = false;
                        //only if it is a summary option to we want to check                     
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = reportGroup.SummaryShowTotalRank;
                        }
                        break;
                    #endregion
                    case "SummaryAvgValue":
                        #region

                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }
                        showColumn = false;
                        //only if it is a summary option to we want to check                     
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = reportGroup.SummaryShowAverageValue;
                        }
                        break;
                    #endregion
                    case "SummaryAvgRank":
                        #region

                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }
                        showColumn = false;
                        //only if it is a summary option to we want to check                     
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = reportGroup.SummaryShowAverageRank;
                        }
                        break;
                    #endregion
                    case "ShowTotalDifference":
                        #region
                        if (reportGroupBook.HideBookValues)
                        {
                            break;
                        }

                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        showColumn = reportGroup.SummaryShowTotalDifference;
                        break;
                    #endregion
                    case "ShowAvgDifference":
                        #region
                        if (reportGroupBook.HideBookValues)
                        {
                            break;
                        }

                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }


                        showColumn = reportGroup.SummaryShowAverageDifference;

                        break;
                    #endregion
                    case "StandardValue":
                        #region
                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }
                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = true;
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        break;
                    #endregion
                    case "market_rank":
                    case "market_name":
                        #region
                        showColumn = true;
                        break;
                    #endregion
                    case "evpp_name":
                    case "program_director_name":
                    case "svpp_name":
                    case "division_president_name":
                        #region
                        showColumn = true;
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        break;
                    #endregion
                    case "station_name":
                    case "station_frequency":
                    case "station_branding":
                    case "station_slogan":
                    case "station_programming_type":
                    case "nielsen_id":
                        #region
                        showColumn = true;
                        if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        break;
                    #endregion
                    case "owner_name":
                        #region
                        showColumn = true;
                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_FORMAT)
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        break;
                    #endregion
                    case "format_name":
                        #region
                        showColumn = true;
                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_OWNER)
                        {
                            showColumn = false;
                        }
                        break;
                    #endregion
                    case "daypart_name":
                    case "estimate_name":
                    case "demo_name":
                    case "diary_type":
                        showColumn = true;
                        break;


                    case "ShowBookAverage":

                        if (!reportGroupBook.ShowBookAverage)
                        {
                            break;
                        }
                        showColumn = true;
                        break;


                    case "ShowMarketRank":
                        #region
                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }

                        if (!reportGroupBook.ShowMarketRank)
                        {
                            break;
                        }

                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = true;
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        #endregion
                        break;
                    case "ShowReportRank":
                        #region
                        if (reportGroupBook.HideBookValues)
                        {
                            showColumn = false;
                            break;
                        }

                        if (!reportGroupBook.ShowReportRank)
                        {
                            break;
                        }


                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = true;
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        #endregion
                        break;
                    case "ShowGroupMarketRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (reportGroupBook.HideBookValues)
                        {
                            break;
                        }

                        if (!reportGroupBook.ShowGroupMarketRank)
                        {
                            break;
                        }

                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = true;
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }


                        break;
                    #endregion
                    case "ShowGroupReportRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (reportGroupBook.HideBookValues)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowGroupReportRank)
                        {
                            showColumn = true;
                        }

                        if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            showColumn = false;
                        }
                        else
                        {
                            if (reportGroup.SummaryShowStations)
                            {
                                showColumn = true;
                            }
                            else
                            {
                                showColumn = false;
                            }
                        }
                        #endregion
                        break;
                    case "ShowCompareDifferenceMarketRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowCompareDifferenceMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceChangeMarketRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowCompareDifferenceChangeMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceReportRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowCompareDifferenceReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceChangeReportRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferenceChangeReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceGroupByMarketRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferenceGroupByMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceChangeGroupByMarketRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferenceChangeGroupByMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceGroupByReportRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferenceGroupByReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferenceChangeGroupByReportRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferenceChangeGroupByReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferencePercentageMarketRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowCompareDifferencePercentageMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferencePercentageReportRank":
                        #region
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowCompareDifferencePercentageReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferencePercentageGroupByMarketRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferencePercentageGroupByMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowCompareDifferencePercentageGroupByReportRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }
                        if (!reportGroupBook.CompareHasData)
                        {
                            break;
                        }

                        if (reportGroupBook.ShowCompareDifferencePercentageGroupByReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowAverageMarketRank":
                        #region

                        if (!reportGroupBook.ShowBookAverage)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowAverageMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowAverageReportRank":
                        #region

                        if ((!reportGroupBook.ShowBookAverage))
                        {
                            break;
                        }
                        if (reportGroupBook.ShowAverageReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowAverageGroupByMarketRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }

                        if (!reportGroupBook.ShowBookAverage)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowAverageGroupByMarketRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    case "ShowAverageGroupByReportRank":
                        #region

                        if (reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE)
                        {
                            break;
                        }

                        if (!reportGroupBook.ShowBookAverage)
                        {
                            break;
                        }
                        if (reportGroupBook.ShowAverageGroupByReportRank)
                        {
                            showColumn = true;
                        }
                        break;
                    #endregion
                    default:
                        showColumn = true;
                        break;
                }

                return showColumn;
            }
            public static bool IsIHeartMediaStation(NielsenStation nielsenStation)
            {
                bool isValid = false;

                if (nielsenStation.CMMStation != null)
                {
                    isValid = IsIHeartMediaOwner(nielsenStation.CMMStation.OwnerID);
                }

                return isValid;
            }
            public static bool IsIHeartMediaOwner(int ownerID)
            {
                bool isValid = false;
                if (ownerID == Globals.OWNER_IHEARTMEDIA)
                {
                    isValid = true;
                }

                return isValid;
            }
            public static void BuildTabSelector(CMM.CMMExcel cmmExcelFile, Excel.TabBuilder[] tabBuilderList, int tabCounter)
            {
                int rowIndex = 0;
                int columnIndex = 0;

                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Go to Tab");

                for (int newTabCounter = 0; newTabCounter < tabBuilderList.Length; newTabCounter++)
                {
                    Excel.TabBuilder newTab = tabBuilderList[newTabCounter];
                    string newTabName = TallyReport.Excel.TabBuilder.CleanTabNameForLink(newTab.TabName);
                    string tabStyleName = "TALLY_EXCEL_TAB_LINK";

                    if (newTabCounter == tabCounter)
                    {
                        tabStyleName = "TALLY_EXCEL_TAB_LINK_ACTIVE";
                    }
                    rowIndex++;
                    cmmExcelFile.WriteCellDataTabLink(rowIndex, columnIndex, newTabName, newTabName, tabStyleName);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 175);
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");
                }

            }         
            public static void WriteDataRow(CMM.CMMExcel cmmExcelFile, CMM.TallyReport tallyReport, CMM.TallyReportGroup reportGroup, CMM.TallyReportData.ShowData[] summaryShowOrderList, Excel.TabBuilder tab, int totalStationMergeColumns, bool stationData, bool summaryStyle, ref CMM.TallyReportData.ShowData previousShowData, ref int rowIndex, ref int columnIndex, int ownerID, int formatID)
            {
                bool isIHeartMediaStation = false;
                bool newGroupData = false;
                bool hasGroupBy = false;
                int groupByCounter = -1;

                string writeGroupLine = "";
                string writeStyle = "";
                string differenceWriteStyle = "";
                string averageWriteStyle = "";
                string bookHeader = "";
                int bookGroupCounter = 0;
                CMM.TallyReportData.FinalData finalData = null;
                int nielsenMarketID = reportGroup.GetNielsenMarketID();

                if (reportGroup.GroupByOption != TallyReport.GROUP_BY_NONE)
                {
                    hasGroupBy = true;
                }
                for (int showCounter = 0; showCounter < summaryShowOrderList.Length; showCounter++)
                {
                    

                    /***************************************************************************/
                    //quick reference to the record
                    /***************************************************************************/
                    CMM.TallyReportData.ShowData showData = summaryShowOrderList[showCounter];

                    /***************************************************************************/
                    //intiialize some values
                    /***************************************************************************/
                    isIHeartMediaStation = false;
                    bookGroupCounter = 0;

                    /***************************************************************************/
                    //get the Tally Station from the final list (if wee need it
                    /***************************************************************************/                    
                    NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(reportGroup.FinalStationList, showData.InternalNielsenStationID);

                    /***************************************************************************/
                    //figure out it if is iHeartMedia for coloring purposes (if wanted)
                    /***************************************************************************/
                    if (reportGroup.EmphasizeIHeartStation)
                    {
                        isIHeartMediaStation = IsIHeartMediaStation(nielsenStation);
                    }


                    /***************************************************************************/
                    //if we are doing group data, see if the new record is different from the 
                    //previous record
                    /***************************************************************************/
                    #region
                    newGroupData = false;
                    if (hasGroupBy)
                    {
                        newGroupData = CMM.TallyReportData.ShowData.NewGroupData(showData, previousShowData, reportGroup);
                    }
                    #endregion

                    /***************************************************************************/
                    //if new group data, then right out the HEADER for that group
                    /***************************************************************************/
                    #region
                    if (newGroupData)
                    {
                        /***************************************************************************/
                        //reset some values
                        /***************************************************************************/
                        columnIndex = -1;

                        if (reportGroup.IncludeTabSelectorList)
                        {
                            columnIndex = 0;
                        }
                        
                        groupByCounter++;
                        rowIndex++;

                        if (groupByCounter > 0)
                        {
                            rowIndex++; //add a blank line, but not for the first recrod
                        }
                        writeGroupLine = "";
                        writeStyle = "TALLY_GROUPBY";


                        switch (reportGroup.GroupByOption)
                        {
                            case TallyReport.GROUP_BY_MARKET:
                                CMM.Market cmmMarket = new Market(showData.CMMMarketID);
                                writeGroupLine = cmmMarket.MarketName;
                                break;
                            case TallyReport.GROUP_BY_STATION:
                                writeGroupLine = nielsenStation.NielsenStationName + " | " + nielsenStation.CMMOwner.OwnerName + " | " + nielsenStation.CMMFormat.FormatName;
                                if ((nielsenStation.CMMStation.OwnerID == Globals.OWNER_IHEARTMEDIA) && (reportGroup.EmphasizeIHeartStation))
                                {
                                    writeStyle = "TALLY_IHEARTMEDIA_GROUP";
                                }
                                break;
                            case TallyReport.GROUP_BY_OWNER:
                            case TallyReport.GROUP_BY_OWNER_IHEART:
                                CMM.Owner cmmOwner = new Owner(showData.CMMOwnerID);

                                if ((cmmOwner.OwnerID == Globals.OWNER_IHEARTMEDIA) && (reportGroup.EmphasizeIHeartStation))
                                {
                                    writeStyle = "TALLY_IHEARTMEDIA_GROUP";

                                }
                                writeGroupLine = cmmOwner.OwnerName;
                                ownerID = cmmOwner.OwnerID;
                                break;
                            case TallyReport.GROUP_BY_FORMAT:
                                CMM.Format cmmFormat = new Format(showData.CMMFormatID);
                                writeGroupLine = cmmFormat.FormatName;
                                break;
                            case TallyReport.GROUP_BY_DEMO:
                                CMM.TallyDemoStandard standardDemo = new TallyDemoStandard(showData.StandardDemoID);
                                writeGroupLine = standardDemo.DemoStandardName;
                                break;
                            case TallyReport.GROUP_BY_DAYPART:
                                CMM.TallyDayPartStandard standardDayPart = new TallyDayPartStandard(showData.StandardDayPartID);
                                writeGroupLine = standardDayPart.DisplayName;
                                break;                            
                            case TallyReport.GROUP_BY_ESTIMATE:
                                CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(showData.EstimateDefinitionID);
                                writeGroupLine = estimateDefinition.GetDisplayName();
                                break;

                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeGroupLine, "", "");
                        cmmExcelFile.MergeColumnData(rowIndex, columnIndex, totalStationMergeColumns, writeGroupLine, "", writeStyle);

                    }
                    #endregion

                    /***************************************************************************/
                    //ready to write out a new row, so reset column and increment row #
                    /***************************************************************************/
                    rowIndex++;
                    columnIndex = -1;

                    if (reportGroup.IncludeTabSelectorList)
                    {
                        columnIndex = 0;
                    }                    
                    writeStyle = "";

                    /***************************************************************************/
                    //if the group by isn't station, check if it's iHeart and set style
                    /***************************************************************************/
                    writeStyle = GetStandardColumnStyle(reportGroup, isIHeartMediaStation, summaryStyle);

                    /***************************************************************************/
                    //write out the standard columns for this station/record
                    /***************************************************************************/
                    #region
                    for (int standardColumnCounter = 0; standardColumnCounter < reportGroup.ColumnList.Length; standardColumnCounter++)
                    {
                        CMM.TallyReportGroupColumn tallyReportGroupColumn = reportGroup.ColumnList[standardColumnCounter];
                        CMM.TallyColumnStandard tallyColumnStandard = tallyReportGroupColumn.StandardColumn;

                        if (ShowColumn(reportGroup, null, tallyColumnStandard.ColumnDataType))
                        {
                            columnIndex++;
                            string fieldData = GetColumnStandardData(reportGroup, showData, tallyColumnStandard);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData, tallyColumnStandard.ExcelFieldType, writeStyle);
                        }
                    }
                    #endregion

                    /***************************************************************************/
                    //now start writing out the book data, valuse, and differences
                    /***************************************************************************/
                    for (int groupBookCounter = 0; groupBookCounter < reportGroup.BookDataList.Length; groupBookCounter++)
                    {
                        /***************************************************************************/
                        //get the book data (esample: Month to Month to work with
                        /***************************************************************************/
                        TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[groupBookCounter];

                        /***************************************************************************/
                        //now loop through each one of the sub books for that book data
                        /***************************************************************************/
                        if (reportGroupBook.HasBookAverageData)
                        {
                            /***************************************************************************/
                            //quick acesss to the book to write out and book header name
                            /***************************************************************************/
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(53);

                            /***************************************************************************/
                            //reset some value
                            /***************************************************************************/
                            bookGroupCounter++;

                            /***************************************************************************/
                            //get the final data to work with
                            /***************************************************************************/
                            #region
                            finalData = GetFinalData(reportGroup, tab, showData, nielsenCalendar.NielsenCalendarID, stationData);
                            #endregion

                            /***************************************************************************/
                            //figure out what the style to write with is
                            /***************************************************************************/
                            #region
                            writeStyle = GetDataColumnStyle(reportGroup, isIHeartMediaStation, summaryStyle, bookGroupCounter);
                            #endregion

                            /***************************************************************************/
                            //STATION VALUES OPTIONS
                            /***************************************************************************/
                            #region
                            if (ShowColumn(reportGroup, reportGroupBook, "StandardValue"))
                            {
                                columnIndex++;
                                WriteEstimateValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, finalData.Value, finalData.TallyEstimateDefinitionID, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "ShowMarketRank", reportGroupBook.ShowMarketRank))
                            {
                                columnIndex++;
                                WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.MarketRank, finalData.MarketRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            }
                            if (ShowColumn(reportGroup, reportGroupBook, "ShowReportRank", reportGroupBook.ShowReportRank))
                            {
                                columnIndex++;
                                WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.ReportRank, finalData.ReportRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 95);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupMarketRank"))
                            {
                                columnIndex++;
                                WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByAllStationsRank, finalData.GroupByAllStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                            }
                            if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupReportRank"))
                            {
                                columnIndex++;
                                WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByVisibleStationsRank, finalData.GroupByVisibleStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                            }
                            #endregion

                            /***************************************************************************/
                            //SUMMARY OPTIONS
                            /***************************************************************************/
                            #region

                            FinalData summaryFinalData = GetSummaryFinalData(reportGroup, reportGroupBook, tab, showData, bookHeader, stationData, nielsenCalendar.NielsenCalendarID);

                            if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalNumStations"))
                            {
                                columnIndex++;
                                WriteSummaryStationTotal(cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryNumRecords, stationData, writeStyle);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalValue"))
                            {
                                columnIndex++;
                                WriteSummaryValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryTotalValue, finalData.TallyEstimateDefinitionID, writeStyle, stationData);

                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalRank"))
                            {
                                //total rank
                                columnIndex++;
                                WriteSummaryRankValue(cmmExcelFile, summaryFinalData.SummaryTotalValue, rowIndex, columnIndex, summaryFinalData.SummaryTotalRank, finalData.SummaryTotalRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "SummaryAvgValue"))
                            {
                                columnIndex++;
                                WriteSummaryValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryAvgValue, finalData.TallyEstimateDefinitionID, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                            }

                            if (ShowColumn(reportGroup, reportGroupBook, "SummaryAvgRank"))
                            {
                                columnIndex++;
                                WriteSummaryRankValue(cmmExcelFile, summaryFinalData.SummaryAvgValue, rowIndex, columnIndex, summaryFinalData.SummaryAvgRank, summaryFinalData.SummaryAvgRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                            }

                            #endregion //summary options
                        }
                        else
                        {
                            if (reportGroupBook.HasQuarterData)
                            {
                                for (int quarterCounter = 0; quarterCounter < reportGroupBook.QuartersList.Length; quarterCounter++)
                                {
                                    CMM.TallyReport.Quarters tallyQuarter = reportGroupBook.QuartersList[quarterCounter];

                                    /***************************************************************************/
                                    //quick acesss to the book to write out and book header name
                                    /***************************************************************************/
                                    bookHeader = "Q" + tallyQuarter.BookQuarter + "." + tallyQuarter.BookYear;

                                    /***************************************************************************/
                                    //reset some value
                                    /***************************************************************************/
                                    bookGroupCounter++;

                                    /***************************************************************************/
                                    //get the final data to work with
                                    /***************************************************************************/
                                    #region
                                    finalData = GetFinalData(reportGroup, tab, showData, tallyQuarter.ComputedNielsenCalendarID, stationData);
                                    #endregion

                                    /***************************************************************************/
                                    //figure out what the style to write with is
                                    /***************************************************************************/
                                    #region
                                    writeStyle = GetDataColumnStyle(reportGroup, isIHeartMediaStation, summaryStyle, bookGroupCounter);
                                    #endregion

                                    /***************************************************************************/
                                    //STATION VALUES OPTIONS
                                    /***************************************************************************/
                                    #region
                                    if (ShowColumn(reportGroup, reportGroupBook, "StandardValue"))
                                    {
                                        columnIndex++;
                                        WriteEstimateValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, finalData.Value, finalData.TallyEstimateDefinitionID, writeStyle, stationData);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowMarketRank", reportGroupBook.ShowMarketRank))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.MarketRank, finalData.MarketRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowReportRank", reportGroupBook.ShowReportRank))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.ReportRank, finalData.ReportRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupMarketRank"))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByAllStationsRank, finalData.GroupByAllStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupReportRank"))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByVisibleStationsRank, finalData.GroupByVisibleStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    #endregion

                                }
                            }
                            else
                            {
                                for (int bookCounter = 0; bookCounter < reportGroupBook.NielsenCalenderList.Length; bookCounter++)
                                {
                                    /***************************************************************************/
                                    //quick acesss to the book to write out and book header name
                                    /***************************************************************************/
                                    //TallyReportGroupBook.TempBooks tempBook = reportGroupBook.TemporaryBookList[bookCounter];
                                    CMM.NielsenCalendar nielsenCalendar = reportGroupBook.NielsenCalenderList[bookCounter];
                                    bookHeader = nielsenCalendar.WriteCalendarDate(tallyReport.IHeartTrendReportMarketID, true, false, true);

                                    /***************************************************************************/
                                    //reset some value
                                    /***************************************************************************/
                                    bookGroupCounter++;

                                    /***************************************************************************/
                                    //get the final data to work with
                                    /***************************************************************************/
                                    #region
                                    finalData = GetFinalData(reportGroup, tab, showData, nielsenCalendar.NielsenCalendarID, stationData);
                                    #endregion

                                    /***************************************************************************/
                                    //figure out what the style to write with is
                                    /***************************************************************************/
                                    #region
                                    writeStyle = GetDataColumnStyle(reportGroup, isIHeartMediaStation, summaryStyle, bookGroupCounter);
                                    #endregion

                                    /***************************************************************************/
                                    //STATION VALUES OPTIONS
                                    /***************************************************************************/
                                    #region
                                    if (ShowColumn(reportGroup, reportGroupBook, "StandardValue"))
                                    {
                                        columnIndex++;
                                        WriteEstimateValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, finalData.Value, finalData.TallyEstimateDefinitionID, writeStyle, stationData);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowMarketRank", reportGroupBook.ShowMarketRank))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.MarketRank, finalData.MarketRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowReportRank", reportGroupBook.ShowReportRank))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.ReportRank, finalData.ReportRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupMarketRank"))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByAllStationsRank, finalData.GroupByAllStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    if (ShowColumn(reportGroup, reportGroupBook, "ShowGroupReportRank"))
                                    {
                                        columnIndex++;
                                        WriteRankValue(cmmExcelFile, finalData.Value, rowIndex, columnIndex, finalData.GroupByVisibleStationsRank, finalData.GroupByVisibleStationsRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                    }
                                    #endregion

                                    /***************************************************************************/
                                    //SUMMARY OPTIONS
                                    /***************************************************************************/
                                    #region

                                    FinalData summaryFinalData = GetSummaryFinalData(reportGroup, reportGroupBook, tab, showData, bookHeader, stationData, nielsenCalendar.NielsenCalendarID);

                                    if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalNumStations"))
                                    {
                                        columnIndex++;
                                        WriteSummaryStationTotal(cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryNumRecords, stationData, writeStyle);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 75);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalValue"))
                                    {
                                        columnIndex++;
                                        WriteSummaryValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryTotalValue, finalData.TallyEstimateDefinitionID, writeStyle, stationData);

                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "SummaryTotalRank"))
                                    {
                                        //total rank
                                        columnIndex++;
                                        WriteSummaryRankValue(cmmExcelFile, summaryFinalData.SummaryTotalValue, rowIndex, columnIndex, summaryFinalData.SummaryTotalRank, finalData.SummaryTotalRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "SummaryAvgValue"))
                                    {
                                        columnIndex++;
                                        WriteSummaryValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, summaryFinalData.SummaryAvgValue, finalData.TallyEstimateDefinitionID, writeStyle, stationData);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                    }

                                    if (ShowColumn(reportGroup, reportGroupBook, "SummaryAvgRank"))
                                    {
                                        columnIndex++;
                                        WriteSummaryRankValue(cmmExcelFile, summaryFinalData.SummaryAvgValue, rowIndex, columnIndex, summaryFinalData.SummaryAvgRank, summaryFinalData.SummaryAvgRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 50);
                                    }

                                    #endregion //summary options
                                }
                            }
                        }
                        /***************************************************************************/
                        //get the final data to work with
                        /***************************************************************************/

                        writeStyle = GetDifferenceDataStyle(stationData, writeStyle);

                        FinalData differenceFinalData = null;

                        if (ownerID > 0)
                        {
                            differenceFinalData = TallyReportData.FinalData.GetFinalDataByOwner(reportGroupBook.CompareFinalDataList, 0, ownerID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID);
                        }
                        else
                        {
                            differenceFinalData = TallyReportData.FinalData.GetFinalData(reportGroupBook.CompareFinalDataList, 0, showData.InternalNielsenStationID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID, ownerID, showData.TotalRecord);
                        }

                        if (ShowColumn(reportGroup, reportGroupBook, "DisplayScoreDifference"))
                        {

                            if (finalData.TallyEstimateDefinitionID == 0)
                            {
                                finalData.TallyEstimateDefinitionID = showData.EstimateDefinitionID;
                            }
                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.DifferenceValue, writeStyle);
                            WriteDifferenceValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, differenceFinalData.DifferenceValue, differenceFinalData.TallyEstimateDefinitionID, differenceWriteStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceMarketRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.CompareDifferenceValueMarketRank, rowIndex, columnIndex, differenceFinalData.CompareDifferenceValueMarketRank, differenceFinalData.CompareDifferenceValueMarketRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceReportRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.CompareDifferenceValueReportRank, rowIndex, columnIndex, differenceFinalData.CompareDifferenceValueReportRank, differenceFinalData.CompareDifferenceValueReportRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }


                        if (ShowColumn(reportGroup, reportGroupBook, "DisplayPercentDifference"))
                        {

                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.DifferencePercentage, writeStyle);
                            WritePercentageValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, differenceFinalData.DifferencePercentage, differenceWriteStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferencePercentageMarketRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.CompareDifferencePercentageMarketRank, rowIndex, columnIndex, differenceFinalData.CompareDifferencePercentageMarketRank, differenceFinalData.CompareDifferencePercentageMarketRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferencePercentageReportRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.CompareDifferencePercentageReportRank, rowIndex, columnIndex, differenceFinalData.CompareDifferencePercentageReportRank, differenceFinalData.CompareDifferencePercentageReportRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }

                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceChangeMarketRank"))
                        {
                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.CompareDifferenceValueMarketRankChange, writeStyle);
                            WriteRankChangeValue(cmmExcelFile, differenceFinalData.DifferenceValue, rowIndex, columnIndex, differenceFinalData.CompareDifferenceValueMarketRankChange, differenceWriteStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceChangeReportRank"))
                        {
                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.CompareDifferenceValueReportRankChange, writeStyle);
                            WriteRankChangeValue(cmmExcelFile, differenceFinalData.DifferenceValue, rowIndex, columnIndex, differenceFinalData.CompareDifferenceValueReportRankChange, differenceWriteStyle, stationData);
                        }

                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceGroupByMarketRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.GroupByDifferenceAllStationsValueRank, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceAllStationsValueRank, differenceFinalData.GroupByDifferenceAllStationsValueRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceGroupByReportRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.GroupByDifferenceVisibleStationsValueRank, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceVisibleStationsValueRank, differenceFinalData.GroupByDifferenceVisibleStationsValueRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }

                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferencePercentageGroupByMarketRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.GroupByDifferenceAllStationsPerecentRank, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceAllStationsPerecentRank, differenceFinalData.GroupByDifferenceAllStationsPerecentRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferencePercentageGroupByReportRank"))
                        {
                            columnIndex++;
                            WriteRankValue(cmmExcelFile, differenceFinalData.GroupByDifferenceVisibleStationsPerecentRank, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceVisibleStationsPerecentRank, differenceFinalData.GroupByDifferenceVisibleStationsPerecentRankTie, reportGroup.HighlightTies, writeStyle, stationData);
                        }

                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceChangeGroupByMarketRank"))
                        {
                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.GroupByDifferenceAllStationsValueRankChange, writeStyle);
                            WriteRankChangeValue(cmmExcelFile, differenceFinalData.DifferenceValue, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceAllStationsValueRankChange, differenceWriteStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowCompareDifferenceChangeGroupByReportRank"))
                        {
                            columnIndex++;
                            differenceWriteStyle = GetDifferenceStyleType(reportGroupBook, isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, differenceFinalData.GroupByDifferenceVisibleStationsValueRankChange, writeStyle);
                            WriteRankChangeValue(cmmExcelFile, differenceFinalData.DifferenceValue, rowIndex, columnIndex, differenceFinalData.GroupByDifferenceVisibleStationsValueRankChange, differenceWriteStyle, stationData);
                        }


                        //Averages
                        #region
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowBookAverage"))
                        {
                            switch (reportGroup.SummaryByOption)
                            {
                                case TallyReport.SUMMARY_BY_NONE:

                                    finalData = TallyReportData.FinalData.GetFinalData(reportGroupBook.AverageFinalDataList, 0, showData.InternalNielsenStationID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID, 0, showData.TotalRecord);
                                    averageWriteStyle = GetAverageStyleType(isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, finalData.AverageFinalValue, writeStyle);
                                    break;
                                case TallyReport.SUMMARY_BY_OWNER:
                                    finalData = TallyReportData.FinalData.GetFinalDataByOwner(reportGroupBook.AverageFinalDataList, showData.CMMMarketID, showData.CMMOwnerID, showData.EstimateDefinitionID, showData.StandardDayPartID, showData.StandardDemoID);
                                    averageWriteStyle = GetAverageStyleType(isIHeartMediaStation, reportGroup.EmphasizeIHeartStation, finalData.AverageFinalValue, writeStyle);
                                    break;
                            }
                            columnIndex++;
                            WriteAverageEstimateValue(reportGroup, cmmExcelFile, rowIndex, columnIndex, finalData.AverageFinalValue, finalData.TallyEstimateDefinitionID, averageWriteStyle, stationData);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowAverageMarketRank"))
                        {
                            columnIndex++;
                            WriteAverageRankValue(reportGroup, cmmExcelFile, finalData.AverageMarketRank, rowIndex, columnIndex, finalData.AverageMarketRank, finalData.AverageMarketRankTie, reportGroup.HighlightTies, averageWriteStyle, stationData, finalData.TallyEstimateDefinitionID);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowAverageReportRank"))
                        {
                            columnIndex++;
                            WriteAverageRankValue(reportGroup, cmmExcelFile, finalData.AverageReportRank, rowIndex, columnIndex, finalData.AverageReportRank, finalData.AverageReportRankTie, reportGroup.HighlightTies, averageWriteStyle, stationData, finalData.TallyEstimateDefinitionID);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowAverageGroupByMarketRank"))
                        {
                            columnIndex++;
                            WriteAverageRankValue(reportGroup, cmmExcelFile, finalData.GroupByAverageAllStationsRank, rowIndex, columnIndex, finalData.GroupByAverageAllStationsRank, finalData.GroupByAverageAllStationsRankTie, reportGroup.HighlightTies, averageWriteStyle, stationData, finalData.TallyEstimateDefinitionID);
                        }
                        if (ShowColumn(reportGroup, reportGroupBook, "ShowAverageGroupByReportRank"))
                        {
                            columnIndex++;
                            WriteAverageRankValue(reportGroup, cmmExcelFile, finalData.GroupByAverageVisibleStationsRank, rowIndex, columnIndex, finalData.GroupByAverageVisibleStationsRank, finalData.GroupByAverageVisibleStationsRankTie, reportGroup.HighlightTies, averageWriteStyle, stationData, finalData.TallyEstimateDefinitionID);
                        }
                        #endregion

                        /*********************************************************/
                        //if we want a blank column
                        /*********************************************************/
                        if (reportGroupBook.BlankColumnAfter)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");

                        }

                    }

                    previousShowData = showData;
                }
            }
            public static string GetDifferenceStyleType(TallyReportGroupBook tallyReportGroupBook, bool isHeartMedia, bool showIHeartMedia, double value, string writeStyle)
            {
                string style = "";

                if (tallyReportGroupBook.DisplayScoreColor)
                {
                    if (value < 0)
                    {
                        style = writeStyle + "_DIFFERENCE_RED";


                        return style;

                    }
                    if (value > 0)
                    {
                        style = writeStyle + "_DIFFERENCE_GREEN";

                        return style;

                    }
                }


                style = writeStyle + "_DIFFERENCE_BLACK";

                return style;
            }
            public static string GetAverageStyleType(bool isHeartMedia, bool showIHeartMedia, double value, string writeStyle)
            {
                string style = "TALLY_AVERAGE";

                return style;
            }
            public static string GetColumnStandardData(TallyReportGroup tallyReportGroup, CMM.TallyReportData.ShowData showData, CMM.TallyColumnStandard tallyColumnStandard)
            {

                string columnData = "";
                CMM.NielsenStation nielsenStation = new NielsenStation();


                if (tallyReportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                {
                    nielsenStation.CMMStation = new Station();
                    nielsenStation.CMMMarket = new Market(showData.CMMMarketID);
                    nielsenStation.CMMFormat = new Format();
                    nielsenStation.CMMOwner = new Owner(showData.CMMOwnerID);
                    if (showData.CMMFormatID > 0)
                    {
                        nielsenStation.CMMFormat = new Format(showData.CMMFormatID);

                    }
                    if (showData.CMMOwnerID > 0)
                    {
                        nielsenStation.CMMOwner = new Owner(showData.CMMOwnerID);

                    }
                }
                if (showData.InternalNielsenStationID > 0)
                {
                    nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, showData.InternalNielsenStationID);
                }

                switch (tallyColumnStandard.ColumnDataType)
                {
                    case "market_rank":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            //dion - fix so I don't have to call everytime
                            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenStation.CMMMarket.NielsenMarketID);

                            columnData = nielsenMarket.NielsenMarketRank.ToString();
                        }
                        break;
                    case "market_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMMarket.MarketName.ToString();
                        }
                        break;
                    case "diary_type":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            //dion
                            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenStation.CMMMarket.NielsenMarketID);
                            CMM.NielsenPPMDiaryType diaryType = new NielsenPPMDiaryType(nielsenMarket.NielsenPPMDiaryTypeID);

                            columnData = diaryType.NielsenPPMDiaryTypeName;
                        }
                        break;

                    case "format_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMFormat.FormatName;
                        }
                        break;
                    case "owner_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMOwner.OwnerName;
                        }
                        break;
                    case "station_name":
                        if (nielsenStation == null)
                        {
                            // columnData = rowData.TallyStationCalls;
                        }
                        else
                        {
                            columnData = nielsenStation.CMMStation.StationName;
                        }
                        break;
                    case "station_branding":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMStation.StationBranding;
                        }
                        break;
                    case "nielsen_id":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            if (nielsenStation.NielsenStationID == 0)
                            {
                                columnData = "";
                            }
                            else
                            {
                                columnData = nielsenStation.InternalNielsenStationID.ToString();
                            }
                        }
                        break;
                    case "station_slogan":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMStation.Slogan;
                        }
                        break;
                    case "daypart_name":
                        CMM.TallyDayPartStandard dayPart = new TallyDayPartStandard(showData.StandardDayPartID);

                        columnData = dayPart.DisplayName;
                        break;
                    
                    case "demo_name":
                        CMM.TallyDemoStandard standardDemo = new TallyDemoStandard(showData.StandardDemoID);

                        columnData = standardDemo.DemoStandardName;
                        break;
                    case "station_frequency":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.CMMStation.Frequency;
                        }
                        break;
                    case "evpp_name":
                        columnData = nielsenStation.EVPP;
                        break;
                    case "estimate_name":
                        CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(showData.EstimateDefinitionID);

                        columnData = estimateDefinition.GetDisplayName();
                        break;
                    case "program_director_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.ProgramDirector;
                        }
                        break;
                    case "division_president_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.DivisionPresident;
                        }
                        break;
                    case "svpp_name":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            columnData = nielsenStation.SVPP;
                        }
                        break;
                    case "station_programming_type":
                        if (nielsenStation == null)
                        {
                            columnData = "N/L";
                        }
                        else
                        {
                            IHeartMediaProgrammingType heartMediaProgrammingType = new IHeartMediaProgrammingType(nielsenStation.CMMStation.IHeartProgrammingTypeID);
                            string stationStatusType = heartMediaProgrammingType.IHeartMediaProgrammingTypeName;
                            columnData = stationStatusType;
                        }
                        break;
                }


                return columnData;

            }



            public class TabBuilder
            {
                public int CMMMarketID = 0;
                public int CMMFormatID = 0;
                public int CMMOwnerID = 0;
                public int InternalNielsenStationID = 0;
                public int CMMDemoID = 0;
                public int CMMDayPartID = 0;
                public int CMMEstimateID = 0;
                public bool ChartTab = false;

                public string TabName = "";
                public bool ValidRecord = false;


                public TabBuilder() { }

                public static string CleanTabName(string tabValue, int numCharacters = 25)
                {
                    tabValue = Functions.cmm_replace(tabValue, " ", "_");
                    tabValue = Functions.cmm_replace(tabValue, "-", "");
                    tabValue = Functions.cmm_replace(tabValue, "(", "");
                    tabValue = Functions.cmm_replace(tabValue, ",", "");
                    tabValue = Functions.cmm_replace(tabValue, "+", "");
                    tabValue = Functions.cmm_replace(tabValue, "  ", " ");
                    tabValue = Functions.cmm_left(tabValue, numCharacters);

                    return tabValue;
                }
                public static string CleanTabNameForLink(string tabValue, int numCharacters = 25)
                {
                    tabValue = Functions.cmm_replace(tabValue, "+", "");
                    tabValue = Functions.cmm_replace(tabValue, "  ", " ");
                    tabValue = Functions.cmm_left(tabValue, numCharacters);

                    return tabValue;
                }
                public static TabBuilder[] BuildTabList(CMM.TallyReportGroup tallyReportGroup, CMM.Market[] marketList, CMM.Format[] formatList)
                {
                    int numMarkets = 0;
                    int numFormats = 0;
                    int numOwners = 0;
                    int numStations = 0;
                    int numDemos = 0;
                    int numDayParts = 0;
                    int numEstimates = 0;

                    string marketIDList = "";
                    string formatIDList = "";
                    string ownerIDList = "";
                    string stationIDList = "";
                    string demoIDList = "";
                    string dayPartIDList = "";
                    string estimatesIDList = "";

                    int tabCounter = -1;
                    TabBuilder[] tabBuilderList = new TabBuilder[5000];
                    for (int counter = 0; counter < tabBuilderList.Length; counter++)
                    {
                        tabBuilderList[counter] = new TabBuilder();
                        tabBuilderList[counter].ValidRecord = false;

                    }
                    //for each type (Market/ Format, Owner, etc, figure out how many tabs we need
                    #region
                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_MARKET)
                    {
                        for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                        {
                            CMM.Market cmmMarket = marketList[marketCounter];
                            if (!string.IsNullOrEmpty(marketIDList))
                            {
                                marketIDList += ",";
                            }
                            marketIDList += cmmMarket.MarketID;
                            numMarkets++;
                        }
                    }
                    else
                    {
                        if (marketList != null)
                        {

                            if (marketList.Length == 1)
                            {
                                CMM.Market cmmMarket = marketList[0];
                                marketIDList = cmmMarket.MarketID.ToString();
                                numMarkets = 1;
                            }
                            else
                            {
                                marketIDList = "0";
                                numMarkets = 1;
                            }
                        }
                        else
                        {
                            if (tallyReportGroup.FinalMarketList.Length == 1)
                            {
                                CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[0];
                                marketIDList = cmmMarket.MarketID.ToString();
                                numMarkets = 1;

                            }
                            else
                            {
                                marketIDList = "0";
                                numMarkets = 1;
                            }

                        }
                    }

                    if ((!tallyReportGroup.FormatSeperateFile) && (formatList != null))
                    {

                        if (tallyReportGroup.FinalFormatList.Length == 1)
                        {
                            CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[0];
                            formatIDList = cmmFormat.FormatID.ToString();
                            numFormats = 1;
                        }
                        else
                        {
                            formatIDList = "0";
                            numFormats = 1;
                        }
                    }
                    else
                    {
                        if (formatList != null)
                        {
                            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                            {
                                CMM.Format cmmFormat = formatList[formatCounter];
                                if (!string.IsNullOrEmpty(formatIDList))
                                {
                                    formatIDList += ",";
                                }
                                formatIDList += cmmFormat.FormatID.ToString();
                                numFormats++;
                            }

                            if (numFormats == 0)
                            {
                                formatIDList = "0";
                                numFormats = 1;
                            }

                        }
                        else

                        {
                            formatIDList = "0";
                            numFormats = 1;

                        }
                    }


                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER)
                    {
                        for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                        {
                            CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];
                            if (!string.IsNullOrEmpty(ownerIDList))
                            {
                                ownerIDList += ",";
                            }
                            ownerIDList += cmmOwner.OwnerID;
                            numOwners++;
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.FinalOwnerList.Length == 1)
                        {
                            CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[0];
                            ownerIDList = cmmOwner.OwnerID.ToString();
                            numOwners = 1;

                        }
                        else
                        {
                            ownerIDList = "0";
                            numOwners = 1;
                        }
                    }

                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_STATION)
                    {
                        for (int stationCounter = 0; stationCounter < tallyReportGroup.FinalStationList.Length; stationCounter++)
                        {
                            CMM.NielsenStation nielsenStation = tallyReportGroup.FinalStationList[stationCounter];
                            if (!string.IsNullOrEmpty(stationIDList))
                            {
                                stationIDList += ",";
                            }
                            stationIDList += nielsenStation.InternalNielsenStationID;
                            numStations++;
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                        {
                            if (tallyReportGroup.FinalStationList.Length == 1)
                            {
                                CMM.NielsenStation nielsenStation = tallyReportGroup.FinalStationList[0];
                                stationIDList = nielsenStation.InternalNielsenStationID.ToString();
                                numStations = 1;
                            }
                            else
                            {
                                stationIDList = "0";
                                numStations = 1;
                            }
                        }
                        else
                        {
                            stationIDList = "0";
                            numStations = 1;
                        }
                    }

                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DEMO)
                    {
                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];

                            if (!string.IsNullOrEmpty(demoIDList))
                            {
                                demoIDList += ",";
                            }
                            demoIDList += demo.TallyDemoStandardID;
                            numDemos++;
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.DemoList.Length == 1)
                        {
                            CMM.TallyReportGroupDemo tallyDemo = tallyReportGroup.DemoList[0];
                            demoIDList = tallyDemo.TallyDemoStandardID.ToString();
                            numDemos = 1;
                        }
                        else
                        {
                            demoIDList = "0";
                            numDemos = 1;
                        }
                    }

                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DAYPART)
                    {
                        for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                        {
                            TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                            if (!string.IsNullOrEmpty(dayPartIDList))
                            {
                                dayPartIDList += ",";
                            }
                            dayPartIDList += dayPart.TallyDayPartStandardID;
                            numDayParts++;
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.DayPartList.Length == 1)
                        {
                            CMM.TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[0];
                            dayPartIDList = dayPart.TallyDayPartStandardID.ToString();
                            numDayParts = 1;
                        }
                        else
                        {
                            dayPartIDList = "0";
                            numDayParts = 1;
                        }
                    }

                    if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE)
                    {
                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];

                            if (!string.IsNullOrEmpty(estimatesIDList))
                            {
                                estimatesIDList += ",";
                            }
                            estimatesIDList += estimate.TallyEstimateDefinitionID;
                            numEstimates++;
                        }
                    }
                    else
                    {
                        if (tallyReportGroup.EstimateList.Length == 1)
                        {
                            CMM.TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[0];

                            estimatesIDList = estimate.TallyEstimateDefinitionID.ToString();
                            numEstimates = 1;
                        }
                        else
                        {
                            estimatesIDList = "0";
                            numEstimates = 1;
                        }
                    }

                    #endregion

                    //get the arrays for each type
                    #region
                    string[] marketArray = Functions.Split(marketIDList);
                    string[] formatArray = Functions.Split(formatIDList);
                    string[] ownerArray = Functions.Split(ownerIDList);
                    string[] stationArray = Functions.Split(stationIDList);
                    string[] demoArray = Functions.Split(demoIDList);
                    string[] dayPartArray = Functions.Split(dayPartIDList);
                    string[] estimateArray = Functions.Split(estimatesIDList);
                    #endregion

                    //loop through each length of each type and create a tab for it
                    for (int marketCounter = 0; marketCounter < marketArray.Length; marketCounter++)
                    {
                        int marketID = Functions.cmm_cint(marketArray[marketCounter]);

                        for (int formatCounter = 0; formatCounter < formatArray.Length; formatCounter++)
                        {
                            int formatID = Functions.cmm_cint(formatArray[formatCounter]);

                            for (int ownerCounter = 0; ownerCounter < ownerArray.Length; ownerCounter++)
                            {
                                int ownerID = Functions.cmm_cint(ownerArray[ownerCounter]);

                                for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                                {
                                    int stationID = Functions.cmm_cint(stationArray[stationCounter]);

                                    for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                                    {
                                        int demoID = Functions.cmm_cint(demoArray[demoCounter]);

                                        for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                                        {
                                            int dayPartID = CMM.Functions.cmm_cint(dayPartArray[dayPartCounter]);

                                            for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                                            {
                                                int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);

                                                tabCounter++;
                                                tabBuilderList[tabCounter] = new TabBuilder();
                                                tabBuilderList[tabCounter].ValidRecord = true;
                                                tabBuilderList[tabCounter].CMMMarketID = marketID;
                                                tabBuilderList[tabCounter].CMMFormatID = formatID;
                                                tabBuilderList[tabCounter].CMMOwnerID = ownerID;
                                                tabBuilderList[tabCounter].InternalNielsenStationID = stationID;
                                                tabBuilderList[tabCounter].CMMDemoID = demoID;
                                                tabBuilderList[tabCounter].CMMDayPartID = dayPartID;
                                                tabBuilderList[tabCounter].CMMEstimateID = estimateID;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    int chartTabCounter = 0;
                    /***************************************************************************************/
                    //Loopt thorugh all Chart Options and build charts
                    /***************************************************************************************/
                    for (int chartCounter = 0; chartCounter < tallyReportGroup.ChartList.Length; chartCounter++)
                    {
                        CMM.TallyReportGroupChart tallyReportGroupChart = tallyReportGroup.ChartList[chartCounter];
                        CMM.NielsenStation[] nielsenStationList = Excel.GetChartStationTabList(tallyReportGroup, tallyReportGroupChart);
                        string chartTabName = "";

                        switch (tallyReportGroupChart.ChartType)
                        {
                            case TallyReport.CHART_TYPE_COMBINED_IHEART_ONLY:
                                #region
                                for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                                {
                                    CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];
                                    string stationName = "iHM Stations";

                                    chartTabCounter++;
                                    chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " " + stationName;
                                    chartTabName = Functions.cmm_left(chartTabName, 30);

                                    tabCounter++;
                                    tabBuilderList[tabCounter] = new TabBuilder();
                                    tabBuilderList[tabCounter].ValidRecord = true;
                                    tabBuilderList[tabCounter].ChartTab = true;
                                    tabBuilderList[tabCounter].TabName = chartTabName;

                                }
                                break;
                            #endregion
                            case TallyReport.CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS:
                                #region
                                for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                                {
                                    CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];
                                    string stationName = nielsenStation.CMMStation.StationName;

                                    chartTabCounter++;
                                    chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " " + stationName;
                                    chartTabName = Functions.cmm_left(chartTabName, 30);

                                    tabCounter++;
                                    tabBuilderList[tabCounter] = new TabBuilder();
                                    tabBuilderList[tabCounter].ValidRecord = true;
                                    tabBuilderList[tabCounter].ChartTab = true;
                                    tabBuilderList[tabCounter].TabName = chartTabName;

                                }
                                #endregion
                                break;
                            case TallyReport.CHART_TYPE_COMBINED_ALL_STATIONS:
                                #region

                                chartTabCounter++;
                                chartTabName = "C-" + Functions.cmm_leadingZeros(chartTabCounter, 3) + " All Stations";
                                chartTabName = Functions.cmm_left(chartTabName, 30);

                                tabCounter++;
                                tabBuilderList[tabCounter] = new TabBuilder();
                                tabBuilderList[tabCounter].ValidRecord = true;
                                tabBuilderList[tabCounter].ChartTab = true;
                                tabBuilderList[tabCounter].TabName = chartTabName;

                                #endregion
                                break;
                        }

                    }

                    //clear out any bad tabs/just in case
                    tabBuilderList = Array.FindAll(tabBuilderList, x => x.ValidRecord == true);

                    //build the name of the tab for each one
                    for (int counter = 0; counter < tabBuilderList.Length; counter++)
                    {
                        TabBuilder tabBuilder = tabBuilderList[counter];

                        //only for none chart tabs
                        if (!tabBuilder.ChartTab)
                        {
                            string tabName = ""; // tallyReportGroup.TabName;

                            if ((tabBuilder.CMMMarketID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_MARKET))
                            {
                                CMM.Market cmmMarket = CMM.Market.Find(tallyReportGroup.FinalMarketList, tabBuilder.CMMMarketID);
                                CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

                                string marketName = nielsenMarket.NielsenMarketAbbreviation;

                                if (string.IsNullOrEmpty(marketName))
                                {
                                    marketName = Functions.cmm_left(nielsenMarket.NielsenMarketName, 30);
                                }

                                marketName = CleanTabName(marketName);
                                tabName = marketName;
                            }

                            if ((tabBuilder.CMMFormatID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT))
                            {
                                CMM.Format cmmFormat = CMM.Format.Find(tallyReportGroup.FinalFormatList, tabBuilder.CMMFormatID);

                                string formatName = Functions.UpperCase(Functions.cmm_left(cmmFormat.FormatName, 30));
                                formatName = CleanTabName(formatName);
                                tabName = formatName;
                            }

                            if ((tabBuilder.CMMOwnerID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER))
                            {
                                CMM.Owner cmmOwner = CMM.Owner.Find(tallyReportGroup.FinalOwnerList, tabBuilder.CMMOwnerID);

                                string ownerName = Functions.UpperCase(Functions.cmm_left(cmmOwner.OwnerName, 30));
                                ownerName = CleanTabName(ownerName);
                                tabName = ownerName;
                            }

                            if ((tabBuilder.InternalNielsenStationID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_STATION))
                            {
                                NielsenStation findNielsenStataion = NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, tabBuilder.InternalNielsenStationID);

                                if (findNielsenStataion.NielsenStationID > 0)
                                {
                                    CMM.Station cmmStation = new Station(findNielsenStataion.CMMStationID);

                                    tabName += "_" + cmmStation.StationName;
                                }
                                else
                                {
                                    tabName += "_NONE";
                                }
                            }

                            if ((tabBuilder.CMMDemoID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DEMO))
                            {
                                CMM.TallyDemoStandard tallyDemo = new TallyDemoStandard(tabBuilder.CMMDemoID);
                                tabName = tallyDemo.DemoStandardName;
                                tabName = Functions.cmm_replace(tabName, "+", "");
                            }

                            if ((tabBuilder.CMMDayPartID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DAYPART))
                            {
                                CMM.TallyDayPartStandard tallyDayPart = new TallyDayPartStandard(tabBuilder.CMMDayPartID);

                                tabName = tallyDayPart.DayPartStandardName;
                            }

                            if ((tabBuilder.CMMEstimateID > 0) && (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE))
                            {
                                CMM.TallyEstimateDefinition tallyEstimate = new TallyEstimateDefinition(tabBuilder.CMMEstimateID);

                                tabName = tallyEstimate.EstimateDefinitionDescription;
                            }

                            if (tabName.Length > 30)
                            {
                                tabName = Functions.cmm_left(tabName, 30);
                            }

                            tabBuilder.TabName = tabName;
                        }
                    }
                    return tabBuilderList;
                }
            }

        }
        /*******************************************************************************************************/
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class Connect
        {
            /*******************************************************************************************************/
            /*******************************************************************************************************/
            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                return hasAccess;
            }

            public static CMM.NielsenMarket[] FullNielsenMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.NielsenMarket[] list = new CMM.NielsenMarket[0];

                string localFunctoin = "TallyReport.Connect.FullNielsenMarketList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "TallyReport_Process";
                    data.AddParam("@Type", "tally-report-full-nielsen-market-list");
                    dt = data.GetData(true, localFunctoin);
                    list = new NielsenMarket[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new NielsenMarket();
                        list[counter].LoadRecord(row, localFunctoin);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;
            }
            public static CMM.Market[] FullCMMMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Market[] list = new CMM.Market[0];

                string localFunctoin = "TallyReport.Connect.FullCMMMarketList";

                int counter = -1;
                try
                {

                    data.StoredProcedure = "TallyReport_Process";
                    data.AddParam("@Type", "tally-report-full-cmm-market-list");
                    dt = data.GetData(true, localFunctoin);
                    list = new Market[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        counter++;
                        list[counter] = new Market();
                        list[counter].LoadRecord(row);
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;
            }

            public static CMM.Station[] FullStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] list = new CMM.Station[0];

                string localFunctoin = "TallyReport.Connect.FullStationList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "TallyReport_Process";
                    data.AddParam("@Type", "tally-report-full-cmm-list");
                    dt = data.GetData(true, localFunctoin);
                    list = new Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Station();
                        list[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;
            }
            public static Station[] StationPermissionList(Personnel personnel, Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel,true);

                //return the list
                return filteredStationList;

            }

            /*******************************************************************************************************/

            public static CMM.Market[] MarketPermissionList(Personnel personnel, Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.iHeartTrendsCustomReportsAllAccess);

                //now filter out the stations that the user has access to from the list of available stations
                Market[] filteredMarketLIst = Market.ListFromStationList(productStationList);

                //return the list
                return filteredMarketLIst;

            }
            public static CMM.NielsenMarket[] TallyMarketPermissionList(Personnel personnel, Station[] productStationList = null)
            {

                CMM.Market[] productMarketList = FullCMMMarketList();


                CMM.Market[] filteredMarketLIst = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);


                NielsenMarket[] nielsenMarketList = NielsenMarket.ListFromCMMMarketList(filteredMarketLIst, true);


                //return the list
                return nielsenMarketList;

            }
            /*******************************************************************************************************/

            public static CMM.Format[] FormatPermissionList(Personnel personnel, Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.iHeartTrendsCustomReportsAllAccess);


                //now filter out the stations that the user has access to from the list of available stations
                Format[] filteredFormatLIst = Format.ListFromStationList(filteredStationList);

                //return the list
                return filteredFormatLIst;

            }
            /*******************************************************************************************************/

        }

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class UniqueDataSet
        {
            public int NielsenCalendarID = 0;
            public int NielsenMarketID = 0;
            public int TallyDayPartStandardID = 0;
            public int TallyEstimateDefiniationID = 0;
            public int TallyDemoStandardID = 0;

            public bool SummaryData = false;
            public int SummaryOwnerID = 0;


            public bool ValidRecord = false;


            public UniqueDataSet()
            {

            }

            public static UniqueDataSet Find(UniqueDataSet[] uniqueDataSetList, int nielsenCalendarID, int nielsenMarketID, int tallyDaypartStandardID, int tallyEstimateDefiniationID, int tallyDemoStandardID)
            {

                for (int counter = 0; counter < uniqueDataSetList.Length; counter++)
                {
                    UniqueDataSet uniqueDataSet = uniqueDataSetList[counter];

                    if (uniqueDataSet.NielsenCalendarID == nielsenCalendarID)
                    {
                        if (uniqueDataSet.NielsenMarketID == nielsenMarketID)
                        {
                            if (uniqueDataSet.TallyDayPartStandardID == tallyDaypartStandardID)
                            {
                                if (uniqueDataSet.TallyEstimateDefiniationID == tallyEstimateDefiniationID)
                                {
                                    if (uniqueDataSet.TallyDemoStandardID == tallyDemoStandardID)
                                    {
                                        return uniqueDataSet;
                                    }

                                }
                            }
                        }
                    }
                }

                UniqueDataSet noDataSet = new UniqueDataSet();
                return noDataSet;
            }

        }

        public class Quarters
        {
            public int BookQuarter = 0;
            public int BookYear = 0;
            public int ComputedNielsenCalendarID = 0;

            public NielsenCalendar[] NielsenCalendarList = null;

            public bool ValidRecord = false;

            public Quarters()
            {

            }

            public static Quarters[] AddQuarter(Quarters[] quarterlist, int bookQuarter, int bookYear)
            {

                if (quarterlist == null)
                {
                    quarterlist = new Quarters[1];
                    quarterlist[0] = new Quarters();
                    quarterlist[0].BookQuarter = bookQuarter;
                    quarterlist[0].BookYear = bookYear;
                    quarterlist[0].ValidRecord = true;
                    quarterlist[0].ComputedNielsenCalendarID = (bookYear * 10) + bookQuarter;

                    return quarterlist;
                }

                bool quarterFound = false;

                for (int counter = 0; counter < quarterlist.Length; counter++)
                {
                    Quarters quarter = quarterlist[counter];
                    if ((quarter.BookYear == bookYear) && (quarter.BookQuarter == bookQuarter))
                    {
                        quarterFound = true;
                    }
                }

                if (!quarterFound)
                {

                    //otherwise lets resize
                    Array.Resize(ref quarterlist, quarterlist.Length + 1);
                    quarterlist[quarterlist.Length - 1] = new Quarters();
                    quarterlist[quarterlist.Length - 1].BookQuarter = bookQuarter;
                    quarterlist[quarterlist.Length - 1].BookYear = bookYear;
                    quarterlist[quarterlist.Length - 1].ValidRecord = true;
                    quarterlist[quarterlist.Length - 1].ComputedNielsenCalendarID = (bookYear * 10) + bookQuarter;
                }
                return quarterlist;

            }
            public void InitializeCalendars()
            {
                this.NielsenCalendarList = new NielsenCalendar[3];
                for (int counter = 0; counter < this.NielsenCalendarList.Length; counter++)
                {
                    this.NielsenCalendarList[counter] = new NielsenCalendar();
                }
            }
            public void AddCalendar(NielsenCalendar nielsenCalendar)
            {
                for (int counter = 0; counter < this.NielsenCalendarList.Length; counter++)
                {
                    CMM.NielsenCalendar quarterNielsenCalendar = this.NielsenCalendarList[counter];
                    if (quarterNielsenCalendar.NielsenCalendarID == 0)
                    {
                        this.NielsenCalendarList[counter] = nielsenCalendar;
                        break;
                    }
                }
            }
            public void AddCalendars(NielsenCalendar[] nielsenCalendarList)
            {
                for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];
                    if ((nielsenCalendar.BookQuarter == this.BookQuarter) && (nielsenCalendar.BookYear == this.BookYear))
                    {
                        this.AddCalendar(nielsenCalendar);
                    }
                }

                this.NielsenCalendarList = Array.FindAll(this.NielsenCalendarList, x => x.BookMonth > 0);

            }


        }

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public class ShowInExcel
        {
            //standard fields

            public bool StandardValue = false;
            public bool MarketRank = false;
            public bool ReportRank = false;

            //Standard Fields


            //maybe
            public bool DisplayScoreDifference = false;
            public bool DisplayPercentDifference = false;
            public bool SummaryTotalNumStations = false;
            public bool SummaryTotalValue = false;
            public bool SummaryTotalRank = false;
            public bool SummaryAvgValue = false;
            public bool SummaryAvgRank = false;
            public bool ShowTotalDifference = false;
            public bool ShowAvgDifference = false;
            public bool ShowBookAverage = false;
            public bool ShowGroupMarketRank = false;
            public bool ShowGroupReportRank = false;
            public bool ShowCompareDifferenceMarketRank = false;
            public bool ShowCompareDifferenceChangeMarketRank = false;
            public bool ShowCompareDifferenceReportRank = false;
            public bool ShowCompareDifferenceChangeReportRank = false;
            public bool ShowCompareDifferenceGroupByMarketRank = false;
            public bool ShowCompareDifferenceChangeGroupByMarketRank = false;
            public bool ShowCompareDifferenceGroupByReportRank = false;
            public bool ShowCompareDifferenceChangeGroupByReportRank = false;
            public bool ShowCompareDifferencePercentageMarketRank = false;
            public bool ShowCompareDifferencePercentageReportRank = false;

            public bool ShowCompareDifferencePercentageGroupByMarketRank = false;
            public bool ShowCompareDifferencePercentageGroupByReportRank = false;

            public bool ShowAverageMarketRank = false;
            public bool ShowAverageReportRank = false;

            public bool ShowAverageGroupByMarketRank = false;
            public bool ShowAverageGroupByReportRank = false;

            public ShowInExcel()
            {

            }


            public static void SetShowOptions(CMM.TallyReportGroup reportGroup)
            {
                for (int counter = 0; counter < reportGroup.BookDataList.Length; counter++)
                {
                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[counter];
                    UpdateValues(reportGroup, reportGroupBook);
                }
            }
            public static void UpdateValues(CMM.TallyReportGroup reportGroup, CMM.TallyReportGroupBook reportGroupBook)
            {

                //get a quick/shorter refernence
                TallyReport.ShowInExcel showInExcel = reportGroupBook.ShowInExcel;


                //StandardValue
                #region
                showInExcel.StandardValue = false;

                if (!reportGroupBook.HideBookValues)
                {

                    if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.StandardValue = true;
                    }
                    else
                    {

                        showInExcel.StandardValue = true;
                    }
                }
                #endregion

                //DisplayScoreDifference
                #region
                showInExcel.DisplayScoreDifference = false;
                if (reportGroupBook.CompareHasData)
                {                   
                    showInExcel.DisplayScoreDifference = reportGroupBook.DisplayScoreDifference;

                    //summary value, only show if we are showing individual stations
                    if ((reportGroupBook.DisplayScoreDifference) && (reportGroup.SummaryShowStations))
                    {
                        showInExcel.DisplayScoreDifference = true;
                    }
                }
                #endregion

                //DisplayPercentDifference
                #region
                showInExcel.DisplayPercentDifference = false;
                if (reportGroupBook.CompareHasData)
                {
                    showInExcel.DisplayPercentDifference = reportGroupBook.DisplayPercentDifference;

                    //summary value, only show if we are showing individual stations
                    if ((reportGroupBook.DisplayPercentDifference) && (reportGroup.SummaryShowStations))
                    {
                        showInExcel.DisplayPercentDifference = true;
                    }
                }
                #endregion

                //SummaryTotalNumStations
                #region
                showInExcel.SummaryTotalNumStations = false;
                #endregion

                //SummaryTotalValue
                #region
                showInExcel.SummaryTotalValue = false;
                if (!reportGroupBook.HideBookValues)
                {
                    //only if it is a summary option to we want to check                     
                    if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.SummaryTotalValue = reportGroup.SummaryShowTotalValue;
                    }
                }
                #endregion

                //SummaryTotalRank
                #region
                showInExcel.SummaryTotalRank = false;
                if (!reportGroupBook.HideBookValues)
                {
                    //only if it is a summary option to we want to check                     
                    if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.SummaryTotalRank = reportGroup.SummaryShowTotalRank;
                    }
                }
                #endregion

                //SummaryAvgValue
                #region
                showInExcel.SummaryAvgValue = false;
                if (!reportGroupBook.HideBookValues)
                {
                    //only if it is a summary option to we want to check                     
                    if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.SummaryAvgValue = reportGroup.SummaryShowAverageValue;
                    }
                }
                #endregion

                //SummaryAvgRank
                #region
                showInExcel.SummaryAvgRank = false;
                if (!reportGroupBook.HideBookValues)
                {
                    if (reportGroup.SummaryByOption != TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.SummaryAvgRank = reportGroup.SummaryShowAverageRank;
                    }
                }
                #endregion

                //ShowTotalDifference
                #region
                showInExcel.ShowTotalDifference = false;
                showInExcel.ShowTotalDifference = reportGroup.SummaryShowTotalDifference;
                if ((reportGroupBook.HideBookValues) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowTotalDifference = false;
                }
                #endregion

                //ShowAvgDifference
                #region
                showInExcel.ShowAvgDifference = false;
                showInExcel.ShowAvgDifference = reportGroup.SummaryShowAverageDifference;
                if ((reportGroupBook.HideBookValues) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowAvgDifference = false;
                }
                #endregion

                //ShowBookAverage
                #region
                showInExcel.ShowBookAverage = reportGroupBook.ShowBookAverage;
                #endregion

                //MarketRank
                #region
                showInExcel.MarketRank = false;
                if ((!reportGroupBook.HideBookValues) && (reportGroupBook.ShowMarketRank))
                {
                    showInExcel.MarketRank = true;

                }
                #endregion

                //ReportRank
                #region
                showInExcel.ReportRank = false;
                if ((!reportGroupBook.HideBookValues) && (reportGroupBook.ShowReportRank))
                {
                    showInExcel.ReportRank = true;

                }
                #endregion

                //ShowGroupMarketRank
                #region
                showInExcel.ShowGroupMarketRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (reportGroupBook.HideBookValues) || (!reportGroupBook.ShowGroupMarketRank))
                {
                    showInExcel.ShowGroupMarketRank = false;
                }
                else
                {
                    if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.ShowGroupMarketRank = true;
                    }
                    else
                    {
                        if (reportGroup.SummaryShowStations)
                        {
                            showInExcel.ShowGroupMarketRank = true;
                        }
                    }
                }
                #endregion

                //ShowGroupReportRank
                #region
                showInExcel.ShowGroupReportRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (reportGroupBook.HideBookValues) || (!reportGroupBook.ShowGroupReportRank))
                {
                    showInExcel.ShowGroupReportRank = false;
                }
                else
                {
                    if (reportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
                    {
                        showInExcel.ShowGroupReportRank = false;
                    }
                    else
                    {
                        if (reportGroup.SummaryShowStations)
                        {
                            showInExcel.ShowGroupReportRank = true;
                        }                        
                    }
                }
                #endregion

                //ShowCompareDifferenceMarketRank
                #region
                showInExcel.ShowCompareDifferenceMarketRank = false;
                if((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferenceMarketRank))
                {
                    showInExcel.ShowCompareDifferenceMarketRank = true;
                }
                #endregion

                //ShowCompareDifferenceChangeMarketRank
                #region
                showInExcel.ShowCompareDifferenceChangeMarketRank = false;
                if ((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferenceChangeMarketRank))
                {
                    showInExcel.ShowCompareDifferenceMarketRank = true;
                }
                #endregion

                //ShowCompareDifferenceReportRank
                #region
                showInExcel.ShowCompareDifferenceReportRank = false;
                if ((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferenceReportRank))
                {
                    showInExcel.ShowCompareDifferenceReportRank = true;
                }
                #endregion

                //ShowCompareDifferenceChangeReportRank
                #region
                showInExcel.ShowCompareDifferenceChangeReportRank = false;
                if ((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferenceChangeReportRank))
                {
                    showInExcel.ShowCompareDifferenceChangeReportRank = true;
                }

                #endregion

                //ShowCompareDifferenceGroupByMarketRank
                #region
                showInExcel.ShowCompareDifferenceGroupByMarketRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferenceGroupByMarketRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferenceGroupByMarketRank)
                    {
                        showInExcel.ShowCompareDifferenceGroupByMarketRank = true;
                    }
                }
                #endregion

                //ShowCompareDifferenceChangeGroupByMarketRank
                #region
                showInExcel.ShowCompareDifferenceChangeGroupByMarketRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferenceChangeGroupByMarketRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferenceChangeGroupByMarketRank)
                    {
                        showInExcel.ShowCompareDifferenceChangeGroupByMarketRank = true;
                    }
                }
                #endregion

                //ShowCompareDifferenceGroupByReportRank
                #region
                showInExcel.ShowCompareDifferenceGroupByReportRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferenceGroupByReportRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferenceGroupByReportRank)
                    {
                        showInExcel.ShowCompareDifferenceGroupByReportRank = true;
                    }
                }
                #endregion

                //ShowCompareDifferenceChangeGroupByReportRank
                #region
                showInExcel.ShowCompareDifferenceChangeGroupByReportRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferenceChangeGroupByReportRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferenceChangeGroupByReportRank)
                    {
                        showInExcel.ShowCompareDifferenceChangeGroupByReportRank = true;
                    }
                }
                #endregion

                //ShowMarketDifferencePercentageAllStationsValueRan
                #region
                showInExcel.ShowCompareDifferencePercentageMarketRank = false;
                if ((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferencePercentageMarketRank))
                {
                    showInExcel.ShowCompareDifferencePercentageMarketRank = true;
                }
                #endregion

                //ShowCompareDifferencePercentageReportRank
                #region
                showInExcel.ShowCompareDifferencePercentageReportRank = false;
                if ((reportGroupBook.CompareHasData) && (reportGroupBook.ShowCompareDifferencePercentageReportRank))
                {
                    showInExcel.ShowCompareDifferencePercentageReportRank = true;
                }
                #endregion

                //ShowCompareDifferencePercentageGroupByMarketRank
                #region
                showInExcel.ShowCompareDifferencePercentageGroupByMarketRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferencePercentageGroupByMarketRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferencePercentageGroupByMarketRank)
                    {
                        showInExcel.ShowCompareDifferencePercentageGroupByMarketRank = true;
                    }

                }
                #endregion

                //ShowCompareDifferencePercentageGroupByReportRank
                #region
                showInExcel.ShowCompareDifferencePercentageGroupByReportRank = false;
                if ((reportGroup.GroupByOption == TallyReport.GROUP_BY_NONE) || (!reportGroupBook.CompareHasData))
                {
                    showInExcel.ShowCompareDifferencePercentageGroupByReportRank = false;
                }
                else
                {
                    if (reportGroupBook.ShowCompareDifferencePercentageGroupByReportRank)
                    {
                        showInExcel.ShowCompareDifferencePercentageGroupByReportRank = true;
                    }

                }
                #endregion

                //ShowAverageMarketRank
                #region
                showInExcel.ShowAverageMarketRank = false;
                if ((reportGroupBook.ShowBookAverage) && (reportGroupBook.ShowAverageMarketRank))
                {
                    showInExcel.ShowAverageMarketRank = true;
                }
                #endregion

                //ShowAverageReportRank
                #region
                showInExcel.ShowAverageReportRank = false;
                if ((reportGroupBook.ShowBookAverage) && (reportGroupBook.ShowAverageReportRank))
                {
                    showInExcel.ShowAverageReportRank = true;
                }
                #endregion

                //ShowAverageGroupByMarketRank
                #region
                showInExcel.ShowAverageGroupByMarketRank = false;
                if ((reportGroup.GroupByOption != TallyReport.GROUP_BY_NONE) && (reportGroupBook.ShowBookAverage))
                {
                    if (reportGroupBook.ShowAverageGroupByMarketRank)
                    {
                        showInExcel.ShowAverageGroupByMarketRank = true;
                    }
                }
                #endregion


                //ShowAverageGroupByReportRank
                #region
                showInExcel.ShowAverageGroupByReportRank = false;
                if ((reportGroup.GroupByOption != TallyReport.GROUP_BY_NONE) && (reportGroupBook.ShowBookAverage))
                {
                    if (reportGroupBook.ShowAverageGroupByReportRank)
                    {
                        showInExcel.ShowAverageGroupByReportRank = true;
                    }
                }
                #endregion

            }
        }

    }
}
