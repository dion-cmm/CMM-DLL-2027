using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalBuilderFilterOptionParam
    {
        /*************************************************************************/
        public const int MasterTableID = 676;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalBuilderFilterOptionParamID = 0;
        public int SurveyBengalBuilderFilterOptionID = 0;

        //valid record
        public bool ValidRecord = false;

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public SurveyBengalBuilderFilterOptionParam()
        {
        }
        public SurveyBengalBuilderFilterOptionParam(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalBuilderFilterOptionParam(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOptionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-information");
                data.AddParam("@SurveyBengalBuilderFilterOptionParamID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalBuilderFilterOptionParam.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalBuilderFilterOptionParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderFilterOptionParamID", localFunction));
                this.SurveyBengalBuilderFilterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderFilterOptionID", localFunction));
                this.SurveyBengalBuilderFilterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderFilterOptionID", localFunction));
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
            CMM.Data.UpdateField(SurveyBengalBuilderFilterOptionParam.MasterTableID, fieldName, this.SurveyBengalBuilderFilterOptionParamID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalBuilderFilterOptionParam record = new SurveyBengalBuilderFilterOptionParam(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOptionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-add");
                //data.AddParam("@SurveyBengalBuilderFilterOptionParamSpanishText", this.SurveyBengalBuilderFilterOptionParamSpanishText);
                ///data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalBuilderFilterOptionParamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderFilterOptionParamID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderFilterOptionParamID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalBuilderFilterOptionParam record = new SurveyBengalBuilderFilterOptionParam(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalBuilderFilterOptionParam.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalBuilderFilterOptionParamID, fieldID);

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
        public static CMM.SurveyBengalBuilderFilterOptionParam Find(SurveyBengalBuilderFilterOptionParam[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalBuilderFilterOptionParam checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalBuilderFilterOptionParamID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalBuilderFilterOptionParam record = new SurveyBengalBuilderFilterOptionParam();
            return record;
        }
        public static SurveyBengalBuilderFilterOptionParam[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalBuilderFilterOptionParam[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalBuilderFilterOptionParam.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOptionParam_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalBuilderFilterOptionParam[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalBuilderFilterOptionParam();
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
        public static DropDownData[] DropDownList(SurveyBengalBuilderFilterOptionParam[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalBuilderFilterOptionParam.List();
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
                SurveyBengalBuilderFilterOptionParam SurveyBengalBuilderFilterOptionParam = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalBuilderFilterOptionParam.SurveyBengalBuilderFilterOptionParamID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalBuilderFilterOptionParam.SurveyBengalBuilderFilterOptionParamName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
