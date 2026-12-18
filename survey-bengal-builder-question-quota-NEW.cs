using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalBuilderQuota
    {
        /*************************************************************************/
        public const int MasterTableID = 678;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalBuilderQuotaID = 0;
        public int SurveyBengalBuilderQuotaGroupID = 0;
        public string QuotaName = "";
        public int QuotaTarget = 0;
        public int ShowOrder = 0;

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
        public SurveyBengalBuilderQuota()
        {
        }
        public SurveyBengalBuilderQuota(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalBuilderQuota(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuota_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-quota-information");
                data.AddParam("@SurveyBengalBuilderQuotaID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalBuilderQuota.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalBuilderQuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuotaID", localFunction));
                this.SurveyBengalBuilderQuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuotaGroupID", localFunction));
                this.QuotaTarget = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuotaTarget", localFunction));
                this.QuotaName = DatabaseConnect.DataRowField(row, "QuotaName", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalBuilderQuota.MasterTableID, fieldName, this.SurveyBengalBuilderQuotaID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalBuilderQuota record = new SurveyBengalBuilderQuota(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuota_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-quota-add");
                //data.AddParam("@SurveyBengalBuilderQuotaSpanishText", this.SurveyBengalBuilderQuotaSpanishText);
                ///data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalBuilderQuotaID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuotaID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuotaID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalBuilderQuota record = new SurveyBengalBuilderQuota(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalBuilderQuota.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalBuilderQuotaID, fieldID);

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
        public static CMM.SurveyBengalBuilderQuota Find(SurveyBengalBuilderQuota[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalBuilderQuota checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalBuilderQuotaID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalBuilderQuota record = new SurveyBengalBuilderQuota();
            return record;
        }
        public static SurveyBengalBuilderQuota[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalBuilderQuota[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalBuilderQuota.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuota_Process";
                data.AddParam("@Type", "survey-bengal-builder-question-quota-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalBuilderQuota[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalBuilderQuota();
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
        public static DropDownData[] DropDownList(SurveyBengalBuilderQuota[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalBuilderQuota.List();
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
                SurveyBengalBuilderQuota SurveyBengalBuilderQuota = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalBuilderQuota.SurveyBengalBuilderQuotaID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalBuilderQuota.SurveyBengalBuilderQuotaName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
