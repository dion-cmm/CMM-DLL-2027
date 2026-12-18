using System;
using System.Data;

namespace CMM
{
    public class NationalMusic : Format
    {
        public int NumStations = 0;
        public bool ShowRecord = true;

        public class DemoGroup
        {
            public string BreakoutName = "";
         //   public int NationalMusicAgeSetupID = 0;
            public string DemoGroupName = "";
            public int BreakoutID = 0;


            public void LoadChild(DataRow row)
            {

                try
                {                   
                    this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName");
                    this.DemoGroupName = DatabaseConnect.DataRowField(row, "DemoGroup");
                 //   this.NationalMusicAgeSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "National_Music_Age_Setup_ID"));
                    this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }

        public class ResultData
        {
            public int ResultID = 0;
            public int CMMSongID = 0;
            public string DemoGroup = "";
            public string BreakoutName = "";
            public string SongTitle = "";
            public string ArtistName = "";
            public int Unfamiliar = 0;
            public int Tired_Of = 0;
            public int Negative = 0;
            public int Neutral = 0;
            public int Positive = 0;
            public int Favorite = 0;
            public int NetPositive = 0;
            public string MediabaseSongCode = "";
            public int MediabaseSongID = 0;
            public int NumStations = 0;

            public void LoadRecord(DataRow row, string function)
            {

                try
                {
                    this.ResultID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResultID", function));
                    this.CMMSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMSongID", function));
                    this.DemoGroup = DatabaseConnect.DataRowField(row, "DemoGroup", function);
                    this.BreakoutName = DatabaseConnect.DataRowField(row, "BreakoutName", function);
                    this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                    this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                    this.Unfamiliar = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Unfamiliar", function));
                    this.Tired_Of = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Tired_Of", function));
                    this.Negative = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Negative", function));
                    this.Neutral = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Neutral", function));
                    this.Positive = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Positive", function));
                    this.Favorite = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Favorite", function));
                    this.NetPositive = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NetPositive", function));
                    this.MediabaseSongCode = DatabaseConnect.DataRowField(row, "MediabaseSongCode", function);
                    this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                    this.NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStations", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }


        }
        public string Link()
        {
            return CMM.Links.NationalMusic(this.FormatID, this.FormatName);
        }
        public static NationalMusic[] GetList(bool showAll)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NationalMusic[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-format-list");
                dt = data.GetData(true, "Market.StationList");
                theList = new NationalMusic[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new NationalMusic();
                    theList[counter].LoadRecord(row);
                    theList[counter].NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStations"));

                    if (!showAll)
                    {
                        if (theList[counter].NumStations == 0)
                        {
                            theList[counter].ShowRecord = false;
                        }
                    }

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
        public static Station[] StationList(int formatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-station-list");
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, "NationalMusic.StationList");
                theList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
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
        public static bool HasBreakout(int stationID, int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int testBreakoutID = 0;

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-has-breakout");
                data.AddParam("@StationID", stationID);
                data.AddParam("@BreakoutID", breakoutID);
                dt = data.GetData(true, "NationalMusic.HasBreakout");
               
                foreach (DataRow row in dt.Rows)
                {
                    testBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TestBreakoutID"));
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

            if (testBreakoutID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public static DemoGroup[] DemoList(int formatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            DemoGroup[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-demogroup-list");
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, "NationalMusic.DemoList");
                theList = new DemoGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new DemoGroup();
                    theList[counter].LoadChild(row);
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
        public static string AddStation(int formatID, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((formatID == 0) | (stationID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a station and format");
            }

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-station-add");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string RemoveStation(int formatID, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((formatID == 0) | (stationID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a station and format");
            }

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-station-remove");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string AddDemo(int formatID, int breakoutID, string demoGroupName)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((formatID == 0) | (breakoutID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a breakout and format");
            }

            if (string.IsNullOrEmpty(demoGroupName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a group name");

            }
            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-demogroup-add");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@BreakoutID", breakoutID);
                data.AddParam("@DemoGroup", demoGroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string RemoveDemo(int formatID, int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((formatID == 0) | (breakoutID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a breakout and format");
            }

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-demogroup-remove");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@BreakoutID", breakoutID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string RemoveNationalMusic(int formatID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((formatID == 0))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a format");
            }

            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-remove");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static Format[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            Format[] theList = null;
            int counter = 0;
            string localFunction = "NationalMusic.AffectedByStation";
            try
            {
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@type", "nationalmusic-affected-by-station");
                data.AddParam("@StationID", stationID);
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
                dt.Dispose();
            }

            return theList;
        }
        public static string ProcessData(string startDate, string endDate, string formatIDs)
        {
            string[] formatList = null;


            if (string.IsNullOrEmpty(startDate))
            {
               startDate = Functions.cmm_date(Functions.FormData("StartDate"));
            }
            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.cmm_date(Functions.FormData("EndDate"));
            }
            if (string.IsNullOrEmpty(formatIDs))
            {
                formatList = Functions.Split(Functions.FormData("FormatID"));

            }
            else
            {
                formatList = Functions.Split(formatIDs);
            }

            try

                {
                    //convert to Monday's Date
                    startDate = Functions.cmm_mondaysDate(startDate);
                    endDate = Functions.cmm_mondaysDate(endDate);

                    for (int counter = 0; counter < formatList.Length; counter++)
                    {
                        int formatID = Functions.cmm_cint(formatList[counter]);
                        CMM.Format format = new Format(formatID);
                        JSONMessage processMessage = ProcessData(formatID, startDate, endDate);
                        if (!processMessage.success)
                        {
                            return JSON.jsonWrite(false, "Format: " + format.FormatName + " | Error: " + processMessage.message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    return JSON.jsonWrite(false, ex.Message);
                }

           
            return JSON.jsonWrite(true, "Files have been processed and uploaded via FTP");
        }

        public static JSONMessage ProcessData(int formatID, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = new DataTable();
            ResultData[] resultList = new ResultData[0];
            Format format = new Format(formatID);
            int counter = 0;
           
            //This will process the data and store it in a 
            try
            {
                
                data.StoredProcedure = "NationalMusic_Process";
                data.AddParam("@Type", "nationalmusic-process-results");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@MinClients", format.NationalMusicMinStations);

                dt = data.GetData(true, "NationalMusic.ProcessData");
                resultList = new ResultData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    resultList[counter] = new ResultData();
                    resultList[counter].LoadRecord(row, "NationalMusic.ProcessData");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("NationalMusic.ProcessData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }


            //now let's export the data
            try
            {
              

                string exportPath = Globals.NationalMusicOutputPath();
                exportPath += Functions.GetYear(Functions.Today()) + "\\";
                Functions.DirectoryCreate(exportPath);

              


                string folderName = Functions.cmm_leadingZeros(Functions.GetMonthNumber(endDate),2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(endDate),2);
                exportPath += folderName + "\\";
                Functions.DirectoryCreate(exportPath);

            

                string fileName = "";

                if (string.IsNullOrEmpty(format.MediabaseFormatName))
                {
                    fileName = format.FormatName + folderName + ".txt";
                }
                else
                {
                    fileName = format.MediabaseFormatName + folderName + ".txt";
                }

               
                CMM.CMM_CSVFile writeFile = new CMM.CMM_CSVFile();
                writeFile.Initialize(fileName, exportPath);
              
                for (int rowCounter = 0; rowCounter < resultList.Length; rowCounter++)
                {
                    ResultData record = resultList[rowCounter];

                    string writeLine = "";

                    //make sure artist is only 20 characters and then write to the line
                    record.ArtistName = Functions.cmm_left(record.ArtistName, 20);
                    writeLine = Functions.cmm_trailingSpaces(record.ArtistName, 20);

                    record.SongTitle = Functions.cmm_left(record.SongTitle, 30);
                    writeLine += Functions.cmm_trailingSpaces(record.SongTitle, 30);

                    writeLine += Functions.cmm_trailingSpaces(record.DemoGroup, 3);
                   
                    writeLine += Functions.cmm_trailingSpaces(record.Unfamiliar, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.Tired_Of, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.Negative, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.Neutral, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.Positive, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.Favorite, 5);
                    writeLine += Functions.cmm_trailingSpaces(record.MediabaseSongCode, 9);

                    writeLine += Functions.cmm_trailingSpaces(record.MediabaseSongID, 15);

                    writeFile.AppendNoQuotes(writeLine,true);
                }

                JSONMessage uploadMessage = FTP(writeFile);
                if (!uploadMessage.success)
                {

                    return uploadMessage;
                }
                
            }
            catch (Exception ex)
            {
                Log log = new Log("NationalMusic.ProcessData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                

            }
            finally
            {

            }

            JSONMessage returnMessage = new JSONMessage();
            returnMessage.success = true;
            returnMessage.message = "success";
            return returnMessage;

        }
       
        public static JSONMessage FTP(CMM_CSVFile csvFile)
        {
            GlobalSettings ftpSite = new GlobalSettings(17);
            GlobalSettings ftpLogin = new GlobalSettings(18);
            GlobalSettings ftpPassword = new GlobalSettings(19);

        JSONMessage uploadMessage = Functions.FTP(ftpSite.GlobalSettingValue, csvFile.FileName, csvFile.FullPath, ftpLogin.GlobalSettingValue, ftpPassword.GlobalSettingValue);
            return uploadMessage;
        }
    }
}
