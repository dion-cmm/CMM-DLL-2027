


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class MonthlyCARReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 260;
        public const int MasterTableID = 620;
        /*************************************************************************/


        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int MonthlyCARReportID = 0;
        public string ReportName = "";
        //public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public int NielsenCalendarID = 0;


        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public MonthlyCARReport() { }
        public MonthlyCARReport(int monthlyCARReportID)
        {
            string localFunction = "MonthlyCARReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-information");
                data.AddParam("@MonthlyCARReportID", monthlyCARReportID);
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
            string localFunction = "MonthlyCARReport.LoadRecord()";

            try
            {
                this.MonthlyCARReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthlyCARReportID"));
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
            CMM.Data.UpdateField(MonthlyCARReport.MasterTableID, fieldName, this.MonthlyCARReportID, fieldValue);
        }
        public static string Update(int monthlyCARReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MonthlyCARReport record = new MonthlyCARReport(monthlyCARReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "MonthlyCARReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.MonthlyCARReportID = data.NewID();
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
            string localFunction = "MonthlyCARReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-remove-report");
                data.AddParam("@MonthlyCARReportID", this.MonthlyCARReportID);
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
        public static MonthlyCARReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            MonthlyCARReport[] reportList = CurrentReportList();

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
                MonthlyCARReport noFoundReport = new MonthlyCARReport();
                return noFoundReport;
            }

        }
        public static MonthlyCARReport[] CurrentReportList()
        {
            string localFunction = "MonthlyCARReport.CurrentReportList";

            MonthlyCARReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new MonthlyCARReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MonthlyCARReport();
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
        public static MonthlyCARReport[] AllReportList()
        {
            string localFunction = "MonthlyCARReport.CurrentReportList";

            MonthlyCARReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new MonthlyCARReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new MonthlyCARReport();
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
            string localFunction = "CumeDensityReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "MonthlyCARReport_Process";
                data.AddParam("@Type", "monthly-car-report-available-market-list");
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
        public static MonthlyCARReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            MonthlyCARReport[] reportList = new MonthlyCARReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = MonthlyCARReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = MonthlyCARReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                MonthlyCARReport report = reportList[reportCounter];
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
        public static MonthlyCARReport FindReport(MonthlyCARReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                MonthlyCARReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            MonthlyCARReport noReport = new MonthlyCARReport();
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
            CMM.Market[] marketList = GetAvailableMarketList();

            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(marketList, personnel, personnel.IHeartTrendReportAllAccess);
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
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static MonthlyCARReport[] ValidateReports(MonthlyCARReport[] reportList = null)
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
                MonthlyCARReport report = reportList[counter];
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
        /*************************************************************************/

        public class ReadFiles
        {
            //Monthly CAR KASE-FM vs KVET-FM Austin Apr 2025.pdf
            public static void ProcessFiles(bool demoTest = false)
            {
                //create and badFileList tracker variables
                string badFileList = "";
                string badFilesFinalFolder = "";
                bool validFile = false;
                string parseFileName = "";
                CMM.NielsenMarket[] nielsenMarketList = null;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MonthlyCARReport.CriticalMassMediaAppID);

                if (!cmmApp.ProcessFiles)
                {
                   return;

                }
                
                cmmApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if ((!cmmApp.AllowProcessing()) && (!demoTest))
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


                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                string dropFolder = MonthlyCARReport.DropFolder(cmmApp);
                string processedFolder = MonthlyCARReport.ProcessedFolder(cmmApp);
                string badFilesFolder = MonthlyCARReport.BadFilesFolder(cmmApp);
                string reportFolder = MonthlyCARReport.ReportFolder(cmmApp);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");

                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                //loop through each file name
                foreach (string fullFileName in fileEntries)
                {
                    CMM.Market cmmMarket = null;

                    //get the file information
                    FileInfo fileInfo = new FileInfo(fullFileName);
                    validFile = true;

                    //build the final bad folder
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    try
                    {

                        if (Functions.FileExists(fileInfo.FullName))
                        {
                            //parse out the name
                            #region
                            //get the filename and convert to CAPS
                            parseFileName = Functions.UpperCase(fileInfo.Name);

                            //get rid of extiension
                            parseFileName = Functions.cmm_replace(parseFileName, ".PDF", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of report name
                            parseFileName = Functions.cmm_replace(parseFileName, "MONTHLY CAR", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of commas
                            parseFileName = Functions.cmm_replace(parseFileName, "VS", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of commas
                            parseFileName = Functions.cmm_replace(parseFileName, ",", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of double spaces
                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);
                            #endregion

                            //split out the file name, to try and get market and book-month
                            string[] splitFileName = Functions.Split(parseFileName, " ");

                            //get the book month
                            string bookMonthName = splitFileName[splitFileName.Length - 2];
                            int bookMonthNumber = Functions.GetMonthNumber(bookMonthName);

                            //get the book year
                            int bookYear = Functions.cmm_cint(splitFileName[splitFileName.Length - 1]);

                            //get the stations
                            string stationCalls1 = splitFileName[0];
                            string stationCalls2 = splitFileName[1];


                            //strip out all the information and try and get the market name
                            #region
                            parseFileName = Functions.cmm_replace(parseFileName, bookMonthName, "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, bookYear.ToString(), "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, stationCalls1, "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            parseFileName = Functions.cmm_replace(parseFileName, stationCalls2, "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //get rid of double spaces
                            parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //should leave us with the market name
                            string marketName = parseFileName;

                            //try and find the market
                            cmmMarket = CMM.Market.Find(marketName);
                            #endregion


                            //Validate filename
                            #region
                            if (cmmMarket.MarketID == 0)
                            {
                                badFileList += fileInfo.Name + " | " + " Invalid Market<br>";
                                validFile = false;
                            }

                            if ((bookMonthNumber == 0) && (validFile))
                            {
                                badFileList += fileInfo.Name + " | " + " Invalid Month<br>";
                                validFile = false;
                            }

                            if ((bookYear == 0) && (validFile))
                            {
                                badFileList += fileInfo.Name + " | " + " Invalid Year<br>";
                                validFile = false;
                            }
                            #endregion

                            if (validFile)
                            {
                                string marketBadFile = ProcessMarketFiles(dropFolder, reportFolder, marketName, cmmMarket, bookMonthNumber, bookYear, nielsenMarketList);

                                if (!string.IsNullOrEmpty(marketBadFile))
                                {
                                    badFileList += fileInfo.Name + " | File Issue";
                                    validFile = false;
                                }
                            }                           
                        }
                    }
                    catch (Exception ex)
                    {
                        badFileList += fileInfo.Name + " | " + ex.Message;
                        validFile = false;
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



            public static string ProcessMarketFiles(string dropFolder, string reportFolder, string marketName, CMM.Market cmmMarket, int bookMonth, int bookYear, CMM.NielsenMarket[] nielsenMarketList)
            {

                string marketFolder = dropFolder + marketName + "\\";

                //delete the folder if it exists
                Functions.RemoveDirectory(marketFolder, true);

                //create the folder
                Functions.DirectoryCreate(marketFolder);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");

                //if we found files
                int filesCopied = 0;
                if (fileEntries.Length > 0)
                {
                    //loop through each file name
                    foreach (string fullFileName in fileEntries)
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fullFileName);

                        try
                        {
                            //get the filename and convert to CAPS
                            string fileName = fileInfo.Name;
                            string parseFileName = Functions.UpperCase(fileInfo.Name);

                            parseFileName = Functions.cmm_replace(parseFileName, ",", "");
                            parseFileName = Functions.cmm_cstr(parseFileName);

                            //see if we can find the market
                            int findLocation = Functions.FindStringLocation(0, parseFileName, marketName);

                            //if we found the file, copy it it to the market folder
                            if (findLocation >= 0)
                            {
                                string copyMarketFolderPath = marketFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, copyMarketFolderPath, true);
                                filesCopied++;
                            }
                        }
                        finally
                        { }
                    }
                }


                //if didn't copy any files, then we are done
                if (filesCopied == 0)
                {
                    //delete the folder if it exists
                    Functions.RemoveDirectory(marketFolder, true);
                    return "";
                }

                //now zip up all the files in that folder
                string monthName = Functions.GetMonthName(bookMonth);

                //build the zip file name
                string reportName = cmmMarket.MarketName + " " + monthName + " " + bookYear.ToString() + " " + " Monthly CAR";
                string zipFileName = reportName + ".zip";
                string zipCompletePathFileName = dropFolder + zipFileName;
                Functions.FileRemove(zipCompletePathFileName);

                //zip up the files
                ZipFile.CreateFromDirectory(marketFolder, zipCompletePathFileName);

                //remove the market folder
                Functions.RemoveDirectory(marketFolder, true);

                //now create the download
                string bookMonthFolder = bookYear + "-" + Functions.cmm_leadingZeros(bookMonth, 2);
                bookMonthFolder += "\\";

                string reportBookMonthYear = reportFolder + bookMonthFolder;
                Functions.DirectoryCreate(reportBookMonthYear);


                //get calendar 
                CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(bookYear, bookMonth);

                //add the reoprt to the database
                CMM.MonthlyCARReport addMonthlyCARReport = new MonthlyCARReport();
                addMonthlyCARReport.MarketID = cmmMarket.MarketID;
                addMonthlyCARReport.ReportName = reportName;
                addMonthlyCARReport.Month = bookMonth;
                addMonthlyCARReport.Year = bookYear;
                addMonthlyCARReport.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                addMonthlyCARReport.Add();

                if (addMonthlyCARReport.MonthlyCARReportID > 0)
                {
                    //get the download log id
                    string downloadFilePath = bookMonthFolder + zipFileName;
                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                    fileDownloadLog.Update("ReportID", addMonthlyCARReport.MonthlyCARReportID);
                    fileDownloadLog.Update("CriticalMassMediaAppID", MonthlyCARReport.CriticalMassMediaAppID);
                    fileDownloadLog.Update("FileName", downloadFilePath);
                    addMonthlyCARReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);
                    
                    //build the full copy name, remove file if it exists, and then copy file, and remove local file
                    string reportFinalFileName = reportBookMonthYear + zipFileName;
                    Functions.FileRemove(reportFinalFileName);
                    Functions.FileCopy(zipCompletePathFileName, reportFinalFileName, true);

                    /**************************************************************/
                    /* Tag The Single File Process */
                    /**************************************************************/
                    #region
                    //mark the single file report 
                    CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                    heartTrendSingleFileReport.Update("BuildReport", true);
                    #endregion


                }
                else
                {
                    return "Can't Zip File";
                }

                    return "";
            }

        }


        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MonthlyCARReport.CriticalMassMediaAppID);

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
