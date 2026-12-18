using Amazon.Runtime.Internal;
using DocumentFormat.OpenXml.Office2013.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class ResearchFM2023
    {
        public static int InitializeUserSurveyRecord(int projectID = 0, int surveyPanelID = 0, string tempUserSurveyPanelID = "", bool testingMode = false)
        {

            string localFunction = "ResearchFM2023.InitializeUserSurveyRecord";
            /*******************************************************************/
            //this function will be called from the root/index.aspx page
            //it will bring in all neccessary values and then redirect to the 
            //initialize some variables for later
            /*******************************************************************/


            Project project = null;
            SurveyPanel surveyPanel = null;
            UserSurvey userSurvey = null;
            bool isWalkThrough = false;
            int userSurveyID = 0;

            //get some form values
            string walkthrough = Functions.FormData("wt");
            string surveyRandomCode = Functions.FormData("rfmr");
            string surveyVariable = Functions.FormData("rfmsv");

            bool focusGroupOverride = Functions.FormDataBool("fgpo"); //dion?
            int walkthroughID = Functions.FormDataNumber("wtid");
            int marketID = Functions.FormDataNumber("mid");
            bool byPassVerisoul = Functions.FormDataBool("bpv");

            try
            {

                //******************************************************************************
                //save cookies that will be needed
                //******************************************************************************
                #region

                //******************************************************************************
                //we want to see if a variable was passed in for WALKTHROUGH
                //******************************************************************************
                if ((walkthrough == "1") | (walkthrough == "y"))
                {
                    isWalkThrough = true;
                }
                #endregion

                //******************************************************************************
                //get the projectID or old SurveyID (pre July2017)
                //******************************************************************************
                #region                
                if (projectID == 0)
                {
                    projectID = Functions.FormDataNumber("sid");
                }

                //load the project, and make sure it exists
                project = new Project(projectID);

                //if it doesn't exixts
                if (project.ProjectID == 0)
                {
                    Error.ErrorPage("RFM-350.01");
                }

                project.LoadQuestions();

                if (project.SurveyQuestions.Length == 0)
                {
                    Error.ErrorPage("RFM-350.01");
                }
                #endregion

                //******************************************************************************
                //if we aren't in testing mode then make sure the random codes match up
                //******************************************************************************
                #region     
                if (!testingMode)
                {
                    if (Functions.LowerCase(project.SurveyRandomCode) != Functions.LowerCase(surveyRandomCode))
                    {
                        Error.ErrorPage("RFM-350.02");
                    }
                }
                #endregion

                //******************************************************************************
                //get survey panel company we are working with
                //******************************************************************************
                #region
                if (surveyPanelID == 0)
                {
                    surveyPanelID = Functions.FormDataNumber("oid");
                }
                //now load the survey panel
                surveyPanel = new SurveyPanel(surveyPanelID);

                //check that it's a valid survey panel ID;
                if (surveyPanel.SurveyPanelID == 0)
                {
                    Error.ErrorPage("RFM-350.03");
                }

                //check that it's a valid survey panel name;
                if (string.IsNullOrEmpty(surveyPanel.SurveyPanelName))
                {
                    Error.ErrorPage("RFM-350.04");
                }
                #endregion

                //******************************************************************************
                //so we have a valid survey panel so load their informations
                //******************************************************************************
                #region
                string surveyPanelUserID = Functions.FormData(surveyPanel.UserTag);

                if (testingMode)
                {
                    surveyPanelUserID = tempUserSurveyPanelID;
                }
                string userTag1 = Functions.FormData(surveyPanel.UserTag1);
                string userTag2 = Functions.FormData(surveyPanel.UserTag2);
                string userTag3 = Functions.FormData(surveyPanel.UserTag3);
                string userTag4 = Functions.FormData(surveyPanel.UserTag4);
                string userTag5 = Functions.FormData(surveyPanel.UserTag5);
                #endregion

                //******************************************************************************
                //so now create the SurveyPanelUser Tag based on the SurveyPanelID or
                //walkthrough, etc
                //******************************************************************************
                #region

                //******************************************************************************
                //If it's a walk through and we don't have a Survey Panel User ID then create 
                //a random one
                //******************************************************************************
                if ((isWalkThrough) & (string.IsNullOrEmpty(surveyPanelUserID)))
                {
                    surveyPanelUserID = "wt_" + Functions.RandomNumber(1000, 1) + Functions.RandomNumber(1000, 2) + Functions.RandomNumber(1000, 3);
                }

                //******************************************************************************
                //If this is the Outside survey panel, then we want to create a random number
                //******************************************************************************
                if (((surveyPanelID == CMM.Globals.SURVEYPANEL_RESEARCHFM_OUTSIDE) || (surveyPanelID == CMM.Globals.SURVEYPANEL_IHEARTMEDIA)))
                {
                    if ((string.IsNullOrEmpty(surveyPanelUserID)) || (surveyPanelUserID == "XXXXXXXXXX"))
                    {
                        surveyPanelUserID = "rnd_" + Functions.DateTimeStamp() + Functions.RandomNumber(1000, 3);

                        userTag1 = surveyPanelUserID;
                    }
                }

                //******************************************************************************
                //If this is the DEMO survey panel, then we want to create a random number
                //******************************************************************************
                if (surveyPanelID == Globals.SURVEYPANEL_DEMO)
                {
                    if (string.IsNullOrEmpty(surveyPanelUserID))
                    {
                        Error.ErrorPage("RFM-350.04B");
                    }
                    else
                    {
                        surveyPanelUserID = "demo_" + surveyPanelUserID + "_" + Functions.RandomNumber(1000, 1) + Functions.RandomNumber(1000, 1) + Functions.RandomNumber(1000, 1);
                        userTag1 = surveyPanelUserID;
                    }
                }
                #endregion

                //******************************************************************************
                //if after all of that, we don't have a SurveyPanelUserID, then we need 
                //to exit
                //******************************************************************************
                #region
                if (string.IsNullOrEmpty(surveyPanelUserID))
                {
                    Error.ErrorPage("RFM-350.05");
                }
                #endregion

                //******************************************************************************
                //if the survey panel has a tag that they want and we aren't bringing in that 
                //tag via the QUERY String, then we need to leave
                //******************************************************************************
                #region
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag1)) & (string.IsNullOrEmpty(userTag1)))
                {
                    Error.ErrorPage("RFM-350.06");
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag2)) & (string.IsNullOrEmpty(userTag2)))
                {
                    Error.ErrorPage("RFM-350.06");
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag3)) & (string.IsNullOrEmpty(userTag3)))
                {
                    Error.ErrorPage("RFM-350.06");
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag4)) & (string.IsNullOrEmpty(userTag4)))
                {
                    Error.ErrorPage("RFM-350.06");
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag5)) & (string.IsNullOrEmpty(userTag5)))
                {
                    Error.ErrorPage("RFM-350.06");
                }
                #endregion

                //******************************************************************************
                //Get the UserSurveyID.  If they haven't taken this survey before, then it will 
                //create one in our database. if we can't find a UserSurveyID then we need to leave, because there
                //was a problem
                //******************************************************************************        
                #region

                //get the userSurveyID
                userSurveyID = ResearchFM2023.CreateUserSurveyID(project, surveyPanelID, surveyPanelUserID, userTag1, userTag2, userTag3, userTag4, userTag5, isWalkThrough, marketID);
                if (userSurveyID == 0)
                {
                    Error.ErrorPage("RFM-350.07");
                }


                #endregion

                //******************************************************************************
                //load the usersurvey record, and the coookie values
                //******************************************************************************
                userSurvey = new UserSurvey(userSurveyID);

                //******************************************************************************
                //Tag the type of Device Being Used
                //******************************************************************************
                userSurvey.Update("SurveyBrowserTypeID", Functions.DeviceType());

                //******************************************************************************
                //Add Survey Variable if available
                //******************************************************************************
                if (!string.IsNullOrEmpty(surveyVariable))
                {
                    userSurvey.Update("SurveyVariable", surveyVariable);
                }

                //******************************************************************************
                //If we want to bypass verisoul
                //******************************************************************************
                if (byPassVerisoul)
                {
                    userSurvey.Update("ByPassVerisoul", true);
                }

                //******************************************************************************
                //if we are NOT doing a walkthrough, then  we need to check some survey
                //information to make sure everything is good to go
                //*************************************************3*****************************
                #region
                if (!isWalkThrough)
                {
                    //******************************************************************************
                    //this will check to see if the User has completed or the survey is no longer available		
                    //******************************************************************************
                    String surveyStatus = project.CheckStatus(userSurvey);

                } //isWalkThrough == false
                else
                {
                    //******************************************************************************
                    //If it's a walkthrough, then update the WalkThroughBy ID to associated who
                    //is walking through
                    //******************************************************************************
                    userSurvey.Update("WalkThroughBy", walkthroughID);

                }//(isWalkThrough = true)
                #endregion

                //******************************************************************************
                //Set The Survey Language (1=English, 2=Spanish, 3=Both)
                //******************************************************************************
                #region
                if (userSurvey.SurveyLanguage <= 0)
                {
                    switch (project.Language)
                    {
                        case 2: //spanish
                            userSurvey.Update("SurveyLanguage", "2");
                            break;
                        default:
                            //1, 3 (English, Both)
                            //default is 1-English"
                            userSurvey.Update("SurveyLanguage", "1");
                            break;
                    }

                }
                #endregion

                //******************************************************************************
                //Let's see if there are any questions with Enry Link Parameters
                //******************************************************************************
                CMM.SurveyQuestion[] surveyQuestionList = SurveyQuestion.SurveyQuestionList(projectID);
                surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_ENTRY_LINK_PARAMETER);
                if (surveyQuestionList.Length> 0)
                {
                    for (int questionCounter= 0; questionCounter < surveyQuestionList.Length; questionCounter++)
                    {
                        CMM.SurveyQuestion surveyQuestion = surveyQuestionList[questionCounter];

                        if (!string.IsNullOrEmpty(surveyQuestion.EntryLinkParameter))
                        {
                            string resultValue = Functions.GetQueryServerVariable(surveyQuestion.EntryLinkParameter);

                            //let's see if we ahve data for this question
                            bool hasQuestionData = userSurvey.HasData(surveyQuestion.SurveyQuestionID);
                            if (!hasQuestionData)
                            {
                                userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, resultValue, "", 0, "");
                            }

                        }
                    }
                   

                }
            }
            catch (Exception)
            {
                #region
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.sendEmail = false;
                log.ErrorLog();

                //redirect error page
                Error.ErrorPage("RFM-350.04E");
                #endregion
            }

            return userSurveyID;
        }

        public static bool HasVerisoul(Project project)
        {
            project.LoadQuestions();

            CMM.SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;

            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_VERISOUL);

            if (surveyQuestionList.Length > 0)
            {
                bool allowVerisoul = Functions.cmm_cbool(CMM.GlobalSettings.GetValue(483));                
                return allowVerisoul;
            }
            else
            {
                return false;
            }

        }
        public static int CreateUserSurveyID(Project project, int surveyPanelID, string surveyPanelUserID, string userTag1, string userTag2, string userTag3, string userTag4, string userTag5, bool isWalkThrough, int marketID)
        {

            int userSurveyID = 0;
          //dion  string email = "";

            //let's see if we already have the usersurveyuID
            userSurveyID = UserSurvey.FindRecord(project.ProjectID, surveyPanelID, surveyPanelUserID);

            //if we have a userSurveyID, return it
            if (userSurveyID > 0)
            {
                return userSurveyID;
            }

            //create defaults if no values
            userTag1 = Functions.cmm_defaultValue(userTag1, "N/A");
            userTag2 = Functions.cmm_defaultValue(userTag2, "N/A");
            userTag3 = Functions.cmm_defaultValue(userTag3, "N/A");
            userTag4 = Functions.cmm_defaultValue(userTag4, "N/A");
            userTag5 = Functions.cmm_defaultValue(userTag5, "N/A");

            //let's try and add it
            DatabaseConnect newRecord = new DatabaseConnect();
            try
            {
                newRecord.StoredProcedure = "UserSurvey_Process";
                newRecord.AddParam("@type", "usersurvey-add");
                newRecord.AddParam("@ProjectID", project.ProjectID);
                newRecord.AddParam("@SurveyPanelID", surveyPanelID);
                newRecord.AddParam("@SurveyPanelUserID", surveyPanelUserID);
                newRecord.AddParam("@SurveyPanelTag1", userTag1);
                newRecord.AddParam("@SurveyPanelTag2", userTag2);
                newRecord.AddParam("@SurveyPanelTag3", userTag3);
                newRecord.AddParam("@SurveyPanelTag4", userTag4);
                newRecord.AddParam("@SurveyPanelTag5", userTag5);
                newRecord.AddParam("@WalkThrough", Functions.CBoolToNumber(isWalkThrough));
                newRecord.AddParam("@MarketID", marketID);
                userSurveyID = newRecord.NewID();
            }
            catch (Exception ex)
            {
                Log log = new Log("UserSurvey.CreateUserSurveyID", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                newRecord.Dispose();
            }

            //make it start with the default start language
            UserSurvey.Update(userSurveyID, "SurveyLanguage", project.DefaultStartLanguage, false);

            return userSurveyID;
        }

        public static string RedirectToNewServer_2025(string queryString)
        {
            string researchSite = Functions.WebsiteSurveyResearchFM();
            string finalLink = researchSite + "?" + queryString;

            return finalLink;

        }

        public static SurveyQuestion[] SurveyProcessTesting(int userSurveyID)
        {
            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
            CMM.Project project = new Project(userSurvey.ProjectID);

            string hash1 = Hashcode.EncodeValue(userSurvey.UserSurveyID);
            string hash2 = Hashcode.EncodeValueSecondValue(userSurvey.UserSurveyID, hash1);

            return SurveyProcess(ref userSurvey, ref project, hash1, hash2, userSurveyID);

        }


        public static SurveyQuestion[] SurveyProcess(ref UserSurvey userSurvey, ref Project project, string userSurveyHash1, string userSurveyHash2, int userSurveyID = 0)
        {
            /**************************************************/
            //this function is called from the website itself
            /**************************************************/
            string localFunction = "ResearchFM2023.SurveyProcess";

            /**************************************************/
            /* iNITIALIZE */
            /**************************************************/
            SurveyQuestion[] askQuestion = new SurveyQuestion[1];
            askQuestion[0] = new SurveyQuestion();

            try
            {

                //**********************************************************************
                //we want to see if we have the proper User Survey Information
                //**********************************************************************
                if (userSurveyID == 0)
                {
                    userSurveyID = UserSurvey.UserSurveyValidate2023(userSurveyHash1, userSurveyHash2);
                }

                //**********************************************************************
                //if we don't have a userSurveyID
                //**********************************************************************
                if (userSurveyID == 0)
                {
                    Error.ErrorPage("RFM-300.05");
                    return askQuestion;
                }

                //**********************************************************************
                //now load up all the user survey information
                //**********************************************************************
                userSurvey = new UserSurvey(userSurveyID);

                //**********************************************************************
                //check to make sure it's a valid user survey record
                //**********************************************************************
                if (userSurvey.UserSurveyID == 0)
                {
                    Error.ErrorPage("RFM-300.05");
                    return askQuestion;
                }

                //**********************************************************************
                //just load the project information first
                //**********************************************************************
                project = new Project(userSurvey.ProjectID);

                //******************************************************************************
                //this will check to see if the User has completed or the survey is no longer available		
                //******************************************************************************
                if (!userSurvey.WalkThrough)
                {
                    bool isComplete = project.CheckCompleteStatus(userSurvey);
                    if ((isComplete) && (userSurvey.FinalStatusRedirect))
                    {
                        return askQuestion;
                    }
                    string surveyStatus = project.CheckStatus(userSurvey);
                }

                //**********************************************************************
                //if we don't have a question order, then we need to get it
                //**********************************************************************
                if (string.IsNullOrEmpty(userSurvey.QuestionOrder))
                {
                    project.LoadQuestions();
                    string questionOrder = SurveyQuestion.RotateSurveyQuestions(project, userSurvey.UserSurveyID);
                    userSurvey.Update("QuestionOrder", questionOrder);
                    userSurvey.QuestionOrder = questionOrder;
                }

                //**********************************************************************
                //Now load all the rest of the project data
                //**********************************************************************
                project.LoadAll();

                //**********************************************************************
                //if we have not survey questions, then no reason to go on
                //**********************************************************************
                if (project.SurveyQuestions.Length == 0)
                {
                    Error.ErrorPage("RFM-300.05");
                    return askQuestion;
                }

                //**********************************************************************
                //Now load up the user data
                //**********************************************************************
                userSurvey.LoadSurveyData();

                //**********************************************************************
                //This will look to see what question we should ask next based on 
                //previous questions and skip patterns
                //**********************************************************************	
                askQuestion = userSurvey.NextSurveyQuestionList2023(ref project);

                //**********************************************************************
                //Now the we are back and maybe we have set them up with a final status
                //we want to load it again and see what happens, and see if they ahve
                //a final status...if they do, then mov eon
                //**********************************************************************
                if (!string.IsNullOrEmpty(userSurvey.FinalStatus))
                {
                    if (!userSurvey.WalkThrough)
                    {
                        //**********************************************************************                    
                        //Only if we want to redirect based on FinalStatus
                        //**********************************************************************
                        if (userSurvey.FinalStatusRedirect)
                        {
                            SurveyPanel.Redirect(project, userSurvey);
                        }
                    }
                }

                //**********************************************************************
                //This will compute the percentage of the survey that is complete and 
                //update the UserSurvey Record as well 
                //**********************************************************************
                userSurvey.SurveyPercentComplete = project.CompletePercent(userSurvey);
                userSurvey.Update("SurveyPercentComplete", userSurvey.SurveyPercentComplete);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.AddNote("USID", userSurveyID);
                log.sendEmail = true;
                log.ErrorLog();
            }

            return askQuestion;
        }
    }
}
