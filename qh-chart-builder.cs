using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class QHChartBuilder
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 21;
        public const int MasterTableID = 310;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int QHChartBuilderID = 0;
        public int MarketID = 0;
        public int Month = 0;
        public int Year = 0;

        public string ReportName = "";
        //dion_Delete     public string FilePath = "";
        //dion_Delete   public bool NewReportEmailSent = false;
        public int PersonnelFileDownloadID = 0;
        public int NielsenCalendarID = 0;
        public bool CurrentReport = false;

        //for Filtering
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public QHChartBuilder() { }
        public QHChartBuilder(int qhChartBuilderID)
        {
            string localFunction = "QHChartBuilder()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-information");
                data.AddParam("@QHChartBuilderID", qhChartBuilderID);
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
            string localFunction = "QHChartBuilder.LoadRecord()";

            try
            {
                this.QHChartBuilderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QHChartBuilderID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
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
        /* ACTIONS */
        /*************************************************************************/
        #region        
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(QHChartBuilder.MasterTableID, fieldName, this.QHChartBuilderID, fieldValue);
        }
        public static string Update(int qhChartBuilderID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            QHChartBuilder record = new QHChartBuilder(qhChartBuilderID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "QHChartBuilder.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                this.QHChartBuilderID = data.NewID();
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
            string localFunction = "QHChartBuilder.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-remove-report");
                data.AddParam("@QHChartBuilderID", this.QHChartBuilderID);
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
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static QHChartBuilder GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            QHChartBuilder[] reportList = CurrentReportList();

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
                QHChartBuilder noFoundReport = new QHChartBuilder();
                return noFoundReport;
            }

        }
        public static QHChartBuilder[] CurrentReportList()
        {
            string localFunction = "QHChartBuilder.CurrentReportList";

            QHChartBuilder[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new QHChartBuilder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new QHChartBuilder();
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
        public static QHChartBuilder[] CurrentReportList(CMM.Personnel personnel)
        {
            QHChartBuilder[] reportList = CurrentReportList();

            if (personnel.IHeartTrendReportAllAccess)
            {
                return reportList;
            }

            CMM.Market[] permissionMarketList = QHChartBuilder.GetPermissionMarketList(personnel);

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                CMM.QHChartBuilder report = reportList[reportCounter];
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
        public static QHChartBuilder[] AllReportList()
        {
            string localFunction = "QHChartBuilder.CurrentReportList";

            QHChartBuilder[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new QHChartBuilder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new QHChartBuilder();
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
            string localFunction = "QHChartBuilder.GetAvailableMarketList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "QHChartBuilder_Process";
                data.AddParam("@Type", "qh-chart-builder-available-market-list");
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
        public static QHChartBuilder[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            QHChartBuilder[] reportList = new QHChartBuilder[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = QHChartBuilder.CurrentReportList(personnel);
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = QHChartBuilder.AllReportList();
                    break;
            }

            Market[] filteredMarketList = GetPermissionMarketList(personnel);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                QHChartBuilder report = reportList[reportCounter];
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
        public static QHChartBuilder FindReport(QHChartBuilder[] reportList, CMM.Market cmmMarket)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                QHChartBuilder report = reportList[counter];
                if (report.MarketID == cmmMarket.MarketID)
                {
                    return report;
                }
            }


            //if we get here, we don't have a report
            QHChartBuilder noReport = new QHChartBuilder();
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static QHChartBuilder[] ValidateReports(QHChartBuilder[] reportList = null)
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
                QHChartBuilder report = reportList[counter];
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


        public static string ParseMarketName(string fileName)
        {
            string marketName = "";

            //split the name out by th edash
            string[] nameArray = Functions.Split(fileName, "-");

            try
            {
                //the first option should be the market
                marketName = nameArray[0];

                //clean up the market name
                marketName = Functions.cmm_cstr(marketName);
            }
            finally
            { }
            return marketName;
        }

        public class ReadFiles
        {            
            public static void ProcessFiles(bool demoTest=false)
            {
                string badFileList = "";
                bool validFile = false;
                string parseFileName = "";
                System.IO.FileInfo fileInfo = null;
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(QHChartBuilder.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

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
                string dropFolder = CMM.QHChartBuilder.DropFolder(cmmApp);
                string reportFolder = CMM.QHChartBuilder.ReportFolder(cmmApp);
                string badFilesFolder = CMM.QHChartBuilder.BadFilesFolder(cmmApp);


                //filter by the Excel Files 
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                foreach (string fileName in fileEntries)
                {
                    //get the file information
                    fileInfo = new System.IO.FileInfo(fileName);
                    validFile = true;
                    string badFilesFinalFolder = badFilesFolder + fileInfo.Name;
                    Market cmmMarket = new Market();

                    //clean up the file name so we can parse out information
                    parseFileName = fileInfo.Name;
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of extension


                    string[] fileNameSplit = Functions.Split(parseFileName, " ");
                    string dateRange = fileNameSplit[fileNameSplit.Length - 1];
                    string[] dateRangeSplit = Functions.Split(dateRange, "-");
                    string finalDate = dateRangeSplit[dateRangeSplit.Length - 1];

                    //get the year
                    int year = Functions.cmm_cint(Functions.cmm_right(finalDate, 2));
                    year = year + 2000;

                    string monthName = Functions.cmm_left(finalDate, (finalDate.Length - 2));
                    int monthNumber = Functions.GetMonthNumber(monthName);
                    
                    string marketName = ParseMarketName(parseFileName);

                    //found the Market (Intrnaet)
                    cmmMarket = Market.Find(marketName);

                    //if we can't find a market, we have a problem
                    if (cmmMarket.MarketID == 0)
                    {
                        badFileList += fileInfo.Name + " | Invalid Market<br>";
                        validFile = false;
                    }

                    if ((year <= 0) && (validFile))
                    {
                        badFileList += fileInfo.Name + " | Invalid Year<br>";
                        validFile = false;
                    }

                    if ((monthNumber <= 0) && (validFile))
                    {
                        badFileList += fileInfo.Name + " | Invalid Month<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {

                        //get some file information so we can get the size of the file
                        long filesize = fileInfo.Length;
                        double fileMegabytes = Functions.ConvertKilobytesToMegabytes(filesize);

                        if (fileMegabytes < 100)
                        {
                            badFileList += fileInfo.Name + " | File Size To Small: " + Functions.cmm_round(fileMegabytes) + "kb<br>";
                            validFile = false;
                        }

                    }
                    if (validFile)
                    {
                        //build the display name
                        string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                        string monthYearComboName = newMonthName + " " + year;
                        string finalReportName = cmmMarket.MarketName + " - QH Chart Builder - " + monthYearComboName;

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);

                        //get calendar
                        CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(year, monthNumber);

                        //build a reference, and then add the information
                        QHChartBuilder qhChartBuilder = new QHChartBuilder();
                        qhChartBuilder.MarketID = cmmMarket.MarketID;
                        qhChartBuilder.ReportName = finalReportName;
                        qhChartBuilder.Month = monthNumber;
                        qhChartBuilder.Year = year;
                        qhChartBuilder.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        qhChartBuilder.Add();

                        if (qhChartBuilder.QHChartBuilderID > 0)
                        {
                            string fileDownloadPath = monthYearFolder + "\\" + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", qhChartBuilder.QHChartBuilderID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.QHChartBuilder.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileDownloadPath);
                            qhChartBuilder.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            //build the final location, copy to  report folder              
                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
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
                            badFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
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


            public static QHChartBuilder[] GetCompletedReports()
            {
                //this will load all the Reports
                string localFunction = "QHChartBuilder.GetCompletedReports";

                QHChartBuilder[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "QHChartBuilder_Process";
                    data.AddParam("@Type", "qh-chart-builder-list-available-to-send-complete");
                    dt = data.GetData(true, localFunction);
                    reportList = new QHChartBuilder[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new QHChartBuilder();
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



        }

        public class Email
        {
            
       

            public static void SendEmails( CMM.Personnel[] personnelList, QHChartBuilder[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList, bool demoTest)
            {

                //if it's a demo stest, just send to me
                if (demoTest)
                {
                    personnelList = new Personnel[1];
                    personnelList[0] = new Personnel(36353);
                }

                //change the app to the Connect side and not the API
                CMM.CriticalMassMediaApp fileApp = new CriticalMassMediaApp(CMM.QHChartBuilder.CriticalMassMediaAppID);

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    //get the user to work with
                    CMM.Personnel personnel = personnelList[counter];

                    //make surse they have a valid email
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        SendPersonnelEmail(fileApp, personnel, reportList);
                    }
                }
            }
            public static void SendPersonnelEmail(CMM.CriticalMassMediaApp cmmApp, Personnel personnel, CMM.QHChartBuilder[] newReportList)
            {
                //track the data sent
                bool sendZipFile = false;
                string personelFolder = "";
                string tempFileFolder = "";
                int numFilesCopied = 0;
                string personnelMarketTracker = "";
                string qhChartBuilderFolder = CMM.Globals.QHChartBuilderServerPath();

                //get a list of all the markets they have access to
                Market[] personnelMarketList = new Market[0]; // CMM.QHChartBuilder.MarketPermissionList(personnel);

                //filter out the reports that are available to them based on Market and Reports Available
                CMM.QHChartBuilder[] availableReportList = FilterOutAvailableReports(newReportList, personnelMarketList);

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
                    CMM.QHChartBuilder report = newReportList[reportCounter];
                    CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(report.PersonnelFileDownloadID);

                    CMM.Market cmmMarket = CMM.Market.Find(personnelMarketList, report.MarketID);

                    string sourceFullPath = fileDownloadLog.FilePath();

                    if (Functions.FileExists(sourceFullPath))
                    {
                        //check if file exists
                        //only do the zip if ther eis more than one file
                        if (sendZipFile)
                        {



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
                CMM.Email email = null;
                if ((numFilesCopied > 0) && (!string.IsNullOrEmpty(personnelMarketTracker)))
                {
                    //build the zip location
                    string zipCompletePathFileName = personelFolder;

                    string zipFileName = "QH_Chart_Builder" + Functions.DateTimeStamp() + ".zip";
                    zipCompletePathFileName += zipFileName;

                    //remove file if it exists
                    Functions.FileRemove(zipCompletePathFileName);

                    //zip up the files
                    ZipFile.CreateFromDirectory(tempFileFolder, zipCompletePathFileName);

                    //get some file information so we can get the size of the file
                    System.IO.FileInfo zipFileInfo = new System.IO.FileInfo(zipCompletePathFileName);
                    long filesize = zipFileInfo.Length;
                    double fileMegabytes = Functions.ConvertKilobytesToMegabytes(filesize) / 1000;
                    int numMegabytes = Functions.cmm_cint(fileMegabytes);

                    //let's build the file download
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = CMM.QHChartBuilder.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);


                    downloadLog.FileName = zipFileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    //build the new email
                    #region
                    email = new CMM.Email(CMM.Email.CONNECT, 293);

                    //make updates to subject and message
                    email.To = personnel.Email;

                    //get the download log
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                    email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download All Market(s) Zip File"));
                    email.Message = Functions.cmm_replace(email.Message, "[FILE_SIZE]", numMegabytes);
                    email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                    email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                    email.CriticalMassMediaAppID = QHChartBuilder.CriticalMassMediaAppID;
                    email.Send();
                    #endregion

                    Functions.RemoveDirectory(tempFileFolder, true);

                }
                else
                {
                    if (!string.IsNullOrEmpty(personnelMarketTracker))
                    {
                        //build the new email
                        #region
                        email = new CMM.Email(CMM.Email.CONNECT, 292);

                        //make updates to subject and message
                        email.To = personnel.Email;

                        //get the download log
                        email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                        email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", personnelMarketTracker);
                        email.Message = Functions.cmm_replace(email.Message, "dev.criticalmassmedia.com/", "");
                        email.CriticalMassMediaAppID = QHChartBuilder.CriticalMassMediaAppID;
                        email.Send();
                        #endregion
                    }
                }

            }

            public static void DION_DELETE_SetReportsAsSent(CMM.QHChartBuilder[] reportList, CMM.Market[] cmmMarketList, CMM.NielsenMarket[] nielsenMarketList)
            {

                //after we have sent out all the reports, then let's mark those reports as sent
                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    QHChartBuilder report = reportList[reportCounter];

                    //dion_delete
                   // CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, report.MarketID);
                   // CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                   // nielsenMarket.Update("QHChartDateSent", "getdate()");
                }


            }


            public static QHChartBuilder[] ListOfReportsToSend(bool demoTest)
            {
                //based on the Nielsent Market SendTime, it will get list of reports it can send
                string localFunction = "QHChartBuilder.ListOfReportsToSend";

                QHChartBuilder[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "QHChartBuilder_Process";
                    if (demoTest)
                    {
                        data.AddParam("@Type", "qh-chart-builder-list-to-send-demo");
                    }
                    else
                    {
                        data.AddParam("@Type", "qh-chart-builder-list-to-send");
                    }
                    dt = data.GetData(true, localFunction);
                    reportList = new QHChartBuilder[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new QHChartBuilder();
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

            public static QHChartBuilder[] FilterOutAvailableReports(QHChartBuilder[] reportList, CMM.Market[] marketList)
            {
                QHChartBuilder[] filteredList = null;
                filteredList = Array.FindAll(reportList, x => x.QHChartBuilderID > 0);

                for (int reportCounter = 0; reportCounter < filteredList.Length; reportCounter++)
                {
                    CMM.QHChartBuilder report = filteredList[reportCounter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        CMM.Market market = marketList[marketCounter];

                        if (report.MarketID == market.MarketID)
                        {
                            report.ValidRecord = true;
                        }
                    }


                }


                //now filter out the markets
                filteredList = Array.FindAll(filteredList, x => x.ValidRecord == true);

                //return the list
                return filteredList;
            }

        }

        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(QHChartBuilder.CriticalMassMediaAppID);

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
            public static QHChartBuilder[] GetAvailableDownloadList(Personnel personnel)
            {
                //get list of reports that can be donwloaded (not permission based)
                QHChartBuilder[] reportList = QHChartBuilder.Connect.GetAvailableDownloadList();

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList();

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

                //now loop through each report and give access only to the ones that are available
                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    QHChartBuilder report = reportList[counter];
                    report.ValidRecord = false;

                }

                //filter out the good reports
                reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                //return the list
                return reportList;
            }
            public static QHChartBuilder[] GetAvailableDownloadList()
            {
                //this gets all the reports that are available for download
                //based on release time and if report has been created
                string localFunction = "QHChartBuilder.GetAvailableDownloadList";

                QHChartBuilder[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "QHChartBuilder_Process";
                    data.AddParam("@Type", "qh-chart-builder-available-download-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new QHChartBuilder[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new QHChartBuilder();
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
                string localFunction = "QHChartBuilder.GetAvailableMarketList";

                Market[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "QHChartBuilder_Process";
                    data.AddParam("@Type", "qh-chart-builder-available-market-list");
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
