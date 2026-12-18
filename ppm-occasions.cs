


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class PPMOccasionsReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 241;
        public const int MasterTableID = 599;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int PPMOccasionsReportID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public int NielsenCalendarID = 0;

        //dion_delete public bool ReportAvailable = false;

        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public PPMOccasionsReport() { }
        public PPMOccasionsReport(int ppmOccasionsReportID)
        {
            string localFunction = "PPMOccasionsReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-information");
                data.AddParam("@PPMOccasionsReportID", ppmOccasionsReportID);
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
            string localFunction = "PPMOccasionsReport.LoadRecord()";

            try
            {
                this.PPMOccasionsReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PPMOccasionsReportID"));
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
            CMM.Data.UpdateField(PPMOccasionsReport.MasterTableID, fieldName, this.PPMOccasionsReportID, fieldValue);
        }
        public static string Update(int PPMOccasionsReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PPMOccasionsReport record = new PPMOccasionsReport(PPMOccasionsReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "PPMOccasionsReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.PPMOccasionsReportID = data.NewID();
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
            string localFunction = "PPMOccasionsReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-remove-report");
                data.AddParam("@PPMOccasionsReportID", this.PPMOccasionsReportID);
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
        public static PPMOccasionsReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            PPMOccasionsReport[] reportList = CurrentReportList();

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
                PPMOccasionsReport noFoundReport = new PPMOccasionsReport();
                return noFoundReport;
            }

        }
        public static PPMOccasionsReport[] CurrentReportList()
        {
            string localFunction = "PPMOccasionsReport.CurrentReportList";

            PPMOccasionsReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new PPMOccasionsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new PPMOccasionsReport();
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
        public static PPMOccasionsReport[] AllReportList()
        {
            string localFunction = "PPMOccasionsReport.CurrentReportList";

            PPMOccasionsReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new PPMOccasionsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new PPMOccasionsReport();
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
            string localFunction = "PPMOccasionsReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "PPMOccasionsReport_Process";
                data.AddParam("@Type", "ppm-occasions-report-available-market-list");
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
        public static PPMOccasionsReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            PPMOccasionsReport[] reportList = new PPMOccasionsReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = PPMOccasionsReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = PPMOccasionsReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                PPMOccasionsReport report = reportList[reportCounter];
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

        public static PPMOccasionsReport FindReport(PPMOccasionsReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                PPMOccasionsReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }
            //if we get here, we don't have a report
            PPMOccasionsReport noReport = new PPMOccasionsReport();
            return noReport;
        }



        /*************************************************************************/


        #endregion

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
        /* DOWNLOOAD LINK */
        /*************************************************************************/
        #region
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static PPMOccasionsReport[] ValidateReports(PPMOccasionsReport[] reportList = null)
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
                PPMOccasionsReport report = reportList[counter];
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
            //zip file example Aug24 PPM occasions.zip
            //data file example PPM Auxiliary Report_AUG24_Atlanta.xlsx

            public static void ProcessFiles(bool demoTest = false)
            {
                //create and badFileList tracker variables
                string badFileList = "";
                string badFilesFinalFolder = "";
                bool validFile = false;
                string parseFileName = "";
                FileInfo fileInfo = null;
                string[] excelFileEntries = null;
                string[] zipFileEntries = null;

                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(PPMOccasionsReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //get the folder of where the file is dropped (and sub folders)
                string dropFolder = CMM.PPMOccasionsReport.DropFolder(cmmApp);

                //if we don't have any files we are done
                #region
                //let's read the zip files
                zipFileEntries = Directory.GetFiles(dropFolder, "*.zip");
                if (zipFileEntries.Length == 0)
                {
                    //check to see if we have any excel files
                    excelFileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                    if (excelFileEntries.Length == 0)
                    {
                        return;
                    }
                }
                #endregion

                //setup the app settings
                #region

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

                //get markets
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                string processedFolder = CMM.PPMOccasionsReport.ProcessedFolder(cmmApp);
                string badFilesFolder = CMM.PPMOccasionsReport.BadFilesFolder(cmmApp);
                string reportFolder = CMM.PPMOccasionsReport.ReportFolder(cmmApp);

                //loop through each file name and unzip it
                #region
                foreach (string fileName in zipFileEntries)
                {
                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    validFile = true;

                    //extract them all to the folder
                    System.IO.Compression.ZipFile.ExtractToDirectory(fileInfo.FullName, dropFolder);

                    //move the zip file to processed
                    string moveZipFile = processedFolder + fileInfo.Name;
                    Functions.FileCopy(fileInfo.FullName, moveZipFile, true);
                }
                #endregion

                //now that all the zip files have been unzipped, let's process the individual Excel Files
                #region
                excelFileEntries = Directory.GetFiles(dropFolder, "*.xlsx");
                foreach (string fileName in excelFileEntries)
                {
                    string monthYear = "";
                    int year = 0;
                    int month = 0;
                    CMM.Market cmmMarket = new Market();

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    validFile = true;
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, "ppm auxiliary report_", ""); //get rid of the  
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of the extension

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, "_");

                    //make sure we havea proper file naem
                    if (fileNameSplit.Length > 0)
                    {
                        monthYear = fileNameSplit[0];

                        year = Functions.cmm_cint(Functions.cmm_right(monthYear, 2));
                        year = 2000 + year;

                        string monthName = Functions.cmm_left(monthYear, (monthYear.Length - 2));
                        month = Functions.GetMonthNumber(monthName);
                    }
                    else
                    {
                        badFileList += fileInfo.Name + " | " + " Bad Filename<br>";
                        validFile = false;
                    }

                    //vakidate
                    if (year < 2023)
                    {
                        badFileList += fileInfo.Name + " | " + " Bad Year<br>";
                        validFile = false;
                    }

                    if ((month == 0) && (validFile))
                    {
                        badFileList += fileInfo.Name + " | " + " Bad Month<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {
                        //add the underscore back in so we can remove it from file naem
                        monthYear += "_";
                        string marketName = Functions.cmm_replace(parseFileName, monthYear, "");
                        cmmMarket = CMM.Market.Find(marketName);

                        if (cmmMarket.MarketID == 0)
                        {
                            badFileList += fileInfo.Name + " | " + " Invalid Market<br>";
                            validFile = false;
                        }
                    }

                    if (validFile)
                    {
                        //report display name
                        string monthName = Functions.GetMonthName(month);
                        string monthYearCombo = monthName + " " + year;
                        string reportName = cmmMarket.MarketName + " - PPM Occasions - " + monthYearCombo;

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(month, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);

                        //get calendar
                        CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, month);

                        //Add the record
                        PPMOccasionsReport addRecord = new PPMOccasionsReport();
                        addRecord.MarketID = cmmMarket.MarketID;
                        addRecord.Year = year;
                        addRecord.Month = CMM.Functions.cmm_cint(month);
                        addRecord.ReportName = reportName;
                        addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        addRecord.Add();

                        if (addRecord.PPMOccasionsReportID > 0)
                        {
                            string fileDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.PPMOccasionsReportID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", PPMOccasionsReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //build the final location, copy to  report/and processed folders
                            #region
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;

                            //copy the file to the server (don't remove)
                            Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, true);
                            #endregion

                            /**************************************************************/
                            /* Tag Single File */
                            /**************************************************************/
                            #region
                            CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                            heartTrendSingleFileReport.Update("BuildReport", true);
                            #endregion

                        }
                        else
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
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


                #endregion


                //if we have bad files send out email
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

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(PPMOccasionsReport.CriticalMassMediaAppID);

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
