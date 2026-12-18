using System;
using System.Text;
using System.Data;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.IO;
using System.Linq;
namespace CMM
{
    public class SurveyPost
    {
        /*****************************************************************/
        private int MasterTableID = 150;
        /*****************************************************************/

        /*****************************************************************/
        /* Data Fields */
        /*****************************************************************/
        #region
        public int SurveyPostID = 0;
        public int SurveyQuestionID = 0;
        public int ProjectID = 0;
        public int ProjectManagerID = 0;
        public int UserSurveyID = 0;
        public int ModeratorID = 0;
        public int ObserverID = 0;
        public int FollowUpSurveyPostID = 0;
        public bool HidePost = false;
        public bool RemovePost = false;

        public string PostText = "";
        public string PostTextFormatted = "";
        public bool FlagForLater = false;
        public string DateAdded = "";
        public bool ModeratorOnly = false;
        public int SurveyRoomID = 0;
        public bool DataAnswer = false;
        public bool QualityPost = false;
        public bool WordCloudSearch = false;

        public string ObserverCommentRead = "";
        public bool ObserverComment = false;

        public bool ProjectManagerComment = false;
        public string ProjectManagerCommentRead = "";

        public bool ModeratorActivity = false;
        public int FollowUpObserverID = 0;
        public int FollowUpProjectManagerID = 0;
        public bool WalkThroughPost = false;
        public string MediaFileName = "";

        //for filtering
        public bool ShowPost = false;

        //for ascribe writing
        public bool PostWriteen = false;
        #endregion

        /*****************************************************************/
        /* RETRIEVE DATA */
        /*****************************************************************/
        #region
        public SurveyPost() { }
        public SurveyPost(int surveyPostID)
        {
            string localFunction = "SurveyPost()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-information");
                data.AddParam("@SurveyPostID", surveyPostID);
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
                this.SurveyPostID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPostID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.ProjectManagerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectManagerID"));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));
                this.FollowUpSurveyPostID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FollowUpSurveyPostID"));
                this.HidePost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HidePost"));
                this.RemovePost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RemovePost"));
                this.PostText = DatabaseConnect.DataRowField(row, "PostText");
                this.PostTextFormatted = DatabaseConnect.DataRowField(row, "PostTextFormatted");
                this.FlagForLater = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FlagForLater"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.ModeratorOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorOnly"));
                this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID"));

                this.ModeratorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ModeratorID"));
                this.ObserverID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ObserverID"));
                this.ObserverCommentRead = DatabaseConnect.DataRowField(row, "ObserverCommentRead");
                this.ObserverComment = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ObserverComment"));

                this.ProjectManagerCommentRead = DatabaseConnect.DataRowField(row, "ProjectManagerCommentRead");
                this.ProjectManagerComment = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectManagerComment"));
                this.DataAnswer = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DataAnswer"));
                this.ModeratorActivity = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorActivity"));
                this.QualityPost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QualityPost"));
                this.WordCloudSearch = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WordCloudSearch"));
                this.FollowUpObserverID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FollowUpObserverID"));
                this.FollowUpProjectManagerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FollowUpProjectManagerID"));
                this.WalkThroughPost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WalkThroughPost"));
                this.MediaFileName = DatabaseConnect.DataRowField(row, "MediaFileName");


            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyPost.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        /*****************************************************************/

        /*****************************************************************/
        /* ACTIONS - ADD/UPDDATE/DELETE */
        /*****************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyPostID, fieldValue, trackChanges);
        }
        public string Update()
        {


            //    this.Update("NoteHeader", this.NoteHeader);
            //  this.Update("NoteText", this.NoteText);
            return CMM.JSON.jsonWrite(true, this.SurveyPostID.ToString());
        }
        public static string Update(int surveyPostID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyPost surveyPost = new SurveyPost(surveyPostID);
            surveyPost.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add(int userType = 0)
        {
            string localFunction = "SurveyPost.Add()";

            DatabaseConnect data = new DatabaseConnect();

            if (userType == 0)
            {
                userType = CMM.FocusGroupPlatform.GetUserType_2024();
            }

            switch (userType)
            {
                case CMM.FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    return CMM.JSON.jsonWrite(true, "0");
                    break;
            }

            if (this.SurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 101: Couldn't add the post");
            }

            if (this.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 102A: Couldn't add the post");
            }

            if (this.SurveyRoomID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 102B: Couldn't add the post");
            }

            if ((string.IsNullOrEmpty(this.PostText)) && (string.IsNullOrEmpty(this.MediaFileName)))
            {
                return CMM.JSON.jsonWrite(false, "Error 103: Need to enter some text");
            }

            try
            {
                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                this.SurveyPostID = data.NewID(true);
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

            if (this.SurveyPostID > 0)
            {
                this.Update("ProjectID", this.ProjectID);
                this.Update("SurveyRoomID", this.SurveyRoomID);

                if (this.FollowUpSurveyPostID > 0)
                {
                    this.Update("FollowUpSurveyPostID", this.FollowUpSurveyPostID);
                }

                if (!string.IsNullOrEmpty(this.PostText))
                {
                    this.Update("PostText", this.PostText);
                }

                if (!string.IsNullOrEmpty(this.MediaFileName))
                {
                    this.Update("MediaFileName", this.MediaFileName);
                }

                //since default is false, only update it it's TRUE
                if (this.ModeratorOnly)
                {
                    this.Update("ModeratorOnly", this.ModeratorOnly);
                }

                //since default is false, only update it it's TRUE
                if (this.DataAnswer)
                {
                    this.Update("DataAnswer", this.DataAnswer);

                }

                //since default is false, only update it it's TRUE
                if (this.DataAnswer)
                {
                    this.Update("SurveyRoomID", this.SurveyRoomID);
                }


                switch (userType)
                {
                    case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                        #region
                        int projectManagerID = FocusGroupPlatform.GetUserID_2024();
                        if (projectManagerID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Error 104: Couldn't add the post");
                        }

                        this.Update("ProjectManagerID", projectManagerID);
                        this.Update("ProjectManagerComment", true);
                        this.Update("ModeratorOnly", true);
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                        #region
                        int userSurveyID = this.UserSurveyID;

                        if (userSurveyID == 0)
                        {
                            userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
                        }

                        if (userSurveyID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Error 105: Couldn't add the post");
                        }

                        this.Update("UserSurveyID", userSurveyID);

                        CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);

                        //let's see if it's a "Prompt" page, and if so, update the data, so they can move to the next auestion
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_PROMPT_PAGE:
                            case Globals.QUESTIONTYPE_FG_DISCUSSION:
                                UserSurvey.UpdateSpecificData(this.UserSurveyID, surveyQuestion.SurveyQuestionID, "--", this.ProjectID);
                                break;
                        }

                        if (surveyQuestion.FocusGroupDirectPost)
                        {
                            UserSurvey.UpdateSpecificData(this.UserSurveyID, surveyQuestion.SurveyQuestionID, this.PostText, this.ProjectID);

                        }

                        //upate activity
                        FocusGroupPlatform.UpdateUserLastActivity();
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_MODERATOR:
                        #region
                        int moderatorID = FocusGroupPlatform.GetUserID_2024();
                        if (moderatorID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Error 106: Couldn't add the post");
                        }
                        this.Update("ModeratorID", moderatorID);
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_OBSERVER:
                        #region
                        int observerID = FocusGroupPlatform.GetUserID_2024();
                        if (observerID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Error 107: Couldn't add the post");
                        }
                        this.Update("ObserverID", observerID);
                        this.Update("ObserverComment", true);
                        this.Update("ModeratorOnly", true);
                        #endregion
                        break;
                }

                Project project = new Project(this.ProjectID);
                project.LoadQuestions();
                //so based on the survey question, we need to see if there is a session to open based on this information
                for (int questionCounter2 = 0; questionCounter2 < project.SurveyQuestions.Length; questionCounter2++)
                {
                    SurveyQuestion checkSurveyQuestion = project.SurveyQuestions[questionCounter2];
                    if (checkSurveyQuestion.FocusGroupOpenSessionSurveyQuestionID == this.SurveyQuestionID)
                    {
                        //dion_delete Cookies.SetCookie("RefreshQuestionList", 1);
                        break;
                    }
                }

                return CMM.JSON.jsonWrite(true, this.SurveyPostID.ToString());
            }
            else
            {

                return CMM.JSON.jsonWrite(false, "Error 105: Need to enter some text");

            }


        }
        public string AddReply_2024()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SurveyPost.AddReply_2024()";

            //get some variables from the post
            int userTypeID = FocusGroupPlatform.GetUserType_2024();
            int projectID = FocusGroupPlatform.GetProjectID_2024();
            int userID = FocusGroupPlatform.GetUserID_2024();

            //make sure we have a post id
            if (this.FollowUpSurveyPostID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 101: Couldn't add the reply");
            }

            //get the survey post
            SurveyPost surveyPost = new SurveyPost(this.FollowUpSurveyPostID);
            if (surveyPost.SurveyPostID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 102: Couldn't add the reply");
            }
            this.SurveyQuestionID = surveyPost.SurveyQuestionID;
            this.SurveyRoomID = surveyPost.SurveyRoomID;

            //make sure we have a valid project id
            this.ProjectID = projectID;
            if (this.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 102: Couldn't add the reply");
            }

            //make sure we havea  valie USERID
            if (userID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 103: Couldn't add the reply");
            }

            //make sure we have some Text
            if (string.IsNullOrEmpty(this.PostText))
            {
                return CMM.JSON.jsonWrite(false, "Error 104: Need to enter some text");
            }

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                this.SurveyPostID = data.NewID(true);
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

            //if we got a valid posty
            if (this.SurveyPostID > 0)
            {
                //update some basic stuff
                this.Update("ProjectID", this.ProjectID);
                this.Update("SurveyRoomID", this.SurveyRoomID);
                this.Update("FollowUpSurveyPostID", this.FollowUpSurveyPostID);
                this.Update("PostText", this.PostText);

                switch (userTypeID)
                {
                    case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                        #region
                        this.Update("ProjectManagerID", userID);
                        this.Update("ProjectManagerComment", 1);
                        this.Update("ModeratorOnly", 1);
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_BLOGGER:
                        #region
                        this.Update("UserSurveyID", userID);

                        CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(this.SurveyQuestionID);
                        //let's see if it's a "Prompt" page, and if so, update the data, so they can move to the next auestion
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_PROMPT_PAGE:
                            case Globals.QUESTIONTYPE_FG_DISCUSSION:
                                UserSurvey.UpdateSpecificData(this.UserSurveyID, surveyQuestion.SurveyQuestionID, "--", this.ProjectID);
                                break;
                        }

                        if (surveyQuestion.FocusGroupDirectPost)
                        {
                            UserSurvey.UpdateSpecificData(this.UserSurveyID, surveyQuestion.SurveyQuestionID, this.PostText, this.ProjectID);
                        }
                        if (surveyPost.ModeratorOnly)
                        {
                            this.Update("ModeratorOnly", 1); //true
                        }

                        FocusGroupPlatform.UpdateUserLastActivity();
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_MODERATOR:
                        #region
                        this.Update("ModeratorID", userID);

                        if (surveyPost.ProjectManagerComment)
                        {
                            this.Update("FollowUpProjectManagerID", surveyPost.ProjectManagerID);
                            this.Update("ProjectManagerComment", 1); //true
                        }

                        if (surveyPost.ObserverComment)
                        {
                            this.Update("FollowUpObserverID", surveyPost.FollowUpObserverID);
                            this.Update("ObserverComment", 1); //true
                        }

                        if (surveyPost.ModeratorOnly)
                        {
                            this.Update("ModeratorOnly", 1); //true
                        }
                        #endregion
                        break;
                    case FocusGroupPlatform.USER_TYPE_OBSERVER:
                        this.Update("ObserverID", userID);
                        this.Update("ObserverComment", 1);
                        break;
                }
                return CMM.JSON.jsonWrite(true, this.SurveyPostID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the reply");

            }


        }
        #endregion
        /*****************************************************************/


        /*****************************************************************/
        /* LIST */
        /*****************************************************************/
        #region
        public static SurveyPost[] List(int projectID)
        {
            string localFunction = "SurveyPost.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPost[] theList = new SurveyPost[0];
         
            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-list-all");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyPost[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPost();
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
        public static SurveyPost[] List(int surveyQuestionID, int surveyRoomID, int descendingOrder = 0)
        {
            string localFunction = "SurveyPost.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPost[] theList = new SurveyPost[0];

            //if we are passing in ZERO but not a moderator 
            //pass in -1 so it wont' pull anything
            if ((surveyRoomID == 0) && (!FocusGroupPlatform.IsModerator_2024()))
            {
                surveyRoomID = -1;
            }

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-list");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@SurveyRoomID", surveyRoomID);
                data.AddParam("@DescendingOrder", descendingOrder);                
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyPost[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPost();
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

            //if we are passing in a room id then filter off of that
            if (surveyRoomID != 0)
            {
                theList = Array.FindAll(theList, x => x.SurveyRoomID == surveyRoomID);
            }

            return theList;

        }
        public static SurveyPost[] ListByUserSurveyID(int userSurveyID)
        {
            string localFunction = "SurveyPost.ListByUserSurveyID()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPost[] theList = new SurveyPost[0];

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-list-by-usersurveyid");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyPost[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPost();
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
        public static SurveyPost[] ListByUserSurveySurveyQuestion(int userSurveyID, int surveyQuestionID)
        {
            SurveyPost[] surveyPostList = ListByUserSurveyID(userSurveyID);
            surveyPostList = Array.FindAll(surveyPostList, x => x.SurveyQuestionID == surveyQuestionID);

            return surveyPostList;
        }
        public static SurveyPost[] ListOfTaggedByUserSurveyID(int userSurveyID, SurveyPost[] surveyPostList = null)
        {
            ModeratorNoteSubTagged[] taggedList = ModeratorNoteSubTagged.ListByUserSurveyID(userSurveyID);
            if (surveyPostList == null)
            {
                surveyPostList = ListOfTaggedByUserSurveyID(userSurveyID);
            }

            for (int counter = 0; counter < surveyPostList.Length; counter++)
            {
                SurveyPost surveyPost = surveyPostList[counter];
                surveyPost.ShowPost = false;
                for (int tagCounter = 0; tagCounter < taggedList.Length; tagCounter++)
                {
                    ModeratorNoteSubTagged tag = taggedList[tagCounter];
                    if (tag.SurveyPostID == surveyPost.SurveyPostID)
                    {
                        surveyPost.ShowPost = true;
                        break;
                    }
                }
            }

            surveyPostList = Array.FindAll(surveyPostList, x => x.ShowPost == true);


            return surveyPostList;
        }
        #endregion
        /*****************************************************************/

        /*****************************************************************/
        /* TOTAL COUNTS */
        /*****************************************************************/
        #region
        public static int TotalUserSurveyPost(int userSurveyID, ref string lastPost)
        {
            string localFunction = "SurveyPost.TotalUserSurveyPost()";
            int totalPost = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-total-user-post");
                data.AddParam("@UserSurveyID", userSurveyID);
                totalPost = CMM.Functions.cmm_cint(data.GetField("NumRecords", true, localFunction));
                lastPost = CMM.Functions.cmm_cstr(data.GetField("LastPost", true, localFunction));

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


            return totalPost;

        }
        public static int TotalUserSurveyTaggedPost(int userSurveyID)
        {
            string localFunction = "SurveyPost.TotalUserSurveyTaggedPost()";
            int totalPost = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-total-user-tagged-post");
                data.AddParam("@UserSurveyID", userSurveyID);
                totalPost = CMM.Functions.cmm_cint(data.GetField("NumRecords", true, localFunction));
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

            return totalPost;

        }
        public static int TotalUserSurveyQualityTaggedPost(int userSurveyID)
        {
            string localFunction = "SurveyPost.TotalQualityTaggedPost()";
            int totalPost = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-total-user-quality-post");
                data.AddParam("@UserSurveyID", userSurveyID);
                totalPost = CMM.Functions.cmm_cint(data.GetField("NumRecords", true, localFunction));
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

            return totalPost;

        }
        public static int TotalUserSurveyModeratorOnlyPost(int userSurveyID)
        {
            string localFunction = "SurveyPost.TotalUserSurveyModeratorOnlyPost()";
            int totalPost = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-total-user-moderator-only-post");
                data.AddParam("@UserSurveyID", userSurveyID);
                totalPost = CMM.Functions.cmm_cint(data.GetField("NumRecords", true, localFunction));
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

            return totalPost;

        }

        #endregion
        /*****************************************************************/




        /*****************************************************************/
        /*****************************************************************/
        public static string MarkAsRead_2024(int surveyPostID)
        {
            SurveyPost surveyPost = new SurveyPost(surveyPostID);
            if (FocusGroupPlatform.IsModerator_2024())
            {
                if (surveyPost.ProjectManagerComment)
                {
                    if (string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead))
                    {
                        surveyPost.Update("ProjectManagerCommentRead", "getdate()");
                    }
                }

                if (surveyPost.ObserverComment)
                {
                    if (string.IsNullOrEmpty(surveyPost.ObserverCommentRead))
                    {
                        surveyPost.Update("ObserverCommentRead", "getdate()");
                    }
                }
            }

            return JSON.jsonWrite(true, "Marked as Read - Success");

        }
        public static string GetMarkedAsReadText_2024(SurveyPost surveyPost)
        {
            string returnText = "";
            bool isModerator = false;

            int userTypeID = FocusGroupPlatform.GetUserType_2024();
            if (userTypeID == FocusGroupPlatform.USER_TYPE_MODERATOR)
            {
                isModerator = true;

            }
            if (surveyPost.ProjectManagerComment)
            {
                if (!string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead))
                {
                    returnText = "<span class=\"survey-post-date-stamp\"><strong>COMMENT READ: </strong> " + CMM.Functions.cmm_cstr(surveyPost.ProjectManagerCommentRead) + "</span><br>";
                }
                else
                {
                    if (isModerator)
                    {
                        returnText = "<button type=\"button\" onClick=\"fgpMarkCommentAsRead_2024(" + surveyPost.SurveyPostID + ");\" class=\"btn btn-sm btn-fgp-alt\">Mark As Read</button>";
                    }
                    else
                    {
                        returnText = "<span class=\"survey-post-date-stamp\"><strong>COMMENT NOT YET READ</strong></span><br>";

                    }
                }

            }

            if (surveyPost.ObserverComment)
            {
                if (!string.IsNullOrEmpty(surveyPost.ObserverCommentRead))
                {
                    returnText = "<span class=\"survey-post-date-stamp\"><strong>COMMENT READ: </strong> " + CMM.Functions.cmm_cstr(surveyPost.ObserverCommentRead) + "</span><br>";
                }
                else
                {
                    if (isModerator)
                    {
                        returnText = "<button type=\"button\" onClick=\"fgpMarkCommentAsRead_2024(" + surveyPost.SurveyPostID + ");\" class=\"btn btn-sm btn-fgp-alt\">Mark As Read</button>";
                    }
                    else
                    {
                        returnText = "<span class=\"survey-post-date-stamp\"><strong>COMMENT NOT YET READ</strong></span><br>";
                    }
                }
            }

            return returnText;
        }
        public static string GetMarkedAsReadText_2024(int surveyPostID)
        {
            SurveyPost surveyPost = new SurveyPost(surveyPostID);
            string returnText = GetMarkedAsReadText_2024(surveyPost);


            return returnText;
        }
        /*****************************************************************/
        /*****************************************************************/

        public string SaveModeratorText()
        {
            if (this.SurveyPostID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error 101: There was a problem");
            }

            this.Update("ModeratorActivity", 1);
            this.Update("PostTextFormatted", this.PostTextFormatted);
            return CMM.JSON.jsonWrite(true, this.SurveyPostID.ToString());
        }

        public static string WriteModeratorCopyText_2024(int surveyPostID)
        {
            string writeCopyText = "";

            CMM.SurveyPost surveyPost = new CMM.SurveyPost(surveyPostID);
            CMM.UserSurvey userSurvey = new CMM.UserSurvey(surveyPost.UserSurveyID);
            CMM.SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyPost.SurveyQuestionID);

            CMM.UserSurvey_UserTag[] userTagList = CMM.UserSurvey_UserTag.List(surveyPost.ProjectID);
            CMM.ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);

            //let's find the tag
            CMM.UserSurvey_UserTag foundUserTagList = CMM.UserSurvey_UserTag.Find(userTagList, surveyPost.UserSurveyID);
            string tempUserTag = foundUserTagList.UserTagValue;

            string questionLabel = surveyQuestion.QuestionLabelUsers;
            if (string.IsNullOrEmpty(questionLabel))
            {
                questionLabel = surveyQuestion.StoreQuestion;
            }
            string cleanText = "";


            if (!string.IsNullOrEmpty(surveyPost.PostText))
            {
                cleanText = Functions.cmm_text_excel(surveyPost.PostText);
                cleanText = CMM.Functions.CleanHTML(cleanText);
            }
            if (!string.IsNullOrEmpty(surveyPost.MediaFileName))
            {
                cleanText = SurveyPostUpload.CleanMediaFileName(surveyPost.ProjectID, surveyPost.MediaFileName);
            }
            writeCopyText = screenName.ScreenName + " (" + tempUserTag + ") " + questionLabel + System.Environment.NewLine + cleanText;

            writeCopyText = Functions.cmm_cstr(writeCopyText);
            return writeCopyText;
        }

        public static string WritePostText_2024(int projectID, int surveyQuestionID, SurveyPost[] surveyPostList, int surveyPostID, bool initialCheck, bool postThread, SurveyPostReadLog[] surveyPostReadLogList, ref bool firstPost, FocusGroupPostData focusGroupPostData = null, int surveyRoomID = 0, bool demoTest = false)
        {
            /*************************************************************************/
            /* This is the main function that decides what is posted for each topic */
            /* This is called from the discussion_thread.aspx page in the FGP */
            /* it also is called recursively within this function */
            /*************************************************************************/

            StringBuilder writePost = new StringBuilder();
            bool loadedUserSurvey = false;
            SurveyPost[] currentPostThread = null;
            SurveyPost[] checkUserPost = null;

            try
            {
                /*****************************************************/
                //if we don't have the subset yet, then let's load it up
                /*****************************************************/
                #region
                if (focusGroupPostData == null)
                {
                    //set up the new data
                    focusGroupPostData = new FocusGroupPostData();

                    //get the userType and the UserID (coudl be userSurveyID) to work with
                    if (!demoTest)
                    {
                        focusGroupPostData.UserTypeID = FocusGroupPlatform.GetUserType_2024();
                        focusGroupPostData.UserID = FocusGroupPlatform.GetUserID_2024();
                    }
                    else
                    {
                        //syd moderato
                        focusGroupPostData.UserTypeID = FocusGroupPlatform.USER_TYPE_BLOGGER;
                        focusGroupPostData.UserID = 15581559;
                    }

                    //get the project and sales order to work with
                    focusGroupPostData.CMMProject = new Project(projectID);
                    CMM.SalesOrder salesOrder = new SalesOrder(focusGroupPostData.CMMProject.SalesOrderID);

                    //load all the user survey records
                    focusGroupPostData.CMMProject.LoadUserSurveyRecords();

                    //for quicker refernce
                    focusGroupPostData.UserSurveyList = focusGroupPostData.CMMProject.UserSurvey;

                    //get list of Survey Rooms
                    focusGroupPostData.SurveyRoomList = SurveyRoom.List(focusGroupPostData.CMMProject.SalesOrderID);

                    //the current question we are working with
                    focusGroupPostData.SurveyQuestion = new SurveyQuestion(surveyQuestionID);

                    //get the room view status
                    focusGroupPostData.SurveyRoomID = surveyRoomID;

                    //get list of screen names
                    focusGroupPostData.ScreenNameList = ScreenNames.ListAll();

                    //based on the user type, load user settings
                    switch (focusGroupPostData.UserTypeID)
                    {
                        case FocusGroupPlatform.USER_TYPE_BLOGGER:
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                            focusGroupPostData.UserSurveyID = focusGroupPostData.UserID;
                            if (focusGroupPostData.UserSurveyID > 0)
                            {
                                focusGroupPostData.UserSurvey = new UserSurvey(focusGroupPostData.UserSurveyID);
                                focusGroupPostData.SurveyRoomID = focusGroupPostData.UserSurvey.RoomID;
                            }
                            break;
                        case FocusGroupPlatform.USER_TYPE_MODERATOR:
                            focusGroupPostData.UserPersonnel = new Personnel(focusGroupPostData.UserID);
                            focusGroupPostData.SurveyQuestionList = CMM.SurveyQuestion.SurveyQuestionList(projectID);

                            string tempViewSurveyRoomID = CMM.Functions.FormData("ViewSurveyRoomID");
                            focusGroupPostData.ViewSurveyRoomIDList = Functions.Split(tempViewSurveyRoomID);

                            break;
                        case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                            focusGroupPostData.UserPersonnel = new Personnel(focusGroupPostData.UserID);
                            break;
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                            //for walkthroughs, don't need to show posts
                            return "";                           
                    }

                    // focusGroupPostData.ViewStatus = FocusGroupPlatform.GetViewStatus();
                    //dion come back to this focusGroupPostData.OtherViewStatus = CMM.FocusGroupPlatform.GeOtherViewStatus(projectID);

                    //load all the UserSurvey Tags
                    focusGroupPostData.UserSurveyUserTagList = UserSurvey_UserTag.List(projectID);

                    //assign the UserSurveyTags
                    focusGroupPostData.UserSurveyList = CMM.UserSurvey_UserTag.AssignUserTags(focusGroupPostData.UserSurveyList, focusGroupPostData.UserSurveyUserTagList);
                }
                #endregion

                /*****************************************************/
                //if we have a post, then we want to get all the records              
                /*****************************************************/
                if ((surveyPostID > 0) || (initialCheck))
                {
                    if (postThread)
                    {
                        currentPostThread = Array.FindAll(surveyPostList, x => x.SurveyPostID == surveyPostID);
                    }
                    else
                    {
                        currentPostThread = Array.FindAll(surveyPostList, x => x.FollowUpSurveyPostID == surveyPostID);
                    }
                }
                else
                {
                    if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_BLOGGER)
                    {
                        firstPost = true;
                        return "";
                    }
                }

                /*****************************************************/
                //if this is the first check we want to see if we want to show any post
                //don't show post until the post once
                /*****************************************************/
                 if (initialCheck)
                 {
                     switch (focusGroupPostData.UserTypeID)
                     {
                         case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER: //project manager
                             #region
                             firstPost = false;
                             //if they are a participant, then we want to get the list reads for this surveyquestion
                             if (surveyPostReadLogList == null)
                             {
                                 surveyPostReadLogList = SurveyPostReadLog.ListByProjectManager(focusGroupPostData.UserID, surveyQuestionID, surveyRoomID);
                             }
                             #endregion
                             break;
                         case FocusGroupPlatform.USER_TYPE_BLOGGER:
                         #region
                             checkUserPost = Array.FindAll(surveyPostList, x => x.UserSurveyID == focusGroupPostData.UserSurveyID);
                             if (checkUserPost.Length == 0)
                             {
                                 if (focusGroupPostData.SurveyQuestion.FocusGroupRequiredPost)
                                 {
                                     firstPost = true;
                                 }
                             }

                             //if they are a participant, then we want to get the list reads for this surveyquestion
                             if (surveyPostReadLogList == null)
                             {
                                 surveyPostReadLogList = SurveyPostReadLog.ListByUserSurvey(focusGroupPostData.UserSurveyID, surveyQuestionID, focusGroupPostData.SurveyRoomID);
                             }
                             #endregion
                             break;
                         case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:

                            #region
                            checkUserPost = Array.FindAll(surveyPostList, x => x.UserSurveyID == focusGroupPostData.UserSurveyID);
                             if (checkUserPost.Length == 0)
                             {
                                 if (focusGroupPostData.SurveyQuestion.FocusGroupRequiredPost)
                                 {
                                     firstPost = true;
                                 }
                             }

                             //if they are a participant, then we want to get the list reads for this surveyquestion
                             if (surveyPostReadLogList == null)
                             {
                                 surveyPostReadLogList = SurveyPostReadLog.ListByUserSurvey(focusGroupPostData.UserSurveyID, surveyQuestionID, focusGroupPostData.SurveyRoomID);
                             }
                             #endregion
                             break;
                         case FocusGroupPlatform.USER_TYPE_MODERATOR:
                            #region
                            firstPost = false;
                             if (surveyPostReadLogList == null)
                             {
                                 surveyPostReadLogList = SurveyPostReadLog.ListByModerator(focusGroupPostData.UserID, surveyQuestionID, focusGroupPostData.SurveyRoomID);
                             }
                            #endregion
                            break;
                         case FocusGroupPlatform.USER_TYPE_OBSERVER:
                             #region
                             firstPost = false;
                             if (surveyPostReadLogList == null)
                             {
                                 surveyPostReadLogList = SurveyPostReadLog.ListByObserver(focusGroupPostData.UserID, surveyQuestionID, focusGroupPostData.SurveyRoomID);
                             }
                             break;
                         #endregion
                         default: //error
                             return "";
                     }
                 }

                /*****************************************************/
                /* Loop through all the post for the question        */
                /*****************************************************/
                for (int postCounter = 0; postCounter < currentPostThread.Length; postCounter++)
                {
                    CMM.SurveyPost surveyPost = currentPostThread[postCounter];
                    CMM.ScreenNames postScreenName = new ScreenNames();
                    CMM.UserSurvey postUserSurvey = new CMM.UserSurvey();
                    bool showPost = false;
                    loadedUserSurvey = false;
                    bool showObserverOptions = true;
                    bool showReplys = true;
                    bool showReplyOptionButton = false;

                    bool showModeratorOptions = true;
                    bool postChecked = false;
                    //set the default discuss box class
                    string discussionBoxClass = "discussion-box";


                    /*****************************************************************************/
                    /* let's figure out who can REPLY */
                    /*****************************************************************************/
                    switch (focusGroupPostData.UserTypeID)
                    {
                        case FocusGroupPlatform.USER_TYPE_BLOGGER:
                        case FocusGroupPlatform.USER_TYPE_MODERATOR:
                            showReplys = true;
                            showReplyOptionButton = true;
                            break;
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                            showReplys = false;
                            showReplyOptionButton = false;
                            break;
                    }

                    /*****************************************************************************/
                    /* if it's a blogger "userSurveyID" then we want to get their record */
                    /*****************************************************************************/
                    #region
                    if (surveyPost.UserSurveyID > 0)
                    {
                        loadedUserSurvey = true;
                        postUserSurvey = CMM.UserSurvey.Find(focusGroupPostData.UserSurveyList, surveyPost.UserSurveyID);
                        postScreenName = CMM.ScreenNames.Find(focusGroupPostData.ScreenNameList, postUserSurvey.ScreenNameID);
                    }
                    #endregion

                    /*****************************************************************************/
                    /* let's check if the post was read */
                    /*****************************************************************************/
                    bool postRead = SurveyPostReadLog.CheckPostRead_2025(surveyPostReadLogList, surveyPost, focusGroupPostData.UserTypeID, focusGroupPostData.UserID);

                    /*****************************************************************************/
                    /* let's check if the want to show the post */
                    /*****************************************************************************/
                    showPost = ShowPost_2024(surveyPost, postUserSurvey,focusGroupPostData.UserID,focusGroupPostData.UserTypeID, loadedUserSurvey);

                    /*****************************************************************************/
                    /* based on UserType, make a a few other changes */
                    /*****************************************************************************/
                    switch (focusGroupPostData.UserTypeID)
                    {
                        case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                            #region

                            //if the post hasn't been marked as read, then mark it read
                            if (!postRead)
                            {
                                SurveyPostReadLog surveyPostReadLogAdd = new SurveyPostReadLog();
                                surveyPostReadLogAdd.ProjectManagerID = focusGroupPostData.UserID;
                                surveyPostReadLogAdd.SurveyPostID = surveyPost.SurveyPostID;
                                surveyPostReadLogAdd.Add();
                            }
                            break;
                        #endregion
                        case FocusGroupPlatform.USER_TYPE_BLOGGER:
                            #region

                            //if the post hasn't been marked as read, then mark it read
                            if (!postRead)
                            {
                                SurveyPostReadLog surveyPostReadLogAdd = new SurveyPostReadLog();
                                surveyPostReadLogAdd.UserSurveyID = focusGroupPostData.UserSurveyID;
                                surveyPostReadLogAdd.SurveyPostID = surveyPost.SurveyPostID;
                                surveyPostReadLogAdd.Add();
                            }
                            break;
                        #endregion
                        case FocusGroupPlatform.USER_TYPE_MODERATOR:
                            #region

                            //if we don't want to show we don't have to do any more
                            if (!showPost)
                            {
                                break;
                            }

                            if (!postRead)
                            {
                                for (int roomViewStatusCounter = 0; roomViewStatusCounter < focusGroupPostData.ViewSurveyRoomIDList.Length; roomViewStatusCounter++)
                                {
                                    //only add for the room of the post
                                    int tempSurveyRoomID = Functions.cmm_cint(focusGroupPostData.ViewSurveyRoomIDList[roomViewStatusCounter]);
                                    if (tempSurveyRoomID == surveyPost.SurveyRoomID)
                                    {
                                        SurveyPostReadLog surveyPostReadLogAdd = new SurveyPostReadLog();
                                        surveyPostReadLogAdd.ModeratorID = focusGroupPostData.UserID; ;
                                        surveyPostReadLogAdd.SurveyPostID = surveyPost.SurveyPostID;
                                        surveyPostReadLogAdd.Add();

                                    }

                                }
                            }

                            //let's check if they want to see that post
                            //dion 
                            //showPost = FocusGroupPlatform.ShowRoom(surveyPost.SurveyRoomID, focusGroupPostData.RoomViewStatus);
                            showPost = true; //dion

                            //now let's check if hidden records should be shown
                            //dion
                            if (showPost)
                            {
                                //not sure about this functionality
                                if (Functions.cmm_findValue(focusGroupPostData.OtherViewStatus, "ShowHiddenUsers"))
                                {
                                    showPost = true;
                                }
                                else
                                {
                                    if (postUserSurvey.HideRecord)
                                    {
                                        showPost = false;
                                    }
                                }
                            }
                            break;
                        #endregion
                        case FocusGroupPlatform.USER_TYPE_OBSERVER:
                            #region
                            //if the post hasn't been marked as read, then mark it read
                            if (!postRead)
                            {
                                SurveyPostReadLog surveyPostReadLogAdd = new SurveyPostReadLog();
                                surveyPostReadLogAdd.ObserverID = focusGroupPostData.UserID;
                                surveyPostReadLogAdd.SurveyPostID = surveyPost.SurveyPostID;
                                surveyPostReadLogAdd.Add();
                            }
                            break;
                        #endregion
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                        case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                            #region

                            //if the post hasn't been marked as read, then mark it read
                            if (!postRead)
                            {
                                SurveyPostReadLog surveyPostReadLogAdd = new SurveyPostReadLog();
                                surveyPostReadLogAdd.UserSurveyID = focusGroupPostData.UserSurveyID;
                                surveyPostReadLogAdd.SurveyPostID = surveyPost.SurveyPostID;
                                surveyPostReadLogAdd.Add();
                            }
                            break;
                        #endregion
                        default:
                            showPost = false;
                            break;
                    }

                    /*****************************************************************************/
                    /* if we want to show the post, then begin the process */
                    /*****************************************************************************/
                    if (showPost)
                    {
                        /*****************************************************************************/
                        /* depending on the user type, get additional class for "discussion-box"
                        /*****************************************************************************/
                        switch (focusGroupPostData.UserTypeID)
                        {
                            case FocusGroupPlatform.USER_TYPE_MODERATOR:
                                #region                         }

                                //let's see if it's been tagged
                                if ((!postChecked))
                                {
                                    ModeratorNoteSubTagged[] taggedList = ModeratorNoteSubTagged.ListBySurveyPostID(surveyPost.SurveyPostID);
                                    if (taggedList.Length > 0)
                                    {
                                        discussionBoxClass += " discussion-box-tagged-post";
                                        postChecked = true;
                                    }
                                }

                                if (!postChecked)
                                {
                                    if ((surveyPost.ObserverComment) && (string.IsNullOrEmpty(surveyPost.ObserverCommentRead)))
                                    {

                                        discussionBoxClass += " observer-moderator-only";
                                        postChecked = true;
                                    }
                                }

                                if (!postChecked)
                                {
                                    if ((surveyPost.ProjectManagerComment) && (string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead)))
                                    {

                                        discussionBoxClass += " pm-moderator-only";
                                        postChecked = true;
                                    }
                                }

                                if (!postChecked)
                                {
                                    if ((surveyPost.ModeratorOnly) || (surveyPost.ModeratorID > 0))
                                    {

                                        discussionBoxClass += " moderator-only";
                                        postChecked = true;
                                    }
                                }

                                #endregion
                                break;
                            case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                                #region
                                if (!postChecked)
                                {

                                    if ((surveyPost.ProjectManagerComment) && (focusGroupPostData.UserID == surveyPost.ProjectManagerID)) //dion && (string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead)))
                                    {

                                        discussionBoxClass += " pm-moderator-only";
                                        postChecked = true;
                                    }
                                }
                                #endregion
                                break;
                            case FocusGroupPlatform.USER_TYPE_OBSERVER:
                                #region
                                if (!postChecked)
                                {
                                    if ((surveyPost.ObserverComment) && (surveyPost.ObserverID == focusGroupPostData.UserID)) //dion && (string.IsNullOrEmpty(surveyPost.ObserverCommentRead)))
                                    {
                                        discussionBoxClass += " observer-moderator-only";
                                        postChecked = true;
                                    }
                                }
                                #endregion
                                break;
                            case FocusGroupPlatform.USER_TYPE_BLOGGER:
                                #region
                                if (!postChecked)
                                {
                                    if ((surveyPost.ModeratorOnly) && (focusGroupPostData.UserSurveyID == surveyPost.UserSurveyID))
                                    {

                                        discussionBoxClass = " moderator-only";
                                        postChecked = true;
                                    }
                                }
                                #endregion
                                break;
                        }

                        /*****************************************************************************/
                        /* if it's a rely post, then we want to add that class on to it.
                        /*****************************************************************************/
                        string discussionBoxReply = "";
                        if (surveyPost.FollowUpSurveyPostID > 0)
                        {
                            discussionBoxReply = " discussion-box-reply";
                        }

                        /*****************************************************************************/
                        /* begin the survey-post dicussion box
                        /*****************************************************************************/
                        writePost.Append("<div id=\"survey-post-" + surveyPost.SurveyPostID + "\" class=\"screen-name-box-discussion " + discussionBoxReply + "\">" + System.Environment.NewLine);
                        writePost.Append("     <div class=\"" + discussionBoxClass + "\" id=\"discussion-post-box-" + surveyPost.SurveyPostID + "\">" + System.Environment.NewLine);

                        /*****************************************************************************/
                        /* if the post hasn't been read, then we want to create a header box
                        /*****************************************************************************/
                        if (!postRead)
                        {
                            writePost.Append("<div class=\"discussion-box-new-post\" id=\"discussion-box-new-post-" + surveyPost.SurveyPostID + "\"><span class=\"bi bi-star-fill\"></span>&nbsp;" + FocusGroupPlatform.WriteMessage_2024(48) + "</div>" + System.Environment.NewLine);
                        }

                        //let's build the discussion screen-name
                        /*****************************************************************************/
                        /* based on the post user is, build the screen name
                        /* dion - revisit this
                        /*****************************************************************************/
                        #region
                        string markAsReadText = "";

                        if (surveyPost.ModeratorID > 0)
                        {
                            Personnel moderator = new Personnel(surveyPost.ModeratorID);

                            showObserverOptions = false;
                            writePost.Append("<span class=\"screen-name-box-text-moderator\">Moderator (" + moderator.FGPEmailName + ")</span><br>");
                        }

                        if (surveyPost.ObserverID > 0)
                        {
                            showObserverOptions = false;
                            showModeratorOptions = false;

                            Personnel observer = new Personnel(surveyPost.ObserverID);
                            writePost.Append("<span class=\"screen-name-box-image-discussion\"><strong>Observer (" + observer.Name + ") Comment to Moderator</strong></span><br>");

                            if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_MODERATOR)
                            {
                                writePost.Append("<div id=\"comment-read-" + surveyPost.SurveyPostID + "\">");

                                markAsReadText = GetMarkedAsReadText_2024(surveyPost);
                                writePost.Append(markAsReadText);

                                writePost.Append("</div>");
                            }

                            if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_OBSERVER)
                            {
                                if (focusGroupPostData.UserID == surveyPost.ObserverID)
                                {
                                    writePost.Append("<div id=\"comment-read-" + surveyPost.SurveyPostID + "\">");
                                    markAsReadText = GetMarkedAsReadText_2024(surveyPost);
                                    writePost.Append(markAsReadText);
                                    writePost.Append("</div>");
                                }

                            }
                        }

                        if (surveyPost.ProjectManagerID > 0)
                        {
                            showObserverOptions = false;
                            showModeratorOptions = false;

                            Personnel projectManager = new Personnel(surveyPost.ProjectManagerID);
                            writePost.Append("<span class=\"screen-name-box-image-discussion\"><strong>Project Manager (" + projectManager.Name + ") Comment To Moderator</strong></span><br>");

                            if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_MODERATOR)
                            {
                                writePost.Append("<div id=\"comment-read-" + surveyPost.SurveyPostID + "\">");

                                markAsReadText = GetMarkedAsReadText_2024(surveyPost);
                                writePost.Append(markAsReadText);

                                writePost.Append("</div>");
                            }


                            if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER)
                            {
                                if (focusGroupPostData.UserID == surveyPost.ProjectManagerID)
                                {
                                    writePost.Append("<div id=\"comment-read-" + surveyPost.SurveyPostID + "\">");
                                    markAsReadText = GetMarkedAsReadText_2024(surveyPost);
                                    writePost.Append(markAsReadText);

                                    writePost.Append("</div>");
                                }

                            }
                        }

                        if (surveyPost.UserSurveyID > 0)
                        {

                            /*****************************************************************************/
                            //check if we want to add the UserTag and RoomNames to the post
                            /*****************************************************************************/
                            string writeUserTag = BuildUserTag_20024(focusGroupPostData, postUserSurvey);

                            writePost.Append("<div class=\"row\">" + System.Environment.NewLine);

                            //write oout the screen name
                            writePost.Append("     <div class=\"col-12 col-xl-6\">" + System.Environment.NewLine);
                            writePost.Append("          <span class=\"screen-name-box-text\">" + postScreenName.ScreenName + "</span>" + System.Environment.NewLine);
                            writePost.Append("     </div>" + System.Environment.NewLine);

                            //write out the user tag
                            writePost.Append("     <div class=\"col-12 col-xl-6 survey-post-user-tag text-end\">" + writeUserTag + "</div>" + System.Environment.NewLine);

                            writePost.Append("</div>" + System.Environment.NewLine);
                        }
                        #endregion

                        /*****************************************************************************/
                        //we now want to write out the DateTime
                        /*****************************************************************************/
                        #region
                        writePost.Append("<div class=\"row\" id=\"date-time-user-tag-" + surveyPost.SurveyPostID + "\">" + System.Environment.NewLine);
                        writePost.Append("     <div class=\"col-12 text-start survey-post-date-stamp\">" + surveyPost.DateAdded + "</div>" + System.Environment.NewLine);
                        writePost.Append("</div>");
                        #endregion


                        //if it's the first poll question answer
                        //dion
                        string firstPostClass = "";
                        if (surveyPost.DataAnswer)
                        {
                            firstPostClass = "first-post-poll";
                        }

                        


                        if (!string.IsNullOrEmpty(surveyPost.MediaFileName))
                        {
                            surveyPost.PostText = SurveyPostUpload.CleanMediaFileName(projectID, surveyPost.MediaFileName);
                        }

                        /*****************************************************************************/
                        /* let's get the final post text */
                        /* Based on the length of the text, it will build a "Read More" option
                        /*****************************************************************************/
                        #region
                        int postLengthMaximum = Functions.cmm_cint(GlobalSettings.GetValue(372));

                        string finalPostText = GetFinalPostText_2024(surveyPost, postLengthMaximum);
                        writePost.Append("<span id=\"survey-post-text-" + surveyPost.SurveyPostID + "\" class=\"" + firstPostClass + "\"> " + CMM.Functions.cmm_text(CMM.Functions.HTMLDecode(finalPostText)) + "</span>");
                        #endregion

                        /*****************************************************************************/
                        /* Let's show Reply Options if available */
                        /*****************************************************************************/
                        #region

                        string writeAdditionalReplyOptions = "";
                        string postReplyListID = "survey-post-reply-list-" + surveyPost.SurveyPostID;
                        string postReplyID = "survey-post-reply-" + surveyPost.SurveyPostID;


                        //if current user is an observer, then write out their options button
                        if (focusGroupPostData.UserTypeID == FocusGroupPlatform.USER_TYPE_OBSERVER)
                        {
                            if (showObserverOptions)
                            {
                                if (1 == 2)
                                {


                                    writeAdditionalReplyOptions += "<div id=\"observer-div-" + surveyPost.SurveyPostID + "\">";
                                    writeAdditionalReplyOptions += "     <span class=\"float-end\">";
                                    writeAdditionalReplyOptions += "          <button type=\"button\" class=\"btn btn-fgp-alt btn-sm\" onClick=\"focusPlatformObserverOptions('showbox', " + surveyPost.SurveyPostID + ");\">Observer Options&nbsp;<span class=\"float-end bi bi-flower1\"></span></button>";
                                    writeAdditionalReplyOptions += "     </span>";
                                    writeAdditionalReplyOptions += "</div>";
                                    // writePost.Append("<br><br>"); //dion - obvser options in a popup
                                    // writePost.Append("<div id=\"observer-options-" + surveyPost.SurveyPostID + "\" style=\"display: none;\"> HELLO OBSERVER</div>");
                                }
                            }

                        }

                        //let's see if we want to hae the Reply Options                    
                        if (showReplys)
                        {
                            //get the number of replies
                            int numReplies = GetNumberOfReplies_2024(surveyPostList, surveyPost.SurveyPostID, postUserSurvey, focusGroupPostData, loadedUserSurvey);                               

                            writePost.Append("<br>");
                            writePost.Append("<br>");
                            writePost.Append("<div class=\"row\">");
                            writePost.Append("     <div class=\"col-12 col-xl-8\">");

                            if (showReplyOptionButton)
                            {
                                writePost.Append("          <button type=\"button\" class=\"btn btn-block btn-fgp-alt btn-xs\" onClick=\"focusPlatformPostReply_2024('showbox', " + surveyPost.SurveyPostID + ", " + surveyPost.SurveyQuestionID + ");\">" + FocusGroupPlatform.WriteMessage_2024(42) + "&nbsp; <span class=\"float-end bi bi-reply-fill\"></span></button>");
                            }

                            //write the number of replies option
                            #region
                            string replyCountDisplay = "";

                            if (numReplies == 0)
                            {
                                replyCountDisplay = " style=\"display: none\"";
                            }
                            string replyCountMessage = "View ## Replies";

                            string replyCountSpanText = "<span id ='reply-count-" + surveyPost.SurveyPostID + "'>" + numReplies + "</span>";
                            replyCountMessage = Functions.cmm_replace(replyCountMessage, "##", replyCountSpanText);

                            writePost.Append("         &nbsp;&nbsp;<span " + replyCountDisplay + " id='reply-count-message-" + surveyPost.SurveyPostID + "' class='pointer num_replies' onClick=\"$('#" + postReplyListID + "').toggle();\">" + replyCountMessage + "</span>");
                            #endregion

                            writePost.Append("     </div>");

                            //if we want additional options, like observer
                            writePost.Append("     <div class=\"col-12 col-xl-4\">");
                            writePost.Append("          " + writeAdditionalReplyOptions);
                            writePost.Append("     </div>");

                            //close out the reply row
                            writePost.Append("</div>");


                            writePost.Append("<div id=\"" + postReplyID + "\" style='display: none' class=\"survey-post-reply-box\"></div>");
                           
                        }
                        #endregion


                        /*****************************************************************************/
                        //if current user is an moderator, then write out their options button
                        //dion - configure
                        /*****************************************************************************/
                        #region
                        string moderatorTaggedText = "";


                        if ((CMM.FocusGroupPlatform.IsModerator_2024()) && (showModeratorOptions) && (surveyPost.ModeratorID == 0))
                        {
                            writePost.Append("<div id=\"moderator-div-" + surveyPost.SurveyPostID + "\">");
                            string moderatorActivityIcon = "";
                            if (surveyPost.ModeratorActivity)
                            {//if we have some tagged post
                                ModeratorNoteSubTagged[] taggedList = ModeratorNoteSubTagged.ListBySurveyPostID(surveyPost.SurveyPostID);
                                if (taggedList.Length > 0)
                                {
                                    moderatorTaggedText = "<br><br><strong><u>Currently Tagged As</u></strong><br>";
                                    for (int taggedCounter = 0; taggedCounter < taggedList.Length; taggedCounter++)
                                    {
                                        ModeratorNoteSubTagged tagged = taggedList[taggedCounter];
                                        ModeratorNoteSub subNote = new ModeratorNoteSub(tagged.SurveyModeratorSubNoteID);
                                        ModeratorNote note = new ModeratorNote(subNote.SurveyModeratorNoteID);
                                        moderatorTaggedText += note.NoteHeader + ": " + subNote.SubNoteHeader + "<br>";
                                    }
                                }

                                moderatorActivityIcon = "&nbsp;<span class=\"bi bi-flag-fill\" id=\"moderator-activity-flag-" + surveyPost.SurveyPostID + "\"></span>";

                            }
                            else
                            {
                                moderatorActivityIcon = "&nbsp;<span class=\"bi bi-flag-fill\" style=\"display: none;\" id=\"moderator-activity-flag-" + surveyPost.SurveyPostID + "\"></span>";

                            }

                            writePost.Append("<br>");
                            writePost.Append("<div class='row'>");

                            //write the clipboard
                            #region
                            writePost.Append("<div class='col-12 col-xl-4'>");
                            writePost.Append("          <div class='d-grid'>");
                            writePost.Append("               <button type=\"button\" class=\"btn btn-fgp-alt btn-sm\" onClick=\"moderatorCopyPost_2024(" + surveyPost.SurveyPostID + ");\">Copy Post");
                            writePost.Append("                    <span class=\"float-end\">");
                            writePost.Append("                         <span class=\"bi bi-clipboard\"></span>");
                            writePost.Append("                    </span>");
                            writePost.Append("               </button>");
                            writePost.Append("          </div>"); //d-grid
                            writePost.Append("</div>"); //col-12

                            #endregion

                            //tag notes
                            #region
                            writePost.Append("<span class=\"d-block d-xl-none\"><br></span>");
                            writePost.Append("<div class='col-12 col-xl-4'>");
                            writePost.Append("     <div class='d-grid'>");
                            writePost.Append("          <button type=\"button\" class=\"btn btn-fgp-alt btn-sm\" onClick=\"moderatorTagNote_2024('prompt', " + surveyPost.SurveyPostID + ");\">Tag Notes&nbsp;");
                            writePost.Append("               <span class=\"float-end\">");
                            writePost.Append("                    <span class=\"bi bi-flower1\"></span>" + moderatorActivityIcon);
                            writePost.Append("               </span>");
                            writePost.Append("          </button>");
                            writePost.Append("     </div>"); //d-grid
                            writePost.Append("</div>"); //col-12
                            #endregion

                            //update summary
                            #region
                            if (1 == 2)
                            {
                                //dion
                                writePost.Append("<div class='col-12 col-xl-4'>");
                                writePost.Append("     <div class='d-grid'>");
                                writePost.Append("          <button type=\"button\" class=\"btn btn-fgp-alt btn-sm\" onClick=\"fgpModeratorUpdateSummary_2024('prompt', " + surveyPost.SurveyPostID + ")\">Update Summary&nbsp;");
                                writePost.Append("               <span class=\"float-end\">");
                                writePost.Append("                    <span class=\"bi bi-flower1\"></span>" + moderatorActivityIcon);
                                writePost.Append("               </span>");
                                writePost.Append("          </button>");
                                writePost.Append("     </div>"); //d-grid
                                writePost.Append("</div>"); //col-12
                            }
                            #endregion
                            writePost.Append("</div>");


                            //djr 3.24.18
                            if (!string.IsNullOrEmpty(moderatorTaggedText))
                            {
                                writePost.Append(moderatorTaggedText);
                            }
                            writePost.Append("</div>");
                            writePost.Append("<div id=\"moderator-options-" + surveyPost.SurveyPostID + "\" style=\"display: none;\">HELLO MODERATOR </div>");
                        }
                        #endregion


                        /*****************************************************************************/
                        //we'll now do a recursive loop to do  any additional ones
                        /*****************************************************************************/
                        writePost.Append("<div id='" + postReplyListID + "' style='display: none;'>");
                        writePost.Append(WritePostText_2024(projectID, surveyQuestionID, surveyPostList, surveyPost.SurveyPostID, false, false, surveyPostReadLogList, ref firstPost, focusGroupPostData, surveyRoomID));
                        writePost.Append("</div");

                        /*****************************************************************************/
                        //close out final </div>
                        /*****************************************************************************/

                        writePost.Append("</div>");
                        writePost.Append("</div>");
                        writePost.Append("</div>");
                        writePost.Append("<hr>");
                        writePost.Append("</div>");

                    }
                }


                 return writePost.ToString();
             }
             catch (Exception ex)
             {
                Console.WriteLine(ex.Message);
            }


             return "Error!";
         }

        public static int GetNumberOfReplies_2024(SurveyPost[] surveyPostList, int surveyPostID, UserSurvey postUserSurvey, CMM.FocusGroupPostData focusGroupPostData, bool loadedUserSurvey)
        {
            //dion - need to make sure we hide other posts....it's throwing off the View # Replies sometimes

            SurveyPost[] filteredSurveyPost = Array.FindAll(surveyPostList, x => x.FollowUpSurveyPostID == surveyPostID);

            int numOptions = 0;
            //now let's loop through them and see if we want show it

            for (int postCount = 0; postCount < filteredSurveyPost.Length; postCount++)
            {
                bool showPost = false;
                CMM.SurveyPost surveyPost = filteredSurveyPost[postCount];

                showPost = ShowPost_2024(surveyPost, postUserSurvey, focusGroupPostData.UserID, focusGroupPostData.UserTypeID, loadedUserSurvey);

                if (showPost)
                {
                    numOptions++;
                }
            }

            return numOptions;

        }
        public static string GetFinalPostText_2024(SurveyPost surveyPost, int postLengthMaximum)
        {
            string finalPostText = "";
            int postLength = surveyPost.PostText.Length;
            string seeMoreLink = "";

            if ((postLength > postLengthMaximum) && (postLengthMaximum != 0))
            {
                finalPostText = Functions.cmm_left(surveyPost.PostText, postLengthMaximum);

                string rightFinalPost = Functions.cmm_right(surveyPost.PostText, surveyPost.PostText.Length - postLengthMaximum);

                finalPostText = finalPostText + "<span id=\"survey-post-additional-" + surveyPost.SurveyPostID + "\" style=\"display: none;\">" + rightFinalPost + "</span>";
                seeMoreLink = "<br><span id=\"survey-post-additional-" + surveyPost.SurveyPostID + "-button\" class=\"pointer\" onClick=\"$('#survey-post-additional-" + surveyPost.SurveyPostID + "').show();$('#survey-post-additional-" + surveyPost.SurveyPostID + "-button').hide();\"><strong><em>Read More...</em></strong></span>";
                finalPostText += seeMoreLink;
            }
            else
            {
                finalPostText = surveyPost.PostText;
            }

            return finalPostText;
        }
        public static bool ShowPost_2024(CMM.SurveyPost surveyPost, CMM.UserSurvey userSurvey, int userID, int userTypeID, bool loadedUserSurvey)
        {
            bool showPost = true;


            bool showUserSurveyRecord = userSurvey.ShowUserSurveyRecord(loadedUserSurvey);


            //don't show walkthrough posts
            if (userSurvey.WalkThrough)
            {
                return false;
            }

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                    #region

                    //Project Managers can't see Observer and Moderator ONly
                    if (surveyPost.ObserverComment)
                    {
                        return false;
                    }

                    if (surveyPost.ProjectManagerComment)
                    {

                        if (surveyPost.ProjectManagerID == userID)
                        {
                            return true;
                        }

                        if (surveyPost.FollowUpProjectManagerID == userID)
                        {
                            return true;
                        }

                        return false;
                    }

                    if ((surveyPost.UserSurveyID > 0) && (surveyPost.ModeratorOnly))
                    {
                        return false;
                    }

                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    #region
                    if (!showUserSurveyRecord)
                    {
                        return false;
                    }

                    //if for some reason it's an observer or project manager post, or post to Moderator Only or modertor post
                    if ((surveyPost.ObserverID > 0) || (surveyPost.ProjectManagerID > 0))
                    {
                        return false;
                    }

                    //if it's a moderator only post, we need to check that it's the same user that posted
                    if (surveyPost.ModeratorOnly)
                    {
                        if (surveyPost.UserSurveyID != userSurvey.UserSurveyID)
                        {
                            return false;
                        }
                    }

                    //if the post his hidden
                    if ((userSurvey.HideRecord) || (surveyPost.HidePost) || (surveyPost.RemovePost))
                    {
                        return false;
                    }

                    //don't show walkthrough posts
                    if (userSurvey.WalkThrough)
                    {
                        //if the userSurveyID and the post USID don't match
                        if (userSurvey.UserSurveyID != surveyPost.UserSurveyID)
                        {
                            return false;
                        }

                    }
                    break;
                #endregion
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                    #region
                    showPost = true;
                    //if the post hasn't been marked as read, then mark it read
                    if (!showUserSurveyRecord)
                    {
                        return false;
                    }

                    if (surveyPost.RemovePost)
                    {
                        return false;
                    }

                    //don't show walkthrough posts
                   if (userSurvey.WalkThrough)
                    {
                        return false;
                    }

                    break;
                #endregion
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    #region

                    //Project Managers can't see Observer and Moderator ONly
                    if (surveyPost.ProjectManagerComment)
                    {
                        return false;
                    }

                    if (surveyPost.ObserverComment)
                    {

                        if (surveyPost.ObserverID != userID)
                        {
                            return false;
                        }
                       
                    }

                    if ((surveyPost.UserSurveyID > 0) && (surveyPost.ModeratorOnly))
                    {
                        return false;
                    }

                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    #region
                    if (surveyPost.RemovePost)
                    {
                        return false;
                    }

                    //if for some reason it's an observer or project manager post, or post to Moderator Only or modertor post
                    if ((surveyPost.UserSurveyID == userSurvey.UserSurveyID))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                    #endregion
            }



            return showPost;

        }



        public static string BuildUserTag_20024(FocusGroupPostData focusGroupPostData, UserSurvey postUserSurvey)
        {
            string userTag = "";
            bool showUserTag = false;
            bool showUserRoomNames = false;
            bool showRoomColors = false;

            //only for moderators and Project Manager
            switch (focusGroupPostData.UserTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                    //set the viewing options
                    showUserTag = focusGroupPostData.UserPersonnel.ModeratorSettingShowUserTags;
                    showUserRoomNames = focusGroupPostData.UserPersonnel.ModeratorSettingShowUserRoomNames;
                    showRoomColors = focusGroupPostData.UserPersonnel.ModeratorSettingShowRoomColors;                    
                    break;
                default:
                    return userTag;
            }

            //based on each Moderator setting, build the tag
            #region
            if (showUserTag)
            {
                userTag = postUserSurvey.UserTag;

                if (showRoomColors)
                {
                    SurveyRoom surveyRoom = SurveyRoom.FindRoomByID(focusGroupPostData.SurveyRoomList, postUserSurvey.RoomID);
                    if (surveyRoom.SurveyRoomID > 0)
                    {
                        userTag = surveyRoom.WriteText(userTag);
                    }
                }
            }

            if (showUserRoomNames)
            {
                SurveyRoom surveyRoom = SurveyRoom.FindRoomByID(focusGroupPostData.SurveyRoomList, postUserSurvey.RoomID);
                if (surveyRoom.SurveyRoomID > 0)
                {
                    //if we are showing both, then make a new line for the Room Name, for better viewing experience
                    if (showUserTag)
                    {
                       
                        userTag += "<br>";
                    }
                    userTag += "&nbsp;&nbsp<strong>(" + surveyRoom.RoomName + ")</strong>";
                }
            }
            #endregion

            return userTag;          
        }
         public static string GetFlaggedCount()
         {
             SuvreyPostFlaggedJSON[] theList = new SuvreyPostFlaggedJSON[0];
            bool flaggedStatus = false; //dion Functions.cmm_cbool(FocusGroupPlatform.GetFlagRecordStatus());
             //if not a moderator, return

             if (!FocusGroupPlatform.IsModerator_2024())
             {
                 theList = new SuvreyPostFlaggedJSON[1];
                 theList[0] = new SuvreyPostFlaggedJSON();
                 return SuvreyPostFlaggedJSON.JSON(theList);
             }
             
           
             int  projectID = FocusGroupPlatform.GetProjectID_2024();
             string howToViewRoomType = ""; // CMM.FocusGroupPlatform.HowToViewRoomType(projectID);
             int moderatorID = FocusGroupPlatform.GetUserID_2024();
             Project project = new Project(projectID);
             //get list of all the questions
             project.LoadQuestions();

             //get the room list
             SurveyRoom[] surveyRoomList = SurveyRoom.List(project.SalesOrderID, moderatorID);

             //if no flagged status, then just create the JSON list
             int listCounter = 0;
             if (howToViewRoomType == "2") //question - all posts
             {
                 theList = new SuvreyPostFlaggedJSON[project.SurveyQuestions.Length];
                 if (!flaggedStatus)
                 {
                     for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                     {
                         SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];                        
                         //initialize
                         theList[listCounter] = new SuvreyPostFlaggedJSON();
                         theList[listCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                         theList[listCounter].SurveyRoomID = 0;
                         listCounter++;                       
                     }
                     return SuvreyPostFlaggedJSON.JSON(theList);

                 }
             }
             else
             {
                 theList = new SuvreyPostFlaggedJSON[surveyRoomList.Length * project.SurveyQuestions.Length];
                 if (!flaggedStatus)
                 {
                     for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                     {
                         SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                         for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                         {
                             SurveyRoom surveyRoom = surveyRoomList[roomCounter];

                             //initialize
                             theList[listCounter] = new SuvreyPostFlaggedJSON();
                             theList[listCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                             theList[listCounter].SurveyRoomID = surveyRoom.SurveyRoomID;
                             listCounter++;
                         }

                     }
                     return SuvreyPostFlaggedJSON.JSON(theList);

                 }
             }
             
             
             listCounter = 0;
             if (howToViewRoomType == "2")
             {
                string viewRoomStatus = "";// CMM.FocusGroupPlatform.GetRoomViewStatus(project.ProjectID);
                 for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                 {
                     SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                     theList[listCounter] = new SuvreyPostFlaggedJSON();
                     theList[listCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                     theList[listCounter].SurveyRoomID = 0;


                     //get posts and check if they are flagged, for all rooms
                     SurveyPost[] surveyPostList = SurveyPost.List(surveyQuestion.SurveyQuestionID, 0);
                     for (int postCounter = 0; postCounter < surveyPostList.Length; postCounter++)
                     {
                         SurveyPost surveyPost = surveyPostList[postCounter];
                         if (surveyPost.FlagForLater)
                         {
                             //let's check if the room matches what they are looing at
                             bool showRoom = CMM.FocusGroupPlatform.ShowRoom(surveyPost.SurveyRoomID, viewRoomStatus);
                             if (showRoom)
                             {
                                 theList[listCounter].NumFlagged++;
                             }                            
                         }
                     }
                     listCounter++;
                 }
             }
             else
             {
                 for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                 {
                     SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                     for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                     {
                         SurveyRoom surveyRoom = surveyRoomList[roomCounter];

                         //initialize

                         theList[listCounter] = new SuvreyPostFlaggedJSON();
                         theList[listCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                         theList[listCounter].SurveyRoomID = surveyRoom.SurveyRoomID;


                         //get posts and check if they are flagged
                         SurveyPost[] surveyPostList = SurveyPost.List(surveyQuestion.SurveyQuestionID, surveyRoom.SurveyRoomID);
                         for (int postCounter = 0; postCounter < surveyPostList.Length; postCounter++)
                         {
                             SurveyPost surveyPost = surveyPostList[postCounter];
                             if (surveyPost.FlagForLater)
                             {
                                 theList[listCounter].NumFlagged++;
                             }
                         }
                         listCounter++;
                     }

                 }
             }     
            
             return SuvreyPostFlaggedJSON.JSON(theList);

         }

         public static SurveyPost FindDataPost(int userSurveyID, int surveyQuestionID)
         {
             string localFunction = "FindDataPost()";
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPost surveyPost = new SurveyPost();
             try
             {

                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-data-post");
                 data.AddParam("@UserSurveyID", userSurveyID);
                 data.AddParam("@SurveyQuestionID", surveyQuestionID);
                 dt = data.GetData(true, localFunction);

                 foreach (DataRow row in dt.Rows)
                 {
                     surveyPost.LoadRecord(row);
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

             return surveyPost;
         }

     
         public static string ListByUserSurveyWithModeratorFollowUp(int userSurveyID = 0)
         {
             string localFunction = "SurveyPost.ListByUserSurveyWithModeratorFollowUp()";
            
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPost[] theList = new SurveyPost[0];
             string returnInformation = "";


             if (userSurveyID == 0)
             {
                 userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
             }

             if (userSurveyID == 0)
             {
                 return "";
             }
             try
             {

                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "usersurvey-moderator-post");
                 data.AddParam("@UserSurveyID", userSurveyID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPost[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPost();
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


             //now that we have the list, let's see if there is a follow up by the user
             //using the survey post id (which would be the moderator post), let's see if there is a "FollowUpSurveyPostID" record
             for (int recordCounter = 0; recordCounter < theList.Length; recordCounter++)
             {
                 SurveyPost tempSurveyPost = theList[recordCounter];
                 SurveyPost findSurveyPost = FindFollowUpSurveyPost(tempSurveyPost.SurveyPostID); //see if there is any followpus to this post
                 if (findSurveyPost.SurveyPostID == 0)
                 {
                     //we didn't find one, so we need to display a message
                     if (!string.IsNullOrEmpty(returnInformation))
                     {
                         returnInformation += "<hr>";
                     }

                     Personnel moderator = new Personnel(tempSurveyPost.ModeratorID);
                     SurveyQuestion surveyQuestion = new SurveyQuestion(tempSurveyPost.SurveyQuestionID);
                     EmailTemplateVerbiage verbiage = new EmailTemplateVerbiage(130);

                     verbiage.EmailBody = Functions.cmm_replace(verbiage.EmailBody, "[MODERATOR]", moderator.FGPEmailName);
                     verbiage.EmailBody = Functions.cmm_replace(verbiage.EmailBody, "[QUESTION]", surveyQuestion.StoreQuestion);

                     returnInformation += verbiage.EmailBody;
                 }
             }
            

             return returnInformation;

         }
         public static SurveyPost FindFollowUpSurveyPost(int surveyPostID)
         {
             string localFunction = "FindFollowUpSurveyPost()";
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPost surveyPost = new SurveyPost();
             try
             {

                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-data-post-followupsurveypost");
                 data.AddParam("@SurveyPostID", surveyPostID);
                 dt = data.GetData(true, localFunction);
                 foreach (DataRow row in dt.Rows)
                 {
                     //just get the first record
                     surveyPost.LoadRecord(row);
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

             return surveyPost;
         }

     }
     public class SurveyPostReadLogJSON
     {
         [DataMember]
         public int SurveyQuestionID = 0;
         [DataMember]
         public int SurveyRoomID = 0;
         [DataMember]
         public int NumNewPosts = 0;
         [DataMember]
         public int NumProjectManagerPosts = 0;
         [DataMember]
         public int NumObserverPosts = 0;
         [DataMember]
         public int NumModParticipantPosts = 0;






         public SurveyPostReadLogJSON()
         {

         }

         public static string JSON(SurveyPostReadLogJSON[] readLog)
         {
             DataContractJsonSerializer serializer = new DataContractJsonSerializer(readLog.GetType());
             using (MemoryStream stream = new MemoryStream())
             {
                 serializer.WriteObject(stream, readLog);
                 string result = Encoding.Default.GetString(stream.ToArray());


                 return result;
             }
         }
         
     }
     public class SuvreyPostFlaggedJSON
     {
         [DataMember]
         public int SurveyQuestionID = 0;
         [DataMember]
         public int SurveyRoomID = 0;
         [DataMember]
         public int NumFlagged = 0;
       
         public SuvreyPostFlaggedJSON()
         {

         }

         public static string JSON(SuvreyPostFlaggedJSON[] readLog)
         {
             DataContractJsonSerializer serializer = new DataContractJsonSerializer(readLog.GetType());
             using (MemoryStream stream = new MemoryStream())
             {
                 serializer.WriteObject(stream, readLog);
                 string result = Encoding.Default.GetString(stream.ToArray());


                 return result;
             }
         }

     }
     public class SurveyPostReadLog
     {
         private int MasterTableID = 151;

        #region
        public int SurveyPostReadID = 0;
         public int SurveyPostID = 0;
         public int ProjectManagerID = 0;
         public int UserSurveyID = 0;
         public int ModeratorID = 0;
         public int ObserverID = 0;
         public string DateRead = "";

         //from seperate table
         public int SurveyQuestionID = 0;
         public int SurveyRoomID = 0;
        #endregion

        #region
        public SurveyPostReadLog() { }
         public SurveyPostReadLog(int surveyPostReadID)
         {
             string localFunction = "SurveyPostReadLog()";
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;

             try
             {
                
                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-information");
                 data.AddParam("@SurveyPostReadID", surveyPostReadID);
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
                 this.SurveyPostReadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPostReadID"));
                 this.SurveyPostID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPostID"));
                 this.ProjectManagerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectManagerID"));
                 this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID"));
                 this.ModeratorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ModeratorID"));
                 this.ObserverID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ObserverID"));
                 this.DateRead = DatabaseConnect.DataRowField(row, "DateRead");

                 //form other tables
                 this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                 this.SurveyRoomID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyRoomID"));

             }
             catch (Exception ex)
             {
                 Log log = new Log("SurveyPostReadLog.LoadRecord", Functions.WebsiteRootLocation());
                 log.AddNote("Error", ex.Message);
                 log.sendEmail = true;
                 log.ErrorLog();
                 
             }
         }
        #endregion

        #region
        public static SurveyPostReadLog[] List(int surveyPostID)
         {
             string localFunction = "SurveyPostReadLog.List()";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {
                
                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list");
                 data.AddParam("@SurveyPostID", surveyPostID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
         public static SurveyPostReadLog[] ListByUserSurvey(int userSurveyID, int surveyQuestionID, int surveyRoomID)
         {
             string localFunction = "SurveyPostReadLog.ListByUserSurvey()";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {

                
                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list-by-usersurvey-surveyquestion");
                 data.AddParam("@UserSurveyID", userSurveyID);
                 data.AddParam("@SurveyQuestionID", surveyQuestionID);
                 data.AddParam("@SurveyRoomID", surveyRoomID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
         public static SurveyPostReadLog[] ListByUserSurvey(int userSurveyID)
         {
             string localFunction = "SurveyPostReadLog.ListByUserSurvey(int)";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {


                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list-by-usersurvey");
                 data.AddParam("@UserSurveyID", userSurveyID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
         public static SurveyPostReadLog[] ListByProjectManager(int projectManagerID, int surveyQuestionID, int surveyRoomID)
         {
             string localFunction = "SurveyPostReadLog.ListByUserSurvey()";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {


                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list-by-project-manager-surveyquestion");
                 data.AddParam("@ProjectManagerID", projectManagerID);
                 data.AddParam("@SurveyQuestionID", surveyQuestionID);
                 data.AddParam("@SurveyRoomID", surveyRoomID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
         public static SurveyPostReadLog[] ListByModerator(int moderatorID, int surveyQuestionID, int surveyRoomID)
         {
             string localFunction = "SurveyPostReadLog.ListByModerator()";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {


                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list-by-moderator-surveyquestion");
                 data.AddParam("@ModeratorID", moderatorID);
                 data.AddParam("@SurveyQuestionID", surveyQuestionID);
                 data.AddParam("@SurveyRoomID", surveyRoomID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
         public static SurveyPostReadLog[] ListByModerator(int moderatorID, int surveyQuestionID, string surveyRoomViewList)
         {
             SurveyPostReadLog[] finalReadLogList = new SurveyPostReadLog[0];

             string[] surveyRoomList = Functions.Split(surveyRoomViewList);

             for (int counter = 0; counter < surveyRoomList.Length; counter++)
             {
                 int surveyRoomID = Functions.cmm_cint(surveyRoomList[counter]);

                 if (surveyRoomID > 0)
                 {
                     SurveyPostReadLog[] currentReadLogList = ListByModerator(moderatorID, surveyQuestionID, surveyRoomID);

                     finalReadLogList = finalReadLogList.Concat(currentReadLogList).ToArray();                    
                 }

             }

             return finalReadLogList;

         }
         public static SurveyPostReadLog[] ListByObserver(int observerID, int surveyQuestionID, int surveyRoomID)
         {
             string localFunction = "SurveyPostReadLog.ListByObserver()";
             int numRows = 0;
             int counter = 0;
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             SurveyPostReadLog[] theList = new SurveyPostReadLog[0];

             try
             {


                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-list-by-observer-surveyquestion");
                 data.AddParam("@ObserverID", observerID);
                 data.AddParam("@SurveyQuestionID", surveyQuestionID);
                 data.AddParam("@SurveyRoomID", surveyRoomID);
                 dt = data.GetData(true, localFunction);
                 numRows = dt.Rows.Count;
                 theList = new SurveyPostReadLog[numRows];
                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new SurveyPostReadLog();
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
        #endregion

        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
         {
             CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyPostReadID, fieldValue, trackChanges);
         }
         public static string Update(int surveyPostReadID, string fieldName, object fieldValue, bool trackChanges = false)
         {
             SurveyPostReadLog surveyPostRead = new SurveyPostReadLog(surveyPostReadID);
             surveyPostRead.Update(fieldName, fieldValue, trackChanges);
             return CMM.JSON.jsonWrite(true, "success");
         }
         public string Add()
         {
             string localFunction = "surveyPostRead.Add()";

             DatabaseConnect data = new DatabaseConnect();

             try
             {
                
                 data.StoredProcedure = "SurveyPost_Process";
                 data.AddParam("@Type", "survey-post-readlog-add");
                 data.AddParam("@SurveyPostID", this.SurveyPostID);
                 data.AddParam("@ObserverID", this.ObserverID);
                 data.AddParam("@ModeratorID", this.ModeratorID);
                 data.AddParam("@ProjectManagerID", this.ProjectManagerID);
                 data.AddParam("@UserSurveyID", this.UserSurveyID);
                 this.SurveyPostReadID = data.NewID(true);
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

             if (this.SurveyPostReadID > 0)
             {
                 
                 return CMM.JSON.jsonWrite(true, this.SurveyPostReadID.ToString());
             }
             else
             {
                 return CMM.JSON.jsonWrite(false, "Couldn't add the post");

             }


         }
        #endregion


        public static string GetNewPostCount_2024(int projectID = 0, int userTypeID = 0, int userID = 0)
        {
            //initialzie some variables
            int arrayCounter = -1;
            int surveyRoomID = 0;
            int sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;

            //initialize some array variables
            SurveyPostReadLog[] completeSurveyPostReadList = new SurveyPostReadLog[0];
            SurveyPostReadLogJSON[] theList = new SurveyPostReadLogJSON[0];
            
            //build the list with the survey questions
            if (projectID == 0)
            {
                projectID = FocusGroupPlatform.GetProjectID_2024();
            }
            Project project = new Project(projectID);

            //if there isn't a userType, then get it
            if (userTypeID == 0)
            {
                userTypeID = CMM.FocusGroupPlatform.GetUserType_2024();
            }

            if (userID == 0)
            {
                userID = FocusGroupPlatform.GetUserID_2024();
            }

            //get list of all the questions
            project.LoadQuestions();
            project.LoadResponseList();

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    #region
                    bool userSessionActive = FocusGroupPlatform.UserSurveySessionValidBool_2024();

                    UserSurvey userSurvey = new UserSurvey();
                    userSurvey = new UserSurvey(userID);

                    surveyRoomID = userSurvey.RoomID;
                    userSurvey.SurveyQuestion = project.SurveyQuestions;
                    theList = new SurveyPostReadLogJSON[project.SurveyQuestions.Length];

                    //get all the survey posts
                    //get list of post for this questions and rooms                    
                    SurveyPost[] completeSurveyPostList = SurveyPost.List(projectID);

                    //get rid of walk through posts
                    completeSurveyPostList = Array.FindAll(completeSurveyPostList, x => x.WalkThroughPost == false);

                    completeSurveyPostReadList = SurveyPostReadLog.ListByUserSurvey(userSurvey.UserSurveyID);

                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {

                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        theList[counter] = new SurveyPostReadLogJSON();
                        theList[counter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                        int newPostCounter = 0;
                        int newPostModeratorOnlyCounter = 0;
                        bool validToEnterThread = true;
                        bool questionAnswered = true;


                        //only if their session is active
                        if (userSessionActive)
                        {
                            if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                            {
                                sessionActiveStatus = FocusGroupPlatform.SessionActive_2024(surveyQuestion);
                            }

                            //only go further if the session is active
                            if ((sessionActiveStatus == FocusGroupPlatform.SESSION_STATUS_ACTIVE) && (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_FG_DAY_SESSION))
                            {
                                if (userSurvey.UserSurveyID > 0)
                                {
                                    string tempQuestionName = "";
                                    validToEnterThread = CMM.FocusGroupPlatform.ValidToEnterQuestion_2024(project, surveyQuestion, userSurvey, ref tempQuestionName);
                                    //dion 
                                    string viewStatus = "";
                                    surveyQuestion.QuestionAnswered(userSurvey, project, 1, ref questionAnswered, false, viewStatus);
                                }

                                //only if they are valid to enter thread do we want to show the bubble
                                if ((validToEnterThread) && (questionAnswered))
                                {
                                    //get list of post for this questions
                                    //now filter

                                    SurveyPost[] surveyPostList = Array.FindAll(completeSurveyPostList, x => x.SurveyQuestionID == surveyQuestion.SurveyQuestionID);
                                    surveyPostList = Array.FindAll(surveyPostList, x => x.SurveyRoomID == surveyRoomID);

                                    //only process if we have at least one post
                                    if (surveyPostList.Length > 0)
                                    {
                                        //now filter
                                        SurveyPostReadLog[] surveyPostReadList = Array.FindAll(completeSurveyPostReadList, x => x.SurveyQuestionID == surveyQuestion.SurveyQuestionID);
                                        surveyPostReadList = Array.FindAll(surveyPostReadList, x => x.SurveyRoomID == surveyRoomID);
                                        for (int surveyPostCounter = 0; surveyPostCounter < surveyPostList.Length; surveyPostCounter++)
                                        {
                                            SurveyPost surveyPost = surveyPostList[surveyPostCounter];
                                            bool checkValue = true;

                                            //if it's not hidden thne check
                                            if ((!surveyPost.HidePost) && (!surveyPost.RemovePost))
                                            {
                                                bool boolPostRead = SurveyPostReadLog.CheckPostRead(surveyPostReadList, surveyPost, 0);

                                                //if they are a particfipant then thee post have to be from another USID
                                                if (FocusGroupPlatform.IsBlogger_2024())
                                                {
                                                    if (surveyPost.UserSurveyID == 0)
                                                    {
                                                        checkValue = false;
                                                    }
                                                }

                                                if (checkValue)
                                                {
                                                    if (!boolPostRead)
                                                    {
                                                        if (surveyPost.ModeratorOnly)
                                                        {
                                                            if (surveyPost.UserSurveyID == userSurvey.UserSurveyID)
                                                            {
                                                                newPostModeratorOnlyCounter++;
                                                            }

                                                        }
                                                        else
                                                        {
                                                            if ((surveyPost.ProjectManagerComment) || (surveyPost.ObserverComment))
                                                            {
                                                                //don't add
                                                            }
                                                            else
                                                            {
                                                                newPostCounter++;
                                                            }


                                                        }


                                                    }
                                                }

                                            }
                                        }
                                    }
                                }
                            }


                        }

                        theList[counter].NumNewPosts = newPostCounter;
                        theList[counter].NumModParticipantPosts = newPostModeratorOnlyCounter;
                        theList[counter].SurveyRoomID = surveyRoomID;


                    }
                    break;
                #endregion
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                    #region
                    string[] surveyRoomListModerator = Functions.Split(Functions.FormData("ViewSurveyRoomID"));
                    theList = new SurveyPostReadLogJSON[project.SurveyQuestions.Length * surveyRoomListModerator.Length];

                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                        for (int roomCounter = 0; roomCounter < surveyRoomListModerator.Length; roomCounter++)
                        {
                            int newPostCounter = 0;
                            int newPostModeratorOnlyCounter = 0;
                            int newPostObserverCounter = 0;
                            int newPostProjectManagerCounter = 0;

                            arrayCounter++;

                            surveyRoomID = Functions.cmm_cint(surveyRoomListModerator[roomCounter]);

                            theList[arrayCounter] = new SurveyPostReadLogJSON();
                            theList[arrayCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                            theList[arrayCounter].SurveyRoomID = surveyRoomID;

                            if (surveyRoomID > 0)
                            {
                                //get list of post for this questions
                                SurveyPost[] surveyPostList = SurveyPost.List(surveyQuestion.SurveyQuestionID, surveyRoomID);
                                surveyPostList = Array.FindAll(surveyPostList, x => x.WalkThroughPost == false);

                                //only process if we have at least one post
                                if (surveyPostList.Length > 0)
                                {
                                    completeSurveyPostReadList = SurveyPostReadLog.ListByModerator(userID, surveyQuestion.SurveyQuestionID, surveyRoomID);

                                    for (int surveyPostCounter = 0; surveyPostCounter < surveyPostList.Length; surveyPostCounter++)
                                    {
                                        SurveyPost surveyPost = surveyPostList[surveyPostCounter];

                                        //if it's not hidden thne check
                                        if ((!surveyPost.HidePost) && (!surveyPost.RemovePost))
                                        {
                                            bool checkPost = true;

                                            //check obvserver
                                            if ((surveyPost.ObserverComment) && (checkPost))
                                            {
                                                checkPost = false;
                                                if (string.IsNullOrEmpty(surveyPost.ObserverCommentRead))
                                                {
                                                    newPostObserverCounter++;
                                                }
                                            }

                                            //check project manager
                                            if ((surveyPost.ProjectManagerComment) && (checkPost))
                                            {
                                                checkPost = false;
                                                if (string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead))
                                                {
                                                    newPostProjectManagerCounter++;
                                                }
                                            }

                                            bool boolPostRead = SurveyPostReadLog.CheckPostRead(completeSurveyPostReadList, surveyPost, 0);


                                            if ((!boolPostRead) && (checkPost))
                                            {
                                                //if only for moderators
                                                if (surveyPost.ModeratorOnly)
                                                {
                                                    checkPost = false;
                                                    newPostModeratorOnlyCounter++;
                                                }

                                                if (checkPost)
                                                {
                                                    newPostCounter++;
                                                }

                                            }
                                        }
                                    }
                                }
                            }

                            theList[arrayCounter].NumModParticipantPosts = newPostModeratorOnlyCounter;
                            theList[arrayCounter].NumNewPosts = newPostCounter;
                            theList[arrayCounter].NumObserverPosts = newPostObserverCounter;
                            theList[arrayCounter].NumProjectManagerPosts = newPostProjectManagerCounter;


                        }

                    }
                    break;
                    #endregion

                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                    #region                   
                    string[] surveyRoomListProjectManager = Functions.Split(Functions.FormData("ViewSurveyRoomID"));
                    theList = new SurveyPostReadLogJSON[project.SurveyQuestions.Length * surveyRoomListProjectManager.Length];

                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        for (int roomCounter = 0; roomCounter < surveyRoomListProjectManager.Length; roomCounter++)
                        {
                            arrayCounter++;
                            theList[arrayCounter] = new SurveyPostReadLogJSON();
                            theList[arrayCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                            int newPostCounter = 0;
                            int newPostProjectManagerCounter = 0;

                            surveyRoomID = Functions.cmm_cint(surveyRoomListProjectManager[roomCounter]);

                            if (surveyRoomID > 0)
                            {
                                //get list of post for this questions
                                SurveyPost[] surveyPostList = SurveyPost.List(surveyQuestion.SurveyQuestionID, surveyRoomID);
                                surveyPostList = Array.FindAll(surveyPostList, x => x.WalkThroughPost == false);

                                //only process if we have at least one post
                                if (surveyPostList.Length > 0)
                                {
                                    completeSurveyPostReadList = SurveyPostReadLog.ListByProjectManager(userID, surveyQuestion.SurveyQuestionID, surveyRoomID);

                                    for (int surveyPostCounter = 0; surveyPostCounter < surveyPostList.Length; surveyPostCounter++)
                                    {
                                        SurveyPost surveyPost = surveyPostList[surveyPostCounter];

                                        //if it's not hidden thne check
                                        if ((!surveyPost.HidePost) && (!surveyPost.RemovePost))
                                        {
                                            bool checkPost = true;

                                            if ((surveyPost.ProjectManagerComment) && (checkPost))
                                            {
                                                checkPost = false;
                                                if (string.IsNullOrEmpty(surveyPost.ProjectManagerCommentRead))
                                                {
                                                    newPostProjectManagerCounter++;
                                                }
                                            }

                                            if (checkPost)
                                            {
                                                bool boolPostRead = SurveyPostReadLog.CheckPostRead(completeSurveyPostReadList, surveyPost, 0);
                                                if (!boolPostRead)
                                                {


                                                    if (checkPost)
                                                    {
                                                        newPostCounter++;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }


                            theList[arrayCounter].SurveyRoomID = surveyRoomID;
                            theList[arrayCounter].NumNewPosts = newPostCounter;
                            theList[arrayCounter].NumProjectManagerPosts = newPostProjectManagerCounter;
                        }

                    }
                    break;
                    #endregion
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    #region
                    string[] surveyRoomListObserver = Functions.Split(Functions.FormData("ViewSurveyRoomID"));
                    theList = new SurveyPostReadLogJSON[project.SurveyQuestions.Length * surveyRoomListObserver.Length];

                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        for (int roomCounter = 0; roomCounter < surveyRoomListObserver.Length; roomCounter++)
                        {
                            arrayCounter++;
                            theList[arrayCounter] = new SurveyPostReadLogJSON();
                            theList[arrayCounter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                            int newPostCounter = 0;
                            int newPostObserverCounter = 0;

                            surveyRoomID = Functions.cmm_cint(surveyRoomListObserver[roomCounter]);
                            if (surveyRoomID > 0)
                            {
                                //get list of post for this questions
                                SurveyPost[] surveyPostList = SurveyPost.List(surveyQuestion.SurveyQuestionID, surveyRoomID);
                                surveyPostList = Array.FindAll(surveyPostList, x => x.WalkThroughPost == false);

                                //only process if we have at least one post
                                if (surveyPostList.Length > 0)
                                {
                                    completeSurveyPostReadList = SurveyPostReadLog.ListByObserver(userID, surveyQuestion.SurveyQuestionID, surveyRoomID);

                                    for (int surveyPostCounter = 0; surveyPostCounter < surveyPostList.Length; surveyPostCounter++)
                                    {
                                        SurveyPost surveyPost = surveyPostList[surveyPostCounter];

                                        //if it's not hidden thne check
                                        if ((!surveyPost.HidePost) && (!surveyPost.RemovePost))
                                        {
                                            bool boolPostRead = SurveyPostReadLog.CheckPostRead(completeSurveyPostReadList, surveyPost, 0);
                                            bool checkPost = true;

                                            if (!boolPostRead)
                                            {
                                                if ((surveyPost.ObserverComment) && (checkPost))
                                                {
                                                    checkPost = false;
                                                    if (string.IsNullOrEmpty(surveyPost.ObserverCommentRead))
                                                    {
                                                        newPostObserverCounter++;
                                                    }
                                                }

                                                newPostCounter++;
                                            }


                                        }
                                    }
                                }
                            }

                            theList[arrayCounter].SurveyRoomID = surveyRoomID;
                            theList[arrayCounter].NumNewPosts = newPostCounter;
                            theList[arrayCounter].NumObserverPosts = newPostObserverCounter;
                        }

                    }
                    break;
                    #endregion
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    //no bubbles
                    break;
            }

            return SurveyPostReadLogJSON.JSON(theList);

        }

        public static string GetObvserverNotReadCount(int projectID)
         {
             //build the list with the survey questions
             Project project = new Project(projectID);
             project.LoadQuestions();
             SurveyPostReadLogJSON[] theList = new SurveyPostReadLogJSON[project.SurveyQuestions.Length];

             for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
             {

                 SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                 theList[counter] = new SurveyPostReadLogJSON();
                 theList[counter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                 theList[counter].NumNewPosts = 0;

             }
             return SurveyPostReadLogJSON.JSON(theList);
         }

        public static bool CheckPostRead_2025(SurveyPostReadLog[] surveyPostReadLogList, SurveyPost surveyPost, int userTypeID, int userID)
        {

            bool postRead = false;

            if (surveyPostReadLogList == null)
            {
                return true;
            }

            /************************************************************************/
            //decide if the post is owned by the user then it's been read
            /************************************************************************/
            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                    #region
                    if ((surveyPost.ProjectManagerID == userID) && (userID > 0))
                    {
                        postRead = true;
                        return postRead;
                    }

                    if (surveyPost.WalkThroughPost)
                    {
                        postRead = true;
                        return postRead;
                    }
                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    #region
                    if ((surveyPost.UserSurveyID == userID) && (userID > 0))
                    {
                        postRead = true;
                        return postRead;
                    }
                    if (surveyPost.WalkThroughPost)
                    {
                        postRead = true;
                        return postRead;
                    }
                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                    #region
                    if ((surveyPost.ModeratorID == userID) && (userID > 0))
                    {
                        postRead = true;
                        return postRead;
                    }
                    if (surveyPost.WalkThroughPost)
                    {
                        postRead = true;
                        return postRead;
                    }
                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    #region
                    if ((surveyPost.ObserverID == userID) && (userID > 0))
                    {
                        postRead = true;
                        return postRead;
                    }
                    if (surveyPost.WalkThroughPost)
                    {
                        postRead = true;
                        return postRead;
                    }
                    #endregion
                    break;
                default:
                    #region
                    postRead = true;
                    return postRead;
                    #endregion
                    break;
            }

            /************************************************************************/
            //otherwise loop throuh and see if we can find it
            /************************************************************************/
            for (int counter = 0; counter < surveyPostReadLogList.Length; counter++)
            {
                SurveyPostReadLog surveyPostReadLog = surveyPostReadLogList[counter];
                if (surveyPostReadLog.SurveyPostID == surveyPost.SurveyPostID)
                {
                    postRead = true;
                    return postRead;
                }
            }

            /************************************************************************/
            //guess we didn't find it, so wasn't read
            /************************************************************************/
            return postRead;
        }

        public static bool CheckPostRead(SurveyPostReadLog[] surveyPostReadLogList, SurveyPost surveyPost, int userTypeID)
         {
             //dion - pass in view status?

             bool postRead = false;

             if (surveyPostReadLogList == null)
             {
                 return true;
             }

             //check the status and if the user reading is the user posting
             //then it's automatically marked as read
            
             if (userTypeID == 0)
             {
                userTypeID = FocusGroupPlatform.GetUserType_2024();
             }

            int userID = FocusGroupPlatform.GetUserID_2024();

            //decide if the post is owned by the user then it's been read
            switch (userTypeID)
             {
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                     if ((surveyPost.ProjectManagerID == userID) && (userID > 0))
                     {
                         postRead = true;
                         return postRead;
                     }

                     if (surveyPost.WalkThroughPost)
                     {
                         postRead = true;
                         return postRead;
                     }
                     break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                     if ((surveyPost.UserSurveyID == userID) && (userID > 0))
                     {
                         postRead = true;
                         return postRead;
                     }
                     if (surveyPost.WalkThroughPost)
                     {
                         postRead = true;
                         return postRead;
                     }
                     break;
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                     if ((surveyPost.ModeratorID == userID) && (userID > 0))
                     {
                         postRead = true;
                         return postRead;
                     }
                     if (surveyPost.WalkThroughPost)
                     {
                         postRead = true;
                         return postRead;
                     }
                     break;
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                     if ((surveyPost.ObserverID == userID) && (userID > 0))
                     {
                         postRead = true;
                         return postRead;
                     }
                     if (surveyPost.WalkThroughPost)
                     {
                         postRead = true;
                         return postRead;
                     }
                     break;
             }
             
             //otherwise loop throuh and see if we can find it
             for (int counter = 0; counter < surveyPostReadLogList.Length; counter++)
             {            
                 SurveyPostReadLog surveyPostReadLog = surveyPostReadLogList[counter];
                 if (surveyPostReadLog.SurveyPostID == surveyPost.SurveyPostID)
                 {
                     return true;
                 }                
             }        
            
             //let's check if it's a walkthrough
            
             return postRead;
         }

        /*****************************************************************/
            /*****************************************************************/
            public static void CleanUp()
        {
            //this will remove read logs for any post older than 2 years
            string localFunction = "surveyPostRead.CleanUp()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyPost_Process";
                data.AddParam("@Type", "survey-post-readlog-cleanup");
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
        /*****************************************************************/
        /*****************************************************************/

        /*****************************************************************/
        /*****************************************************************/
        /*****************************************************************/
    
    }
   
     public class SurveyPostByQuestion
     {

         public int UserSurveyID = 0;
         public int SurveyQuestionID = 0;
         public int NumPosts = 0;        
     }
     public class SurveyPostBySession
     {

          public string SessionName = "";
         public int NumPosts = 0;
         
         
     }

     public class SurveyPostUpload
     {
         /***************************************************************************/
        public static string UploadPathURL(int projectID)
        {
            string uploadPathURL = GlobalSettings.GetValue(73);
            uploadPathURL += "project" + projectID + "/";
            uploadPathURL += "survey-post/";


            return uploadPathURL;
        }
        public static string UploadPath(int projectID)
        {
            string uploadPath = GlobalSettings.GetValue(61);

            //add the project name
            uploadPath += "project" + projectID + "\\";
            Functions.DirectoryCreate(uploadPath);

            //create post folder
            uploadPath += "survey-post\\";
            Functions.DirectoryCreate(uploadPath);

            return uploadPath;

        }
        public static string FullMediaFileURLUploadPath(int projectID, string mediaFileName)
        {
            string urlPath = UploadPathURL(projectID);
            string fullURLFilePath = urlPath + mediaFileName;

            return fullURLFilePath;
        }
        /***************************************************************************/

        /***************************************************************************/
        public static string CleanMediaFileName(int projectID, string mediaFileName)
        {
            string cleanMediaName = "";
            string networkFilePath = UploadPath(projectID);
            string networkFullFilePath = networkFilePath + mediaFileName;

            string fullURLFilePath = FullMediaFileURLUploadPath(projectID, mediaFileName);



            try
            {
                FileInfo fileInfo = new FileInfo(networkFullFilePath);
                string fileExtension = fileInfo.Extension;

                switch (Functions.LowerCase(fileExtension))
                {
                    case ".jpg":
                    case ".png":
                    case "jpg":
                    case "png":
                    case ".gif":
                    case "gif":                       
                        cleanMediaName = "<img src='" + fullURLFilePath + "' class=\"survey-post-media-file img-fluid\" alt=\"Image\">";
                       
                        break;
                    case ".mp3":
                    case "mp3":
                        cleanMediaName = "<audio controls webkit-playsinline=\"true\" playsinline=\"true\" class=\"survey-post-media-file\">" +
                          "<source id=\"mp3_src\" src=\"" + fullURLFilePath + "\" type=\"audio/mpeg\">" +
                              "</audio>";
                        break;
                    case ".mp4":
                    case "mp4":
                        cleanMediaName = "<video controls webkit-playsinline=\"true\" playsinline=\"true\" class=\"survey-post-media-file\">" +
                    "   <source src=\"" + fullURLFilePath + "\" type=\"video/mp4\" >Sorry Your Browser Doesn't Support The Video Tag </source>" +
                    "</video>";

                        break;
                }
            }
            catch
            { }

            return cleanMediaName;

        }
        public static string UploadFile()
        {
            int iUploadedCnt = 0;
            int surveyQuestionID = CMM.Functions.FormDataNumber("SurveyQuestionID");
            int userSurveyID = CMM.Functions.FormDataNumber("UserSurveyID");
            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sUploadPath = UploadPath(surveyQuestion.ProjectID) ;

            //get a list of the files
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            string saveAsFileName = "";

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    string extension = Path.GetExtension(hpf.FileName);

                    bool validExtension = false;

                    switch (Functions.LowerCase(extension))
                    {
                        case ".png":
                        case ".gif":
                        case ".jpeg":
                        case ".jpg":
                        case ".mp3":
                        case ".mp4":
                            validExtension = true;
                            break;
                    }

                    if (validExtension)
                    {
                        //
                        saveAsFileName = userSurveyID + "_" + Functions.DateTimeStamp() + extension;
                        string fullFinalPath = sUploadPath + saveAsFileName;

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullFinalPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullFinalPath);
                            iUploadedCnt++;
                            break;
                        }
                    }
                    else
                    {
                        return "Please only upload files with extension of .png, .jpg, .jpeg, .gif, .mp3, .mp4";
                    }
                }
            }


            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                CMM.SurveyPost addSurveyPost = new CMM.SurveyPost();
                addSurveyPost.SurveyQuestionID = surveyQuestionID;
                addSurveyPost.UserSurveyID = userSurveyID;
                addSurveyPost.MediaFileName = saveAsFileName;
                addSurveyPost.Add();

                return addSurveyPost.SurveyPostID.ToString();
            }
            else
            {
                return "Upload Failed";
            }
        }
    }
}
