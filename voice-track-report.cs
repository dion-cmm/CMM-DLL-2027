
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.MusicLabPreTesting;
using static CMM.TritonDigitalLog;

namespace CMM
{
    public class VoiceTrackReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 223; 
        /*************************************************************************/

        public int PersonnelID = 0;

        public string StartDate = "";
        public string EndDate = "";

        public VoiceTrackReport.Station[] StationList = null;
        public bool MultiStationReport = false;

        public bool ProcessValid = false;
        public string ProcessMessage = "";
        public int PersonnelFileDownloadID = 0;

        public VoiceTrackReport()
        { }

        public void BuildFullReport()
        {
            CMM.Station[] fullStationList = ConnectAccess.FullStationList();

            bool buildReport = false;
            for (int stationCounter = 0; stationCounter < fullStationList.Length; stationCounter++)
            {
                try
                {
                    int stationID = fullStationList[stationCounter].StationID;
                    
                    if (stationID == 12005)
                    {
                        buildReport = true;
                    }

                    if (buildReport)
                    {
                        this.StationList = new Station[1];
                        this.StationList[0] = new Station();
                        this.StationList[0].StationID = stationID;
                        this.StationList[0].StartDate = this.StartDate;
                        this.StationList[0].EndDate = this.EndDate;
                        this.MultiStationReport = false;
                        this.BuildReport(false);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                
            }

        }
        public void BuildReport(bool sendEmail)
        {
            for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
            {
                VoiceTrackReport.Station voiceTrackStation = this.StationList[stationCounter];

                CMM.Station cmmStation = new CMM.Station(voiceTrackStation.StationID);
                Console.WriteLine(cmmStation + " " + stationCounter + " of " + this.StationList.Length);

                CMM.CMMGSelectorServerStation cmmPrimarySelectorDatabase = new CMM.CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);
                string todaysDate = Functions.Today();

                //get the number of days (add one because the difference)
                int numDays = Functions.cmm_dateDiff(this.EndDate, this.StartDate);
                numDays++;

                //setup the date log
                voiceTrackStation.PrimaryDateLog = new DailyLog[numDays];

                /******************************************************/
                /* now do the primary log * /
                /******************************************************/
                for (int dayCounter = 0; dayCounter < voiceTrackStation.PrimaryDateLog.Length; dayCounter++)
                {
                    string currentDate = Functions.DateAdd(this.StartDate, "d", dayCounter);

                    voiceTrackStation.PrimaryDateLog[dayCounter] = new DailyLog();
                    voiceTrackStation.PrimaryDateLog[dayCounter].Date = currentDate;
                    voiceTrackStation.PrimaryDateLog[dayCounter].InitializeHourBlock();

                    //decide if we want to use a scheduler log or a airplay log
                    int dateDiff = Functions.cmm_dateDiff(todaysDate, currentDate, "d");
                    if (dateDiff <= 0)
                    {
                        voiceTrackStation.PrimaryDateLog[dayCounter].ValidRecord = true;
                        GSelectorScheduleLog[] schedulerLog = CMM.GSelectorScheduleLog.GetDataByGSelectorServerALL(cmmPrimarySelectorDatabase.GSelectorServerDatabaseID, currentDate);
                        voiceTrackStation.PrimaryDateLog[dayCounter].Logs = DailyLogRecord.ConvertSchedulerLog(currentDate, schedulerLog);
                    }

                }

                voiceTrackStation.PrimaryDateLog = Array.FindAll(voiceTrackStation.PrimaryDateLog, x => x.ValidRecord == true);


                /******************************************************/
                //combine into one big reocrd 
                /******************************************************/
                int totalRecords = 0;
                for (int dayCounter = 0; dayCounter < voiceTrackStation.PrimaryDateLog.Length; dayCounter++)
                {
                    totalRecords += voiceTrackStation.PrimaryDateLog[dayCounter].Logs.Length;
                }

                voiceTrackStation.PrimaryCompleteLogs = new DailyLogRecord[totalRecords];
                int recordCounter = -1;
                for (int dayCounter = 0; dayCounter < voiceTrackStation.PrimaryDateLog.Length; dayCounter++)
                {
                    DailyLog dailyLog = voiceTrackStation.PrimaryDateLog[dayCounter];

                    for (int logCounter = 0; logCounter < dailyLog.Logs.Length; logCounter++)
                    {
                        DailyLogRecord dailyLogRecord = dailyLog.Logs[logCounter];

                        recordCounter++;
                        voiceTrackStation.PrimaryCompleteLogs[recordCounter] = new DailyLogRecord();
                        voiceTrackStation.PrimaryCompleteLogs[recordCounter] = dailyLogRecord;
                    }
                }

                /******************************************************/
                //compute the daily counters
                /******************************************************/
                for (int dayCounter = 0; dayCounter < voiceTrackStation.PrimaryDateLog.Length; dayCounter++)
                {
                    DailyLog dailyLog = voiceTrackStation.PrimaryDateLog[dayCounter];

                    for (int logCounter = 0; logCounter < dailyLog.Logs.Length; logCounter++)
                    {
                        DailyLogRecord dailyLogRecord = dailyLog.Logs[logCounter];

                        int hourBlock = dailyLogRecord.HourTime;
                        dailyLog.HourBlock[hourBlock]++;
                    }
                }
            }
           
            Excel.GenerateExcel(this, sendEmail);

        }

     
   
        public class DailyLog
        {
            public string Date = "";
            public DailyLogRecord[] Logs = null;
            public bool ValidRecord = false;

            public int[] HourBlock = new int[24];


            public DailyLog()
            { }

            public void InitializeHourBlock()
            {
                for (int counter = 0; counter < this.HourBlock.Length; counter++)
                {
                    this.HourBlock[counter] = new int();
                    this.HourBlock[counter] = 0;
                }
            }
        }

        
        public class DailyLogRecord
        {
            //setup the fields
            public string StartDateTime = "";
            public string EndDateTime = "";

            public string VoiceTrackTitle = "";
            public string VoiceTrackID = "";

            //write out the time
            public string WriteLogDate = "";
            public string WriteLogStartTime = "";
            public string WriteLogEndTime = "";
            public double RunTime = 0;
            public int HourTime = 0;


            public bool ValidRecord = false;

            public DailyLogRecord() { }


            public static DailyLogRecord[] ConvertSchedulerLog(string logDate, CMM.GSelectorScheduleLog[] schedulerLogList)
            {

                schedulerLogList = Array.FindAll(schedulerLogList, x => x.IsVoiceTrack == true);                
                DailyLogRecord[] dailLogRecords = new DailyLogRecord[schedulerLogList.Length];


                for (int counter = 0; counter < dailLogRecords.Length; counter++)
                {
                    dailLogRecords[counter] = new DailyLogRecord();
                    DailyLogRecord logRecord = dailLogRecords[counter];

                    CMM.GSelectorScheduleLog schedulerLog = schedulerLogList[counter];

                    logRecord.VoiceTrackTitle = schedulerLog.VoiceTrackTitle;
                    logRecord.VoiceTrackID = schedulerLog.VoiceTrackID;
                    logRecord.WriteLogDate = logDate;

                    //for scheduler logs, need to add the date to the DateTime
                    logRecord.StartDateTime = logRecord.WriteLogDate + " " + schedulerLog.ScheduledTime;
                    logRecord.WriteLogStartTime = CMM.Functions.cmm_time(schedulerLog.ScheduledTime, true);
                    logRecord.HourTime = Functions.GetHour(logRecord.WriteLogStartTime);

                    int runTime = Functions.cmm_cint(logRecord.RunTime);
                    logRecord.EndDateTime = Functions.DateAdd(logRecord.StartDateTime, "seconds", runTime);
                    logRecord.WriteLogEndTime = CMM.Functions.cmm_time(logRecord.EndDateTime, true);
                    logRecord.ValidRecord = true;
                }

                return dailLogRecords;
            }
        }   
        public class Excel
        {

            public static void GenerateExcel(VoiceTrackReport report, bool sendEmail)
            {

                try
                {
                    CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(VoiceTrackReport.CriticalMassMediaAppID);

                    int rowIndex = 0;
                    int columnIndex = 0;
                    int maxColumnNumber = 0;
                    string stationFileName = "";

                    if (report.MultiStationReport == false)
                    {
                        stationFileName = "";

                        CMM.Station tempStation = new CMM.Station(report.StationList[0].StationID);
                        stationFileName = tempStation.StationName;
                    }
                    else
                    {
                        stationFileName = "Multi_Station";
                    }


                    string filePath = Globals.ClientSaveAsPath();

                    filePath += report.PersonnelID + "//";
                    Functions.DirectoryCreate(filePath);

                    filePath += cmmApp.DownloadFileTypeFolder + "//";
                    Functions.DirectoryCreate(filePath);

                    string fileName = stationFileName + "_VoiceTrackReport_" + Functions.DateTimeStamp() + ".xlsx";
                    fileName = Functions.CleanFileNameForDownload(fileName);
                    string fullFilePath = filePath + fileName;

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);

                    int workSheetCounter = -1;
                    for (int stationCounter= 0; stationCounter < report.StationList.Length; stationCounter++)
                    {
                        VoiceTrackReport.Station voiceTrackerStation = report.StationList[stationCounter];
                        CMM.Station cmmStation = new CMM.Station(voiceTrackerStation.StationID);

                        #region

                        CMM.VoiceTrackReport.DailyLogRecord[] logRecordList = voiceTrackerStation.PrimaryCompleteLogs;


                        /********************************************/
                        //Make sure there is a valid tab name
                        /********************************************/
                        #region
                        string tabName = cmmStation.StationName;
                        #endregion

                        /********************************************/
                        //Create or Add tab
                        /********************************************/
                        workSheetCounter++;
                        #region
                        if (workSheetCounter == 0)
                        {
                            cmmExcelFile.UpdateTabName(tabName);
                        }
                        else
                        {
                            cmmExcelFile.NewWorkSheet(workSheetCounter, tabName);
                        }
                        #endregion


                        rowIndex = -1;
                        /******************************/
                        //Summary Header Row
                        /******************************/
                        rowIndex++;
                        columnIndex = 0;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Hour Block", "", 65);
                        for (int dayCounter = 0; dayCounter < voiceTrackerStation.PrimaryDateLog.Length; dayCounter++)
                        {
                            DailyLog dailyLog = voiceTrackerStation.PrimaryDateLog[dayCounter];

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, CMM.Functions.cmm_date(dailyLog.Date), "date", 65);
                        }
                        columnIndex++;
                        maxColumnNumber = columnIndex;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Avg", "center", 65);



                        for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                        {
                            rowIndex++;
                            columnIndex = 0;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourCounter, "number");
                            int totalRecords = 0;
                            int numDays = 0;
                            for (int dayCounter = 0; dayCounter < voiceTrackerStation.PrimaryDateLog.Length; dayCounter++)
                            {
                                DailyLog dailyLog = voiceTrackerStation.PrimaryDateLog[dayCounter];
                                numDays++;
                                int numRecords = dailyLog.HourBlock[hourCounter];
                                totalRecords += numRecords;
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, numRecords, "number");
                            }
                            double hourAverage = Functions.cmm_divide(totalRecords, numDays);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourAverage, "one-decimal");

                        }


                        //two blank columns
                        int dataColumnStart = maxColumnNumber + 2;
                        rowIndex = 0;
                        /******************************/
                        //Data Header Row
                        /******************************/
                        #region
                        columnIndex = dataColumnStart;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Log\nStart Time", "", 190);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Date", "Date");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Hour", "hour");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "Tilte");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "ID", "ID");
                        #endregion

                        /******************************/
                        //Data
                        /******************************/
                        #region
                        for (int logCounter = 0; logCounter < logRecordList.Length; logCounter++)
                        {
                            CMM.VoiceTrackReport.DailyLogRecord logRecord = logRecordList[logCounter];

                            string writeStyleName = "";

                            rowIndex++;

                            //rank
                            columnIndex = dataColumnStart;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.WriteLogStartTime, "time", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "right");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.WriteLogDate, "date", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 90);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.HourTime, "", writeStyleName);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 65);
                            cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.VoiceTrackTitle, "artist", writeStyleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, logRecord.VoiceTrackID, "title", writeStyleName);

                        }
                        #endregion

                        #endregion
                    }



                    /***************************************************************************/
                    // NOTES
                    /***************************************************************************/
       //             workSheetCounter++; //increment to create new sheet
         //           cmmExcelFile.NewWorkSheet(workSheetCounter, "Notes");
           //         columnIndex = 0;
             //       rowIndex = -1;

               //     rowIndex++;
                 //   string writeMessage = "Notes";
                   // cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeMessage, "", 500);

                    //rowIndex++;
           //         writeMessage = "OMT and Callout Quintiles are colored using the Format Threshold Range";
             //       cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeMessage, "");

               //     rowIndex++;
                 //   writeMessage = "TAA Quinitles are colored using the Spoke Cluster value";
                   // cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeMessage, "");



                    //save the file
                    cmmExcelFile.Save();


                    /***************************************************************************/
                    //send email
                    /***************************************************************************/
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(report.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = VoiceTrackReport.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = fileName;
                    downloadLog.Update("FileName", downloadLog.FileName);

                    report.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    SendReportEmail(report, sendEmail);
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public static void SendReportEmail(VoiceTrackReport report, bool sendEmail)
            {
                if (!sendEmail)
                {
                    return;
                }
                //and who to send it to
                Personnel personnel = new Personnel(report.PersonnelID);
                string stationName = "";

                if (report.MultiStationReport ==  false)
                {
                    CMM.Station cmmStation = new CMM.Station(report.StationList[0].StationID);
                    stationName = cmmStation.StationName;
                }
                else
                {
                    stationName = "Multi Station";
                }

                //build the new email
                Email email = new Email(Email.CONNECT, 265);
                email.To = personnel.Email;


                //make updates to subject and message
                email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", stationName);

                //get the download log
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(report.PersonnelFileDownloadID);
                email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                email.Message = Functions.cmm_replace(email.Message, "[STATION]", stationName);
                email.CriticalMassMediaAppID = VoiceTrackReport.CriticalMassMediaAppID;
                email.Send();
            }

        }


        public class Station
        {
            public int StationID = 0;
            public SongStationGSelectorSettting[] PrimaryGSelectorSettings = null;

            public DailyLog[] PrimaryDateLog = null;
            public DailyLogRecord[] PrimaryCompleteLogs = null;
            public string StartDate = "";
            public string EndDate = "";

            public Station() { }

        }
        public class Connect
        {
            //****************************************************************************************************************
            //                                             ACCESS AND PERMISSIONS
            //****************************************************************************************************************
            #region

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(VoiceTrackReport.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                //if they have access
                if ((personnel.VoiceTrackReportAccess))
                {
                    return true;
                }

                //if they have access to the app, then they don't get access
                if (personnel.VoiceTrackReportAllAccess)
                {
                    return true;
                }

                return false;
            }

            public static CMM.Station[] FullStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] list = new CMM.Station[0];
                string localFunction = "VoiceTrackReport.FullStationList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "VoiceTrackReport_Processes";
                    data.AddParam("@Type", "voice-track-report-full-station-list");
                    dt = data.GetData(true, localFunction);
                    list = new CMM.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.Station();
                        list[counter].LoadRecord(row);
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

                return list;
            }
            public static CMM.Station[] StationPermissionList(Personnel personnel, CMM.Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.VoiceTrackReportAllAccess);

                //return the list
                return filteredStationList;

            }
            #endregion

        }
        public static void DionTest()
        {
            int personnelID = 36353;
            int stationID = 9360; //kaja-fm

            string startDate = Functions.Today();
            string endDate = Functions.DateAdd(startDate, "d", 7);


            VoiceTrackReport report = new VoiceTrackReport();
            report.PersonnelID = personnelID;
            report.EndDate = endDate;
            report.StartDate = startDate;
            report.StationList = new Station[2];
            report.StationList[0] = new Station();
            report.StationList[0].StationID = stationID;
            report.StationList[1] = new Station();
            report.StationList[1].StationID = 86; 
            report.MultiStationReport = true;
            report.BuildFullReport();
           // report.BuildReport(true);
        }
    }
}
