using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyStyle
    {
        /*************************************************************************/
        public const int MasterTableID = 586;
        /*************************************************************************/

        /*************************************************************************/
        public int SurveyStyleID = 0;
        public string SurveyStyleName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public string BodyBackgroundColor = "";
        public string CardHeaderBackgroundColor = "";
        public string CardHeaderFontColor = "";
        public string CardBorderColor = "";
        public string CardBodyBackgroundColor = "";
        public string CardBodyFontColor = "";
        public string SurveyButtonBackgroundColor = "";
        public string SurveyButtonFontColor = "";
        public string SurveyButtonBorderColor = "";
        public string SurveyButtonHoverBackgroundColor = "";
        public string SurveyButtonHoverFontColor = "";
        public string SurveyButtonHoverBorderColor = "";
        public string DefaultButtonBackgroundColor = "";
        public string DefaultButtonFontColor = "";
        public string DefaultButtonBorderColor = "";
        public string ProgressBarBackgroundColor = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public SurveyStyle()
        {
        }
        public SurveyStyle(int surveyStyleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyStyle(int)";
            try
            {

                data.StoredProcedure = "SurveyStyle_Process";
                data.AddParam("@Type", "survey-style-information");
                data.AddParam("@SurveyStyleID", surveyStyleID);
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
            string localFunction = "SurveyStyle.LoadRecord(" + function + ")";
            try
            {
                this.SurveyStyleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyStyleID", localFunction));
                this.SurveyStyleName = DatabaseConnect.DataRowField(row, "SurveyStyleName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.BodyBackgroundColor = DatabaseConnect.DataRowField(row, "BodyBackgroundColor", localFunction);
                this.CardHeaderBackgroundColor = DatabaseConnect.DataRowField(row, "CardHeaderBackgroundColor", localFunction);
                this.CardHeaderFontColor = DatabaseConnect.DataRowField(row, "CardHeaderFontColor", localFunction);
                this.CardBorderColor = DatabaseConnect.DataRowField(row, "CardBorderColor", localFunction);
                this.CardBodyBackgroundColor = DatabaseConnect.DataRowField(row, "CardBodyBackgroundColor", localFunction);
                this.CardBodyFontColor = DatabaseConnect.DataRowField(row, "CardBodyFontColor", localFunction);
                this.SurveyButtonBackgroundColor = DatabaseConnect.DataRowField(row, "SurveyButtonBackgroundColor", localFunction);
                this.SurveyButtonFontColor = DatabaseConnect.DataRowField(row, "SurveyButtonFontColor", localFunction);
                this.SurveyButtonBorderColor = DatabaseConnect.DataRowField(row, "SurveyButtonBorderColor", localFunction);
                this.SurveyButtonHoverBackgroundColor = DatabaseConnect.DataRowField(row, "SurveyButtonHoverBackgroundColor", localFunction);
                this.SurveyButtonHoverFontColor = DatabaseConnect.DataRowField(row, "SurveyButtonHoverFontColor", localFunction);
                this.SurveyButtonHoverBorderColor = DatabaseConnect.DataRowField(row, "SurveyButtonHoverBorderColor", localFunction);
                this.DefaultButtonBackgroundColor = DatabaseConnect.DataRowField(row, "DefaultButtonBackgroundColor", localFunction);
                this.DefaultButtonFontColor = DatabaseConnect.DataRowField(row, "DefaultButtonFontColor", localFunction);
                this.DefaultButtonBorderColor = DatabaseConnect.DataRowField(row, "DefaultButtonBorderColor", localFunction);
                this.ProgressBarBackgroundColor = DatabaseConnect.DataRowField(row, "ProgressBarBackgroundColor", localFunction);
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
            CMM.Data.UpdateField(SurveyStyle.MasterTableID, fieldName, this.SurveyStyleID, fieldValue);
        }
        public static void Update(int surveyStyleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyStyle surveyStyle = new SurveyStyle(surveyStyleID);
            surveyStyle.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyStyle_Process";
                data.AddParam("@Type", "survey-style-add");
                data.AddParam("@SurveyStyleName", this.SurveyStyleName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyStyleID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyStyleID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyStyleID.ToString());
        }
        public static string Remove(int surveyStyleID)
        {
            SurveyStyle surveyStyle = new SurveyStyle(surveyStyleID);
            return surveyStyle.Remove();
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
                fieldID = AdminField.GetFieldID(CMM.SurveyStyle.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyStyleID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /*************************************************************************/

        public static SurveyStyle[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyStyle[] list = null;
            int counter = 0;
            string localFunction = "SurveyStyle.List()";

            try
            {

                data.StoredProcedure = "SurveyStyle_Process";
                data.AddParam("@Type", "survey-style-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyStyle[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyStyle();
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
        public static DropDownData[] DropDownList(SurveyStyle[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyStyle.List();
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
                SurveyStyle surveyStyle = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyStyle.SurveyStyleID.ToString();
                dropDownList[recordCounter].DropDownDescription = surveyStyle.SurveyStyleName;
                recordCounter++;
            }

            return dropDownList;

        }


        /*************************************************************************/
    }
}
