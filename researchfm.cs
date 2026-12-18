using System;
using System.Data;
using System.Runtime.Serialization;

namespace CMM
{

    public class ResearchFM
    {
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public class QuestionTypes
        {

            public Types[] types = null;
            public Parameters[] parameters = null;
            public Parameters[] responseListParameters = null;
            public Parameters[] verbatimType = null;

            public QuestionTypes() { }

        }
        public class Types
        {

            public int QuestionTypeID = 0;
            public int SubQuestionTypeID = 0;
            public string QuestionType = "";
            public string QuestionDescription = "";
            public string[] Parameters = null;
            public Types() { }
        }
        public class Parameters
        {
             public string Parameter = "";
             public string ParameterDescription = "";
            public string OldParameterName = "";

            public Parameters() { }


        }

        public static string TagNQZRecords()
        {
            string[] userSurveyList = Functions.Split(Functions.FormData("UserSurveyID"));

            for (int counter = 0; counter < userSurveyList.Length; counter++)
            {
                int userSurveyID = Functions.cmm_cint(userSurveyList[counter]);
                if (userSurveyID > 0)
                {
                    UserSurvey.Update(userSurveyID, "FinalStatus", "NQZ");
                }                    
            }

            return JSON.jsonWrite(true, "success");
        }
        public static string CustomParamterType(int customParameterTypeID)
        {
            switch (customParameterTypeID)
            {
                case 1:
                    return "Text";
                case 2:
                    return "Question";
                case 3:
                    return "Media";
                default:
                    return "N/A";
            }
        }
        
      
        public static void FingerPrint()
        {

            string sType = Functions.FormData("Type");
			string sVal1 = Functions.FormData("val1");
			string sVal2 = Functions.FormData("val2");
			string sVal3 = Functions.FormData("val3");
            long userSurveyID = CMM.Hashcode.DecodeValue(sVal1);
		    CMM.UserSurvey usersurvey = new UserSurvey(userSurveyID);

			string sFingerPrint_Color = "";
			string sColorBits = Functions.FormData("ColorBits");
			string sColorNumbers = Functions.FormData("colorNumber");
			string sScreenResolution = Functions.FormData("ScreenResolution");
		
			string sNavigator = Functions.FormData("navigator");
			string[] oNavigator = Functions.Split(sNavigator, "|");
			string sFingerPrint_Navigators = "";
			//string arrNavigator  = New ArrayList
		
			string sNumPlugins = Functions.FormData("NumPlugins");
			string sPlugIns = Functions.FormData("Plugins");
			string sFingerPrint_PlugIns = "";
			
			string sNumMimeTypes = Functions.FormData("NumMimeTypes");
			string sMimeTypes = Functions.FormData("MimeTypes");
			string sFingerPrint_MimeTypes = "";
			
			//Build the Color FingerPrint	
			sFingerPrint_Color = "Color Bits: " + sColorBits + "<br>" + "Screen Resolution: " + sScreenResolution;
			
			//We want to loop through all the options of the Navigator and 
		    //store them in an array
            Array.Sort<string>(oNavigator);  
			
            
			//We then want to reloop through the sorted array
		    //and write out the navigator stuff
            for (int counter = 0; counter < oNavigator.Length; counter++)
            {
				sFingerPrint_Navigators += oNavigator[counter] + "<br>";
            }
			
			//build the PlugIn FingerPrint
			sPlugIns  = Functions.cmm_replace(sPlugIns, ":=:", "<br>");
			sFingerPrint_PlugIns = "Plugins Count: " + sNumPlugins + "<br>" + sPlugIns;
			
			//build the MimeTypes FingerPrint
			sMimeTypes  = Functions.cmm_replace(sMimeTypes, ":=:", "<br>");
			sFingerPrint_MimeTypes = "MimeTypes Count: " + sNumMimeTypes + "<br>" + sMimeTypes;

			
            DatabaseConnect data = new DatabaseConnect();
           
            data.StoredProcedure = "UserSurvey_Process";
            data.AddParam("@Type","usersurvey-fingerprint-update");
            data.AddParam("@UserSurveyID",userSurveyID);
            data.AddParam("@UserID",usersurvey.UserID);
            data.AddParam("@ProjectID", usersurvey.ProjectID);
            data.AddParam("@FingerPrint_DeviceType",Functions.DeviceType());
            data.AddParam("@FingerPrint_Color",sFingerPrint_Color);
            data.AddParam("@FingerPrint_Navigator",sFingerPrint_Navigators);
            data.AddParam("@FingerPrint_Plugins",sFingerPrint_PlugIns);
            data.AddParam("@FingerPrint_MimeTypes",sFingerPrint_MimeTypes);
            data.AddParam("@FingerPrint_UserAgent",Functions.cmm_left(Functions.ServerVariable("HTTP_USER_AGENT"), 50));
            data.Execute();



            //clear out the cookie
            CMM.Cookies.SetCookie("rfm_fp", 0);

           
        }
        public static string BulkProcessing()
        {
            string returnMessage = "";
            string processType = Functions.FormData("ProcessType");
            string processOption = Functions.FormData("ProcessOption");
            string[] dataList = Functions.Split(Functions.FormData("DataList"),"line");
            string changedBy = "Bulk Processing By: " + Functions.CurrentUser();

            int totalProcessed = 0;

            for (int counter = 0; counter < dataList.Length; counter++)
            {
                int userID = 0;
                int userSurveyID = 0;

                bool foundRecord = false;

                switch (processType)
                {

                    case "userid":
                        userID = Functions.cmm_cint(dataList[counter]);
                        if (userID > 0)
                        {
                            foundRecord = true;
                        }
                        break;
                    case "usersurveyid":
                        userSurveyID = Functions.cmm_cint(dataList[counter]);
                        if (userSurveyID > 0)
                        {
                            foundRecord = true;
                        }
                        break;
                }

                if (foundRecord)
                {
                    switch (processOption)
                    {
                        #region
                        case "restUserS":
                            string returnFromRestDate = Functions.cmm_date(Functions.FormData("ReturnFromRestDate"));
                            totalProcessed++;
                            break;
                        case "update-final-status":
                            string finalStatus = Functions.FormData("FinalStatus");
                            UserSurvey.Update(userSurveyID, "FinalStatus", finalStatus, true);
                            if (string.IsNullOrEmpty(finalStatus))
                            {
                                UserSurvey.Update(userSurveyID, "FinalStatusDate", "", true);
                            }
                            else
                            {
                                UserSurvey.Update(userSurveyID, "FinalStatusDate", "getdate()", true);
                            }
                            totalProcessed++;
                            break;
                        case "update-disposition-code":
                            string dispositionCode = Functions.FormData("DispositionCode");
                    //        User.Update(userID, "DispositionCode", dispositionCode, true);
                            totalProcessed++;
                            break;
                            #endregion
                    }
                }
            }//counter
               
            if (totalProcessed == 0)
            {
                returnMessage = CMM.JSON.jsonWrite(false, "Something went wrong, no records processed");
            }
            else
            {
                returnMessage = JSON.jsonWrite(true, totalProcessed + " record(s) were processed");

            }
            return returnMessage;

        }
       


		public static void EmailPassword(string userEmail, string userPassword)
		{           
			//******************************************************************************
			//reset the email variables and build the email variables and send the email
			//******************************************************************************
			Email email = new Email(CMM.Email.RESEARCHFM, 85);
			email.Subject = "Password Retrieval Email";
			email.To = userEmail;
            email.Message = Functions.cmm_replace(email.Message, "[PASSWORD]", userPassword);            
			email.Category = "panel-password";
			email.Send();		
		}
				
		public static void EmailAccountSetup(string userEmail, string userPassword)
		{
						
			//******************************************************************************
			//reset the email variables and build the email variables and send the email
			//******************************************************************************
			Email email = new Email(CMM.Email.RESEARCHFM, 86);
            email.Subject = "research.fm Account Setup";
			email.To = userEmail;
            email.Message = Functions.cmm_replace(email.Message, "[PASSWORD]", userPassword);
			email.Category = "panel-accountsetup";
			email.Send();
		
		}

        public static string SystemMessage()
        {

            //this will check to see if we have any system messages on our system (ex.  System Maintenance)
            //open up a LOG to track the processing

            DatabaseConnect data = new DatabaseConnect();
            string fieldData = "";

            try
            {
               
                data.StoredProcedure = "AdminSystemMessage_Process";
                data.AddParam("@Type", "admin-system-message-last");
                fieldData = data.GetField("SystemMessage", true, "Function: SystemMessage");        
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFM.SystemMessage", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
               
                data.Dispose();
            }

            return fieldData;
        }
        public static string SystemMessageUpdate()
        {
            string systemMessage = Functions.FormData("SystemMessage");


            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "AdminSystemMessage_Process";
                data.AddParam("@Type", "admin-system-message-add");
                data.AddParam("@Message", systemMessage);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFM.SystemMessageUpdate", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            return "";
        }
        
        
        public static string ContactUs(string firstName = "", string emailAddress = "", string emailMessage = "")
        {

            string returnMessage = "";
            bool isTesting = true;
            int userSurveyID = Functions.FormDataNumber("usid");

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
               return CMM.JSON.jsonWrite(false,returnMessage);
            }

            //make sure we have an email
            if (string.IsNullOrEmpty(emailAddress))
            {
                returnMessage = "Please enter your email";
               return CMM.JSON.jsonWrite(false,returnMessage);
            }

            //make sure we have a message
            if (string.IsNullOrEmpty(emailMessage))
            {
                returnMessage = "Please enter a message";
               return CMM.JSON.jsonWrite(false,returnMessage);
            }

            Email sendEmail = new Email(CMM.Email.RESEARCHFM, 0);

            //if we are debuggin....send to me
            if ((Functions.DebugStatus()) || (isTesting))
            {
                sendEmail.To = CMM.Globals.MASTER_EMAIL;
            }
            else
            {
                sendEmail.To = "support@research.fm";
            }

            sendEmail.From = "contact@research.fm";
            sendEmail.ReplyTo = emailAddress;
            sendEmail.Subject = "research.fm contact form email from: " + emailAddress;

            sendEmail.Message += "<strong>Name:</strong> " + firstName + "<br>";
            sendEmail.Message += "<strong>Email:</strong> " + emailAddress + "<br>";
            sendEmail.Message += "<strong>Message:</strong><br> " + Functions.cmm_text(emailMessage) + "<br><br><br>";
            sendEmail.Message += "<br>";
            sendEmail.Message += "<strong>USID: </strong>" + userSurveyID + "<br>";
            if (!isTesting)
            {
                sendEmail.Message += "************************* User info ********************************* <br>";
                sendEmail.Message += "<strong>IP:</strong> " + Functions.ServerVariable("REMOTE_ADDR") + "<br>";
                sendEmail.Message += "<strong>SurveyID:</strong> " + Functions.cmm_clng(Functions.FormData("sid")) + "<br>";
                sendEmail.Message += "<strong>User agent:</strong> " + Functions.ServerVariable("HTTP_USER_AGENT") + "<br>";
                sendEmail.Message += "<strong>Referer:</strong> " + Functions.ServerVariable("HTTP_REFERER") + "<br>";
                sendEmail.Message += "<strong>Query string:</strong> " + Functions.ServerVariable("QUERY_STRING") + "<br>";
                sendEmail.Message += "********************************************************************* <br>";
            }
            sendEmail.Message += "Mail was sent on " + DateTime.Now.ToLongDateString() + " @ " + DateTime.Now.ToLongTimeString();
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

       
        public static void DION_DELETE_RedirectToSurveyPage(int projectID = 0, int surveyPanelID = 0, string tempUserSurveyPanelID = "", bool testingMode = false)
        {
            //this function will be called from the root/survey.aspx page
            //it will bring in all neccessary values and then redirect to the 
            //initialize some variables for later
            Project project = null;
            SurveyPanel surveyPanel = null;
            UserSurvey userSurvey = null;
            bool isWalkThrough = false;
            int userID = 0;
            int userSurveyID = 0;

            //get some form values
            string walkthrough = Functions.FormData("wt");
            int emailSentID = Functions.cmm_cint(Functions.FormData("emsid"));
            string emailSentRandomCode = Functions.FormData("emr");
            string surveyRandomCode = Functions.FormData("rfmr");
            bool focusGroupOverride = Functions.cmm_cbool(Functions.FormData("fgpo"));

            int walkthroughID = Functions.cmm_cint(Functions.FormData("wtid"));
            int marketID = Functions.cmm_cint(Functions.FormData("mid"));
            string surveyVariable = Functions.FormData("rfmsv");

            int linkType = 0;

            try
            {
                //******************************************************************************
                //first thing to do is to test if we can get cookies
                //******************************************************************************
                #region
                //we are going to test for cookies
                string cookieTest = "ResearchFMCookieTest";

                //set the cookie
                Cookies.SetCookie("cookieTest", cookieTest);

                //now get the cookie
                string testCookieTest = Cookies.GetCookie(cookieTest);

                
                //******************************************************************************
                // End of Cookie Test
                //******************************************************************************
                #endregion

                //******************************************************************************
                //save cookies that will be needed
                //******************************************************************************
                #region
                Cookies.SetCookie("wt", walkthrough);
                Cookies.SetCookie("wtid", walkthroughID);
                Cookies.SetCookie("emsid", emailSentID);
                Cookies.SetCookie("emr", emailSentRandomCode);
                Cookies.SetCookie("mid", marketID);
                Cookies.SetCookie("status", "setup");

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
                    projectID = Functions.cmm_cint(Functions.FormData("sid"));
                }
                if (projectID == 0)
                {
                    projectID = Functions.cmm_cint(Functions.FormData("pid"));
                }

                //load the project, and make sure it exists
                project = new Project(projectID);

                if (project.ProjectID == 0)
                {
                    Error.ErrorPage("RFM-350.01");
                    return;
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
                        return;
                    }
                }
                #endregion

                //******************************************************************************
                //get survey panel company we are working with
                //******************************************************************************
                #region
                if (surveyPanelID == 0)
                {
                    surveyPanelID = Functions.cmm_cint(Functions.FormData("oid"));
                }
                //now load the survey panel
                surveyPanel = new SurveyPanel(surveyPanelID);

                //check that it's a valid survey panel ID;
                if (surveyPanel.SurveyPanelID == 0)
                {
                    Error.ErrorPage("RFM-350.03");
                    return;
                }

                //check that it's a valid survey panel name;
                if (string.IsNullOrEmpty(surveyPanel.SurveyPanelName))
                {
                    Error.ErrorPage("RFM-350.04");
                    return;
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
                        return;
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
                    return;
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
                    return;
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag2)) & (string.IsNullOrEmpty(userTag2)))
                {
                    Error.ErrorPage("RFM-350.06");
                    return;
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag3)) & (string.IsNullOrEmpty(userTag3)))
                {
                    Error.ErrorPage("RFM-350.06");
                    return;
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag4)) & (string.IsNullOrEmpty(userTag4)))
                {
                    Error.ErrorPage("RFM-350.06");
                    return;
                }
                if ((!string.IsNullOrEmpty(surveyPanel.UserTag5)) & (string.IsNullOrEmpty(userTag5)))
                {
                    Error.ErrorPage("RFM-350.06");
                    return;
                }
                #endregion

                //******************************************************************************
                //we want to check to see if the SurveyPanel that we are using is stored
                //in our database.  If they are, then the SurveyPanelUserID is also our "UserID"
                //otherwise, the default value for UserID = 0
                //******************************************************************************
                #region
                linkType = Globals.MOBILE_OS_SURVEYPANEL;

                #endregion

                //******************************************************************************
                //Get the UserSurveyID.  If they haven't taken this survey before, then it will 
                //create one in our database. if we can't find a UserSurveyID then we need to leave, because there
                //was a problem
                //******************************************************************************        
                #region
                bool createNewID = true;
               
                if ((project.CheckForCookie) && (!isWalkThrough))  //BIN
                {
                    userSurveyID = Functions.cmm_cint(Cookies.GetCookie("rfm_usid"));

                    if (userSurveyID > 0)
                    {
                        UserSurvey checkUserSurvey = new UserSurvey(userSurveyID);
                        if (checkUserSurvey.ProjectID == projectID)
                        {
                            createNewID = false;
                        }
                    }
                }
                if (createNewID)
                {
                    userSurveyID = UserSurvey.CreateUserSurveyIDV2(project, surveyPanelID, surveyPanelUserID, userTag1, userTag2, userTag3, userTag4, userTag5, isWalkThrough, userID, linkType, emailSentID, marketID);
                    if (userSurveyID == 0)
                    {
                        Error.ErrorPage("RFM-350.07");
                        return;
                    }
                }
               

                #endregion                

                //******************************************************************************
                //load the usersurvey record, and the coookie values
                //******************************************************************************
                userSurvey = new UserSurvey(userSurveyID);
                CMM.Cookies.SetCookie("rfm_usid", userSurvey.UserSurveyID);
                CMM.Cookies.SetCookie("rfm_qqq", userSurvey.UserSurveyID1);
                CMM.Cookies.SetCookie("rfm_www", userSurvey.UserSurveyID2);

                //******************************************************************************
                //Tag the type of Device Being Used
                //******************************************************************************
                userSurvey.Update("SurveyBrowserTypeID", Functions.DeviceType());

                //******************************************************************************
                //Add Survey Variable if available
                //******************************************************************************
                if (!string.IsNullOrEmpty(surveyVariable))
                {
                    UserSurvey.Update(userSurveyID, "SurveyVariable", surveyVariable);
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
                //save some cookies and redirect to that page
                //******************************************************************************
                CMM.Cookies.SetCookie("rfm_fp", "1"); //so that we will do the finger print
                ResearchFM.SurveyEntryPage(project.CustomSurveyEntryPage);
            }
            catch (Exception)
            {
                #region
                Log log = new Log("ResearchFM.RedirectToSurveyPage", Functions.WebsiteRootLocation());
                log.sendEmail = false;
                log.ErrorLog();
                
               Error.ErrorPage("RFM-350.04E");
                return;
                #endregion
            }

            return;

        }


        public static void SurveyEntryPage(string surveyEntryPage)
        {
            if (!string.IsNullOrEmpty(surveyEntryPage))
            {
                Functions.Redirect("survey/" +  surveyEntryPage);
            }
            else
            {
                Functions.Redirect("survey/index.aspx");
            }
        }

        public static void CheckCookies(int surveyID, int userSurveyID)
        {
            //'What this will do is check to see if there is a cookie for this survey, and if
            //so does it have a different UserSurveyID

            string cookieName = "s_" + surveyID;
            string cookieValue = CMM.Cookies.GetCookie(cookieName);
            string[] cookieList;
            string scheckUserSurveyID = "";
            int checkUserSurveyID = 0;
            bool recordFound = false;

            //Put all the values into an array
            cookieList = Functions.Split(cookieValue, ",");

            //loop through the array
            for (int counter = 0; counter < cookieList.Length; counter++)
            {
                //initialize the ID and ge tthe string value of the array content
                checkUserSurveyID = 0;
                scheckUserSurveyID = cookieList[counter];

                //Get the Numeric Value of the UserSurveyID
                if (!string.IsNullOrEmpty(scheckUserSurveyID))
                {
                    checkUserSurveyID = Functions.cmm_cint(Hashcode.DecodeValue(scheckUserSurveyID));
                }

                //If there is a value, check to see if it matches the one we sent in
                //if not, then udpate that record with the value of the current USID
                if (checkUserSurveyID > 0)
                {
                    if (userSurveyID == checkUserSurveyID)
                    {
                        recordFound = true;
                    }
                    else
                    {
                        UserSurvey.Update(userSurveyID, "Option_DuplicateCookie", checkUserSurveyID, false);
                    }
                }
            }

            //if the USID wasn't found in the array, then we want to add it
            if (!recordFound)
            {
                if (string.IsNullOrEmpty(cookieValue))
                {
                    cookieValue = Hashcode.EncodeValue(userSurveyID);
                }
                else
                {
                    cookieValue = cookieValue + "," + Hashcode.EncodeValue(userSurveyID);
                }
                CMM.Cookies.SetCookie(cookieName, cookieValue);
            }
        }

       
        
   
        public static bool ValidateOptionsSurveyQuestion(UserSurvey userSurvey, Project project, SurveyQuestion surveyQuestion)
        {
            bool validated = ValidateOptions(userSurvey, project, surveyQuestion.SurveyQuestionID, 0, 0, 0);
            return validated;
        }
        public static bool ValidateOptions(UserSurvey usersurvey, Project project, int surveyQuestionID, int surveyQuotaID, int surveyQuestionResponseID, int surveyQuestionParamID, int surveyAudienceDefinitionID = 0)
        {

            bool bValid = true;
            int numOptions = 0;

            //we want to loop through all the options
            //if there are no options, then the statement is true (default value above)
            if (project.Filters != null)
            {
                for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
                {
                    Filters filter = project.Filters[filterCounter];

                    //this will process only SURVEY QUESTION
                    if ((filter.SurveyQuestionID == surveyQuestionID) & (surveyQuestionID > 0) & (filter.SurveyQuestionResponseID == 0) & (surveyQuestionResponseID == 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;

                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }

                    if ((filter.SurveyQuotaID == surveyQuotaID) & (surveyQuotaID > 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;
                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }

                    //this will process on survey question responses
                    if ((filter.SurveyQuestionResponseID == surveyQuestionResponseID) & (surveyQuestionResponseID > 0) & (filter.SurveyQuestionID == 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;
                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }

                    //this will process responses using on a previous questions lists
                    if ((filter.SurveyQuestionResponseID == surveyQuestionResponseID) & (surveyQuestionResponseID > 0) & (filter.SurveyQuestionID == surveyQuestionID) & (surveyQuestionID > 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;
                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }

                    if ((filter.SurveyQuestionParamID == surveyQuestionParamID) & (surveyQuestionParamID > 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;
                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }

                    if ((filter.SurveyAuditionDefinitionID == surveyAudienceDefinitionID) & (surveyAudienceDefinitionID > 0))
                    {
                        //we will take a look at the parameters
                        numOptions++;
                        //load the params if needed
                        filter.GetParams();
                        bValid = ValidateOptionsParams(usersurvey, project, filter.FilterOptions);
                    }
                    //if any option is valid then we don't need to keep going
                    if ((bValid) & (numOptions > 0))
                    {
                        break;
                    }
                }

                //if we are looking a a ResponseList Item
                if (surveyQuestionResponseID > 0)
                {
                    //and we never checked anything...then
                    //it's actually FALSE (because we don't want to hide it)
                    if (numOptions == 0)
                    {
                        bValid = false;
                    }
                }
                //return if this passes the options
            }

            return bValid;
        }


        public static bool ValidateSurveyRoom(UserSurvey usersurvey, Project project, SurveyRoom surveyRoom)
        {

            bool bValid = true;
            int numOptions = 0;


            //we want to loop through all the options
            //if there are no options, then the statement is true (default value above)
            for (int optionCounter = 0; optionCounter < project.Filters.Length; optionCounter++)
            {
                //this will process only SURVEY QUESTION
                if ((project.Filters[optionCounter].SurveyRoomID == surveyRoom.SurveyRoomID) & (surveyRoom.SurveyRoomID > 0))
                {
                    //we will take a look at the parameters
                    numOptions++;

                    //load the params if needed
                    project.Filters[optionCounter].GetParams();
                    bValid = ValidateOptionsParams(usersurvey, project, project.Filters[optionCounter].FilterOptions);

                    //if it's valid, then let's check if we need to check the market
                    if (bValid)
                    {
                        if (!surveyRoom.AllMarkets)
                        {
                            bValid = false; //we want to turn off valid and will only turn it back on if we find a matching market
                            SurveyRoomMarket[] surveyRoomMarketList = SurveyRoomMarket.ListBySurveyRoom(surveyRoom.SurveyRoomID);
                            for (int marketCounter = 0; marketCounter < surveyRoomMarketList.Length; marketCounter++)
                            {
                                SurveyRoomMarket surveyRoomMarket = surveyRoomMarketList[marketCounter];
                                SurveyMarket surveyMarket = new SurveyMarket(surveyRoomMarket.SurveyMarketID);
                                if (surveyMarket.MarketID == usersurvey.SurveyUserMarketID)
                                {
                                    bValid = true;
                                    break;
                                }


                            }

                        }
                    }                    
                }
                
                //if any option is valid then we don't need to keep going
                if ((bValid) & (numOptions > 0))
                {
                    break;
                }
            }
            
            return bValid;
        }

        public static bool ValidateOptionsParams(UserSurvey usersurvey, Project project, FilterOptions[] paramOptions)
        {

            bool bValid = true;
            string sDataCheck = "";

            for (int paramCounter = 0; paramCounter < paramOptions.Length; paramCounter++)
            {
                FilterOptions currentParam = paramOptions[paramCounter];
                switch (currentParam.OptionSurveyQuestionID)
                #region
                {

                    case Globals.OPTION_QUOTAS:
                        //Quotas
                        if (currentParam.OptionSurveyQuotaID != 0)
                        {
                            bValid = ValidateOptionsQuota(project, currentParam.OptionSurveyQuotaID, currentParam.OptionOperator);
                        }
                        else
                        {
                            bValid = ValidateOptionsQuota(project, Functions.cmm_cint(currentParam.OptionValues), currentParam.OptionOperator);
                        }
                        break;
                    case Globals.OPTION_SURVEYPANELS:
                        //Survey Panels
                        sDataCheck = usersurvey.SurveyPanelID.ToString();
                         bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                      
                        break;
                    case Globals.OPTION_DATASOURCE:                       
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_MARKET:
                       
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_ANSWER_COUNT:
                        string tempAnswer = usersurvey.GetData(currentParam.OptionValueSurveyQuestionID2);
                        int numAnswers = 0;
                        if (!string.IsNullOrEmpty(tempAnswer))
                        {
                            string[] dataAnswerCount = Functions.Split(tempAnswer);
                            numAnswers = dataAnswerCount.Length;
                        }
                        bValid = ValidateOptionsData(numAnswers.ToString(), currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_WALKTHROUGH:
                        //Walkthrough
                        if (usersurvey.WalkThrough)
                        {
                            sDataCheck = "1";
                        }
                        else
                        {
                            sDataCheck = "0";
                        }
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_FOCUSBLOG_MARKET:
                        //Get the market associated with that zip
                        sDataCheck = usersurvey.SurveyUserMarketID.ToString();
                        //validate it			
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_FOCUSBLOG_ROOM:
                        //Get the market associated with that zip
                        sDataCheck = usersurvey.RoomID.ToString();
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_SURVEYLANGUAGE:
                        //Survey Language
                        sDataCheck = usersurvey.SurveyLanguage.ToString();
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_MARKETBYZIP:
                        //Get the market associated with that zip
                        sDataCheck = Zipcode.GetMarketID(usersurvey.GetData(project, "ZIP"), project.ProjectID).ToString();
                        //validate it			
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_USER_SURVEY_MARKET:
                        //Get the market associated with that zip
                        sDataCheck = usersurvey.SurveyUserMarketID.ToString();
                        //validate it			
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_USER_MARKET:
                        //Get the market associated with that zip
                        sDataCheck = usersurvey.SurveyUserMarketID.ToString();
                        //validate it			
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case Globals.OPTION_VALIDATE_EMAIL:
                        //check their email and get a list of all the projects
                        UserSurvey[] focusGroupUserSurveyList = FocusGroupPlatform.GetUserPastProjects(usersurvey.SurveyEmail);

                        //create list 
                        sDataCheck = "";
                        for (int counter = 0; counter < focusGroupUserSurveyList.Length; counter++)
                        {
                            UserSurvey checkUserSurvey = focusGroupUserSurveyList[counter];
                            if (!string.IsNullOrEmpty(sDataCheck))
                            {
                                sDataCheck += ",";
                            }
                            sDataCheck += checkUserSurvey.ProjectID;
                        }
                        bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator);
                        break;
                    case 0:
                        //Nothing
                        bValid = true;
                        break;
                    default:
                    //Actual Question
                        string sDataCheck2 = "";
                        sDataCheck = usersurvey.GetData(currentParam.OptionSurveyQuestionID);

                        if ((string.IsNullOrEmpty(sDataCheck)) && (usersurvey.QualifierUserSurvey != null))
                        {
                            sDataCheck = usersurvey.QualifierUserSurvey.GetData(currentParam.OptionSurveyQuestionID);
                        }
                        //if we want to compare this against another quesiton
                        if (currentParam.OptionValueSurveyQuestionID2 > 0)
                        {
                            sDataCheck2 = usersurvey.GetData(currentParam.OptionValueSurveyQuestionID2);
                            bValid = ValidateOptionsData(sDataCheck, sDataCheck2, currentParam.OptionOperator, true, usersurvey.SurveyUserMarketID);
                        }
                        else
                        {
                            bValid = ValidateOptionsData(sDataCheck, currentParam.OptionValues, currentParam.OptionOperator, true, usersurvey.SurveyUserMarketID);                       
                        }
                        break;
                }
                #endregion

                //if at anytime, they don't qualify, then they don't qualify for this option
                if (bValid == false)
                {
                    paramCounter = paramOptions.Length;
                }
            }

            //return the final result
            return bValid;
        }

        public static bool ValidateOptionsData(string sUserData, string sOptionValues, string sOperator, bool surveyQuestionCheck = false, int userSurveyMarketID = 0)
        {

            bool bValidData = true;
            int value1 = 0;
            int value2 = 0;
            string newOptionValues = "";

            //if it's a survey question

            if (surveyQuestionCheck)
            {
                //split out the options
                string[] tempOptionValues = Functions.Split(sOptionValues);
                for (int counter = 0; counter < tempOptionValues.Length; counter++)
                {
                    string tempOption = tempOptionValues[counter];
                    string[] marketOptions = Functions.Split(tempOption, ":");
                    
                    //we have markets
                    if (marketOptions.Length > 1)
                    {
                        int marketID = Functions.cmm_cint(marketOptions[1]);
                        if ((marketID == userSurveyMarketID) || (marketID == 0))
                        {
                            if (!string.IsNullOrEmpty(newOptionValues))
                            {
                                newOptionValues += ",";
                            }

                            newOptionValues += marketOptions[0];
                        }
                        
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(newOptionValues))
                        {
                            newOptionValues += ",";
                        }

                        newOptionValues += marketOptions[0];
                    }
                    
                }

                sOptionValues = newOptionValues;
            }
            switch (sOperator)
            {
                case "EXECUTED":
                    if (!string.IsNullOrEmpty(sUserData))
                    {
                        bValidData = true;
                    }
                    else
                    {
                        bValidData = false;
                    }
                    break;
                case "==":
                    //EXACT MATCH
                    if (Functions.cmm_matchAll(sUserData, sOptionValues))
                    {
                        bValidData = true;
                    }
                    else
                    {
                        bValidData = false;
                    }
                    break;
                case "=":
                    if (Functions.cmm_findValue(sUserData, sOptionValues))
                    {
                        bValidData = true;
                    }
                    else
                    {
                        bValidData = false;
                    }
                    break;
                case "<>":
                    if (Functions.cmm_findValue(sUserData, sOptionValues))
                    {
                        bValidData = false;
                    }
                    else
                    {
                        bValidData = true;
                    }
                    break;
                case "<=":
                    value1 = Functions.cmm_cint(sUserData);
                    value2 = Functions.cmm_cint(sOptionValues);

                    if (value1 <= value2)
                    {
                        bValidData = true;
                    }
                    else
                    {
                        bValidData = false;
                    }
                    break;
                case ">=":
                    value1 = Functions.cmm_cint(sUserData);
                    value2 = Functions.cmm_cint(sOptionValues);
                    if (value1 >= value2)
                    {
                        bValidData = true;
                    }
                    else
                    {
                        bValidData = false;
                    }
                    break;
                default:
                    bValidData = true;
                    break;
            }

            return bValidData;
        }

        public static bool ValidateOptionsQuota(Project project, int quotaID, string sOperator)
        {
            bool bQuotaFull = Quota_IsFull(project, quotaID);
            bool bValid = false;

            switch (sOperator)
            {
                case "FULL":
                    if (bQuotaFull)
                    {
                        bValid = true;
                    }
                    else
                    {
                        bValid = false;
                    }
                    break;
                case "NOT FULL":
                    if (bQuotaFull)
                    {
                        bValid = false;
                    }
                    else
                    {
                        bValid = true;
                    }
                    break;
            }

            return bValid;
        }
  
        public static bool Quota_IsFull(Project project, int quotaID)
        {

            bool quotaFull = false;
            Quota quota = new Quota();

            quota = project.GetQuota(quotaID);

            if (quota.WebRemaining <= 0)
            {
                quotaFull = true;
            }
            else
            {
                quotaFull = false;
            }

            return quotaFull;
        }

        
        public static string UserDefinedFields(string writeText, ref UserSurvey usersurvey)
        {

            if (usersurvey != null)
            {
               
                writeText = Functions.cmm_replace(writeText, "[USERSURVEY_ID]", usersurvey.UserSurveyID);

                //now let's do some user survey fields
                writeText = Functions.cmm_replace(writeText, "[SURVEY_REWARDS_VALUE]", "N/A");
                writeText = Functions.cmm_replace(writeText, "[REWARDS_AMOUNT]", "N/A");
                writeText = Functions.cmm_replace(writeText, "[REWARDS]", "N/A");
                writeText = Functions.cmm_replace(writeText, "[SURVEY_REWARD_EARNED]", "N/A");

            }

            return writeText;
        }


        public static string UpdateCustomParamValue(CustomParam param, UserSurvey userSurvey, Project project, string writeText)
        {
            bool validParam = true;
            
            //update any STANDARD PREDEFINED
            if (Functions.cmm_stringExists(writeText, "[TOTALHOOKS]"))
            {
             //   int numHooks = project.GetMasterHooks();
          //      writeText = Functions.cmm_replace(writeText, "[TOTALHOOKS]", numHooks);
            }

            //check if the param is valid
            validParam = ResearchFM.ValidateOptions(userSurvey, project, 0, 0, 0, param.SurveyQuestionParamID);

                    
            return writeText;

        }
        public static string UpdateCustomParams(string writeText, SurveyQuestion surveyQuestion, UserSurvey usersurvey, Project project)
        {
            bool validParam = true;

            if (usersurvey == null)
            {
                usersurvey = new UserSurvey();
            }

            if (surveyQuestion == null)
            {
                surveyQuestion = new SurveyQuestion();
            }

            if (project != null)
            {
                

                for (int paramCounter = 0; paramCounter < project.CustomParams.Length; paramCounter++)
                {
                    CustomParam tempParam = project.CustomParams[paramCounter];

                    if (project.CustomParams[paramCounter].SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                    {
                        validParam = ResearchFM.ValidateOptions(usersurvey, project, 0, 0, 0, tempParam.SurveyQuestionParamID);
                        if ((validParam) & (tempParam.Param_FilterOption))
                        {                           
                            switch (tempParam.ParamTypeID)
                            {
                                #region
                                case 1:     //Text Value
                                    #region
                                    switch (usersurvey.SurveyLanguage)
                                    {
                                        case Globals.LANGUAGE_SPANISH:
                                            //if there is not spanish then do english
                                            if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                            {
                                                writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.ParamValue);
                                            }
                                            else
                                            {
                                                writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.SpanishParamValue);
                                            }
                                            break;
                                        default:
                                            writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.ParamValue);
                                            break;
                                    }
                                    break;
                                    #endregion
                                case 2:     //Question
                                    #region
                                    string userData = usersurvey.GetData(tempParam.ParamSurveyQuestionID, true);

                                    //if userdata is blank, then let's check the verbatim
                                    if (string.IsNullOrEmpty(userData))
                                    {
                                        userData = usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID);                                        
                                    }

                                    //if this is looking for OTHER from a previous questions the user data comes in that wy
                                    if (Functions.cmm_stringExists(userData, "[OTHER]"))
                                    {
                                        //find the custom paramters for the param survey qquestion id
                                        CustomParam[] otherCustomParamList = CustomParam.FindCustomParamBySurveyQuestionID(project.CustomParams, tempParam.ParamSurveyQuestionID);
                                        CustomParam otherCustomParam = CustomParam.FindCustomParamByParamName(otherCustomParamList, "[OTHER]");

                                        if (otherCustomParam.ParamSurveyQuestionID > 0)
                                        {

                                            userData = usersurvey.GetDataVerbatim(otherCustomParam.ParamSurveyQuestionID);
                                        }
                                    }

                                    if (Functions.cmm_stringExists(writeText, "[OTHER]"))
                                    {
                                        writeText = Functions.cmm_replace(writeText, tempParam.ParamName, usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID));
                                    }
                                    else
                                    {
                                        writeText = Functions.cmm_replace(writeText, tempParam.ParamName, userData);
                                    }
                                    break;
                                    #endregion
                                case 3:     //media
                                    #region
                                    string mediaFile = "";
                                   
                                    switch (usersurvey.SurveyLanguage)
                                    {
                                        case Globals.LANGUAGE_SPANISH:
                                            //if there is not spanish then lets see if there is a spanish version and if not, then use ENG
                                            if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                            {
                                                string tempSpanishFile = "spanish_" + tempParam.ParamValue;

                                                //let's see if the spanish version of the file exists
                                                if (CMM.Media.SurveyMediaFileExits(usersurvey.ProjectID, tempSpanishFile))
                                                {
                                                    mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempSpanishFile);
                                                }
                                                else
                                                {
                                                    mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                                }
                                            }
                                            else
                                            {
                                                mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.SpanishParamValue);
                                            }
                                            break;
                                        default:
                                            mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                            break;
                                    }

                                    if (!string.IsNullOrEmpty(mediaFile))
                                    {
                                        mediaFile = "<img class='img-fluid' src='" + mediaFile + "'/>";
                                    }
                                    writeText = Functions.cmm_replace(writeText, tempParam.ParamName, mediaFile);

                                    break;
                                    #endregion
#endregion
                            }//switch
                        }
                    }
                }

                //see if there is a global paramter question
                CMM.SurveyQuestion globalSurveyQuestion = project.GetGlobalParameterQuestion();

                //if a global param question is FOUND
                if (globalSurveyQuestion.SurveyQuestionID > 0)
                {
                    //only get the params for this question
                    CustomParam[] paramList = globalSurveyQuestion.GetParams(project);

                    //loopo through all the params
                    for (int paramCounter = 0; paramCounter < paramList.Length; paramCounter++)
                    {
                        CustomParam tempParam = paramList[paramCounter];

                        //loop through all the questions and see if there is anything
                        //in any qustion
                        for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                        {
                            SurveyQuestion tempSurveyQuestion = project.SurveyQuestions[questionCounter];

                            switch (tempParam.ParamTypeID)
                            {
                                #region
                                case 1:     //Text Value
                                    #region
                                    switch (usersurvey.SurveyLanguage)
                                    {
                                        case Globals.LANGUAGE_SPANISH:
                                            //if there is not spanish then do english
                                            if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                            {
                                                writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.ParamValue);
                                            }
                                            else
                                            {
                                                writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.SpanishParamValue);
                                            }
                                            break;
                                        default:
                                            writeText = Functions.cmm_replace(writeText, tempParam.ParamName, tempParam.ParamValue);
                                            break;
                                    }
                                    break;
                                #endregion
                                case 2:     //Question
                                    #region
                                    string userData = usersurvey.GetData(tempParam.ParamSurveyQuestionID, true);

                                    //if userdata is blank, then let's check the verbatim
                                    if (string.IsNullOrEmpty(userData))
                                    {
                                        userData = usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID);
                                    }


                                    if (Functions.cmm_stringExists(writeText, "[OTHER]"))
                                    {
                                        writeText = Functions.cmm_replace(writeText, tempParam.ParamName, usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID));
                                    }
                                    else
                                    {
                                        writeText = Functions.cmm_replace(writeText, tempParam.ParamName, userData);
                                    }
                                    break;
                                #endregion
                                case 3:     //media
                                    #region
                                    string mediaFile = "";

                                    switch (usersurvey.SurveyLanguage)
                                    {
                                        case Globals.LANGUAGE_SPANISH:
                                            //if there is not spanish then lets see if there is a spanish version and if not, then use ENG
                                            if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                            {
                                                string tempSpanishFile = "spanish_" + tempParam.ParamValue;

                                                //let's see if the spanish version of the file exists
                                                if (CMM.Media.SurveyMediaFileExits(usersurvey.ProjectID, tempSpanishFile))
                                                {
                                                    mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempSpanishFile);
                                                }
                                                else
                                                {
                                                    mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                                }
                                            }
                                            else
                                            {
                                                mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.SpanishParamValue);
                                            }
                                            break;
                                        default:
                                            mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                            break;
                                    }

                                    if (!string.IsNullOrEmpty(mediaFile))
                                    {
                                        mediaFile = "<img class='img-fluid' src='" + mediaFile + "'/>";
                                    }
                                    writeText = Functions.cmm_replace(writeText, tempParam.ParamName, mediaFile);

                                    break;
                                    #endregion
                                    #endregion
                            }//switch

                            //now let's do response list
                            if (tempSurveyQuestion.ResponseList != null)
                            {
                                for (int responseListCounter = 0; responseListCounter < tempSurveyQuestion.ResponseList.Length; responseListCounter++)
                                {
                                    ResponseList responseOption = tempSurveyQuestion.ResponseList[responseListCounter];

                                    switch (tempParam.ParamTypeID)
                                    {
                                        #region
                                        case 1:     //Text Value
                                            #region
                                            switch (usersurvey.SurveyLanguage)
                                            {
                                                case Globals.LANGUAGE_SPANISH:
                                                    //if there is not spanish then do english
                                                    if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                                    {
                                                        responseOption.EnglishOptionText = Functions.cmm_replace(responseOption.EnglishOptionText, tempParam.ParamName, tempParam.ParamValue);
                                                    }
                                                    else
                                                    {
                                                        responseOption.SpanishOptionText = Functions.cmm_replace(responseOption.SpanishOptionText, tempParam.ParamName, tempParam.SpanishParamValue);
                                                    }
                                                    break;
                                                default:
                                                    responseOption.EnglishOptionText = Functions.cmm_replace(responseOption.EnglishOptionText, tempParam.ParamName, tempParam.ParamValue);
                                                    break;
                                            }
                                            break;
                                        #endregion
                                        case 2:     //Question
                                            #region
                                            string userData = usersurvey.GetData(tempParam.ParamSurveyQuestionID, true);

                                            //if userdata is blank, then let's check the verbatim
                                            if (string.IsNullOrEmpty(userData))
                                            {
                                                userData = usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID);
                                            }


                                            if (Functions.cmm_stringExists(writeText, "[OTHER]"))
                                            {
                                                responseOption.EnglishOptionText = Functions.cmm_replace(responseOption.EnglishOptionText, tempParam.ParamName, usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID));
                                                responseOption.SpanishOptionText = Functions.cmm_replace(responseOption.SpanishOptionText, tempParam.ParamName, usersurvey.GetDataVerbatim(tempParam.ParamSurveyQuestionID));
                                            }
                                            else
                                            {
                                                responseOption.EnglishOptionText = Functions.cmm_replace(responseOption.EnglishOptionText, tempParam.ParamName, userData);
                                            }
                                            break;
                                        #endregion
                                        case 3:     //media
                                            #region
                                            string mediaFile = "";

                                            switch (usersurvey.SurveyLanguage)
                                            {
                                                case Globals.LANGUAGE_SPANISH:
                                                    //if there is not spanish then lets see if there is a spanish version and if not, then use ENG
                                                    if (string.IsNullOrEmpty(tempParam.SpanishParamValue))
                                                    {
                                                        string tempSpanishFile = "spanish_" + tempParam.ParamValue;

                                                        //let's see if the spanish version of the file exists
                                                        if (CMM.Media.SurveyMediaFileExits(usersurvey.ProjectID, tempSpanishFile))
                                                        {
                                                            mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempSpanishFile);
                                                        }
                                                        else
                                                        {
                                                            mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.SpanishParamValue);
                                                    }
                                                    break;
                                                default:
                                                    mediaFile = Media.SurveyMediaFilePath(usersurvey.ProjectID, tempParam.ParamValue);
                                                    break;
                                            }

                                            if (!string.IsNullOrEmpty(mediaFile))
                                            {
                                                mediaFile = "<img class='img-fluid' src='" + mediaFile + "'/>";
                                            }
                                            responseOption.EnglishOptionText = Functions.cmm_replace(responseOption.EnglishOptionText, tempParam.ParamName, mediaFile);
                                            responseOption.SpanishOptionText = Functions.cmm_replace(responseOption.SpanishOptionText, tempParam.ParamName, mediaFile);

                                            break;
                                            #endregion
                                            #endregion
                                    }//switch
                                }
                            }

                        }                        
                    }

                }

            }

            return writeText;

        }

        public static string ContactSupportLink(int emailSentID = 0, string emailSentRandomCode = "", string linkType = "html")
        {
            string link = Functions.WebsiteSurveyResearchFM() + "contact.aspx?ems=" + emailSentID + "&emr=" + emailSentRandomCode;
            string fullLink = "";

            switch (linkType)
            {
                case "text":
                    fullLink = "Support: " + link;
                    break;
                default:
                    fullLink = "<a href=\"" + link + "\">Click For Support</a>";
                    break;
            }
            return fullLink;
        }
        #endregion

        public class SystemStats
        {
             public string ProjectName = "";
            public int NumUsers = 0;

            public SystemStats()
            { }
            
        }

     
        public class CompletionReport
        {

            public int TotalCompletes = 0;
             public string MarketName = "";
             public string SalesOrderName = "";
            public int SalesOrderID = 0;
            public int TotalValue = 0;
            
            //callout specific
             public string ProjectName = "";
            public int ProjectID = 0;
             public string DateReportDue = "";

            public CompletionReport() { }

            public static ResearchFM.CompletionReport[] Load(int month, int year, int projectTypeID)
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CompletionReport[] theList = null;

                
                data.StoredProcedure = "ResearchFM_CompletionReport";
                data.AddParam("@Month", month);
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "CompletionReport");
                theList = new CompletionReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CompletionReport();
                    theList[counter].MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    theList[counter].TotalCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalCompletes"));
                    theList[counter].TotalValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalValue"));

                    switch (projectTypeID)
                    {
                        case Globals.CALLOUT:
                             theList[counter].ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                            theList[counter].ProjectName = DatabaseConnect.DataRowField(row, "ProjectName");
                            theList[counter].DateReportDue = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ReportDueDate"));
                           break;
                        default:
                            theList[counter].SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                            theList[counter].SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                            break;
                    }
                    counter++;
                }

                return theList;

            }
        }
    } //class ResearchFM

    [DataContract]
    public class ResearchFMError
    {
      
        #region
        [DataMember]
         public string ErrorCode = "";
        [DataMember]
         public string ErrorMessage = "";
        [DataMember]
        public string AdminMessage = "";

        #endregion

       
        #region

        public ResearchFMError()
        {
            this.ErrorCode = Functions.FormData("err");
            this.LoadRecord();
        }

        public ResearchFMError(string _errorCode)
        {
            this.ErrorCode = _errorCode;
            this.LoadRecord();
        }

        #endregion

       
        #region



        public void LoadRecord(DataRow row)
        {
            try
            {
                this.ErrorCode = DatabaseConnect.DataRowField(row, "MessageCode");
                this.ErrorMessage = DatabaseConnect.DataRowField(row, "UserMessage");
                this.AdminMessage = DatabaseConnect.DataRowField(row, "AdminMessage");
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMError.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error Code", this.ErrorCode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
            }

        }

        public void LoadRecord()
        {
            //open up a LOG to track the processing
            Log processLog = new Log("ResearchFMError.LoadData", Functions.WebsiteRootLocation());
            processLog.AddNote("Error Code", this.ErrorCode);

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "Message_Process";
                data.AddParam("@Type", "message-information");
                data.AddParam("@MessageCode", this.ErrorCode);
                dt = data.GetData(true, "Function ResearchFMError.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.ErrorMessage = Functions.cmm_cstr(row["UserMessage"]);
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMError.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error Code", this.ErrorCode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            if (this.ErrorMessage == "")
            {
                this.ErrorMessage = "Sorry! Not sure of the problem!";
            }
        }

        public static ResearchFMError[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;
            ResearchFMError[] theList = null;

            try
            {
               
                data.StoredProcedure = "Message_Process";
                data.AddParam("@Type", "message-list");
                dt = data.GetData(true, "ResearchFMError.List");
                theList = new ResearchFMError[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ResearchFMError();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResearchFMError.List", Functions.WebsiteRootLocation());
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
         public string GetJson()
        {
            //this will write out the results of this class in a json Object
            return CMM.JSON.jsonWriteClass(this);

        }

        #endregion
    }//ResearchFMError
    

}	//namespcae CMM