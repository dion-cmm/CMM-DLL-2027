using System;
using System.Data;

namespace CMM
{
    public class EmailRequests
    {

        /*************************************************************************/
        public const int MasterTableID = 74;
        /*************************************************************************/

        //db fields
        public int EmailRequestID = 0;
         public string EmailRequest = "";
         public string EmailRequestDescription = "";
         public string EmailCategory = "";
         public string DateAdded = null;
        public string AddedBy = null;
        public int TimesUsed = 0;
        public string LastUsed = ""; //date

        //other fields
         public string Name = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public EmailRequests()
        {

        }
        public EmailRequests(int emailRequestID)
		{
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@Type", "emailrequest-information");
                data.AddParam("@EmailRequestID", emailRequestID);
                dt = data.GetData(true, "CallCenter.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row,"EmailRequests()");                                              
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("EmailRequests()", Functions.WebsiteRootLocation());
                log.AddNote("emailRequestID", emailRequestID);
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
                this.EmailRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailRequestID", function));
                this.EmailRequest = DatabaseConnect.DataRowField(row, "EmailRequest", function);
                this.EmailRequestDescription = DatabaseConnect.DataRowField(row, "EmailRequestDescription", function);
                this.EmailCategory = DatabaseConnect.DataRowField(row, "EmailCategory", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.LastUsed = DatabaseConnect.DataRowField(row, "LastUsed", function);
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed", function));
            }
            catch (Exception ex)
            {
                Log log = new Log("EmailRequests.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EmailRequests.MasterTableID, fieldName, this.EmailRequestID, fieldValue);
        }
        public static void Update(int emailRequestID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EmailRequests emailRequest = new EmailRequests(emailRequestID);
            emailRequest.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EmailRequests.Add";


            if (string.IsNullOrEmpty(this.EmailRequest))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Request Name");
            }
       
            try
            {
                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@type", "emailrequest-add");
                data.AddParam("@EmailRequest", this.EmailRequest);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EmailRequestID = data.NewID(true);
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

            return CMM.JSON.jsonWrite(true, this.EmailRequestID.ToString());
        }
        public void Remove()
        {
           this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            

        } 
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static EmailRequests[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailRequests[] theList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {
                
                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@Type", "emailrequest-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "EmailRequests.Search");
                theList = new EmailRequests[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EmailRequests();
                    theList[counter].LoadRecord(row, "EmailRequests.Search");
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
                fieldID = AdminField.GetFieldID(CMM.EmailRequests.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.EmailRequestID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static EmailRequests[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailRequests[] theList = null;
            int counter = 0;
            string localFunction = "EmailRequests.List";

            try
            {

                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@Type", "emailrequest-list");
                dt = data.GetData(true, localFunction);
                theList = new EmailRequests[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EmailRequests();
                    theList[counter].LoadRecord(row, localFunction);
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
        public static EmailRequests[] SearchByPersonnel(string searchText, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EmailRequests[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@Type", "emailrequest-search-exclude-user-permissions");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, "EmailRequests.SearchByPersonnel");
                theList = new EmailRequests[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EmailRequests();
                    theList[counter].LoadRecord(row, "SearchByPersonnel");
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
        public static Personnel[] PersonnelSubscribeList(int emailRequestID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] theList = null;
            int counter = 0;
            string localFunction = "EmailRequests.PersonnelSubscribeList";

            try
            {

                data.StoredProcedure = "AdminEmailRequests_Processes";
                data.AddParam("@Type", "emailrequest-personnel-list");
                data.AddParam("@EmailRequestID", emailRequestID);
                dt = data.GetData(true, localFunction);
                theList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Personnel();
                    theList[counter].LoadRecord(row, localFunction);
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
        public int NumSubscribed()
        {
            Personnel[] personnelList = PersonnelSubscribeList(this.EmailRequestID);
            return personnelList.Length;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

    }

}
