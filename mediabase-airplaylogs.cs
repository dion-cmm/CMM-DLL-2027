using System;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace CMM
{
    /****************************************************************************************************/
    /* Below are some CMM Processes to keep data upto date
   /****************************************************************************************************/
    public class MediabaseAirPlayLogs
    {
        /******************************************************************************************/
        private const int CriticalMassMediaAppID = 189;
        /******************************************************************************************/

        /****************************************************************************************************/
        /*  This class mainly uses the table  "MediabasAirPlayLogs" that has every MonitorDateTime for each*/
        /*    station and song */
        /****************************************************************************************************/

        /****************************************************************************************************/
        public int MediabaseSongID = 0;
        public int MediabaseStationID = 0;
        public string MonitorDateTime = "";
        public int DayPart = 0;
        public int DayOfWeek = 0;

        public DateTime dtStartTime;
        public DateTime dtEndTime;
        public bool SpotBreak = false;

        //compute
        public int HourPart = 0;

        //for filtering
        public bool ValidRecord = false;

        //for Side By Side Logs
        public int ActualSongOrder = 0;
        public int ScheduledSongOrder = 0;
        public bool SongFound = false;

        //for exposure Archetciture
        public string Category = "";
        public double TAAScore = 0;

        //load song information
        public CMM.Song SongInformation = new Song();
        /****************************************************************************************************/

        /****************************************************************************************************/
        public MediabaseAirPlayLogs() { }
        public void LoadRecord(DataRow row, string function, bool loadSongInformation = false)
        {
            string localFunction = "AirPlayLogs.LoadRecord";

            try
            {
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", function));
                this.MonitorDateTime = DatabaseConnect.DataRowField(row, "MonitorDateTime", function);
                this.DayPart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPart", function));
                this.DayOfWeek = Functions.GetDayOfWeekNumber(this.MonitorDateTime);

                //compute the HourPart (mostly used for Side By Side Log)
                DateTime dateTime = Functions.cmm_dateTimeNotNullable(this.MonitorDateTime);
                this.HourPart = dateTime.Hour;

                if (loadSongInformation)
                {
                    this.SongInformation = new Song();
                    this.SongInformation.LoadRecord(row);
                    this.SongInformation.ArtistInformation = new Artist();
                    this.SongInformation.ArtistInformation.LoadRecord(row);
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /****************************************************************************************************/

        /****************************************************************************************************/
        public void Add()
        {
            string localFunction = "MediabaseAirPlayLogs.Add()";
            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "MediabaseAirplayLogs_Process";
                data.AddParam("@Type", "mediabase-airplaylogs-add");
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@MonitorDateTime", this.MonitorDateTime);
                data.AddParam("@MediabaseStationID", this.MediabaseStationID);
                data.AddParam("@DayPart", this.DayPart);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static void RemoveRecords(int mediabaseStationID, string startDate, string endDate)
        {
            string localFunction = "MediabaseAirPlayLogs.RemoveRecords()";
            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "MediabaseAirplayLogs_Process";
                data.AddParam("@Type", "mediabase-airplaylogs-remove-records");
                data.AddParam("@MediabaseStationID", mediabaseStationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /****************************************************************************************************/

        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public static MediabaseAirPlayLogs[] GetStationDailySpinsMediabase(int mediabaseStationID, string startDate, string endDate, bool loadSongInformation = false)
        {
            string localFunction = "AirPlayLogs.GetStationDailySpinsMediabase";
            MediabaseAirPlayLogs[] list = new MediabaseAirPlayLogs[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            endDate = Functions.DateAdd(endDate, "d", 1);
            endDate = Functions.DateAdd(endDate, "sec", -1);

            //for the range, this will look to see if there are any dates that aren't available.
            //if dates aren't available then it will go get them
            MediabaseAirPlayLogs.DailySpinsDateRange[] dateRangeInvalidList = MediabaseAirPlayLogs.DailySpinsDateRange.ValidateDateRangeMediabaseStation(mediabaseStationID, startDate, endDate);
            for (int dayCounter = 0; dayCounter < dateRangeInvalidList.Length; dayCounter++)
            {
                //if there are any bad dates, then get the data
                MediabaseAirPlayLogs.DailySpinsDateRange dateRecord = dateRangeInvalidList[dayCounter];

                ProcessDailySpinsMediabase(mediabaseStationID, dateRecord.GroupDate, dateRecord.GroupDate);
            }

            //after we have gotten all the availble dates then we can pull the logs from the database
            try
            {
                data.StoredProcedure = "MediabaseAirplayLogs_Process";
                if (loadSongInformation)
                {
                    data.AddParam("@Type", "mediabase-airplaylogs-by-date-by-station-with-song-information");
                }
                else
                {
                    data.AddParam("@Type", "mediabase-airplaylogs-by-date-by-station");

                }
                data.AddParam("@MediabaseStationID", mediabaseStationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                list = new MediabaseAirPlayLogs[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new MediabaseAirPlayLogs();
                    list[counter].LoadRecord(row, localFunction, loadSongInformation);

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
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static MediabaseAirPlayLogs[] AirplayLogsByHour(MediabaseAirPlayLogs[] airplayLogList, int startHourlyCounter, int endHourlyCounter, bool removeSongsWithNoMediabaseSongID)
        {
            //now filter the hourly parts
            MediabaseAirPlayLogs[] hourlyAirplayLog = Array.FindAll(airplayLogList, x => x.HourPart >= startHourlyCounter);
            hourlyAirplayLog = Array.FindAll(hourlyAirplayLog, x => x.HourPart <= endHourlyCounter);

            for (int counter = 0; counter < hourlyAirplayLog.Length; counter++)
            {
                MediabaseAirPlayLogs airplayLog = hourlyAirplayLog[counter];
                airplayLog.ValidRecord = false;

                if (airplayLog.MediabaseSongID > 1)
                {
                    airplayLog.ValidRecord = true;
                }

                if (airplayLog.SpotBreak)
                {
                    airplayLog.ValidRecord = true;

                }
            }
            hourlyAirplayLog = Array.FindAll(hourlyAirplayLog, x => x.ValidRecord == true);


            return hourlyAirplayLog;
        }


        public static MediabaseAirPlayLogs[] ResetValidStatus(MediabaseAirPlayLogs[] airplayLogList, bool validRecord = false)
        {
            for (int counter= 0; counter < airplayLogList.Length; counter++)
            {
                airplayLogList[counter].ValidRecord = validRecord;
            }

            return airplayLogList;
        }
        public string SpotBreakWriteDuration()
        {
            string writeDuration = "";

            if (!this.SpotBreak)
            {
                return writeDuration;
            }

            int secondDifference = Functions.cmm_dateDiff(this.dtEndTime.ToString(), this.dtStartTime.ToString(), "sec");
            int minuteDifference = Functions.WholeNumber(Functions.cmm_divide(secondDifference, 60));

            secondDifference = secondDifference - (minuteDifference * 60);
            writeDuration = "Duration (" + minuteDifference + ":" + Functions.cmm_leadingZeros(secondDifference, 2) + ")";

            return writeDuration;

        }
        public static int SongCountByGRCHourly(NPG.Song[] npgSongList, MediabaseAirPlayLogs[] airplayLogList, string grc, int startHour, int endHour)
        {
            int totalRecords = 0;
            for (int hourlyCounter = startHour; hourlyCounter <= endHour; hourlyCounter++)
            {
                MediabaseAirPlayLogs[] hourlyAirplayLog = Array.FindAll(airplayLogList, x => x.HourPart == hourlyCounter);

                for (int airplayLogCounter = 0; airplayLogCounter < hourlyAirplayLog.Length; airplayLogCounter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = hourlyAirplayLog[airplayLogCounter];

                    //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                    NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(npgSongList, airplayLog.MediabaseSongID);

                    //see if we found the code we were looking for, if so increment the counter                       
                    if (npgSong.GRC == grc)
                    {
                        totalRecords++;
                    }
                }

            }
            return totalRecords;
        }
        public static int SongCountByHourly(MediabaseAirPlayLogs[] airplayLogList, int startHour, int endHour)
        {
            int totalRecords = 0;
            for (int hourlyCounter = startHour; hourlyCounter <= endHour; hourlyCounter++)
            {
                MediabaseAirPlayLogs[] hourlyAirplayLog = Array.FindAll(airplayLogList, x => x.HourPart == hourlyCounter);
                totalRecords = totalRecords + hourlyAirplayLog.Length;
            }
            return totalRecords;
        }
        public static int SongCountByHourlyWithOutSpotBreaks(MediabaseAirPlayLogs[] airplayLogList, int startHour, int endHour)
        {
            int totalRecords = 0;
            for (int hourlyCounter = startHour; hourlyCounter <= endHour; hourlyCounter++)
            {
                MediabaseAirPlayLogs[] hourlyAirplayLog = Array.FindAll(airplayLogList, x => x.HourPart == hourlyCounter);
                hourlyAirplayLog = Array.FindAll(hourlyAirplayLog, x => x.SpotBreak == false);
                totalRecords = totalRecords + hourlyAirplayLog.Length;
            }
            return totalRecords;
        }
        public static CMM.MediabaseAirPlayLogs FindByMediabaseSongID(CMM.MediabaseAirPlayLogs[] airPlayLogList, int mediabaseSongID)
        {

            CMM.MediabaseAirPlayLogs findAirplayLog = new MediabaseAirPlayLogs();

            //this will only find the first record.
            //this was primarly built to find data for the EXposure Architecture
            for (int counter = 0; counter < airPlayLogList.Length; counter++)
            {
                CMM.MediabaseAirPlayLogs airPlayLog = airPlayLogList[counter];
                if (airPlayLog.MediabaseSongID == mediabaseSongID)
                {
                    return airPlayLog;
                }
            }

            return findAirplayLog;

        }


        public static CMM.MediabaseAirPlayLogs[] FilterOutAirplayLogsByDayPart(CMM.MediabaseAirPlayLogs[] airPlayLogList, int spinCountDayPartID)
        {
            CMM.SpinCountDayPart spinCountDayPart = new SpinCountDayPart(spinCountDayPartID);

            for (int airplayLogCounter = 0; airplayLogCounter < airPlayLogList.Length; airplayLogCounter++)
            {
                CMM.MediabaseAirPlayLogs mediabaseAirPlayLog = airPlayLogList[airplayLogCounter];
                mediabaseAirPlayLog.ValidRecord = true;

                switch (mediabaseAirPlayLog.DayOfWeek)
                {
                    case Globals.DAY_OF_WEEK_SATURDAY:
                        if (!spinCountDayPart.Saturday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_SUNDAY:
                        if (!spinCountDayPart.Sunday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_MONDAY:
                        if (!spinCountDayPart.Monday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_TUESDAY:
                        if (!spinCountDayPart.Tuesday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_WEDNESDAY:
                        if (!spinCountDayPart.Wednesday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_THURSDAY:
                        if (!spinCountDayPart.Thursday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_FRIDAY:
                        if (!spinCountDayPart.Friday)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;

                }

                switch (mediabaseAirPlayLog.DayPart)
                {
                    case 1: 
                        if (!spinCountDayPart.DP1)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case 2:
                        if (!spinCountDayPart.DP2)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case 3:
                        if (!spinCountDayPart.DP3)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case 4:
                        if (!spinCountDayPart.DP4)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                    case 5:
                        if (!spinCountDayPart.DP5)
                        {
                            mediabaseAirPlayLog.ValidRecord = false;
                        }
                        break;
                }
            }


            CMM.MediabaseAirPlayLogs[] filteredAirPlayLogList = Array.FindAll(airPlayLogList, x => x.ValidRecord == true);

            return filteredAirPlayLogList;

        }

        public static MediabaseAirPlayLogs[] MergeMasterMediabaseSongs(MediabaseAirPlayLogs[] airplayList)
        {
            //get list of master songs
            CMM.Song[] masterSongList = CMM.Song.SongsWithMasterMediabaseID();

            //loop
            for (int airplayCounter = 0; airplayCounter < airplayList.Length; airplayCounter++)
            {
                MediabaseAirPlayLogs airplayLog = airplayList[airplayCounter];
                for (int masterCounter = 0; masterCounter < masterSongList.Length; masterCounter++)
                {
                    CMM.Song masterSong = masterSongList[masterCounter];

                    //if we foudn a match, update it to the Masster Mediabase Song ID
                    if (airplayLog.MediabaseSongID == masterSong.MediabaseSongID)
                    {
                        airplayLog.MediabaseSongID = masterSong.MasterMediabaseSongID;
                    }
                }
            }

            return airplayList;
        }

        /********************************************************************************************/
        /* Ability to pull from Media Monitor Logs -  2.1.23
        /********************************************************************************************/
        public static void PullFromMediaMonitorLogs(int mediabaseStationID, int mediaMonitorStationID, string startDate, string endDate)
        {
            //this will look at the MediaMonitor logs and get the date range

            string localFunction = "AirPlayLogs.PullFromMediaMonitorLogs";
            MediaMonitorLog[] mediaMonitorLogList = new MediaMonitorLog[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            //add end date
            endDate = Functions.DateAdd(endDate, "d", 1);
            endDate = Functions.DateAdd(endDate, "sec", -1);

            try
            {
                data.StoredProcedure = "MediabaseAirplayLogs_Process";
                data.AddParam("@Type", "mediabase-airplaylogs-pull-from-media-monitors");
                data.AddParam("@MediabaseStationID", mediabaseStationID);
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                mediaMonitorLogList = new MediaMonitorLog[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    mediaMonitorLogList[counter] = new MediaMonitorLog();
                    mediaMonitorLogList[counter].LoadRecord(row, localFunction);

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
                dt.Dispose();
                data.Dispose();
            }

            //now that we have the logs, let's add them to MediabaseAirplayLogs
            for (int logCounter = 0; logCounter < mediaMonitorLogList.Length; logCounter++)
            {
                MediaMonitorLog mediaMonitorLog = mediaMonitorLogList[logCounter];

                MediabaseAirPlayLogs airPlayLogs = new MediabaseAirPlayLogs();

                airPlayLogs.MediabaseStationID = mediabaseStationID;
                airPlayLogs.MediabaseSongID = mediaMonitorLog.MediabaseSongID;

                //compute
                airPlayLogs.DayPart = Mediabase.ComputeDayPart(mediaMonitorLog.StartTime);
                airPlayLogs.MonitorDateTime = Mediabase.ComputeDayTimeString(mediaMonitorLog.StartTime);

                airPlayLogs.Add();
            }

        }

        /********************************************************************************************/
        /********************************************************************************************/

        /********************************************************************************************/
        /* This is the routine that can be called by multiple purposes to actually get the data
        /********************************************************************************************/
        public static int ProcessDailySpinsMediabase(int mediabaseStationID, string startDate, string endDate)
        {
            CMM.Mediabase.MediabaseStation mediabaseStation = new CMM.Mediabase.MediabaseStation(mediabaseStationID);

            endDate = Functions.DateAdd(endDate, "d", 1);
            endDate = Functions.DateAdd(endDate, "sec", -1);

            int numRecordsProcessed = -1;

            //only process if we have a mediabase stationID
            if (mediabaseStationID == 0)
            {
                return numRecordsProcessed;
            }
            try
            {
                //now let's get all the spins for this station and the date range
                bool processingError = false;

                MediabaseWebService.GetSpins[] getSpinsList = MediabaseWebService.GetSpins.Get(mediabaseStation.MediabaseStationName, startDate, endDate, ref processingError);


                //now loop through each one and add it to the database
                if (!processingError)
                {
                    //let's remove any existing records for that date
                    RemoveRecords(mediabaseStationID, startDate, endDate);


                    numRecordsProcessed = 0;
                    for (int spinsCount = 0; spinsCount < getSpinsList.Length; spinsCount++)
                    {
                        MediabaseWebService.GetSpins spin = getSpinsList[spinsCount];

                        MediabaseAirPlayLogs dailySpins = new MediabaseAirPlayLogs();
                        dailySpins.MediabaseSongID = spin.MediabaseSongID;
                        dailySpins.MonitorDateTime = spin.DateTime;
                        dailySpins.DayPart = spin.DayPart;
                        dailySpins.MediabaseStationID = mediabaseStationID;
                        dailySpins.Add();
                        numRecordsProcessed++;
                    }

                }

            }
            catch
            {
              
            }
            finally
            {

            }

            return numRecordsProcessed;

        }
        /********************************************************************************************/
        /********************************************************************************************/

        /********************************************************************************************/
        /* Get Files from Mediabase FTP
        /********************************************************************************************/
        public static bool DION_DELETE_CopyFilesFromMediabaseFTP(string date = "", string fileType = "pipe")
        {
            string ftpSite = GlobalSettings.GetValue(52);
            string ftpLogin = GlobalSettings.GetValue(104);
            string ftpPassword = GlobalSettings.GetValue(327);
            double fileSize = 0;
            JSONMessage message = new JSONMessage();
            try
            {
                //if there is no date, then make it today
                if (string.IsNullOrEmpty(date))
                {
                    date = Functions.Today();
                    date = CMM.Functions.DateAdd(date, "d", -1);
                }

                string downloadFilePathCC = "";
                string downloadFilePathNonCC = "";

                string year = Functions.GetYear(date).ToString();
                string month = Functions.cmm_leadingZeros(Functions.GetMonthNumber(date), 2);
                string day = Functions.cmm_leadingZeros(Functions.GetDayOfMonth(date), 2);
                string airplayFileName = "";
                string airplayNonCCFileName = "";
                string localAirplayFileName = "";
                string localAirplayNonCCFileName = "";

                switch (fileType)
                {
                    case "pipe":
                        airplayFileName = "Airplay" + year + month + day + ".pipe";
                        airplayNonCCFileName = "NonCCAirplay" + year + month + day + ".pipe";


                        localAirplayFileName = "Airplay.pipe";
                        localAirplayNonCCFileName = "NonCCAirplay.pipe";

                        break;
                    case "txt":
                        airplayFileName = "Airplay" + year + month + day + ".txt";
                        airplayNonCCFileName = "NonCCAirplay" + year + month + day + ".txt";


                        localAirplayFileName = "Airplay.txt";
                        localAirplayNonCCFileName = "NonCCAirplay.txt";

                        break;
                }


                //remove the files if they already exists

                downloadFilePathCC = CMM.Globals.SQLServerTempUploadLocation() + localAirplayFileName;
                fileSize = Functions.FileSizeByKilobytes(downloadFilePathCC);
                if (fileSize < 2)
                {
                    CMM.Functions.FileRemove(downloadFilePathCC);
                    message = FTP.Downnload(ftpSite, airplayFileName, downloadFilePathCC, ftpLogin, ftpPassword);
                    if (!message.success)
                    {
                        Log log = new Log("AAirplayCopyFilesFromMediabaseFTP", Functions.WebsiteRootLocation());
                        log.AddNote("Error", message.message);
                        log.AddNote("Airplay File", airplayFileName);
                        log.sendEmail = true;
                        log.ErrorLog();

                        return false;
                    }
                }


                downloadFilePathNonCC = CMM.Globals.SQLServerTempUploadLocation() + localAirplayNonCCFileName;
                fileSize = Functions.FileSizeByKilobytes(downloadFilePathCC);
                if (fileSize < 2)
                {
                    CMM.Functions.FileRemove(downloadFilePathNonCC);
                    message = FTP.Downnload(ftpSite, airplayNonCCFileName, downloadFilePathNonCC, ftpLogin, ftpPassword);
                    if (!message.success)
                    {
                        Log log = new Log("AAirplayCopyFilesFromMediabaseFTP", Functions.WebsiteRootLocation());
                        log.AddNote("Error", message.message);
                        log.AddNote("Airplay File", airplayFileName);
                        log.sendEmail = true;
                        log.ErrorLog();

                        return false;
                    }
                }

                return true;
            }

            catch (Exception ex)
            {
                Log log = new Log("AAirplayCopyFilesFromMediabaseFTP", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return false;
            }


        }
        /********************************************************************************************/


      

        /********************************************************************************************/
        /*  Additional Classes */
        /********************************************************************************************/
        public class MissingLogs
        {
            public int MediabaseStationID = 0;
            public string ProcessDate = "";

            public MissingLogs() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "SpinsToDate.LoadRecord";

                try
                {
                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", function));
                    this.ProcessDate = DatabaseConnect.DataRowField(row, "ProcessDate", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            /********************************************************************************************/
            //this is the nightly processes that try and keep up with the day to day spins
            /********************************************************************************************/
            #region
            public static void Process()
            {
                string processingMessage = "";

                bool spinsProcessing = Mediabase.FileDownload.ProcessRunning();
                if (spinsProcessing)
                {
                    return;
                }
                
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(MediabaseAirPlayLogs.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion

                //get the list
                MissingLogs[] logList = GetProcessMissingLogs();

                //update message
                processingMessage = "Will process " + logList.Length + " log(s)<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                cmmProcessingApp.UpdateProcessingLog();

                //loop through all the logs
                int consecutiveTimeOuts = 0;

                for (int counter = 0; counter < logList.Length; counter++)
                {
                    if ((counter > 500) || (consecutiveTimeOuts > 4))
                    {
                        break;
                    }
                    //before each log double check that we still want to process
                    #region
                    cmmProcessingApp = new CriticalMassMediaApp(MediabaseAirPlayLogs.CriticalMassMediaAppID);
                    if (!cmmProcessingApp.ProcessingAllowed)
                    {
                        cmmProcessingApp.TagFinishedProcess();
                        processingMessage += "Process Aborted<br>";
                        cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                        break;
                    }
                    #endregion

                    //mark the next log to update
                    if (Functions.GetModValue(counter, 50) == 0)
                    {
                        processingMessage = "Processing " + (counter + 1) + " of " + logList.Length + "<br>";
                        cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                        cmmProcessingApp.AppendProcessingLog();

                        Console.WriteLine(processingMessage);
                    }


                    //get the log record and the processing
                    MissingLogs log = logList[counter];
                    string processingDate = Functions.cmm_date(log.ProcessDate);

                    //get the records processed
                    int numProcessed = ProcessDailySpinsMediabase(log.MediabaseStationID, processingDate, processingDate);

                    //tage the log status based on results
                    switch (numProcessed)
                    {
                        case -1:    //error (timeout)
                            consecutiveTimeOuts++;
                            break;
                        case 0:
                            TagIngoreLog(log.MediabaseStationID, log.ProcessDate);
                            consecutiveTimeOuts = 0;
                            break;
                        default:
                            UpdateDateLog(log.MediabaseStationID, processingDate, numProcessed);
                            consecutiveTimeOuts = 0;
                            break;

                    }
                }

                //now update the statistics
                processingMessage += "Updating Statistics<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                UpdateCountStatistics();


                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                processingMessage += "Complerted<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion

            }
            public static MissingLogs[] GetProcessMissingLogs()
            {
                //this will get a list of all the stations that we need to process
                //for daily spins
                string localFunction = "MediabaseAirplayLogs.GetProcessMissingLogs";
                MissingLogs[] list = new MissingLogs[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(255));

                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-missing-logs");
                    data.AddParam("@NumMonths", numMonths);
                    dt = data.GetData(true, localFunction);
                    list = new MissingLogs[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MissingLogs();
                        list[counter].LoadRecord(row, localFunction);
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
                    dt.Dispose();
                    data.Dispose();
                }

                return list;
            }
            public static void TagIngoreLog(int mediabaseStationID, string processDate)
            {
                string localFunction = "MediabaseAirplayLogs.TagIngoreLog.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-update-spins-log-ignore-date");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@AirplayDate", processDate);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static void UpdateDateLog(int mediabaseStationID, string airplayLogDate, int numLogRecords)
            {
                string localFunction = "MediabaseAirplayLogs.UpdateDateLog()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-update-spins-log-date");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@NumLogRecords", numLogRecords);
                    data.AddParam("@AirplayDate", airplayLogDate);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static void UpdateCountStatistics()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-update-log-count-stats");
                    data.Execute();
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }
            }
            #endregion
            /********************************************************************************************/
            /********************************************************************************************/

        }
        public class DailySpinsDateRange
        {
            public int NumRecords = 0;
            public string GroupDate = "";
            public bool RecordFound = true;
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "Mediabase.DailySpins.DailySpinsDateRange";

                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                    this.GroupDate = DatabaseConnect.DataRowField(row, "GroupDate", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }


            public static DailySpinsDateRange[] ValidateDateRangeMediabaseStation(int mediabaseStationID, string startDate, string endDate, bool removeGoodRecords = true)
            {
                string localFunction = "DailySpins.ValidateDateRangeMediabaseStation";
                DailySpinsDateRange[] list = new DailySpinsDateRange[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                endDate = Functions.DateAdd(endDate, "d", 1);
                endDate = Functions.DateAdd(endDate, "sec", -1);

                //let's create our list of dates
                int numDays = CMM.Functions.cmm_dateDiff(CMM.Functions.cmm_date(endDate), CMM.Functions.cmm_date(startDate), "d");
                numDays++;
                DailySpinsDateRange[] dateList = new DailySpinsDateRange[numDays];

                //this will createa  table of all the dates
                for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                {
                    string createDate = CMM.Functions.DateAdd(startDate, "day", dayCounter);
                    dateList[dayCounter] = new DailySpinsDateRange();
                    dateList[dayCounter].GroupDate = CMM.Functions.cmm_date(createDate);
                    dateList[dayCounter].RecordFound = false;
                }

                try
                {
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-record-count-by-date-by-station");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, localFunction);
                    list = new DailySpinsDateRange[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new DailySpinsDateRange();
                        list[counter].LoadRecord(row, localFunction);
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
                    dt.Dispose();
                    data.Dispose();
                }

                //we will take all the date records that we have data for
                for (int recordCounter = 0; recordCounter < list.Length; recordCounter++)
                {
                    DailySpinsDateRange record = list[recordCounter];
                    for (int dayCounter = 0; dayCounter < dateList.Length; dayCounter++)
                    {
                        DailySpinsDateRange dateRecord = dateList[dayCounter];
                        if (CMM.Functions.cmm_date(record.GroupDate) == (CMM.Functions.cmm_date(dateRecord.GroupDate)))
                        {
                            dateRecord.NumRecords = record.NumRecords;
                            dateRecord.RecordFound = true;
                        }
                    }
                }

                //filter out the records that don't have valid date data
                if (removeGoodRecords)
                {
                    dateList = Array.FindAll(dateList, x => x.RecordFound == false);
                }
                return dateList;
            }

        }
        public class CleanUp
        {
            /********************************************************************************************/
            //Clean Up Process
            /********************************************************************************************/
            public static void Process()
            {
                //2.18.22

                int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(255)); //15 months??

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-cleanup");
                    data.AddParam("@NumMonths", numMonths);
                    data.Execute();
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }
            }

        }
        public class DuplicateRecords
        {
            /********************************************************************************************/
            //this is the nightly processes that try and keep up with the day to day spins
            /********************************************************************************************/
            public static void Process()
            {
                string processingMessage = "";

                bool spinsProcessing = Mediabase.FileDownload.ProcessRunning();
                if (spinsProcessing)
                {
                    return;
                }
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(MediabaseAirPlayLogs.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                processingMessage = "Duplicate Record Processing Started<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                cmmProcessingApp.UpdateProcessingLog();
                #endregion


                MissingLogs[] logList = GetList();

                //update message
                processingMessage = "Will process " + logList.Length + " log(s)<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                cmmProcessingApp.UpdateProcessingLog();

                for (int counter = 0; counter < logList.Length; counter++)
                {
                    //before each log double check that we still want to process
                    #region
                    cmmProcessingApp = new CriticalMassMediaApp(MediabaseAirPlayLogs.CriticalMassMediaAppID);
                    if (!cmmProcessingApp.ProcessingAllowed)
                    {
                        cmmProcessingApp.TagFinishedProcess();
                        processingMessage += "Process Aborted<br>";
                        cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                        break;
                    }
                    #endregion

                    //mark the next log to update
                    processingMessage += "Processing " + (counter + 1) + " of " + logList.Length + "<br>";
                    cmmProcessingApp.CurrentProcessingMessage = processingMessage;

                    MissingLogs log = logList[counter];
                    string processingDate = Functions.cmm_date(log.ProcessDate);
                    int numProcessed = ProcessDailySpinsMediabase(log.MediabaseStationID, processingDate, processingDate);
                    switch (numProcessed)
                    {
                        case -1:    //error (timeout)
                            break;
                        case 0:
                            CMM.MediabaseAirPlayLogs.MissingLogs.TagIngoreLog(log.MediabaseStationID, log.ProcessDate);
                            break;
                        default:
                            CMM.MediabaseAirPlayLogs.MissingLogs.UpdateDateLog(log.MediabaseStationID, processingDate, numProcessed);
                            break;

                    }
                }


                //now update the statistics
                processingMessage += "Updating Statistics<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                CMM.MediabaseAirPlayLogs.MissingLogs.UpdateCountStatistics();


                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                processingMessage += "Complerted<br>";
                cmmProcessingApp.CurrentProcessingMessage = processingMessage;
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion


            }
            public static MissingLogs[] GetList()
            {
                //this will get a list of all the stations that we need to process
                //for daily spins.  There was an issue with two songs been tested with different time frames (in the sam eminute)
                string localFunction = "Mediabase.GetDuplicateRecordList";
                MissingLogs[] list = new MissingLogs[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-duplicate-records-by-station-by-date");
                    dt = data.GetData(true, localFunction);
                    list = new MissingLogs[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MissingLogs();
                        list[counter].LoadRecord(row, localFunction);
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
                    dt.Dispose();
                    data.Dispose();
                }

                return list;
            }
            /********************************************************************************************/
            /********************************************************************************************/


        }
    }
}
