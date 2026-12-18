using System;
using System.Data;
using System.IO;

namespace CMM
{

    public class AdminHTMLConversion
    {
       
        //for updating
        /*************************************************************************/
        private const int MasterTableID = 648;
        /*************************************************************************/

        //***************************************************************
        // Variables
        //***************************************************************
        #region
        public int AdminHTMLConversionID = 0;
        public string AdminHTMLText = "";
        public string AdminHTMLConversionText = "";
        public bool WordConversion = false;
        public bool ExcelConversion = false;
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
        public AdminHTMLConversion() { }
        public AdminHTMLConversion(int adminHTMLConversionID)
        {
            string localFunction = "AdminHTMLConversion(adminHTMLConversionID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminHTMLConversion_Process";
                data.AddParam("@Type", "admin-html-conversion-information");
                data.AddParam("@AdminHTMLConversionID", adminHTMLConversionID);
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
                log.AddNote("adminHTMLConversionID", adminHTMLConversionID);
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
                this.AdminHTMLConversionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminHTMLConversionID", function));
                this.AdminHTMLText = DatabaseConnect.DataRowField(row, "AdminHTMLText", function);
                this.AdminHTMLConversionText = DatabaseConnect.DataRowField(row, "AdminHTMLConversionText", function);
                this.WordConversion = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WordConversion", function));
                this.ExcelConversion = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExcelConversion", function));
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("AdminHTMLConversion.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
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
            CMM.Data.UpdateField(CMM.AdminHTMLConversion.MasterTableID, fieldName, this.AdminHTMLConversionID, fieldValue, trackChanges);
        }
        public static string Update(int adminHTMLConversionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminHTMLConversion record = new AdminHTMLConversion(adminHTMLConversionID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AdminHTMLText))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a HTMLConversion Name");
            }

            try
            {
                data.StoredProcedure = "AdminHTMLConversion_Process";
                data.AddParam("@Type", "admin-html-conversion-add");
                data.AddParam("@AdminHTMLText", this.AdminHTMLText);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.AdminHTMLConversionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.AdminHTMLConversionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.AdminHTMLConversionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record");
            }

        }
        public static string Remove(int adminHTMLConversionID)
        {
            CMM.AdminHTMLConversion record = new CMM.AdminHTMLConversion(adminHTMLConversionID);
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
        public static AdminHTMLConversion Find(CMM.AdminHTMLConversion[] adminHTMLConversionList, int adminHTMLConversionID)
        {
            for (int counter = 0; counter < adminHTMLConversionList.Length; counter++)
            {
                CMM.AdminHTMLConversion adminHTMLConversion = adminHTMLConversionList[counter];
                if (adminHTMLConversion.AdminHTMLConversionID == adminHTMLConversionID)
                {
                    return adminHTMLConversion;
                }
            }

            CMM.AdminHTMLConversion noAdminHTMLConversion = new AdminHTMLConversion();
            return noAdminHTMLConversion;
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
                fieldID = AdminField.GetFieldID(CMM.AdminHTMLConversion.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.AdminHTMLConversionID, fieldID);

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
        public static AdminHTMLConversion[] List()
        {
            string localFunction = "AdminHTMLConversion.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminHTMLConversion[] theList = new AdminHTMLConversion[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminHTMLConversion_Process";
                data.AddParam("@Type", "admin-html-conversion-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminHTMLConversion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminHTMLConversion();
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
        #endregion


    }
}
