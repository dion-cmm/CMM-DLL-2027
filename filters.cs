using System;
using System.Data;

namespace CMM
{
    public class Filters //ResearchFMOptions
    {
        #region
        private int MasterTableID = 123;


        public int SurveyOptionID = 0;
        public int ProjectID = 0;
        public int SurveyQuestionID = 0;
        public int SurveyQuotaID = 0;
        public int SurveyQuestionResponseID = 0;
        public int SurveyOptionsParamID = 0;
        public int SurveyQuestionParamID = 0;
        public int SurveyRoomID = 0;
        public int SurveyAuditionDefinitionID = 0;

        public int ProcessType = 0;
        public FilterOptions[] FilterOptions = null;

        public bool ParamsLoaded = false;
        public int TempCopySurveyOptionID = 0;


        public bool ValidRecord = false;

        #endregion

       
        #region

        public Filters()
        {
        }

        public Filters(int surveyOptionID)
        {
            this.Load(surveyOptionID);
        }

        #endregion 

        private void Load(int surveyOptionID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoption-innformation");
                data.AddParam("@SurveyOptionID", surveyOptionID);
                dt = data.GetData(true, "Filters.Load");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Filters.Load", Functions.WebsiteRootLocation());
                log.AddNote("surveyOptionID", surveyOptionID);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyOptionID", "Filters.LoadData"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "Filters.LoadData"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", "Filters.LoadData"));
                this.SurveyQuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuotaID", "Filters.LoadData"));
                this.SurveyQuestionResponseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionResponseID", "Filters.LoadData"));
                this.SurveyQuestionParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionParamID", "Filters.LoadData"));
                this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID", "Filters.LoadData"));
                this.SurveyAuditionDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAuditionDefinitionID", "Filters.LoadData"));
                this.ProcessType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProcessType", "Filters.LoadData"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Filters.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyOptionID, fieldValue, trackChanges);
        }
        public static void Update(int surveyOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Filters filter = new Filters(surveyOptionID);
            filter.Update(fieldName, fieldValue, trackChanges);
        }


        public static void CleanUpRogueOptions(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "survey-clean-options");
                data.AddParam("@ProjectID", projectID);
                data.Execute();
            }
            catch
            {
            }
            finally
            {
            }
        }
        public static int GetFilterCountByType(Project project, string filterType, int uniqueID, int surveyQuestionID = 0)
        {
            int count = 0;
            if (uniqueID == 0)
            {
                return 0;
            }
            if (project.Filters == null)
            {
                project.LoadFilters();
            }

            for (int counter = 0; counter < project.Filters.Length; counter++)
            {
                Filters filter = project.Filters[counter];
                switch (filterType)
                {
                    case "sqpid": //params
                        if (filter.SurveyQuestionParamID == uniqueID)
                        {
                            count++;
                        }
                        break;
                    case "srid": //room
                        if ((filter.SurveyRoomID == uniqueID) && (filter.ProjectID == project.ProjectID))
                        {
                            count++;
                        }
                        break;
                    case "qid": //quota
                        if (filter.SurveyQuotaID == uniqueID)
                        {
                            count++;
                        }
                        break;
                    case "sqid"://question
                        if (filter.SurveyQuestionID == uniqueID)
                        {
                            if ((filter.SurveyQuestionParamID == 0) && (filter.SurveyQuestionResponseID == 0))
                            {
                                count++;
                            }
                            
                        }
                        break;
                    case "sqrid"://repsonse
                        if ((filter.SurveyQuestionResponseID == uniqueID) & (filter.SurveyQuestionID == surveyQuestionID))
                        {
                            count++;
                        }
                        break;
                }
            }

            return count;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        

       public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoption-add");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@SurveyQuotaID", this.SurveyQuotaID);
                data.AddParam("@SurveyQuestionResponseID", this.SurveyQuestionResponseID);
                data.AddParam("@SurveyQuestionParamID", this.SurveyQuestionParamID);
                data.AddParam("@SurveyRoomID", this.SurveyRoomID);
                data.AddParam("@SurveyAuditionDefinitionID", this.SurveyAuditionDefinitionID);
                this.SurveyOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }



        }

        public void AddV2()
        {

            //depending on the type that comes in
            if (this.SurveyQuestionID > 0)
            {
                SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);
                this.ProjectID = surveyQuestion.ProjectID;
            }

            if (this.SurveyQuotaID > 0)
            {
                Quota quota = new Quota(this.SurveyQuotaID);
                QuotaGroup quotaGroup = new QuotaGroup(quota.QuotaGroupID);
                this.ProjectID = quotaGroup.ProjectID;
            }

            if (this.SurveyQuestionResponseID > 0)
            {
                ResponseList response = new ResponseList(this.SurveyQuestionResponseID);
                SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);
                this.ProjectID = surveyQuestion.ProjectID;
            }

            if (this.SurveyQuestionParamID > 0)
            {
                CustomParam param = new CustomParam(this.SurveyQuestionParamID);
                SurveyQuestion surveyQuestion = new SurveyQuestion(param.SurveyQuestionID);
                this.ProjectID = surveyQuestion.ProjectID;
            }

            if (this.SurveyRoomID > 0)
            {
                SurveyRoom surveyRoom = new SurveyRoom(this.SurveyRoomID);
                CMM.SalesOrder salesOrder = new CMM.SalesOrder(surveyRoom.SalesOrderID);
                int qualifierProjectID = salesOrder.GetQualifierProjectID();
                this.ProjectID = qualifierProjectID;
            }

            if (this.SurveyAuditionDefinitionID > 0)
            {
                AudienceDefinition audienceDefinition = new AudienceDefinition(this.SurveyAuditionDefinitionID);
                this.ProjectID = audienceDefinition.ProjectID;
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoption-add");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@SurveyQuotaID", this.SurveyQuotaID);
                data.AddParam("@SurveyQuestionResponseID", this.SurveyQuestionResponseID);
                data.AddParam("@SurveyQuestionParamID", this.SurveyQuestionParamID);
                data.AddParam("@SurveyRoomID", this.SurveyRoomID);
                data.AddParam("@SurveyAuditionDefinitionID", this.SurveyAuditionDefinitionID);
                this.SurveyOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("ResearchFMOptions.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }



        }
        public static int Copy(int surveyOptionID, int surveyID)
       {
           DatabaseConnect data = new DatabaseConnect();
           int newSurveyOptionID = 0;

           try
           {
              
               data.StoredProcedure = "SurveyOptions_Process";
               data.AddParam("@Type", "surveyoption-copy");
               data.AddParam("@ProjectID", surveyID);
               data.AddParam("@SurveyOptionID", surveyOptionID);
               newSurveyOptionID = data.NewID(true);
           }
           catch (Exception ex)
           {
               
               Log log = new Log("ResearchFMOptions.Copy", Functions.WebsiteRootLocation());
               log.AddNote("Error", ex.Message);
               log.sendEmail = true;
               log.ErrorLog();
               
           }
           finally
           {
               data.Dispose();
           }

           return newSurveyOptionID;

       }

        public void Remove()
        {
            CMM.Filters.Remove(this.SurveyOptionID);
        }
       public static void Remove(int surveyOptionID)
       {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoption-remove");
                data.AddParam("@SurveyOptionID", surveyOptionID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.Remove", Functions.WebsiteRootLocation());
                log.AddNote("SurveyOptionID", surveyOptionID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
       }

        public void GetParams()
       {
            if (!this.ParamsLoaded)
            {
                this.FilterOptions = CMM.FilterOptions.GetList(this.SurveyOptionID);
                this.ParamsLoaded = true;
            }
       }
    }

    public class FilterOptions//ResearchFMOptionsParams
    {
       
        #region
        private int MasterTableID = 124;
        

        public int SurveyOptionsParamID = 0;
        public int SurveyOptionID = 0;
        public int OptionSurveyQuestionID = 0;
        public int OptionSurveyQuotaID = 0;
        public string OptionValues = "";
        public string OptionOperator = "";
        public string OtherOptionValue = "";
        public int OptionValueSurveyQuestionID2 = 0;
        public int HookID = 0;
        public int OptionSurveyID = 0;
     
         public string DateAdded = null;
        public string AddedBy = "";

        public int TempCopySurveyOptionsParamID = 0;
        #endregion

        public FilterOptions()
        {

        }
        public FilterOptions(int surveyOptionsParamID)
        {
                LoadRecord(surveyOptionsParamID);
        }

        private void LoadRecord(int surveyOptionsParamID)
		{
			DatabaseConnect data = new DatabaseConnect();
			DataTable dt = null;
				
			try
			{
					
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoptionparam-information");
                data.AddParam("@SurveyOptionsParamID", surveyOptionsParamID);
                dt = data.GetData(true, "Function ResearchFMOptionsParams.LoadData");
								
				foreach(DataRow row in dt.Rows)
				{
                    this.LoadRecord(row);
											
					//this will make sure it breaks out after the first one
					break;
				}
			}
			catch (Exception ex) 
			{
					
                Log log = new Log("ResearchFMOptionsParams.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("surveyOptionsParamID", surveyOptionsParamID);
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
        public static FilterOptions[] GetList(int surveyOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            FilterOptions[] theList = new FilterOptions[0];

            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoptionparam-list");
                data.AddParam("@SurveyOptionID", surveyOptionID);
                dt = data.GetData(true, "FilterOptions.GetList");
                theList = new FilterOptions[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new FilterOptions();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptionsParams.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return theList;
        }
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyOptionsParamID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyOptionsParamID"));
                this.SurveyOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyOptionID"));
                this.OptionSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionSurveyQuestionID"));
                this.OptionSurveyQuotaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionSurveyQuotaID"));
                this.OptionValues = DatabaseConnect.DataRowField(row, "OptionValues");
                this.OptionOperator = DatabaseConnect.DataRowField(row, "OptionOperator");
                this.OptionValueSurveyQuestionID2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionValueSurveyQuestionID2"));
                this.OtherOptionValue = DatabaseConnect.DataRowField(row, "OtherOptionValue");
                this.HookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookID"));
                this.OptionSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionSurveyID"));
      
                
            }
            catch (Exception ex)
            {
                Log log = new Log("ResearchFMParams.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static void Remove(int surveyOptionParamID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoptionparam-remove");
                data.AddParam("@SurveyOptionsParamID", surveyOptionParamID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.Remove", Functions.WebsiteRootLocation());
                log.AddNote("SurveyOptionID", surveyOptionParamID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public void Add()
        {

            if (this.OptionOperator == "<>" )
            {
                string[] options = Functions.Split(this.OptionValues, ",");
                for (int counter = 0; counter < options.Length; counter++)
                {
                    if (Functions.cmm_cstr(options[counter]) != "")
                    {
                        this.OptionValues = Functions.cmm_cstr(options[counter]);
                        this.AddNewOption();
                    }
                }
            }
            else
            {
                this.OptionValues = Functions.CleanCommas(this.OptionValues);
                this.AddNewOption();
            }
        }

        public static int Copy(int surveyOptionParamID, int surveyOptionID)
        {
            int newSurveyOptionParamID = 0;

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoptionparam-copy");
                data.AddParam("@SurveyOptionsParamID", surveyOptionParamID);
                data.AddParam("@SurveyOptionID", surveyOptionID);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                newSurveyOptionParamID = data.NewID(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.Copy", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return newSurveyOptionParamID;
        }
        private void AddNewOption()
        {
           
            if (this.OptionSurveyQuestionID == Globals.OPTION_QUOTAS)
            {
                this.OptionSurveyQuotaID = Functions.cmm_cint(this.OptionValues);
                this.OptionValues = "0";
            }

            if ((this.OptionValueSurveyQuestionID2 > 0) & (this.OptionSurveyID == 0))
            {
                if (this.OptionSurveyQuestionID != Globals.OPTION_ANSWER_COUNT)
                {

                    this.OptionValues = "";
                }
            }

            this.OptionValues = Functions.cmm_replace(this.OptionValues, "linefeed", ",", true);

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoptionparam-add");
                data.AddParam("@SurveyOptionID", this.SurveyOptionID);
                data.AddParam("@SurveyQuestionID", this.OptionSurveyQuestionID);
                data.AddParam("@OptionSurveyQuotaID", this.OptionSurveyQuotaID);
                data.AddParam("@OptionValues", this.OptionValues);
                data.AddParam("@OptionOperator", this.OptionOperator);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                data.AddParam("@OptionValueSurveyQuestionID2", this.OptionValueSurveyQuestionID2);
                data.AddParam("@OptionSurveyID", this.OptionSurveyID);
                data.AddParam("@OtherOptionValue", this.OtherOptionValue);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMOptions.AddNewOption", Functions.WebsiteRootLocation());
                log.AddNote("SurveyOptionID", this.SurveyOptionID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void UpdateField(int surveyOptionsParamID, string fieldName, object fieldValue)
        {
            CMM.FilterOptions temp = new CMM.FilterOptions();

            CMM.Data.UpdateField(temp.MasterTableID, fieldName, surveyOptionsParamID, fieldValue);
            
        }
        
        
        public void Update()
        {
            //this will update all the fields in the record

            //first let's get a copy of the record so we can compare answers and see what we
            //really need to update
            FilterOptions updateParam = new FilterOptions(this.SurveyOptionsParamID);

            if (this.OptionOperator == "<>")
            {
                string[] optionValues = Functions.Split(this.OptionValues);
                if (optionValues.Length > 1)
                {
                    //we will remove it and then recreate them
                    CMM.FilterOptions.Remove(this.SurveyOptionsParamID);
                    this.Add();
                    return;
                }
            }


            //see if OptionSurveyQuestionID is diff
            if (updateParam.OptionSurveyQuestionID != this.OptionSurveyQuestionID)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionSurveyQuestionID", this.OptionSurveyQuestionID);
            }

            if (updateParam.OptionSurveyQuestionID == Globals.OPTION_QUOTAS)
            {
                this.OptionSurveyQuotaID = Functions.cmm_cint(this.OptionValues);
                //see if OptionSurveyQuotaID is diff
                if (updateParam.OptionSurveyQuotaID != this.OptionSurveyQuotaID)
                {
                    FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionSurveyQuotaID", this.OptionSurveyQuotaID);
                    FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionValues", "0");
                }
            }
            else
            {
                this.OptionValues = Functions.cmm_replace(this.OptionValues, "linefeed", ",", true);

                this.OptionValues = Functions.CleanCommas(this.OptionValues);

                //see if OptionValues is diff
                if (updateParam.OptionValues != this.OptionValues)
                {
                    FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionValues", this.OptionValues);
                }
            }



            //see if OptionOperator is diff
            if (updateParam.OptionOperator != this.OptionOperator)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionOperator", this.OptionOperator);
            }

            //see if OptionValueSurveyQuestionID2 is diff
            if (updateParam.OptionValueSurveyQuestionID2 != this.OptionValueSurveyQuestionID2)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionValueSurveyQuestionID2", this.OptionValueSurveyQuestionID2);
            }

            if (updateParam.OtherOptionValue != this.OtherOptionValue)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "OtherOptionValue", this.OtherOptionValue);
            }


            if (updateParam.HookID != this.HookID)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "HookID", this.HookID);
            }

            if (updateParam.OptionSurveyID != this.OptionSurveyID)
            {
                FilterOptions.UpdateField(this.SurveyOptionsParamID, "OptionSurveyID", this.OptionSurveyID);
            }


        }
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyOptionsParamID, fieldValue, trackChanges);
        }
        public static void Update(int surveyOptionParamID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FilterOptions filterOption = new FilterOptions(surveyOptionParamID);
            filterOption.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        

        public string WriteOutOptionValue(Project project, string currentOptionValue)
        {
            string optionParamValueComplete = "";

        //    this.SurveyOptionsParamID
            //only need to get this info once
            try
            {
                CMM.SurveyQuestion surveQuestion = new CMM.SurveyQuestion(this.OptionSurveyQuestionID);
                string questionLabel = surveQuestion.StoreQuestion;

                if (this.OptionValueSurveyQuestionID2 > 0)
                {
                    CMM.SurveyQuestion surveyQuestion2 = project.GetSurveyQuestion(this.OptionValueSurveyQuestionID2);
                    optionParamValueComplete = "[" + surveyQuestion2.StoreQuestion + "]";
                }
                else
                {
                    CMM.ResponseList response = project.GetResponseItem(this.OptionSurveyQuestionID, currentOptionValue);
                    if (response == null)
                    {
                        optionParamValueComplete = optionParamValueComplete + currentOptionValue;
                    }
                    else
                    {
                        //see if we have the ":"
                        string[] optionValuesMarket = Functions.Split(currentOptionValue, ":");
                        int marketID = 0;
                                          
                        if (optionValuesMarket.Length > 1)
                        {
                            //get the marketID
                            marketID = Functions.cmm_cint(optionValuesMarket[1]);
                        }

                        if (marketID == 0)
                        {
                            optionParamValueComplete = optionParamValueComplete + "(" + optionValuesMarket[0] + ")&nbsp;" + response.EnglishOptionText;
                        }
                        else
                        {                            
                            Market market = new Market(marketID);
                            optionParamValueComplete = optionParamValueComplete + "(" + optionValuesMarket[0] + ":" + market.MarketName  + ")&nbsp;" + response.EnglishOptionText;

                        }

                    }
                }
                
            }
            catch
            { }
            finally { }

            return optionParamValueComplete;
        }
    }

    
}
