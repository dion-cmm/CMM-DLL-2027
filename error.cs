using System;
using System.Web;
using System.Data;

namespace CMM
{
	public class Error
	{

  
        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region
        public const int MasterTableID = 106;

        public int ErrorID = 0;
         public string ErrorCode = "";
         public string ErrorMessage = "";
         public string ErrorDescription = "";
        public int TimesUsed = 0;
         public string DateLastUsed = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //****************************************************************************************************************

        //****************************************************************************************************************
        public Error() { }
        public Error(int errorID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ErrorCodes_Process";
                data.AddParam("@Type", "error-code-information");
                data.AddParam("@ErrorID", errorID);
                dt = data.GetData(true, "Error()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "Error(errorID)");
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station()", Functions.WebsiteRootLocation());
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
        public Error(string errorCode)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localfunction = "Error(errorCode)";

            try
            {

                data.StoredProcedure = "ErrorCodes_Process";
                data.AddParam("@Type", "error-code-information-by-code");
                data.AddParam("@ErrorCode", errorCode);
                dt = data.GetData(true, "Error()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localfunction);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localfunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            if (string.IsNullOrEmpty(this.ErrorMessage))
            {
                this.ErrorMessage = "This is humbling...I don't even know what the error is for";
                Log log = new Log("Invalid Error Code", Functions.WebsiteRootLocation());
                log.AddNote("errorCode", errorCode);
                log.AddNote("Message", "Error Cdoe doesn't exist");
             //   log.sendEmail = true;
                log.ErrorLog();
                

            }
        }
     
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.ErrorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ErrorID", function));
                this.ErrorCode = DatabaseConnect.DataRowField(row, "ErrorCode", function);
                this.ErrorDescription = DatabaseConnect.DataRowField(row, "ErrorDescription", function);
                this.ErrorMessage = DatabaseConnect.DataRowField(row, "ErrorMessage", function);
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed", function));
                this.DateLastUsed = DatabaseConnect.DataRowField(row, "DateLastUsed", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("Error.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************
        #endregion

        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(Error.MasterTableID, fieldName, this.ErrorID, fieldValue, trackChanges);
        }
        public static string Update(int errorID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Error error = new Error(errorID);
            error.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Error.Add()";

            try
            {

                data.StoredProcedure = "ErrorCodes_Process";
                data.AddParam("@Type", "error-code-add");
                data.AddParam("@ErrorCode", this.ErrorCode);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ErrorID = data.NewID(true);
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
            return CMM.JSON.jsonWrite(true, this.ErrorID.ToString());

        }
        public static string Remove(int errorID)
        {
            Error error = new Error(errorID);
            return error.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "Error.Remove()";

            try
            {

                data.StoredProcedure = "ErrorCodes_Process";
                data.AddParam("@Type", "error-code-remove");
                data.AddParam("@ErrorID", this.ErrorID);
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
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          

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
                fieldID = AdminField.GetFieldID(CMM.Error.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ErrorID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          
        public static Error[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Error[] errorList = null;
            string localFunction = "Error.List";

            try
            {

                data.StoredProcedure = "ErrorCodes_Process";
                data.AddParam("@Type", "error-code-list");
                dt = data.GetData(true, localFunction);
                errorList = new Error[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    errorList[rowCounter] = new Error();
                    errorList[rowCounter].LoadRecord(row, localFunction);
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
            
            return errorList;
        }                 
        public static void ErrorPage(string errorCode)
        {
            CMM.Error error = new Error(errorCode);
            error.TimesUsed++;
            error.Update("TimesUsed", error.TimesUsed);
            error.Update("DateLastUsed", "getdate()");

            string filePage = Functions.WebsiteRootLocation() + "error/error.aspx?err=" + errorCode;
            filePage = Functions.cmm_replace(filePage, "http://", "https://");

            HttpContext.Current.Response.Redirect(filePage, false);
        }        
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          


        #endregion
    } //class Error
}	//namespcae CMM