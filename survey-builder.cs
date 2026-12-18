using DocumentFormat.OpenXml.Office2013.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.StationMonitorXML;

namespace CMM
{
    public class SurveyBuilder
    {
        //*********************************************************************************************
        // MAX ASK COIN FLIP GROUP CREATION
        //*********************************************************************************************
        public static string CreateMaxAskCoinFlipGroup()
        {
            int projectID = 309155;
            int rotateStartSurveyQuestionID = 761675;
            int quotaTarget = 100;
            int maxAnswers = 4;
            string groupLabel = "DIONTEST";

            return CreateMaxAskCoinFlipGroup(projectID, rotateStartSurveyQuestionID, quotaTarget, maxAnswers, groupLabel);
        }
        public static string CreateMaxAskCoinFlipGroup(int projectID, int rotateStartSurveyQuestionID, int quotaTarget, int maxAnswers, string groupLabel)
        {
            //****************************************************************************
            //Set up Variables
            //****************************************************************************
            #region
            string groupSurveyQuestionList = "";

            //this is the total number of groups (will be computed later)
            int numberOfGroups = 0;

            CMM.Quota[] quotaList = null;  //this will be list of quotas
            CMM.SurveyQuestion[] projectSurveyQuestionList = null; //easiser referen e
            string jsonMessage = null; //
            int groupIndex = 0;
            CMM.Project project = null;
            #endregion
            //****************************************************************************

            //****************************************************************************
            // LOAD VARIABLES AND VALIDATED
            //****************************************************************************
            #region

            //get the project and load all the options
            //show error if it's not right
            #region
            project = new Project(projectID);
            if (project.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error: Invalid Project");
            }

            //make sure the questions are re-ordered before we begin
            SurveyQuestion.ReOrder(projectID);

            //load the questions and assign to an easier to use variable
            project.LoadQuestions();            
            projectSurveyQuestionList = project.SurveyQuestions;
            #endregion

            //make sure we have a Survey Question
            #region
            if (rotateStartSurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error: Need to select a Survey Question");
            }

            //make sure it's in the project           
            CMM.SurveyQuestion rotatSurveyQuestion = CMM.SurveyQuestion.Find(projectSurveyQuestionList, rotateStartSurveyQuestionID);
            if (rotatSurveyQuestion.SurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "ERROR:  That question selected isn't in this Project");
            }

            if ((rotatSurveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_ROTATE) || (rotatSurveyQuestion.BlockSurveyQuestionID != 0))
            {
                return CMM.JSON.jsonWrite(false, "ERROR: Question Selected isn't a Rotate Block");
            }
            #endregion

            //make sure we have a GROUP LABLE
            #region
            if (string.IsNullOrEmpty(groupLabel))
            {
                return CMM.JSON.jsonWrite(false, "ERROR:  ENTER A GROUP LABEL");
            }
            #endregion

            //check the number of options answer
            #region
            if (maxAnswers <= 0)
            {
                return CMM.JSON.jsonWrite(false, "Error: You didn't select the number of Options to Answer");

            }
            #endregion

            //let's find out how many groups we have
            //loop through all the survey questions, until we find, the rotate start
            //then loop through all the questions until we find the rotate end
            //count the number of group starts
            #region
            bool foundStartRotateQuestion = false;
            bool foundEndRotateQuestion = false;
            for (int surveyQuestionCounter = 0; surveyQuestionCounter < projectSurveyQuestionList.Length; surveyQuestionCounter++)
            {
                CMM.SurveyQuestion surveyQuestion = projectSurveyQuestionList[surveyQuestionCounter];
                if (surveyQuestion.SurveyQuestionID == rotateStartSurveyQuestionID)
                {
                    foundStartRotateQuestion = true;
                }
                
                if (surveyQuestion.BlockSurveyQuestionID == rotatSurveyQuestion.SurveyQuestionID)
                {
                    if (foundStartRotateQuestion)
                    {
                        foundEndRotateQuestion = true;
                        break;
                    }
                }

                //if we found the rotate start then let's 
                //count the groups
                if (foundStartRotateQuestion)
                {
                    //we only want to search for the GROUP START, (Block ID==0)
                    if ((surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_GROUP) && (surveyQuestion.BlockSurveyQuestionID == 0))
                    {
                        if (!string.IsNullOrEmpty(groupSurveyQuestionList))
                        {
                            groupSurveyQuestionList += ",";
                        }

                        groupSurveyQuestionList += surveyQuestion.SurveyQuestionID;

                    }
                }
            }

            //make sure we found both the start and finish rotate block
            if ((!foundEndRotateQuestion) || (!foundStartRotateQuestion))
            {
                return CMM.JSON.jsonWrite(false, "Error: You didn't select the number of Options to Answer");
            }
            #endregion

            //make sure we have some groups
            #region
            string[] surveyQuestionGroupArray = Functions.Split(groupSurveyQuestionList, ",");
            for (int counter = 0; counter < surveyQuestionGroupArray.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionGroupArray[counter]);
                if (surveyQuestionID > 0)
                {
                    numberOfGroups++;
                }
            }
            if (numberOfGroups <= 0)
            {
                return CMM.JSON.jsonWrite(false, "Error: Couldn't find any Groups");
            }
            #endregion

            #endregion
            //****************************************************************************
            // END VALIDATION
            //****************************************************************************

            //****************************************************************************
            // LOOP through all the Group Starts and make sure they have labels
            // and the coresponding Group ENDs
            //****************************************************************************
            #region
            groupIndex = 0;
            for (int counter = 0; counter < surveyQuestionGroupArray.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionGroupArray[counter]);
                if (surveyQuestionID > 0)
                {
                    groupIndex++;
                    string groupIndexLabel = groupLabel + "_" + groupIndex;
                    CMM.SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);
                    string questionlabel = surveyQuestion.StoreQuestion;

                    //see if the label doesn't already ghave the group index label
                    if (!Functions.cmm_stringExists(questionlabel, groupIndexLabel))
                    {
                        questionlabel += "_" + groupIndexLabel;
                        surveyQuestion.Update("StoreQuestion", questionlabel);
                    }
                }
            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // CREATE the DATA STORE Counter, before the start of the ROTATE BLOCK
            // and add a repsonse item for each OPTION number
            //****************************************************************************
            #region
            string masterDataStoreLabel = "DS_COUNTER_" + groupLabel;
            CMM.SurveyQuestion masterDataStoreSurveyQuestion = new SurveyQuestion();
            masterDataStoreSurveyQuestion.ProjectID = projectID;
            masterDataStoreSurveyQuestion.Add();
            masterDataStoreSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_DATA_STORE);
            masterDataStoreSurveyQuestion.Update("StoreQuestion", masterDataStoreLabel);
            masterDataStoreSurveyQuestion.Update("QuestionOrder", rotatSurveyQuestion.QuestionOrder + 1);
            masterDataStoreSurveyQuestion.Update("TempShowOrder", -1);
            //now add the resonse list
            for (int groupCounter1 = 1; groupCounter1 <= numberOfGroups; groupCounter1++)
            {
                ResponseList responseList = new ResponseList();
                responseList.SurveyQuestionID = masterDataStoreSurveyQuestion.SurveyQuestionID;
                responseList.OptionValue = groupCounter1.ToString();
                responseList.EnglishOptionText = groupLabel + "_" + groupCounter1;
                responseList.Add();
            }
            #endregion
            //****************************************************************************


            //****************************************************************************
            // CREATE the Quota Group
            //****************************************************************************
            #region
            string quotaGroupName = "COUNTER_" + groupLabel;
            jsonMessage = QuotaGroup.Add(projectID, quotaGroupName, 1);
            CMM.JSONMessage jSONMessage = CMM.JSON.Deserialize(jsonMessage);
            int quotaGroupID = Functions.cmm_cint(jSONMessage.message);
            if (quotaGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error: Couldn't Create Quota Group");

            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // CREATE the Quotas within the QUOTA GROUP
            //****************************************************************************
            #region
            groupIndex = 0;
            quotaList = new Quota[surveyQuestionGroupArray.Length];
            for (int counter = 0; counter < surveyQuestionGroupArray.Length; counter++)
            {
                quotaList[counter] = new CMM.Quota();
                groupIndex++;
                string quotaName = "Q_" + groupLabel + "_" + groupIndex;
                string quotaAdd = CMM.Quota.Add(projectID, quotaGroupID, quotaName);
                CMM.JSONMessage quotaJSONMessage = CMM.JSON.Deserialize(quotaAdd);
                int quotaID = Functions.cmm_cint(quotaJSONMessage.message);
                quotaList[counter] = new Quota(quotaID);
                quotaList[counter].Update("WebTarget", quotaTarget);


                //add a survey option
                CMM.Filters newFilter = new CMM.Filters();
                newFilter.SurveyQuotaID = quotaID;
                newFilter.AddV2();

                //add a filter for that quota
                CMM.FilterOptions filterOption = new CMM.FilterOptions();
                filterOption.SurveyOptionID = newFilter.SurveyOptionID;
                filterOption.OptionSurveyQuestionID = masterDataStoreSurveyQuestion.SurveyQuestionID;
                filterOption.OptionValues = groupIndex.ToString();
                filterOption.OptionOperator = "=";
                filterOption.Add();
            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // CREATE the Quota Check, add it to the end of the survey
            // and tag the QuotaGroup
            //****************************************************************************
            #region
            SurveyQuestion.ReOrder(projectID);
            project.LoadQuestions();
            projectSurveyQuestionList = project.SurveyQuestions;

            for (int counter = 0; counter < projectSurveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = projectSurveyQuestionList[counter];

                //if we found the finish
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FINISHED)
                {
                    CMM.SurveyQuestion quotaCheckSurveyQuestion = new SurveyQuestion();
                    quotaCheckSurveyQuestion.ProjectID = projectID; 
                    quotaCheckSurveyQuestion.Add();

                    //make it a quotacheck
                    quotaCheckSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_QUOTACHECK);
                    string storeQuestion = "QuotaCheck_" + groupLabel;
                    quotaCheckSurveyQuestion.Update("StoreQuestion", storeQuestion);
                    quotaCheckSurveyQuestion.Update("TempShowOrder", 999);
                    quotaCheckSurveyQuestion.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                    quotaCheckSurveyQuestion.Update("Param_RedirectFinalStatus", 0);
                    quotaCheckSurveyQuestion.Update("QuotaCheckByPassIHeart", 0);
                    QuotaGroup quotaGroup = new QuotaGroup(quotaGroupID);
                    quotaGroup.Update("CheckSurveyQuestionID", quotaCheckSurveyQuestion.SurveyQuestionID);
                    break;

                }
            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // Inside each option GROUP, add a SKIP, JUMP TO LABEL
            //****************************************************************************
            #region
            groupIndex = 0;
            for (int questionCounter = 0; questionCounter < surveyQuestionGroupArray.Length; questionCounter++ )
            {
                //before each group, let's rorder, and reload the question list
                SurveyQuestion.ReOrder(projectID);
                project.LoadQuestions();
                projectSurveyQuestionList = project.SurveyQuestions;


                int surveyQuestionID = Functions.cmm_cint(surveyQuestionGroupArray[questionCounter]);
                CMM.SurveyQuestion startGroupSurveyQuestion = new SurveyQuestion(surveyQuestionID);
                CMM.SurveyQuestion endGroupSurveyQuestion = new SurveyQuestion() ;
                groupIndex++;

                //find the end to the group
                #region
                for (int fullCounter = 0; fullCounter < projectSurveyQuestionList.Length; fullCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = projectSurveyQuestionList[fullCounter];
                    if ((surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_GROUP) && (surveyQuestion.BlockSurveyQuestionID == surveyQuestionID))
                    {
                        endGroupSurveyQuestion = surveyQuestion;
                        break;
                    }
                }
                #endregion


                if (endGroupSurveyQuestion.SurveyQuestionID > 0)
                {
                    string jumpToLabel = "JUMP_LABEL_" + groupLabel + "_" + groupIndex;
                    CMM.SurveyQuestion jumpLabelSurveyQuestion = new SurveyQuestion();
                    jumpLabelSurveyQuestion.ProjectID = projectID;
                    jumpLabelSurveyQuestion.Add();
                    jumpLabelSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_JUMP_TO_LABEL);
                    jumpLabelSurveyQuestion.Update("StoreQuestion", jumpToLabel);
                    jumpLabelSurveyQuestion.Update("QuestionOrder", endGroupSurveyQuestion.QuestionOrder+1);
                    jumpLabelSurveyQuestion.Update("TempShowOrder", -2);

                    string dataUpdateLabel = "DU_" + groupLabel + "_" + groupIndex;
                    CMM.SurveyQuestion dataUpdateSurveyQuestion = new SurveyQuestion();
                    dataUpdateSurveyQuestion.ProjectID = projectID;
                    dataUpdateSurveyQuestion.Add();
                    dataUpdateSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_DATAUPDATE);
                    dataUpdateSurveyQuestion.Update("StoreQuestion", dataUpdateLabel);
                    dataUpdateSurveyQuestion.Update("QuestionOrder", endGroupSurveyQuestion.QuestionOrder+1);
                    dataUpdateSurveyQuestion.Update("TempShowOrder", -2);
                    dataUpdateSurveyQuestion.Update("Param_AppendRecords", 1);
                    dataUpdateSurveyQuestion.Update("UpdateValue", groupIndex);
                    dataUpdateSurveyQuestion.Update("UpdateSurveyQuestionID", masterDataStoreSurveyQuestion.SurveyQuestionID);

                    //now do the skip questions
                    string skipLabel = "SKIP_" + groupLabel + "_" + groupIndex;
                    CMM.SurveyQuestion skipSurveyQuestion = new SurveyQuestion();
                    skipSurveyQuestion.ProjectID = projectID;
                    skipSurveyQuestion.Add();
                    skipSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_SKIP);
                    skipSurveyQuestion.Update("StoreQuestion", skipLabel);
                    skipSurveyQuestion.Update("QuestionOrder", startGroupSurveyQuestion.QuestionOrder+1);
                    skipSurveyQuestion.Update("TempShowOrder", 1);
                    skipSurveyQuestion.Update("SkipToSurveyQuestionID", jumpLabelSurveyQuestion.SurveyQuestionID);

                    //now add the FILTERS for the skip label
                    //add a survey option
                    CMM.Filters newFilter = new CMM.Filters();
                    newFilter.SurveyQuestionID = skipSurveyQuestion.SurveyQuestionID;
                    newFilter.AddV2();

                    //add a filter for that quota
                    //first one is Max Number of Options
                    CMM.FilterOptions filterOption = new CMM.FilterOptions();
                    filterOption.SurveyOptionID = newFilter.SurveyOptionID;
                    filterOption.OptionSurveyQuestionID = Globals.OPTION_ANSWER_COUNT;
                    filterOption.OptionValues = maxAnswers.ToString();
                    filterOption.OptionOperator = ">=";
                    filterOption.OptionValueSurveyQuestionID2 = masterDataStoreSurveyQuestion.SurveyQuestionID;
                    filterOption.Add();

                    //second one is the quota
                    newFilter = new CMM.Filters();
                    newFilter.SurveyQuestionID = skipSurveyQuestion.SurveyQuestionID;
                    newFilter.AddV2();

                    CMM.Quota quota = quotaList[questionCounter];
                    filterOption = new CMM.FilterOptions();
                    filterOption.SurveyOptionID = newFilter.SurveyOptionID;
                    filterOption.OptionSurveyQuotaID = quota.QuotaID;
                    filterOption.OptionSurveyQuestionID = Globals.OPTION_QUOTAS;
                    filterOption.OptionValues = quota.QuotaID.ToString();
                    filterOption.OptionOperator = "FULL";
                    filterOption.Add();

                    //DIONX - CREATE THE FILTERS
                    //DS_AUDIO_CLIP <> GROUP INDEX
                    //DS_AUDIO_COUNTE >= MAX ANSWERS

                }
            }
            #endregion
            //****************************************************************************


            

            //****************************************************************************
            // All Done....RE-ORDER the questions
            //****************************************************************************
            SurveyQuestion.ReOrder(projectID);

            //****************************************************************************
            // We Are Done
            //****************************************************************************
            return CMM.JSON.jsonWrite(true, "success");

        }

        //*********************************************************************************************




    }
}
