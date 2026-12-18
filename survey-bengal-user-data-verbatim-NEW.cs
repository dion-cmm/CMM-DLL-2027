using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalUserDataVerbatim
    {
        /*************************************************************************/
        public const int MasterTableID = 671;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalUserDataVerbatimID = 0;
        public int SurveyBengalUserID = 0;
        public int SurveyBengalBuilderID = 0;
        public string VerbatimAnswer = "";

        public string DateAdded = "";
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
        public SurveyBengalUserDataVerbatim()
        {
        }
        public SurveyBengalUserDataVerbatim(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalUserDataVerbatim(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalUserDataVerbatim_Process";
                data.AddParam("@Type", "survey-bengal-user-data-verbatim-information");
                data.AddParam("@SurveyBengalUserDataVerbatimID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalUserDataVerbatim.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalUserDataVerbatimID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalUserDataVerbatimID", localFunction));
                this.SurveyBengalUserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalUserID", localFunction));
                this.SurveyBengalBuilderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalBuilderID", localFunction));
                this.VerbatimAnswer = DatabaseConnect.DataRowField(row, "VerbatimAnswer", localFunction);

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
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
            CMM.Data.UpdateField(SurveyBengalUserDataVerbatim.MasterTableID, fieldName, this.SurveyBengalUserDataVerbatimID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalUserDataVerbatim record = new SurveyBengalUserDataVerbatim(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalUserDataVerbatim_Process";
                data.AddParam("@Type", "survey-bengal-user-data-verbatim-add");
                this.SurveyBengalUserDataVerbatimID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalUserDataVerbatimID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalUserDataVerbatimID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalUserDataVerbatim record = new SurveyBengalUserDataVerbatim(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalUserDataVerbatim.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalUserDataVerbatimID, fieldID);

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
        public static CMM.SurveyBengalUserDataVerbatim Find(SurveyBengalUserDataVerbatim[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalUserDataVerbatim checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalUserDataVerbatimID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalUserDataVerbatim record = new SurveyBengalUserDataVerbatim();
            return record;
        }
        public static SurveyBengalUserDataVerbatim[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalUserDataVerbatim[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalUserDataVerbatim.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalUserDataVerbatim_Process";
                data.AddParam("@Type", "survey-bengal-user-data-verbatim-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalUserDataVerbatim[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalUserDataVerbatim();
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
        public static DropDownData[] DropDownList(SurveyBengalUserDataVerbatim[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalUserDataVerbatim.List();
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
                SurveyBengalUserDataVerbatim SurveyBengalUserDataVerbatim = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalUserDataVerbatim.SurveyBengalUserDataVerbatimID.ToString();
               // dropDownList[recordCounter].DropDownDescription = SurveyBengalUserDataVerbatim.SurveyBengalUserDataVerbatimName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
