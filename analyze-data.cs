using System;
using System.Data;

namespace CMM
{
    public class AnalyzeData
    {
        public class SurveyPanelGroup
        {

            public int NumRecords = 0;
            public int SurveyPanelID = 0;
             public string SurveyPanel = "";

            public SurveyPanelGroup() { }
            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "SurveyPanelGroup.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanelGroup.LoadData"));
                    this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", "SurveyPanelGroup.LoadData");
                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanelGroup.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public class FinalStatusGroup
        {
            public int NumRecords = 0;
            public string FinalStatus = "";
            public string FinalsStatusDescription = "";

            public FinalStatusGroup() { }

            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "FinalStatusGroup.LoadData"));
                    this.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", "FinalStatus.LoadData");
                    this.FinalStatus = Functions.cmm_defaultValue(this.FinalStatus, "N/A");
                    this.FinalsStatusDescription = DatabaseConnect.DataRowField(row, "Description", "FinalStatusGroup.LoadData");
                    this.FinalsStatusDescription = Functions.cmm_defaultValue(this.FinalsStatusDescription, "N/A");

                }
                catch (Exception ex)
                {
                    Log log = new Log("FinalStatusGroup.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public class DataSourceGroup
        {
            public int NumRecords = 0;
             public string DataSource = "";

            public DataSourceGroup() { }

            public void LoadRecord(DataRow row)
            {
                try
                {
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "DataSourceGroup.LoadData"));
                    this.DataSource = DatabaseConnect.DataRowField(row, "SurveyDataSource", "DataSourceGroup.LoadData");
                    this.DataSource = Functions.cmm_defaultValue(this.DataSource, "N/A");

                }
                catch (Exception ex)
                {
                    Log log = new Log("DataSourceGroup.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
        public static SurveyPanelGroup[] SurveyPanelList(int surveyID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            SurveyPanelGroup[] theList = null;

            try
            {
               
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "survey-groupby-surveypanel");
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "SurveyPanelList.List");
                theList = new SurveyPanelGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPanelGroup();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyPanelGroup.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
            }

            return theList;
        }
        public static FinalStatusGroup[] FinalStatusList(int surveyID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            FinalStatusGroup[] theList = null;

            try
            {
               
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "survey-groupby-finalstatus");
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "FinalStatusGroup.List");
                theList = new FinalStatusGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new FinalStatusGroup();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("FinalStatusGroup.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
            }

            return theList;
        }
        public static DataSourceGroup[] DataSourceList(int surveyID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            DataSourceGroup[] theList = null;

            try
            {
               
                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "survey-groupby-datasource");
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, "DataSourceGroup.List");
                theList = new DataSourceGroup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new DataSourceGroup();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("DataSourceGroup.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
            }

            return theList;
        }
        public static void AnalyzeDataRecords(Project project, bool completeOnly = false)
        {
            if (completeOnly)
            {
                project.LoadSurveyData("survey-all-data-data-analysis-completes");
                project.LoadUserSurveyRecords("survey-all-usersurvey-records-data-analysis-completes");
            }
            else
            {
                project.LoadSurveyData("survey-all-data-data-analysis");
                project.LoadUserSurveyRecords("survey-all-usersurvey-records-data-analysis");
            }

            for (int counter = 0; counter < project.UserSurvey.Length; counter++)
            {
                CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                userSurvey.SplitOutData(project);
            }

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                #region
                CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                switch (surveyQuestion.SurveyQuestionTypeID)
                {
                    
                    case Globals.QUESTIONTYPE_PROMPT_PAGE:
                        surveyQuestion.ShowQuestion = false;
                        break;
                    case Globals.QUESTIONTYPE_DATA_STORE:
                    case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                    case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                    case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                   
                        surveyQuestion.CreateVerbatimResponseList(project.UserData);
                        surveyQuestion.ShowQuestion = true;
                        break;
                    default:
                        surveyQuestion.ShowQuestion = true;
                        break;
                       
                }
                #endregion
            }

            string queryStringData = "";

            //let's filter finalstatu
            queryStringData = Functions.FormData("sqid_1");
            if (!string.IsNullOrEmpty(queryStringData))
            {
                AnalyzeDataQuestion(project, 1, queryStringData);
            }

            //let's filter surveypanel
            queryStringData = Functions.FormData("sqid_2");
            if (!string.IsNullOrEmpty(queryStringData))
            {
                AnalyzeDataQuestion(project, 2, queryStringData);
            }

            //let's filter datasource
            queryStringData = Functions.FormData("sqid_3");
            if (!string.IsNullOrEmpty(queryStringData))
            {
                AnalyzeDataQuestion(project, 3, queryStringData);
            }

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                if (surveyQuestion.ShowQuestion)
                {
                    queryStringData = Functions.FormData("sqid_" + surveyQuestion.SurveyQuestionID);
                    if (!string.IsNullOrEmpty(queryStringData))
                    {
                        AnalyzeDataQuestion(project, surveyQuestion.SurveyQuestionID, queryStringData);
                    }
                }
            } //counter

        }
        public static bool AnalyzeDataSurveyPanelHasFilter(AnalyzeData.SurveyPanelGroup[] surveyPanelList)
        {
            bool hasFilter = false;

            for (int surveyPanelCounter = 0; surveyPanelCounter < surveyPanelList.Length; surveyPanelCounter++)
            {
                AnalyzeData.SurveyPanelGroup surveyPanel = surveyPanelList[surveyPanelCounter];
                string formResponse = CMM.Functions.FormData("sqid_2");

                if (Functions.cmm_findValue(surveyPanel.SurveyPanelID, formResponse))
                {
                    return true;
                }
            }


            return hasFilter;
        }
        public static bool AnalyzeDataFinalStatusHasFilter(AnalyzeData.FinalStatusGroup[] finalStatusList)
        {
            bool hasFilter = false;

            for (int counter = 0; counter < finalStatusList.Length; counter++)
            {
                AnalyzeData.FinalStatusGroup finalStatus = finalStatusList[counter];
                string formResponse = CMM.Functions.FormData("sqid_1");

                if (Functions.cmm_findValue(finalStatus.FinalStatus, formResponse))
                {
                    return true;
                }
            }


            return hasFilter;
        }
        public static bool AnalyzeDataQuestionHasFilter(SurveyQuestion surveyQuestion)
        {
            bool hasFilter = false;

            for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
            {
                CMM.ResponseList responseList = surveyQuestion.ResponseList[responseCounter];
                string formResponse = CMM.Functions.FormData("sqid_" + surveyQuestion.SurveyQuestionID);

                if (Functions.cmm_findValue(responseList.OptionValue, formResponse))
                {

                    return true;
                }
            }


            return hasFilter;
        }
        public static void AnalyzeDataQuestion(Project project, int surveyQuestionID, string optionValue)
        {

            for (int counter = 0; counter < project.UserSurvey.Length; counter++)
            {
                CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                userSurvey.FinalStatus = Functions.cmm_defaultValue(userSurvey.FinalStatus, "N/A");

                if (userSurvey.FilteredRecord)
                {
                    switch (surveyQuestionID)
                    {
                        case 1: //finalstatus
                            if (!Functions.cmm_findValue(optionValue, userSurvey.FinalStatus))
                            {
                                userSurvey.FilteredRecord = false;
                            }
                            break;
                        case 2://surveypanel
                            if (!Functions.cmm_findValue(optionValue, userSurvey.SurveyPanelID))
                            {
                                userSurvey.FilteredRecord = false;
                            }
                            break;
                       
                        default:
                            for (int dataCounter = 0; dataCounter < project.UserData.Length; dataCounter++)
                            {
                                CMM.UserSurveyData data = project.UserData[dataCounter];
                                if ((data.SurveyQuestionID == surveyQuestionID) & (data.UserSurveyID == userSurvey.UserSurveyID))
                                {
                                    if (!Functions.cmm_findValue(optionValue, data.Answer))
                                    {
                                        userSurvey.FilteredRecord = false;
                                    }
                                }
                            }
                            break;
                    }
                }

            }
        }
        public static int AnalyzeDataFilteredAnswers(Project project, int surveyQuestionID, string optionValue)
        {
            int numRecords = 0;
            for (int userCount = 0; userCount < project.UserSurvey.Length; userCount++)
            {
                #region
                CMM.UserSurvey userSurvey = project.UserSurvey[userCount];
                userSurvey.FinalStatus = Functions.cmm_defaultValue(userSurvey.FinalStatus, "N/A");
                if (userSurvey.FilteredRecord)
                {
                    switch (surveyQuestionID)
                    {
                        case 1: //finalstatus
                            if (Functions.cmm_findValue(optionValue, userSurvey.FinalStatus))
                            {
                                numRecords++;
                            }
                            break;
                        case 2://surveypanel
                            if (Functions.cmm_findValue(optionValue, userSurvey.SurveyPanelID))
                            {
                                numRecords++;
                            }
                            break;
                    
                        default:
                            for (int dataCounter = 0; dataCounter < userSurvey.Data.Length; dataCounter++)
                            {
                                CMM.UserSurveyData data = userSurvey.Data[dataCounter];

                                if ((data.SurveyQuestionID == surveyQuestionID))
                                {
                                    if (Functions.cmm_findValue(optionValue, data.Answer))
                                    {
                                        numRecords++;
                                    }
                                    break;
                                }
                            }
                            break;
                    }
                }
                #endregion
            }
            return numRecords;
        }
        public static int AnalyzeDataTotalAnswers(Project project, int surveyQuestionID, string optionValue)
        {
            int numRecords = 0;
            for (int userCount = 0; userCount < project.UserSurvey.Length; userCount++)
            {
                #region
                CMM.UserSurvey userSurvey = project.UserSurvey[userCount];
                userSurvey.FinalStatus = Functions.cmm_defaultValue(userSurvey.FinalStatus, "N/A");
                switch (surveyQuestionID)
                {
                    case 1: //finalstatus
                        if (Functions.cmm_findValue(optionValue, userSurvey.FinalStatus))
                        {
                            numRecords++;
                        }
                        break;
                    case 2://surveypanel
                        if (Functions.cmm_findValue(optionValue, userSurvey.SurveyPanelID))
                        {
                            numRecords++;
                        }
                        break;
                   
                    default:
                        for (int dataCounter = 0; dataCounter < userSurvey.Data.Length; dataCounter++)
                        {
                            CMM.UserSurveyData data = userSurvey.Data[dataCounter];

                            if ((data.SurveyQuestionID == surveyQuestionID))
                            {
                                if (Functions.cmm_findValue(optionValue, data.Answer))
                                {
                                    numRecords++;
                                }
                                break;
                            }
                        }
                        break;
                }
                #endregion
            }
            return numRecords;
        }
        public static void AnalyzeDataComputeCombinedData(SurveyQuestion surveyQuestion)
        {
            for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
            {
                ResponseList response = surveyQuestion.ResponseList[responseCounter];

                switch (surveyQuestion.ChartCombineDataOption)
                {
                    case Globals.CHART_COMBINE_RECORDS_OPTION_MANUAL:
                        #region
                        if (response.ChartChildCombineGroup == 0)
                        {
                            //if we don't have a child group, then just give it the sample
                            response.ChartNumRecords = response.ActualSample;
                        }
                        else
                        {
                            for (int responseCounter2 = 0; responseCounter2 < surveyQuestion.ResponseList.Length; responseCounter2++)
                            {
                                ResponseList response2 = surveyQuestion.ResponseList[responseCounter2];
                                if (response.ChartMasterCombineGroup == response2.ChartChildCombineGroup)
                                {
                                    response.ChartNumRecords += response2.ActualSample;                                    
                                }
                            }
                        }
                        #endregion
                        break;
                    case Globals.CHART_COMBINE_RECORDS_OPTION_NONE:
                        //just give it the sample
                        response.ChartNumRecords = response.ActualSample;
                        break;
                    case Globals.CHART_COMBINE_RECORDS_OPTION_VALUES_UNDER_COUNT:
                        response.ChartChildCombineGroup = 0;
                        response.ChartMasterCombineGroup = 0;
                        response.ChartNumRecords = response.ActualSample;
                        break;
                    case Globals.CHART_COMBINE_RECORDS_OPTION_VALUES_UNDER_PERCENTAGE:
                        response.ChartChildCombineGroup = 0;
                        response.ChartMasterCombineGroup = 0;
                        response.ChartNumRecords = response.ActualSample;
                        break;
                }
            }
        }     
    }
}
