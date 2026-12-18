using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterQuestion
    {
        /*************************************************************************/
        public const int MasterTableID = 664;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterQuestionID = 0;
        public int SurveyBengalMasterQuestionTypeID = 0;
        public int SurveyBengalMasterResponseGroupID = 0;

        public string EnglishQuestionText = "";
        public string SpanishQuestionText = "";
        public bool HideQuestion = false;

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
        public SurveyBengalMasterQuestion()
        {
        }
        public SurveyBengalMasterQuestion(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterQuestion(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestion_Process";
                data.AddParam("@Type", "survey-bengal-master-question-information");
                data.AddParam("@SurveyBengalMasterQuestionID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterQuestion.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionID", localFunction));
                this.SurveyBengalMasterQuestionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionTypeID", localFunction));
                this.SurveyBengalMasterResponseGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterResponseGroupID", localFunction));
                this.EnglishQuestionText = DatabaseConnect.DataRowField(row, "EnglishQuestionText", localFunction);
                this.SpanishQuestionText = DatabaseConnect.DataRowField(row, "SpanishQuestionText", localFunction);
                this.HideQuestion = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideQuestion", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalMasterQuestion.MasterTableID, fieldName, this.SurveyBengalMasterQuestionID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterQuestion record = new SurveyBengalMasterQuestion(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestion_Process";
                data.AddParam("@Type", "survey-bengal-master-question-add");
                data.AddParam("@EnglishQuestionText", this.EnglishQuestionText);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterQuestionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalMasterQuestion record = new SurveyBengalMasterQuestion(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterQuestion.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterQuestionID, fieldID);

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
        public static CMM.SurveyBengalMasterQuestion Find(SurveyBengalMasterQuestion[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterQuestion checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterQuestionID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterQuestion dispositionCode = new SurveyBengalMasterQuestion();
            dispositionCode.EnglishQuestionText = "N/A";
            return dispositionCode;
        }
        public static SurveyBengalMasterQuestion[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterQuestion[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterQuestion.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestion_Process";
                data.AddParam("@Type", "survey-bengal-master-question-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterQuestion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterQuestion();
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
        public static DropDownData[] DropDownList(SurveyBengalMasterQuestion[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterQuestion.List();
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
                SurveyBengalMasterQuestion SurveyBengalMasterQuestion = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterQuestion.SurveyBengalMasterQuestionID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterQuestion.EnglishQuestionText;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
