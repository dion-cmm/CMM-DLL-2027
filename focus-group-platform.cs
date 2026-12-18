using Amazon.S3.Model.Internal.MarshallTransformations;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using GrapeCity.Documents.DX.Direct2D;
using Microsoft.Graph.Models;
using Newtonsoft.Json.Converters;
using System;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;
namespace CMM
{
    public class FocusGroupPlatform
    {
        public const int CURRENT_VERSION_NUMBER = 1;
        public const int WALKTHROUGH_USERID = 12327316;

        public const int USER_TYPE_BLOGGER = 1;
        public const int USER_TYPE_MODERATOR = 2;
        public const int USER_TYPE_OBSERVER = 3;
        public const int USER_TYPE_PROJECT_MANAGER = 4;
        public const int USER_TYPE_WALKTHROUGH = 5;
        public const int USER_TYPE_WALKTHROUGH_AUDIT = 6;

        public const int SESSION_STATUS_ACTIVE = 1;
        public const int SESSION_STATUS_NOT_ACTIVE = 2;
        public const int SESSION_STATUS_NOT_ACTIVE_ADMIN = 3;


        public static int GetUserType_2024()
        {
            int userTypeID = Functions.FormDataNumber("m_ut");
            if (userTypeID == 0)
            {
                userTypeID = Functions.FormDataNumber("ut");
            }
            return userTypeID;
        }
        public static int GetProjectID_2024()
        {
            int projectID = Functions.FormDataNumber("pid");
            return projectID;
        }
        public static int DecodeUserID(string decodeValue1, string decodeValue2)
        {
            //if both values are the same, then it's bad
            if (decodeValue1 == decodeValue2)
            {
                return 0;
            }

            long userID1 = Hashcode.DecodeValue(decodeValue1);
            long userID2 = Hashcode.DecodeValue(decodeValue2);

            if (userID1 != userID2)
            {
                return 0;
            }

            return Functions.cmm_cint(userID1);
        }
        public static int GetUserID_2024()
        {
            //variable
            int userID = 0;

            //get the user type
            int userType = GetUserType_2024();
            string decodeValue1 = "";
            string decodeValue2 = "";

            //based on userType
            switch (userType)
            {
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    decodeValue1 = Functions.FormData("qqq");
                    decodeValue2 = Functions.FormData("zzz");

                    userID = DecodeUserID(decodeValue1, decodeValue2);
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    decodeValue1 = Functions.FormData("qqq");
                    decodeValue2 = Functions.FormData("zzz");

                    userID = DecodeUserID(decodeValue1, decodeValue2);
                    break;
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    decodeValue1 = Functions.FormData("qqq");
                    decodeValue2 = Functions.FormData("zzz");

                    userID = DecodeUserID(decodeValue1, decodeValue2);
                    break;
                default:
                    decodeValue1 = Functions.FormData("qqq");
                    decodeValue2 = Functions.FormData("zzz");

                    userID = DecodeUserID(decodeValue1, decodeValue2);
                    break;

            }


            //return the id
            return userID;

        }
        public static UserSurvey GetUserSurvey_2024(int userSurveyID = 0)
        {
            //get refrence to userSurvey
            CMM.UserSurvey userSurvey = new UserSurvey();

            //get the user type user type and make user it's a userSurveyID
            int userTypeID = GetUserType_2024();

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    break;
                default:
                    return userSurvey;
            }
            
            //if don't have a UserSurveyID, let's get it
            if (userSurveyID == 0)
            {
                userSurveyID = GetUserID_2024();
            }

            //if we stil don't have it, then return nothign
            if (userSurveyID == 0)
            {
                return userSurvey;
            }

            //otherwise, let's load it
            userSurvey = new UserSurvey(userSurveyID);

            return userSurvey;

        }


        public static string ContactUs_2024(string firstName = "", string emailAddress = "", string emailMessage = "")
        {

            string returnMessage = "";
            bool isTesting = true;
            string referenceID = Functions.FormData("ReferenceID");

            if (string.IsNullOrEmpty(firstName))
            {
                isTesting = false;
                firstName = Functions.FormData("fname");
            }


            if (string.IsNullOrEmpty(emailAddress))
            {
                emailAddress = Functions.FormData("email");
            }

            if (string.IsNullOrEmpty(emailMessage))
            {
                emailMessage = Functions.FormData("message");
            }

            //make sure we have a first name
            if (string.IsNullOrEmpty(firstName))
            {
                returnMessage = "Please enter your name";
                return CMM.JSON.jsonWrite(false, returnMessage);
            }

            //make sure we have an email
            if (string.IsNullOrEmpty(emailAddress))
            {
                returnMessage = "Please enter your email";
                return CMM.JSON.jsonWrite(false, returnMessage);
            }

            //make sure we have a message
            if (string.IsNullOrEmpty(emailMessage))
            {
                returnMessage = "Please enter a message";
                return CMM.JSON.jsonWrite(false, returnMessage);
            }

            Email sendEmail = new Email(CMM.Email.FOCUSGROUP, 0);

            //if we are debuggin....send to me
            if ((Functions.DebugStatus()) || (isTesting))
            {
                sendEmail.To = CMM.Globals.MASTER_EMAIL;
            }
            else
            {
                sendEmail.To = "support@research.fm";
            }

            sendEmail.From = "support@research.fm";
            sendEmail.ReplyTo = emailAddress;
            sendEmail.Subject = "research.fm Focus Group Platform email from: " + emailAddress;

            sendEmail.Message += "<strong>Name:</strong> " + firstName + "<br>";
            sendEmail.Message += "<strong>Email:</strong> " + emailAddress + "<br>";
            sendEmail.Message += "<strong>Message:</strong><br> " + Functions.cmm_text(emailMessage) + "<br><br><br>";
            sendEmail.Message += "<br>";
            sendEmail.Message += "<strong>Reference ID: </strong>" + referenceID + "<br>";
            if (!isTesting)
            {
            //    sendEmail.Message += "************************* User info ********************************* <br>";
              //  sendEmail.Message += "<strong>IP:</strong> " + Functions.ServerVariable("REMOTE_ADDR") + "<br>";
                //sendEmail.Message += "<strong>SurveyID:</strong> " + Functions.cmm_clng(Functions.FormData("sid")) + "<br>";
//                sendEmail.Message += "<strong>User agent:</strong> " + Functions.ServerVariable("HTTP_USER_AGENT") + "<br>";
  //              sendEmail.Message += "<strong>Referer:</strong> " + Functions.ServerVariable("HTTP_REFERER") + "<br>";
    //            sendEmail.Message += "<strong>Query string:</strong> " + Functions.ServerVariable("QUERY_STRING") + "<br>";
      //          sendEmail.Message += "********************************************************************* <br>";
            }
        //    sendEmail.Message += "Mail was sent on " + DateTime.Now.ToLongDateString() + " @ " + DateTime.Now.ToLongTimeString();
            sendEmail.Send();

            if (sendEmail.SendSuccess)
            {
                returnMessage = "Your email was sent.  Thank you!";
                return CMM.JSON.jsonWrite(true, returnMessage);
            }
            else
            {
                returnMessage = "There was a problem sending your email";
                return CMM.JSON.jsonWrite(false, returnMessage);
            }
        }

        public static string ModeratorNotesPrintLink_2024(int projectID, int userID)
        {
            string projectLink = "pid=" + projectID;
            string userTypeLink = "m_ut=" + FocusGroupPlatform.USER_TYPE_MODERATOR;
            string qqqValue = Hashcode.EncodeValue(userID);
            string qqqLink = "qqq=" + qqqValue;
            string zzzValue = Hashcode.EncodeValueSecondValue(userID, qqqValue);
            string zzzLink = "zzz=" + zzzValue;

            string website = Functions.WebsiteBlogResearchFM();

            string pageLink = website + "moderator/note/moderator-note-print.aspx?";
            pageLink += userTypeLink + "&" + projectLink + "&" + qqqLink + "&" + zzzLink;

            return pageLink;
        }
        public static string ModeratorFullTranscriptLink_2024(int projectID, int userID)
        {
            string projectLink = "pid=" + projectID;
            string userTypeLink = "m_ut=" + FocusGroupPlatform.USER_TYPE_MODERATOR;
            string qqqValue = Hashcode.EncodeValue(userID);
            string qqqLink = "qqq=" + qqqValue;
            string zzzValue = Hashcode.EncodeValueSecondValue(userID, qqqValue);
            string zzzLink = "zzz=" + zzzValue;

            string website = Functions.WebsiteBlogResearchFM();

            string pageLink = website + "moderator/note/moderator-transcript-print.aspx?";
            pageLink += userTypeLink + "&" + projectLink + "&" + qqqLink + "&" + zzzLink;

            return pageLink;
        }

        public static string ModeratorUserTagProcessLink_2024(int projectID, int userID)
        {
            string projectLink = "pid=" + projectID;
            string userTypeLink = "m_ut=" + FocusGroupPlatform.USER_TYPE_MODERATOR;
            string qqqValue = Hashcode.EncodeValue(userID);
            string qqqLink = "qqq=" + qqqValue;
            string zzzValue = Hashcode.EncodeValueSecondValue(userID, qqqValue);
            string zzzLink = "zzz=" + zzzValue;

            string website = Functions.WebsiteBlogResearchFM();

            string pageLink = website + "moderator/user-tag/moderator-user-tag-options.aspx?";
            pageLink += userTypeLink + "&" + projectLink + "&" + qqqLink + "&" + zzzLink;

            return pageLink;
        }
        
        public static string IntranetFocusBlogControlPanelLink_2024(int salesOrderID)
        {
            string link = "";

            link = "https://intranet.criticalmassmedia.com/focus-group-platform/focus-group-home.aspx?SalesOrderID=" + salesOrderID;            
            return link;

        }

        public static string IntranetSalesOrderLink_2024(int projectID)
        {
            string link = "";

            link = "https://intranet.criticalmassmedia.com/salesorder/salesorder-home.aspx?ProjectID=" + projectID;
            return link;

        }
        public static string IntranetSurveyBuilderLink_2024(int projectID)
        {
            string link = "";

            link = "https://intranet.criticalmassmedia.com/surveybuilder/surveybuilder-index.aspx?ProjectID=" + projectID;
            return link;

        }

        public static string UserTagsProcess_2024(int salesOrderID, int optionType)
        {
            CMM.SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int modProjectID = salesOrder.GetMODGuideProjectID();
            int numberUpdated = 0;

            switch (optionType)
            {
                case 1: //only the needed ones
                    numberUpdated = CMM.UserSurvey_UserTag.UpdateAllUserTags(modProjectID, false);
                    break;
                case 2: //remove all and then do them again
                    numberUpdated = CMM.UserSurvey_UserTag.UpdateAllUserTags(modProjectID, true);
                    break;
            }

            return JSON.jsonWrite(true, numberUpdated.ToString());
        }
        public static int UserTagsNumberNotTagged_2024(int salesOrderID)
        {
            CMM.SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int modProjectID = salesOrder.GetMODGuideProjectID();
            return UserSurvey_UserTag.GetNumberNotTagged(modProjectID);
        }


        public static void InitializeUserSurveyRecord(int userSurveyID)
        {
            CMM.UserSurvey userSurvey = new UserSurvey(userSurveyID);

            if (string.IsNullOrEmpty(userSurvey.QuestionOrder))
            {
                CMM.Project project = new Project(userSurvey.ProjectID);

                //load question order
                project.LoadQuestions();
                string questionOrder = SurveyQuestion.RotateSurveyQuestions(project, userSurveyID);
                CMM.UserSurvey.Update(userSurveyID, "QuestionOrder", questionOrder);
            }
            

        }

        public static int GetSurveyQuestionToWorkWith_2024(int questionID)
        {
            //if we already have one, then we'll use that one
            if (questionID > 1)
            {
                return questionID;
            }

            //otherwise, we need to figure out somethings
            int surveyQuestionID = 0;

            int projectID = GetProjectID_2024();
            CMM.Project cmmProject = new Project(projectID);
            cmmProject.LoadQuestions();

            int userTypeID = GetUserType_2024();

            int surveyRoomID = GetSurveyRoomViewID_2024();
            
            CMM.SurveyRoom surveyRoom = new SurveyRoom();

            CMM.UserSurvey userSurvey = new UserSurvey();

            CMM.SurveyQuestion[] viewQuestionList = null;

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                    surveyRoom = new SurveyRoom(surveyRoomID);
                    viewQuestionList = CMM.FocusGroupPlatform.GetShowQuestionList_2024(cmmProject, surveyRoom, userSurvey, userTypeID);
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    int userSurveyID = GetUserSurveyID_2024();
                    userSurvey = new UserSurvey(userSurveyID);
                    surveyRoom = new SurveyRoom(userSurvey.RoomID);
                    viewQuestionList = CMM.FocusGroupPlatform.GetShowQuestionList_2024(cmmProject, surveyRoom, userSurvey, userTypeID);
                    break;
            }

            for (int counter = 0; counter < viewQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = viewQuestionList[counter];
                surveyQuestionID = surveyQuestion.SurveyQuestionID;

                switch (surveyQuestion.SurveyQuestionTypeID)
                {
                    case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                        break;
                    default:
                        return surveyQuestionID;
                }
            }
            return surveyQuestionID;
        }
        public static string PostScrollMessagse_2024(int messageID, UserSurvey userSurvey)
        {
            string writeMessage = "";
            int userType = FocusGroupPlatform.GetUserType_2024();

            switch (userType)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    string getMessage = FocusGroupPlatform.WriteMessage_2024(messageID, userSurvey);
                    writeMessage = "<em><strong><u>" + getMessage + "</u></strong></em>";
                    break;
                default:
                    break;
            }

            return writeMessage;

        }
        public static string DontForgetToReadMessagse_2024(int messageID, UserSurvey userSurvey)
        {
            string writeMessage = "";
            int userType = FocusGroupPlatform.GetUserType_2024();

            switch (userType)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    string getMessage = FocusGroupPlatform.WriteMessage_2024(messageID, userSurvey);
                    writeMessage = "<br><em><strong><u>" + getMessage + "</u></strong></em><br>";
                    break;
                default:
                    break;
            }

            return writeMessage;

        }

        public static string ShowQuestion()
        {
            string showQuestion = "";

            int userTypeID = GetUserType_2024();

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    showQuestion = Functions.ShowDisplay(false);
                    break;
            }

            return showQuestion;
        }
        public static bool IsMobile()
        {
            /******************************************************************************/
            /* This will look at the DeviceType form variable to decide if it is or not */
            /******************************************************************************/

            bool isMobile = Functions.FormDataBool("DeviceType"); //1 = mobile, 0 Not

            return isMobile;
        }
        /*****************************************************************************/
        /*   LOGIN OPTIONS */
        /*****************************************************************************/
        #region
        public static string Login(int loginType, string userName, string password)
        {
            //this will be called from the login.aspx/api.aspx page on blog.research.fm
            switch (loginType)
            {
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                    return ModeratorLogin_2024(userName, password);
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    return ObserverLogin_2024(userName, password);
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                    return ProjectManagerLogin_2024(userName, password);
                default:
                    return JSON.jsonWrite(false, "Well Something Isn't right.  Try again!");
            }
        }
        #endregion
        /*****************************************************************************/

        /*****************************************************************************/
        /*   PROJECT MANAGER OPTIONS */
        /*****************************************************************************/
        #region
        public static string ProjectManagerLogin_2024(string email, string password)
        {
            //now let's check their USA login
            string username = "";

            /* make sure they actually fill out the fields */
            if (string.IsNullOrEmpty(email))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your email/network login");
            }
            if (string.IsNullOrEmpty(password))
            {
                return CMM.JSON.jsonWrite(false, "Please enter password");
            }

            //see if we can find the user
            Personnel personnel = new Personnel(email);
            if (personnel.PersonnelID > 0)
            {
                username = Functions.cmm_cstr(personnel.NetworkLogin);
            }
            else
            {
                username = email;
            }

            string returnValue = "";

            //	'make sure the email and password values are cleaned up
            username = Functions.cmm_cstr(username);
            username = Functions.LowerCase(username);
            username = Functions.cmm_replace(username, "usa\\", "");
            password = Functions.cmm_cstr(password);

            /* make sure they actually fill out the fields */
            if (string.IsNullOrEmpty(username))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your USA Login");
            }


            returnValue = CMM.Personnel.LoadByLoginGetID(username, password, true);
            if (Functions.cmm_isNumeric(returnValue))
            {
                int userID = Functions.cmm_cint(returnValue);
                personnel = new Personnel(userID);

                //they have to have Focus Blog Platform
                if (personnel.FocusGroupProjectManager)
                {
                    string returnLink = RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER, userID);
                    return CMM.JSON.jsonWrite(true, returnLink);

                }
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Error PM1: Can't access Project Manager account");
            }

            return CMM.JSON.jsonWrite(false, "Error PM2: Can't access Project Manager account");
        }
        public static string ProjectManagerLoginIntranet(int salesOrderID)
        {
            int currentUserID = Functions.IntranetUserID();
            string projectManagerLink = "You're not the PM for this Focus Blog";

            CMM.SalesOrder cmmSalesOrder = new CMM.SalesOrder(salesOrderID);

            if (cmmSalesOrder.ProjectManagerID == currentUserID)
            {
                int modProjectID = cmmSalesOrder.GetMODGuideProjectID();

                string link = RedirectLoginPage_2024(USER_TYPE_PROJECT_MANAGER, currentUserID, modProjectID);

                projectManagerLink = "<a target='_blank' href='" + link + "' class='pointer'>Project Manager Link</a>";

            }

            return projectManagerLink;
        }

        public static SalesOrder[] ProjectManagerSearchProjects(string searchText)
        {
            string localFunction = "CMM.FocusGroupPlatform.ProjectManagerSearchProjects";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] salesOrderList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-search-project-for-project-manager");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                salesOrderList = new SalesOrder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    salesOrderList[counter] = new SalesOrder();
                    salesOrderList[counter].LoadRecord(row, localFunction);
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

            return salesOrderList;

        }
        #endregion
        /*****************************************************************************/

        /*****************************************************************************/
        /*   OBSERVER OPTIONS */
        /*****************************************************************************/
        #region
        public static Project[] ObserverProjectList_2024(int personnelID, string searchText)
        {
            string localFunction = "FGP.ObserverProjectList_2024()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = new Project[0];

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-project-list-for-observer-2024");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new Project[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Project();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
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
        public static string ObserverLogin_2024(string email, string password)
        {
            string returnValue = "";
            string username = "";

            /* make sure they actually fill out the fields */
            if (string.IsNullOrEmpty(email))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your email");
            }
            if (string.IsNullOrEmpty(password))
            {
                return CMM.JSON.jsonWrite(false, "Please enter password");
            }

            //see if we can find the user
            Personnel personnel = new Personnel(email);
            if (personnel.PersonnelID > 0)
            {
                username = Functions.cmm_cstr(personnel.NetworkLogin);
            }
            else
            {
                username = email;
            }

            //now let's check their USA login
            username = Functions.LowerCase(username);
            username = Functions.cmm_replace(username, "usa\\", "");
            password = Functions.cmm_cstr(password);

            returnValue = CMM.Personnel.LoadByLoginGetID(username, password, true);
            if (Functions.cmm_isNumeric(returnValue))
            {
                int userID = Functions.cmm_cint(returnValue);
                personnel = new Personnel(userID);
                if (personnel.PersonnelID > 0)
                {
                    string returnLink = RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_OBSERVER, personnel.PersonnelID);
                    return CMM.JSON.jsonWrite(true, returnLink);
                }
            }

            //if we didn't find them with their USA login and password
            //then let's try their Portal Password
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            personnel = new CMM.Personnel();

            try
            {
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-login");
                data.AddParam("@UserName", email);
                data.AddParam("@Password", password);
                dt = data.GetData(true, "ObserverLogin");
                foreach (DataRow row in dt.Rows)
                {
                    personnel.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("ObserverLogin", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            if (personnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error O2: Can't find an observer account for you");
            }
            else
            {
                string returnLink = RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_OBSERVER, personnel.PersonnelID);
                return CMM.JSON.jsonWrite(true, returnLink);

            }
        }
        #endregion
        /*****************************************************************************/
        /*****************************************************************************/

        /*****************************************************************************/
        /*   MODERATOR OPTIONS */
        /*****************************************************************************/
        #region
        public static bool IsModerator_2024()
        {
            //get the user type
            int userTypeID = GetUserType_2024();

            if (userTypeID == FocusGroupPlatform.USER_TYPE_MODERATOR)
            {
                return true;
            }

            return false;
        }        
        public static string ModeratorLogin_2024(string email, string password)
        {
            //now let's check their USA login
            string username = "";

            /* make sure they actually fill out the fields */
            if (string.IsNullOrEmpty(email))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your email");
            }
            if (string.IsNullOrEmpty(password))
            {
                return CMM.JSON.jsonWrite(false, "Please enter password");
            }

            //see if we can find the user
            Personnel personnel = new Personnel(email);
            if (personnel.PersonnelID > 0)
            {
                username = Functions.cmm_cstr(personnel.NetworkLogin);
            }
            else
            {
                username = email;
            }

            username = Functions.LowerCase(username);
            username = Functions.cmm_replace(username, "usa\\", "");
            password = Functions.cmm_cstr(password);

            string returnValue = CMM.Personnel.LoadByLoginGetID(username, password, true);
            if (Functions.cmm_isNumeric(returnValue))
            {
                int userID = Functions.cmm_cint(returnValue);
                personnel = new Personnel(userID);
                //they have to have Focus Gropu Platform
                if (personnel.FocusGroupModerator)
                {
                    string returnLink = RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_MODERATOR, personnel.PersonnelID);
                    return CMM.JSON.jsonWrite(true, returnLink);
                }
            }

            //if we didn't find them with their USA login and password
            //then let's try their Portal Password
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            personnel = new CMM.Personnel();
            try
            {
                data.StoredProcedure = "Portal_Process";
                data.AddParam("@Type", "portal-login");
                data.AddParam("@UserName", email);
                data.AddParam("@Password", password);
                dt = data.GetData(true, "ModeratorLogin");
                foreach (DataRow row in dt.Rows)
                {
                    personnel.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("ModeratorLogin", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            if (personnel.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Error M2: Can't find a moderator account for you");
            }
            else
            {
                if (personnel.FocusGroupModerator)

                {
                    string returnLink = RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_MODERATOR, personnel.PersonnelID);
                    return CMM.JSON.jsonWrite(true, returnLink);
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Error M3: Something went wrong ");
                }

            }
        }
        #endregion
        /*****************************************************************************/

        /*****************************************************************************/
        /*   BLOGGER OPTIONS */
        /*****************************************************************************/
        #region
        public static bool IsBlogger_2024()
        {
            //get the user type
            int userTypeID = GetUserType_2024();

            if (userTypeID == FocusGroupPlatform.USER_TYPE_BLOGGER)
            {
                return true;
            }

            return false;
        }
        public static int GetUserSurveyID_2024()
        {
            //get the user type user type and make user it's a userSurveyID
            int userTypeID = GetUserType_2024();
            int userSurveyID = 0;

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    userSurveyID = GetUserID_2024();
                    break;
            }

            return userSurveyID;
        }
        public static string GetShowQuestionList()
        {
            int userTypeID = GetUserType_2024();

            int projectID = GetProjectID_2024();
            CMM.Project project = new Project(projectID, "all");

            CMM.UserSurvey userSurvey = GetUserSurvey_2024();

            CMM.SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);

            //get list of questions to show
            CMM.SurveyQuestion[] viewQuestionList = CMM.FocusGroupPlatform.GetShowQuestionList_2024(project, surveyRoom, userSurvey, userTypeID);

            return CMM.SurveyQuestionJSON.BuildShowRoomLog(viewQuestionList, surveyRoom.SurveyRoomID);
        }
        #endregion
        /*****************************************************************************/

        /*****************************************************************************/
        /*   WALKTHROUGH OPTIONS */
        /*****************************************************************************/
        #region
        public static int CreateWalkThroughUser_2024(int projectID)
        {
            CMM.Project project = new Project(projectID);
            string randomUserID = "rnd_" + Functions.RandomCode(8);
            string randomUserID2 = "rnd_" + Functions.RandomCode(8, 1);
            int surveyRoomID = 0;

            //create the USID
            int userSurveyID = UserSurvey.CreateUserSurveyIDV2(project, Globals.SURVEYPANEL_WALKTHGROUGH, randomUserID, randomUserID2, "", "", "", "", true, 0, 0, 0, 0);

            //get the room list for this sales order
            CMM.SurveyRoom[] surveyRoomList = CMM.SurveyRoom.List(project.SalesOrderID);

            //if we have a room list, get the first one
            if (surveyRoomList.Length > 0)
            {
                CMM.SurveyRoom surveyRoom = surveyRoomList[0];
                surveyRoomID = surveyRoom.SurveyRoomID;

                //now update Room
                CMM.UserSurvey.Update(userSurveyID, "RoomID", surveyRoomID);
            }

            //set the screen name (962 = WalkThrough)
            CMM.UserSurvey.Update(userSurveyID, "ScreenNameID", 962);

            //Setup their user tag
            string userTagData = "WALKTHROUGH";
            UserSurvey_UserTag addUserSurveyTag = new UserSurvey_UserTag();
            addUserSurveyTag.ProjectID = projectID;
            addUserSurveyTag.UserSurveyID = userSurveyID;
            addUserSurveyTag.UserTagValue = Functions.UpperCase(userTagData);
            addUserSurveyTag.Add();

            //do any other initializing
            InitializeUserSurveyRecord(userSurveyID);

            return userSurveyID;
        }
        public static string WalkthroughClearData()
        {
            //dion
            try
            {
                int projectID = GetProjectID_2024();
                if (projectID > 0)
                {
                    //get the current login usersurveyID
                    int walkThroughUserSurveyID = 0;  //LoginUserSurveyID();
                    UserSurvey userSurvey = new UserSurvey(walkThroughUserSurveyID);

                    if ((userSurvey.UserSurveyID > 0) && (userSurvey.WalkThrough))
                    {
                        UserSurvey.RemoveAllData(walkThroughUserSurveyID);
                        UserSurvey.RemoveAllPostData(walkThroughUserSurveyID);
                    }
                }
                return JSON.jsonWrite(true, "All Data and Posts shoudl be  removed");
            }

            catch (Exception ex)
            {
                return JSON.jsonWrite(false, ex.Message);
            }

        }
      
        public static void WalkThroughSetSurveyRoomID_2024(int userSurveyID, int roomID)
        {
            CMM.UserSurvey userSurvey = new UserSurvey(userSurveyID);
            userSurvey.Update("RoomID", roomID);
        }
        public static void WalkThroughSetLanguage_2024(int userSurveyID, int language)
        {
            CMM.UserSurvey userSurvey = new UserSurvey(userSurveyID);
            userSurvey.Update("SurveyLanguage", language);
        }

        public static bool WalkThroughShowMessageID()
        {
            bool showMessage = Functions.FormDataBool("wt_message_id");
            return showMessage;
        }
        #endregion
        /*****************************************************************************/

        public static void SetViewingOptions_2024()
        {
            int userTypeID = GetUserType_2024();

            switch (userTypeID)
            {
                case USER_TYPE_MODERATOR:
                case USER_TYPE_PROJECT_MANAGER:
                    //save the information to the user record
                    int userID = CMM.FocusGroupPlatform.GetUserID_2024();
                    CMM.Personnel personnel = new CMM.Personnel(userID);
                    personnel.Update("ModeratorSettingShowUserTags", CMM.Functions.FormDataBool("ShowTagNames"));
                    personnel.Update("ModeratorSettingShowRoomColors", CMM.Functions.FormDataBool("ShowByRoomColor"));
                    personnel.Update("ModeratorSettingShowUserRoomNames", CMM.Functions.FormDataBool("ShowUserRoomNames"));
                    personnel.Update("ModeratorFreezeLeftColumn", CMM.Functions.FormDataBool("ModeratorFreezeLeftColumn"));
                    break;
            }

            return;
        }
        public static bool ViewingOptionExists_2024(string viewingOptionList, string findViewingOption)
        {
            string[] viewOptionArray = Functions.Split(viewingOptionList);
            bool viewingOptionExists = false;

            for (int counter = 0; counter < viewOptionArray.Length; counter++)
            {
                string viewingOption = Functions.cmm_cstr(viewOptionArray[counter]);

                if (!string.IsNullOrEmpty(viewingOption))
                {
                    if (viewingOption == findViewingOption)
                    {
                        viewingOptionExists = true;
                    }
                }
            }

            return viewingOptionExists;
        }


        public static int HowToViewRoomType_2024()
        {
            int userTypeID = GetUserType_2024();
            int howToViewRoomType = 1; //standard

            if (userTypeID == FocusGroupPlatform.USER_TYPE_MODERATOR)
            {
                howToViewRoomType = Functions.FormDataNumber("htvr");
                if (howToViewRoomType == 0)
                {
                    howToViewRoomType = 2;
                }
            }
            return howToViewRoomType;
        }
        public static CMM.SurveyRoom[] GetSurveyRoomViewList_2024(int testUserID = 0)
        {
            string surveyRoomViewList = "";
            string[] arraySurveyRoomList = null;

            int userTypeID = GetUserType_2024();
            int userID = GetUserID_2024();
            int projectID = GetProjectID_2024();
            CMM.Project project = new Project(projectID);
            CMM.SurveyRoom[] surveyRoomList = CMM.SurveyRoom.List(project.SalesOrderID);

            //based on the user type
            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    surveyRoomViewList = Functions.FormData("ViewSurveyRoomID");
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    UserSurvey userSurvey = new UserSurvey(userID);
                    surveyRoomViewList = userSurvey.RoomID.ToString();
                    break;
            }

            //
            arraySurveyRoomList = Functions.Split(surveyRoomViewList);

            for (int counter = 0; counter < surveyRoomList.Length; counter++)
            {
                CMM.SurveyRoom surveyRoom = surveyRoomList[counter];
                surveyRoom.ShowRoom = false;

                for (int counter2 = 0; counter2 < arraySurveyRoomList.Length; counter2++)
                {
                    int roomID = Functions.cmm_cint(arraySurveyRoomList[counter2]);

                    if (surveyRoom.SurveyRoomID==roomID)
                    {
                        surveyRoom.ShowRoom = true;
                    }
                }
            }

            surveyRoomList = Array.FindAll(surveyRoomList, x => x.ShowRoom);

            return surveyRoomList;
        }
        public static int GetSurveyRoomViewID_2024(int testUserID = 0)
        {
            string surveyRoomViewList = "";
            string[] arraySurveyRoomList = null;

            int userTypeID = GetUserType_2024();
            int userID = GetUserID_2024();
            int viewRoomID = 0;

            //based on the user type
            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    surveyRoomViewList = Functions.FormData("ViewSurveyRoomID");
                    arraySurveyRoomList = Functions.Split(surveyRoomViewList);

                    if (arraySurveyRoomList.Length > 0)
                    {
                        viewRoomID = Functions.cmm_cint(arraySurveyRoomList[0]);
                    }
                    break;
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    UserSurvey userSurvey = new UserSurvey(userID);
                    viewRoomID = userSurvey.RoomID;
                    break;
            }

            return viewRoomID;
        }
        public static SurveyRoom[] GetSurveyRoomList_2024(int salesOrderID)
        {
            /* This will provide the rooms available for the users based on their form
             * value of 
             */

            //get the users room view settings
            //dion_delete  string userRoomList = GetSurveyRoomViewID_2024();

            //dion_temp
            //userRoomList = "1900,1901";
            string[] arrayUserRoomList = Functions.Split(Functions.FormData("ViewSurveyRoomID"));

            //get list of all rooms for the project
            SurveyRoom[] surveyRoomList = CMM.SurveyRoom.List(salesOrderID);

            //loop through all the rooms and then users views and mark the proper rooms as "ShowRoom"
            for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
            {
                SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                surveyRoom.ShowRoom = false;

                for (int userCounter = 0; userCounter < arrayUserRoomList.Length; userCounter++)
                {
                    int roomID = Functions.cmm_cint(arrayUserRoomList[userCounter]);
                    if (roomID == surveyRoom.SurveyRoomID)
                    {
                        surveyRoom.ShowRoom = true;
                        break;
                    }
                }
            }

            //filter out the good rooms
            surveyRoomList = Array.FindAll(surveyRoomList, x => x.ShowRoom);

            //return the valid rooms
            return surveyRoomList;
        }
        public static string ViewUserDataPage(int userSurveyID)
        {
            string userLink = "";
            int websiteID = CMM.Functions.GetWebsiteID();
            bool devSite = CMM.Functions.DebugStatus();

            //build the user link with the user type first
            if (websiteID == AdminWebsite.WEBSITE_FGP)
            {
                userLink = Functions.WebsiteRootLocation();
            }
            else
            {
                //dion
                if (devSite)
                {
                    userLink = "https://dev-blog.research.fm/";
                }
                else
                {
                    userLink = "https://blog.research.fm/";
                }
            }

            string qqqValue = Hashcode.EncodeValue(userSurveyID);
            string zzzValue = Hashcode.EncodeValueSecondValue(userSurveyID, qqqValue);

            userLink += "wt/wt-user-data.aspx?qqq=" + qqqValue + "&zzz=" + zzzValue;

            //redirect
            return userLink;
        }
        public static string RedirectLoginPage_2024(int userType, int userID, int projectID = 0)
        {
            string userLink = "";
            string qqqValue = "";
            string zzzValue = "";
            int websiteID = CMM.Functions.GetWebsiteID();
            bool devSite = CMM.Functions.DebugStatus();

            //build the user link with the user type first
            if (websiteID == AdminWebsite.WEBSITE_FGP)
            {
                userLink = Functions.WebsiteRootLocation();
            }
            else
            {
                //dion
                if (devSite)
                {
                    userLink = "https://dev-blog.research.fm/";
                }
                else
                {
                    userLink = "https://blog.research.fm/";
                }
            }
            
            //if we have a userID, then we want to encode the values
            #region
            if (userID > 0)
            {
                qqqValue = Hashcode.EncodeValue(userID);
                zzzValue = Hashcode.EncodeValueSecondValue(userID, qqqValue);
            }
            #endregion

            switch (userType)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER: //user
                    userLink += "user/user-index.aspx?ut=" + userType;
                    userLink += "&qqq=" + qqqValue + "&zzz=" + zzzValue;
                    break;
                case FocusGroupPlatform.USER_TYPE_MODERATOR: //Mod
                    userLink += "moderator/moderator-index.aspx?ut=" + userType;
                    userLink += "&qqq=" + qqqValue + "&zzz=" + zzzValue;
                    break;
                case FocusGroupPlatform.USER_TYPE_OBSERVER: //observer
                    userLink += "observer/observer-index.aspx?ut=" + userType;
                    userLink += "&qqq=" + qqqValue + "&zzz=" + zzzValue;
                    break;
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER: //pm
                    userLink += "pm/pm-index.aspx?ut=" + userType;
                    userLink += "&qqq=" + qqqValue + "&zzz=" + zzzValue;
                    break;
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH: //walkthrough
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    userLink += "wt/wt-index.aspx?ut=" + userType;
                    userLink += "&qqq=" + qqqValue + "&zzz=" + zzzValue;
                    break;
                default: //bad
                    break;
            }

            if (projectID > 0)
            {
                userLink += "&pid=" + projectID;
            }

            //redirect
            return userLink;
        }
        public static string RedirectLoginPage_TinyUrl(string shortCode)
        {
            string userLink = "";
            int websiteID = CMM.Functions.GetWebsiteID();
            bool devSite = CMM.Functions.DebugStatus();

            //build the user link with the user type first
            if (websiteID == AdminWebsite.WEBSITE_FGP)
            {
                userLink = Functions.WebsiteRootLocation();
            }
            else
            {
                //dion
                if (devSite)
                {
                    userLink = "https://dev-blog.research.fm/";
                }
                else
                {
                    userLink = "https://blog.research.fm/";
                }
            }

            userLink += "?tu=" + shortCode;


            //redirect
            return userLink;
        }
        public static int GetLanguage_2024()
        {
            int surveyLanguage = CMM.Functions.FormDataNumber("lang");

            if (surveyLanguage == 0)
            {
                surveyLanguage = 1;
            }
            return surveyLanguage;
        }
        public static string GetSurveyRoomListVariable(int salesOrderID, int moderatorID = 0)
        {
            string surveyRoomList = "";
            CMM.SurveyRoom[] roomList = null;

            if (moderatorID == 0)
            {
                roomList = CMM.SurveyRoom.List(salesOrderID);
            }
            else
            {
                roomList = CMM.SurveyRoom.List(salesOrderID, moderatorID);
            }

            for (int counter = 0; counter < roomList.Length; counter++)
            {
                CMM.SurveyRoom surveyRoom = roomList[counter];

                if (!string.IsNullOrEmpty(surveyRoomList))
                {
                    surveyRoomList += ",";
                }

                surveyRoomList += surveyRoom.SurveyRoomID.ToString();
            }

            return surveyRoomList;
        }

        /****************************************************************************************************************/
        /****************************************************************************************************************/
        public static SurveyQuestion[] GetShowQuestionList_2024(CMM.Project project, CMM.SurveyRoom surveyRoom, CMM.UserSurvey userSurvey, int userTypeID)
        {
            CMM.SurveyQuestion[] surveyQuestionList = null;

            //if it'a user or a walkthrough, get the rotated order
            if (userSurvey.UserSurveyID > 0)
            {
                if (string.IsNullOrEmpty(userSurvey.QuestionOrder))
                {
                    project.LoadQuestions();
                    string questionOrder = SurveyQuestion.RotateSurveyQuestions(project, userSurvey.UserSurveyID);
                    userSurvey.Update("QuestionOrder", questionOrder);
                    userSurvey.QuestionOrder = questionOrder;
                }

                userSurvey.LoadSurveyQuestions(project);
                surveyQuestionList = userSurvey.SurveyQuestion;
            }
            else
            {
                //get a filitered list to work with
                surveyQuestionList = Array.FindAll(project.SurveyQuestions, x => x.SurveyQuestionID > 0);
            }

            int sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;
            int lastSessionActive = FocusGroupPlatform.SESSION_STATUS_ACTIVE;

            for (int questionCounter = 0; questionCounter < surveyQuestionList.Length; questionCounter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[questionCounter];
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                switch (surveyQuestion.SurveyQuestionTypeID)
                {
                    case CMM.Globals.QUESTIONTYPE_ROTATE:
                    case CMM.Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                    case CMM.Globals.QUESTIONTYPE_GROUP:
                        #region
                        surveyQuestion.ValidRecord = false;
                        #endregion
                        break;
                    case CMM.Globals.QUESTIONTYPE_FG_DAY_SESSION:
                        #region
                        surveyQuestion.ValidRecord = true;

                        //let's see if it's active, if last seession isn't active, then this session isn't active
                        if (lastSessionActive == FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE)
                        {
                            sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;
                        }
                        else
                        {
                            sessionActiveStatus = GetSessionStatus_2024(surveyQuestion, userSurvey, userTypeID);
                        }
                        lastSessionActive = sessionActiveStatus;
                        surveyQuestion.SessionActiveStatus = sessionActiveStatus;
                        #endregion
                        break;
                    default:
                        surveyQuestion.SessionActiveStatus = sessionActiveStatus;
                        surveyQuestion.ValidRecord = GetShowQuestionListIsValid_2024(project, surveyQuestion, sessionActiveStatus, surveyRoom);
                        break;
                }                               
            }

            //filter out the valid questions
            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord);

           
            //return the survey question list
            return surveyQuestionList;
        }
        public static bool GetShowQuestionListIsValid_2024(CMM.Project project, CMM.SurveyQuestion surveyQuestion, int sessionActiveStatus, CMM.SurveyRoom surveyRoom)
        {


            //if the session is active, we don't want to show the questions
            if (sessionActiveStatus == FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE)
            {
                return false;
            }


            return true;
        }
        /****************************************************************************************************************/
        /****************************************************************************************************************/

        /****************************************************************************************************************/
        public static int GetSessionStatus_2024(SurveyQuestion surveyQuestion, UserSurvey userSurvey, int userType)
        {
            //by default the session is active
            int sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_ACTIVE;

            string startDateTime = surveyQuestion.SessionStartDateTime;
            string endDateTime = surveyQuestion.SessionEndDateTime;

            bool timeValid = Functions.TimeNowValidBetweenTwoDates(startDateTime, endDateTime);

            //only check for particpants
            switch (userType)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                                   
                    #region

                    if (!timeValid)
                    {
                        return FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;
                    }
                    //well the session has to be active to evne check more details
                    if (timeValid)
                    {
                        //if we have a Day Session Variables, then we need to check if the user is ready for this session
                        if (surveyQuestion.FocusGroupSessionByRecruitDate)
                        {
                            //get the startDate
                            string blogStartDate = CMM.Functions.cmm_date(SessionStartDate(userSurvey.ProjectID));

                            //get session start date
                            string sessionStartDate = CMM.Functions.cmm_date(startDateTime);

                            //get the user RecruitDate
                            string userRecruitDate = CMM.Functions.cmm_date(userSurvey.DateStarted);

                            //check the number of days between the blog start and the user recruited
                            int dayDiff = CMM.Functions.cmm_dateDiff(userRecruitDate, blogStartDate, "d");
                            if (dayDiff <= 0)
                            {
                                //if they were recruited the day of or the days before the blog started then they are good to go, so far
                                //so just set to 0
                                dayDiff = 0;
                            }

                            //to compute the day the user can start the session, we add the dayDiff (days different from blog start to recruit)
                            //to the session date
                            string userSessionStartDate = Functions.DateAdd(sessionStartDate, "d", dayDiff);

                            //now let's see how many days we are off between the user session start date, and the session startdate
                            //ex.  if sessionStartDate = "4/10/18" and userSessionSTartDate = "4/11/18"                    
                            //if we get a postivie number then they can't start yet
                            dayDiff = CMM.Functions.cmm_dateDiff(userSessionStartDate, Functions.Today(), "d");
                            if (dayDiff > 0)
                            {
                                return FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;
                            }

                            //otherwise, we are good here, so then we will continue to check if necessary
                        }

                        //if the session is active, let's make sure they've answered/posted to  the question 
                        if (surveyQuestion.FocusGroupOpenSessionSurveyQuestionID > 0)
                        {


                            int dataID = userSurvey.GetDataID(surveyQuestion.FocusGroupOpenSessionSurveyQuestionID);
                            if (dataID > 0)
                            {
                                return FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                            }
                            //let's check fi there are post
                            SurveyPost[] surveyPost = SurveyPost.ListByUserSurveySurveyQuestion(userSurvey.UserSurveyID, surveyQuestion.FocusGroupOpenSessionSurveyQuestionID);
                            if (surveyPost.Length > 0)
                            {
                                return FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                            }

                            return FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;

                        }

                    }

                    #endregion
                    break;
                case FocusGroupPlatform.USER_TYPE_OBSERVER:
                    #region
                    sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                    #endregion
                        break;
                case FocusGroupPlatform.USER_TYPE_MODERATOR:
                case FocusGroupPlatform.USER_TYPE_PROJECT_MANAGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                    #region
                    if (timeValid)
                    {
                        sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                    }
                    else
                    {
                        sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE_ADMIN;
                    }
                    #endregion
                    break;
            }

            
            return sessionActiveStatus;

        }
        /****************************************************************************************************************/

        /****************************************************************************************************************/
        public static string QuestionName_2024(SurveyQuestion surveyQuestion, UserSurvey userSurvey, Project project)
        {
            //so based on the question name and the view status
            //return what will be shown
            string questionName = "";

            int userTypeID = FocusGroupPlatform.GetUserType_2024();

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    questionName = surveyQuestion.QuestionLabelUsers;
                    if (string.IsNullOrEmpty(questionName))
                    {
                        questionName = surveyQuestion.StoreQuestion;
                    }
                    questionName = ResearchFM.UpdateCustomParams(questionName, surveyQuestion, userSurvey, project);

                    break;
                default:
                    questionName = surveyQuestion.StoreQuestion;
                    questionName = ResearchFM.UpdateCustomParams(questionName, surveyQuestion, userSurvey, project);
                    break;


            }
           

            questionName = Functions.cmm_replace(questionName, "_", " ", true);
            return questionName;
        }
      
        /****************************************************************************************************************/

        /****************************************************************************************************************/
        /*   VERIFY USAGE */
        /* DION */
        /****************************************************************************************************************/

        /*****************************************************************************/
        /*   SCREEN NAME */
        /*****************************************************************************/
        #region
        public static bool DuplicateScreenName(int screenNameID, int projectID, int userSurveyID)
        {
            //get list of users for the project
            UserSurvey[] userSurveyList = ListOfUsersForScreenNameValidation(projectID);

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];

                //we only want to check users that aren't the user we are looking at
                if (userSurvey.UserSurveyID != userSurveyID)
                {
                    //only look if they have a screen name
                    if ((userSurvey.ScreenNameID > 0) && (screenNameID > 0))
                    {
                        //we found one that matches, so it's a duplicate
                        if (userSurvey.ScreenNameID == screenNameID)
                        {
                            return true;
                        }

                    }
                }
            }

            return false;
        }

        public static string UpdateScreenName(UserSurvey userSurvey)
        {

            if (userSurvey.ScreenNameID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select an Screen Name");
            }

            //check if it's a duplicate screen name
            if (DuplicateScreenName(userSurvey.ScreenNameID, userSurvey.ProjectID, userSurvey.UserID))
            {
                return CMM.JSON.jsonWrite(false, "Sorry that name was just taken by someone else");
            }

            userSurvey.Update("ScreenNameID", userSurvey.ScreenNameID);

            return CMM.JSON.jsonWrite(true, "success");

        }
        #endregion
        /*****************************************************************************/

        /****************************************************************************/
        /* Validation Process */
        // Dion Check
        /****************************************************************************/
        #region
       
     

        public static string ValidationLink_2024(int userSurveyID, bool includeHref = true, UserSurvey userSurvey = null)
        {
            string link = "";
            if (userSurvey == null)
            {
                userSurvey = new UserSurvey(userSurveyID);
            }


            //let's see if we have a tiny url
            //it will first check to see if we have one, if not, it will create it and return it
            TinyURL tinyURL = TinyURL.CreateTinyURL(userSurveyID, true);

            //now build the link
            link = tinyURL.BuildLink();

            return link;

        }


        #endregion

        public static string SurveyPanelLinks(int projectID, string surveyPanelList, int userType)
        {
            //djr 4.20.18 this will create a list of links for survey panel companies

            //get list of the UserSurveys
            CMM.UserSurvey[] userSurveyList = CMM.FocusGroupPlatform.ListOfUserSurveys(projectID);

            //sort by Survey Panel ID
            Array.Sort(userSurveyList, delegate (UserSurvey x, UserSurvey y) { return x.SurveyPanelID.CompareTo(y.SurveyPanelID); });

            string[] surveyPanelArray = Functions.Split(surveyPanelList);
            string returnText = "";

            //loop through each survey panel
            for (int surveyPanelCounter = 0; surveyPanelCounter < surveyPanelArray.Length; surveyPanelCounter++)
            {
                int surveyPanelID = Functions.cmm_cint(surveyPanelArray[surveyPanelCounter]);
                if (surveyPanelID > 0)
                {
                    SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
                    returnText += "Survey Panel: " + surveyPanel.SurveyPanelName + "<br>";
                    returnText += "-------------------------------------------------" + "<br>";

                    //now filter out the records for that survey panel
                    UserSurvey[] userSurveyPanelList = Array.FindAll(userSurveyList, x => x.SurveyPanelID == surveyPanelID);

                    //now loop through all the filter records
                    for(int userSurveyCounter = 0; userSurveyCounter < userSurveyPanelList.Length; userSurveyCounter++)
                    {
                        bool showRecord = false;
                        ///get the record to work with
                        UserSurvey userSurvey = userSurveyPanelList[userSurveyCounter];

                        //based on the user type, see if we want to list the record
                        switch (userType)
                        {
                            case 1: //all
                                showRecord = true;
                                break;
                            case 2: //Not-Validated
                                //if they haven't validated, then show the record
                                if (string.IsNullOrEmpty(CMM.Functions.cmm_date(userSurvey.ValidationDate)))
                                {
                                    showRecord = true;
                                }
                                break;
                        }

                        //if we want to show the record
                        if (showRecord)
                        {
                         //   User user = new User(userSurvey.UserID);
                            string validationLink = ValidationLink_2024(0, false, userSurvey);

                            //write the informaiton
                            returnText += userSurvey.UserSurveyID + " | " + userSurvey.SurveyPanelUserID + " | " + validationLink + "<br>";

                           
                        }

                    }


                    //when done, put some line breaks
                    returnText += "-------------------------------------------------<br><br><br>";
                }
            }

            //return the result
            return returnText;

        }
        public static string ResetCompletes(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();           
            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-project-reset-completes");
                data.AddParam("@ProjectID", projectID);
                data.Execute(true);               
            }           
            finally
            {
                data.Dispose();
            }

            return JSON.jsonWrite(true, "success");

        }
        public static int FocusGroupSessionTimeOut()
        {
            GlobalSettings timeOut = new GlobalSettings(84);
            return CMM.Functions.cmm_cint(timeOut.GlobalSettingValue);
        }
        public static bool FocusGroupRunPostCountTrackerFile()
        {
            GlobalSettings postCount = new GlobalSettings(85);
            return CMM.Functions.cmm_cbool(postCount.GlobalSettingValue);
        }
        public static void ComputeUserPostsPerSession(SalesOrder salesOrder, Project project, UserSurvey[] modUserSurveyList, FocusGroupSessions[] sessionList, SurveyPost[] surveyPostList)
        {
            //this will loop through all the records and compute the values for each user
            for (int userCounter = 0; userCounter < modUserSurveyList.Length; userCounter++)
            {
                UserSurvey userSurvey = modUserSurveyList[userCounter];
                userSurvey = FocusGroupSessions.InitializeUserSurveySession(userSurvey, sessionList);
            }

            for (int userCounter = 0; userCounter < modUserSurveyList.Length; userCounter++)
            {
                UserSurvey userSurvey = modUserSurveyList[userCounter];
                FocusGroupPlatform.ComputeUserPostsPerSession(salesOrder, project, userSurvey, sessionList, surveyPostList);
            }
        }
        public static void ComputeUserPostsPerSession(SalesOrder salesOrder, Project project, UserSurvey userSurvey, FocusGroupSessions[] sessionList, SurveyPost[] surveyPostList)
        {
            //make sure it's been set
           
            SurveyPost[] userSurveyPostList = Array.FindAll(surveyPostList, x => x.UserSurveyID == userSurvey.UserSurveyID);

            userSurvey.TotalPosts = userSurveyPostList.Length;
            for (int counter = 0; counter < userSurveyPostList.Length; counter++)
            {
                SurveyPost surveyPost = userSurveyPostList[counter];
                userSurvey.LastPost = surveyPost.DateAdded;

                bool markSurveyPost = true;

                if ((surveyPost.HidePost) || (surveyPost.RemovePost))
                {
                    markSurveyPost = false;
                }

                if (surveyPost.ModeratorOnly)
                {
                    markSurveyPost = false;
                }

                if (markSurveyPost)
                {
                    for (int sessionCounter = 0; sessionCounter < userSurvey.FocusGroupSession.Length; sessionCounter++)
                    {                       
                        FocusGroupSessions session = userSurvey.FocusGroupSession[sessionCounter];
                        for (int questionCounter = 0; questionCounter < session.SurveyQuestionList.Length; questionCounter++)
                        {
                            SurveyQuestion surveyQuestion = session.SurveyQuestionList[questionCounter];
                            if (surveyQuestion.SurveyQuestionID == surveyPost.SurveyQuestionID)
                            {
                                session.SessionPostedAnswer = true;
                                surveyQuestion.NumPosts++;
                                session.NumPosts++;                                
                                break;
                            }
                        }

                    }
                }
            }

            //now goto last question
            for (int sessionCounter = 0; sessionCounter < userSurvey.FocusGroupSession.Length; sessionCounter++)
            {
                FocusGroupSessions session = userSurvey.FocusGroupSession[sessionCounter];

                SurveyQuestion completedSurveyQuestion = new SurveyQuestion();
                for (int questionCounter = 0; questionCounter < session.SurveyQuestionList.Length; questionCounter++ )
                {
                    SurveyQuestion surveyQuestion = session.SurveyQuestionList[questionCounter];
                    if (surveyQuestion.FocusGroupCompletedSession)
                    {
                        completedSurveyQuestion = surveyQuestion;
                        break;
                    }
                }
              
                int dataID = 0;
                if (completedSurveyQuestion.NumPosts == 0 )
                {
                    dataID = userSurvey.GetDataID(completedSurveyQuestion.SurveyQuestionID);
                }
                //so we want to look at the next to last question
                //they would have to make a post to that question
                if ((completedSurveyQuestion.NumPosts > 0) || (dataID > 0))
                {
                    session.SessionPostedAnswer = true;
                    session.CompletedSession = true;                                        
                }                           
            }

            for (int sessionCounter = 0; sessionCounter < userSurvey.FocusGroupSession.Length; sessionCounter++)
            {              
                FocusGroupSessions session = userSurvey.FocusGroupSession[sessionCounter];
                if (session.SessionPostedAnswer)
                {
                    userSurvey.TotalSessionsPosted++;
                }

                if (session.CompletedSession)
                {
                    userSurvey.TotalSessionsCompleted++;
                }


                if (salesOrder.FocusGroupSessionsForComplete <= userSurvey.TotalSessionsCompleted)
                {
                    if (string.IsNullOrEmpty(userSurvey.FinalStatus))
                    {
                        userSurvey.SetFinalStatus(project, "COM");
                        userSurvey.FinalStatus = "COM";
                        userSurvey.FinalStatusDate = DateTime.Now.ToString();

                        //check to see if the Qualifer is marked completed
                        //djr 4.4.2020
                        CMM.UserSurvey qualiferUserSurvey = new UserSurvey(userSurvey.QualifierUserSurveyID);
                        if (string.IsNullOrEmpty(qualiferUserSurvey.FinalStatus))
                        {
                            qualiferUserSurvey.SetFinalStatus(project, "COM");
                        }
                    }
                }



            }
            return;
        }
        public static string SessionRoomMessage(Project project, SurveyQuestion surveyQuestion, UserSurvey userSurvey, string questionToAnswer)
        {
            string returnMessage = "";
            string timeNow = DateTime.Now.ToString();

            int sessionActiveStatus = CMM.FocusGroupPlatform.SessionActive_2024(surveyQuestion);

            if (sessionActiveStatus == FocusGroupPlatform.SESSION_STATUS_ACTIVE)
            {
                string clickMessageDesktop = CMM.FocusGroupPlatform.WriteMessage_2024(33, userSurvey); // "Click a topic on the left";
                string clickMessageMobile = CMM.FocusGroupPlatform.WriteMessage_2024(63, userSurvey); // "Click a topic above";
                returnMessage = "<span class=\"d-none d-xl-block\">" + clickMessageDesktop + "</span>" +
                                    "<span class=\"d-block d-xl-none pointer\" onClick=\"gotoTopics()\">" + clickMessageMobile + "</span>";

                return returnMessage;
            }

            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            int marketID = 0;
            //find out what market
            if (salesOrder.MultiMarketProject)
            {
                marketID = userSurvey.SurveyUserMarketID;
            }
            else
            {
                Station station = new Station(salesOrder.StationID);
                marketID = station.MarketID;
            }

            Market market = new Market(marketID);
            //if value is negative then starttime is before Current Time (so valid)
            double validStartTime = Functions.cmm_validTime(surveyQuestion.SessionStartDateTime, timeNow);
            if (validStartTime > 0)
            {
                TimeZone timeZone = new TimeZone(surveyQuestion.SessionTimeZone);

                string sessionTime = Functions.TimeAdjustment(surveyQuestion.SessionStartDateTime, timeZone);
                returnMessage = "This session begins<br><br>" + CMM.Functions.cmm_cstr(surveyQuestion.SessionStartDateTime) + " " + timeZone.TimeZoneName + " Time";
                return returnMessage;
            }

            //if value is negative then CurrentTiem is before endTime (so valid)
            double validEndTime = Functions.cmm_validTime(timeNow, surveyQuestion.SessionEndDateTime);
            if (validEndTime > 0)
            {
                returnMessage = "This session is closed";
                return returnMessage;
            }

            returnMessage = FocusGroupPlatform.WriteMessage_2024(43, userSurvey);
            returnMessage = Functions.cmm_replace(returnMessage, "[QUESTION]", questionToAnswer);            
            return returnMessage;
        }
        public static string ReferenceNumber(int userSurveyID, UserSurvey userSurvey = null)
        {
            if (userSurvey == null)
            {
                userSurvey = new UserSurvey(userSurveyID);
            }

            return userSurvey.UserSurveyID + "-" + userSurvey.ProjectID;
        }
        public static UserSurvey[] ListOfUsersForScreenNameValidation(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] userSurveyList = null;
            int counter = 0;
            string localFunction = "ListOfUsersForScreenNameValidation";

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-usersurvey-list-by-project-participate");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "User.List");
                userSurveyList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    userSurveyList[counter] = new UserSurvey();
                    userSurveyList[counter].LoadRecord(row, localFunction);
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

            return userSurveyList;
        }
        public static UserSurvey[] ListOfUserSurveys(int projectID, bool filterWalkthroughs = true)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] userList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-usersurvey-list-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "FocusGroupPlatform.ListOfUserSurveys");
                userList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    userList[counter] = new UserSurvey();
                    userList[counter].LoadRecord(row, "ListOfUserSurveys");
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


            if (filterWalkthroughs)
            {
                userList = Array.FindAll(userList, x => x.SurveyPanelID != Globals.SURVEYPANEL_WALKTHGROUGH);
                userList = Array.FindAll(userList, x => x.WalkThrough == false);
            }

            return userList;
        }
        public static UserSurvey[] ListOfUserSurveysBySurveyPanelID(int projectID, int surveyPanelID, bool filterWalkthroughs = true)
        {
            UserSurvey[] userSurveyList = ListOfUserSurveys(projectID, filterWalkthroughs);

            userSurveyList = Array.FindAll(userSurveyList, x => x.SurveyPanelID == surveyPanelID);
            

            return userSurveyList;
        }
        public static UserSurvey[] FilterCompletedUserSurveys(UserSurvey[] userSurveyList)
        {
            userSurveyList = Array.FindAll(userSurveyList, x => x.FinalStatus == "COM");
            return userSurveyList;
        }
        public static UserSurvey[] FilterPostedUserSurveys(int projectID, UserSurvey[] userSurveyList, SurveyPost[] surveyPost = null)
        {
            if (surveyPost == null)
            {
                surveyPost = SurveyPost.List(projectID);
            }
            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];
                userSurvey.FilteredRecord = false;
                SurveyPost[] userSurveyPost = Array.FindAll(surveyPost, x => x.UserSurveyID == userSurvey.UserSurveyID);
                if (userSurveyPost.Length > 0)
                {
                    userSurvey.FilteredRecord = true;
                }
            }
            userSurveyList = Array.FindAll(userSurveyList, x => x.FilteredRecord == true);
            return userSurveyList;
        }
        public static UserSurvey[] FilterSurveyRoomUserSurveys(UserSurvey[] userSurveyList, string surveyRoomList)
        {
            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];
                userSurvey.FilteredRecord = false;

                if (Functions.cmm_findValue(userSurvey.RoomID, surveyRoomList))
                {
                    userSurvey.FilteredRecord = true;
                }
            }
            userSurveyList = Array.FindAll(userSurveyList, x => x.FilteredRecord == true);
            return userSurveyList;
        }
        public static Personnel[] ListOfModerators(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] userList = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-moderator-list-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "ListOfModerators");
                userList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    userList[counter] = new Personnel();
                    userList[counter].LoadRecord(row);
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

            return userList;
        }
        public static string DiscussionBoardHeader(int projectID, int userSurveyID)
        {
            Project project = new Project(projectID);
            UserSurvey userSurvey = new UserSurvey(userSurveyID);
            return DiscussionBoardHeader(project, userSurvey);
        }
        public static string DiscussionBoardHeader(Project project, UserSurvey userSurvey)
        {
            string headerText = "";

            //let's see if we want to use the Survey Room
            SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);
            if (!string.IsNullOrEmpty(surveyRoom.DiscussionBoardHeader))
            {
                headerText = surveyRoom.DiscussionBoardHeader;
            }
          
            if (string.IsNullOrEmpty(headerText))
            {
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                headerText = salesOrder.FocusGroupDiscussionHeader;
            }

            if (string.IsNullOrEmpty(headerText))
            {
                headerText = "[MARKET] Focus Group Discussion Board";
                return headerText;
            }

            if (Functions.cmm_stringExists(headerText, "[MARKET]"))
            {
                CMM.Market market = new Market(userSurvey.SurveyUserMarketID);
                headerText = Functions.cmm_replace(headerText, "[MARKET]", market.FocusGroupMarketName);

            }

            return headerText;
        }
        public static string SendHelpMessage(int userSurveyID, string helpMessage, string emailAddress, string referenceNumber, string name, string researchfmMessage)
        {

            if (string.IsNullOrEmpty(name))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your first name");
            }

            if (string.IsNullOrEmpty(emailAddress))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an email address");
            }

            if (!Functions.ValidEmailFormat(emailAddress))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a valid email address");
            }

            if (string.IsNullOrEmpty(helpMessage))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some help");
            }

            Email email = null;
           
            if (CMM.Functions.cmm_cbool(researchfmMessage))
            {
                email = new Email(CMM.Email.RESEARCHFM, 0);
                email.To = "support@research.fm";
                email.From = "support@research.fm";
                email.ReplyTo = emailAddress;
                email.Subject = "ResearchFM Help Request";
                email.Message = "<strong>Name: </strong>" + name + "<br>";
                email.Message += "<strong>Email: </strong>" + emailAddress + "<br>";
                email.Message += "<strong>Reference #: </strong>" + referenceNumber + "<br>";
                email.Message += "<strong>Message: </strong><br>" + CMM.Functions.cmm_text(helpMessage) + "<br>";
                email.Message += "************************* User info ********************************* <br>";
                email.Message += "<strong>IP:</strong> " + Functions.ServerVariable("REMOTE_ADDR") + "<br>";
                email.Message += "<strong>SurveyID:</strong> " + Functions.cmm_clng(Functions.FormData("sid")) + "<br>";
                email.Message += "<strong>User agent:</strong> " + Functions.ServerVariable("HTTP_USER_AGENT") + "<br>";
                email.Message += "<strong>Referer:</strong> " + Functions.ServerVariable("HTTP_REFERER") + "<br>";
                email.Message += "<strong>Query string:</strong> " + Functions.ServerVariable("QUERY_STRING") + "<br>";
                email.Message += "********************************************************************* <br>";

                email.Send();
            }
            else
            {
                email = new Email(CMM.Email.FOCUSGROUP, 0);
                email.To = "support@research.fm";
                email.From = "support@research.fm";
                email.ReplyTo = emailAddress;
                email.Subject = "Focus Group Help Request";
                email.Message = "<strong>Name: </strong>" + name + "<br>";
                email.Message += "<strong>Email: </strong>" + emailAddress + "<br>";
                email.Message += "<strong>Reference #: </strong>" + referenceNumber + "<br>";
                email.Message += "<strong>Message: </strong><br>" + CMM.Functions.cmm_text(helpMessage) + "<br><br>";
                email.Message += "<strong>Server Info: </strong>" + CMM.Functions.WebServer() + "<br>";
                email.Message += "************************* User info ********************************* <br>";
                email.Message += "<strong>IP:</strong> " + Functions.ServerVariable("REMOTE_ADDR") + "<br>";
                email.Message += "<strong>SurveyID:</strong> " + Functions.cmm_clng(Functions.FormData("sid")) + "<br>";
                email.Message += "<strong>User agent:</strong> " + Functions.ServerVariable("HTTP_USER_AGENT") + "<br>";
                email.Message += "<strong>Referer:</strong> " + Functions.ServerVariable("HTTP_REFERER") + "<br>";
                email.Message += "<strong>Query string:</strong> " + Functions.ServerVariable("QUERY_STRING") + "<br>";
                email.Message += "********************************************************************* <br>";
                email.Send();

                email = new Email(CMM.Email.FOCUSGROUP, 0);
                email.To = Email.EmailList(144);
                email.From = "support@research.fm";
                email.Subject = "Focus Group Help Request";
                email.Message = "<strong>Name: </strong>" + name + "<br>";
                email.Message += "<strong>Email: </strong>" + emailAddress + "<br>";
                email.Message += "<strong>Reference #: </strong>" + referenceNumber + "<br>";
                email.Message += "<strong>Message: </strong><br>" + CMM.Functions.cmm_text(helpMessage) + "<br><br>";
                email.Message += "<strong>User Agent: " + Functions.ServerVariable("HTTP_USER_AGENT");
                email.Message += "<strong>Server Info: </strong>" + CMM.Functions.WebServer() + "<br>";
                email.Message += "************************* User info ********************************* <br>";
                email.Message += "<strong>IP:</strong> " + Functions.ServerVariable("REMOTE_ADDR") + "<br>";
                email.Message += "<strong>SurveyID:</strong> " + Functions.cmm_clng(Functions.FormData("sid")) + "<br>";
                email.Message += "<strong>User agent:</strong> " + Functions.ServerVariable("HTTP_USER_AGENT") + "<br>";
                email.Message += "<strong>Referer:</strong> " + Functions.ServerVariable("HTTP_REFERER") + "<br>";
                email.Message += "<strong>Query string:</strong> " + Functions.ServerVariable("QUERY_STRING") + "<br>";
                email.Message += "********************************************************************* <br>";

                email.Send();


            }
            
            return CMM.JSON.jsonWrite(true, "Email has been sent");

        }
     
        /*************************************************************************/
        /*Login/LougOUt Functionality */
        /*************************************************************************/
        public static int GetNextSuveyQuestion(UserSurvey userSurvey, Project project, SurveyQuestion currentSurveyQuestion)
        {
            int returnSurveyQuestionID = 0;
            bool foundQuestion = false;

            //filter out just parent questions
            SurveyQuestion[] filteredSurveyQuestionList = Array.FindAll(project.SurveyQuestions, x => x.SurveyQuestionID > 0);
            string[] userSurveyQuestionOrder = Functions.Split(userSurvey.QuestionOrder);
            userSurvey.LoadSurveyData();

            for (int counter = 0; counter < userSurveyQuestionOrder.Length; counter++)
            {
                int surveyQuestionID = CMM.Functions.cmm_cint(userSurveyQuestionOrder[counter]);

                SurveyQuestion surveyQuestion = CMM.SurveyQuestion.Find(filteredSurveyQuestionList, surveyQuestionID);

                //find the question
                if (currentSurveyQuestion.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    foundQuestion = true;
                    switch (surveyQuestion.SurveyQuestionTypeID)
                    {                        
                        case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                        case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                            #region
                            bool validNextQuestion = false;

                            //get heatMapDAta
                            HeatMap[] heatMapDataList = HeatMap.ListByUserSurvey(surveyQuestion.SurveyQuestionID, userSurvey.UserSurveyID);

                            for (int heatMapCounter = 0; heatMapCounter < heatMapDataList.Length; heatMapCounter++)
                            {
                                HeatMap heatMapData = heatMapDataList[heatMapCounter];
                                int validTimeLoc = surveyQuestion.Param_PlayLength - 5;
                                if (heatMapData.TimeLoc > validTimeLoc)
                                {
                                    validNextQuestion = true;
                                    break;
                                }
                            }
                            //make sure they played te whole video

                            if (!validNextQuestion)
                            {
                                return 0;
                            }
                            break;
                            #endregion
                    }
                }
                else
                {
                    bool tryNextQuestion = false;

                    if (foundQuestion)  //then we are at the nexgt question
                    {
                        //we will at least be to the next question
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                                int sessionActiveStatus = CMM.FocusGroupPlatform.SessionActive_2024(surveyQuestion);
                                if (sessionActiveStatus == FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE)
                                {
                                    return 0;
                                }
                                else
                                {
                                    try
                                    {
                                        //teturn the question after the session
                                        return filteredSurveyQuestionList[counter + 1].SurveyQuestionID;
                                    }
                                    finally
                                    {
                                        
                                    }
                                }                           
                            default:
                                //else we need to see if they are in the right room

                                //if show for all rooms, then return the question
                                if (surveyQuestion.FocusGroupAllRooms)
                                {

                                    switch (surveyQuestion.SurveyQuestionTypeID)
                                    {
                                        case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                                        case Globals.QUESTIONTYPE_RESPONSELIST:
                                            //let's see if we ahve data for this question
                                            bool hasQuestionData = userSurvey.HasData(surveyQuestion.SurveyQuestionID);

                                            //let' validate this question, and see if we should ask it
                                            if (!ResearchFM.ValidateOptionsSurveyQuestion(userSurvey, project, surveyQuestion))
                                            {
                                                tryNextQuestion = true;
                                            }

                                            if ((!hasQuestionData) && (!tryNextQuestion))
                                            {
                                                return surveyQuestion.SurveyQuestionID;
                                            }

                                            break;
                                    }

                                    if (!tryNextQuestion)
                                    {
                                        return surveyQuestion.SurveyQuestionID;
                                    }
                                }

                                //dionx - 10.17.25
                                if ((!tryNextQuestion) && (1==2))
                                {
                                    //otherwise check the valide rooms
                                    string roomViewStatus = userSurvey.RoomID.ToString();
                                    SurveyRoom[] roomList = SurveyRoom.ListBySureyQuestion(surveyQuestion.SurveyQuestionID);
                                    for (int roomCounter = 0; roomCounter < roomList.Length; roomCounter++)
                                    {
                                        SurveyRoom surveyRoom = roomList[roomCounter];
                                        bool roomValid = ShowRoom(surveyRoom.SurveyRoomID, roomViewStatus);
                                        if (roomValid)
                                        {
                                            return surveyQuestion.SurveyQuestionID;
                                        }
                                    }
                                }

                                if (!tryNextQuestion)
                                {
                                    //let' validate this question, and see if we should ask it
                                    if (ResearchFM.ValidateOptionsSurveyQuestion(userSurvey, project, surveyQuestion))
                                    {
                                        return surveyQuestion.SurveyQuestionID;
                                    }
                                }
                                break;
                        }

                    }
                }
            }

            return returnSurveyQuestionID;
        }


        /*************************************************************************/
        /* Redirect Pages based on Logins */
        /*************************************************************************/
        public static void LoginPage(string msg = "")
        {
            Functions.Redirect(Functions.WebsiteRootLocation() + "fgp/login.aspx", false);
        }
      
        public static string UserPage2023(UserSurvey userSurvey)
        {
            string redirectLink = "";

            redirectLink = Functions.WebsiteRootLocation();
            redirectLink += "user/user-index.aspx?w=" + userSurvey.UserSurveyID1 + "&q=" + userSurvey.UserSurveyID2;

            return redirectLink;
        }
        public static string UserDiscussionPage2023(UserSurvey userSurvey)
        {
            string redirectLink = "";

            redirectLink = Functions.WebsiteRootLocation();
            redirectLink += "user/user-discussion.aspx?w=" + userSurvey.UserSurveyID1 + "&q=" + userSurvey.UserSurveyID2;

            return redirectLink;
        }
      
        public static void ErrorPage(string errorMessage)
        {
            Functions.Redirect(Functions.WebsiteRootLocation() + "fgp/error.aspx?msg=" + errorMessage, false);
        }


       
        /*************************************************************************/
        /* View Status Options */
        /*************************************************************************/
        public static string UpdateUserAnswer()
        {
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("sqid"));
            int surveyPostID = CMM.Functions.cmm_cint(CMM.Functions.FormData("spid"));
            int userSurveyID = CMM.Functions.cmm_cint(CMM.Functions.FormData("usid"));
            UserSurvey userSurvey = new UserSurvey(userSurveyID);
            Project project = new Project(userSurvey.ProjectID, "all");
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

            string userAnswer = CMM.Functions.FormData("sqid_" + surveyQuestionID + "_answer");

            switch (surveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_STAR_RATING:
                    #region
                    string[] starAnswers = Functions.Split(userAnswer, ",");
                    int maxStarValue = 0;

                    for (int counter = 0; counter < starAnswers.Length; counter++)
                    {
                        int starAnswer = Functions.cmm_cint(starAnswers[counter]);
                        if (starAnswer > maxStarValue)
                        {
                            maxStarValue = starAnswer;
                        }
                    }
                    userAnswer = maxStarValue.ToString();                    
                    break;
                    #endregion
            }



            //overwrite the UserSurveyData
            UserSurvey.UpdateSpecificData(userSurveyID, surveyQuestionID, userAnswer, userSurvey.ProjectID);

            userSurvey.LoadSurveyData();
            //otherwise get the answer
            string userData = userSurvey.GetData(project, surveyQuestionID, true);
            SurveyPost.Update(surveyPostID, "PostText", userData);
            SurveyPost.Update(surveyPostID, "ModeratorActivity", 1);

            return JSON.jsonWrite(true, userData);



        }
        public static string UpdatePostText()
        {
            int surveyPostID = CMM.Functions.cmm_cint(CMM.Functions.FormData("spid"));
            string postText = Functions.FormData("PostText");

            SurveyPost.Update(surveyPostID, "PostText", postText);
            return JSON.jsonWrite(true, postText);
            
        }
      
        public static string SessionStartDate(Project project)
        {
            string startTime = "";

            if (project.SurveyQuestions == null)
            {
                project.LoadQuestions();
            }

            if (project.SurveyQuestions.Length == 0)
            {
                project.LoadQuestions();
            }

         
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    startTime = surveyQuestion.SessionStartDateTime;
                    break;
                }
            }

            return startTime;

        }
        public static string SessionStartDate(int projectID)
        {
            string startTime = "";
            Project project = new Project(projectID);
            startTime = SessionStartDate(project);
            return startTime;

        }
        public static string SessionEndDate(Project project)
        {
            string endTime = "";

            if (project.SurveyQuestions == null)
            {
                project.LoadQuestions();
            }

            if (project.SurveyQuestions.Length == 0)
            {
                project.LoadQuestions();
            }


            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {                    
                    //get the End Time, the last session will give the latest shession time
                    endTime = surveyQuestion.SessionEndDateTime;
                }
            }


            return endTime;

        }
        public static string SessionEndDate(int projectID)
        {
            string endTime = "";
            Project project = new Project(projectID);
            endTime = SessionEndDate(project);
            return endTime;

        }
        public static string SessionTimeZone(Project project)
        {
            string timeZone = "";

            if (project.SurveyQuestions == null)
            {
                project.LoadQuestions();
            }

            if (project.SurveyQuestions.Length == 0)
            {
                project.LoadQuestions();
            }


            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    timeZone = surveyQuestion.SessionTimeZone;
                    break;
                }
            }

            return timeZone;

        }
        public static string SessionTimeZone(int projectID)
        {
            string timeZone = "";
            Project project = new Project(projectID);
            timeZone = SessionTimeZone(project);
            return timeZone;

        }
        public static string ProjectActive(Project project, ref bool projectActive)
        {
            string startTime = "";
            string endTime = "";
        
            project.LoadQuestions();
            string timeNow = "";
            TimeZone timeZone = new TimeZone();

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                if (surveyQuestion.SurveyQuestionTypeID ==  Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    //get the first StartTime
                    if (string.IsNullOrEmpty(startTime))
                    {
                        //get current time
                        timeZone = new TimeZone(surveyQuestion.SessionTimeZone);
                        timeNow = DateTime.Now.ToString();
                        timeNow = Functions.TimeAdjustment(timeNow, timeZone);
                        startTime = surveyQuestion.SessionStartDateTime;
                    }

                    //get the End Time, the last session will give the latest shession time
                    endTime = surveyQuestion.SessionEndDateTime;                
                }
            }

            if ((string.IsNullOrEmpty(startTime)) || (string.IsNullOrEmpty(endTime)))
            {
                projectActive = false;
                return "There's a problem getting Focus Group Dates!";
            }

            //if the project is active between the two dates
            projectActive = Functions.TimeNowValidBetweenTwoDates(startTime, endTime, timeZone);
            if (projectActive)
            {
                return "";
            }

            
            string returnMessage = "";

            //if value is negative then starttime is before Current Time (so valid)
            double validStartTime = Functions.cmm_validTime(startTime, timeNow);
            if (validStartTime > 0)
            {

                projectActive = false;
                returnMessage = "Sorry, This Focus Group Begins<br><br>" + CMM.Functions.cmm_cstr(startTime) + " " + timeZone.TimeZoneName + " Time";
                return returnMessage;
            }

            //if value is negative then CurrentTiem is before endTime (so valid)
            double validEndTime = Functions.cmm_validTime(timeNow, endTime);
            if (validEndTime > 0)
            {
                projectActive = false;
                returnMessage = "Sorry, this Focus Group is now closed.";
                return returnMessage;
            }


            projectActive = false;
            returnMessage = "There's a problem getting Focus Group Dates";
            return returnMessage;

        }
        public static string ProjectActive(int projectID, ref bool projectActive)
        {
            Project project = new Project(projectID);
            return ProjectActive(project, ref projectActive);
        }
        public static bool IsWalkThrough()
        {
            string viewStatus = ""; // GetViewStatus();
            if (viewStatus == "wt")
            {
                return true;
            }
            return false;
        }
        public static bool IsWalkThroughUser()
        {
            string viewStatus = ""; // GetViewStatus();
            if (viewStatus == "wtuser")
            {
                return true;
            }
            return false;
        }
        /*************************************************************************/

      
       
        public static bool ShowRoom(int surveyRoomID, string roomViewStatus)
        {
            bool showRoom = CMM.Functions.cmm_findValue(roomViewStatus, surveyRoomID.ToString());


            return showRoom;
        }
        public static int NumRooms(int projectID)
        {
            string[] roomViewStatus = Functions.Split("999"); // Functions.Split(GetRoomViewStatus(projectID));
            return roomViewStatus.Length;            
        }
        /*************************************************************************/

        /*************************************************************************/



        public static void ChangeOtherViewStatus()
        {
            int moderatorUserID = CMM.FocusGroupPlatform.GetUserID_2024();
            CMM.Personnel moderator = new CMM.Personnel(moderatorUserID);

            moderator.Update("ModeratorSettingShowUserTags", CMM.Functions.FormDataBool("ModeratorSettingShowUserTags"));
            moderator.Update("ModeratorSettingShowRoomColors", CMM.Functions.FormDataBool("ModeratorSettingShowRoomColors"));
            moderator.Update("ModeratorSettingShowUserRoomNames", CMM.Functions.FormDataBool("ModeratorSettingShowUserRoomNames"));
            moderator.Update("ModeratorSettingShowDateTime", CMM.Functions.FormDataBool("ModeratorSettingShowDateTime"));
            moderator.Update("ModeratorFreezeLeftColumn", CMM.Functions.FormDataBool("ModeratorFreezeLeftColumn"));

        }


        public static int GetLastSurveyQuestionID(Project project)
        {


            int surveyQuestionID = 0; //dionS GetLastSurveyQuestionID();
            project.LoadQuestions();
         
            //make sure question is within the project
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                if (surveyQuestion.SurveyQuestionID == surveyQuestionID)
                {
                    return surveyQuestionID;
                }
            }

            //cou;ldnt' find the quesitonDI, so find first available

            int lastValidToEnterSurveyQuestionID = 0;

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                string viewStatus = "";// CMM.FocusGroupPlatform.GetViewStatus();
                switch (viewStatus)
                {
                    case "pm": //Project Manager       
                    case "m":
                    case "o":
                    case "wt":
                        lastValidToEnterSurveyQuestionID = surveyQuestion.SurveyQuestionID;
                        return lastValidToEnterSurveyQuestionID;
                   
                    case "p": //Participant
                    case "wtuser":
                 
                        if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                        {
                            break;
                        }

                        int userSurveyID = CMM.FocusGroupPlatform.GetUserSurveyID_2024();
                        CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
                        string questionName = ""; //this is the variable 

                        bool validToEnterThread = CMM.FocusGroupPlatform.ValidToEnterQuestion_2024(project, surveyQuestion, userSurvey, ref questionName);    
                        if (validToEnterThread)
                        {
                            return surveyQuestion.SurveyQuestionID;
                        }
                        break;              
                }               
            }

            //so we could
            return lastValidToEnterSurveyQuestionID;

        }

       
      


        public static SurveyQuestion[] SessionQuestions(SurveyQuestion[] surveyQuestionList)
        {
            SurveyQuestion[] sessionQuestionList = null;

            sessionQuestionList = Array.FindAll(surveyQuestionList, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION);
            return sessionQuestionList;

        }

        public static void UpdateUserLastActivity(int userSurveyID = 0)
        {

            if ((FocusGroupPlatform.IsBlogger_2024()) || (userSurveyID > 0))
            {
                if (userSurveyID == 0)
                {
                    userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
                }
                
                if (userSurveyID > 0)
                {
                    UserSurvey.Update(userSurveyID, "LastActivityTime", "getdate()");
                }
            }
            
        }

        public static bool UserSurveySessionValidBool_2024()
        {
            int userTypeID = FocusGroupPlatform.GetUserType_2024();

            //if we aren't participant, then we can stay logged in
            if (userTypeID != FocusGroupPlatform.USER_TYPE_BLOGGER)
            {
                return true;
            }

            int userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
            UserSurvey userSurvey = new UserSurvey(userSurveyID);

            if (!string.IsNullOrEmpty(userSurvey.LastActivityTime))
            {
                int numSessionTimeOutMinutes = FocusGroupSessionTimeOut();

                int timeDiff = Functions.cmm_dateDiff(DateTime.Now.ToString(), userSurvey.LastActivityTime, "min");
                if (timeDiff >= numSessionTimeOutMinutes)
                {
                    return false;
                }
            }
            else
            {
                UpdateUserLastActivity();
            }

            return true;
        }
       
        public static string UserSurveySessionValid_2024()
        {
            bool validSession = UserSurveySessionValidBool_2024();

            if (validSession)
            {
                return JSON.jsonWrite(true, "good");
            }
            else
            {
                return JSON.jsonWrite(false, "session expired");
            }            
        }
        
        
        /*************************************************************************/
        /* Discussion Board Questions */
        /*************************************************************************/
        public static int SessionActive_2024(SurveyQuestion surveyQuestion, UserSurvey userSurvey = null)
        {
            int sessionActiveStatus = FocusGroupPlatform.SESSION_STATUS_ACTIVE ;

            string startDateTime = surveyQuestion.SessionStartDateTime;
            string endDateTime = surveyQuestion.SessionEndDateTime;

            //only check for particpants
          if (IsBlogger_2024())       
            {
                if (userSurvey == null)
                {
                    int userSurveyID = GetUserSurveyID_2024();
                    userSurvey = new UserSurvey(userSurveyID);
                }

                bool timeValid = Functions.TimeNowValidBetweenTwoDates(startDateTime, endDateTime);

                //well the session has to be active to evne check more details
                if (timeValid)
                {
                    //if we have a Day Session Variables, then we need to check if the user is ready for this session
                    if (surveyQuestion.FocusGroupSessionByRecruitDate)
                    {
                        //get the startDate
                        string blogStartDate = CMM.Functions.cmm_date(SessionStartDate(userSurvey.ProjectID));

                        //get session start date
                        string sessionStartDate = CMM.Functions.cmm_date(startDateTime);

                        //get the user RecruitDate
                        string userRecruitDate = CMM.Functions.cmm_date(userSurvey.DateStarted);

                        //check the number of days between the blog start and the user recruited
                        int dayDiff = CMM.Functions.cmm_dateDiff(userRecruitDate, blogStartDate, "d");
                        if (dayDiff <= 0)
                        {
                            //if they were recruited the day of or the days before the blog started then they are good to go, so far
                            //so just set to 0
                            dayDiff = 0;
                        }

                        //to compute the day the user can start the session, we add the dayDiff (days different from blog start to recruit)
                        //to the session date
                        string userSessionStartDate = Functions.DateAdd(sessionStartDate, "d", dayDiff);

                        //now let's see how many days we are off between the user session start date, and the session startdate
                        //ex.  if sessionStartDate = "4/10/18" and userSessionSTartDate = "4/11/18"                    
                       //if we get a postivie number then they can't start yet
                        dayDiff = CMM.Functions.cmm_dateDiff(userSessionStartDate, Functions.Today(), "d");
                        if (dayDiff > 0)
                        {
                            return FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE ;
                        }      
                        
                        //otherwise, we are good here, so then we will continue to check if necessary
                    }
                    //if the session is active, let's make sure they've answered/posted to  the question 
                    if (surveyQuestion.FocusGroupOpenSessionSurveyQuestionID > 0)
                    {
                        

                        int dataID = userSurvey.GetDataID(surveyQuestion.FocusGroupOpenSessionSurveyQuestionID);
                        if (dataID > 0)
                        {
                            return FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                        }
                        //let's check fi there are post
                        SurveyPost[] surveyPost = SurveyPost.ListByUserSurveySurveyQuestion(userSurvey.UserSurveyID, surveyQuestion.FocusGroupOpenSessionSurveyQuestionID);
                        if (surveyPost.Length > 0)
                        {
                            return FocusGroupPlatform.SESSION_STATUS_ACTIVE;
                        }

                        return FocusGroupPlatform.SESSION_STATUS_NOT_ACTIVE;

                    }
                    
                }
               


            }

            return sessionActiveStatus;

        }
        public static bool ShowQuestion(SurveyQuestion surveyQuestion, string userSurveyRoomList, bool sessionActive)
        {
            bool showQuestion = false;

            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

            if (surveyQuestion.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_FG_DAY_SESSION)
            {
                showQuestion = true;
            }
            else
            {
                if (!sessionActive)
                {
                    return false;
                }
                //if we have focus group options, then this 
                showQuestion = questionType.ShowFocusGroupOptions;

               //if the Question is only for certain rooms
                if (!surveyQuestion.FocusGroupAllRooms)
                {
                    //dionx

                    showQuestion = true;

                }

            }
           

            return showQuestion;
        }

        public static string QuestionName(SurveyQuestion surveyQuestion, UserSurvey userSurvey, Project project)
        {
            //so based on the question name and the view status
            //return what will be shown
            string questionName = "";

            //if it's participant we want to show something different
            if (FocusGroupPlatform.IsBlogger_2024())
            {
                questionName = surveyQuestion.QuestionLabelUsers;
                if (string.IsNullOrEmpty(questionName))
                {
                    questionName = surveyQuestion.StoreQuestion;                   
                }
                questionName = ResearchFM.UpdateCustomParams(questionName, surveyQuestion, userSurvey, project);
               
            }
            else
            {
                questionName = surveyQuestion.StoreQuestion;
                questionName = ResearchFM.UpdateCustomParams(questionName, surveyQuestion, userSurvey, project);

                
            }

            questionName = Functions.cmm_replace(questionName,"_"," ", true);
            return questionName;
        }

        public static string QuestionName(SurveyQuestion surveyQuestion)
        {
            //so based on the question name and the view status
            //return what will be shown
            string questionName = "";
            if (!string.IsNullOrEmpty(surveyQuestion.QuestionLabelUsers))
            {
                questionName = surveyQuestion.QuestionLabelUsers;
            }
            else
            {
                questionName = surveyQuestion.StoreQuestion;
                questionName = Functions.cmm_replace(questionName, "_", " ", true);
            }
            return questionName;
        }


        /*************************************************************************/


    
        public static void LoginValid()
        {
            int projectID = GetProjectID_2024();


            Project project = new Project(projectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            if (IsBlogger_2024())
            {
                int userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
                if (userSurveyID == 0)
                {
                   // UserLoginPage();
                }
                UserSurvey userSurvey = new UserSurvey(userSurveyID);
                if (userSurvey.UserSurveyID == 0)
                {
                    //UserLoginPage();
                }
                             
            }

            if (IsModerator_2024())
            {
                int moderatorID = GetUserID_2024();
                if (moderatorID == 0)
                {
                    LoginPage();
                }
                return;
            }

           
        }

        public static bool ModeratorValidateProject()
        {
            //get the current project id, if it doesn't exists
            //then not valid
            #region
            int projectID = CMM.FocusGroupPlatform.GetProjectID_2024();
            if (projectID == 0)
            {
                return false;
            }
            #endregion

            //check to make sure we have a moderatorID
            #region
            int moderatorUserID = GetUserID_2024();
            if (moderatorUserID == 0)
            {
                return false;
            }
            #endregion

            //if we a moderator ID, then let's make sure it's a valid
            //user id, if not, then not valid
            #region
            CMM.Personnel personnel = new CMM.Personnel(moderatorUserID);
            if (personnel.PersonnelID == 0)
            {
                return false;
            }

            //if they aren't a moderator
            if (!personnel.FocusGroupModerator)
            {
                return false;
            }
            #endregion 
           
            //if we a projectID, then let's make sure it's a valid
            //project id, if not, then not valid
            #region
            CMM.Project project = new CMM.Project(projectID);
            if (projectID == 0 )
            {
                return false;
            }
            #endregion 

            //let's get a list of projects
            Project[] projectList = ModeratorProjectList(moderatorUserID);
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                Project checkProject = projectList[counter];
                if (checkProject.ProjectID == projectID)
                {
                    return true;
                }
            }

            //can't find access
            return false;

        }
        public static Project[] ModeratorProjectList(int personnelID, string searchText = "")
        {
            string localFunction = "FGP.ModeratorProjectList()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = new Project[0];

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-project-list-for-moderator");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new Project[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Project();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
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
        public static SalesOrder[] ObserverProjectList(int personnelID)
        {
            string localFunction = "FGP.ObserverProjectList()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] theList = new SalesOrder[0];

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-project-list-for-observer");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SalesOrder[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SalesOrder();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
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
        public static UserSurvey[] UserSurveyList(int surveyID)
        {
            string localFunction = "UserSurveyList(int)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] userSurveyList = new UserSurvey[0];

            try
            {
               
                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-list");
                data.AddParam("@ProjectID", surveyID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                userSurveyList = new UserSurvey[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    userSurveyList[counter] = new UserSurvey();
                    userSurveyList[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }          
            catch (Exception ex)
            {

                Log log = new Log("localFunction", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return userSurveyList;

        }
        public static string PostComment()
        {

            return "";
        }
        public static void EntryLink()
        {
            string redirectLink = Functions.WebsiteRootLocation() + "login.aspx";
            Functions.Redirect(redirectLink, false);

        }
        public static bool ProjectStarted(string startDate)
        {
            return true;
        }
        public static bool ProjectFinished(string endDate)
        {
            return true;
        }
        public static bool ProjectInProgress(string startDate, string endDate)
        {
            return true;
        }
        public static int CreateMODGuideRecord(int userSurveyID)
        {
            return 0;
        }
        public static string StatsReportUpdateSettings()
        {
            //this will be called from the Stats Report of the FGP
            string[] surveyQuestionList = Functions.Split(Functions.FormData("SurveyQuestionID"));
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionList[counter]);
                int focusGroupTableOrder = CMM.Functions.cmm_cint(Functions.FormData("FocusGroupTableOrder" + surveyQuestionID));
                if (surveyQuestionID > 0)
                {
                    SurveyQuestion.Update(surveyQuestionID, "FocusGroupTableOrder", focusGroupTableOrder, false);
                }
            }

            Project project = new Project(projectID);
            project.LoadQuestionsByFocusGroupTableOrder();

            int orderCounter = 0;

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                orderCounter++;
                surveyQuestion.Update("FocusGroupTableOrder", orderCounter, false);


            }

            return "";
        }
        public static int GetRoomCount(int surveyRoomID, UserSurvey[] userSurveyList )
        {
            int roomCount = 0;

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];
                if (userSurvey.RoomID == surveyRoomID)
                {
                    roomCount++;
                }
            }


            return roomCount;
        }
        public static void ValidUserStatRecord(SalesOrder salesOrder, UserSurvey userSurvey, SurveyRoom[] surveyRoomList, SurveyMarket[] surveyMarketList)
        {           
            //let's check room
            //so we are going to set the value to False, and then if we find it, set it to true
            bool foundRoom = false;          
            for (int counter = 0; counter < surveyRoomList.Length; counter++)
            {
                SurveyRoom surveyRoom = surveyRoomList[counter];               
                if (surveyRoom.SurveyRoomID == userSurvey.RoomID)
                {
                    foundRoom = true;
                    break;
                }
            }

            if (!foundRoom)
            {
                userSurvey.ValidRecord = false;
                userSurvey.ValidRecordErrorMessage = "Users Room Doesn't Exist in this Project";
                return;
            }


            //let's check room
            //so we are going to set the value to False, and then if we find it, set it to true
            bool foundMarket = false;

            if (surveyMarketList.Length > 0)
            {               
                for (int counter = 0; counter < surveyMarketList.Length; counter++)
                {
                    SurveyMarket surveyMarket = surveyMarketList[counter];  
                    if (surveyMarket.MarketID == userSurvey.SurveyUserMarketID)
                    {
                        foundMarket = true;
                        break;
                    }                       
                }

                if (!foundMarket)
                {
                    userSurvey.ValidRecord = false;
                    userSurvey.ValidRecordErrorMessage = "User Market Doesn't Exist in this Project";
                    return;
                }                
            }
            else
            {
                userSurvey.ValidRecord = false;
                userSurvey.ValidRecordErrorMessage = "User Market Doesn't Match";
                return;

            }


            userSurvey.ValidRecord = true;
            userSurvey.ValidRecordErrorMessage = "";

        }
        public static bool ShowUserStatRecord(UserSurvey userSurvey, string surveyRoomList, string marketList, int hiddenRecordType)
        {
            bool showRecord = true;

            //let's check the hidden option first
            switch (hiddenRecordType)
            {
                case 0: //all Records
                    showRecord = true;

                    //if it's not valid, it won't pass the other qualifying
                    //so return it now
                    if (!userSurvey.ValidRecord)
                    {
                        showRecord = true;
                        return true;
                    }

                    break;
                case 1: //show non hidden
                    if (userSurvey.HideRecord)
                    {
                        showRecord = false;
                    }
                    break;
                case 2: //show hidden
                    if (!userSurvey.HideRecord)
                    {
                        showRecord = false;
                    }
                    break;
                case 3: //invalid
                    if (!userSurvey.ValidRecord)
                    {
                        showRecord = true;
                        return true;
                    }
                    showRecord = false;
                    break;
            }

            //if we already don't want to show them then 
            //return value
            if (!showRecord)
            {
                return showRecord;
            }

            //let's check room
            //so we are going to set the value to False, and then if we find it, set it to true
            showRecord = false;
            string[] surveyRoomArray = Functions.Split(surveyRoomList);
            for (int counter = 0; counter < surveyRoomArray.Length; counter++)
            {
                int surveyRoomID = CMM.Functions.cmm_cint(surveyRoomArray[counter]);
                if (surveyRoomID == userSurvey.RoomID)
                {
                    showRecord = true;
                    break;
                }
            }

            //if we already don't want to show them then 
            //return value
            if (!showRecord)
            {
                return showRecord;
            }

            //let's check room
            //so we are going to set the value to False, and then if we find it, set it to true
            showRecord = false;
            bool validMarketList = false;
            string[] marketArray = Functions.Split(marketList);

            for (int counter = 0; counter < marketArray.Length; counter++)
            {
                int marketID = CMM.Functions.cmm_cint(marketArray[counter]);
                if (marketID > 0)
                {
      
                    validMarketList = true;
                    if (marketID == userSurvey.SurveyUserMarketID)
                    {
         
                        showRecord = true;
                        break;
                    }
                }
                
            }

            //if we didn't have a valid list of markets (maybe single market project
            //then they would be tru
            if (!validMarketList)
            {
                showRecord = true;
            }

            return showRecord;

        }
        public static int GetMarketCount(int marketID, UserSurvey[] userSurveyList)
        {
            int marketCount = 0;

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];
                if (userSurvey.SurveyUserMarketID == marketID)
                {
                    marketCount++;
                }
            }

            return marketCount;
        }
        public static  bool ValidateSurveyProfileData(UserSurvey userSurvey)
        {

            //if we want to ignore it
            if (userSurvey.IgnoreProfileValidation)
            {
                return true;
            }
            

           

            return true;
        }
        public static Project[] GetFocusBlogProjects(int projectID)
        {
            string localFunction = "GetFocusBlogProjects.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = new Project[0];

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-past-projects");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new Project[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Project();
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
        public static UserSurvey[] GetUserPastProjects(string email )
        {
            string localFunction = "GetUserPastProjects.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = new UserSurvey[0];

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-past-projects-by-email");
                data.AddParam("@Email", email);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new UserSurvey[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row,localFunction);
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
        public static SurveyQuestion[] DION_DELETChildQuestions(Project project, SurveyQuestion surveyQuestion)
        {
            SurveyQuestion[] childSurveyQuestionList = null; // Array.FindAll(project.SurveyQuestions, x => x.ParentSurveyQuestionID == surveyQuestion.SurveyQuestionID);
            return childSurveyQuestionList;
        }
        public static bool DION_DELETE_HasChildQuestions(Project project, SurveyQuestion surveyQuestion)
        {

            SurveyQuestion[] childSurveyQuestionList = DION_DELETChildQuestions(project, surveyQuestion);
            if (childSurveyQuestionList.Length > 0)
            {
                return true;
            }
            return false;
        }
        public static void TagValidToEnterQuestion(UserSurvey userSurvey, SurveyQuestion surveyQuestion, SurveyPost[] surveyPostList, Project project)
        {
            //see if we have data for the cuyrrent question
            int dataID = userSurvey.GetDataID(surveyQuestion.SurveyQuestionID);


            //
            switch (surveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_GLOBAL_PARAMETERS:
                    surveyQuestion.ValidToEnter = true;
                    return;
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                    bool heatMapComplete = HeatMap.HeatMapComplete(surveyQuestion, userSurvey);
                    if (!heatMapComplete)
                    {
                        surveyQuestion.ValidToEnter = false;
                        surveyQuestion.FocusGroupHasData = false;
                    }
                    else
                    {
                        surveyQuestion.ValidToEnter = true;
                        surveyQuestion.FocusGroupHasData = true;
                    }
                    break;
                default:
                    //if we have data, we are good
                    if (dataID > 0)
                    {
                        //if there is not child question, then valid to enter
                        surveyQuestion.ValidToEnter = true;
                        surveyQuestion.FocusGroupHasData = true;
                        return;
                    }
                    break;
            }
          
            if (!surveyQuestion.ValidToEnter)
            {
                if (!surveyQuestion.FocusGroupRequiredPost)
                {
                    surveyQuestion.ValidToEnter = true;
                    return;
                }
                else //need to check if they posted
                {
                    //filter out the complete list by the survey question
                    SurveyPost[] surveyPost = Array.FindAll(surveyPostList, x => x.SurveyQuestionID == surveyQuestion.SurveyQuestionID);
                    //then by the usersurveuy
                    surveyPost = Array.FindAll(surveyPost, x => x.UserSurveyID == userSurvey.UserSurveyID);

                    if (surveyPost.Length > 0)
                    {
                        surveyQuestion.ValidToEnter = true;
                        surveyQuestion.FocusGroupHasData = true;
                        return;
                    }
                }
            }

            if (!surveyQuestion.ValidToEnter)
            {
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    surveyQuestion.ValidToEnter = true;
                    return;
                }
            }

            //if we got this far let's check if they would even ask this question
            bool validated = ResearchFM.ValidateOptionsSurveyQuestion(userSurvey, project, surveyQuestion);
            if (!validated)
            {
                //if they don't validate, then we wouldn't show the question
                //so they would be valid to enter
                surveyQuestion.ValidToEnter = true;
            }


        }
        public static bool ValidToEnterQuestion_2024(Project project, SurveyQuestion surveyQuestion, UserSurvey userSurvey, ref string questionToAnswer)
        {
            bool validToEnterThread = false;
            SurveyQuestion currentSessionSurveyQuestion = new SurveyQuestion();
            SurveyPost[] surveyPostCompleteList = null;
            string[] userSurveyQuestionOrder = Functions.Split(userSurvey.QuestionOrder);

            /************************************************/
            //load userData if we need it
            /************************************************/
            #region
            if (userSurvey.Data == null)
            {
                userSurvey.LoadSurveyData();
            }
            else
            {
                if (userSurvey.Data.Length==0)
                {
                    userSurvey.LoadSurveyData();
                }
            }
            #endregion

            /************************************************/
            //Get a list of all the posts
            /************************************************/
            surveyPostCompleteList = SurveyPost.List(project.ProjectID);

            /************************************************/
            //loop through all the questions by user order
            /************************************************/
            for (int questionCounter = 0; questionCounter < userSurveyQuestionOrder.Length; questionCounter++)
            {
                //preset variables
                bool checkRoom = false;

                int surveyQuestionID = CMM.Functions.cmm_cint(userSurveyQuestionOrder[questionCounter]);

                if (surveyQuestionID == 784037)
                {
                    Console.Write("dionx");
                }
                //get reference to the question
                SurveyQuestion checkSurveyQuestion = CMM.SurveyQuestion.Find(project.SurveyQuestions, surveyQuestionID);

                //get list of child quesions
                SurveyQuestion[] childSurveyQuestionList = new SurveyQuestion[0]; 

                //let's see if they are even in this room to check
                #region
                //check if the same room
                if (checkSurveyQuestion.FocusGroupAllRooms)
                {
                    checkRoom = false;
                }
                else
                {
                    SurveyRoom[] surveyRoomList = SurveyRoom.ListBySureyQuestion(checkSurveyQuestion.SurveyQuestionID);
                    for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                    {
                        SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                        if (surveyRoom.SurveyRoomID == userSurvey.RoomID)
                        {
                            checkRoom = true;
                        }
                    }
                }

                #endregion

                //if we want to check the room
                if (checkRoom)
                {
                    //tag .ValidToEnter for the parent questions
                    TagValidToEnterQuestion(userSurvey, checkSurveyQuestion, surveyPostCompleteList, project);

                    //loop through all the children questions and tag .ValidToEnter
                    for (int childCounter = 0; childCounter < childSurveyQuestionList.Length; childCounter++)
                    {
                        SurveyQuestion childSurveyQuestion = childSurveyQuestionList[childCounter];
                        TagValidToEnterQuestion(userSurvey, childSurveyQuestion, surveyPostCompleteList, project);

                        //if at anytime one of the children isn't valid the parent isn't valid
                        if (!childSurveyQuestion.ValidToEnter)
                        {
                            checkSurveyQuestion.ValidToEnter = false;
                        }
                    }                         
                }
                else
                {
                    //we don't want to check the room abnd therefore valid
                    //checkSurveyQuestion.ValidToEnter = true;

                    //dionx
                    TagValidToEnterQuestion(userSurvey, checkSurveyQuestion, surveyPostCompleteList, project);

                    for (int projectQuestionCounter = 0; projectQuestionCounter < project.SurveyQuestions.Length; projectQuestionCounter++)
                    {
                        CMM.SurveyQuestion projectSurveyQuestion = project.SurveyQuestions[projectQuestionCounter];

                        if (projectSurveyQuestion.SurveyQuestionID == checkSurveyQuestion.SurveyQuestionID)
                        {
                            //dionx projectSurveyQuestion.ValidToEnter = true;
                        }
                    }
                }

                //if we are the question they are at
                if (checkSurveyQuestion.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    break;
                }                                             
            }


            //now loop throug again, if at anytime they don't qualify for a question, before we get to the current one
            //then kick them out
            SurveyQuestion previousQuestion = new SurveyQuestion();

            for (int questionCounter = 0; questionCounter < userSurveyQuestionOrder.Length; questionCounter++)
            {
                int surveyQuestionID = Functions.cmm_cint(userSurveyQuestionOrder[questionCounter]);

                //  SurveyQuestion checkSurveyQuestion = project.SurveyQuestions[questionCounter];
                SurveyQuestion checkSurveyQuestion = CMM.SurveyQuestion.Find(project.SurveyQuestions, surveyQuestionID);

                if ((!checkSurveyQuestion.ValidToEnter) && (string.IsNullOrEmpty(questionToAnswer)))
                {
                    if (checkSurveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_FG_DAY_SESSION)
                    {

                        if (checkSurveyQuestion.FocusGroupRequiredPost)
                        {
                            questionToAnswer = QuestionName(checkSurveyQuestion);
                        }
                    }
                }

                if (checkSurveyQuestion.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    if (checkSurveyQuestion.ValidToEnter)
                    {
                        return true;
                    }

                   //otherwise return whatever the previous quesiton was
                    return previousQuestion.ValidToEnter;
                }

                if (!checkSurveyQuestion.ValidToEnter)
                {
                    return false;
                }

                previousQuestion = checkSurveyQuestion;

            }

            return validToEnterThread;
        }

        public static SurveyQuestion GetSurveyQuestionToAsk_2024(int surveyQuestionID, Project project, UserSurvey userSurvey)
        {
            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();
            CMM.SurveyQuestion[] surveyQuestionList = null;

            if (userSurvey.UserSurveyID > 0)
            {
                userSurvey.LoadSurveyQuestions(project);
                surveyQuestionList = userSurvey.SurveyQuestion;
            }
            else
            {
                surveyQuestionList = project.SurveyQuestions;
            }

            for (int questionCounter = 0; questionCounter < surveyQuestionList.Length; questionCounter++)
            {
                if (surveyQuestionList[questionCounter].SurveyQuestionID == surveyQuestionID)
                {
                    surveyQuestion = surveyQuestionList[questionCounter];
                    break;
                }
            }

            bool childSurveyQuestions = false; // HasChildQuestions(project, surveyQuestion);
         
            //if there are no child questions, then return the current question
            if (!childSurveyQuestions)
            {
                return surveyQuestion;
            }
         
            //we have children
            if ((childSurveyQuestions) && (!surveyQuestion.FocusGroupHasData))
            {
                return surveyQuestion;
            }
            //cget the children
            SurveyQuestion[] childSurveyQuestionList = DION_DELETChildQuestions(project, surveyQuestion);
            for (int childCounter = 0; childCounter < childSurveyQuestionList.Length; childCounter++)
            {
                SurveyQuestion childSurveyQuestion = childSurveyQuestionList[childCounter];
                if (!childSurveyQuestion.FocusGroupHasData)
                {
                    bool validated = ResearchFM.ValidateOptionsSurveyQuestion(userSurvey, project, childSurveyQuestion);
                    if (validated)
                    {
                        surveyQuestion = childSurveyQuestion;
                        break;
                    }
                    
                }                               
            }

            return surveyQuestion;
        }
        /****************************************************************************/
        /* UserSurvey Messages */
        /****************************************************************************/
            
    
        public static string WriteMessage_2024(int messageID, CMM.UserSurvey userSurvey = null)
        {
            ///dion clean up
            CMM.Messages message = new CMM.Messages(messageID);
            string returnMessage = "";
            int surveyLanguage = 0;
            int userTypeID = GetUserType_2024();

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_MODERATOR:                    
                    surveyLanguage = GetLanguage_2024();
                    break;
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                    if (userSurvey == null)
                    {
                        int userSurveyID = GetUserSurveyID_2024();
                        userSurvey = new UserSurvey(userSurveyID);
                    }
                    surveyLanguage = userSurvey.SurveyLanguage;
                    break;
            }

            switch (surveyLanguage)
            {
                case CMM.Globals.LANGUAGE_SPANISH:
                    if (!string.IsNullOrEmpty(message.SpanishText))
                    {
                        returnMessage = message.SpanishText;
                    }
                    else
                    {
                        returnMessage = message.EnglishText;
                    }
                    break;
                default:
                    returnMessage = message.EnglishText;
                    break;
            }


            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                    bool showMessageID = WalkThroughShowMessageID();
                    if (showMessageID)
                    {
                        returnMessage = "MSG #" + message.MessageID + ": " + returnMessage;
                    }
                    break;
            }
            

            return returnMessage;
        }
       
       
        /****************************************************************************/
        /* Loading Emails and Sending */
        /****************************************************************************/


        public static string SendEmails()
        {
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            CMM.Project project = new CMM.Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            string emailSubject = Functions.FormData("EmailSubject");
            string emailBody = Functions.FormData("EmailBody");
            string emailPurpose = Functions.FormData("EmailPurpose");
            int sendEmailCopy = Functions.cmm_cint(Functions.FormData("SendEmailCopy"));
            int surveyRoomID = CMM.Functions.cmm_cint(Functions.FormData("SurveyRoomID"));
            string userSurveyIDs = CMM.Functions.FormData("UserSurveyID");
            string[] userSurveyList = CMM.Functions.Split(userSurveyIDs);
            int currentUserID = 0;
            CMM.Personnel emailFromUser = new CMM.Personnel();
            bool firstTestEmailSent = false;
            int qualifierProjectID = salesOrder.GetQualifierProjectID();
            CMM.Project qualifierProject = new Project(qualifierProjectID,"all");
            string sendTime = Functions.FormData("SendTime");

            if (string.IsNullOrEmpty(sendTime))
            {
                sendTime = DateTime.Now.ToString();
            }
            if (IsModerator_2024())
            {
                currentUserID = GetUserID_2024();
            }
            else
            {
                currentUserID = CMM.Functions.IntranetUserID();

            }
            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't get project information");
            }
            if (string.IsNullOrEmpty(emailPurpose))
            {
                return CMM.JSON.jsonWrite(false, "Please select a purpose");
            }
            if (string.IsNullOrEmpty(emailSubject))
            {
                return CMM.JSON.jsonWrite(false, "Enter Email Subject for email");
            }
            if (string.IsNullOrEmpty(emailBody))
            {
                return CMM.JSON.jsonWrite(false, "Enter Email Body for email");
            }
            if (string.IsNullOrEmpty(userSurveyIDs))
            {
                return CMM.JSON.jsonWrite(false, "There are no records selected");
            }

            switch (sendEmailCopy)
            {
                case 1: //Project Manager                    
                    emailFromUser = new CMM.Personnel(salesOrder.ProjectManagerID);
                    break;
                case 2: //current User
                    emailFromUser = new CMM.Personnel(currentUserID);
                    break;
                case 3: //none
                    break;
            }

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                int userSurveyID = CMM.Functions.cmm_cint(userSurveyList[counter]);
                UserSurvey userSurvey = new UserSurvey(userSurveyID);
                if (userSurveyID > 0)
                {
                    //get the user
                    CMM.Market market = new Market();
                    UserSurvey qualifierUserSurvey = new UserSurvey(userSurvey.QualifierUserSurveyID);

                    string email = qualifierUserSurvey.GetData(qualifierProject, "vb_email");

                    //create the email
                    Email fgpEmail = new Email(Email.FOCUSGROUP, 0);
                    fgpEmail.To = email;
                    fgpEmail.Subject = emailSubject;
                    fgpEmail.Message = emailBody;

                    //figure out what to put ro the name
                    if (!string.IsNullOrEmpty(emailFromUser.FGPEmailName))
                    {
                        fgpEmail.FromName = emailFromUser.FGPEmailName;
                    }

                    //figure out what email it shoudl come from
                    if (!string.IsNullOrEmpty(emailFromUser.FGPEmailFrom))
                    {
                        fgpEmail.From = emailFromUser.FGPEmailFrom;
                    }

                    //get the project market
                    Station station = new Station(salesOrder.StationID);
                    market = new Market(station.MarketID);
                    fgpEmail.Message = FocusGroupPlatform.UpdateMarketEmailTags(market, fgpEmail.Message);
                    fgpEmail.Subject = FocusGroupPlatform.UpdateMarketEmailTags(market, fgpEmail.Subject);

                  
                    //Create Validation Link
                    string validationLink = FocusGroupPlatform.ValidationLink_2024(userSurvey.UserSurveyID);
                    fgpEmail.Message = UpdateValidationLinkTags(validationLink, fgpEmail.Message);

                
                    //insert validation coe
                    fgpEmail.Message = UpdateVerficationCode(userSurvey, fgpEmail.Message);

                    //update the Project Manager Tag if neccessary
                    fgpEmail.Message = UpdateProjectManagerTags(project, fgpEmail.Message);

                    //Udpate Sales Order Dates
                    fgpEmail.Subject = FocusGroupPlatform.UpdateSalesOrderDateTags(salesOrder, fgpEmail.Subject);
                    fgpEmail.Message = FocusGroupPlatform.UpdateSalesOrderDateTags(salesOrder, fgpEmail.Message);

                    //do some global 
                    fgpEmail.Message = Functions.cmm_replace(fgpEmail.Message, "[EMAIL]", fgpEmail.To);


                    //Udpate Qualifier Dates
                    fgpEmail.Subject = FocusGroupPlatform.UpdateQualifierDateTags(qualifierProject, fgpEmail.Subject);
                    fgpEmail.Message = FocusGroupPlatform.UpdateQualifierDateTags(qualifierProject, fgpEmail.Message);


                    //now do any Global Updates
                    fgpEmail.Message = FocusGroupPlatform.UpdateGlobalTags(salesOrder, project, fgpEmail.Message);
                    fgpEmail.Message = FocusGroupPlatform.UpdateGlobalTags(salesOrder, qualifierProject, fgpEmail.Message);

                    //update the Session Tags
                    fgpEmail.Message = FocusGroupPlatform.UpdateSessionDateTags(project, fgpEmail.Message);




                    //see if we want to copy anyone on it
                    if ((!string.IsNullOrEmpty(emailFromUser.Email)) && (!firstTestEmailSent))
                    {
                        fgpEmail.BCC = emailFromUser.Email;
                        firstTestEmailSent = true;
                    }

                    //send it
                    EmailScheduleLog emailScheduleLog = new EmailScheduleLog();
                    emailScheduleLog.EmailTo = fgpEmail.To;
                    emailScheduleLog.EmailFrom = fgpEmail.From;
                    emailScheduleLog.EmailFromName = fgpEmail.FromName;
                    emailScheduleLog.EmailSubject = fgpEmail.Subject;
                    emailScheduleLog.EmailMessage = fgpEmail.Message;
                    emailScheduleLog.EmailBCC = fgpEmail.BCC;
                    emailScheduleLog.SendTime = sendTime;
                    emailScheduleLog.EmailType = Email.FOCUSGROUP;
                    emailScheduleLog.Add();
                    
                    //   fgpEmail.Send(); //not needed after eschedule log


                    switch (emailPurpose)
                    {
                        case "Invite":
                            userSurvey.Update("InviteEmailSent", "getdate()");
                            break;
                        case "ReInvite":
                            userSurvey.Update("InviteEmailSent", "getdate()");
                            break;
                        case "Reminder":
                            userSurvey.Update("InviteReminderSent", "getdate()");

                            break;
                        case "General":
                            //do nothing
                            break;
                    }

                }
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string EmailPreview()
        {
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            CMM.Project project = new CMM.Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            string emailSubject = Functions.FormData("EmailSubject");
            string emailBody = Functions.FormData("EmailBody");
            int sendEmailCopy = Functions.cmm_cint(Functions.FormData("SendEmailCopy"));
            CMM.Personnel emailFromUser = new CMM.Personnel();
            int currentUserID = 0;

            if (IsModerator_2024())
            {
                currentUserID = GetUserID_2024();
            }
            else
            {
                currentUserID = CMM.Functions.IntranetUserID();
            }

            switch (sendEmailCopy)
            {
                case 1: //Project Manager                    
                    emailFromUser = new CMM.Personnel(salesOrder.ProjectManagerID);
                    break;
                case 2: //current User
                    emailFromUser = new CMM.Personnel(currentUserID);
                    break;
                case 3: //none
                    break;
            }

            //create the email
            Email fgpEmail = new Email(Email.FOCUSGROUP, 0);
            fgpEmail.Subject = emailSubject;
            fgpEmail.Message = emailBody;

            //figure out what to put ro the name
            if (!string.IsNullOrEmpty(emailFromUser.FGPEmailName))
            {
                fgpEmail.FromName = emailFromUser.FGPEmailName;
            }

            //figure out what email it shoudl come from
            if (!string.IsNullOrEmpty(emailFromUser.FGPEmailFrom))
            {
                fgpEmail.From = emailFromUser.FGPEmailFrom;
            }

            //get the project market
            Station station = new Station(salesOrder.StationID);
            Market market = new Market(station.MarketID);
            int userSurveyID = 1;
            string userEmail = "test@email.com";

            fgpEmail.Message = FocusGroupPlatform.UpdateMarketEmailTags(market, fgpEmail.Message);
            fgpEmail.Subject = FocusGroupPlatform.UpdateMarketEmailTags(market, fgpEmail.Subject);            

            //Create Validation Link
            string validationLink = FocusGroupPlatform.ValidationLink_2024(userSurveyID); //UserSurveyID Test = 1
            fgpEmail.Message = UpdateValidationLinkTags(validationLink, fgpEmail.Message);
            

            //update users email
            fgpEmail.Message = UpdateEmailTags(userEmail, fgpEmail.Message);

            //update the Project Manager Tag if neccessary
            fgpEmail.Message = UpdateProjectManagerTags(project, fgpEmail.Message);

            //Udpate Sales Order Dates
            fgpEmail.Subject = FocusGroupPlatform.UpdateSalesOrderDateTags(salesOrder, fgpEmail.Subject);
            fgpEmail.Message = FocusGroupPlatform.UpdateSalesOrderDateTags(salesOrder, fgpEmail.Message);

            //do some global 


            //Udpate Qualifier Dates
            int qualifierProjectID = salesOrder.GetQualifierProjectID();
            Project qualifierProject = new Project(qualifierProjectID, "all");
            fgpEmail.Subject = FocusGroupPlatform.UpdateQualifierDateTags(qualifierProject, fgpEmail.Subject);
            fgpEmail.Message = FocusGroupPlatform.UpdateQualifierDateTags(qualifierProject, fgpEmail.Message);


            //now do any Global Updates
            fgpEmail.Message = FocusGroupPlatform.UpdateGlobalTags(salesOrder, project, fgpEmail.Message);
            fgpEmail.Message = FocusGroupPlatform.UpdateGlobalTags(salesOrder, qualifierProject, fgpEmail.Message);

            //update the Session Tags
            fgpEmail.Message = FocusGroupPlatform.UpdateSessionDateTags(project, fgpEmail.Message);

         //   fgpEmail.GetTemplateHTML();
          //  fgpEmail.Message = fgpEmail.Message.Replace("[OPTOUT]", EmailJob.OptOutLink(userEmail, "html"));
            fgpEmail.Message = fgpEmail.Message.Replace("[SUPPORT]", ResearchFM.ContactSupportLink(0, "", "html"));
            fgpEmail.Message = Functions.HTMLDecode(fgpEmail.Message);

            return fgpEmail.Message;
            
        }


        public static string UpdateMarketEmailTags(Market market, string emailText)
        {
            string possibleOptions = "[PROJECT_MARKET], {PROJECT MARKET}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);            

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, market.FocusGroupMarketName);
                }

            }
            return emailText;
        }

        public static string UpdateUserMarketEmailTags(Market market, string emailText)
        {
            string possibleOptions = "[USER_MARKET], {USER MARKET}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, market.FocusGroupMarketName);
                }

            }
            return emailText;
        }

        public static string UpdateValidationLinkTags(string link, string emailText)
        {
            string possibleOptions = "[FGP_VERIFY_LINK], {FGP_VERIFY_LINK}, [FGP VERIFY LINK], {FGP VERIFY LINK}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);


            //create the html versions
            string htmlLink = "<a href=\"" + link + "\" target=\"_blank\">" + link + "</a>";
               
            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, htmlLink);
                }

            }
            return emailText;
        }
        
        public static string UpdateScreenNameTags(string link, string emailText)
        {
            string possibleOptions = "[FGP_SCREEN_NAME_LINK], {FGP_SCREEN_NAME_LINK}, [FGP SCREEN NAME LINK], {FGP SCREEN NAME LINK}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, link);
                }

            }
            return emailText;
        }

        public static string UpdateVerficationCode(UserSurvey userSurvey, string emailText)
        {
            string possibleOptions = "[VALIDATION_CODE], {VALIDATION_CODE}, [VALIDATION CODE], {VALIDATION CODE}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            userSurvey.UpdateValidationCode();
            
            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, userSurvey.ValidationCode);
                }

            }
            return emailText;
        }
        public static string UpdateLoginLinkTags(string link, string emailText)
        {
            string possibleOptions = "[FGP_LOGIN_LINK], {FGP_LOGIN_LINK}, [FGP LOGIN LINK], {FGP LOGIN LINK}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, link);
                }

            }
            return emailText;
        }
        public static string UpdateEmailTags(string link, string emailText)
        {
            string possibleOptions = "[EMAIL], {EMAIL}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, link);
                }

            }
            return emailText;
        }
        public static string UpdateProjectManagerTags(Project project, string emailText)
        {
            string possibleOptions = "[PROJECT_MANAGER_SIGNATURE], [PROJECT MANAGER SIGNATURE], {PROJECT_MANAGER_SIGNATURE}, {PROJECT MANAGER SIGNATURE}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);


            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            Personnel projectManager = new Personnel(salesOrder.ProjectManagerID);

            //first look for signature
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, projectManager.EmailSignature);
                }
                
            }

            //first look for name
            possibleOptions = "[PROJECT_MANAGER], [PROJECT MANAGER], {PROJECT_MANAGER}, {PROJECT MANAGER}";
            possibleOptionsList = Functions.Split(possibleOptions);
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, projectManager.FGPEmailFrom);
                }

            }
            return emailText;

        }
        public static string UpdateSalesOrderDateTags(SalesOrder salesOrder, string emailText)
        {
            string possibleOptions = "[SO_START_DATE], [SO START DATE], {SO_START_DATE}, {SO START DATE}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);
            
            //first for Start Dates
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string inFieldDate = CMM.Functions.cmm_date(salesOrder.InFieldDate);
                    if (!string.IsNullOrEmpty(inFieldDate))
                    {
                        emailText = Functions.cmm_replace(emailText, findString, inFieldDate);
                    }
                }

            }

            //first look End Dates
            possibleOptions = "[SO_END_DATE], [SO END DATE], {SO_END_DATE}, {SO END DATE}";
            possibleOptionsList = Functions.Split(possibleOptions);
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string outOfFieldDate = CMM.Functions.cmm_date(salesOrder.OutOfFieldDate);
                    if (!string.IsNullOrEmpty(outOfFieldDate))
                    {
                        emailText = Functions.cmm_replace(emailText, findString, outOfFieldDate);
                    }
                    
                }

            }

            //first look date Ranges
            possibleOptions = "[SO_DATE_RANGE], [SO DATE RANGE], {SO_DATE_RANGE}, {SO DATE RANGE}";
            possibleOptionsList = Functions.Split(possibleOptions);
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string inFieldDate = CMM.Functions.cmm_date(salesOrder.InFieldDate);
                    string outOfFieldDate = CMM.Functions.cmm_date(salesOrder.OutOfFieldDate);
                    if ((!string.IsNullOrEmpty(inFieldDate)) && ((!string.IsNullOrEmpty(outOfFieldDate))))
                    {
                        string dateRange = inFieldDate + " - " + outOfFieldDate;

                        emailText = Functions.cmm_replace(emailText, findString, dateRange);
                    }

                }

            }

            return emailText;

        }
        public static string UpdateQualifierDateTags(Project project, string emailText)
        {
            string possibleOptions = "[QUALIFIER_GLOBAL_START_DATE], [QUALIFIER GLOBAL SO START DATE], {QUALIFIER_GLOBAL_START_DATE}, {QUALIFIER GLOBAL SO START DATE}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);

            //first for Start Dates
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string updateData = ResearchFM.UpdateCustomParams(findString, null, null, project);
                    emailText = Functions.cmm_replace(emailText, findString, updateData);                  
                }

            }


            //first look End Dates
            possibleOptions = "[QUALIFIER_GLOBAL_END_DATE], [QUALIFIER GLOBAL SO END DATE], {QUALIFIER_GLOBAL_END_DATE}, {QUALIFIER GLOBAL SO END DATE}";
            possibleOptionsList = Functions.Split(possibleOptions);
            //first for Start Dates
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string updateData = ResearchFM.UpdateCustomParams(findString, null, null, project);
                    emailText = Functions.cmm_replace(emailText, findString, updateData);
                }

            }

            //first look date Ranges
            possibleOptions = "[QUALIFIER_GLOBAL_DATE_RANGE], [QUALIFIER GLOBAL SO DATE RANGE], {QUALIFIER_GLOBAL_DATE_RANGE}, {QUALIFIER GLOBAL SO DATE RANGE}";
            possibleOptionsList = Functions.Split(possibleOptions);
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    string updateData = ResearchFM.UpdateCustomParams(findString, null, null, project);
                    emailText = Functions.cmm_replace(emailText, findString, updateData);
                }

            }

            emailText = ResearchFM.UpdateCustomParams(emailText, null, null, project);

            return emailText;

        }
        public static string UpdateSessionDateTags(Project project, string emailText)
        {
            string possibleOptions = "[SESSION_START_DATE], [SESSION START DATE], {SESSION_START_DATE}, {SESSION START DATE}";
            string[] possibleOptionsList = Functions.Split(possibleOptions);
            string sessionStartDate = FocusGroupPlatform.SessionStartDate(project);
            string sessionEndDate = FocusGroupPlatform.SessionEndDate(project);

            //first for Start Dates
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {                    
                    emailText = Functions.cmm_replace(emailText, findString, CMM.Functions.ConvertDateTime(sessionStartDate));
                }

            }

            //first look End Dates
            possibleOptions = "[SESSION_END_DATE], [SESSION END DATE], {SESSION_END_DATE}, {SESSION END DATE}";
            possibleOptionsList = Functions.Split(possibleOptions);
            //first for Start Dates
            for (int counter = 0; counter < possibleOptionsList.Length; counter++)
            {
                string findString = CMM.Functions.cmm_cstr(possibleOptionsList[counter]);
                if (!string.IsNullOrEmpty(findString))
                {
                    emailText = Functions.cmm_replace(emailText, findString, CMM.Functions.ConvertDateTime(sessionEndDate));
                }

            }
                       
            return emailText;

        }
        public static string UpdateGlobalTags(SalesOrder salesOrder, Project project, string checkText)
        {

            try
            {
                //let's check the Session Count
                if (Functions.cmm_stringExists(checkText, "[FG_SESSION_COUNT]"))
                {
                    if (salesOrder == null)
                    {
                        salesOrder = new SalesOrder(project.SalesOrderID);
                    }
                    checkText = Functions.cmm_replace(checkText, "[FG_SESSION_COUNT]", salesOrder.FocusGroupSessions);
                }

                if (Functions.cmm_stringExists(checkText, "[FG_SESSION_TIMEOUT]"))
                {
                    int sessionTimeOut = FocusGroupPlatform.FocusGroupSessionTimeOut();
                    checkText = Functions.cmm_replace(checkText, "[FG_SESSION_TIMEOUT]", sessionTimeOut);
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestion.Copy", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }


            return checkText;
        }

        public static string ValidateGlobalTags(SalesOrder salesOrder, Project project, string checkText)
        {

            //let's check the Session Count
            if (Functions.cmm_stringExists(checkText, "[FG_SESSIONS]"))
            {
                if (salesOrder.FocusGroupSessions == 0)
                {
                    return JSON.jsonWrite(false, "# Of Sessions isn't setup on the Sales Order");
                }                
            }


            return JSON.jsonWrite(true,"");
        }

        public static string HideUnHideRecords()
        {
            int hideType = CMM.Functions.cmm_cint(CMM.Functions.FormData("HideType"));
            string[] userSurveyList = Functions.Split(Functions.FormData("UserSurveyID"));

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                int userSurveyID = CMM.Functions.cmm_cint(userSurveyList[counter]);
                UserSurvey.Update(userSurveyID, "HideRecord", hideType);
            }
            return JSON.jsonWrite(true, "success");
        }
        public static string IgnoreProfileValidation()
        {           
            string[] userSurveyList = Functions.Split(Functions.FormData("UserSurveyID"));

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                int userSurveyID = CMM.Functions.cmm_cint(userSurveyList[counter]);
                UserSurvey.Update(userSurveyID, "IgnoreProfileValidation", true);
            }
            return JSON.jsonWrite(true, "success");
        }
        public static string RemoveUsers()
        {
            string[] userSurveyList = Functions.Split(Functions.FormData("UserSurveyID"));

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                int userSurveyID = CMM.Functions.cmm_cint(userSurveyList[counter]);
                if (userSurveyID > 0)
                {
                    UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);

                    //get the qualifier User SurveyID
                    int qualifierUserSurveyID = userSurvey.QualifierUserSurveyID;
                    int userID = userSurvey.UserID;

                    //this will remove the MOD Guide Record
                    userSurvey.Remove();

                    //then change the Qualifier Record to CMQ
                    UserSurvey.Update(qualifierUserSurveyID, "FinalStatus", "CMQ");
                   
                }                              
            }
            return JSON.jsonWrite(true, "success");
        }

        public static string ResetViewSettings()
        {
            int userID = 0;
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));

            if (IsModerator_2024())
            {
                userID = GetUserID_2024();
            }
            else

            {

                userID = Functions.IntranetUserID();
            }

            FocusGroupPlatformViewSettings.Reset(projectID, userID);
                 return CMM.JSON.jsonWrite(true, "success");
        }
        public static string SaveViewSettings()
        {
            int userID = 0;

            if (IsModerator_2024())
            {
                userID = GetUserID_2024();
            }
            else

            {

                userID= Functions.IntranetUserID();
            }
            FocusGroupPlatformViewSettings saveFocusGroupPlatformViewSettings = new FocusGroupPlatformViewSettings();

            saveFocusGroupPlatformViewSettings.ProjectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            saveFocusGroupPlatformViewSettings.PersonnelID = userID;
            saveFocusGroupPlatformViewSettings.SurveyRoomOptions = Functions.FormData("SurveyRoomID");
            saveFocusGroupPlatformViewSettings.MarketOptions = Functions.FormData("MarketID");            
            saveFocusGroupPlatformViewSettings.FieldOptions = Functions.FormData("FieldOptions");
            saveFocusGroupPlatformViewSettings.SurveyQuestionOptions = Functions.FormData("SurveyQuestionOptions");
            saveFocusGroupPlatformViewSettings.ShowHiddenRecords = Functions.FormData("ShowHiddenRecords");
            saveFocusGroupPlatformViewSettings.ShowValidatedRecords = Functions.FormData("ShowValidatedRecords");
            saveFocusGroupPlatformViewSettings.ShowProfileCreatedRecords = Functions.FormData("ShowProfileCreatedRecords");
            saveFocusGroupPlatformViewSettings.ShowValidRecords = Functions.FormData("ShowValidRecords");
            saveFocusGroupPlatformViewSettings.ShowPostedRecords = Functions.FormData("ShowPostedRecords");
            saveFocusGroupPlatformViewSettings.SurveyPanelOptions = Functions.FormData("SurveyPanelOptions");
            saveFocusGroupPlatformViewSettings.SessionSurveyQuestionID = Functions.FormData("SessionSurveyQuestionID");

            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionID1 = Functions.FormDataNumber("FilterSurveyQuestionID1");
            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionOptionValues1 = Functions.FormData("FilterSurveyQuestionOptionValues1");
            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionID2 = Functions.FormDataNumber("FilterSurveyQuestionID2");
            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionOptionValues2 = Functions.FormData("FilterSurveyQuestionOptionValues2");
            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionID3 = Functions.FormDataNumber("FilterSurveyQuestionID3");
            saveFocusGroupPlatformViewSettings.FilterSurveyQuestionOptionValues3 = Functions.FormData("FilterSurveyQuestionOptionValues3");

            saveFocusGroupPlatformViewSettings.CompleteBySessionSurveyQuestionID = Functions.FormDataNumber("CompleteBySessionSurveyQuestionID");

            saveFocusGroupPlatformViewSettings.Add();
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string SendPersonalMessages()
        {
            string[] userSurveyList = Functions.Split(Functions.FormData("usid"));
            string personalMessage = Functions.FormData("PersonalMessage");

            
                for (int counter = 0; counter < userSurveyList.Length; counter++)
                {
                    int userSurveyID = CMM.Functions.cmm_cint(userSurveyList[counter]);
                    if (userSurveyID > 0)
                    {
                        UserSurvey.Update(userSurveyID, "RespondentMessage", personalMessage);
                        UserSurvey.Update(userSurveyID, "RespondentMessageRead", "");

                    }
                }
            

            return JSON.jsonWrite(true, "success");
        }

        public static UserSurvey[] FilterUsers(UserSurvey[] modUserSurveyList, FocusGroupPlatformViewSettings fgpViewSettings, SurveyMarket[] surveyMarketList)
        {
            UserSurvey[] finalFilteredList = null; ;

            //let's look at rooms first and tag all the records we want to show
            string[] surveyRoomList = Functions.Split(fgpViewSettings.SurveyRoomOptions);
            for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
            {
                int surveyRoomID = Functions.cmm_cint(surveyRoomList[roomCounter]);

                for (int userSurveyCounter = 0; userSurveyCounter < modUserSurveyList.Length; userSurveyCounter++)
                {
                    UserSurvey userSurvey = modUserSurveyList[userSurveyCounter];
                    if (userSurvey.RoomID == surveyRoomID)
                    {
                        userSurvey.FocusGroupStatsShowRecord = true;
                    }
                }
            }
            finalFilteredList = Array.FindAll(modUserSurveyList, x => x.FocusGroupStatsShowRecord == true);

            //if we have survey markets, then let's go through those
            if (surveyMarketList.Length > 0)
            {
                string[] marketList = Functions.Split(fgpViewSettings.MarketOptions);

                //let's reset everyone to false
                for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
                {
                    //we will set everyone to DO NOT SHOW
                    UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                //    User user = new User(userSurvey.UserID);

                    userSurvey.FocusGroupStatsShowRecord = false;

                    //and nto loop through the markets to see
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        int marketID = Functions.cmm_cint(marketList[marketCounter]);
                        
                    }


                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's do hiddne, not hidden
            //after market, split out all the remaining ones to show
            string[] showHiddeOptions = Functions.Split(fgpViewSettings.ShowHiddenRecords);
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                userSurvey.FocusGroupStatsShowRecord = false;

                //and nto loop through the markets to see
                for (int optionCounter = 0; optionCounter < showHiddeOptions.Length; optionCounter++)
                {
                    int optionValue = Functions.cmm_cint(showHiddeOptions[optionCounter]);
                    switch (optionValue)
                    {
                        case 1://non-hdden
                            if (!userSurvey.HideRecord)
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                        case 2://hidden
                            if (userSurvey.HideRecord)
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;

                    }
                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //let's validate only the remaining records
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey modUserSurvey = finalFilteredList[userSurveyCounter];
              //  User user = new User(modUserSurvey.UserID);
                UserSurvey qualifierUserSurvey = new UserSurvey(modUserSurvey.QualifierUserSurveyID);
                //set it it's valid
                modUserSurvey.FocusGroupValidRecord = FocusGroupPlatform.ValidateSurveyProfileData(qualifierUserSurvey);                
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            string[] surveyPanelOptionList = Functions.Split(fgpViewSettings.SurveyPanelOptions);            
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                userSurvey.FocusGroupStatsShowRecord = false;

                //and nto loop through the markets to see
                for (int surveyPanelCounter = 0; surveyPanelCounter < surveyPanelOptionList.Length; surveyPanelCounter++)
                {
                    int surveyPanelID = Functions.cmm_cint(surveyPanelOptionList[surveyPanelCounter]);
                    if (userSurvey.SurveyPanelID == surveyPanelID)
                    {
                        userSurvey.FocusGroupStatsShowRecord = true;
                        break;
                    }
                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's check the valid       
            string[] showValidOptions = Functions.Split(fgpViewSettings.ShowValidRecords);
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                userSurvey.FocusGroupStatsShowRecord = false;

                //and nto loop through the markets to see
                for (int optionCounter = 0; optionCounter < showValidOptions.Length; optionCounter++)
                {
                    int optionValue = Functions.cmm_cint(showValidOptions[optionCounter]);
                    switch (optionValue)
                    {
                        case 1://valid
                            if (userSurvey.FocusGroupValidRecord)
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                        case 2://not valid
                            if (!userSurvey.FocusGroupValidRecord)
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                    }
                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's check the validated    
            string[] showValidatedOptions = Functions.Split(fgpViewSettings.ShowValidatedRecords);
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                userSurvey.FocusGroupStatsShowRecord = false;

                //and nto loop through the markets to see
                for (int optionCounter = 0; optionCounter < showValidatedOptions.Length; optionCounter++)
                {
                    int optionValue = Functions.cmm_cint(showValidatedOptions[optionCounter]);
                    switch (optionValue)
                    {
                        case 1://validated
                            if (!string.IsNullOrEmpty(userSurvey.ValidationDate))
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                        case 2://not validated
                            if (string.IsNullOrEmpty(userSurvey.ValidationDate))
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                    }
                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's check the profile created    
            string[] showProfileCreatedOptions = Functions.Split(fgpViewSettings.ShowProfileCreatedRecords);
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
             //   User user = new User(userSurvey.UserID);

       //         userSurvey.FocusGroupStatsShowRecord = false;

               
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's check the validated    
            string[] showPosteddOptions = Functions.Split(fgpViewSettings.ShowPostedRecords);
            for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
            {
                //we will set everyone to DO NOT SHOW
                UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                userSurvey.FocusGroupStatsShowRecord = false;

                //and nto loop through the markets to see
                for (int optionCounter = 0; optionCounter < showPosteddOptions.Length; optionCounter++)
                {
                    int optionValue = Functions.cmm_cint(showPosteddOptions[optionCounter]);
                    switch (optionValue)
                    {
                        case 1://posted
                            if (userSurvey.TotalPosts > 0)
                            {                               
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                        case 2://not posted
                            if (userSurvey.TotalPosts ==  0)
                            {
                                userSurvey.FocusGroupStatsShowRecord = true;
                            }
                            break;
                    }
                }
            }
            finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            //now let's check the validated   
            if (!string.IsNullOrEmpty(fgpViewSettings.SessionSurveyQuestionID))
            {
                string[] sessionSurveyQuestionOptions = Functions.Split(fgpViewSettings.SessionSurveyQuestionID);
                for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
                {
                    //we will set everyone to DO NOT SHOW
                    UserSurvey userSurvey = finalFilteredList[userSurveyCounter];
                    userSurvey.FocusGroupStatsShowRecord = false;

                    //and nto loop through the markets to see
                    for (int optionCounter = 0; optionCounter < sessionSurveyQuestionOptions.Length; optionCounter++)
                    {
                        int surveyQuestionID = Functions.cmm_cint(sessionSurveyQuestionOptions[optionCounter]);

                        for (int userSessionCounter = 0; userSessionCounter < userSurvey.FocusGroupSession.Length; userSessionCounter++)
                        {
                            FocusGroupSessions userSession = userSurvey.FocusGroupSession[userSessionCounter];
                            if (userSession.SurveyQuestion.SurveyQuestionID == surveyQuestionID)
                            {
                                if (userSession.CompletedSession)
                                {
                                    userSurvey.FocusGroupStatsShowRecord = true;
                                }
                            }
                        }
                    }
                }
                finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            }

            //see if we want to check user survey data
            bool checkUserSurveyData = false;

            if ((fgpViewSettings.FilterSurveyQuestionID1 > 0) || (fgpViewSettings.FilterSurveyQuestionID2 > 0) || (fgpViewSettings.FilterSurveyQuestionID3 > 0))
            {
                checkUserSurveyData = true;
            }
           

            //load all the qualiier data
            if (checkUserSurveyData)
            {
                //dion
                //load all Qualifer Project data


                //let's validate only the remaining records
                for (int userSurveyCounter = 0; userSurveyCounter < finalFilteredList.Length; userSurveyCounter++)
                {
                    UserSurvey modUserSurvey = finalFilteredList[userSurveyCounter];
                    UserSurvey qualifierUserSurvey = new UserSurvey(modUserSurvey.QualifierUserSurveyID);

                    //load the usersurvey data
                    qualifierUserSurvey.LoadSurveyData();
                    if (fgpViewSettings.FilterSurveyQuestionID1 > 0)
                    {
                        string userData = qualifierUserSurvey.GetData(fgpViewSettings.FilterSurveyQuestionID1);

                        bool dataFound = Functions.cmm_stringExists(fgpViewSettings.FilterSurveyQuestionOptionValues1, userData);

                        if (!dataFound)
                        {
                            modUserSurvey.FocusGroupStatsShowRecord = false;

                        }


                    }

                    if (fgpViewSettings.FilterSurveyQuestionID2 > 0)
                    {

                        string userData = qualifierUserSurvey.GetData(fgpViewSettings.FilterSurveyQuestionID2);

                        bool dataFound = Functions.cmm_stringExists(fgpViewSettings.FilterSurveyQuestionOptionValues2, userData);

                        if (!dataFound)
                        {
                            modUserSurvey.FocusGroupStatsShowRecord = false;

                        }
                    }

                    if (fgpViewSettings.FilterSurveyQuestionID3 > 0)
                    {
                        string userData = qualifierUserSurvey.GetData(fgpViewSettings.FilterSurveyQuestionID3);

                        bool dataFound = Functions.cmm_stringExists(fgpViewSettings.FilterSurveyQuestionOptionValues3, userData);

                        if (!dataFound)
                        {
                            modUserSurvey.FocusGroupStatsShowRecord = false;

                        }

                    }
                }

                finalFilteredList = Array.FindAll(finalFilteredList, x => x.FocusGroupStatsShowRecord == true);

            }
            //load the user data


            return finalFilteredList;

        }





        //**********************************************************************
        //    TRANSCRIPTS
        //**********************************************************************
        #region
        public static string DION_DELETE_DownloadFullTranscript(int salesOrderID)
        {
            //dionx - do we need this one?

            /*********************************************************************/
            /* VARIABLES */
            /*********************************************************************/
            #region
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int modGuideProjectID = salesOrder.GetMODGuideProjectID();
            int screenerProjectID = salesOrder.GetScreenerSurveyProjectID();
            //dionxProject screenerProject = new Project(screenerProjectID);
            SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrder.SalesOrderID);
            SurveyPost[] allSurveyPostList = SurveyPost.List(modGuideProjectID);
            CMM.ScreenNames[] screenNameList = CMM.ScreenNames.ListAll();

            CMM.Project modProject = new Project(modGuideProjectID);
            CMM.UserSurvey_UserTag[] userTagList = CMM.UserSurvey_UserTag.List(modProject.ProjectID);

            modProject.LoadUserSurveyRecords();
            modProject.LoadQuestions();

            CMM.UserSurvey[] userSurveyList = modProject.UserSurvey;
            CMM.SurveyQuestion[] surveyQuestionList = modProject.SurveyQuestions;

            int numRooms = 0;

            string fontName = GlobalSettings.GetValue(117);

            //make sure we have the right folder
            string workflowPath = WorkFlow.CreatePath(modProject, "Full Blog Report");

            //dionx - Temporarily
            workflowPath = CMM.Globals.ClientSaveAsPath() + "\\36353\\";

            //initialize some variralbes bor later
            string styleID = "";
            string writeText = "";
            #endregion

            try
            {

                /*********************************************************************/
                /* Loop through all the rooms */
                /*********************************************************************/
                #region
                numRooms = surveyRoomList.Length;
                for (int roomCounter = 0; roomCounter < numRooms; roomCounter++)
                {
                    /************************************************************************/
                    //Build the survey room Name
                    /************************************************************************/
                    SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                    surveyRoom.RoomName = Functions.CleanFileName(surveyRoom.RoomName);
                    surveyRoom.RoomName = Functions.cmm_replace(surveyRoom.RoomName, ":", "-");

                    /************************************************************************/
                    //fileter out post for that room only
                    /************************************************************************/
                    SurveyPost[] surveyPostList = Array.FindAll(allSurveyPostList, x => x.SurveyRoomID == surveyRoom.SurveyRoomID);

                    /************************************************************************/
                    /* Get Reference To Word Class
                    /************************************************************************/
                    string documentPath = workflowPath + surveyRoom.RoomName + "V2.docx";
                    Functions.FileRemove(documentPath);
                    CMM.CMMWord cmmWord = new CMMWord(documentPath);

                    /************************************************************************/
                    /* Get Reference To Word Class
                    /************************************************************************/
                    string titlName = modProject.ProjectNameFull + "\n" + surveyRoom.RoomName;
                    cmmWord.AddTitle(titlName);
                    cmmWord.AddStyle("FOCUS_BLOG_STANDARD");

                    /*********************************************************************/
                    /* Create the styles for each room */
                    /*********************************************************************/
                    //dionx
                    string roomStyleName = "FOCUS_BLOG_STANDARD_" + surveyRoom.SurveyRoomID;
                    CreateRoomStyle(cmmWord, surveyRoom, roomStyleName);

                    /************************************************************************/
                    /* Loop Through all Posts
                    /************************************************************************/
                    for (int postCounter = 0; postCounter < surveyPostList.Length; postCounter++)
                    {
                        /************************************************************************/
                        /* get access to the post
                        /************************************************************************/
                        SurveyPost surveyPost = surveyPostList[postCounter];

                        Console.WriteLine("dionx: " + postCounter);

                        /************************************************************************/
                        /* load variables based on the post
                        /************************************************************************/
                        SurveyQuestion surveyQuestion = CMM.SurveyQuestion.Find(surveyQuestionList, surveyPost.SurveyQuestionID);

                        UserSurvey userSurvey = CMM.UserSurvey.Find(userSurveyList, surveyPost.UserSurveyID);
                        ScreenNames screenName = CMM.ScreenNames.Find(screenNameList, userSurvey.ScreenNameID);
                        CMM.UserSurvey_UserTag userSurveyTag = CMM.UserSurvey_UserTag.Find(userTagList, userSurvey.UserSurveyID);


                        /************************************************************************/
                        //get the quesiton number (ex. 1.2_SessionGreetings, returns 1.2)
                        /************************************************************************/
                        string[] questionLabelList = Functions.Split(surveyQuestion.StoreQuestion, "_");
                        string questionLabel = questionLabelList[0];

                        /************************************************************************/
                        //write the screen name (in bold)
                        /************************************************************************/
                        writeText = screenName.ScreenName + " (" + userSurveyTag.UserTagValue + ") " + questionLabel;
                        cmmWord.WriteText(writeText, roomStyleName, true);


                        /************************************************************************/
                        //figure out where to start with the WriteText
                        /************************************************************************/
                        styleID = "PostStyle";
                        if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
                        {
                            writeText = surveyPost.PostTextFormatted;
                        }
                        else
                        {
                            writeText = surveyPost.PostText;
                        }

                        /************************************************************************/
                        //let's format the write text and get rid of HTML
                        /************************************************************************/
                        writeText = Functions.HTMLDecode(writeText);
                        writeText = Functions.cmm_text_moderator_notes(writeText);

                        /************************************************************************/
                        //if we have some MEDIA FILE
                        /************************************************************************/
                        if (!string.IsNullOrEmpty(surveyPost.MediaFileName))
                        {
                            if (!string.IsNullOrEmpty(writeText))
                            {
                                writeText += "<br>";
                            }
                            writeText += "Media File: " + SurveyPostUpload.FullMediaFileURLUploadPath(surveyPost.SurveyPostID, surveyPost.MediaFileName);
                        }

                        /************************************************************************/
                        //Let's write everythign out
                        /************************************************************************/
                        cmmWord.WriteText(writeText, "", true);
                    }

                    /************************************************************************/
                    /* Save the file
                    /************************************************************************/
                    cmmWord.Save();
                }
                #endregion
            }
            catch (Exception ex)
            {
                return "There was a problem: " + ex.Message;
            }

            return "Files are located here: " + workflowPath;
        }
        public static string DownloadTranscript(int salesOrderID = 0)
        {
            //**********************************************************************
            //this is called from blog.research.fm
            //**********************************************************************

            //**********************************************************************
            //Initialize Settings From Web Page
            //**********************************************************************
            #region
            if (salesOrderID == 0)
            {
                salesOrderID = CMM.Functions.cmm_cint(Functions.FormData("SalesOrderID"));
            }
            int moderatorType = CMM.Functions.cmm_cint(Functions.FormData("ModeratorType")); //0 - all, 1-none, 2-specific
            string moderatorSpecificList = Functions.FormData("ModeratorID");

            int userSurveyType = CMM.Functions.cmm_cint(Functions.FormData("UserSurveyType")); //0 - all, 1-specific
            string userSurveySpecificList = Functions.FormData("UserSurveyID");

            int surveyRoomType = CMM.Functions.cmm_cint(Functions.FormData("SurveyRoomType")); //0 - one file, 1-seperate files
            string surveyRoomSpecificList = Functions.FormData("SurveyRoomID");

            bool removeRoomHeader = Functions.FormDataBool("RemoveRoomHeader");
            bool removeScreenNames = Functions.FormDataBool("RemoveScreenNames");
            bool removeScreenInfo = Functions.FormDataBool("RemoveScreenInfo");

            bool removeResponseListAnswers = Functions.FormDataBool("RemoveResponseListAnswers");
            bool removeQuestionHeader = Functions.FormDataBool("RemoveQuestionHeader");
            bool removeQuestionText = Functions.FormDataBool("RemoveQuestionText");

            int userID = FocusGroupPlatform.GetUserID_2024();
            if (userID == 0)
            {
                userID = Functions.IntranetUserID();
            }
            #endregion


            //**********************************************************************
            //Initialize Variables
            //**********************************************************************
            #region
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int projectID = salesOrder.GetMODGuideProjectID();
            Project project = new Project(projectID, "all");
            SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrder.SalesOrderID);
            SurveyPost[] allSurveyPostList = SurveyPost.List(projectID);
            CMM.UserSurvey_UserTag[] userTagList = CMM.UserSurvey_UserTag.List(projectID);
            #endregion


            //**********************************************************************
            //Setup the Folder, FileName, and word Doc
            //**********************************************************************
            #region
            string fileName = salesOrder.SalesOrderName;
            fileName = Functions.cmm_replace(fileName, "/", "_");
            fileName = Functions.cmm_replace(fileName, "\\", "_");
            fileName += "_Transcript.docx";
            string pdfFileName = Functions.cmm_replace(fileName, ".docx", ".pdf");
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath();
            fullDownloadFilePath += "Transcript\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += userID + "\\";
            Functions.DirectoryCreate(fullDownloadFilePath);

            fullDownloadFilePath += fileName;
            string pdfFullDownloadPath = fullDownloadFilePath + pdfFileName;

            //**********************************************************************
            //remove existing files
            //**********************************************************************
            Functions.FileRemove(fullDownloadFilePath);
            Functions.FileRemove(pdfFullDownloadPath);

            //**********************************************************************
            //get reference to the word document
            //**********************************************************************
            CMM.CMMWord cmmWord = new CMMWord(fullDownloadFilePath);
            #endregion

            //**********************************************************************
            //Loop through each question in the project list
            //**********************************************************************
            #region
            try
            {
                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {

                    SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                    //only if it's nota session question
                    if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_FG_DAY_SESSION)
                    {
                        //**********************************************************************
                        //let's filter out question posts
                        //**********************************************************************
                        SurveyPost[] surveyPostList = Array.FindAll(allSurveyPostList, x => x.SurveyQuestionID == surveyQuestion.SurveyQuestionID);

                        //**********************************************************************
                        //write out the Question Text
                        //**********************************************************************
                        #region

                        if (!removeQuestionHeader)
                        {
                            string questionHeader = Functions.cmm_replace(surveyQuestion.StoreQuestion, "_", " ");
                            cmmWord.WriteText(questionHeader, "FOCUS_BLOG_QUESTION_HEADER", true);
                        }


                        if (!removeQuestionText)
                        {
                            string questionText = surveyQuestion.EnglishText;
                            questionText = Functions.HTMLDecode(questionText);
                            cmmWord.WriteText(questionText, "FOCUS_BLOG_QUESTION_TEXT", true);
                        }

                        #endregion

                        //**********************************************************************
                        //loop through each room
                        //**********************************************************************
                        for (int surveyRoomCounter = 0; surveyRoomCounter < surveyRoomList.Length; surveyRoomCounter++)
                        {
                            //**********************************************************************
                            //get the room information
                            //**********************************************************************
                            SurveyRoom surveyRoom = surveyRoomList[surveyRoomCounter];

                            //**********************************************************************
                            //filter out rooms and see if we want to print it
                            //**********************************************************************
                            bool showRoom = Functions.cmm_findValue(surveyRoom.SurveyRoomID, surveyRoomSpecificList);

                            //**********************************************************************
                            //if we want to do that room
                            //**********************************************************************
                            if (showRoom)
                            {
                                //**********************************************************************
                                //build the room style
                                //**********************************************************************
                                string roomStyleName = "FOCUS_BLOG_STANDARD_" + surveyRoom.SurveyRoomID;
                                CreateRoomStyle(cmmWord, surveyRoom, roomStyleName);

                                //**********************************************************************
                                //write out the Room Text
                                //**********************************************************************
                                #region
                                if (!removeRoomHeader)
                                {
                                    cmmWord.WriteText(surveyRoom.RoomName, "FOCUS_BLOG_ROOM_NAME", true);
                                }
                                #endregion

                                //**********************************************************************
                                //let's filter out question posts
                                //**********************************************************************
                                SurveyPost[] surveyRoomPost = Array.FindAll(surveyPostList, x => x.SurveyRoomID == surveyRoom.SurveyRoomID);
                                for (int postCounter = 0; postCounter < surveyRoomPost.Length; postCounter++)
                                {
                                    //**********************************************************************
                                    //get reference to the survey Post
                                    //**********************************************************************
                                    SurveyPost surveyPost = surveyRoomPost[postCounter];
                                    bool showPost = true;

                                    //**********************************************************************
                                    //let's check if it's a moderator post
                                    //**********************************************************************
                                    switch (moderatorType)
                                    {
                                        case 0: //all moderator post
                                            showPost = true;
                                            break;
                                        case 1: //no post
                                            if (surveyPost.ModeratorID > 0)
                                            {
                                                showPost = false;
                                            }
                                            break;
                                        case 2: //specific moderator
                                                //if not found
                                            if (surveyPost.ModeratorID > 0)
                                            {
                                                if (!Functions.cmm_findValue(surveyPost.ModeratorID, moderatorSpecificList))
                                                {
                                                    showPost = false;
                                                }
                                            }
                                            break;
                                    }

                                    //**********************************************************************
                                    //filter out users
                                    //**********************************************************************
                                    switch (userSurveyType)
                                    {
                                        case 0: //all users
                                            break;
                                        case 1: //specific users
                                            if (!Functions.cmm_findValue(surveyPost.UserSurveyID, userSurveySpecificList))
                                            {
                                                showPost = false;
                                            }
                                            break;
                                    }

                                    if (surveyPost.FollowUpSurveyPostID != 0)
                                    {
                                        showPost = false;
                                    }
                                    if (showPost)
                                    {
                                        WritePost(cmmWord, userTagList, surveyRoom, surveyPost, surveyRoomPost, 0, roomStyleName);
                                    }

                                }
                            }
                        }
                    }
                }
                //**********************************************************************
                //save the file as Word and PDF
                //**********************************************************************
                cmmWord.Save(true);


                //**********************************************************************
                //send out the email
                //**********************************************************************
                #region
                Personnel personnel = new Personnel(userID);
                CMM.Email email = new Email(Email.INTRANET);

                email.From = personnel.Email;
                email.To = personnel.Email;
                email.Subject = "Transcript File: " + salesOrder.SalesOrderName;
                email.Message = "Here are your files<br><br>";
                string attachmmentList = cmmWord.SaveFileName + ";" + cmmWord.PDFSaveFileName;
                email.AttachmentLocation = attachmmentList;
                email.Send();
                #endregion

                string returnValue = "Your Transcripts Are Complete and will be emailed to you";
                return returnValue;
            }
            catch (Exception ex)
            {
                Personnel personnel = new Personnel(userID);
                CMM.Email email = new Email(Email.INTRANET);

                email.From = personnel.Email;
                email.To = personnel.Email;
                email.Subject = "Transcript File: " + project.ProjectNameFull + "-ERROR";
                email.Message = "There was problem creating your file.<br>Please contact Dion";
                email.Message += "<br><br><strong>ERROR MESSAGE: " + ex.Message;
                email.Send();
                return "There was a problem: " + ex.Message;
            }
            #endregion
        }

        public static void WritePost(CMM.CMMWord cmmWord, CMM.UserSurvey_UserTag[] userTagList, SurveyRoom surveyRoom, SurveyPost surveyPost, SurveyPost[] surveyPostList, int loopCounter, string roomStyleName)
        {
            bool removeResponseListAnswers = Functions.FormDataBool("RemoveResponseListAnswers");
            bool removeScreenNames = Functions.FormDataBool("RemoveScreenNames");
            bool removeScreenInfo = Functions.FormDataBool("RemoveScreenInfo");


            string screenNameText = "";
            string userTagData = "";
            string writeText = "";
            int indenentValue = 0;
            string fontName = GlobalSettings.GetValue(117);

            indenentValue =  loopCounter;

           
            if (surveyPost.ModeratorID > 0)
            {
                Personnel moderator = new Personnel(surveyPost.ModeratorID);
                screenNameText = "Moderator: " + moderator.Name;
                writeText = screenNameText;

                cmmWord.WriteText(writeText, roomStyleName, true, indenentValue);
            }

            if (surveyPost.ObserverID > 0)
            {
                Personnel observer = new Personnel(surveyPost.ObserverID);
                screenNameText = "Observer: " + observer.Name;
                writeText = screenNameText;

                cmmWord.WriteText(writeText, roomStyleName, true, indenentValue);
            }

            if (surveyPost.ProjectManagerID > 0)
            {
                Personnel projectManager = new Personnel(surveyPost.ProjectManagerID);
                screenNameText = "Project Manager: " + projectManager.Name;
                writeText = screenNameText;

                cmmWord.WriteText(writeText, roomStyleName, true, indenentValue);
            }

            if (surveyPost.UserSurveyID > 0)
            {
                UserSurvey userSurvey = new CMM.UserSurvey(surveyPost.UserSurveyID);

                if (!removeScreenNames)
                {
                    ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
                    screenNameText = screenName.ScreenName;
                }

                if (!removeScreenInfo)
                {
                    CMM.UserSurvey_UserTag userSurveyTag = CMM.UserSurvey_UserTag.Find(userTagList, userSurvey.UserSurveyID);
                    userTagData = userSurveyTag.UserTagValue;
                }


                writeText = screenNameText;
                if (!string.IsNullOrEmpty(writeText))
                {
                    if (!string.IsNullOrEmpty(userTagData))
                    {
                        writeText += " (" + userTagData + ")";
                    }
                }
                else
                {
                    writeText = userTagData;
                }

                if (!string.IsNullOrEmpty(writeText))
                {

                    cmmWord.WriteText(writeText, roomStyleName, true, indenentValue);

                }
            }


            if (!string.IsNullOrEmpty(surveyPost.PostTextFormatted))
            {
                writeText = surveyPost.PostTextFormatted;
            }
            else
            {
                writeText = surveyPost.PostText;
            }

            //let's format the write text and get rid of HTML
            writeText = Functions.HTMLDecode(writeText);
            writeText = Functions.cmm_text_moderator_notes(writeText);

            if (!string.IsNullOrEmpty(surveyPost.MediaFileName))
            {
                if (!string.IsNullOrEmpty(writeText))
                {
                    writeText += "<br>";
                }

                writeText += "Media File: " + SurveyPostUpload.FullMediaFileURLUploadPath(surveyPost.ProjectID, surveyPost.MediaFileName);
            }


            bool showPost = true;
            if ((removeResponseListAnswers) && (surveyPost.DataAnswer))
            {
                SurveyQuestion surveyQuestion = new SurveyQuestion(surveyPost.SurveyQuestionID);
                SurveyQuestionType surveyQuestionType = new SurveyQuestionType(surveyQuestion.SurveyQuestionTypeID);

                if (surveyQuestionType.HasResponseList)
                {
                    showPost = false;
                }
            }

            if (showPost)
            {
                if (!string.IsNullOrEmpty(writeText))
                {
                    writeText = "\n" + writeText;
                    cmmWord.WriteText(writeText, "FOCUS_BLOG_STANDARD", false, indenentValue);
                }
            }

            //let's filter out
            //let's filter out question posts
            SurveyPost[] filterSurveyPost = Array.FindAll(surveyPostList, x => x.FollowUpSurveyPostID == surveyPost.SurveyPostID);
            loopCounter++;
            for (int surveyPostCounter = 0; surveyPostCounter < filterSurveyPost.Length; surveyPostCounter++)
            {
                SurveyPost currentSurveyPost = filterSurveyPost[surveyPostCounter];
                WritePost(cmmWord, userTagList, surveyRoom, currentSurveyPost, filterSurveyPost, loopCounter, roomStyleName);
            }

        }

        public static void CreateRoomStyle(CMM.CMMWord cmmWord, CMM.SurveyRoom surveyRoom, string roomStyleName)
        {
            /*********************************************************/
            //check if style exists
            /*********************************************************/
            bool styleExists = CMMWord.Styles.StyleExists(cmmWord.CMMWordDocument, roomStyleName);

            if (styleExists)
            {
                return;
            }
            CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle("FOCUS_BLOG_STANDARD");
            CMM.CMMWord.Styles cmmStyle = CMM.CMMWord.Styles.CreateStyleFromDocumentStyle(adminDocumentStyle);
            System.Drawing.Color fontColor = AdminColor.ColorFromHex(surveyRoom.RoomFontColor);

            /*********************************************************/
            //convert it to Word Documetn Style and add it to the document
            /*********************************************************/
            GrapeCity.Documents.Word.Style gcWordStyle = cmmWord.CMMWordDocument.Styles.Add(roomStyleName, GrapeCity.Documents.Word.StyleType.Character);


            //**********************************************************************
            //set other font settings
            //**********************************************************************
            gcWordStyle.Font.Size = cmmStyle.FontSize;
            gcWordStyle.Font.Bold = cmmStyle.FontBold;


            if (cmmStyle.Underline)
            {
                gcWordStyle.Font.Underline = GrapeCity.Documents.Word.Underline.Single;
            }

            System.Drawing.Color newFontColor = System.Drawing.Color.FromArgb(fontColor.R, fontColor.G, fontColor.B);

            gcWordStyle.Font.Color.RGB = newFontColor;

            CMM.AdminFont adminFont = new CMM.AdminFont(cmmWord.DefaultFontID);
            gcWordStyle.Font.Name = adminFont.AdminFontName;

        }
        #endregion
        //**********************************************************************
        //    HEAT MAPS
        //**********************************************************************
        #region
        public static string DownloadHeatMap()
        {
            string fontName = GlobalSettings.GetValue(117);
            int salesOrderID = CMM.Functions.cmm_cint(Functions.FormData("SalesOrderID"));
         
            int userSurveyType = CMM.Functions.cmm_cint(Functions.FormData("UserSurveyType")); //0 - all, 1-specific
            string userSurveySpecificList = Functions.FormData("UserSurveyID");

            int surveyRoomType = CMM.Functions.cmm_cint(Functions.FormData("SurveyRoomType")); //0 - one file, 1-seperate files
            string surveyRoomSpecificList = Functions.FormData("SurveyRoomID");
            
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            int projectID = salesOrder.GetMODGuideProjectID();
            Project project = new Project(projectID, "all");
            SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrder.SalesOrderID);
            SurveyPost[] allSurveyPostList = SurveyPost.List(projectID);

            string fileName = salesOrder.SalesOrderName;
            string subFolder = "";
            int userID = 0;
            //if This is a moderator request, then get the ModeratorID
            #region
            if (FocusGroupPlatform.IsModerator_2024())
            {
                userID = FocusGroupPlatform.GetUserID_2024();
            }
            else
            {
                //otherwise get the INtranet USerID
                userID = Functions.IntranetUserID();
            }
            #endregion
            //clean it up
            fileName = Functions.cmm_replace(fileName, "/", "_");
            fileName = Functions.cmm_replace(fileName, "\\", "_");
            //add userID and ModeratorNotes
            fileName += " HeatMap.docx";
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath();
            fullDownloadFilePath += "HeatMap\\";
            subFolder = "HeatMap\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            fullDownloadFilePath += userID + "\\";
            subFolder += userID + "\\";
            Functions.DirectoryCreate(fullDownloadFilePath);
            //  fullDownloadFilePath += fileName;

            //make sure we have the right folder
            //   string workflowPath = WorkFlow.CreatePath(screenerProject, "Full Blog Report");
            //initialize some variralbes bor later
            
            string writeText = "";

            UserSurvey[] userSurveyList = CMM.FocusGroupPlatform.ListOfUserSurveys(projectID);
            userSurveyList = CMM.FocusGroupPlatform.FilterPostedUserSurveys(project.ProjectID, userSurveyList);
            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = userSurveyList[counter];
                userSurvey.LoadSurveyData();

            }

            //get the UserID
            RunProperties runProperties = null;
            string documentPath = "";
            try
            {
                documentPath = fullDownloadFilePath + fileName;
                //fileter out room surveyPost

                using (WordprocessingDocument wordDocument = WordprocessingDocument.Create(documentPath, WordprocessingDocumentType.Document))
                {
                    // Add a main document part. 
                    MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();
                    // Create the document structure and add some text.
                    mainPart.Document = new Document();
                    Body body = mainPart.Document.AppendChild(new Body());

                    for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                        HeatMap[] heatMapDataList = null;
                        bool showQuestion = false;
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                            case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                            case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                                showQuestion = true;
                                heatMapDataList = HeatMap.ListBySurveyQuestion(surveyQuestion.SurveyQuestionID);
                                break;
                            case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                            
                                showQuestion = true;
                                break;

                        }
                        //only if it's nota session question
                        if (showQuestion)
                        {
                            //write out the Question Text
                            #region

                            switch (surveyQuestion.SurveyQuestionTypeID)
                            {
                                case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                                    //                                    if (Media.SurveyMediaFileExits(surveyQuestion.ProjectID, surveyQuestion.MediaFile))
                                    //                                  {
                                    //                                    ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Jpeg);
                                    //                                  string mediaFile = Media.SurveyMediaProjectPath(surveyQuestion.ProjectID) + "\\" + surveyQuestion.MediaFile;
                                    //                                using (FileStream stream = new FileStream(mediaFile, FileMode.Open))
                                    //                              {
                                    //                                imagePart.FeedData(stream);
                                    //                          }
                                    //                    }

                                    break;

                            }


                            Paragraph para = body.AppendChild(new Paragraph());
                            Run run = para.AppendChild(new Run());




                            run = para.AppendChild(new Run());
                            runProperties = new RunProperties();
                            runProperties.Bold = new Bold();
                            runProperties.Color = new Color();
                            runProperties.FontSize = new FontSize();
                            runProperties.FontSize.Val = "24";
                            runProperties.RunFonts = new RunFonts();
                            runProperties.RunFonts.Ascii = fontName;
                            run.AppendChild(runProperties);
                            run.AppendChild(new Text(Functions.cmm_replace(surveyQuestion.StoreQuestion, "_", " ")));
                            run.AppendChild(new Break());

                            run = para.AppendChild(new Run());
                            runProperties = new RunProperties();
                            runProperties.Color = new Color();
                            runProperties.FontSize = new FontSize();
                            runProperties.FontSize.Val = "18";
                            runProperties.RunFonts = new RunFonts();
                            runProperties.RunFonts.Ascii = fontName;
                            run.AppendChild(runProperties);
                            writeText = surveyQuestion.EnglishText;
                            writeText = Functions.HTMLDecode(writeText);
                            writeText = Functions.cmm_replace(writeText, "<p>", "");
                            writeText = Functions.cmm_replace(writeText, "</p>", "|");
                            writeText = Functions.cmm_replace(writeText, "<br>", "|");
                            writeText = Functions.cmm_replace(writeText, "<br/>", "|");
                            writeText = Functions.cmm_replace(writeText, "<br />", "|");
                            writeText = Functions.cmm_replace(writeText, "<strong>", "");
                            writeText = Functions.cmm_replace(writeText, "</strong>", "");
                            string[] writeTextLine = Functions.Split(writeText, "|");
                            for (int lineCount = 0; lineCount < writeTextLine.Length; lineCount++)
                            {
                                writeText = writeTextLine[lineCount];
                                run.AppendChild(new Text(writeText));
                                run.AppendChild(new Break());
                            }
                            #endregion

                            for (int surveyRoomCounter = 0; surveyRoomCounter < surveyRoomList.Length; surveyRoomCounter++)
                            {
                                bool showRoom = true;
                                SurveyRoom surveyRoom = surveyRoomList[surveyRoomCounter];

                                //filter out rooms
                                showRoom = Functions.cmm_findValue(surveyRoom.SurveyRoomID, surveyRoomSpecificList);

                                //if we want to do that room
                                if (showRoom)
                                {
                                    //write out the Room Text
                                    #region
                                    para = body.AppendChild(new Paragraph());
                                    run = para.AppendChild(new Run());
                                    runProperties = new RunProperties();
                                    runProperties.Bold = new Bold();
                                    runProperties.Color = new Color();
                                    runProperties.FontSize = new FontSize();
                                    runProperties.FontSize.Val = "24";
                                    runProperties.RunFonts = new RunFonts();
                                    runProperties.RunFonts.Ascii = fontName;
                                    run.AppendChild(runProperties);
                                    run.AppendChild(new Text(surveyRoom.RoomName));
                                    run.AppendChild(new Break());

                                    #endregion

                                    switch (surveyQuestion.SurveyQuestionTypeID)
                                    {
                                        case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                                        case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                                        case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                                            //let's filter out question posts
                                            HeatMap[] heatMapFilteredList = Array.FindAll(heatMapDataList, x => x.RoomID == surveyRoom.SurveyRoomID);
                                            for (int heatMapCounter = 0; heatMapCounter < heatMapFilteredList.Length; heatMapCounter++)
                                            {
                                                bool showData = true;
                                                HeatMap heatMap = heatMapFilteredList[heatMapCounter];

                                                //filter out users
                                                switch (userSurveyType)
                                                {
                                                    case 0: //all users
                                                        break;
                                                    case 1: //specific users
                                                        if (!Functions.cmm_findValue(heatMap.UserSurveyID, userSurveySpecificList))
                                                        {
                                                            showData = false;
                                                        }
                                                        break;
                                                }

                                                if (showData)
                                                {
                                                    string screenNameText = "";
                                                    string userTagData = "";
                                                    para = body.AppendChild(new Paragraph());
                                                    if (heatMap.UserSurveyID > 0)
                                                    {
                                                        UserSurvey userSurvey = new CMM.UserSurvey(heatMap.UserSurveyID);
                                                        //   User user = new User(userSurvey.UserID);
                                                        ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
                                                        screenNameText = screenName.ScreenName;
                                                        userTagData = SurveyPostUserTag.WriteOutUserTagData(userSurvey);
                                                        writeText = screenNameText + " (" + userTagData + ")";

                                                        run = para.AppendChild(new Run());
                                                        runProperties = new RunProperties();

                                                        runProperties.Bold = new Bold();
                                                        runProperties.Color = new Color();
                                                        runProperties.Color.Val = surveyRoom.RoomFontColor; ;
                                                        runProperties.FontSize = new FontSize();
                                                        runProperties.FontSize.Val = "18";
                                                        runProperties.RunFonts = new RunFonts();
                                                        runProperties.RunFonts.Ascii = fontName;
                                                        runProperties.Shading = new Shading();
                                                        if (!surveyRoom.RoomBackGroundColorNone)
                                                        {
                                                            runProperties.Shading.Fill = surveyRoom.RoomBackGroundColor;
                                                        }
                                                        runProperties.Shading.Val = ShadingPatternValues.Clear;
                                                        runProperties.Shading.Color = "Automatic";
                                                        run.AppendChild(runProperties);
                                                        run.AppendChild(new Text(writeText));
                                                        run.AppendChild(new Break());


                                                        switch (surveyQuestion.SurveyQuestionTypeID)
                                                        {
                                                            case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                                                                switch (heatMap.LikeDislike)
                                                                {
                                                                    case 1: //like
                                                                        writeText = "Good: ";
                                                                        break;
                                                                    case 0: //bad
                                                                        writeText = "Bad: ";
                                                                        break;
                                                                }
                                                                writeText += "(" + heatMap.XPoint + "," + heatMap.YPoint + ") " + heatMap.Comment;
                                                                break;
                                                            case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                                                            case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                                                                switch (heatMap.LikeDislike)
                                                                {
                                                                    case 1: //like
                                                                        writeText = "Good: ";
                                                                        break;
                                                                    case 0: //bad
                                                                        writeText = "Bad: ";
                                                                        break;
                                                                }
                                                                writeText += heatMap.TimeLoc + "sec: " + heatMap.Comment;
                                                                break;

                                                        }

                                                        run = para.AppendChild(new Run());
                                                        runProperties = new RunProperties();
                                                        runProperties.FontSize = new FontSize();
                                                        runProperties.FontSize.Val = "18";
                                                        runProperties.RunFonts = new RunFonts();
                                                        runProperties.RunFonts.Ascii = fontName;
                                                        run.AppendChild(runProperties);

                                                        //let's format the write text and get rid of HTML
                                                        writeText = Functions.HTMLDecode(writeText);
                                                        writeText = Functions.cmm_text_moderator_notes(writeText);
                                                        run.AppendChild(new Text(writeText));
                                                        run.AppendChild(new Break());

                                                    }





                                                }


                                            }
                                            break;
                                        case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                                       
                                            UserSurvey[] userSurveyFilteredList = Array.FindAll(userSurveyList, x => x.RoomID == surveyRoom.SurveyRoomID);
                                            for (int userSurveyCounter = 0; userSurveyCounter < userSurveyFilteredList.Length; userSurveyCounter++)
                                            {
                                                bool showData = true;
                                                UserSurvey userSurvey = userSurveyFilteredList[userSurveyCounter];
                                                //filter out users
                                                switch (userSurveyType)
                                                {
                                                    case 0: //all users
                                                        break;
                                                    case 1: //specific users
                                                        if (!Functions.cmm_findValue(userSurvey.UserSurveyID, userSurveySpecificList))
                                                        {
                                                            showData = false;
                                                        }
                                                        break;
                                                }

                                                if (showData)
                                                {
                                                    string screenNameText = "";
                                                    string userTagData = "";

                                                    //    User user = new User(userSurvey.UserID);
                                                    ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);
                                                    screenNameText = screenName.ScreenName;
                                                    userTagData = SurveyPostUserTag.WriteOutUserTagData(userSurvey);
                                                    writeText = screenNameText + " (" + userTagData + ")";
                                                    string userAnswer = userSurvey.GetData(surveyQuestion.SurveyQuestionID, true);

                                                    if (!string.IsNullOrWhiteSpace(userAnswer))
                                                    {
                                                        run = para.AppendChild(new Run());
                                                        runProperties = new RunProperties();

                                                        runProperties.Bold = new Bold();
                                                        runProperties.Color = new Color();
                                                        runProperties.Color.Val = surveyRoom.RoomFontColor; ;
                                                        runProperties.FontSize = new FontSize();
                                                        runProperties.FontSize.Val = "18";
                                                        runProperties.RunFonts = new RunFonts();
                                                        runProperties.RunFonts.Ascii = fontName;
                                                        runProperties.Shading = new Shading();
                                                        if (!surveyRoom.RoomBackGroundColorNone)
                                                        {
                                                            runProperties.Shading.Fill = surveyRoom.RoomBackGroundColor;
                                                        }
                                                        runProperties.Shading.Val = ShadingPatternValues.Clear;
                                                        runProperties.Shading.Color = "Automatic";
                                                        run.AppendChild(runProperties);
                                                        run.AppendChild(new Text(writeText));
                                                        run.AppendChild(new Break());

                                                        run = para.AppendChild(new Run());
                                                        runProperties = new RunProperties();
                                                        runProperties.FontSize = new FontSize();
                                                        runProperties.FontSize.Val = "18";
                                                        runProperties.RunFonts = new RunFonts();
                                                        runProperties.RunFonts.Ascii = fontName;
                                                        run.AppendChild(runProperties);

                                                        //let's format the write text and get rid of HTML

                                                        writeText = Functions.HTMLDecode(userAnswer);
                                                        writeText = Functions.cmm_text_moderator_notes(userAnswer);
                                                        run.AppendChild(new Text(userAnswer));
                                                        run.AppendChild(new Break());
                                                    }

                                                }


                                            }
                                            break;
                                        

                                    }
                                }


                            }


                        }
                    }
                }

            }
            catch (Exception ex)
            {
                return "There was a problem: " + ex.Message;
            }

            Personnel personnel = new Personnel(userID);
            CMM.Email email = new Email(Email.INTRANET);

            email.From = personnel.Email;
            email.To = personnel.Email;
            email.Subject = "Heat Map File: " + salesOrder.SalesOrderName;
            email.Message = "Here is your file<br><br>";           
            email.AttachmentLocation = documentPath;           
            email.Send();
            string returnValue = "Your Heat Map Have Been Downloaded<br><br>Click Here: <a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + subFolder + fileName + "\">" + fileName + "</a>";
            return returnValue;
        }
        #endregion
    }
    public class FocusGroupPlatformViewSettings
    {
        #region
        private int MasterTableID = 254;


        public int FGPShowPlatformOptionID = 0;
        public int ProjectID = 0;
        public int PersonnelID = 0;
         public string SurveyRoomOptions = "";
         public string MarketOptions = "";
        public string FieldOptions = "";
         public string SurveyQuestionOptions = "";

         public string ShowHiddenRecords = "";
         public string ShowValidRecords = "";
         public string ShowValidatedRecords = "";
         public string ShowPostedRecords = "";
         public string SurveyPanelOptions = "";
         public string ShowProfileCreatedRecords = "";
         public string SessionSurveyQuestionID = "";

        public int FilterSurveyQuestionID1 = 0;
        public string FilterSurveyQuestionOptionValues1 = "";
        public int FilterSurveyQuestionID2 = 0;
        public string FilterSurveyQuestionOptionValues2 = "";
        public int FilterSurveyQuestionID3 = 0;
        public string FilterSurveyQuestionOptionValues3 = "";
        public int CompleteBySessionSurveyQuestionID = 0;

        public FocusGroupPlatformViewSettings() { }
        public FocusGroupPlatformViewSettings(int fgpShowPlatformOptionID)
        {
            string localFunction = "FocusGroupPlatformViewSettings()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-information");
                data.AddParam("@FGPShowPlatformOptionID", fgpShowPlatformOptionID);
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
        public FocusGroupPlatformViewSettings(int personnelID, int projectID)
        {
            string localFunction = "FocusGroupPlatformViewSettings()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-information-by-project");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@PersonnelID", personnelID);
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
                this.FGPShowPlatformOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FGPShowPlatformOptionID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.SurveyRoomOptions = DatabaseConnect.DataRowField(row, "SurveyRoomOptions");
                this.MarketOptions = DatabaseConnect.DataRowField(row, "MarketOptions");
                this.FieldOptions = DatabaseConnect.DataRowField(row, "FieldOptions");
                this.SurveyQuestionOptions = DatabaseConnect.DataRowField(row, "SurveyQuestionOptions");
                this.ShowHiddenRecords = DatabaseConnect.DataRowField(row, "ShowHiddenRecords");
                this.ShowValidRecords = DatabaseConnect.DataRowField(row, "ShowValidRecords");
                this.ShowValidatedRecords = DatabaseConnect.DataRowField(row, "ShowValidatedRecords");
                this.ShowProfileCreatedRecords = DatabaseConnect.DataRowField(row, "ShowProfileCreatedRecords");
                this.ShowPostedRecords = DatabaseConnect.DataRowField(row, "ShowPostedRecords");
                this.SurveyPanelOptions = DatabaseConnect.DataRowField(row, "SurveyPanelOptions");
                this.SessionSurveyQuestionID = DatabaseConnect.DataRowField(row, "SessionSurveyQuestionID");

                this.FilterSurveyQuestionID1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FilterSurveyQuestionID1"));
                this.FilterSurveyQuestionOptionValues1 = DatabaseConnect.DataRowField(row, "FilterSurveyQuestionOptionValues1");
                this.FilterSurveyQuestionID2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FilterSurveyQuestionID2"));
                this.FilterSurveyQuestionOptionValues2 = DatabaseConnect.DataRowField(row, "FilterSurveyQuestionOptionValues2");
                this.FilterSurveyQuestionID3 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FilterSurveyQuestionID3"));
                this.CompleteBySessionSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CompleteBySessionSurveyQuestionID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("FocusGroupPlatformViewSettings.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }          
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.FGPShowPlatformOptionID, fieldValue, trackChanges);
        }
        public static string Update(int fgpShowPlatformOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FocusGroupPlatformViewSettings fgpSettings = new FocusGroupPlatformViewSettings(fgpShowPlatformOptionID);
            fgpSettings.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static FocusGroupPlatformViewSettings CreateInitialSettings(int projectID, int userID = 0)
        {

            FocusGroupPlatformViewSettings newFocusGroupPlatformViewSettings = new FocusGroupPlatformViewSettings();

            //predifine
            if (userID == 0)
            {
                newFocusGroupPlatformViewSettings.PersonnelID = Functions.IntranetUserID();
            }
            else
            {
                newFocusGroupPlatformViewSettings.PersonnelID = userID;
            }
            newFocusGroupPlatformViewSettings.ProjectID = projectID;
            Project project = new Project(projectID);

            SurveyRoom[] roomList = SurveyRoom.List(project.SalesOrderID);
            SurveyMarket[] marketList = SurveyMarket.List(project.SalesOrderID);
            CMM.Project.SurveyDownload.SurveyPanelCount[] surveyPanelList =  CMM.Project.SurveyDownload.SurveyPanelCount.List(project.ProjectID);

            string tempList = "";

            //build the room list
            for (int counter = 0; counter < roomList.Length; counter++)
            {
                SurveyRoom room = roomList[counter];
                if (!string.IsNullOrEmpty(tempList))
                {
                    tempList += ",";
                }

                tempList += room.SurveyRoomID;
            }
            newFocusGroupPlatformViewSettings.SurveyRoomOptions = tempList;

            //build the market list
            tempList = "";
            for (int counter = 0; counter < marketList.Length; counter++)
            {
                SurveyMarket surveyMarket = marketList[counter];
                if (!string.IsNullOrEmpty(tempList))
                {
                    tempList += ",";
                }

                tempList += surveyMarket.MarketID;
            }
            newFocusGroupPlatformViewSettings.MarketOptions = tempList;

            //build the market list
            tempList = "";
            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                CMM.Project.SurveyDownload.SurveyPanelCount surveyPanel = surveyPanelList[counter];
                if (!string.IsNullOrEmpty(tempList))
                {
                    tempList += ",";
                }

                tempList += surveyPanel.SurveyPanelID;
            }
            newFocusGroupPlatformViewSettings.SurveyPanelOptions = tempList;


            //build the field list
            tempList = "UID, USID, Name, Email, Market, Room, SurveyProfile, ProfileInfo, InviteInfo";
            newFocusGroupPlatformViewSettings.FieldOptions = tempList;
            newFocusGroupPlatformViewSettings.ShowHiddenRecords = "1,2";
            newFocusGroupPlatformViewSettings.ShowPostedRecords = "1,2";
            newFocusGroupPlatformViewSettings.ShowValidRecords = "1,2";
            newFocusGroupPlatformViewSettings.ShowValidatedRecords = "1,2";
            newFocusGroupPlatformViewSettings.ShowProfileCreatedRecords = "1,2";

            //add the record
            newFocusGroupPlatformViewSettings.Add();

            return newFocusGroupPlatformViewSettings;            
        }
        public string Add()
        {            

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@ProjectID", this.ProjectID);
                this.FGPShowPlatformOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("FocusGroupPlatformViewSettings.Ad", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.FGPShowPlatformOptionID > 0)
            {
                this.Update("SurveyRoomOptions", this.SurveyRoomOptions);
                this.Update("MarketOptions", this.MarketOptions);
                this.Update("FieldOptions", this.FieldOptions);
                this.Update("ShowHiddenRecords", this.ShowHiddenRecords);
                this.Update("ShowPostedRecords", this.ShowPostedRecords);
                this.Update("ShowValidatedRecords", this.ShowValidatedRecords);
                this.Update("ShowProfileCreatedRecords", this.ShowProfileCreatedRecords);
                this.Update("ShowValidRecords", this.ShowValidRecords);
                this.Update("SurveyQuestionOptions", this.SurveyQuestionOptions);
                this.Update("SurveyPanelOptions", this.SurveyPanelOptions);
                this.Update("SessionSurveyQuestionID", this.SessionSurveyQuestionID);

                this.Update("FilterSurveyQuestionID1", this.FilterSurveyQuestionID1);
                if (this.FilterSurveyQuestionID1 == 0)
                {
                    this.Update("FilterSurveyQuestionOptionValues1", "");
                }
                else
                {
                    this.Update("FilterSurveyQuestionOptionValues1", this.FilterSurveyQuestionOptionValues1);

                }
                this.Update("FilterSurveyQuestionID2", this.FilterSurveyQuestionID2);
                if (this.FilterSurveyQuestionID2 == 0)
                {
                    this.Update("FilterSurveyQuestionOptionValues2", "");
                }
                else
                {
                    this.Update("FilterSurveyQuestionOptionValues2", this.FilterSurveyQuestionOptionValues2);

                }
                this.Update("FilterSurveyQuestionID3", this.FilterSurveyQuestionID3);
                if (this.FilterSurveyQuestionID3 == 0)
                {
                    this.Update("FilterSurveyQuestionOptionValues3", "");
                }
                else
                {
                    this.Update("FilterSurveyQuestionOptionValues3", this.FilterSurveyQuestionOptionValues3);

                }

                this.Update("CompleteBySessionSurveyQuestionID", this.CompleteBySessionSurveyQuestionID);
                

                return CMM.JSON.jsonWrite(true, this.FGPShowPlatformOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the room");

            }




        }
        public static void Reset(int projectID, int userID)
        {

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-reset");
                data.AddParam("@PersonnelID", userID);
                data.AddParam("@ProjectID", projectID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log("FocusGroupPlatformViewSettings.Reset", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            CreateInitialSettings(projectID, userID);
        }

        #endregion


    }
    public class FocusGroupPlatformSupport
    {
        #region
        private int MasterTableID = 258;


        public int SupportTicketID = 0;
         public string DateAdded = "";
         public string Subject = "";
         public string Message = "";
         public string EmailFrom = "";
         public string EmailName = "";
         public string ReferenceID = "";

        public FocusGroupPlatformSupport() { }
        public FocusGroupPlatformSupport(int supportTicketID)
        {
            string localFunction = "FocusGroupPlatformSupport()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-information");
                data.AddParam("@FGPShowPlatformOptionID", supportTicketID);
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
                this.SupportTicketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SupportTicketID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.Subject = DatabaseConnect.DataRowField(row, "Subject");
                this.Message = DatabaseConnect.DataRowField(row, "Message");
                this.EmailName = DatabaseConnect.DataRowField(row, "EmailName");
                this.ReferenceID = DatabaseConnect.DataRowField(row, "ReferenceID");
                this.EmailFrom = DatabaseConnect.DataRowField(row, "EmailFrom");
            }
            catch (Exception ex)
            {
                Log log = new Log("FocusGroupPlatformViewSettings.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SupportTicketID, fieldValue, trackChanges);
        }
        public static string Update(int supportTicketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FocusGroupPlatformSupport suppportTicket = new FocusGroupPlatformSupport(supportTicketID);
            suppportTicket.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-user-view-settings-add");             
                this.SupportTicketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("FocusGroupPlatformSupport.Ad", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

           
                return CMM.JSON.jsonWrite(true, this.SupportTicketID.ToString());
           


        }

        #endregion

    }

    public class FocusGroupSessions
    {
        #region
       
        public SurveyQuestion SurveyQuestion = null;
        public SurveyQuestion[] SurveyQuestionList = new SurveyQuestion[0];
        public int NumQuestions = 0;
        public int NumPosts = 0;
        public int LastSurveyQuestionID = 0;
        public bool CompletedSession = false;
        public bool SessionPostedAnswer = false;

        //for stats
        public string OptionValue = "";

        public FocusGroupSessions() { }
      
        public static FocusGroupSessions[] GetSessions(Project project)
        {
            FocusGroupSessions[] focusGroupSession = new FocusGroupSessions[0];          

            //let's see how many sessions we have
            int numSessions = 0;
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    numSessions++;
                }
            }

            //reset the array
            focusGroupSession = new FocusGroupSessions[numSessions];
            int sessionCounter = -1;
            int numQuestions = 0;

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                {
                    sessionCounter++;
                    focusGroupSession[sessionCounter] = new FocusGroupSessions();
                    focusGroupSession[sessionCounter].SurveyQuestion = surveyQuestion;
                    focusGroupSession[sessionCounter].SurveyQuestionList = new SurveyQuestion[0];
                    numQuestions = 0;
                }
                else
                {
                    if (sessionCounter >= 0)
                    {
                        int arraySize = numQuestions + 1;

                        Array.Resize(ref focusGroupSession[sessionCounter].SurveyQuestionList, arraySize);
                        focusGroupSession[sessionCounter].SurveyQuestionList[numQuestions] = new SurveyQuestion();
                       
                        focusGroupSession[sessionCounter].SurveyQuestionList[numQuestions] = surveyQuestion;
                        numQuestions++;
                    }
                }
            }

            return focusGroupSession;
        }
        public static FocusGroupSessions[] GetSessions(int projectID)
        {
            FocusGroupSessions[] focusGroupSession = new FocusGroupSessions[0];

            Project project = new Project(projectID);
            project.LoadQuestions();


            return GetSessions(project);
        }



        public FocusGroupSessions DeepCopy()
        {
            FocusGroupSessions other = (FocusGroupSessions)this.MemberwiseClone();
            return other;
        }

        public static UserSurvey InitializeUserSurveySession(UserSurvey userSurvey, FocusGroupSessions[] sessionList)
        {
            if (userSurvey.FocusGroupSession == null)
            {
                userSurvey.FocusGroupSession = new FocusGroupSessions[sessionList.Length];

                for (int counter = 0; counter < sessionList.Length; counter++)
                {
                    FocusGroupSessions session = sessionList[counter];


                    userSurvey.FocusGroupSession[counter] = new FocusGroupSessions();
                    userSurvey.FocusGroupSession[counter] = session.DeepCopy();
                    userSurvey.FocusGroupSession[counter].SurveyQuestionList = new SurveyQuestion[session.SurveyQuestionList.Length];
                    userSurvey.FocusGroupSession[counter].SurveyQuestion = session.SurveyQuestion.DeepCopy();


                    for (int questionCounter = 0; questionCounter < session.SurveyQuestionList.Length; questionCounter++)
                    {
                        userSurvey.FocusGroupSession[counter].SurveyQuestionList[questionCounter] = session.SurveyQuestionList[questionCounter].DeepCopy();
                    }
                    

                }
            }

            return userSurvey;
        }
        #endregion

    }

    public class FocusGroupPostData
    {
        public UserSurvey[] UserSurveyList = null;
        public Project CMMProject = null;
        public SurveyRoom[] SurveyRoomList = null;

        public SurveyQuestion SurveyQuestion = new SurveyQuestion();

        public int UserTypeID = 0;
        public int UserID = 0;

        public CMM.Personnel UserPersonnel = new CMM.Personnel();

        public CMM.SurveyQuestion[] SurveyQuestionList = null;


        public int SurveyRoomID = 0;

      
        public int UserSurveyID = 0;
        public CMM.UserSurvey UserSurvey = new UserSurvey();

        public CMM.Personnel ObserverPersonnel = new CMM.Personnel();

        public CMM.Personnel ProjectManagerPersonnel = new CMM.Personnel();

        public string[] ViewSurveyRoomIDList = null;

        public string OtherViewStatus = "";

        public CMM.ScreenNames[] ScreenNameList = null;


        public CMM.Project QualifierGuideProject = null;
        public CMM.SurveyPostUserTag[] TagList = null;
        public CMM.UserSurvey_UserTag[] UserSurveyUserTagList = null;

        public FocusGroupPostData()
        {

        }

        public static string DionTest()
        {

;

            //get the surveyRoom to work with
            int surveyRoomID = 1850;

            //get project information
            int projectID = 281590;
            CMM.Project project = new CMM.Project(projectID, "all");

            //are we wanting new posts only
           // bool newPostsOnly = false;

            //get the question we ar working with
            int surveyQuestionID = 598166;

            int masterSurveyQuestionID = surveyQuestionID;
            CMM.SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);
            

            bool validToEnterThread = false;
            CMM.UserSurvey userSurvey = new CMM.UserSurvey();
            string userMessage = "";
            string questionToAnswer = "";
            //get the type of viewer we are
            string viewStatus = "m";
            switch (viewStatus)
            {
                case "pm": //Project Manager
                    validToEnterThread = true;
                    break;
                case "p": //Participant
                    int userSurveyID = CMM.FocusGroupPlatform.GetUserSurveyID_2024();
                    userSurvey = new CMM.UserSurvey(userSurveyID);
                    surveyRoomID = userSurvey.RoomID;
                    validToEnterThread = CMM.FocusGroupPlatform.ValidToEnterQuestion_2024(project, surveyQuestion, userSurvey, ref questionToAnswer);
                    CMM.FocusGroupPlatform.UpdateUserLastActivity();
                    break;
                case "m": //Moderator
                    validToEnterThread = true;
                    userSurvey.SurveyLanguage = 1;
                    break;
                case "o": //Observer
                    validToEnterThread = true;
                    break;
                case "wtuser": //WalkThrough		
                    int walkThroughUserSurveyID = CMM.FocusGroupPlatform.GetUserSurveyID_2024();
                    userSurvey = new CMM.UserSurvey(walkThroughUserSurveyID);
                    surveyRoomID = userSurvey.RoomID;
                    validToEnterThread = CMM.FocusGroupPlatform.ValidToEnterQuestion_2024(project, surveyQuestion, userSurvey, ref questionToAnswer);
                    break;
                case "wt":
                    int walkThroughUserSurveyID1 = CMM.FocusGroupPlatform.GetUserSurveyID_2024();
                    userSurvey = new CMM.UserSurvey(walkThroughUserSurveyID1);
                    surveyRoomID = userSurvey.RoomID;
                    validToEnterThread = CMM.FocusGroupPlatform.ValidToEnterQuestion_2024(project, surveyQuestion, userSurvey, ref questionToAnswer);

                    validToEnterThread = true;
                    break;
                default:
                    break;
            }

            string surveyQuestionResponseText = "";
            bool questionAnswered = false;

            if (validToEnterThread)
            {

                surveyQuestion = CMM.FocusGroupPlatform.GetSurveyQuestionToAsk_2024(surveyQuestionID, project, userSurvey);

                surveyQuestion.SurveySetupResponseList(userSurvey, project);
                surveyQuestionResponseText = surveyQuestion.BuildResponseSectionFocusGroup_2025(userSurvey, project, 1, ref questionAnswered);


               
               // CMM.FocusGroupPlatform.SetLastSurveyQuestionID(surveyQuestionID);
            }
            CMM.SurveyPost[] surveyPostList = CMM.SurveyPost.List(surveyQuestionID, surveyRoomID);


            bool firstPost = true;
            string writeStuff = "";// CMM.SurveyPost.WritePostText_2024(project.ProjectID, surveyQuestion.SurveyQuestionID, surveyPostList, 0, true, false, null, ref firstPost);

            
            return writeStuff;
        }
    }
    public class FocusGroupSurveyPanelStats
    {

        public int SurveyPanelID = 0;
         public string SurveyPanel = "";
        public int TotalRequests = 0;
        public int NumRecruits = 0;
        public int NumShows = 0;
        public int NumCompletes = 0;
        public int NumProfileCreated = 0;
        public int NumValidated = 0;
        public double RecruitsToShowPerc = 0;
        public double RecruitsToCompletePerc = 0;
        public double OverallRecruitPerc = 0;


        public FocusGroupSurveyPanelStats()
        {

        }

        
        public static FocusGroupSurveyPanelStats[] GetStats(SalesOrder salesOrder, CMM.UserSurvey[] qualifierUserSurveyList, CMM.UserSurvey[] modUserSurveyList, SurveyPost[] surveyPostList)
        {
            FocusGroupSurveyPanelStats[] focusGroupSurveyPanelStatsList = null;

           
            int modGuideProjectID = salesOrder.GetMODGuideProjectID();
            int qualifierProjectID = salesOrder.GetQualifierProjectID();
            int totalNumberRecruits = 0;

            //get the survey panels for the qualifier
            CMM.Project.SurveyDownload.SurveyPanelCount[] surveyPanelList = CMM.Project.SurveyDownload.SurveyPanelCount.List(qualifierProjectID);
            //initialize this with the number of survey panels
            surveyPanelList = Array.FindAll(surveyPanelList, x => x.SurveyPanelID != Globals.SURVEYPANEL_WALKTHGROUGH);
            focusGroupSurveyPanelStatsList = new FocusGroupSurveyPanelStats[surveyPanelList.Length];
            
            //filter out WalkThrough
            for (int counter = 0; counter < surveyPanelList.Length; counter++)
            {
                CMM.Project.SurveyDownload.SurveyPanelCount surveyPanelCounter = surveyPanelList[counter];
                focusGroupSurveyPanelStatsList[counter] = new FocusGroupSurveyPanelStats();
                focusGroupSurveyPanelStatsList[counter].SurveyPanelID = surveyPanelCounter.SurveyPanelID;
                focusGroupSurveyPanelStatsList[counter].SurveyPanel = surveyPanelCounter.SurveyPanel;
                focusGroupSurveyPanelStatsList[counter].TotalRequests = surveyPanelCounter.NumRecords;
            }

            for (int counter = 0; counter < qualifierUserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = qualifierUserSurveyList[counter];
                for (int statCounter = 0; statCounter < focusGroupSurveyPanelStatsList.Length; statCounter++)
                {
                    FocusGroupSurveyPanelStats surveyPanelStats = focusGroupSurveyPanelStatsList[statCounter];
                    if (surveyPanelStats.SurveyPanelID == userSurvey.SurveyPanelID)
                    {
                        surveyPanelStats.NumRecruits++;
                        totalNumberRecruits++;
                    }
                }
            }
            
            for (int counter = 0; counter < modUserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = modUserSurveyList[counter];
              //  User user = new User(userSurvey.UserID);

                for (int statCounter = 0; statCounter < focusGroupSurveyPanelStatsList.Length; statCounter++)
                {
                    FocusGroupSurveyPanelStats surveyPanelStats = focusGroupSurveyPanelStatsList[statCounter];
                    if (surveyPanelStats.SurveyPanelID == userSurvey.SurveyPanelID)
                    {
                        SurveyPost[] userSurveyPostList = Array.FindAll(surveyPostList, x => x.UserSurveyID == userSurvey.UserSurveyID);                        
                        if (userSurveyPostList.Length > 0)
                        {
                            surveyPanelStats.NumShows++;
                        }

                        if (userSurvey.FinalStatus == "COM")
                        {
                            surveyPanelStats.NumCompletes++;
                        }

                       

                        if (!string.IsNullOrEmpty(userSurvey.ValidationDate))
                        {
                            surveyPanelStats.NumValidated++;
                        }

                    }
                }
            }
            
            //okay...now let's compute percentages
                for (int counter = 0; counter < focusGroupSurveyPanelStatsList.Length; counter++)
                {
                    FocusGroupSurveyPanelStats stat = focusGroupSurveyPanelStatsList[counter];
                    stat.OverallRecruitPerc = Functions.cmm_divide(stat.NumRecruits, totalNumberRecruits);
                    stat.RecruitsToCompletePerc = Functions.cmm_divide(stat.NumCompletes, stat.NumRecruits);
                    stat.RecruitsToShowPerc = Functions.cmm_divide(stat.NumShows, stat.NumRecruits);
                }

                return focusGroupSurveyPanelStatsList;
            }

            public static FocusGroupSurveyPanelStats TotalStats(FocusGroupSurveyPanelStats[] statsList)
            {
                FocusGroupSurveyPanelStats finalStats = new FocusGroupSurveyPanelStats();
           
                //create the summary
                for (int counter = 0; counter < statsList.Length; counter++)
                {
                    FocusGroupSurveyPanelStats stat = statsList[counter];

                    finalStats.NumCompletes += stat.NumCompletes;
                    finalStats.NumShows += stat.NumShows;
                    finalStats.NumRecruits += stat.NumRecruits;
                    finalStats.NumProfileCreated += stat.NumProfileCreated;
                    finalStats.NumValidated += stat.NumValidated;
                }

                finalStats.RecruitsToCompletePerc = Functions.cmm_divide(finalStats.NumCompletes, finalStats.NumRecruits);
                finalStats.RecruitsToShowPerc = Functions.cmm_divide(finalStats.NumShows, finalStats.NumRecruits);
                finalStats.OverallRecruitPerc = 1; //100%

                return finalStats;

            }
        }


        public class FocusGroupSessionRoomStats
        {
            public SurveyQuestion SurveyQuestion = null;
            public int SurveyRoomID = 0;
            public int NumRecruits = 0;
            public int NumShows = 0;
            public int NumCompletes = 0;
            public double RecruitsToShowPerc = 0;
            public double RecruitsToCompletePerc = 0;
            public double OverallRecruitPerc = 0;

        public string OptionValue = "";


            public FocusGroupSessionRoomStats()
            {

            }


        public static FocusGroupSessionRoomStats[] GetStatsBySurveyQuestion(Project project, int surveyQuestionID, CMM.UserSurvey[] modUserSurveyList)
        {
            FocusGroupSessionRoomStats[] focusGroupSessionRoomStatsList = null;
            FocusGroupSessions[] sessionList = FocusGroupSessions.GetSessions(project);

            SurveyQuestion qualifierSurveyQuestion = new SurveyQuestion(surveyQuestionID);
            CMM.Project qualifierProject = new Project(qualifierSurveyQuestion.ProjectID);
            qualifierProject.LoadAll();

            //
            qualifierSurveyQuestion.GetResponseList();

            //initialize this with the number of Sessions/Rooms
            focusGroupSessionRoomStatsList = new FocusGroupSessionRoomStats[qualifierSurveyQuestion.ResponseList.Length * sessionList.Length];
            int recordCounter = -1;
            for (int optionCounter = 0; optionCounter < qualifierSurveyQuestion.ResponseList.Length; optionCounter++)
            {
                CMM.ResponseList responseOption = qualifierSurveyQuestion.ResponseList[optionCounter];

                for (int sessionCounter = 0; sessionCounter < sessionList.Length; sessionCounter++)
                {
                    CMM.FocusGroupSessions session = sessionList[sessionCounter];
                    recordCounter++;
                    focusGroupSessionRoomStatsList[recordCounter] = new FocusGroupSessionRoomStats();
                    focusGroupSessionRoomStatsList[recordCounter].SurveyQuestion = new SurveyQuestion();
                    focusGroupSessionRoomStatsList[recordCounter].SurveyQuestion = session.SurveyQuestion;
                    focusGroupSessionRoomStatsList[recordCounter].OptionValue = responseOption.OptionValue;
                }
            }

            for (int userCounter = 0; userCounter < modUserSurveyList.Length; userCounter++)
            {
                UserSurvey userSurvey = modUserSurveyList[userCounter];
                UserSurvey qualifierUserSurvey = new UserSurvey(userSurvey.QualifierUserSurveyID);
              
                //get the room list to work with
//dion_Delete                FocusGroupSessionRoomStats[] userSessionRoomStats = Array.FindAll(focusGroupSessionRoomStatsList, x => x.SurveyRoomID == userSurvey.RoomID);

                for (int sessionCounter = 0; sessionCounter < focusGroupSessionRoomStatsList.Length; sessionCounter++)
                {
                    FocusGroupSessionRoomStats sessionStat = focusGroupSessionRoomStatsList[sessionCounter];


                    for (int userSessionCounter = 0; userSessionCounter < userSurvey.FocusGroupSession.Length; userSessionCounter++)
                    {
                        FocusGroupSessions userSession = userSurvey.FocusGroupSession[userSessionCounter];
                        if (userSession.SurveyQuestion.SurveyQuestionID == sessionStat.SurveyQuestion.SurveyQuestionID)
                        {
                            if ((userSession.CompletedSession))
                            {

                                qualifierUserSurvey.LoadSurveyData();
                                string userData = qualifierUserSurvey.GetData(surveyQuestionID);
                                bool dataFound = Functions.cmm_stringExists(sessionStat.OptionValue, userData);

                                if (dataFound)
                                {
                                    sessionStat.NumCompletes++;
                                }
                            }
                        }
                    }

                }



            }

            return focusGroupSessionRoomStatsList;
        }

        public static FocusGroupSessionRoomStats[] GetStats(Project project, SurveyRoom[] surveyRoomList, CMM.UserSurvey[] modUserSurveyList)
            {
                FocusGroupSessionRoomStats[] focusGroupSessionRoomStatsList = null;
                FocusGroupSessions[] sessionList = FocusGroupSessions.GetSessions(project);

                //initialize this with the number of Sessions/Rooms
                focusGroupSessionRoomStatsList = new FocusGroupSessionRoomStats[surveyRoomList.Length * sessionList.Length];
                int recordCounter = -1;
                for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                {
                    CMM.SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                    for (int sessionCounter = 0; sessionCounter < sessionList.Length; sessionCounter++)
                    {
                        CMM.FocusGroupSessions session = sessionList[sessionCounter];
                        recordCounter++;
                        focusGroupSessionRoomStatsList[recordCounter] = new FocusGroupSessionRoomStats();
                        focusGroupSessionRoomStatsList[recordCounter].SurveyRoomID = surveyRoom.SurveyRoomID;
                        focusGroupSessionRoomStatsList[recordCounter].SurveyQuestion = new SurveyQuestion();
                        focusGroupSessionRoomStatsList[recordCounter].SurveyQuestion = session.SurveyQuestion;
                    }
                }
                       
                for (int userCounter = 0; userCounter < modUserSurveyList.Length; userCounter++)
                {
                    UserSurvey userSurvey = modUserSurveyList[userCounter];

                    //get the room list to work with
                    FocusGroupSessionRoomStats[] userSessionRoomStats = Array.FindAll(focusGroupSessionRoomStatsList, x => x.SurveyRoomID == userSurvey.RoomID);

                    for (int sessionCounter = 0; sessionCounter < userSessionRoomStats.Length; sessionCounter++)
                    {
                        FocusGroupSessionRoomStats sessionStat = userSessionRoomStats[sessionCounter];

                        for (int userSessionCounter = 0; userSessionCounter < userSurvey.FocusGroupSession.Length; userSessionCounter++)
                        {
                            FocusGroupSessions userSession = userSurvey.FocusGroupSession[userSessionCounter];
                            if (userSession.SurveyQuestion.SurveyQuestionID == sessionStat.SurveyQuestion.SurveyQuestionID)
                            {
                                if (userSession.CompletedSession)
                                {                            
                                    sessionStat.NumCompletes++;
                                }
                            }
                        }                  

                    }


                
                }
           
                return focusGroupSessionRoomStatsList;
            }
            public static FocusGroupSessionRoomStats[] TotalStats(FocusGroupSessionRoomStats[] focusGroupSessionRoomStatsList, FocusGroupSessions[] sessionList)
            {
                FocusGroupSessionRoomStats[] totalStats = new FocusGroupSessionRoomStats[sessionList.Length];
            
                for (int counter = 0; counter < sessionList.Length; counter++)
                {
                    FocusGroupSessions session = sessionList[counter];

                    totalStats[counter] = new FocusGroupSessionRoomStats();

                    //now filter out the stats
                    FocusGroupSessionRoomStats[] filteredStats = Array.FindAll(focusGroupSessionRoomStatsList, x => x.SurveyQuestion.SurveyQuestionID == session.SurveyQuestion.SurveyQuestionID);

                    for (int filterCounter = 0; filterCounter < filteredStats.Length; filterCounter++)
                    {
                        FocusGroupSessionRoomStats tempRecord = filteredStats[filterCounter];
                        totalStats[counter].NumCompletes += tempRecord.NumCompletes;
                    }


                }


            return totalStats;
        }

    }

    public class FocusGroupRoomStats
    {

        public int SurveyRoomID = 0;
         public string SurveyRoom = "";
        public int TotalRequests = 0;
        public int NumRecruits = 0;
        public int NumShows = 0;
        public int NumCompletes = 0;

        public double RecruitsToShowPerc = 0;
        public double RecruitsToCompletePerc = 0;
        public double OverallRecruitPerc = 0;
        public int NumValidated = 0;
        public int NumProfileCreated = 0;

        public string QuestionOptionValue = "";

        public FocusGroupRoomStats()
        {

        }
       
        public static FocusGroupRoomStats[] GetStats(SalesOrder salesOrder, CMM.UserSurvey[] qualifierUserSurveyList, CMM.UserSurvey[] modUserSurveyList, CMM.SurveyRoom[] surveyRoomList, SurveyPost[] surveyPostList)
        {
            FocusGroupRoomStats[] focusGroupRoomStatsList = null;


            int modGuideProjectID = salesOrder.GetMODGuideProjectID();
            int qualifierProjectID = salesOrder.GetQualifierProjectID();
            int totalNumberRecruits = 0;


            //initialize this with the number of survey panels
            focusGroupRoomStatsList = new FocusGroupRoomStats[surveyRoomList.Length];
            for (int counter = 0; counter < surveyRoomList.Length; counter++)
            {
                CMM.SurveyRoom surveyRoom = surveyRoomList[counter];
                focusGroupRoomStatsList[counter] = new FocusGroupRoomStats();
                focusGroupRoomStatsList[counter].SurveyRoomID = surveyRoom.SurveyRoomID;
                focusGroupRoomStatsList[counter].SurveyRoom = surveyRoom.RoomName;
            }
            
            for (int counter = 0; counter < qualifierUserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = qualifierUserSurveyList[counter];
                for (int statCounter = 0; statCounter < focusGroupRoomStatsList.Length; statCounter++)
                {
                    FocusGroupRoomStats roomStat = focusGroupRoomStatsList[statCounter];
                    if (roomStat.SurveyRoomID == userSurvey.RoomID)
                    {
                        roomStat.NumRecruits++;
                        totalNumberRecruits++;                       
                    }
                  
                }
            }
            
            for (int counter = 0; counter < modUserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = modUserSurveyList[counter];
              
                for (int statCounter = 0; statCounter < focusGroupRoomStatsList.Length; statCounter++)
                {
                    FocusGroupRoomStats roomStat = focusGroupRoomStatsList[statCounter];
                    if (roomStat.SurveyRoomID == userSurvey.RoomID)
                    {
                        SurveyPost[] userSurveyPost = Array.FindAll(surveyPostList, x => x.UserSurveyID == userSurvey.UserSurveyID);                        
                        if (userSurveyPost.Length > 0)
                        {
                            roomStat.NumShows++;
                        }           
                        
                        if (userSurvey.FinalStatus == "COM")
                        {
                            roomStat.NumCompletes++;

                        }

                        if (!string.IsNullOrEmpty(userSurvey.ValidationDate))
                        {
                            roomStat.NumValidated++;
                        }

                      
                        break;
                    }

                }
            }
            
            //okay...now let's compute percentages
            for (int counter = 0; counter < focusGroupRoomStatsList.Length; counter++)
            {
                FocusGroupRoomStats roomStat = focusGroupRoomStatsList[counter];
                roomStat.OverallRecruitPerc = Functions.cmm_divide(roomStat.NumRecruits, totalNumberRecruits);
                roomStat.RecruitsToCompletePerc = Functions.cmm_divide(roomStat.NumCompletes, roomStat.NumRecruits);
                roomStat.RecruitsToShowPerc = Functions.cmm_divide(roomStat.NumShows, roomStat.NumRecruits);
            }

            return focusGroupRoomStatsList;
        }
        public static FocusGroupRoomStats TotalStats(FocusGroupRoomStats[] statsList)
        {
            FocusGroupRoomStats finalStats = new FocusGroupRoomStats();

            //create the summary
            for (int counter = 0; counter < statsList.Length; counter++)
            {
                FocusGroupRoomStats stat = statsList[counter];

                finalStats.NumCompletes += stat.NumCompletes;
                finalStats.NumShows += stat.NumShows;
                finalStats.NumRecruits += stat.NumRecruits;
                finalStats.NumValidated += stat.NumValidated;
                finalStats.NumProfileCreated += stat.NumProfileCreated;
            }

            finalStats.RecruitsToCompletePerc = Functions.cmm_divide(finalStats.NumCompletes, finalStats.NumRecruits);
            finalStats.RecruitsToShowPerc = Functions.cmm_divide(finalStats.NumShows, finalStats.NumRecruits);


            return finalStats;

        }
    }


    public class SurveyQuestionJSON
    {
        [DataMember]
        public int SurveyQuestionID = 0;
        [DataMember]
        public int SurveyRoomID = 0;
        [DataMember]
        public string ShowQuestion = "0";
       
        public SurveyQuestionJSON()
        {

        }

        public static string JSON(SurveyQuestionJSON[] readLog)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(readLog.GetType());
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.WriteObject(stream, readLog);
                string result = Encoding.Default.GetString(stream.ToArray());


                return result;
            }
        }

        public static string BuildShowRoomLog(SurveyQuestion[] surveyQuestionList, int surveyRoomID)
        {

            SurveyQuestionJSON[] jsonList = new SurveyQuestionJSON[surveyQuestionList.Length];
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];

                jsonList[counter] = new SurveyQuestionJSON();
                jsonList[counter].SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                jsonList[counter].SurveyRoomID = surveyRoomID;
                jsonList[counter].ShowQuestion = Functions.CBoolToNumber(true); 
            }

            return JSON(jsonList);
        }
    }

}
