using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterQuestionKeyword
    {
        /*************************************************************************/
        public const int MasterTableID = 673;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterQuestionKeywordID = 0;
        public int SurveyBengalMasterQuestionID = 0;
        public string Keyword = "";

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
        public SurveyBengalMasterQuestionKeyword()
        {
        }
        public SurveyBengalMasterQuestionKeyword(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterQuestionKeyword(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-question-keyword-information");
                data.AddParam("@SurveyBengalMasterQuestionKeywordID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterQuestionKeyword.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterQuestionKeywordID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionKeywordID", localFunction));

                this.SurveyBengalMasterQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterQuestionID", localFunction));
                this.Keyword = DatabaseConnect.DataRowField(row, "Keyword", localFunction);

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
            CMM.Data.UpdateField(SurveyBengalMasterQuestionKeyword.MasterTableID, fieldName, this.SurveyBengalMasterQuestionKeywordID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterQuestionKeyword record = new SurveyBengalMasterQuestionKeyword(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-question-keyword-add");
                data.AddParam("@SurveyBengalMasterQuestionID", this.SurveyBengalMasterQuestionID);
                data.AddParam("@Keyword", this.Keyword);
                this.SurveyBengalMasterQuestionKeywordID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterQuestionKeywordID.ToString());
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-question-keyword-remove");
                data.AddParam("@SurveyBengalMasterQuestionKeywordID", this.SurveyBengalMasterQuestionKeywordID);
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

            return CMM.JSON.jsonWrite(true, "done");
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalMasterQuestionKeyword record = new SurveyBengalMasterQuestionKeyword(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterQuestionKeyword.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterQuestionKeywordID, fieldID);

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
        public static CMM.SurveyBengalMasterQuestionKeyword Find(SurveyBengalMasterQuestionKeyword[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterQuestionKeyword checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterQuestionKeywordID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterQuestionKeyword record = new SurveyBengalMasterQuestionKeyword();
            return record;
        }
        public static SurveyBengalMasterQuestionKeyword[] List(int surveyBengalMasterQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterQuestionKeyword[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterQuestionKeyword.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterQuestionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-question-keyword-list");
                data.AddParam("@SurveyBengalMasterQuestionID", surveyBengalMasterQuestionID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterQuestionKeyword[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterQuestionKeyword();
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
    }
}
