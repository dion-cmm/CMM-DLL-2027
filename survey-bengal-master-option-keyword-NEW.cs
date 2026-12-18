using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterOptionKeyword
    {
        /*************************************************************************/
        public const int MasterTableID = 683;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterOptionKeywordID = 0;
        public int SurveyBengalMasterOptionID = 0;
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
        public SurveyBengalMasterOptionKeyword()
        {
        }
        public SurveyBengalMasterOptionKeyword(int surveyBengalMasterOptionKeywordID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterOptionKeyword(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-option-keyword-information");
                data.AddParam("@SurveyBengalMasterOptionKeywordID", surveyBengalMasterOptionKeywordID);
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
            string localFunction = "SurveyBengalMasterOptionKeyword.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterOptionKeywordID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionKeywordID", localFunction));
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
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
            CMM.Data.UpdateField(SurveyBengalMasterOptionKeyword.MasterTableID, fieldName, this.SurveyBengalMasterOptionKeywordID, fieldValue);
        }
        public static void Update(int surveyBengalMasterOptionKeywordID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterOptionKeyword record = new SurveyBengalMasterOptionKeyword(surveyBengalMasterOptionKeywordID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-option-keyword-add");
                data.AddParam("@SurveyBengalMasterOptionID", this.SurveyBengalMasterOptionID);
                data.AddParam("@Keyword", this.Keyword);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterOptionKeywordID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterOptionKeywordID.ToString());
        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-option-keyword-remove");
                data.AddParam("@SurveyBengalMasterOptionKeywordID", this.SurveyBengalMasterOptionKeywordID);
                data.Execute();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void Remove(int surveyBengalMasterOptionKeywordID)
        {
            SurveyBengalMasterOptionKeyword record = new SurveyBengalMasterOptionKeyword(surveyBengalMasterOptionKeywordID);
            record.Remove();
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterOptionKeyword.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterOptionKeywordID, fieldID);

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
        public static CMM.SurveyBengalMasterOptionKeyword Find(SurveyBengalMasterOptionKeyword[] codeList, int surveyBengalMasterOptionKeywordID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterOptionKeyword checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterOptionKeywordID == surveyBengalMasterOptionKeywordID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterOptionKeyword record = new SurveyBengalMasterOptionKeyword();
            return record;
        }
        public static SurveyBengalMasterOptionKeyword[] List(int surveyBengalMasterOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOptionKeyword[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOptionKeyword.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionKeyword_Process";
                data.AddParam("@Type", "survey-bengal-master-option-keyword-list");
                data.AddParam("@SurveyBengalMasterOptionID", surveyBengalMasterOptionID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOptionKeyword[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOptionKeyword();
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
