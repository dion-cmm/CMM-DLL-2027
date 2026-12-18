using System;
using System.Data;

namespace CMM
{
    public class AudienceDefinition
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 383;
        /*************************************************************************/

        /*************************************************************************/
        public int SurveyAudienceDefinitionID = 0;
        public int ProjectID = 0;
        public string AudienceDefinitionName = "";
        public string AudienceDefinitionColor = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public int AudienceDefintionSample = 0;
        /*************************************************************************/


        /*************************************************************************/
        public bool IsDefault = false;
        //non-db
        public bool IsChecked = true;
        public DialData[] DialDataResults = null;
        public int AudienceSurveyQuestionDefinitionSampleSize = 0;
        public int AudienceSurveyQuestionDefinitionAverage = 0;
        public SurveyAudienceDefinitionSurveyQuestion[] DefinitionSurveyQuestionList = null;
        public int MaxSeconds = 0;
        /*************************************************************************/

        /*************************************************************************/
        public bool ValidRecord = false;
        /*************************************************************************/

        #endregion

        #region
        public AudienceDefinition()
        {

        }
        public AudienceDefinition(int surveyAudienceDefinitionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "AudienceDefinition()";

            try
            {

                data.StoredProcedure = "AudienceDefinition_Process";
                data.AddParam("@Type", "audience-definition-information");
                data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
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
                log.AddNote("surveyAudienceDefinitionID", surveyAudienceDefinitionID);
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
            string localFunction = "AudienceDefinition.LoadRecord(" + function + ")";
            try
            {
                this.SurveyAudienceDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.AudienceDefinitionName = DatabaseConnect.DataRowField(row, "AudienceDefinitionName", localFunction);
                this.AudienceDefinitionColor = DatabaseConnect.DataRowField(row, "AudienceDefinitionColor", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.AudienceDefintionSample = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AudienceDefintionSample", localFunction));
                this.IsDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsDefault", localFunction));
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

        #region     
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //update the data
            CMM.Data.UpdateField(AudienceDefinition.MasterTableID, fieldName, this.SurveyAudienceDefinitionID, fieldValue);
        }
        public static string Update(int surveyAuditionDefinitionID, string fieldName, object fieldValue)
        {
            AudienceDefinition audienceDefinition = new AudienceDefinition(surveyAuditionDefinitionID);
            audienceDefinition.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
          
            if (string.IsNullOrEmpty(this.AudienceDefinitionName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a name for the definition");
            }

            if (string.IsNullOrEmpty(this.AudienceDefinitionColor))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a color for the definition");
            }
            try
            {

                data.StoredProcedure = "AudienceDefinition_Process";
                data.AddParam("@Type", "audience-definition-add");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@UserName", "");
                this.SurveyAudienceDefinitionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SurveyAudienceDefinitionID > 0)
            {
                this.Update("AudienceDefinitionName", this.AudienceDefinitionName);
                this.Update("AudienceDefinitionColor", this.AudienceDefinitionColor);

                //if it's a default, then add the default
                if (this.IsDefault)
                {
                    AudienceDefinition addDefault = new AudienceDefinition();
                    addDefault.AudienceDefinitionName = this.AudienceDefinitionName;
                    addDefault.AudienceDefinitionColor = this.AudienceDefinitionColor;
                    addDefault.Add();
                    addDefault.Update("IsDefault", 1);

                }

                return CMM.JSON.jsonWrite(true, this.SurveyAudienceDefinitionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding definition");
            }

        }
        public static void Remove(int surveyAuditionDefinitionID)
        {
            CMM.AudienceDefinition audienceDefinition = new CMM.AudienceDefinition(surveyAuditionDefinitionID);
            audienceDefinition.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
        }
        public static string CopyDefinitions(int projectID)
        {
            string audienceDefinitionList = Functions.FormData("SurveyAudienceDefinitionID");
            string[] audieneceDefinitionArray = Functions.Split(audienceDefinitionList,",");

            for (int counter = 0; counter < audieneceDefinitionArray.Length; counter++)
            {
                int surveyAudienceDefinitionID = Functions.cmm_cint(audieneceDefinitionArray[counter]);
                if (surveyAudienceDefinitionID > 0)
                {
                    AudienceDefinition audienceDefinition = new AudienceDefinition(surveyAudienceDefinitionID);

                    CMM.AudienceDefinition addAudienceDefinition = new AudienceDefinition();
                    addAudienceDefinition.ProjectID = projectID;
                    addAudienceDefinition.AudienceDefinitionName = audienceDefinition.AudienceDefinitionName;
                    addAudienceDefinition.AudienceDefinitionColor = audienceDefinition.AudienceDefinitionColor;
                    addAudienceDefinition.IsDefault = false;
                    addAudienceDefinition.Add();
                }
              

            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static void ResetAllDefitionsByProject(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AudienceDefinition_Process";
                data.AddParam("@Type", "audience-definition-reset-full-project");
                data.AddParam("@ProjectID", projectID);
                data.Execute();
            }
          
            finally
            {
                data.Dispose();
            }
            
        }
        /*************************************************************************/

        /*************************************************************************/
        public static AudienceDefinition[] List(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AudienceDefinition[] list = new AudienceDefinition[0];
            int counter = 0;
            string localFunction = "AudienceDefinition.List";
            try
            {
                data.StoredProcedure = "AudienceDefinition_Process";
                data.AddParam("@Type", "audience-definition-list");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                list = new AudienceDefinition[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new AudienceDefinition();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static AudienceDefinition[] DefaultList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AudienceDefinition[] list = new AudienceDefinition[0];
            int counter = 0;
            string localFunction = "AudienceDefinition.DefaultList";
            try
            {
                data.StoredProcedure = "AudienceDefinition_Process";
                data.AddParam("@Type", "audience-definition-default-list");
                dt = data.GetData(true, localFunction);
                list = new AudienceDefinition[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new AudienceDefinition();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        /*************************************************************************/

        /*************************************************************************/
        public CMM.Filters[] GetAudienceDefintionFilters(CMM.Filters[] filterList)
        {
            //now filter out the records for that survey panel
            filterList = Array.FindAll(filterList, x => x.SurveyAuditionDefinitionID == this.SurveyAudienceDefinitionID);

            return filterList;
        }
        public static void ComputeDefinitionCounts(int projectID)
        {
            bool isFocusBlog = false;

            //we need to reset all the values and datas
            AudienceDefinition.ResetAllDefitionsByProject(projectID);

            //get the definitions for the project requested
            AudienceDefinition[] audienceDefinitionList = AudienceDefinition.List(projectID);

            //get list of Dial Questions
            SurveyQuestion[] dialSurveyQuestionList = CMM.SurveyQuestion.SurveyQuestionList(projectID, "dial");

            //add all the survey questions to each definition
            #region
            //loop through the audience definitions first
            for(int audienceDefinitionCounter = 0; audienceDefinitionCounter < audienceDefinitionList.Length; audienceDefinitionCounter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[audienceDefinitionCounter];

                //loop through the survey questions
                for (int surveyQuestionCounter = 0; surveyQuestionCounter < dialSurveyQuestionList.Length; surveyQuestionCounter++)
                {
                    CMM.SurveyQuestion dialSurveyQuestion = dialSurveyQuestionList[surveyQuestionCounter];

                    //add to the list
                    CMM.AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.Add(audienceDefinition.SurveyAudienceDefinitionID, dialSurveyQuestion.SurveyQuestionID);
                }
            }
            #endregion

            //load the project and all the user survey data and filter out records we don't need
            #region
            //load the project, the userdata and the full data
            CMM.Project project = new Project(projectID, "all");
            CMM.Project qualifierProject = new Project();
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            if (salesOrder.ProjectTypeID == Globals.FOCUSBLOG)
            {
                isFocusBlog = true;
                int qualifierProjectID = salesOrder.GetQualifierProjectID();
                qualifierProject = new Project(qualifierProjectID);
                qualifierProject.LoadUserSurveyRecords();
                qualifierProject.LoadSurveyData();
            }
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            //filter out the walk through and non-completes and those that shouldn't be in Audience Definitions
            project.UserSurvey = CMM.UserSurvey.FilterRecordsNonWalkthrough(project.UserSurvey);
            project.UserSurvey = CMM.UserSurvey.FilterRecordsFinalStatusCOM(project.UserSurvey);
            project.UserSurvey = CMM.UserSurvey.FilterRecordsHideFromAudienceDefinitions(project.UserSurvey);

            
            if (isFocusBlog)
            {
                //filter out the walk through and non-completes
                qualifierProject.UserSurvey = CMM.UserSurvey.FilterRecordsNonWalkthrough(qualifierProject.UserSurvey);
            }

            //for every user survey assign it the project data
            for (int userSurveyCounter = 0; userSurveyCounter < project.UserSurvey.Length; userSurveyCounter++)
            {
                CMM.UserSurvey userSurvey = project.UserSurvey[userSurveyCounter];
                userSurvey.LoadSurveyData(project.UserData);
            }
            #endregion
                
            //now loop through each audience definition and see if each user qualifies
            for (int audienceDefinitionCounter = 0; audienceDefinitionCounter < audienceDefinitionList.Length; audienceDefinitionCounter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[audienceDefinitionCounter];
                audienceDefinition.AudienceSurveyQuestionDefinitionSampleSize = 0;
                audienceDefinition.DefinitionSurveyQuestionList = CMM.AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.ListBySurveyAudienceDefinitionID(audienceDefinition.SurveyAudienceDefinitionID);

                //initalize the 
                //find the survey question option for the Audience Defintion
                for (int audiencSurveyQuestionCounter = 0; audiencSurveyQuestionCounter < audienceDefinition.DefinitionSurveyQuestionList.Length; audiencSurveyQuestionCounter++)
                {
                    //get the one to look at and find the current survey question 
                    AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[audiencSurveyQuestionCounter];
                    audienceSurveyQuestion.InitializeScoreData();
                }

                //let's loop through all the user survey records for each defintion
                #region
                for (int userSurveyCounter = 0; userSurveyCounter < project.UserSurvey.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = project.UserSurvey[userSurveyCounter];

                    //if we are focus blog, find the user survey record for the qualifer
                    if ((isFocusBlog) && (userSurvey.QualifierUserSurvey == null))
                    {
                        for (int qualiferUserSurveyCounter = 0; qualiferUserSurveyCounter < qualifierProject.UserSurvey.Length; qualiferUserSurveyCounter++)
                        {
                            CMM.UserSurvey checkUserSurvey = qualifierProject.UserSurvey[qualiferUserSurveyCounter];
                            if (checkUserSurvey.MODGuideUserSurveyID == userSurvey.UserSurveyID)
                            {
                                userSurvey.QualifierUserSurvey = checkUserSurvey;
                                break;
                            }
                        }

                    }

                    //check if they quailify
                    bool qualified = ResearchFM.ValidateOptions(userSurvey, project, 0, 0, 0, 0, audienceDefinition.SurveyAudienceDefinitionID);

                    //if they qualified for this definition
                    if (qualified)
                    {
                        audienceDefinition.AudienceSurveyQuestionDefinitionSampleSize++; //track the number qualified for that audience dfinition

                        //now loop through each survey question and see if there is data, if so add them to the system with the SQID
                        for (int surveyQuestionCounter = 0; surveyQuestionCounter < dialSurveyQuestionList.Length; surveyQuestionCounter++)
                        {
                            CMM.SurveyQuestion dialSurveyQuestion = dialSurveyQuestionList[surveyQuestionCounter];

                            //get tune out data and filter out only the UserSurvey Records
                            CMM.UserSurveyData[] tuneOutData = dialSurveyQuestion.LoadTuneOutData();
                            tuneOutData = Array.FindAll(tuneOutData, x => x.UserSurveyID == userSurvey.UserSurveyID);
                          
                            //find the survey question option for the Audience Defintion
                            for (int audiencSurveyQuestionCounter = 0; audiencSurveyQuestionCounter < audienceDefinition.DefinitionSurveyQuestionList.Length; audiencSurveyQuestionCounter++)
                            {
                                //get the one to look at and find the current survey question 
                                AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[audiencSurveyQuestionCounter];

                                //if we have teh valid survey question
                                if (audienceSurveyQuestion.SurveyQuestionID == dialSurveyQuestion.SurveyQuestionID)
                                {
                                    //get the data and make sure we have some valid data
                                    bool validData = false;
                                    string userData = userSurvey.GetDataVerbatim2(dialSurveyQuestion.SurveyQuestionID);
                                    if (!string.IsNullOrEmpty(userData))
                                    {
                                        string[] dialData = Functions.Split(userData, ";");
                                        for (int dataCounter = 0; dataCounter < dialData.Length; dataCounter++)
                                        {
                                            string data = dialData[dataCounter];
                                            string[] dataArray = Functions.Split(data, ":");
                                            if (dataArray.Length == 2)
                                            {
                                                validData = true;

                                                string dataSeconds = dataArray[0];
                                                string dataScoreString = dataArray[1];

                                                int dataScore = Functions.cmm_cint(dataScoreString);
                                                int secondValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_csng(dataSeconds), 0));
                                                int scoreValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_clng(dataScore), 0));

                                                audienceSurveyQuestion.ScoreData[secondValue].TotalRecords++;
                                                audienceSurveyQuestion.ScoreData[secondValue].TotalScore += scoreValue;
                                                audienceSurveyQuestion.ScoreData[secondValue].ValidRecord = true;

                                                //check for new min and max scores and max seconds
                                                #region
                                                if (secondValue > audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMaxSeconds)
                                                {
                                                    audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMaxSeconds = secondValue;
                                                }

                                                if (dataScore > audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMax)
                                                {
                                                    audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMax = dataScore;
                                                }
                                               
                                                if ((dataScore < audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMin) || (audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMin == -1))
                                                {
                                                    audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMin = dataScore;
                                                }

                                                //add the grand totals for averaging
                                                audienceSurveyQuestion.GrandTotalRecords++;
                                                audienceSurveyQuestion.GrandTotalScores += dataScore;
                                                #endregion

                                            }
                                        }                                        
                                    }

                                    if (validData)
                                    {
                                        audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionSample++;
                                    }

                                    //now process the TuneOut Data
                                    for (int tuneOutCounter = 0; tuneOutCounter < tuneOutData.Length; tuneOutCounter++ )
                                    {
                                        UserSurveyData tuneOut = tuneOutData[tuneOutCounter];

                                        int tuneOutSecs = CMM.Functions.cmm_cint(tuneOut.MediaTime);
                                        audienceSurveyQuestion.ScoreData[tuneOutSecs].TotalTuneOutRecords++;

                                    }

                                }

                            }
                        }
                    }
                }

                //We are done so let's do some updating
                audienceDefinition.Update("AudienceDefintionSample", audienceDefinition.AudienceSurveyQuestionDefinitionSampleSize);
                for (int counter = 0; counter < audienceDefinition.DefinitionSurveyQuestionList.Length; counter++)
                {
                    AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[counter];
                    audienceSurveyQuestion.Update("SurveyAudienceDefinitionSurveyQuestionSample", audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionSample);
                    audienceSurveyQuestion.Update("SurveyAudienceDefinitionSurveyQuestionMax", audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMax);
                    audienceSurveyQuestion.Update("SurveyAudienceDefinitionSurveyQuestionMin", audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMin);
                    audienceSurveyQuestion.Update("SurveyAudienceDefinitionSurveyQuestionMaxSeconds", audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionMaxSeconds);

                    //compute the average
                    double scoreAverage = Functions.cmm_divide(audienceSurveyQuestion.GrandTotalScores, audienceSurveyQuestion.GrandTotalRecords);
                    audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionAverage = CMM.Functions.cmm_cint(Functions.RoundDownAt5(scoreAverage, 0));
                    audienceSurveyQuestion.Update("SurveyAudienceDefinitionSurveyQuestionAverage", audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionAverage);

                    for (int scoreDataCounter = 0; scoreDataCounter < audienceSurveyQuestion.ScoreData.Length; scoreDataCounter++)
                    {
                        DialData dialData = audienceSurveyQuestion.ScoreData[scoreDataCounter];
                        if (dialData.ValidRecord)
                        {
                            //add the score to the score toable
                            double secondAverageScore = Functions.cmm_divide(dialData.TotalScore, dialData.TotalRecords);
                            dialData.Score = Functions.cmm_cint(Functions.RoundDownAt5(secondAverageScore, 0));
                            AudienceDefinition.SurveyAudienceSurveyQuestionScore.Add(audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionID, scoreDataCounter, dialData.Score, dialData.TotalTuneOutRecords);
                        }
                    }
                }
                #endregion


            }
        }
        public static AudienceDefinition[] MarkCheckedDefinitions(AudienceDefinition[] audienceDefinitionList, string audienceDefinitionCheckedList)
        {
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {

                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];
                audienceDefinition.IsChecked = false;

                if ((string.IsNullOrEmpty(audienceDefinitionCheckedList)) || (CMM.Functions.cmm_findStringArray(audienceDefinition.SurveyAudienceDefinitionID.ToString(), audienceDefinitionCheckedList)))
                {
                    audienceDefinition.IsChecked = true;
                }
            }
                return audienceDefinitionList;
        }
        public static AudienceDefinition[] LoadAllData(AudienceDefinition[] audienceDefinitionList, int surveyQuestionID)
        {
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];
              
                //get the ull list
                audienceDefinition.DefinitionSurveyQuestionList = AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.ListBySurveyAudienceDefinitionID(audienceDefinition.SurveyAudienceDefinitionID);

                //get just the survey question data
                audienceDefinition.DefinitionSurveyQuestionList = Array.FindAll(audienceDefinition.DefinitionSurveyQuestionList, x => x.SurveyQuestionID == surveyQuestionID);

                audienceDefinition.MaxSeconds = 0;
                for (int audienceDefinitionSurveyCounter = 0; audienceDefinitionSurveyCounter < audienceDefinition.DefinitionSurveyQuestionList.Length; audienceDefinitionSurveyCounter++)
                {
                    //get reference to the audiencSurveyQuestion
                    AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[audienceDefinitionSurveyCounter];
                    int maxSeconds = audienceSurveyQuestion.LoadDataScoreInformation();
                    
                    if (audienceDefinition.MaxSeconds < maxSeconds)
                    {
                        audienceDefinition.MaxSeconds = maxSeconds;
                    }
                }


            }

            return audienceDefinitionList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string WriteChartTable(AudienceDefinition[] audienceDefinitionList, CMM.DialProject dialProject = null)
        {
            string chartData = "";

            chartData = "chartData = google.visualization.arrayToDataTable([";
            chartData += "['Sec' ";

            //DJR 2.23.21
            if (dialProject != null)
            {
                if (dialProject.AverageLine > 0)
                {
                    chartData += ", 'Avg' "; 
                }
            }
            

            //write the headers
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                if (audienceDefinition.IsChecked)
                {
                    chartData += ", '" + audienceDefinition.AudienceDefinitionName + "'";
                }
            }


            chartData += "],";

            //ocmpute the max seconds for consstiency
            #region
            int maxSeconds = 0;
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                if (audienceDefinition.DefinitionSurveyQuestionList[0] != null)
                {
                    if (audienceDefinition.MaxSeconds > maxSeconds)
                    {
                        maxSeconds = audienceDefinition.MaxSeconds - 1;
                    }
                }
            }
            #endregion

            //write out the data
            for (int secondCounter = 0; secondCounter <= maxSeconds; secondCounter++)
            {
                chartData += System.Environment.NewLine + "['" + secondCounter + "' ";

                //DJR 2.23.21
                if (dialProject != null)
                {
                    if (dialProject.AverageLine > 0)
                    {
                        chartData += ", " + dialProject.AverageLine;

                    }
                }
                


                //write the headers
                for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
                {
                    AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                    if (audienceDefinition.IsChecked)
                    {
                        string scoreValue = "0";

                        //because we are only doing one survey question there shoudl be a rcord
                        if (audienceDefinition.DefinitionSurveyQuestionList[0] != null)
                        {
                            SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[0];

                            if (audienceSurveyQuestion.ScoreData.Length > secondCounter)
                            {
                                DialData dialData = audienceSurveyQuestion.ScoreData[secondCounter];
                                scoreValue = dialData.Score.ToString();
                            }
                        }


                        chartData += ", " + scoreValue;
                    }
                }
                chartData += "]";

                if (secondCounter != maxSeconds)
                {
                    chartData += ",";
                }

            }


            chartData += "]);";

            return chartData;
        }
        public static string WriteChartTableWithTuneOut(AudienceDefinition[] audienceDefinitionList, CMM.DialProject dialProject = null)
        {
            string chartData = "";

            chartData = "chartData = google.visualization.arrayToDataTable([";
            chartData += "['Sec' ";

            //DJR 2.23.21
            if (dialProject != null)
            {
                if (dialProject.AverageLine > 0)
                {
                    chartData += ", 'Avg', 'Avg (Tune Out)' ";
                }
            }
           

            //write the headers
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                if (audienceDefinition.IsChecked)
                {
                    chartData += ", '" + audienceDefinition.AudienceDefinitionName + "', '" + audienceDefinition.AudienceDefinitionName + " (Tune Out)" + "'";
                }
            }
            chartData += "],";

            //ocmpute the max seconds for consstiency
            #region
            int maxSeconds = 0;
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                if (audienceDefinition.DefinitionSurveyQuestionList[0] != null)
                {
                    if (audienceDefinition.MaxSeconds > maxSeconds)
                    {
                        maxSeconds = audienceDefinition.MaxSeconds-1;
                    }
                }
            }
            #endregion

            //write out the data
            for (int secondCounter = 0; secondCounter <= maxSeconds; secondCounter++)
            {
                chartData += System.Environment.NewLine + "['" + secondCounter + "' ";

                //DJR 2.23.21
                if (dialProject != null)
                {
                    if (dialProject.AverageLine > 0)
                    {
                        chartData += ", " + dialProject.AverageLine + ", -20";
                    }
                }

                //write the headers
                for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
                {
                    AudienceDefinition audienceDefinition = audienceDefinitionList[counter];

                    if (audienceDefinition.IsChecked)
                    {
                        string scoreValue = "0";
                        string tuneOutValue = "-20";

                        //because we are only doing one survey question there shoudl be a rcord
                        if (audienceDefinition.DefinitionSurveyQuestionList[0] != null)
                        {
                            SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[0];
                    
                            if (audienceSurveyQuestion.ScoreData.Length > secondCounter)
                            {
                                DialData dialData = audienceSurveyQuestion.ScoreData[secondCounter];
                                scoreValue = dialData.Score.ToString();

                                if (dialData.TotalTuneOutRecords > 0)
                                {
                                    tuneOutValue = dialData.Score.ToString(); // dialData.TotalTuneOutRecords.ToString();
                                }
                            }
                        }
                        chartData += ", " + scoreValue + ", " + tuneOutValue;
                    }
                }


                chartData += "]";

                if (secondCounter != maxSeconds)
                {
                    chartData += ",";
                }

            }


            chartData += "]);";

            return chartData;
        }
        public static string WriteSeriesOption(AudienceDefinition[] audienceDefinitionList, CMM.DialProject dialProject = null)
        {
            string seriesData = "";

            seriesData = "series: " + System.Environment.NewLine;
            seriesData += "{" + System.Environment.NewLine;
            //write the headers
            int numRecords = 0;
            int seriesLineWidth = 1;

            if (dialProject != null)
            {
                seriesLineWidth = dialProject.SeriesLineWidth;
                if (seriesLineWidth == 0)
                {
                    seriesLineWidth = 1;
                }
                if (dialProject.AverageLine > 0)
                {
                    seriesData += "     " + numRecords + ": {color: '" + dialProject.AverageLineColor + "', lineWidth:  " + dialProject.AverageLineWidth + "}"; 
                    numRecords++;
                }
            }
            
            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];
                if (audienceDefinition.IsChecked)
                {

                    if (numRecords > 0)
                    {
                        seriesData += "," + System.Environment.NewLine;

                    }
                    seriesData += "     " + numRecords + ": {color: '" + audienceDefinition.AudienceDefinitionColor + "', lineWidth:  " + seriesLineWidth + "}";
                    numRecords++;
                }

            }


            seriesData += System.Environment.NewLine; ;
            seriesData += "}";

            return seriesData;
        }
        public static string WriteSeriesOptionWithTuneOut(AudienceDefinition[] audienceDefinitionList, CMM.DialProject dialProject = null)
        {
            string seriesData = "";

            seriesData = "series: " + System.Environment.NewLine;
            seriesData += "{" + System.Environment.NewLine;
            //write the headers
            int numRecords = 0;
            int seriesLineWidth = 1;

            if (dialProject != null)
            {
                seriesLineWidth = dialProject.SeriesLineWidth;
                if (seriesLineWidth == 0)
                {
                    seriesLineWidth = 1;
                }

                if (dialProject.AverageLine > 0)
                {
                    seriesData += "     " + numRecords + ": {lineWidth: " + dialProject.AverageLineWidth + ", pointSize:0, color: '" + dialProject.AverageLineColor + "'}," + System.Environment.NewLine;
                    numRecords++;

                    //tune out series
                    seriesData += "     " + numRecords + ": {pointSize: 0, color: '" + dialProject.AverageLineColor + "'}";
                    numRecords++;
                }
            }
           

            for (int counter = 0; counter < audienceDefinitionList.Length; counter++)
            {
                AudienceDefinition audienceDefinition = audienceDefinitionList[counter];
                if (audienceDefinition.IsChecked)
                {

                    if (numRecords > 0)
                    {
                        seriesData += "," + System.Environment.NewLine;

                    }
                    seriesData += "     " + numRecords + ": {lineWidth: " + seriesLineWidth + ", pointSize:0, color: '" + audienceDefinition.AudienceDefinitionColor + "'}," + System.Environment.NewLine;
                    numRecords++;

                    //tune out series
                    seriesData += "     " + numRecords + ": {pointSize: 15, color: '" + audienceDefinition.AudienceDefinitionColor + "'}";
                    numRecords++;
                }

            }


            seriesData += System.Environment.NewLine; ;
            seriesData += "}";

            return seriesData;
        }
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        public class SurveyAudienceDefinitionSurveyQuestion
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 393;
            /*************************************************************************/

            /*************************************************************************/
            public int SurveyAudienceDefinitionSurveyQuestionID = 0;
            public int SurveyAudienceDefinitionID = 0;
            public int SurveyQuestionID = 0;
            public int SurveyAudienceDefinitionSurveyQuestionSample = 0;
            public int SurveyAudienceDefinitionSurveyQuestionMin = -1;
            public int SurveyAudienceDefinitionSurveyQuestionMax = 0;
            public int SurveyAudienceDefinitionSurveyQuestionAverage = 0;
            public int SurveyAudienceDefinitionSurveyQuestionMaxSeconds = 0;

            //for average computations
            public int GrandTotalScores = 0;
            public int GrandTotalRecords = 0;
            public DialData[] ScoreData = new DialData[5000];

            /*************************************************************************/
            #endregion

            /*************************************************************************/
            public SurveyAudienceDefinitionSurveyQuestion()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.LoadRecord(" + function + ")";
                try
                {
                    this.SurveyAudienceDefinitionSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionID", localFunction));
                    this.SurveyAudienceDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionID", localFunction));
                    this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionSample = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionSample", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionMin = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionMin", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionMax = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionMax", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionAverage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionAverage", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionMaxSeconds = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionMaxSeconds", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void Add(int surveyAudienceDefinitionID, int surveyQuestionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-survey-question-add");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.MasterTableID, fieldName, this.SurveyAudienceDefinitionSurveyQuestionID, fieldValue, trackChanges);
            }
            public static AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion GetByAudienceDefinitionSurveyQuestion(int surveyAudienceDefinitionID, int surveyQuestionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = new SurveyAudienceDefinitionSurveyQuestion();
                string localFunction = "AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.GetByAudienceDefinitionSurveyQuestion";
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-survey-question-list-by-defintion-id-survey-question");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        audienceSurveyQuestion = new AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion();
                        audienceSurveyQuestion.LoadRecord(row, localFunction);
                        break;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return audienceSurveyQuestion;

            }
            public static AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion[] ListBySurveyAudienceDefinitionID(int surveyAudienceDefinitionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion[] list = new AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion[0];
                int counter = 0;
                string localFunction = "AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.ListBySurveyAudienceDefinitionID";
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-survey-question-list-by-survey-audience-defintion-id");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    dt = data.GetData(true, localFunction);
                    list = new AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;

            }
            public int LoadDataScoreInformation()
            {
                AudienceDefinition.SurveyAudienceSurveyQuestionScore[] localScoreData = AudienceDefinition.SurveyAudienceSurveyQuestionScore.List(this.SurveyAudienceDefinitionSurveyQuestionID);

                //find the max value
                int maxSecondValue = 0;
                for (int scoreDataCounter = 0; scoreDataCounter < localScoreData.Length; scoreDataCounter++)
                {
                    SurveyAudienceSurveyQuestionScore scoreRecord = localScoreData[scoreDataCounter];
                    if (maxSecondValue < scoreRecord.Second)
                    {
                        maxSecondValue = scoreRecord.Second;
                    }
                }

                //now that we have the max value we ca initialze
                maxSecondValue++;
                this.ScoreData = new DialData[maxSecondValue];

                //initilaze all value
                for (int scoreDataCounter = 0; scoreDataCounter < this.ScoreData.Length; scoreDataCounter++)
                {
                    this.ScoreData[scoreDataCounter] = new DialData();
                    this.ScoreData[scoreDataCounter].SecondCount = scoreDataCounter;
                    this.ScoreData[scoreDataCounter].TotalTuneOutRecords = 0;

                    if (scoreDataCounter == 0)
                    {
                        this.ScoreData[scoreDataCounter].Score = 50; //start in the middle

                    }


                }

                int lastScore = 50;
                for (int scoreDataCounter = 0; scoreDataCounter < this.ScoreData.Length; scoreDataCounter++)
                {
                    DialData dialData = this.ScoreData[scoreDataCounter];

                    //find the 
                    for (int localScoreCounter = 0; localScoreCounter < localScoreData.Length; localScoreCounter++)
                    {
                        if (scoreDataCounter < localScoreCounter)
                        {
                            SurveyAudienceSurveyQuestionScore scoreRecord = localScoreData[scoreDataCounter];

                            if (scoreRecord.Second == dialData.SecondCount)
                            {
                                lastScore = scoreRecord.Score;
                                dialData.TotalTuneOutRecords = scoreRecord.TuneOutCount;
                                break;
                            }
                        }
                       
                    }

                    dialData.Score = lastScore;
                }

                //here
                return maxSecondValue;
            }
            /*************************************************************************/

            /*************************************************************************/
            public void InitializeScoreData()
            {
                for (int counter = 0; counter < this.ScoreData.Length; counter++)
                {
                    this.ScoreData[counter] = new DialData();
                }
            }
            /*************************************************************************/
        }
        /*************************************************************************/

        /*************************************************************************/
        public class SurveyAudienceSurveyQuestionScore
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 394;
            /*************************************************************************/

            /*************************************************************************/
            public int SurveyAudienceSurveyQuestionScoreID = 0;
            public int SurveyAudienceDefinitionSurveyQuestionID = 0;
            public int Second = 0;
            public int Score = 0;
            public int TuneOutCount = 0;
            /*************************************************************************/

            /*************************************************************************/
            #endregion

            /*************************************************************************/
            public SurveyAudienceSurveyQuestionScore()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AudienceDefinition.SurveyAudienceSurveyQuestionScore.LoadRecord(" + function + ")";
                try
                {
                    this.SurveyAudienceSurveyQuestionScoreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceSurveyQuestionScoreID", localFunction));
                    this.SurveyAudienceDefinitionSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionSurveyQuestionID", localFunction));
                    this.Second = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Second", localFunction));
                    this.Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Score", localFunction));
                    this.TuneOutCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TuneOutCount", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void Add(int surveyAudienceDefinitionSurveyQuestionID, int second, int score, int tuneOutCount)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-score-add");
                    data.AddParam("@SurveyAudienceDefinitionSurveyQuestionID", surveyAudienceDefinitionSurveyQuestionID);
                    data.AddParam("@Second", second);
                    data.AddParam("@Score", score);
                    data.AddParam("@TuneOutCount", tuneOutCount);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static AudienceDefinition.SurveyAudienceSurveyQuestionScore[] List(int surveyAudienceDefinitionSurveyQuestionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AudienceDefinition.SurveyAudienceSurveyQuestionScore[] list = new AudienceDefinition.SurveyAudienceSurveyQuestionScore[0];
                int counter = 0;
                    string localFunction = "AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.ListBySurveyQuestion";
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-score-list");
                    data.AddParam("@SurveyAudienceDefinitionSurveyQuestionID", surveyAudienceDefinitionSurveyQuestionID);
                    dt = data.GetData(true, localFunction);
                    list = new AudienceDefinition.SurveyAudienceSurveyQuestionScore[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new AudienceDefinition.SurveyAudienceSurveyQuestionScore();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;

            }
            /*************************************************************************/


        }
        /*************************************************************************/

        /*************************************************************************/
        public class UserSurvey
        {
            #region
            /*************************************************************************/
            public const int MasterTableID = 384;
            /*************************************************************************/

            /*************************************************************************/
            public int AudienceDefinitionUserSurveyID = 0;
            public int SurveyAudienceDefinitionID = 0;
            public int UserSurveyID = 0;
            public int SurveyQuestionID = 0;
            /*************************************************************************/
            #endregion

            /*************************************************************************/
            public UserSurvey()
            {

            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "AudienceDefinition.UserSurvey.LoadRecord(" + function + ")";
                try
                {
                    this.AudienceDefinitionUserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AudienceDefinitionUserSurveyID", localFunction));
                    this.SurveyAudienceDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyAudienceDefinitionID", localFunction));
                    this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", localFunction));                    
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void Add(int surveyAudienceDefinitionID, int userSurveyID, int surveyQuestionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-user-survey-add");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    data.AddParam("@userSurveyID", userSurveyID);
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    data.Execute();
                }                
                finally
                {
                    data.Dispose();
                }                
            }
            public static void DELETE_RemoveAllRecordsByDefinition(int surveyAudienceDefinitionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-user-survey-remove-all");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static AudienceDefinition.UserSurvey[] ListByDefinition(int surveyAudienceDefinitionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AudienceDefinition.UserSurvey[] list = new AudienceDefinition.UserSurvey[0];
                int counter = 0;
                string localFunction = "AudienceDefinition.UserSurvey.ListbyAudienceDefinition";
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-user-survey-list-by-definition");
                    data.AddParam("@SurveyAudienceDefinitionID", surveyAudienceDefinitionID);
                    dt = data.GetData(true, localFunction);
                    list = new AudienceDefinition.UserSurvey[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new AudienceDefinition.UserSurvey();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;

            }
            public static AudienceDefinition.UserSurvey[] ListByProject(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AudienceDefinition.UserSurvey[] list = new AudienceDefinition.UserSurvey[0];
                int counter = 0;
                string localFunction = "AudienceDefinition.UserSurvey.ListByProject";
                try
                {
                    data.StoredProcedure = "AudienceDefinition_Process";
                    data.AddParam("@Type", "audience-definition-user-survey-list-by-project");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, localFunction);
                    list = new AudienceDefinition.UserSurvey[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new AudienceDefinition.UserSurvey();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }
                }
                catch
                {

                }
                finally
                {
                    data.Dispose();
                }

                return list;

            }
            /*************************************************************************/

        }
        /*************************************************************************/

        /*************************************************************************/
        public class DialData
        {
            public int SecondCount = 0;
            public int Score = 0;
            public int TotalRecords = 0;
            public float TotalScore = 0;

            public int TotalTuneOutRecords = 0;

            public bool ValidRecord = false;

            public DialData() { }

            public static DialData[] InitializeArray(int numSeconds)
            {
                DialData[] dialDataList = new DialData[numSeconds + 1];

                for (int counter = 0; counter < dialDataList.Length; counter++)
                {
                    dialDataList[counter] = new DialData();
                }

                return dialDataList;
            }
            public static AudienceDefinition[] ComputeChartData(AudienceDefinition[] audienceDefinitionList, int surveyQuestionID)
            {
                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

                //get a list of all the user surveys for that project
                AudienceDefinition.UserSurvey[] audienceDefinitionUserSurveyList = AudienceDefinition.UserSurvey.ListByProject(surveyQuestion.ProjectID);

                AudienceDefinition.UserSurvey[] filteredSurveyQuestionDefinitionUserSurveyList = Array.FindAll(audienceDefinitionUserSurveyList, x => x.SurveyQuestionID == 0);

                //loop through each auidence definition
                for (int audienceDefinitionCounter = 0; audienceDefinitionCounter < audienceDefinitionList.Length; audienceDefinitionCounter++)
                {
                    AudienceDefinition audienceDefinition = audienceDefinitionList[audienceDefinitionCounter];

                    //filter out the user survey recods for this audience definitaiton
                    AudienceDefinition.UserSurvey[] filteredAudienceDefinitionUserSurveyList = Array.FindAll(filteredSurveyQuestionDefinitionUserSurveyList, x => x.SurveyAudienceDefinitionID == audienceDefinition.SurveyAudienceDefinitionID);

                    //get the user survey record to work with
                    CMM.UserSurvey[] userSurveyList = new CMM.UserSurvey[filteredAudienceDefinitionUserSurveyList.Length];

                    //load all the user survey and data
                    for (int userSurveyCounter = 0; userSurveyCounter < filteredAudienceDefinitionUserSurveyList.Length; userSurveyCounter++ )
                    {
                        AudienceDefinition.UserSurvey audienceDefinitionUserSurvey = filteredAudienceDefinitionUserSurveyList[userSurveyCounter];

                        userSurveyList[userSurveyCounter] = new CMM.UserSurvey(audienceDefinitionUserSurvey.UserSurveyID);
                        userSurveyList[userSurveyCounter].LoadSurveyData();
                    }


                    //now compute chart data
                    audienceDefinition.DialDataResults = ComputeChartData(userSurveyList, surveyQuestionID);

                    //get the average
                    audienceDefinition.AudienceSurveyQuestionDefinitionAverage = ComputeAverage(userSurveyList, surveyQuestionID);
                    audienceDefinition.AudienceSurveyQuestionDefinitionSampleSize = filteredAudienceDefinitionUserSurveyList.Length;
                }

                return audienceDefinitionList;
            }
            public static DialData[] ComputeChartData(CMM.UserSurvey[] userSurveyList, int surveyQuestionID)
            {

                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

                CMM.UserSurveyData[] tuneOutData = surveyQuestion.LoadTuneOutData();

                DialData[] dialDataResults = new DialData[0];

                int maxSecondValue = 0;

                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    //get the user survey to work with
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                    string userData = userSurvey.GetDataVerbatim2(surveyQuestionID);

                    if (!string.IsNullOrEmpty(userData))
                    {
                        string[] dialData = Functions.Split(userData, ";");

                        for (int dataCounter = 0; dataCounter < dialData.Length; dataCounter++)
                        {
                            string data = dialData[dataCounter];
                            string[] dataArray = Functions.Split(data, ":");

                            if (dataArray.Length == 2)
                            {
                                string dataSeconds = dataArray[0];
                                string dataScoreString = dataArray[1];

                                int dataScore = Functions.cmm_cint(dataScoreString);

                                int secondValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_csng(dataSeconds), 0));
                                int scoreValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_clng(dataScore), 0));

                                if (maxSecondValue < secondValue)
                                {
                                    maxSecondValue = secondValue;
                                }
                            }
                        }

                    }

                }

                //initialize the dial results
                dialDataResults = DialData.InitializeArray(maxSecondValue);

                //loop through again and now add the data
                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    //get the user survey to work with
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    string userData = userSurvey.GetDataVerbatim2(surveyQuestionID);

                    if (!string.IsNullOrEmpty(userData))
                    {
                        string[] dialData = Functions.Split(userData, ";");

                        for (int dataCounter = 0; dataCounter < dialData.Length; dataCounter++)
                        {
                            string data = dialData[dataCounter];
                            string[] dataArray = Functions.Split(data, ":");

                            if (dataArray.Length == 2)
                            {
                                string dataSeconds = dataArray[0];
                                string dataScore = dataArray[1];

                                int secondValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_csng(dataSeconds), 0));
                                int scoreValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_clng(dataScore), 0));

                                dialDataResults[secondValue].TotalRecords++;
                                dialDataResults[secondValue].TotalScore += scoreValue;
                            }
                        }

                    }

                    for (int tuneOutDataCounter = 0; tuneOutDataCounter < tuneOutData.Length; tuneOutDataCounter++)
                    {
                        UserSurveyData userSurveyData = tuneOutData[tuneOutDataCounter];

                        if (userSurveyData.UserSurveyID == userSurvey.UserSurveyID)
                        {
                            int tuneOutSeconds = CMM.Functions.cmm_cint(userSurveyData.MediaTime);

                            dialDataResults[tuneOutSeconds].TotalTuneOutRecords++;
                        }
                    }
                }

                for (int counter = 0; counter < dialDataResults.Length; counter++)
                {
                    DialData dialData = dialDataResults[counter];

                    double score = Functions.cmm_divide(dialData.TotalScore, dialData.TotalRecords);

                    dialData.Score = Functions.cmm_cint(Functions.RoundDownAt5(score, 0));
                }


                return dialDataResults;
            }
            public static int ComputeAverage(CMM.UserSurvey[] userSurveyList, int surveyQuestionID)
            {

                int grandTotalScore = 0;
                int grandTotalRecords = 0;
                int grandTotalAverage = 0;

                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    //get the user survey to work with
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                    string userData = userSurvey.GetDataVerbatim2(surveyQuestionID);

                    if (!string.IsNullOrEmpty(userData))
                    {
                        string[] dialData = Functions.Split(userData, ";");

                        for (int dataCounter = 0; dataCounter < dialData.Length; dataCounter++)
                        {
                            string data = dialData[dataCounter];
                            string[] dataArray = Functions.Split(data, ":");

                            if (dataArray.Length == 2)
                            {
                                string dataSeconds = dataArray[0];
                                string dataScoreString = dataArray[1];

                                int dataScore = Functions.cmm_cint(dataScoreString);

                                int secondValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_csng(dataSeconds), 0));
                                int scoreValue = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_clng(dataScore), 0));

                                //calculate the grand totals so we can get an average
                                grandTotalScore += scoreValue;
                                grandTotalRecords++;                                
                            }
                        }

                    }

                }

                double averageScore = Functions.cmm_divide(grandTotalScore, grandTotalRecords);
                grandTotalAverage = Functions.cmm_cint(Functions.RoundDownAt5(averageScore, 0));

                return grandTotalAverage;
            }
        }
        /*************************************************************************/
    }
}
