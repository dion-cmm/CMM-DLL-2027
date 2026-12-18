using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class NielsenEBook
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 277;
        public const int MasterTableID = 655;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int NielsenEBookID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;
        public int Month = 0;
        public int Year = 0;
        public bool CurrentReport = false;


      
        //
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public NielsenEBook() { }
        public NielsenEBook(int nielsenEBookID)
        {
            string localFunction = "NielsenEBook()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-information");
                data.AddParam("@NielsenEBookID", nielsenEBookID);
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
            string localFunction = "NielsenEBook.LoadRecord()";

            try
            {
                this.NielsenEBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenEBookID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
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
            CMM.Data.UpdateField(NielsenEBook.MasterTableID, fieldName, this.NielsenEBookID, fieldValue);
        }
        public static string Update(int nielsenEBookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenEBook record = new NielsenEBook(nielsenEBookID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "RatingsBooks.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.NielsenEBookID = data.NewID();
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
            string localFunction = "NielsenEBooks.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-remove");
                data.AddParam("@NielsenEBookID", this.NielsenEBookID);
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
        public static NielsenEBook GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            NielsenEBook[] reportList = CurrentReportList();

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
                NielsenEBook noFoundReport = new NielsenEBook();
                return noFoundReport;
            }

        }
        public static NielsenEBook[] CurrentReportList()
        {
            string localFunction = "NielsenEBook.CurrentReportList";

            NielsenEBook[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new NielsenEBook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new NielsenEBook();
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
        public static NielsenEBook[] AllReportList()
        {
            string localFunction = "NielsenEBook.CurrentReportList";

            NielsenEBook[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new NielsenEBook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new NielsenEBook();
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
            string localFunction = "NielsenEBook.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "NielsenEBook_Process";
                data.AddParam("@Type", "nielsen-ebook-report-available-market-list");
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
        public static NielsenEBook[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            NielsenEBook[] reportList = new NielsenEBook[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = NielsenEBook.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = NielsenEBook.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                NielsenEBook report = reportList[reportCounter];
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
            //reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }

        public static NielsenEBook FindReport(NielsenEBook[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                NielsenEBook report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            NielsenEBook noReport = new NielsenEBook();
            return noReport;
        }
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
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static NielsenEBook[] ValidateReports(NielsenEBook[] reportList = null)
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
                NielsenEBook report = reportList[counter];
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
        #endregion

        public class ReadFiles
        {
            public static void ProcessFiles(bool demoTest = false)
            {
                //naming convention CumeDensity-PPM-DEC-2023-001.xlsx 
                //as 2.13.24

                //tracker for bad files
                string badFileList = "";
                FileInfo fileInfo = null;
                bool fileExists = false;
                string[] fileEntries = null;
                bool validFile = false;
                CMM.Market cmmMarket = new Market();
                CMM.NielsenMarket[] nielsenMarketList = null;


                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenEBook.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                //if we don't want to process the files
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

                //get a list of all the folders
                string dropFolder = CMM.NielsenEBook.DropFolder(cmmApp);
                string reportFolder = CMM.NielsenEBook.ReportFolder(cmmApp);
                string processedFolder = CMM.NielsenEBook.ProcessedFolder(cmmApp);
                string badFilesFolder = CMM.NielsenEBook.BadFilesFolder(cmmApp);

                /******************************************************************/
                /* Let's see if there are any files to process */
                /******************************************************************/

                //get file list
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                //process through the file list
                foreach (string fullFileName in fileEntries)
                {

                    //get the file information
                    fileInfo = new FileInfo(fullFileName);
                    string fileName = fileInfo.Name;
                    string finalBadFile = badFilesFolder + fileInfo.Name;
                    string finalProcessedFile = processedFolder + fileInfo.Name;
                    string copyBadFileFullFilePath = badFilesFolder + fileInfo.Name;
                    validFile = true;


                    //clean up the file name so we can parse out information
                    string parseFileName = Functions.LowerCase(fileInfo.Name);

                    parseFileName = Functions.cmm_replace(parseFileName, "ebook-", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, "ppm-", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of the .xlsx extension

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, "-");

                    int year = 0;
                    string monthName = "";
                    string marketAbbreviation = "";
                    int monthNumber = 0;


                    //needs to have length of 3
                    if (fileNameSplit.Length != 3)
                    {
                        badFileList += fileInfo.Name + " | Bad naming structure<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {
                        /**************************/
                        /* parse out the information */
                        /**************************/
                        #region
                        //get the market information
                        marketAbbreviation = fileNameSplit[0];
                        cmmMarket = CMM.Market.Find(marketAbbreviation);

                        //get month information
                        monthName = fileNameSplit[1];
                        monthNumber = Functions.GetMonthNumber(monthName);

                        //get year information
                        year = Functions.cmm_cint(fileNameSplit[2]);
                        #endregion


                        /**************************/
                        /* validate the file*/
                        /**************************/
                        #region
                        //make sure there is a valid market
                        if (cmmMarket.MarketID == 0)
                        {
                            badFileList += fileInfo.Name + " | Can't find Market - " + Functions.UpperCase(marketAbbreviation) + "<br>";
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
                        #endregion

                        /********************************************************/
                        //if it's still valid, let's keep trying 
                        /********************************************************/
                        if (validFile)
                        {
                            //build report name (display purposes)
                            string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                            string monthNameYearCombo = newMonthName + " " + year;
                            string reportName = cmmMarket.MarketName + " - Nielsen eBook - " + monthNameYearCombo;

                            //create the month/year folder name
                            string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                            string reportMonthYearFolder = reportFolder + monthYearFolder;
                            Functions.DirectoryCreate(reportMonthYearFolder);

                            //build the final location, copy to  report/and processed folders
                            #region
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                            string processFolderFilePath = processedFolder + fileInfo.Name;

                            #endregion

                            //get calendar
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, monthNumber);

                            //Add the record
                            NielsenEBook addRecord = new NielsenEBook();
                            addRecord.MarketID = cmmMarket.MarketID;
                            addRecord.Year = year;
                            addRecord.Month = CMM.Functions.cmm_cint(monthNumber);
                            addRecord.ReportName = reportName;
                            addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            addRecord.Add();

                            if (addRecord.NielsenEBookID > 0)
                            {
                                //add download log
                                string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                fileDownloadLog.Update("ReportID", addRecord.NielsenEBookID);
                                fileDownloadLog.Update("CriticalMassMediaAppID", NielsenEBook.CriticalMassMediaAppID);
                                fileDownloadLog.Update("FileName", fileDownloadPath);
                                addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);
                                //copy the file to the server (don't remove)
                                Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, false);

                                //now - copy to the processed folder and remove the local
                                Functions.FileCopy(fileInfo.FullName, processFolderFilePath, true);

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
                        //now move the bad file to the folder
                        Functions.FileCopy(fileInfo.FullName, copyBadFileFullFilePath, true);
                    }

                }


                //if ther was problems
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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NielsenEBook.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }







            /*************************************************************************/
            public static NielsenEBook[] GetAvailableDownloadList(Personnel personnel)
            {
                //get list of reports that can be donwloaded (not permission based)
                NielsenEBook[] reportList = NielsenEBook.Connect.GetAvailableDownloadList();

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList();

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

                //return the list
                return reportList;
            }
            public static NielsenEBook[] GetAvailableDownloadList()
            {
                //this gets all the reports that are available for download
                //based on release time and if report has been created
                string localFunction = "NielsenEBook.GetAvailableDownloadList";

                NielsenEBook[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "NielsenEBook_Process";
                    data.AddParam("@Type", "nielsen-ebook-report-available-download-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new NielsenEBook[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new NielsenEBook();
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
                string localFunction = "NielsenEBook.GetAvailableMarketList";

                Market[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "NielsenEBook_Process";
                    data.AddParam("@Type", "nielsen-ebook-report-available-market-list");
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
