using CMM.TallyService;
using System;
using System.Data;
using static CMM.Reports;
using static CMM.Reports.JimProjectStatusReport;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class Genre
    {

        #region
        private const int MasterTableID = 318;

        public int GenreID = 0;
        public int GenreBroadID = 0;
        public string GenreName = "";
        //dion_delete public int MoveToGenreID = 0;
        public int NumMonthsMove = 0;
        public bool IsContempary = false;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public int NumSongs = 0;
      
        //for filtering
        public bool ValidRecord = false;
        public int ShowOrder = 999;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public Genre(int genreID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "Genre(int)";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-information");
                data.AddParam("@GenreID", genreID);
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
                log.AddNote("genreID", genreID);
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
        public Genre()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID", function));
                this.GenreBroadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreBroadID", function));
                this.NumMonthsMove = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumMonthsMove", function));
                //dion_delet this.MoveToGenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MoveToGenreID", function));
                this.IsContempary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsContempary", function));
                //    this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", function));
                this.GenreName = DatabaseConnect.DataRowField(row, "GenreName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("Genre.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Genre.MasterTableID, fieldName, this.GenreID, fieldValue, trackChanges);
        }
        public static string Update(int genreID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Genre genre = new Genre(genreID);
            genre.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Genre.Add()";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-add");
                data.AddParam("@GenreName", this.GenreName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.GenreID = data.NewID(true);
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

            if (this.GenreID > 0)
            {
             //delte   this.Update("MediabaseFormatID", this.MediabaseFormatID);

            }
            return CMM.JSON.jsonWrite(true, this.GenreID.ToString());

        }
        public static string Remove(int genreID)
        {
            Genre genre = new Genre(genreID);
            return genre.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Genre.Remove()";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-remove");
                data.AddParam("@GenreID", this.GenreID);
                data.AddParam("@UserName", Functions.CurrentUser());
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

        public static void Merge(int fromGenreID, int toGenreID)
        {

            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Genre.Merge()";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-merge");
                data.AddParam("@FromGenreID", fromGenreID);
                data.AddParam("@GenreID", toGenreID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return;
            }
            finally
            {
                data.Dispose();
            }

            Genre.Remove(fromGenreID);
        }

        public static void UpdateGenreMove()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Genre.UpdateGenreMove()";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-update-aging-songs-genre");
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        #endregion
        #region
        public static DropDownData[] DropDownList(Genre[] genreList = null, string headerRow = "")
        {

            if (genreList == null)
            {
                genreList = Genre.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (genreList != null)
            {
                dropDownList = new CMM.DropDownData[genreList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Genre --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < genreList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = genreList[counter].GenreID.ToString();
                    dropDownList[recordCounter].DropDownDescription = genreList[counter].GenreName;
                }
            }



            return dropDownList;
        }


        public static Genre[] SetValidRecord(CMM.Genre[] genreList, bool validRecord = false)
        {
            for (int counter = 0; counter < genreList.Length; counter++)
            {
                CMM.Genre genre = genreList[counter];
                genre.ValidRecord = false;
                genre.ShowOrder = -1;

            }

            return genreList;

        }
        public static Genre[] DION_DELETECombineList(Genre[] masterGenreList, Genre[] newGenreList)
        {
            CMM.Genre[] completeGenreList = CMM.Genre.List();
            completeGenreList = Genre.SetValidRecord(completeGenreList, false);

            if (masterGenreList == null)
            {
                masterGenreList = newGenreList;
            }

            for (int counter = 0; counter < completeGenreList.Length; counter++)
            {
                CMM.Genre completeGenre = completeGenreList[counter];

                for (int masterCounter = 0; masterCounter < masterGenreList.Length; masterCounter++)
                {
                    CMM.Genre masterGenre = masterGenreList[masterCounter];
                    if (completeGenre.GenreID == masterGenre.GenreID)
                    {
                        completeGenre.ValidRecord = true;
                    }
                }
            }

            for (int counter = 0; counter < completeGenreList.Length; counter++)
            {
                CMM.Genre completeGenre = completeGenreList[counter];

                for (int newCounter = 0; newCounter < newGenreList.Length; newCounter++)
                {
                    CMM.Genre newGenre = newGenreList[newCounter];
                    if (completeGenre.GenreID == newGenre.GenreID)
                    {
                        completeGenre.ValidRecord = true;
                    }
                }
            }

            completeGenreList = Array.FindAll(completeGenreList, x => x.ValidRecord == true);


            return completeGenreList;
        }
        public static Genre[] CombineList1(Genre[] masterGenreList, Genre addGenre, int showOrder)
        {          
            for (int counter = 0; counter < masterGenreList.Length; counter++)
            {
                CMM.Genre completeGenre = masterGenreList[counter];

                if (completeGenre.GenreID == addGenre.GenreID)
                {
                    completeGenre.ValidRecord = true;

                    if (completeGenre.ShowOrder < 0)
                    {
                        completeGenre.ShowOrder = showOrder;
                    }
                }
            }



            return masterGenreList;
        }
        public static DropDownData[] FormatDropDownList(GenreFormat[] genreFormatList, string headerRow = "")
        {
           
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (genreFormatList != null)
            {
                dropDownList = new CMM.DropDownData[genreFormatList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Genre --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < genreFormatList.Length; counter++)
                {
                    CMM.GenreFormat genreFormat = genreFormatList[counter];
                    CMM.Genre genre = new Genre(genreFormat.GenreID);

                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = genre.GenreID.ToString();
                    dropDownList[recordCounter].DropDownDescription = genre.GenreName;
                }
            }



            return dropDownList;
        }
        public static DropDownData[] DropDown(string headerRow = "")
        {
            Genre[] genreList = Genre.List();
            return DropDownList(genreList, headerRow);
        }
       
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Genre(this.GenreID, caption);
            }
            else
            {
                return CMM.Links.Genre(this.GenreID);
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
                fieldID = AdminField.GetFieldID(CMM.Genre.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GenreID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static Genre[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Genre[] genreList = null;
            string localFunction = "Genre.List";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-list");
                dt = data.GetData(true, "Genre.List");
                genreList = new Genre[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    genreList[rowCounter] = new Genre();
                    genreList[rowCounter].LoadRecord(row, localFunction);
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

           
            return genreList;
        }

        public static Genre[] ListWithSongCount()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Genre[] genreList = null;
            string localFunction = "Genre.List";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-list");
                dt = data.GetData(true, "Genre.List");
                genreList = new Genre[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    genreList[rowCounter] = new Genre();
                    genreList[rowCounter].LoadRecord(row, localFunction);
                    genreList[rowCounter].NumSongs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumSongs", localFunction));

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


            return genreList;
        }
        public static Genre Find(Genre[] genreList, int genreID)
        {
            Genre genre = new Genre();

            for (int counter = 0; counter < genreList.Length; counter++)
            {
                Genre checkGenre = genreList[counter];
                if (checkGenre.GenreID == genreID)
                {
                    return checkGenre;
                }
            }

            return genre;
        }
        public static Genre Find(Genre[] genreList, string genreName)
        {
            Genre genre = new Genre();

            for (int counter = 0; counter < genreList.Length; counter++)
            {
                Genre checkGenre = genreList[counter];
                if (Functions.LowerCase(checkGenre.GenreName) == Functions.LowerCase(genreName))
                {
                    return checkGenre;
                }
            }

            return genre;
        }

        public static CMM.Song[] SongListByGenre(int genreID)
        {
            /* get the list of songs 11.11.23 */
            #region
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Song[] songList = null;
            string localFunction = "Genre.SongListByGenre";
            Genre genre = new Genre(genreID);
            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-song-list-by-genre");
                data.AddParam("@GenreID", genreID);
                dt = data.GetData(true, localFunction);
                songList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songList[rowCounter] = new Song();
                    songList[rowCounter].LoadRecord(row);

                    songList[rowCounter].ArtistInformation = new Artist();
                    songList[rowCounter].ArtistInformation.LoadRecord(row);
                  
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
            #endregion

            return songList;
        }
        public static CMM.CMMExcel SongListByGenreExcel(int genreID)
        {
            Song[] songList = SongListByGenre(genreID);

            CMM.CMMExcel cmmExcelFile = new CMMExcel();

            try
            {
                int rowIndex = 0;
                int columnIndex = 0;
                int personnelID = Functions.IntranetUserID();
                Personnel personnel = new Personnel(personnelID);
                CMM.Genre genre = new Genre(genreID);

                string fullPath = Functions.CleanFileName(genre.GenreName) + "_" + Functions.DateTimeStamp() + ".xlsx";

                cmmExcelFile = new CMMExcel(fullPath, genre.GenreName);
             
                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1; //start at -1 so we can increment to zero

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "", 70);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "", 183);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "year");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre", "genre");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "First Monitored", "date");

                //loop and get each station in the list
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.Song cmmSong = songList[songCounter];
                    CMM.Artist cmmArtist = cmmSong.ArtistInformation;
                    string firstMonitoredDate = CMM.Song.GetFirstMonitoredDate(cmmSong.MediabaseSongID);
                    
                    rowIndex++;
                    columnIndex = -1; //start at -1 so we can increment to zero

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.MediabaseSongID, "mbsid");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName, "artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongYear, "year");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genre.GenreName, "genre");


                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, firstMonitoredDate, "date");
                }
                #endregion

                cmmExcelFile.Save();

                /* send email */
                CMM.Email email = new Email(Email.INTRANET, 183);
                email.To = personnel.Email;
                email.Subject = Functions.cmm_replace(email.Subject, "[GENRE]", genre.GenreName);
                email.Message = Functions.cmm_replace(email.Message, "[GENRE]", genre.GenreName);
                email.AttachmentLocation = cmmExcelFile.SaveFileName;
                email.Send();

            }

            catch 
            {
            }

            return cmmExcelFile;
        }

        /****************************************************************************************/
        public static void NoGenreReportCalloutOMT(int numDays)
        {
            /* get the list of songs 11.11.23 */
        #region
        DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Song[] songList = null;
            string localFunction = "Genre.SongListByGenre";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-song-list-with-no-genre-callout-omt");
                data.AddParam("@NumDays", numDays);
                dt = data.GetData(true, localFunction);
                songList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songList[rowCounter] = new Song();
                    songList[rowCounter].LoadRecord(row);

                    songList[rowCounter].ArtistInformation = new Artist();
                    songList[rowCounter].ArtistInformation.LoadRecord(row);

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


            NoGenreReportCreateExcel(songList, "No Genre - OMT and Callout");
            #endregion
        }
        public static void NoGenreReportStation(int stationID, int numDays)
        {
            /* get the list of songs 11.11.23 */
            #region
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Song[] songList = null;
            string localFunction = "Genre.SongListByGenre";
            CMM.Station cmmStation = new Station(stationID);

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-song-list-with-no-genre-station");
                data.AddParam("@NumDays", numDays);
                data.AddParam("@MediabaseStationID", cmmStation.MediabaseStationID);
                dt = data.GetData(true, localFunction);
                songList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songList[rowCounter] = new Song();
                    songList[rowCounter].LoadRecord(row);

                    songList[rowCounter].ArtistInformation = new Artist();
                    songList[rowCounter].ArtistInformation.LoadRecord(row);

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


            NoGenreReportCreateExcel(songList, "No Genre - " + cmmStation.StationName);
            #endregion
        }
        public static void NoGenreReportMarket(int marketID, int numDays)
        {
            /* get the list of songs 11.11.23 */
            #region
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Song[] songList = null;
            string localFunction = "Genre.SongListByGenre";
            CMM.Market cmmMarket = new Market(marketID);

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-song-list-with-no-genre-market");
                data.AddParam("@NumDays", numDays);
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, localFunction);
                songList = new Song[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    songList[rowCounter] = new Song();
                    songList[rowCounter].LoadRecord(row);

                    songList[rowCounter].ArtistInformation = new Artist();
                    songList[rowCounter].ArtistInformation.LoadRecord(row);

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


            NoGenreReportCreateExcel(songList, "No Genre - " + cmmMarket.MarketName);
            #endregion
        }
        public static void NoGenreReportCreateExcel(CMM.Song[] songList, string reportName)
        {
            CMM.CMMExcel cmmExcelFile = new CMMExcel();

            try
            {
                int rowIndex = 0;
                int columnIndex = 0;
                int personnelID = Functions.IntranetUserID();
                Personnel personnel = new Personnel(personnelID);

                string fullPath = Functions.CleanFileName(reportName) + "_" + Functions.DateTimeStamp() + ".xlsx";

                cmmExcelFile = new CMMExcel(fullPath, "Report");

                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1; //start at -1 so we can increment to zero

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID", "", 70);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "", 183);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "year");

                //loop and get each station in the list
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.Song cmmSong = songList[songCounter];
                    CMM.Artist cmmArtist = cmmSong.ArtistInformation;

                    rowIndex++;
                    columnIndex = -1; //start at -1 so we can increment to zero

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.MediabaseSongID, "mbsid");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName, "artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongYear, "year");
                }
                #endregion

                cmmExcelFile.Save();

                /* send email */
                CMM.Email email = new Email(Email.INTRANET, 273);
                email.To = personnel.Email;
                email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_TYPE]", reportName);
                email.AttachmentLocation = cmmExcelFile.SaveFileName;
                email.Send();

            }

            catch
            {
            }
        }
        /****************************************************************************************/

        #endregion
    }

    public class GenreContemporaryCheck
    {

        /****************************************************************************************/
        /* VARIABLES */
        /****************************************************************************************/
        #region
        public int GenreID = 0;
        public int MediabaseSongID = 0;
        public string FirstDate = "";
        public int TotalSpins = 0;
        #endregion


        /****************************************************************************************/
        /* LOAD List */
        /****************************************************************************************/
        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "GenreContemporaryCheck.LoadRecord(" + function + ")";
            try
            {
                this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID", localFunction));
                this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", localFunction));
                this.FirstDate = DatabaseConnect.DataRowField(row, "FirstDate", localFunction);
                this.TotalSpins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalSpins", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion

        public static GenreContemporaryCheck[] GetList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            GenreContemporaryCheck[] dataList = null;
            string localFunction = "GenreContemporaryCheck.GetList";

            try
            {

                data.StoredProcedure = "Genre_Process";
                data.AddParam("@Type", "genre-update-list-of-bad-contemporary-songs");
                dt = data.GetData(true, localFunction);
                dataList = new GenreContemporaryCheck[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    dataList[rowCounter] = new GenreContemporaryCheck();
                    dataList[rowCounter].LoadRecord(row, localFunction);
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


            return dataList;
        }


        public static string CreateReport()
        {
            //5.6.26

            GenreContemporaryCheck[] songList = GetList();
            CMM.Genre[] genreList = CMM.Genre.List();

            int rowIndex = 0;
            int columnIndex = 0;
            string todaysDate = Functions.Today();

            string fileName = "Contemporary_Genre_Report.xlsx";
            string fullPath = Globals.TemporaryProcessingPath() + fileName;

            //create the reference to the file
            CMM.CMMExcel excelFile = new CMM.CMMExcel(fullPath, false);

            try
            {

                //creat new sheet
                #region
                excelFile.NewWorkSheet(0, "Song List");
                #endregion


                /**************************/
                /*  CREATE THE HEADER ROW */
                /**************************/
                #region
                columnIndex = 0;
                excelFile.WriteCellDataHeader(columnIndex, "MBSID", "mbsid");

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "Song Title", "Song", 200);

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "Current\nGenre", "genre", 150);

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "Total\nSpins", "number", 100);

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "First\nMonitored\nDate", "date", 100);

                columnIndex++;
                excelFile.WriteCellDataHeader(columnIndex, "#\nMonths", "number", 100);

                #endregion

                /***********************************/
                /*  now loop through all songs  */
                /***********************************/
                for (int counter = 0; counter < songList.Length; counter++)
                {
                    #region
                    GenreContemporaryCheck record = songList[counter];

                    CMM.Song cmmSong = CMM.Song.SongByMediabaseSongID(record.MediabaseSongID);
                    CMM.Artist cmmArtist = new Artist(cmmSong.ArtistID);
                    CMM.Genre cmmGenre = CMM.Genre.Find(genreList, record.GenreID);
                    int numMonthsDiff = Functions.cmm_dateDiff(todaysDate, record.FirstDate, "month");

                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, cmmGenre.GenreName);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, record.TotalSpins);

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, record.FirstDate, "date");

                    columnIndex++;
                    excelFile.WriteCellData(rowIndex, columnIndex, numMonthsDiff, "number");

                    #endregion
                }

                //save the file
                excelFile.Save();



                //Send Email
                #region
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 364);
                email.EmailRequestID = 221;
                email.AttachmentLocation = fullPath;
                email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_DATE]", CMM.Functions.cmm_date(CMM.Functions.Today()));
                email.Message = Functions.cmm_replace(email.Message, "[NUM_SONGS]", songList.Length);
                email.Send();
                #endregion
            }
            catch (Exception ex)
            {
                Log log = new Log("JimProjectStatusReport.Excel", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, ex.Message);
            }


            return CMM.JSON.jsonWrite(true, fileName);


        }

    }
    public class GenreFormat
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 433;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int GenreFormatID = 0;
        public int GenreID = 0;
        public int MediabaseFormatID = 0;
         public string DateAdded = "";
        public string AddedBy = "";

        //for filtering
        public bool ValidRecord = false;
        #endregion

        #region
        public GenreFormat(int genreFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreFormat(int)";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-information");
                data.AddParam("@GenreFormatID", genreFormatID);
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
        public GenreFormat()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "GenreFormat.LoadRecord(" + function + ")";
            try
            {
                this.GenreFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreFormatID", localFunction));
                this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID", localFunction));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreFormat.MasterTableID, fieldName, this.GenreFormatID, fieldValue, trackChanges);
        }
        public static string Update(int genreFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreFormat genreFormat = new GenreFormat(genreFormatID);
            genreFormat.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GenreFormat.Add()";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-add");
                data.AddParam("@GenreID", this.GenreID);
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.GenreID = data.NewID(true);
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

           
            return CMM.JSON.jsonWrite(true, this.GenreFormatID.ToString());

        }
        public static void Remove(int genreFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GenreFormat.Add()";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-remove");
                data.AddParam("@GenreFormatID", genreFormatID);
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
        public static void Remove(int genreID, int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GenreFormat.Add()";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-remove");
                data.AddParam("@GenreID", genreID);
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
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
     
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public static GenreFormat[] ListByMediabaseFormat(int mediabaseFormatID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            GenreFormat[] genreFormatList = null;
            string localFunction = "GenreFormat.List";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-list-by-mediabaseformat");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                dt = data.GetData(true, localFunction);
                genreFormatList = new GenreFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    genreFormatList[rowCounter] = new GenreFormat();
                    genreFormatList[rowCounter].LoadRecord(row, localFunction);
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


            return genreFormatList;
        }
        public static GenreFormat[] ListByGenre(int genreID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            GenreFormat[] genreFormatList = null;
            string localFunction = "GenreFormat.ListByMediabaseGenre";

            try
            {

                data.StoredProcedure = "GenreFormat_Process";
                data.AddParam("@Type", "genre-format-list-by-genre");
                data.AddParam("@GenreID", genreID);
                dt = data.GetData(true, localFunction);
                genreFormatList = new GenreFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    genreFormatList[rowCounter] = new GenreFormat();
                    genreFormatList[rowCounter].LoadRecord(row, localFunction);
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


            return genreFormatList;
        }

        #endregion
    }
}
