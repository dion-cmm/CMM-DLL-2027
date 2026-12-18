


using System;
using System.Data;
using System.EnterpriseServices.Internal;
using System.IO;
using System.IO.Compression;
using System.Security;
namespace CMM
{
    public class AQHGrowthChart
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 254;
        public const int MasterTableID = 615;
        /*************************************************************************/

        #region
        public int AQHGrowthChartID = 0;
        public string ReportName = "";
       //dion_Delete public string FilePath = "";
        public int StationID = 0;
        public int Year = 0;
        public int Month = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;

        //non-db
        public bool ValidRecord = false;

        #endregion

        /*************************************************************************/
        #region
        public AQHGrowthChart() { }
        public AQHGrowthChart(int AQHGrowthChartID)
        {
            string localFunction = "AQHGrowthChart()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-information");
                data.AddParam("@AQHGrowthChartID", AQHGrowthChartID);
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
            string localFunction = "AQHGrowthChart.LoadRecord()";

            try
            {
                this.AQHGrowthChartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AQHGrowthChartID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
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
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(AQHGrowthChart.MasterTableID, fieldName, this.AQHGrowthChartID, fieldValue);
        }
        public static string Update(int AQHGrowthChartID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AQHGrowthChart record = new AQHGrowthChart(AQHGrowthChartID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "AQHGrowthChart.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                this.AQHGrowthChartID = data.NewID();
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
            string localFunction = "AQHGrowthChart.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-remove-report");
                data.AddParam("@AQHGrowthChartID", this.AQHGrowthChartID);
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
        public static AQHGrowthChart[] CurrentReportList()
        {
            string localFunction = "AQHGrowthChart.CurrentReportList";

            AQHGrowthChart[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new AQHGrowthChart[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AQHGrowthChart();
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
        public static AQHGrowthChart[] AllReportList()
        {
            //this gets all the reports that are available for download
            //based on release time and if report has been created
            string localFunction = "AQHGrowthChart.AllReportList";

            AQHGrowthChart[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-all-list");
                dt = data.GetData(true, localFunction);
                reportList = new AQHGrowthChart[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new AQHGrowthChart();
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
            string localFunction = "AQHGrowthChart.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AQHGrowthChart_Process";
                data.AddParam("@Type", "aqh-growth-chart-available-station-list");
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
        public static AQHGrowthChart[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID, int formatID)
        {
            AQHGrowthChart[] reportList = new AQHGrowthChart[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = AQHGrowthChart.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = AQHGrowthChart.AllReportList();
                    break;
            }

            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.AQHGrowthReportAllAccess);

            //now loop through each report and give access only to the ones that are available
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                AQHGrowthChart report = reportList[counter];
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

                        if ((report.ValidRecord) && (1==2))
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
        public static AQHGrowthChart[] FilterReportListByMarket(AQHGrowthChart[] reportList, int cmmMarketID, CMM.Station[] cmmStationList = null)
        {
            //This is called from the Your Ratings Report site on Connect

            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                AQHGrowthChart report = reportList[counter];
                report.ValidRecord = false;

                CMM.Station findStation = CMM.Station.FindStation(cmmStationList, report.StationID);

                if (findStation.MarketID == cmmMarketID)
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
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.AQHGrowthReportAllAccess);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.AQHGrowthReportAllAccess);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            return filteredMarketList;

        }
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.AQHGrowthReportAllAccess);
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
        /*************************************************************************/

        public static string GetYourRatingsReportLink(NielsenMarket nielsenMarket, CMM.AQHGrowthChart[] reportList, bool fullBook, bool allowPreRelease)
        {
            //This is called from t YOUR RATINGS REPORT

            if (reportList.Length == 0)
            {
                return "";
            }


            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, true, true, allowPreRelease);

            if (allowRelease)
            {
                string writeLink = "<span class='pointer' onClick='yourRatingsReportShowStationListAQH(" + nielsenMarket.NielsenMarketID + ")'>" + reportList.Length + "</span>";
                return writeLink;
            }
            else
            {
                return "";
            }
        }


        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static AQHGrowthChart[] ValidateReports(AQHGrowthChart[] reportList = null)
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
                AQHGrowthChart report = reportList[counter];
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
        public static string BadFolder(CriticalMassMediaApp cmmApp = null)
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
        #endregion


        public class CleanFiles
        {

            public static void RunProcess()
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AQHGrowthChart.CriticalMassMediaAppID);

                string dropDataBadFolder = CMM.AQHGrowthChart.BadFolder(cmmApp);
                string processedFolder = AQHGrowthChart.ProcessedFolder(cmmApp);
                string reportDataFolder = CMM.AQHGrowthChart.ReportFolder(cmmApp);

                //clean out the processing folders
                CMM.Functions.CleanFilesFromFolder(dropDataBadFolder, 336); //24hrs x 14 days
                CMM.Functions.CleanFilesFromFolder(processedFolder, 336); //24hrs x 14 days

                int reportDataNumDays = cmmApp.CleanDropFolderNumDays;
                if (reportDataNumDays > 0)
                {
                    int reportDataHours = reportDataNumDays * 24;
                    CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(reportDataFolder, reportDataHours); 
                }

            }

            /*************************************************************************/
            /*   VALIDATE REPORTS */
            /*************************************************************************/
            #region
            public static AQHGrowthChart[] ValidateReports(AQHGrowthChart[] reportList = null)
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
                    AQHGrowthChart report = reportList[counter];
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





        }
        public class ReadFiles
        {
            //zip file example Aug24 PPM occasions.zip
            //data file example AQH Growth Chart ATL MAR25 WBZY-FM.xlsx

            public static void ProcessFiles(bool demoTest = false)
            {
                /***********************************************************************/
                //variables to reuse
                /***********************************************************************/
                #region
                FileInfo fileInfo = null;
                string badFolderLog = "";
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AQHGrowthChart.CriticalMassMediaAppID);
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;
                string[] fileEntries = null;
                bool fileExists = false;
                bool validFile = false;
                #endregion

                /***********************************************************************/
                //if we don't want to process the files
                /***********************************************************************/
                if ((!cmmApp.ProcessFiles) && (!demoTest))
                {
                    return;
                }

                /***********************************************************************/
                //get the folder of where the file is dropped (and sub folders)
                /***********************************************************************/
                #region
                string skunksFolder = AQHGrowthChart.SkunksFolder(cmmApp);
                string dropDataFolder = CMM.AQHGrowthChart.DropFolder(cmmApp);
                string dropDataBadFolder = CMM.AQHGrowthChart.BadFolder(cmmApp);
                string processedFolder = AQHGrowthChart.ProcessedFolder(cmmApp);
                string reportDataFolder = CMM.AQHGrowthChart.ReportFolder(cmmApp);
                #endregion

                /***********************************************************************/
                //setup the app settings
                /***********************************************************************/
                #region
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


                /***********************************************************************/
                /*   Run the Clean File Process
                /***********************************************************************/
                //CleanFiles.RunProcess();

                /***********************************************************************/
                /*   LOOK FOR FILES IN THE SKUNKS, and if they don't exists in the */
                /*   Processed folder, then move to the MASTER FOLDER for processing */
                /***********************************************************************/
                #region
                //check for files n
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
                        //let's check to see if it's in the bad folders as well
                        string badFolderFolderFileName = dropDataBadFolder + fileName;
                        //see if the processed file exists
                        fileExists = Functions.FileExists(badFolderFolderFileName);

                        //if it still doesn't exists
                        if (!fileExists)
                        {
                            //create the fule master folder with file name
                            string dropFolderFullName = dropDataFolder + fileName;

                            //copy the file from Skunks, but leave it in skunks
                            Functions.FileCopy(fullFilePath, dropFolderFullName, false);
                        }
                    }
                }
                #endregion

                /***********************************************************************/
                //let's unzip the file if we have it
                /***********************************************************************/
                ProcessFilesUnZip();

                /***********************************************************************/
                //let's read the excel files in the MASTER DROP FOLDER
                /***********************************************************************/
                fileEntries = Directory.GetFiles(dropDataFolder, "*.xlsx");

                /***********************************************************************/
                //if we have files, load up some list
                /***********************************************************************/
                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }


                /***********************************************************************/
                //now parse the names and store the values
                /***********************************************************************/
                #region
                foreach (string fileName in fileEntries)
                {
                    //make sure we havea proper file naem
                    #region
                    string monthYear = "";
                    int year = 0;
                    int monthNum = 0;
                    string monthName = "";
                    string marketAbbreviation = "";
                    string stationName = "";
                    validFile = false;
                    int stationID = 0;
                    CMM.Market cmmMarket = new Market();
                    CMM.Station cmmStation = new CMM.Station();
                    string reportName = "";
                    #endregion

                    //get the file information
                    fileInfo = new FileInfo(fileName);
                    string processedFullName = processedFolder + fileInfo.Name;
                    string badFilesFullName = dropDataBadFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    string parseFileName = fileInfo.Name;

                    bool isMarketFile = false;

                    // AQH Growth Chart ATL MAR25 WBZY-FM.xlsx
                    //make lowercase for easier comparison
                    parseFileName = Functions.LowerCase(parseFileName);
                    parseFileName = Functions.cmm_replace(parseFileName, "aqh growth chart", ""); //get rid of the name 
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsx", ""); //get rid of the extension
                    parseFileName = Functions.cmm_cstr(parseFileName);

                    //parse out the information (space)
                    string[] fileNameSplit = Functions.Split(parseFileName, " ");

                    if (fileNameSplit.Length==2)
                    {
                        isMarketFile = true;
                        validFile = false;
                    }
                    if (fileNameSplit.Length == 3)
                    {
                        validFile = true;
                        marketAbbreviation = fileNameSplit[0];
                        monthYear = fileNameSplit[1];
                        stationName = fileNameSplit[2];
                    }

                    //let's get month year
                    #region
                    if (validFile)
                    {
                        validFile = false;

                        year = Functions.cmm_cint(Functions.cmm_right(monthYear, 2));
                        year = 2000 + year;

                        monthName = Functions.cmm_left(monthYear, 3);
                        monthNum = Functions.GetMonthNumber(monthName);

                        if ((year >= 2024) && (monthNum > 0))
                        {
                            validFile = true;
                        }                       

                    }
                    #endregion

                    //let's find market
                    #region
                    if (validFile)
                    {
                        validFile = false;
                        cmmMarket = CMM.Market.Find(marketAbbreviation);

                        if (cmmMarket.MarketID > 0)
                        {
                            validFile = true;
                        }
                    }
                    #endregion

                    //let's find the station
                    #region
                    if (validFile)
                    {
                        validFile = false;
                        //stationID = Station.FindStation(stationName, false);

                        CMM.Station findStation = Station.FindStationExact_V2(stationName);

                        if (findStation.StationID > 0)
                        {
                            stationID = findStation.StationID;
                            validFile = true;
                        }
                    }

                    #endregion

                    if (validFile)
                    {
                        cmmStation = new Station(stationID);

                        string monthYearCombo = monthName + " " + year;
                        monthYearCombo = Functions.UpperCase(monthYearCombo);
                        reportName = "AQH Growth Chart " + monthYearCombo + " " + cmmStation.StationName;

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNum, 2);
                        string copyDirectory = reportDataFolder + monthYearFolder + "\\";
                        Functions.DirectoryCreate(copyDirectory);

                        //build the final location                 
                        string copyFullFilePath = copyDirectory + fileInfo.Name;

                        //copy the file
                        Functions.FileCopy(fileInfo.FullName, copyFullFilePath, false);
                        Functions.FileCopy(fileInfo.FullName, processedFullName, true);

                        //for the path, we want to get rid of the directory folder path
                        copyFullFilePath = Functions.cmm_replace(copyFullFilePath, reportDataFolder, "");

                        //Add the record
                        AQHGrowthChart addRecord = new AQHGrowthChart();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = monthNum;
                        addRecord.ReportName = reportName;
                        addRecord.Add();

                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", addRecord.AQHGrowthChartID);
                        fileDownloadLog.Update("CriticalMassMediaAppID", AQHGrowthChart.CriticalMassMediaAppID);
                        fileDownloadLog.Update("FileName", copyFullFilePath);
                        addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                        /**************************************************************/
                        /* Tag Single File build - SPECIAL FILES  - SO DON"T TAG*/
                        /**************************************************************/                        
                    }

                    //if it's not valid and NOT a market file, then build message
                    if ((!validFile) && (!isMarketFile))
                    {
                        if (!string.IsNullOrEmpty(badFolderLog))
                        {
                            badFolderLog += "<br>";
                        }
                        badFolderLog += fileInfo.Name;

                        //now move the bad file to the folder
                        string copyBadFileFullFilePath = dropDataBadFolder + fileInfo.Name;
                        Functions.FileCopy(fileInfo.FullName, copyBadFileFullFilePath, true);
                    }                    
                }
                #endregion

                //let's do any market files
                string marketBadLog = CMM.AQHGrowthChartMarket.ReadFiles.ProcessFiles();

                if (!string.IsNullOrEmpty(marketBadLog))
                {
                    badFolderLog += "<br><strong>MARKET FILES</strong><hr>" + marketBadLog;
                }

                //if we have bad files send out email
                #region
                if (!string.IsNullOrEmpty(badFolderLog))
                {
                    string reportType = cmmApp.ConnectAppTitle;
                    CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 302);
                    email.EmailRequestID = cmmApp.BadFilesEmailRequestID;
                    email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[REPORT_TYPE]", reportType);
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", badFolderLog);
                    email.Message = Functions.cmm_replace(email.Message, "[NAMING_STRUCTURE]", cmmApp.FileNameStructure);
                    email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                    email.Send();
                }                
                #endregion

                //Close the processing log
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion

            }

            public static void ProcessFilesUnZip()
            {
                string dropDataFolder = GlobalSettings.GetValue(405);


                string[] fileEntries = Directory.GetFiles(dropDataFolder, "*.zip");

                for (int counter = 0; counter < fileEntries.Length; counter++)
                {
                    string fileName = fileEntries[counter];

                    //extra the files
                    System.IO.Compression.ZipFile.ExtractToDirectory(fileName, dropDataFolder);
                }



            }

        }

        public class CleanUp
        {
            public static void RunProcess()
            {


            }
        }

        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {

                if ((personnel.AQHGrowthReportAccess) || (personnel.AQHGrowthReportAllAccess))
                {
                    return true;
                }


                return false;
            }
            /*************************************************************************/
        }
    }
}
