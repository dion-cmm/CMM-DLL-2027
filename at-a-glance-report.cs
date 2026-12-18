


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class AtAGlanceReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 261;
        public const int MasterTableID = 621;
        /*************************************************************************/


        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int AtAGlanceReportID = 0;
        public string ReportName = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;
        public bool CurrentReport = false;


        //dionx public string FilePath = "";

        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/


        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public AtAGlanceReport() { }
        public AtAGlanceReport(int atAGlanceReportID)
        {
            string localFunction = "AtAGlanceReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "at-a-glance-report-information");
                data.AddParam("@atAGlanceReportID", atAGlanceReportID);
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
            string localFunction = "AtAGlanceReport.LoadRecord()";

            try
            {
                this.AtAGlanceReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AtAGlanceReportID"));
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
            CMM.Data.UpdateField(AtAGlanceReport.MasterTableID, fieldName, this.AtAGlanceReportID, fieldValue);
        }
        public static string Update(int atAGlanceReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AtAGlanceReport record = new AtAGlanceReport(atAGlanceReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "AtAGlanceReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "at-a-glance-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                  data.AddParam("@Month", this.Month);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.AtAGlanceReportID = data.NewID();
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
            string localFunction = "AtAGlanceReport_Process.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "aqh-growth-chart-remove-report");
                data.AddParam("@AtAGlanceReportID", this.AtAGlanceReportID);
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
        public static AtAGlanceReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            AtAGlanceReport[] reportList = CurrentReportList();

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
                AtAGlanceReport noFoundReport = new AtAGlanceReport();
                return noFoundReport;
            }

        }

        public static AtAGlanceReport[] CurrentReportList(int nielsenCalendarID)
        {
            AtAGlanceReport[] reportList = CurrentReportList();
            reportList = Array.FindAll(reportList, x => x.NielsenCalendarID == nielsenCalendarID);
            return reportList;

        }
        public static AtAGlanceReport[] CurrentReportList()
        {
            string localFunction = "AtAGlanceReport.CurrentReportList";

            AtAGlanceReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "at-a-glance-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new AtAGlanceReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AtAGlanceReport();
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

        public static AtAGlanceReport[] CurrentReportList(CMM.Personnel personnel)
        {
            AtAGlanceReport[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = AtAGlanceReport.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.AtAGlanceReport report = reportList[reportCounter];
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
        public static AtAGlanceReport[] AllReportList()
        {
            string localFunction = "AtAGlanceReport.CurrentReportList";

            AtAGlanceReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "at-a-glance-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new AtAGlanceReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AtAGlanceReport();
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
            string localFunction = "AtAGlanceReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AtAGlanceReport_Process";
                data.AddParam("@Type", "at-a-glance-report-available-market-list");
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
        public static AtAGlanceReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            AtAGlanceReport[] reportList = new AtAGlanceReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = AtAGlanceReport.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = AtAGlanceReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                AtAGlanceReport report = reportList[reportCounter];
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
        public static AtAGlanceReport FindReport(AtAGlanceReport[] reportList, CMM.Market cmmMarket)
        {
        
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                AtAGlanceReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            AtAGlanceReport noReport = new AtAGlanceReport();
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
        #endregion
        /*************************************************************************/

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
        /* FOLDERS */
        /*************************************************************************/
        public static string DropFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CMM.CriticalMassMediaApp(AtAGlanceReport.CriticalMassMediaAppID);
            }

            string folder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);
            return folder;
        }
        public static string BadFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            string folder = DropFilesFolder(cmmApp);
            folder += "_BadFiles/";
            Functions.DirectoryCreate(folder);


            return folder;
        }
        public static string ProcessedFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            string folder = DropFilesFolder(cmmApp);
            folder += "_Processed/";
            Functions.DirectoryCreate(folder);
            
            return folder;
        }
        public static string ReportFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CMM.CriticalMassMediaApp(AtAGlanceReport.CriticalMassMediaAppID);
            }
            string folder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);
            
            return folder;
        }
        /*************************************************************************/


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static AtAGlanceReport[] ValidateReports(AtAGlanceReport[] reportList = null)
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
                AtAGlanceReport report = reportList[counter];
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





        public class ReadFiles
        {
            //single files: April 2025 San Diego Persons 18-34 At-A-Glance Ranker.pdf

            public static void ProcessFiles(bool demoTest = false)
            {
                //create a variable that we will use to add these to the database
                CMM.AtAGlanceReport addAtAGlanceReport = new AtAGlanceReport();
                CMM.NielsenMarket[] nielsenMarketList = null;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AtAGlanceReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                //if we dont' want to process the files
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

                //create and errorMessage tracker variables
                string errorMessage = "";

                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                string dropFolder = AtAGlanceReport.DropFilesFolder(cmmApp);
                string processedFolder = AtAGlanceReport.ProcessedFilesFolder(cmmApp);
                string badFilesFolder = AtAGlanceReport.BadFilesFolder(cmmApp);
                string reportFolder = AtAGlanceReport.ReportFilesFolder(cmmApp);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");

                //if we have files, then load the nielsen market list
                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                //if we found files
                if (fileEntries.Length > 0)
                {
                    //loop through each file name
                    foreach (string fullFileName in fileEntries)
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fullFileName);

                        try
                        {

                            if (Functions.FileExists(fileInfo.FullName))
                            {

                                //get the filename and convert to CAPS
                                string fileName = fileInfo.Name;
                                string upperFileName = Functions.UpperCase(fileInfo.Name);

                                //get rid of extiension
                                upperFileName = Functions.cmm_replace(upperFileName, ".PDF", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                //get rid of report name
                                upperFileName = Functions.cmm_replace(upperFileName, "AT-A-GLANCE RANKER", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);


                                //get rid of the demos
                                upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 18-34", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 18-49", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 25-54", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 35-64", "");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                //get rid of commas
                                upperFileName = Functions.cmm_replace(upperFileName, ",", "");

                                //get rid of double spaces
                                upperFileName = Functions.cmm_replace(upperFileName, "  ", " ");

                                //split out the file name, to try and get market and book-month
                                string[] splitFileName = Functions.Split(upperFileName, " ");

                                string bookMonthName = splitFileName[0];
                                int bookYear = Functions.cmm_cint(splitFileName[1]);

                                //strip out book and year
                                upperFileName = Functions.cmm_replace(upperFileName, bookMonthName, "");
                                upperFileName = Functions.cmm_replace(upperFileName, bookYear.ToString(), "");

                                //get rid of double spaces
                                upperFileName = Functions.cmm_replace(upperFileName, "  ", " ");
                                upperFileName = Functions.cmm_cstr(upperFileName);

                                //should leave us with the market name
                                string marketName = upperFileName;
                                int bookMonthNumber = Functions.GetMonthNumber(bookMonthName);

                                //try and find the market
                                CMM.Market cmmMarket = CMM.Market.Find(marketName);

                                //if we have a mraket
                                if ((cmmMarket.MarketID > 0) && (bookMonthNumber > 0) && (bookYear > 2000))
                                {
                                    ProcessMarketFiles(dropFolder, reportFolder, processedFolder, marketName, cmmMarket, bookMonthNumber, bookYear);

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
                                    errorMessage += "<br>" + fileInfo.Name + ": Market name not found";
                                    string badFinalFolder = badFilesFolder + fileInfo.Name;

                                    //copy file
                                    Functions.FileCopy(fileInfo.FullName, badFinalFolder,true);
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            errorMessage += "<br>" + fileInfo.Name + ": " + ex.Message;

                            string badFinalFolder = badFilesFolder + fileInfo.Name;

                            //copy file
                            Functions.FileCopy(fileInfo.FullName, badFinalFolder,true);

                        }
                    }
                }


                //if there was a file error, then send the email
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    #region
                    string reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = cmmApp.BadFilesEmailRequestID;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", errorMessage);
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


            public static void ProcessMarketFiles(string dropFolder, string reportFolder, string processedFolder, string marketName, CMM.Market cmmMarket, int bookMonth, int bookYear)
            {

                string marketFolder = dropFolder + marketName + "\\";
                Functions.DirectoryCreate(marketFolder);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");

                //if we found files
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
                            string upperFileName = Functions.UpperCase(fileInfo.Name);

                            //get rid of extiension
                            upperFileName = Functions.cmm_replace(upperFileName, ".PDF", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            //get rid of report name
                            upperFileName = Functions.cmm_replace(upperFileName, "AT-A-GLANCE RANKER", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            //get rid of the demos
                            upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 18-34", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 18-49", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 25-54", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            upperFileName = Functions.cmm_replace(upperFileName, "PERSONS 35-64", "");
                            upperFileName = Functions.cmm_cstr(upperFileName);

                            //get rid of commas
                            upperFileName = Functions.cmm_replace(upperFileName, ",", "");

                            //get rid of double spaces
                            upperFileName = Functions.cmm_replace(upperFileName, "  ", " ");

                            //split out the file name, to try and get market and book-month
                            string[] splitFileName = Functions.Split(upperFileName, " ");

                            string bookMonthName = splitFileName[0];
                            string stripBookYear = splitFileName[1];

                            //strip out book and year
                            upperFileName = Functions.cmm_replace(upperFileName, bookMonthName, "");
                            upperFileName = Functions.cmm_replace(upperFileName, stripBookYear, "");

                            //get rid of double spaces
                            upperFileName = Functions.cmm_replace(upperFileName, "  ", " ");
                            upperFileName = Functions.cmm_cstr(upperFileName);


                            //should leave us with the market name
                            string fileMarketName = upperFileName; ;

                            //see if we found a file that matches the market
                            if (fileMarketName == marketName)
                            {
                                string copyMarketFolderPath = marketFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, copyMarketFolderPath, false);

                                string processedFolderFullPath = processedFolder + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, processedFolderFullPath, true);
                            }
                        }
                        finally
                        { }
                    }
                }

                //now zip up all the files in that folder

                string monthName = Functions.GetMonthName(bookMonth);

                //build the zip file name
                string reportName = monthName + " " + bookYear.ToString() + " " + cmmMarket.MarketName + " At-A-Glance Ranker";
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

                //build the full copy name, remove file if it exists, and then copy file, and remove local file
                string reportFinalFileName = reportBookMonthYear + zipFileName;
                Functions.FileRemove(reportFinalFileName);
                Functions.FileCopy(zipCompletePathFileName, reportFinalFileName, true);

                //get calendar
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(bookYear, bookMonth);

                //add the reoprt to the database
                CMM.AtAGlanceReport addAtAGlanceReport = new AtAGlanceReport();
                addAtAGlanceReport.MarketID = cmmMarket.MarketID;
                addAtAGlanceReport.ReportName = reportName;
                addAtAGlanceReport.Month = bookMonth;
                addAtAGlanceReport.Year = bookYear;
                addAtAGlanceReport.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                addAtAGlanceReport.Add();

                //get the download log id
                string fileDownloadPath = bookMonthFolder + zipFileName;
                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                fileDownloadLog.Update("ReportID", addAtAGlanceReport.AtAGlanceReportID);
                fileDownloadLog.Update("CriticalMassMediaAppID", AtAGlanceReport.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileDownloadPath);
                addAtAGlanceReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);
            }
        }


        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AtAGlanceReport.CriticalMassMediaAppID);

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
