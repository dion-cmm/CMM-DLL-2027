using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalBuilderFilterOption
    {
        /*************************************************************************/
        public const int MasterTableID = 675;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalBuilderFilterOptionID = 0;
        public int ProjectID = 0;
        public int SurveyBengalBuilderQuestionID = 0;
        public int SurveyBengalBuilderQuotaID = 0;
        public int SurveyBengalMasterOptionID = 0;

        //valid record
        public bool ValidRecord = false;

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        /*************************************************************************/
        // Loaders
        /*************************************************************************/
        #region
        public SurveyBengalBuilderFilterOption()
        {
        }
        public SurveyBengalBuilderFilterOption(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalBuilderFilterOption(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOption_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-information");
                data.AddParam("@SurveyBengalBuilderFilterOptionID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalBuilderFilterOption.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalBuilderFilterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderFilterOptionID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.SurveyBengalBuilderQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuestionID", localFunction));
                this.SurveyBengalBuilderQuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuotaID", localFunction));
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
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
            CMM.Data.UpdateField(SurveyBengalBuilderFilterOption.MasterTableID, fieldName, this.SurveyBengalBuilderFilterOptionID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalBuilderFilterOption record = new SurveyBengalBuilderFilterOption(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOption_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-add");
                //data.AddParam("@SurveyBengalBuilderFilterOptionSpanishText", this.SurveyBengalBuilderFilterOptionSpanishText);
                ///data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalBuilderFilterOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderFilterOptionID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderFilterOptionID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalBuilderFilterOption record = new SurveyBengalBuilderFilterOption(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalBuilderFilterOption.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalBuilderFilterOptionID, fieldID);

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
        public static CMM.SurveyBengalBuilderFilterOption Find(SurveyBengalBuilderFilterOption[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalBuilderFilterOption checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalBuilderFilterOptionID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalBuilderFilterOption record = new SurveyBengalBuilderFilterOption();
            return record;
        }
        public static SurveyBengalBuilderFilterOption[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalBuilderFilterOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalBuilderFilterOption.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderFilterOption_Process";
                data.AddParam("@Type", "survey-bengal-builder-filter-option-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalBuilderFilterOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalBuilderFilterOption();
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
        public static DropDownData[] DropDownList(SurveyBengalBuilderFilterOption[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalBuilderFilterOption.List();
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
                SurveyBengalBuilderFilterOption SurveyBengalBuilderFilterOption = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalBuilderFilterOption.SurveyBengalBuilderFilterOptionID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalBuilderFilterOption.SurveyBengalBuilderFilterOptionName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
