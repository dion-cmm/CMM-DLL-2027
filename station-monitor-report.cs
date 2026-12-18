using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CMM
{
    public class StationMonitorReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 199;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 542;
        /*************************************************************************/

        /*************************************************************************/
        public int StationMonitorReportID = 0;
        public string StationMonitorReportName = "";
        public string StationMonitorReportFileName = "";
        public int Month = 0;
        public int Year = 0;
        public int DayOfMonth = 0;
        public int StationID = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int StationMonitorSubmissionID = 0;


        public bool ShowReport = false;
        /*************************************************************************/
        public StationMonitorReport()
        {
        }
        public StationMonitorReport(int stationMonitorReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationMonitorTemplate(int)";
            try
            {

                data.StoredProcedure = "StationMonitorReport_Process";
                data.AddParam("@Type", "station-monitor-report-information");
                data.AddParam("@StationMonitorReportID", stationMonitorReportID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationMonitorReport.LoadRecord(" + function + ")";
            try
            {
                this.StationMonitorReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorReportID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.StationMonitorReportName = DatabaseConnect.DataRowField(row, "StationMonitorReportName", localFunction);
                this.StationMonitorReportFileName = DatabaseConnect.DataRowField(row, "StationMonitorReportFileName", localFunction);
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                this.DayOfMonth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayOfMonth", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.StationMonitorSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationMonitorSubmissionID", localFunction));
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
            CMM.Data.UpdateField(StationMonitorReport.MasterTableID, fieldName, this.StationMonitorReportID, fieldValue);
        }
        public static void Update(int stationMonitorReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationMonitorReport report = new StationMonitorReport(stationMonitorReportID);
            report.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AddedBy))
            {
                this.AddedBy = Functions.CurrentUser();
            }
            try
            {

                data.StoredProcedure = "StationMonitorReport_Process";
                data.AddParam("@Type", "station-monitor-report-add");
                data.AddParam("@StationMonitorReportName", this.StationMonitorReportName);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", this.AddedBy);
                this.StationMonitorReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                data.Dispose(); 
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();

                if (this.StationMonitorReportID > 0)
                {
                    if (!string.IsNullOrEmpty(this.StationMonitorReportFileName))
                    {
                        this.Update("StationMonitorReportFileName", this.StationMonitorReportFileName);
                    }

                    if (this.StationMonitorSubmissionID > 0)
                    {
                        this.Update("StationMonitorSubmissionID", this.StationMonitorSubmissionID);
                    }

                    this.Update("Year", this.Year);
                    this.Update("Month", this.Month);
                    this.Update("DayOfMonth", this.DayOfMonth);
                }
            }

            return CMM.JSON.jsonWrite(true, this.StationMonitorReportID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.StationMonitorReportID.ToString());
        }
        public static string Remove(int stationMonitorReportID)
        {
            StationMonitorReport report = new StationMonitorReport(stationMonitorReportID);
            return report.Remove();
        }
        /*************************************************************************/


        public static StationMonitorReport[] ReportListByPersonnel(CMM.Personnel personnel)
        {
            //this will load all the reports that this user monitor
            string localFunction = "StationMonitorReport.ReportListByPersonnel";

            StationMonitorReport[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "StationMonitorReport_Process";
                data.AddParam("@Type", "station-monitor-report-list-by-user");
                data.AddParam("@Email", personnel.Email);
                dt = data.GetData(true, localFunction);
                reportList = new StationMonitorReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new StationMonitorReport();
                    reportList[counter].LoadRecord(row, localFunction);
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
        public string DownloadLink()
        {
            string link = "";

            link = Globals.StationMonitorReportWebPath() + this.StationMonitorReportFileName;
            return link;
        }


        public class ConnectAccess
        {

            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationMonitorReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                if (personnel.AllAccess)
                {
                    return true;
                }
                if (!personnel.StationMonitorReportAllAccess)
                {
                    return false;
                }
                return true;
            }



            public static StationMonitorReport[] FullReportList()
            {
                //this will load all the Reports
                string localFunction = "StationMonitorReport.FullReportList";

                StationMonitorReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "StationMonitorReport_Process";
                    data.AddParam("@Type", "station-monitor-report-full-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new StationMonitorReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new StationMonitorReport();
                        reportList[counter].LoadRecord(row, localFunction);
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
            public static StationMonitorReport[] FullPermissionReportList(Station[] validStationList)
            {
                //get all the reports
                StationMonitorReport[] reportList = FullReportList();

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    //get the report
                    StationMonitorReport report = reportList[reportCounter];
                    for (int stationCounter = 0; stationCounter < validStationList.Length; stationCounter++)
                    {
                        Station station = validStationList[stationCounter];
                        if (report.StationID == station.StationID)
                        {
                            report.ShowReport = true;
                            break;
                        }
                    }

                }

                //filter out all thee rports
                reportList = Array.FindAll(reportList, x => x.ShowReport == true);

                return reportList;

            }
            public static Station[] FullReportStationList()
            {
                //this gets all the available stations that have a report
                string localFunction = "StationMonitorReport.FullStationList";

                Station[] stationList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "StationMonitorReport_Process";
                    data.AddParam("@Type", "station-monitor-report-full-station-list");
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
                Station[] productStationList = FullReportStationList();

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.StationMonitorReportAllAccess);

                //return the list
                return filteredStationList;
            }

            public static StationMonitorReport[] GetReportList()
            {
                //get thye user
                int personnelID = Functions.ConnectUserID();
                Personnel personnel = new Personnel(personnelID);
                StationMonitorReport[] reportList = new StationMonitorReport[0];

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
                    case "personnel":
                        return StationMonitorReport.ReportListByPersonnel(personnel);
                }



                return reportList;
            }
            public static StationMonitorReport[] ReportListByStation(Personnel personnel, int stationID)
            {
                Station[] stationPermissionList = StationPermissionList(personnel);
                stationPermissionList = Array.FindAll(stationPermissionList, x => x.StationID == stationID);

                return FullPermissionReportList(stationPermissionList);
            }
            public static StationMonitorReport[] ReportListByFormat(Personnel personnel, int formatID)
            {
                Station[] stationPermissionList = StationPermissionList(personnel);
                stationPermissionList = Array.FindAll(stationPermissionList, x => x.FormatID == formatID);

                return FullPermissionReportList(stationPermissionList);
            }
            public static StationMonitorReport[] ReportListByMarket(Personnel personnel, int marketID)
            {
                Station[] stationPermissionList = StationPermissionList(personnel);
                stationPermissionList = Array.FindAll(stationPermissionList, x => x.MarketID == marketID);

                return FullPermissionReportList(stationPermissionList);
            }


        }

        public class SubmitRequest
        {

            public static string Submit(int personnelID, string toName, string toEmail, string stationName, string additionalNotes)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                if (string.IsNullOrEmpty(toName))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2770));
                }

                if (string.IsNullOrEmpty(toEmail))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2771));
                }

                if (string.IsNullOrEmpty(stationName))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2772));
                }

                Personnel personnel = new Personnel(personnelID);

                CMM.Email email = new Email(Email.CONNECT, 221);
                email.To = toEmail;
                email.CC = personnel.Email;
                email.From = personnel.Email;

                email.Subject = Functions.cmm_replace(email.Subject, "[STATION_NAME]", stationName);
                email.Message = Functions.cmm_replace(email.Message, "[STATION_NAME]", stationName);
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", toName);
                email.Message = Functions.cmm_replace(email.Message, "[SENDER_NAME]", personnel.Name);

                if (string.IsNullOrEmpty(additionalNotes))
                {
                    additionalNotes = "None";
                }
                email.Message = Functions.cmm_replace(email.Message, "[ADDITIONAL_INFORMATION]", additionalNotes);
                email.CriticalMassMediaAppID = CMM.StationMonitorReport.CriticalMassMediaAppID;
                email.Send();

                return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(2769));

            }
        }
        public class Template
        {
            public static string DownloadLink(int globalSettingID)
            {
                string link = "";
                string webPath = GlobalSettings.GetValue(287);
                string fileName = GlobalSettings.GetValue(globalSettingID);


                //get the file name 

                if (string.IsNullOrEmpty(fileName))
                {
                    return link;
                }

                link = webPath + fileName;
                return link;

            }

        }


        /*************************************************************************/
        public class ReadFiles
        {
            private const int CriticalMassMediaAppID = 116;


            public static string ProcessFiles()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(StationMonitorReport.CriticalMassMediaAppID);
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

                //first get a list of folders
                string processingFolder = GlobalSettings.GetValue(288);
                string storeFilesFolder = GlobalSettings.GetValue(289);
                Functions.DirectoryCreate(storeFilesFolder);

                string[] fileEntries = Directory.GetFiles(processingFolder, "*.pdf");
                foreach (string fileName in fileEntries)
                {

                    //get the file information
                    FileInfo fileInfo = new FileInfo(fileName);

                    try
                    { //clean up the file name so we can parse out information
                        string parseFileName = Functions.LowerCase(fileInfo.Name);
                        parseFileName = Functions.cmm_replace(parseFileName, ".pdf", ""); //get rid of the .pdf extension
                        parseFileName = Functions.cmm_replace(parseFileName, "  ", " "); //get rid of double spaces
                        parseFileName = Functions.cmm_replace(parseFileName, "  ", " "); //get rid of double spaces

                        //parse out the information
                        string[] fileNameSplit = Functions.Split(parseFileName, " ");
                        string stationName = fileNameSplit[0];

                        string date = Functions.cmm_date(fileNameSplit[1]);

                        int monthNumber = Functions.GetMonthNumber(date);
                        int year = Functions.GetYear(date);
                        int dayOfMonth = Functions.GetDayOfMonth(date);
                        string monthName = Functions.GetMonthName(monthNumber);

                        string time = fileNameSplit[2];

                        int stationID = Station.FindStation(stationName, false);

                        if (stationID > 0)
                        {
                            CMM.Station cmmStation = new Station(stationID);
                            cmmStation.Update("LastStationMonitorDate", Functions.cmm_date(date));

                            //rebuild report name
                            string reportName = monthNumber + "-" + dayOfMonth + "-" + year + " " + cmmStation.StationName + " Station Monitor (" + time + ")";
                            string reportFileName = reportName + ".pdf";
                            reportFileName = Functions.CleanFileNameForDownload(reportFileName);
                            reportFileName = Functions.cmm_replace(reportFileName, "-", "_");


                            //build the final location                 
                            string copyFullFilePath = storeFilesFolder + reportFileName;

                            //Add the record
                            StationMonitorReport addRecord = new StationMonitorReport();
                            addRecord.StationID = stationID;
                            addRecord.Year = year;
                            addRecord.DayOfMonth = dayOfMonth;
                            addRecord.Month = CMM.Functions.cmm_cint(monthNumber);
                            addRecord.StationMonitorReportName = reportName;
                            addRecord.StationMonitorReportFileName = reportFileName;
                            addRecord.Add();

                            if (addRecord.StationMonitorReportID > 0)
                            {
                                //copy the file
                                Functions.FileCopy(fileInfo.FullName, copyFullFilePath, true);
                            }
                        }

                    }
                    catch
                    {
                        string badSourceCopyFull = processingFolder + fileInfo.Name;
                        string badDestinationCopyFull = processingFolder + "bad files\\" + fileInfo.Name;

                        Functions.FileCopy(badSourceCopyFull, badDestinationCopyFull, true);

                    }


                }

                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion
                return "";
            }

        }


        public class LastMonitoredReport
        {

            public LastMonitoredReport() { }


            public static Station[] GetStationList()
            {
                //get list of iHeart stations

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Station[] stationList = new Station[0];
                int counter = 0;
                string localFunction = "StationMonitorReport.LastMonitoredReport.GetStationList";
                try
                {

                    data.StoredProcedure = "StationMonitorReport_Process";
                    data.AddParam("@Type", "station-monitor-report-most-recent-log");
                    dt = data.GetData(true, localFunction);
                    stationList = new Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        stationList[counter] = new Station();
                        stationList[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return stationList;

            }
            public static void CreateReport()
            {
                //get a list of the EVPP
                Personnel[] evPPList = Personnel.ListByJobTitle("EVPP");

                //for each EVPP
                for (int counter = 0; counter < evPPList.Length; counter++)
                {
                    Personnel personnel = evPPList[counter];

                    personnel = new Personnel(36353);

                    //get a list of all stations that are iHeart
                    Station[] stationList = GetStationList();

                    //now filter out the stations that the user has access to from the list of available stations
                    Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(stationList, personnel, false);

                    CMM.FileDownloadLog fileDownloadLog = CreateExcel(personnel, stationList);

                    CMM.Email email = new Email(Email.CONNECT, 235);
                    email.To = personnel.Email;
                    email.Subject = Functions.cmm_replace(email.Subject, "[DATE]", Functions.Today());
                    email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                    email.Message = Functions.cmm_replace(email.Message, "[LINK]", fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                    email.CriticalMassMediaAppID = StationMonitorReport.CriticalMassMediaAppID;
                    email.Send();

                    break;
                }

            }

            public static CMM.FileDownloadLog CreateExcel(Personnel personnel, Station[] stationList)
            {
                int personnelID = CMM.Functions.ConnectUserID();
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationMonitorReport.CriticalMassMediaAppID);

                //setup excel
                string excelFileName = "Last Monitored Station Log_" + Functions.DateTimeStamp() + ".xlsx";

                string filePath = Globals.ClientSaveAsPath() + personnelID + "//";
                Functions.DirectoryCreate(filePath);

                filePath += cmmApp.DownloadFileTypeFolder + "/";
                Functions.DirectoryCreate(filePath);

                string fullFilePathName = filePath + excelFileName;
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFilePathName, false);
                cmmExcel.SetUser(personnelID);
                cmmExcel.FreezeHeader();

                int rowIndex = -1;

                rowIndex++;
                cmmExcel.WriteCellHeader(rowIndex, 0, "Station", "station");
                cmmExcel.WriteCellHeader(rowIndex, 1, "Market", "market");
                cmmExcel.WriteCellHeader(rowIndex, 2, "Format", "format");
                cmmExcel.WriteCellHeader(rowIndex, 3, "Last\nMonitored", "", 200);

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station station = stationList[stationCounter];
                    CMM.Market market = new Market(station.MarketID);
                    CMM.Format format = new Format(station.FormatID);

                    string monitorDate = Functions.cmm_date(station.LastStationMonitorDate);
                    if (string.IsNullOrEmpty(monitorDate))
                    {
                        monitorDate = "N/A";
                    }
                    rowIndex++;

                    cmmExcel.WriteCellData(rowIndex, 0, station.StationName, "station");
                    cmmExcel.WriteCellData(rowIndex, 1, market.MarketName, "market");
                    cmmExcel.WriteCellData(rowIndex, 2, format.FormatName, "format");
                    cmmExcel.WriteCellData(rowIndex, 3, monitorDate, "date");
                    
                }




                cmmExcel.Save();


                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = StationMonitorReport.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;
            }
        }
    }
}
