using CMM.TallyService;

using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class ToFromReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 269;
        public const int MasterTableID = 637;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int ToFromReportID = 0;
        public string ReportName = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int Day = 0;
        public int Week = 0;
        public int NielsenCalendarID = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public string DemoDaypartCombo = "";

        public bool ValidRecord = false;
        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public ToFromReport() { }
        public ToFromReport(int ToFromReportID)
        {
            string localFunction = "ToFromReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-information");
                data.AddParam("@ToFromReportID", ToFromReportID);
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
        public static ToFromReport ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "ToFromReport.ReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.ToFromReport report = new ToFromReport();

            try
            {

                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-by-filedownloadid");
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
            string localFunction = "ToFromReport.LoadRecord()";

            try
            {
                this.ToFromReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ToFromReportID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.DemoDaypartCombo = DatabaseConnect.DataRowField(row, "DemoDaypartCombo");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Day = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Day"));
                this.Week = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Week"));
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
        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ToFromReport.MasterTableID, fieldName, this.ToFromReportID, fieldValue);
        }
        public static string Update(int ToFromReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ToFromReport record = new ToFromReport(ToFromReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "ToFromReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Day", this.Day);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@DemoDaypartCombo", this.DemoDaypartCombo);
                this.ToFromReportID = data.NewID();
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
            string localFunction = "ToFromReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-remove-report");
                data.AddParam("@ToFromReportID", this.ToFromReportID);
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
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region
        public static ToFromReport GetCurrentReportByStation(int cmmStationID)
        {
            ToFromReport[] reportList = CurrentReportList();

            //filter out data
            reportList = Array.FindAll(reportList, x => x.StationID == cmmStationID);

            if (reportList.Length > 0)
            {
                return reportList[0];
            }
            else
            {
                ToFromReport noFoundReport = new ToFromReport();
                return noFoundReport;
            }

        }
        public static ToFromReport[] CurrentReportList()
        {
            //this gets the most recent 300 
            string localFunction = "ToFromReport.CurrentReportList";

            ToFromReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new ToFromReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new ToFromReport();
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
        public static ToFromReport[] AllReportList()
        {
            string localFunction = "ToFromReport.CurrentReportList";

            ToFromReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new ToFromReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new ToFromReport();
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
        public static Station[] GetAvailableStationList()
        {
            //this gets all the available markets that currently have a report
            string localFunction = "ToFromReport.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ToFromReport_Process";
                data.AddParam("@Type", "to-from-report-available-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static ToFromReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID)
        {
            ToFromReport[] reportList = new ToFromReport[0];
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ToFromReport.CriticalMassMediaAppID);

            switch (viewType)
            {
                case 1: //Current
                    reportList = ToFromReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = ToFromReport.AllReportList();
                    break;
            }

            Station[] filteredStationList = GetPermissionStationList(personnel, cmmApp);

            //now loop through each report and give access only to the ones that are available
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                ToFromReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < filteredStationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = filteredStationList[stationCounter];

                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;

                        if (marketID > 0)
                        {
                            if (cmmStation.MarketID != marketID)
                            {
                                report.ValidRecord = false;
                            }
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

        public static ToFromReport[] FilterReportListByMarket(ToFromReport[] reportList, int cmmMarketID, int nielsenMarketID, CMM.Station[] cmmStationList = null)
        {
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            bool isFullBook = NielsenCalendar.IsFullBook();

            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                ToFromReport report = reportList[counter];
                report.ValidRecord = false;

                CMM.Station findStation = CMM.Station.FindStation(cmmStationList, report.StationID);

                if (findStation.MarketID == cmmMarketID)
                {
                    report.ValidRecord = true;
                }

                if (report.ValidRecord)
                {
                    bool allowAccess = nielsenMarket.AllowMarketRelease(isFullBook, report.CurrentReport, true);
                    if (!allowAccess)
                    {
                        report.ValidRecord = false;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            reportList = ValidateReports(reportList);

            return reportList;
        }

        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Station[] GetPermissionStationList(CMM.Personnel personnel, CMM.CriticalMassMediaApp cmmApp)
        {
            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(productStationList, personnel, personnel.ToFromReportAllAccess, cmmApp);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList = null)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);

            if (productStationList == null)
            {
                 productStationList = GetAvailableStationList();
            }
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(productStationList, personnel, personnel.ToFromReportAllAccess, cmmApp);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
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
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook)
        {
            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, true);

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

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static ToFromReport[] ValidateReports(ToFromReport[] reportList = null)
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

            //get reference
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

            //loop through each record and validate
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                ToFromReport report = reportList[counter];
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
                    //report.Remove();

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
            public static void ProcessFiles(bool demoTest = false)
            {

                //tracker for bad files
                string badFileList = "";
                FileInfo fileInfo = null;
                string[] fileEntries = null;
                bool validFile = false;


                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ToFromReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                if (!demoTest)
                {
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
                }
                #endregion

                //get a list of all the folders
                string rawData_SkunksFolder = CMM.ToFromReport.SkunksFolder(cmmApp);
                string dropFolder = CMM.ToFromReport.DropFolder(cmmApp);
                string reportFolder = CMM.ToFromReport.ReportFolder(cmmApp);
                string processedFolder = CMM.ToFromReport.ProcessedFolder(cmmApp);
                string badFilesFolder = CMM.ToFromReport.BadFilesFolder(cmmApp);


                /******************************************************************/
                /* Let's see if there are any files to process */
                /******************************************************************/

                //get file list
                fileEntries = Directory.GetFiles(dropFolder, "*.xlsm");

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
                    int year = 0;
                    int monthNumber = 0;
                    int day = 0;
                    string stationName = "";
                    CMM.Station cmmStation = new Station();
                    string reportStartDate = "";
                    string reportEndDate = "";
                    string[] dateSplitArray = null;
                    string reportDateCombo = "";
                    string reportName = "";
                    string monthYearFolder = "";
                    string reportMonthYearFolder = "";
                    string reportFolderFilePath = "";
                    string processFolderFilePath = "";
                    string fileDownloadPath = "";
                    FileDownloadLog fileDownloadLog = null;
                    string localBadFileList = "";

                    //clean up the file name so we can parse out information
                    string parseFileName = Functions.LowerCase(fileInfo.Name);

                    parseFileName = Functions.cmm_replace(parseFileName, "2from-", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, "2from ", ""); //get rid of that
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of the .xlsx extension

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, "_");

                    //needs to have length of 2
                    if (fileNameSplit.Length != 2)
                    {
                        localBadFileList += fileInfo.Name + " | Bad naming structure<br>";
                        validFile = false;
                    }

                    if (validFile)
                    {
                        /**************************/
                        /* parse out the information */
                        /**************************/
                        #region
                        //get the market information
                        stationName = fileNameSplit[0];
                        cmmStation = CMM.Station.FindStationExact_V2(stationName);

                        //get month information
                        dateSplitArray = Functions.Split(fileNameSplit[1], "-");

                        if (dateSplitArray.Length != 2)
                        {
                            localBadFileList += fileInfo.Name + " | Bad naming structure<br>";
                            validFile = false;
                        }
                        else
                        {
                            //let's get the dates from the file names
                            reportStartDate = dateSplitArray[0];
                            reportEndDate = dateSplitArray[1];

                            //if 2025 version need to add the year
                            #region
                            if (reportStartDate.Length == 5)
                            {
                                reportStartDate += ".25";
                            }

                            if (reportEndDate.Length == 5)
                            {
                                reportEndDate += ".25";
                            }
                            #endregion

                            reportStartDate = CMM.Functions.cmm_date(reportStartDate);
                            reportEndDate = CMM.Functions.cmm_date(reportEndDate);

                            monthNumber = Functions.GetMonthNumber(reportEndDate);
                            year = Functions.GetYear(reportEndDate);
                            day = Functions.GetDayOfMonth(reportEndDate);
                        }

                        #endregion


                        /**************************/
                        /* validate the file*/
                        /**************************/
                        #region
                        //make sure there is a valid market
                        if (cmmStation.StationID == 0)
                        {
                            localBadFileList += fileInfo.Name + " | Can't find Station - " + Functions.UpperCase(stationName) + "<br>";
                            validFile = false;
                        }


                        //make sure there is a valid month
                        if ((monthNumber == 0) && (validFile))
                        {
                            localBadFileList += fileInfo.Name + " | Can't find Month<br>";
                            validFile = false;
                        }

                        //make sure there is a valid month
                        if ((year < 2025) && (validFile))
                        {
                            localBadFileList += fileInfo.Name + " | Bad Year<br>";
                            validFile = false;
                        }
                        #endregion

                        /********************************************************/
                        //if it's still valid, let's keep trying 
                        /********************************************************/
                        if (validFile)
                        {
                            //build report name (display purposes)
                            reportDateCombo = reportStartDate + "-" + reportEndDate;
                            reportName = cmmStation.StationName + " - 2From Report - " + reportDateCombo;

                            //create the month/year folder name
                            monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                            reportMonthYearFolder = reportFolder + monthYearFolder;
                            Functions.DirectoryCreate(reportMonthYearFolder);

                            //build the final location, copy to  report/and processed folders
                            #region
                            reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                            processFolderFilePath = processedFolder + fileInfo.Name;
                            #endregion

                            //Add the record
                            ToFromReport addRecord = new ToFromReport();
                            addRecord.StationID = cmmStation.StationID;
                            addRecord.Year = year;
                            addRecord.Month = monthNumber;
                            addRecord.Day = day;
                            addRecord.ReportName = reportName;
                            addRecord.Add();

                            if (addRecord.ToFromReportID > 0)
                            {
                                //add download log
                                fileDownloadPath = monthYearFolder + fileInfo.Name;
                                fileDownloadLog = FileDownloadLog.Add(0);
                                fileDownloadLog.Update("ReportID", addRecord.ToFromReportID);
                                fileDownloadLog.Update("CriticalMassMediaAppID", ToFromReport.CriticalMassMediaAppID);
                                fileDownloadLog.Update("FileName", fileDownloadPath);
                                addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);
                                
                                //copy the file to the server (don't remove)
                                Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, false);

                                //now - copy to the processed folder and remove the local
                                Functions.FileCopy(fileInfo.FullName, processFolderFilePath, true);

                            }
                            else
                            {
                                localBadFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
                                validFile = false;
                            }
                        }
                    }


                    /********************************************************/
                    //if it's a bad file, then let's try the new way
                    /********************************************************/
                    #region
                    if (!validFile)
                    {
                        string validFileMessage = ProcessFilesNewVersion(cmmApp, fileInfo.FullName, demoTest);
                        if (string.IsNullOrEmpty(validFileMessage))
                        {
                            validFile = true;
                        }
                        else
                        {
                            badFileList += validFileMessage;
                        }
                    }

                    #endregion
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
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        public static string ProcessFilesNewVersion(CMM.CriticalMassMediaApp cmmApp, string fullFileName, bool demoTesting)
        {

            //get a list of all the folders
            string rawData_SkunksFolder = CMM.ToFromReport.SkunksFolder(cmmApp);
            string dropFolder = CMM.ToFromReport.DropFolder(cmmApp);
            string reportFolder = CMM.ToFromReport.ReportFolder(cmmApp);
            string processedFolder = CMM.ToFromReport.ProcessedFolder(cmmApp);
            string badFilesFolder = CMM.ToFromReport.BadFilesFolder(cmmApp);


            //get the file information
            FileInfo fileInfo = new FileInfo(fullFileName);
            string fileName = fileInfo.Name;
            string finalBadFile = badFilesFolder + fileInfo.Name;
            string finalProcessedFile = processedFolder + fileInfo.Name;
            string copyBadFileFullFilePath = badFilesFolder + fileInfo.Name;
            bool validFile = true;
            int year = 0;
            int monthNumber = 0;
            int day = 0;
            string stationName = "";
            CMM.Station cmmStation = new Station();
            string reportStartDate = "";
            string reportEndDate = "";
            string[] dateSplitArray = null;
            string reportDateCombo = "";
            string reportName = "";
            string monthYearFolder = "";
            string reportMonthYearFolder = "";
            string reportFolderFilePath = "";
            string processFolderFilePath = "";
            string fileDownloadPath = "";
            FileDownloadLog fileDownloadLog = null;
            string badFileList = "";
            CMM.NielsenCalendar nielsenCalendar = null;

            //clean up the file name so we can parse out information
            string parseFileName = Functions.LowerCase(fileInfo.Name);

            parseFileName = Functions.cmm_replace(parseFileName, "2from-", ""); //get rid of that
            parseFileName = Functions.cmm_replace(parseFileName, "2from ", ""); //get rid of that
            parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of the .xlsx extension

            //parse out the information
            string[] fileNameSplit = Functions.Split(parseFileName, " ");

            //needs to have length of 6
            if ((fileNameSplit.Length == 6) || (fileNameSplit.Length == 9) || (fileNameSplit.Length == 8))
            {
                //allgood
            }
            else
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
                string marketName = fileNameSplit[0];
                stationName = fileNameSplit[1];
                cmmStation = CMM.Station.FindStationExact_V2(stationName);

                if (cmmStation.StationID == 0)
                {
                    badFileList += fileInfo.Name + " | Bad naming structure - No Station Found<br>";
                    validFile = false;
                }

                //get month information
                dateSplitArray = Functions.Split(fileNameSplit[5], "-");

                if (dateSplitArray.Length != 2)
                {
                    badFileList += fileInfo.Name + " | Bad naming structure - Bad Date<br>";
                    validFile = false;
                }
                else
                {
                    //let's get the dates from the file names
                    reportStartDate = dateSplitArray[0];
                    reportEndDate = dateSplitArray[1];

                    reportStartDate = Functions.cmm_date(reportStartDate);
                    reportEndDate = Functions.cmm_date(reportEndDate);

                    nielsenCalendar = CMM.NielsenCalendar.GetNielsenCalendarByWeekEndDate(reportEndDate);
                    if (nielsenCalendar.NielsenCalendarID == 0)
                    {
                        badFileList += fileInfo.Name + " | Bad naming structure - Bad Nielsen Calendar<br>";
                        validFile = false;
                    }                   
                }

                #endregion

                /********************************************************/
                //if it's still valid, let's keep trying 
                /********************************************************/
                if (validFile)
                {
                    //build report name (display purposes)
                    reportDateCombo = reportStartDate + "-" + reportEndDate;
                    reportName = cmmStation.StationName + " - 2From Report - " + reportDateCombo;
                    string dayPartDemoCombo = "N/A";

                    if (fileNameSplit.Length==9)
                    {
                        string demoName = Functions.UpperCase(fileNameSplit[6]) + fileNameSplit[7];
                        string dayPart = Functions.UpperCase(fileNameSplit[8]);

                        reportName = cmmStation.StationName + " - 2From Report - " + reportDateCombo + " " + demoName + " " + dayPart;
                        dayPartDemoCombo = demoName + "-" + dayPart;
                    }

                    if (fileNameSplit.Length == 8)
                    {
                        string demoName = Functions.UpperCase(fileNameSplit[6]) + fileNameSplit[7];
                        string dayPart = "MF 6A-7P";

                        reportName = cmmStation.StationName + " - 2From Report - " + reportDateCombo + " " + demoName + " " + dayPart;
                        dayPartDemoCombo = demoName + "-" + dayPart;
                    }
                    //create the month/year folder name
                    year = nielsenCalendar.BookYear;
                    monthNumber = nielsenCalendar.BookMonth;
                    int weekNumber = nielsenCalendar.BookWeek;
                    monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "WK" + weekNumber + "\\";
                    reportMonthYearFolder = reportFolder + monthYearFolder;
                    Functions.DirectoryCreate(reportMonthYearFolder);

                    //build the final location, copy to  report/and processed folders
                    #region
                    reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                    processFolderFilePath = processedFolder + fileInfo.Name;
                    #endregion

                    //Add the record
                    ToFromReport addRecord = new ToFromReport();
                    addRecord.StationID = cmmStation.StationID;
                    addRecord.Year = year;
                    addRecord.Month = monthNumber;
                    addRecord.Week = weekNumber;
                    addRecord.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                    addRecord.ReportName = reportName;
                    addRecord.DemoDaypartCombo = dayPartDemoCombo;
                    addRecord.Add();

                    if (addRecord.ToFromReportID > 0)
                    {
                        //add download log
                        fileDownloadPath = monthYearFolder + fileInfo.Name;
                        fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", addRecord.ToFromReportID);
                        fileDownloadLog.Update("CriticalMassMediaAppID", ToFromReport.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", fileDownloadPath);
                        addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                        //copy the file to the server (don't remove)
                        Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, false);

                        //now - copy to the processed folder and remove the local
                        Functions.FileCopy(fileInfo.FullName, processFolderFilePath, true);

                    }
                    else
                    {
                        badFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
                        validFile = false;
                    }
                }
            }

            return badFileList;
        }

        /********************************************************************************************/
        /********************************************************************************************/
        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ToFromReport.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.ToFromReportAccess, personnel.ToFromReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }


        }
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
        /*++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++*/
    }
}
