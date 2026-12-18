using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalBuilderQuestionParam
    {
        /*************************************************************************/
        public const int MasterTableID = 677;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalBuilderQuestionParamID = 0;
        public int SurveyBengalBuilderQuestionID = 0;
        public string QuestionParamName = "";
        public int SurveyBengalMasterOptionID = 0;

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
        public SurveyBengalBuilderQuestionParam()
        {
        }
        public SurveyBengalBuilderQuestionParam(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalBuilderQuestionParam(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-information");
                data.AddParam("@SurveyBengalBuilderQuestionParamID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalBuilderQuestionParam.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalBuilderQuestionParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuestionParamID", localFunction));
                this.SurveyBengalBuilderQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuestionID", localFunction));
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
                this.QuestionParamName = DatabaseConnect.DataRowField(row, "QuestionParamName", localFunction);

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
            CMM.Data.UpdateField(SurveyBengalBuilderQuestionParam.MasterTableID, fieldName, this.SurveyBengalBuilderQuestionParamID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalBuilderQuestionParam record = new SurveyBengalBuilderQuestionParam(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-add");
                //data.AddParam("@SurveyBengalBuilderQuestionParamSpanishText", this.SurveyBengalBuilderQuestionParamSpanishText);
                ///data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalBuilderQuestionParamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuestionParamID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuestionParamID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalBuilderQuestionParam record = new SurveyBengalBuilderQuestionParam(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalBuilderQuestionParam.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalBuilderQuestionParamID, fieldID);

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
        public static CMM.SurveyBengalBuilderQuestionParam Find(SurveyBengalBuilderQuestionParam[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalBuilderQuestionParam checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalBuilderQuestionParamID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalBuilderQuestionParam record = new SurveyBengalBuilderQuestionParam();
            return record;
        }
        public static SurveyBengalBuilderQuestionParam[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalBuilderQuestionParam[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalBuilderQuestionParam.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuestionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalBuilderQuestionParam[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalBuilderQuestionParam();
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
        public static DropDownData[] DropDownList(SurveyBengalBuilderQuestionParam[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalBuilderQuestionParam.List();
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
                SurveyBengalBuilderQuestionParam SurveyBengalBuilderQuestionParam = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalBuilderQuestionParam.SurveyBengalBuilderQuestionParamID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalBuilderQuestionParam.SurveyBengalBuilderQuestionParamName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
