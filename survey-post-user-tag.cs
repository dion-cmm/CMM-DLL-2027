using System;
using System.Data;

namespace CMM
{
    public class SurveyPostUserTag
    {

        #region
        private int MasterTableID = 149;
        

        public int SurveyUserTagID = 0;
        public int SalesOrderID = 0;
        public int QualifierSurveyQuestionID = 0;
        public int ModGuideSurveyQuestionID = 0;
        public string QuestionLabel = "";
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
         public string TagAbbreviation = "";
        public int SurveyMarketID = 0;

        public SurveyPostUserTag() { }
        public SurveyPostUserTag(int surveyUserTagID)
        {
            string localFunction = "SurveyPostUserTag()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyPostUserTag_Process";
                data.AddParam("@Type", "survey-post-user-tag-information");
                data.AddParam("@SurveyUserTagID", surveyUserTagID);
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
                this.SurveyUserTagID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyUserTagID"));
                this.QualifierSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QualifierSurveyQuestionID"));
                this.ModGuideSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ModGuideSurveyQuestionID"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.QuestionLabel = DatabaseConnect.DataRowField(row, "QuestionLabel");
                this.TagAbbreviation = DatabaseConnect.DataRowField(row, "TagAbbreviation");
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.SurveyMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyMarketID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyPost.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static SurveyPostUserTag[] List(int salesOrderID)
        {
            string localFunction = "SurveyPostUserTag.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPostUserTag[] theList = new SurveyPostUserTag[0];

            try
            {
               
                data.StoredProcedure = "SurveyPostUserTag_Process";
                data.AddParam("@Type", "survey-post-user-tag-list");
                data.AddParam("@SalesOrderID", salesOrderID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyPostUserTag[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPostUserTag();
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyUserTagID, fieldValue, trackChanges);
        }
        public static string Update(int surveyUserTagID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyPostUserTag surveyPostUserTag = new SurveyPostUserTag(surveyUserTagID);
            surveyPostUserTag.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            string localFunction = "SurveyPostUserTag.Add()";

            DatabaseConnect data = new DatabaseConnect();
            
            try
            {
               
                data.StoredProcedure = "SurveyPostUserTag_Process";
                data.AddParam("@Type", "survey-post-user-tag-add");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                this.SurveyUserTagID = data.NewID(true);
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

            if (this.SurveyUserTagID > 0)
            {
                this.Update("ModGuideSurveyQuestionID", this.ModGuideSurveyQuestionID);
                this.Update("QualifierSurveyQuestionID", this.QualifierSurveyQuestionID);
                this.Update("QuestionLabel", this.QuestionLabel);
                this.Update("ShowOrder", 999);
                this.Update("TagAbbreviation", this.TagAbbreviation);
                this.Update("SurveyMarketID", this.SurveyMarketID);
                SurveyPostUserTag.ReOrder(this.SalesOrderID);
                return CMM.JSON.jsonWrite(true, this.SurveyUserTagID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the post");

            }


        }
        public string Update()
        {

            this.Update("QualifierSurveyQuestionID", this.QualifierSurveyQuestionID);
            this.Update("ModGuideSurveyQuestionID", this.ModGuideSurveyQuestionID);
            this.Update("QuestionLabel", this.QuestionLabel);
            this.Update("TagAbbreviation", this.TagAbbreviation);
            this.Update("SurveyMarketID", this.SurveyMarketID);
            return CMM.JSON.jsonWrite(true, "success");
        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void ReOrder(int salesOrderID)
        {
            string localFunction = "SurveyPostUserTag.ReOrder()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "SurveyPostUserTag_Process";
                data.AddParam("@Type", "survey-post-user-tag-reorder");
                data.AddParam("@SalesOrderID", salesOrderID);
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
        public static string ReOrder()
        {
            int salesOrderID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SalesOrderID"));
            string[] arrSurveyUserTag = Functions.Split(Functions.FormData("SurveyUserTagID"));
            int showOrder = 0;

            for (int counter = 0; counter < arrSurveyUserTag.Length; counter++)
            {
                int surveyUserTagID = Functions.cmm_cint(arrSurveyUserTag[counter]);
                showOrder++;
                SurveyPostUserTag.Update(surveyUserTagID, "ShowOrder", showOrder);
            }
            //when done, do a final cleanup
            ReOrder(salesOrderID);

            return CMM.JSON.jsonWrite(true, "success");

        }

       
        public static SurveyPostUserTag[] GetDefaults(int salesOrderID)
        {
            SurveyPostUserTag[] defaultList = List(0);
            for (int counter = 0; counter < defaultList.Length; counter++)
            {
                SurveyPostUserTag defaultTag = defaultList[counter];
                SurveyPostUserTag newTag = new SurveyPostUserTag();
                newTag.SalesOrderID = salesOrderID;
                newTag.QualifierSurveyQuestionID = defaultTag.QualifierSurveyQuestionID;
                newTag.ModGuideSurveyQuestionID = defaultTag.ModGuideSurveyQuestionID;
                newTag.QuestionLabel = defaultTag.QuestionLabel;
                newTag.ShowOrder = defaultTag.ShowOrder;
                newTag.Add();
            }

            return List(salesOrderID);
        }


        public static UserSurvey[] DION_DELETE_BuildAllUserTags(UserSurvey[] userSurveyList, CMM.Project modGuideProject, SurveyPostUserTag[] tagList)
        {
            /*****************************************************************/
            // Load the sales order for the MOD Project
            /*****************************************************************/
            CMM.SalesOrder salesOrder = new SalesOrder(modGuideProject.SalesOrderID);

            /*****************************************************************/
            // Find the Qualifier Project and and load all the data, 
            //user survey records and usersurvey data
            /*****************************************************************/
            int quailifierProjectID = salesOrder.GetQualifierProjectID();
            CMM.Project qualifierProject = new Project(quailifierProjectID, "all");
            qualifierProject.LoadUserSurveyRecords();
            qualifierProject.LoadSurveyData(); //dion this is where it gets slow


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
                        SurveyPostUserTag surveyUserTag = tagList[counter];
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

                                    userData = modUserSurvey.WriteData(surveyQuestion, modGuideProject, true, false);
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
                                    surveyQuestion = modGuideProject.GetSurveyQuestion(checkQuestionLabel);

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

                //assign it
                modUserSurvey.UserTag = Functions.UpperCase(userTagData);
            }

            return userSurveyList;
        }
        public static string WriteOutUserTagData(UserSurvey userSurvey)
        {
            string userTagData = "";
            string checkQuestionLabel = "";
            SurveyQuestion surveyQuestion = null;

            if (userSurvey.UserSurveyID == 0)
            {
                return "";
            }

            Project modGuideproject = new CMM.Project(userSurvey.ProjectID, "all");
            SurveyPostUserTag[] tagList = SurveyPostUserTag.List(modGuideproject.SalesOrderID);

            if (tagList.Length == 0)
            {
                return "ERROR";
            }

            //load allthe qualifier information
            UserSurvey qualifierUserSurvey = new UserSurvey(userSurvey.QualifierUserSurveyID);
            Project qualifierProject = new CMM.Project(qualifierUserSurvey.ProjectID, "all");
            qualifierUserSurvey.LoadSurveyData();
            userSurvey.LoadSurveyData();
            qualifierUserSurvey.SurveyQuestion = qualifierProject.SurveyQuestions;

            userSurvey.SurveyQuestion = modGuideproject.SurveyQuestions;
            try
            {
                for (int counter = 0; counter < tagList.Length; counter++)
                {
                    bool tagChecked = false;
                    string userData = "";

                    SurveyPostUserTag surveyUserTag = tagList[counter];
                    bool showTag = true;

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
                        surveyUserTag.QuestionLabel = Functions.UpperCase(surveyUserTag.QuestionLabel);

                        if (surveyUserTag.QualifierSurveyQuestionID > 0)
                        {
                            surveyQuestion = new SurveyQuestion(surveyUserTag.QualifierSurveyQuestionID);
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
                                    string responseUserData = userSurvey.SurveyDataAnswerUserTag(surveyQuestion, userData);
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
                                
                                userData = userSurvey.WriteData(surveyQuestion, modGuideproject,true,false);
                            }
                            else
                            {
                                userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);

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
                                surveyQuestion = modGuideproject.GetSurveyQuestion(checkQuestionLabel);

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
                            userTagData += ",";
                        }

                        if (!string.IsNullOrEmpty(surveyUserTag.TagAbbreviation))
                        {
                            surveyUserTag.TagAbbreviation = Functions.cmm_replace(surveyUserTag.TagAbbreviation, "[TEXTOPTION]", "");
                            surveyUserTag.TagAbbreviation = Functions.cmm_replace(surveyUserTag.TagAbbreviation, "[TEXTOPTION_W_VALUE]", "");

                            //clean up any html

                            userData = CMM.Functions.CleanHTML(userData);
                            userData = Functions.cmm_replace(userData, "OTHER:", ":");
                            userData = surveyUserTag.TagAbbreviation + " " + userData;
                        }
                        userTagData += userData;
                       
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
        #endregion
    }
    
}
