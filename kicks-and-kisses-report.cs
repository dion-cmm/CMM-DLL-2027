using DocumentFormat.OpenXml.Drawing;
using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class KicksAndKissesReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 161;
        public const int MasterTableID = 590;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int KicksAndKissesReportID = 0;
        public string ReportName = "";
       //dion_delete public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        //  public bool NewReport = false;
        //dion_delete public bool ReportAvailable = false;
        //
        // public bool ShowReport = false;
        public bool ValidRecord = false;
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public KicksAndKissesReport() { }
        public KicksAndKissesReport(int kicksAndKissesReportID)
        {
            string localFunction = "KicksAndKissesReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-information");
                data.AddParam("@KicksAndKissesReportID", kicksAndKissesReportID);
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
            string localFunction = "KicksAndKissesReport.LoadRecord()";

            try
            {
                this.KicksAndKissesReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KicksAndKissesReportID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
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
        /*************************************************************************/

        /*************************************************************************/
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(KicksAndKissesReport.MasterTableID, fieldName, this.KicksAndKissesReportID, fieldValue);
        }
        public static string Update(int KicksAndKissesReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            KicksAndKissesReport record = new KicksAndKissesReport(KicksAndKissesReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "KicksAndKissesReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                this.KicksAndKissesReportID = data.NewID();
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
            string localFunction = "KicksAndKissesReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-remove-report");
                data.AddParam("@KicksAndKissesReportID", this.KicksAndKissesReportID);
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
        /*************************************************************************/

        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static KicksAndKissesReport DION_DELETE_GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            KicksAndKissesReport[] reportList = null;// CurrentReportList();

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
                KicksAndKissesReport noFoundReport = new KicksAndKissesReport();
                return noFoundReport;
            }

        }
        public static KicksAndKissesReport[] CurrentReportList()
        {
            string localFunction = "KicksAndKissesReport.CurrentReportList";

            KicksAndKissesReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new KicksAndKissesReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new KicksAndKissesReport();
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
        public static KicksAndKissesReport[] CurrentReportList(CMM.Personnel personnel)
        {
            KicksAndKissesReport[] reportList = CurrentReportList();

            if ((personnel.KicksAndKissesReportAccess) || (personnel.KicksAndKissesReportAllAccess))
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = KicksAndKissesReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.KicksAndKissesReport report = reportList[reportCounter];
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
        public static KicksAndKissesReport[] AllReportList()
        {
            string localFunction = "KicksAndKissesReport.CurrentReportList";

            KicksAndKissesReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new KicksAndKissesReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new KicksAndKissesReport();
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
            string localFunction = "KicksAndKissesReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "KicksAndKissesReport_Process";
                data.AddParam("@Type", "kicks-and-kisses-report-available-market-list");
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
        public static KicksAndKissesReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            KicksAndKissesReport[] reportList = new KicksAndKissesReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = KicksAndKissesReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                    //get list of reports that can be donwloaded (not permission based)
                    reportList = KicksAndKissesReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                KicksAndKissesReport report = reportList[reportCounter];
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
        public static KicksAndKissesReport FindReport(KicksAndKissesReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                KicksAndKissesReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }

                //if we get here, we don't have a report
                KicksAndKissesReport noReport = new KicksAndKissesReport();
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

            
            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(marketList, personnel, personnel.KicksAndKissesReportAccess, personnel.KicksAndKissesReportAllAccess, cmmApp);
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
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook, bool allowPreRelease = false)
        {
            //This is called from t YOUR RATINGS REPORT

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
        /*************************************************************************/
        /*************************************************************************/
        #endregion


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
        
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static KicksAndKissesReport[] ValidateReports(KicksAndKissesReport[] reportList = null)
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
                KicksAndKissesReport report = reportList[counter];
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


        /********************************************************************************************/
        /********************************************************************************************/
        public class ReadFiles
        {
            public static void ProcessFiles(bool demoTest = false)
            {
                /*  VARIABLES */
                #region
                string[] fileEntries = null;
                bool fileExists = false;
                bool validFile = false;
                string badFileList = "";
                int year = 0;
                string monthName = "";
                string marketName = "";
                string parseFileName = "";
                FileInfo fileInfo = null;
                int month = 0;
                CMM.Market cmmMarket = null;
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;
                #endregion


                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(KicksAndKissesReport.CriticalMassMediaAppID);
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //get a list of the two folders that could have files
                string skunksFolder = KicksAndKissesReport.SkunksFolder(cmmApp);
                string dropFolder = KicksAndKissesReport.DropFolder(cmmApp);
                string reportFolder = KicksAndKissesReport.ReportFolder(cmmApp);
                string processedFolder = KicksAndKissesReport.ProcessedFolder(cmmApp);
                string badFilesFolder = KicksAndKissesReport.BadFilesFolder(cmmApp);

                /***********************************************************************/
                /*   LOOK FOR FILES IN THE SKUNKS, and if they don't exists in the */
                /*   Processed folder, then move to the MASTER FOLDER for processing */
                /***********************************************************************/
                #region
                //check for files
                fileEntries = Directory.GetFiles(skunksFolder, "*.xlsm");

                //loop through each file name
                foreach (string fullFilePath in fileEntries)
                {
                    //get the full file information
                    fileInfo = new FileInfo(fullFilePath);
                    validFile = true;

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
                        Functions.FileCopy(fullFilePath, dropFolderFullName, false);
                    }
                }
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
                //get any files in the MASTER folder
                /***********************************************************************/
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsm");

                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                /***********************************************************************/
                //loop through each file name
                /***********************************************************************/
                foreach (string fileName in fileEntries)
                {
                    //reset variable names
                    year = 0;
                    monthName = "";
                    marketName = "";

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    string processedFullName = processedFolder + fileInfo.Name;
                    string badFilesFullName = badFilesFolder + fileInfo.Name;
                    bool isRevision = false;

                    /***********************************************************************/
                    //clean up the file name so we can parse out information
                    /***********************************************************************/
                    #region
                    parseFileName = fileInfo.Name;
                  
                    //make lowercase for easier comparison
                    parseFileName = Functions.LowerCase(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, "knk-", ""); //get rid of the KicksNKiss 
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of the extension
                    #endregion


                    if (Functions.cmm_stringExists(parseFileName, "revision-"))
                    {
                        isRevision = true;
                        parseFileName = Functions.cmm_replace(parseFileName, "revision-", ""); //get rid of the revision
                    }

                    if (Functions.cmm_stringExists(parseFileName, "revision -"))
                    {
                        isRevision = true;
                        parseFileName = Functions.cmm_replace(parseFileName, "revision -", ""); //get rid of the revision
                    }

                    //parse out the information, and get the month, year, etc
                    #region
                    string[] fileNameSplit = Functions.Split(parseFileName, "-");

                    switch (fileNameSplit.Length)
                    {
                        case 3:
                            marketName = fileNameSplit[0];
                            monthName = fileNameSplit[1];
                            year = Functions.cmm_cint(fileNameSplit[2]);
                            break;
                        case 4:
                            marketName = fileNameSplit[0] + " " + fileNameSplit[1];
                            monthName = fileNameSplit[2];
                            year = Functions.cmm_cint(fileNameSplit[3]);
                            break;
                        case 5:
                            marketName = fileNameSplit[0] + " " + fileNameSplit[1] + " " + fileNameSplit[2];
                            monthName = fileNameSplit[3];
                            year = Functions.cmm_cint(fileNameSplit[4]);
                            break;
                    }
                    #endregion

                    //get month and market information from parsing
                    month = Functions.GetMonthNumber(monthName);
                    cmmMarket = CMM.Market.Find(marketName);

                    //check to make sure we have some value information
                    if ((cmmMarket.MarketID > 0) && (year > 0) && (month > 0))
                    {
                        //build the display name
                        string newMonthName = CMM.Functions.GetMonthName(month);
                        string monthYearComboName = newMonthName + " " + year;
                        string reportName = cmmMarket.MarketName + " - Kicks N Kisses - " + monthYearComboName;

                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(month, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);


                        //Add the record
                        KicksAndKissesReport addRecord = new KicksAndKissesReport();
                        addRecord.MarketID = cmmMarket.MarketID;
                        addRecord.Year = year;
                        addRecord.Month = CMM.Functions.cmm_cint(month);
                        addRecord.ReportName = reportName;
                        addRecord.Add();

                        if (addRecord.KicksAndKissesReportID > 0)
                        {

                            string fileDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.KicksAndKissesReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", KicksAndKissesReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //copy the file to the server, but don't removes
                            //build the final location                 
                            string reportFolderFullName = reportMonthYearFolder + fileInfo.Name;
                            Functions.FileCopy(fileInfo.FullName, reportFolderFullName, false);
                            Functions.FileCopy(fileInfo.FullName, processedFullName, true);

                            /**************************************************************/
                            /* Tag Single File build - SPECIAL FILES  - SO DON"T TAG*/
                            /**************************************************************/

                        }
                        else
                        {
                            validFile = false;
                        }
                    }
                    else
                    {
                        validFile = false;
                        badFileList += "<br>" + fileInfo.Name;
                    }

                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFullName, false);
                        Functions.FileCopy(fileInfo.FullName, processedFullName, true);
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

                //process the user files 7.19.25
                ProcessUserFiles(demoTest);

                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion
            }
            public static void ProcessUserFiles(bool demoTest = false)
            {
                /*  VARIABLES */
                #region
                string[] fileEntries = null;
                bool fileExists = false;
                string badFileList = "";
                int year = 0;
                string monthName = "";
                string userName = "";
                string parseFileName = "";
                FileInfo fileInfo = null;
                int month = 0;
                bool validFile = false;
                CMM.Personnel reportPersonnel = null;

                #endregion


                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(KicksAndKissesReport.CriticalMassMediaAppID);
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //get a list of the two folders that could have files
                string skunksFolder = KicksAndKissesReport.SkunksFolder(cmmApp);
                string dropFolder = KicksAndKissesReport.DropFolder(cmmApp);
                string reportFolder = KicksAndKissesReport.ReportFolder(cmmApp);
                string processedFolder = KicksAndKissesReport.ProcessedFolder(cmmApp);
                string badFilesFolder = KicksAndKissesReport.BadFilesFolder(cmmApp);

                /***********************************************************************/
                /*   LOOK FOR FILES IN THE SKUNKS, and if they don't exists in the */
                /*   Processed folder, then move to the MASTER FOLDER for processing */
                /***********************************************************************/
                #region
                //check for files
                fileEntries = Directory.GetFiles(skunksFolder, "*.xlsx");

                //loop through each file name
                foreach (string fullFilePath in fileEntries)
                {
                    //get the full file information
                    fileInfo = new FileInfo(fullFilePath);
                    validFile = true;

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
                        Functions.FileCopy(fullFilePath, dropFolderFullName, false);
                    }
                }
                #endregion

              
                /***********************************************************************/
                //get any files in the MASTER folder
                /***********************************************************************/
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                /***********************************************************************/
                //loop through each file name
                /***********************************************************************/
                foreach (string fileName in fileEntries)
                {
                    //reset variable names
                    year = 0;
                    monthName = "";
                    userName = "";
                    validFile = true;
                    reportPersonnel = new Personnel();

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    string processedFullName = processedFolder + fileInfo.Name;
                    string badFilesFullName = badFilesFolder + fileInfo.Name;

                    /***********************************************************************/
                    //clean up the file name so we can parse out information
                    /***********************************************************************/
                    #region
                    parseFileName = fileInfo.Name;

                    //make lowercase for easier comparison
                    parseFileName = Functions.LowerCase(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, "-knk summary", ""); //get rid of the KicksNKiss 
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of the extension
                    #endregion

                    //parse out the information, and get the month, year, etc
                    string[] fileNameSplit = Functions.Split(parseFileName, "-");

                    if (fileNameSplit.Length == 0)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + "<br>";
                    }

                    if (validFile)
                    {
                        monthName = fileNameSplit[0];
                        month = Functions.GetMonthNumber(monthName);
                        year = Functions.cmm_cint(fileNameSplit[1]);

                        string monthYearFileNameCombo = monthName + "-" + year + "-";
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, monthYearFileNameCombo, ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "-", ""));

                        if (!string.IsNullOrEmpty(parseFileName))
                        {
                            userName = parseFileName;
                            //get the user name
                            reportPersonnel = Personnel.FindExact(userName);
                        }

                        if ((year == 0) || (month == 0))
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + "<br>";
                        }
                    }

                    if (validFile)
                    { 
                        //build the display name
                        string newMonthName = CMM.Functions.GetMonthName(month);
                        string monthYearComboName = newMonthName + " " + year;

                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(month, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);


                        string fileDownloadPath = monthYearFolder + fileInfo.Name;
                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", 1); //make 1 so that it downloads via connect
                        fileDownloadLog.Update("CriticalMassMediaAppID", KicksAndKissesReport.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", fileDownloadPath);

                        //copy the file to the server, but don't removes
                        //build the final location                 
                        string reportFolderFullName = reportMonthYearFolder + fileInfo.Name;
                        Functions.FileCopy(fileInfo.FullName, reportFolderFullName, false);
                        Functions.FileCopy(fileInfo.FullName, processedFullName, true);


                        #region
                        if (reportPersonnel.PersonnelID > 0)
                        {
                            string reportType = cmmApp.ConnectAppTitle;
                            CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 282);
                            email.To = reportPersonnel.Email;
                            email.Message = Functions.cmm_replace(email.Message, "[NAME]", reportPersonnel.Name);
                            email.Message = Functions.cmm_replace(email.Message, "[REPORT_LINK]", fileDownloadLog.CreateDownloadLink(CMM.FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Kicks and Kisses Summary Report", reportPersonnel.PersonnelID));
                            email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                            email.Send();
                        }
                        else
                        {
                            CMM.GlobalSettings gsSummaryDownloadID = new GlobalSettings(432);
                            gsSummaryDownloadID.Update("GlobalSettingValue", fileDownloadLog.PersonnelFileDownloadID);
                        }
                        #endregion

                    }
                    
                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, badFilesFullName, false);
                        Functions.FileCopy(fileInfo.FullName, processedFullName, true);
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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(KicksAndKissesReport.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.KicksAndKissesReportAccess, false);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }


        }

        /********************************************************************************************/
        /********************************************************************************************/
        public class Email
        {
            public static void DION_DELETE_SendEmails(bool demoTest = false, CMM.Market[] cmmMarketList = null, CMM.NielsenMarket[] nielsenMarketList = null)
            {
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(KicksAndKissesReport.CriticalMassMediaAppID);

                //send out emails -  3.2.24
                //get list of reports to send (for those getting individual markets)
                KicksAndKissesReport[] reportList = ListOfReportsToSend(demoTest);
                KicksAndKissesReport[] totalAvailableList = ListOfAllReportsAvailable(demoTest);

                //if we don't have any reports, then abort
                if (reportList.Length == 0)
                {
                    return;

                }

                //get list of the users that want the emails
                CMM.Personnel[] personnelList = CMM.KicksAndKissesReport.Email.PersonnelEmailList();

                if (cmmMarketList == null)
                {
                    cmmMarketList = CMM.Market.List();
                }

                if (nielsenMarketList == null)
                {
                     nielsenMarketList = CMM.NielsenMarket.List();
                }

                //now market the reports as sent
                if (!demoTest)
                {
                   //dion_delete SetReportsAsSent(reportList, cmmMarketList, nielsenMarketList);
                }

                //
               // CMM.KicksAndKissesReport.Email.SendEmails(cmmApp, reportList, totalAvailableList, personnelList, cmmMarketList, nielsenMarketList, demoTest);                
            }
            public static KicksAndKissesReport[] ListOfReportsToSend(bool demoTest)
            {
                //this will load all the Reports
                string localFunction = "KicksAndKissesReport.ListOfReportsToSend";

                KicksAndKissesReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "KicksAndKissesReport_Process";
                    if (!demoTest)
                    {
                        data.AddParam("@Type", "kicks-and-kisses-report-emails-to-send");
                    }
                    else
                    {
                        data.AddParam("@Type", "kicks-and-kisses-report-emails-to-send-demo");
                    }
                    dt = data.GetData(true, localFunction);
                    reportList = new KicksAndKissesReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new KicksAndKissesReport();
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
            public static KicksAndKissesReport[] ListOfAllReportsAvailable(bool demoTest)
            {
                //this will load all the Reports
                string localFunction = "KicksAndKissesReport.ListOfAllReportsAvailable";

                KicksAndKissesReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "KicksAndKissesReport_Process";
                    data.AddParam("@Type", "kicks-and-kisses-report-list-of-available");                    
                    dt = data.GetData(true, localFunction);
                    reportList = new KicksAndKissesReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new KicksAndKissesReport();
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
            public static Personnel[] PersonnelEmailList()
            {
                //get a list of all the users that want an email sent to them
                string localFunction = "QHChartBuilder.PersonnelEmailList";

                Personnel[] personnelList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "KicksAndKissesReport_Process";
                    data.AddParam("@Type", "kicks-and-kisses-report-email-permission-list");
                    dt = data.GetData(true, localFunction);
                    personnelList = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        personnelList[counter] = new Personnel();
                        personnelList[counter].LoadRecord(row);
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
                return personnelList;
            }
            public static KicksAndKissesReport[] GetListOfPermissionReports(KicksAndKissesReport[] reportList, Market[] filteredMarketList)
            {
                //this creates an individual list so it doesn't affect the big list
                KicksAndKissesReport[] personnelFilterReportList = Array.FindAll(reportList, x => x.KicksAndKissesReportID > 0);

                for (int reportCounter = 0; reportCounter < personnelFilterReportList.Length; reportCounter++)
                {
                    CMM.KicksAndKissesReport report = personnelFilterReportList[reportCounter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                    {
                        CMM.Market market = filteredMarketList[marketCounter];
                        if (report.MarketID == market.MarketID)
                        {
                            report.ValidRecord = true;
                            break;
                        }
                    }
                }

                personnelFilterReportList = Array.FindAll(personnelFilterReportList, x => x.ValidRecord);

                return personnelFilterReportList;
            }                                        
            public static void SendPersonnelEmail(CMM.CriticalMassMediaApp cmmApp, KicksAndKissesReport[] reportList, KicksAndKissesReport[] allAvailableReportList, Market[] productMarketList, Personnel personnel, string bookName)
            {


                bool sendZipFile = false;
                string personelFolder = "";
                string tempFileFolder = "";
                string kicksAndKissesReportFolder = CMM.Globals.KicksAndKissesReporFilePath();
                int numFilesCopied = 0;
                string personnelMarketTracker = "";
                CMM.Email email = null;

                try
                {



                    //create the user folder
                    #region
                    personelFolder = CMM.Globals.ClientSaveAsPath();
                    personelFolder += personnel.PersonnelID + "\\";
                    Functions.DirectoryCreate(personelFolder);

                    //create folder for personnel folder
                    personelFolder += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(personelFolder);
                    #endregion

                    //clean out the user folder
                    Functions.CleanFilesFromFolder(personelFolder, 0);


                    //now filter out the markests that the user has access to from the list of available markets
                    Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.KicksAndKissesReportAllAccess);

                    //get list of reports they have access to 
                    KicksAndKissesReport[] validReportList = GetListOfPermissionReports(reportList, filteredMarketList);

                    if (validReportList.Length == 0)
                    {
                        return;
                    }
                    KicksAndKissesReport[] validAllReportList = GetListOfPermissionReports(allAvailableReportList, filteredMarketList);

                    //if there is more than one report, then we want to do a zip file
                    if (validAllReportList.Length > 1)
                    {
                        sendZipFile = true;
                    }

                    //this will make a link to just the new files that are available
                    for (int reportCounter = 0; reportCounter < validReportList.Length; reportCounter++)
                    {
                        CMM.KicksAndKissesReport report = validReportList[reportCounter];
                        CMM.Market cmmMarket = CMM.Market.Find(filteredMarketList, report.MarketID);

                        string sourceFullPath = ""; // kicksAndKissesReportFolder + "\\" + report.FilePath;

                        if (Functions.FileExists(sourceFullPath))
                        {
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

                    //setup the folders
                    if (sendZipFile)
                    {
                        //get their personnel folder


                        tempFileFolder = personelFolder + "\\temp\\";
                        Functions.DirectoryCreate(tempFileFolder);
                        Functions.RemoveDirectory(tempFileFolder, true);
                        Functions.DirectoryCreate(tempFileFolder);


                        //this will create a zip file of all available files
                        for (int reportCounter = 0; reportCounter < validAllReportList.Length; reportCounter++)
                        {
                            CMM.KicksAndKissesReport report = validAllReportList[reportCounter];
                            CMM.Market cmmMarket = CMM.Market.Find(filteredMarketList, report.MarketID);

                            string sourceFullPath = "";// kicksAndKissesReportFolder + "\\" + report.FilePath;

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
                            }
                        }
                    }

                    Console.WriteLine(personnel.Name);

                    if (numFilesCopied > 0)
                    {
                        //build the zip location
                        string zipCompletePathFileName = personelFolder;

                        string zipFileName = "Kicks_And_Kisses_Report_" + bookName + ".zip";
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

                        downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                        downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);


                        downloadLog.FileName = zipFileName;
                        downloadLog.Update("FileName", downloadLog.FileName);

                        //build the new email
                        #region
                        email = new CMM.Email(CMM.Email.CONNECT, 294);

                        //make updates to subject and message
                        email.To = personnel.Email;

                        //get the download log
                        email.Subject = Functions.cmm_replace(email.Subject, "[BOOK_NAME]", bookName);
                        email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                        email.Message = Functions.cmm_replace(email.Message, "[ZIP_FILE]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download All Market(s) Zip File"));
                        email.Message = Functions.cmm_replace(email.Message, "[FILE_SIZE]", numMegabytes);
                        email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                        email.Message = Functions.cmm_replace(email.Message, "[NUM_MARKETS]", numFilesCopied);
                        email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                        email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                        //dion CMM.EmailScheduleLog.BuildFromEmail(email);
                        #endregion

                        Functions.RemoveDirectory(tempFileFolder, true);
                    }
                    else
                    {

                        //if ther are links
                        if (!string.IsNullOrEmpty(personnelMarketTracker))
                        {
                            CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 282);
                            cmmEmail.To = personnel.Email;
                            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[BOOK_NAME]", bookName);
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINKS]", personnelMarketTracker);
                            cmmEmail.CriticalMassMediaAppID = KicksAndKissesReport.CriticalMassMediaAppID;
                            //schedule the log
                            //dion CMM.EmailScheduleLog.BuildFromEmail(cmmEmail);

                        }
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("KicksAndKissReportEmail", Functions.WebsiteRootLocation());
                    log.AddNote("User Error", personnel.Name);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }
      
            /************************************************************************/
            public static Personnel[] GetSummaryPersonnelList()
            {
                CMM.Personnel[] personnelList = Personnel.CompleteList();

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    CMM.Personnel personnel = personnelList[counter];
                    personnel.ValidRecord = false;

                    if (personnel.KicksAndKissesReportAccess)
                    {
                        personnel.ValidRecord = true;
                    }

                    if (personnel.KicksAndKissesReportAllAccess)
                    {
                        personnel.ValidRecord = true;
                    }

                }

                personnelList = Array.FindAll(personnelList, x => x.ValidRecord);
                return personnelList;
            }

            public static void DION_DELETE_SendSummaryEmail(CMM.FileDownloadLog fileDownloadLog)
            {
                Personnel[] personnelList = GetSummaryPersonnelList();

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    CMM.Personnel personnel = personnelList[counter];

                    string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Summary Report", personnel.PersonnelID);

                    if (!string.IsNullOrEmpty(downloadLink))
                    {
                        CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 283);
                        cmmEmail.To = personnel.Email;
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINKS]", downloadLink);
                        cmmEmail.CriticalMassMediaAppID = KicksAndKissesReport.CriticalMassMediaAppID;
                        cmmEmail.Send();
                    }
                }

            }
            /************************************************************************/

        }
    }
}
