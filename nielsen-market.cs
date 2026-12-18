using System;
using System.Collections.Generic;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class NielsenMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 507;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenMarketID = 0;
        public string NielsenMarketName = "ZZ - N/A";
        public string NielsenMarketCode = "";
        public int NielsenMarketRank = 999;
        public string NielsenMarketAbbreviation = "";

        public int NielsenPPMDiaryTypeID = 0;
        public bool IsTallyMarket = false;
        public int LastWeeklyNielsenCalendarID = 0;

        public int GroupNumber = 0;

        public int IHeartTrendReportDownloadID = 0;
        public int PreviousIHeartTrendReportDownloadID = 0;

        public string IHeartTrendReportLastCreated = "";
        public bool iHeartTrendsReportAllowBuild = false;
        public bool IHeartTrendReportBuildReport = false;
        public int IHeartTrendReportLastNielsenCalendarID = 0;

        public string StatusLastReportBuild = ""; //1.21.25
        public bool IHeartMarket = false;
        public string iHeartTrendReportSendTime = ""; //the time it can be sent
        public bool iHeartTrendQAApprovalSent = false; //2.13.24

        public bool iHeartTrendReportWeeklyBotFileProcessed = false;
        public int iHeartTrendReportWeeklyBotFileProcessedEmailSentCount = 0;

        public bool PDFAttachmentFilesSent = false;

        public string TrendReportStatus = "";
        public string WeeklyBotFileBeingProcessed = ""; //2.28.25

        public bool iHeartTrendGroupSummarySent = false;
        public bool HasHispanicInTally = false; ///6.18.25

        public bool TallyDataExtracted = false;//6.20.25



        public int SingleFileDownloadID = 0;
        public int SingleFilePreviousDownloadID = 0;
        //dion_delete public string SingleFileDateSent = "";
        public bool SingleFileAvailableEmailSent = false;
        public bool SingleFileGroupEmailSent = false;
        public bool SingleFileWeeklyEmailSent = false;



        public bool IACBuildReport = false;
        public bool KillTrendReportBuild = false;   //10.10.25
        public string LastTrendReportActivity = "";
        public string AWSTrendServerBuildOn = ""; //10.20.252

        //new alert emails - 6.6.25
        //dion_delete-7.25.26 public bool NewReportAtAGlance = false;
        //dion_delete-7.25.26public bool NewReportCumeDensity = false;
        //dion_delete-7.25.26public bool NewReportDemoDaypart = false;
        //dion_delete-7.25.26public bool NewReportMarketHighlight = false;
        //dion_delete-7.25.26public bool NewReportMonthlyCAR = false;
        //dion_delete-7.25.26public bool NewReportPPMOccasions = false;
        //dion_delete-7.25.26public bool NewReportPanelTurnover = false;
        //dion_delete-7.25.26public bool NewReportQHChartBuilder = false;
        //dion_delete-7.25.26public bool NewReportRatingsDashboard = false;
        //dion_delete-7.25.26public bool NewReportEarlyWarning = false;
        //dion_delete-7.25.26public bool NewReportAQHGrowth = false;
        //dion_delete-7.25.26public bool NewReportCPRInsight = false;
        //dion_delete-7.25.26public bool NewReportKicksAndKisses = false;
        //dion_delete-7.25.26public bool NewReportRatingsBuilder = false;
        //dion_delete-7.25.26public bool NewReportTrends = false;
        //dion_delete-7.25.26public bool NewReport3MWorksheet = false;
        //dion_delete-7.25.26 public bool NewReportMarketTrends = false; //4.15.26
        //dion_delete-7.25.26 public bool NewReportDemoBreakout = false; //4.15.26
        //dion_delete-7.25.26 public bool NewReportNielsenEBook = false; //5.9.26

        public bool SendAlertEmail = false;

        //For Auto IAC Mashup
        public bool SendIACMashup = false; //7.5.26



        //not really used
        public int IACReportDownloadID = 0;
        public string IACReportDateSent = "";
        public int MarketHighlightsDownloadID = 0;
        public string MarketHighlightsDateSent = "";
        public bool MarketHighlightGroupSummarySent = false;
      
        //this is last update from Dave Denver's sheet
        public double MarketBlackComp12Plus = 0;
        public double MarketHispanicComp12Plus = 0;
        public string NielsenRatingsLastUpdated = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //for tally report building 
        public CMM.TallyBookData[] TallyBookDataList = null;

        //DELETE FIELDS
        //  public int Metro12PlusPopulation = 0;  //4.9.22
        //  public int Hispanic12PlusPopulation = 0; //4.9.22
        //        public double Hispanic12PlusPercentOfMetro = 0; //4.9.22
        //      public int Black12PlusPopulation = 0; //4.9.22
        //    public double Black12PlusPercentOfMetro = 0; //4.9.22
        //        public int KicksAndKissesDownloadID = 0;
        //        public int KicksAndKissesPreviousDownloadID = 0;
        // public string KicksAndKissesDateSent = "";
        //dion_delete        public bool KicksAndKissesGroupSummarySent = false;

        //        public int CumeDensityDownloadID = 0;
        //public int CumeDensityPreviousDownloadID = 0;
        //        public string CumeDensityDateSent = "";
        //dion_delete public bool CumeDensityGroupSummarySent = false;

        //dion_Delete  public int QHChartDownloadID = 0;
        //dion_Delete  public int QHChartPreviousDownloadID = 0;
        //dion_Delete public string QHChartDateSent = "";

        //dion_Delete        public int DemoDaypartDownloadID = 0;
        //dion_Delete public int DemoDaypartPreviousDownloadID = 0;
        //dion_Deletepublic string DemoDaypartDateSent = "";
        //dion_Delete public bool DemoDaypartGroupSummarySent = false;

        //public int QHChartBuildersDownoadID = 0;
        //public int QHChartBuildersPreviousDownloadID = 0;
        //public string QHChartBuildersDateSent = "";
        //public bool QHChartBuildersGroupSummarySent = false;

        //dion_Delete public int PPMOccasionDownloadID = 0;
        //dion_Delete        public int PPMOccasionPreviousDownloadID = 0;
        //dion_Delete public string PPMOccasionDateSent = "";


        //dion_Deletepublic bool iHeartTrendReportAvailableEmailSent = false;
        //dion_Deletepublic bool iHeartTrendReportGroupEmailSent = false;
        //dion_Deletepublic bool iHeartTrendReportWeeklyEmailSent = false;

        /*************************************************************************/

        /*************************************************************************/
        public NielsenMarket()
        {
        }
        public NielsenMarket(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenMarket(int)";
            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-information");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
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
            string localFunction = "NielsenMarket.LoadRecord(" + function + ")";
            try
            {
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.NielsenMarketName = DatabaseConnect.DataRowField(row, "NielsenMarketName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.NielsenMarketRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketRank", localFunction));
                this.NielsenMarketCode =DatabaseConnect.DataRowField(row, "NielsenMarketCode", localFunction);
                this.NielsenMarketAbbreviation = DatabaseConnect.DataRowField(row, "NielsenMarketAbbreviation", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.NielsenPPMDiaryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenPPMDiaryTypeID", localFunction));

                this.IsTallyMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsTallyMarket", localFunction));
                this.LastWeeklyNielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LastWeeklyNielsenCalendarID", localFunction));
                this.GroupNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GroupNumber", localFunction));

                this.MarketBlackComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketBlackComp12Plus", localFunction));
                this.MarketHispanicComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketHispanicComp12Plus", localFunction));
                this.NielsenRatingsLastUpdated = DatabaseConnect.DataRowField(row, "NielsenRatingsLastUpdated", localFunction);


                this.iHeartTrendsReportAllowBuild = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendsReportAllowBuild", localFunction));
                this.IHeartTrendReportBuildReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportBuildReport", localFunction));
                this.IHeartTrendReportDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportDownloadID", localFunction));
                this.PreviousIHeartTrendReportDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PreviousIHeartTrendReportDownloadID", localFunction));
                this.IHeartTrendReportLastNielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportLastNielsenCalendarID", localFunction));
                this.IHeartTrendReportLastCreated = DatabaseConnect.DataRowField(row, "IHeartTrendReportLastCreated", localFunction);
                this.IHeartMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartMarket", localFunction));
                this.iHeartTrendReportSendTime = DatabaseConnect.DataRowField(row, "iHeartTrendReportSendTime", localFunction);
                this.StatusLastReportBuild = DatabaseConnect.DataRowField(row, "StatusLastReportBuild", localFunction);
                this.iHeartTrendQAApprovalSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendQAApprovalSent", localFunction));
                this.PDFAttachmentFilesSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFAttachmentFilesSent", localFunction));
                this.iHeartTrendReportWeeklyBotFileProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendReportWeeklyBotFileProcessed", localFunction));
                this.iHeartTrendReportWeeklyBotFileProcessedEmailSentCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "iHeartTrendReportWeeklyBotFileProcessedEmailSentCount", localFunction));
                this.iHeartTrendGroupSummarySent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendGroupSummarySent", localFunction));
                this.HasHispanicInTally = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasHispanicInTally", localFunction));
                this.TallyDataExtracted = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TallyDataExtracted", localFunction));

                this.TrendReportStatus = DatabaseConnect.DataRowField(row, "TrendReportStatus", localFunction);
                this.WeeklyBotFileBeingProcessed = DatabaseConnect.DataRowField(row, "WeeklyBotFileBeingProcessed", localFunction);

                //dion_Delete    this.KicksAndKissesDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KicksAndKissesDownloadID", localFunction));
                //dion_Delete    this.KicksAndKissesPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KicksAndKissesPreviousDownloadID", localFunction));
                //dion_Delete    this.KicksAndKissesDateSent = DatabaseConnect.DataRowField(row, "KicksAndKissesDateSent", localFunction);

                //dion_Delete  this.CumeDensityDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CumeDensityDownloadID", localFunction));
                //dion_Delete this.CumeDensityPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CumeDensityPreviousDownloadID", localFunction));
                //dion_Delete this.CumeDensityDateSent = DatabaseConnect.DataRowField(row, "CumeDensityDateSent", localFunction);

                //dion_Delete this.QHChartDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QHChartDownloadID", localFunction));
                //dion_Delete this.QHChartPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QHChartPreviousDownloadID", localFunction));
                //dion_Delete  this.QHChartDateSent = DatabaseConnect.DataRowField(row, "QHChartDateSent", localFunction);

                //dion_Deletethis.DemoDaypartDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DemoDaypartDownloadID", localFunction));
                //dion_Delete this.DemoDaypartPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DemoDaypartPreviousDownloadID", localFunction));
                //dion_Delete this.DemoDaypartDateSent = DatabaseConnect.DataRowField(row, "DemoDaypartDateSent", localFunction);

                // this.QHChartBuildersDownoadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QHChartBuildersDownoadID", localFunction));
                //this.QHChartBuildersPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QHChartBuildersPreviousDownloadID", localFunction));
                //this.QHChartBuildersDateSent = DatabaseConnect.DataRowField(row, "QHChartBuildersDateSent", localFunction);

                //dion_Delete this.PPMOccasionDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PPMOccasionDownloadID", localFunction));
                //dion_Delete this.PPMOccasionPreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PPMOccasionPreviousDownloadID", localFunction));
                //dion_Delete this.PPMOccasionDateSent = DatabaseConnect.DataRowField(row, "PPMOccasionDateSent", localFunction);

                //dion_Delete this.SingleFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SingleFileDownloadID", localFunction));
                this.SingleFilePreviousDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SingleFilePreviousDownloadID", localFunction));
                this.SingleFileAvailableEmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SingleFileAvailableEmailSent", localFunction));
                this.SingleFileGroupEmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SingleFileGroupEmailSent", localFunction));
                this.SingleFileWeeklyEmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SingleFileWeeklyEmailSent", localFunction));
                this.IACBuildReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IACBuildReport", localFunction));


                this.LastTrendReportActivity = DatabaseConnect.DataRowField(row, "LastTrendReportActivity", localFunction);
                this.AWSTrendServerBuildOn = DatabaseConnect.DataRowField(row, "AWSTrendServerBuildOn", localFunction);
                this.KillTrendReportBuild = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KillTrendReportBuild", localFunction));




                 this.SendAlertEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendAlertEmail", localFunction));
                this.SendIACMashup = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendIACMashup", localFunction));


                /* ??*/
                this.MarketHighlightsDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketHighlightsDownloadID", localFunction));
                this.MarketHighlightsDateSent = DatabaseConnect.DataRowField(row, "MarketHighlightsDateSent", localFunction);
                this.MarketHighlightGroupSummarySent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketHighlightGroupSummarySent", localFunction));
                this.IACReportDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACReportDownloadID", localFunction));
                this.IACReportDateSent = DatabaseConnect.DataRowField(row, "IACReportDateSent", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(NielsenMarket.MasterTableID, fieldName, this.NielsenMarketID, fieldValue);
        }
        public static void Update(int nielsenMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            nielsenMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            
            if (string.IsNullOrEmpty(this.NielsenMarketName))
            {
                return CMM.JSON.jsonWrite(false, "0");
            }
            try
            {
                
                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-add");
                data.AddParam("@NielsenMarketName", this.NielsenMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.NielsenMarketID.ToString());
        }
        public static string Remove(int nielsenMarketID)
        {
            NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            return nielsenMarket.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string ResetEmailAlertSettings()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-reset-alert-settings");
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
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

            return CMM.JSON.jsonWrite(true, this.NielsenMarketID.ToString());
        }

        public static string CleanName(string nielsenMarketName)
        {
            string cleanMarketName = Functions.cmm_replace(nielsenMarketName, ",", " ");
            cleanMarketName = Functions.cmm_replace(cleanMarketName, "//", " ");
            return cleanMarketName;
        }
        public static void TriggerIHeartMediaReports(int nielsenMarketID, int nielsenCalendarID)
        {
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

            nielsenMarket.Update("IHeartTrendReportBuildReport", true);
            nielsenMarket.Update("IHeartTrendReportDownloadID", 0);
            nielsenMarket.Update("TrendReportStatus", "");
            nielsenMarket.Update("IHeartTrendReportLastCreated", "");
            nielsenMarket.Update("IHeartTrendReportLastNielsenCalendarID", 0);

            //if it's a diary, then set the release time to now
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {

                nielsenMarket.Update("iHeartTrendReportSendTime", "getdate()");
            }

            //4.28.26
            //trigger new tally reports
            CMM.TallyReport.TagReportsToProcessAfterNewData(nielsenMarketID, nielsenCalendarID);

        }

        public static void SetMarketReportDeliveryDates()
        {
            //4.23.24
            //this will look at the nielsen calendar and find Group 1 release date
            //if today is Release Date and it hasn't already been setup, it will reset all settings
            //and recalculate relase date times for all markets
            //this will run at 12:10a every morning
            //5.17.25
            //changed that it resets the morning off Group 1

            //let's get the calendar for today
            string todayDate = Functions.cmm_date(Functions.Today());

            string startDate = Functions.DateAdd(todayDate, "d", -50);
            string endDate = Functions.DateAdd(todayDate, "d", 40);
            CMM.NielsenCalendar weeklyCalendar = null;
            bool foundDate = false;
            bool fullBookCalendar = false;

            CMM.NielsenCalendar[] nielsenCalendarList = CMM.NielsenCalendar.ListBetweenDates(startDate, endDate);

            //10.19.25 - Remove full books
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek != 99);

            //this will check to see if it's today
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                string group1Date = Functions.cmm_date(nielsenCalendar.Group1ReleaseDate);

                //if it's release date
                int dateDiff = Functions.cmm_dateDiff(group1Date, todayDate);

                if (dateDiff == 0)
                {
                    foundDate = true;
                    weeklyCalendar = nielsenCalendarList[counter]; //get the previous calend
                    if (weeklyCalendar.BookWeek == 4)
                    {
                        fullBookCalendar = true;
                    }
                    break;
                }

                int dayOfWeek = Functions.GetDayOfWeekNumber(todayDate);

                if ((dateDiff == 1) && (dayOfWeek == Globals.DAY_OF_WEEK_SUNDAY))
                {
                    foundDate = true;
                    weeklyCalendar = nielsenCalendarList[counter]; //get the previous calend
                    if (weeklyCalendar.BookWeek == 4)
                    {
                        fullBookCalendar = true;
                    }
                    break;
                }

                if ((dateDiff == 2) && (dayOfWeek == Globals.DAY_OF_WEEK_SATURDAY))
                {
                    foundDate = true;
                    weeklyCalendar = nielsenCalendarList[counter]; //get the previous calend
                    if (weeklyCalendar.BookWeek == 4)
                    {
                        fullBookCalendar = true;
                    }
                    break;
                }
            }

            //if we found the date, let's see if nielsent markets have been set
            //if a market send time
            bool resetData = false;
            if (foundDate)
            {
                CMM.NielsenMarket[] marketList = CMM.NielsenMarket.List();

                marketList = Array.FindAll(marketList, x => x.GroupNumber > 0);

                for (int counter = 0; counter < marketList.Length; counter++)
                {
                    CMM.NielsenMarket nielsenMarket = marketList[counter];

                    string sendDate = Functions.cmm_date(nielsenMarket.iHeartTrendReportSendTime);

                    if (string.IsNullOrEmpty(sendDate))
                    {
                        resetData = true;
                        break;
                    }
                    else
                    {
                        int dateDiff = Functions.cmm_dateDiff(sendDate, todayDate);
                        if (dateDiff < 0)
                        {
                            resetData = true;
                            break;
                        }
                    }
                }

                //if we want to reset
                if (resetData)
                {
                    //10.12.25 - turn back on the Weekly Notifications for BOTS
                    CMM.GlobalSettings.Update(446, "GlobalSettingValue", 0);
                    CMM.NielsenCalendar fullyBookNielsenCalendar = new CMM.NielsenCalendar();

                    //10.19.25
                    if (fullBookCalendar)
                    {
                        //if it's a full book calendar, then we want to get the last week calendar
                        fullyBookNielsenCalendar = new CMM.NielsenCalendar(weeklyCalendar.BookYear, weeklyCalendar.BookMonth);                        
                    }
                    //this will reset all market settings for the reports
                    CMM.IHeartTrendReports.ReSetFullReportSettings(fullBookCalendar, weeklyCalendar, fullyBookNielsenCalendar);

                    //now loop through each market and set the send time
                    for (int counter = 0; counter < marketList.Length; counter++)
                    {
                        CMM.NielsenMarket nielsenMarket = marketList[counter];

                        //
                        string releaseTime = "";
                        releaseTime = IHeartTrendReports.MasterReports.ComputeNextRunDate(weeklyCalendar, nielsenMarket);                        
                        nielsenMarket.Update("iHeartTrendReportSendTime", releaseTime);
                    }
                }
            }
        }

        public bool AllowMarketReleaseGroup4(int nielsenCalendarID, bool allowPreRelease)
        {
            bool allowRelease = false;
            string releaseTime = "";
            int timeDiff = 0;

            if (allowPreRelease)
            {
                allowRelease = true;
                return allowRelease;
            }

            #region
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(nielsenCalendarID);
            releaseTime = IHeartTrendReports.MasterReports.ComputeNextRunDate(nielsenCalendar, this);

            //get time difference by the second
            timeDiff = Functions.cmm_dateDiff(releaseTime, DateTime.Now.ToString(), "sec");

            if (timeDiff <= 0)
            {
                allowRelease = true;
            }
            else
            {
                allowRelease = false;
            }
            #endregion




            
            
            return allowRelease;
        }
        public bool AllowMarketRelease(bool isFullBook, bool isCurrentReport, bool isMonthlyReport, bool allowPreRelease = false)
        {
            bool allowRelease = false;
            string releaseTime = "";
            int timeDiff = 0;

            //if it's not an iHeart Market, then it's not valid
            if (!this.IHeartMarket)
            {
                allowRelease = false;
                return allowRelease;
            }

            //if it's not the current report, then it's always available
            #region
            if (!isCurrentReport)
            {
                allowRelease = true;
                return allowRelease;
            }
            #endregion

            //if it's a monthly report, but it's not a fully book then it's available
            #region
            if ((isMonthlyReport) && (!isFullBook))
            {
                allowRelease = true;
                return allowRelease;
            }
            #endregion

            //based ont Market Type (PPM/Diary), do different calculation
            switch (this.NielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region
                    //we don't have a time
                    if (string.IsNullOrEmpty(this.iHeartTrendReportSendTime))
                    {
                        allowRelease = true;
                        return allowRelease;
                    }

                    releaseTime = this.iHeartTrendReportSendTime;
                    //get time difference by the second
                    timeDiff = Functions.cmm_dateDiff(this.iHeartTrendReportSendTime, DateTime.Now.ToString(), "sec");

                    if (timeDiff <= 0)
                    {
                        allowRelease = true;
                    }
                    else
                    {
                        allowRelease = false;
                    }
                    break;
                #endregion
                default:
                    //get the next release date/time
                    releaseTime = CMM.NielsenCalendarDiary.NextDataReleaseForDiary(this.NielsenMarketID);
                    if (string.IsNullOrEmpty(releaseTime))
                    {
                        allowRelease = false;
                        return allowRelease;

                    }

                    //get the global variable for number of days out to shut off
                    int numDaysForRelease = Functions.cmm_cint(GlobalSettings.GetValue(474));
                    int numHoursCheck = numDaysForRelease * 24;

                    timeDiff = Functions.cmm_dateDiff(releaseTime, DateTime.Now.ToString(), "hour");
                    if ((timeDiff < numHoursCheck) && (timeDiff > 0))
                    {
                        allowRelease = false;
                    }
                    else
                    {
                        allowRelease = true;
                    }
                    break;
            }




            if (allowPreRelease)
            {
                allowRelease = true;
            }

            return allowRelease;
        }

        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.NielsenMarket(this.NielsenMarketID, caption);
            }
            else
            {
                return CMM.Links.NielsenMarket(this.NielsenMarketID, this.NielsenMarketName);
            }
            
        }

        public string WriteRank()
        {
            string writeRank = "";

            if (this.NielsenMarketRank > 0)
            {
                writeRank = this.NielsenMarketRank.ToString();
            }
            else
            {
                writeRank = "N/A";
            }
            return writeRank;
        }
        public string WriteCode()
        {
            string writeCode = "";

            if (!string.IsNullOrEmpty(this.NielsenMarketCode))
            {
                writeCode = this.NielsenMarketCode.ToString();
            }
            else
            {
                writeCode = "N/A";
            }
            return writeCode;
        }
        public string WriteAbbreviation()
        {
            string writeAbbreviation = "";

            if (!string.IsNullOrEmpty(this.NielsenMarketAbbreviation))
            {
                writeAbbreviation = this.NielsenMarketAbbreviation.ToString();
            }
            else
            {
                writeAbbreviation = "N/A";
            }
            return writeAbbreviation;
        }

        public static NielsenMarket[] Search(string searchText, bool tallyOnly)
        {
            string localFunction = "NielsenMarket.Search()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenMarket[] list = null;

            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-search");
                data.AddParam("@TallyONly", tallyOnly);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                list = new NielsenMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenMarket();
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
        public static CMM.NielsenMarket Find(NielsenMarket[] marketList, int nielsenMarketID)
        {
            CMM.NielsenMarket market = new NielsenMarket();
            market.NielsenMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.NielsenMarket checkMarket = marketList[marketCounter];
                if (checkMarket.NielsenMarketID == nielsenMarketID)
                {
                    return checkMarket;
                }
            }
            return market;
        }
        public static CMM.NielsenMarket Find(NielsenMarket[] marketList, string nielsenMarketcode)
        {
            CMM.NielsenMarket market = new NielsenMarket();
            market.NielsenMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.NielsenMarket checkMarket = marketList[marketCounter];
                if ((checkMarket.NielsenMarketCode == nielsenMarketcode) || (checkMarket.NielsenMarketAbbreviation == nielsenMarketcode))
                {
                    return checkMarket;
                }

                
            }

            nielsenMarketcode = Functions.cmm_leadingZeros(nielsenMarketcode, 3);

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.NielsenMarket checkMarket = marketList[marketCounter];
                if ((checkMarket.NielsenMarketCode == nielsenMarketcode) || (checkMarket.NielsenMarketAbbreviation == nielsenMarketcode))
                {
                    return checkMarket;
                }


            }
            return market;
        }

        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.NielsenMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.NielsenMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static NielsenMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenMarket[] list = null;
            int counter = 0;
            string localFunction = "NielsenMarket.List()";

            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenMarket();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static NielsenMarket[] ListWithGroupOnlyByRelaseDate()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenMarket[] list = null;
            int counter = 0;
            string localFunction = "NielsenMarket.ListWithGroupOnlyByRelaseDate()";

            try
            {

                data.StoredProcedure = "NielsenMarket_Process";
                data.AddParam("@Type", "nielsen-market-list-group-release-date");
                dt = data.GetData(true, localFunction);
                list = new NielsenMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenMarket();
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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static NielsenMarket[] ListWithGroupOnly()
        {
            NielsenMarket[] nielsenMarketList = NielsenMarket.List();
            nielsenMarketList  = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

            return nielsenMarketList;
        }

        public static NielsenMarket[] Diary4BookList()
        {
            NielsenMarket[] nielsenMarketList = NielsenMarket.List();
            nielsenMarketList = Diary4BookList(nielsenMarketList);
            return nielsenMarketList;
        }
        public static NielsenMarket[] Diary4BookList(NielsenMarket[] nielsenMarketList)
        {
            CMM.NielsenMarket[] filterNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.IHeartMarket);

            for (int counter = 0; counter < filterNielsenMarketList.Length; counter++)
            {
                NielsenMarket nielsenMarket = filterNielsenMarketList[counter];
                nielsenMarket.ValidRecord = false;

                switch (nielsenMarket.NielsenPPMDiaryTypeID)
                {
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                        nielsenMarket.ValidRecord = true;
                        break;
                }
            }
            filterNielsenMarketList = Array.FindAll(filterNielsenMarketList, x => x.ValidRecord);
            return filterNielsenMarketList;
        }
        public static NielsenMarket[] Diary2BookList()
        {
            NielsenMarket[] nielsenMarketList = NielsenMarket.List();
            nielsenMarketList = Diary2BookList(nielsenMarketList);
            return nielsenMarketList;
        }
        public static NielsenMarket[] Diary2BookList(NielsenMarket[] nielsenMarketList)
        {
            CMM.NielsenMarket[] filterNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.IHeartMarket);

            for (int counter = 0; counter < filterNielsenMarketList.Length; counter++)
            {
                NielsenMarket nielsenMarket = filterNielsenMarketList[counter];
                nielsenMarket.ValidRecord = false;

                switch (nielsenMarket.NielsenPPMDiaryTypeID)
                {
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                    case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                        nielsenMarket.ValidRecord = true;
                        break;
                }
            }
            filterNielsenMarketList = Array.FindAll(filterNielsenMarketList, x => x.ValidRecord);
            return filterNielsenMarketList;
        }
        public static NielsenMarket[] ListTallyMarkets()
        {
            NielsenMarket[] list = List();
            list = Array.FindAll(list, x => x.IsTallyMarket == true);

            return list;
        }


        public static NielsenMarket[] FilterList(string nielsenMarketOptionList)
        {
            string[] arrayList = Functions.Split(nielsenMarketOptionList);


            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();


            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                nielsenMarket.ValidRecord = false;

                for (int filterCounter = 0; filterCounter < arrayList.Length; filterCounter++)
                {
                    int nielsenMarketID = Functions.cmm_cint(arrayList[filterCounter]);

                    if (nielsenMarketID == nielsenMarket.NielsenMarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                        break;
                    }
                }
            }

            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);

            return nielsenMarketList;
        }
        public static NielsenMarket[] ListFromCMMMarketList(CMM.Market[] cmmMarketList, bool tallyOnly)
        {
            CMM.NielsenMarket[] nielsenMarketList = null;

            if (tallyOnly)
            {
                nielsenMarketList = ListTallyMarkets();
            }
            else
            {
                nielsenMarketList =  CMM.NielsenMarket.List();
            }


            nielsenMarketList = NielsenMarket.ResetValidRecord(nielsenMarketList, false);


            for (int cmmMarketCounter = 0; cmmMarketCounter < cmmMarketList.Length; cmmMarketCounter++)
            {
                CMM.Market cmmMarket = cmmMarketList[cmmMarketCounter];

                for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];

                    if (nielsenMarket.NielsenMarketID == cmmMarket.NielsenMarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }

            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == true);

            return nielsenMarketList;
        }


        public static NielsenMarket[] ResetValidRecord(NielsenMarket[] nielsenMarketList, bool validRecord)
        {
            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                NielsenMarket nielsenMarket = nielsenMarketList[counter];
                nielsenMarket.ValidRecord = validRecord;
            }

            return nielsenMarketList;
        }
        public static DropDownData[] DropDownList(NielsenMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            CMM.Market[] cmmMarketList = CMM.Market.List();
            
            int recordCounter = 0;
            if (list == null)
            {
                list = NielsenMarket.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                NielsenMarket nielsenMarket = list[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = nielsenMarket.NielsenMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = cmmMarket.MarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownListWithDiaryName(NielsenMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            CMM.Market[] cmmMarketList = CMM.Market.List();

            int recordCounter = 0;
            if (list == null)
            {
                list = NielsenMarket.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                NielsenMarket nielsenMarket = list[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                
                CMM.NielsenPPMDiaryType diaryName = new NielsenPPMDiaryType(nielsenMarket.NielsenPPMDiaryTypeID);

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = nielsenMarket.NielsenMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = cmmMarket.MarketName + " (" + diaryName.NielsenPPMDiaryTypeName + ")";
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/

       
        
        
        public class NielsenMarketAlternateName
        {

            #region
            /*************************************************************************/
            public const int MasterTableID = 565;
            /*************************************************************************/

            public int NielsenMarketAlternateNameID = 0;
            public int NielsenMarketID = 0;
            public string AlternateName = "";
            public string DateAdded = "";
            public string AddedBy = "";

            /*************************************************************************/
            public bool ValidRecord = false;

            #endregion

            #region
            public NielsenMarketAlternateName(int nielsenMarketAlternateNameID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "NielsenMarketAlternateName(int)";

                try
                {
                    data.StoredProcedure = "NielsenMarketAlternateName_Process";
                    data.AddParam("@Type", "nielsen-market-alternate-name-information");
                    data.AddParam("@NielsenMarketAlternateNameID", nielsenMarketAlternateNameID);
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
                    log.AddNote("nielsenMarketAlternateNameID", nielsenMarketAlternateNameID);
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
            public NielsenMarketAlternateName()
            {

            }
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "NielsenMarketAlternateName.LoadRecord(" + function + ")";

                try
                {
                    this.NielsenMarketAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketAlternateNameID", localFunction));
                    this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                    this.AlternateName = DatabaseConnect.DataRowField(row, "AlternateName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(NielsenMarketAlternateName.MasterTableID, fieldName, this.NielsenMarketAlternateNameID, fieldValue, trackChanges);
            }
            public static string Update(int nielsenMarketAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                NielsenMarketAlternateName record = new NielsenMarketAlternateName(nielsenMarketAlternateNameID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static void Remove(int nielsenMarketAlternateNameID)
            {
                NielsenMarketAlternateName record = new NielsenMarketAlternateName(nielsenMarketAlternateNameID);
                record.Remove();
            }
            public void Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public string Add()
            {
                string localFunction = "NielsenMarketAlternateName.Add()";

                if (this.NielsenMarketID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a market");
                }

                if (String.IsNullOrEmpty(this.AlternateName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter an altername name");
                }

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "NielsenMarketAlternateName_Process";
                    data.AddParam("@Type", "nielsen-market-alternate-name-add");
                    data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                    data.AddParam("@AlternateName", this.AlternateName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.NielsenMarketAlternateNameID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.NielsenMarketAlternateNameID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.NielsenMarketAlternateNameID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
                }


            }

            #endregion

            #region
            public static NielsenMarketAlternateName[] List(int nielsenMarketID)
            {
                string localFunction = "NielsenMarketAlternateName.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                NielsenMarketAlternateName[] list = null;

                try
                {

                    data.StoredProcedure = "NielsenMarketAlternateName_Process";
                    data.AddParam("@Type", "nielsen-market-alternate-name-list");
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
                    dt = data.GetData(true, localFunction);
                    list = new NielsenMarketAlternateName[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new NielsenMarketAlternateName();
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
            #endregion
        }

    }



    

}
