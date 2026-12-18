using System;
using System.Data;
using System.IO;
namespace CMM
{
    public class RatingsBuilderReports
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 162;
        public const int MasterTableID = 455;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int RatingsBuilderReportID = 0;
         public string ReportName = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;
        public bool CurrentReport = false;


        //
        public bool ShowReport = false;
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public RatingsBuilderReports() { }
        public RatingsBuilderReports(int ratingsBuilderReportID)
        {
            string localFunction = "RatingsBuilderReports()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-information");
                data.AddParam("@RatingsBuilderReportID", ratingsBuilderReportID);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "RatingsBuilderReports.LoadRecord()";

            try
            {
                this.RatingsBuilderReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RatingsBuilderReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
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
        /*************************************************************************/

        /*************************************************************************/
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(RatingsBuilderReports.MasterTableID, fieldName, this.RatingsBuilderReportID, fieldValue);
        }
        public static string Update(int ratingsBuilderReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            RatingsBuilderReports record = new RatingsBuilderReports(ratingsBuilderReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "RatingsBuilderReports.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.RatingsBuilderReportID = data.NewID();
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
            string localFunction = "RatingsBuilderReports.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-remove-report");
                data.AddParam("@RatingsBuilderReportID", this.RatingsBuilderReportID);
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

        #endregion


        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static RatingsBuilderReports GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            RatingsBuilderReports[] reportList = CurrentReportList();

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
                RatingsBuilderReports noFoundReport = new RatingsBuilderReports();
                return noFoundReport;
            }

        }
        public static RatingsBuilderReports[] CurrentReportList()
        {
            string localFunction = "RatingsBuilderReports.CurrentReportList";

            RatingsBuilderReports[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new RatingsBuilderReports[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new RatingsBuilderReports();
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
        public static RatingsBuilderReports[] AllReportList()
        {
            string localFunction = "RatingsBuilderReports.CurrentReportList";

            RatingsBuilderReports[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new RatingsBuilderReports[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new RatingsBuilderReports();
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
            string localFunction = "RatingsBuilderReports.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "RatingsBuilderReport_Process";
                data.AddParam("@Type", "ratings-builder-report-available-market-list");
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
        public static RatingsBuilderReports[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            RatingsBuilderReports[] reportList = new RatingsBuilderReports[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = RatingsBuilderReports.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = RatingsBuilderReports.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                RatingsBuilderReports report = reportList[reportCounter];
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
        public static RatingsBuilderReports FindReport(RatingsBuilderReports[] reportList, CMM.Market cmmMarket, CMM.NielsenMarket nielsenMarket, bool isFullBook, bool checkForRelease = true)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                RatingsBuilderReports report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    if (checkForRelease)
                    {
                        bool allowAccess = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);

                        if (allowAccess)
                        {
                            return report;
                        }
                    }
                    else
                    {
                        return report;
                    }
                }
            }



            //if we get here, we don't have a report
            RatingsBuilderReports noReport = new RatingsBuilderReports();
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
            CMM.Market[] marketList = GetAvailableMarketList();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, false);
            return filteredMarketList;
        }
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /* DOWNLOOAD LINK */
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
        /*************************************************************************/
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static RatingsBuilderReports[] ValidateReports(RatingsBuilderReports[] reportList = null)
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
                RatingsBuilderReports report = reportList[counter];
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
        /* FOLDERS */
        /*************************************************************************/
        #region
        public static string DropFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);

            return folder;
        }
        public static string ProcessedFolder(CriticalMassMediaApp cmmApp = null)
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
        public static string BadFilesFolder(CriticalMassMediaApp cmmApp = null)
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
        public static string ReportFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;
        }
        public static string SkunksFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.SkunksFolderGlobalSettingID);

            return folder;
        }
        #endregion
        /*************************************************************************/

        public class ReadFiles
        {
            public static void ProcessFiles()
            {
                /***********************************************************************/
                //variables to reuse
                /***********************************************************************/
                #region
                FileInfo fileInfo = null;
                string badFolderLog = "";
                string badFileList = "";
                bool validFile = false;
                string[] fileEntries = null;
                bool fileExists = false;
                CMM.NielsenMarket[] nielsenMarketList = null;
                CMM.Market[] cmmMarketList = null;
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RatingsBuilderReports.CriticalMassMediaAppID);
                #endregion

                /***********************************************************************/
                //if we don't want to process the files
                /***********************************************************************/
                #region
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }
                cmmApp.UpdateLastAccessed();

                //otherwise let's see if we want to run it
                //setup the app settings
               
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

                /***********************************************************************/
                //get the folder of where the file is dropped (and sub folders)
                /***********************************************************************/
                #region
                string skunksFolder = RatingsBuilderReports.SkunksFolder(cmmApp);
                string dropFolder = CMM.RatingsBuilderReports.DropFolder(cmmApp);
                string reportFolder = CMM.RatingsBuilderReports.ReportFolder(cmmApp);
                string badFilesFolder = RatingsBuilderReports.BadFilesFolder(cmmApp);
                string processedFolder = RatingsBuilderReports.ProcessedFolder(cmmApp);
                #endregion

                /***********************************************************************/
                //setup the app settings
                /***********************************************************************/
                #region
                cmmApp.UpdateLastAccessed();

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

                /***********************************************************************/
                /*   LOOK FOR FILES IN THE SKUNKS, and if they don't exists in the */
                /*   Processed folder, then move to the MASTER FOLDER for processing */
                /***********************************************************************/
                #region
                //check for files n
                fileEntries = Directory.GetFiles(skunksFolder, "*.xlsm");

                //loop through each file name
                foreach (string fullFilePath in fileEntries)
                {
                    //get the full file information
                    fileInfo = new FileInfo(fullFilePath);

                    //get just the file name (get rid of directory) and the other folders if needed
                    string fileName = fileInfo.Name;
                    string processedFolderFileName = processedFolder + fileName;

                    //see if the processed file exists
                    fileExists = Functions.FileExists(processedFolderFileName);

                    //if the file doesn't exists, then we want to move it to the master folder
                    if (!fileExists)
                    {
                        //create the fule master folder with file name
                        string dropFolderFullName = dropFolder + fileName;

                        //copy the file from Skunks, but leave it in skunks
                        Functions.FileCopy(fullFilePath, dropFolderFullName, true);
                    }
                }
                #endregion

                /***********************************************************************/
                //let's read the excel files in the MASTER DROP FOLDER
                /***********************************************************************/
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsm");
                if (fileEntries.Length == 0)
                {
                    return;
                }
                cmmMarketList = CMM.Market.List();
                nielsenMarketList = CMM.NielsenMarket.List();

                //filter by the XLSX files
                foreach (string fileName in fileEntries)
                {
                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    validFile = true;
                    string parseFileName = "";
                    CMM.Market cmmMarket = new Market();
                    string badFilesFinalFolder = badFilesFolder + fileInfo.Name;
                    int year = 0;
                    string monthName = "";
                    string marketName = "";
                    int month = 0;
                    string[] fileNameSplit = null;

                    //clean up the file name so we can parse out information
                    #region
                    parseFileName = Functions.UpperCase(fileInfo.Name);
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "RB ", ""));
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, ".XLSM", ""));
                    
                    int marketStart = Functions.FindStringLocation(parseFileName, "COMPLETE--");
                    if (marketStart == -1)
                    {
                        marketStart = Functions.FindStringLocation(parseFileName, "COMPLETE --");
                    }
                    string marketNameNew = Functions.cmm_right(parseFileName, parseFileName.Length - marketStart);
                    marketNameNew = Functions.cmm_cstr(Functions.cmm_replace(marketNameNew, "COMPLETE--", ""));
                    marketNameNew = Functions.cmm_cstr(Functions.cmm_replace(marketNameNew, "COMPLETE --", ""));
                    marketNameNew = Functions.cmm_cstr(Functions.cmm_replace(marketNameNew, "-", " "));

                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "COMPLETE--", ""));
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "COMPLETE --", "")); //get rid of the .pdf extension
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "-", " ")); //get rid of the .pdf extension
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, marketNameNew, "")); //get rid of the .pdf extension
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "THRU", ""));
                    parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "  ", " "));
                    #endregion


                    //let's try and get the market
                    cmmMarket = CMM.Market.Find(marketNameNew);
                    if (cmmMarket.MarketID == 0)
                    {
                        badFileList += fileInfo.Name + " | Invalid Market<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {
                        //parse out the information
                        fileNameSplit = Functions.Split(parseFileName, " ");

                        if (fileNameSplit.Length != 4)
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Invalid Naming<br>";
                        }
                    }

                    if (validFile)
                    {
                        monthName = fileNameSplit[0];
                        year = Functions.cmm_cint(fileNameSplit[1]);

                        month = Functions.GetMonthNumber(monthName);

                    }
                    
                    if ((validFile) && (year <=0))
                    {
                        badFileList += fileInfo.Name + " | Invalid Year<br>";
                        validFile = false;
                    }

                    if ((validFile) && (month <= 0))
                    {
                        badFileList += fileInfo.Name + " | Invalid Month<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {

                        //rebuild report name
                        string newMonthName = CMM.Functions.GetMonthName(month);
                        string reportName = newMonthName + " " + year + " " + cmmMarket.MarketName + " Ratings Builder Report";

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(month, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);

                        //get the calendar
                        CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, month);

                        //Add the record
                        RatingsBuilderReports addRecord = new RatingsBuilderReports();
                        addRecord.MarketID = cmmMarket.MarketID;
                        addRecord.Year = year;
                        addRecord.Month = CMM.Functions.cmm_cint(month);
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.RatingsBuilderReportID > 0)
                        {
                            string fileDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.RatingsBuilderReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.RatingsBuilderReports.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //build the final location, copy to  report/and processed folders
                            #region
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                            string processedFolderFilePath = processedFolder + fileInfo.Name;
                            Functions.FileCopy(fileInfo.FullName, processedFolderFilePath, false);
                            Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, true);
                            #endregion

                            /**************************************************************/
                            /* Tag Single File build - SPECIAL FILES  - SO DON"T TAG*/
                            /**************************************************************/
                        }
                        else
                        {
                            badFileList += fileInfo.Name + " | No Download ID<br>";
                            validFile = false;
                        }
                    }

                    /********************************************************/
                    //if it's a bad file, then move to bad folder
                    /********************************************************/
                    if (!validFile)
                    {
                        //now move the bad file to the folder
                        Functions.FileCopy(fileInfo.FullName, badFilesFinalFolder, true);
                    }

                }

                //if there was a file error, then send the email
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
               
                
                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion
            }

        }

        public class Connect
        {

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RatingsBuilderReports.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.RatingsBuilderReportAccess,false);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }

        }

    }
}
