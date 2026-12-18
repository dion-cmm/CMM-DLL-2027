


using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class EarlyWarningReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 259;
        public const int MasterTableID = 619;
        /*************************************************************************/

        #region
        public int EarlyWarningReportID = 0;
        public string ReportName = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int NielsenCalendarID = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        //dion_delete public bool ReportAvailable = false;
        //dion_delete FilePath

        //non-db
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        #region
        public EarlyWarningReport() { }
        public EarlyWarningReport(int earlyWarningReportID)
        {
            string localFunction = "EarlyWarningReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-information");
                data.AddParam("@EarlyWarningReportID", earlyWarningReportID);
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
            string localFunction = "EarlyWarningReport.LoadRecord()";

            try
            {
                this.EarlyWarningReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EarlyWarningReportID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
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
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EarlyWarningReport.MasterTableID, fieldName, this.EarlyWarningReportID, fieldValue);
        }
        public static string Update(int EarlyWarningReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EarlyWarningReport record = new EarlyWarningReport(EarlyWarningReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "EarlyWarningReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                this.EarlyWarningReportID = data.NewID();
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
            string localFunction = "EarlyWarningReport.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-remove-report");
                data.AddParam("@EarlyWarningReportID", this.EarlyWarningReportID);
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
        public static EarlyWarningReport[] GetCurrentReportByMarket(int cmmMarketID, int bookMonth, int bookYear)
        {
            EarlyWarningReport[] reportList = CurrentReportList();
            CMM.Station[] stationList = CMM.Market.StationList(cmmMarketID);
            //filter out data
            reportList = Array.FindAll(reportList, x => x.Month == bookMonth);
            reportList = Array.FindAll(reportList, x => x.Year == bookYear);


            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                EarlyWarningReport report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    if (report.StationID == cmmStation.StationID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            if (reportList.Length > 0)
            {
                return reportList;
            }
            else
            {
                EarlyWarningReport[] noFoundReport = new EarlyWarningReport[0];
                return noFoundReport;
            }

        }

        public static EarlyWarningReport[] CurrentReportList()
        {
            string localFunction = "EarlyWarningReport.CurrentReportList";

            EarlyWarningReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new EarlyWarningReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new EarlyWarningReport();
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
        public static EarlyWarningReport[] AllReportList()
        {
            //this gets all the reports that are available for download
            //based on release time and if report has been created
            string localFunction = "EarlyWarningReport.AllReportList";

            EarlyWarningReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new EarlyWarningReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new EarlyWarningReport();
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
            //this gets all the available stations that currently have a report
            string localFunction = "EarlyWarningReport.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "EarlyWarningReport_Process";
                data.AddParam("@Type", "early-warning-report-available-station-list");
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
        public static EarlyWarningReport[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID, int formatID)
        {
            EarlyWarningReport[] reportList = new EarlyWarningReport[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = EarlyWarningReport.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = EarlyWarningReport.AllReportList();
                    break;
            }

            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.IHeartTrendReportAllAccess);

            //now loop through each report and give access only to the ones that are available
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                EarlyWarningReport report = reportList[counter];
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

                        if (formatID > 0)
                        {
                            if (cmmStation.FormatID != formatID)
                            {
                                report.ValidRecord = false;
                            }
                        }

                        if (report.ValidRecord)
                        {
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);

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
        public static EarlyWarningReport[] FilterReportListByMarket(EarlyWarningReport[] reportList, CMM.Market cmmMarket, CMM.Station[] cmmStationList = null)
        {
       

            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }


            for (int counter = 0; counter < reportList.Length; counter++)
            {
                EarlyWarningReport report = reportList[counter];
                report.ValidRecord = false;

                CMM.Station findStation = CMM.Station.FindStation(cmmStationList, report.StationID);

                if (findStation.MarketID == cmmMarket.MarketID)
                {
                    report.ValidRecord = true;
                }
            }

            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            //make sure all the reports are good
            //reportList = ValidateReports(reportList);


            return reportList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static Station[] GetPermissionStationList(CMM.Personnel personnel)
        {
            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.IHeartTrendReportAllAccess);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.IHeartTrendReportAllAccess);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            return filteredMarketList;

        }
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.IHeartTrendReportAllAccess);
            Format[] filteredFormatList = CMM.Format.ListFromStationList(filteredStationList);
            return filteredFormatList;

        }
        /*************************************************************************/

        /*************************************************************************/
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
        public static string GetYourRatingsReportLink(NielsenMarket nielsenMarket, CMM.EarlyWarningReport[] reportList, bool fullBook, bool allowPreRelease)
        {
            //This is called from t YOUR RATINGS REPORT

            if (reportList.Length == 0)
            {
                return "";
            }


            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, true, true, allowPreRelease);

            if (allowRelease)
            {
                string writeLink = "<span class='pointer' onClick='yourRatingsReportShowStationListEarlyWarning(" + nielsenMarket.NielsenMarketID + ")'>" + reportList.Length + "</span>";
                return writeLink;
            }
            else
            {
                return "";
            }
        }


        /*************************************************************************/

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static EarlyWarningReport[] ValidateReports(EarlyWarningReport[] reportList = null)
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
                EarlyWarningReport report = reportList[counter];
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
        public static string BadFilesFolder(CriticalMassMediaApp cmmApp = null)
        {
            if (cmmApp == null)
            {
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            }

            string folder = DropFolder(cmmApp);
            folder += "_BadFiles/";
            Functions.DirectoryCreate(folder);

            return folder;
        }
        public static string ProcessedFolder(CriticalMassMediaApp cmmApp = null)
        {
            string folder = DropFolder(cmmApp);
            folder += "_Processed/";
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
        /*************************************************************************/
        #endregion

        public class ReadFiles
        {
            //zip file example Aug24 PPM occasions.zip
            //data file example PPM Auxiliary Report_AUG24_Atlanta.xlsx


            public static void ProcessFiles(bool demoTest = false)
            {
                //create and errorMessage tracker variables
                string badFileList = "";
                bool validFile = false;
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;

                //create a variable that we will use to add these to the database
                CMM.EarlyWarningReport addEarlyWarningReport = new EarlyWarningReport();

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(EarlyWarningReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                //if we don't want to process files
                if (!cmmApp.ProcessFiles)
                {
                    return;
                }

                //if we don't allow processing then abort
                if (!demoTest)
                {
                    if (!cmmApp.AllowProcessing())
                    {
                        cmmApp.TagStartingProcess();
                        cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                        cmmApp.UpdateProcessingLog();
                        cmmApp.TagFinishedProcess();
                        cmmApp.UpdateProcessingLog(true, true);
                        return;
                    }
                }

                //tag the starting process
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process has started";
                cmmApp.UpdateProcessingLog();
                #endregion

                //first get the folder and list of files in the roort
                //if there are no files, don't need to proceed
                string dropFolder = EarlyWarningReport.DropFolder(cmmApp);
                string processedFolder = EarlyWarningReport.ProcessedFolder(cmmApp);
                string badFilesFolder = EarlyWarningReport.BadFilesFolder(cmmApp);
                string reportFolder = EarlyWarningReport.ReportFolder(cmmApp);

                //let's get all the files in teh directory with the proper extension
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");

                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }

                //loop through each file name
                foreach (string fullFileName in fileEntries)
                {
                    //get the file information
                    FileInfo fileInfo = new FileInfo(fullFileName);

                    //initially it's a good file
                    validFile = true;

                    //get the filename and convert to CAPS
                    string fileName = fileInfo.Name;
                    string finalBadFile = badFilesFolder + fileInfo.Name;
                    string finalProcessedFile = processedFolder + fileInfo.Name;
                    string parseFileName = Functions.UpperCase(fileInfo.Name);

                    try
                    {
                        //get rid of all the stuff in the report name, to leave the year, month, etc

                        /*****************************************/
                        //get rid of extiension
                        /*****************************************/
                        #region
                        parseFileName = Functions.cmm_replace(parseFileName, ".PDF", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        //get rid of report name
                        parseFileName = Functions.cmm_replace(parseFileName, "EARLY WARNING", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        //get rid of the demos
                        parseFileName = Functions.cmm_replace(parseFileName, "PERSONS 18-34", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        parseFileName = Functions.cmm_replace(parseFileName, "PERSONS 18-49", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        parseFileName = Functions.cmm_replace(parseFileName, "PERSONS 25-54", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        parseFileName = Functions.cmm_replace(parseFileName, "PERSONS 35-64", "");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        //get rid of commas
                        parseFileName = Functions.cmm_replace(parseFileName, ",", "");

                        //get rid of double spaces
                        parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                        #endregion

                        //split out the file name, to try and get market and book-month
                        string[] splitFileName = Functions.Split(parseFileName, " ");

                        int bookYear = Functions.cmm_cint(splitFileName[splitFileName.Length - 1]);

                        string monthName = splitFileName[splitFileName.Length - 2];
                        int monthNumber = Functions.GetMonthNumber(monthName);
                        string stationCalls = "";

                        if (splitFileName.Length == 6)
                        {
                            stationCalls = splitFileName[splitFileName.Length - 4] + " " + splitFileName[splitFileName.Length - 3];
                        }
                        else
                        {
                            stationCalls = splitFileName[splitFileName.Length - 3];
                        }

                        //strip out book and year
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, monthName, ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, bookYear.ToString(), ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, stationCalls, ""));

                        //get rid of double spaces
                        parseFileName = Functions.cmm_replace(parseFileName, "  ", " ");
                        parseFileName = Functions.cmm_cstr(parseFileName);

                        //should leave us with the market name
                        string marketName = parseFileName;

                        /*****************************************/
                        //figure out the demo to use, start over
                        /*****************************************/
                        #region
                        parseFileName = Functions.UpperCase(fileInfo.Name);
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, ".PDF", ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, "EARLY WARNING", ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, ",", ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, monthName, ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, bookYear.ToString(), ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, stationCalls, ""));
                        parseFileName = Functions.cmm_cstr(Functions.cmm_replace(parseFileName, marketName, ""));
                        string demoName = parseFileName;
                        demoName = Functions.LowerCase(demoName);
                        #endregion

                        /*****************************************/
                        //try and find the station
                        /*****************************************/
                        CMM.Station cmmStation = Station.FindStationExact_V2(stationCalls);

                        /*****************************************/
                        //if we have a station and other fields
                        /*****************************************/
                        if ((cmmStation.StationID > 0) && (monthNumber > 0) && (bookYear > 2000))
                        {
                            string fullMonthName = Functions.GetMonthName(monthNumber);

                            //now create the book month folder
                            string bookMonthFolder = bookYear + "-" + Functions.cmm_leadingZeros(monthNumber, 2);
                            bookMonthFolder += "\\";

                            //create the report folder
                            string reportBookMonthYearFolder = reportFolder + bookMonthFolder;
                            Functions.DirectoryCreate(reportBookMonthYearFolder);

                            //build the full copy name, remove file if it exists, and then copy file, and remove local file
                            string reportName = stationCalls + " " + bookYear + " " + fullMonthName + " Early Warning " + demoName;
                            string reportFinalFileName = reportBookMonthYearFolder + fileInfo.Name;

                            //get the nielsen calendar
                            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(bookYear, monthNumber);


                            //add the reoprt to the database
                            addEarlyWarningReport = new EarlyWarningReport();
                            addEarlyWarningReport.StationID = cmmStation.StationID;
                            addEarlyWarningReport.Month = monthNumber;
                            addEarlyWarningReport.Year = bookYear;
                            addEarlyWarningReport.ReportName = reportName;
                            addEarlyWarningReport.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            addEarlyWarningReport.Add();

                            if (addEarlyWarningReport.EarlyWarningReportID > 0)
                            {
                                //get the download log id
                                string fileDownloadPath = bookMonthFolder + fileInfo.Name;
                                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                fileDownloadLog.Update("ReportID", addEarlyWarningReport.EarlyWarningReportID);
                                fileDownloadLog.Update("CriticalMassMediaAppID", EarlyWarningReport.CriticalMassMediaAppID);
                                fileDownloadLog.Update("FileName", fileDownloadPath);
                                addEarlyWarningReport.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                /*****************************************/
                                //copy the file to processed and report folders                              
                                /*****************************************/
                                Functions.FileCopy(fileInfo.FullName, reportFinalFileName, false);
                                Functions.FileCopy(fileInfo.FullName, finalProcessedFile, true);


                                /**************************************************************/
                                /* Tag Single File Build */
                                /**************************************************************/
                                #region
                                CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
                                CMM.IHeartTrendSingleFileReport heartTrendSingleFileReport = CMM.IHeartTrendSingleFileReport.FindReport(cmmMarket.MarketID);
                                heartTrendSingleFileReport.Update("BuildReport", true);
                                #endregion


                            }
                            else
                            {
                                validFile = false;
                            }
                        }
                        else
                        {
                            validFile = false;
                            badFileList += "<br>" + fileInfo.Name + ": Station Name not found";
                        }
                    }
                    catch (Exception ex)
                    {
                        validFile = false;

                        badFileList += "<br>" + fileInfo.Name + ": " + ex.Message;
                    }

                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, finalBadFile, true);
                    }
                }


                //if there was a file error, then send the email
                if (!string.IsNullOrEmpty(badFileList))
                {
                    #region
                    string reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = 216; //dave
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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(EarlyWarningReport.CriticalMassMediaAppID);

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
