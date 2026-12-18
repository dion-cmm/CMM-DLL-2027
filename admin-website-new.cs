using System;
using System.Data;
using System.IO;

namespace CMM
{

    public class AdminWebsite
    {
        //for updating
        /*************************************************************************/
        private const int MasterTableID = 647;
        /*************************************************************************/

        /*************************************************************************/
        public const int WEBSITE_INTRANET = 1;
        public const int WEBSITE_CONNECT = 2;
        public const int WEBSITE_RESEARCHFM = 3;
        public const int WEBSITE_PORTAL = 4;
        public const int WEBSITE_API = 6;
        public const int WEBSITE_CMM = 7;
        public const int WEBSITE_FGP = 8;
        public const int WEBSITE_SURVEY = 9;
        public const int WEBSITE_CORE = 10;
        public const int WEBSITE_DENIS = 11;
        public const int WEBSITE_WEBSERVICE = 12;
        /*************************************************************************/


        //***************************************************************
        // Variables
        //***************************************************************
        #region
        public int AdminWebsiteID = 0;
        public string AdminWebsiteName = "";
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
        public AdminWebsite() { }
        public AdminWebsite(int adminWebsiteID)
        {
            string localFunction = "AdminWebsite(adminWebsiteID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminWebsite_Process";
                data.AddParam("@Type", "admin-website-information");
                data.AddParam("@AdminWebsiteID", adminWebsiteID);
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
                log.AddNote("adminWebsiteID", adminWebsiteID);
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
                this.AdminWebsiteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminWebsiteID", function));
                this.AdminWebsiteName = DatabaseConnect.DataRowField(row, "AdminWebsiteName", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("AdminWebsite.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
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
            CMM.Data.UpdateField(CMM.AdminWebsite.MasterTableID, fieldName, this.AdminWebsiteID, fieldValue, trackChanges);
        }
        public static string Update(int adminWebsiteID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminWebsite record = new AdminWebsite(adminWebsiteID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AdminWebsiteName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a Website Name");
            }

            try
            {
                data.StoredProcedure = "AdminWebsite_Process";
                data.AddParam("@Type", "admin-website-add");
                data.AddParam("@AdminWebsiteName", this.AdminWebsiteName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.AdminWebsiteID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.AdminWebsiteID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.AdminWebsiteID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Table");
            }

        }
        public static string Remove(int adminWebsiteID)
        {
            CMM.AdminWebsite record = new CMM.AdminWebsite(adminWebsiteID);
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
        public static AdminWebsite Find(CMM.AdminWebsite[] adminWebsiteList, int adminWebsiteID)
        {
            for (int counter = 0; counter < adminWebsiteList.Length; counter++)
            {
                CMM.AdminWebsite adminWebsite = adminWebsiteList[counter];
                if (adminWebsite.AdminWebsiteID == adminWebsiteID)
                {
                    return adminWebsite;
                }
            }

            CMM.AdminWebsite noAdminWebsite = new AdminWebsite();
            return noAdminWebsite;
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
                fieldID = AdminField.GetFieldID(CMM.AdminWebsite.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.AdminWebsiteID, fieldID);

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
        public static AdminWebsite[] List()
        {
            string localFunction = "AdminWebsite.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminWebsite[] theList = new AdminWebsite[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminWebsite_Process";
                data.AddParam("@Type", "admin-website-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminWebsite[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminWebsite();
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
        public static DropDownData[] DropDownList(AdminWebsite[] theList = null)
        {
            if (theList == null)
            {
                theList = AdminWebsite.List();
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
                dropDownList[rowCounter].DropDownValue = theList[counter].AdminWebsiteID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].AdminWebsiteName;
            }

            return dropDownList;

        }
        //***************************************************************
        #endregion


    }

}
