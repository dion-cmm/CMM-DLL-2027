using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterQuestionType
    {
        /*************************************************************************/
        public const int MasterTableID = 662;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterQuestionTypeID = 0;
        public string QuestionTypeName = "";
        public bool HasData = false;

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
        public SurveyBengalMasterQuestionType()
        {
        }
        public SurveyBengalMasterQuestionType(int surveyMasterQuestionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterQuestionType(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionType_Process";
                data.AddParam("@Type", "survey-bengal-master-question-type-information");
                data.AddParam("@SurveyBengalMasterQuestionTypeID", surveyMasterQuestionTypeID);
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
            string localFunction = "SurveyBengalMasterQuestionType.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterQuestionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionTypeID", localFunction));
                this.QuestionTypeName = DatabaseConnect.DataRowField(row, "QuestionTypeName", localFunction);
                this.HasData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasData", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalMasterQuestionType.MasterTableID, fieldName, this.SurveyBengalMasterQuestionTypeID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterQuestionType record = new SurveyBengalMasterQuestionType(surveyMasterQuestionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionType_Process";
                data.AddParam("@Type", "survey-bengal-master-question-type-add");
                data.AddParam("@QuestionTypeName", this.QuestionTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterQuestionTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionTypeID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionTypeID.ToString());
        }
        public static string Remove(int surveyMasterQuestionTypeID)
        {
            SurveyBengalMasterQuestionType record = new SurveyBengalMasterQuestionType(surveyMasterQuestionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterQuestionType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterQuestionTypeID, fieldID);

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
        public static CMM.SurveyBengalMasterQuestionType Find(SurveyBengalMasterQuestionType[] codeList, int surveyMasterQuestionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterQuestionType checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterQuestionTypeID == surveyMasterQuestionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterQuestionType dispositionCode = new SurveyBengalMasterQuestionType();
            dispositionCode.QuestionTypeName = "N/A";
            return dispositionCode;
        }
        public static SurveyBengalMasterQuestionType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterQuestionType[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterQuestionType.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionType_Process";
                data.AddParam("@Type", "survey-bengal-master-question-type-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterQuestionType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterQuestionType();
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
        public static DropDownData[] DropDownList(SurveyBengalMasterQuestionType[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterQuestionType.List();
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
                SurveyBengalMasterQuestionType SurveyBengalMasterQuestionType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterQuestionType.SurveyBengalMasterQuestionTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterQuestionType.QuestionTypeName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
