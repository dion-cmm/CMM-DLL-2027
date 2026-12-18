using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterQuestionParam
    {
        /*************************************************************************/
        public const int MasterTableID = 686;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterQuestionParamID = 0;
        public int SurveyBengalMasterQuestionID = 0;
        public string ParamName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        //valid record
        public bool ValidRecord = false;

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public SurveyBengalMasterQuestionParam()
        {
        }
        public SurveyBengalMasterQuestionParam(int surveyBengalMasterQuestionParamID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterQuestionParam(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-master-question-param-information");
                data.AddParam("@SurveyBengalMasterQuestionParamID", surveyBengalMasterQuestionParamID);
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
            string localFunction = "SurveyBengalMasterQuestionParam.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterQuestionParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionParamID", localFunction));
                this.SurveyBengalMasterQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionID", localFunction));
                this.ParamName = DatabaseConnect.DataRowField(row, "ParamName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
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
            CMM.Data.UpdateField(SurveyBengalMasterQuestionParam.MasterTableID, fieldName, this.SurveyBengalMasterQuestionParamID, fieldValue);
        }
        public static void Update(int surveyBengalMasterQuestionParamID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterQuestionParam record = new SurveyBengalMasterQuestionParam(surveyBengalMasterQuestionParamID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "SurveyBengalMasterQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-master-question-param-add");
                data.AddParam("@SurveyBengalMasterQuestionID", this.SurveyBengalMasterQuestionID);
                data.AddParam("@ParamName", this.ParamName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterQuestionParamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionParamID.ToString());
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "SurveyBengalMasterQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-master-question-param-remove");
                data.AddParam("@SurveyBengalMasterQuestionParamID", this.SurveyBengalMasterQuestionParamID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, "good");
        }
        public static string Remove(int surveyBengalMasterQuestionParamID)
        {
            SurveyBengalMasterQuestionParam record = new SurveyBengalMasterQuestionParam(surveyBengalMasterQuestionParamID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterQuestionParam.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterQuestionParamID, fieldID);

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
        public static CMM.SurveyBengalMasterQuestionParam Find(SurveyBengalMasterQuestionParam[] codeList, int surveyBengalMasterQuestionParamID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterQuestionParam checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterQuestionParamID == surveyBengalMasterQuestionParamID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterQuestionParam record = new SurveyBengalMasterQuestionParam();
            return record;
        }
        public static SurveyBengalMasterQuestionParam[] ListByMasterQuestion(int surveyBengalMasterQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterQuestionParam[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterQuestionParam.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-master-question-param-list-by-master-question");
                data.AddParam("@SurveyBengalMasterQuestionID", surveyBengalMasterQuestionID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterQuestionParam[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterQuestionParam();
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
        public static SurveyBengalMasterQuestionParam[] ListByMasterOption(int surveyBengalMasterOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterQuestionParam[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterQuestionParam.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-master-question-param-list-by-option");
                data.AddParam("@SurveyBengalMasterOptionID", surveyBengalMasterOptionID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterQuestionParam[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterQuestionParam();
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
        /*************************************************************************/


        public static void AutoGenerate(int surveyBengalMasterQuestionID)
        {
            CMM.SurveyBengalMasterQuestion masterQuestion = new SurveyBengalMasterQuestion(surveyBengalMasterQuestionID);
            AutoGenerate(masterQuestion.SurveyBengalMasterQuestionID, masterQuestion.EnglishQuestionText);
            AutoGenerate(masterQuestion.SurveyBengalMasterQuestionID, masterQuestion.SpanishQuestionText);

        }
        public static void AutoGenerate(int surveyBengalMasterQuestionID, string questionText)
        {
            if (string.IsNullOrEmpty(questionText))
            {
                return;
            }

            bool continueProcess = true;

            while (continueProcess)
            {
                int findLocation = Functions.FindStringLocation(questionText, "{");
                if (findLocation == -1)
                {
                    continueProcess = false;
                    break;
                }

                questionText = Functions.cmm_right(questionText, questionText.Length - findLocation);
                if (questionText.Length > 0 )
                {
                    findLocation = Functions.FindStringLocation(questionText, "}");
                    if (findLocation >= 0)
                    {
                        string paramName = Functions.cmm_left(questionText, findLocation + 1);

                        if (paramName.Length > 2)
                        {
                            SurveyBengalMasterQuestionParam addParam = new SurveyBengalMasterQuestionParam();
                            addParam.SurveyBengalMasterQuestionID = surveyBengalMasterQuestionID;
                            addParam.ParamName = paramName;                            
                            addParam.Add();
                        }
                        questionText = Functions.cmm_cstr(Functions.cmm_replace(questionText, paramName, ""));
                       

                    }
                }
            }
        }

        public static bool ParamExists(CMM.SurveyBengalMasterQuestion masterQuestion, string paramName)
        {

            int findLocation = Functions.FindStringLocation(masterQuestion.EnglishQuestionText, paramName);
            if (findLocation >= 0)
            {
                return true;
            }
             findLocation = Functions.FindStringLocation(masterQuestion.SpanishQuestionText, paramName);
            if (findLocation >= 0)
            {
                return true;
            }


            return false;

        }
    }
}
