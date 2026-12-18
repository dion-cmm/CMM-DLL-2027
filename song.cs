using System;
using System.Data;
using System.Runtime.Serialization;
namespace CMM
{
   

    [DataContract]
    public class Song
    {
        #region

        //****************************************************************************************************************
        public const int MasterTableID = 3;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int CMMSongID = 0;
        public int SongID = 0; //need this for the Reflection (page display)
        public int MediabaseSongID = 0;
        public int ArtistID = 0;
        public string SongTitle = "";
        public string SongYear = "";
        public string DateAdded = null;
        public string MediabaseSongCode = "";
        public string AddedBy = "";
        public int MediabaseLength = 0;
        public int NumStationsWithAirplayLogs = 0;
        public string MaxAirplayLogDate = "";
        public int MasterMediabaseSongID = 0; //4.8.22
        public int RecordLabelID = 0;
        public string RecordLabel = "";
        public string RecordLabelGroup = "";
        public int AverageSongLength = 0; //8.10.22
        public int BeatsPerMinute = 0; //7.22.25 - FI: 10071
        public Artist ArtistInformation = null;
        //dion_delete public string MediabaseFirstPlayedDate = ""; //2.26.28

        public int GenreID = 0; //4.30.23 ID:8993
                                //these aren't stored, but are used for other Classes/Purposes
                                //dion_delete public string Genre1 = "";
                                //dion_delete   public string Tempo = "";

        //For CustomConsolidated
        public bool ExportSong = true;


        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;


        //****************************************************************************************************************
        #endregion

        #region

        //****************************************************************************************************************
        public Song()
        {

        }
        public Song(int cmmSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-information");
                data.AddParam("@CMMSongID", cmmSongID);
                dt = data.GetData(true, "Song.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Songs.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("CMMSongID", cmmSongID);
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
            try
            {
                this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongID"));
                this.SongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongID"));
                this.ArtistID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ArtistID"));
                this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID"));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle");
                this.SongYear = DatabaseConnect.DataRowField(row, "SongYear");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.MediabaseSongCode = DatabaseConnect.DataRowField(row, "MediabaseSongCode");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.RecordLabel = DatabaseConnect.DataRowField(row, "RecordLabel");
                this.MediabaseLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseLength"));
                this.RecordLabelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RecordLabelID"));
                this.MaxAirplayLogDate = DatabaseConnect.DataRowField(row, "MaxAirplayLogDate");
                this.NumStationsWithAirplayLogs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStationsWithAirplayLogs"));
                this.MasterMediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterMediabaseSongID"));
                this.AverageSongLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AverageSongLength"));
                this.BeatsPerMinute = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BeatsPerMinute"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Song.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {

            CMM.Data.UpdateField(CMM.Song.MasterTableID, fieldName, this.CMMSongID, fieldValue, trackChanges);
        }
        public static string Update(int songID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Song song = new Song(songID);
            string updateFieldValue = Functions.cmm_cstr(fieldValue);
            string tempFieldValue = Functions.cmm_cstr(fieldValue);

            if (tempFieldValue == "INTRANET-CHANGE")
            {
                updateFieldValue = Functions.FormData("FieldValue");
                string fieldType = Functions.FormData("fieldType");
                switch (fieldType)
                {
                    case "datetime":
                        string tempDate = Functions.cmm_date(updateFieldValue);
                        string tempTime = Functions.BuildTime(Functions.FormData("Hour"), Functions.FormData("Minutes"), Functions.FormData("AMPM"));
                        if (!string.IsNullOrEmpty(tempDate))
                        {
                            updateFieldValue = tempDate + " " + tempTime;
                        }
                        else
                        {
                            updateFieldValue = tempDate;
                        }
                        break;
                    case "date":
                        updateFieldValue = Functions.cmm_date(updateFieldValue);
                        break;
                    case "password":
                        break;
                }
            }

            song.Update(fieldName, updateFieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public static int SongIDByMediabaseSongID(int mediabaseSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int songID = 0;
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-songid-from-MediabaseSongID");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                songID = Functions.cmm_cint(data.GetField("CMMSongID", true, "SongIDByMediabaseSongID"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Songs.MaxSongCode", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            return songID;

        }
        public static CMM.Song SongByMediabaseSongID(int mediabaseSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.Song cmmSong = new Song();
            DataTable dt = null;
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-from-MediabaseSongID");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, "Function: project.LoadQuotas");
                foreach (DataRow row in dt.Rows)
                {
                    cmmSong = new CMM.Song();
                    cmmSong.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Songs.MaxSongCode", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            return cmmSong;

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            
            try
            {

               
                if (this.ArtistID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Could not find/add artist");
                }


                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-add");
                data.AddParam("@ArtistID", this.ArtistID);
                data.AddParam("@SongTitle", this.SongTitle);
                data.AddParam("@Year", this.SongYear);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CMMSongID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Song.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "Error: " + ex.Message);

            }
            finally
            {
                data.Dispose();
            }

            if (this.CMMSongID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't Add Song");
            }
            else
            {
                
                return CMM.JSON.jsonWrite(true, this.CMMSongID.ToString());
            }

        }
        public static string Remove(int songID)
        {
            Song song = new CMM.Song(songID);
            return song.Remove();
        }
         public string Remove()
        {
            if (this.CMMSongID == 0)
            {
                return CMM.JSON.jsonWrite(false, "No SongID");
            }
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-remove");
                data.AddParam("@CMMSongID", this.CMMSongID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Song.Delete()", Functions.WebsiteRootLocation());
                log.AddNote("CMMSongID", this.CMMSongID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "Error: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, "success");

        }
        public static Song[] Search(string artistName, string songTitle, int mediabaseSongID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-search");
                data.AddParam("@ArtistSearch", artistName);
                data.AddParam("@TitleSearch", songTitle);
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, "Song.List");
                theList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Song();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static Song[] SongsWithNoMediabaseID()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song[] theList = null;
            int counter = 0;
            string localFunction = "Song.SongsWithNoMediabaseID()";
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "songs-with-no-mediabase-song-id");
                dt = data.GetData(true, localFunction);
                theList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Song();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static Song[] SongsWithMasterMediabaseID()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song[] theList = null;
            int counter = 0;
            string localFunction = "Song.SongsWithMasterMediabaseID()";
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-master-mediabase-song-list");
                dt = data.GetData(true, localFunction);
                theList = new Song[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Song();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }

        public static Song Find(CMM.MediabaseAirPlayLogs[] airPlayLogList, int mediabaseSongID)
        {
            CMM.Song findSong = new Song();
            if (mediabaseSongID == 0)
            {
                return findSong;
            }

            for (int counter = 0; counter < airPlayLogList.Length; counter++)
            {
                CMM.MediabaseAirPlayLogs airPlayLog = airPlayLogList[counter];
                if (airPlayLog.MediabaseSongID == mediabaseSongID)
                {
                    findSong = airPlayLog.SongInformation;
                    break;
                }
            }

            return findSong;
        }

        public static Song FindMatch(string artistName, string songTitle)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song song = new Song();

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-find-match");
                data.AddParam("@ArtistSearch", Functions.cmm_cstr(artistName));
                data.AddParam("@TitleSearch", Functions.cmm_cstr(songTitle));
                dt = data.GetData(true, "Song.List");

                foreach (DataRow row in dt.Rows)
                {
                    song.LoadRecord(row);
                    break; 
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return song;

        }
        public static int FindAlternateMatch(string artistName, string songTitle)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsAlternateName songAlternate = new SongsAlternateName();

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-alternate-match");
                data.AddParam("@ArtistSearch", Functions.cmm_cstr(artistName));
                data.AddParam("@TitleSearch", Functions.cmm_cstr(songTitle));
                dt = data.GetData(true, "Song.FindAlternateMatch");

                foreach (DataRow row in dt.Rows)
                {
                    songAlternate.LoadRecord(row);
                    break;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return songAlternate.MediabaseSongID;

        }

        public static string GetFirstMonitoredDate(int mediabaseSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string firstMonitoredDate = "";


            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-first-monitored-date");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, "Song.List");

                foreach (DataRow row in dt.Rows)
                {
                    firstMonitoredDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "FirstDate"));
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return firstMonitoredDate;
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static void UpdateGRCProcess(string airplayDate = "")
        {
            string localFunction = "Song.UpdateGRCProcess";
            string startTime = DateTime.Now.ToString();

            if (string.IsNullOrEmpty(airplayDate))
            {
                airplayDate = CMM.Functions.cmm_date(GlobalSettings.GetValue(122));
                airplayDate = CMM.Functions.DateAdd(airplayDate, "d", 1);
            }

            try
            {
                //let's get a list of MediabaseSongs by Format for that date
                SongGenreTempo[] songGenreList = SongGenreTempo.ListByAirplayDateMediabase(airplayDate);
                Mediabase.MediabaseStation[] completeMediabaseStationList = UpdateGRCProcesss_GetCompleteStationListMediabase(airplayDate);

                UpdateGRCProcess_ProcessSongsV2(songGenreList, completeMediabaseStationList, airplayDate);

                CMM.GlobalSettings.Update(122, "GlobalSettingValue", airplayDate);
            }

            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Airplay Date: ", airplayDate);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {

            }
        }
        public static void UpdateGRCProcess_ProcessSongs(SongGenreTempo[] songGenreList, Mediabase.MediabaseStation[] completeMediabaseStationList, string airPlayDate)
        {

            //loop through each song in the SongGenreList
            //these records will be songs that are not gold and haven't had a GRC update in the last 7 days
            for (int songGenreCounter = 0; songGenreCounter < songGenreList.Length; songGenreCounter++)
            {
                //get the song/format record to work with
                SongGenreTempo songGenreRecord = songGenreList[songGenreCounter];

                try
                {
                    //if the record hasn't been processed, then we can continue
                    if (!songGenreRecord.RecordProcessed)
                    {
                        //get list of stations that song played on
                        bool continueProcessStation = true;
                        int tryCounter = 0;

                        while (continueProcessStation)
                        {
                            //this will get a list of all the stations that played this song for that airplay date
                            Mediabase.MediabaseStation[] mediabaseStationList = UpdateGRCProcess_StationListMediabase(songGenreRecord.MediabaseSongID, airPlayDate);
                            tryCounter++;

                            if ((mediabaseStationList.Length == 0) || (tryCounter > 100))
                            {
                                continueProcessStation = false;
                            }
                            else
                            {
                                for (int mediabaseStationCounter = 0; mediabaseStationCounter < mediabaseStationList.Length; mediabaseStationCounter++)
                                {
                                    Mediabase.MediabaseStation mediabaseStation = mediabaseStationList[mediabaseStationCounter];

                                    //check to see if the station has already been processed
                                    for (int completeStationCounter = 0; completeStationCounter < completeMediabaseStationList.Length; completeStationCounter++)
                                    {
                                        Mediabase.MediabaseStation comnpleteMediabaseStation = completeMediabaseStationList[completeStationCounter];
                                        if (comnpleteMediabaseStation.MediabaseStationID == mediabaseStation.MediabaseStationID)
                                        {
                                            //if this station hasn't been processed then 
                                            if (!comnpleteMediabaseStation.RecordProcessed)
                                            {
                                                UpdateGRCProcess_ProcessStation(songGenreList, comnpleteMediabaseStation, airPlayDate);
                                                comnpleteMediabaseStation.RecordProcessed = true;
                                            }

                                        }
                                    }

                                }

                            }
                        }
                    }
                }

                finally
                { }


            }
        }

        public static void UpdateGRCProcess_ProcessSongsV2(SongGenreTempo[] songGenreList, Mediabase.MediabaseStation[] completeMediabaseStationList, string airPlayDate)
        {

            //loop through each song in the SongGenreList
            //these records will be songs that are not gold and haven't had a GRC update in the last 7 days
            for (int songGenreCounter = 0; songGenreCounter < songGenreList.Length; songGenreCounter++)
            {
                //get the song/format record to work with
                SongGenreTempo songGenreRecord = songGenreList[songGenreCounter];

                try
                {
                    //if the record hasn't been processed, then we can continue
                    if (!songGenreRecord.RecordProcessed)
                    {
                        //get list of stations that song played on
                        bool continueProcessStation = true;
                        int tryCounter = 0;

                        while (continueProcessStation)
                        {
                            //this will get a list of all the stations that played this song for that airplay date
                            Mediabase.MediabaseStation[] mediabaseStationList = UpdateGRCProcess_StationListMediabase(songGenreRecord.MediabaseSongID, airPlayDate);
                            tryCounter++;

                            if ((mediabaseStationList.Length == 0) || (tryCounter > 100))
                            {
                                continueProcessStation = false;
                            }
                            else
                            {
                                for (int mediabaseStationCounter = 0; mediabaseStationCounter < mediabaseStationList.Length; mediabaseStationCounter++)
                                {
                                    Mediabase.MediabaseStation mediabaseStation = mediabaseStationList[mediabaseStationCounter];

                                    if (mediabaseStation.MediabaseFormatID == songGenreRecord.MediabaseFormatID)
                                    {
                                        UpdateGRCProcess_ProcessStation(songGenreList, mediabaseStation, airPlayDate);
                                        mediabaseStation.RecordProcessed = true;
                                        continueProcessStation = false;
                                        break;

                                    }
                                }
                             
                            }
                        }
                    }
                }
               
                finally
                { }


            }
        }
        public static Mediabase.MediabaseStation[] UpdateGRCProcesss_GetCompleteStationListMediabase(string airPlayDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Mediabase.MediabaseStation[] mediabaseStationList = null;
            int counter = 0;
            string localFunction = "Song.UpdateGRCProcesss_GetCompleteStationListMediabase";
            try
            {
                //get a list of all the songs that were spun yesterday that need a GRC update
                data.StoredProcedure = "Mediabase_Process";
                data.AddParam("@Type", "update-grc-get-list-of-stations-by-mediabase-station");
                data.AddParam("@AirplayDate", airPlayDate);
                dt = data.GetData(true, localFunction);
                mediabaseStationList = new Mediabase.MediabaseStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    mediabaseStationList[counter] = new Mediabase.MediabaseStation();
                    mediabaseStationList[counter].LoadRecord(row, localFunction);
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

            return mediabaseStationList;
        }
        public static Mediabase.MediabaseStation[] UpdateGRCProcess_StationListMediabase(int mediabaseSongID, string airPlayDate)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Mediabase.MediabaseStation[] stationList = null;
            int counter = 0;
            string localFunction = "CMM.Song.UpdateGRCProcess_StationList";

            try
            {
                //get a list of all the songs that were spun yesterday that need a GRC update
                data.StoredProcedure = "Mediabase_Process";
                data.AddParam("@Type", "update-grc-get-list-of-stations-played-song-by-mediabase");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@AirplayDate", airPlayDate);
                dt = data.GetData(true, localFunction);
                stationList = new Mediabase.MediabaseStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Mediabase.MediabaseStation();
                    stationList[counter].LoadRecord(row, localFunction);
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
        public static void UpdateGRCProcess_ProcessStation(SongGenreTempo[] songGenreList, Mediabase.MediabaseStation mediabaseStation, string airPlayDate)
        {
            //get date information
            string tomorrowDate = Functions.DateAdd(airPlayDate, "day", 1);
            tomorrowDate = Functions.DateAdd(tomorrowDate, "second", -1);


            //get a list of all the song information list for that station, for that date
            bool processingError = false;
            CMM.MediabaseWebService.GetSpins[] stationSongSpinsList = CMM.MediabaseWebService.GetSpins.Get(mediabaseStation.MediabaseStationName, airPlayDate, tomorrowDate, ref processingError);

            //let's loop through all the song information (each record is for each song that was played on that station 
            for (int songInfoCounter = 0; songInfoCounter < stationSongSpinsList.Length; songInfoCounter++)
            {
                //get specific record to work with
                CMM.MediabaseWebService.GetSpins songInformation = stationSongSpinsList[songInfoCounter];

                //let's search through all the SongGenre records and find the matching MediabaseSongID/FormatID
                for (int songGenreCounter = 0; songGenreCounter < songGenreList.Length; songGenreCounter++)
                {
                    CMM.SongGenreTempo songGenreRecord = songGenreList[songGenreCounter];

                    //find the match
                    if ((songGenreRecord.MediabaseSongID == songInformation.MediabaseSongID) && (mediabaseStation.MediabaseFormatID == songGenreRecord.MediabaseFormatID))
                    {
                        
                        //if we haven't already processed, then 
                        if (!songGenreRecord.RecordProcessed)
                        {       
                            if (string.IsNullOrEmpty(songInformation.grc))
                            {
                                songInformation.grc = "N";
                            }
                           
                            //if the record doesn't match
                            if (songInformation.grc != songGenreRecord.GRC)
                            {
                                songGenreRecord.Update("GRC", songInformation.grc);
                                switch (songInformation.grc)
                                {
                                    case "C":
                                        songGenreRecord.Update("DateOfCodeC", airPlayDate);
                                        break;
                                    case "R":
                                        songGenreRecord.Update("DateOfCodeR", airPlayDate);
                                        break;
                                    case "G":
                                        songGenreRecord.Update("DateOfCodeG", airPlayDate);
                                        break;
                                }
                            }
                            songGenreRecord.Update("GRCLastUpdated", airPlayDate);
                            songGenreRecord.RecordProcessed = true;                            
                        }
                    }

                }
            }

        }
        public static void UpdateGRCTestSong()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TestSong_Process";
                data.AddParam("@Type", "testsong-update-grc");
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
        public static Song[] SearchMediabase(string artistName, string songTitle)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Song[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-search-mediabase");
                data.AddParam("@ArtistSearch", artistName);
                data.AddParam("@TitleSearch", songTitle);
                dt = data.GetData(true, "Song.List");
                theList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Song();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static SongHistory[] History(int cmmSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongHistory[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-history");
                data.AddParam("@CMMSongID", cmmSongID);
                dt = data.GetData(true, "Song.List");
                theList = new SongHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongHistory();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static ScoreHistory[] GetScoreHistoryByBreakoutID(int cmmSongID, int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ScoreHistory[] theList = null;
            int counter = 0;
            string localFunction = "CMM.Song.GetScoreHistory()";

            CMM.Song cmmSong = new Song(cmmSongID);

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-score-history-by-breakout");
                data.AddParam("@MediabaseSongID", cmmSong.MediabaseSongID);
                data.AddParam("@BreakoutID", breakoutID);
                dt = data.GetData(true, localFunction);
                theList = new ScoreHistory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ScoreHistory();
                    theList[counter].LoadRecord(row, localFunction);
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

            return theList;

        }
        public static DropDownData[] DropDownList(Song[] songList, bool useMediabaseSongID = false)
        {
            DropDownData[] dropDownList = new CMM.DropDownData[songList.Length];

            for (int counter = 0; counter < songList.Length; counter++)
            {
                CMM.Song song = songList[counter];

                dropDownList[counter] = new CMM.DropDownData();
                if (useMediabaseSongID)
                {
                    dropDownList[counter].DropDownValue = song.MediabaseSongID.ToString();
                }
                else
                {
                    dropDownList[counter].DropDownValue = song.CMMSongID.ToString();

                }
                dropDownList[counter].DropDownDescription = song.ArtistTitle();

            }

            return dropDownList;

        }
        public string ArtistTitle()
        {
            Artist artist = new CMM.Artist(this.ArtistID);
            string artistTitle = artist.ArtistName + "-" + this.SongTitle;

            return artistTitle;
        }
        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Song(this.CMMSongID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.Song(this.CMMSongID, this.ArtistTitle(), true, newPage);
            }

        }

        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.Song.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.CMMSongID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public MediabaseWebService.GetHistoricalSpinsByStation GetSpins(string stationName, string startDate, string endDate)
        {
            //used on the intranet and connect

            MediabaseWebService.GetHistoricalSpinsByStation spinData = MediabaseWebService.GetHistoricalSpinsByStation.Get(this.MediabaseSongID, stationName, startDate, endDate);
        

            return spinData;


        }
        public static Breakout[] BreakoutListBySongID(int songID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Breakout[] theList = null;
            int counter = 0;
            string localFunction = "CMM.Song.BreakoutListBySongID";

            CMM.Song cmmsong = new Song(songID);
            int mediabaseSongID =  cmmsong.MediabaseSongID;
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-breakout-list");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, localFunction);
                theList = new Breakout[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Breakout();
                    theList[counter].LoadRecord(row);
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

            return theList;
        }
        
        public class SongHistory
        {
            public int ProjectID = 0;
             public string ProjectName = "";
             public string DateReportDue = "";
             public string SalesOrderName = "";

            public int SalesOrderID = 0;
            public int ScoreUNF = 0;
            public int ScoreNEG = 0;
            public int ScoreDDL = 0;
            public int ScoreNOP = 0;
            public int ScoreLIK = 0;
            public int ScoreFAV = 0;
            public int ScorePOP = 0;
            public int ScorePTL = 0;
            public int Score2POP = 0;
            public double ScoreTAA = 0;
            public int TestSongID = 0;

            public double TotalScoreUNF = 0;
            public double TotalScoreNEG = 0;
            public double TotalScoreDDL = 0;
            public double TotalScoreNOP = 0;
            public double TotalScoreLIK = 0;
            public double TotalScoreFAV = 0;
            public double TotalScorePOP = 0;
            public double TotalScorePTL = 0;
            public double TotalScore2POP = 0;

            //this is calculated from the TAA SCore Table
            public double TotalScoreTAA = 0;


            //
            public int Spins6amMid = 0;
            public int Spins6am7pm = 0;
            public double Spins6amMidPercent = 0;
            public double Spins6am7pmPercent = 0;

            public bool FilterRecord = false;

            public SongHistory() { }
            public void LoadRecord(DataRow row)
            {

                try
                {
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "Song.SongHistory.LoadRecord"));
                    this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", "Song.SongHistory.LoadRecord");
                    this.DateReportDue = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ReportDueDate", "Song.SongHistory.LoadRecord"));
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "Song.SongHistory.LoadRecord");
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", "Song.SongHistory.LoadRecord"));
                    this.ScoreUNF = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreUNF", "Song.SongHistory.LoadRecord"))));
                    this.ScoreNEG = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNEG", "Song.SongHistory.LoadRecord"))));
                    this.ScoreDDL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreDDL", "Song.SongHistory.LoadRecord"))));
                    this.ScoreNOP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreNOP", "Song.SongHistory.LoadRecord"))));
                    this.ScoreLIK = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreLIK", "Song.SongHistory.LoadRecord"))));
                    this.ScoreFAV = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreFAV", "Song.SongHistory.LoadRecord"))));
                    this.ScorePOP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePOP", "Song.SongHistory.LoadRecord"))));
                    this.ScorePTL = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScorePTL", "Song.SongHistory.LoadRecord"))));
                    this.Score2POP = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_csng(DatabaseConnect.DataRowField(row, "Score2POP", "Song.SongHistory.LoadRecord"))));
                    this.ScoreTAA = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ScoreTAA", "Song.SongHistory.LoadRecord"));
                    this.TestSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestSongID", "Song.SongHistory.LoadRecord"));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Song.SongHistory.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static SongHistory[] FilterByProject(SongHistory[] songHistoryList, string projectIDList)
            {
                string[] projectList = Functions.Split(projectIDList);

                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    Song.SongHistory songHistory = songHistoryList[counter];
                    songHistory.FilterRecord = false;

                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        int projectID = Functions.cmm_cint(projectList[projectCounter]);
                        if (songHistory.ProjectID == projectID)
                        {
                            songHistory.FilterRecord = true;
                            break;
                        }
                    }
                }

                songHistoryList = Array.FindAll(songHistoryList, x => x.FilterRecord == true);

                return songHistoryList;

            }
            public static SongHistory[] ComputeSpinPercentages(SongHistory[] songHistoryList)
            {

                int totalSpins6amMid = 0;
                int totalSpins6am7pm = 0;

                for (int songCounter = 0; songCounter < songHistoryList.Length; songCounter++)
                {
                    SongHistory songHistory = songHistoryList[songCounter];
                    Test.TestSongs testSongs = new Test.TestSongs(songHistory.TestSongID);

                    songHistory.Spins6amMid = Mediabase.ComputeSpins6aMid(testSongs.TestDateStationSpinsDP1, testSongs.TestDateStationSpinsDP2, testSongs.TestDateStationSpinsDP3, testSongs.TestDateStationSpinsDP4, testSongs.TestDateStationSpinsDP5);
                    songHistory.Spins6am7pm = Mediabase.ComputeSpins6a7p(testSongs.TestDateStationSpinsDP1, testSongs.TestDateStationSpinsDP2, testSongs.TestDateStationSpinsDP3, testSongs.TestDateStationSpinsDP4, testSongs.TestDateStationSpinsDP5);

                    totalSpins6amMid += songHistory.Spins6amMid;
                    totalSpins6am7pm += songHistory.Spins6am7pm;

                }

                for (int songCounter = 0; songCounter < songHistoryList.Length; songCounter++)
                {
                    SongHistory songHistory = songHistoryList[songCounter];

                    songHistory.Spins6amMidPercent = Functions.cmm_divide(songHistory.Spins6amMid, totalSpins6amMid);
                    songHistory.Spins6am7pmPercent = Functions.cmm_divide(songHistory.Spins6am7pm, totalSpins6am7pm);
                }

                return songHistoryList;

            }
            public static SongHistory ComputeAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF / songHistoryList.Length));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG / songHistoryList.Length));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL / songHistoryList.Length));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP / songHistoryList.Length));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK / songHistoryList.Length));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV / songHistoryList.Length));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP / songHistoryList.Length));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL / songHistoryList.Length));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP / songHistoryList.Length));

                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA / songHistoryList.Length));
                }


                return averageSongHistory;



            }
            public static SongHistory Compute6amMidAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA * songHistory.Spins6amMidPercent;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];
                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP));
                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA));
                }


                return averageSongHistory;



            }
            public static SongHistory Compute6am7pmAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA * songHistory.Spins6am7pmPercent;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];
                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP));
                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA));
                }


                return averageSongHistory;



            }

            public static string GetClass(int originalScore, int newScore)
            {
                if (originalScore == newScore)
                {
                    return "";
                }

                if (originalScore < newScore)
                {
                    return "consolidated-green";
                }

                if (originalScore > newScore)
                {
                    return "consolidated-red";
                }

                return "";
            }

        }
        public class ScoreHistory
        {
            public CMM.Project project = new Project();
            public CMM.SalesOrder salesOrder = new SalesOrder();
            public CMM.Test.TestScores testScores = new CMM.Test.TestScores();


            public ScoreHistory() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFumnction = "CMM.Song.ScoreHistory(" + function + ")";
                try
                {
                    this.project.LoadRecord(row, localFumnction);
                    this.salesOrder.LoadRecord(row, localFumnction);
                    this.testScores.LoadRecord(row, localFumnction);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFumnction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static SongHistory[] FilterByProject(SongHistory[] songHistoryList, string projectIDList)
            {
                string[] projectList = Functions.Split(projectIDList);

                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    Song.SongHistory songHistory = songHistoryList[counter];
                    songHistory.FilterRecord = false;

                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        int projectID = Functions.cmm_cint(projectList[projectCounter]);
                        if (songHistory.ProjectID == projectID)
                        {
                            songHistory.FilterRecord = true;
                            break;
                        }
                    }
                }

                songHistoryList = Array.FindAll(songHistoryList, x => x.FilterRecord == true);

                return songHistoryList;

            }
            public static SongHistory[] ComputeSpinPercentages(SongHistory[] songHistoryList)
            {

                int totalSpins6amMid = 0;
                int totalSpins6am7pm = 0;

                for (int songCounter = 0; songCounter < songHistoryList.Length; songCounter++)
                {
                    SongHistory songHistory = songHistoryList[songCounter];
                    Test.TestSongs testSongs = new Test.TestSongs(songHistory.TestSongID);

                    songHistory.Spins6amMid = Mediabase.ComputeSpins6aMid(testSongs.TestDateStationSpinsDP1, testSongs.TestDateStationSpinsDP2, testSongs.TestDateStationSpinsDP3, testSongs.TestDateStationSpinsDP4, testSongs.TestDateStationSpinsDP5);
                    songHistory.Spins6am7pm = Mediabase.ComputeSpins6a7p(testSongs.TestDateStationSpinsDP1, testSongs.TestDateStationSpinsDP2, testSongs.TestDateStationSpinsDP3, testSongs.TestDateStationSpinsDP4, testSongs.TestDateStationSpinsDP5);

                    totalSpins6amMid += songHistory.Spins6amMid;
                    totalSpins6am7pm += songHistory.Spins6am7pm;

                }

                for (int songCounter = 0; songCounter < songHistoryList.Length; songCounter++)
                {
                    SongHistory songHistory = songHistoryList[songCounter];

                    songHistory.Spins6amMidPercent = Functions.cmm_divide(songHistory.Spins6amMid, totalSpins6amMid);
                    songHistory.Spins6am7pmPercent = Functions.cmm_divide(songHistory.Spins6am7pm, totalSpins6am7pm);
                }

                return songHistoryList;

            }
            public static SongHistory ComputeAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF / songHistoryList.Length));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG / songHistoryList.Length));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL / songHistoryList.Length));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP / songHistoryList.Length));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK / songHistoryList.Length));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV / songHistoryList.Length));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP / songHistoryList.Length));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL / songHistoryList.Length));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP / songHistoryList.Length));

                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA / songHistoryList.Length));
                }


                return averageSongHistory;



            }
            public static SongHistory Compute6amMidAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP * songHistory.Spins6amMidPercent;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA * songHistory.Spins6amMidPercent;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];
                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP));
                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA));
                }


                return averageSongHistory;



            }
            public static SongHistory Compute6am7pmAverage(SongHistory[] songHistoryList)
            {
                SongHistory averageSongHistory = new SongHistory();


                //create summay
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];

                    averageSongHistory.TotalScoreUNF += songHistory.ScoreUNF * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreNEG += songHistory.ScoreNEG * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreDDL += songHistory.ScoreDDL * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreNOP += songHistory.ScoreNOP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreLIK += songHistory.ScoreLIK * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreFAV += songHistory.ScoreFAV * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScorePOP += songHistory.ScorePOP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScorePTL += songHistory.ScorePTL * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScore2POP += songHistory.Score2POP * songHistory.Spins6am7pmPercent;
                    averageSongHistory.TotalScoreTAA += songHistory.ScoreTAA * songHistory.Spins6am7pmPercent;
                }

                //create average
                for (int counter = 0; counter < songHistoryList.Length; counter++)
                {
                    SongHistory songHistory = songHistoryList[counter];
                    averageSongHistory.ScoreUNF = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreUNF));
                    averageSongHistory.ScoreNEG = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNEG));
                    averageSongHistory.ScoreDDL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreDDL));
                    averageSongHistory.ScoreNOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreNOP));
                    averageSongHistory.ScoreLIK = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreLIK));
                    averageSongHistory.ScoreFAV = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreFAV));
                    averageSongHistory.ScorePOP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePOP));
                    averageSongHistory.ScorePTL = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScorePTL));
                    averageSongHistory.Score2POP = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScore2POP));
                    averageSongHistory.ScoreTAA = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(averageSongHistory.TotalScoreTAA));
                }


                return averageSongHistory;



            }

            public static string GetClass(int originalScore, int newScore)
            {
                if (originalScore == newScore)
                {
                    return "";
                }

                if (originalScore < newScore)
                {
                    return "consolidated-green";
                }

                if (originalScore > newScore)
                {
                    return "consolidated-red";
                }

                return "";
            }

        }

        public static int SongIDFromSongCode(string songCode)
        {
            DatabaseConnect data = new DatabaseConnect();
            int songID = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-id-by-songcode");
                data.AddParam("@SongCode", songCode);
                songID = Functions.cmm_cint(data.GetField("CMMSongID", true, "SongIDFromSongCode"));

            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return songID;

        }
        public string ArtistName()
        {
            if (this.ArtistInformation == null)
            {
                this.ArtistInformation = new Artist(this.ArtistID);
            }

            return this.ArtistInformation.ArtistName;
        }
        public void LoadArtistInformation()
        {
            if (this.ArtistInformation == null)
            {
                this.ArtistInformation = new Artist(this.ArtistID);
            }
        }
        

        public static string GetGRCCode(SongGenreTempo[] songGenreTempList, int mediabaseSongID)
        {                      
            for (int genreTempoCounter = 0; genreTempoCounter < songGenreTempList.Length; genreTempoCounter++)
            {
                CMM.SongGenreTempo genreTempo = songGenreTempList[genreTempoCounter];
                if (genreTempo.MediabaseSongID == mediabaseSongID)
                {
                    return genreTempo.GRC;                    
                }
            }

           

            return "X";
        }


        public class SpinsToDate
        {
            //****************************************************************************************************************
            //spins from beginning of time to tesdate
            public int MediabaseSongID = 0;
            public int MediabaseStationID = 0;
            public int SpinsDP1 = 0;//midnight - 6am
            public int SpinsDP2 = 0;//6am - 10am
            public int SpinsDP3 = 0;//10am - 3pm
            public int SpinsDP4 = 0;//3pm - 7pm
            public int SpinsDP5 = 0;//7pm - midnight           

            public int MarketSpinsToDate = 0;
            public string LastUpdated = "";
            public string FirstMonitoredDate = "";

            public bool IsSpinsToDate = false;
            public int ComputedSpinCount = 0;
            public int SpinRank = -1;
            public int QuintileValue = 0;
            public string SpinStyleName = "";
            public bool ValidRecord = false;
            //****************************************************************************************************************

            //****************************************************************************************************************
            public SpinsToDate() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "Song.SpinsToDate.LoadRecord(" + function + ")";
                try
                {

                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                    this.SpinsDP1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP1", localFunction));
                    this.SpinsDP2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP2", localFunction));
                    this.SpinsDP3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP3", localFunction));
                    this.SpinsDP4 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP4", localFunction));
                    this.SpinsDP5 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationToDate_DP5", localFunction));
                    this.MarketSpinsToDate = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketSpinsToDate", localFunction));
                    this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", localFunction);
                    this.FirstMonitoredDate = DatabaseConnect.DataRowField(row, "FirstMonitoredDate", localFunction);

                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", localFunction));


                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            //****************************************************************************************************************
            public static SpinsToDate[] GetSpinCountsByDateRangeMediabase(int mediabaseStationID, ResearchAnalystReport.SpinOption spinOption)
            {
                SpinsToDate[] spinCountList = null;

                //let's get the day part counts, coming in sorted by Mediabase Song iD
                SpinCountsDayPart[] dayPartList = SpinCountsDayPart.GetSpinCountsByDateRangeMediabase(mediabaseStationID, spinOption);


                int currentMediabaseSongID = 0;
                int numUniqueSongs = 0;

                //let's figure out how many unique songs we have
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    SpinCountsDayPart dayPartSpin = dayPartList[counter];
                    if (dayPartSpin.MediabaseSongID != currentMediabaseSongID)
                    {
                        numUniqueSongs++;
                    }

                    currentMediabaseSongID = dayPartSpin.MediabaseSongID;
                }

                //reset the spin count array
                spinCountList = new SpinsToDate[numUniqueSongs];
                int recordCounter = -1;

                //now let's go back through and add each unique mediabase song id
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    SpinCountsDayPart dayPartSpin = dayPartList[counter];

                    if (dayPartSpin.MediabaseSongID != currentMediabaseSongID)
                    {
                        recordCounter++;
                        spinCountList[recordCounter] = new SpinsToDate();
                        spinCountList[recordCounter].MediabaseSongID = dayPartSpin.MediabaseSongID;
                    }
                    currentMediabaseSongID = dayPartSpin.MediabaseSongID;
                }

                //now for each spincount record, let's compute the conunts
                for (int spinCounter = 0; spinCounter < spinCountList.Length; spinCounter++)
                {
                    SpinsToDate spinsToDate = spinCountList[spinCounter];
                    //get reference to the MBSID
                    int mediabaseSongID = spinsToDate.MediabaseSongID;

                    //now loop through all the records and find the ones that match MBSID
                    for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                    {
                        SpinCountsDayPart dayPartSpin = dayPartList[dayPartCounter];

                        //if we have matching MBSID
                        if (dayPartSpin.MediabaseSongID == mediabaseSongID)
                        {
                            //make sure we have a valid day of the week
                            #region
                            bool validDayOfWeek = false;
                            //Sunday = 1; Monday=2; Saturday=7
                            if ((dayPartSpin.WeekDay == 1) && (spinOption.Sunday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 2) && (spinOption.Monday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 3) && (spinOption.Tuesday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 4) && (spinOption.Wednesday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 5) && (spinOption.Thursday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 6) && (spinOption.Friday))
                            {
                                validDayOfWeek = true;
                            }
                            if ((dayPartSpin.WeekDay == 7) && (spinOption.Saturday))
                            {
                                validDayOfWeek = true;
                            }
                            #endregion


                            if (validDayOfWeek)
                            {
                                switch (dayPartSpin.DayPart)
                                {
                                    case 1:
                                        spinsToDate.SpinsDP1 += dayPartSpin.DayPartTotal;
                                        break;
                                    case 2:
                                        spinsToDate.SpinsDP2 += dayPartSpin.DayPartTotal;
                                        break;
                                    case 3:
                                        spinsToDate.SpinsDP3 += dayPartSpin.DayPartTotal;
                                        break;
                                    case 4:
                                        spinsToDate.SpinsDP4 += dayPartSpin.DayPartTotal;
                                        break;
                                    case 5:
                                        spinsToDate.SpinsDP5 += dayPartSpin.DayPartTotal;
                                        break;
                                }
                            }
                        }
                    }
                }
                   
                return spinCountList;
            }
            public static SpinsToDate[] GetSpinCountsByDateRangeMediabase(int mediabaseStationID, string startDate, string endDate, bool excludeWeekend = false)
            {
                SpinsToDate[] spinCountList = null;

                CMM.MediabaseAirPlayLogs[] airplayList = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(mediabaseStationID, startDate, endDate);

                //let's get the day part counts
                SpinCountsDayPart[] dayPartList = SpinCountsDayPart.GetSpinCountsByDateRangeMediabase(mediabaseStationID, startDate, endDate, excludeWeekend);


                int currentMediabaseSongID = 0;
                int numUniqueSongs = 0;

                //let's find # unique
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    SpinCountsDayPart dayPartSpin = dayPartList[counter];
                    if (dayPartSpin.MediabaseSongID != currentMediabaseSongID)
                    {
                        numUniqueSongs++;
                    }

                    currentMediabaseSongID = dayPartSpin.MediabaseSongID;
                }

                //now reset
                spinCountList = new SpinsToDate[numUniqueSongs];
                int recordCounter = -1;

                //now let's go back through and add
                currentMediabaseSongID = 0;
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    SpinCountsDayPart dayPartSpin = dayPartList[counter];

                    
                    if (dayPartSpin.MediabaseSongID != currentMediabaseSongID)
                    {
                        recordCounter++;
                        spinCountList[recordCounter] = new SpinsToDate();
                        spinCountList[recordCounter].MediabaseSongID = dayPartSpin.MediabaseSongID;
                    }

                    switch (dayPartSpin.DayPart)
                    {
                        case 1:
                            spinCountList[recordCounter].SpinsDP1 = dayPartSpin.DayPartTotal;
                            break;
                        case 2:
                            spinCountList[recordCounter].SpinsDP2 = dayPartSpin.DayPartTotal;
                            break;
                        case 3:
                            spinCountList[recordCounter].SpinsDP3 = dayPartSpin.DayPartTotal;
                            break;
                        case 4:
                            spinCountList[recordCounter].SpinsDP4 = dayPartSpin.DayPartTotal;
                            break;
                        case 5:
                            spinCountList[recordCounter].SpinsDP5 = dayPartSpin.DayPartTotal;
                            break;
                    }

                    currentMediabaseSongID = dayPartSpin.MediabaseSongID;
                }

                return spinCountList;
            }
            //****************************************************************************************************************


            //****************************************************************************************************************
            public static SpinsToDate FindRecord(SpinsToDate[] spinCountList, int mediabaseSongID)
            {
                SpinsToDate foundSpinCount = new SpinsToDate();
                bool isSpinsToDate = false;
                int mediabaseStationID = 0;

                for (int counter = 0; counter < spinCountList.Length; counter++)
                {
                    SpinsToDate spinCount = spinCountList[counter];

                    //see if this list is a Spins To Date
                    isSpinsToDate = spinCount.IsSpinsToDate;
                    mediabaseStationID = spinCount.MediabaseStationID;
                    if (spinCount.MediabaseSongID == mediabaseSongID)
                    {
                        return spinCount;
                    }
                }

                //if we could't find a record and it's a SpinsToDate record then we need to go find it
                if (isSpinsToDate)
                {
                    CMM.MediabaseWebService.GetHistoricalSpinsByStation spinsData = GetSpinsToDateFromMediabase(mediabaseSongID, mediabaseStationID);

                    foundSpinCount.MediabaseSongID = mediabaseSongID;
                    foundSpinCount.MediabaseStationID = mediabaseStationID;
                    foundSpinCount.SpinsDP1 = spinsData.DP1;
                    foundSpinCount.SpinsDP2 = spinsData.DP2;
                    foundSpinCount.SpinsDP3 = spinsData.DP3;
                    foundSpinCount.SpinsDP4 = spinsData.DP4;
                    foundSpinCount.SpinsDP5 = spinsData.DP5;

                    foundSpinCount.MarketSpinsToDate = spinsData.MarketSpinsToDate;
                    foundSpinCount.FirstMonitoredDate = spinsData.FirstMonitored;
                    foundSpinCount.LastUpdated = spinsData.LastMonitored;

                }
                return foundSpinCount;
            }
            //****************************************************************************************************************

            //****************************************************************************************************************
            public static SpinsToDate[] MatchBackVersions(SpinsToDate[] spinList)
            {
                Song[] songList = SongsWithMasterMediabaseID();


                for (int spinCount = 0; spinCount < spinList.Length; spinCount++)
                {
                    SpinsToDate spinToDate = spinList[spinCount];

                    for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                    {
                        Song song = songList[songCounter];

                        if (song.MediabaseSongID == spinToDate.MediabaseSongID)
                        {
                            spinToDate.MediabaseSongID = song.MasterMediabaseSongID;
                            break;
                        }
                    }
                }

                return spinList;
            }


            //****************************************************************************************************************
            public static SpinsToDate[] GetSpinsToDateByStation(int mediabaseStationID)
            {
                //get referecenc to the mediabase station
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(mediabaseStationID);
                
                //this will make sure that we have a first monitored date
                //dionx - 6.6.26 CMM.SongSpinProcessing.FirstMonitoredProcess.MissingStationDataProcessUpdateData1(mediabaseStation);

                //now pull the list from the CMM Databvase
                SpinsToDate[] spinCountList = GetSpinsToDateByStationList(mediabaseStationID);         
                
                return spinCountList;
            }
            public static SpinsToDate[] GetSpinsToDateByStationList(int mediabaseStationID)
            {
                string localFunction = "Song.SpinCount.GetSpinCountsSpinsToDateByStation";

                SpinsToDate[] spinCountList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-by-station");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    dt = data.GetData(true, localFunction);
                    spinCountList = new SpinsToDate[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        spinCountList[counter] = new SpinsToDate();
                        spinCountList[counter].LoadRecord(row, localFunction);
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

                return spinCountList;
            }
            //****************************************************************************************************************


            //****************************************************************************************************************
            public static void UpdateNewFirstMonitored()
            {
                for (int numTries = 1; numTries <= 27; numTries++)
                {
                    SpinsToDate[] recordList = GetSpinsToDateAll_DIONTEMP();

                    for (int counter = 0; counter < recordList.Length; counter++)
                    {
                        CMM.Song.SpinsToDate spinsToDate = recordList[counter];

                        string newDate = Functions.cmm_date(spinsToDate.FirstMonitoredDate);

                        if (!string.IsNullOrEmpty(newDate))
                        {
                            if (Functions.GetModValue(counter, 1000) == 0)
                            {
                                Console.WriteLine("#" + (counter + 1) + " of " + recordList.Length);
                            }
                            NewFirstMonitoredDateUpdate(spinsToDate.MediabaseSongID, spinsToDate.MediabaseStationID, newDate);
                        }
                    }
                }
            }

            public static SpinsToDate[] GetSpinsToDateAll_DIONTEMP()
            {
                string localFunction = "Song.SpinCount.GetSpinsToDateAll";

                SpinsToDate[] spinCountList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {
                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-first-monitored-temp");
                    dt = data.GetData(true, localFunction);
                    spinCountList = new SpinsToDate[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        spinCountList[counter] = new SpinsToDate();
                        spinCountList[counter].LoadRecord(row, localFunction);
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

                return spinCountList;
            }

            public static void NewFirstMonitoredDateUpdate(int mediabaseSongID, int mediabaseStationID, string newDate)
            {
                
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-first-update-new-first-monitored");
                    data.AddParam("@MediabaseSongID", mediabaseSongID);
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@FirstMonitoredDate", newDate);
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                }
                finally
                {
                    data.Dispose();
                }
            }
            //****************************************************************************************************************



            //****************************************************************************************************************
            public static CMM.MediabaseWebService.GetHistoricalSpinsByStation GetSpinsToDateFromMediabase(int mediabaseSongID, int mediabaseStationID)
            {
                CMM.MediabaseWebService.GetHistoricalSpinsByStation spinData = new CMM.MediabaseWebService.GetHistoricalSpinsByStation();

                int songID = CMM.Song.SongIDByMediabaseSongID(mediabaseSongID);
                CMM.Song song = new CMM.Song(songID);
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(mediabaseStationID);

                string startDate = "";
                string endDate = Functions.Today();
                string stationName = mediabaseStation.MediabaseStationName;

                spinData = song.GetSpins(stationName, startDate, endDate);

                return spinData;
            }
            //****************************************************************************************************************



            //****************************************************************************************************************
            public int Compute6aMid()
            {
                return Mediabase.ComputeSpins6aMid(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);

            }
            public int Compute6am7pm()
            {
                return Mediabase.ComputeSpins6a7p(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);

            }
            public int ComputeAllDay()
            {
                return Mediabase.ComputeSpinsAll(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);

            }
            public int DION_DELETE_ComputeMarket6aMid()
            {
                return 0;
              //  return Mediabase.ComputeSpins6aMid(this.MarketSpinsDP1, this.MarketSpinsDP2, this.MarketSpinsDP3, this.MarketSpinsDP4, this.MarketSpinsDP5);

            }
            public int DION_DELETE_ComputeMarket6am7pm()
            {
                return 0;
                
           //     return Mediabase.ComputeSpins6a7p(this.MarketSpinsDP1, this.MarketSpinsDP2, this.MarketSpinsDP3, this.MarketSpinsDP4, this.MarketSpinsDP5);

            }
            public int DION_DELETE_ComputeMarketAllDay()
            {
                return 0;

             //   return Mediabase.ComputeSpinsAll(this.MarketSpinsDP1, this.MarketSpinsDP2, this.MarketSpinsDP3, this.MarketSpinsDP4, this.MarketSpinsDP5);

            }
            public int GetSpinCount(int dayPartType)
            {
                int spinCount = 0;

                switch (dayPartType)
                {
                    case Mediabase.DAYPART_6AM7PM:
                        spinCount = Mediabase.ComputeSpins6a7p(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);
                        break;
                    case Mediabase.DAYPART_ALLDAY:
                        spinCount = Mediabase.ComputeSpinsAll(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);
                        break;
                    case Mediabase.DAYPART_NONOVERNIGHT:
                        spinCount = Mediabase.ComputeSpins6aMid(this.SpinsDP1, this.SpinsDP2, this.SpinsDP3, this.SpinsDP4, this.SpinsDP5);
                        break;
                    case Mediabase.DAYPART_DP1:
                        spinCount = this.SpinsDP1;
                        break;
                    case Mediabase.DAYPART_DP2:
                        spinCount = this.SpinsDP2;
                        break;
                    case Mediabase.DAYPART_DP3:
                        spinCount = this.SpinsDP3;
                        break;
                    case Mediabase.DAYPART_DP4:
                        spinCount = this.SpinsDP4;
                        break;
                    case Mediabase.DAYPART_DP5:
                        spinCount = this.SpinsDP5;
                        break;
                }

                return spinCount;

            }
            public int GetMarketSpinCount(int dayPartType)
            {
                int spinCount = 0;

                switch (dayPartType)
                {
                    case Mediabase.DAYPART_6AM7PM:
                        spinCount = -1;
                //        spinCount = Mediabase.ComputeSpins6a7p(this.MarketSpinsDP1, this.MarketSpinsDP2, this.MarketSpinsDP3, this.MarketSpinsDP4, this.MarketSpinsDP5);
                        break;
                    case Mediabase.DAYPART_ALLDAY:
                        spinCount = this.MarketSpinsToDate;
                        break;
                    case Mediabase.DAYPART_NONOVERNIGHT:
                        spinCount = -1;
                        //          spinCount = Mediabase.ComputeSpins6aMid(this.MarketSpinsDP1, this.MarketSpinsDP2, this.MarketSpinsDP3, this.MarketSpinsDP4, this.MarketSpinsDP5);
                        break;
                    case Mediabase.DAYPART_DP1:
                        spinCount = -1;
                        //         spinCount = this.MarketSpinsDP1;
                        break;
                    case Mediabase.DAYPART_DP2:
                        spinCount = -1;
                        //        spinCount = this.MarketSpinsDP2;
                        break;
                    case Mediabase.DAYPART_DP3:
                        spinCount = -1;
                        //       spinCount = this.MarketSpinsDP3;
                        break;
                    case Mediabase.DAYPART_DP4:
                        spinCount = -1;
                        //       spinCount = this.MarketSpinsDP4;
                        break;
                    case Mediabase.DAYPART_DP5:
                        spinCount = -1;
                        //        spinCount = this.MarketSpinsDP5;
                        break;
                }

                return spinCount;

            }
            //****************************************************************************************************************
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public class SpinCountsDayPart
        {
            public int MediabaseSongID = 0;
            public int DayPartTotal = 0;
            public int DayPart;
            public int WeekDay = 0; //Sunday = 1; Saturday = 7
            public SpinCountsDayPart() { }

            public bool ValidRecord = false;

        
            public void LoadRecord(DataRow row)
            {
                try
                {

                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", "SpinCountsDayPart"));
                    this.DayPartTotal = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPartTotal", "SpinCountsDayPart"));
                    this.DayPart = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPart", "SpinCountsDayPart"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("SpinCountsDayPart.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }


            //new
            public static SpinCountsDayPart[] GetSpinCountsByDateRangeMediabase(int mediabaseStationID, ResearchAnalystReport.SpinOption spinpOption)
            {
                SpinCountsDayPart[] spinCountList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "GetSpinCountsByDateRangeMediabase";

                string endDate = spinpOption.SpinEndDate;
                string startDate = spinpOption.SpinStartDate;
                try
                {

                    endDate = Functions.DateAdd(endDate, "d", 1);
                    endDate = Functions.DateAdd(endDate, "s", -1);

                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-spings-by-date-range-by-day-of-week");                    
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, localFunction);
                    spinCountList = new SpinCountsDayPart[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        spinCountList[counter] = new SpinCountsDayPart();
                        spinCountList[counter].LoadRecord(row);
                        spinCountList[counter].WeekDay = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeekDay", "SpinCountsDayPart"));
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


                //now that we have it let's get rid of day parts
                //1=Sunday, 2-Mon, 3-Tue, 4=Wed, 5=Thru, 6-Fri; 7=saturday
                for (int spinCounter = 0; spinCounter < spinCountList.Length; spinCounter++)
                {
                    SpinCountsDayPart record = spinCountList[spinCounter];

                    record.ValidRecord = true;

                    if (!spinpOption.Monday)
                    {
                        if (record.DayPart == 2)
                        {
                            record.ValidRecord = false;
                        }
                    }

                    if (!spinpOption.Tuesday)
                    {
                        if (record.DayPart == 3)
                        {
                            record.ValidRecord = false;
                        }
                    }

                    if (!spinpOption.Wednesday)
                    {
                        if (record.DayPart == 4)
                        {
                            record.ValidRecord = false;
                        }
                    }

                    if (!spinpOption.Thursday)
                    {
                        if (record.DayPart == 5)
                        {
                            record.ValidRecord = false;
                        }
                    }

                    if (!spinpOption.Friday)
                    {
                        if (record.DayPart == 6)
                        {
                            record.ValidRecord = false;
                        }
                    }

                    if (!spinpOption.Saturday)
                    {
                        if (record.DayPart == 7)
                        {
                            record.ValidRecord = false;
                        }
                    }
                    if (!spinpOption.Sunday)
                    {
                        if (record.DayPart == 1)
                        {
                            record.ValidRecord = false;
                        }
                    }




                }

                spinCountList = Array.FindAll(spinCountList, x => x.ValidRecord == true);


                return spinCountList;
            }


            public static SpinCountsDayPart[] GetSpinCountsByDateRangeMediabase(int mediabaseStationID, string startDate, string endDate, bool excludeWeekend)
            {
                SpinCountsDayPart[] spinCountList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "GetSpinCountsByDateRangeMediabase";

                try
                {

                    endDate = Functions.DateAdd(endDate, "d", 1);
                    endDate = Functions.DateAdd(endDate, "s", -1);

                    data.StoredProcedure = "MediabaseAirplayLogs_Process";

                    if (!excludeWeekend)
                    {
                        data.AddParam("@Type", "mediabase-airplaylogs-spings-by-date-range-all");
                    }
                    else
                    {
                        data.AddParam("@Type", "mediabase-airplaylogs-spings-by-date-range-non-weekend");
                    }

                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, localFunction);
                    spinCountList = new SpinCountsDayPart[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        spinCountList[counter] = new SpinCountsDayPart();
                        spinCountList[counter].LoadRecord(row);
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


                return spinCountList;
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public class SpinMonitorDates
        {
            public int MediabaseSongID = 0;
            public string FirstMonitoredDate = "";
            public string LastUpdated = "";

            public SpinMonitorDates() { }
            public void LoadRecord(DataRow row, string function)
            {

                try
                {

                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.FirstMonitoredDate = DatabaseConnect.DataRowField(row, "FirstMonitoredDate", function);
                    this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log("Song.SpinMonitorDates.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static SpinMonitorDates[] GetMonitorDatesMediabase(int mediabaseStationID)
            {
                string localFunction = "GetMonitorDatesMediabase";

                SpinMonitorDates[] monitorDateList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                try
                {

                    data.StoredProcedure = "MediabaseSpinsToDate_Process";
                    data.AddParam("@Type", "mediabase-spins-to-date-monitor-dates-by-stationid");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    dt = data.GetData(true, localFunction);
                    monitorDateList = new SpinMonitorDates[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        monitorDateList[counter] = new SpinMonitorDates();
                        monitorDateList[counter].LoadRecord(row, localFunction);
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

                return monitorDateList;
            }
            public static SpinMonitorDates FindRecord(SpinMonitorDates[] monitorDateList, int mediabaseSongID)
            {

                for (int counter = 0; counter < monitorDateList.Length; counter++)
                {
                    SpinMonitorDates monitorDate = monitorDateList[counter];
                    if (monitorDate.MediabaseSongID == mediabaseSongID)
                    {
                        return monitorDate;
                    }
                }

                SpinMonitorDates noMonitorDate = new SpinMonitorDates();
                return noMonitorDate;
            }

     
        }
        //****************************************************************************************************************

        #endregion
    }//Song


    public class SongsAlternateName
    {
        #region

        //****************************************************************************************************************
        private int MasterTableID =  443;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int SongsAlternateNameID = 0;
        public int MediabaseSongID = 0;
        public string ArtistName = "";
         public string SongTitle = "";
        public int AlternateMediabaseSongID = 0;
         public string DateAdded = null;
        public string AddedBy = "";
         public string DateRemoved = null;
         public string RemovedBy = "";
        //****************************************************************************************************************
        #endregion

        #region

        //****************************************************************************************************************
        public SongsAlternateName()
        {

        }
        public SongsAlternateName(int songsAlternateNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongsAlternateName()";
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-alternate-information");
                data.AddParam("@SongsAlternateNameID", songsAlternateNameID);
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
            try
            {
                this.SongsAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsAlternateNameID"));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                this.AlternateMediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlternateMediabaseSongID"));
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle");
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("Song.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {

            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SongsAlternateNameID, fieldValue, trackChanges);
        }
        public static string Update(int songsAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongsAlternateName songsAlternateName = new SongsAlternateName(songsAlternateNameID);
            songsAlternateName.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }     
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongsAlternateName.Add()";
            try
            {
                if (this.MediabaseSongID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Could not find/add artist");
                }
                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-alternate-add");
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SongsAlternateNameID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "Error: " + ex.Message);

            }
            finally
            {
                data.Dispose();
            }

            if (this.SongsAlternateNameID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't Add Song");
            }
            else
            {

                this.Update("ArtistName", this.ArtistName);
                this.Update("SongTitle", this.SongTitle);
                this.Update("AlternateMediabaseSongID", this.AlternateMediabaseSongID);

                return CMM.JSON.jsonWrite(true, this.SongsAlternateNameID.ToString());
            }

        }
        public static void Remove(int songsAlternateNameID)
        {
            SongsAlternateName songsAlternateName = new CMM.SongsAlternateName(songsAlternateNameID);
            songsAlternateName.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            DatabaseConnect data = new DatabaseConnect();        
        }
        public static SongsAlternateName[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongsAlternateName[] theList = null;
            int counter = 0;
            string localFunction = "SongsAlternateName.List()";

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-alternate-list");
                dt = data.GetData(true, localFunction);
                theList = new SongsAlternateName[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongsAlternateName();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static SongsAlternateName[] ListByMediabaseSongID(int mediabaseSongID)
        {
            SongsAlternateName[] theList = List();

            theList = Array.FindAll(theList, x => x.MediabaseSongID == mediabaseSongID);

            return theList;
        }
        public static int FindSong(SongsAlternateName[] songsAlternateNameList, string artistName, string songTitle, int findMediabaseSongID)
        {
            int mediabaseSongID = 0;

            for (int counter = 0; counter < songsAlternateNameList.Length; counter++)
            {
                SongsAlternateName songsAlternateName = songsAlternateNameList[counter];

                if (!string.IsNullOrEmpty(artistName))
                {
                    if (Functions.LowerCase(songsAlternateName.ArtistName) == Functions.LowerCase(artistName))
                    {
                        if (Functions.LowerCase(songsAlternateName.SongTitle) == Functions.LowerCase(songTitle))
                        {
                            mediabaseSongID = songsAlternateName.MediabaseSongID;
                            return mediabaseSongID;
                        }
                    }
                }
                

                if (findMediabaseSongID > 0)
                {
                    if (findMediabaseSongID == songsAlternateName.AlternateMediabaseSongID)
                    {
                        mediabaseSongID = songsAlternateName.MediabaseSongID;
                        return mediabaseSongID;
                    }
                }
            }

            return mediabaseSongID;
        }
        //****************************************************************************************************************

      
        #endregion
    }//Song
    public class CMMHook
    {

        /*************************************************************************/
        public const int MasterTableID = 340;
        /*************************************************************************/

        /*************************************************************************/
        public int CMMHookID = 0;
        public int CMMSongID = 0;
        public int OldCMMSongID = 0;        
         public string HookTitle = "";
         public string HookFileName = "";
        public bool PrimaryHook = false;
        public bool RemoveHook = false;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public CMMHook()
        {
        }
        public CMMHook(int cmmHookID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "CMMHook()";

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-hook-information");
                data.AddParam("@CMMHookID", cmmHookID);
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
            string localFunction = "CMMHook.LoadRecord(" + function + ")";
            try
            {
                this.CMMHookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMHookID", localFunction));
                this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID"));
                this.OldCMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OldCMMSongID"));
                this.RemoveHook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RemoveHook"));
                this.PrimaryHook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PrimaryHook"));
                this.HookTitle = DatabaseConnect.DataRowField(row, "HookTitle");
                this.HookFileName = DatabaseConnect.DataRowField(row, "HookFileName");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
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
            CMM.Data.UpdateField(CMMHook.MasterTableID, fieldName, this.CMMHookID, fieldValue);
        }
        public static void Update(int cmmHookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMMHook hook = new CMMHook(cmmHookID);
            hook.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            
            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-hook-add");
                data.AddParam("@CMMSongID", this.CMMSongID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CMMHookID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.CMMHookID > 0)
            {

                this.Update("HookTitle", this.HookTitle);
                this.Update("HookFileName", this.HookFileName);

                return CMM.JSON.jsonWrite(true, this.CMMHookID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Hook");
            }

        }
        public static string Remove(int cmmHookID)
        {
            CMM.CMMHook hook = new CMM.CMMHook(cmmHookID);
            return hook.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.CMMHookID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this hook");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {
            this.Update("HookTitle", this.HookTitle);
            this.Update("HookFileName", this.HookFileName);

            return CMM.JSON.jsonWrite(true, this.CMMHookID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static CMMHook[] List(int cmmSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "CMMHook.List()";
            CMMHook[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "song-hook-list");
                data.AddParam("@CMMSongID", cmmSongID);
                dt = data.GetData(true, localFunction);
                list = new CMMHook[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMMHook();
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
                //*****************************************************
                
                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        /*************************************************************************/

    }

}
