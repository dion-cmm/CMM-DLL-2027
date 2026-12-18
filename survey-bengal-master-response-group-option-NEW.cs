using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterResponseGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 667;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterResponseGroupOptionID = 0;
        public int SurveyBengalMasterResponseGroupID = 0;
        public int SurveyBengalMasterOptionID = 0;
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
        public SurveyBengalMasterResponseGroupOption()
        {
        }
        public SurveyBengalMasterResponseGroupOption(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterResponseGroupOption(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroupOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-option-information");
                data.AddParam("@SurveyBengalMasterResponseGroupOptionID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterResponseGroupOption.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterResponseGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterResponseGroupOptionID", localFunction));
                this.SurveyBengalMasterResponseGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterResponseGroupID", localFunction));
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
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
            CMM.Data.UpdateField(SurveyBengalMasterResponseGroupOption.MasterTableID, fieldName, this.SurveyBengalMasterResponseGroupOptionID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterResponseGroupOption record = new SurveyBengalMasterResponseGroupOption(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroupOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-option-add");
                data.AddParam("@SurveyBengalMasterResponseGroupID", this.SurveyBengalMasterResponseGroupID);
                data.AddParam("@SurveyBengalMasterOptionID", this.SurveyBengalMasterOptionID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterResponseGroupOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            //now re-order the list
            ReOrder(this.SurveyBengalMasterResponseGroupID);

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseGroupOptionID.ToString());
        }

        public static string Add(int addOptionType, int surveyBengalMasterResponseGroupID, string surveyBengalMasterOptionIDList, string englishTextDisplay)
        {
            CMM.SurveyBengalMasterResponseGroupOption addGroupOption = new SurveyBengalMasterResponseGroupOption();

            switch (addOptionType)
            {
                case 1:   //Add Master Option
                    if (surveyBengalMasterResponseGroupID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "Need To Select A Valid Option");
                    }

                    string[] arrayList = Functions.Split(surveyBengalMasterOptionIDList);
                    for (int counter = 0; counter < arrayList.Length; counter++)
                    {
                        int surveyBengalMasterOptionID = Functions.cmm_cint(arrayList[counter]);
                        if (surveyBengalMasterOptionID > 0)
                        {
                            addGroupOption = new SurveyBengalMasterResponseGroupOption();
                            addGroupOption.SurveyBengalMasterResponseGroupID = surveyBengalMasterResponseGroupID;
                            addGroupOption.SurveyBengalMasterOptionID = surveyBengalMasterOptionID;
                            addGroupOption.Add();
                        }
                    }
                    return CMM.JSON.jsonWrite(true, "Added");
                case 2: //New
                    if (string.IsNullOrEmpty(englishTextDisplay))
                    {
                        return CMM.JSON.jsonWrite(false, "Please Enter Something in the New Option Box");
                    }

                    CMM.SurveyBengalMasterOption addMasterOption = new SurveyBengalMasterOption();
                    addMasterOption.EnglishTextDisplay = englishTextDisplay;
                    addMasterOption.Add();

                    if (addMasterOption.SurveyBengalMasterOptionID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "Option Couldn't Be Added");
                    }

                    addGroupOption = new SurveyBengalMasterResponseGroupOption();
                    addGroupOption.SurveyBengalMasterResponseGroupID = surveyBengalMasterResponseGroupID;
                    addGroupOption.SurveyBengalMasterOptionID = addMasterOption.SurveyBengalMasterOptionID;
                    return addGroupOption.Add();
            }

            return CMM.JSON.jsonWrite(false, "Error! - Shouldn't have gotten here");

        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroupOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-option-remove");
                data.AddParam("@SurveyBengalMasterResponseGroupOptionID", this.SurveyBengalMasterResponseGroupOptionID);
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

            ReOrder(this.SurveyBengalMasterResponseGroupID);


            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterResponseGroupOptionID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalMasterResponseGroupOption record = new SurveyBengalMasterResponseGroupOption(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterResponseGroupOption.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterResponseGroupOptionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }


        #endregion
        /*************************************************************************/
        /*************************************************************************/

        public static SurveyBengalMasterResponseGroupOption[] List(int surveyBengalMasterResponseGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterResponseGroupOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterResponseGroupOption.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroupOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-option-list");
                data.AddParam("@SurveyBengalMasterResponseGroupID", surveyBengalMasterResponseGroupID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterResponseGroupOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterResponseGroupOption();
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

        /*************************************************************************/
        //Re-Order
        /*************************************************************************/
        public static void ReOrder(int surveyBengalMasterResponseGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterResponseGroupOption_Process";
                data.AddParam("@Type", "survey-bengal-master-response-group-option-reorder");
                data.AddParam("@SurveyBengalMasterResponseGroupID", surveyBengalMasterResponseGroupID);
                data.Execute();
            }            
            finally
            {
                data.Dispose();
            }

        }
        public static void ReOrder(int surveyBengalMasterResponseGroupID, string surveyBengalMasterResponseGroupOptionList)
        {

            int showOrder = 0;
            string[] arrayList = Functions.Split(surveyBengalMasterResponseGroupOptionList);

            for (int counter = 0; counter < arrayList.Length; counter++)
            {
                int surveyBengalMasterResponseGroupOptionID = Functions.cmm_cint(arrayList[counter]);
                if (surveyBengalMasterResponseGroupOptionID > 0)
                {
                    showOrder++;
                    CMM.SurveyBengalMasterResponseGroupOption.Update(surveyBengalMasterResponseGroupOptionID, "ShowOrder", showOrder);
                }
            }

            //then just to make sure
            ReOrder(surveyBengalMasterResponseGroupID);
        }

    }
}
