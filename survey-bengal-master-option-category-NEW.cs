using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterOptionCategory
    {
        /*************************************************************************/
        public const int MasterTableID = 682;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterOptionCategoryID = 0;
        public int SurveyBengalMasterOptionID = 0;
        public int SurveyBengalMasterCategoryID = 0;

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
        public SurveyBengalMasterOptionCategory()
        {
        }
        public SurveyBengalMasterOptionCategory(int surveyBengalMasterOptionCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterOptionCategory(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-option-category-information");
                data.AddParam("@SurveyBengalMasterOptionCategoryID", surveyBengalMasterOptionCategoryID);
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
            string localFunction = "SurveyBengalMasterOptionCategory.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterOptionCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionCategoryID", localFunction));
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
                this.SurveyBengalMasterCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterCategoryID", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalMasterOptionCategory.MasterTableID, fieldName, this.SurveyBengalMasterOptionCategoryID, fieldValue);
        }
        public static void Update(int surveyBengalMasterOptionCategoryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterOptionCategory record = new SurveyBengalMasterOptionCategory(surveyBengalMasterOptionCategoryID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "SurveyBengalMasterOptionCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-option-category-add");
                data.AddParam("@SurveyBengalMasterOptionID", this.SurveyBengalMasterOptionID);
                data.AddParam("@SurveyBengalMasterCategoryID", this.SurveyBengalMasterCategoryID);
                this.SurveyBengalMasterOptionCategoryID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterOptionCategoryID.ToString());
        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "SurveyBengalMasterOptionCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-option-category-remove");
                data.AddParam("@SurveyBengalMasterOptionCategoryID", this.SurveyBengalMasterOptionCategoryID);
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
        public static void Remove(int surveyBengalMasterOptionCategoryID)
        {
            SurveyBengalMasterOptionCategory record = new SurveyBengalMasterOptionCategory(surveyBengalMasterOptionCategoryID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterOptionCategory.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterOptionCategoryID, fieldID);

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
        public static CMM.SurveyBengalMasterOptionCategory Find(SurveyBengalMasterOptionCategory[] codeList, int surveyBengalMasterOptionCategoryID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterOptionCategory checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterOptionCategoryID == surveyBengalMasterOptionCategoryID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterOptionCategory record = new SurveyBengalMasterOptionCategory();
            return record;
        }
        public static SurveyBengalMasterOptionCategory[] List(int surveyBengalMasterOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOptionCategory[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOptionCategory.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-option-category-list");
                data.AddParam("@SurveyBengalMasterOptionID", surveyBengalMasterOptionID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOptionCategory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOptionCategory();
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

        public static SurveyBengalMasterOptionCategory[] ListAll()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOptionCategory[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOptionCategory.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOptionCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-option-category-list-all");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOptionCategory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOptionCategory();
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
    }
}
