using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class QuarterHourByQuarterHourDiaryReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 279;
        public const int MasterTableID = 657;
        /*************************************************************************/

        /*************************************************************************/
        /*  Fields */
        /*************************************************************************/
        #region
        public int QuarterHourByQuarterHourDiaryReportID = 0;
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
        public QuarterHourByQuarterHourDiaryReport() { }
        public QuarterHourByQuarterHourDiaryReport(int quarterHourByQuarterHourDiaryReportID)
        {
            string localFunction = "QuarterHourByQuarterHourDiaryReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-information");
                data.AddParam("@QuarterHourByQuarterHourDiaryReportID", quarterHourByQuarterHourDiaryReportID);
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
        public static QuarterHourByQuarterHourDiaryReport ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "QuarterHourByQuarterHourDiaryReport.ReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.QuarterHourByQuarterHourDiaryReport report = new QuarterHourByQuarterHourDiaryReport();

            try
            {

                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-by-filedownloadid");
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
            string localFunction = "QuarterHourByQuarterHourDiaryReport.LoadRecord()";

            try
            {
                this.QuarterHourByQuarterHourDiaryReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuarterHourByQuarterHourDiaryReportID"));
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
            CMM.Data.UpdateField(QuarterHourByQuarterHourDiaryReport.MasterTableID, fieldName, this.QuarterHourByQuarterHourDiaryReportID, fieldValue);
        }
        public static string Update(int quarterHourByQuarterHourDiaryReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            QuarterHourByQuarterHourDiaryReport record = new QuarterHourByQuarterHourDiaryReport(quarterHourByQuarterHourDiaryReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "QuarterHourByQuarterHourDiaryReport.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@CMMMarketID", this.CMMMarketID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.QuarterHourByQuarterHourDiaryReportID = data.NewID();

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
            string localFunction = "QuarterHourByQuarterHourDiaryReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-remove-report");
                data.AddParam("@QuarterHourByQuarterHourDiaryReportID", this.QuarterHourByQuarterHourDiaryReportID);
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
        public static QuarterHourByQuarterHourDiaryReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            QuarterHourByQuarterHourDiaryReport[] reportList = CurrentReportList();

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
                QuarterHourByQuarterHourDiaryReport noFoundReport = new QuarterHourByQuarterHourDiaryReport();
                return noFoundReport;
            }

        }
        public static QuarterHourByQuarterHourDiaryReport[] CurrentReportList()
        {
            string localFunction = "QuarterHourByQuarterHourDiaryReport.CurrentReportList";

            QuarterHourByQuarterHourDiaryReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new QuarterHourByQuarterHourDiaryReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new QuarterHourByQuarterHourDiaryReport();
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
        public static QuarterHourByQuarterHourDiaryReport[] AllReportList()
        {
            string localFunction = "QuarterHourByQuarterHourDiaryReport.CurrentReportList";

            QuarterHourByQuarterHourDiaryReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new QuarterHourByQuarterHourDiaryReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new QuarterHourByQuarterHourDiaryReport();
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
            string localFunction = "QuarterHourByQuarterHourDiaryReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "QuarterHourByQuarterHourDiaryReport_Process";
                data.AddParam("@Type", "quarter-hour-by-quarter-hour-diary-report-available-market-list");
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
        public static QuarterHourByQuarterHourDiaryReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            QuarterHourByQuarterHourDiaryReport[] reportList = new QuarterHourByQuarterHourDiaryReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = QuarterHourByQuarterHourDiaryReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = QuarterHourByQuarterHourDiaryReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                QuarterHourByQuarterHourDiaryReport report = reportList[reportCounter];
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

        public static QuarterHourByQuarterHourDiaryReport FindReport(QuarterHourByQuarterHourDiaryReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                QuarterHourByQuarterHourDiaryReport report = reportList[counter];
                if (report.CMMMarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            QuarterHourByQuarterHourDiaryReport noReport = new QuarterHourByQuarterHourDiaryReport();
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
        public static QuarterHourByQuarterHourDiaryReport[] ValidateReports(QuarterHourByQuarterHourDiaryReport[] reportList = null)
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
                QuarterHourByQuarterHourDiaryReport report = reportList[counter];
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
                CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID);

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
                string dropFilesFolder = QuarterHourByQuarterHourDiaryReport.DropFolder(cmmApp);
                string reportFilesFolder = QuarterHourByQuarterHourDiaryReport.ReportFolder(cmmApp);
                string badFileFolder = QuarterHourByQuarterHourDiaryReport.BadFilesFolder(cmmApp);

                
                //get list of .pdf files in the drop folder
                fileEntries = Directory.GetFiles(dropFilesFolder, "*.xlsm");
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
                            parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of extension
                            parseFileName = Functions.cmm_replace(parseFileName, "qh by qh compare", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "all stations-mon-fri 6a-7p", "");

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

                                monthName = nameSplit[yearIndex - 1];

                                //springfield, MO Fix
                                
                                parseFileName = Functions.cmm_replace(parseFileName, monthName, "");

                                monthNumber = Functions.GetMonthNumber(monthName);
                                switch (monthNumber)
                                {
                                    case 101: //sping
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
                                marketName = Functions.cmm_cstr(parseFileName);
                                cmmMarket = CMM.Market.Find(marketName);
                                if (cmmMarket.MarketID == 0)
                                {
                                    badFileList += fileInfo.Name + " | " + " Bad Marekt<br>";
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
                                string reportName = cmmMarket.MarketName + " - QH by QH - " + monthNameYearComboName;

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
                                CMM.QuarterHourByQuarterHourDiaryReport report = new QuarterHourByQuarterHourDiaryReport();
                                report.CMMMarketID = cmmMarket.MarketID;
                                report.ReportName = reportName;
                                report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                report.Add();

                                //if it didn't return an ID it wasn't added
                                if (report.QuarterHourByQuarterHourDiaryReportID > 0)
                                {
                                    //add download log
                                    string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                    fileDownloadLog.Update("ReportID", report.QuarterHourByQuarterHourDiaryReportID);
                                    fileDownloadLog.Update("CriticalMassMediaAppID", CMM.QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID);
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
                            {                                 //move file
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
            public static bool ProcessZipFile(string dropFilesFolder, string reportFilesFolder, CMM.Market cmmMarket, NielsenCalendar nielsenCalendar, string first25Characters)
            {
                //track the number of files copied
                int numFilesCopied = 0;

                //get list of .pdf files in the drop folder
                string[] fileEntries = Directory.GetFiles(dropFilesFolder, "*.xlsx");

                //temporary folder to store files
                string tempZipFolder = dropFilesFolder + "\\" + Functions.DateTimeStamp(true) + "\\";
                Functions.DirectoryCreate(tempZipFolder);

                //if we have files
                foreach (string fullFileNamePath in fileEntries)
                {

                    try
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fullFileNamePath);
                        string fileName = fileInfo.Name;

                        //see if we find the same type of files
                        int findIndex = Functions.FindStringLocation(fileName, first25Characters, false);
                        if (findIndex == 0)
                        {
                            string copyZipFolderFile = tempZipFolder + fileName;
                            Functions.FileCopy(fullFileNamePath, copyZipFolderFile, true);
                            numFilesCopied++;
                        }
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }

                //if we didn't copy any files then, return
                //in theory, we wouldn't be here if we didn't have files
                if (numFilesCopied == 0)
                {
                    Functions.RemoveDirectory(tempZipFolder, true);
                    return true;
                }

                //create the names
                string reportName = cmmMarket.MarketName + " " + nielsenCalendar.WriteCalendarFullDate() + " QH x QH Diary Report";
                string reportZipFileName = reportName + ".zip";
                string finalZipFolderPath = dropFilesFolder + reportZipFileName;

                //zip up the files
                ZipFile.CreateFromDirectory(tempZipFolder, finalZipFolderPath);

                //remove the temp zip folder
                Functions.RemoveDirectory(tempZipFolder, true);

                //
                string monthYearFolder = nielsenCalendar.BookYear.ToString() + "-" + Functions.cmm_leadingZeros(nielsenCalendar.BookMonth.ToString(), 2) + "\\";
                string reportMonthYearFolder = reportFilesFolder + monthYearFolder;
                Functions.DirectoryCreate(reportMonthYearFolder);
                string serverFinalFullPathName = reportMonthYearFolder + reportZipFileName;

                //build a reference, and then add the information
                QuarterHourByQuarterHourDiaryReport report = new QuarterHourByQuarterHourDiaryReport();
                report.CMMMarketID = cmmMarket.MarketID;
                report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                report.ReportName = reportName;
                report.Add();

                //if we don't have an ID, then we failed
                if (report.QuarterHourByQuarterHourDiaryReportID == 0)
                {
                    return false;
                }

                string fileDownloadPath = monthYearFolder + reportZipFileName;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", report.QuarterHourByQuarterHourDiaryReportID);
                fileDownloadLog.Update("FileName", fileDownloadPath);
                fileDownloadLog.Update("CriticalMassMediaAppID", QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID);
                report.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                //copy the file
                Functions.FileCopy(finalZipFolderPath, serverFinalFullPathName, true);

                /**************************************************************/
                /* Tag Single File Build */
                /**************************************************************/
                #region
                CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                heartTrendSingleFileReport.Update("BuildReport", true);
                #endregion

                /**************************************************************/
                /* we are done successfully */
                /**************************************************************/
                return true;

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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(QuarterHourByQuarterHourDiaryReport.CriticalMassMediaAppID);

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
