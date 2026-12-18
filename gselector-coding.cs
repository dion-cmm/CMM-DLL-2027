using System;
using System.Data;
using System.Xml;
using System.IO;

using System.Runtime.InteropServices.ComTypes;

namespace CMM
{
    //****************************************************************************************************************       
    //****************************************************************************************************************       
    public class GSelectorCoding
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 142;
        /*************************************************************************/

        //****************************************************************************************************************                     
        public static GSelectorCodingWebService.GSImportExportService GetWebReference(CMM.CMMGSelectorServer cmmGSelectorServer)
        {
            CMM.GSelectorCodingWebService.GSImportExportService webReference = new CMM.GSelectorCodingWebService.GSImportExportService();
            webReference.Url = "http://" + cmmGSelectorServer.GSelectorServerAddress + "/gsimportexportservice/gsimportexportservice.asmx";
            return webReference;
        }
        //****************************************************************************************************************                     

        //****************************************************************************************************************                     
        public static GSelectorDatabase[] GetDatabases(CMM.CMMGSelectorServer cmmGSelectorServer)
        {
            GSelectorDatabase[] databaseList = new GSelectorDatabase[0];

            //get the reference
            CMM.GSelectorCodingWebService.GSImportExportService webService = GetWebReference(cmmGSelectorServer);
            try
            {
                string databaseXML = webService.GetDatabases();


                int databaseCounter = -1;
                using (StringReader stringReader = new StringReader(databaseXML)) 
                using (XmlTextReader reader = new XmlTextReader(stringReader)) 
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            #region
                            case XmlNodeType.Element: // The node is an element.

                                if (reader.Name == "Database")
                                {
                                    Array.Resize(ref databaseList, databaseList.Length + 1);

                                    databaseCounter++;
                                    databaseList[databaseCounter] = new GSelectorDatabase();

                                    while (reader.MoveToNextAttribute())
                                    {
                                        // Read the attributes.
                                        switch (reader.Name)
                                        {
                                            case "Server":
                                                databaseList[databaseCounter].ServerName = reader.Value.ToString();
                                                break;
                                            case "Instance":
                                                databaseList[databaseCounter].InstanceName = reader.Value.ToString();
                                                break;
                                            case "Database":
                                                databaseList[databaseCounter].DatabaseName = reader.Value.ToString();
                                                break;
                                            case "Guid":
                                                databaseList[databaseCounter].GUID = reader.Value.ToString();
                                                break;
                                            case "Desc":
                                                databaseList[databaseCounter].Description = reader.Value.ToString();
                                                break;

                                        }
                                    }
                                }

                                break;
                                #endregion
                        }
                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET);
                email.To = Globals.MASTER_EMAIL;
                email.Subject = "GSelector Coding Error";
                email.Message = "<strong>Error:</<strong> " + ex.Message + "<br><br>";
                email.Message += "<strong>GSelectorServerID: </strong>" + cmmGSelectorServer.GSelectorServerID + "<br>";
                email.Message += "<strong>GSelectorServerAddress: </strong>" + cmmGSelectorServer.GSelectorServerAddress + "<br>";
                email.Message += "<strong>GSelectorServerName: </strong>" + cmmGSelectorServer.GSelectorServerName + "<br>";

                email.Send();
            }

            webService.Dispose();

            return databaseList;
        }
        public static GSelectorStation[] GetStations(CMMGSelectorServer gSelectorServer, CMM.GSelectorDatabase gSelectorDatabase)
        {
            GSelectorStation[] stationList = new GSelectorStation[0];
            CMM.GSelectorCodingWebService.GSImportExportService webService = GetWebReference(gSelectorServer);
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorDatabase.ServerName;
            header.InstanceName = gSelectorDatabase.InstanceName;
            header.DatabaseName = gSelectorDatabase.DatabaseName;
            header.DatabaseGuid = gSelectorDatabase.GUID;

            webService.ConnectionHeaderValue = header;

            try
            {
                string databaseXML = webService.GetStations();

                int stationCounter = -1;
                using (StringReader stringReader = new StringReader(databaseXML)) 
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        #region
                        switch (reader.NodeType)
                        {
                            #region
                            case XmlNodeType.Element: // The node is an element.
                                if (reader.Name == "gs_st:Station")
                                {
                                    Array.Resize(ref stationList, stationList.Length + 1);

                                    stationCounter++;
                                    stationList[stationCounter] = new GSelectorStation();

                                    while (reader.MoveToNextAttribute())
                                    {
                                        // Read the attributes.
                                        switch (Functions.LowerCase(reader.Name))
                                        {
                                            case "internalid":
                                                stationList[stationCounter].GSelectorStationID = Functions.cmm_cint(reader.Value);
                                                break;
                                            case "name":
                                                stationList[stationCounter].Name = reader.Value;
                                                break;
                                            case "islicensed":
                                                stationList[stationCounter].IsLicensed = Functions.cmm_cbool(reader.Value);
                                                break;
                                            case "expirydate":
                                                stationList[stationCounter].ExpiryDate = Functions.cmm_cstr(reader.Value);
                                                break;
                                            case "callletters":
                                                stationList[stationCounter].CallLetters = Functions.cmm_cstr(reader.Value);
                                                break;
                                        }
                                    }
                                }

                                break;
                                #endregion
                        }
                        #endregion
                    }

                }
            }
            catch (Exception ex)

            {
                CMM.Functions.cmm_write("Error: " + ex.Message);
            }

            return stationList;
        }       
        
        public static GSelectorSongs[] GetPolicyByStation(int cmmStationID, bool buildExcel = false)
        {
            CMM.Station cmmStation = new Station(cmmStationID);
            CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

            CMM.GSelectorDatabase gSelectorDatabase = new GSelectorDatabase();
            gSelectorDatabase.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
            gSelectorDatabase.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
            gSelectorDatabase.ServerName = cmmGSelectorServerStation.GSelectorServerName;

            GSelectorSongs[] songList = CMM.GSelectorCoding.GetPolicy(cmmGSelectorServer, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);

            if (buildExcel)
            {
                CreateExcel(cmmStation, songList);
            }

            return songList;
        }
        public static GSelectorSongs[] GetSongListByStationID(int cmmStationID)
        {
            CMM.Station cmmStation = new Station(cmmStationID);
            CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

            CMM.GSelectorDatabase gSelectorDatabase = new GSelectorDatabase();
            gSelectorDatabase.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
            gSelectorDatabase.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
            gSelectorDatabase.ServerName = cmmGSelectorServerStation.GSelectorServerName;

            GSelectorSongs[] songList = CMM.GSelectorCoding.GetSongList(cmmGSelectorServer, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);
            return songList;
        }
        public static GSelectorSongs[] GetSongList(CMMGSelectorServer gSelectorServer, CMM.GSelectorDatabase gSelectorDatabase, int gSelectorStationID)
        {
            GSelectorSongs[] songList = new GSelectorSongs[0];
            int songCounter = -1;
            string writeValue = "";

            CMM.GSelectorCodingWebService.GSImportExportService webService = GetWebReference(gSelectorServer);
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorDatabase.ServerName;
            header.InstanceName = gSelectorDatabase.InstanceName;
            header.DatabaseName = gSelectorDatabase.DatabaseName;
            webService.ConnectionHeaderValue = header;

            try
            {

                string databaseXML = webService.GetStationSongs(gSelectorStationID);
                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        try
                        {
                            #region
                            switch (reader.NodeType)
                            {
                                case XmlNodeType.Element: // The node is an element.                       
                                    switch (reader.Name)
                                    {
                                        #region
                                        case "gs_s:Song":
                                            Array.Resize(ref songList, songList.Length + 1);

                                            songCounter++;
                                            songList[songCounter] = new GSelectorSongs();

                                            while (reader.MoveToNextAttribute()) // Read the attributes.
                                            {
                                                #region
                                                switch (reader.Name)
                                                {
                                                    case "categoryGroup":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].CategoryGroup = writeValue;
                                                        break;
                                                    case "category":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Category = writeValue;
                                                        break;
                                                    case "lastEdited":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].LastEdited = writeValue;
                                                        break;
                                                    case "guid":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].GUID = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Title = writeValue;
                                                        break;
                                                }
                                            }
                                            break;
                                        case "gs_s:Artist":
                                        case "gs_a:Artist":
                                            while (reader.MoveToNextAttribute())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case "name":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Artist = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Era = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].SoundCode = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Genre = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Theme = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Content = writeValue;
                                                        break;
                                                }
                                            }
                                            break;
                                        case "gs_pe:Media":
                                            while (reader.MoveToNextAttribute())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case "ID":
                                                        writeValue = reader.Value;

                                                        int mediaID = Functions.cmm_cint(writeValue);
                                                        if (mediaID == 0)
                                                        {
                                                            int dashLocation = Functions.FindStringLocation(writeValue, "-");
                                                            string newValue = Functions.cmm_left(writeValue, dashLocation);
                                                            mediaID = Functions.cmm_cint(newValue);
                                                        }
                                                        songList[songCounter].MediaID = mediaID;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Tempo = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Energy = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Mood = writeValue;
                                                        break;
                                                }
                                            }
                                            break;
                                        case "gs_pe:ThirdPartyReference":
                                            bool isMediabase = false;
                                            int mediabaseID = 0;

                                            while (reader.MoveToNextAttribute())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case "value":
                                                        writeValue = reader.Value;
                                                        mediabaseID = CMM.Functions.cmm_cint(writeValue);

                                                        if (mediabaseID == 1085649)
                                                        {
                                                            Console.Write("here");
                                                        }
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
                                                songList[songCounter].MediabaseSongID = mediabaseID;
                                            }
                                            break;
                                            #endregion
                                    }
                                    break;
                            }
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            
                        }

                    }

                }
            }
            catch (Exception ex)
            {
              ;
            }

            webService.Dispose();

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();
            CMM.MusicPointLog[] musicPointLogList = CMM.MusicPointLog.List();
            for (int counter = 0; counter < songList.Length; counter++)
            {
                GSelectorSongs song = songList[counter];
                if (song.MediabaseSongID == 0)
                {

                    MusicPointLog musicPointLog = MusicPointLog.Find(musicPointLogList, song.MediaID);

                    if (musicPointLog.MediabaseSongID > 0)
                    {
                        song.MediabaseSongID = musicPointLog.MediabaseSongID;
                    }
                    else
                    {
                        CMM.Song findSong = CMM.Song.FindMatch(song.Artist, song.Title);
                        song.MediabaseSongID = findSong.MediabaseSongID;
                        if (song.MediabaseSongID == 0)
                        {
                            song.MediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, song.Artist, song.Title, 0 );
                        }
                    }
                }
                else
                {
                    int overrideMediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, "", "", 0);
                    if (overrideMediabaseSongID > 0)
                    {
                        song.MediabaseSongID = overrideMediabaseSongID;
                    }
                }

            }

            return songList;

        }
        public static GSelectorSongs[] GetPolicy(CMMGSelectorServer gSelectorServer, CMM.GSelectorDatabase gSelectorDatabase, int gSelectorStationID)
        {
            GSelectorSongs[] songList = new GSelectorSongs[0];
            int songCounter = -1;
            string writeValue = "";

            CMM.GSelectorCodingWebService.GSImportExportService webService = GetWebReference(gSelectorServer);
            CMM.GSelectorCodingWebService.ConnectionHeader header = new CMM.GSelectorCodingWebService.ConnectionHeader();
            header.ServerName = gSelectorDatabase.ServerName;
            header.InstanceName = gSelectorDatabase.InstanceName;
            header.DatabaseName = gSelectorDatabase.DatabaseName;
            webService.ConnectionHeaderValue = header;

            try
            {

                string databaseXML = webService.GetPolicy(gSelectorStationID);
                using (StringReader stringReader = new StringReader(databaseXML))
                using (XmlTextReader reader = new XmlTextReader(stringReader))
                {
                    while (reader.Read())
                    {
                        try
                        {
                            #region
                            switch (reader.NodeType)
                            {
                                case XmlNodeType.Element: // The node is an element.                       
                                    switch (reader.Name)
                                    {
                                        #region
                                        case "gs_s:Song":
                                            Array.Resize(ref songList, songList.Length + 1);

                                            songCounter++;
                                            songList[songCounter] = new GSelectorSongs();

                                            while (reader.MoveToNextAttribute()) // Read the attributes.
                                            {
                                                #region
                                                switch (reader.Name)
                                                {
                                                    case "categoryGroup":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].CategoryGroup = writeValue;
                                                        break;
                                                    case "category":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Category = writeValue;
                                                        break;
                                                    case "lastEdited":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].LastEdited = writeValue;
                                                        break;
                                                    case "guid":
                                                        writeValue = reader.Value;
                                                        songList[songCounter].GUID = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Title = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Artist = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Era = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].SoundCode = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Genre = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Theme = writeValue;
                                                        break;
                                                }
                                            }
                                            break;
                                        case "gs_pe:Media":
                                            while (reader.MoveToNextAttribute())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case "ID":
                                                        writeValue = reader.Value;

                                                        int mediaID = Functions.cmm_cint(writeValue);
                                                        if (mediaID == 0)
                                                        {
                                                            int dashLocation = Functions.FindStringLocation(writeValue, "-");
                                                            string newValue = Functions.cmm_left(writeValue, dashLocation);
                                                            mediaID = Functions.cmm_cint(newValue);
                                                        }
                                                        songList[songCounter].MediaID = mediaID;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Tempo = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Energy = writeValue;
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
                                                        writeValue = reader.Value;
                                                        songList[songCounter].Mood = writeValue;
                                                        break;
                                                }
                                            }
                                            break;
                                        case "gs_pe:ThirdPartyReference":
                                            bool isMediabase = false;
                                            int mediabaseID = 0;

                                            while (reader.MoveToNextAttribute())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case "value":
                                                        writeValue = reader.Value;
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
                                                songList[songCounter].MediabaseSongID = mediabaseID;
                                            }
                                            break;
                                            #endregion
                                    }
                                    break;
                            }
                            #endregion
                        }
                        catch (Exception ex)
                        {
                          
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            webService.Dispose();

            SongsAlternateName[] songsAlternateNameList = SongsAlternateName.List();
            CMM.MusicPointLog[] musicPointLogList = CMM.MusicPointLog.List();
            for (int counter = 0; counter < songList.Length; counter++)
            {
                GSelectorSongs song = songList[counter];
                if (song.MediabaseSongID == 0)
                {

                    MusicPointLog musicPointLog = MusicPointLog.Find(musicPointLogList, song.MediaID);

                    if (musicPointLog.MediabaseSongID > 0)
                    {
                        song.MediabaseSongID = musicPointLog.MediabaseSongID;
                    }
                    else
                    {
                        CMM.Song findSong = CMM.Song.FindMatch(song.Artist, song.Title);
                        song.MediabaseSongID = findSong.MediabaseSongID;
                        if (song.MediabaseSongID == 0)
                        {
                         //   song.MediabaseSongID = SongsAlternateName.FindSong(songsAlternateNameList, song.Artist, song.Title);
                        }
                    }
                }
            }

            return songList;

        }
        //****************************************************************************************************************                     

        //****************************************************************************************************************    

       
        //****************************************************************************************************************    
        public static void MarkLogsToBePulledPastCertainDate()
        {
            //8.9.25 - this will check to see if there are any databases that haven't been pulled in X amount of days
            int numDays = Functions.cmm_cint(GlobalSettings.GetValue(434));

            //if we don't wnant to do this then move on
            if (numDays < 0)
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GSelectorCoding.MarkLogsToBePulledPastCertainDate()";

            try
            {
                data.StoredProcedure = "GSelectorStationServer_Process";
                data.AddParam("@Type", "gselector-server-station-mark-to-pull-logs");
                data.AddParam("@NumDays", numDays);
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


        //****************************************************************************************************************    
        public static void CheckIfProcessStopped()
        {
            //this will check if the process stalled.
            //if so then start back up 

            //get the date
            GlobalSettings globalSettingLastUpdate = new GlobalSettings(231);
            string lastUpdatedDate = globalSettingLastUpdate.GlobalSettingValue;
            string dateTimeNow = DateTime.Now.ToString();

            //if it's blank there is nothing to do
            if (string.IsNullOrEmpty(lastUpdatedDate))
            {
                return;
            }

            //see if the time is in the past
            int minuteDifference = Functions.cmm_dateDiff(dateTimeNow, lastUpdatedDate, "min");

            //if >30 minutes then in the past so run
            if (minuteDifference > 30)
            {
                //go ahead and re-start the process
                ProcessAllServers();
            }
        }
        public static void ProcessAllServers()
        {
            string todaysDate = Functions.Today();
            int numServers = 0;

            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(GSelectorCoding.CriticalMassMediaApplicationID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }
            #endregion

            //Update the Global Settings
            GlobalSettings.Update(231, "GlobalSettingValue", "getdate()"); //start the process and track the date

            //process the event logs - 10.3.22
            GSelectorCoding.Event.ProcessLogs();

            //mark any outdated logs - 8.9.25
            MarkLogsToBePulledPastCertainDate();

            //get list of cmm servers ip addresss on the intranet
            CMM.CMMGSelectorServer[] cmmGSelectorServerList = CMM.CMMGSelectorServer.List();

            //loop through the servers
            for (int counter = 0; counter < cmmGSelectorServerList.Length; counter++)
            {
                CMM.CMMGSelectorServer cmmGSelectorServer = cmmGSelectorServerList[counter];

                cmmProcessingApp.CurrentProcessingMessage = "Processing Server: " + counter + " of " + cmmGSelectorServerList.Length;
                cmmProcessingApp.UpdateProcessingLog();

                //get the date the server was last updated
                //if it wasnt' today then we need to process
                string serverLastProcessedDate = Functions.cmm_date(cmmGSelectorServer.LastUpdatedDate);
                int dateDiff = -1;

                if (!string.IsNullOrEmpty(serverLastProcessedDate))
                {
                    dateDiff = Functions.cmm_dateDiff(serverLastProcessedDate, todaysDate, "d");
                }
                
                if (dateDiff != 0)
                {
                    ProcessDatabasesOnServer(cmmGSelectorServer);
                    numServers++;
                }
            }

            //now run the stored procedure to clean up
            CMM.SongStationGSelectorSettting.CleanUpOldRecords();

            //finish the application
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed: Processed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            //Update the Global Settings to lank showing that it is complete
            GlobalSettings.Update(231, "GlobalSettingValue", ""); //Date

            //If at least one server was processed, then send an email
            if (numServers > 0)
            {

                SendProcessingEmail();
            }

            //ujpdate the category counts 11.15.24
            CMM.SongCategory.UpdateSongCategoryCounts();

        }
        public static void SendProcessingEmail()
        {
            CMM.CMMGSelectorServerStation[] badDatabaseList = CMM.CMMGSelectorServerStation.ListOfBadDatabases();
            CMM.CMMGSelectorServerStation[] badPrimaryDatabaseList = CMM.CMMGSelectorServerStation.ListOfBadPrimaryDatabases();
            CMM.Station[] duplicateStationList = CMM.CMMGSelectorServerStation.ListOfDuplicateStationDatabases();
            CMM.GSelectorCoding.Event[] badEventLogList = CMM.GSelectorCoding.Event.ListOfBadEntries();
            CMM.CMMGSelectorServerStation[] badPastDueList = CMM.CMMGSelectorServerStation.ListOfBadPastLogPullDates();

            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 333);
            email.EmailRequestID = 215;

            string finalMessage = "";
            string newDatabaseList = CMM.CMMGSelectorServerStation.NewAddedList(); //added this on 3.30.21
            finalMessage += "<br>" + newDatabaseList;
            finalMessage += "<hr>";

            //if we have some bad databgases
            if (badDatabaseList.Length > 0)
            {
                finalMessage += "<strong>Bad Databases</strong> (" + badDatabaseList.Length + ")<br>";
                for (int counter = 0; counter < badDatabaseList.Length; counter++)
                {
                    CMMGSelectorServerStation serverStation = badDatabaseList[counter];   
                    string writeStation = serverStation.GSelectorServerDatabaseID + " - " + serverStation.GetFullName() + "<br>";
                    finalMessage += writeStation;
                }
                finalMessage += "<hr>";
            }

            //if we have some bad primary databgases
            if (badPrimaryDatabaseList.Length > 0)
            {
                finalMessage += "<strong>Bad Primary Databases</strong> (" + badPrimaryDatabaseList.Length + ")<br>";
                for (int counter = 0; counter < badPrimaryDatabaseList.Length; counter++)
                {
                    CMMGSelectorServerStation serverStation = badPrimaryDatabaseList[counter];
                    string writeStation = serverStation.GSelectorServerDatabaseID + " - " + serverStation.GetFullName() + "<br>";
                    finalMessage += writeStation;
                }
                finalMessage += "<hr>";
            }

            //if we have some duplicate database
            if (duplicateStationList.Length > 0)
            {
                finalMessage += "<strong>Duplicate Station Databases</strong> (" + duplicateStationList.Length + ")<br>";
                for (int counter = 0; counter < duplicateStationList.Length; counter++)
                {
                    CMM.Station cmmStation = duplicateStationList[counter];
                    CMM.Market cmmMarket = new Market(cmmStation.MarketID);
                    finalMessage += cmmStation.StationName + " | " + cmmMarket.MarketName + "<br>";
                }
                finalMessage += "<hr>";
            }

            //if we have some bad Event Log Entries
            if (duplicateStationList.Length > 0)
            {
                finalMessage += "<strong>Bad Event Log Entries</strong> (" + badEventLogList.Length + ")<br>";
                for (int counter = 0; counter < badEventLogList.Length; counter++)
                {
                    CMM.GSelectorCoding.Event eventLog = badEventLogList[counter];
                    finalMessage += eventLog.GSelectorServerAddress + " | " + eventLog.Database + " | " + eventLog.StationID + " | " + eventLog.StationName + "<br>";

                }
                finalMessage += "<hr>";
            }

            //if we have some bad Event Log Entries
            CMM.Station[] badLinkedStations = CMM.CMMGSelectorServerStation.ListOfBadLinkStations();
            if (badLinkedStations.Length > 0)
            {
                finalMessage += "<hr><strong>Bad Linked Stations/Databases</strong> (" + badLinkedStations.Length + ")<br>";
                for (int counter = 0; counter < badLinkedStations.Length; counter++)
                {
                    CMM.Station station = badLinkedStations[counter];
                    finalMessage += station.Link() + "<br>";

                }
                finalMessage += "<hr>";
            }

            //if we have some that haven't been pulled down in a long tim
            if (badPastDueList.Length > 0)
            {
                finalMessage += "<strong>Past Due Logs</strong> (" + badPastDueList.Length + ")<br>";
                for (int counter = 0; counter < badPastDueList.Length; counter++)
                {
                    CMM.CMMGSelectorServerStation record = badPastDueList[counter];
                    finalMessage += record.GSelectorStationName + " (" + record.GSelectorServerDatabaseID + ") | Last Pulled: " + Functions.cmm_date(record.MostRecentLogDate) + "<br>";

                }
                finalMessage += "<hr>";
            }

            email.Message = Functions.cmm_replace(email.Message, "[DETAILS]", finalMessage);
            email.Send();
        
        }
        public static void ProcessServer(int gSelectorServerID, bool overrideProcess =false)
        {
            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(gSelectorServerID);
            if (!string.IsNullOrEmpty(cmmGSelectorServer.GSelectorServerAddress))
            {
                ProcessDatabasesOnServer(cmmGSelectorServer, overrideProcess);
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static void ProcessDatabasesOnServer(CMM.CMMGSelectorServer cmmGSelectorServer, bool overrideProcess = false)
        {
            bool serverSuccess = true;

            if (string.IsNullOrEmpty(cmmGSelectorServer.GSelectorServerAddress))
            {
                return;
            }


            //mark all the databases as false
            MarkAllDatabaseFoundToFalse(cmmGSelectorServer.GSelectorServerID);

            //get list of databases (actual gselector) on that gsselector server and loop through the databases
            CMM.GSelectorDatabase[] databaseList = CMM.GSelectorCoding.GetDatabases(cmmGSelectorServer);
            for (int databaseCounter = 0; databaseCounter < databaseList.Length; databaseCounter++)
            {
                CMM.GSelectorDatabase gSelectorDatabase = databaseList[databaseCounter];
                bool processSuccessful = ProcessStationsOnServer(cmmGSelectorServer, gSelectorDatabase, overrideProcess);
                if (!processSuccessful)
                {
                    serverSuccess = false;
                }
            }

            //now let's get a list of all the stations again, and check one more time if they need to be processed
            CMM.CMMGSelectorServerStation[] gSelectorServerDatabaseList = CMM.CMMGSelectorServerStation.List(cmmGSelectorServer.GSelectorServerID);
            for (int counter = 0; counter < gSelectorServerDatabaseList.Length; counter++)
            {
                CMM.CMMGSelectorServerStation station = gSelectorServerDatabaseList[counter];

                //only ones not found
                if ((!station.DatabaseFound) && (station.PrimaryDatabase))
                {
                    CMM.GSelectorCoding.ProcessStation(station.GSelectorServerDatabaseID);
                    
                }
            }
            if (serverSuccess)
            {
                cmmGSelectorServer.Update("LastUpdatedDate", "getdate()");
            }

        }
        public static void ProcessDatabase(int gSelectorServerDatabaseID, bool overrideProcess = false)
        {
            CMM.CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);
            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(gSelectorServerStation.GSelectorServerID);
            ProcessDatabasesOnServer(cmmGSelectorServer, overrideProcess);
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static bool ProcessStationsOnServer(CMM.CMMGSelectorServer cmmGSelectorServer, CMM.GSelectorDatabase gSelectorDatabase, bool overrideProcess = false)
        {
            //get list of stations int that gselector webservice database
            CMM.GSelectorStation[] gSelectorStationList = CMM.GSelectorCoding.GetStations(cmmGSelectorServer, gSelectorDatabase);

            //get today's date
            string todaysDate = Functions.Today();

            //
            bool serverFullySuccessful = true;

            //loop through the GSelector Station List
            for (int stationCounter = 0; stationCounter < gSelectorStationList.Length; stationCounter++)
            {
                CMM.GSelectorStation gSelectorStation = gSelectorStationList[stationCounter];

                bool processServerStation = false;

                
                //check to see if it database already exists in the intranet
                CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmGSelectorServer.GSelectorServerID, gSelectorDatabase.DatabaseName, gSelectorStation.Name, gSelectorStation.CallLetters, gSelectorDatabase.GUID);

                //if it doesn't exists add it, but we won't process it
                if (cmmGSelectorServerStation.GSelectorServerDatabaseID == 0)
                {
                    cmmGSelectorServerStation.GSelectorServerID = cmmGSelectorServer.GSelectorServerID;
                    cmmGSelectorServerStation.GSelectorDatabaseName = gSelectorDatabase.DatabaseName;
                    cmmGSelectorServerStation.Add();
                    cmmGSelectorServerStation.Update("GSelectorStationName", gSelectorStation.Name);
                    cmmGSelectorServerStation.Update("GSelectorCallLetters", gSelectorStation.CallLetters);
                    cmmGSelectorServerStation.Update("GSelectorGUID", gSelectorDatabase.GUID);
                    cmmGSelectorServerStation.Update("GSelectorStationID", gSelectorStation.GSelectorStationID);
                    cmmGSelectorServerStation.Update("GSelectorInstanceName", gSelectorDatabase.InstanceName);
                    cmmGSelectorServerStation.Update("GSelectorServerName", gSelectorDatabase.ServerName);

                    processServerStation = false;
                }
                else
                {
                    //update any new values if they've changed, but not the STATION ID
                    #region
                    if (cmmGSelectorServerStation.GSelectorStationName != gSelectorStation.Name)
                    {
                        cmmGSelectorServerStation.Update("GSelectorStationName", gSelectorStation.Name);
                    }

                    if (cmmGSelectorServerStation.GSelectorCallLetters != gSelectorStation.CallLetters)
                    {
                        cmmGSelectorServerStation.Update("GSelectorCallLetters", gSelectorStation.CallLetters);
                    }

                    if (cmmGSelectorServerStation.GSelectorGUID != gSelectorDatabase.GUID)
                    {
                        cmmGSelectorServerStation.Update("GSelectorGUID", gSelectorDatabase.GUID);
                    }

                    if (cmmGSelectorServerStation.GSelectorInstanceName != gSelectorDatabase.InstanceName)
                    {
                        cmmGSelectorServerStation.Update("GSelectorInstanceName", gSelectorDatabase.InstanceName);
                    }

                    if (cmmGSelectorServerStation.GSelectorServerName != gSelectorDatabase.ServerName)
                    {
                        cmmGSelectorServerStation.Update("GSelectorServerName", gSelectorDatabase.ServerName);
                    }


                    if (cmmGSelectorServerStation.GSelectorStationID != gSelectorStation.GSelectorStationID)
                    {
                        cmmGSelectorServerStation.Update("GSelectorStationID", gSelectorStation.GSelectorStationID);
                    }
                    #endregion

                    //if pull new log, then also process server station
                    if (cmmGSelectorServerStation.PullNewLog)
                    {
                        processServerStation = true;
                    }
                }

                //if override - then tag it
                if (overrideProcess)
                {
                    cmmGSelectorServerStation.PullNewLog = true;
                }
                
                //update that we at least found this station
                cmmGSelectorServerStation.Update("DatabaseFound", 1);

                //if we want to override or pull new log
                if (cmmGSelectorServerStation.PullNewLog)
                {
                    processServerStation = true;
                }

                //only process if it's a primary database and it's not set to process
                //11.10.22
                if ((cmmGSelectorServerStation.PrimaryDatabase) && (!processServerStation))
                {
                    //if it hasn't been processed in over a week, then lets to it.
                    //11.10.22
                    if (string.IsNullOrEmpty(cmmGSelectorServerStation.DateLastUpdated))
                    {
                        processServerStation = true;
                    }
                    else
                    {
                        int dateDiff = Functions.cmm_dateDiff(todaysDate, cmmGSelectorServerStation.DateLastUpdated, "d");
                        if (dateDiff >= 7)
                        {
                            processServerStation = true;
                        }
                    }                    
                }

                //if we decided we want to process the server
                if (processServerStation)
                {
                    //update settings of the cmmGSelectorServerStation
                    #region                   
                    cmmGSelectorServerStation.Update("GSelectorStationID", gSelectorStation.GSelectorStationID);
                    cmmGSelectorServerStation.Update("GSelectorInstanceName", gSelectorDatabase.InstanceName);
                    cmmGSelectorServerStation.Update("GSelectorServerName", gSelectorDatabase.ServerName);
                    cmmGSelectorServerStation.Update("GSelectorGUID", gSelectorDatabase.GUID);
                    #endregion

                    //get a list of the songs for that station
                    ProcessStation(cmmGSelectorServerStation.GSelectorServerDatabaseID);

                }

                //update the global settings log, to show we are here
                GlobalSettings.Update(231, "GlobalSettingValue", "getdate()", false);

            }

            return serverFullySuccessful;
        }

        public static void ProcessStation(int gSelectorServerDatabaseID)
        {
            if (gSelectorServerDatabaseID > 0)
            {
                CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);
                CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

                CMM.GSelectorDatabase gSelectorDatabase = new GSelectorDatabase();
                gSelectorDatabase.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
                gSelectorDatabase.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
                gSelectorDatabase.ServerName = cmmGSelectorServerStation.GSelectorServerName;

                bool processSuccessfull = ProcessSongList(cmmGSelectorServer, cmmGSelectorServerStation, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);

                //if there were no errors processing the song list
                //then update some information
                if (processSuccessfull)
                {
                    //get a list of the most recent log date, if available
                    //and update the record
                    string mostRecentScheduleLogDate = CMM.GSelectorScheduleStatus.MostRecentScheduleStatusDate(cmmGSelectorServerStation.GSelectorServerDatabaseID);
                    mostRecentScheduleLogDate = Functions.cmm_date(mostRecentScheduleLogDate);
                    cmmGSelectorServerStation.Update("MostRecentScheduleLogDate", mostRecentScheduleLogDate);

                    //update the server station for it's last update
                    cmmGSelectorServerStation.Update("DateLastUpdated", "getdate()");

                    //6.30.25
                    string mostRecentLogDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(cmmGSelectorServerStation.GSelectorServerDatabaseID);
                    cmmGSelectorServerStation.Update("MostRecentLogDate", mostRecentLogDate);
                }

            }
        }
        public static void ProcessStationTest(int stationID)
        {
            CMM.Station cmmStation = new Station(stationID);
            CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

            CMM.GSelectorDatabase gSelectorDatabase = new GSelectorDatabase();
            gSelectorDatabase.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
            gSelectorDatabase.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
            gSelectorDatabase.ServerName = cmmGSelectorServerStation.GSelectorServerName;

                        CMM.GSelectorCoding.GetSongList(cmmGSelectorServer, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);
        }
        /************************************************************************************************/

        
        /************************************************************************************************/
        public static bool ProcessSongList(CMM.CMMGSelectorServer cmmGSelectorServer, CMM.CMMGSelectorServerStation cmmGSelectorServerStation, CMM.GSelectorDatabase gSelectorDatabase, int gSelectorStationID)
        {
            string todaysDate = CMM.Functions.Today();
            string mondaysDate = Functions.cmm_mondaysDate(todaysDate);
            string yesterdayDate = Functions.DateAdd(todaysDate, "d", -1);

            bool stationProcessSuccess = true;

            //get the song list from the GSelector Server
            CMM.GSelectorSongs[] serverSongList = CMM.GSelectorCoding.GetSongList(cmmGSelectorServer, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);
           
            //only continue if list has songs
            if (serverSongList.Length > 0)
            {
               
                //get list  of categoreis to ignoe
               SongCategory[] validCategories = SongCategory.List();

                for (int counter = 0; counter < serverSongList.Length; counter++)
                {
                    CMM.GSelectorSongs gselectorSong = serverSongList[counter];
                    gselectorSong.Category = Functions.UpperCase(gselectorSong.Category);
                    gselectorSong.ValidRecord = false;

                    for (int categoryCounter = 0; categoryCounter < validCategories.Length; categoryCounter++)
                    {
                        SongCategory songCategory = validCategories[categoryCounter];
                        songCategory.SongCategoryName = Functions.UpperCase(songCategory.SongCategoryName);

                        if (!gselectorSong.ValidRecord)
                        {
                            if ((songCategory.SongCategoryName == gselectorSong.Category))
                            {
                                gselectorSong.ValidRecord = true;
                            }
                        }
                    }
                }

                serverSongList = Array.FindAll(serverSongList, x => x.ValidRecord);
                

                int totalServerSongs = serverSongList.Length;

                //get current list
                SongStationGSelectorSettting[] currentList = SongStationGSelectorSettting.ListMostRecentByStationDatabase(cmmGSelectorServerStation.GSelectorServerDatabaseID);
                currentList = SongStationGSelectorSettting.SetValidStatus(currentList, false);

                //get a list of all the mapping recordes
                MusicPointLog[] musicPointLogList = MusicPointLog.List();


                //loop through each song currently in the system
                //now loop through Server List of songs
                for (int serverSongCounter = 0; serverSongCounter < serverSongList.Length; serverSongCounter++)
                {
                    CMM.GSelectorSongs serverSong = serverSongList[serverSongCounter];
                    serverSong.ValidRecord = false;

                    for (int currentCounter = 0; currentCounter < currentList.Length; currentCounter++)
                    {
                        //get quick access to record
                        SongStationGSelectorSettting currentRecord = currentList[currentCounter];

                        //check to see if there are any changes
                        if ((currentRecord.GSelectorGUID == serverSong.GUID) && (!string.IsNullOrEmpty(serverSong.GUID)))
                        {
                            if (currentRecord.GSelectorCategory != serverSong.Category)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorTempo != serverSong.Tempo)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorEra != serverSong.Era)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorMood != serverSong.Mood)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorEnergy != serverSong.Energy)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorSoundCode != serverSong.SoundCode)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSelectorGenre != serverSong.Genre)
                            {
                                currentRecord.RecordChange = true;
                            }
                            if (currentRecord.GSselectorContent != serverSong.Content)
                            {
                                currentRecord.RecordChange = true;
                            }


                            //if the record change then the record is no longer valid                       
                            if (currentRecord.RecordChange)
                            {
                                currentRecord.ValidRecord = false;
                            }
                            else
                            {
                                //no changtes, record is still good (no chnage needed)
                                currentRecord.ValidRecord = true;

                                //and there for the server song is good
                                serverSong.ValidRecord = true;
                            }

                            break;
                        }
                    }
                }

              
                //remove any songs that were valid
                #region
                currentList = Array.FindAll(currentList, x => x.ValidRecord == false);
                
                //loop through the non valid songs and update the EndDate
                for (int currentCounter = 0; currentCounter < currentList.Length; currentCounter++)
                {
                    SongStationGSelectorSettting currentRecord = currentList[currentCounter];

                    //update the current record to say the log date has changed
                    //and no longer most recent record
                    currentRecord.Update("GSelectorLogEndDate", yesterdayDate);
                    currentRecord.Update("MostRecentRecord", false);
                }
                #endregion


                //remove any server songs that wer valid and lets add the new ones
                #region
                serverSongList = Array.FindAll(serverSongList, x => x.ValidRecord == false);
                
                //loop through the non valid songs and update the EndDate
                for (int songCounter = 0; songCounter < serverSongList.Length; songCounter++)
                {
                    CMM.GSelectorSongs serverSong = serverSongList[songCounter];

                    if (serverSong.MediabaseSongID == 0)
                    {
                        MusicPointLog findMusicPointLog = MusicPointLog.Find(musicPointLogList, serverSong.MediaID);
                        if (findMusicPointLog.MediabaseSongID > 0)
                        {
                            serverSong.MediabaseSongID = findMusicPointLog.MediabaseSongID;
                        }
                    }

                    CMM.SongStationGSelectorSettting addSetting = new SongStationGSelectorSettting();
                    addSetting.MediabaseSongID = serverSong.MediabaseSongID;
                    addSetting.GSelectorCategory = serverSong.Category;
                    addSetting.GSelectorTempo = serverSong.Tempo;
                    addSetting.GSelectorEnergy = serverSong.Energy;
                    addSetting.GSelectorMood = serverSong.Mood;
                    addSetting.GSelectorSoundCode = serverSong.SoundCode;
                    addSetting.GSelectorGenre = serverSong.Genre;
                    addSetting.SongTitle = serverSong.Title;
                    addSetting.ArtistName = serverSong.Artist;
                    addSetting.MusicPointID = serverSong.MediaID;
                    addSetting.GSelectorServerDatabaseID = cmmGSelectorServerStation.GSelectorServerDatabaseID;
                    addSetting.GSelectorTheme = serverSong.Theme;
                    addSetting.GSelectorEra = serverSong.Era;
                    addSetting.GSelectorMondayDate = mondaysDate;
                    addSetting.GSelectorLogDate = todaysDate;
                    addSetting.GSelectorGUID = serverSong.GUID;
                    addSetting.GSselectorContent = serverSong.Content;
                    addSetting.Add();

                    //if we don't get an ID, we havea  problem
                    if (addSetting.SongStationGSelectorSettingID == 0)
                    {
                        stationProcessSuccess = false;
                        break;
                    }
                }
                #endregion


                //only if the station was successfule
                if (stationProcessSuccess)
                {
                    //let's update some tracking variables for the server, station, etc
                    cmmGSelectorServerStation.Update("PullNewLog", 0);
                    cmmGSelectorServerStation.Update("NumSongAdded", totalServerSongs);
                    cmmGSelectorServerStation.Update("DateLastUpdated", "getdate()");
                    cmmGSelectorServerStation.Update("DatabaseFound", true);
                }
            }
           
            return stationProcessSuccess;
        }
        /************************************************************************************************/

        //****************************************************************************************************************                     
        public static void MarkAllDatabaseFoundToFalse(int gSelectorServerID)

        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GSelectorServer.Add()";

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-unmark-all-database-found-by-server");
                data.AddParam("@GSelectorServerID", gSelectorServerID);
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
        //****************************************************************************************************************                     

        //****************************************************************************************************************
        public static void CreateExcel(CMM.Station cmmStation, CMM.GSelectorSongs[] songList)
        {
            
            //setup excel
            string excelFileName = "GSelector Coding Report - " + cmmStation.StationName  + Functions.DateTimeStamp();
            string tabName = "Coding Log";
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, CMM.AdminWebsite.WEBSITE_INTRANET, 36353);
            cmmExcel.WriteCellHeader(0, "Category", "", 75);
            cmmExcel.WriteCellHeader(1, "Title", "title");
            cmmExcel.WriteCellHeader(2, "Artist", "artist");
            cmmExcel.WriteCellHeader(3, "Tempo", "", 60);
            cmmExcel.WriteCellHeader(4, "Energy", "", 60);
            cmmExcel.WriteCellHeader(5, "Mood", "", 60);
            cmmExcel.WriteCellHeader(6, "Sound Code", "", 200);
            cmmExcel.WriteCellHeader(7, "Genre", "", 125);
            cmmExcel.WriteCellHeader(8, "MBSID", "mbsid");
            cmmExcel.WriteCellHeader(9, "MediaID", "number", 80);

            int rowIndex = 0;

            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                CMM.GSelectorSongs record = songList[songCounter];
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
                    //artistName = record.ArtistName;
                    //songTitle = record.SongTitle;
                }

                rowIndex++;

                cmmExcel.WriteCellData(rowIndex, 0, record.Category);
                cmmExcel.CellAlignment(rowIndex, 0, "center");
                cmmExcel.WriteCellData(rowIndex, 1, songTitle);
                cmmExcel.WriteCellData(rowIndex, 2, artistName);
                cmmExcel.WriteCellData(rowIndex, 3, record.Tempo);
                cmmExcel.CellAlignment(rowIndex, 0, "center");
                
                cmmExcel.WriteCellData(rowIndex, 4, record.Energy,"number");
                cmmExcel.CellAlignment(rowIndex, 4, "center");
                
                cmmExcel.WriteCellData(rowIndex, 5, record.Mood, "number");
                cmmExcel.CellAlignment(rowIndex, 5, "center");
                
                cmmExcel.WriteCellData(rowIndex, 6, record.SoundCode, "number");
                cmmExcel.CellAlignment(rowIndex, 6, "center");

                cmmExcel.WriteCellData(rowIndex, 7, record.Genre, "number");
                cmmExcel.CellAlignment(rowIndex, 7, "center");

                cmmExcel.WriteCellData(rowIndex, 8, record.MediabaseSongID);
                cmmExcel.WriteCellData(rowIndex, 9, record.MediaID);
            }

            cmmExcel.Save();

            

            return;
        }
        public static void CreateExcelByStation(int gSelectorServerDatabaseID, bool includeNonMediabaseSongs)
        {
            CMM.CMMGSelectorServerStation cmmSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);
            CMM.SongStationGSelectorSettting[] songList = CMM.SongStationGSelectorSettting.ListMostRecentByStationDatabase(gSelectorServerDatabaseID);
            int personnelID = CMM.Functions.IntranetUserID();

            if (!includeNonMediabaseSongs)
            {
                songList = Array.FindAll(songList, x => x.MediabaseSongID > 0);

            }
            //setup excel
            string excelFileName = "GSelector Coding Report - " + cmmSelectorServerStation.GSelectorDatabaseName + " " + cmmSelectorServerStation.GSelectorStationName + "_" + Functions.DateTimeStamp();
            string tabName = "Coding Log";
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, CMM.AdminWebsite.WEBSITE_INTRANET, personnelID);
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
            cmmExcel.WriteCellHeader(10, "Last\nUpdate", "date");
            cmmExcel.WriteCellHeader(11, "Link\nMBSID", "", 200);

            int rowIndex = 0;

            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                SongStationGSelectorSettting record = songList[songCounter];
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
                cmmExcel.WriteCellData(rowIndex, 10, CMM.Functions.cmm_date(record.DateAdded));

                if (record.MediabaseSongID == 0)
                {
                    string hyperLink = "http://intranet.criticalmassmedia.com/music-point/music-point-index.aspx?MusicPointID=" + record.MusicPointID;
                    cmmExcel.WriteCellDataHyperLink(rowIndex, 11, hyperLink, "Map Song");
                }

            }

            cmmExcel.Save();

            CMM.Personnel personnel = new Personnel(personnelID);
            CMM.Email email = new Email(Email.INTRANET, 140);
            email.From = personnel.Email;
            email.To = personnel.Email;
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", cmmSelectorServerStation.GSelectorStationName);
            email.Message = Functions.cmm_replace(email.Message, "[STATION]", cmmSelectorServerStation.GSelectorStationName);


            email.AttachmentLocation = cmmExcel.SaveFileName;
            email.Send();


            return;
        }
        //****************************************************************************************************************                  


        public static void DionTest()
        {
            int stationID = 9422;
            string todaysDate = Functions.Today();
            string yesterdayDate = Functions.DateAdd(todaysDate, "d", -1);
            string mondaysDate = Functions.cmm_mondaysDate(todaysDate);

            //get a list of all the mapping recordes
       //     MusicPointLog[] musicPointLogList = MusicPointLog.List();

            CMM.Station cmmStation = new Station(stationID);
            CMM.CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation(cmmStation.GSelectorServerDatabaseID);

            CMM.CMMGSelectorServer cmmGSelectorServer = new CMMGSelectorServer(cmmGSelectorServerStation.GSelectorServerID);

            CMM.GSelectorDatabase gSelectorDatabase = new GSelectorDatabase();
            gSelectorDatabase.DatabaseName = cmmGSelectorServerStation.GSelectorDatabaseName;
            gSelectorDatabase.InstanceName = cmmGSelectorServerStation.GSelectorInstanceName;
            gSelectorDatabase.ServerName = cmmGSelectorServerStation.GSelectorServerName;

            CMM.GSelectorSongs[] serverSongList = CMM.GSelectorCoding.GetSongList(cmmGSelectorServer, gSelectorDatabase, cmmGSelectorServerStation.GSelectorStationID);

            //remove any songs that have V
            serverSongList = Array.FindAll(serverSongList, x => x.Category != "V");

        }
        public class Event
        {

            public string Source = "";
            public string DateEdited = "";
            public string Host = "";
            public string GSelectorServerAddress = "";
            public string Database = "";
            public string DatabaseName = "";
            public string Type = "";
            public int StationID = 0;
            public string StationName = "";
            public string CallLetters = "";
            public string Hour = "";
            public string EntryType = "";
            public string GUID = "";
            public string EventOperation = "";
            public string Location = "";
            public string Reference = "";
            public string Status = "";

            public Event()
            {

            }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "GSelectorServerDatabase.LoadRecord(" + function + ")";
                try
                {
                    this.Source = DatabaseConnect.DataRowField(row, "Source", localFunction);
                    this.DateEdited = DatabaseConnect.DataRowField(row, "DateEdited", localFunction);
                    this.Host = DatabaseConnect.DataRowField(row, "Host", localFunction);
                    this.GSelectorServerAddress = DatabaseConnect.DataRowField(row, "GSelectorServerAddress", localFunction);
                    this.Database = DatabaseConnect.DataRowField(row, "Database", localFunction);
                    this.DatabaseName = DatabaseConnect.DataRowField(row, "DatabaseName", localFunction);
                    this.Type = DatabaseConnect.DataRowField(row, "Type", localFunction);
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.CallLetters = DatabaseConnect.DataRowField(row, "CallLetters", localFunction);
                    this.Hour = DatabaseConnect.DataRowField(row, "Hour", localFunction);
                    this.EntryType = DatabaseConnect.DataRowField(row, "EntryType", localFunction);
                    this.GUID = DatabaseConnect.DataRowField(row, "GUID", localFunction);
                    this.EventOperation = DatabaseConnect.DataRowField(row, "EventOperation", localFunction);
                    this.Location = DatabaseConnect.DataRowField(row, "Location", localFunction);
                    this.Reference = DatabaseConnect.DataRowField(row, "Reference", localFunction);
                    this.Status = DatabaseConnect.DataRowField(row, "Status", localFunction);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "GSelectorCoding.Event.Add()";

                try
                {
                    data.StoredProcedure = "GSelectorServerEventLog_Process";
                    data.AddParam("@Type", "gselector-server-event-log-add");
                    data.AddParam("@Source", this.Source);
                    data.AddParam("@DateEdited", this.DateEdited);
                    data.AddParam("@Host", this.Host);
                    data.AddParam("@Server", this.GSelectorServerAddress);
                    data.AddParam("@GSelectorDatabase", this.Database);
                    data.AddParam("@GSelectorDatabaseName", this.DatabaseName);
                    data.AddParam("@EventType", this.Type);
                    data.AddParam("@GSelectorStationID", this.StationID);
                    data.AddParam("@StationName", this.StationName);
                    data.AddParam("@CallLetters", this.CallLetters);
                    data.AddParam("@Hour", this.Hour);
                    data.AddParam("@EntryType", this.EntryType);
                    data.AddParam("@GUID", this.GUID);
                    data.AddParam("@EventOperation", this.EventOperation);
                    data.AddParam("@Location", this.Location);
                    data.AddParam("@Reference", this.Reference);
                    data.AddParam("@Status", this.Status);
                    data.NewID(true);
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

            public void ProcessEvent()
            {
                switch (this.Type)
                {
                    case "Hour":
                    case "Link":
                    case "Event":
                    case "Packet":
                    case "Clock":
                    case "Break":
                    case "Daypart":
                    case "HourRestriction":
                    case "":
                        return;
                }

                this.Add();


            }

            public static void ProcessLogs()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "GSelectorCoding.Event.ProcessLogs()";

                try
                {
                    data.StoredProcedure = "GSelectorServerEventLog_Process";
                    data.AddParam("@Type", "gselector-server-event-log-process-logs");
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

            public static GSelectorCoding.Event[] ListOfBadEntries()
            {
                string localFunction = "GSelectorCoding.Event.ListOfBadEntries";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                GSelectorCoding.Event[] theList = new GSelectorCoding.Event[0];
                int counter = 0;
                try
                {
                    data.StoredProcedure = "GSelectorServer_Process";
                    data.AddParam("@Type", "gselector-server-event-log-bad-logs");
                    dt = data.GetData(true, localFunction);
                    theList = new GSelectorCoding.Event[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new GSelectorCoding.Event();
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
                    data.Dispose();
                }

                return theList;
            }

            public static void CleanUp(int numDays)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "GSelectorCoding.Event.CleanUp()";

                try
                {
                    data.StoredProcedure = "GSelectorServerEventLog_Process";
                    data.AddParam("@Type", "gselector-server-event-clean-up");
                    data.AddParam("@NumDays", numDays);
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

        public class NoCategoryReport
        {
            public int MediabaseSongID = 0;
            public string MediabaseStationName = "";
            public string ArtistName = "";
            public string SongTitle = "";
            public int TotalSpins = 0;
            public int MediabaseStationID = 0;


            public NoCategoryReport() { }


            public void LoadRecord(DataRow row)
            {

                try
                {

                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID"));
                    this.MediabaseStationName = DatabaseConnect.DataRowField(row, "MediabaseStationName");
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle");
                    this.TotalSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSpins"));
                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID"));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static NoCategoryReport[] List(int mediabaseStationID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NoCategoryReport[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "GSelectorServer_Process";
                    data.AddParam("@Type", "gselector-server-songs-with-no-category");
                    data.AddParam("@MediabaseStationID",mediabaseStationID);
                    dt = data.GetData(true, "NoCategoryReport.List");
                    theList = new NoCategoryReport[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new NoCategoryReport();
                        theList[counter].LoadRecord(row);
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("NoCategoryReport.List", Functions.WebsiteRootLocation());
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

            public static void CreateNoCategoryReport(int mediabaseStationID = 0, int personnelID = 0)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(229); //dion - 
                int rowIndex = 0;
                int columnIndex = 0;
                string fullFilePath = "";

                if (personnelID == 0)
                {
                    return;
                }
                NoCategoryReport[] theList = List(mediabaseStationID);

                try
                {
                    //get the download type

                    //get the initial path
                    fullFilePath = Globals.TemporaryProcessingPath();

                    //make sure the path is available
                    fullFilePath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(fullFilePath);

                    fullFilePath += "GSelector_NoCategory_Report_" + Functions.DateTimeStamp() + ".xlsx";

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.FreezeHeader();

                    string endDate = Functions.Yesterday();
                    string startDate = Functions.DateAdd(endDate, "d", -14);


                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Spins To\nDate", "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Spins\n" + Functions.cmm_date(startDate) + "-" + Functions.cmm_date(endDate), "number");

                    #endregion


                    /********************************************************************************/
                    /* get the spins based on the  */
                    /********************************************************************************/
                    CMM.Song.SpinsToDate[] spinList = null;

                    int currentMediabaseStationID = 0;

                    //count how many options/breakouts we want to show we need               
                    for (int reportCounter = 0; reportCounter < theList.Length; reportCounter++)
                    {
                        CMM.GSelectorCoding.NoCategoryReport record = theList[reportCounter];
                        if (record.MediabaseStationID != currentMediabaseStationID)
                        {
                            spinList = CMM.Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(record.MediabaseStationID, startDate, endDate);
                        }
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID, "number");

                        //station
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseStationName, "station");

                        //artist
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.ArtistName, "artist");

                        //title
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.SongTitle, "title");

                        //spins to Date
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.TotalSpins, "center");

                        Song.SpinsToDate spintoDate = Song.SpinsToDate.FindRecord(spinList, record.MediabaseSongID);
                        int spinCounts = spintoDate.ComputeAllDay();

                        //# spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, spinCounts, "center");


                        currentMediabaseStationID = record.MediabaseStationID;
                    }

                    //save the file
                    cmmExcelFile.Save();

                    
                    Personnel personnel = new Personnel(personnelID);

                    CMM.Email cmmEmail = new Email(Email.INTRANET, 246);
                    cmmEmail.To = personnel.Email;
                    cmmEmail.AttachmentLocation = fullFilePath;
                    cmmEmail.Send();
                }

                catch
                {

                }

            }
        }


        
    }

    //****************************************************************************************************************       
    //****************************************************************************************************************       
    

    
}
