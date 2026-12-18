using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;

namespace CMM
{
    public class SongGenreTempo
    {
        //****************************************************************************************************************
        #region
        private const int MasterTableID = 321;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int SongGenreTempoID = 0;
        public int MediabaseSongID = 0;
        //dion_delete 12.4.26 public int GenreID = 0;
        public int TempoID = 0;
        public int MediabaseFormatID = 0;
        public string DateAdded = null;
        public string AddedBy = "";
        public string DateRemoved = null;
        public string RemovedBy = "";


        //Control GRC
         public string DateOfCodeG = "";
         public string DateOfCodeR = "";
         public string DateOfCodeC = "";
         public string GRC = "";
         public string GRCLastUpdated = "";


        //for processing
        public bool RecordProcessed = false;
        //****************************************************************************************************************

        #endregion



        //**************************************************************************************************************** 
        #region
        public SongGenreTempo()
        {

        }
        public SongGenreTempo(int songGenreTempoID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongGenreTemp()";

            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-information");
                data.AddParam("@SongGenreTempoID", songGenreTempoID);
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
                log.AddNote("songGenreTempoID", songGenreTempoID);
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
        public SongGenreTempo(int mediabaseSongID, int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongGenreTemp(int, int)";

            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-information-by-format");
                data.AddParam("@MediabaseSongID", mediabaseSongID);
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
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
                log.AddNote("mediabaseSongID", mediabaseSongID);
                log.AddNote("mediabaseFormatID", mediabaseFormatID);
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
        //****************************************************************************************************************

        #region

        private void LoadRecord(DataRow row, string function)
        {
            //------------------------------------------------------------------------------------------------------------
            //This is a one stop function that pulls in a data row full of field information and returns 
            //the data
            //------------------------------------------------------------------------------------------------------------

            try
            {
                this.SongGenreTempoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongGenreTempoID", function));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                this.TempoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TempoID", function));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", function));

                this.DateOfCodeG = DatabaseConnect.DataRowField(row, "DateOfCodeG", function);
                this.DateOfCodeR = DatabaseConnect.DataRowField(row, "DateOfCodeR", function);
                this.DateOfCodeC = DatabaseConnect.DataRowField(row, "DateOfCodeC", function);
                this.GRC = DatabaseConnect.DataRowField(row, "GRC", function);
                this.GRCLastUpdated = DatabaseConnect.DataRowField(row, "GRCLastUpdated", function);


                this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded", function));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateRemoved", function));
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("SongGenreTempo.LoadRecord(" +  function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SongGenreTempo.MasterTableID, fieldName, this.SongGenreTempoID, fieldValue, trackChanges);
        }
        public static string Update(int songGenreTempoID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongGenreTempo songGenreTempo = new SongGenreTempo(songGenreTempoID);
            songGenreTempo.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongGenreTempo.Add()";


            if (this.MediabaseSongID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Need a MBSID");
            }

            if (this.MediabaseFormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Need a Format");
            }
            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-add");
                data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SongGenreTempoID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SongGenreTempoID > 0)
            {
                this.Update("TempoID", this.TempoID);

            }
            return CMM.JSON.jsonWrite(true, this.SongGenreTempoID.ToString());

        }

        public string Update()
        {
            this.Update("TempoID", this.TempoID);

            SongGenreTempo checkSongGenreTempo = new SongGenreTempo(this.SongGenreTempoID);

            if (checkSongGenreTempo.GRC != this.GRC)
            {
                this.Update("GRC", this.GRC);
                this.Update("GRCLastUpdated", "getdate()");
            }

            return CMM.JSON.jsonWrite(true, this.SongGenreTempoID.ToString());

        }
         public static string Remove(int songGenreTempoID)
        {
            SongGenreTempo songGenreTempo = new SongGenreTempo(songGenreTempoID);
            return songGenreTempo.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongGenreTempo.Remove()";
            
            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-remove");
                data.AddParam("@SongGenreTempoID", this.SongGenreTempoID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void RemoveUnusedRecords()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SongGenreTempo.RemoveUnusedRecords()";

            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-remove-bad-records");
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
        public static SongGenreTempo[] List(int mediabaseSongID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SongGenreTempo[] theList = null;
            string localFunction = "Genre.List";

            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-list");
                data.AddParam("@mediabaseSongID", mediabaseSongID);
                dt = data.GetData(true, "Genre.List");
                theList = new SongGenreTempo[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new SongGenreTempo();
                    theList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static SongGenreTempo[] ListByMediabaseFormat(int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SongGenreTempo[] theList = null;
            string localFunction = "SongGenreTempo.ListByMediabaseFormat";

            try
            {

                data.StoredProcedure = "SongGenreTempo_Process";
                data.AddParam("@Type", "song-genre-tempo-list-by-format");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                dt = data.GetData(true, localFunction);
                theList = new SongGenreTempo[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new SongGenreTempo();
                    theList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
       
        public static SongGenreTempo[] ListByAirplayDateMediabase(string airplayDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SongGenreTempo[] songGenreList = null;
            string localFunction = "SongGenreTempo.ListByAirplayDate";

            try
            {
                data.StoredProcedure = "Mediabase_Process";
                data.AddParam("@Type", "update-grc-get-list-of-songs-spun-by-date-by-mediabase");
                data.AddParam("@AirplayDate", airplayDate);
                dt = data.GetData(true, localFunction);
                songGenreList = new SongGenreTempo[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songGenreList[rowCounter] = new SongGenreTempo();
                    songGenreList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return songGenreList;
        }
        public static SongGenreTempo FindByMediabaseSongID(SongGenreTempo[] songGenreTempoList, int mediabaseSongID)
        {
            SongGenreTempo songGenreTempo = new SongGenreTempo();

            for (int counter = 0; counter < songGenreTempoList.Length; counter++)
            {
                SongGenreTempo checkSongGenreTempo = songGenreTempoList[counter];
                if (checkSongGenreTempo.MediabaseSongID == mediabaseSongID)
                {
                    return checkSongGenreTempo;
                }                
            }

            return songGenreTempo;
        }
        #endregion


        /******************************************************************************************************/
        /******************************************************************************************************/
        /******************************************************************************************************/
        /******************************************************************************************************/
        public class Upload
        {
            public static string FolderName()
            {
                string path = Globals.TemporaryProcessingPath();
                path += "SongGenre\\";

                return path;
            }
            public static string UploadSongGenre()
            {
                int iUploadedCnt = 0;
                string fullFilenamePath = "";
                string fileName = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string path = FolderName();
                Functions.DirectoryCreate(path);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        fileName = Path.GetFileName(hpf.FileName);
                        fullFilenamePath = path + fileName;

                        Functions.FileRemove(fullFilenamePath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullFilenamePath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullFilenamePath);
                            iUploadedCnt = iUploadedCnt + 1;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (iUploadedCnt > 0)
                {
                    return CMM.JSON.jsonWrite(true, fileName);
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");

                }
            }
            public static CMM.CMMExcel.Columns[] GetColumNew(string fileName, int sheetIndex = 0)
            {
                //get the file name in teh fodler
                string path = FolderName();
                string fullFileName = path += fileName;

                CMM.CMMExcel.Columns[] columnList = null;
                if (!string.IsNullOrEmpty(fullFileName))
                {
                    columnList = CMM.CMMExcel.Columns.GetColumnList(fullFileName, sheetIndex);
                }

                return columnList;
            }
            public static DropDownData[] SheetDropDownList(string fileName)
            {
                string path = FolderName();
                string fullFileName = path += fileName;

                CMM.CMMExcel.Tabs[] workSheetList = CMM.CMMExcel.Tabs.List(fullFileName);

                return CMM.CMMExcel.Tabs.DropDownList(workSheetList);

            }
            public static string UploadSongGenreSheet(string fileName = "", int sheetIndex = -1, int mediabaseColumnIndex = 0, int genreColumnIndex = 0, int mediabaseFormatID = 0)
            {
                //if values don'tc come in from paramters then get them from the form
                #region
                List<string> genreNameList = new List<string>();

                //file name
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = Functions.FormData("FileName");                   
                }
                if (string.IsNullOrEmpty(fileName))
                {
                    return JSON.jsonWrite(false, "No Filename is provided");
                }

                if (sheetIndex == -1)
                {
                    sheetIndex = Functions.FormDataNumber("SheetIndex");
                }
               

                if (mediabaseColumnIndex == 0)
                {
                    mediabaseColumnIndex = Functions.FormDataNumber("MediabaseColumnIndex");
                }
                if (mediabaseColumnIndex == 0)
                {
                    return JSON.jsonWrite(false, "Need to select MBSID Column");

                }

                if (genreColumnIndex == 0)
                {
                    genreColumnIndex = Functions.FormDataNumber("GenreColumnIndex");
                }
                if (genreColumnIndex == 0)
                {
                    return JSON.jsonWrite(false, "Need to select the GENRE Column");

                }

                #endregion


                //get the full fodler path
                #region
                string path = FolderName();
                string fullFileName = path += fileName;
                #endregion

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFileName);
                cmmExcel.SetCurrentWorksheet(sheetIndex);
                
                Genre[] genreList = Genre.List();


                //now decrease the indexes
                mediabaseColumnIndex--;
                genreColumnIndex--;

                //loop through each row
                int totalSongs = 0;
                for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
                {
                    string mediabaseData = cmmExcel.GetCellData( rowIndex, mediabaseColumnIndex);
                    string genreName = Functions.cmm_cstr(cmmExcel.GetCellData(rowIndex, genreColumnIndex));

                    int mediabaseSongID = Functions.cmm_cint(mediabaseData);
                    if ((mediabaseSongID > 0) && (!string.IsNullOrEmpty(genreName)))
                    {
                        //see if we can find the genre
                        Genre findGenre = Genre.Find(genreList, genreName);

                        //if not let's add it
                        if (findGenre.GenreID == 0)
                        {
                            genreNameList.Add(genreName);
                        }

                        if (findGenre.GenreID > 0)
                        {

                            //see if we have one a record for that song for that formatid
                            SongGenreTempo songGenreTempo = new SongGenreTempo(mediabaseSongID, mediabaseFormatID);

                            //new version
                            //4.30.23
                            CMM.Song findSong = CMM.Song.SongByMediabaseSongID(mediabaseSongID);
                            if (findSong.CMMSongID > 0)
                            {
                                findSong.Update("GenreID", findGenre.GenreID);
                            }

                            //if we don't, setup the new one
                            if (songGenreTempo.SongGenreTempoID == 0)
                            {
                                songGenreTempo.MediabaseSongID = mediabaseSongID;
                                songGenreTempo.MediabaseFormatID = mediabaseFormatID;
                                //now let's add/update
                                songGenreTempo.Add();
                            }
                            else
                            {
                                songGenreTempo.Update("GenreID", findGenre.GenreID);
                            }

                            totalSongs++;
                        }
                     
                    }
                }


                //now get the genreUniqList and see if we have records
                genreNameList = genreNameList.Distinct().ToList();
                if (genreNameList.Count > 0)
                {
                    string genreWriteList = "";

                    //loop through all the generes and build a list
                    for (int counter = 0; counter < genreNameList.Count; counter++)
                    {
                        string tempGenreName = genreNameList[counter];

                        if (!string.IsNullOrEmpty(tempGenreName))
                        {
                            if (!string.IsNullOrEmpty(genreWriteList))
                            {
                                genreWriteList += "<br>";
                            }

                            genreWriteList += tempGenreName;
                        }
                    }

                    //now send out the email
                    CMM.Email email = new Email(Email.INTRANET, 182);
                    Personnel personnel = new Personnel(Functions.IntranetUserID());
                    email.To = personnel.Email;
                    email.Message = Functions.cmm_replace(email.Message, "[FILENAME]", fileName);
                    email.Message = Functions.cmm_replace(email.Message, "[GENRE LIST]", genreWriteList);
                    email.Send();
                }


                return JSON.jsonWrite(true, totalSongs + " Song(s) were updated");

            }
        }
    }
}
;