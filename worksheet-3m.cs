
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
namespace CMM
{
    public class Worksheet3m
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 245;
        public const int MasterTableID = 606;
        /*************************************************************************/

        #region
        public int Worksheet3MID = 0;
        public int StationID = 0;
        public int Month = 0;
        public int Year = 0;
        public int Week = 0;
        public string ReportName = "";
  //dion_delete_      public string FilePath = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool CurrentReport = false;
        public int PersonnelFileDownloadID = 0;

        public bool ValidRecord = false;
        #endregion

        #region
        public Worksheet3m()
        { }

        /*************************************************************************/
        public Worksheet3m(int worksheet3MID)
        {
            string localFunction = "Worksheet3m()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-information");
                data.AddParam("@Worksheet3MID", worksheet3MID);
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
            string localFunction = "TritonDigitalListeningMonthlyReport.LoadRecord()";

            try
            {
                this.Worksheet3MID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Worksheet3MID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Week = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Week"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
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
        #endregion

        #region
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Worksheet3m.MasterTableID, fieldName, this.Worksheet3MID, fieldValue);
        }
        public static string Update(int worksheet3MID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Worksheet3m record = new Worksheet3m(worksheet3MID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "Worksheet3m.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Week", this.Week);
                this.Worksheet3MID = data.NewID();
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
            string localFunction = "Worksheet3m.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-remove");
                data.AddParam("@Worksheet3MID", this.Worksheet3MID);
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
        #endregion

        #region
        /*************************************************************************/
        public static Worksheet3m[] CurrentReportList()
        {
            string localFunction = "Worksheet3m.CurrentReportList";

            Worksheet3m[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-current-list");
                dt = data.GetData(true, localFunction);
                reportList = new Worksheet3m[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new Worksheet3m();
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
        public static Worksheet3m[] AllReportList()
        {
            //this gets all the reports that are available for download
            //based on release time and if report has been created
            string localFunction = "Worksheet3m.GetAvailableDownloadList";

            Worksheet3m[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new Worksheet3m[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new Worksheet3m();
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
            string localFunction = "Worksheet3m.GetAvailableStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Worksheet3m_Processes";
                data.AddParam("@Type", "worksheet-3m-full-station-list");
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
        public static Worksheet3m[] GetAvailableDownloadList(Personnel personnel, int viewType, int marketID, int formatID)
        {
            Worksheet3m[] reportList = new Worksheet3m[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
            CMM.Market[] cmmMarketList = CMM.Market.List();

            switch (viewType)
            {
                case 1: //Current
                    reportList = Worksheet3m.CurrentReportList();
                    break;
                case 2: //All
                        //get list of reports that can be donwloaded (not permission based)
                    reportList = Worksheet3m.AllReportList();
                    break;
            }

            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);

            //now loop through each report and give access only to the ones that are available
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                Worksheet3m report = reportList[counter];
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
            reportList = ValidateReports(reportList);

            //return the list
            return reportList;
        }
        public static Worksheet3m[] FilterReportListByMarket(Worksheet3m[] reportList, int cmmMarketID, int nielsenMarketID, CMM.Station[] cmmStationList = null)
        {
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            bool isFullBook = NielsenCalendar.IsFullBook();

            if (cmmStationList == null)
            {
                cmmStationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                Worksheet3m report = reportList[counter];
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
        public static Station[] GetPermissionStationList(CMM.Personnel personnel)
        {
            //get list of markets that can be downloaded (not permission based)
            Station[] productStationList = GetAvailableStationList();

            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);

            return filteredStationList;
        }
        public static Market[] GetPermissionMarketList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);
            Market[] filteredMarketList = CMM.Market.ListFromStationList(filteredStationList);
            return filteredMarketList;

        }
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel, Station[] productStationList)
        {
            //based on the persmissions and the markets available, get available markets
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);
            Format[] filteredFormatList = CMM.Format.ListFromStationList(filteredStationList);
            return filteredFormatList;

        }
        /*************************************************************************/
        #endregion


        /*************************************************************************/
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
        /*************************************************************************/



        /*************************************************************************/
        /*  FILE LOCATIONS * /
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
        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /*   VALIDATE REPORTS */
        /*************************************************************************/
        #region
        public static Worksheet3m[] ValidateReports(Worksheet3m[] reportList = null)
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
                Worksheet3m report = reportList[counter];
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


        /********************************************************************************************/
        public class ReadFiles
        {

            public static void ProcessFiles(bool demoTest = false)
            {
                string badFileList = "";
                CMM.Market[] cmmMarketList = null;
                CMM.NielsenMarket[] nielsenMarketList = null;


                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(Worksheet3m.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                if (!cmmApp.ProcessFiles)
                {
                    //dion return;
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
               
                /**************************************************************/
                //Get the folder setup
                /**************************************************************/
                #region
                //first get a list of folders
                string dropFileFolder = Worksheet3m.DropFolder(cmmApp);
                string badFileFolder = Worksheet3m.BadFilesFolder(cmmApp);
                string reportFolder = Worksheet3m.ReportFolder(cmmApp);
                #endregion

                /**************************************************************/
                /* Get the files  to process */
                /**************************************************************/
                #region
                //filter by the Excel Files 
                string[] fileEntries = Directory.GetFiles(dropFileFolder, "*.xlsm");
                #endregion

                /**************************************************************/
                /* Pre-lo */
                /**************************************************************/
                #region
                if (fileEntries.Length > 0)
                {
                    cmmMarketList = CMM.Market.List();
                    nielsenMarketList = CMM.NielsenMarket.List();
                }
                #endregion
                /**************************************************************/




                /**************************************************************/
                /* loop through all the files */
                /**************************************************************/
                foreach (string fileName in fileEntries)
                {
                    string stationName = "";
                    string bookFileName = "";
                    string[] bookNameSplit = null;
                    bool isWeekReport = false;
                    string monthName = "";
                    int weekNum = 0;

                    int year = 0;
                    int monthNumber = 0;
                    bool validFile = true;
                    CMM.Station cmmStation = new Station();

                    //get the file information
                    FileInfo fileInfo = new FileInfo(fileName);
                    string copyBadFileFullFilePath = badFileFolder + fileInfo.Name;

                    //clean up the file name so we can parse out information
                    string parseFileName = Functions.LowerCase(fileInfo.Name);
                    parseFileName = Functions.cmm_replace(parseFileName, ".xlsm", ""); //get rid of the .xlsm extension

                    //parse out the information
                    string[] fileNameSplit = Functions.Split(parseFileName, "_");


                    if (fileNameSplit.Length != 2)
                    {
                        validFile = false;
                        badFileList += fileInfo.Name + " | Bad naming structure<br>";
                    }

                    if (validFile)
                    {
                        stationName = fileNameSplit[0];

                        cmmStation = CMM.Station.FindStationExact_V2(stationName);

                        if (cmmStation.StationID == 0)
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Invalid Stations<br>";
                        }
                    }

                    if (validFile)
                    {
                        bookFileName = fileNameSplit[1];
                        bookNameSplit = Functions.Split(bookFileName, "-");

                        if (bookNameSplit.Length != 2)
                        {
                            validFile = false;
                            badFileList += fileInfo.Name + " | Bad naming structure<br>";
                        }
                    }

                    if (validFile)
                    {
                        string secondBookName = CMM.Functions.cmm_cstr(bookNameSplit[1]);

                        //see if it's a week
                        int findLocation = Functions.FindStringLocation(0, secondBookName, " week ");
                        if (findLocation >= 0)
                        {
                            isWeekReport = true;
                        }

                        if (isWeekReport)
                        {
                            string[] firstBookSplit = Functions.Split(secondBookName, " ");

                            if (firstBookSplit.Length != 4)
                            {
                                validFile = false;
                                badFileList += fileInfo.Name + " | Bad naming structure<br>";
                            }
                            else
                            {
                                monthName = firstBookSplit[0];
                                weekNum = Functions.cmm_cint(firstBookSplit[2]);
                                year = Functions.cmm_cint(firstBookSplit[3]);
                            }
                        }
                    }

                    if (validFile)
                    {
                        monthNumber = Functions.GetMonthNumber(monthName);

                        //rebuild report name
                        string newMonthName = CMM.Functions.GetMonthName(monthNumber);
                        string monthYearCombo = newMonthName + " " + year;
                        string reportName = cmmStation.StationName + " - 3M Worksheet - " + monthYearCombo;
                        if (isWeekReport)
                        {
                            reportName += " Week " + weekNum;
                        }

                        //create the month/year folder name
                        string monthYearFolder = year + "-" + Functions.cmm_leadingZeros(monthNumber, 2) + "\\";
                        string reportMonthYearFolder = reportFolder + monthYearFolder;
                        Functions.DirectoryCreate(reportMonthYearFolder);

                        //Add the record
                        #region
                        Worksheet3m addRecord = new Worksheet3m();
                        addRecord.StationID = cmmStation.StationID;
                        addRecord.Year = year;
                        addRecord.Month = CMM.Functions.cmm_cint(monthNumber);
                        addRecord.Week = weekNum;
                        addRecord.ReportName = reportName;
                        addRecord.Add();
                        #endregion

                        if (addRecord.Worksheet3MID > 0)
                        {
                            #region
                            string fileDownloadPath = monthYearFolder + fileInfo.Name;
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("ReportID", addRecord.Worksheet3MID);
                            fileDownloadLog.Update("CriticalMassMediaAppID", Worksheet3m.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileDownloadPath);
                            addRecord.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            string reportFolderFilePath = reportMonthYearFolder + fileInfo.Name;
                            Functions.FileCopy(fileInfo.FullName, reportFolderFilePath, true);
                            #endregion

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
                            badFileList += fileInfo.Name + " | " + " Problem Adding File<br>";
                            validFile = false;
                        }
                    }

                    if (!validFile)
                    {
                        Functions.FileCopy(fileInfo.FullName, copyBadFileFullFilePath, true);

                    }
                }

                /**************************************************************/
                /* if there were bad files, send an email */
                /**************************************************************/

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


                /**************************************************************/
                //Close the processing log
                /**************************************************************/
                #region
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed";
                cmmApp.UpdateProcessingLog(true, true);
                #endregion

                return;
            
            }
        }

        /********************************************************************************************/
        public class CleanUp
        {
            public static int GetNumWeeks()
            {
                int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(442));
                return numMonths;
            }

            public static void RunProcess()
            {

                int numWeeks = GetNumWeeks();
                int numDays = numWeeks * 7;
                int numHours = numDays * 24;

                //get the main folder
                string processedFolder = GlobalSettings.GetValue(443);  //bot drop folder

                //get a list of all the folders in this directory
                string[] processDirectoryList = Directory.GetDirectories(processedFolder);
                for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
                {
                    string directoryName = processDirectoryList[directoryCounter];
                    Console.WriteLine(directoryName);

                    Functions.CleanFilesFromFolder(directoryName, numHours);

                    //now do any folders inside that folder
                    string[] subDirectoryList = Directory.GetDirectories(directoryName);
                    for (int subDirectoryCounter = 0; subDirectoryCounter < subDirectoryList.Length; subDirectoryCounter++)
                    {
                        string subDirectoryName = subDirectoryList[subDirectoryCounter];
                        Functions.CleanFilesFromFolder(subDirectoryName, numHours);
                    }
                }

            }

        }
        /********************************************************************************************/
        public class Connect
        {
            //****************************************************************************************************************
            //                                             ACCESS AND PERMISSIONS
            //****************************************************************************************************************
            #region

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                //if they have access
                if ((personnel.Worksheet3MinuteAccess))
                {
                    return true;
                }

                //if they have access to the app, then they don't get access
                if (personnel.Worksheet3MinuteAccess)
                {
                    return true;
                }

                return false;
            }

            #endregion

        }

    }
}
