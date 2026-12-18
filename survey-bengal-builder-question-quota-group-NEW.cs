using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalBuilderQuotaGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 679;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalBuilderQuotaGroupID = 0;
        public int ProjectID = 0;
        public string QuotaGroupName = "";
        public int SurveyBengalBuilderQuestionID = 0;
        public int ShowOrder = 0;
        public bool CounterQuota = false;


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
        public SurveyBengalBuilderQuotaGroup()
        {
        }
        public SurveyBengalBuilderQuotaGroup(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalBuilderQuotaGroup(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuotaGroup_Process";
                data.AddParam("@Type", "survey-bengal-builder-quota-group-information");
                data.AddParam("@SurveyBengalBuilderQuotaGroupID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalBuilderQuotaGroup.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalBuilderQuotaGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuotaGroupID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.SurveyBengalBuilderQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderQuestionID", localFunction));
                this.QuotaGroupName = DatabaseConnect.DataRowField(row, "QuotaGroupName", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.CounterQuota = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CounterQuota", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalBuilderQuotaGroup.MasterTableID, fieldName, this.SurveyBengalBuilderQuotaGroupID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalBuilderQuotaGroup record = new SurveyBengalBuilderQuotaGroup(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuotaGroup_Process";
                data.AddParam("@Type", "survey-bengal-builder-quota-group-add");
                //data.AddParam("@SurveyBengalBuilderQuotaGroupSpanishText", this.SurveyBengalBuilderQuotaGroupSpanishText);
                ///data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalBuilderQuotaGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuotaGroupID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalBuilderQuotaGroupID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalBuilderQuotaGroup record = new SurveyBengalBuilderQuotaGroup(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalBuilderQuotaGroup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalBuilderQuotaGroupID, fieldID);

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
        public static CMM.SurveyBengalBuilderQuotaGroup Find(SurveyBengalBuilderQuotaGroup[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalBuilderQuotaGroup checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalBuilderQuotaGroupID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalBuilderQuotaGroup record = new SurveyBengalBuilderQuotaGroup();
            return record;
        }
        public static SurveyBengalBuilderQuotaGroup[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalBuilderQuotaGroup[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalBuilderQuotaGroup.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalBuilderQuotaGroup_Process";
                data.AddParam("@Type", "survey-bengal-builder-quota-group-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalBuilderQuotaGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalBuilderQuotaGroup();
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
        public static DropDownData[] DropDownList(SurveyBengalBuilderQuotaGroup[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalBuilderQuotaGroup.List();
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
                SurveyBengalBuilderQuotaGroup SurveyBengalBuilderQuotaGroup = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalBuilderQuotaGroup.SurveyBengalBuilderQuotaGroupID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalBuilderQuotaGroup.SurveyBengalBuilderQuotaGroupName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
