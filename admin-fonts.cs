using System;
using System.Data;
using System.IO;

namespace CMM
{

    public class AdminFont
    {
        //dion_delete - can remove the StyleFont options (table and stored procedure)

        //for updating
        /*************************************************************************/
        private const int MasterTableID = 646;
        /*************************************************************************/

        public const int FONT_CENTURY_GOTHIC = 1;

        //***************************************************************
        // Variables
        //***************************************************************
        #region
        public int AdminFontID = 0;
        public string AdminFontName = "";
        public string AdminFontClass = "";
        public bool DefaultFont = false;
        public string DateRemoved = "";
        public string RemovedBy = "";
        public string DateAdded = "";
        public string AddedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion
        //***************************************************************

        //***************************************************************
        // Initializer/Loader
        //***************************************************************
        #region
        public AdminFont() { }
        public AdminFont(int adminFontID)
        {
            string localFunction = "AdminFont(adminFontID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminFont_Process";
                data.AddParam("@Type", "admin-font-information");
                data.AddParam("@AdminFontID", adminFontID);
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
                log.AddNote("adminFontID", adminFontID);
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
            try
            {
                this.AdminFontID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminFontID", function));
                this.AdminFontName = DatabaseConnect.DataRowField(row, "AdminFontName", function);
                this.AdminFontClass = DatabaseConnect.DataRowField(row, "AdminFontClass", function);
                this.DefaultFont = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultFont", function));
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("AdminFont.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        //***************************************************************

        //***************************************************************
        // Add/Update/Remove
        //***************************************************************
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.AdminFont.MasterTableID, fieldName, this.AdminFontID, fieldValue, trackChanges);
        }
        public static string Update(int adminFontID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminFont record = new AdminFont(adminFontID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AdminFontName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a Font Name");
            }

            try
            {
                data.StoredProcedure = "AdminFont_Process";
                data.AddParam("@Type", "admin-font-add");
                data.AddParam("@AdminFontName", this.AdminFontName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.AdminFontID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.AdminFontID > 0)
            {                
                return CMM.JSON.jsonWrite(true, this.AdminFontID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Table");
            }

        }
        public static string Remove(int adminFontID)
        {
            CMM.AdminFont record = new CMM.AdminFont(adminFontID);
            return record.Remove();
        }
        public string Remove()
        {          
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion

        //***************************************************************
        // Find
        //***************************************************************
        #region
        public static AdminFont Find(CMM.AdminFont[] adminFontList, int adminFontID)
        {
            for (int counter = 0; counter < adminFontList.Length; counter++)
            {
                CMM.AdminFont adminFont = adminFontList[counter];
                if (adminFont.AdminFontID == adminFontID)
                {
                    return adminFont;
                }
            }

            CMM.AdminFont noAdminFont = new AdminFont();
            return noAdminFont;
        }
        #endregion
        // Find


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
                fieldID = AdminField.GetFieldID(CMM.AdminFont.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.AdminFontID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************


        //***************************************************************
        // List Drop Down
        //***************************************************************
        #region
        public static AdminFont[] List()
        {
            string localFunction = "AdminFont.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminFont[] theList = new AdminFont[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminFont_Process";
                data.AddParam("@Type", "admin-font-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminFont[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminFont();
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
        public static DropDownData[] DropDownList(AdminFont[] theList = null)
        {
            if (theList == null)
            {
                theList = AdminFont.List();
            }

            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One --";


            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].AdminFontID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].AdminFontName;
            }

            return dropDownList;

        }
        //***************************************************************
        #endregion


    }

}
