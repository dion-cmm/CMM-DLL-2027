using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data; 

namespace CMM
{
    public class GenreBroad
    {

        #region
        private const int MasterTableID = 576;

        public int GenreBroadID = 0;
        public string GenreBroadName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int GenreAnalysisMapToBroadGenreID = 0; //9.11.25 - Per Stacy

        //for filtering
        public bool ValidRecord = false;
        public int ShowOrder = 9999;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public GenreBroad(int genreBroadID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreBroad(int)";

            try
            {

                data.StoredProcedure = "GenreBroad_Process";
                data.AddParam("@Type", "genre-broad-information");
                data.AddParam("@GenreBroadID", genreBroadID);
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
                log.AddNote("genreBroadID", genreBroadID);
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
        public GenreBroad()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.GenreBroadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreBroadID", function));
                this.GenreAnalysisMapToBroadGenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisMapToBroadGenreID", function));
                this.GenreBroadName = DatabaseConnect.DataRowField(row, "GenreBroadName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("GenreBroad.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreBroad.MasterTableID, fieldName, this.GenreBroadID, fieldValue, trackChanges);
        }
        public static string Update(int genreBroadID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreBroad genreBroad = new GenreBroad(genreBroadID);
            genreBroad.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GenreBroad.Add()";

            try
            {

                data.StoredProcedure = "GenreBroad_Process";
                data.AddParam("@Type", "genre-broad-add");
                data.AddParam("@GenreBroadName", this.GenreBroadName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.GenreBroadID = data.NewID(true);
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

            if (this.GenreBroadID > 0)
            {
                //delte   this.Update("MediabaseFormatID", this.MediabaseFormatID);

            }
            return CMM.JSON.jsonWrite(true, this.GenreBroadID.ToString());

        }
        public static string Remove(int genreBroadID)
        {
            GenreBroad genreBroad = new GenreBroad(genreBroadID);
            return genreBroad.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GenreBroad.Remove()";

            try
            {

                data.StoredProcedure = "GenreBroad_Process";
                data.AddParam("@Type", "genre-broad-remove");
                data.AddParam("@GenreBroadID", this.GenreBroadID);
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

              
        #endregion
        #region

        public static GenreBroad[] SetValidRecord(GenreBroad[] genreBroadList, bool validStatus)
        {
            for (int counter = 0; counter < genreBroadList.Length; counter++)
            {
                GenreBroad genreBroad = genreBroadList[counter];
                genreBroad.ValidRecord = validStatus;
            }

            return genreBroadList;
        }
        public static DropDownData[] DropDownList(GenreBroad[] genreBroadList = null, string headerRow = "")
        {

            if (genreBroadList == null)
            {
                genreBroadList = GenreBroad.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (genreBroadList != null)
            {
                dropDownList = new CMM.DropDownData[genreBroadList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- GenreBroad --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < genreBroadList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = genreBroadList[counter].GenreBroadID.ToString();
                    dropDownList[recordCounter].DropDownDescription = genreBroadList[counter].GenreBroadName;
                }
            }



            return dropDownList;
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
                fieldID = AdminField.GetFieldID(CMM.GenreBroad.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GenreBroadID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static GenreBroad[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            GenreBroad[] genreBroadList = null;
            string localFunction = "GenreBroad.List";

            try
            {

                data.StoredProcedure = "GenreBroad_Process";
                data.AddParam("@Type", "genre-broad-list");
                dt = data.GetData(true, "GenreBroad.List");
                genreBroadList = new GenreBroad[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    genreBroadList[rowCounter] = new GenreBroad();
                    genreBroadList[rowCounter].LoadRecord(row, localFunction);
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


            return genreBroadList;
        }

        public static Genre[] ListOfGenres(int genreBroadID)
        {
            Genre[] genreList = Genre.ListWithSongCount();
            genreList = Array.FindAll(genreList, x => x.GenreBroadID == genreBroadID);

            return genreList;
        }
        public static GenreBroad Find(GenreBroad[] genreBroadList, int genreBroadID)
        {
            GenreBroad genreBroad = new GenreBroad();

            for (int counter = 0; counter < genreBroadList.Length; counter++)
            {
                GenreBroad checkGenreBroad = genreBroadList[counter];
                if (checkGenreBroad.GenreBroadID == genreBroadID)
                {
                    return checkGenreBroad;
                }
            }

            return genreBroad;
        }

        public static int NumGenresInGroup(Genre[] genreList, int genreBroadID)
        {
            Genre[] filteredList = Array.FindAll(genreList, x => x.GenreBroadID == genreBroadID);
            return filteredList.Length;

        }
        public static CMM.Song[] SongList(int genreBroadID)
        {
            /* get the list of songs 11.11.23 */
            #region
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Song[] songList = null;
            string localFunction = "GenreBroad.SongList";
            try
            {

                data.StoredProcedure = "GenreBroad_Process";
                data.AddParam("@Type", "genre-broad-song-list");
                data.AddParam("@GenreBroadID", genreBroadID);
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

        public static CMM.CMMExcel SongListExcel(int genreBroadID)
        {
            Song[] songList = SongList(genreBroadID);

            CMM.CMMExcel cmmExcelFile = new CMMExcel();

            try
            {
                int rowIndex = 0;
                int columnIndex = 0;
                int personnelID = Functions.IntranetUserID();
                Personnel personnel = new Personnel(personnelID);
                CMM.GenreBroad genreBroad = new GenreBroad(genreBroadID);
                CMM.Genre[] genreList = Genre.List();

                string fullPath = Functions.CleanFileName(genreBroad.GenreBroadName) + "_" + Functions.DateTimeStamp() + ".xlsx";

                cmmExcelFile = new CMMExcel(fullPath, genreBroad.GenreBroadName);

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
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "", 183);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre", "", 183);
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Broad Genre", "", 183);


                //loop and get each station in the list
                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    CMM.Song cmmSong = songList[songCounter];
                    CMM.Genre genre = Genre.Find(genreList, cmmSong.GenreID);

                    rowIndex++;
                    columnIndex = -1; //start at -1 so we can increment to zero

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.MediabaseSongID, "mbsid");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.ArtistInformation.ArtistName, "artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongYear, "year");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genre.GenreName, "genre");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreBroad.GenreBroadName, "genre");
                }
                #endregion

                cmmExcelFile.Save();

                /* send email */
                CMM.Email email = new Email(Email.INTRANET, 272);
                email.To = personnel.Email;
                email.Subject = Functions.cmm_replace(email.Subject, "[BROAD_GENRE_NAME]", genreBroad.GenreBroadName);
                email.Message = Functions.cmm_replace(email.Message, "[BROAD_GENRE_NAME]", genreBroad.GenreBroadName);
                email.AttachmentLocation = cmmExcelFile.SaveFileName;
                email.Send();

            }

            catch
            {
            }

            return cmmExcelFile;
        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.GenreBraod(this.GenreBroadID, caption);
            }
            else
            {
                return CMM.Links.GenreBraod(this.GenreBroadID);
            }
        }
        #endregion
    }
}
