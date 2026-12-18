
using Org.BouncyCastle.Asn1.Cms;
using System;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    /* Below are the WebService Calls to Mediabase
    /****************************************************************************************************/
    public class MediabaseWebService
    {
        /****************************************************************************************************/
        public int ErrorCode = 7;
        public string ErrorMessage = "1";
        public string UserName1 = "";
        public string Password = "";

        public bool ProcessAvailable = true;
        /****************************************************************************************************/

        public MediabaseWebService()
        {
            GlobalSettings mediabaseUserName = new GlobalSettings(25);
            GlobalSettings mediabasePassword = new GlobalSettings(26);
            this.UserName1 = mediabaseUserName.GlobalSettingValue;
            this.Password = mediabasePassword.GlobalSettingValue;

            this.ProcessAvailable = Functions.cmm_cbool(GlobalSettings.GetValue(321));
        }

        public class StationSongHistory
        {
            /***************************************************************************/
            public string CallLetters = "";
            public int MediabaseSongID = 0;
            public string Artist = "";
            public string Title = "";
            public string FirstMonitored = "";
            public string LastMonitored = "";
            public int SpinsToDate = 0;
            public int DP1 = 0;
            public int DP2 = 0;
            public int DP3 = 0;
            public int DP4 = 0;
            public int DP5 = 0;
            public string LastUpdated = "";

            public bool ValidRecord = false;
            /***************************************************************************/

            /***************************************************************************/
            public StationSongHistory() { }
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, string station)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DataSet dataSet = webservice.GetStationSongHistory(station, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                return dataSet;
            }
            public static StationSongHistory[] Get1(string stationName)
            {

                int recordCounter = 0;
                int numRows = 0;
                StationSongHistory[] songList = new StationSongHistory[0];

                MediabaseWebService mediabaseWebService = new MediabaseWebService();

                //if the process isn't available
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return songList;
                }

                DataSet dataSet = GetDataSet(mediabaseWebService, stationName);
                numRows = dataSet.Tables[0].Rows.Count;
                songList = new StationSongHistory[numRows];


                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    for (int rowCounter = 0; rowCounter < numRows; rowCounter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[rowCounter];
                        if (row.Table.Columns.Count > 1)
                        {
                            songList[recordCounter] = new StationSongHistory();

                            songList[recordCounter].CallLetters = row["c_let"].ToString();
                            songList[recordCounter].MediabaseSongID = CMM.Functions.cmm_cint(row["songid"]);

                            songList[recordCounter].Artist = row["Artist"].ToString();
                            songList[recordCounter].Title = row["Title"].ToString();
                            songList[recordCounter].FirstMonitored = Functions.cmm_date(row["FirstMonitored"].ToString());
                            songList[recordCounter].LastMonitored = Functions.cmm_date(row["LastMonitored"].ToString());
                            songList[recordCounter].SpinsToDate = CMM.Functions.cmm_cint(row["SpinsToDate"]);
                            songList[recordCounter].DP1 = CMM.Functions.cmm_cint(row["DP1"]);
                            songList[recordCounter].DP2 = CMM.Functions.cmm_cint(row["DP2"]);
                            songList[recordCounter].DP3 = CMM.Functions.cmm_cint(row["DP3"]);
                            songList[recordCounter].DP4 = CMM.Functions.cmm_cint(row["DP4"]);
                            songList[recordCounter].DP5 = CMM.Functions.cmm_cint(row["DP5"]);
                            songList[recordCounter].LastUpdated = row["LastUpdated"].ToString();
                            recordCounter++;
                        }
                        else
                        {
                            songList = new StationSongHistory[0];                           

                        }

                    }

                }

                return songList;
            }
            public static StationSongHistory[] Get1(int mediabaseStationID)
            {
                CMM.Mediabase.MediabaseStation mediabseStation = new CMM.Mediabase.MediabaseStation(mediabaseStationID);
                StationSongHistory[] stationSongHistoryList = StationSongHistory.Get1(mediabseStation.MediabaseStationName);
                return stationSongHistoryList;
            }
            public static string GetXML(int mediabaseStationID)
            {
                CMM.Mediabase.MediabaseStation mediabseStation = new CMM.Mediabase.MediabaseStation(mediabaseStationID);
                return GetXML(mediabseStation.MediabaseStationName);
            }
            public static string GetXML(string stationName)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, stationName);
                xmlData = dataSet.GetXml();
                return xmlData;
            }
            /***************************************************************************/

            /***************************************************************************/          
            public static StationSongHistory FindMediabaseSongID(StationSongHistory[] stationSongHistoryList, int mediabaseSongID)
            {
                StationSongHistory findStationSongHistory = new StationSongHistory();

                for (int counter = 0; counter < stationSongHistoryList.Length; counter++)
                {
                    StationSongHistory checkStationSongHistory = stationSongHistoryList[counter];
                    if (checkStationSongHistory.MediabaseSongID == mediabaseSongID)
                    {
                        return checkStationSongHistory;
                    }
                }
                return findStationSongHistory;
            }
            /***************************************************************************/
        }
        public class GetSpins
        {
            //this will call the same Mediabase Webcall, and just gets total plays
            /***************************************************************************/
            public string c_let = "";
            public string mondte = "";
            public string ArtLnFn = "";
            public string ArtFnLn = "";
            public string Title = "";
            public string sngcde = "";
            public int MediabaseSongID = 0;
            public string reldte = "";
            public string grc = "";
            public string XMas = "";
            /***************************************************************************/

            //this doesn't come in from the call
            /***************************************************************************/
            public int DayPart = 0;
             public string DateTime = "";
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, string station, string startDate, string endDate)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DateTime dtStartTime = Functions.cmm_dateNonNullable(startDate);
                DateTime dtEndTime = Functions.cmm_dateNonNullable(endDate);
                dtEndTime = dtEndTime.AddDays(1); //this adds one day
                dtEndTime = dtEndTime.AddSeconds(-1); //then subtracts a second to get the mindnight of the day sent in

                DataSet dataSet = webservice.GetSpins(station, dtStartTime, dtEndTime, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                
                return dataSet;
            }
            public static GetSpins[] Get(string station, string startDate, string endDate, ref bool processingError)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetSpins[] theList = new GetSpins[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }
                processingError = false;

                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, station, startDate, endDate);
                    theList = new GetSpins[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetSpins();
                        theList[counter].c_let = row["c_let"].ToString();
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].mondte = row["mondte"].ToString();
                        theList[counter].ArtLnFn = row["ArtLnFn"].ToString();
                        theList[counter].ArtFnLn = row["ArtFnLn"].ToString();
                        theList[counter].Title = row["Title"].ToString();
                        theList[counter].sngcde = row["sngcde"].ToString();
                        theList[counter].reldte = row["reldte"].ToString();
                        theList[counter].grc = row["grc"].ToString();
                        theList[counter].XMas = row["XMas"].ToString();

                        //compute
                        theList[counter].DayPart = Mediabase.ComputeDayPart(theList[counter].mondte);
                        theList[counter].DateTime = Mediabase.ComputeDayTimeString(theList[counter].mondte);


                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    processingError = true;
                }

                return theList;
            }
            public static GetSpins FindSong(int mediabaseSongID, GetSpins[] stationSongSpinsList)
            {
                //DJR 1.26.17
                //This will bring in a mediabaseSongID and a SongInformation list and loop through to find the 
                //song and return the SongInformation 
                GetSpins getSpinRecord = new GetSpins();


                //loop throught the list trying to find the record with 
                //mediabase song ID
                for (int counter = 0; counter < stationSongSpinsList.Length; counter++)
                {
                    #region
                    GetSpins tempRecord = stationSongSpinsList[counter];
                    if (tempRecord.MediabaseSongID == mediabaseSongID)
                    {
                        getSpinRecord = tempRecord;
                        break;
                    }
                    #endregion
                }

                return getSpinRecord;
            }
            public static string GetXML(string station, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, station, startDate, endDate);
                xmlData = dataSet.GetXml();
                return xmlData;
            }
            /***************************************************************************/

        }
        public class GetSpins2
        {
            //this will call the same Mediabase Webcall, and just gets total plays
            /***************************************************************************/
            public string c_let = "";
            public string mondte = "";
            public string ArtLnFn = "";
            public string ArtFnLn = "";
            public string Title = "";
            public string sngcde = "";
            public int MediabaseSongID = 0;
            public string reldte = "";
            public string grc = "";
            public string XMas = "";
            /***************************************************************************/

            //this doesn't come in from the call
            /***************************************************************************/
            public int DayPart = 0;
             public string DateTime = "";
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, string station, string startDate, string endDate)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DateTime dtStartTime = Functions.cmm_dateNonNullable(startDate);
                DateTime dtEndTime = Functions.cmm_dateNonNullable(endDate);
                dtEndTime = dtEndTime.AddDays(1); //this adds one day
                dtEndTime = dtEndTime.AddSeconds(-1); //then subtracts a second to get the mindnight of the day sent in

                    
                DataSet dataSet = webservice.GetSpins2(station, dtStartTime, dtEndTime, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetSpins2[] Get(string station, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetSpins2[] theList = new GetSpins2[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, station, startDate, endDate);
                theList = new GetSpins2[dataSet.Tables[0].Rows.Count];
                for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                {
                    DataRow row = dataSet.Tables[0].Rows[counter];


                    theList[counter] = new GetSpins2();
                    theList[counter].c_let = row["c_let"].ToString();
                    theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                    theList[counter].mondte = row["mondte"].ToString();
                    theList[counter].ArtLnFn = row["ArtLnFn"].ToString();
                    theList[counter].ArtFnLn = row["ArtFnLn"].ToString();
                    theList[counter].Title = row["Title"].ToString();
                    theList[counter].sngcde = row["sngcde"].ToString();
                    theList[counter].reldte = row["reldte"].ToString();
                    theList[counter].grc = row["grc"].ToString();
                    theList[counter].XMas = row["XMas"].ToString();

                    //compute
                    theList[counter].DayPart = Mediabase.ComputeDayPart(theList[counter].mondte);
                    theList[counter].DateTime = Mediabase.ComputeDayTimeString(theList[counter].mondte);


                }

                return theList;
            }
            public static string GetXML(string station, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, station, startDate, endDate);
                xmlData = dataSet.GetXml();
                return xmlData;
            }
            /***************************************************************************/

        }
        public class GetHistoricalSpinsByStation
        {
            /***************************************************************************/
            public string c_let = "";
            public int MediabaseSongID = 0;
            public int TotalSpinsToDate = -1;
            public int DP1 = -1;
            public int DP2 = -1;
            public int DP3 = -1;
            public int DP4 = -1;
            public int DP5 = -1;
            public string FirstMonitored = "";
            public string LastMonitored = "";
            public string MarketFirstMonitored = "";
            public string MarketLastMonitored = "";
            /***************************************************************************/

            //custom fields
            /***************************************************************************/
            public int SpinsToDateNonOvernight = -1;
            public int MarketSpinsToDate = -3;
            public string DateRange = "";
            public string ErrorMessage = "";
            public bool DataPulled = false;
            /***************************************************************************/

            /***************************************************************************/
            public GetHistoricalSpinsByStation()
            {

            }
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseSongID, string station, string startDate, string endDate)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DataSet dataSet = null;

                if (string.IsNullOrEmpty(startDate)) //Beginning of time
                {

                    dataSet = webservice.GetHistoricalSpinsByStation(mediabaseSongID, station, null, null, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                }
                else
                {
                    dataSet = webservice.GetHistoricalSpinsByStation(mediabaseSongID, station, Functions.cmm_dateNonNullable(startDate), Functions.cmm_dateNonNullable(endDate), mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                }
                return dataSet;
            }
            public static GetHistoricalSpinsByStation Get(int mediabaseSongID, string station, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetHistoricalSpinsByStation historicalSpinsInfo = new GetHistoricalSpinsByStation();

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return historicalSpinsInfo;
                }
                DataSet dataSet = null;
                

                try
                {
                    for (int tryCounter = 1; tryCounter <= 5; tryCounter++)
                    {
                        dataSet = GetDataSet(mediabaseWebService, mediabaseSongID, station, startDate, endDate);

                        if (mediabaseWebService.ErrorCode == 0)
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Try #" + tryCounter + "; Msg: " + mediabaseWebService.ErrorMessage);
                        }

                    }

                }
                catch
                {
                    historicalSpinsInfo.MediabaseSongID = -1; //error connecting
                    return historicalSpinsInfo;
                }

                try
                {
                    historicalSpinsInfo.c_let = Convert.ToString(dataSet.Tables[0].Rows[0]["c_let"]);
                    historicalSpinsInfo.MediabaseSongID = Convert.ToInt32(dataSet.Tables[0].Rows[0]["SongID"]);
                    historicalSpinsInfo.FirstMonitored = Functions.cmm_date(Convert.ToString(dataSet.Tables[0].Rows[0]["FirstMonitored"]));
                    historicalSpinsInfo.LastMonitored = Functions.cmm_date(Convert.ToString(dataSet.Tables[0].Rows[0]["LastMonitored"]));
                    historicalSpinsInfo.TotalSpinsToDate = Convert.ToInt16(dataSet.Tables[0].Rows[0]["SpinsToDate"]); //mediabase changed this on 5.11.18
                    historicalSpinsInfo.DP1 = Convert.ToInt16(dataSet.Tables[0].Rows[0]["DP1"]); //midnight - 6am
                    historicalSpinsInfo.DP2 = Convert.ToInt16(dataSet.Tables[0].Rows[0]["DP2"]); //6am - 10am
                    historicalSpinsInfo.DP3 = Convert.ToInt16(dataSet.Tables[0].Rows[0]["DP3"]); //10am - 3pm
                    historicalSpinsInfo.DP4 = Convert.ToInt16(dataSet.Tables[0].Rows[0]["DP4"]); //3pm - 7pm
                    historicalSpinsInfo.DP5 = Convert.ToInt16(dataSet.Tables[0].Rows[0]["DP5"]); //7pm - midnight

                    if (dataSet.Tables[0].Rows[0]["MarketSpinsToDate"] != null)
                    {
                        historicalSpinsInfo.MarketSpinsToDate = Convert.ToInt16(dataSet.Tables[0].Rows[0]["MarketSpinsToDate"] + "");
                        historicalSpinsInfo.SpinsToDateNonOvernight = historicalSpinsInfo.DP2 + historicalSpinsInfo.DP3 + historicalSpinsInfo.DP4 + historicalSpinsInfo.DP5;
                        historicalSpinsInfo.DataPulled = true;
                    }
                    else
                    {
                        historicalSpinsInfo.MediabaseSongID = 0; //no data

                    }
                    if (string.IsNullOrEmpty(startDate))
                    {
                        historicalSpinsInfo.DateRange = Functions.cmm_date(historicalSpinsInfo.FirstMonitored) + " - " + Functions.cmm_date(Functions.Today());
                    }
                    else
                    {
                        historicalSpinsInfo.DateRange = Functions.cmm_date(startDate) + " - " + Functions.cmm_date(endDate);
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    historicalSpinsInfo.MediabaseSongID = 0; //no data
                    historicalSpinsInfo.DataPulled = false;
                    return historicalSpinsInfo;
                }

                return historicalSpinsInfo;
            }
            public static string GetXML(int mediabaseSongID, string station, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseSongID, station, startDate, endDate);
                xmlData = dataSet.GetXml();
                return xmlData;
            }
            public void SetValuesToZero()
            {
                this.TotalSpinsToDate = 0;
                this.DP1 = 0;
                this.DP2 = 0;
                this.DP3 = 0;
                this.DP4 = 0;
                this.DP5 = 0;
                this.DataPulled = true;
                this.DateRange = "Not Monitored";
            }      
            /***************************************************************************/
        }
        public class GetStations
        {
            /*************************************************************/
             public string StationName = "";
             public string MarketName = "";
            public string FormatName = "";
            /*************************************************************/

            /*************************************************************/
            public GetStations()
            {

            }
            /*************************************************************/

            /*************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DataSet dataSet = webservice.GetStations(mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                return dataSet;

            }
            public static GetStations[] Get()
            {
                GetStations[] theList = new GetStations[0];
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string localFunction = "CMM.MediabaseWebService.StationList";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }

                DataSet dataSet = GetDataSet(mediabaseWebService);
                try
                {
                    theList = new GetStations[dataSet.Tables[0].Rows.Count];

                    for (int rowCounter = 0; rowCounter < dataSet.Tables[0].Rows.Count; rowCounter++)
                    {
                        theList[rowCounter] = new GetStations();
                        theList[rowCounter].StationName = Functions.cmm_cstr(Convert.ToString(dataSet.Tables[0].Rows[rowCounter]["c_let"]));
                        theList[rowCounter].MarketName = Functions.cmm_cstr(Convert.ToString(dataSet.Tables[0].Rows[rowCounter]["market"]));
                        theList[rowCounter].FormatName = Functions.cmm_cstr(Convert.ToString(dataSet.Tables[0].Rows[rowCounter]["format"]));                       
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.ErrorLog();
                    
                }

                return theList;
            }
            public static string GetXML()
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService);
                xmlData = dataSet.GetXml();
                return xmlData;
            }
            
            /*************************************************************/
        }
        public class GetFormats
        {
            /*************************************************************/
            public string FormatCode = "";
            public string FormatName = "";
            /*************************************************************/

            /*************************************************************/
            public GetFormats()
            {

            }
            /*************************************************************/

            /*************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DataSet dataSet = webservice.GetFormats(mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                return dataSet;

            }
            public static GetFormats[] Get()
            {
                GetFormats[] theList = new GetFormats[0];
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }
                string localFunction = "CMM.MediabaseWebService.GetFormats";

                DataSet dataSet = GetDataSet(mediabaseWebService);
                try
                {
                    theList = new GetFormats[dataSet.Tables[0].Rows.Count];

                    for (int rowCounter = 0; rowCounter < dataSet.Tables[0].Rows.Count; rowCounter++)
                    {
                        theList[rowCounter] = new GetFormats();
                        theList[rowCounter].FormatCode = Functions.cmm_cstr(Convert.ToString(dataSet.Tables[0].Rows[rowCounter]["FormatCode"]));
                        theList[rowCounter].FormatName = Functions.cmm_cstr(Convert.ToString(dataSet.Tables[0].Rows[rowCounter]["FormatName"]));
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.ErrorLog();
                    
                }

                return theList;
            }
            public static string GetXML()
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService);
                 xmlData = dataSet.GetXml();
                return xmlData;
            }
            /*************************************************************/
        }
        public class GetSongInfo
        {
            public int song_id = 0;
             public string song_title = "";
             public string song_code = "";
            public string artist_id = "";
            public string label_id = "";
            public string lp_id = "";
             public string release_year = "";
             public string release_month = "";
             public string GenreID = "";
             public string special_programming = "";
             public string ExcludeFromWeb = "";
             public string ExportToField = "";
             public string Notes = "";
             public string Composer = "";
             public string Producer = "";
            public string LastUpdatedBy = "";
            public string LastUpdated = "";
             public string RecordCreated = "";
             public string CreatedBy = "";
             public string Reviewed = "";
             public string Received = "";
             public string SongLibNumber = "";
            public string LibraryCode = "";
            public string Verified = "";
            public string VerifiedBy = "";
             public string ExactTitle = "";
            public string Length = "";
             public string hasAccent = "";
            public string ForeignLabelID = "";
            public string ForeignLPID = "";
             public string ParentSongID = "";
             public string Track = "";
             public string ReleaseYearCanada = "";
             public string ReleaseMonthCanada = "";
             public string Edition = "";
            public string InHouseAudioSourceID = "";
             public string MixShow = "";
             public string Duration = "";
             public string EndTime = "";
             public string MaxLength = "";
             public string ReleaseDay = "";
             public string ExactArtist = "";
            public string InternalUseFlag = "";
             public string CleanTitle = "";
            public string InternalAudioSource = "";
             public string ExcludeAudio = "";
            public string FirstLast = "";
            public string LastFirst = "";
             public string DateLoaded = "";
            public string Identifier = "";
             public string ExactArtist1 = "";
             public string ExactLastFirst = "";
            public string lp_title = "";
            public string lp_releaseyear = "";
            public string lp_releasemonth = "";
            public string LPTypeID = "";
            public string AlbumLibNumberCopy1 = "";
            public string AlbumLibNumberCopy2 = "";
            public string lp_categoryid = "";
            public string UPC = "";
            public string UPCCreatedBy = "";
            public string UPCCreateDate = "";
            public string UPCEditedBy = "";
            public string UPCLastEdited = "";
            public string lp_releaseDay = "";
            public string ForeignLabelID1 = "";
             public string ExactLPTitle = "";
            public string label_name = "";
            public string label_abbrev = "";
             public string mediabase_client = "";
            public string label_CategoryID = "";
            public string IndieLabel = "";
             public string GenreName = "";
            public string AudioAvailable = "";
            public CMM.MediabaseWebService MediabaseWebService = new MediabaseWebService();

            //non -db
            public bool ProcessSuccess = false;
             public string ProcessMessage = "";
            public bool HasData = false;

            public GetSongInfo()
            {
                
            }
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseSongID)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                DataSet dataSet = webservice.GetSongInfo(mediabaseSongID, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                return dataSet;

            }
            public static GetSongInfo Get(int mediabaseSongID)
            {
                GetSongInfo songInfo = new GetSongInfo();

                if (!songInfo.MediabaseWebService.ProcessAvailable)
                {
                    return songInfo;
                }
                try
                {             
                    DataSet dataSet = GetDataSet(songInfo.MediabaseWebService, mediabaseSongID);

                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = dataSet.Tables[0].Rows[0];

                        songInfo.song_id = CMM.Functions.cmm_cint(row["song_id"].ToString());
                        songInfo.song_title = row["song_title"].ToString();
                        songInfo.song_code = row["song_code"].ToString();
                        songInfo.artist_id = row["artist_id"].ToString();
                        songInfo.label_id = row["label_id"].ToString();
                        songInfo.lp_id = row["lp_id"].ToString();
                        songInfo.release_year = row["release_year"].ToString();
                        songInfo.release_month = row["release_month"].ToString();
                        songInfo.GenreID = row["GenreID"].ToString();
                        songInfo.special_programming = row["special_programming"].ToString();
                        songInfo.ExcludeFromWeb = row["ExcludeFromWeb"].ToString();
                        songInfo.ExportToField = row["ExportToField"].ToString();
                        songInfo.Notes = row["Notes"].ToString();
                        songInfo.Composer = row["Composer"].ToString();
                        songInfo.Producer = row["Producer"].ToString();
                        songInfo.LastUpdatedBy = row["LastUpdatedBy"].ToString();
                        songInfo.LastUpdated = row["LastUpdated"].ToString();
                        songInfo.RecordCreated = row["RecordCreated"].ToString();
                        songInfo.CreatedBy = row["CreatedBy"].ToString();
                        songInfo.Reviewed = row["Reviewed"].ToString();
                        songInfo.Received = row["Received"].ToString();
                        songInfo.SongLibNumber = row["SongLibNumber"].ToString();
                        songInfo.LibraryCode = row["LibraryCode"].ToString();
                        songInfo.Verified = row["Verified"].ToString();
                        songInfo.VerifiedBy = row["VerifiedBy"].ToString();
                        songInfo.ExactTitle = row["ExactTitle"].ToString();
                        songInfo.Length = row["Length"].ToString();
                        songInfo.hasAccent = row["hasAccent"].ToString();
                        songInfo.ForeignLabelID = row["ForeignLabelID"].ToString();
                        songInfo.ForeignLPID = row["ForeignLPID"].ToString();
                        songInfo.ParentSongID = row["ParentSongID"].ToString();
                        songInfo.Track = row["Track"].ToString();
                        songInfo.ReleaseYearCanada = row["ReleaseYearCanada"].ToString();
                        songInfo.ReleaseMonthCanada = row["ReleaseMonthCanada"].ToString();
                        songInfo.Edition = row["Edition"].ToString();
                        songInfo.InHouseAudioSourceID = row["InHouseAudioSourceID"].ToString();
                        songInfo.MixShow = row["MixShow"].ToString();
                        songInfo.Duration = row["Duration"].ToString();
                        songInfo.EndTime = row["EndTime"].ToString();
                        songInfo.MaxLength = row["MaxLength"].ToString();
                        songInfo.ReleaseDay = row["ReleaseDay"].ToString();
                        songInfo.ExactArtist = row["ExactArtist"].ToString();
                        songInfo.InternalUseFlag = row["InternalUseFlag"].ToString();
                        songInfo.CleanTitle = row["CleanTitle"].ToString();
                        songInfo.InternalAudioSource = row["InternalAudioSource"].ToString();
                        songInfo.ExcludeAudio = row["ExcludeAudio"].ToString();
                        songInfo.FirstLast = row["FirstLast"].ToString();
                        songInfo.LastFirst = row["LastFirst"].ToString();
                        songInfo.DateLoaded = row["DateLoaded"].ToString();
                        songInfo.Identifier = row["Identifier"].ToString();
                        songInfo.ExactArtist1 = row["ExactArtist1"].ToString();
                        songInfo.ExactLastFirst = row["ExactLastFirst"].ToString();
                        songInfo.lp_title = row["lp_title"].ToString();
                        songInfo.lp_releaseyear = row["lp_releaseyear"].ToString();
                        songInfo.lp_releasemonth = row["lp_releasemonth"].ToString();
                        songInfo.LPTypeID = row["LPTypeID"].ToString();
                        songInfo.AlbumLibNumberCopy1 = row["AlbumLibNumberCopy1"].ToString();
                        songInfo.AlbumLibNumberCopy2 = row["AlbumLibNumberCopy2"].ToString();
                        songInfo.lp_categoryid = row["lp_categoryid"].ToString();
                        songInfo.UPC = row["UPC"].ToString();
                        songInfo.UPCCreatedBy = row["UPCCreatedBy"].ToString();
                        songInfo.UPCCreateDate = row["UPCCreateDate"].ToString();
                        songInfo.UPCEditedBy = row["UPCEditedBy"].ToString();
                        songInfo.UPCLastEdited = row["UPCLastEdited"].ToString();
                        songInfo.lp_releaseDay = row["lp_releaseDay"].ToString();
                        songInfo.ForeignLabelID1 = row["ForeignLabelID1"].ToString();
                        songInfo.ExactLPTitle = row["ExactLPTitle"].ToString();
                        songInfo.label_name = row["label_name"].ToString();
                        songInfo.label_abbrev = row["label_abbrev"].ToString();
                        songInfo.mediabase_client = row["mediabase_client"].ToString();
                        songInfo.label_CategoryID = row["label_CategoryID"].ToString();
                        songInfo.IndieLabel = row["IndieLabel"].ToString();
                        songInfo.GenreName = row["GenreName"].ToString();
                        songInfo.AudioAvailable = row["AudioAvailable"].ToString();
                        songInfo.HasData = true;
                    }

                    if (songInfo.MediabaseWebService.ErrorCode == 0 )
                    {
                        songInfo.ProcessSuccess = true;
                    }
                    else
                    {
                        songInfo.ProcessSuccess = false;
                        songInfo.ProcessMessage = "Mediabase Error:" + songInfo.MediabaseWebService.ErrorCode + ":" + songInfo.MediabaseWebService.ErrorMessage;
                    }
                }
                catch (Exception ex)
                {
                    songInfo.ProcessSuccess = false;
                    songInfo.ProcessMessage = "Error: " + ex.Message;
                }
                return songInfo;
            }
            public static string GetXML(int mediabaseSongID)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseSongID);
                xmlData = dataSet.GetXml();
                return xmlData;
            }

        }
        public class GetPublishedChart
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public int PeakRank = 0;           
            public int MediabaseSongID = 0;
            public int LastWeekRank = 0;
            public int ThisWeekRank = 0;
            public int WeeksOnChart = 0;

            public int ThisWeeksTotalSpins = 0;
            public int LastWeeksTotalSpins = 0;
            public int UM = 0; //not sure what this is
            public int ThisWeeksOVNSpins = 0;
            public int ThisWeeksAMDSpins = 0;
            public int ThisWeeksMIDSpins = 0;
            public int ThisWeeksPMDSpins = 0;
            public int ThisWeeksEVESpins = 0;
            public double Audience = 0;

            public string CRG = ""; //this isn't in the data, but passsed into the function

            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseFormatID, string grc)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);

                DataSet dataSet = webservice.GetPublishedChart(mediabaseFormat.MediabaseFormatCode, grc, 0, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetPublishedChart[] Get(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetPublishedChart[] theList = new GetPublishedChart[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }

                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                    theList = new GetPublishedChart[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetPublishedChart();
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].LastWeekRank = CMM.Functions.cmm_cint(row["rLW"].ToString());
                        theList[counter].ThisWeekRank = CMM.Functions.cmm_cint(row["rTW"].ToString());
                        theList[counter].WeeksOnChart = CMM.Functions.cmm_cint(row["WeeksOnChart"].ToString());
                        theList[counter].PeakRank = CMM.Functions.cmm_cint(row["PeakRank"].ToString());
                        theList[counter].ThisWeeksTotalSpins = CMM.Functions.cmm_cint(row["TW"].ToString());
                        theList[counter].LastWeeksTotalSpins = CMM.Functions.cmm_cint(row["LW"].ToString());
                        theList[counter].UM = CMM.Functions.cmm_cint(row["um"].ToString());
                        theList[counter].ThisWeeksOVNSpins = CMM.Functions.cmm_cint(row["OVN"].ToString());
                        theList[counter].ThisWeeksAMDSpins = CMM.Functions.cmm_cint(row["AMD"].ToString());
                        theList[counter].ThisWeeksMIDSpins = CMM.Functions.cmm_cint(row["MID"].ToString());
                        theList[counter].ThisWeeksPMDSpins = CMM.Functions.cmm_cint(row["PMD"].ToString());
                        theList[counter].ThisWeeksEVESpins = CMM.Functions.cmm_cint(row["EVE"].ToString());
                        theList[counter].Audience = CMM.Functions.cmm_csng(row["Aud"].ToString());
                        theList[counter].CRG =grc;


                    }
                }
                catch
                {
                    //      processingError = true;
                }

                return theList;
            }          
            public static GetPublishedChart[] GetAll(int mediabaseFormatID)
            {
                CMM.MediabaseWebService.GetPublishedChart[] listC = CMM.MediabaseWebService.GetPublishedChart.Get(mediabaseFormatID, "C");
                CMM.MediabaseWebService.GetPublishedChart[] listR = CMM.MediabaseWebService.GetPublishedChart.Get(mediabaseFormatID, "R");
                CMM.MediabaseWebService.GetPublishedChart[] listG = CMM.MediabaseWebService.GetPublishedChart.Get(mediabaseFormatID, "G");


                int totalRecords = listC.Length + listR.Length + listG.Length;
                int recordCounter = 0;
                CMM.MediabaseWebService.GetPublishedChart[] completeList = new GetPublishedChart[totalRecords];

                for (int counter = 0; counter < listC.Length; counter++)
                {
                    CMM.MediabaseWebService.GetPublishedChart chartRecord = listC[counter];

                    completeList[recordCounter] = chartRecord;
                    recordCounter++;
                }

                for (int counter = 0; counter < listR.Length; counter++)
                {
                    CMM.MediabaseWebService.GetPublishedChart chartRecord = listR[counter];

                    completeList[recordCounter] = chartRecord;
                    recordCounter++;
                }

                for (int counter = 0; counter < listG.Length; counter++)
                {
                    CMM.MediabaseWebService.GetPublishedChart chartRecord = listG[counter];

                    completeList[recordCounter] = chartRecord;
                    recordCounter++;
                }

                return completeList;

            }
            public static string GetXML(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                xmlData = dataSet.GetXml();
                return xmlData;
                
            }
            /***************************************************************************/

        }
        public class GetPublishedChartFotDate
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public int PeakRank = 0;
            public int MediabaseSongID = 0;
            public int LastWeekRank = 0;
            public int ThisWeekRank = 0;
            public int WeeksOnChart = 0;
            public string CRG = "";
            public string WeekEnding = "";
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseFormatID, string grc, string weekEnding)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);

                int year = Functions.GetYear(weekEnding);
                int month = Functions.GetMonthNumber(weekEnding);
                int day = Functions.GetDayOfMonth(weekEnding);

                DateTime weekEndingDateTime = new DateTime(year, month, day);

                DataSet dataSet = webservice.GetPublishedChartForDate(weekEndingDateTime, mediabaseFormat.MediabaseFormatCode, grc, 0, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetPublishedChartFotDate[] Get(int mediabaseFormatID, string grc, string weekEnding)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetPublishedChartFotDate[] theList = new GetPublishedChartFotDate[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }
                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc, weekEnding);
                   string  xmlData = dataSet.GetXml();
                    theList = new GetPublishedChartFotDate[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetPublishedChartFotDate();
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].LastWeekRank = CMM.Functions.cmm_cint(row["rLW"].ToString());
                        theList[counter].ThisWeekRank = CMM.Functions.cmm_cint(row["rTW"].ToString());
                        theList[counter].CRG = grc ;
                        theList[counter].WeekEnding = weekEnding;
                    }
                }
                catch
                {
                    //      processingError = true;
                }

                return theList;
            }
            public static string GetXML(int mediabaseFormatID, string grc, string weekEnding)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc, weekEnding);
                xmlData = dataSet.GetXml();
                return xmlData;

            }
            /***************************************************************************/

        }
        public class GetRollingChart
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public int PeakRank = 0;
            public int MediabaseSongID = 0;
            public int LastWeekRank = 0;
            public int ThisWeekRank = 0;
            public int WeeksOnChart = 0;
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseFormatID, string grc)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);

                //dion
                DateTime weekEnding = new DateTime(2022, 6, 19);

                DataSet dataSet = webservice.GetRollingChart(mediabaseFormat.MediabaseFormatCode, grc, 0, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetRollingChart[] Get(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetRollingChart[] theList = new GetRollingChart[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }
                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                    theList = new GetRollingChart[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetRollingChart();
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].LastWeekRank = CMM.Functions.cmm_cint(row["rLW"].ToString());
                        theList[counter].ThisWeekRank = CMM.Functions.cmm_cint(row["rTW"].ToString());
                        theList[counter].WeeksOnChart = CMM.Functions.cmm_cint(row["WeeksOnChart"].ToString());
                        theList[counter].PeakRank = CMM.Functions.cmm_cint(row["PeakRank"].ToString());
                    }
                }
                catch
                {
                    //      processingError = true;
                }

                return theList;
            }
            public static GetSpins FindSong(int mediabaseSongID, GetSpins[] stationSongSpinsList)
            {
                //DJR 1.26.17
                //This will bring in a mediabaseSongID and a SongInformation list and loop through to find the 
                //song and return the SongInformation 
                GetSpins getSpinRecord = new GetSpins();


                //loop throught the list trying to find the record with 
                //mediabase song ID
                for (int counter = 0; counter < stationSongSpinsList.Length; counter++)
                {
                    #region
                    GetSpins tempRecord = stationSongSpinsList[counter];
                    if (tempRecord.MediabaseSongID == mediabaseSongID)
                    {
                        getSpinRecord = tempRecord;
                        break;
                    }
                    #endregion
                }

                return getSpinRecord;
            }
            public static string GetXML(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                 xmlData = dataSet.GetXml();
                return xmlData;

            }
            /***************************************************************************/

        }
        public class GetRollingChartMediabaseALL
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public int PeakRank = 0;
            public int MediabaseSongID = 0;
            public int LastWeekRank = 0;
            public int ThisWeekRank = 0;
            public int WeeksOnChart = 0;
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, int mediabaseFormatID, string grc)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);

                DateTime weekEnding = new DateTime(2022, 6, 19);

                DataSet dataSet = webservice.GetRollingChartMediabaseALL(mediabaseFormat.MediabaseFormatCode, grc, 0, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetRollingChartMediabaseALL[] Get(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetRollingChartMediabaseALL[] theList = new GetRollingChartMediabaseALL[0];
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }

                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                    theList = new GetRollingChartMediabaseALL[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetRollingChartMediabaseALL();
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].LastWeekRank = CMM.Functions.cmm_cint(row["rLW"].ToString());
                        theList[counter].ThisWeekRank = CMM.Functions.cmm_cint(row["rTW"].ToString());
                        theList[counter].WeeksOnChart = CMM.Functions.cmm_cint(row["WeeksOnChart"].ToString());
                        theList[counter].PeakRank = CMM.Functions.cmm_cint(row["PeakRank"].ToString());
                    }
                }
                catch
                {
                    //      processingError = true;
                }

                return theList;
            }
            public static GetSpins FindSong(int mediabaseSongID, GetSpins[] stationSongSpinsList)
            {
                //DJR 1.26.17
                //This will bring in a mediabaseSongID and a SongInformation list and loop through to find the 
                //song and return the SongInformation 
                GetSpins getSpinRecord = new GetSpins();


                //loop throught the list trying to find the record with 
                //mediabase song ID
                for (int counter = 0; counter < stationSongSpinsList.Length; counter++)
                {
                    #region
                    GetSpins tempRecord = stationSongSpinsList[counter];
                    if (tempRecord.MediabaseSongID == mediabaseSongID)
                    {
                        getSpinRecord = tempRecord;
                        break;
                    }
                    #endregion
                }

                return getSpinRecord;
            }
            public static string GetXML(int mediabaseFormatID, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, mediabaseFormatID, grc);
                 xmlData = dataSet.GetXml();
                return xmlData;

            }
            /***************************************************************************/

        }

        public class GetStationAirplaySummary
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public int PeakRank = 0;
            public int MediabaseSongID = 0;
            public int LastWeekRank = 0;
            public int ThisWeekRank = 0;
            public int WeeksOnChart = 0;
            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, string stationName, string grc)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();

            //dion
                DateTime startDate = new DateTime(2022, 6, 19);
                DateTime endDate = new DateTime(2022, 6, 24);

                DataSet dataSet = webservice.GetStationAirplaySummary(startDate, endDate, stationName, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);

                return dataSet;
            }
            public static GetStationAirplaySummary[] Get(string stationName, string grc)
            {

                GetStationAirplaySummary[] theList = new GetStationAirplaySummary[0];

                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }

                try
                {
                    DataSet dataSet = GetDataSet(mediabaseWebService, stationName, grc);
                    theList = new GetStationAirplaySummary[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetStationAirplaySummary();
                           
                        theList[counter].MediabaseSongID = CMM.Functions.cmm_cint(row["SongID"].ToString());
                        theList[counter].LastWeekRank = CMM.Functions.cmm_cint(row["rLW"].ToString());
                        theList[counter].ThisWeekRank = CMM.Functions.cmm_cint(row["rTW"].ToString());
                        theList[counter].WeeksOnChart = CMM.Functions.cmm_cint(row["WeeksOnChart"].ToString());
                        theList[counter].PeakRank = CMM.Functions.cmm_cint(row["PeakRank"].ToString());
                    }
                }
                catch
                {
                    //      processingError = true;
                }

                return theList;
            }
            public static GetSpins FindSong(int mediabaseSongID, GetSpins[] stationSongSpinsList)
            {
                //DJR 1.26.17
                //This will bring in a mediabaseSongID and a SongInformation list and loop through to find the 
                //song and return the SongInformation 
                GetSpins getSpinRecord = new GetSpins();


                //loop throught the list trying to find the record with 
                //mediabase song ID
                for (int counter = 0; counter < stationSongSpinsList.Length; counter++)
                {
                    #region
                    GetSpins tempRecord = stationSongSpinsList[counter];
                    if (tempRecord.MediabaseSongID == mediabaseSongID)
                    {
                        getSpinRecord = tempRecord;
                        break;
                    }
                    #endregion
                }

                return getSpinRecord;
            }
            public static string GetXML(string stationName, string grc)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, stationName, grc);
                xmlData = dataSet.GetXml();
                return xmlData;

            }
            /***************************************************************************/

        }

        public class GetBreaks
        {
            //this will call the same Mediabase Webcall, and just gets publish charts
            /***************************************************************************/
            public DateTime StartTime;
            public DateTime EndTime;
            public string StationCalls = "";
            public int MediabaseStationID = 0;

            /***************************************************************************/

            /***************************************************************************/
            private static DataSet GetDataSet(CMM.MediabaseWebService mediabaseWebService, string startDate, string endDate, string stationName)
            {
                var webservice = new CMM.com.mediabase.dataservice1.MBDataSvc();

                DateTime dtStartTime = Functions.cmm_dateNonNullable(startDate);
                DateTime dtEndTime = Functions.cmm_dateNonNullable(endDate);
                dtEndTime = dtEndTime.AddDays(1); //this adds one day
                dtEndTime = dtEndTime.AddSeconds(-1); //then subtracts a second to get the mindnight of the day sent in
                DataSet dataSet = null;

                try
                {
                     dataSet = webservice.GetBreaks(dtStartTime, dtEndTime, stationName, mediabaseWebService.UserName1, mediabaseWebService.Password, out mediabaseWebService.ErrorCode, out mediabaseWebService.ErrorMessage);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                return dataSet;
            }

            public static GetBreaks[] Get(int mediabaseStationID, string startDate, string endDate)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                GetBreaks[] theList = new GetBreaks[0];

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return theList;
                }

                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(mediabaseStationID);

                try
                {
                    DataSet dataSet = null;

                    for (int tryCounter = 1; tryCounter <= 10; tryCounter++)
                    {
                        dataSet = GetDataSet(mediabaseWebService, startDate, endDate, mediabaseStation.MediabaseStationName);
                        if (mediabaseWebService.ErrorCode  == 0)
                        {
                            break;
                        }
                    }

                    theList = new GetBreaks[dataSet.Tables[0].Rows.Count];
                    for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
                    {
                        DataRow row = dataSet.Tables[0].Rows[counter];


                        theList[counter] = new GetBreaks();

                        theList[counter].StartTime = Functions.GetDateTime(row["starttime"].ToString());
                        theList[counter].EndTime = Functions.GetDateTime(row["endtime"].ToString());
                        theList[counter].StationCalls = mediabaseStation.MediabaseStationName;
                        theList[counter].MediabaseStationID = mediabaseStation.MediabaseStationID;


                    }
                }
                catch
                {
                    Console.WriteLine("here");
                    //      processingError = true;
                }

                Array.Sort(theList, delegate (GetBreaks x, GetBreaks y) { return x.StartTime.CompareTo(y.StartTime); });

                return theList;
            }
            public static string GetXML(string startDate, string endDate, string stationCalls)
            {
                CMM.MediabaseWebService mediabaseWebService = new MediabaseWebService();
                string xmlData = "";

                if (!mediabaseWebService.ProcessAvailable)
                {
                    return xmlData;
                }
                DataSet dataSet = GetDataSet(mediabaseWebService, startDate, endDate, stationCalls);
                xmlData = dataSet.GetXml();
                return xmlData;

            }
            /***************************************************************************/

        }
    }
}
