using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class DaypartContributionDiaryReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 278;
        public const int MasterTableID = 656;
        /*************************************************************************/

        /*************************************************************************/
        /*  Fields */
        /*************************************************************************/
        #region
        public int DaypartContributionDiaryReportID = 0;
        public int CMMMarketID = 0;
        public int NielsenCalendarID = 0;
        public string ReportName = "";
        public bool CurrentReport = false;

        public int PersonnelFileDownloadID = 0;

        //for Filtering
        public bool ValidRecord = false;
        #endregion
        //******************************************************************************

        /*************************************************************************/
        /*  Loaders */
        /*************************************************************************/
        #region
        public DaypartContributionDiaryReport() { }
        public DaypartContributionDiaryReport(int daypartContributionDiaryReportID)
        {
            string localFunction = "DaypartContributionDiaryReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-information");
                data.AddParam("@DaypartContributionDiaryReportID", daypartContributionDiaryReportID);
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
        public static DaypartContributionDiaryReport ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "DaypartContributionDiaryReport.ReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.DaypartContributionDiaryReport report = new DaypartContributionDiaryReport();

            try
            {

                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-by-filedownloadid");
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
            string localFunction = "DaypartContributionDiaryReport.LoadRecord()";

            try
            {
                this.DaypartContributionDiaryReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DaypartContributionDiaryReportID"));
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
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
        //******************************************************************************

        /*************************************************************************/
        /*  Actions */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(DaypartContributionDiaryReport.MasterTableID, fieldName, this.DaypartContributionDiaryReportID, fieldValue);
        }
        public static string Update(int daypartContributionDiaryReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            DaypartContributionDiaryReport record = new DaypartContributionDiaryReport(daypartContributionDiaryReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "DaypartContributionDiaryReport.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@CMMMarketID", this.CMMMarketID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.DaypartContributionDiaryReportID = data.NewID();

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
            string localFunction = "DaypartContributionDiaryReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-remove-report");
                data.AddParam("@DaypartContributionDiaryReportID", this.DaypartContributionDiaryReportID);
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
        #endregion
        //******************************************************************************

        /*************************************************************************/
        /*  Reporting */
        /*************************************************************************/
        #region
        public static DaypartContributionDiaryReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            DaypartContributionDiaryReport[] reportList = CurrentReportList();

            //get the calendar
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(bookYear, bookMonth);

            //filter out data
            reportList = Array.FindAll(reportList, x => x.CMMMarketID == cmmMarketID);
            reportList = Array.FindAll(reportList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);

            if (reportList.Length > 0)
            {
                return reportList[0];
            }
            else
            {
                DaypartContributionDiaryReport noFoundReport = new DaypartContributionDiaryReport();
                return noFoundReport;
            }

        }
        public static DaypartContributionDiaryReport[] CurrentReportList()
        {
            string localFunction = "DaypartContributionDiaryReport.CurrentReportList";

            DaypartContributionDiaryReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new DaypartContributionDiaryReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new DaypartContributionDiaryReport();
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
        public static DaypartContributionDiaryReport[] CurrentReportList(CMM.Personnel personnel)
        {
            DaypartContributionDiaryReport[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = DaypartContributionDiaryReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.DaypartContributionDiaryReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < permissionMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = permissionMarketList[marketCounter];

                    if (cmmMarket.MarketID == report.CMMMarketID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord);


            return reportList;
        }
        public static DaypartContributionDiaryReport[] AllReportList()
        {
            string localFunction = "DaypartContributionDiaryReport.CurrentReportList";

            DaypartContributionDiaryReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new DaypartContributionDiaryReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new DaypartContributionDiaryReport();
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
            string localFunction = "DaypartContributionDiaryReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DaypartContributionDiaryReport_Process";
                data.AddParam("@Type", "daypart-contribution-diary-report-available-market-list");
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
        public static DaypartContributionDiaryReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            DaypartContributionDiaryReport[] reportList = new DaypartContributionDiaryReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = DaypartContributionDiaryReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = DaypartContributionDiaryReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                DaypartContributionDiaryReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = filteredMarketList[marketCounter];

                    if (report.CMMMarketID == cmmMarket.MarketID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (report.CMMMarketID != marketID)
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
            //reportList = ValidateReports(reportList);


            //return the list
            return reportList;
        }

        public static DaypartContributionDiaryReport FindReport(DaypartContributionDiaryReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                DaypartContributionDiaryReport report = reportList[counter];
                if (report.CMMMarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            DaypartContributionDiaryReport noReport = new DaypartContributionDiaryReport();
            return noReport;
        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            CMM.Market[] marketList = GetAvailableMarketList();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(marketList, personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess, cmmApp);
            return filteredMarketList;
        }
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /*  Download Link */
        /*************************************************************************/
        #region
        public string GetDownloadLink()
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }

            return link;
        }
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook, bool allowPreRelease = false)
        {

            //if it's not a diary market, then all the reports are full book
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                fullBook = true;
            }

            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, allowPreRelease);

            if (allowRelease)
            {
                return this.GetDownloadLink();
            }
            else
            {
                return "";
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static DaypartContributionDiaryReport[] ValidateReports(DaypartContributionDiaryReport[] reportList = null)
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
                DaypartContributionDiaryReport report = reportList[counter];
                report.ValidRecord = false;

                bool validReport = true;
                string filePath = "";
                bool fileExists = false;

                int personnelFileDownloadID = report.PersonnelFileDownloadID;
                if (personnelFileDownloadID == 0)
                {
                    validReport = false;
                }
                else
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
                  //  validReport = ValidateReport.IsValidReport(currentCalendar, report.Year, report.Month, numMonths);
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

        /*************************************************************************/
        /*  Folders */
        /*************************************************************************/
        #region    
        public static string DropFolder(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);

            return folder;
        }
        public static string ProcessedFolder(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = DropFolder(cmmApp);
            folder += "_Processed\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string BadFilesFolder(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = DropFolder(cmmApp);
            folder += "_BadFiles\\";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string ReportFolder(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;
        }
        public static string SkunksFolder(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.SkunksFolderGlobalSettingID);

            return folder;
        }

        #endregion
        //******************************************************************************

        /********************************************************************************************/
        /********************************************************************************************/
        public class ReadFiles
        {
            public static void ProcessFiles()
            {
                //4.19.26

                //Get the app
                CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.DaypartContributionDiaryReport.CriticalMassMediaAppID);

                //if we don't want to process files
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //variables
                string badFileList = "";
                FileInfo fileInfo = null;
                string[] fileEntries = null;
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                //the folders to use
                string dropFilesFolder = DaypartContributionDiaryReport.DropFolder(cmmApp);
                string reportFilesFolder = DaypartContributionDiaryReport.ReportFolder(cmmApp);
                string badFileFolder = DaypartContributionDiaryReport.BadFilesFolder(cmmApp);

                //get list of .pdf files in the drop folder
                fileEntries = Directory.GetFiles(dropFilesFolder, "*.xlsx");
                foreach (string fullFileNamePath in fileEntries)
                {
                    bool validFile = true;
                    int year = 0;
                    string monthName = "";
                    int monthNumber = 0;
                    string fileName = "";
                    CMM.Market cmmMarket = new Market();
                    CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket();
                    string marketName = "";

                    try
                    {
                        //get the file information
                        fileInfo = new FileInfo(fullFileNamePath);
                        fileName = fileInfo.Name;

                        //get the full bad file 
                        string badFileFullName = badFileFolder + fileName;

                        //only upload it the file exists
                        if (Functions.FileExists(fullFileNamePath))
                        {
                            //clean up the file name so we can parse out information
                            #region
                            string parseFileName = fileInfo.Name;
                            parseFileName = Functions.LowerCase(parseFileName);
                            parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of extension
                            parseFileName = Functions.cmm_replace(parseFileName, "daypart contribution report", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "all stations", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "-", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);
                            #endregion

                            /********************************************************************/
                            /* split out the name and get year, month, etc */
                            /********************************************************************/
                            string[] nameSplit = Functions.Split(parseFileName, " ");


                            int yearIndex = -1;
                            for (int yearCounter = 0; yearCounter < nameSplit.Length; yearCounter++)
                            {
                                int checkYear = Functions.cmm_cint(nameSplit[yearCounter]);
                                if (checkYear >= 2026)
                                {
                                    yearIndex = yearCounter;
                                    year = checkYear;
                                    break;
                                }
                            }

                            if ((year < 2026) || (yearIndex < 2))
                            {
                                badFileList += fileInfo.Name + " | " + " Can't Parse Filename<br>";
                                validFile = false;
                            }

                            if (validFile)
                            {
                                //get rid of everythign after the index
                                for (int arrayCounter = yearIndex; arrayCounter < nameSplit.Length; arrayCounter++)
                                {
                                    string tempValue = Functions.cmm_cstr(nameSplit[arrayCounter]);
                                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, tempValue, ""));
                                }

                                monthName = nameSplit[yearIndex-1];
                                parseFileName = Functions.cmm_replace(parseFileName, monthName, "");

                                monthNumber = Functions.GetMonthNumber(monthName);
                                switch (monthNumber)
                                {
                                    case 101: //spring
                                        monthNumber = 6;
                                        break;
                                    case 103: //fall
                                        monthNumber = 12;
                                        break;
                                }
                                if ((monthNumber <= 0) || (monthNumber > 13))
                                {
                                    badFileList += fileInfo.Name + " | " + " Bad Month<br>";
                                    validFile = false;
                                }
                            }

                            if (validFile)
                            {
                                //marke shoudl be the remaining file name
                                marketName = parseFileName;                                
                                cmmMarket = CMM.Market.Find(marketName);
                                if (cmmMarket.MarketID == 0)
                                {
                                    badFileList += fileInfo.Name + " | " + " Bad Market<br>";
                                    validFile = false;
                                }
                            }
                           
                            //get the nielsen calendar
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, monthNumber);
                            if (nielsenCalendar.NielsenCalendarID == 0)
                            {
                                badFileList += fileInfo.Name + " | " + " Bad Calendar<br>";
                                validFile = false;
                            }

                            /******************************************************************/
                            /* if still a valid file, let's continue
                            /******************************************************************/
                            if (validFile)
                            {
                                //build the display name
                                string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                                string monthNameYearComboName = newMonthName + " " + year;
                                string reportName = cmmMarket.MarketName + " - Daypart Contribution - " + monthNameYearComboName;

                                //create the month/year folder name
                                string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                                string reportMonthYearFolder = reportFilesFolder + monthYearFolder;
                                Functions.DirectoryCreate(reportMonthYearFolder);

                                //build the final location, copy to  report/and processed folders
                                #region

                                //copy the file to the server 
                                string reportFilesFolderFullPath = reportMonthYearFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, reportFilesFolderFullPath, true);

                                #endregion


                                //build a reference, and then add the information
                                CMM.DaypartContributionDiaryReport report = new DaypartContributionDiaryReport();
                                report.CMMMarketID = cmmMarket.MarketID;
                                report.ReportName = reportName;
                                report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                report.Add();

                                //if it didn't return an ID it wasn't added
                                if (report.DaypartContributionDiaryReportID > 0)
                                {
                                    //add download log
                                    string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                    fileDownloadLog.Update("ReportID", report.DaypartContributionDiaryReportID);
                                    fileDownloadLog.Update("CriticalMassMediaAppID", CMM.DaypartContributionDiaryReport.CriticalMassMediaAppID);
                                    fileDownloadLog.Update("FileName", fileDownloadPath);
                                    report.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                    /**************************************************************/
                                    /* Tag The Single File Process */
                                    /**************************************************************/
                                    #region
                                    CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                                    heartTrendSingleFileReport.Update("BuildReport", true);
                                    #endregion

                                }
                                else
                                {
                                    badFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
                                    validFile = false;
                                }

                            }
                            else
                            {
                                //move file
                                string copyFileName = badFileFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, copyFileName, true);
                            }

                        }
                    }
                    finally
                    {

                    }
                }

                if (!string.IsNullOrEmpty(badFileList))
                {

                    #region
                    string reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = cmmApp.BadFilesEmailRequestID;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", badFileList);
                    email.Message = Functions.cmm_replace(email.Message, "[NAMING_STRUCTURE]", cmmApp.FileNameStructure);
                    email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                    email.Send();
                    #endregion
                }
            }
           
        }

        /********************************************************************************************/
        /********************************************************************************************/
        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(DaypartContributionDiaryReport.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }


        }
    }

}
