using System;
using System.Xml;
using System.IO;
using System.Diagnostics;
using System.Drawing;

namespace CMM
{
    //****************************************************************************************************************       
    //****************************************************************************************************************       
    public class GSelectorScheduleLog
    {
        //fields
        /*************************************************************************/
        #region

        //Event TAGS
        public string EntryType = "";
        public int EntryID = 0;
        public string Status = "";
        public string Timing = "";
        public string AirDate = "";
        public string AirTime = "";
        public string CumulativeAirTime = "";
        public string Duration = "";
        public string RunTime = "";
        public string Skip = "";
        public string External = "";
        public string DontCopyPosition = "";
        public string FixedPosition = "";
        public string ScheduledTime = "";
        public string StartOffset = "";
        public string EditCode = "";
        public string FailureCode = "";
        public string FileName = "";
        public string UnscheduledCategoryGroup = "";
        public string RuntimeOverride = "";
        public string Guid = "";
        public string Intro1Override = "";
        public string Intro2Override = "";
        public string Intro3Override = "";
        public string EarlyNextToPlayOverride = "";
        public string Chain = "";
        public string BreakTitle = "";

        //ThirdParty - TAGS
        public string ThirdPartyType = "";

        //VOICE TRACK - TAGS
        public string VoiceTrackTitle = "";
        public string VoiceTrackID = "";
        public bool IsVoiceTrack; //this is NOT in XML

        //PROGRAM ELEMENT - TAGS
        public string ProgramElement_Category = "";
        public string ProgramElement_SplitBehavior = "";
        public string ProgramElement_StopSet = "";
        public string ProgramElement_GUID= "";
        public string ProgramElement_Bed = "";
        public string ProgramElement_InernalID = "";
        public string ProgramElement_CategoryGroup = "";
        public string ProgramElement_DateAdded = "";
        public string ProgramElement_LastEdited = "";
        public string ProgramElement_StartDate = "";
        public string ProgramElement_EndDate = "";
        public string ProgramElement_StartTime = "";
        public string ProgramElement_EndTime = "";
        public string ProgramElement_Live = "";


        //SPOT BLOCKS - TAGS
        public string SpotBlock_InternalID = "";
        public string SpotBlock_Title = "";
        public string SpotBlock_ID = "";
        public string SpotBlock_RunTime = "";
        public string SpotBlock_StopSet = "";
        public string SpotBlock_SplitBehavior = "";
        public string SpotBlock_Mandatory = "";
        public string SpotBlock_AirTimeStartSeconds = "";
        public string SpotBlock_AirTimeEndSeconds = "";
        public string SpotBlock_LatestAllowedStart = "";
        public bool SpotBlock_StartEvent = false;  //not in XML
        public bool SpotBlock_EndEvent = false; //not in XML
        public bool SpotBlock_LocalStartEvent = false; //not in XML
        public bool SpotBlock_LocalEndEvent = false; //not in XML






        public string EventInfoThirdPartyTypeGS = "";


        public string Tempo = "";
        public string Era = "";
        public string SoundCode = "";
        public string Energy = "";
        public string Mood = "";
        public string Content = "";
        public string Genre = "";
        public string Themee = "";
        public string Category = "";
        public string CategoryGroup = "";
        public string SongTitle = "";
        public string ArtistName = "";
        public int MediabaseSongID = 0; //MediabaseID in the XML File
        public int MediaID = 0;




        //no xml 
        public int SongOrder = 0;
        public bool SongFound = false;
        public int HourPart = 0;

        //bad entries
        public string BadEntry = "";

        //for filtering
        public bool ValidRecord = false;
        #endregion

        /*************************************************************************/
        public GSelectorScheduleLog() { }
        /*************************************************************************/

        /*************************************************************************/

        public void AddBadEntry(string entryName)
        {
            string badEntry = this.BadEntry;

            if (!string.IsNullOrEmpty(badEntry))
            {
                badEntry += ",";
            }

            badEntry += entryName;
            this.BadEntry = badEntry;

        }

        public static string GetValidScheduledLogDates(int gSelectorServerDatabaseID, string scheduleDate, int numDays)
        {

            //let's get the Server for the station
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

            //if we didn't find the datbase
            if (gSelectorServerStation.GSelectorServerDatabaseID == 0)
            {
                return "";
            }

            //else let's get the log
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);


            //create the header
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorServerStation.GSelectorServerName;
            header.InstanceName = gSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = gSelectorServerStation.GSelectorDatabaseName;
            header.DatabaseGuid = gSelectorServerStation.GSelectorGUID;
            webService.ConnectionHeaderValue = header;

            int year = Functions.GetYear(scheduleDate);
            int month = Functions.GetMonthNumber(scheduleDate);
            int day = Functions.GetDayOfMonth(scheduleDate);

            
            DateTime endDateTime = new DateTime(year, month, day, 23, 59, 59);
            DateTime tempStartDate = endDateTime.AddDays(-numDays);
            DateTime startDateTime = new DateTime(tempStartDate.Year, tempStartDate.Month, tempStartDate.Day, 0, 0, 0);

            string writeStartTime = startDateTime.ToString("s");
            string writeEndTime = endDateTime.ToString("s");




            try
            {
                string databaseXML = webService.GetStationScheduleStatus(gSelectorServerStation.GSelectorStationID, 1, writeStartTime, writeEndTime);

                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                }
                

            }
            catch
            {

            }

            return "";

        }
        public static GSelectorScheduleLog[] GetDataByGSelectorServer(int gSelectorServerDatabaseID, string scheduleDate, bool buildExcel)
        {
            //set the log
            GSelectorScheduleLog[] eventLog = new GSelectorScheduleLog[0];

            //let's get the Server for the station
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

            //if we didn't find the datbase
            if (gSelectorServerStation.GSelectorServerDatabaseID == 0)
            {
                return eventLog;
            }

            //else let's get the log
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);


            //create the header
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorServerStation.GSelectorServerName;
            header.InstanceName = gSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = gSelectorServerStation.GSelectorDatabaseName;
            header.DatabaseGuid = gSelectorServerStation.GSelectorGUID;
            webService.ConnectionHeaderValue = header;

            int year = Functions.GetYear(scheduleDate);
            int month = Functions.GetMonthNumber(scheduleDate);
            int day = Functions.GetDayOfMonth(scheduleDate);

            DateTime startDateTime = new DateTime(year, month, day, 0, 0, 0);
            DateTime endDateTime = new DateTime(year, month, day, 23, 59, 59);


            string writeStartTime = startDateTime.ToString("s"); 
            string writeEndTime = endDateTime.ToString("s");


            int eventCounter = -1;

            try
            {
                string databaseXML = webService.GetStationSchedule(gSelectorServerStation.GSelectorStationID, 1, writeStartTime, writeEndTime, true, false);

                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element: // The node is an element.                       
                                switch (reader.Name)
                                {
                                    #region
                                    case "Event":
                                        #region
                                        Array.Resize(ref eventLog, eventLog.Length + 1);

                                        eventCounter++;
                                        eventLog[eventCounter] = new GSelectorScheduleLog();
                                        GetStationScheduleEvent(reader, eventLog[eventCounter]);

                                        break;
                                        #endregion
                                    case "ThirdParty":
                                        GetStationScheduleEventInfoThirdParty(reader, eventLog[eventCounter]);
                                        break;
                                    case "ProgramElement":
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "ThirdParty":
                                                    //                                                   writeValue = reader.Value;
                                                    //                                                 songList[songCounter].CategoryGroup = writeValue;
                                                    break;

                                                default:
                                                   
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "gs_s:Song":

                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "categoryGroup":
                                                    //                                               writeValue = reader.Value;
                                                    //                                             songList[songCounter].CategoryGroup = writeValue;
                                                    break;
                                                case "category":
                                                    //       writeValue = reader.Value;
                                                    //     songList[songCounter].Category = writeValue;
                                                    break;
                                                case "lastEdited":
                                                    ///   writeValue = reader.Value;
                                                    //songList[songCounter].LastEdited = writeValue;
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;

                                    case "gs_s:Title":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].SongTitle = CMM.Functions.cmm_cstr(reader.Value);

                                                    
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Artist":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].ArtistName = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    #endregion
                                    case "gs_pe:ThirdPartyReference":
                                        bool isMediabase = false;
                                        int mediabaseID = 0;

                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    string writeValue = reader.Value;
                                                    mediabaseID = CMM.Functions.cmm_cint(writeValue);
                                                    break;
                                                case "type":
                                                    writeValue = reader.Value;
                                                    if (Functions.LowerCase(writeValue) == "mediabase")
                                                    {
                                                        isMediabase = true;
                                                    }
                                                    break;
                                            }
                                        }

                                        if (isMediabase)
                                        {
                                            eventLog[eventCounter].MediabaseSongID = mediabaseID;

                                        }
                                        break;
                                    case "gs_pe:Media":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "ID":
                                                    eventLog[eventCounter].MediaID = CMM.Functions.cmm_cint(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;

                                }
                                break;
                        }
                        #endregion
                    }

                }

                Console.Write("h");
            }
            catch
            {

            }


            webService.Dispose();


            //get rid of any records without a value

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                CMM.GSelectorScheduleLog record = eventLog[counter];
                record.ValidRecord = false;

                switch (Functions.LowerCase(record.EntryType))
                {
                    case "song":
                    case "twofer":
                        record.ValidRecord = true;
                        break;
                    case "theme":
                        record.ValidRecord = true;
                        break;

                }

            }
            eventLog = Array.FindAll(eventLog, x => x.ValidRecord == true);


            //now loop through and add the song order
            int songOrder = 0;
            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];
                songOrder++;
                eventRecord.SongOrder = songOrder;
            }

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();
            MusicPointLog[] musicPointLogList = MusicPointLog.List();

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter]; ;

                if (eventRecord.MediabaseSongID == 0)
                {
                    //let's try and find from isRC
                    CMM.MusicPointLog findMusicPointLog = CMM.MusicPointLog.Find(musicPointLogList, eventRecord.MediaID);

                    if (findMusicPointLog.MediabaseSongID > 0)
                    {
                        eventRecord.MediabaseSongID = findMusicPointLog.MediabaseSongID;
                    }
                    else
                    {
                        CMM.Song findSong = CMM.Song.FindMatch(eventRecord.ArtistName, eventRecord.SongTitle);
                        eventRecord.MediabaseSongID = findSong.MediabaseSongID;

                        if (eventRecord.MediabaseSongID == 0)
                        {
                            eventRecord.MediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, eventRecord.ArtistName, eventRecord.SongTitle, 0);
                        }
                        else
                        {
                            //let's
                            int overRideMediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList,"","", eventRecord.MediabaseSongID);
                            if (overRideMediabaseSongID > 0)
                            {
                                eventRecord.MediabaseSongID = overRideMediabaseSongID;
                            }
                        }

                    }
                }
            }

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];

                //compute the HourPart (mostly used for Side By Side Log)
                DateTime dateTime = Functions.cmm_dateTimeNotNullable(eventRecord.ScheduledTime);
                eventRecord.HourPart = dateTime.Hour;
            }


            if (buildExcel)
            {
                GenerateExcelFile(eventLog);
            }
            return eventLog;

        }
        public static GSelectorScheduleLog[] TagByAlternateMediabaseSongID(GSelectorScheduleLog[] scheduleLogList)
        {
            //03.16.23
            //get list of all songs 
            SongsAlternateName[] alternateList = CMM.SongsAlternateName.List();
            alternateList = Array.FindAll(alternateList, x => x.AlternateMediabaseSongID > 0);

            for (int logCounter = 0; logCounter < scheduleLogList.Length; logCounter++)
            {
                GSelectorScheduleLog scheduleLog = scheduleLogList[logCounter];

                for (int altCounter = 0; altCounter < alternateList.Length; altCounter++)
                {
                    SongsAlternateName alternateName = alternateList[altCounter];
                    if (alternateName.AlternateMediabaseSongID == scheduleLog.MediabaseSongID)
                    {
                        //get the new songs
                        CMM.Song cmmSong = CMM.Song.SongByMediabaseSongID(alternateName.MediabaseSongID);
                        cmmSong.LoadArtistInformation();

                        scheduleLog.MediabaseSongID = alternateName.MediabaseSongID;
                        scheduleLog.ArtistName = cmmSong.ArtistInformation.ArtistName;
                        scheduleLog.SongTitle = cmmSong.SongTitle;
                        break;
                    }
                }
            }

            return scheduleLogList;
        }
        /*************************************************************************/
        public static GSelectorScheduleLog[] MergeMasterMediabaseSongs(GSelectorScheduleLog[] scheduleLogList)
        {
            //get list of master songs
            CMM.Song[] masterSongList = CMM.Song.SongsWithMasterMediabaseID();

            //loop
            for (int scheduleCounter = 0; scheduleCounter < scheduleLogList.Length; scheduleCounter++)
            {
                GSelectorScheduleLog scheduleLog = scheduleLogList[scheduleCounter];
                for (int masterCounter = 0; masterCounter < masterSongList.Length; masterCounter++)
                {
                    CMM.Song masterSong = masterSongList[masterCounter];

                    //if we foudn a match, update it to the Masster Mediabase Song ID
                    if (scheduleLog.MediabaseSongID == masterSong.MediabaseSongID)
                    {
                        scheduleLog.MediabaseSongID = masterSong.MasterMediabaseSongID;
                    }
                }
            }

            return scheduleLogList;
        }
        public static GSelectorScheduleLog[] GetDataByGSelectorServerALL(int gSelectorServerDatabaseID, string scheduleDate)
        {
            //set the log
            GSelectorScheduleLog[] eventLog = new GSelectorScheduleLog[0];

            //let's get the Server for the station
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

            //if we didn't find the datbase
            if (gSelectorServerStation.GSelectorServerDatabaseID == 0)
            {
                return eventLog;
            }

            //else let's get the log
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);


            //create the header
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorServerStation.GSelectorServerName;
            header.InstanceName = gSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = gSelectorServerStation.GSelectorDatabaseName;
            header.DatabaseGuid = gSelectorServerStation.GSelectorGUID;
            webService.ConnectionHeaderValue = header;

            int year = Functions.GetYear(scheduleDate);
            int month = Functions.GetMonthNumber(scheduleDate);
            int day = Functions.GetDayOfMonth(scheduleDate);

            DateTime startDateTime = new DateTime(year, month, day, 0, 0, 0);
            DateTime endDateTime = new DateTime(year, month, day, 23, 59, 59);


            string writeStartTime = startDateTime.ToString("s");
            string writeEndTime = endDateTime.ToString("s");

            int eventCounter = -1;

            try
            {
                string databaseXML = webService.GetStationSchedule(gSelectorServerStation.GSelectorStationID, 1, writeStartTime, writeEndTime, true, false);
                
                //Functions.fil
                using (StringReader stringReader = new StringReader(databaseXML))


                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element: // The node is an element.                       
                                switch (reader.Name)
                                {
                                    #region
                                    case "Event":
                                        Array.Resize(ref eventLog, eventLog.Length + 1);

                                        eventCounter++;
                                        eventLog[eventCounter] = new GSelectorScheduleLog();
                                        GetStationScheduleEvent(reader, eventLog[eventCounter]);

                                        break;
                                    case "ThirdParty":
                                        GetStationScheduleEventInfoThirdParty(reader, eventLog[eventCounter]);
                                        break;
                                    case "VoiceTrack":
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (Functions.LowerCase(reader.Name))
                                            {
                                                case "title":
                                                    eventLog[eventCounter].VoiceTrackTitle = CMM.Functions.cmm_cstr(reader.Value);
                                                    eventLog[eventCounter].IsVoiceTrack = true;
                                                    break;
                                                case "id":
                                                    eventLog[eventCounter].VoiceTrackID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:

                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;

                                    case "ProgramElement":
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "ThirdParty":
                                                    //                                                   writeValue = reader.Value;
                                                    //                                                 songList[songCounter].CategoryGroup = writeValue;
                                                    break;

                                                default:
                                                  
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "gs_s:Song":
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "categoryGroup":
                                                    eventLog[eventCounter].CategoryGroup = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "category":
                                                    eventLog[eventCounter].Category = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "lastEdited":
                                                    ///   writeValue = reader.Value;
                                                    //songList[songCounter].LastEdited = writeValue;
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "gs_s:Title":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].SongTitle = CMM.Functions.cmm_cstr(reader.Value);
                                                    

                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_a:Artist":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].ArtistName = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_pe:ThirdPartyReference":
                                        #region
                                        bool isMediabase = false;
                                        int mediabaseID = 0;

                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    string writeValue = reader.Value;
                                                    mediabaseID = CMM.Functions.cmm_cint(writeValue);
                                                    break;
                                                case "type":
                                                    writeValue = reader.Value;
                                                    if (Functions.LowerCase(writeValue) == "mediabase")
                                                    {
                                                        isMediabase = true;
                                                    }
                                                    break;
                                            }
                                        }

                                        if (isMediabase)
                                        {
                                            eventLog[eventCounter].MediabaseSongID = mediabaseID;

                                        }
                                        break;
                                    #endregion
                                    case "gs_pe:Media":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "ID":
                                                    eventLog[eventCounter].MediaID = CMM.Functions.cmm_cint(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Era":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Era = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:SoundCode":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].SoundCode = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Genre":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Genre = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Theme":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Themee = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Content":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Content = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;

                                            }
                                        }
                                        break;
                                    case "gs_s:Tempo":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Tempo = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Energy":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Energy = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                    case "gs_s:Mood":
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Mood = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                            }
                                        }
                                        break;
                                        #endregion

                                }
                                Console.WriteLine(reader.Name);

                                break;
                        }
                        #endregion
                    }

                }
            }
            catch
            {

            }


            webService.Dispose();


            //now loop through and add the song order
            int songOrder = 0;
            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];
                songOrder++;
                eventRecord.SongOrder = songOrder;
            }

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();
            MusicPointLog[] musicPointLogList = MusicPointLog.List();

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter]; ;
                if ((eventRecord.MediabaseSongID == 0) && (!string.IsNullOrEmpty(eventRecord.SongTitle)))
                {
                    //let's try and find from isRC
                    CMM.MusicPointLog musicPointLog = CMM.MusicPointLog.Find(musicPointLogList, eventRecord.MediaID);
                    
                    if (musicPointLog.MediabaseSongID > 0)
                    {
                        eventRecord.MediabaseSongID = musicPointLog.MediabaseSongID;
                    }
                    else
                    {
                        CMM.Song findSong = CMM.Song.FindMatch(eventRecord.ArtistName, eventRecord.SongTitle);
                        eventRecord.MediabaseSongID = findSong.MediabaseSongID;

                        if (eventRecord.MediabaseSongID == 0)
                        {
                            eventRecord.MediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, eventRecord.ArtistName, eventRecord.SongTitle, 0 );
                        }
                        else
                        {
                            int overRideMediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, "","", eventRecord.MediabaseSongID);
                            if (overRideMediabaseSongID > 0)
                            {
                                eventRecord.MediabaseSongID = overRideMediabaseSongID;
                            }
                        }
                    }
                }
            }

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];

                //compute the HourPart (mostly used for Side By Side Log)
                DateTime dateTime = Functions.cmm_dateTimeNotNullable(eventRecord.ScheduledTime);
                eventRecord.HourPart = dateTime.Hour;
            }


            return eventLog;

        }
        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public static GSelectorScheduleLog[] GetDataByGSelectorDJAH(int gSelectorServerDatabaseID, string scheduleDate)
        {
            //set the log
            GSelectorScheduleLog[] eventLog = new GSelectorScheduleLog[1];

            //let's get the Server for the station
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

            //if we didn't find the datbase
            if (gSelectorServerStation.GSelectorServerDatabaseID == 0)
            {
                return eventLog;
            }

            //else let's get the log
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);


            //create the header
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorServerStation.GSelectorServerName;
            header.InstanceName = gSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = gSelectorServerStation.GSelectorDatabaseName;
            header.DatabaseGuid = gSelectorServerStation.GSelectorGUID;
            webService.ConnectionHeaderValue = header;

            int year = Functions.GetYear(scheduleDate);
            int month = Functions.GetMonthNumber(scheduleDate);
            int day = Functions.GetDayOfMonth(scheduleDate);

            DateTime startDateTime = new DateTime(year, month, day, 0, 0, 0);
            DateTime endDateTime = new DateTime(year, month, day, 23, 59, 59);


            string writeStartTime = startDateTime.ToString("s");
            string writeEndTime = endDateTime.ToString("s");
            string masterReaderName = "";
            int eventCounter = 0;
            eventLog[eventCounter] = new GSelectorScheduleLog();

            try
            {
                string databaseXML = webService.GetStationSchedule(gSelectorServerStation.GSelectorStationID, 1, writeStartTime, writeEndTime, true, false);

                //Functions.fil
                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element: // The node is an element.                       
                                switch (reader.Name)
                                {
                                    case "Event":
                                       #region
                                        Array.Resize(ref eventLog, eventLog.Length + 1);

                                        eventCounter++;
                                        eventLog[eventCounter] = new GSelectorScheduleLog();
                                        GetStationScheduleEvent(reader, eventLog[eventCounter]);
                                        break;
                                    #endregion
                                    case "ThirdParty":
                                        #region
                                        GetStationScheduleEventInfoThirdParty(reader, eventLog[eventCounter]);
                                        break;
                                        #endregion
                                    case "VoiceTrack":
                                        #region
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (Functions.LowerCase(reader.Name))
                                            {
                                                case "title":
                                                    eventLog[eventCounter].VoiceTrackTitle = CMM.Functions.cmm_cstr(reader.Value);
                                                    eventLog[eventCounter].IsVoiceTrack = true;
                                                    break;
                                                case "id":
                                                    eventLog[eventCounter].VoiceTrackID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("VoiceTrack | " + reader.Name);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                        #endregion
                                    case "ProgramElement":
                                        #region
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {                                                
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("ProgramElement | " + reader.Name);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        break;
                                        #endregion
                                    case "gs_l:Link":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "category":
                                                    eventLog[eventCounter].ProgramElement_Category = CMM.Functions.cmm_cstr(reader.Value); ;

                                                    switch (eventLog[eventCounter].ProgramElement_Category)
                                                    {
                                                        case "MX1":
                                                        case "MX2":
                                                            Console.WriteLine("----#" + eventCounter + " | Time: " + eventLog[eventCounter].ScheduledTime + " | Cat: " + eventLog[eventCounter].ProgramElement_Category);
                                                            break;
                                                    }
                                                    break;                                                         
                                                case "splitBehavior":
                                                    eventLog[eventCounter].ProgramElement_SplitBehavior = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "guid":
                                                    eventLog[eventCounter].ProgramElement_GUID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "stopset":
                                                    eventLog[eventCounter].ProgramElement_StopSet = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "bed":
                                                    eventLog[eventCounter].ProgramElement_Bed = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "internalID":
                                                    eventLog[eventCounter].ProgramElement_InernalID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "categoryGroup":
                                                    eventLog[eventCounter].ProgramElement_CategoryGroup = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "dateAdded":
                                                    eventLog[eventCounter].ProgramElement_DateAdded = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "lastEdited":
                                                    eventLog[eventCounter].ProgramElement_LastEdited = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "startDate":
                                                    eventLog[eventCounter].ProgramElement_StartDate = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "endDate":
                                                    eventLog[eventCounter].ProgramElement_EndDate = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "startTime":
                                                    eventLog[eventCounter].ProgramElement_StartTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "endTime":
                                                    eventLog[eventCounter].ProgramElement_EndTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "live":
                                                    eventLog[eventCounter].ProgramElement_Live = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_l:Link | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Song":
                                        #region
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "categoryGroup":
                                                    eventLog[eventCounter].CategoryGroup = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "category":
                                                    eventLog[eventCounter].Category = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "internalID":
                                                case "dateAdded":
                                                case "startDate":
                                                case "endDate":
                                                case "startTime":
                                                case "endTime":
                                                case "lastEdited":
                                                case "splitBehavior":
                                                case "guid":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Song | " + reader.Name);
                                                    break;
                                            }
                                            #endregion
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Title":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].SongTitle = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "internalID":
                                                    //ignore
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Title | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_a:Artist":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].ArtistName = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "internalID":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_a:Artist | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_pe:ThirdPartyReference":
                                        #region
                                        bool isMediabase = false;
                                        int mediabaseID = 0;

                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    string writeValue = reader.Value;
                                                    mediabaseID = CMM.Functions.cmm_cint(writeValue);
                                                    break;
                                                case "type":
                                                    writeValue = reader.Value;
                                                    if (Functions.LowerCase(writeValue) == "mediabase")
                                                    {
                                                        isMediabase = true;
                                                    }
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_pe:ThirdPartyReference | " + reader.Name);

                                                    break;
                                            }
                                        }

                                        if (isMediabase)
                                        {
                                            eventLog[eventCounter].MediabaseSongID = mediabaseID;

                                        }
                                        break;
                                    #endregion
                                    case "gs_pe:Media":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "ID":
                                                    eventLog[eventCounter].MediaID = CMM.Functions.cmm_cint(reader.Value);
                                                    break;
                                                case "fileName":
                                                case "trimStart":
                                                case "trimEnd":
                                                case "hookStart":
                                                case "hookEnd":
                                                case "intro1":
                                                case "intro2":
                                                case "intro3":
                                                case "opening":
                                                case "ending":
                                                case "totalTime":
                                                case "runtime":
                                                case "mediaExternal":
                                                case "earlyNextToPlay":
                                                case "bpmIn":
                                                case "bpmOut":
                                                case "bpmOverall":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_pe:Media | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        break;
                                    #endregion
                                    case "gs_s:Era":
                                        #region 
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Era = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Era | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        break;
                                        #endregion
                                    case "gs_s:SoundCode":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].SoundCode = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "id":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:SoundCode | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        break;
                                    #endregion
                                    case "gs_s:Genre":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Genre = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "id":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Genre | " + reader.Name);
                                                    break;

                                            }
                                        }
                                        break;
                                       #endregion
                                    case "gs_s:Theme":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Themee = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Theme | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        break;
                                        #endregion
                                    case "gs_s:Content":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                    eventLog[eventCounter].Content = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "id":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Content | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Tempo":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Tempo = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "name":
                                                case "stringValue":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Tempo | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Energy":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Energy = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "name":
                                                case "stringValue":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Energy | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Mood":
                                        #region
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Mood = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "name":
                                                case "stringValue":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry("gs_s:Mood | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_pe:Hour":
                                    case "gs_pe:Monday":
                                    case "gs_pe:Tuesday":
                                    case "gs_pe:Wednesday":
                                    case "gs_pe:Thursday":
                                    case "gs_pe:Friday":
                                    case "gs_pe:Saturday":
                                    case "gs_pe:Sunday":
                                    case "IsExportError":
                                    case "gs_sl:CustomUserDefinedAttrs":
                                    case "gs_sl:AlternateCategories":
                                    case "EventInfo":                                                                    
                                    case "gs_sl:UserDefined":                                    
                                    case "gs_s:Research":                                    
                                    case "gs_a:Participants":
                                    case "gs_a:ArtistCodes":
                                    case "gs_s:SongGroup":
                                    case "gs_s:FilmName":                                    
                                    case "gs_s:SongCodes":
                                    case "gs_s:Participants":
                                        break;
                                    case "gs_s:CompleteWork":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "completeWorkName":
                                                case "isCompleteWork":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_l:Version":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                case "internalID":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Version":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                case "internalID":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:ResearchScore":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "date":
                                                case "value":
                                                case "column":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Vocalist":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                case "id":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_s:Album":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                case "name":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_a:Vocalist":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                case "id":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "TimeMarker":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "systemType":
                                                case "type":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_a:Composers":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "value":
                                                    eventLog[eventCounter].Mood = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "id":
                                                case "name":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "GSSchedule":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "schemaVersion":
                                                case "xmlns:gs_pe":
                                                case "xmlns:gs_sl":
                                                case "xmlns:gs_s":
                                                case "xmlns:gs_l":
                                                case "xmlns:gs_a":
                                                case "xmlns:gs_b":
                                                case "xmlns:gs_n":
                                                case "xmlns:gs_err":
                                                case "xmlns:gs_spot":
                                                case "xmlns:gs_control":
                                                case "xmlns:gs_pol":
                                                case "xmlns:gs_syncpol":
                                                case "xmlns":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "Day":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "scheduledDate":                                                
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "Hour":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "scheduledTime":
                                                case "publicationStatus":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_l:Title":
                                        #region
                                        //part of Program Elemenet
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "name":
                                                case "internalID":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_pe:Changes":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "lastPlayDate":
                                                case "lastPlayTime":
                                                case "lastEditedDateTime":
                                                case "lastStationEditedDateTime":
                                                case "dateActivated":
                                                case "totalPlays":
                                                case "enteredCategory":
                                                case "playsInCategory":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_pe:HourRestriction":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "action":
                                                case "name":                                                
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_spot:SpotBlockStart":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            eventLog[eventCounter].SpotBlock_StartEvent = true;                                            
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                    eventLog[eventCounter].SpotBlock_InternalID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "title":
                                                    eventLog[eventCounter].SpotBlock_Title = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "ID":
                                                    eventLog[eventCounter].SpotBlock_ID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "runtime":
                                                    eventLog[eventCounter].SpotBlock_RunTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "stopset":
                                                    eventLog[eventCounter].SpotBlock_StopSet = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "splitBehavior":
                                                    eventLog[eventCounter].SpotBlock_SplitBehavior = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "mandatory":
                                                    eventLog[eventCounter].SpotBlock_Mandatory = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeStartSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeStartSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeEndSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeEndSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "latestAllowedStart":
                                                    eventLog[eventCounter].SpotBlock_LatestAllowedStart = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_spot:SpotBlockEnd":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            eventLog[eventCounter].SpotBlock_EndEvent = true;
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                    eventLog[eventCounter].SpotBlock_InternalID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "title":
                                                    eventLog[eventCounter].SpotBlock_Title = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "ID":
                                                    eventLog[eventCounter].SpotBlock_ID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "runtime":
                                                    eventLog[eventCounter].SpotBlock_RunTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "stopset":
                                                    eventLog[eventCounter].SpotBlock_StopSet = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "splitBehavior":
                                                    eventLog[eventCounter].SpotBlock_SplitBehavior = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "mandatory":
                                                    eventLog[eventCounter].SpotBlock_Mandatory = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeStartSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeStartSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeEndSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeEndSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "latestAllowedStart":
                                                    eventLog[eventCounter].SpotBlock_LatestAllowedStart = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_spot:LocalBlockEnd":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            eventLog[eventCounter].SpotBlock_LocalEndEvent = true;
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                    eventLog[eventCounter].SpotBlock_InternalID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "title":
                                                    eventLog[eventCounter].SpotBlock_Title = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "ID":
                                                    eventLog[eventCounter].SpotBlock_ID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "runtime":
                                                    eventLog[eventCounter].SpotBlock_RunTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "stopset":
                                                    eventLog[eventCounter].SpotBlock_StopSet = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "splitBehavior":
                                                    eventLog[eventCounter].SpotBlock_SplitBehavior = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "mandatory":
                                                    eventLog[eventCounter].SpotBlock_Mandatory = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeStartSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeStartSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeEndSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeEndSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "latestAllowedStart":
                                                    eventLog[eventCounter].SpotBlock_LatestAllowedStart = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_spot:LocalBlockStart":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            eventLog[eventCounter].SpotBlock_LocalStartEvent = true;
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                    eventLog[eventCounter].SpotBlock_InternalID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "title":
                                                    eventLog[eventCounter].SpotBlock_Title = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "ID":
                                                    eventLog[eventCounter].SpotBlock_ID = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "runtime":
                                                    eventLog[eventCounter].SpotBlock_RunTime = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "stopset":
                                                    eventLog[eventCounter].SpotBlock_StopSet = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "splitBehavior":
                                                    eventLog[eventCounter].SpotBlock_SplitBehavior = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "mandatory":
                                                    eventLog[eventCounter].SpotBlock_Mandatory = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeStartSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeStartSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "airTimeEndSeconds":
                                                    eventLog[eventCounter].SpotBlock_AirTimeEndSeconds = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                case "latestAllowedStart":
                                                    eventLog[eventCounter].SpotBlock_LatestAllowedStart = CMM.Functions.cmm_cstr(reader.Value);
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_sl:Additional":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "publisher":
                                                case "isrc":
                                                case "license":
                                                case "label":
                                                case "recordNumber":
                                                case "promoter":
                                                case "country":
                                                case "association":
                                                case "prefix":
                                                case "suffix":                                                
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                       
                                    case "gs_sl:CustomAttr":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "userDefinedName":
                                                case "attributeID":
                                                case "attributeName":
                                                case "userDefined":
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    case "gs_b:Break":
                                        #region
                                        masterReaderName = reader.Name;
                                        while (reader.MoveToNextAttribute())
                                        {
                                            switch (reader.Name)
                                            {
                                                case "internalID":
                                                case "ID":
                                                case "type":
                                                case "runtime":
                                                case "stopset":
                                                case "media":
                                                case "exactTimeMarkerType":
                                                case "artistBlockCount":
                                                case "minArtistBlockCount":
                                                case "maxArtistBlockCount":
                                                case "lastEdited":
                                                case "backTimed":
                                                case "splitBehavior":
                                                case "guid":
                                                    break;
                                                case "title":
                                                    eventLog[eventCounter].BreakTitle = Functions.UpperCase(reader.Value);

                                                    switch (eventLog[eventCounter].BreakTitle)
                                                    {
                                                        case "MIX 1 START":
                                                        case "MIX 2 START":
                                                        case "END OF MIX":                                                       
                                                            Console.WriteLine("----#" + eventCounter + " | Time: " + eventLog[eventCounter].ScheduledTime + " | Cat: " + eventLog[eventCounter].BreakTitle);
                                                            break;
                                                    }
                                                    break;
                                                default:
                                                    eventLog[eventCounter].AddBadEntry(masterReaderName + " | " + reader.Name);
                                                    break;
                                            }
                                        }
                                        #endregion
                                        break;
                                    default:
                                        string tempValue = CMM.Functions.cmm_cstr(reader.Value);
                                        eventLog[eventCounter].AddBadEntry("MAIN | " + reader.Name);
                                        
                                        break;
                                }

                                break;
                        }
                        #endregion
                    }

                }
            }
            catch
            {

            }


            webService.Dispose();

            //find bad entries
            string listOfBadKeys = "";
            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];

                if (!string.IsNullOrEmpty(eventRecord.BadEntry))
                {
                    if (!string.IsNullOrEmpty(listOfBadKeys))
                    {
                        listOfBadKeys += ",";
                    }
                    listOfBadKeys += eventRecord.BadEntry;
                }
            }

            string dupedListOfBadKeys = Functions.RemoveDuplicates(listOfBadKeys);
            string[] arrayBadKeys = Functions.Split(dupedListOfBadKeys);
            for (int counter=  0; counter < arrayBadKeys.Length; counter++)
            {
                string badKey = Functions.cmm_cstr(arrayBadKeys[counter]);
                if (!string.IsNullOrEmpty(badKey))
                {
                    Console.WriteLine("Bad Key: " + badKey);
                }
            }

            //now loop through and add the song order
            int songOrder = 0;
            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];
                songOrder++;
                eventRecord.SongOrder = songOrder;
            }

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();
            MusicPointLog[] musicPointLogList = MusicPointLog.List();

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter]; ;
                if ((eventRecord.MediabaseSongID == 0) && (!string.IsNullOrEmpty(eventRecord.SongTitle)))
                {
                    //let's try and find from isRC
                    CMM.MusicPointLog musicPointLog = CMM.MusicPointLog.Find(musicPointLogList, eventRecord.MediaID);

                    if (musicPointLog.MediabaseSongID > 0)
                    {
                        eventRecord.MediabaseSongID = musicPointLog.MediabaseSongID;
                    }
                    else
                    {
                        CMM.Song findSong = CMM.Song.FindMatch(eventRecord.ArtistName, eventRecord.SongTitle);
                        eventRecord.MediabaseSongID = findSong.MediabaseSongID;

                        if (eventRecord.MediabaseSongID == 0)
                        {
                            eventRecord.MediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, eventRecord.ArtistName, eventRecord.SongTitle, 0);
                        }
                        else
                        {
                            int overRideMediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, "", "", eventRecord.MediabaseSongID);
                            if (overRideMediabaseSongID > 0)
                            {
                                eventRecord.MediabaseSongID = overRideMediabaseSongID;
                            }
                        }
                    }
                }
            }

            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];

                //compute the HourPart (mostly used for Side By Side Log)
                DateTime dateTime = Functions.cmm_dateTimeNotNullable(eventRecord.ScheduledTime);
                eventRecord.HourPart = dateTime.Hour;
            }


            for (int counter = 0; counter < eventLog.Length; counter++)
            {
                GSelectorScheduleLog eventRecord = eventLog[counter];

                Console.WriteLine("Event Type: #" + counter + " | " + eventRecord.EntryType) ;
                if( (eventRecord.ProgramElement_Category == "MX1") || (eventRecord.ProgramElement_Category == "MX2"))
                {
                    Console.WriteLine("--" + eventRecord.ProgramElement_Category);
                }
                if ((eventRecord.BreakTitle == "END OF MIX") || (eventRecord.ProgramElement_Category == "MIX 1 START") || (eventRecord.ProgramElement_Category == "MIX 2 START"))
                {
                    Console.WriteLine("--" + eventRecord.BreakTitle);
                }
            }
            return eventLog;

        }
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        public static void GetStationScheduleEvent(XmlTextReader reader, GSelectorScheduleLog eventLog)
        {
            while (reader.MoveToNextAttribute()) // Read the attributes.
            {
                #region
                switch (reader.Name)
                {
                    case "entryType":
                        eventLog.EntryType = CMM.Functions.cmm_cstr(reader.Value);                        
                        break;                    
                    case "entryID":
                        eventLog.EntryID = CMM.Functions.cmm_cint(reader.Value);
                        break;
                    case "status":
                        eventLog.Status = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "timing":
                        eventLog.Timing = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "airDate":
                        eventLog.AirDate = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "airTime":
                        eventLog.AirTime = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "cumulativeAirTime":
                        eventLog.CumulativeAirTime = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "duration":
                        eventLog.Duration = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "runtime":
                        eventLog.RunTime = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "skip":
                        eventLog.Skip = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "external":
                        eventLog.External = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "dontCopyPosition":
                        eventLog.DontCopyPosition = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "fixedPosition":
                        eventLog.FixedPosition = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "scheduledTime":
                        eventLog.ScheduledTime = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "startOffset":
                        eventLog.StartOffset = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "editCode":
                        eventLog.EditCode = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "failureCode":
                        eventLog.FailureCode = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "fileName":
                        eventLog.FileName = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "unscheduledCategoryGroup":
                        eventLog.UnscheduledCategoryGroup = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "runtimeOverride":
                        eventLog.RuntimeOverride = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "guid":
                        eventLog.Guid = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "intro1Override":
                        eventLog.Intro1Override = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "intro2Override":
                        eventLog.Intro2Override = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "intro3Override":
                        eventLog.Intro3Override = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "earlyNextToPlayOverride":
                        eventLog.EarlyNextToPlayOverride = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    case "chain":
                        eventLog.Chain = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    default:
                        eventLog.AddBadEntry("EVENT | " + reader.Name);
                        break;
                }
                #endregion
            }
        }
        public static void GetStationScheduleEventInfoThirdParty(XmlTextReader reader, GSelectorScheduleLog eventLog)
        {
            while (reader.MoveToNextAttribute()) // Read the attributes.
            {
                #region
                switch (reader.Name)
                {
                    case "type":
                        eventLog.ThirdPartyType = CMM.Functions.cmm_cstr(reader.Value);
                        break;
                    default:
                        eventLog.AddBadEntry("ThirdParty | " + reader.Name);
                        break;
                }
                #endregion
            }
        }
       
        public static int SongCountByHourly(GSelectorScheduleLog[] scheduleLog, int startHour, int endHour)
        {
            int totalRecords = 0;
            for (int hourlyCounter = startHour; hourlyCounter <= endHour; hourlyCounter++)
            {
                GSelectorScheduleLog[] hourlyAirplayLog = Array.FindAll(scheduleLog, x => x.HourPart == hourlyCounter);
                totalRecords = totalRecords + hourlyAirplayLog.Length;
            }
            return totalRecords;
        }

        /*************************************************************************/

        /*************************************************************************/
        public static void GenerateExcelFile(GSelectorScheduleLog[] eventLog)
        {
            try
            {


                int rowIndex = 0;
                int columnIndex = 0;
               

                string filePath = Globals.TemporaryProcessingPath() + "gselector-test" + Functions.DateTimeStamp() + ".xlsx";

                CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                cmmExcelFile.FreezePane(1, 4); //freeze                  

                /******************************/
                //Header Row
                /******************************/

                columnIndex = 0;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Schedule Order");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Time", "Time");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "Title");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "MBSID");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "AirDate", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "AirTime", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Chain", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "cumulativeAirTime", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "DontCopyPosition", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Duration", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "EarlyNextToPlayOverride", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "EditCode", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "EntryType", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "EventInfoThirdParty", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "External", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "External", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "FailureCode", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "FileName", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "FixePostiion", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "GUID", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "HourPart", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Intro1Override", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Intro2Override", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Intro3Override", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "MediaID", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "RunTime", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "RunTimeOverride", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "ScheduledTime", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Skip", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "StartOffsest", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Status", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Timing", "");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "VoicTrackTitle", "");

                //count how many options/breakouts we want to show we need               
                for (int songCounter = 0; songCounter < eventLog.Length; songCounter++)
                {
                    CMM.GSelectorScheduleLog schedule = eventLog[songCounter];

                    rowIndex++;

                    //rank
                    columnIndex = 0;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, rowIndex);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_time(schedule.ScheduledTime), "time");

                    //title
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.SongTitle);

                    //title
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.ArtistName);


                    //MediabaseSongID
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.MediabaseSongID);


                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.AirDate);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.AirTime);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Chain);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.CumulativeAirTime);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.DontCopyPosition);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Duration);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.EarlyNextToPlayOverride);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.EditCode);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.EntryType);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.EventInfoThirdPartyTypeGS);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.External);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.External);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.FailureCode);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.FileName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.FixedPosition);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Guid);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.HourPart);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Intro1Override);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Intro2Override);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Intro3Override);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.MediaID);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.RunTime);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.RuntimeOverride);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.ScheduledTime);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Skip);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.StartOffset);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Status);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.Timing);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, schedule.VoiceTrackTitle);

                }

                //save the file
                cmmExcelFile.Save();


            }

            catch
            {

            }
        }
        /*************************************************************************/

    }

    public class GSelectorScheduleStatus
    {
        /*************************************************************************/
         public string ScheduleDate = "";
         public string PublicationStatus = "";
        /*************************************************************************/

        /*************************************************************************/
        public GSelectorScheduleStatus() { }
        /*************************************************************************/

        public static string MostRecentScheduleStatusDate(int gSelectorServerDatabaseID)
        {
            GSelectorScheduleStatus[] gSelectorScheduleStatusList = GetStationScheduleStatus(gSelectorServerDatabaseID);

            if (gSelectorScheduleStatusList.Length == 0)
            {
                return "None Available";
            }

            string mostRecentDate = "";

            for (int counter = 0; counter <  gSelectorScheduleStatusList.Length; counter++)
            {
                GSelectorScheduleStatus gSelectorScheduleStatus = gSelectorScheduleStatusList[counter];

                if (gSelectorScheduleStatus.PublicationStatus == "Exported")
                {
                    mostRecentDate = gSelectorScheduleStatus.ScheduleDate;
                    break;
                }
            }

            if (mostRecentDate == "")
            {
                mostRecentDate = "None Available";
            }

            return mostRecentDate;
        }
        public static GSelectorScheduleStatus[] GetStationScheduleStatus(int gSelectorServerDatabaseID)
        {
            //set the log
            GSelectorScheduleStatus[] scheduleStatusLog = new GSelectorScheduleStatus[0];
            int logCounter = -1;

            //let's get the Server for the station
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);

            //if we didn't find the datbase
            if (gSelectorServerStation.GSelectorServerDatabaseID == 0)
            {
                return scheduleStatusLog;
            }

            //else let's get the log
            CMM.CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            CMM.GSelectorCodingWebService.GSImportExportService webService = CMM.GSelectorCoding.GetWebReference(gSelectorServer);

            //create the header
            #region
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorServerStation.GSelectorServerName;
            header.InstanceName = gSelectorServerStation.GSelectorInstanceName;
            header.DatabaseName = gSelectorServerStation.GSelectorDatabaseName;
            header.DatabaseGuid = gSelectorServerStation.GSelectorGUID;
            webService.ConnectionHeaderValue = header;
            #endregion

            //get today's date and make it tomorrow
            #region
            string todaysDate = Functions.Today();
            todaysDate = Functions.DateAdd(todaysDate, "day", -1);
            int year = Functions.GetYear(todaysDate);
            int month = Functions.GetMonthNumber(todaysDate);
            int day = Functions.GetDayOfMonth(todaysDate);
            DateTime endDateTime = new DateTime(year, month, day, 23, 59, 59);

            string startDate = Functions.DateAdd(todaysDate, "month", -6);
            int startYear = Functions.GetYear(startDate);
            int startMonth = Functions.GetMonthNumber(startDate);
            int startDay = Functions.GetDayOfMonth(startDate);
            DateTime startDateTime = new DateTime(startYear, startMonth, startDay, 0, 0, 0);

            string writeStartTime = startDateTime.ToString("s");
            string writeEndTime = endDateTime.ToString("s");
            #endregion

            try
            {
                string databaseXML = webService.GetStationScheduleStatus(gSelectorServerStation.GSelectorStationID, 1, writeStartTime, writeEndTime);

                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element: // The node is an element.                       
                                switch (reader.Name)
                                {
                                    #region                                   
                                    case "Day": //GOOD
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "scheduledDate":
                                                    Array.Resize(ref scheduleStatusLog, scheduleStatusLog.Length + 1);

                                                    logCounter++;
                                                    scheduleStatusLog[logCounter] = new GSelectorScheduleStatus();

                                                    string scheduleDate = reader.Value;
                                                    scheduleDate = Functions.cmm_date(scheduleDate);
                                                    scheduleStatusLog[logCounter].ScheduleDate = scheduleDate;
                                                    break;                                                    
                                            }
                                            #endregion
                                        }
                                        break;
                                    case "Hour":
                                        while (reader.MoveToNextAttribute()) // Read the attributes.
                                        {
                                            #region
                                            switch (reader.Name)
                                            {
                                                case "publicationStatus":
                                                    string publicationStatus = reader.Value;
                                                    scheduleStatusLog[logCounter].PublicationStatus = publicationStatus;
                                                    break;                                               
                                            }
                                            #endregion
                                        }
                                        break;                                  
                                    #endregion                                   
                                }
                                break;
                        }
                        #endregion
                    }

                }
            }
            catch
            {

            }


            webService.Dispose();

            Array.Reverse(scheduleStatusLog);
            return scheduleStatusLog;

        }
    }
}
