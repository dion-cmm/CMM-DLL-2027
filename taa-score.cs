using System;
using System.Data;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace CMM
{
    public class TAAScore
    {        
        /*************************************************************************/
        //private const int MasterTableID = 346;
        /*************************************************************************/

        /*************************************************************************/
        public int TAAScoreID = 0;
        public int StationID = 0;
        public int MediabaseSongID = 0;
        public double Score = -1; //this is the defaul
        public string ScoreDate = "";
        public int TAAQuintile = 0;
        public string GRC = "";
        public int SpokeCluster = 0;

        /*************************************************************************/

        /*************************************************************************/
        public TAAScore()
        {
        }
        public TAAScore(int stationID, int mediabaseSongID, string scoreDate = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TAAScore()";

            if (string.IsNullOrEmpty(scoreDate))
            {
                scoreDate = TAAScore.MostRecentDateByStation(stationID);
            }
            try
            {

                data.StoredProcedure = "TAAScore_Process";
                data.AddParam("@Type", "taa-score-get-score");
                data.AddParam("@StationID", stationID);
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@Date", Functions.cmm_date(scoreDate));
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
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TAAScore.LoadRecord(" + function + ")";
            try
            {
                this.TAAScoreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TAAScoreID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.Score = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "TAAScore", function));
                this.ScoreDate = DatabaseConnect.DataRowField(row, "ScoreDate", function);
                this.TAAQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TAAQuintile", function));
                this.GRC = DatabaseConnect.DataRowField(row, "GRC", function);
                this.SpokeCluster = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpokeCluster", function));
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
        public static TAAScore GetMostRecentScore(int stationID, int mediabaseSongID)
        {
            TAAScore score = new TAAScore(stationID, mediabaseSongID, "");
            return score;
        }
        public static TAAScore GetMostRecentScore(int stationID, int mediabaseSongID, string taaScoreDate)
        {
            TAAScore score = new TAAScore(stationID, mediabaseSongID, taaScoreDate);
            return score;
        }
        public static TAAScore GetScore(TAAScore[] taaScoreList, int mediabaseSongID)
        {
            TAAScore defaultTAAScore = new TAAScore();
            for (int counter = 0; counter < taaScoreList.Length; counter++)
            {
                TAAScore taaScore = taaScoreList[counter];
                if (taaScore.MediabaseSongID== mediabaseSongID)
                {
                    return taaScore;
                }
            }

            return defaultTAAScore;
        }
        public static double GetScore(int stationID, int mediabaseSongID, string scoreDate )
        {
            TAAScore score = new TAAScore(stationID, mediabaseSongID, scoreDate);            
            return score.Score;
        }
        public static double GetTAASCoreByTestSongID(int testSongID)
        {
            CMM.Test.TestSongs testSong = new Test.TestSongs(testSongID);

            if (testSong.TAAScore < 0)
            {
                CMM.Project project = new Project(testSong.ProjectID);
                CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                string mondaysDate = Functions.cmm_mondaysDate(project.TestDate);
                testSong.TAAScore = CMM.TAAScore.GetScore(salesOrder.StationID, testSong.MediabaseSongID, mondaysDate);
                if (testSong.TAAScore >= 0)
                {
                    testSong.Update("TAAScore", testSong.TAAScore);
                }
            }

            return testSong.TAAScore;

        }
        public static double WriteTAAScoreByTestSongID(int testSongID, double taaScore)
        {
            if (taaScore < 0)
            {
                taaScore = GetTAASCoreByTestSongID(testSongID);
            }

            return WriteTAAScore(taaScore);
        }
        public static double WriteTAAScore(double taaScore)
        {
            double writeScore = 0;

            if (taaScore > 0)
            {
                writeScore = Functions.RoundDownAt5(taaScore, 3);
            }           

            return writeScore;
        }
        /*************************************************************************/
        public static string WriteTAAScoreHTML(double taaScore)
        {
            string writeScore = "";

            if (taaScore > 0)
            {
                writeScore = Functions.cmm_cstr(Functions.RoundDownAt5(taaScore, 3));
            }

            return writeScore;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string MostRecentDateByStation_DELETE_022822(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TAAScore.MostRecentDateByStation()";
            string mostRecentDate = "N/A";

            try
            {

                data.StoredProcedure = "TAAScore_Process";
                data.AddParam("@Type", "taa-most-recent-date-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    mostRecentDate = DatabaseConnect.DataRowField(row, "MostRecentDate", localFunction);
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

            return mostRecentDate;

        }

        public static string MostRecentDateByStation(int stationID)
        {
            CMM.Station station = new CMM.Station(stationID);
            string mostRecentDate = CMM.Functions.cmm_date(station.TAAMaxDate);
            

            return mostRecentDate;

        }
        public static TAAScore[] ListByStation(int stationID)
        {
            //get the most recent date
            string mostRecentDate = MostRecentDateByStation(stationID);

            string localFunction = "TAASCore.ListByStation";
            TAAScore[] list = new TAAScore[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            mostRecentDate = CMM.Functions.cmm_date(mostRecentDate);
            if (!string.IsNullOrEmpty(mostRecentDate))
            {
                try
                {
                    data.StoredProcedure = "TAAScore_Process";
                    data.AddParam("@Type", "taa-most-recent-station-list");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@Date", mostRecentDate);
                    dt = data.GetData(true, localFunction);
                    list = new TAAScore[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new TAAScore();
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
            }
          

            return list;
        }
        public static TAAScore[] ListByStationByDate(int stationID, string taaDate)
        {
            string localFunction = "TAASCore.ListByStationByDate";
            TAAScore[] list = new TAAScore[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            taaDate = CMM.Functions.cmm_date(taaDate);
            if (!string.IsNullOrEmpty(taaDate))
            {
                try
                {
                    data.StoredProcedure = "TAAScore_Process";
                    data.AddParam("@Type", "taa-most-recent-station-list");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@Date", taaDate);
                    dt = data.GetData(true, localFunction);
                    list = new TAAScore[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new TAAScore();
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
            }


            return list;
        }
        public static NPG.Song[] CreateNPGSongList(TAAScore[] taaScoreList, int stationID)
        {
            NPG.Song[] npgSongList = new NPG.Song[taaScoreList.Length];

            for (int songCounter = 0; songCounter < taaScoreList.Length; songCounter++)
            {
                TAAScore taaScore = taaScoreList[songCounter];

                npgSongList[songCounter] = new NPG.Song();
                npgSongList[songCounter].MediabaseSongID = taaScore.MediabaseSongID;
                npgSongList[songCounter].TAAScore = taaScore.Score;
            }

            CMM.Station cmmStation = new Station(stationID);
            CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

            npgSongList = NPG.Song.SetGenreTempoCRG(npgSongList, mediabaseStation.MediabaseFormatID);



            return npgSongList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static Station[] ListOfStationToRunQuintiles()
        {           

            string localFunction = "TAASCore.ListOfStationToRunQuintiles";
            Station[] list = new Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

           try
                {
                    data.StoredProcedure = "TAAScore_Process";
                    data.AddParam("@Type", "taa-station-list-to-run-quintiles");
                    dt = data.GetData(true, localFunction);
                    list = new Station[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Station();
                        list[counter].LoadRecord(row);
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

      
        /*************************************************************************/
        /* DELETE OLD CODE - *DION */
        /*************************************************************************/

        public static void ImportTAAScore()
        {
            int CriticalMassMediaAppID = 83;

            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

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
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();
            #endregion

            string localFunction = "TAASCore.ImportTAAScore";
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TAAScore_Process_ImportLinkedServer";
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

            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed Processing";
            cmmApp.UpdateProcessingLog(true, true);

        }
        public static void ComputeTAAQuintiles(int stationID, string testScore)
        {

            string localFunction = "TAASCore.ComputeTAAQuintiles(stationID, testScore)";
            CMM.Station cmmStation = new Station(stationID);
            CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

            //make sure we have a mediabase format
            int mediabaseFormatID = mediabaseStation.MediabaseFormatID;
            if (mediabaseFormatID == 0)
            {
                CMM.Format format = new Format(cmmStation.FormatID);
                mediabaseFormatID = format.MediabaseFormatID;
            }

            if (!string.IsNullOrEmpty(testScore))
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "TAAScore_Process";
                    data.AddParam("@Type", "taa-grc-and-quintile");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                    data.AddParam("@Date", testScore);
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
        public static void ComputeTAAQuintiles()
        {
            int CriticalMassMediaAppID = 125;

            //let's get the global setting to see if we want to process the quintiles
            //if not, exti
            CMM.GlobalSettings processTAAQuintile = new GlobalSettings(224);
            if (!Functions.cmm_cbool(processTAAQuintile.GlobalSettingValue))
            {
                return;
            }


            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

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
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();
            #endregion

            /********************************************************/
            /* get the list of stations */
            /********************************************************/
            cmmApp.CurrentProcessingMessage = "Getting List Of Stations....";
            cmmApp.UpdateProcessingLog();
            Station[] stationList = ListOfStationToRunQuintiles();

            int recordCounter = 0;
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                recordCounter++;
                cmmApp.CurrentProcessingMessage = "Processing Station " + recordCounter + " of " + stationList.Length;
                cmmApp.UpdateProcessingLog();

                Station station = stationList[stationCounter];
                ComputeTAAQuintiles(station.StationID);
            }

            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed Processing: " + recordCounter + " Station(s)";
            cmmApp.UpdateProcessingLog(true, true);

            processTAAQuintile.Update("GlobalSettingValue", 0);

        }
        public static void ComputeTAAQuintiles(int stationID)
        {
            CMM.Station cmmStation = new Station(stationID);

            //if it's already been done
            if (cmmStation.TAAQuintileComputed)
            {
                return;
            }

            string mostRecentDate = CMM.Functions.cmm_date(MostRecentDateByStation(stationID));
            ComputeTAAQuintiles(stationID, mostRecentDate);


        }
        /*************************************************************************/

        /*************************************************************************/
        public static Station[] TAAHistoryListOfStations(int mediabaseSongID)
        {
            string localFunction = "TAASCore.TAAHistoryListOfStations";
            Station[] list = new Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-taa-history-station-list");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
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
        public static TAAScore[] TAAHistory(int mediabaseSongID, int stationID, string startDate = "", string endDate = "")
        {
            string localFunction = "TAASCore.TAAHistory";
            TAAScore[] list = new TAAScore[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-taa-history");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                list = new TAAScore[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TAAScore();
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
        /*************************************************************************/

        /*************************************************************************/
        public class TAAScoreDate
        {
            /*************************************************************************/
             public string ScoreDate = "";
            public bool ValidRecord = true;
            /*************************************************************************/

            /*************************************************************************/
            public TAAScoreDate() { }
            private void LoadRecord(DataRow row, string function)
            {
                string localFunction = "TAAScoreDate.LoadRecord(" + function + ")";
                try
                { 
                    this.ScoreDate = DatabaseConnect.DataRowField(row, "ScoreDate", function);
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
            public static TAAScoreDate[] List(int stationID)
            {
                string localFunction = "TAAScoreDate.List";
                TAAScoreDate[] list = new TAAScoreDate[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "TAAScore_Process";
                    data.AddParam("@Type", "taa-most-date-list-by-station");
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    list = new TAAScoreDate[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new TAAScoreDate();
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
            public static DropDownData[] DropDownList(TAAScoreDate[] taaScoreDateList, string defaultHeader = "")
            {


                DropDownData[] dropDownList = new DropDownData[taaScoreDateList.Length];
                int recordCounter = 0;

                if (!string.IsNullOrEmpty(defaultHeader))
                {
                    dropDownList = new DropDownData[taaScoreDateList.Length + 1];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = "";
                    dropDownList[recordCounter].DropDownDescription = defaultHeader;
                    recordCounter++;
                }

                for (int counter = 0; counter < taaScoreDateList.Length; counter++)
                {
                    TAAScoreDate taaScoreDate = taaScoreDateList[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = CMM.Functions.cmm_date(taaScoreDate.ScoreDate.ToString());
                    dropDownList[recordCounter].DropDownDescription = CMM.Functions.cmm_date(taaScoreDate.ScoreDate.ToString());
                    recordCounter++;
                }

                return dropDownList;

            }
            /*************************************************************************/
        }
        /*************************************************************************/

        public class Import
        {

            /*************************************************************************/
            /* New Import process*/
            /* 8.19.21 - DJR */
            /*************************************************************************/
            public int TAAStationID = 0;

            public Import()
            { }

            public static void ImportTAAScore(string mondaysDate = "")
            {
                int CriticalMassMediaAppID = 83;

                //if we don't have a date sent in, then let's get monday's date
                if (string.IsNullOrEmpty(mondaysDate))
                {
                    mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
                }

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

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
                cmmApp.CurrentProcessingMessage = "Begin Processing....";
                cmmApp.UpdateProcessingLog();
                #endregion

                //first we need to get the file from MusicLab
                bool downloadSuccess = DownloadFile(mondaysDate);
                bool storedProcedureSuccess = false;

                if(downloadSuccess)
                {
                    storedProcedureSuccess = RunStoredProcedure();
                }
                

                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed Processing";
                cmmApp.UpdateProcessingLog(true, true);

            }

            public static bool DownloadFile(string mondaysDate = "")
            {
                //the location on the local network to save the file as
                string downloadFilePath = CMM.Globals.SQLServerTempUploadLocation() + "taa_scores.csv";
                bool downloadSuccess = true;
                string localFunction = "TAAScore.Import.DownloadFile";

                //the filename on the AWS server
                string fileName = ""; 

                

                //the dateing of the file is week - 1
                //per Anto - the file name change every week. The dates are Sunday to Saturday current week - 1.
                //ex. WEEK_DATE_2021-08-08_2021-08-14.csv
                string sundayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", -8),false,true); //               
                string saturdayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", -2), false, true);

                //build the file name
                string sundayDateFormatted = Functions.GetYear(sundayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(sundayDate),2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(sundayDate),2);
                string saturdayDateFormatted = Functions.GetYear(saturdayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(saturdayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(saturdayDate), 2);

                fileName = "WEEK_DATE_" + sundayDateFormatted + "_" + saturdayDateFormatted + ".csv";

                //added the musiclab folder
                fileName = "rr/" + fileName;

                //let's remove the local file if it exists
                Functions.FileRemove(downloadFilePath);

                string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
                string awsKeyID = MusicLab.GetAWSKeyID();


                try
                {
                    //make an amzazon connection
                    AmazonS3Client client = new AmazonS3Client(awsKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);
                    TransferUtility fileTransferUtility = new TransferUtility(client);

                    //download the file
                    fileTransferUtility.Download(downloadFilePath, "musiclab-sources", fileName);
                    downloadSuccess = true;
                }
                catch (AmazonS3Exception s3Exception)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", s3Exception.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    downloadSuccess = false;
                }

                return downloadSuccess;
            }

        
            public static bool DownloadHistoricalFile(string mondaysDate = "")
            {
                //the location on the local network to save the file as
                string monthNumber = Functions.cmm_leadingZeros(Functions.GetMonthNumber(mondaysDate), 2);
                string dayNumber = Functions.cmm_leadingZeros(Functions.GetDayOfMonth(mondaysDate), 2);

                string downloadFilePath = CMM.Globals.SQLServerTempUploadLocation() + "taa_scores_" + monthNumber + "_" + dayNumber + ".csv";
                bool downloadSuccess = true;
                string localFunction = "TAAScore.Import.DownloadFile";

                //the filename on the AWS server
                string fileName = "";



                //the dateing of the file is week - 1
                //per Anto - the file name change every week. The dates are Sunday to Saturday current week - 1.
                //ex. WEEK_DATE_2021-08-08_2021-08-14.csv
                string sundayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", -8), false, true); //               
                string saturdayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", -2), false, true);

                //build the file name
                string sundayDateFormatted = Functions.GetYear(sundayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(sundayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(sundayDate), 2);
                string saturdayDateFormatted = Functions.GetYear(saturdayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(saturdayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(saturdayDate), 2);

                fileName = "WEEK_DATE_" + sundayDateFormatted + "_" + saturdayDateFormatted + ".csv";

                //added the musiclab folder
                fileName = "rr/" + fileName;

                //let's remove the local file if it exists
                Functions.FileRemove(downloadFilePath);

                string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
                string awsKeyID = MusicLab.GetAWSKeyID();

                try
                {
                    //make an amzazon connection
                    AmazonS3Client client = new AmazonS3Client(awsKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);
                    TransferUtility fileTransferUtility = new TransferUtility(client);

                    //download the file
                    fileTransferUtility.Download(downloadFilePath, "musiclab-sources", fileName);
                    downloadSuccess = true;
                }
                catch (AmazonS3Exception s3Exception)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", s3Exception.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    downloadSuccess = false;
                }

                return downloadSuccess;
            }
            public static bool RunStoredProcedure()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "TAASCore.Import.RunStoredProcedure";
                bool storedProcedureSuccess = true;
                DataTable dt = null;
                int rowCounter = 0;
                TAAScore.Import[] badFileList = null;

                try
                {
                    data.StoredProcedure = "TAAScore_ImportFile";
                    dt = data.GetData(true, localFunction);
                    badFileList = new TAAScore.Import[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        badFileList[rowCounter] = new TAAScore.Import();
                        badFileList[rowCounter].TAAStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TAAStationID"));
                        rowCounter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    storedProcedureSuccess = false;
                }
                finally
                {
                    data.Dispose();
                }

                CMM.Email emailNotice = new Email(CMM.Email.INTRANET, 218);
                emailNotice.EmailRequestID = 183;
                string stationList = "";

                for (int badCounter = 0; badCounter < badFileList.Length; badCounter++)
                {
                    int taaStationID = badFileList[badCounter].TAAStationID;

                    stationList += taaStationID.ToString() + "<br>";
                }
                emailNotice.Message = Functions.cmm_replace(emailNotice.Message, "[STATION_LIST]", stationList);
                emailNotice.Send();

                return storedProcedureSuccess;
            }

        }
    }
}
