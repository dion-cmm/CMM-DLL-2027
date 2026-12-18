using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class DemoDaypartReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 190;
        public const int MasterTableID = 520;
        /*************************************************************************/

        /*************************************************************************/
        /*  Fields */
        /*************************************************************************/
        #region
        public int DemoDaypartReportID = 0;
        public int MarketID = 0;
        public int Month = 0;
        public int Year = 0;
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
        public DemoDaypartReport() { }
        public DemoDaypartReport(int demoDaypartReportID)
        {
            string localFunction = "DemoDaypartReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-information");
                data.AddParam("@DemoDaypartReportID", demoDaypartReportID);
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
        public static DemoDaypartReport ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "DemoDaypartReport.ReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.DemoDaypartReport report = new DemoDaypartReport();

            try
            {

                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-by-filedownloadid");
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
            string localFunction = "DemoDaypartReport.LoadRecord()";

            try
            {
                this.DemoDaypartReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DemoDaypartReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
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
            CMM.Data.UpdateField(DemoDaypartReport.MasterTableID, fieldName, this.DemoDaypartReportID, fieldValue);
        }
        public static string Update(int demoDaypartReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            DemoDaypartReport record = new DemoDaypartReport(demoDaypartReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "DemoDaypartReport.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.DemoDaypartReportID = data.NewID();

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
            string localFunction = "DemoDaypartReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-remove-report");
                data.AddParam("@DemoDaypartReportID", this.DemoDaypartReportID);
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
        public static DemoDaypartReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            DemoDaypartReport[] reportList = CurrentReportList();

            //filter out data
            reportList = Array.FindAll(reportList, x => x.MarketID == cmmMarketID);
            reportList = Array.FindAll(reportList, x => x.Month == bookMonth);
            reportList = Array.FindAll(reportList, x => x.Year == bookYear);

            if (reportList.Length > 0)
            {
                return reportList[0];
            }
            else
            {
                DemoDaypartReport noFoundReport = new DemoDaypartReport();
                return noFoundReport;
            }

        }
        public static DemoDaypartReport[] CurrentReportList()
        {
            string localFunction = "DemoDaypartReport.CurrentReportList";

            DemoDaypartReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new DemoDaypartReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new DemoDaypartReport();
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
        public static DemoDaypartReport[] CurrentReportList(CMM.Personnel personnel)
        {
            DemoDaypartReport[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = DemoDaypartReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.DemoDaypartReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int marketCounter = 0; marketCounter < permissionMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = permissionMarketList[marketCounter];

                    if (cmmMarket.MarketID == report.MarketID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord);


            return reportList;
        }
        public static DemoDaypartReport[] AllReportList()
        {
            string localFunction = "DemoDaypartReport.CurrentReportList";

            DemoDaypartReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new DemoDaypartReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new DemoDaypartReport();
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
            string localFunction = "DemoDaypartReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "DemoDaypartReport_Process";
                data.AddParam("@Type", "demo-daypart-report-available-market-list");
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
        public static DemoDaypartReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            DemoDaypartReport[] reportList = new DemoDaypartReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = DemoDaypartReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = DemoDaypartReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                DemoDaypartReport report = reportList[reportCounter];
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

                            bool reportAccessible = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true, personnel.AllowPreReleaseDataAccess);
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

        public static DemoDaypartReport FindReport(DemoDaypartReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                DemoDaypartReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            DemoDaypartReport noReport = new DemoDaypartReport();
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static DemoDaypartReport[] ValidateReports(DemoDaypartReport[] reportList = null)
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
                DemoDaypartReport report = reportList[counter];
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
            public static void ProcessFiles(bool demoTest = false)
            {
                //tracker for bad files
                string badFileList = "";
                FileInfo fileInfo = null;
                bool fileExists = false;
                string[] fileEntries = null;
                bool validFile = false;
                CMM.NielsenMarket[] nielsenMarketList = null;
                CMM.Market[] cmmMarketList = null;
                bool isWweeklyFile = false;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(DemoDaypartReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                //if we don't want to process files
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //if we don't allow processing then abort
                if (!cmmApp.AllowProcessing())
                {
                    cmmApp.TagStartingProcess();
                    cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmApp.UpdateProcessingLog();
                    cmmApp.TagFinishedProcess();
                    cmmApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process has started";
                cmmApp.UpdateProcessingLog();
                #endregion


                //first get a list of folders
                string skunksFolder = DemoDaypartReport.SkunksFolder(cmmApp);
                string dropFolder = DemoDaypartReport.DropFolder(cmmApp);
                string reportFolder = DemoDaypartReport.ReportFolder(cmmApp);
                string processedFolder = DemoDaypartReport.ProcessedFolder(cmmApp);
                string badFilesFolder = DemoDaypartReport.BadFilesFolder(cmmApp);


                /******************************************************************/
                /* Look at skunks folder first, and move any files that haven't */
                /* been processed to the master folder and run from there */
                /******************************************************************/
                #region
                //filter by the Excel Files 
                fileEntries = Directory.GetFiles(skunksFolder, "*.xlsx");

                //if we have some files, let's see if they exists
                if (fileEntries.Length > 0)
                {
                    //loop through each file name
                    foreach (string fullFilePath in fileEntries)
                    {
                        //get the full file information
                        fileInfo = new FileInfo(fullFilePath);

                        //get just the file name (get rid of directory)
                        string fileName = fileInfo.Name;

                        //get the location of the processed folder with the file name
                        string processedFolderFileName = processedFolder + fileName;

                        //see if the processed file exists
                        fileExists = Functions.FileExists(processedFolderFileName);

                        //if the file doesn't exists, then we want to move it to the master folder
                        if (!fileExists)
                        {
                            //create the fule master folder with file name
                            string masterFolderFileName = dropFolder + fileName;

                            //copy the file from Skunks, but leave it in skunks
                            Functions.FileCopy(fullFilePath, masterFolderFileName, false);
                        }
                    }
                }
                #endregion


                /******************************************************************/
                /* Now check for the MASTER folder   */
                /******************************************************************/
                #region

                //get any files from the drop folder
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                    cmmMarketList = CMM.Market.List();
                }
                //loop through the files
                foreach (string fileName in fileEntries)
                {
                    CMM.Market cmmMarket = new Market();
                    validFile = true; 
                    isWweeklyFile = false;

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    string badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    string parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); 
                    parseFileName = Functions.cmm_replace(parseFileName, "demodpindices-ppm-", "");
                    
                    //split out the options
                    string[] fileNameSplit = Functions.Split(parseFileName, "-");

                    if (fileNameSplit.Length != 4)
                    {
                        validFile = false;

                        int findWeekly = Functions.FindStringLocation(0, parseFileName, "weekly");
                        if (findWeekly >= 0)
                        {
                            isWweeklyFile = true;
                        }
                        else
                        {
                            badFileList += fileInfo.Name + " | Bad naming structure<br>";
                        }
                    }

                    if (Functions.cmm_left(parseFileName,1) == "~")
                    {
                        validFile = false;
                    }
                    //if valid, let's try and get the specs (month, year, market)
                    if (validFile)
                    {
                        //now parse out the information needed to store the record
                        #region
                        string monthName = fileNameSplit[0];
                        int monthNumber = Functions.GetMonthNumber(monthName);

                        //get the year
                        int year = Functions.cmm_cint(fileNameSplit[1]);

                        //get the nielsen market code
                        string nielsenMarketCode = fileNameSplit[2];
                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, nielsenMarketCode);

                        //get the market abbreviation
                        string marketAbbreviation = fileNameSplit[3];
                        #endregion

                        /**************************/
                        /* validate the file*/
                        /**************************/
                        #region
                        //make sure there is a valid market
                        if (nielsenMarket.NielsenMarketID == 0)
                        {
                            badFileList += fileInfo.Name + " | Can't find Nielsen Market Code - " + Functions.UpperCase(nielsenMarketCode) + "<br>";
                            validFile = false;
                        }

                        //make sure there is a valid month
                        if ((monthNumber == 0) && (validFile))
                        {
                            badFileList += fileInfo.Name + " | Can't find Month<br>";
                            validFile = false;
                        }

                        //make sure there is a valid month
                        if ((year < 2025) && (validFile))
                        {
                            badFileList += fileInfo.Name + " | Bad Year<br>";
                            validFile = false;
                        }

                        if (validFile)
                        {           
                            cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                            if (cmmMarket.MarketID == 0)
                            {
                                badFileList += fileInfo.Name + " | Can't find Market<br>";
                                validFile = false;
                            }
                        }
                        #endregion


                        /******************************************************************/
                        /* if still a valid file, let's continue
                        /******************************************************************/
                        if (validFile)
                        {
                            //build the display name
                            string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                            string monthNameYearComboName = newMonthName + " " + year;
                            string reportName = cmmMarket.MarketName + " - DPI Report - " + monthNameYearComboName;

                            //create the month/year folder name
                            string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                            string reportMonthYearFolder = reportFolder + monthYearFolder;
                            Functions.DirectoryCreate(reportMonthYearFolder);

                            //build the final location, copy to  report/and processed folders
                            #region
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                            string processFolderFilePath = processedFolder + fileInfo.Name;

                            //copy the file to the server (don't remove)
                            Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, false);

                            //now - copy to the processed folder and remove the local
                            Functions.FileCopy(fileInfo.FullName, processFolderFilePath, true);
                            #endregion

                            //get the calendar
                            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);


                            //build a reference, and then add the information
                            DemoDaypartReport demoDaypartReport = new DemoDaypartReport();
                            demoDaypartReport.MarketID = cmmMarket.MarketID;
                            demoDaypartReport.ReportName = reportName;
                            demoDaypartReport.Month = monthNumber;
                            demoDaypartReport.Year = year;
                            demoDaypartReport.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            demoDaypartReport.Add();

                            //if it didn't return an ID it wasn't added
                            if (demoDaypartReport.DemoDaypartReportID > 0)
                            {
                                //add download log
                                string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                fileDownloadLog.Update("ReportID", demoDaypartReport.DemoDaypartReportID);
                                fileDownloadLog.Update("CriticalMassMediaAppID", DemoDaypartReport.CriticalMassMediaAppID);
                                fileDownloadLog.Update("FileName", fileDownloadPath);
                                demoDaypartReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                /**************************************************************/
                                /* Tag Single File Build */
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
                    }

                    /********************************************************/
                    //if it's a bad file, then move to bad folder
                    /********************************************************/
                    if (!validFile)
                    {
                        if (isWweeklyFile)
                        {
                            //now move the bad file to the folder
                            string processFolderFilePath = processedFolder + fileInfo.Name;
                            Functions.FileCopy(fileInfo.FullName, processFolderFilePath, true);
                        }
                        else
                        {
                            //now move the bad file to the folder
                            Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                        }
                    }

                }
                #endregion

                //if we had some bad files, send out an email
                #region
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
                #endregion

                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion

            }

        }
        
        
        /********************************************************************************************/
        /********************************************************************************************/
        public class Email
        {
            public static void DION_DELETE_SendEmails(CMM.Personnel[] personnelList, DemoDaypartReport[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList, bool demoTest)
            {

                //change the app to the Connect side and not the API
                CMM.CriticalMassMediaApp fileApp = new CriticalMassMediaApp(CMM.DemoDaypartReport.CriticalMassMediaAppID);

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    //get the user to work with
                    CMM.Personnel personnel = personnelList[counter];

                    //make surse they have a valid email
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        //SendPersonnelEmail(fileApp, personnel, reportList, cmmMarketList);
                    }
                }
            }
            public static void DION_DELETE_SendPersonnelEmail(CMM.CriticalMassMediaApp cmmApp, Personnel personnel, CMM.DemoDaypartReport[] newReportList, CMM.Market[] cmmMarketList)
            {
                //track the data sent
                bool sendZipFile = false;
                string personelFolder = "";
                string tempFileFolder = "";
                int numFilesCopied = 0;
                string personnelMarketTracker = "";

                //filter out the reports that are available to them based on Market and Reports Available
                CMM.DemoDaypartReport[] availableReportList = FilterOutAvailableReports(newReportList, cmmMarketList, personnel);

                //if the are not reports,do nothing
                if (availableReportList.Length == 0)
                {
                    return;
                }

                //if there is more than one report, then we want to do a zip file
                if (availableReportList.Length > 1)
                {
                    sendZipFile = true;
                }

                //setup the folders
                if (sendZipFile)
                {
                    //get their personnel folder
                    personelFolder = CMM.Globals.ClientSaveAsPath();
                    personelFolder += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(personelFolder);

                    //create folder for personnel folder
                    personelFolder += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(personelFolder);

                    tempFileFolder = personelFolder + "\\temp\\";
                    Functions.DirectoryCreate(tempFileFolder);
                    Functions.RemoveDirectory(tempFileFolder, true);
                    Functions.DirectoryCreate(tempFileFolder);
                }

                //now loop through all the reports and send the user an email
                for (int reportCounter = 0; reportCounter < newReportList.Length; reportCounter++)
                {
                    //get reference to report
                    CMM.DemoDaypartReport report = newReportList[reportCounter];

                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, report.MarketID);

                    //string sourceFullPath = report.GetFullPath();
                    string sourceFullPath = "";
                    if (Functions.FileExists(sourceFullPath))
                    {
                        //check if file exists
                        //only do the zip if ther eis more than one file
                        if (sendZipFile)
                        {



                            //get reference to the file
                            FileInfo fileInfo = new FileInfo(sourceFullPath);

                            //only get the file name
                            string fileName = fileInfo.Name;

                            string destinationFullPath = tempFileFolder + fileName;

                            Functions.FileCopy(sourceFullPath, destinationFullPath);




                            numFilesCopied++;
                        }

                        CMM.FileDownloadLog downloadLog = new FileDownloadLog(report.PersonnelFileDownloadID);
                        personnelMarketTracker += downloadLog.CreateDownloadLink(CMM.FileDownloadLog.DOWNLOAD_TYPE_EMAIL, cmmMarket.MarketName, personnel.PersonnelID);
                        personnelMarketTracker += "<br>";

                        CMM.ReportTrackerLog reportTrackerLog = new ReportTrackerLog();
                        reportTrackerLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                        reportTrackerLog.PersonnelID = personnel.PersonnelID;
                        reportTrackerLog.MarketID = cmmMarket.MarketID;
                        reportTrackerLog.Add();


                    }
                }

                //if we have more than one file copied
                if (numFilesCopied > 0)
                {
                    //build the zip location
                    string zipCompletePathFileName = personelFolder;

                    string zipFileName = "Daypart_Index_And_Demo_Report_" + Functions.DateTimeStamp() + ".zip";
                    zipCompletePathFileName += zipFileName;

                    //remove file if it exists
                    Functions.FileRemove(zipCompletePathFileName);

                    //zip up the files
                    ZipFile.CreateFromDirectory(tempFileFolder, zipCompletePathFileName);

                    //get some file information so we can get the size of the file
                    FileInfo zipFileInfo = new FileInfo(zipCompletePathFileName);
                    long filesize = zipFileInfo.Length;
                    double fileMegabytes = Functions.ConvertKilobytesToMegabytes(filesize) / 1000;
                    int numMegabytes = Functions.cmm_cint(fileMegabytes);

                    //let's build the file download
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = CMM.DemoDaypartReport.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);


                    downloadLog.FileName = zipFileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    //build the new email
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 204);

                    //make updates to subject and message
                    email.To = personnel.Email;

                    //get the download log
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                    email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download All Market(s) Zip File"));
                    email.Message = Functions.cmm_replace(email.Message, "[FILE_SIZE]", numMegabytes);
                    email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                    email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                    email.CriticalMassMediaAppID = DemoDaypartReport.CriticalMassMediaAppID;
                    email.Send();
                    #endregion

                    Functions.RemoveDirectory(tempFileFolder, true);

                }
                else
                {

                    //build the new email
                    #region
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 285);

                    //make updates to subject and message
                    email.To = personnel.Email;

                    //get the download log
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                    email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                    email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                    email.CriticalMassMediaAppID = DemoDaypartReport.CriticalMassMediaAppID;
                    email.Send();
                    #endregion

                }

            }
            public static DemoDaypartReport[] ListOfReportsToSend()
            {
                //based on the Nielsent Market SendTime, it will get list of reports it can send
                string localFunction = "DemoDaypartReport.ListOfReportsToSend";

                DemoDaypartReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "DemoDaypartReport_Process";
                    data.AddParam("@Type", "demo-daypart-report-list-available-to-send");
                    dt = data.GetData(true, localFunction);
                    reportList = new DemoDaypartReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new DemoDaypartReport();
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
            /*************************************************************************/

            /*************************************************************************/
            public static DemoDaypartReport[] FilterOutAvailableReports(DemoDaypartReport[] reportList, CMM.Market[] marketList, Personnel personnel)
            {
                //this will create an indiviudl filtered list, so not to mess with the master list
                DemoDaypartReport[] filteredReportList = Array.FindAll(reportList, x => x.DemoDaypartReportID > 0);

                //based on the persmissions and the markets available, get available markets
                CMM.Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);

                for (int reportCounter = 0; reportCounter < filteredReportList.Length; reportCounter++)
                {
                    CMM.DemoDaypartReport report = filteredReportList[reportCounter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                    {
                        CMM.Market market = filteredMarketList[marketCounter];

                        if (report.MarketID == market.MarketID)
                        {
                            report.ValidRecord = true;
                        }
                    }


                }


                //now filter out the markets
                filteredReportList = Array.FindAll(filteredReportList, x => x.ValidRecord == true);

                //return the list
                return filteredReportList;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void DION_DELETE_SetReportsAsSent(CMM.DemoDaypartReport[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList, bool demoTest)
            {
                if (demoTest)
                {
                    return;
                }

                //after we have sent out all the reports, then let's mark those reports as sent
                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    DemoDaypartReport report = reportList[reportCounter];

                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, report.MarketID);
                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                   // nielsenMarket.Update("DemoDaypartDateSent", "getdate()");
                }


            }
            /*************************************************************************/


            /*************************************************************************/
            public static void SendSummaryEmail(int criticalMassMediaAppID, bool demoTest)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);

                //get the log
                CMM.ReportTrackerLog[] trackerLog = CMM.ReportTrackerLog.List(cmmApp.CriticalMassMediaAppID);

                if (trackerLog.Length == 0)
                {
                    return; ;
                }
                //get the sort order
                trackerLog = CMM.ReportTrackerLog.TagRecords(trackerLog, ReportTrackerLog.SORT_BY_MARKET, ReportTrackerLog.SORT_BY_PERSONNEL);

                CMM.FileDownloadLog fileDownloadLog = CMM.ReportTrackerLog.CreateExcelReport(trackerLog, cmmApp, "DemoDaypartSummaryReport");

                string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Summary Report");

                //build the new email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 207);
                //make updates to subject and message
                if (demoTest)
                {
                    email.To = Globals.MASTER_EMAIL + ";marcchase@iheartmedia.com";
                }
                else
                {
                    email.EmailRequestID = 178; //Daypart Index and Demo Report Summary Emails
                }
                email.Message = Functions.cmm_replace(email.Message, "[REPORT_LINK]", downloadLink);
                email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                email.Send();
                #endregion


                //now that we are done with the summary, reset the tracking log
                CMM.ReportTrackerLog.ResetList(cmmApp.CriticalMassMediaAppID);
            }
            /*************************************************************************/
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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(DemoDaypartReport.CriticalMassMediaAppID);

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
