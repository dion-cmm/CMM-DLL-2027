using System;
using System.Data;
using System.Linq;

namespace CMM
{
    public class SongStationGSelectorSettting
    {
        /**************************************************************************/
        public const int MasterTableID = 414;
        private const int CriticalMassMediaAppID = 229;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int SongStationGSelectorSettingID = 0;
        public int StationID = 0;
        public int MediabaseSongID = 0;
        public string GSelectorCategory = "";
        public string GSelectorTempo = "";
        public string GSelectorMood = "";
        public string GSelectorEnergy = "";
        public string GSelectorSoundCode = "";
        public string GSelectorGenre = "";
        public string ArtistName = "";
        public string SongTitle = "";
        public string DateAdded = "";
        public int MusicPointID = 0;
        public int GSelectorServerDatabaseID = 0;
        public string GSelectorTheme = ""; //added 2.16.22
        public string GSelectorEra = "";  //added 3.26.24
        public string GSelectorMondayDate = "";
        public string GSelectorGUID = "";
        public string GSelectorLogDate = ""; //10.3.22
        public string GSelectorLogEndDate = ""; //10/3/222
        public string GSselectorContent = ""; //8/1/23

        //--NON DB
        public int ShowOrder = 999;
        public bool RecordChange = false;

        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion

        #region
        /**************************************************************************/
        public SongStationGSelectorSettting()
        {

        }
        public SongStationGSelectorSettting(int songStationGSelectorSettingID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongStationGSelectorSettting()";
            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-information");
                data.AddParam("@songStationGSelectorSettingID", songStationGSelectorSettingID);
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
        #endregion

        #region
        /**************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "SongStationGSelectorSettting.LoadRecord(" + function + ")";
            try
            {

                this.SongStationGSelectorSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongStationGSelectorSettingID"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                this.GSelectorCategory = DatabaseConnect.DataRowField(row, "GSelectorCategory");
                this.GSelectorTempo = DatabaseConnect.DataRowField(row, "GSelectorTempo");
                this.GSelectorMood = DatabaseConnect.DataRowField(row, "GSelectorMood");
                this.GSelectorEnergy = DatabaseConnect.DataRowField(row, "GSelectorEnergy");
                this.GSelectorSoundCode = DatabaseConnect.DataRowField(row, "GSelectorSoundCode");
                this.GSelectorGenre = DatabaseConnect.DataRowField(row, "GSelectorGenre");
                this.GSelectorTheme = DatabaseConnect.DataRowField(row, "GSelectorTheme");
                this.GSelectorEra = DatabaseConnect.DataRowField(row, "GSelectorEra");
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.MusicPointID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MusicPointID"));
                this.GSelectorServerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseID"));
                this.GSelectorMondayDate = DatabaseConnect.DataRowField(row, "GSelectorMondayDate");
                this.GSelectorLogDate = DatabaseConnect.DataRowField(row, "GSelectorLogDate");
                this.GSelectorLogEndDate = DatabaseConnect.DataRowField(row, "GSelectorLogEndDate");
                this.GSselectorContent = DatabaseConnect.DataRowField(row, "GSselectorContent");
                this.GSelectorGUID = DatabaseConnect.DataRowField(row, "GSelectorGUID");
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SongStationGSelectorSettting.MasterTableID, fieldName, this.SongStationGSelectorSettingID, fieldValue, trackChanges);
        }
        public static string Update(int songStationGSelectorSettingID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongStationGSelectorSettting setting = new SongStationGSelectorSettting(songStationGSelectorSettingID);
            setting.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-add");
                data.AddParam("@MediabasesongID", this.MediabaseSongID);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@GSelectorCategory", this.GSelectorCategory);
                data.AddParam("@GSelectorTempo", this.GSelectorTempo);
                data.AddParam("@GSelectorMood", this.GSelectorMood);
                data.AddParam("@GSelectorEnergy", this.GSelectorEnergy);
                data.AddParam("@GSelectorSoundCode", this.GSelectorSoundCode);
                data.AddParam("@GSelectorGenre", this.GSelectorGenre);
                data.AddParam("@ArtistName", this.ArtistName);
                data.AddParam("@SongTitle", this.SongTitle);
                data.AddParam("@MusicPointID", this.MusicPointID);
                data.AddParam("@GSelectorServerDatabaseID", this.GSelectorServerDatabaseID);
                data.AddParam("@GSelectorTheme", this.GSelectorTheme);
                data.AddParam("@GSelectorEra", this.GSelectorEra);
                data.AddParam("@GSelectorMondayDate", this.GSelectorMondayDate);
                data.AddParam("@GSelectorLogDate", this.GSelectorLogDate);
                data.AddParam("@GSelectorGUID", this.GSelectorGUID);
                data.AddParam("@GSselectorContent", this.GSselectorContent);
                this.SongStationGSelectorSettingID = data.NewID();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.SongStationGSelectorSettingID = -1;
                
            }
            finally
            {
                data.Dispose();
            }


        }
        public static string Remove(int songStationGSelectorSettingID)
        {
            CMM.SongStationGSelectorSettting settings = new CMM.SongStationGSelectorSettting(songStationGSelectorSettingID);
            return settings.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return "";
        }
        /**************************************************************************/
        #endregion

        #region
        /**************************************************************************/
        public static void CleanUpOldRecords()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-database-clean-up");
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
        /**************************************************************************/

        /**************************************************************************/
        public static CMM.Station[] ListOfStationsWithNoPrimary()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] theList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.ListOfStationsWithNoPrimary()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-stations-with-no-primary");
                dt = data.GetData(true, localFunction);
                theList = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMM.Station();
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
                dt.Dispose();
                data.Dispose();
            }
            return theList;
        }
        public static CMM.Station[] ListOfStationsWithMultiPrimary()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] theList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.ListOfStationsWithMultiPrimary()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-stations-with-multi-primary");
                dt = data.GetData(true, localFunction);
                theList = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMM.Station();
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
                dt.Dispose();
                data.Dispose();
            }
            return theList;
        }
        /**************************************************************************/


        /**************************************************************************/
        public static LogDate[] AvailableDateListByGSelectorServerDatabase(int gSelectorServerDatabaseID)
        {
            //5.27.22 - created the option for log and pull date
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            LogDate[] dateList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.AvailableDateListByGSelectorServerDatabase()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-date-list-by-database");
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
                dt = data.GetData(true, localFunction);
                dateList = new LogDate[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    dateList[counter] = new LogDate();

                  //  dateList[counter].MondayDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MondayDate"));
                    dateList[counter].LogPullDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "GSelectorLogDate"));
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
            return dateList;
        }
        public static CMM.DropDownData[] AvailableDateListByGSelectorServerDatabaseDropDownList(int gSelectorServerDatabaseID)
        {
            LogDate[] dateList = AvailableDateListByGSelectorServerDatabase(gSelectorServerDatabaseID);
            int recordCounter = -1;
            CMM.DropDownData[] dropDownList = null;

            //if there are none then only show this
            if (dateList.Length == 0)
            {
                dropDownList = new CMM.DropDownData[2];

                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "";
                dropDownList[recordCounter].DropDownDescription = "-- None --";

                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "01/01/00";
                dropDownList[recordCounter].DropDownDescription = "-- Most Recent --";
            }
            else
            {
                dropDownList = new CMM.DropDownData[dateList.Length + 1];

                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "01/01/00";
                dropDownList[recordCounter].DropDownDescription = "-- Most Recent --";
            }

            for (int counter = 0; counter < dateList.Length; counter++)
            {
                string logDate = dateList[counter].LogPullDate;

                string dayOfWeek = Functions.GetDayOfWeekName(logDate);

                string viewDate = logDate + " (" + dayOfWeek + ")";
                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = logDate.ToString();
                dropDownList[recordCounter].DropDownDescription = viewDate;
            }

            return dropDownList;

        }

    
        /**************************************************************************/
        public static string GetMostRecentDate(int gSelectorServerDatabaseID)
        {
            string mostRecentDate = "";

            LogDate[] dateList = AvailableDateListByGSelectorServerDatabase(gSelectorServerDatabaseID);

            if (dateList.Length > 0)
            {
                mostRecentDate = dateList[0].LogPullDate;
            }

            return mostRecentDate;


        }
        public static string GetMostRecentDateSinceDate(int gSelectorServerDatabaseID, string sinceDate)
        {
            string mostRecentDate = "";

            sinceDate = Functions.cmm_date(sinceDate);
            bool dateFound = false;

            LogDate[] dateList = AvailableDateListByGSelectorServerDatabase(gSelectorServerDatabaseID);

            for (int dateCounter = 0; dateCounter < dateList.Length; dateCounter++)
            {
                string checkDate = Functions.cmm_date(dateList[dateCounter].LogPullDate);

                if (checkDate == sinceDate)
                {
                    dateFound = true;
                }
                else
                {
                    if (dateFound)
                    {
                        mostRecentDate = checkDate;
                        break;
                    }
                }
            }
            

            return mostRecentDate;


        }
        /**************************************************************************/

        /**************************************************************************/
        public static SongStationGSelectorSettting[] ListMostRecentByStationDatabase(int gSelectorServerDatabaseID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongStationGSelectorSettting[] theList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.ListByStation()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-list-by-station-database");
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
                dt = data.GetData(true, localFunction);
                theList = new SongStationGSelectorSettting[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongStationGSelectorSettting();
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
        public static SongStationGSelectorSettting[] ListByLogDateByStationDatabase(int gSelectorServerDatabaseID, string logDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongStationGSelectorSettting[] theList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.ListByServerByDate()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-list-by-station-database-by-log-date");
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
                data.AddParam("@GSelectorLogDate", logDate);
                dt = data.GetData(true, localFunction);
                theList = new SongStationGSelectorSettting[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongStationGSelectorSettting();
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

            CMM.SongsAlternateName[] songAlternateList = CMM.SongsAlternateName.List();

            for (int songCounter = 0; songCounter < theList.Length; songCounter++)
            {
                SongStationGSelectorSettting songStationGSelectorSettting = theList[songCounter];

                int overrideMediabaseSongID = CMM.SongsAlternateName.FindSong(songAlternateList, "", "", songStationGSelectorSettting.MediabaseSongID);
                if (overrideMediabaseSongID > 0)
                {
                    songStationGSelectorSettting.MediabaseSongID = overrideMediabaseSongID;
                }
            }


            return theList;
        }
       
        /**************************************************************************/
        /**************************************************************************/
        public static SongStationGSelectorSettting[] GetMultipleCategoryList(int gSelectorServerDatabaseID, string mondaysDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongStationGSelectorSettting[] theList = null;
            int counter = 0;
            string localFunction = "SongStationGSelectorSettting.GetMultipleCategoryList()";

            try
            {
                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-database-songs-with-multiple-categories");
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
                data.AddParam("@GSelectorMondayDate", mondaysDate);
                dt = data.GetData(true, localFunction);
                theList = new SongStationGSelectorSettting[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongStationGSelectorSettting();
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
        /**************************************************************************/

        /**************************************************************************/
        public static SongStationGSelectorSettting FindRecord(SongStationGSelectorSettting[] settingList, string artistName, string songTitle)
        {
            SongStationGSelectorSettting setting = new SongStationGSelectorSettting();

            for (int counter = 0; counter < settingList.Length; counter++)
            {
                SongStationGSelectorSettting checkSetting = settingList[counter];
                if ((checkSetting.ArtistName == artistName) && (checkSetting.SongTitle == songTitle))
                {
                    return checkSetting;
                }
            }

            return setting;

        }
        public static SongStationGSelectorSettting FindRecord(SongStationGSelectorSettting[] settingList, int mediabaseSongID)
        {
            SongStationGSelectorSettting setting = new SongStationGSelectorSettting();

            for (int counter = 0; counter < settingList.Length; counter++)
            {
                SongStationGSelectorSettting checkSetting = settingList[counter];
                if ((checkSetting.MediabaseSongID == mediabaseSongID))
                {
                    return checkSetting;
                }
            }

            return setting;

        }
        /**************************************************************************/
        
        /**************************************************************************/
        public static SongStationGSelectorSettting[] AddShowOrder(SongStationGSelectorSettting[] songStationGSelectorSetttingList, SongCategory[] songCategoryList)
        {

            for (int counter = 0; counter < songStationGSelectorSetttingList.Length; counter++)
            {
                SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[counter];
                songStationGSelectorSettting.ShowOrder = 999;

                for (int songCategoryCounter = 0; songCategoryCounter < songCategoryList.Length; songCategoryCounter++)
                {
                    SongCategory songCategory = songCategoryList[songCategoryCounter];

                    if (songCategory.SongCategoryName == songStationGSelectorSettting.GSelectorCategory)
                    {
                        //songStationGSelectorSettting.ShowOrder = songCategory.ReportDisplayOrder;
                    }
                }
            }


            Array.Sort(songStationGSelectorSetttingList, delegate (SongStationGSelectorSettting x, SongStationGSelectorSettting y) { return x.ShowOrder.CompareTo(y.ShowOrder); });
            return songStationGSelectorSetttingList;


        }


        public static SongStationGSelectorSettting[] RemoveDuplicateSongs(SongStationGSelectorSettting[] songStationGSelectorSetttingList)
        {

            songStationGSelectorSetttingList = songStationGSelectorSetttingList.OrderBy(a => a.MediabaseSongID).ThenBy(a => a.GSelectorCategory).ToList().ToArray();
            songStationGSelectorSetttingList = SongStationGSelectorSettting.SetValidStatus(songStationGSelectorSetttingList, true);


            //
            int currentMediabaseSongID = 0;
            string currentCategory = "";

            for (int counter = 0; counter < songStationGSelectorSetttingList.Length; counter++)
            {
                SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[counter];

                if (currentMediabaseSongID == songStationGSelectorSettting.MediabaseSongID)
                {
                    if (currentCategory == songStationGSelectorSettting.GSelectorCategory)
                    {
                        songStationGSelectorSettting.ValidRecord = false;
                    }
                }

                currentMediabaseSongID = songStationGSelectorSettting.MediabaseSongID;
                currentCategory = songStationGSelectorSettting.GSelectorCategory;
            }


            songStationGSelectorSetttingList = Array.FindAll(songStationGSelectorSetttingList, x => x.ValidRecord);

            return songStationGSelectorSetttingList;
        }

        public static SongStationGSelectorSettting[] RemoveDuplicateHolds(SongStationGSelectorSettting[] songStationGSelectorSetttingList)
        {

            //get a list of all the ones that ARE NOT HOLD
            SongStationGSelectorSettting[] filteredList = Array.FindAll(songStationGSelectorSetttingList, x => x.GSelectorCategory != "H");

            //initialze all records
            for (int counter = 0; counter < songStationGSelectorSetttingList.Length; counter++)
            {
                SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[counter];
                songStationGSelectorSettting.ValidRecord = true;
            }

            //loop through all the HOLD
            for (int counter = 0; counter < filteredList.Length; counter++)
            {
                SongStationGSelectorSettting holdSongStationGSelectorSettting = filteredList[counter];

                int mediabaseSongID = holdSongStationGSelectorSettting.MediabaseSongID;
                if (mediabaseSongID > 0)
                {
                    int numSongs = 0;
                    for (int songCounter = 0; songCounter < songStationGSelectorSetttingList.Length; songCounter++)
                    {
                        SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[songCounter];
                        if (songStationGSelectorSettting.MediabaseSongID == mediabaseSongID)
                        {
                            numSongs++;
                        }
                    }

                    //if there was more than one record, let's remove the one's that are HOLDS
                    if (numSongs > 1)
                    {
                        for (int songCounter = 0; songCounter < songStationGSelectorSetttingList.Length; songCounter++)
                        {
                            SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[songCounter];
                            if (songStationGSelectorSettting.MediabaseSongID == mediabaseSongID)
                            {
                                if (songStationGSelectorSettting.GSelectorCategory == "H")
                                {
                                    songStationGSelectorSettting.ValidRecord = false;
                                }
                            }
                        }
                    }
                }
            }


            songStationGSelectorSetttingList = Array.FindAll(songStationGSelectorSetttingList, x => x.ValidRecord);

            //because of other things, we will set everything back to false
            for (int counter = 0; counter < songStationGSelectorSetttingList.Length; counter++)
            {
                SongStationGSelectorSettting songStationGSelectorSettting = songStationGSelectorSetttingList[counter];
                songStationGSelectorSettting.ValidRecord = false;
            }
            return songStationGSelectorSetttingList;
        }
        public static SongStationGSelectorSettting[] SetValidStatus(SongStationGSelectorSettting[] songList, bool validStatus)
        {
            for (int counter = 0; counter < songList.Length; counter++)
            {
                SongStationGSelectorSettting song = songList[counter];
                song.ValidRecord = validStatus;
            }

            return songList;
        }
        public void FindMissingMediabaseSongID()
        {
            int mediabaseSongID = 0;

            if (this.MediabaseSongID == 0)
            {
                mediabaseSongID = CMM.Song.FindAlternateMatch(this.ArtistName, this.SongTitle);
                if (mediabaseSongID > 0)
                {
                    this.MediabaseSongID = mediabaseSongID;
                    this.Update("MediabaseSongID", this.MediabaseSongID);
                }
            }
        }
        public static void CleanUp()
        {
            int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(253));

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SongStationGSelector_Process";
                data.AddParam("@Type", "song-station-gselector-list-clean-up");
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
        #endregion
        /**************************************************************************/


        /**************************************************************************/
        /**************************************************************************/
        public class Excel
        {

            public static CMM.FileDownloadLog CreateReportByStation(int stationID)
            {
                CMM.Station cmmStation = new Station(stationID);
                CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);
                return CreateReport(cmmGSelectorServerStation.GSelectorServerDatabaseID);
            }
            public static CMM.FileDownloadLog CreateReport(int gSelectorServerDatabaseID)
            {
                int personnelID = CMM.Functions.ConnectUserID();

                CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

                SongStationGSelectorSettting[] gSelectorList = CMM.SongStationGSelectorSettting.ListMostRecentByStationDatabase(gSelectorServerDatabaseID);

                //setup excel
                string excelFileName = "GSelector Coding Report - " + cmmGSelectorServerStation.GSelectorDatabaseName + "_" + Functions.DateTimeStamp() + ".xlsx";

                string filePath = Globals.ClientSaveAsPath() + personnelID + "//";
                Functions.DirectoryCreate(filePath);

                filePath += "gselector/";
                Functions.DirectoryCreate(filePath);

                string fullFilePathName = filePath + excelFileName;
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFilePathName, false);
                cmmExcel.SetUser(personnelID);
                cmmExcel.WriteCellHeader(0, "Category", "", 75);
                cmmExcel.WriteCellHeader(1, "Title", "title");
                cmmExcel.WriteCellHeader(2, "Artist", "artist");
                cmmExcel.WriteCellHeader(3, "Tempo", "", 60);
                cmmExcel.WriteCellHeader(4, "Energy", "", 60);
                cmmExcel.WriteCellHeader(5, "Mood", "", 60);
                cmmExcel.WriteCellHeader(6, "Sound Code", "", 200);
                cmmExcel.WriteCellHeader(7, "Genre", "", 125);
                cmmExcel.WriteCellHeader(8, "MBSID", "mbsid");
                cmmExcel.WriteCellHeader(9, "MusicPointID", "number", 80);

                int rowIndex = 0;

                for (int songCounter = 0; songCounter < gSelectorList.Length; songCounter++)
                {
                    SongStationGSelectorSettting record = gSelectorList[songCounter];
                    int cmmSongID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);
                    string artistName = "";
                    string songTitle = "";

                    if (cmmSongID > 0)
                    {
                        CMM.Song cmmSong = new Song(cmmSongID);
                        CMM.Artist cmmArtist = new Artist(cmmSong.ArtistID);
                        artistName = cmmArtist.ArtistName;
                        songTitle = cmmSong.SongTitle;
                    }
                    else
                    {
                        artistName = record.ArtistName;
                        songTitle = record.SongTitle;
                    }

                    rowIndex++;

                    cmmExcel.WriteCellData(rowIndex, 0, record.GSelectorCategory);
                    cmmExcel.WriteCellData(rowIndex, 1, songTitle);
                    cmmExcel.WriteCellData(rowIndex, 2, artistName);
                    cmmExcel.WriteCellData(rowIndex, 3, record.GSelectorTempo);
                    cmmExcel.WriteCellData(rowIndex, 4, record.GSelectorEnergy);
                    cmmExcel.WriteCellData(rowIndex, 5, record.GSelectorMood);
                    cmmExcel.WriteCellData(rowIndex, 6, record.GSelectorSoundCode);
                    cmmExcel.WriteCellData(rowIndex, 7, record.GSelectorGenre);
                    cmmExcel.WriteCellData(rowIndex, 8, record.MediabaseSongID);
                    cmmExcel.WriteCellData(rowIndex, 9, record.MusicPointID);
                }

                cmmExcel.Save();


                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = SongStationGSelectorSettting.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;
            }
        }

        public class LogDate
        {

            public string LogPullDate = "";

            public LogDate()
            {

            }
        }
          
    }
}
