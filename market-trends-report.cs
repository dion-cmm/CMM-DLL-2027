using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class MarketTrendsReport
    {
        ///This is the monthly 
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 275;
        public const int MasterTableID = 652;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int MarketTrendsReportID = 0;
        public int CMMMarketID = 0;
        public int NielsenCalendarID = 0;
        public string ReportName = "";
        public string DateAdded = "";
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        //
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public MarketTrendsReport() { }
        public MarketTrendsReport(int MarketTrendsReportID)
        {
            string localFunction = "MarketTrendsReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-information");
                data.AddParam("@MarketTrendsReportID", MarketTrendsReportID);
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
            string localFunction = "MarketTrendsReport.LoadRecord()";

            try
            {
                this.MarketTrendsReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketTrendsReportID"));
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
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
            CMM.Data.UpdateField(MarketTrendsReport.MasterTableID, fieldName, this.MarketTrendsReportID, fieldValue);
        }
        public static string Update(int MarketTrendsReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MarketTrendsReport record = new MarketTrendsReport(MarketTrendsReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "MarketTrendsReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@CMMMarketID", this.CMMMarketID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.MarketTrendsReportID = data.NewID();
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
            string localFunction = "MarketTrendsReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-remove-report");
                data.AddParam("@MarketTrendsReportID", this.MarketTrendsReportID);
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
        public static MarketTrendsReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            MarketTrendsReport[] reportList = CurrentReportList();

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
                MarketTrendsReport noFoundReport = new MarketTrendsReport();
                return noFoundReport;
            }

        }
        public static MarketTrendsReport[] CurrentReportList()
        {
            string localFunction = "MarketTrendsReport.CurrentReportList";

            MarketTrendsReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new MarketTrendsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MarketTrendsReport();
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
        public static MarketTrendsReport[] CurrentReportList(CMM.Personnel personnel)
        {
            MarketTrendsReport[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = MarketTrendsReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.MarketTrendsReport report = reportList[reportCounter];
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
        public static MarketTrendsReport[] AllReportList()
        {
            string localFunction = "MarketTrendsReport.CurrentReportList";

            MarketTrendsReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new MarketTrendsReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MarketTrendsReport();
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
            string localFunction = "MarketTrendsReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "MarketTrendsReport_Process";
                data.AddParam("@Type", "market-trends-report-available-market-list");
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
        public static MarketTrendsReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            MarketTrendsReport[] reportList = new MarketTrendsReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = MarketTrendsReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = MarketTrendsReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                MarketTrendsReport report = reportList[reportCounter];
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
            reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }
        public static MarketTrendsReport FindReport(MarketTrendsReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                MarketTrendsReport report = reportList[counter];
                if (report.CMMMarketID == cmmMarket.MarketID)
                {
                    return report;

                }
            }


            //if we get here, we don't have a report
            MarketTrendsReport noReport = new MarketTrendsReport();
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
        public static MarketTrendsReport[] ValidateReports(MarketTrendsReport[] reportList = null)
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
                MarketTrendsReport report = reportList[counter];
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
                    //validReport = ValidateReport.IsValidReport(currentCalendar, report.Year, report.Month, numMonths);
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
        public static string DropFolder(CMM.CriticalMassMediaApp cmmApp = null)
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
        public static string ReportFolderPath(CMM.CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);

            return folder;

        }
        #endregion
        /*************************************************************************/

        public class ReadFiles
        {

            /*************************************************************************/
            public static void ProcessFiles()
            {
                //4.19.26

                //Get the app
                CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

                //if we don't want to process files
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //variables
                string badFileList = "";
                FileInfo fileInfo = null;
                string[] fileEntries = null;

                //the folders to use
                string dropFilesFolder = MarketTrendsReport.DropFolder(cmmApp);
                string reportFilesFolder = MarketTrendsReport.ReportFolderPath(cmmApp);
                string badFileFolder = MarketTrendsReport.BadFilesFolder(cmmApp);

                //get list of .csv files in the drop folder
                //and remove those files (we only want pdfs
                #region
                fileEntries = Directory.GetFiles(dropFilesFolder, "*.csv");

                //if we have files
                foreach (string fullFileNamePath in fileEntries)
                {
                    fileInfo = new FileInfo(fullFileNamePath);
                    Functions.FileRemove(fileInfo.FullName);
                }
                #endregion

                //get list of .pdf files in the drop folder
                fileEntries = Directory.GetFiles(dropFilesFolder, "*.pdf");
                foreach (string fullFileNamePath in fileEntries)
                {
                    bool validFile = true;
                    int year = 0;
                    int yearIndex = -1;
                    string monthName = "";
                    int monthNumber = 0;
                    string first25Characters = "";
                    string fileName = "";
                    string filieErrorMessage = "";

                    try
                    {
                        //get the file information
                        fileInfo = new FileInfo(fullFileNamePath);
                        fileName = fileInfo.Name;

                        //get the first 25 characters
                        if (fileName.Length >= 25)
                        {
                            first25Characters = Functions.cmm_left(fileName, 25);
                        }
                        else
                        {
                            validFile = false;
                            filieErrorMessage = "Bad File Name (lenght)";
                        }
                        //get the full bad file 
                        string badFileFullName = badFileFolder + fileName;

                        //only upload it the file exists
                        if (Functions.FileExists(fullFileNamePath))
                        {
                            //clean up the file name so we can parse out information
                            #region
                            string parseFileName = fileInfo.Name;
                            parseFileName = Functions.LowerCase(parseFileName);
                            parseFileName = Functions.cmm_replace(parseFileName, ".pdf", ""); //get rid of extension
                            parseFileName = Functions.cmm_replace(parseFileName, "market trends-", "");
                            parseFileName = Functions.cmm_replace(parseFileName, "-", " ");
                            #endregion

                            /********************************************************************/
                            /* split out the name and get year, month, etc */
                            /********************************************************************/
                            string[] nameSplit = Functions.Split(parseFileName, " ");

                            //find the year location
                            for (int counter = 0; counter < nameSplit.Length; counter++)
                            {
                                int checkValue = Functions.cmm_cint(nameSplit[counter]);
                                if (checkValue >= 2025)
                                {
                                    yearIndex = counter;
                                    break;
                                }
                            }
                            if ((yearIndex == -1) || (yearIndex < 2))
                            {
                                validFile = false;
                                filieErrorMessage = "Can't Find Year";
                            }

                            //get the month name and number
                            monthName = nameSplit[yearIndex - 1];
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
                                validFile = false;
                                filieErrorMessage = "Bad Month";
                            }

                            //get the year and validate
                            year = Functions.cmm_cint(nameSplit[yearIndex]);
                            if (year < 2025)
                            {
                                validFile = false;
                                filieErrorMessage = "Bad Year";
                            }

                            //build the market name
                            int maxNameCounter = yearIndex - 2;
                            string buildMarketName = "";
                            for (int counter = 0; counter <= maxNameCounter; counter++)
                            {
                                string tempValue = nameSplit[counter];
                                if (!string.IsNullOrEmpty(buildMarketName))
                                {
                                    buildMarketName += " ";
                                }

                                buildMarketName += tempValue;
                                buildMarketName = Functions.cmm_cstr(buildMarketName);
                            }
                            CMM.Market cmmMarket = CMM.Market.Find(buildMarketName);
                            if (cmmMarket.MarketID == 0)
                            {
                                validFile = false;
                                filieErrorMessage = "Bad Market: " + buildMarketName;
                            }


                            //get the nielsen calendar
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, monthNumber);
                            if (nielsenCalendar.NielsenCalendarID == 0)
                            {
                                validFile = false;
                                filieErrorMessage = "Bad Calendendar";
                            }

                            //if the file is valid
                            if (validFile)
                            {
                                validFile = ProcessZipFile(dropFilesFolder, reportFilesFolder, cmmMarket, nielsenCalendar, first25Characters);
                            }
                            else
                            {
                                badFileList += fileInfo.Name + "<br>";
                                validFile = false;
                            }

                            if (!validFile)
                            {
                                Functions.FileCopy(fileInfo.FullName, badFileFullName, true);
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
                string[] fileEntries = Directory.GetFiles(dropFilesFolder, "*.pdf");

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
                string reportName = cmmMarket.MarketName + " " + nielsenCalendar.WriteCalendarFullDate() + " Market Trends Report";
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
                MarketTrendsReport report = new MarketTrendsReport();
                report.CMMMarketID = cmmMarket.MarketID;
                report.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                report.ReportName = reportName;
                report.Add();

                //if we don't have an ID, then we failed
                if (report.MarketTrendsReportID == 0)
                {
                    return false;
                }

                string fileDownloadPath = monthYearFolder + reportZipFileName;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", report.MarketTrendsReportID);
                fileDownloadLog.Update("FileName", fileDownloadPath);
                fileDownloadLog.Update("CriticalMassMediaAppID", MarketTrendsReport.CriticalMassMediaAppID);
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

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MarketTrendsReport.CriticalMassMediaAppID);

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
