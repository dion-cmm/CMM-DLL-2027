using System;
using System.Data;

namespace CMM
{
    public class SongCategory
    {
        /*************************************************************************/
        private const int MasterTableID = 346;
        /*************************************************************************/

        /*************************************************************************/
        public int SongCategoryID = 0;
        public string SongCategoryName = "";
        public string SongCategoryDescription = "";
        //dion_delete 12.3.26 public int ReportDisplayOrder = 0;
        //dion_Delete  public bool StandardCategory_DION = false;
        //dion_Delete  public bool ActiveCategory_DION = false;
        //dion_delete 12.3.26 public bool AllowImport = false;
        public int TimesUsed = 0;
        public string LastUsed = "";
        public int CategoryWeight = 0; //8.2.25

        /*-------------------------------*/
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //
        public bool ValidReord = false;
        public int NumSongs = 0;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public SongCategory()
        {
            
        }
        public SongCategory(int songCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongCategory()";

            try
            {

                data.StoredProcedure = "SongCategory_Process";
                data.AddParam("@Type", "song-category-information");
                data.AddParam("@SongCategoryID", songCategoryID);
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
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "SongCategory.LoadRecord(" + function + ")";
            try
            {
                this.SongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryID", function));
                this.SongCategoryName = DatabaseConnect.DataRowField(row, "SongCategoryName", function);
                this.SongCategoryDescription = DatabaseConnect.DataRowField(row, "SongCategoryDescription", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed", function));
                this.CategoryWeight = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CategoryWeight", function));
                this.LastUsed = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastUsed", function));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SongCategory.MasterTableID, fieldName, this.SongCategoryID, fieldValue);
        }
        public static void Update(int songCategoryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongCategory songCategory = new SongCategory(songCategoryID);
            songCategory.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.SongCategoryName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a category name");
            }
            
            try
            {

                data.StoredProcedure = "SongCategory_Process";
                data.AddParam("@Type", "song-category-add");
                data.AddParam("@SongCategoryName", this.SongCategoryName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SongCategoryID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SongCategoryID > 0)
            {
                this.Update("SongCategoryDescription", this.SongCategoryDescription);
                return CMM.JSON.jsonWrite(true, this.SongCategoryID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Song Category");
            }

        }
        public static string Remove(int songCategoryID)
        {
            CMM.SongCategory songCategory = new CMM.SongCategory(songCategoryID);
            return songCategory.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SongCategoryID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this product");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/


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
                fieldID = AdminField.GetFieldID(CMM.SongCategory.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SongCategoryID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /*************************************************************************/
        public static SongCategory[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongCategory[] list = null;
            int counter = 0;
            string localFunction = "SongCategory.List";

            try
            {

                data.StoredProcedure = "SongCategory_Process";
                data.AddParam("@Type", "song-category-list");
                dt = data.GetData(true, localFunction);
                list = new SongCategory[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SongCategory();
                    list[counter].LoadRecord(row, localFunction);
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

            return list;
        }
        public static SongCategoryFormat[] ListOfSongCategoryFormats(int songCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongCategoryFormat[] list = null;
            int counter = 0;
            string localFunction = "SongCategory.ListOfFormats";

            try
            {

                data.StoredProcedure = "SongCategory_Process";
                data.AddParam("@Type", "song-category-list-of-song-category-formats");
                data.AddParam("@SongCategoryID", songCategoryID);
                dt = data.GetData(true, localFunction);
                list = new SongCategoryFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SongCategoryFormat();
                    list[counter].LoadRecord(row, localFunction);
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

            return list;
        }
        public static DropDownData[] DropDownList(SongCategory[] list = null)
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SongCategory.List();
            }

            dropDownList = new DropDownData[list.Length];           

            for (int counter = 0; counter < list.Length; counter++)
            {
                SongCategory songCategory = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = songCategory.SongCategoryID.ToString();
                dropDownList[recordCounter].DropDownDescription = songCategory.SongCategoryName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static SongCategory Find(SongCategory[] songCategoryList, string songCategory)
        {
            SongCategory findSongCategory = new SongCategory();

            for (int counter = 0; counter < songCategoryList.Length; counter++)
            {
                SongCategory checkSongCategory = songCategoryList[counter];
                if (checkSongCategory.SongCategoryName == songCategory)
                {
                    return checkSongCategory;
                }
            }
            return findSongCategory;
        }
        /*************************************************************************/

        public static void UpdateSongCategoryCounts()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SongCategory_Process";
                data.AddParam("@Type", "song-category-update-gselector-counts");
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }

        public static SongCategory[] CalculateSongCount(SongCategory[] songCategoryList, NPG.Song[] songList)
        {
            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                NPG.Song npgSong = songList[songCounter];

                for (int categoryCounter = 0; categoryCounter < songCategoryList.Length; categoryCounter++)
                {
                    SongCategory songCategory = songCategoryList[categoryCounter];

                    if (songCategory.SongCategoryName == npgSong.SongCategoryName)
                    {
                        songCategory.NumSongs++;
                    }
                }
            }
            return songCategoryList;
        }
        public static SongCategory[] TagUsedCategoryFromGSelector(SongCategory[] songCategoryList, CMM.SongStationGSelectorSettting[] gSelectorSongList, int numNewCategories)
        {

            for (int categoryCounter = 0; categoryCounter < songCategoryList.Length; categoryCounter++)
            {
                SongCategory category = songCategoryList[categoryCounter];
                category.ValidReord = false;

                for (int songCounter = 0; songCounter < gSelectorSongList.Length; songCounter++)
                {
                    SongStationGSelectorSettting songSetting = gSelectorSongList[songCounter];
                    if (songSetting.GSelectorCategory == category.SongCategoryName)
                    {
                        category.ValidReord = true;

                    }
                }

            }

            songCategoryList = Array.FindAll(songCategoryList, x => x.ValidReord == true);



            Array.Sort(songCategoryList, delegate (SongCategory x, SongCategory y) { return x.CategoryWeight.CompareTo(y.CategoryWeight); });

            //add undefined
            int categoryIndex =  0;

            for (int counter = 1; counter <= numNewCategories; counter++)
            {

                categoryIndex = songCategoryList.Length;
                Array.Resize(ref songCategoryList, songCategoryList.Length + 1);
                songCategoryList[categoryIndex] = new SongCategory();
                songCategoryList[categoryIndex].SongCategoryName = "[NEW " + counter + "]";
                songCategoryList[categoryIndex].ValidReord = true;
            }


            //add new
            return songCategoryList;



        }
        public static string GetStringList(SongCategory[] songCategoryList)
        {
            string writeList = "";

            for (int counter = 0; counter < songCategoryList.Length; counter++)
            {
                SongCategory songCategory = songCategoryList[counter];

                if (!string.IsNullOrEmpty(writeList))
                {
                    writeList += ",";
                }

                writeList += songCategory.SongCategoryName;
            }

            return writeList;

        }
    }

    public class SongCategoryFormat
    {      
        /*************************************************************************/
        private const int MasterTableID = 349;
        /*************************************************************************/

        /*************************************************************************/
        public int SongCategoryFormatID = 0;
        public int SongCategoryID = 0;
        public int QuintileNameID = 0;
        public int MediabaseFormatID = 0;
        /*-------------------------------*/
         public string DateAdded = "";
        public string AddedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public SongCategoryFormat()
        {
        }
        public SongCategoryFormat(int songCategoryFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SongCategoryFormat()";

            try
            {

                data.StoredProcedure = "SongCategoryFormat_Process";
                data.AddParam("@Type", "song-category-format-information");
                data.AddParam("@SongCategoryFormatID", songCategoryFormatID);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "SongCategoryFormat.LoadRecord(" + function + ")";
            try
            {
                this.SongCategoryFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryFormatID", function));
                this.SongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryID", function));
                this.QuintileNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileNameID", function));
                this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", function));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SongCategoryFormat.MasterTableID, fieldName, this.SongCategoryFormatID, fieldValue);
        }
        public static void Update(int songCategoryFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SongCategoryFormat songCategoryFormat = new SongCategoryFormat(songCategoryFormatID);
            songCategoryFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SongCategoryID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a category");
            }
            if (this.MediabaseFormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a Mediabase Format");
            }
            try
            {

                data.StoredProcedure = "SongCategoryFormat_Process";
                data.AddParam("@Type", "song-category-format-add");
                data.AddParam("@SongCategoryID", this.SongCategoryID);
                data.AddParam("@MediabaseFormatID", this.MediabaseFormatID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SongCategoryFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SongCategoryID > 0)
            {

                return CMM.JSON.jsonWrite(true, this.SongCategoryID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Song Category");
            }

        }
        public static string Remove(int songCategoryFormatID)
        {
            CMM.SongCategoryFormat songCategoryFormat = new CMM.SongCategoryFormat(songCategoryFormatID);
            return songCategoryFormat.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SongCategoryFormat_Process";
                data.AddParam("@Type", "song-category-format-remove");
                data.AddParam("@SongCategoryFormatID", this.SongCategoryFormatID);
                data.Execute();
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
        /*************************************************************************/

        /*************************************************************************/
        public static SongCategoryFormat[] ListByMediabaseFormat(int mediabaseFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SongCategoryFormat[] list = null;
            int counter = 0;
            string localFunction = "SongCategoryFormat.ListByFormat";

            try
            {

                data.StoredProcedure = "SongCategoryFormat_Process";
                data.AddParam("@Type", "song-category-mediabase-format-list");
                data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                dt = data.GetData(true, localFunction);
                list = new SongCategoryFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SongCategoryFormat();
                    list[counter].LoadRecord(row, localFunction);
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
                //*****************************************************
                
                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
     
         public string GetQuintileName()
        {
            return Quintile.QuintileName.GetQuintileDescription(this.QuintileNameID);
        }
        /*************************************************************************/
    }
}
