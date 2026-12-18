using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterResponseGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 665;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterResponseGroupID = 0;

        public string GroupName = "";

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
        public SurveyBengalMasterResponseGroup()
        {
        }
        public SurveyBengalMasterResponseGroup(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterResponseGroup(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroup_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-information");
                data.AddParam("@SurveyBengalMasterResponseGroupID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterResponseGroup.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterResponseGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterResponseGroupID", localFunction));
                this.GroupName = DatabaseConnect.DataRowField(row, "GroupName", localFunction);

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
            CMM.Data.UpdateField(SurveyBengalMasterResponseGroup.MasterTableID, fieldName, this.SurveyBengalMasterResponseGroupID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterResponseGroup record = new SurveyBengalMasterResponseGroup(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroup_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-add");
                data.AddParam("@GroupName", this.GroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterResponseGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseGroupID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseGroupID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalMasterResponseGroup record = new SurveyBengalMasterResponseGroup(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterResponseGroup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterResponseGroupID, fieldID);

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
        public static CMM.SurveyBengalMasterResponseGroup Find(SurveyBengalMasterResponseGroup[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterResponseGroup checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterResponseGroupID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterResponseGroup dispositionCode = new SurveyBengalMasterResponseGroup();
            dispositionCode.GroupName = "N/A";
            return dispositionCode;
        }
        public static SurveyBengalMasterResponseGroup[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterResponseGroup[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterResponseGroup.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroup_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterResponseGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterResponseGroup();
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
        public static DropDownData[] DropDownList(SurveyBengalMasterResponseGroup[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterResponseGroup.List();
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
                SurveyBengalMasterResponseGroup SurveyBengalMasterResponseGroup = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterResponseGroup.SurveyBengalMasterResponseGroupID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterResponseGroup.GroupName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
