using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class SurveyBengalMasterOption
    {
        /*************************************************************************/
        public const int MasterTableID = 681;
        //6.15.26
        /*************************************************************************/

        /*************************************************************************/
        // VARIABLES
        /*************************************************************************/
        #region
        public int SurveyBengalMasterOptionID = 0;
        public string EnglishTextDisplay = "";
        public string SpanishTextDisplay = "";
        public string OptionalText = "";
        public string ExportText = "";

        public bool UsedForQuestions = false;
        public bool UsedForResponseList = false;

        public int CMMStationID = 0;
        public int CMMMarketID = 0;
        public int ArtistID = 0;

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
        public SurveyBengalMasterOption()
        {
        }
        public SurveyBengalMasterOption(int surveyMasterQuestionOptionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SurveyBengalMasterOption(int)";
            try
            {

                data.StoredProcedure = "SurveyBengalMasterOption_Process";
                data.AddParam("@Type", "survey-bengal-master-option-information");
                data.AddParam("@SurveyBengalMasterOptionID", surveyMasterQuestionOptionTypeID);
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
            string localFunction = "SurveyBengalMasterOption.LoadRecord(" + function + ")";
            try
            {
                this.SurveyBengalMasterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBengalMasterOptionID", localFunction));
                this.EnglishTextDisplay = DatabaseConnect.DataRowField(row, "EnglishTextDisplay", localFunction);
                this.SpanishTextDisplay = DatabaseConnect.DataRowField(row, "SpanishTextDisplay", localFunction);
                this.OptionalText = DatabaseConnect.DataRowField(row, "OptionalText", localFunction);
                this.ExportText = DatabaseConnect.DataRowField(row, "ExportText", localFunction);

                this.UsedForQuestions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UsedForQuestions", localFunction));
                this.UsedForResponseList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UsedForResponseList", localFunction));

                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.ArtistID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ArtistID", localFunction));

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
            CMM.Data.UpdateField(SurveyBengalMasterOption.MasterTableID, fieldName, this.SurveyBengalMasterOptionID, fieldValue);
        }
        public static void Update(int surveyMasterQuestionOptionTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyBengalMasterOption record = new SurveyBengalMasterOption(surveyMasterQuestionOptionTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOption_Process";
                data.AddParam("@Type", "survey-bengal-master-option-add");
                data.AddParam("@EnglishTextDisplay", this.EnglishTextDisplay);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyBengalMasterOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterOptionID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.SurveyBengalMasterOptionID.ToString());
        }
        public static string Remove(int surveyMasterQuestionOptionTypeID)
        {
            SurveyBengalMasterOption record = new SurveyBengalMasterOption(surveyMasterQuestionOptionTypeID);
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
                fieldID = AdminField.GetFieldID(SurveyBengalMasterOption.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyBengalMasterOptionID, fieldID);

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
        public static CMM.SurveyBengalMasterOption Find(SurveyBengalMasterOption[] codeList, int surveyMasterQuestionOptionTypeID)
        {

            for (int counter = 0; counter < codeList.Length; counter++)
            {
                CMM.SurveyBengalMasterOption checkDispositionCode = codeList[counter];
                if (checkDispositionCode.SurveyBengalMasterOptionID == surveyMasterQuestionOptionTypeID)
                {
                    return checkDispositionCode;
                }
            }

            CMM.SurveyBengalMasterOption record = new SurveyBengalMasterOption();
            return record;
        }
        public static SurveyBengalMasterOption[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOption.List()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOption_Process";
                data.AddParam("@Type", "survey-bengal-master-option-list");
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOption();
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

        public static SurveyBengalMasterOption[] ListByCategory(int surveyBengalMasterCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOption.ListByCategory()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOption_Process";
                data.AddParam("@Type", "survey-bengal-master-option-list-by-category");
                data.AddParam("@SurveyBengalMasterCategoryID", surveyBengalMasterCategoryID);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOption();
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
        public static SurveyBengalMasterOption[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyBengalMasterOption[] list = null;
            int counter = 0;
            string localFunction = "SurveyBengalMasterOption.Search()";

            try
            {

                data.StoredProcedure = "SurveyBengalMasterOption_Process";
                data.AddParam("@Type", "survey-bengal-master-option-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                list = new SurveyBengalMasterOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyBengalMasterOption();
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
        public static SurveyBengalMasterOption[] Search(int surveyBengalMasterResponseGroupID, string searchText, int filterCategoryType, string surveyBengalMasterCategoryList)
        {
            //split the categories
            string[] categoryArray = Functions.Split(surveyBengalMasterCategoryList);

            //get search results
            SurveyBengalMasterOption[] searchResultList  = new SurveyBengalMasterOption[0];
            SurveyBengalMasterCategory[] masterCategoryList = new SurveyBengalMasterCategory[0];

            if (!string.IsNullOrEmpty(searchText))
            {
                searchResultList = Search(searchText);
            }
            else
            {
                if (filterCategoryType==2)
                {
                    //get a list of all the categories
                    masterCategoryList = CMM.SurveyBengalMasterCategory.List();

                    for (int categoryCounter = 0; categoryCounter < masterCategoryList.Length; categoryCounter++)
                    {
                        SurveyBengalMasterCategory masterCategory = masterCategoryList[categoryCounter];
                        masterCategory.ValidRecord = false;

                        for (int selectCounter = 0; selectCounter < categoryArray.Length; selectCounter++)
                        {
                            int categoryID = Functions.cmm_cint(categoryArray[selectCounter]);
                            if (categoryID > 0)
                            {
                                if (masterCategory.SurveyBengalMasterCategoryID == categoryID)
                                {
                                    masterCategory.ValidRecord = true;
                                }
                            }
                        }

                    }
                    masterCategoryList = Array.FindAll(masterCategoryList, x => x.ValidRecord);

                    if (masterCategoryList.Length > 0)
                    {
                        searchResultList = SurveyBengalMasterOption.List();
                    }
                }

            }

                //get any current Options
                SurveyBengalMasterResponseGroupOption[] groupOptionList = CMM.SurveyBengalMasterResponseGroupOption.List(surveyBengalMasterResponseGroupID);

            //filter out any records where the option is already in the list
            #region
            for (int counter =  0; counter < searchResultList.Length; counter++)
            {
                CMM.SurveyBengalMasterOption masterOption = searchResultList[counter];
                masterOption.ValidRecord = true;

                for (int optionCounter = 0; optionCounter < groupOptionList.Length; optionCounter++)
                {
                    CMM.SurveyBengalMasterResponseGroupOption groupOption = groupOptionList[optionCounter];
                    if (groupOption.SurveyBengalMasterOptionID == masterOption.SurveyBengalMasterOptionID)
                    {
                        masterOption.ValidRecord = false;
                    }
                }
            }

            searchResultList = Array.FindAll(searchResultList, x => x.ValidRecord);
            #endregion

            //if specific categories
            if (filterCategoryType == 2)
            {

                if (masterCategoryList.Length > 0)
                {
                    SurveyBengalMasterOptionCategory[] optionCategoryList = CMM.SurveyBengalMasterOptionCategory.ListAll();

                    for (int counter = 0; counter < searchResultList.Length; counter++)
                    {
                        CMM.SurveyBengalMasterOption masterOption = searchResultList[counter];
                        masterOption.ValidRecord = false;

                        SurveyBengalMasterOptionCategory[] filteredOptionCategoryList = Array.FindAll(optionCategoryList, x => x.SurveyBengalMasterOptionID == masterOption.SurveyBengalMasterOptionID);

                        bool foundCategory = false;
                        for (int filterCounter = 0; filterCounter < filteredOptionCategoryList.Length; filterCounter++)
                        {
                            CMM.SurveyBengalMasterOptionCategory optionCategory = filteredOptionCategoryList[filterCounter];

                            for (int categoryCounter = 0; categoryCounter < masterCategoryList.Length; categoryCounter++)
                            {
                                CMM.SurveyBengalMasterCategory category = masterCategoryList[categoryCounter];
                                if (category.SurveyBengalMasterCategoryID == optionCategory.SurveyBengalMasterCategoryID)
                                {
                                    foundCategory = true;
                                    break;
                                }
                            }
                        }

                        if (foundCategory)
                        {
                            masterOption.ValidRecord = true;
                        }
                    }
                    searchResultList = Array.FindAll(searchResultList, x => x.ValidRecord);

                }
            }


            return searchResultList;
        }
        public static DropDownData[] DropDownList(SurveyBengalMasterOption[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = SurveyBengalMasterOption.List();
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
                SurveyBengalMasterOption SurveyBengalMasterOption = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = SurveyBengalMasterOption.SurveyBengalMasterOptionID.ToString();
                dropDownList[recordCounter].DropDownDescription = SurveyBengalMasterOption.EnglishTextDisplay;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
    }
}
