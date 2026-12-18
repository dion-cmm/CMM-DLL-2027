using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Data;
using System.Windows.Forms;
using static CMM.MediaMonitorsWebService;

namespace CMM
{

    public class MediaMonitorsWebService
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 180;
        /*************************************************************************/


        /****************************************************************************************************/
        public int ErrorCode = 7;
        public string ErrorMessage = "1";
        public string UserName = "";
        public string Password = "";
        /****************************************************************************************************/


        public MediaMonitorsWebService()
        {
            GlobalSettings mediaMonitorUserName = new GlobalSettings(245);
            GlobalSettings mediaMonitorPassword = new GlobalSettings(246);
            this.UserName = mediaMonitorUserName.GlobalSettingValue;
            this.Password = mediaMonitorPassword.GlobalSettingValue;
        }

        public static void ProcessStationList()
        {
            //---------------------------------------------------------------------------------
            //this funciton will call the MediaMonitor Service and download the most recent Station Log
            //---------------------------------------------------------------------------------

            MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();

            var webservice = new CMM.com.mediamonitors.data.Service1();

            DataSet dataSet = webservice.GetLicensedStations(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password);
            string xmlData = dataSet.GetXml();

            //get a list of the current stations in the cmm system
            MediaMonitorStation[] mediaMonitorStationList = MediaMonitorStation.List();
            MediaMonitorFormat[] mediaMonitorFormatList = MediaMonitorFormat.List();
            MediaMonitorMarket[] mediaMonitorMarketList = MediaMonitorMarket.List();

            //loop through
            for (int counter = 0; counter < dataSet.Tables.Count; counter++)
            {
                DataTable dataTable = dataSet.Tables[counter];

                for (int itemCounter = 0; itemCounter < dataTable.Rows.Count; itemCounter++)
                {
                    DataRow dataRow = dataTable.Rows[itemCounter];

                    int mediaMonitorStationID = CMM.Functions.cmm_cint(dataRow.ItemArray[0]);
                    string stationCalls = CMM.Functions.cmm_cstr(dataRow.ItemArray[1]);

                    string marketName = CMM.Functions.cmm_cstr(dataRow.ItemArray[2]);
                    string formatName = CMM.Functions.cmm_cstr(dataRow.ItemArray[3]);

                    MediaMonitorStation mediaMonitorStation = CMM.MediaMonitorStation.Find(mediaMonitorStationList, mediaMonitorStationID, stationCalls);
                    MediaMonitorFormat mediaMonitorFormat = CMM.MediaMonitorFormat.Find(mediaMonitorFormatList, formatName);
                    MediaMonitorMarket mediaMonitorMarket = CMM.MediaMonitorMarket.Find(mediaMonitorMarketList, marketName);

                    //if we can't find the format, let's add it
                    if ((mediaMonitorFormat.MediaMonitorFormatID == 0) && (!string.IsNullOrEmpty(formatName)))
                    {
                        mediaMonitorFormat = new MediaMonitorFormat();
                        mediaMonitorFormat.MediaMonitorFormatName = formatName;
                        mediaMonitorFormat.Add();

                        //reload the list
                        mediaMonitorFormatList = MediaMonitorFormat.List();
                    }

                    if ((mediaMonitorMarket.MediaMonitorMarketID == 0) && (!string.IsNullOrEmpty(marketName)))
                    {
                        mediaMonitorMarket = new MediaMonitorMarket();
                        mediaMonitorMarket.MediaMonitorMarketName = marketName;
                        mediaMonitorMarket.Add();

                        //reload the list
                        mediaMonitorMarketList = MediaMonitorMarket.List();
                    }

                    if ((mediaMonitorStation.MediaMonitorLogStationID == 0) && (mediaMonitorStationID > 0))
                    {
                        MediaMonitorStation addMediaMonitorStation = new MediaMonitorStation();

                        //get the cmm station id
                        CMM.Station findCMMStation = CMM.Station.FindStationExact_V2(stationCalls);

                        addMediaMonitorStation.MediaMonitorStationID = mediaMonitorStationID;
                        addMediaMonitorStation.StationCalls = stationCalls;
                        addMediaMonitorStation.StationID = findCMMStation.StationID;
                        addMediaMonitorStation.MediaMonitorMarketID = mediaMonitorMarket.MediaMonitorMarketID;
                        addMediaMonitorStation.MediaMonitorFormatID = mediaMonitorFormat.MediaMonitorFormatID;
                        addMediaMonitorStation.Add();

                        if ((addMediaMonitorStation.StationID > 0) && (addMediaMonitorStation.MediaMonitorLogStationID > 0))
                        {
                            CMM.Station.Update(addMediaMonitorStation.StationID, "MediaMonitorStationID", addMediaMonitorStation.MediaMonitorStationID);
                        }
                    }

                    if (mediaMonitorStation.MediaMonitorFormatID != mediaMonitorFormat.MediaMonitorFormatID)
                    {
                        //7.1.25 - if the override is true, then we don't want to do it
                        if (!mediaMonitorStation.DontAutoUpdateFormat)
                        {
                            mediaMonitorStation.Update("MediaMonitorFormatID", mediaMonitorFormat.MediaMonitorFormatID);
                            mediaMonitorStation.Update("LastUpdated", "getdate()");
                        }
                    }

                    if (mediaMonitorStation.MediaMonitorMarketID != mediaMonitorMarket.MediaMonitorMarketID)
                    {
                        if (!mediaMonitorStation.DontAutoUpdateMarket)
                        {
                            mediaMonitorStation.Update("MediaMonitorMarketID", mediaMonitorMarket.MediaMonitorMarketID);
                            mediaMonitorStation.Update("LastUpdated", "getdate()");
                        }

                    }
                }
            }
        }

        public static string FormatDate(DateTime dateTime)
        {
            //---------------------------------------------------------------------------------
            //this function formats the date/time so it works properly in the MediaMonitor calls
            //---------------------------------------------------------------------------------

            string newDate = dateTime.ToString("yyyy-MM-dd HH:mm:ss");

            return newDate;
        }
        public static void ProcessRequestedLogs()
        {

            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorsWebService.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return;
            }
            #endregion

            //get a list of logs
            MediaMonitorLog.ProcessLog[] processLogList = MediaMonitorLog.ProcessLog.ListToProcess();
            MediaMonitorsMediabaseMatchup[] mediabaseSongList = MediaMonitorsMediabaseMatchup.List();

            for (int counter = 0; counter < processLogList.Length; counter++)
            {
                MediaMonitorLog.ProcessLog processLog = processLogList[counter];

                //reload to make sure another process didn't run it
                processLog = new MediaMonitorLog.ProcessLog(processLog.MediaMonitorProcessLogID);
                if (string.IsNullOrEmpty(processLog.ProcessStartedTime))
                {
                    processLog.Update("ProcessStartedTime", "getdate()");

                    bool processed = ProcessStationLog(processLog.MediaMonitorStationID, processLog.StartDate, processLog.EndDate, ref mediabaseSongList);
                    if (processed)
                    {
                        processLog.Update("ProcessCompleted", "getdate()");
                        Personnel personnel = new Personnel(processLog.PersonnelID);
                        MediaMonitorStation mediaMonitorStation = MediaMonitorStation.GetByStationID(processLog.MediaMonitorStationID);

                        CMM.Email email = new CMM.Email(Email.CONNECT, 196);
                        email.To = personnel.Email;
                        email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", mediaMonitorStation.StationCalls);
                        email.Message = Functions.cmm_replace(email.Message, "[STATION]", mediaMonitorStation.StationCalls);
                        email.Message = Functions.cmm_replace(email.Message, "[STARTDATE]", Functions.cmm_date(processLog.StartDate));
                        email.Message = Functions.cmm_replace(email.Message, "[ENDDATE]", Functions.cmm_date(processLog.EndDate));
                        email.Send();
                    }
                }
            }
        }

        public static bool ProcessStationLog(int mediaMonitorStationID, string processStartDate, string processEndDate, ref MediaMonitorsMediabaseMatchup[] mediabaseSongList)
        {
            MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();
            var webservice = new CMM.com.mediamonitors.data.Service1();
            bool recordsProcessed = false;

            try
            {
                //make sure we have a valid date
                if (!Functions.IsDate(processStartDate))
                {
                    return recordsProcessed;
                }

                if (mediabaseSongList == null)
                {
                    mediabaseSongList = MediaMonitorsMediabaseMatchup.List();
                }
                //get easy variables to work with for the date
                int processStartYear = Functions.GetYear(processStartDate);
                int processStartMonth = Functions.GetMonthNumber(processStartDate);
                int processStartDay = Functions.GetDayOfMonth(processStartDate);

                int processEndYear = Functions.GetYear(processEndDate);
                int processEndMonth = Functions.GetMonthNumber(processEndDate);
                int processEndDay = Functions.GetDayOfMonth(processEndDate);

                //create the start/end variables based on the dates above
                DateTime startDate = new DateTime(processStartYear, processStartMonth, processStartDay, 00, 00, 0);
                DateTime endDate = new DateTime(processEndYear, processEndMonth, processEndDay, 23, 59, 59);

                //get the formatted date that works best with MediaMonitors 
                string formatStartDate = FormatDate(startDate);
                string formatEndDate = FormatDate(endDate);

                //remove any previous records
                CMM.MediaMonitorLog.RemoveByStationAndDate(mediaMonitorStationID, formatStartDate, formatEndDate);

                //Now run the web call and convert it to XML
                DataSet dataSet2 = webservice.GetAirPlaySnapshotString(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password, mediaMonitorStationID, formatStartDate, formatEndDate);
                string xmlData2 = dataSet2.GetXml();

                MediaMonitorLog[] mediaMonitorsLogs = new MediaMonitorLog[0];
                bool foundData = false;

                for (int tableCounter = 0; tableCounter < dataSet2.Tables.Count; tableCounter++)
                {
                    DataTable dataTable = dataSet2.Tables[tableCounter];

                    string tableName = Functions.LowerCase(dataTable.TableName);
                    if (tableName == "table3")
                    {
                        foundData = true;

                        mediaMonitorsLogs = new MediaMonitorLog[dataTable.Rows.Count];
                        int logCounter = -1;

                        for (int rowCounter = 0; rowCounter < dataTable.Rows.Count; rowCounter++)
                        {
                            DataRow dataRow = dataTable.Rows[rowCounter];

                            logCounter++;
                            mediaMonitorsLogs[logCounter] = new MediaMonitorLog();
                            mediaMonitorsLogs[logCounter].MediaMonitorStationID = mediaMonitorStationID;

                            for (int columnCounter = 0; columnCounter < dataRow.ItemArray.Length; columnCounter++)
                            {
                                string columnData = Functions.cmm_cstr(dataRow.ItemArray[columnCounter]);

                                string columnName = dataTable.Columns[columnCounter].ColumnName;

                                switch (columnName)
                                {
                                    case "type":
                                        mediaMonitorsLogs[logCounter].Type = columnData;
                                        break;
                                    case "start_time":
                                        mediaMonitorsLogs[logCounter].StartTime = columnData;
                                        break;
                                    case "end_time":
                                        mediaMonitorsLogs[logCounter].EndTime = columnData;
                                        break;
                                    case "title_id":
                                        mediaMonitorsLogs[logCounter].TitleID = Functions.cmm_cint(columnData);
                                        break;
                                    case "aircheck_id":
                                        mediaMonitorsLogs[logCounter].AircheckID = Functions.cmm_cint(columnData);
                                        //     GetCreativeAircheckID(columnData);
                                        break;
                                    case "BuyType":
                                        mediaMonitorsLogs[logCounter].BuyType = columnData;
                                        break;
                                    case "meta_title_id":
                                        mediaMonitorsLogs[logCounter].MetaTitleID = Functions.cmm_cint(columnData);
                                        break;
                                    case "CreativeID":
                                        mediaMonitorsLogs[logCounter].CreativeID = columnData;
                                        break;
                                    case "MMICreativeID":
                                        mediaMonitorsLogs[logCounter].MMICreativeID = Functions.cmm_cint(columnData);
                                        break;
                                    case "Account/Title":
                                        mediaMonitorsLogs[logCounter].AccountTitle = columnData;
                                        break;
                                    case "Parent/Artist":
                                        mediaMonitorsLogs[logCounter].ParentArtist = columnData;
                                        break;
                                    case "ClassID":
                                        mediaMonitorsLogs[logCounter].ClassID = Functions.cmm_cint(columnData);
                                        break;
                                    case "Class":
                                        mediaMonitorsLogs[logCounter].Class = columnData;
                                        break;

                                }
                            }
                        }
                    }

                    if (tableName == "table1")
                    {
                        foundData = true;
                    }
                }

                //if we have some data
                if (mediaMonitorsLogs != null)
                {
                    if (mediaMonitorsLogs.Length > 0)
                    {
                        Console.WriteLine("----" + mediaMonitorsLogs.Length + " log(s)");
                        recordsProcessed = true;

                        for (int recordCounter = 0; recordCounter < mediaMonitorsLogs.Length; recordCounter++)
                        {
                            bool newRecord = false;
                            int mediabaseSongID = 0;

                            MediaMonitorLog monitorLog = mediaMonitorsLogs[recordCounter];
                            monitorLog.StartTime = Functions.cmm_cstr(Functions.cmm_datetime(monitorLog.StartTime));
                            monitorLog.EndTime = Functions.cmm_cstr(Functions.cmm_datetime(monitorLog.EndTime));

                            if (monitorLog.Type == "M")
                            {
                                //see if we can find it in the master list
                                mediabaseSongID = CMM.MediaMonitorsMediabaseMatchup.Find(mediabaseSongList, monitorLog.TitleID.ToString());

                                //if we can't find it, let's try and go get it
                                if (mediabaseSongID == 0)
                                {
                                    Console.WriteLine("-------Bad Title ID:" + monitorLog.TitleID);
                                    mediabaseSongID = MScoreWebService.GetMediabaseSongID(monitorLog.TitleID.ToString());
                                    if ((mediabaseSongID > 0) || (mediabaseSongID == -1))
                                    {
                                        mediabaseSongList = MediaMonitorsMediabaseMatchup.AddToArray(mediabaseSongList, monitorLog.TitleID.ToString(), mediabaseSongID);
                                    }
                                }
                                if (mediabaseSongID == -1)
                                {
                                    mediabaseSongID = 0;


                //                    mediabaseSongID = CMM.Song.FindAlternateMatch(monitorLog.ParentArtist, monitorLog.AccountTitle);
                  //                  CMM.Song cmmSong = CMM.Song.FindMatch(monitorLog.ParentArtist, monitorLog.AccountTitle);
                                }
                                monitorLog.MediabaseSongID = mediabaseSongID;

                            }
                            //add the log
                            monitorLog.Add();

                        }
                    }
                    else
                    {
                        if ((foundData) && (1 == 2))
                        {
                            DateTime noRecordStartDate = startDate.AddMinutes(1);
                            DateTime noRecordEndtDate = startDate.AddMinutes(2);

                            MediaMonitorLog monitorLog = new MediaMonitorLog();
                            monitorLog.MediaMonitorStationID = mediaMonitorStationID;
                            monitorLog.StartTime = noRecordStartDate.ToString();
                            monitorLog.EndTime = noRecordEndtDate.ToString();
                            monitorLog.Type = "X";
                            monitorLog.AccountTitle = "NO RECORDS";
                            monitorLog.Add();
                            recordsProcessed = true;
                        }
                    }
                }
                else
                {
                    //add single record
                    if ((foundData) && (1 == 2))
                    {
                        DateTime noRecordStartDate = startDate.AddMinutes(1);
                        DateTime noRecordEndtDate = startDate.AddMinutes(2);
                        MediaMonitorLog monitorLog = new MediaMonitorLog();
                        monitorLog.MediaMonitorStationID = mediaMonitorStationID;
                        monitorLog.StartTime = noRecordStartDate.ToString();
                        monitorLog.EndTime = noRecordEndtDate.ToString();
                        monitorLog.Type = "X";
                        monitorLog.AccountTitle = "NO RECORDS";
                        monitorLog.Add();
                        recordsProcessed = true;
                    }
                }

            }
            catch (Exception ex)
            {
                recordsProcessed = false;
                Console.WriteLine(ex.Message);
            }


            return recordsProcessed;

        }

        public static void RunHistoricalLogs_OLD()
        {
            int processingCounter = 0;
            MediaMonitorsMediabaseMatchup[] mediabaseMatchupList = null;

            //check to see if it's before 6am.
            //if so, then don't run the logs
            #region
            DateTime timeNow = DateTime.Now;
            int hourOfDay = timeNow.Hour;
            if (hourOfDay < 6)
            {
                //Reset the "InProcess" value
                CMM.MediaMonitorStation.ResetInProcess();
                return;
            }
            #endregion

            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(MediaMonitorsWebService.CriticalMassMediaAppID);
            cmmProcessingApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.UpdateProcessingLog(false, false);
                return;
            }
            cmmProcessingApp.TagStartingProcess();
            #endregion


            //get list of media monitor stations we want to process
            CMM.MediaMonitorStation[] mediaMonitorStationList = MediaMonitorStation.ListToProcess();

            //get rid of any that have processed today
            mediaMonitorStationList = Array.FindAll(mediaMonitorStationList, x => x.ProcessedToday == false);
            mediaMonitorStationList = Array.FindAll(mediaMonitorStationList, x => x.CurrentlyProcessing == false);

            //update log
            cmmProcessingApp.CurrentProcessingMessage = "Try and Process " + mediaMonitorStationList.Length + " Station(s)";
            cmmProcessingApp.UpdateProcessingLog();

            for (int stationCounter = 0; stationCounter < mediaMonitorStationList.Length; stationCounter++)
            {
                //get reference to the station
                CMM.MediaMonitorStation mediaMonitorStation = mediaMonitorStationList[stationCounter];

                //if it's not already process, we can continue
                if (!mediaMonitorStation.CurrentlyProcessing)
                {
                    Console.WriteLine(mediaMonitorStation.StationCalls + " | " + (stationCounter + 1) + " of " + mediaMonitorStationList.Length);
                    cmmProcessingApp.UpdateProcessingLog();

                    //check every station, in case we want to shut off the process 1.18.24
                    int maxStationsToProcess = CMM.Functions.cmm_cint(GlobalSettings.GetValue(252));

                    //don't process more than we want
                    if (processingCounter >= maxStationsToProcess)
                    {
                        break;
                    }

                    //1.18.24 - added process to check duplicates
                    DuplicateStationRecordLog.ProcessDuplicateStationRecord(mediaMonitorStation.MediaMonitorStationID);


                    //get lis of datess
                    //CMM.MediaMonitorLog.LogHistory[] logHistory = CMM.MediaMonitorLog.LogHistory.GetLogHistory(mediaMonitorStation.MediaMonitorStationID);

                    MissingRecords[] missingRecordList = MissingRecords.List(mediaMonitorStation.MediaMonitorStationID);

                    //only if we have records, do we want to process
                    if (missingRecordList.Length > 0)
                    {
                        //increment the processing counter
                        processingCounter++;

                        //mark it as being processed, only do that inside the > 0 so it doesn't do it everytime
                        mediaMonitorStation.Update("CurrentlyProcessing", true);

                        for (int recordCounter = 0; recordCounter < missingRecordList.Length; recordCounter++)
                        {
                            MissingRecords missingRecord = missingRecordList[recordCounter];

                            cmmProcessingApp.CurrentProcessingMessage = "Option #" + processingCounter + " | Station # " + stationCounter + " of " + mediaMonitorStationList.Length + " | " + mediaMonitorStation.StationCalls + "; " + missingRecord.RecordDate;
                            cmmProcessingApp.UpdateProcessingLog();

                            ProcessStationLog(mediaMonitorStation.MediaMonitorStationID, missingRecord.RecordDate, missingRecord.RecordDate, ref mediabaseMatchupList);
                        }

                        CMM.MediaMonitorLog.UpdateLastUpdated(mediaMonitorStation.MediaMonitorStationID);

                    }

                    //mark it so it ran today
                    mediaMonitorStation.Update("ProcessedToday", true);
                    mediaMonitorStation.Update("CurrentlyProcessing", false);
                }
            }


            //finish the application
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process Completed (" + processingCounter + " Stations)";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion
        }

        public static void RunHistoricalLogs(string releaseDate = "")
        {
            /**************************************************************/
            //variables
            /**************************************************************/
            CMM.NielsenCalendar[] nielsenCalendarList = new NielsenCalendar[0];
            int numStationsProcessed = 0;


            /**************************************************************/
            //check to see if it's before 2am.
            //don't run until 2am
            /**************************************************************/
            #region
            DateTime timeNow = DateTime.Now;
            int hourOfDay = timeNow.Hour;
            if ((hourOfDay < 2) || (hourOfDay > 20))
            {
                //Reset the "InProcess" value
                CMM.MediaMonitorStation.ResetInProcess();
                return;
            }
            #endregion


            /**************************************************************/
            //find the release date by calculating two days from today
            //if a release date isn't passed in
            /**************************************************************/
            if (string.IsNullOrEmpty(releaseDate))
            {
                string todaysDate = Functions.Today();
                releaseDate = Functions.DateAdd(todaysDate, "d", 2);
            }

            /**************************************************************/
            //setup the application 
            /**************************************************************/
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(MediaMonitorsWebService.CriticalMassMediaAppID);
            cmmProcessingApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.UpdateProcessingLog(false, false);
                return;
            }
            cmmProcessingApp.TagStartingProcess();
            #endregion

            /**************************************************************/
            //Get list of calendars for the release date
            /**************************************************************/            
            nielsenCalendarList = CMM.NielsenCalendar.GetCalendarsBasedOnReleaseDate(releaseDate);
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek != 4); //Get Rid of Week 4

            /**************************************************************/
            //if there are no Calendars then there is nothing to do
            /**************************************************************/
            if (nielsenCalendarList.Length == 0)
            {
                return;
            }

            /**************************************************************/
            //loop through all the calendars
            /**************************************************************/
            for (int calendarCounter = 0; calendarCounter < nielsenCalendarList.Length; calendarCounter++)
            {
                //get reference to the calendar
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[calendarCounter];

                //because two groups could be released on same day
                //need to see which gropus this release date is for
                bool isGroup1 = nielsenCalendar.GetGroupBasedOnDate(releaseDate, 1);
                bool isGroup2 = nielsenCalendar.GetGroupBasedOnDate(releaseDate, 2);
                bool isGroup3 = nielsenCalendar.GetGroupBasedOnDate(releaseDate, 3);
                bool isGroup4 = nielsenCalendar.GetGroupBasedOnDate(releaseDate, 4);

                //for each group, run the historical logs
                if (isGroup1)
                {
                    numStationsProcessed = RunHistoricalLogs(cmmProcessingApp, nielsenCalendar, 1, numStationsProcessed);
                }

                if (isGroup2)
                {
                    numStationsProcessed = RunHistoricalLogs(cmmProcessingApp, nielsenCalendar, 2, numStationsProcessed);
                }

                if (isGroup3)
                {
                    numStationsProcessed = RunHistoricalLogs(cmmProcessingApp, nielsenCalendar, 3, numStationsProcessed);
                }

                if (isGroup4)
                {
                    numStationsProcessed = RunHistoricalLogs(cmmProcessingApp, nielsenCalendar, 4, numStationsProcessed);
                }

            }

            /**************************************************************/
            //finish the application
            /**************************************************************/
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

        }
        public static int RunHistoricalLogs(CMM.CriticalMassMediaApp cmmApp, CMM.NielsenCalendar nielsenCalendar, int groupNumber, int numStationsProcessed)
        {
            /**************************************************************/
            //setup some variables
            /**************************************************************/
            #region
            MediaMonitorsMediabaseMatchup[] mediabaseMatchupList = null;
            CMM.MediaMonitorStation[] mediaMonitorStationList = null;
            #endregion

            /**************************************************************/
            //get list of media monitor stations we want to process
            /**************************************************************/
            mediaMonitorStationList = MediaMonitorStation.ListToProcessByPPMGroup(groupNumber);
            mediaMonitorStationList = Array.FindAll(mediaMonitorStationList, x => x.CurrentlyProcessing == false);

            /**************************************************************/
            //update log
            /**************************************************************/
            cmmApp.CurrentProcessingMessage = "Try and Process " + mediaMonitorStationList.Length + " Station(s)";
            cmmApp.UpdateProcessingLog();

            /**************************************************************/
            //loop through all the stations
            /**************************************************************/
            for (int stationCounter = 0; stationCounter < mediaMonitorStationList.Length; stationCounter++)
            {
                /**************************************************************/
                //get reference to the station
                /**************************************************************/
                CMM.MediaMonitorStation mediaMonitorStation = mediaMonitorStationList[stationCounter];

                /**************************************************************/
                //if it's not already process, we can continue
                /**************************************************************/
                if (!mediaMonitorStation.CurrentlyProcessing)
                {
                    /**************************************************************/
                    //Update Log Process
                    /**************************************************************/
                    Console.WriteLine(mediaMonitorStation.StationCalls + " | " + (stationCounter + 1) + " of " + mediaMonitorStationList.Length);
                    cmmApp.CurrentProcessingMessage = mediaMonitorStation.StationCalls + " | " + (stationCounter + 1) + " of " + mediaMonitorStationList.Length;
                    cmmApp.UpdateProcessingLog();

                    /**************************************************************/
                    //check every station, in case we want to shut off the process 1.18.24
                    /**************************************************************/
                    int maxStationsToProcess = CMM.Functions.cmm_cint(GlobalSettings.GetValue(252));

                    /**************************************************************/
                    //don't process more than we want
                    /**************************************************************/
                    if (numStationsProcessed >= maxStationsToProcess)
                    {
                        break;
                    }

                    /**************************************************************/
                    //1.18.24 - added process to check duplicates
                    /**************************************************************/
                    DuplicateStationRecordLog.ProcessDuplicateStationRecord(mediaMonitorStation.MediaMonitorStationID);

                    /**************************************************************/
                    //only if we have records, do we want to process
                    /**************************************************************/
                    numStationsProcessed++;
                    bool processSuccess = ProcessStationLog(mediaMonitorStation.MediaMonitorStationID, nielsenCalendar.WeekStartDate, nielsenCalendar.WeekEndDate, ref mediabaseMatchupList);

                    /**************************************************************/
                    //if the process was successful, update last Updated
                    /**************************************************************/
                    if (processSuccess)
                    {
                        CMM.MediaMonitorLog.UpdateLastUpdated(mediaMonitorStation.MediaMonitorStationID);
                        mediaMonitorStation.Update("ProcessedToday", true);
                    }

                    /**************************************************************/
                    //regardless turn off the currently processing
                    /**************************************************************/
                    mediaMonitorStation.Update("CurrentlyProcessing", false);

                }
            }

            /**************************************************************/
            //return # of stations processed
            /**************************************************************/
            return numStationsProcessed;

        }


        public static string GetMediaMonitorMeterLog(ref DataSet dataSet, int mediaMonitorPanelID, int mediaMonitorStationID, string weekStartDate, string weekEndDate, TallyDayPartStandard dayPart)
        {
            //******************************************************************
            // Variables to Use
            //******************************************************************
            #region
            string errorMessage = "";
            int returnValue = 0;
            string xmlData = "";
            string processingMessage = "";

            CMM.TallyDayPartQuarterHour startQuarterHour = new TallyDayPartQuarterHour(dayPart.StartTallyDayPartQuarterHourID);
            DateTime startQuarterHourStartTime = startQuarterHour.CreateDate();

            CMM.TallyDayPartQuarterHour endQuarterHour = new TallyDayPartQuarterHour(dayPart.EndTallyDayPartQuarterHourID);
            DateTime endQuarterHourStartTime = endQuarterHour.CreateDate();
            //for end, we need to subtract 1 second
            endQuarterHourStartTime = endQuarterHourStartTime.AddSeconds(-1);

            #endregion

            //******************************************************************
            //setup the date/time fields
            //******************************************************************
            #region
            string processStartDate = weekStartDate;
            string processEndDate = weekEndDate;

            //get easy variables to work with for the date
            int processStartYear = Functions.GetYear(processStartDate);
            int processStartMonth = Functions.GetMonthNumber(processStartDate);
            int processStartDay = Functions.GetDayOfMonth(processStartDate);

            int processEndYear = Functions.GetYear(processEndDate);
            int processEndMonth = Functions.GetMonthNumber(processEndDate);
            int processEndDay = Functions.GetDayOfMonth(processEndDate);

            //create the start/end variables based on the dates above
            DateTime startDate = new DateTime(processStartYear, processStartMonth, processStartDay, startQuarterHourStartTime.Hour, startQuarterHourStartTime.Minute, startQuarterHourStartTime.Second);
            DateTime endDate = new DateTime(processEndYear, processEndMonth, processEndDay, endQuarterHourStartTime.Hour, endQuarterHourStartTime.Minute, endQuarterHourStartTime.Second);

            //get the formatted date that works best with MediaMonitors 
            string formatStartDate = Functions.FormatMediaMonitorDate(startDate);
            string formatEndDate = Functions.FormatMediaMonitorDate(endDate);

            string startTime = Functions.cmm_leadingZeros(startQuarterHourStartTime.Hour, 2) + ":" + Functions.cmm_leadingZeros(startQuarterHourStartTime.Minute, 2);
            string endTime = Functions.cmm_leadingZeros(endQuarterHourStartTime.Hour, 2) + ":" + Functions.cmm_leadingZeros(endQuarterHourStartTime.Minute, 2);
            #endregion


            if ((mediaMonitorPanelID == 0) && (mediaMonitorStationID == 0))
            {
                processingMessage += "WebService Issue Message (No Station/Panel);  PanelID (" + mediaMonitorPanelID + "); StationID (" + mediaMonitorStationID + "); Start Date (" + Functions.cmm_date(startDate) + "); End Date (" + Functions.cmm_date(endDate) + ")<br>";
                return processingMessage;
            }


            //******************************************************************
            //reference the web call and get the data
            //******************************************************************
            #region
            try
            {

                MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();
                var webservice = new CMM.com.mediamonitors.dataMScore.MscoreWS();
                returnValue = webservice.GetAvgPanelists(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password, formatStartDate, formatEndDate, startTime, endTime, mediaMonitorStationID, mediaMonitorPanelID, out errorMessage, out dataSet);
                xmlData = dataSet.GetXml();
                switch (returnValue)
                {
                    case 0:
                        //good to go
                        break;
                    case 4:
                        //Your panel contains one or more stations where data does not exist 
                        break;
                    default:
                        processingMessage += "WebService Issue Message (" + errorMessage + " Return Value (" + returnValue + "));  PanelID (" + mediaMonitorPanelID + "); StationID (" + mediaMonitorStationID + "); Start Date (" + Functions.cmm_date(startDate) + "); End Date (" + Functions.cmm_date(endDate) + ")<br>";
                        break;
                }
            }
            catch
            {
                //if it times out,  return nothing
                return "";

            }
            #endregion

            //return processing message if one exists
            //this will also return the DATASET
            return processingMessage;
        }


        public static bool DionTestGetLog(int mediaMonitorStationID, string processStartDate, string processEndDate)
        {
            MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();
            var webservice = new CMM.com.mediamonitors.data.Service1();

            bool recordsProcessed = false;

            try
            {


                //get easy variables to work with for the date
                int processStartYear = Functions.GetYear(processStartDate);
                int processStartMonth = Functions.GetMonthNumber(processStartDate);
                int processStartDay = Functions.GetDayOfMonth(processStartDate);

                int processEndYear = Functions.GetYear(processEndDate);
                int processEndMonth = Functions.GetMonthNumber(processEndDate);
                int processEndDay = Functions.GetDayOfMonth(processEndDate);

                //create the start/end variables based on the dates above
                DateTime startDate = new DateTime(processStartYear, processStartMonth, processStartDay, 00, 00, 0);
                DateTime endDate = new DateTime(processEndYear, processEndMonth, processEndDay, 23, 59, 59);

                //get the formatted date that works best with MediaMonitors 
                string formatStartDate = FormatDate(startDate);
                string formatEndDate = FormatDate(endDate);

                //Now run theweb calls
                DataSet dataSet2 = webservice.GetAirPlaySnapshotString(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password, mediaMonitorStationID, formatStartDate, formatEndDate);
                string xmlData2 = dataSet2.GetXml();

                MediaMonitorLog[] mediaMonitorsLogs = new MediaMonitorLog[0];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }


            return recordsProcessed;

        }

        public class MissingRecords
        {
            public string RecordDate = "";

            public MissingRecords()
            {

            }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "BadRecords.LoadRecord(" + function + ")";

                try
                {
                    this.RecordDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Date", localFunction));
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static MissingRecords[] List(int mediaMonitorStationID)
            {
                string localFunction = "MissingRecords.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                MissingRecords[] list = null;

                try
                {
                    data.StoredProcedure = "MediaMonitorLog_Process";
                    data.AddParam("@Type", "media-monitor-log-missing-records");
                    data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                    dt = data.GetData(true, localFunction);
                    list = new MissingRecords[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new MissingRecords();
                        list[rowCounter].LoadRecord(row, localFunction);
                        rowCounter++;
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

                return list;
            }


        }
    }

    public class MediaMonitorsMediabaseMatchup
    {
        public string TitleID = "";
        public int MediabaseSongID = 0;

        public MediaMonitorsMediabaseMatchup()
        {

        }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediaMonitorLog.LoadRecord(" + function + ")";

            try
            {
                this.TitleID = DatabaseConnect.DataRowField(row, "TitleID", localFunction);
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static MediaMonitorsMediabaseMatchup[] List()
        {
            string localFunction = "MediaMonitorsMediabaseMatchup.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorsMediabaseMatchup[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-mediabase-id-matchup");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorsMediabaseMatchup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorsMediabaseMatchup();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }

        public static void Update(string titleID, int mediabaseSongID)
        {
            string localFunction = "MediaMonitorsMediabaseMatchup.Update()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-mediabase-id-matchup-update");
                data.AddParam("@TitleID", titleID);
                data.AddParam("@MediabaseSongID", mediabaseSongID);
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

        public static int Find(MediaMonitorsMediabaseMatchup[] mediaMonitorsMediabaseMatchupList, string titleID)
        {
            int mediabaseSongID = 0;

            for (int counter = 0; counter < mediaMonitorsMediabaseMatchupList.Length; counter++)
            {
                MediaMonitorsMediabaseMatchup matchupRecord = mediaMonitorsMediabaseMatchupList[counter];

                if (matchupRecord.TitleID == titleID)
                {
                    return matchupRecord.MediabaseSongID;
                }
            }

            return mediabaseSongID;

        }

        public static MediaMonitorsMediabaseMatchup[] AddToArray(MediaMonitorsMediabaseMatchup[] matchUpList, string titleID, int mediabaseSongID)
        {
            MediaMonitorsMediabaseMatchup[] newMatchupList = new MediaMonitorsMediabaseMatchup[matchUpList.Length + 1];

            int recordCounter = -1;

            for (int counter = 0; counter < matchUpList.Length; counter++)
            {
                recordCounter++;
                newMatchupList[recordCounter] = matchUpList[counter];
            }

            recordCounter++;
            newMatchupList[recordCounter] = new MediaMonitorsMediabaseMatchup();
            newMatchupList[recordCounter].TitleID = titleID;
            newMatchupList[recordCounter].MediabaseSongID = mediabaseSongID;

            return newMatchupList;


        }
    }

    public class DuplicateStationRecordLog
    {
        public int Year = 0;
        public int Month = 0;
        public int Day = 0;

        public DuplicateStationRecordLog()
        {

        }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "DuplicateStationRecordLog.LoadRecord(" + function + ")";

            try
            {
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                this.Day = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Day", localFunction));
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static DuplicateStationRecordLog[] List(int mediaMonitorStationID)
        {
            string localFunction = "DuplicateStationRecordLog.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            DuplicateStationRecordLog[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-duplicate-station-date");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                dt = data.GetData(true, localFunction);
                list = new DuplicateStationRecordLog[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new DuplicateStationRecordLog();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }

        public static void ProcessDuplicateStationRecord(int mediaMonitorStationID)
        {
            DuplicateStationRecordLog[] duplicateList = List(mediaMonitorStationID);

            for (int counter = 0; counter < duplicateList.Length; counter++)
            {
                DuplicateStationRecordLog duplicateRecord = duplicateList[counter];

                string actualDate = duplicateRecord.Month + "/" + duplicateRecord.Day + "/" + duplicateRecord.Year;
                actualDate = Functions.cmm_date(actualDate);

                if (!string.IsNullOrEmpty(actualDate))
                {
                    string nextDate = Functions.DateAdd(actualDate, "d", 1);

                    CMM.MediaMonitorLog.RemoveByStationAndDate(mediaMonitorStationID, actualDate, nextDate);

                }
            }
        }
    }

    public class NoSpotRecords
    {

        //DION_DELETE - NOT USED
        public int Year = 0;
        public int Month = 0;
        public int Day = 0;

        public NoSpotRecords()
        {

        }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NoSpotRecords.LoadRecord(" + function + ")";

            try
            {
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", localFunction));
                this.Day = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Day", localFunction));
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static NoSpotRecords[] List1(int mediaMonitorStationID)
        {
            string localFunction = "NoSpotRecords.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NoSpotRecords[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorLog_Process";
                data.AddParam("@Type", "media-monitor-log-date-of-no-spots");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                dt = data.GetData(true, localFunction);
                list = new NoSpotRecords[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NoSpotRecords();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return list;
        }

    }



}
