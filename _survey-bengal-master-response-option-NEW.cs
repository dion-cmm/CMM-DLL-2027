using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterResponseOption
    {
        /*************************************************************************/
        public const int MasterTableID = 666;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterResponseOptionID = 0;
        public string OptionValue = "";
        public string EnglishResponseText = "";
        public string SpanishResponseText = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //valid record
        public bool ValidRecord = false;

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public SurveyBengalMasterResponseOption()
        {
        }
        public SurveyBengalMasterResponseOption(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterResponseOption(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-option-information");
                data.AddParam("@SurveyBengalMasterResponseOptionID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterResponseOption.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterResponseOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterResponseOptionID", localFunction));
                this.OptionValue = DatabaseConnect.DataRowField(row, "OptionValue", localFunction);
                this.EnglishResponseText = DatabaseConnect.DataRowField(row, "EnglishResponseText", localFunction);
                this.SpanishResponseText = DatabaseConnect.DataRowField(row, "SpanishResponseText", localFunction);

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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // Add/Update/Remove
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SurveyBengalMasterResponseOption.MasterTableID, fieldName, this.SurveyBengalMasterResponseOptionID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterResponseOption record = new SurveyBengalMasterResponseOption(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-option-add");
                data.AddParam("@EnglishResponseText", this.EnglishResponseText);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterResponseOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseOptionID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseOptionID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionID)
        {
            SurveyBengalMasterResponseOption record = new SurveyBengalMasterResponseOption(surveyMasterQuestionOptionID);
            return record.Remove();
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        // Get The Rendered Data
        /*************************************************************************/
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterResponseOption.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data and return
            //***************************************************************
            string renderedValue = RenderField(fieldID);

            return renderedValue;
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterResponseOptionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }


        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        //List
        /*************************************************************************/
        public static CMM.SurveyBengalMasterResponseOption Find(SurveyBengalMasterResponseOption[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterResponseOption checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterResponseOptionID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterResponseOption record = new SurveyBengalMasterResponseOption();
            return record;
        }
        public static SurveyBengalMasterResponseOption[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterResponseOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterResponseOption.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-option-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterResponseOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterResponseOption();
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
        public static DropDownData[] DropDownList(SurveyBengalMasterResponseOption[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterResponseOption.List();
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
                SurveyBengalMasterResponseOption SurveyBengalMasterResponseOption = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterResponseOption.SurveyBengalMasterResponseOptionID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterResponseOption.SurveyBengalMasterResponseOptionName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
