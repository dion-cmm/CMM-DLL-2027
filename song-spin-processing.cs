using System;
using System.Data;

namespace CMM
{
    public class SongSpinProcessing
    {
        /******************************************************************************************/
        private const int CriticalMassMediaAppID = 54;
        /******************************************************************************************/

        /******************************************************************************************/
        public static void RunAllProcesses()
        {

            /******************************************************************************************/
            //1.14.24 - don't run if spins are running
            /******************************************************************************************/
            #region
            bool spinsProcessing = Mediabase.FileDownload.ProcessRunning();
            if (spinsProcessing)
            {
                return;
            }
            #endregion

            /******************************************************************************************/
            //setup the app settings
            /******************************************************************************************/
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(SongSpinProcessing.CriticalMassMediaAppID); 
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

            cmmProcessingApp.TagStartingProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process has started";
            cmmProcessingApp.UpdateProcessingLog();
            /******************************************************************************************/
            /******************************************************************************************/
            #endregion

            /******************************************************************************************/
            //Let's run the first monitored process
            /******************************************************************************************/
            CMM.SongSpinProcessing.FirstMonitoredProcess.MissingStationDataProcess(false);

            /******************************************************************************************/
            //Now run the Market Spins To Date
            /******************************************************************************************/
            CMM.SongSpinProcessing.MarketSpinsToDateProcess.RunProcess();

            /**************************************************************/
            //process the TestDate Spins
            /**************************************************************/
            TestDateSpins.Process();

            /**************************************************************/
            //now do the TestSongs SpinsToDate
            /**************************************************************/
            //  CMM.SongSpinProcessing.SpinsToDate.UpdateSpinsToDateMissingData();

            /**************************************************************/
            //Now dothe Mediabase Song Length Procoess
            /**************************************************************/
            //   CMM.SongSpinProcessing.MediabaseSongLength.Process();    

            /******************************************************************************************/
            //Close the processing log
            /******************************************************************************************/
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            /******************************************************************************************/
            //Now run the Mediabase Airplay Logs
            /******************************************************************************************/
            CMM.MediabaseAirPlayLogs.MissingLogs.Process();

        }

        /******************************************************************************************/

        /******************************************************************************************/
        /******************************************************************************************/
        public class TestDateSpins
        {
            /******************************************************************************************/
            /* This class runs a process that finds all the test songs that dont' have TestDate       */
            /* information and looks up each song in mediabase from first monitored date to test dat  */
            /******************************************************************************************/

            /******************************************************************************************/
            private const int CriticalMassMediaAppID = 120;
            /******************************************************************************************/

            /******************************************************************************************/
            public string StationName = "";
            public string TestDate = "";
            public int StationID = 0;
            public int TestSongID = 0;
            public int ProjectID = 0;
            public int MediabaseSongID = 0;
            /******************************************************************************************/

            /******************************************************************************************/
            public TestDateSpins() { }
            /******************************************************************************************/

            /******************************************************************************************/
            public static void InitializeProcessing()
            {
                //this will only need to be run once after data has been created
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "CMM.SongSpinProcessing.InitializeProcessing";
                try
                {
                    data.StoredProcedure = "TestSongTestSpinsToDate_Process";
                    data.AddParam("@Type", "testsong-test-date-spins-processing-initialize");
                    data.Execute(true);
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
            public static void UpdateProcessingVariable(bool processingValue)
            {
                CMM.GlobalSettings globalSettings = new GlobalSettings(269);
                globalSettings.Update("GlobalSettingValue", Functions.CBoolToNumber(processingValue));                
            }
            public static bool GetProcessingVariable()
            {
                bool processingValue = Functions.cmm_cbool(CMM.GlobalSettings.GetValue(269));
                return processingValue;               
            }
            public static void Process()
            {
                //let's check the global variables to see if we even want to run this
                #region
                bool processingValue = GetProcessingVariable();
                if (!processingValue)
                {
                    return;
                }
                #endregion


                SongSpinProcessing.TestDateSpins[] songList = new SongSpinProcessing.TestDateSpins[0];
                int currentProjectID = 0;
                CMM.Mediabase.MediabaseStation[] stationList = null;
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation();
                CMM.MediabaseWebService.GetHistoricalSpinsByStation spinHistory = new MediabaseWebService.GetHistoricalSpinsByStation();
                CMM.MediabaseWebService.StationSongHistory[] stationSongHistoryList = null;

                string firstMonitoredDAte = "";
                string projectTestDate = "";

                //let's get the list of test songs to process
                songList = GetSongList();

                //if we have songs to process
                if (songList.Length > 0)
                {
                    //get a list of of stations (mediabase)
                    stationList = Mediabase.MediabaseStation.List();

                    //now that we are done, let's see which one's need song spins
                    for (int recordCounter = 0; recordCounter < songList.Length; recordCounter++)
                    {
                        SongSpinProcessing.TestDateSpins tempRecord = songList[recordCounter];

                        Console.WriteLine("Song #" + (recordCounter + 1) + " of " + songList.Length);

                        //for each song we want to check to see if this application should stillbe running
                        //if not breakout of the loop
                        #region                      
                        CMM.CriticalMassMediaApp songProcessingApp = new CriticalMassMediaApp(SongSpinProcessing.TestDateSpins.CriticalMassMediaAppID);
                        //if we don't allow processing then abort
                        if (!songProcessingApp.ProcessingAllowed)
                        {                           
                           break;
                        }                       
                        #endregion

                        //let's get the station name to work with
                        string stationName = tempRecord.StationName;

                        //05.11.16 - If the current test doesn't equal the new test
                        if (currentProjectID != tempRecord.ProjectID)
                        {
                            Project project = new Project(tempRecord.ProjectID);
                            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                            Station tempStation = new Station(salesOrder.StationID);
                            projectTestDate = tempRecord.TestDate;

                            //let's see if there is an actuall mediabase station
                            mediabaseStation = CMM.Mediabase.MediabaseStation.Find(stationList, stationName);

                            //if there is we want to get the complete station song history for that station
                            //specifically so we can get FirstMonitored Date
                            if (mediabaseStation.MediabaseStationID > 0)
                            {
                                stationSongHistoryList = CMM.MediabaseWebService.StationSongHistory.Get1(stationName);
                            }

                        }

                        if (mediabaseStation.MediabaseStationID > 0)
                        {
                            //find the mediabase song id inside the Song History List
                            CMM.MediabaseWebService.StationSongHistory findStationSongHistory = CMM.MediabaseWebService.StationSongHistory.FindMediabaseSongID(stationSongHistoryList, tempRecord.MediabaseSongID);

                            //try and get a start date, if there is no start date, make it the beginning of Mediabase Tracking
                            firstMonitoredDAte = Functions.cmm_date(findStationSongHistory.FirstMonitored);
                            if (string.IsNullOrEmpty(firstMonitoredDAte))
                            {
                                firstMonitoredDAte = "1/1/1980";
                            }

                            //get the spins history since the beginning of time to the Project Date
                            spinHistory = CMM.MediabaseWebService.GetHistoricalSpinsByStation.Get(tempRecord.MediabaseSongID, stationName, firstMonitoredDAte, projectTestDate);

                            if (spinHistory.MediabaseSongID == 0)
                            {
                                spinHistory.SetValuesToZero();
                                spinHistory.DateRange = "Not Monitored as of: " + projectTestDate;
                            }
                        }
                        else
                        {
                            spinHistory.SetValuesToZero();
                            spinHistory.DateRange = "Not Monitored as of: " + projectTestDate;
                        }


                        //only if the data was pulled
                        if (spinHistory.DataPulled)
                        {
                            //this will now update the database with the information so we don't have to do it again
                            CMM.SongSpinProcessing.TestDateSpins.UpdateTestDateSpins(tempRecord.TestSongID, spinHistory);                         
                        }

                        //assigne the current ProjectID
                        currentProjectID = tempRecord.ProjectID;

                    }
                }
                else
                {
                    //if we don't have any more songs, let's not do this until we need to
                    UpdateProcessingVariable(false);
                }


            }
            public static SongSpinProcessing.TestDateSpins[] GetSongList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "CMM.SongSpinProcessing.TestDateSpins.GetSongList()";
                SongSpinProcessing.TestDateSpins[] songList = null;
                int recordCounter = 0;
                try
                {
                    data.StoredProcedure = "TestSongTestSpinsToDate_Process";
                    data.AddParam("@Type", "testsong-test-date-spins-song-list");
                    dt = data.GetData(true, localFunction);
                    songList = new SongSpinProcessing.TestDateSpins[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        #region
                        SongSpinProcessing.TestDateSpins tempRecord = new SongSpinProcessing.TestDateSpins();

                        tempRecord.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                        tempRecord.TestDate = DatabaseConnect.DataRowField(row, "TestDate", localFunction);
                        tempRecord.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                        tempRecord.TestSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestSongID", localFunction));
                        tempRecord.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                        tempRecord.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                        songList[recordCounter] = tempRecord;
                        recordCounter++;
                        #endregion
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
                return songList;
            }
            public static void UpdateTestDateSpins(int testSongID, CMM.MediabaseWebService.GetHistoricalSpinsByStation spinHistory)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "TestSongTestSpinsToDate_Process";
                    data.AddParam("@Type", "testsong-test-date-spins-update-record");
                    data.AddParam("@TestSongID", testSongID);
                  //dion_delete  data.AddParam("@StationSpins", spinHistory.TotalSpinsToDate);
                    data.AddParam("@MarketSpinsToDate", spinHistory.MarketSpinsToDate);
                    data.AddParam("@DateRange", spinHistory.DateRange);
                    data.AddParam("@StationSpinsDP1", spinHistory.DP1);
                    data.AddParam("@StationSpinsDP2", spinHistory.DP2);
                    data.AddParam("@StationSpinsDP3", spinHistory.DP3);
                    data.AddParam("@StationSpinsDP4", spinHistory.DP4);
                    data.AddParam("@StationSpinsDP5", spinHistory.DP5);
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("UpdateStationSpins", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    data.Dispose();
                }

            }
            /******************************************************************************************/
        }

        /******************************************************************************************/
        /******************************************************************************************/
        public class MediabaseSongLength
        {
            /******************************************************************************************/
            private const int CriticalMassMediaAppID = 199;
            /******************************************************************************************/

            /******************************************************************************************/
        }


        /******************************************************************************************/
        /******************************************************************************************/
        public class SpinsToDate
        {
            /******************************************************************************************/
            private const int CriticalMassMediaAppID = 122;
            /******************************************************************************************/

            //this class is focused around the table "MediabaseStationSpinsToDate"
            //this table is a list of station and song id (dupecheck), so every song that has played on a station, should have a songID, stationID record
            //then it will have the SpinsToDAte for the life of that song for that station.
            //this is updated on a nightly basis by downloading a file from the MediabaseFTP called "CMM_StationSongHistoryWithMarket.csv"
            //it is imported into a tempoerary table "zStationSongHistoryWithMarket"
            //from there it is matched up to get Station ID, removes records from "MediabaseStationSpinsToDate" and then appends the most recent record
            //it then updates the TestSongs with the Most Recent Counts

            /*******************************************************************************************************/
            public int MediabaseSongID = 0;
            public int MediabaseStationID = 0;
            public int StationToDate_DP1 = 0;
            public int StationToDate_DP2 = 0;
            public int StationToDate_DP3 = 0;
            public int StationToDate_DP4 = 0;
            public int StationToDate_DP5 = 0;
            public int MarketSpinsToDate = 0;
            public string FirstMonitoredDate = "";

            public string LastUpdated = "";
            /*******************************************************************************************************/

            /*******************************************************************************************************/
            public SpinsToDate() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "SpinsToDate.LoadRecord";

                try
                {
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", function));
                    this.StationToDate_DP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP1", function));
                    this.StationToDate_DP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP2", function));
                    this.StationToDate_DP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP3", function));
                    this.StationToDate_DP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP4", function));
                    this.StationToDate_DP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP5", function));
                    this.MarketSpinsToDate = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDate", function));
                    this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", function);
                    this.FirstMonitoredDate = DatabaseConnect.DataRowField(row, "FirstMonitoredDate", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            /*******************************************************************************************************/

            /*******************************************************************************************************/
            public void UpdateMediabase()
            {
                SpinsToDate[] list = new SpinsToDate[0];
                DatabaseConnect data = new DatabaseConnect();

                //if we have no spins to date data
                //then zero it out
                if (this.StationToDate_DP1 == -1)
                {

                    this.StationToDate_DP1 = 0;
                    this.StationToDate_DP2 = 0;
                    this.StationToDate_DP3 = 0;
                    this.StationToDate_DP4 = 0;
                    this.StationToDate_DP5 = 0;
                }
                try
                {
                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-add");
                    data.AddParam("@MediabaseStationID", this.MediabaseStationID);
                    data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                    data.AddParam("@LastUpdated", this.LastUpdated);
                    data.AddParam("@StationToDate_DP1", this.StationToDate_DP1);
                    data.AddParam("@StationToDate_DP2", this.StationToDate_DP2);
                    data.AddParam("@StationToDate_DP3", this.StationToDate_DP3);
                    data.AddParam("@StationToDate_DP4", this.StationToDate_DP4);
                    data.AddParam("@StationToDate_DP5", this.StationToDate_DP5);
                    data.AddParam("@FirstMonitoredDate", this.FirstMonitoredDate);
                    data.AddParam("@MarketSpinsToDate", this.MarketSpinsToDate);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("SpinsToDate.Update", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {

                    data.Dispose();
                }

            }
            public void RemoveRecord()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-remove");
                    data.AddParam("@MediabaseStationID", this.MediabaseStationID);
                    data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("SpinsToDate.Update", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {

                    data.Dispose();
                }

            }
            /*******************************************************************************************************/

            /**************************************************************************************************/
            /* this is the Spins To to Date Processes
            /**************************************************************************************************/
            public static void UpdateSpinsToDateMissingData()
            {
                //this will run a process to see which projects are missing SpinsToDate
                //it will do 20 projects at a time, from the latest to the most recent project

                //don't run if spins processing is running
                bool spinsProcessRunning = CMM.Mediabase.FileDownload.ProcessRunning();
                if (spinsProcessRunning)
                {
                    return;
                }


                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(SpinsToDate.CriticalMassMediaAppID);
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

                Project[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "TestSong_Process";
                    data.AddParam("@Type", "testsong-update-spins-to-date-missing-projects");
                    dt = data.GetData(true, "Test.TestSongs.UpdateSpinsToDateMissingData");
                    theList = new Project[dt.Rows.Count];

                    counter = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Project();
                        theList[counter].LoadRecord(row, "Test.TestSongs.UpdateSpinsToDateMissingData");
                        counter++;
                    }

                    for (int projectCounter = 0; projectCounter < theList.Length; projectCounter++)
                    {
                        Project project = theList[projectCounter];
                        UpdateSpinsToDateByTestSong(project.ProjectID);
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("TestSongs.UpdateSpinsToDateMissingData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

                //Close the processing log
                #region
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);
                #endregion
            }
            public static void UpdateSpinsToDateByTestSong(int projectID)
            {
                string localFunction = "UpdateTestSongsSpinsToDateByProject";

                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    int counter = 0;
                    CMM.Test.TestSongs[] testSongsList = null;
                    Project project = new Project(projectID);
                    SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                    Station station = new Station(salesOrder.StationID);

                    try
                    {
                        #region
                        /* get a list of the songs that need som e attention*/
                        data.StoredProcedure = "TestSong_Process";
                        data.AddParam("@Type", "testsong-update-spins-to-date-song-by-projectid");
                        data.AddParam("@ProjectID", projectID);
                        dt = data.GetData(true, localFunction);
                        testSongsList = new CMM.Test.TestSongs[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            #region
                            testSongsList[counter] = new CMM.Test.TestSongs();
                            testSongsList[counter].LoadRecord(row, "TestSongs.UpdateSongSpins");
                            counter++;
                            #endregion
                        }
                        #endregion

                        //now that we are done, let's see which one's need song spins
                        for (int recordCounter = 0; recordCounter < testSongsList.Length; recordCounter++)
                        {
                            CMM.Test.TestSongs testSong = testSongsList[recordCounter];
                            CMM.Song song = new CMM.Song(testSong.CMMSongID);

                            CMM.SpinsToDate spinsToDate = new CMM.SpinsToDate();
                            spinsToDate.MediabaseSongID = song.MediabaseSongID;

                            int mediabaseStationID = station.MediabaseStationID;
                            if (mediabaseStationID > 0)
                            {
                                spinsToDate.MediabaseStationID = mediabaseStationID;
                                //dion_delete ?CMM.SpinsToDate.UpdateMissingSongMediabase(spinsToDate);
                            }

                        }


                    }
                    catch (Exception ex)
                    {
                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        //log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        dt.Dispose();
                        data.Dispose();
                    }

                }

                finally
                {

                }

            }
       

            public static void UpdateDuplicateMediabase(CMM.Test.TestSongs[] testSongList)
            {

                Array.Sort(testSongList, delegate (CMM.Test.TestSongs x, CMM.Test.TestSongs y) { return x.MediabaseSongID.CompareTo(y.MediabaseSongID); });

                int currentMediabaseSongID = 0;
                int mediabaseSongCounter = 0;

                for (int counter = 0; counter < testSongList.Length; counter++)
                {
                    CMM.Test.TestSongs testSong = testSongList[counter];

                    if (currentMediabaseSongID == testSong.MediabaseSongID)
                    {
                        mediabaseSongCounter++;
                        testSong.Update("DuplicateMediabaseSongID", mediabaseSongCounter);
                    }

                    currentMediabaseSongID = testSong.MediabaseSongID;

                }

                Array.Sort(testSongList, delegate (CMM.Test.TestSongs x, CMM.Test.TestSongs y) { return x.TestSongID.CompareTo(y.TestSongID); });


            }
            public static void UpdateDuplicateMediabase(int projectID)
            {
                CMM.Test.TestSongs[] testSongList = CMM.Test.TestSongs.GetTestSongs(projectID);
                UpdateDuplicateMediabase(testSongList);

            }
            /*************************************************************************/

        }

        public class MarketSpinsToDateProcess
        {
            //this class is focused around the table "MediabaseStationSpinsToDate"
            //this table is a list of station and song id (dupecheck), so every song that has played on a station, should have a songID, stationID record
            //then it will have the SpinsToDAte for the life of that song for that station.
            //this is updated on a nightly basis by downloading a file from the MediabaseFTP called "CMM_StationSongHistoryWithMarket.csv"
            //it is imported into a tempoerary table "zStationSongHistoryWithMarket"
            //from there it is matched up to get Station ID, removes records from "MediabaseStationSpinsToDate" and then appends the most recent record
            //it then updates the TestSongs with the Most Recent Counts


            /*******************************************************************************************************/

            /*******************************************************************************************************/
            public MarketSpinsToDateProcess() { }

            public static void RunProcess()
            {
                //check to see if spins are running
                bool spinsRunning = Mediabase.FileDownload.ProcessRunning();
                if (spinsRunning)
                {
                    return;
                }
                //first get list of stations
                CMM.Mediabase.MediabaseStation[] mediabaseStationList = GetMediabaseStationList();

                for (int stationCounter = 0; stationCounter < mediabaseStationList.Length; stationCounter++)
                {
                    //get the station to work with
                    CMM.Mediabase.MediabaseStation mediabaseStation = mediabaseStationList[stationCounter];

                    Console.WriteLine("Station " + (stationCounter + 1) + " of " + mediabaseStationList.Length + " | " + mediabaseStation.MediabaseStationName);

                    ProcessStation(mediabaseStation);
                }

            }
            /*******************************************************************************************************/
            public static CMM.Mediabase.MediabaseStation[] GetMediabaseStationList()
            {
                //this will look at the table "MediabaseStationSpinsToDate" to see what records by stationID
                //need to be updated that have market spins -3

                string localFunction = "MarketspinstoDeteProcess.GetMediabaseStationList()";

                CMM.Mediabase.MediabaseStation[] list = new CMM.Mediabase.MediabaseStation[0];
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseMarketSpins_Process";
                    data.AddParam("@Type", "mediabase-market-spins-list-of-stations");
                    dt = data.GetData(true, localFunction);
                    list = new CMM.Mediabase.MediabaseStation[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.Mediabase.MediabaseStation();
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

            public static bool ProcessStation(CMM.Mediabase.MediabaseStation mediabaseStation, bool onlylTop = true)
            {
                CMM.SpinsToDate[] spinsToDateList = GetListOfSongs(mediabaseStation.MediabaseStationID, onlylTop);
                bool badTimeOut = ProcessListOFSongs(mediabaseStation, spinsToDateList);
                return badTimeOut;

            }
            public static CMM.SpinsToDate[] GetListOfSongs(int mediabaseStationID, bool onlylTop = true)
            {
                //this will get a list of spin to date records base on the mediab aseStationID

                string localFunction = "MarketspinstoDeteProcess.GetMediabaseStationList()";

                CMM.SpinsToDate[] spinsToDateList = new CMM.SpinsToDate[0];
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseMarketSpins_Process";
                    data.AddParam("@Type", "mediabase-market-spins-list-of-songs-by-station");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@OnlyTop", Functions.CBoolToNumber(onlylTop));
                    dt = data.GetData(true, localFunction);
                    spinsToDateList = new CMM.SpinsToDate[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        spinsToDateList[counter] = new CMM.SpinsToDate();
                        spinsToDateList[counter].LoadRecord(row, localFunction);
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

                return spinsToDateList;
            }

            public static bool ProcessListOFSongs(CMM.Mediabase.MediabaseStation mediabaseStation, CMM.SpinsToDate[] spinsToDateList)
            {
                CMM.MediabaseWebService.GetHistoricalSpinsByStation spinData = new CMM.MediabaseWebService.GetHistoricalSpinsByStation();
                string endDate = Functions.Today();

                CMM.Song song = new CMM.Song();

                bool badTimeOuts = false;
                int timeOutsInARow = 0;
                for (int songCounter = 0; songCounter < spinsToDateList.Length; songCounter++)
                {
                    CMM.SpinsToDate record = spinsToDateList[songCounter];

                    Console.WriteLine("--Song " + (songCounter + 1) + " of " + spinsToDateList.Length);

                    song = CMM.Song.SongByMediabaseSongID(record.MediabaseSongID);

                    if (song.MediabaseSongID > 0)
                    {
                        spinData = song.GetSpins(mediabaseStation.MediabaseStationName, "", endDate);
                        int marketSpinsToDate = spinData.MarketSpinsToDate;

                        if (!spinData.DataPulled)
                        {
                            marketSpinsToDate = -4;
                            timeOutsInARow++;
                        }
                        else
                        {
                            timeOutsInARow = 0;
                        }

                        UpdateMarketSpinsByMarket(record.MediabaseSongID, mediabaseStation.MediabaseMarketID, marketSpinsToDate);

                    }
                    else
                    {
                        //can't find song
                        UpdateMarketSpinsByMarket(record.MediabaseSongID, mediabaseStation.MediabaseMarketID, -5);
                    }
                }

                return badTimeOuts;
            }

            public static void UpdateMarketSpinsByMarket(int mediabaseSongID, int mediabaseMarketID, int marketSpinsToDate)
            {
                //this will get a list of spin to date records base on the mediab aseStationID

                string localFunction = "MarketspinstoDeteProcess.GetMediabaseStationList()";

                CMM.SpinsToDate[] spinsToDateList = new CMM.SpinsToDate[0];
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "MediabaseMarketSpins_Process";
                    data.AddParam("@Type", "mediabase-market-spins-update-song-by-market");
                    data.AddParam("@MediabaseSongID", mediabaseSongID);
                    data.AddParam("@MediabaseMarketID", mediabaseMarketID);
                    data.AddParam("@MarketSpinsToDate", marketSpinsToDate);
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





        }


        public class FirstMonitoredProcess
        {
            /*******************************************************************************************************/
            /*  Process songs with no First Monitored Date or Last Updated
            /*******************************************************************************************************/
            public static void MissingStationDataProcess(bool topRecords = false)
            {
                Console.WriteLine("MISSING FIRST MONITOTRED DATE");

                //get the number of stations to process at a time (0 = all)
                int numStationsToProcess = Functions.cmm_cint(GlobalSettings.GetValue(259));

                //first get the list of the stations that need help
                Mediabase.MediabaseStation[] mediabaseStationList = MissingStationDataProcessStationList();

                //now loop through each mediab ase station and process the songs
                for (int stationCounter = 0; stationCounter < mediabaseStationList.Length; stationCounter++)
                {
                    Mediabase.MediabaseStation mediabaseStation = mediabaseStationList[stationCounter];
                    Console.WriteLine("#" + stationCounter + " | " + mediabaseStationList.Length + " of " + mediabaseStation.MediabaseStationName + " | Max Stations " + numStationsToProcess);

                    MissingStationDataProcessUpdateData1(mediabaseStation);

                    //if we hit our limit, call it quits
                    if (stationCounter >= numStationsToProcess)
                    {
                        break;
                    }
                }
            }
            public static Mediabase.MediabaseStation[] MissingStationDataProcessStationList()
            {
                //get list of stations thave have at last one song misssing some data
                string localFunction = "CMM.SpinsToDate.MissingStationDataProcessStationList";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Mediabase.MediabaseStation[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-list-with-missing-data");
                    dt = data.GetData(true, localFunction);
                    theList = new Mediabase.MediabaseStation[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Mediabase.MediabaseStation();
                        theList[counter].LoadRecord(row, localFunction);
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
                return theList;
            }
            public static void MissingStationDataProcessUpdateData1(Mediabase.MediabaseStation mediabaseStation)
            {
                CMM.SpinsToDate addSpinsToDate = new CMM.SpinsToDate();

                //check to see if we aren't doing spins process
                bool spinsProcessRunning = Mediabase.FileDownload.ProcessRunning();
                if (spinsProcessRunning)
                {
                    return;
                }

                //we want to get the song history directly from Mediabase for the station we are working with
                MediabaseWebService.StationSongHistory[] stationSongHistoryList = MediabaseWebService.StationSongHistory.Get1(mediabaseStation.MediabaseStationName);

                //if we didn't get anything from the server, then it's probably timed out
                //so we just move on
                if (stationSongHistoryList.Length == 0)
                {
                    return;
                }

                //get the current list in the cmm database
                CMM.Song.SpinsToDate[] spinsToDateList = CMM.Song.SpinsToDate.GetSpinsToDateByStationList(mediabaseStation.MediabaseStationID);

                //filter out the records that we need to look for
                #region
                for (int spinCounter = 0; spinCounter < spinsToDateList.Length; spinCounter++)
                {
                    CMM.Song.SpinsToDate spinsToDateRecord = spinsToDateList[spinCounter];
                    spinsToDateRecord.ValidRecord = true;

                    //if we don't have a last updated
                    if (string.IsNullOrEmpty(spinsToDateRecord.LastUpdated))
                    {
                        spinsToDateRecord.ValidRecord = false;
                    }

                    //if we don't have first monitored date
                    if (string.IsNullOrEmpty(spinsToDateRecord.FirstMonitoredDate))
                    {
                        spinsToDateRecord.ValidRecord = false;
                    }

                }
                CMM.Song.SpinsToDate[] filteredSpinsToDate = Array.FindAll(spinsToDateList, x => x.ValidRecord == false);


                //loop through and add/update what is needed
                for (int spinCounter = 0; spinCounter < filteredSpinsToDate.Length; spinCounter++)
                {
                    Console.WriteLine("--- Primary | Updating Song #" + (spinCounter + 1) + " of " + filteredSpinsToDate.Length);

                    CMM.Song.SpinsToDate spinsToDateRecord = filteredSpinsToDate[spinCounter];
                    addSpinsToDate = new CMM.SpinsToDate();

                    //filter out mediabase log
                    MediabaseWebService.StationSongHistory[] filteredHistory = Array.FindAll(stationSongHistoryList, x => x.MediabaseSongID == spinsToDateRecord.MediabaseSongID);

                    //if we found the record
                    if (filteredHistory.Length > 0)
                    {
                        MediabaseWebService.StationSongHistory songHistory = filteredHistory[0];

                        //create a reference to a new SpinsToDate Record and add it
                        addSpinsToDate.MediabaseSongID = spinsToDateRecord.MediabaseSongID;
                        addSpinsToDate.MediabaseStationID = spinsToDateRecord.MediabaseStationID;
                        addSpinsToDate.StationToDate_DP1 = songHistory.DP1;
                        addSpinsToDate.StationToDate_DP2 = songHistory.DP2;
                        addSpinsToDate.StationToDate_DP3 = songHistory.DP3;
                        addSpinsToDate.StationToDate_DP4 = songHistory.DP4;
                        addSpinsToDate.StationToDate_DP5 = songHistory.DP5;
                        addSpinsToDate.MarketSpinsToDate = -3;
                        addSpinsToDate.FirstMonitoredDate = Functions.cmm_date(songHistory.FirstMonitored);
                        addSpinsToDate.UpdateMediabase();
                    }
                    else
                    {
                        //create a reference to a new SpinsToDate Record and add it
                        addSpinsToDate.MediabaseSongID = spinsToDateRecord.MediabaseSongID;
                        addSpinsToDate.MediabaseStationID = spinsToDateRecord.MediabaseStationID;
                        addSpinsToDate.RemoveRecord();
                    }
                }
                #endregion


                //now filter out any stationSongHistory and get any records that aren't in the SpinsToDate
                //loop through the station song history and see if there are any NEW records
                #region
                for (int counter = 0; counter < stationSongHistoryList.Length; counter++)
                {
                    //get a quick reference to the song history and iniitalize it as false
                    MediabaseWebService.StationSongHistory songHistory = stationSongHistoryList[counter];
                    songHistory.ValidRecord = false;

                    //loop through the spins to date to see if we have a record
                    for (int spinCounter = 0; spinCounter < spinsToDateList.Length; spinCounter++)
                    {
                        CMM.Song.SpinsToDate spinsToDateRecord = spinsToDateList[spinCounter];


                        if (spinsToDateRecord.MediabaseSongID == songHistory.MediabaseSongID)
                        {
                            songHistory.ValidRecord = true;
                            break;
                        }
                    }
                }
                stationSongHistoryList = Array.FindAll(stationSongHistoryList, x => x.ValidRecord == false);

                for (int counter = 0; counter < stationSongHistoryList.Length; counter++)
                {
                    Console.WriteLine("--- Secondary | Updating Song #" + (counter + 1) + " of " + stationSongHistoryList.Length);

                    //get reference to recrd
                    MediabaseWebService.StationSongHistory songHistory = stationSongHistoryList[counter];

                    addSpinsToDate = new CMM.SpinsToDate();
                    addSpinsToDate.MediabaseSongID = songHistory.MediabaseSongID;
                    addSpinsToDate.MediabaseStationID = mediabaseStation.MediabaseStationID;
                    addSpinsToDate.StationToDate_DP1 = songHistory.DP1;
                    addSpinsToDate.StationToDate_DP2 = songHistory.DP2;
                    addSpinsToDate.StationToDate_DP3 = songHistory.DP3;
                    addSpinsToDate.StationToDate_DP4 = songHistory.DP4;
                    addSpinsToDate.StationToDate_DP5 = songHistory.DP5;
                    addSpinsToDate.MarketSpinsToDate = -3;
                    addSpinsToDate.FirstMonitoredDate = Functions.cmm_date(songHistory.FirstMonitored);
                    addSpinsToDate.UpdateMediabase();

                }
                #endregion

                //update mediabase station to most update
                mediabaseStation.Update("LastManualSpinsToDate", "getdate()");
            }

        }
        /*******************************************************************************************************/

    }

}
