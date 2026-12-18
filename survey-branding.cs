using System;
using System.Data;

namespace CMM
{
    public class SurveyBranding
    {
        /*************************************************************************/
        public const int MasterTableID = 374;
        /*************************************************************************/

        /*************************************************************************/
        public int SurveyBrandingID = 0;
        public string SurveyBrandingName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public SurveyBranding()
        {
        }
        public SurveyBranding(int surveyBrandingID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBranding(int)";
            try
            {

                data.StoredProcedure = "SurveyBranding_Process";
                data.AddParam("@Type", "survey-branding-information");
                data.AddParam("@SurveyBrandingID", surveyBrandingID);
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
            string localFunction = "ProgrammingRequest.LoadRecord(" + function + ")";

            try
            {
                this.SurveyBrandingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBrandingID", localFunction));
                this.SurveyBrandingName = DatabaseConnect.DataRowField(row, "SurveyBrandingName", localFunction);

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);

                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(SurveyBranding.MasterTableID, fieldName, this.SurveyBrandingID, fieldValue);
        }
        public static void Update(int surveyBrandingID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBranding surveyBranding = new SurveyBranding(surveyBrandingID);
            surveyBranding.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBranding_Process";
                data.AddParam("@Type", "survey-branding-add");
                data.AddParam("@UserName", Functions.CurrentUser());
                data.AddParam("@SurveyBrandingName", this.SurveyBrandingName);
                this.SurveyBrandingID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyBrandingID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.SurveyBrandingID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding Survey Branding");
            }

        }
        public static string Remove(int surveyBrandingID)
        {
            CMM.SurveyBranding surveyBranding = new CMM.SurveyBranding(surveyBrandingID);
            return surveyBranding.Remove();
        }
        public string Remove()
        {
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
                fieldID = AdminField.GetFieldID(CMM.SurveyBranding.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBrandingID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        /*************************************************************************/
        public static SurveyBranding[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBranding[] list = null;
            int counter = 0;
            string localFunction = "SurveyBranding.List()";

            try
            {

                data.StoredProcedure = "SurveyBranding_Process";
                data.AddParam("@Type", "survey-branding-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBranding[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBranding();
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
        public static DropDownData[] DropDownList(SurveyBranding[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBranding.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                SurveyBranding surveyBranding = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyBranding.SurveyBrandingID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyBranding.SurveyBrandingName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static string CreateStyleSheet(int surveyBrandingID)
        {

            string backGroundColor = "#000000";
            string fontColor = "#FFFFFF";

            string cssStyle = "";

            cssStyle += "<style>";
            cssStyle += "#survey-data {border: medium solid " + backGroundColor + " !important; color: " + fontColor + " !important}";
            cssStyle += ".survey-footer {background-color: " + backGroundColor + " !important; color: " + fontColor + " !important}";
            cssStyle += ".survey-header {background-color: " + backGroundColor + " !important; color: " + fontColor + " !important}";
            cssStyle += "</style>";

            return "";
        }
        /*************************************************************************/
    }
}
