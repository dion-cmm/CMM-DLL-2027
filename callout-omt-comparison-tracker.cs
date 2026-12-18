using System;
using System.Data;

namespace CMM
{
    public class CalloutOMTComparisonTracker
    {
        //****************************************************************************************************************
        public int MediabaseSongID = 0;
        public int StationID = 0;
        public int FormatID = 0;
        public bool FilterRecord = false;

        CMM.Song SongInformation = null;
        CMM.Station StationInformation = null;
        Scores[] TestScores = null;
    
        //****************************************************************************************************************

        //****************************************************************************************************************
        public CalloutOMTComparisonTracker() { }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "CalloutOMTComparisonTracker.LoadRecord(" + function + ")";

            try
            {
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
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

        //****************************************************************************************************************
        public static CMMExcel GetReport(int formatID, string startDate, string endDate, string projectTypeList, string stationList)
        {
            //get a list of songs/by station
            CalloutOMTComparisonTracker[] theList = GetSongList(startDate, endDate);
            CMM.Format format = new Format(formatID);
            string[] stationArray = Functions.Split(stationList);
            string[] projectTypeArray = Functions.Split(projectTypeList);

            //now let's see if we want to keep each song
            if (formatID  > 0)
            {
                for (int songCounter = 0; songCounter < theList.Length; songCounter++)
                {
                    CalloutOMTComparisonTracker record = theList[songCounter];
                    record.FilterRecord = false;

                    if (formatID == record.FormatID)
                    {
                        record.FilterRecord = true;
                    }
                }
                theList = Array.FindAll(theList, x => x.FilterRecord == true);
            }
           

            if (!string.IsNullOrEmpty(stationList))                
            {
                
                for (int songCounter = 0; songCounter < theList.Length; songCounter++)
                {
                    CalloutOMTComparisonTracker record = theList[songCounter];
                    record.FilterRecord = false;

                    for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                    {
                        int stationID = Functions.cmm_cint(stationArray[stationCounter]);
                        
                        if (stationID == record.StationID)
                        {
                            record.FilterRecord = true;
                        }
                    }
                    
                }
                theList = Array.FindAll(theList, x => x.FilterRecord == true);
            }
            

            //now let's load the song and score information
            for (int songCounter = 0; songCounter < theList.Length; songCounter++)
            {
                CalloutOMTComparisonTracker record = theList[songCounter];

                //let's get the station information
                record.StationInformation = new CMM.Station(record.StationID);

                //let's get the song information
                int songID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);
                record.SongInformation = new Song(songID);
                record.SongInformation.LoadArtistInformation();

                //let's get the score information
                record.TestScores = Scores.GetScores(formatID, startDate, endDate, record.MediabaseSongID, record.StationID);              

                for (int testCounter = 0; testCounter < record.TestScores.Length; testCounter++)
                {
                    CMM.CalloutOMTComparisonTracker.Scores score = record.TestScores[testCounter];
                    score.FilterRecord = false;

                    for (int projectTypeCounter = 0; projectTypeCounter < projectTypeArray.Length; projectTypeCounter++)
                    {
                        int projectTypeID = Functions.cmm_cint(projectTypeArray[projectTypeCounter]);

                        if (score.ProjectTypeID == projectTypeID)
                        {
                            score.FilterRecord = true;
                        }
                    }
                }
                record.TestScores = Array.FindAll(record.TestScores, x => x.FilterRecord == true);

            }

            int userID = Functions.IntranetUserID();
            Personnel personnel = new Personnel(userID);

            CMM.CMMExcel cmmExcel = CreateExcel(theList, format, personnel);

            CMM.Email email = new Email(Email.INTRANET, 141);
            email.Subject = Functions.cmm_replace(email.Subject, "[FORMAT]", format.FormatName);
            email.Message = Functions.cmm_replace(email.Message, "[FORMAT]", format.FormatName);
            email.AttachmentLocation = cmmExcel.SaveFileName;


            email.To = personnel.Email;
            email.Send();

            return cmmExcel;
        }

        public static Format[] FormatList()
        {
            Format[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "CalloutOMTComparisonTracker.FormatList()";

            try
            {

                data.StoredProcedure = "CalloutOMTComparisonTracker_Process";
                data.AddParam("@Type", "callout-omt-comparission-tracker-format-list");
                dt = data.GetData(true, localFunction);
                theList = new Format[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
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
        public static Station[] StationList()
        {
            Station[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "CalloutOMTComparisonTracker.StationList()";

            try
            {

                data.StoredProcedure = "CalloutOMTComparisonTracker_Process";
                data.AddParam("@Type", "callout-omt-comparission-tracker-station-list");
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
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
        public static CalloutOMTComparisonTracker[] GetSongList(string startDate, string endDate)
        {
            CalloutOMTComparisonTracker[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "CalloutOMTComparisonTracker.GetSongList()";

            try
            {

                data.StoredProcedure = "CalloutOMTComparisonTracker_Process";
                data.AddParam("@Type", "callout-omt-comparission-tracker-get-station-song-list");
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                theList = new CalloutOMTComparisonTracker[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CalloutOMTComparisonTracker();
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
        public static CMM.CMMExcel CreateExcel(CalloutOMTComparisonTracker[] recordList, CMM.Format format, Personnel personnel)
        {
            //setup excel
            string excelFileName = "Callout OMT Comparison Tracker - " + format.FormatName;
            string tabName = "Report";
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, CMM.AdminWebsite.WEBSITE_INTRANET, personnel.PersonnelID);
            cmmExcel.UnfreezePanes();

            cmmExcel.CreateStyle("CMM_HEADER_ALT");
            cmmExcel.CreateStyle("QUINTILE1");
            cmmExcel.CreateStyle("QUINTILE1_BOLD");
            cmmExcel.CreateStyle("QUINTILE2");
            cmmExcel.CreateStyle("QUINTILE2_BOLD");
            cmmExcel.CreateStyle("QUINTILE3");
            cmmExcel.CreateStyle("QUINTILE3_BOLD");
            cmmExcel.CreateStyle("QUINTILE4");
            cmmExcel.CreateStyle("QUINTILE4_BOLD");
            cmmExcel.CreateStyle("QUINTILE5");
            cmmExcel.CreateStyle("QUINTILE5_BOLD");

            int rowIndex = -2;
            for (int recordCounter = 0; recordCounter < recordList.Length; recordCounter++)
            {
                CalloutOMTComparisonTracker record = recordList[recordCounter];

                //create two blank rtows
                rowIndex++;
                rowIndex++;

                int columnIndex = -1;

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Song Title","",200);

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Station");

                //loop through tests to get headers
                for (int scoreCounter = 0; scoreCounter < record.TestScores.Length; scoreCounter++)
                {
                    Scores score = record.TestScores[scoreCounter];
                    string writeHeader = "";
                    switch  (score.ProjectTypeID)
                    {
                        case CMM.Globals.OMT:
                            writeHeader = "OMT\n" + CMM.Functions.cmm_date(score.TestDate);
                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, writeHeader, "", 100, "CMM_HEADER_ALT");
                            break;
                        case CMM.Globals.CALLOUT:
                            writeHeader = "Callout\n" + CMM.Functions.cmm_date(score.TestDate);
                            columnIndex++;
                            cmmExcel.WriteCellHeader(rowIndex, columnIndex, writeHeader, "", 100);
                            break;
                    }

                }

                //reset row and column indexes now write out data
                rowIndex++;
                columnIndex = -1;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID, "MBSID");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongInformation.ArtistName(), "Artist");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongInformation.SongTitle, "SongTitle");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, record.StationInformation.StationName, "Station");

                //now write out the scores
                for (int scoreCounter = 0; scoreCounter < record.TestScores.Length; scoreCounter++)
                {
                    Scores score = record.TestScores[scoreCounter];
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, score.ScoreValue, "number", score.StyleName);
                }

            }            

            cmmExcel.Save();

            return cmmExcel;
        }
        //****************************************************************************************************************

        public class Scores
        {
            //****************************************************************************************************************
            public int ProjectTypeID = 0;
            public int ScoreValue = 0;
            public int ScoreQuintile = 0;
             public string TestDate = "";
            public int ProjectID = 0;
             public string StyleName = "";
            public bool FilterRecord = false;

            //****************************************************************************************************************

            //****************************************************************************************************************
            public Scores() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "CalloutOMTComparisonTracker.Scores.LoadRecord(" + function + ")";

                try
                {
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.ScoreValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreValue", function));
                    this.ScoreQuintile = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreQuintile", function));
                    this.TestDate = DatabaseConnect.DataRowField(row, "TestDate", function);

                    switch (this.ScoreQuintile)
                    {
                        case 1:
                            switch (this.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    this.StyleName = "QUINTILE1";
                                    break;
                                case Globals.OMT:
                                    this.StyleName = "QUINTILE1_BOLD";
                                    break;
                            }
                            break;
                        case 2:
                            switch (this.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    this.StyleName = "QUINTILE2";
                                    break;
                                case Globals.OMT:
                                    this.StyleName = "QUINTILE2_BOLD";
                                    break;
                            }
                            break;
                        case 3:
                            switch (this.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    this.StyleName = "QUINTILE3";
                                    break;
                                case Globals.OMT:
                                    this.StyleName = "QUINTILE3_BOLD";
                                    break;
                            }
                            break;
                        case 4:
                            switch (this.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    this.StyleName = "QUINTILE4";
                                    break;
                                case Globals.OMT:
                                    this.StyleName = "QUINTILE4_BOLD";
                                    break;
                            }
                            break;
                        case 5:
                            switch (this.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    this.StyleName = "QUINTILE5";
                                    break;
                                case Globals.OMT:
                                    this.StyleName = "QUINTILE5_BOLD";
                                    break;
                            }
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
            }
            //****************************************************************************************************************

            public static Scores[] GetScores(int formatID, string startDate, string endDate, int mediabaseSongID, int stationID)
            {
                CalloutOMTComparisonTracker.Scores[] theList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                string localFunction = "CalloutOMTComparisonTracker.Scores.GetScores()";

                try
                {

                    data.StoredProcedure = "CalloutOMTComparisonTracker_Process";
                    data.AddParam("@Type", "callout-omt-comparission-tracker-get-song-test-data");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@MediabaseSongID", mediabaseSongID);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@StartDate", startDate);
                    data.AddParam("@EndDate", endDate);
                    dt = data.GetData(true, localFunction);
                    theList = new CalloutOMTComparisonTracker.Scores[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CalloutOMTComparisonTracker.Scores();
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

        }
    }
}
