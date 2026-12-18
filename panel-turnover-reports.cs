using System;
using System.Data;
using System.IO;
namespace CMM
{
    public class PanelTurnoverReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 253;
        public const int MasterTableID = 613;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int PanelTurnoverReportID = 0;
         public string ReportName = "";
        //dion_Delete public string FilePath = "";
        public int MarketID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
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
        public PanelTurnoverReport() { }
        public PanelTurnoverReport(int panelTurnoverReportID)
        {
            string localFunction = "PanelTurnoverReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-information");
                data.AddParam("@PanelTurnoverReportID", PanelTurnoverReportID);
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
            string localFunction = "PanelTurnoverReport.LoadRecord()";

            try
            {
                this.PanelTurnoverReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PanelTurnoverReportID"));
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
            CMM.Data.UpdateField(PanelTurnoverReport.MasterTableID, fieldName, this.PanelTurnoverReportID, fieldValue);
        }
        public static string Update(int PanelTurnoverReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PanelTurnoverReport record = new PanelTurnoverReport(PanelTurnoverReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "PanelTurnoverReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                this.PanelTurnoverReportID = data.NewID();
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
            string localFunction = "PanelTurnoverReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-remove-report");
                data.AddParam("@PanelTurnoverReportID", this.PanelTurnoverReportID);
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
        public static PanelTurnoverReport GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            PanelTurnoverReport[] reportList = CurrentReportList();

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
                PanelTurnoverReport noFoundReport = new PanelTurnoverReport();
                return noFoundReport;
            }

        }
        public static PanelTurnoverReport[] CurrentReportList()
        {
            string localFunction = "PanelTurnoverReport.CurrentReportList";

            PanelTurnoverReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new PanelTurnoverReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new PanelTurnoverReport();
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
        public static PanelTurnoverReport[] AllReportList()
        {
            string localFunction = "PanelTurnoverReport.CurrentReportList";

            PanelTurnoverReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new PanelTurnoverReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new PanelTurnoverReport();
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
            string localFunction = "PanelTurnoverReport.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "PanelTurnoverReport_Process";
                data.AddParam("@Type", "panel-turnover-report-available-market-list");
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
        public static PanelTurnoverReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            PanelTurnoverReport[] reportList = new PanelTurnoverReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = PanelTurnoverReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = PanelTurnoverReport.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                PanelTurnoverReport report = reportList[reportCounter];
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
        public static PanelTurnoverReport FindReport(PanelTurnoverReport[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                PanelTurnoverReport report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }



            //if we get here, we don't have a report
            PanelTurnoverReport noReport = new PanelTurnoverReport();
            return noReport;
        }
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
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static PanelTurnoverReport[] ValidateReports(PanelTurnoverReport[] reportList = null)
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
                PanelTurnoverReport report = reportList[counter];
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
        #endregion
        /*************************************************************************/



        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(PanelTurnoverReport.CriticalMassMediaAppID);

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
        public class ReadFiles
        {
            public static void ProcessFiles()
            {
                //create and badFileList tracker variables
                string badFileList = "";
                string badFilesFinalFolder = "";
                bool validFile = false;
                string parseFileName = "";
                System.IO.FileInfo fileInfo = null;
                CMM.NielsenMarket[] nielsenMarketList = null;

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(PanelTurnoverReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                if (!cmmApp.ProcessFiles)
                {
                   return;
                }

                //check the folder first and see if there are files there.
                //only if there is do we want to continue
                #region
                string dropFolder = PanelTurnoverReport.DropFolder(cmmApp);
                string badFilesFolder = PanelTurnoverReport.BadFilesFolder(cmmApp);
                string reportFolder = PanelTurnoverReport.ReportFolder(cmmApp);

                string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");
                if (fileEntries.Length == 0)
                {
                    return;
                }
                #endregion

                //otherwise let's see if we want to run it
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


                if (fileEntries.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                //filter by the XLSX files
                foreach (string fileName in fileEntries)
                {
                    int year = 0;
                    string marketName = "";
                    int monthNum = 0;
                    string[] fileNameSplit = null;
                    CMM.Market cmmMarket = null;
                    string newMonthName = "";
                    string reportName = "";

                    //get the file information
                    fileInfo = new System.IO.FileInfo(fileName);
                    validFile = true;
                    badFilesFinalFolder = badFilesFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    parseFileName = Functions.UpperCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, "PANEL TURNOVER AND CONTINUITY_", ""); //get rid of the report type
                    parseFileName = Functions.cmm_cstr(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, ".XLSX", ""); //get rid of the  extension
                    parseFileName = Functions.cmm_cstr(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, ".XLSM", ""); //get rid of the  extension
                    parseFileName = Functions.cmm_cstr(parseFileName);

                    //parse out the information
                    fileNameSplit = Functions.Split(parseFileName, "_");

                    if (fileNameSplit.Length != 3)
                    {
                        badFileList += fileInfo.Name + " | Bad File Naming<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {
                        //parse out name and get information
                        #region
                        string monthYear = fileNameSplit[0];

                        //get the year
                        int tempYear = Functions.cmm_cint(Functions.cmm_right(monthYear, 2));
                        year = 2000 + tempYear;

                        //get the month number
                        monthYear = Functions.cmm_replace(monthYear, tempYear.ToString(), "");
                        monthNum = Functions.GetMonthNumber(monthYear);

                        //get the market name
                        marketName = fileNameSplit[2];
                        cmmMarket = CMM.Market.Find(marketName);

                        #endregion

                        if (cmmMarket.MarketID == 0)
                        {
                            badFileList += fileInfo.Name + " | Bad Market<br>";
                            validFile = false;
                        }

                        if ((validFile) && (year == 0))
                        {
                            badFileList += fileInfo.Name + " | Bad Year<br>";
                            validFile = false;
                        }

                        if ((validFile) && (monthNum == 0))
                        {
                            badFileList += fileInfo.Name + " | Bad Month<br>";
                            validFile = false;
                        }

                        if (validFile)
                        {
                            //rebuild report name
                            newMonthName = CMM.Functions.GetMonthName(monthNum);
                            reportName = newMonthName + " " + year + " " + cmmMarket.MarketName + " Panel Turnover Continuity Report";

                            //create the month/year folder name
                            string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNum, 2) + "\\";
                            string reportMonthYearFolder = reportFolder + monthYearFolder;
                            Functions.DirectoryCreate(reportMonthYearFolder);

                            //final report folder
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;

                            //Add the record
                            PanelTurnoverReport addRecord = new PanelTurnoverReport();
                            addRecord.MarketID = cmmMarket.MarketID;
                            addRecord.Year = year;
                            addRecord.Month = monthNum;
                            addRecord.ReportName = reportName;
                            addRecord.Add();

                            if (addRecord.PanelTurnoverReportID > 0)
                            {
                                string fileDownloadPath = monthYearFolder + fileInfo.Name;
                                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                fileDownloadLog.Update("ReportID", addRecord.PanelTurnoverReportID);
                                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.PanelTurnoverReport.CriticalMassMediaAppID);
                                fileDownloadLog.Update("FileName", fileDownloadPath);
                                addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                //now move the bad file to the folder
                                Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, true);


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
                                badFileList += fileInfo.Name + " | No Download ID<br>";
                                validFile = false;
                            }

                        }
                    }

                    /********************************************************/
                    //if it's a bad file, then move to bad folder
                    /********************************************************/
                    if (!validFile)
                    {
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
                return;
            }

        }

    }
}
