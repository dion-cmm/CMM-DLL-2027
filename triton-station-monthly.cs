using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{

    //this is for station based monthly reports

    public class TritonDigitalListeningMonthlyReport
    {
        ///This is the monthly 
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 186;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 505;
        /*************************************************************************/

        #region
        public int TritonDigitalListeningMonthlyReportID = 0;
        public int StationID = 0;
        public int FormatID = 0;
        public int MarketID = 0;
        public string ReportName = "";
        ///public string LastReportDate = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int Month = 0;
        public int Year = 0;
        public string FilePath = "";
        public int PersonnelFileDownloadID = 0;
        //
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        public TritonDigitalListeningMonthlyReport() { }
        public TritonDigitalListeningMonthlyReport(int tritonDigitalListeningReportID)
        {
            string localFunction = "TritonDigitalListeningMonthlyReport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "TritonDigitalListeningMonthlyReport_Process";
                data.AddParam("@Type", "triton-digital-listening-monthly-report-information");
                data.AddParam("@TritonDigitalListeningMonthlyReportID", tritonDigitalListeningReportID);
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
                this.TritonDigitalListeningMonthlyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TritonDigitalListeningMonthlyReportID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                //DELETE_DION  this.LastReportDate = DatabaseConnect.DataRowField(row, "LastReportDate");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.FilePath = DatabaseConnect.DataRowField(row, "FilePath");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));

                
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TritonDigitalListeningMonthlyReport.MasterTableID, fieldName, this.TritonDigitalListeningMonthlyReportID, fieldValue);
        }
        public static string Update(int tritonDigitalListeningReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TritonDigitalListeningMonthlyReport record = new TritonDigitalListeningMonthlyReport(tritonDigitalListeningReportID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "TritonDigitalListeningMonthlyReport.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "TritonDigitalListeningMonthlyReport_Process";
                data.AddParam("@Type", "triton-digital-listening-monthly-report-add");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Year", this.Year);
                data.AddParam("@FilePath", this.FilePath);
                this.TritonDigitalListeningMonthlyReportID = data.NewID();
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
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string DropFolder()
        {
            //the folder where the files will be dropped to be processed
            string filePath = GlobalSettings.GetValue(278);
            return filePath;
        }
        public static string ReportFolder()
        {
            //this is the folder off the root report folders
            string filePath = GlobalSettings.GetValue(279); //delete
            return filePath;
        }
        /*************************************************************************/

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
        public static Station[] MissingStationList(int month, int year)
        {
            //based on the month and year, this will get a list of all the stations that don't have a report available
            string localFunction = "TritonDigitalListeningMonthlyReport.MissingStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TritonDigitalListeningMonthlyReport_Process";
                data.AddParam("@Type", "triton-digital-listening-monthly-report-missing-station-list");
                data.AddParam("@Month", month);
                data.AddParam("@Year", year);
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
        public static string BuildMissingStationList(int month, int year)
        {
            //this will get a list of all the stations missing and then make a text list
            CMM.Station[] stationList = MissingStationList(month, year);

            string writeStationList = "";

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                writeStationList += cmmStation.StationName + "<br>";
            }
            return writeStationList;
        }
        /*************************************************************************/

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TritonDigitalListeningMonthlyReport.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if (personnel.GlobalAccess)
            {
                //  return true;
            }

            //if they have global access the have access to everything
            if (personnel.TritonDigitalListeningAllAccess)
            {
                return true;
            }


            //if they have global access the have access to everything
            if (personnel.TritonDigitalListeningAccess)
            {
                return true;
            }
            //otherwise they have don't have aaccess
            return false;
        }
        public static TritonDigitalListeningMonthlyReport[] FullReportList()
        {
            //this will load all the Reports
            string localFunction = "TritonDigitalListeningMonthlyReport.FullReportList";

            TritonDigitalListeningMonthlyReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "TritonDigitalListeningMonthlyReport_Process";
                data.AddParam("@Type", "triton-digital-listening-monthly-report-full-list");
                dt = data.GetData(true, localFunction);
                reportList = new TritonDigitalListeningMonthlyReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new TritonDigitalListeningMonthlyReport();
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

        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "TritonDigitalListeningMonthlyReport.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TritonDigitalListeningMonthlyReport_Process";
                data.AddParam("@Type", "triton-digital-listening-monthly-report-full-station-list");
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
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.TritonDigitalListeningAllAccess);

            //return the list
            return filteredStationList;
        }

        public static TritonDigitalListeningMonthlyReport[] GetReportList()
        {
            //get thye user
            int personnelID = Functions.ConnectUserID();
            Personnel personnel = new Personnel(personnelID);
            TritonDigitalListeningMonthlyReport[] reportList = new TritonDigitalListeningMonthlyReport[0];

            string showType = CMM.Functions.FormData("ShowType");

            switch (showType)
            {
                case "station":
                    int stationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
                    return ReportListByStation(personnel, stationID);
                case "format":
                    int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                    return ReportListByFormat(personnel, formatID);
                case "market":
                    int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                    return ReportListByMarket(personnel, marketID);
            }



            return reportList;
        }
        public static TritonDigitalListeningMonthlyReport[] FullPermissionReportList(Station[] validStationList)
        {
            //get all the reports
            TritonDigitalListeningMonthlyReport[] reportList = FullReportList();

            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                //get the report
                TritonDigitalListeningMonthlyReport report = reportList[reportCounter];
                for (int stationCounter = 0; stationCounter < validStationList.Length; stationCounter++)
                {
                    Station station = validStationList[stationCounter];
                    if (report.StationID == station.StationID)
                    {
                        report.ValidRecord = true;
                        break;
                    }
                }

            }

            //filter out all thee rports
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

            return reportList;

        }
        public static TritonDigitalListeningMonthlyReport[] ReportListByStation(Personnel personnel, int stationID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.StationID == stationID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static TritonDigitalListeningMonthlyReport[] ReportListByFormat(Personnel personnel, int formatID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.FormatID == formatID);

            return FullPermissionReportList(stationPermissionList);
        }
        public static TritonDigitalListeningMonthlyReport[] ReportListByMarket(Personnel personnel, int marketID)
        {
            Station[] stationPermissionList = StationPermissionList(personnel);
            stationPermissionList = Array.FindAll(stationPermissionList, x => x.MarketID == marketID);

            return FullPermissionReportList(stationPermissionList);
        }
        #endregion

        public class UploadReportFiles
        {
            //when the PDF files are generated using the macro from Denis, then this routine will run to store them in the catabase
            //so they can be pulled down
            private const int CriticalMassMediaAppID = 187;

            /*************************************************************************/
            public static string UploadFiles()
            {
                //get the project id we are working with
                bool fileUploaded = false;
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = DropFolder();

                //not get reference to the files
                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        fullPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            fileUploaded = true;
                        }
                    }
                }

                // when files are complempleted
                if (fileUploaded)
                {
                    CMM.TritonDigitalListeningMonthlyReport.UploadReportFiles.ProcessFiles();
                    return "true";
                }
                else
                {
                    return "Upload Failed";
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static string ProcessFiles()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CMM.TritonDigitalListeningMonthlyReport.UploadReportFiles.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return "";
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion

                //tracker for bad files
                string badFileList = "";
                int processingMonth = 0;
                int processingYear = 0;
                bool firstFileProcessed = false;
                int numFilesProcessed = 0;

                //the folder wher the files will be dropped
                string dropFolder = DropFolder();

                //this is the folder for the final report
                string reportFolder = ReportFolder();

                //get list of PDF files int hat folder
                string[] fileEntries = Directory.GetFiles(dropFolder, "*.pdf");
                foreach (string fileName in fileEntries)
                {
                    bool validFile = true;
                    try
                    {
                        //get the file information
                        FileInfo fileInfo = new FileInfo(fileName);

                        //only upload it the file exists
                        if (Functions.FileExists(fileName))
                        {
                            //clean up the file name so we can parse out information
                            string reportFileName = fileInfo.Name;

                            //make sure the name is clean for file download
                            string cleanFileName = Functions.CleanFileNameForDownload(fileInfo.Name);

                            reportFileName = Functions.cmm_replace(fileInfo.Name, ".pdf", ""); //get rid of extension

                            int findBlank = Functions.FindStringLocation(reportFileName, "(blank)");
                            if (findBlank == -1)
                            {
                                string[] nameSplit = Functions.Split(reportFileName, "-");

                                //only do this if name is bigger than zero
                                if (nameSplit.Length == 4)
                                {
                                    //get the values of the split
                                    string monthSplit = nameSplit[0];
                                    string yearSplit = nameSplit[1];
                                    string stationSplit = nameSplit[2];
                                    string bandSplit = nameSplit[3];

                                    //get values to work with
                                    string stationName = stationSplit + "-" + bandSplit;
                                    int year = Functions.cmm_cint(yearSplit);
                                    int month = Functions.GetMonthNumber(monthSplit);

                                    //try and find the station
                                    CMM.Station cmmStation = CMM.Station.FindStationExact_V2(stationName);
                                    if ((cmmStation.StationID > 0) && (year > 0) && (month > 0))
                                    {
                                        //check to sese if the first file has processed
                                        if (!firstFileProcessed)
                                        {
                                            processingMonth = month;
                                            processingYear = year;
                                        }

                                        //and create the full name of the final location
                                        string yearMonth = year.ToString() + "-" + Functions.cmm_leadingZeros(month.ToString(), 2);

                                        //iniatee the fileFolderPath for DB Storage
                                        string filePath = "";

                                        //Build report name
                                        string reportName = cmmStation.StationName + " " + yearMonth + " " + "Triton Digital Monthly Report";

                                        //set the folder name and make sure it exists
                                        string destinationFolderPath = reportFolder;
                                        Functions.DirectoryCreate(destinationFolderPath);

                                        //add the month year
                                        destinationFolderPath += yearMonth + "\\";
                                        Functions.DirectoryCreate(destinationFolderPath);
                                        filePath = yearMonth + "\\";

                                        //add the file name to the folder
                                        destinationFolderPath += cleanFileName;
                                        filePath += cleanFileName;

                                        //copy the file
                                        try
                                        {
                                            Functions.FileCopy(fileInfo.FullName, destinationFolderPath, true);

                                            //build a reference, and then add the information
                                            TritonDigitalListeningMonthlyReport report = new TritonDigitalListeningMonthlyReport();
                                            report.StationID = cmmStation.StationID;
                                            report.MarketID = 0;
                                            report.FormatID = 0;
                                            report.Month = month;
                                            report.Year = year;
                                            report.ReportName = reportName;
                                            report.FilePath = filePath;
                                            report.Add();

                                            if (report.TritonDigitalListeningMonthlyReportID == 0)
                                            {
                                                badFileList += "<strong>Problem processing file: </strong>" + fileInfo.Name + "<br>";
                                                validFile = false;
                                            }
                                            else
                                            {
                                                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                                                fileDownloadLog.Update("ReportID", report.TritonDigitalListeningMonthlyReportID);
                                                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.TritonDigitalListeningMonthlyReport.CriticalMassMediaAppID);
                                                fileDownloadLog.Update("FileName", filePath);
                                                report.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                                            }
                                        }
                                        catch
                                        {
                                            badFileList += "<strong>File open! Can't access it: </strong>" + fileInfo.Name + "<br>";
                                            validFile = false;
                                        }


                                    }
                                    else
                                    {
                                        badFileList += "<strong>Bad filename structure: </strong>" + fileInfo.Name + "<br>";
                                        validFile = false;
                                    }
                                }
                                else
                                {
                                    badFileList += "<strong>Bad filename structure: </strong>" + fileInfo.Name + "<br>";
                                    validFile = false;
                                }
                            }
                        }

                        if (!validFile)
                        {//
                         //   string badFilesDestinationFolder = TritonDigitalListening.TritonDataListeningRootProcessingBadFilesFolder();
                          ///  string badFilesFinalDestination = badFilesDestinationFolder + fileInfo.Name;

                         //   Functions.FileCopy(fileInfo.FullName, badFilesFinalDestination, true);
                        }
                        else
                        {
                            numFilesProcessed++;
                        }
                    }
                    finally
                    {

                    }
                }

                //now that we are done, send out summary email
                #region
                //now build the email
                if (processingMonth == 0)
                {

                    CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 206);
                    email.EmailRequestID = 177;
                    email.Subject = Functions.cmm_replace(email.Subject, "[MONTH]", processingMonth);
                    email.Subject = Functions.cmm_replace(email.Subject, "[YEAR]", processingYear);
                    email.Message = Functions.cmm_replace(email.Message, "[MONTH]", processingMonth);
                    email.Message = Functions.cmm_replace(email.Message, "[YEAR]", processingYear);
                    email.Message = Functions.cmm_replace(email.Message, "[NUM_FILES]", numFilesProcessed);

                    //if there are no bad files, then create a default
                    if (string.IsNullOrEmpty(badFileList))
                    {
                        badFileList = "None";
                    }
                    email.Message = Functions.cmm_replace(email.Message, "[BAD_FILES]", badFileList);

                    //add the missing list
                    //get a list of stations taht are missing
                    string missingStationList = TritonDigitalListeningMonthlyReport.BuildMissingStationList(processingMonth, processingYear);
                    if (string.IsNullOrEmpty(missingStationList))
                    {
                        missingStationList = "None";
                    }
                    email.Message = Functions.cmm_replace(email.Message, "[STATIONS_MISSING]", missingStationList);

                    email.Send();
                }
                #endregion
                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

                return CMM.JSON.jsonWrite(true, "success");

            }
            /*************************************************************************/
        }





    }
}
