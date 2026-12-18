using System;
using System.Data;
using System.Runtime.Serialization;
namespace CMM
{
    [DataContract]
    public class Artist
    {
        //****************************************************************************************************************
        public const int MasterTableID = 2;
        //****************************************************************************************************************

        #region
        public int ArtistID = 0;
        public string ArtistName = "";
        public string ArtistFirstLast = "";
        public Boolean RecordUsed = false;
        public string DateAdded = null;
        public string AddedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion


        #region
        public Artist()
        {

        }
        public Artist(int artistID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "artist-information");
                data.AddParam("@ArtistID", artistID);
                dt = data.GetData(true, "Song.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Artist.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("ArtistID", artistID);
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

        #region

        public void LoadRecord(DataRow row)
        {
            //------------------------------------------------------------------------------------------------------------
            //This is a one stop function that pulls in a data row full of field information and returns 
            //the data
            //------------------------------------------------------------------------------------------------------------

            try
            {
                this.ArtistID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ArtistID"));
                this.ArtistName = DatabaseConnect.DataRowField(row, "ArtistName");
                this.ArtistFirstLast = DatabaseConnect.DataRowField(row, "ArtistFirstLast");
                this.RecordUsed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RecordUsed"));
                this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded"));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("Artist.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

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
                fieldID = AdminField.GetFieldID(CMM.Artist.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ArtistID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static int Find(string artistName)
        {

            DatabaseConnect data = new DatabaseConnect();
            int artistID = 0;

            if (string.IsNullOrEmpty(artistName))
            {
                return artistID;
            }

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "artist-find");
                data.AddParam("@ArtistID", artistName);
                artistID = Functions.cmm_cint(data.GetField("ArtistID", true, "Artist.Find()"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Artist.Find", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return artistID;
        }

        public void Add()
        {

            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ArtistName))
            {
                return;
            }



            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "artist-add");
                data.AddParam("@ArtistID", this.ArtistName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ArtistID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("Artist.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return;
        }

        public static Artist[] Search(string artistName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Artist[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Song_Process";
                data.AddParam("@Type", "artist-search");
                data.AddParam("@ArtistSearch", artistName);
                dt = data.GetData(true, "Artist.Search");
                theList = new Artist[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Artist();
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

        public static DropDownData[] DropDownList(Artist[] artistList)
        {
            DropDownData[] dropDownList = new CMM.DropDownData[artistList.Length];

            for (int counter = 0; counter < artistList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = artistList[counter].ArtistID.ToString();
                dropDownList[counter].DropDownDescription = artistList[counter].ArtistName;

            }

            return dropDownList;

        }
        public static DropDownData[] SearchDropDown(string searchText)
        {
            Artist[] artistList = Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[artistList.Length];

            for (int counter = 0; counter < artistList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = artistList[counter].ArtistID.ToString();
                dropDownList[counter].DropDownDescription = artistList[counter].ArtistName;

            }

            return dropDownList;

        }
        #endregion

    }//artist


}
