


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;
using static CMM.IHeartTrendReports;

namespace CMM
{
    public class IHeartTrendSingleFileReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 262;
        public const int MasterTableID = 618;
        /*************************************************************************/


        public int IHeartTrendSingleFileReportID = 0;
        public string ReportName = "";
        //dion_delete public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;

        public bool CurrentReport = false;

        public bool BuildReport = false;
        public bool TrendsReportAvailable = false;
        public bool AtAGlanceReportAvailable = false;
        public bool CumeDensityReportAvailable = false;
        public bool DemoDaypartReporAvailable = false;
        public bool EarlyWarningReportAvailable = false;
        public bool MonthlyCARReportAvailable = false;
        public bool MarketHighlightReportAvailable = false;
        public bool PPMOccasionsReportAvailable = false;
        public bool RatingsDashboardRreportAvailable = false;
        public bool QHChartBuilderReportAvailable = false;
        public bool NielsenCPRReportAvailable = false;
        public bool MarketTrendsReportAvailable = false;
        public bool DemoBreakoutReportAvailable = false;
        public bool DaypartContributionReportAvailable = false;
        public bool QuarterHourByQuarterHourReportAvailable = false;
        public bool NielsenEBookReportAvailable =  false;
        //non-db
        public bool ValidRecord = false;

        /*************************************************************************/
        public IHeartTrendSingleFileReport() { }
        public IHeartTrendSingleFileReport(int IHeartTrendSingleFileReportID)
        {
            string localFunction = "IHeartTrendSingleFileReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-information");
                data.AddParam("@IHeartTrendSingleFileReportID", IHeartTrendSingleFileReportID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public static IHeartTrendSingleFileReport ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "IHeartTrendSingleFileReport.IHeartTrendSingleFileReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.IHeartTrendSingleFileReport report = new IHeartTrendSingleFileReport();

            try
            {

                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-reports-by-filedownloadid");
                data.AddParam("@PersonnelFileDownloadID", personnelFileDownloadID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    report.LoadRecord(row);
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

            return report;
        }
        public void LoadRecord(DataRow row)
        {
            string localFunction = "IHeartTrendSingleFileReport.LoadRecord()";

            try
            {
                this.IHeartTrendSingleFileReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendSingleFileReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));


                this.BuildReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BuildReport"));
                this.TrendsReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrendsReportAvailable"));
                this.AtAGlanceReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AtAGlanceReportAvailable"));
                this.CumeDensityReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CumeDensityReportAvailable"));
                this.DemoDaypartReporAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoDaypartReporAvailable"));
                this.EarlyWarningReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EarlyWarningReportAvailable"));
                this.MonthlyCARReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MonthlyCARReportAvailable"));
                this.MarketHighlightReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketHighlightReportAvailable"));

                this.PPMOccasionsReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PPMOccasionsReportAvailable"));
                this.RatingsDashboardRreportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RatingsDashboardRreportAvailable"));
                this.QHChartBuilderReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderReportAvailable"));
                this.NielsenCPRReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenCPRReportAvailable"));
                this.MarketTrendsReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketTrendsReportAvailable"));
                this.DemoBreakoutReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoBreakoutReportAvailable"));
                this.DaypartContributionReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DaypartContributionReportAvailable"));
                this.QuarterHourByQuarterHourReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QuarterHourByQuarterHourReportAvailable"));
                this.NielsenEBookReportAvailable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenEBookReportAvailable"));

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
            CMM.Data.UpdateField(IHeartTrendSingleFileReport.MasterTableID, fieldName, this.IHeartTrendSingleFileReportID, fieldValue);
        }
        public static string Update(int IHeartTrendSingleFileReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartTrendSingleFileReport record = new IHeartTrendSingleFileReport(IHeartTrendSingleFileReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "IHeartTrendSingleFileReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.IHeartTrendSingleFileReportID = data.NewID();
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
                data.Dispose();
            }




        }

        public void Remove()
        {
            string localFunction = "IHeartTrendSingleFileReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-remove-report");
                data.AddParam("@IHeartTrendSingleFileReportID", this.IHeartTrendSingleFileReportID);
                data.Execute();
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
                data.Dispose();
            }




        }
        /*************************************************************************/

        /*************************************************************************/
        public static string ReportAvailableClass(bool reportAvailable)
        {
            string writeClass = "";

            if (reportAvailable)
            {
                writeClass = "your-ratings-report-single-file";
            }

            return writeClass;
        }
        public static void InitializeNewReport(NielsenMarket nielsenMarket, CMM.Market cmmMarket, CMM.NielsenCalendar nielsenCalendar)
        {
            string localFunction = "CMM.IHeartTrendSingleFileReport.InitializeNewReport()";

            string calendarName = nielsenCalendar.WriteCalendarFullDate();
            string reportName = cmmMarket.MarketName + " " + calendarName + " Single Ratings File";

            CMM.IHeartTrendSingleFileReport singleReport = new IHeartTrendSingleFileReport();
            singleReport.Month = nielsenCalendar.BookMonth;
            singleReport.Year = nielsenCalendar.BookYear;
            singleReport.MarketID = cmmMarket.MarketID;
            singleReport.ReportName = reportName;
            singleReport.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
            singleReport.Add();

            if (singleReport.IHeartTrendSingleFileReportID > 0)
            {
                //we have a valid report, so let's trigger the builde report
                singleReport.Update("BuildReport", true);

                //turn on the Trends Report Available
                singleReport.Update("TrendsReportAvailable", true);
            }
            else
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Building Single File For:", cmmMarket.MarketName);
                log.sendEmail = true;
                log.ErrorLog();

            }

        }


        /*************************************************************************/

        /*************************************************************************/
        public static IHeartTrendSingleFileReport[] CurrentReportList()
        {
            string localFunction = "IHeartTrendSingleFileReport.CurrentReportList";

            IHeartTrendSingleFileReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendSingleFileReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendSingleFileReport();
                    reportList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return reportList;
        }
        public static IHeartTrendSingleFileReport[] AllReportList()
        {
            string localFunction = "IHeartTrendSingleFileReport.AllReportList";

            IHeartTrendSingleFileReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-all-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendSingleFileReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendSingleFileReport();
                    reportList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return reportList;
        }

        public static IHeartTrendSingleFileReport FindReport(int cmmMarketID)
        {
            IHeartTrendSingleFileReport[] reportList = CMM.IHeartTrendSingleFileReport.CurrentReportList();
            bool isFullBook = NielsenCalendar.IsFullBook();

            CMM.Market cmmMarket = new Market(cmmMarketID);
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

            return IHeartTrendSingleFileReport.FindReport(reportList, cmmMarket);



        }
        public static IHeartTrendSingleFileReport FindReport(IHeartTrendSingleFileReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IHeartTrendSingleFileReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            IHeartTrendSingleFileReport noReport = new IHeartTrendSingleFileReport();
            return noReport;
        }
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook, bool allowPreRelease = false)
        {
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                fullBook = true;
            }

            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, true, allowPreRelease);

            if (allowRelease)
            {
                return this.GetDownloadLink();
            }
            else
            {
                return "";
            }
        }
        public static Market[] GetAvailableMarketList()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "IHeartTrendMarketReport.GetAvailableMarketListFulBook";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                data.AddParam("@Type", "iheart-trend-single-file-report-available-market-list");
                dt = data.GetData(true, localFunction);
                marketList = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    marketList[counter] = new Market();
                    marketList[counter].LoadRecord(row);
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
                data.Dispose();
            }
            return marketList;
        }
        public static IHeartTrendSingleFileReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            IHeartTrendSingleFileReport[] reportList = new IHeartTrendSingleFileReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = IHeartTrendSingleFileReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = IHeartTrendSingleFileReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                IHeartTrendSingleFileReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = filteredMarketList[marketCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (report.MarketID != marketID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (report.ValidRecord)
                        {
                            CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
                            report.ValidRecord = reportAccessible;
                        }
                    }
                }
            }

            //filter out the good reports
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //make sure all the reports are good
            reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }



        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region

        public static Market[] GetPermissionMarketList(CMM.Personnel personnel)
        {
            CMM.Market[] marketList = CMM.IHeartTrendSingleFileReport.GetAvailableMarketList();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);
            return filteredMarketList;
        }

        #endregion


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static IHeartTrendSingleFileReport[] ValidateReports(IHeartTrendSingleFileReport[] reportList = null)
        {
            //get reference to app
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            //get num months
            int numMonths = cmmApp.KeepReportsNumMonths;


            //get all the reports
            if (reportList == null)
            {
                reportList = AllReportList();
            }

            //if we don't have a number of months, then we are done
            if (numMonths <= 0)
            {
                return reportList;
            }

            //get the recent calendar
            NielsenCalendar currentCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

            //get reference
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

            //loop through each record and validate
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                IHeartTrendSingleFileReport report = reportList[counter];
                report.ValidRecord = false;

                bool validReport = true;
                string filePath = "";
                bool fileExists = false;

                int personnelFileDownloadID = report.PersonnelFileDownloadID;
                if (personnelFileDownloadID > 0)
                {                 
                    //let's make sure the path exists
                    fileDownloadLog = new FileDownloadLog(report.PersonnelFileDownloadID);
                    filePath = fileDownloadLog.FilePath();

                    fileExists = Functions.FileExists(filePath);

                    //if the file doesn't exists then it's a bad file
                    if (!fileExists)
                    {
                        validReport = false;
                    }
                }

                //if we still think it's a valid, then check the range
                if (validReport)
                {
                    validReport = ValidateReport.IsValidReport(currentCalendar, report.Year, report.Month, numMonths);
                }

                if (!validReport)
                {

                    //remove the record
                    report.Remove();

                    //remove the file (if it exists)
                    if (fileExists)
                    {
                        Functions.FileRemove(filePath);
                    }
                }
                else
                {
                    report.ValidRecord = true;
                }

            }


            reportList = Array.FindAll(reportList, x => x.ValidRecord);

            return reportList;

        }
        #endregion
        /*************************************************************************/




        public static string ReportFolder()
        {
            string reportFolder = GlobalSettings.GetValue(419);
            return reportFolder;
        }
        public string GetDownloadLink(int personnelID = 0)
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON, "", personnelID);
            }

            return link;
        }
   

        public class CreateReport
        {

            //this class will handle the process of zipping up all the files for one market
            //this includes
            // - iHeartMediaTrends
            // - Ratings Dashboard
            // - Cume Density
            // - PPM Occasions

            // - Demo Daypart - No Longer Included In Ratings Dahsboard - 10.01.24
            // - QH CHart Builder - Never Include - In Ratings Dahsboard

            /*************************************************************************/
            public static void BuildReports(bool demoTest = false)
            {
                //this is called from iHeartTrends.BuildAllReports


                //get the CMM App to work with
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendSingleFileReport.CriticalMassMediaAppID);

                //get a list of current reports
                IHeartTrendSingleFileReport[] reportList = IHeartTrendSingleFileReport.CurrentReportList();

                //now filter out only the ones that need to be built
                reportList = Array.FindAll(reportList, x => x.BuildReport == true);

                //loop through each report and see if wha
                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    IHeartTrendSingleFileReport heartTrendSingleFileReport = reportList[reportCounter];

                    //now build the report
                    CreateSingleFile(heartTrendSingleFileReport, cmmApp, demoTest);
                }
            }

           
            public static void DionTest(int reportID)
            {
                IHeartTrendSingleFileReport report = new IHeartTrendSingleFileReport(reportID);
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendSingleFileReport.CriticalMassMediaAppID);

                CreateSingleFile(report, cmmApp, false);
            }

            public static void CreateSingleFile(IHeartTrendSingleFileReport report, CMM.CriticalMassMediaApp cmmApp, bool demoTest = false)
            {
                //get the market
                CMM.Market cmmMarket = new Market(report.MarketID);

                //get the nielsen market we are working with
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

                //we are going to re-load the report, just in case it was in the loop
                report = new IHeartTrendSingleFileReport(report.IHeartTrendSingleFileReportID);
                
                //if we don't want to build it, then quit
                if (!report.BuildReport)
                {
                    return;
                }

                //get some folders
                string reportFolder = IHeartTrendSingleFileReport.ReportFolder();
                string marketFolder = reportFolder + cmmMarket.MarketID + "\\";
                string marketZipFolder = marketFolder + "zip\\";

                //get some other variables
                CMM.FileDownloadLog fileDownload = new FileDownloadLog();
                string fullReportPath = "";
                bool fileSuccess = false;
                string reportName = "";

                try
                {
                    //we want to eset the ID number, so someone doesn't click on it during the process
                    report.Update("PersonnelFileDownloadID", 0);
                    report.Update("BuildReport", false);

                    //setup the folders
                    #region
                    //remove it if it exists
                    Functions.RemoveDirectory(marketFolder, true);

                    //recreate the folder
                    Functions.DirectoryCreate(marketFolder);

                    //create teh zip folder
                    Functions.DirectoryCreate(marketZipFolder);
                    #endregion


                    //now for each file type add it to the folder
                    #region
                    //TRENDS
                    #region
                    fileSuccess = false;
                    CMM.IHeartTrendMarketReport iHeartMediaMarketTrendReport = CMM.IHeartTrendMarketReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (iHeartMediaMarketTrendReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(iHeartMediaMarketTrendReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("TrendsReportAvailable", fileSuccess);
                    #endregion

                    //AT A GLANCE
                    #region
                    fileSuccess = false;
                    CMM.AtAGlanceReport atAGlanceReport = CMM.AtAGlanceReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (atAGlanceReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(atAGlanceReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("AtAGlanceReportAvailable", fileSuccess);

                    #endregion

                    //CUME DENSITY
                    #region
                    fileSuccess = false;
                    CMM.CumeDensityReport cumeDensityReport = CMM.CumeDensityReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (cumeDensityReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(cumeDensityReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("CumeDensityReportAvailable", fileSuccess);

                    #endregion

                    //DEMO DAYPART
                    #region
                    fileSuccess = false;
                    CMM.DemoDaypartReport demoDaypartReport = CMM.DemoDaypartReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (demoDaypartReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(demoDaypartReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("DemoDaypartReporAvailable", fileSuccess);
                    #endregion

                    //EARLY WARNING
                    #region
                    fileSuccess = false;
                    CMM.EarlyWarningReport[] earlyWarningReportList = CMM.EarlyWarningReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (earlyWarningReportList.Length > 0)
                    {
                        string earlyWarningFolder = marketZipFolder + "Early_Warning\\";
                        Functions.DirectoryCreate(earlyWarningFolder);

                        for (int counter = 0; counter < earlyWarningReportList.Length; counter++)
                        {
                            CMM.EarlyWarningReport earlyWarningReport = earlyWarningReportList[counter];

                            if (earlyWarningReport.PersonnelFileDownloadID > 0)
                            {
                                fileDownload = new FileDownloadLog(earlyWarningReport.PersonnelFileDownloadID);
                                fullReportPath = fileDownload.FilePath();

                                bool singlefileSuccess = CopyFileToFolder(earlyWarningFolder, fullReportPath);

                                if (singlefileSuccess)
                                {
                                    fileSuccess = true;
                                }
                            }
                        }
                    }
                    report.Update("EarlyWarningReportAvailable", fileSuccess);
                    #endregion

                    //MONTHLY CAR
                    #region
                    fileSuccess = false;
                    CMM.MonthlyCARReport monthlyCARReport = CMM.MonthlyCARReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (monthlyCARReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(monthlyCARReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("MonthlyCARReportAvailable", fileSuccess);
                    #endregion

                    //MARKET HIGHLIGHT
                    #region
                    fileSuccess = false;
                    CMM.MarketHighlightReport marketHighlightReport = CMM.MarketHighlightReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (marketHighlightReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(marketHighlightReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("MarketHighlightReportAvailable", fileSuccess);
                    #endregion

                    //PPM OCCASSIONS
                    #region
                    fileSuccess = false;
                    CMM.PPMOccasionsReport ppmOccasionReport = CMM.PPMOccasionsReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (ppmOccasionReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(ppmOccasionReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("PPMOccasionsReportAvailable", fileSuccess);
                    #endregion

                    //RATINGS DASHBOARD
                    #region
                    fileSuccess = false;
                    CMM.RatingsDashboard ratingsDashboard = CMM.RatingsDashboard.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (ratingsDashboard.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(ratingsDashboard.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("RatingsDashboardRreportAvailable", fileSuccess);
                    #endregion

                    //QH CHART BUILDER
                    #region
                    fileSuccess = false;
                    CMM.QHChartBuilder qHChartBuilderReport = CMM.QHChartBuilder.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (qHChartBuilderReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(qHChartBuilderReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("QHChartBuilderReportAvailable", fileSuccess);
                    #endregion

                    //NIELSEN CPR
                    #region
                    fileSuccess = false;
                    CMM.NielsenCPR[] nielsenCPRReportList = CMM.NielsenCPR.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (nielsenCPRReportList.Length > 0)
                    {
                        string nielsenCPRFolder = marketZipFolder + "Nielsen_CPR\\";
                        Functions.DirectoryCreate(nielsenCPRFolder);

                        for (int counter = 0; counter < nielsenCPRReportList.Length; counter++)
                        {
                            CMM.NielsenCPR nielsenCPRReport = nielsenCPRReportList[counter];

                            if (nielsenCPRReport.PersonnelFileDownloadID > 0)
                            {
                                fileDownload = new FileDownloadLog(nielsenCPRReport.PersonnelFileDownloadID);
                                fullReportPath = fileDownload.FilePath();

                                bool singlefileSuccess = CopyFileToFolder(nielsenCPRFolder, fullReportPath);

                                if (singlefileSuccess)
                                {
                                    fileSuccess = true;
                                }
                            }
                        }
                        report.Update("NielsenCPRReportAvailable", fileSuccess);
                    }
                    
                    #endregion

                    //NIELSEN Insight
                    #region
                    fileSuccess = false;
                    CMM.InsightReport[] insightReportList = CMM.InsightReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (insightReportList.Length > 0)
                    {
                        string nielsenInsightFolder = marketZipFolder + "Nielsen_InsightReport\\";
                        Functions.DirectoryCreate(nielsenInsightFolder);

                        for (int counter = 0; counter < insightReportList.Length; counter++)
                        {
                            CMM.InsightReport insightReport = insightReportList[counter];

                            if (insightReport.PersonnelFileDownloadID > 0)
                            {
                                fileDownload = new FileDownloadLog(insightReport.PersonnelFileDownloadID);
                                fullReportPath = fileDownload.FilePath();

                                bool singlefileSuccess = CopyFileToFolder(nielsenInsightFolder, fullReportPath);

                                if (singlefileSuccess)
                                {
                                    fileSuccess = true;
                                }
                            }
                        }

                        report.Update("NielsenCPRReportAvailable", fileSuccess);
                    }
                    
                    #endregion

                    //MARKET Trends
                    #region
                    fileSuccess = false;
                    CMM.MarketTrendsReport marketTrendReport = CMM.MarketTrendsReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (marketTrendReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(marketTrendReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("MarketTrendsReportAvailable", fileSuccess);
                    #endregion

                    //Demo Breakout Trends
                    #region
                    fileSuccess = false;
                    CMM.DemoBreakoutReport demoBreakoutReport = CMM.DemoBreakoutReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (demoBreakoutReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(demoBreakoutReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("DemoBreakoutReportAvailable", fileSuccess);
                    #endregion

                    //Daypart Contribution - 7.25.26
                    #region
                    fileSuccess = false;
                    CMM.DaypartContributionDiaryReport daypartContributionReport = CMM.DaypartContributionDiaryReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (daypartContributionReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(daypartContributionReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("DaypartContributionReportAvailable", fileSuccess);
                    #endregion

                    //QH x QH - 7.25.26
                    #region
                    fileSuccess = false;
                    CMM.QuarterHourByQuarterHourDiaryReport quarterHourReport = CMM.QuarterHourByQuarterHourDiaryReport.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (quarterHourReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(quarterHourReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("QuarterHourByQuarterHourReportAvailable", fileSuccess);
                    #endregion

                    //Nielsen E Book - 7.25.26
                    #region
                    fileSuccess = false;
                    CMM.NielsenEBook eBookReport = CMM.NielsenEBook.GetCurrentReportByMarket(report.MarketID, report.Month, report.Year);
                    if (eBookReport.PersonnelFileDownloadID > 0)
                    {
                        fileDownload = new FileDownloadLog(quarterHourReport.PersonnelFileDownloadID);
                        fullReportPath = fileDownload.FilePath();

                        fileSuccess = CopyFileToFolder(marketZipFolder, fullReportPath);
                    }
                    report.Update("NielsenEBookReportAvailable", fileSuccess);
                    #endregion




                    //****************************************************************//
                    #endregion




                    //Now zip up the file
                    #region

                    string zipFileName = cmmMarket.MarketName + "_All_Ratings_Reports.zip";

                    //complete zip file and path name
                    string zipCompletePathFileName = marketFolder + zipFileName;

                    //zip up the files
                    ZipFile.CreateFromDirectory(marketZipFolder, zipCompletePathFileName);

                    //remove the temp file
                    Functions.RemoveDirectory(marketZipFolder, true);

                    //get some file information so we can get the size of the file
                    FileInfo zipFileInfo = new FileInfo(zipCompletePathFileName);

                    //let's build the file download
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(0);

                    downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    string downloadFilePath = cmmMarket.MarketID + "\\" + zipFileName;
                    downloadLog.FileName = downloadFilePath;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(report.NielsenCalendarID);
                    string writeCalendarDate = nielsenCalendar.WriteCalendarFullDate();

                    reportName = cmmMarket.MarketName + " " + writeCalendarDate + " Single Ratings File";
                    report.Update("ReportName", reportName);

                    report.Update("PersonnelFileDownloadID", downloadLog.PersonnelFileDownloadID);
                    #endregion
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
           

            public static bool CopyFileToFolder(string marketFolder, string fullFilePath)
            {
                FileInfo fileInfo = new FileInfo(fullFilePath);

                //if the file doesn't exists
                if (!fileInfo.Exists)
                {
                    return false;
                }

                //otherwise, let's copy it
                string fileName = fileInfo.Name;

                string finalDestinationFolder = marketFolder + fileName;

                Functions.FileCopy(fullFilePath, finalDestinationFolder);

                return true;
            }
            
            
            
            
            public static NielsenMarket[] GetListOfReportsToCreate()
            {
                //this will get a list of reports to build based on
                // - single file hasn't been built
                // - there is an iHeartTrendID

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenMarket[] list = null;
                int counter = 0;
                string localFunction = "CMM.IHeartTrendReports.GetListOfReportsToCreate()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-single-file-list-to-process");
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
            /*************************************************************************/
            /*************************************************************************/




        }


        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {

                //this will use the same permissions as iHeartTrends
                return IHeartTrendReports.Connect.Access(personnel);
            }
            /*************************************************************************/



            /*************************************************************************/
            public static IHeartTrendSingleFileReport[] GetAvailableDownloadList(Personnel personnel)
            {
                //get list of reports that can be donwloaded (not permission based)
                IHeartTrendSingleFileReport[] reportList = IHeartTrendSingleFileReport.Connect.GetAvailableDownloadList();

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList();

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

                //now loop through each report and give access only to the ones that are available
                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    IHeartTrendSingleFileReport report = reportList[counter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = filteredMarketList[marketCounter];

                        if (report.MarketID == cmmMarket.MarketID)
                        {
                            report.ValidRecord = true;
                        }
                    }
                }

                //filter out the good reports
                reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                //return the list
                return reportList;
            }
            public static IHeartTrendSingleFileReport[] GetAvailableDownloadList()
            {
                //this gets all the reports that are available for download
                //based on release time and if report has been created
                string localFunction = "IHeartTrendSingleFileReport.GetAvailableDownloadList";

                IHeartTrendSingleFileReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                    data.AddParam("@Type", "iheart-trend-single-file-report-available-download-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new IHeartTrendSingleFileReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new IHeartTrendSingleFileReport();
                        reportList[counter].LoadRecord(row);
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
                    data.Dispose();
                }
                return reportList;
            }
            public static Market[] GetAvailableMarketList()
            {
                //this gets all the available markets that currently have a report
                string localFunction = "IHeartTrendSingleFileReport.GetAvailableMarketList";

                Market[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "IHeartTrendSingleFileReport_Process";
                    data.AddParam("@Type", "iheart-trend-single-file-report-available-market-list");
                    dt = data.GetData(true, localFunction);
                    marketList = new Market[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        marketList[counter] = new Market();
                        marketList[counter].LoadRecord(row);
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
                    data.Dispose();
                }
                return marketList;
            }
            /*************************************************************************/

        }
    }
}
