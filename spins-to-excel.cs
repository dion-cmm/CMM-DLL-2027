using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace CMM
{
    public class SpinsToExcel
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 31;
        /*************************************************************************/

        //fields setup
        public string FolderName = "";
        public string FullFileName = "";
        public int NumOptions = 0;
        public int PersonnelID = 0;
        public string[] ColumnIndex = null;
        public bool FirstMonitoredDate = false;
        public bool SpinsLastUpdatedDate = false;
        public bool ArtistFirstNameLastName = false;
        public bool MostRecentTAAScore = false;
        public int SheetIndex = 0;
        public int StationID = 0;
        public string StationList = "";
        public string[] StationArray = null;
        public int GenreMediabaseFormatID = 0;
        public int LastColumnIndex = 0;
        public bool UseArtistTitle = false;
        public bool MatchUpMusicPointID = false;

        public SpinMonitorDates[] MonitorDates = null;
        public SpinOptions[] SpinOptionList = null;

        public SpinsToExcel() { }
        /*******************************************************************************************************/
        public class SpinOptions
        {
            public int StationID = 0;
            public int SpinOptionRange = 0; //1-spins to date; 2-DateRange; 3-Market Spins
             public string SpinStartDate = "";
             public string SpinEndDate = "";
             public string DayPartOption = "";

            public Song.SpinsToDate[] SpinCounts = null;
            public SpinOptions()
            {

            }

            public string Validate()
            {
                //only if it's greater than zero, because they might have removed it
                if (this.StationID > 0)
                {
                    if (this.SpinOptionRange == 2) //date range
                    {
                        if ((string.IsNullOrEmpty(this.SpinStartDate)) || (string.IsNullOrEmpty(this.SpinEndDate)))
                        {
                            return CMM.JSON.jsonWrite(false, "You need to enter a valid Spins Date Range");
                        }
                    }

                }
                return CMM.JSON.jsonWrite(true, "");
            }
             public string CellHeader(int dayPartType)
            {
                if (this.StationID == 0)
                {
                    return "N/A";
                }
                Station station = new Station(this.StationID);

                string cellHeader = "";

                cellHeader = station.StationName;


                //add range/or spins to date
                switch (this.SpinOptionRange)
                {
                    case 1://station
                        cellHeader += "\nSpins To Date";
                        break;
                    case 3://market
                        CMM.Market market = new Market(station.MarketID);
                        cellHeader = market.MarketName;
                        cellHeader += "\nMarket\nSpins To Date";
                        break;
                    default:
                        cellHeader += "\n" + CMM.Functions.cmm_date(this.SpinStartDate) + "-" + CMM.Functions.cmm_date(this.SpinEndDate);
                        break;
                }

                cellHeader += "\n" + Mediabase.DayPartName(dayPartType);

                return cellHeader;
            }


            //dion??
            public void LoadSpinCounts()
            {
                CMM.Station cmmStation = new Station(this.StationID);

                int mediabaseStationID = cmmStation.MediabaseStationID;

                switch (this.SpinOptionRange)
                {
                    case 1: //spins to date
                        this.SpinCounts = Song.SpinsToDate.GetSpinsToDateByStation(mediabaseStationID);
                        break;
                    case 2: //date range
                        this.SpinCounts = Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(mediabaseStationID, this.SpinStartDate, this.SpinEndDate);
                        break;
                    case 3: //market spins
                        this.SpinCounts = Song.SpinsToDate.GetSpinsToDateByStation(mediabaseStationID);
                        break;
                }
            }

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public class SpinMonitorDates
        {
            public int StationID = 0;
            public Song.SpinMonitorDates[] MonitorList = null;

            public SpinMonitorDates()
            {

            }

            public void LoadMonitorData()
            {
                CMM.Station cmmStation = new Station(this.StationID);

                int mediabaseStationID = cmmStation.MediabaseStationID;

                this.MonitorList = Song.SpinMonitorDates.GetMonitorDatesMediabase(mediabaseStationID);
            }
             public string GetFirstMonitoredDate(int mediabaseSongID)
            {
                string monitorDate = "N/A";

                for (int counter = 0; counter < this.MonitorList.Length; counter++)
                {
                    Song.SpinMonitorDates record = this.MonitorList[counter];
                    if (record.MediabaseSongID == mediabaseSongID)
                    {
                        monitorDate = CMM.Functions.cmm_date(record.FirstMonitoredDate);
                        break;
                    }
                }

                if (string.IsNullOrEmpty(monitorDate))
                {
                    monitorDate = "Not Found";
                }

                return monitorDate;
            }
             public string GetLastMonitoredDate(int mediabaseSongID)
            {
                string monitorDate = "N/A";

                for (int counter = 0; counter < this.MonitorList.Length; counter++)
                {
                    Song.SpinMonitorDates record = this.MonitorList[counter];
                    if (record.MediabaseSongID == mediabaseSongID)
                    {
                        monitorDate = CMM.Functions.cmm_date(record.LastUpdated);
                        break;
                    }
                }

                if (string.IsNullOrEmpty(monitorDate))
                {
                    monitorDate = "Not Found";
                }

                return monitorDate;
            }

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public class SongList
        {
            public int MediabaseSongID = 0;
            public int Rank = 0;
            public int SortValue = 0;
            public CMM.Song Song = null;

            public SongList()
            { }

            public static SongList[] AddByDailyLogs(SongList[] songList, CMM.MediabaseAirPlayLogs[] airPlayLog)
            {
                if (songList == null)
                {
                    songList = new SongList[0];
                }
                int currentLength = songList.Length;

                SongList[] newSongList = new SongList[songList.Length + airPlayLog.Length];

                int recordCounter = -1;

                for (int counter = 0; counter < songList.Length; counter++)
                {
                    SongList record = songList[counter];

                    recordCounter++;
                    newSongList[recordCounter] = new SongList();
                    newSongList[recordCounter].MediabaseSongID = record.MediabaseSongID;
                }

                for (int counter = 0; counter < airPlayLog.Length; counter++)
                {
                    CMM.MediabaseAirPlayLogs record = airPlayLog[counter];

                    recordCounter++;
                    newSongList[recordCounter] = new SongList();
                    newSongList[recordCounter].MediabaseSongID = record.MediabaseSongID;
                }

                return newSongList;
            }

            public static SongList[] ReturnUniqueList(SongList[] songList)
            {
                List<int> list = new List<int>();

                //loop through each set of tests and test songs and add them to the list
                for (int recordCounter = 0; recordCounter < songList.Length; recordCounter++)
                {
                    SongList record = songList[recordCounter];
                    list.Add(record.MediabaseSongID);
                }

                list = list.Distinct().ToList();

                SongList[] returnSongList = new SongList[list.Count];

                for (int listCounter = 0; listCounter < list.Count; listCounter++)
                {
                    returnSongList[listCounter] = new SongList();
                    returnSongList[listCounter].MediabaseSongID = list[listCounter];

                }

                return returnSongList;
            }

            public static SongList[] LoadSongInformation(SongList[] songList)
            {

                for (int counter = 0; counter < songList.Length; counter++)
                {
                    SongList record = songList[counter];
                    int songID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);
                    record.Song = new CMM.Song(songID);
                    record.Song.LoadArtistInformation();
                }

                return songList;
            }

            public static SongList[] SortByValue(SongList[] songList)
            {
                //now sort by score, and the reverse it so highest is first
                Array.Sort(songList, delegate (SongList x, SongList y) { return x.SortValue.CompareTo(y.SortValue); });
                Array.Reverse(songList);
                return songList;

            }

            public static SongList[] SortByArtistTitle(SongList[] songList)
            {
                //now sort by score, and the reverse it so highest is first
                Array.Sort(songList, delegate (SongList x, SongList y) { return x.Song.ArtistInformation.ArtistName.CompareTo(y.Song.ArtistInformation.ArtistName); });
                return songList;

            }

            public static SongList[] AddRank(SongList[] songList)
            {
                int rankValue = 0;

                for (int counter = 0; counter < songList.Length; counter++)
                {
                    SongList record = songList[counter];
                    rankValue++;
                    record.Rank = rankValue;
                }

                return songList;

            }
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SpinsToExcel.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if ((personnel.GlobalAccess) || (personnel.SpinsToExcelAccess))
            {
                return true;
            }

            return false;
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /*  Log Processing
        /*******************************************************************************************************/
        public static string LogFilePath(string folderName)
        {
            string fullLogFilePath = ProjectSpinsUploadPath();
            fullLogFilePath += folderName + "\\";
            Functions.DirectoryCreate(fullLogFilePath);

            //add the log folder
            fullLogFilePath += "log\\";
            Functions.DirectoryCreate(fullLogFilePath);

            fullLogFilePath += "log.txt";

            return fullLogFilePath;

        }
        public static void WriteLogFile(string folderName, string writeText)
        {
            string fullLogFilePath = LogFilePath(folderName);

            using (StreamWriter outputFile = new StreamWriter(fullLogFilePath, true))
            {
                outputFile.WriteLine(DateTime.Now.ToString() + ": " + writeText);
            }
        }
        public static string ReadLogFile(string folderName)
        {
            string fullLogFilePath = LogFilePath(folderName);
            return Functions.cmm_text(Functions.cmm_readFile(fullLogFilePath));

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static string CreateReport()
        {
            SpinsToExcel projectSpins = new SpinsToExcel();

            projectSpins.FolderName = CMM.Functions.FormData("FolderName");
            projectSpins.NumOptions = CMM.Functions.cmm_cint(CMM.Functions.FormData("NumSpinOptions"));
            projectSpins.PersonnelID = CMM.Functions.cmm_cint(CMM.Functions.FormData("PersonnelID"));

            string columnIndexOptions = CMM.Functions.FormData("columnIndex");
            projectSpins.ColumnIndex = Functions.Split(columnIndexOptions);

            projectSpins.FirstMonitoredDate = CMM.Functions.cmm_cbool(CMM.Functions.FormData("FirstMonitoredDate"));
            projectSpins.SpinsLastUpdatedDate = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinsLastUpdatedDate"));
            projectSpins.ArtistFirstNameLastName = CMM.Functions.cmm_cbool(CMM.Functions.FormData("ArtistFirstNameLastName"));
            projectSpins.MostRecentTAAScore = CMM.Functions.cmm_cbool(CMM.Functions.FormData("MostRecentTAAScore"));
            projectSpins.SheetIndex = CMM.Functions.cmm_cint(CMM.Functions.FormData("SheetIndex"));
            projectSpins.StationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
            //load spin options
            projectSpins.SpinOptionList = new SpinOptions[projectSpins.NumOptions];
            projectSpins.MonitorDates = new SpinsToExcel.SpinMonitorDates[0];

            projectSpins.GenreMediabaseFormatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("GenreMediabaseFormatID"));
            projectSpins.UseArtistTitle = CMM.Functions.cmm_cbool(CMM.Functions.FormData("UseArtistTitle"));
            projectSpins.MatchUpMusicPointID = CMM.Functions.cmm_cbool(CMM.Functions.FormData("MatchUpMusicPointID"));

            for (int optionCounter = 1; optionCounter <= projectSpins.NumOptions; optionCounter++)
            {
                //write to the log
                WriteLogFile(projectSpins.FolderName, "Checking Validation Options " + optionCounter + " of " + projectSpins.NumOptions);

                projectSpins.SpinOptionList[optionCounter - 1] = new SpinOptions();
                SpinsToExcel.SpinOptions spinOption = projectSpins.SpinOptionList[optionCounter - 1];
                spinOption.StationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SpinStationID" + optionCounter));
                spinOption.SpinOptionRange = CMM.Functions.cmm_cint(CMM.Functions.FormData("SpinOptionRange" + optionCounter));
                spinOption.SpinStartDate = CMM.Functions.cmm_date(CMM.Functions.FormData("SpinStartDate" + optionCounter));
                spinOption.SpinEndDate = CMM.Functions.cmm_date(CMM.Functions.FormData("SpinEndDate" + optionCounter));
                spinOption.DayPartOption = CMM.Functions.FormData("DayPartOption" + optionCounter);

                string validOption = spinOption.Validate();

                JSONMessage validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(validOption);

                if (!validData.success)
                {
                    return validOption;
                }

                if (!string.IsNullOrEmpty(projectSpins.StationList))
                {
                    projectSpins.StationList += ",";
                }

                projectSpins.StationList += spinOption.StationID;
            }
            return CreateReport(projectSpins);
        }
        public static string CreateReport(SpinsToExcel projectSpins)
        {

            //let's do some validation
            #region
            //make sure they uploaded a file
            if (string.IsNullOrEmpty(projectSpins.FolderName))
            {
                return CMM.JSON.jsonWrite(false, "It doesn't appear that you uploaded a file");
            }

            //if we don't want to try and find the artist title
            if ((projectSpins.ColumnIndex.Length == 0) && (projectSpins.UseArtistTitle))
            {
                return CMM.JSON.jsonWrite(false, "You didn't select a valid Mediabase ID Column");
            }

            string sPath = ProjectSpinsUploadPath();
            sPath += projectSpins.FolderName;
            projectSpins.FullFileName = Functions.GetFileNameFromDirectory(sPath);

            if (string.IsNullOrEmpty(projectSpins.FullFileName))
            {
                return CMM.JSON.jsonWrite(false, "There seems to be an issue with finding the file.  Possibly upload again");
            }

            if (!Functions.FileExists(projectSpins.FullFileName))
            {
                return CMM.JSON.jsonWrite(false, "There seems to be an issue with finding the file.  Possibly upload again");
            }


            //write to the log
            WriteLogFile(projectSpins.FolderName, "Passed Initial Validation");

            projectSpins.StationArray = Functions.Split(Functions.RemoveDuplicates(projectSpins.StationList));
            projectSpins.MonitorDates = new SpinsToExcel.SpinMonitorDates[projectSpins.StationArray.Length];


            //let's make sure all spins data is updated for a station
            try
            {
                int stationCounter = 0;
                for (int counter = 0; counter < projectSpins.StationArray.Length; counter++)
                {
                    stationCounter++;
                    int stationID = CMM.Functions.cmm_cint(projectSpins.StationArray[counter]);
                    Station station = new Station(stationID);

                    //write to the log
                    WriteLogFile(projectSpins.FolderName, "Loading Spins Data Station " + stationCounter + " of " + projectSpins.StationArray.Length + ": " + station.StationName);

                    projectSpins.MonitorDates[counter] = new SpinsToExcel.SpinMonitorDates();
                    projectSpins.MonitorDates[counter].StationID = stationID;
                    projectSpins.MonitorDates[counter].LoadMonitorData();
                }
            }

            catch (Exception ex)
            {
                //send email to whomever is supposed to be getting the IAC Report
                //and attach the email;                
                Personnel personnel1 = new Personnel(projectSpins.PersonnelID);
                Email email1 = new Email(CMM.Email.CONNECT, 109);
                string errorrMessage = "There was an issue with the file : " + ex.Message;

                email1.Message = Functions.cmm_replace(email1.Message, "[DOWNLOAD_LINK]", errorrMessage);
                email1.To = personnel1.Email;
                email1.Send();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);

            }
            #endregion

            UpdateExcelFile(projectSpins);


            //build the download link
            string downloadLink = GlobalSettings.GetValue(105);
            string fileName = Functions.GetFileNameFromDirectory(sPath, true);

            downloadLink += "ProjectSpins//" + projectSpins.FolderName + "//" + fileName;

            //write to the log
            WriteLogFile(projectSpins.FolderName, "Sending Email...");

            //send email to whomever is supposed to be getting the IAC Report
            //and attach the email;                
            Personnel personnel = new Personnel(projectSpins.PersonnelID);
            Email email = new Email(CMM.Email.CONNECT, 109);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLink);
            email.To = personnel.Email;
            email.AttachmentLocation = projectSpins.FullFileName;
            email.Send();

            WriteLogFile(projectSpins.FolderName, "Process Complete");


            //now do some cleanup
            CleanFolders();

            return CMM.JSON.jsonWrite(true, "Report has been updated and sent to you");

        }
        public static void UpdateExcelFile(SpinsToExcel projectSpinReport)
        {
            int artistColumnIndex = -1;
            int songTitleColumnIndex = -1;
            int musicPointColumnIndex = -1;

            //let's get a list of all the columns, so we can see ho0w many columns there are
            CMM.CMMExcel.Columns[] columnList = CMM.SpinsToExcel.GetColumNew(projectSpinReport.FolderName, projectSpinReport.SheetIndex);

            //let's find the max column
            for (int columnCounter = 0; columnCounter < columnList.Length; columnCounter++)
            {
                CMM.CMMExcel.Columns excelColumn = columnList[columnCounter];
                projectSpinReport.LastColumnIndex = excelColumn.ColumnIndex;

                switch (Functions.LowerCase(excelColumn.ColumnHeader))
                {
                    case "artist":
                    case "artist name":
                    case "artistname":
                        artistColumnIndex = excelColumn.ColumnIndex;
                        break;
                    case "title":
                    case "song title":
                    case "songtitle":
                        songTitleColumnIndex = excelColumn.ColumnIndex;
                        break;
                    case "music point id":
                    case "musicpointid":
                    case "music point":
                    case "ccid":
                    case "mediaid":
                    case "media id":
                        musicPointColumnIndex = excelColumn.ColumnIndex; ;
                        break;
                }
            }

            //loop through the spin optinos and get the spin counts
            for (int optionCounter = 0; optionCounter < projectSpinReport.SpinOptionList.Length; optionCounter++)
            {
                SpinOptions spinOption = projectSpinReport.SpinOptionList[optionCounter];
                spinOption.LoadSpinCounts();
            }

            //open up reference to GrapeCity WorkBook and get the worksheet we want to work
            //and some other information
            CMMExcel cmmExcel = new CMM.CMMExcel();
            cmmExcel.CMMWorkbook.Open(fileName: projectSpinReport.FullFileName);
            cmmExcel.SetCurrentWorksheet(projectSpinReport.SheetIndex);
           

            cmmExcel.SaveFileName = projectSpinReport.FullFileName;

            WriteLogFile(projectSpinReport.FolderName, "Reading Spreadsheet...");

            int lastRowWithData = 0;  //start at -1 will eliminate the header row
            for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
            {
                string rowData = cmmExcel.GetCellData(rowIndex, 0);

                if (!string.IsNullOrEmpty(rowData))
                {
                    lastRowWithData = rowIndex;
                }
            }

            CMM.SongGenreTempo[] songGenreTempoList = null;

            //heazder row
            #region
            //for each column index, let's create headers
            int startColumnIndex = projectSpinReport.LastColumnIndex + 1;

            for (int columnIndexCounter = 0; columnIndexCounter < projectSpinReport.ColumnIndex.Length; columnIndexCounter++)
            {
                //let's right the meidabase song id Header
                #region

                startColumnIndex++;
                startColumnIndex++;  //make two blank
                cmmExcel.WriteCellDataHeader(0, startColumnIndex, "MBSID", "", 75);
                #endregion

                //if we want to do the artist last name
                if (projectSpinReport.ArtistFirstNameLastName)
                {
                    #region
                    startColumnIndex++;
                    cmmExcel.WriteCellDataHeader(0, startColumnIndex, "ArtistFNLN", "", 125);
                    #endregion
                }

                //if we want to do the artist last name
                if (projectSpinReport.MostRecentTAAScore)
                {
                    #region
                    startColumnIndex++;
                    cmmExcel.WriteCellDataHeader(0, startColumnIndex, "TAA\nScore", "", 125);
                    startColumnIndex++;
                    cmmExcel.WriteCellDataHeader(0, startColumnIndex, "TAA\nDate", "", 125);
                    #endregion
                }

                //now add each of the options 
                for (int optionCounter = 0; optionCounter < projectSpinReport.SpinOptionList.Length; optionCounter++)
                {
                    SpinOptions spinOption = projectSpinReport.SpinOptionList[optionCounter];
                    if (spinOption.StationID > 0)
                    {
                        string[] dayPartOptionArray = Functions.Split(spinOption.DayPartOption);

                        for (int dayPartOptionCounter = 0; dayPartOptionCounter < dayPartOptionArray.Length; dayPartOptionCounter++)
                        {
                            int dayPartOption = CMM.Functions.cmm_cint(dayPartOptionArray[dayPartOptionCounter]);
                            startColumnIndex++;
                            string cellHeader = spinOption.CellHeader(dayPartOption);
                            cmmExcel.WriteCellDataHeader(0, startColumnIndex, cellHeader, "", 75);
                        }
                    }


                }

                for (int monitorCounter = 0; monitorCounter < projectSpinReport.MonitorDates.Length; monitorCounter++)
                {
                    SpinsToExcel.SpinMonitorDates spinMonitor = projectSpinReport.MonitorDates[monitorCounter];
                    Station station = new Station(spinMonitor.StationID);

                    if (projectSpinReport.FirstMonitoredDate)
                    {
                        startColumnIndex++;
                        string headerText = station.StationName + " First Monitored";
                        cmmExcel.WriteCellDataHeader(0, startColumnIndex, headerText, "", 75);
                    }

                    if (projectSpinReport.SpinsLastUpdatedDate)
                    {
                        startColumnIndex++;
                        string headerText = station.StationName + " Last Updated";
                        cmmExcel.WriteCellDataHeader(0, startColumnIndex, headerText, "", 75);
                    }

                }
            }

            if (projectSpinReport.GenreMediabaseFormatID > 0)
            {
                startColumnIndex++;
                string headerText = "Genre";
                cmmExcel.WriteCellDataHeader(0, startColumnIndex, headerText, "", 150);

                //and load the genre list
                songGenreTempoList = CMM.SongGenreTempo.ListByMediabaseFormat(projectSpinReport.GenreMediabaseFormatID);

            }
            #endregion

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();

            for (int rowIndex = 1; rowIndex <= lastRowWithData; rowIndex++)
            {
                startColumnIndex = projectSpinReport.LastColumnIndex + 1;

                //write the log
                if ((rowIndex % 10) == 0)
                {
                    WriteLogFile(projectSpinReport.FolderName, "Processing Row " + rowIndex + " of " + lastRowWithData);
                }

                int mediabaseSongID = 0;

                if (projectSpinReport.MatchUpMusicPointID)
                {
                    int musicPointID = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, musicPointColumnIndex));

                    CMM.MusicPointLog musicPointLog = CMM.MusicPointLog.GetByMusicPointID(musicPointID);
                    if (musicPointLog.MediabaseSongID > 0)
                    {
                        mediabaseSongID = musicPointLog.MediabaseSongID;
                    }
                }

                if ((projectSpinReport.UseArtistTitle) && (mediabaseSongID == 0))
                {
                    string songTitle = cmmExcel.GetCellData(rowIndex, songTitleColumnIndex);
                    string artistName = cmmExcel.GetCellData(rowIndex, artistColumnIndex);

                    CMM.Song cmmSong = CMM.Song.FindMatch(artistName, songTitle);
                    mediabaseSongID = cmmSong.MediabaseSongID;
                    if (mediabaseSongID == 0)
                    {
                        mediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, artistName, songTitle, 0 );
                    }
                }

                //get the MBSID
                if (mediabaseSongID == 0)
                {
                    for (int columnIndexCounter = 0; columnIndexCounter < projectSpinReport.ColumnIndex.Length; columnIndexCounter++)
                    {
                        string columnIndexValue = projectSpinReport.ColumnIndex[columnIndexCounter];

                        if (!string.IsNullOrEmpty(columnIndexValue))
                        {
                            int mediabaseColumnIndex = CMM.Functions.cmm_cint(columnIndexValue);

                            if (mediabaseColumnIndex >= 0)
                            {
                                mediabaseSongID = CMM.Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, mediabaseColumnIndex));
                            }
                        }

                        if (mediabaseSongID > 0)
                        {
                            break;
                        }
                    }

                }

                if (mediabaseSongID > 0)
                {
                    startColumnIndex++;
                    startColumnIndex++;
                    cmmExcel.WriteCellData(rowIndex, startColumnIndex, mediabaseSongID, "mbsid");

                    //if we want to do the artist last name
                    if (projectSpinReport.ArtistFirstNameLastName)
                    {
                        #region
                        int songID = CMM.Song.SongIDByMediabaseSongID(mediabaseSongID);
                        CMM.Song song = new Song(songID);
                        CMM.Artist artist = new Artist(song.ArtistID);

                        string columnData = artist.ArtistFirstLast;
                        if (string.IsNullOrEmpty(columnData))
                        {
                            columnData = "ERROR - NOT FOUND";
                        }
                        startColumnIndex++;
                        cmmExcel.WriteCellData(rowIndex, startColumnIndex, columnData, "artist");

                        #endregion

                    }

                    //if we want to do the taa score
                    if (projectSpinReport.MostRecentTAAScore)
                    {
                        #region                       
                        CMM.TAAScore taaScore = TAAScore.GetMostRecentScore(projectSpinReport.StationID, mediabaseSongID);
                        string quintileStyle = Quintile.QuintileStyleExcel(taaScore.TAAQuintile);
                        startColumnIndex++;
                        cmmExcel.WriteCellDataTAAScore(rowIndex, startColumnIndex, taaScore.Score, quintileStyle);

                        startColumnIndex++;
                        cmmExcel.WriteCellData(rowIndex, startColumnIndex, Functions.cmm_date(taaScore.ScoreDate));
                        #endregion

                    }
     
                    for (int optionCounter = 0; optionCounter < projectSpinReport.SpinOptionList.Length; optionCounter++)
                    {
                        SpinOptions spinOption = projectSpinReport.SpinOptionList[optionCounter];
                        if (spinOption.StationID > 0)
                        {
                            switch (spinOption.SpinOptionRange)
                            {
                                case 0: //
                                case 1: //        
                                case 2://
                                    Song.SpinsToDate spinCount = Song.SpinsToDate.FindRecord(spinOption.SpinCounts, mediabaseSongID);
                                    string[] dayPartOptionArray = Functions.Split(spinOption.DayPartOption);

                                    for (int dayPartOptionCounter = 0; dayPartOptionCounter < dayPartOptionArray.Length; dayPartOptionCounter++)
                                    {
                                        int dayPartOption = CMM.Functions.cmm_cint(dayPartOptionArray[dayPartOptionCounter]);
                                        int spinCountValue = spinCount.GetSpinCount(dayPartOption);
                                        startColumnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, startColumnIndex, spinCountValue, "spins");
                                    }
                                    break;
                                case 3://market
                                    Song.SpinsToDate spinCountMarket = Song.SpinsToDate.FindRecord(spinOption.SpinCounts, mediabaseSongID);
                                    string[] marketDayPartOptionArray = Functions.Split(spinOption.DayPartOption);

                                    for (int dayPartOptionCounter = 0; dayPartOptionCounter < marketDayPartOptionArray.Length; dayPartOptionCounter++)
                                    {
                                        int dayPartOption = CMM.Functions.cmm_cint(marketDayPartOptionArray[dayPartOptionCounter]);
                                        int spinCountValue = spinCountMarket.GetMarketSpinCount(dayPartOption);
                                        startColumnIndex++;
                                        cmmExcel.WriteCellData(rowIndex, startColumnIndex, spinCountValue, "spins");

                                    }
                                    break;
                            }
                        }
                    }

                    for (int monitorCounter = 0; monitorCounter < projectSpinReport.MonitorDates.Length; monitorCounter++)
                    {
                        SpinsToExcel.SpinMonitorDates spinMonitor = projectSpinReport.MonitorDates[monitorCounter];

                        if (projectSpinReport.FirstMonitoredDate)
                        {
                            startColumnIndex++;
                            cmmExcel.WriteCellData(rowIndex, startColumnIndex, spinMonitor.GetFirstMonitoredDate(mediabaseSongID), "date");
                        }

                        if (projectSpinReport.SpinsLastUpdatedDate)
                        {
                            startColumnIndex++;
                            cmmExcel.WriteCellData(rowIndex, startColumnIndex, spinMonitor.GetLastMonitoredDate(mediabaseSongID), "date");
                        }

                    }

                    if (projectSpinReport.GenreMediabaseFormatID > 0)
                    {
                        string genreName = "N/A";

                        CMM.Song cmmSong = CMM.Song.SongByMediabaseSongID(mediabaseSongID);
                        CMM.Genre genre = new Genre(cmmSong.GenreID);

                        startColumnIndex++;
                        cmmExcel.WriteCellData(rowIndex, startColumnIndex, genreName, "genre");


                    }

                }

            }

            cmmExcel.Save();
        }
        /*******************************************************************************************************/


        /*******************************************************************************************************/
        public static string UploadFiles()
        {
            int iUploadedCnt = 0;
            int personnelID = CMM.Functions.cmm_cint(CMM.Functions.FormData("PersonnelID"));
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            string folderName = "";

            folderName = personnelID + "_" + Functions.DateTimeStamp(true);


            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = ProjectSpinsUploadPath();

            sPath += folderName + "\\";
            Functions.RemoveDirectory(sPath, true);

            Functions.DirectoryCreate(sPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(sPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(sPath + fileName);
                        iUploadedCnt = iUploadedCnt + 1;
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return CMM.JSON.jsonWrite(true, folderName);
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Upload Failed");
            }
        }
        public static string ProjectSpinsUploadPath()
        {
            string path = CMM.GlobalSettings.GetValue(457);
            Functions.DirectoryCreate(path);

            return path;

        }
        public static CMM.CMMExcel.Columns[] GetColums(string folderName)
        {
            //get the file name in teh fodler

            string sPath = ProjectSpinsUploadPath();
            sPath += folderName;

            CMM.CMMExcel.Columns[] columnList = null;

            string fullFileName = Functions.GetFileNameFromDirectory(sPath);

            if (!string.IsNullOrEmpty(fullFileName))
            {
                columnList = CMM.CMMExcel.Columns.GetColumnList(fullFileName, 0);
            }

            return columnList;
        }
        public static CMM.CMMExcel.Columns[] GetColumNew(string folderName, int sheetIndex = 0)
        {
            //get the file name in teh fodler

            string sPath = ProjectSpinsUploadPath();
            sPath += folderName;

            CMM.CMMExcel.Columns[] columnList = null;

            string fullFileName = Functions.GetFileNameFromDirectory(sPath);

            if (!string.IsNullOrEmpty(fullFileName))
            {
                columnList = CMM.CMMExcel.Columns.GetColumnList(fullFileName, sheetIndex);
            }

            return columnList;
        }
        public static DropDownData[] SheetDropDownList(string folderName)
        {
            string sPath = ProjectSpinsUploadPath();
            sPath += folderName;

            string fullFileName = Functions.GetFileNameFromDirectory(sPath);

            CMM.CMMExcel.Tabs[] workSheetList = CMM.CMMExcel.Tabs.List(fullFileName);

            return CMM.CMMExcel.Tabs.DropDownList(workSheetList);

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static void CleanFolders()
        {

            //djr 8.25.18 - look at the folders and delete and folders older than 2 days older
            string mainFolderPath = ProjectSpinsUploadPath();
            DateTime currentTime = DateTime.Now;
            currentTime = currentTime.AddDays(-2); //subtract two days

            // Make a reference to a directory.
            DirectoryInfo mainDirectory = new DirectoryInfo(mainFolderPath);

            // Get a reference to each directory in that directory.
            DirectoryInfo[] directoryList = mainDirectory.GetDirectories();
            for (int counter = 0; counter < directoryList.Length; counter++)
            {
                DirectoryInfo directory = directoryList[counter];

                try
                {
                    if (directory.CreationTime < currentTime)
                    {

                        directory.Delete(true);
                    }
                }
                finally
                {

                }

            }

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /*  Log Processing
        /*******************************************************************************************************/
        public class DemoTest
        {
            public static void Process()
            {
                CMM.SpinsToExcel spinsToExcel = new CMM.SpinsToExcel();

                string uploadPath = ProjectSpinsUploadPath();
                spinsToExcel.FolderName = "36353_202103051456480807";
                spinsToExcel.UseArtistTitle = true;
                spinsToExcel.ColumnIndex = Functions.Split("59");
                spinsToExcel.SheetIndex = 0;
                spinsToExcel.PersonnelID = 36353;
                spinsToExcel.SpinOptionList = new SpinOptions[1];
                spinsToExcel.StationID = 1783;
                spinsToExcel.SpinOptionList[0] = new SpinOptions();
                spinsToExcel.SpinOptionList[0].DayPartOption = "1";
                spinsToExcel.SpinOptionList[0].StationID = 8744;
                spinsToExcel.SpinOptionList[0].SpinOptionRange = 2;
                spinsToExcel.SpinOptionList[0].SpinStartDate = "2/1/21";
                spinsToExcel.SpinOptionList[0].SpinEndDate = "3/4/21";
                
                spinsToExcel.MonitorDates = new SpinsToExcel.SpinMonitorDates[0];
                spinsToExcel.StationList = "8744"; 

                CreateReport(spinsToExcel);



                return;

            }
        }
            

    }
}
