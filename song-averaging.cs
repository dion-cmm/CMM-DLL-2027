using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class SongAveraging
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 27;
        /*************************************************************************/

        /*************************************************************************/
        public int MediabaseSongID = 0;
        public int NumTests = 0;
        public int SongYear = 0;
        public string ArtistName = "";
         public string SongTitle = "";
        public string FirstTest = "";
        public double AverageScore = 0;
        public double HighestScore = 0;
         public string RecordLabelName = "";
         public string RecordLabelGroupName = "";
        /*************************************************************************/


        //for processing
        /*************************************************************************/
        public int UserID = 0;
        public int StationID = 0;
        public int ProjectTypeID = 0;
         public string StartDate = "";
         public string EndDate = "";
        public int PageID = 0;
        public bool ShowRecordLabelGroup = false;
        public bool ShowRecordLabel = false;

        /*************************************************************************/

        /*************************************************************************/
        public SongAveraging() { }
        public void LoadRecord(DataRow row, string function)
        {

            try
            {
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.SongYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongYear", function));
                this.NumTests = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTests", function));
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName", function);
                this.SongTitle = DatabaseConnect.DataRowField(row, "SongTitle", function);
                this.FirstTest = Functions.cmm_date(DatabaseConnect.DataRowField(row, "FirstTest", function));
                this.HighestScore = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "HighestScore", function));
                this.AverageScore = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AverageScore", function));
                this.RecordLabelGroupName = DatabaseConnect.DataRowField(row, "RecordLabelGroupName", function);
                this.RecordLabelName = DatabaseConnect.DataRowField(row, "RecordLabelName", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("SongAveraging.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static bool AllowCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(140));
            return allow;
        }
        public static bool AllowOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(141));
            return allow;
        }
        public static bool AllowCustomConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(142));
            return allow;

        }
        public static bool AllowCustomConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(143));
            return allow;
        }
        public static bool AllowConsolidatedCallout()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(144));
            return allow;
        }
        public static bool AllowConsolidatedOMT()
        {
            bool allow = Functions.cmm_cbool(GlobalSettings.GetValue(145));
            return allow;
        }
        /*************************************************************************/


        /*************************************************************************/
        public SongAveraging[] ProcessData()
        {
            SongAveraging[] theList = new SongAveraging[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            string localFunction = "SongAveraging.ProcessData";
            try
            {
                
                data.StoredProcedure = "SongAveraging_Process";
                data.AddParam("@Type", "songaveraging-get-scores-v2");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@StartDate", this.StartDate);
                data.AddParam("@EndDate", this.EndDate);
                data.AddParam("@ProjectTypeID", this.ProjectTypeID);
                dt = data.GetData(true, localFunction);
                theList = new SongAveraging[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SongAveraging();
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
        public static NPG.Song[] BuildNPGSongList(SongAveraging[] songAveragingList)
        {
            NPG.Song[] npgSongList = new NPG.Song[songAveragingList.Length];

            for (int songCounter = 0; songCounter < songAveragingList.Length; songCounter++)
            {
                SongAveraging songAveragingRecord = songAveragingList[songCounter];

                npgSongList[songCounter] = new NPG.Song();
                npgSongList[songCounter].MediabaseSongID = songAveragingRecord.MediabaseSongID;
                npgSongList[songCounter].Year = songAveragingRecord.SongYear;
            }

            npgSongList = NPG.Song.LoadAllSongInformation(npgSongList);
            //load the song information
            return npgSongList;
        }
        public static NPG.Song FindNPGSong(NPG.Song[] npgSongList, int mediabaseSongID)
        {
            NPG.Song npgSong = new NPG.Song();

            for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
            {
                NPG.Song checkNPGSong = npgSongList[songCounter];
                if (checkNPGSong.MediabaseSongID == mediabaseSongID)
                {
                    return checkNPGSong;
                }
            }

            return npgSong;
        }
        /*************************************************************************/


        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongAveraging.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

           
            
            //if they have global access the have access to everything
            if (personnel.GlobalAccess) 
            {
                return true;
            }

          
            if (personnel.SongAveragingAllAccess)
            {
                return true;
            }



            if (personnel.SongAveragingAccess)
            {
                return true;
            }




            return false;
        }
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "SongAveraging.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SongAveraging_Process";
                data.AddParam("@Type", "songaveraging-full-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.SongAveragingAllAccess);

            //return the list
            return filteredStationList;
        }
        #endregion

        public class Excel
        {
            public static string GetFullFileName(int personnelID, string stationName)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SongAveraging.CriticalMassMediaAppID);

                string fullPath = "";
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string excelFileName = "Song_Averaging_" + stationName + "_" + Functions.DateTimeStamp() + ".xlsx";

                    fullPath = folderPath + excelFileName;

                }
                catch
                {
                }

                return fullPath;
            }
            public static FileDownloadLog CreateExcelFile(SongAveraging songAveragingReport)
            {
                //process the data results based on the information for the SongAveraging Report
                SongAveraging[] songAveragingResults = songAveragingReport.ProcessData();

                //put the data into an NPG Song List and color the year
                CMM.NPG.Song[] npgSongList = BuildNPGSongList(songAveragingResults);
                CMM.NPG.SetQuintileByYear(npgSongList, songAveragingReport.StationID);

                CMM.Station cmmStation = new Station(songAveragingReport.StationID);
                CMM.ProjectType projectType = new ProjectType(songAveragingReport.ProjectTypeID);
                CMM.TAAScore[] taaScoreList = CMM.TAAScore.ListByStation(cmmStation.StationID);

                //set up the Excel inforamtion
                string fullFileName = GetFullFileName(songAveragingReport.UserID, cmmStation.StationName);

                CMM.CMMExcel cmmExcel = new CMMExcel(fullFileName, false);

                cmmExcel.SetPage(songAveragingReport.PageID);

                //write out the information fields
                int rowIndex = 0;
                int columnIndex = -1;
                cmmExcel.WriteCellData(rowIndex, 0, cmmStation.StationName);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, projectType.ProjectTypeName);

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, 0, songAveragingReport.StartDate + "-" + songAveragingReport.EndDate);

                //write out the header fields
                #region
                rowIndex++;
                rowIndex++;
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Artist", "Artist");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Title", "Title");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "MBSID", "MBSID");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Year", "Year");

                if (songAveragingReport.ShowRecordLabel)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record\nLabel", "record label");
                }

                if (songAveragingReport.ShowRecordLabelGroup)
                {
                    columnIndex++;
                    cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Record\nLabel\nGroup", "record label");
                }


                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Date Added", "date");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "AVG\nPOP\nScore", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Highest\nPOP\nScore", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "#\nTests\nUsed", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "Most\nRecent\nTAA", "number");

                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "TAA\nDate", "date");
                #endregion


                //write out all the data
                #region
                for (int counter = 0; counter < songAveragingResults.Length; counter++)
                {
                    CMM.SongAveraging record = songAveragingResults[counter];
                    CMM.NPG.Song npgSong = FindNPGSong(npgSongList, record.MediabaseSongID);

                    int averageScore = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.AverageScore));
                    int highestScore = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(record.HighestScore));

                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.ArtistName,"artist");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.SongTitle,"title");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID,"mbsid");

                    columnIndex++;
                    cmmExcel.WriteCellDataSongYear(rowIndex, columnIndex, npgSong.Year,npgSong.YearStyleName);

                    if (songAveragingReport.ShowRecordLabel)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelName);
                    }

                    if (songAveragingReport.ShowRecordLabelGroup)
                    {
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, record.RecordLabelGroupName);
                    }



                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(record.FirstTest),"date");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, averageScore);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, highestScore);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.NumTests,"number");

                    CMM.TAAScore taaScore = CMM.TAAScore.GetScore(taaScoreList, record.MediabaseSongID);
                    columnIndex++;
                    cmmExcel.WriteCellDataTAAScore(rowIndex, columnIndex, taaScore.Score,CMM.Quintile.SetQuintileStyleName(taaScore.TAAQuintile, true));

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(taaScore.ScoreDate),"date");

                }//counter
                #endregion

                //save the excel and return it
                cmmExcel.Save();

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                FileDownloadLog fileDownloadLog = FileDownloadLog.Add(songAveragingReport.UserID); ;
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.SongAveraging.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileInfo.Name);

                return fileDownloadLog;
            }


        }
    }

   
}
