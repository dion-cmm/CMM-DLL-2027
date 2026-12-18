using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.AudienceDefinition;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class UserSurvey_UserTag

    {
        #region
        private int MasterTableID = 604;


        public int UserSurveyUserTagID = 0;
        public int UserSurveyID = 0;
        public int ProjectID = 0;
        public string UserTagValue = "";

        public UserSurvey_UserTag() { }
        public UserSurvey_UserTag(int userSurveyUserTagID)
        {
            string localFunction = "UserSurvey_UserTag()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "UserSurvey_UserTag_Process";
                data.AddParam("@Type", "usersurvey-user-tag-information");
                data.AddParam("@UserSurveyUserTagID", userSurveyUserTagID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.UserSurveyUserTagID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyUserTagID"));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.UserTagValue = DatabaseConnect.DataRowField(row, "UserTagValue");
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyPost.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static UserSurvey_UserTag[] List(int projectID)
        {
            string localFunction = "UserSurvey_UserTag.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey_UserTag[] theList = new UserSurvey_UserTag[0];

            try
            {

                data.StoredProcedure = "UserSurvey_UserTag_Process";
                data.AddParam("@Type", "usersurvey-user-tag-list");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new UserSurvey_UserTag[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey_UserTag();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.UserSurveyUserTagID, fieldValue, trackChanges);
        }
        public static string Update(int userSurveyUserTagID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            UserSurvey_UserTag surveyPostUserTag = new UserSurvey_UserTag(userSurveyUserTagID);
            surveyPostUserTag.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public void Add()
        {
            string localFunction = "UserSurvey_UserTag.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "UserSurvey_UserTag_Process";
                data.AddParam("@Type", "usersurvey-user-tag-add");
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@UserTagValue", this.UserTagValue);
                data.NewID(true);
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
                data.Dispose();
            }

        }
      


        /***************************************************************************************************/
        public static void RemoveAll(int projectID)
        {
            string localFunction = "UserSurvey_UserTag.ReOrder()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "UserSurvey_UserTag_Process";
                data.AddParam("@Type", "usersurvey-user-tag-remove-all");
                data.AddParam("@ProjectID", projectID);
                data.Execute();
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
                data.Dispose();
            }


        }
      
        public static UserSurvey_UserTag Find(UserSurvey_UserTag[] userTagList, int userSurveyID)
        {
            UserSurvey_UserTag findRecord = new UserSurvey_UserTag();

            for (int counter = 0; counter < userTagList.Length; counter++)
            {
                UserSurvey_UserTag userSurvey_UserTag = userTagList[counter];

                if (userSurvey_UserTag.UserSurveyID == userSurveyID)
                {
                    return userSurvey_UserTag;
                }
            }

            //if we don't have it, then return blank
            return findRecord; 
        }
        public static int UpdateAllUserTags(int projectID, bool removeAll)
        {
            /*****************************************************************/
            // variable to track
            /*****************************************************************/
            int numberUpdated = 0;

            /*****************************************************************/
            // if we want to remove all the tags
            /*****************************************************************/
            if (removeAll)
            {
                RemoveAll(projectID);
            }

            /*****************************************************************/
            // Load the sales order for the MOD Project
            /*****************************************************************/
            CMM.Project project = new Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            /*****************************************************************/
            // Find the Qualifier Project and and load all the data, 
            //user survey records and usersurvey data
            /*****************************************************************/
            int quailifierProjectID = salesOrder.GetQualifierProjectID();
            CMM.Project qualifierProject = new Project(quailifierProjectID, "all");
            qualifierProject.LoadUserSurveyRecords();
            qualifierProject.LoadSurveyData(); //dion this is where it gets slow

            /*****************************************************************/
            // load the user survey records for the MOD Project
            /*****************************************************************/
            project.LoadUserSurveyRecords();
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            /*****************************************************************/
            //get the survey tag list from the sales order
            /*****************************************************************/
            SurveyPostUserTag[] tagList = SurveyPostUserTag.List(salesOrder.SalesOrderID);

            /*****************************************************************/
            //load any current user tags, so we don't have to do them again
            /*****************************************************************/
            UserSurvey_UserTag[] userSurveyTagList = UserSurvey_UserTag.List(projectID);

            /*****************************************************************/
            // loop through all the Mod User Survey Records
            /*****************************************************************/
            for (int userSurveryCounter = 0; userSurveryCounter < userSurveyList.Length; userSurveryCounter++)
            {
                CMM.UserSurvey modUserSurvey = userSurveyList[userSurveryCounter];
                modUserSurvey.ValidRecord = true;

                /*****************************************************************/
                // let's see if we already have a user tag
                /*****************************************************************/
                UserSurvey_UserTag findUserSurveyTag = UserSurvey_UserTag.Find(userSurveyTagList, modUserSurvey.UserSurveyID);
                if (findUserSurveyTag.UserSurveyID > 0)
                {
                    modUserSurvey.ValidRecord=false;
                }
            }

            /*****************************************************************/
            // filter out the records we need to do
            /*****************************************************************/
            userSurveyList = Array.FindAll(userSurveyList, x => x.ValidRecord == true);

            /*****************************************************************/
            // loop through all the Mod User Survey Records
            /*****************************************************************/
            for (int userSurveryCounter = 0; userSurveryCounter < userSurveyList.Length; userSurveryCounter++)
            {
                /*****************************************************************/
                // quick reference to the MOD UserSurvey and find the
                // qualifier UserSurvey from the master list
                /*****************************************************************/
                CMM.UserSurvey modUserSurvey = userSurveyList[userSurveryCounter];
                CMM.UserSurvey qualifierUserSurvey = CMM.UserSurvey.Find(qualifierProject.UserSurvey, modUserSurvey.QualifierUserSurveyID);

                /*****************************************************************/
                // copy the qualifer questions (response list) to the usersurve
                // so we can find it quicker
                /*****************************************************************/
                qualifierUserSurvey.SurveyQuestion = qualifierProject.SurveyQuestions;


                string userTagData = "";
                try
                {
                    /*****************************************************************/
                    // loop through the tag list and build the UserTag
                    /*****************************************************************/

                    for (int counter = 0; counter < tagList.Length; counter++)
                    {
                        /*****************************************************************/
                        // get quick reference to the tag to use (make sure it's capitalize)
                        // and initialize some varaibles
                        /*****************************************************************/
                        CMM.SurveyPostUserTag surveyUserTag = tagList[counter];
                        surveyUserTag.QuestionLabel = Functions.UpperCase(surveyUserTag.QuestionLabel);

                        bool tagChecked = false;
                        string userData = "";
                        CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();
                        string checkQuestionLabel = "";
                        bool showTag = true;

                        /*************************************************************************/
                        // If we are looking for market
                        /*************************************************************************/
                        if (surveyUserTag.SurveyMarketID > 0)
                        {
                            showTag = false;
                            SurveyMarket surveyMarket = new SurveyMarket(surveyUserTag.SurveyMarketID);
                            if (surveyMarket.MarketID == modUserSurvey.SurveyUserMarketID)
                            {
                                showTag = true;
                            }
                        }

                        if (showTag)
                        {

                            if (surveyUserTag.QualifierSurveyQuestionID > 0)
                            {
                                surveyQuestion = CMM.SurveyQuestion.Find(qualifierProject.SurveyQuestions, surveyUserTag.QualifierSurveyQuestionID);
                                userData = qualifierUserSurvey.SurveyDataAnswer(surveyQuestion);

                                //if we are using the station roster
                                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_STATION_ROSTER)
                                {

                                    if (surveyQuestion.ResponseList == null)
                                    {
                                        surveyQuestion.GetResponseList();
                                    }

                                    //so let's get the option value
                                    string optionValue = qualifierUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                    for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
                                    {
                                        ResponseList response = surveyQuestion.ResponseList[responseCounter];
                                        if (response.OptionValue == optionValue)
                                        {
                                            tagChecked = true;


                                            if (!string.IsNullOrEmpty(response.UserTagOption))
                                            {
                                                userData = response.UserTagOption;
                                            }
                                            else
                                            {
                                                if (response.OptionStationID > 0)
                                                {
                                                    Station station = new Station(response.OptionStationID);
                                                    userData = station.GetCalls();
                                                }
                                                else
                                                {
                                                    userData = response.EnglishOptionText;
                                                }

                                            }

                                            break;
                                        }
                                    }

                                }
                                else
                                {
                                    switch (surveyQuestion.StoreQuestion)
                                    {
                                        case "RACE":
                                            userData = qualifierUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                            userData = Functions.cmm_race_simple(userData);
                                            tagChecked = true;
                                            break;
                                    }

                                    if ((!tagChecked) && (!string.IsNullOrEmpty(userData)))
                                    {
                                        string responseUserData = modUserSurvey.SurveyDataAnswerUserTag(surveyQuestion, userData);
                                        if (!string.IsNullOrEmpty(responseUserData))
                                        {
                                            userData = responseUserData;
                                            tagChecked = true;
                                        }
                                    }
                                    if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION]")) && (!tagChecked))
                                    {
                                        tagChecked = true;
                                        userData = qualifierUserSurvey.WriteData(surveyQuestion, qualifierProject, true, false);
                                    }

                                    if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION_W_VALUE]")) && (!tagChecked))
                                    {
                                        tagChecked = true;
                                        userData = qualifierUserSurvey.WriteData(surveyQuestion, qualifierProject, true, true);
                                    }

                                    if (!tagChecked)
                                    {
                                        tagChecked = true;
                                        userData = qualifierUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                    }
                                }

                            }

                            //not using this yet
                            if ((surveyUserTag.ModGuideSurveyQuestionID > 0) && (!tagChecked))
                            {
                                surveyQuestion = new SurveyQuestion(surveyUserTag.ModGuideSurveyQuestionID);
                                tagChecked = true;

                                if (CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION]"))
                                {

                                    userData = modUserSurvey.WriteData(surveyQuestion, project, true, false);
                                }
                                else
                                {
                                    userData = modUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);

                                }
                            }

                            if (!tagChecked)
                            {
                                checkQuestionLabel = surveyUserTag.QuestionLabel;
                                if (CMM.Functions.cmm_stringExists(checkQuestionLabel, "QUALIFIER_"))
                                {

                                    checkQuestionLabel = CMM.Functions.cmm_replace(checkQuestionLabel, "QUALIFIER_", "");
                                    surveyQuestion = qualifierProject.GetSurveyQuestion(checkQuestionLabel);

                                    if (surveyQuestion.SurveyQuestionID == 0)
                                    {
                                        tagChecked = true;
                                        userData = "N/A";
                                    }
                                    else
                                    {
                                        if (CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION]"))
                                        {
                                            tagChecked = true;
                                            userData = qualifierUserSurvey.WriteData(surveyQuestion, qualifierProject, true, false);
                                        }

                                        if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION_W_VALUE]")) && (!tagChecked))
                                        {
                                            tagChecked = true;
                                            userData = qualifierUserSurvey.WriteData(surveyQuestion, qualifierProject, true, true);
                                        }

                                        if (!tagChecked)
                                        {
                                            tagChecked = true;
                                            userData = qualifierUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                        }
                                    }
                                }
                            }

                            if (!tagChecked)
                            {
                                checkQuestionLabel = surveyUserTag.QuestionLabel;
                                if (CMM.Functions.cmm_stringExists(checkQuestionLabel, "MOD_"))
                                {
                                    tagChecked = true;
                                    checkQuestionLabel = CMM.Functions.cmm_replace(checkQuestionLabel, "MOD_", "");
                                    surveyQuestion = project.GetSurveyQuestion(checkQuestionLabel);

                                    if (surveyQuestion.SurveyQuestionID == 0)
                                    {
                                        userData = "N/A";
                                    }
                                    else
                                    {
                                        userData = qualifierUserSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                    }
                                }
                            }

                            //this will look for PROFILE options
                            if (!tagChecked)
                            {

                                switch (surveyUserTag.QuestionLabel)
                                {
                                    case "MARKET":
                                        CMM.Market userMarket = new Market(modUserSurvey.SurveyZipMarketID);
                                        userData = userMarket.FocusGroupMarketName;
                                        if (!string.IsNullOrEmpty(userData))
                                        {
                                            userData = " " + userData;
                                        }
                                        break;
                                    case "ROOM":
                                        SurveyRoom surveyRoom = new SurveyRoom(modUserSurvey.RoomID);
                                        userData = surveyRoom.RoomName;
                                        break;
                                }
                            }

                            if (string.IsNullOrEmpty(userData))
                            {
                                userData = "N/A";
                            }
                            if (!string.IsNullOrEmpty(userTagData))
                            {
                                userTagData += " | ";
                            }

                            if (!string.IsNullOrEmpty(surveyUserTag.TagAbbreviation))
                            {
                                string tagAbbreviation = Functions.cmm_replace(surveyUserTag.TagAbbreviation, "[TEXTOPTION]", "");
                                tagAbbreviation = Functions.cmm_replace(tagAbbreviation, "[TEXTOPTION_W_VALUE]", "");

                                //clean up any html

                                userData = CMM.Functions.CleanHTML(userData);
                                userData = Functions.cmm_replace(userData, "OTHER:", ":");
                                userData = tagAbbreviation + " " + userData;
                            }
                            userTagData += Functions.cmm_cstr(userData);

                        }


                    }
                }
                finally
                {
                    if (string.IsNullOrEmpty(userTagData))
                    {
                        userTagData = "Error Getting User Tag";
                    }

                }


                //for walkthroughs, they get a standard
                if (modUserSurvey.WalkThrough)
                {
                    userTagData = "WALKTHROUGH";
                }
                UserSurvey_UserTag addUserSurveyTag = new UserSurvey_UserTag();
                addUserSurveyTag.ProjectID = projectID;
                addUserSurveyTag.UserSurveyID = modUserSurvey.UserSurveyID;
                addUserSurveyTag.UserTagValue = Functions.UpperCase(userTagData);
                addUserSurveyTag.Add();

                numberUpdated++;
            }

            return numberUpdated;
        }

        public static string GetExample(int salesOrderID)
        {
            string exampleUserTag = "";

            CMM.SalesOrder salesOrder = new CMM.SalesOrder(salesOrderID);

            int qualifierProjectID = salesOrder.GetQualifierProjectID();

            CMM.Project qualifierProject = new CMM.Project(qualifierProjectID);

            qualifierProject.LoadUserSurveyRecords("survey-all-usersurvey-records-data-analysis-completes");

            if (qualifierProject.UserSurvey.Length == 0)
            {
                exampleUserTag = "Currently No Completed Qualifier Records - Can't create example";
                return exampleUserTag;
            }

            exampleUserTag = UserSurvey_UserTag.BuildUserTagName(qualifierProject.UserSurvey[0].UserSurveyID);

            return exampleUserTag;
        }

        public static string BuildUserTagName(int userSurveyID)
        {
            string userTagData = "";

            /*****************************************************************/
            // Find the Qualifier Project and and load all the data, 
            //user survey records and usersurvey data
            /*****************************************************************/
            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
            int quailifierProjectID = userSurvey.ProjectID;
            CMM.Project qualifierProject = new Project(quailifierProjectID, "all");
            qualifierProject.LoadUserSurveyRecords();
            qualifierProject.LoadSurveyData(); //dion this is where it gets slow

            /*****************************************************************/
            //get the survey tag list from the sales order
            /*****************************************************************/
            SurveyPostUserTag[] tagList = SurveyPostUserTag.List(qualifierProject.SalesOrderID);

            /*****************************************************************/
            // copy the qualifer questions (response list) to the usersurve
            // so we can find it quicker
            /*****************************************************************/
            userSurvey.SurveyQuestion = qualifierProject.SurveyQuestions;


            try
            {
                /*****************************************************************/
                // loop through the tag list and build the UserTag
                /*****************************************************************/

                for (int counter = 0; counter < tagList.Length; counter++)
                {
                    /*****************************************************************/
                    // get quick reference to the tag to use (make sure it's capitalize)
                    // and initialize some varaibles
                    /*****************************************************************/
                    CMM.SurveyPostUserTag surveyUserTag = tagList[counter];
                    surveyUserTag.QuestionLabel = Functions.UpperCase(surveyUserTag.QuestionLabel);

                    bool tagChecked = false;
                    string userData = "";
                    CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();
                    string checkQuestionLabel = "";
                    bool showTag = true;

                    /*************************************************************************/
                    // If we are looking for market
                    /*************************************************************************/
                    if (surveyUserTag.SurveyMarketID > 0)
                    {
                        showTag = false;
                        SurveyMarket surveyMarket = new SurveyMarket(surveyUserTag.SurveyMarketID);
                        if (surveyMarket.MarketID == userSurvey.SurveyUserMarketID)
                        {
                            showTag = true;
                        }
                    }

                    if (showTag)
                    {

                        if (surveyUserTag.QualifierSurveyQuestionID > 0)
                        {
                            surveyQuestion = CMM.SurveyQuestion.Find(qualifierProject.SurveyQuestions, surveyUserTag.QualifierSurveyQuestionID);
                            userData = userSurvey.SurveyDataAnswer(surveyQuestion);

                            //if we are using the station roster
                            if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_STATION_ROSTER)
                            {

                                if (surveyQuestion.ResponseList == null)
                                {
                                    surveyQuestion.GetResponseList();
                                }

                                //so let's get the option value
                                string optionValue = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
                                {
                                    ResponseList response = surveyQuestion.ResponseList[responseCounter];
                                    if (response.OptionValue == optionValue)
                                    {
                                        tagChecked = true;


                                        if (!string.IsNullOrEmpty(response.UserTagOption))
                                        {
                                            userData = response.UserTagOption;
                                        }
                                        else
                                        {
                                            if (response.OptionStationID > 0)
                                            {
                                                Station station = new Station(response.OptionStationID);
                                                userData = station.GetCalls();
                                            }
                                            else
                                            {
                                                userData = response.EnglishOptionText;
                                            }

                                        }

                                        break;
                                    }
                                }

                            }
                            else
                            {
                                switch (surveyQuestion.StoreQuestion)
                                {
                                    case "RACE":
                                        userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                        userData = Functions.cmm_race_simple(userData);
                                        tagChecked = true;
                                        break;
                                }

                                if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION]")) && (!tagChecked))
                                {
                                    tagChecked = true;
                                    userData = userSurvey.WriteData(surveyQuestion, qualifierProject, true, false);
                                }

                                if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION_W_VALUE]")) && (!tagChecked))
                                {
                                    tagChecked = true;
                                    userData = userSurvey.WriteData(surveyQuestion, qualifierProject, true, true);
                                }

                                if (!tagChecked)
                                {
                                    tagChecked = true;
                                    userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                }
                            }

                        }


                        if (!tagChecked)
                        {
                            checkQuestionLabel = surveyUserTag.QuestionLabel;
                            if (CMM.Functions.cmm_stringExists(checkQuestionLabel, "QUALIFIER_"))
                            {

                                checkQuestionLabel = CMM.Functions.cmm_replace(checkQuestionLabel, "QUALIFIER_", "");
                                surveyQuestion = qualifierProject.GetSurveyQuestion(checkQuestionLabel);

                                if (surveyQuestion.SurveyQuestionID == 0)
                                {
                                    tagChecked = true;
                                    userData = "N/A";
                                }
                                else
                                {
                                    if (CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION]"))
                                    {
                                        tagChecked = true;
                                        userData = userSurvey.WriteData(surveyQuestion, qualifierProject, true, false);
                                    }

                                    if ((CMM.Functions.cmm_stringExists(surveyUserTag.TagAbbreviation, "[TEXTOPTION_W_VALUE]")) && (!tagChecked))
                                    {
                                        tagChecked = true;
                                        userData = userSurvey.WriteData(surveyQuestion, qualifierProject, true, true);
                                    }

                                    if (!tagChecked)
                                    {
                                        tagChecked = true;
                                        userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                    }
                                }
                            }
                        }

                      

                        //this will look for PROFILE options
                        if (!tagChecked)
                        {

                            switch (surveyUserTag.QuestionLabel)
                            {
                                case "MARKET":
                                    CMM.Market userMarket = new Market(userSurvey.SurveyZipMarketID);
                                    userData = userMarket.FocusGroupMarketName;
                                    if (!string.IsNullOrEmpty(userData))
                                    {
                                        userData = " " + userData;
                                    }
                                    break;
                                case "ROOM":
                                    SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);
                                    userData = surveyRoom.RoomName;
                                    break;
                            }
                        }

                        if (string.IsNullOrEmpty(userData))
                        {
                            userData = "N/A";
                        }
                        if (!string.IsNullOrEmpty(userTagData))
                        {
                            userTagData += " | ";
                        }

                        if (!string.IsNullOrEmpty(surveyUserTag.TagAbbreviation))
                        {
                            string tagAbbreviation = Functions.cmm_replace(surveyUserTag.TagAbbreviation, "[TEXTOPTION]", "");
                            tagAbbreviation = Functions.cmm_replace(tagAbbreviation, "[TEXTOPTION_W_VALUE]", "");

                            //clean up any html

                            userData = CMM.Functions.CleanHTML(userData);
                            userData = Functions.cmm_replace(userData, "OTHER:", ":");
                            userData = tagAbbreviation + " " + userData;
                        }
                        userTagData += Functions.cmm_cstr(userData);

                    }


                }
            }
            finally
            {
                if (string.IsNullOrEmpty(userTagData))
                {
                    userTagData = "Error Getting User Tag";
                }

            }


            return userTagData;
        }

        public static int GetNumberNotTagged(int projectID)
        {

            /*****************************************************************/
            // Load the sales order for the MOD Project
            /*****************************************************************/
            CMM.Project project = new Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            /*****************************************************************/
            // load the user survey records for the MOD Project
            /*****************************************************************/
            project.LoadUserSurveyRecords();
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;

            /*****************************************************************/
            //get the survey tag list from the sales order
            /*****************************************************************/
            SurveyPostUserTag[] tagList = SurveyPostUserTag.List(salesOrder.SalesOrderID);

            /*****************************************************************/
            //load any current user tags, so we don't have to do them again
            /*****************************************************************/
            UserSurvey_UserTag[] userSurveyTagList = UserSurvey_UserTag.List(projectID);

            /*****************************************************************/
            // loop through all the Mod User Survey Records
            /*****************************************************************/
            for (int userSurveryCounter = 0; userSurveryCounter < userSurveyList.Length; userSurveryCounter++)
            {
                CMM.UserSurvey modUserSurvey = userSurveyList[userSurveryCounter];
                modUserSurvey.ValidRecord = true;

                /*****************************************************************/
                // let's see if we already have a user tag
                /*****************************************************************/
                UserSurvey_UserTag findUserSurveyTag = UserSurvey_UserTag.Find(userSurveyTagList, modUserSurvey.UserSurveyID);
                if (findUserSurveyTag.UserSurveyID > 0)
                {
                    modUserSurvey.ValidRecord = false;
                }
            }

            /*****************************************************************/
            // filter out the records we need to do
            /*****************************************************************/
            userSurveyList = Array.FindAll(userSurveyList, x => x.ValidRecord == true);

            /*****************************************************************/
            // return number of recrods
            /*****************************************************************/
            return userSurveyList.Length;

        }
        public static UserSurvey[] AssignUserTags(UserSurvey[] userSurveyList, UserSurvey_UserTag[] userSurveyTagList)
        {
            for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
            {
                CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                UserSurvey_UserTag userSurveyUserTag = UserSurvey_UserTag.Find(userSurveyTagList, userSurvey.UserSurveyID);

                userSurvey.UserTag = userSurveyUserTag.UserTagValue;
            }

            return userSurveyList;
        }

        #endregion
    }
}
