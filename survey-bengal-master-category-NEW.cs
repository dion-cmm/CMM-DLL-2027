using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterCategory
    {
        /*************************************************************************/
        public const int MasterTableID = 680;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterCategoryID = 0;
        public string MasterCategoryName = "";
        public bool IsMarket = false;
        public bool IsStation = false;
        public bool IsDemo = false;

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
        public SurveyBengalMasterCategory()
        {
        }
        public SurveyBengalMasterCategory(int surveyBengalMasterCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterCategory(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-category-information");
                data.AddParam("@SurveyBengalMasterCategoryID", surveyBengalMasterCategoryID);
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
            string localFunction = "SurveyBengalMasterCategory.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterCategoryID", localFunction));
                this.MasterCategoryName = DatabaseConnect.DataRowField(row, "MasterCategoryName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.IsMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsMarket", localFunction));
                this.IsStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsStation", localFunction));
                this.IsDemo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsDemo", localFunction));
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
            CMM.Data.UpdateField(SurveyBengalMasterCategory.MasterTableID, fieldName, this.SurveyBengalMasterCategoryID, fieldValue);
        }
        public static void Update(int surveyBengalsMasterCategoryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterCategory record = new SurveyBengalMasterCategory(surveyBengalsMasterCategoryID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-category-add");
                data.AddParam("@MasterCategoryName", this.MasterCategoryName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterCategoryID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterCategoryID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterCategoryID.ToString());
        }
        public static string Remove(int surveyBengalsMasterCategoryID)
        {
            SurveyBengalMasterCategory record = new SurveyBengalMasterCategory(surveyBengalsMasterCategoryID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterCategory.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterCategoryID, fieldID);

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
        public static CMM.SurveyBengalMasterCategory Find(SurveyBengalMasterCategory[] codeList, int surveyBengalsMasterCategoryID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterCategory checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterCategoryID == surveyBengalsMasterCategoryID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterCategory record = new SurveyBengalMasterCategory();
            return record;
        }
        public static SurveyBengalMasterCategory[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterCategory[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterCategory.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterCategory_Process";
                data.AddParam("@Type", "survey-bengal-master-category-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterCategory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterCategory();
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
        public static DropDownData[] DropDownList(SurveyBengalMasterCategory[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterCategory.List();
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
                SurveyBengalMasterCategory SurveyBengalMasterCategory = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterCategory.SurveyBengalMasterCategoryID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterCategory.MasterCategoryName;
                recordCounter++;
            }

            return dropDownList;

        }

        
        /*************************************************************************/
    }
}
