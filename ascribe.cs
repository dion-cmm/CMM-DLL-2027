using System;
using System.IO;
using System.Data;
using System.Xml;
using System.Net;

using Newtonsoft.Json;

namespace CMM
{
    public class CMMAscribe
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 60;
        /*************************************************************************/

        public const string verbatimProcessFileName = "verbatim.csv";  

        public class AscribeAuthenication
        {
            public string authenticationToken { get; set; }
             public string errors { get; set; }


            public AscribeAuthenication() { }

        }
        public class AscribeStudy
        {
            public int key = 0;
             public string StudyID = "";
             public string status = "";
            public AscribeQuestions[] questions = null;
            public bool ProcesStudy = false;
            public AscribeStudy() { }

            public void GetQuestions(AscribeAuthenication authToken)
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://webservices.languagelogic.net/coder/questions/" + this.key);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Headers["cache-control"] = "no-cache";
                httpWebRequest.Headers["authentication"] = authToken.authenticationToken;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    var result = streamReader.ReadToEnd();
                    dynamic dyn = JsonConvert.DeserializeObject(result);
                    int numQuestions = 0;

                    foreach (var obj in dyn.questions)
                    {
                        numQuestions++;
                    }

                    this.questions = new AscribeQuestions[numQuestions];

                    int questionCounter = 0;
                    foreach (var obj in dyn.questions)
                    {
                        this.questions[questionCounter] = new AscribeQuestions();
                        foreach (var obj2 in obj)
                        {
                            switch (obj2.Name)
                            {
                                case "key":
                                    this.questions[questionCounter].key = obj2.Value;
                                    break;
                                case "id":
                                    this.questions[questionCounter].id = obj2.Value;
                                    break;
                                case "codebookKey":
                                    this.questions[questionCounter].codebookKey = obj2.Value;
                                    break;
                                case "countResponses":
                                    this.questions[questionCounter].countResponses = CMM.Functions.cmm_cint(obj2.Value);
                                    break;
                                case "countResponsesCoded":
                                    this.questions[questionCounter].countResponsesCoded = CMM.Functions.cmm_cint(obj2.Value);
                                    break;
                                case "countTranscriptions":
                                    this.questions[questionCounter].countTranscriptions = CMM.Functions.cmm_cint(obj2.Value);
                                    break;
                                case "countTranslations":
                                    this.questions[questionCounter].countTranslations = CMM.Functions.cmm_cint(obj2.Value);
                                    break;

                            }


                        }

                        questionCounter++;

                    }
                }
            }
            public void ProcessQuestionVerbatims()
            {
                //so get the current project and load the questions
                int projectID = CMM.Functions.cmm_cint(this.StudyID);

                if (this.key == 11603)
                {
                    projectID = 306195;
                }

                Project project = new Project(projectID);
                project.LoadQuestions();
                int numRecordsProcessed = 0;

                //make sure we have a valid project
                if (project.ProjectID == 0)
                {
                    Email email = new Email(Email.INTRANET, 0 );
                    email.To = Globals.MASTER_EMAIL;
                    email.Subject = "Bad Ascribe Study: " + this.StudyID;
                    email.Message = "Study " + this.StudyID + "<br>";
                    email.Message += "isn't valid";
                    email.Send();                    
                    return;
                }

                //first loop through all the questions and create an VC questions that don't exists
                for (int questionCounter = 0; questionCounter < this.questions.Length; questionCounter++)
                {
                    AscribeQuestions question = this.questions[questionCounter];
                    if (question.countResponsesCoded > 0)
                    {
                        //get the current question and make sure it's not blankd
                        string questionLabel = question.id; //get the question

                        //create the VerbatimCode
                        string questionLabel_datastore = questionLabel + "_VC";

                        if (!string.IsNullOrEmpty(questionLabel))
                        {
                            //see if we can find the question in the survey
                            SurveyQuestion surveyQuestion = project.GetSurveyQuestion(questionLabel);

                            //first make sure there is a question that exists
                            if (surveyQuestion.SurveyQuestionID > 0)
                            {
                                //let's make sure we want to do Ascribe
                                if (surveyQuestion.AscribeExport)
                                {
                                    //check to see if we already have the Verbatim Code question
                                    SurveyQuestion surveyQuestionVerbatimCode = project.GetSurveyQuestion(questionLabel_datastore);

                                    
                                    //only if it doesn't exists
                                    if (surveyQuestionVerbatimCode.SurveyQuestionID == 0)
                                    {
                                        //create a new question and add it
                                        surveyQuestionVerbatimCode = new SurveyQuestion();
                                        surveyQuestionVerbatimCode.ProjectID = projectID;
                                        surveyQuestionVerbatimCode.Add(surveyQuestionVerbatimCode.ProjectID);

                                        //Update Values, and set the Show order and the temp show order (+1)
                                        //to make the question after 
                                        surveyQuestionVerbatimCode.Update("StoreQuestion", questionLabel_datastore);
                                        surveyQuestionVerbatimCode.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_DATA_STORE);
                                        surveyQuestionVerbatimCode.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                                        surveyQuestionVerbatimCode.Update("TempShowOrder", 1);
                                    }
                                    else
                                    {
                                        //and because this is a fresh run, we want to delete the codes
                                        ResponseList.RemoveAll(surveyQuestionVerbatimCode.SurveyQuestionID);

                                        //remove all data for this survey question
                                        surveyQuestionVerbatimCode.RemoveData();
                                    }


                                    //now loop through all the responses for this questions
                                    for (int responseCounter = 0; responseCounter < question.responses.Length; responseCounter++)
                                    {
                                        AscribeResponses response = question.responses[responseCounter];

                                        int userSurveyID = CMM.Functions.cmm_cint(response.rid); //get the USID for this response
                                        UserSurvey userSurvey = new UserSurvey(userSurveyID);
                                        userSurvey.LoadSurveyData();
                                        string userData = "";

                                        if (response.CodeKey.Length > 0)
                                        {
                                            numRecordsProcessed++;
                                            for (int codeKeyCounter = 0; codeKeyCounter < response.CodeKey.Length; codeKeyCounter++)
                                            {
                                                int codeKeyID = response.CodeKey[codeKeyCounter];
                                                AscribeCodeBook codeBook = question.FindCodeBook(codeKeyID);

                                                string optionValue = codeBook.outputId;
                                                string optionText = codeBook.description;

                                                if (!string.IsNullOrEmpty(optionValue))
                                                {
                                                    //we want to build the user data string that 
                                                    //we will update the data
                                                    if (!string.IsNullOrEmpty(userData))
                                                    {
                                                        userData += ",";
                                                    }
                                                    userData += optionValue;

                                                    //to make sure we have the most updated Response List
                                                    surveyQuestionVerbatimCode.GetResponseList();

                                                    //check to see if that response list option already exists 
                                                    //for that survey question
                                                    ResponseList responseOption = surveyQuestionVerbatimCode.GetResponseOption(optionValue);

                                                    //if it can't be found, then let's add
                                                    if (responseOption.SurveyQuestionResponseID == 0)
                                                    {
                                                        //we want to add the item to the response list
                                                        ResponseList addResponseList = new ResponseList();
                                                        addResponseList.SurveyQuestionID = surveyQuestionVerbatimCode.SurveyQuestionID;
                                                        addResponseList.OptionValue = optionValue;
                                                        addResponseList.EnglishOptionText = optionText;
                                                        addResponseList.Add();
                                                    }
                                                }
                                                
                                            }

                                            //write the data for this user and this qustion..it will remove the current data first
                                            userSurvey.WriteData(project, surveyQuestionVerbatimCode.SurveyQuestionID, 0, userData, "", 1);
                                        }
                                       
                                    }
                                }
                            }
                        }                                                
                    }                    
                }

                //when done, reorder the Question List
                SurveyQuestion.ReOrder(projectID);
               
                //update some survey variables
                //this will tag the end
                project.Update("AscribeVerbatimProcessed", "getdate()");
                project.Update("AscribeVerbatimNumRecords", numRecordsProcessed);                
            }
        }
        public class AscribeQuestions
        {
            public int key = 0;
             public string codebookKey = "";
            public string id = "";
            public int countResponses = 0;
            public int countResponsesCoded = 0;
            public int countTranscriptions = 0;
            public int countTranslations = 0;
            public AscribeResponses[] responses = null;
            public AscribeCodeBook[] codeBooks = null;

            public AscribeQuestions() { }
            public void GetResponses(AscribeAuthenication authToken)
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://webservices.languagelogic.net/coder/responses/" + this.key);
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Headers["cache-control"] = "no-cache";
                httpWebRequest.Headers["authentication"] = authToken.authenticationToken;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    var result = streamReader.ReadToEnd();
                    dynamic dyn = JsonConvert.DeserializeObject(result);
                    int numResponses = 0;

                    foreach (var obj in dyn.responses)
                    {
                        numResponses++;
                    }

                    this.responses = new AscribeResponses[numResponses];

                    int responseCounter = 0;
                    foreach (var obj in dyn.responses)
                    {
                        this.responses[responseCounter] = new AscribeResponses();

                        this.responses[responseCounter].rid = Functions.cmm_cstr(obj.rid);


                        int numCodeKeys = 0;
                        foreach (var code in obj.codeKeys)
                        {
                            numCodeKeys++;
                        }

                        this.responses[responseCounter].CodeKey = new int[numCodeKeys];

                        int codeKeyCounter = 0;
                        foreach (var code in obj.codeKeys)
                        {
                            int codeKey = Functions.cmm_cint(code);
                            this.responses[responseCounter].CodeKey[codeKeyCounter] = new int();
                            this.responses[responseCounter].CodeKey[codeKeyCounter] = codeKey;
                            codeKeyCounter++;
                        }

                        responseCounter++;

                    }
                }
            }
            public void GetCodeBooks(AscribeAuthenication authToken)
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://webservices.languagelogic.net/coder/codebooks/" + this.codebookKey + "?tree=true");
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Method = "GET";
                httpWebRequest.Headers["cache-control"] = "no-cache";
                httpWebRequest.Headers["authentication"] = authToken.authenticationToken;

                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    var result = streamReader.ReadToEnd();
                    dynamic dyn = JsonConvert.DeserializeObject(result);
                    int numCodeBooks = 0;

                    foreach (var obj in dyn.codebook)
                    {
                        numCodeBooks++;
                    }

                    this.codeBooks = new AscribeCodeBook[numCodeBooks];

                    int codeBookCounter = 0;
                    foreach (var obj in dyn.codebook)
                    {
                        this.codeBooks[codeBookCounter] = new AscribeCodeBook();

                        foreach (var obj2 in obj)
                        {
                            switch (obj2.Name)
                            {
                                case "key":
                                    this.codeBooks[codeBookCounter].key = obj2.Value;
                                    break;
                                case "description":
                                    this.codeBooks[codeBookCounter].description = obj2.Value;
                                    break;
                                case "outputId":
                                    this.codeBooks[codeBookCounter].outputId = obj2.Value;
                                    break;

                            }


                        }


                        codeBookCounter++;

                    }
                }
            }
            public AscribeCodeBook FindCodeBook(int codeBookKey)
            {
                AscribeCodeBook findCodeBook = new AscribeCodeBook();

                for (int counter = 0; counter < this.codeBooks.Length; counter++)
                {
                    AscribeCodeBook codeBook = this.codeBooks[counter];
                    if (codeBook.key == codeBookKey)
                    {
                        return codeBook;
                    }
                }

                return findCodeBook;
            }

        }
        public class AscribeResponses
        {
             public string rid = "";
             public string Text = "";

            public int[] CodeKey = null;


            public AscribeResponses() { }



        }
        public class AscribeCodeBook
        {
            public int key = 0;
             public string description = "";
            public string outputId = "";

            public AscribeCodeBook() { }
        }

        public static string UploadFile(int projectID)
        {
            return DownloadSurveyFile(projectID);
        }
        public static string UploadFile(string fullPath)
        {
            string ftpServer = GlobalSettings.GetValue(44);
            string ftpUserName = GlobalSettings.GetValue(45);
            string ftpPassword = GlobalSettings.GetValue(46);
            int ftpPort = Functions.cmm_cint(GlobalSettings.GetValue(261));

            string fileName = Path.GetFileName(fullPath);
            JSONMessage result = FTP.UploadSFT(ftpServer, ftpPort, fileName, fullPath, ftpUserName, ftpPassword);

            string writeResult = result.success.ToString() + ": " + result.message;
            return writeResult;
        }
        public static string UploadFileNew(string fullPath)
        {
            string ftpServer = GlobalSettings.GetValue(44);
            string ftpUserName = GlobalSettings.GetValue(45);
            string ftpPassword = GlobalSettings.GetValue(46);
            int ftpPort = Functions.cmm_cint(GlobalSettings.GetValue(261));

            string fileName = Path.GetFileName(fullPath);
            JSONMessage result = FTP.UploadSFT(ftpServer, ftpPort, fileName, fullPath, ftpUserName, ftpPassword);

            string writeResult = result.success.ToString() + ": " + result.message;

            CMM.Functions.cmm_write(writeResult);
            return writeResult;
        }
        public static string DownloadSurveyFile(int projectID, bool overrideTemplateUpload = false)
        {

            Project project = new Project(projectID, "all");
            project.LoadSurveyData();
            project.LoadUserSurveyRecords();
            string downloadFolder = "";
            string fileName = "";
            string downloadFullPath = "";

           DownloadProjectTemplateFile(project.ProjectID, project);

            SurveyPanel[] surveyPanelList = SurveyPanel.List();

            try
            {

                downloadFolder = WorkFlow.CreatePath(project);
                downloadFolder += "Ascribe\\";

                //make sure the folder exists
                Functions.DirectoryCreate(downloadFolder);

                
                //create the name of the file (ex. !1223-201706031217)

                //temp fix for a survye they already existed
                fileName = projectID + "-" + Functions.DateTimeStamp() + ".csv";
              
                
                //build the full final path to download the file
                downloadFullPath = downloadFolder + fileName;
                
                using (StreamWriter writer = new StreamWriter(downloadFullPath))
                #region
                {
                    //****************************************************************************************************************
                    //write out the standard headers
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData("RID", true));
                    writer.Write(Functions.writeData("SurveyPanel", true));
                    writer.Write(Functions.writeData("SurveyPanelID", true));

                    //****************************************************************************************************************
                    //this will now write out all the rest of the QUESTION HEADERS
                    //****************************************************************************************************************
                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        #region
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                        //only write out questions that have DATA
                        if (surveyQuestion.AscribeExport)
                        {
                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                            
                            //download the OTHER Data
                            if (surveyQuestion.DownloadHasOtherOption)
                            {
                                writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_OTHER", true));
                            }
                        }
                        #endregion
                    }
                                     
                    //****************************************************************************************************************
                    //end the header line
                    //****************************************************************************************************************
                    writer.WriteLine(Functions.writeData(""));
                  
                    //****************************************************************************************************************
                    //now let's start writing out the data
                    //****************************************************************************************************************
                    for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                    #region
                    {
                        //****************************************************************************************************************
                        //create some local variables to used with a shortcut to the usersurvey record
                        //****************************************************************************************************************                       
                        CMM.UserSurvey userSurvey = project.UserSurvey[counter];

                        //initialize
                        userSurvey.DownloadData = false;

                        //check to see if we want to download it

                        //if it's not a walkthrough
                        if ((!userSurvey.WalkThrough) && (userSurvey.FinalStatus == "COM"))
                        {
                            userSurvey.DownloadData = true;
                        }

                        //****************************************************************************************************************
                        //only if we want to download the data
                        //****************************************************************************************************************
                        if (userSurvey.DownloadData)
                        #region
                        {
                            //****************************************************************************************************************
                            //load the survey questions to the userSurvey Record, for easier processing (usin usersurvey methods)
                            //and load the data specifically for the user
                            //****************************************************************************************************************
                            userSurvey.SurveyQuestion = project.SurveyQuestions;
                            userSurvey.LoadSurveyData(project.UserData);
                            SurveyPanel surveyPanel = CMM.SurveyPanel.Find(surveyPanelList, userSurvey.SurveyPanelID);

                            //****************************************************************************************************************
                            //write out the intial usersurvey data
                            //****************************************************************************************************************
                            writer.Write(Functions.writeData(userSurvey.UserSurveyID, true));
                            writer.Write(Functions.writeData(surveyPanel.SurveyPanelName, true));
                            writer.Write(Functions.writeData(userSurvey.SurveyPanelTag1, true));

                            //****************************************************************************************************************
                            //now let's loop through each question
                            //****************************************************************************************************************
                            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                            #region
                            {
                                CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];

                                //****************************************************************************************************************
                                //we only want to process those questions that are AscribeExport
                                //****************************************************************************************************************
                                if (surveyQuestion.AscribeExport)
                                #region
                                {
                                    string userData = "";
                                    string otherData = "";

                                    userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, false, false);
                                    userData = Functions.cmm_replace(userData, "\"", "'");
                                    userData = Functions.StripHTMLTags(userData);
                                    userData = Functions.cmm_replace(userData, "linefeed", ";");
                                    userData = Functions.cmm_replace(userData, "|", ";");
                                    userData = Functions.CleanUnicode(userData);
                                    userData = Functions.CleanHTML(userData);

                                    writer.Write(Functions.writeData(userData, true));

                                                                      
                                    //****************************************************************************************************************
                                    //if there is an OTHER option, then we want to get the other value and write it out
                                    //****************************************************************************************************************
                                    if (surveyQuestion.DownloadHasOtherOption)
                                    #region
                                    {
                                        otherData = userSurvey.GetDataVerbatim(surveyQuestion.SurveyQuestionID);
                                        writer.Write(Functions.writeData(otherData, true));
                                    }
                                    #endregion
                                }//if HasData
                                #endregion

                            }//for questionCounter
                            #endregion
                                                     
                            //****************************************************************************************************************
                            //finish up the userSurveyLine
                            //****************************************************************************************************************
                            writer.WriteLine(Functions.writeData(""));

                        }//DownloadData
                        #endregion
                    }
                    #endregion
                }

                //now upload the file to Ascribe
                string result = UploadFileNew(downloadFullPath);

                //tag the survey
                project.Update("AscribeFileLastUpload", "getdate()");

                //remove the folder
                Functions.RemoveDirectory(downloadFolder, true); //djr 7.20.18
                #endregion

            }
            catch (Exception ex)
            {

                Log log = new Log("CMMAscribe.DownloadSurveyFile()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }



            return downloadFullPath;
        }

        public static Project[] ProjectsToProcessList()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = null;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-ascribe-upload-list");
                dt = data.GetData(true, "CMMAscribe.BulkUploadProcess");
                theList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Project();
                    theList[counter].LoadRecord(row, "CMMAscribe.BulkUploadProcess");
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("CMMAscribe.BulkUploadProcess", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }
        public static string BulkUploadProcess()
        {
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMMAscribe.CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return "";
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Begin Processing....";
            cmmApp.UpdateProcessingLog();

            cmmApp.CurrentProcessingMessage = "Purge Old Reports....";
            cmmApp.UpdateProcessingLog();
            int purgeWeeks = Functions.cmm_cint(GlobalSettings.GetValue(135)); //Exposure Purge
            ResearchAnalystReport.PurgeReports(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT, purgeWeeks);

            #endregion

            Project[] theList = ProjectsToProcessList();
            

            for (int surveyCounter = 0; surveyCounter < theList.Length; surveyCounter++)
            {
                Project project = theList[surveyCounter];
                try
                {
                    UploadFile(project.ProjectID);
                }
                catch (Exception ex)
                {

                    Log log = new Log("CMMAscribe.BulkUploadProcess", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.AddNote("ProjectID", project.ProjectID);
                    log.AddNote("Project", project.ProjectNameFull);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }

            }


            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed";
            cmmApp.UpdateProcessingLog(true, true);

            return "done";

        }       
        public static void ParseResponse(string responseText, ref string optionValue, ref string optionText)
        {
            //this will take in the "responseText" and parse out the Option VAlue and the OptionText

           
            optionValue = "";
            optionText = "";
            if (responseText.Length > 0)
            {
                //find the first ")"
                int firstEndParenthesis = Functions.FindStringLocation(responseText, ")");

                //split out the option value and the option text
                optionValue = Functions.cmm_left(responseText, firstEndParenthesis + 1);
                optionText = Functions.cmm_replace(responseText, optionValue, "");

                //now clean up the option value
                optionValue = Functions.cmm_replace(optionValue, ")", "");
                optionValue = Functions.cmm_replace(optionValue, "(", "");
                optionValue = Functions.cmm_cstr(optionValue);

                //now clena up the optionText
                optionText = Functions.cmm_cstr(optionText);
            }
        }
        public static void DownloadProjectTemplateFile(int projectID, Project project = null)
        {

            if (project == null)
            {
                project = new Project(projectID);
                project.LoadQuestions();
            }
            string downloadFolder = "";
            string fileName = "";
            string downloadFullPath = "";
                       
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            string studyName = project.ProjectNameFull + ": " + salesOrder.SalesOrderName;

            downloadFolder = WorkFlow.CreatePath(project);
            downloadFolder  += "Ascribe\\";

            //make sure the folder exists
            Functions.DirectoryCreate(downloadFolder);

            //create the name of the file (ex. !1223-201706031217)
            project.ProjectNameFull = Functions.cmm_replace(project.ProjectNameFull, "/", "-");
            fileName = project.ProjectNameFull + ".xml";
            
            //build the full final path to download the file
            downloadFullPath = downloadFolder + fileName;

          //  using (StreamWriter writer = new StreamWriter(downloadFullPath))
          //  #region
          //  {
            if (studyName.Length > 50)
            {
                studyName = Functions.cmm_left(studyName, 50);
            }

            using (XmlWriter writer = XmlWriter.Create(downloadFullPath))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Studies");
                writer.WriteStartElement("Study");
                writer.WriteElementString("StudyIDClient", projectID.ToString());
                writer.WriteElementString("StudyName", studyName);
                writer.WriteElementString("StudyFileFormat", "2");
                writer.WriteElementString("StudyStatus", "1"); //1=In Progress

                writer.WriteStartElement("CodeBooks");
                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                    if (surveyQuestion.AscribeExport)
                    {
                        int codeBookKey = questionCounter + 1;

                        writer.WriteStartElement("CodeBook");
                        writer.WriteElementString("CodeBookKey", codeBookKey.ToString());
                        writer.WriteEndElement(); //CodeBook
                    }
                }
                writer.WriteEndElement(); //CodeBooks


                writer.WriteStartElement("Questions");
                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                    if (surveyQuestion.AscribeExport)
                    {
                        int codeBookKey = questionCounter + 1;
                        string questionText = Functions.CleanHTML(surveyQuestion.EnglishText);

                        writer.WriteStartElement("Question");
                        writer.WriteElementString("QuestionKey", surveyQuestion.SurveyQuestionID.ToString());
                        writer.WriteElementString("QuestionID", surveyQuestion.StoreQuestion);
                        writer.WriteElementString("QuestionText", questionText);
                        writer.WriteElementString("QuestionCodeBookKey", codeBookKey.ToString());
                        writer.WriteEndElement(); //Question                        
                    }
                }
                writer.WriteEndElement(); //Questions

                writer.WriteEndElement(); //Study
                writer.WriteEndElement(); //Studies
                writer.WriteEndDocument();
            }
                
            

            //now upload the file to Ascribe
            UploadFile(downloadFullPath);

            //tag the survey
            project.Update("AscribeProjectFileUpload", "getdate()");
          //  #endregion

        }
        public static AscribeAuthenication GetToken()
        {
            //this will get the token that last 30 minutes
            string accountName = GlobalSettings.GetValue(41);
            string userName = GlobalSettings.GetValue(42);
            string password = GlobalSettings.GetValue(43);
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            AscribeAuthenication auth = new AscribeAuthenication();
            var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://webservices.languagelogic.net/coder/sessions/");
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
               

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(new 
                {
                  account = accountName,
                    userName = userName,
                  password = password
                });


                streamWriter.Write(json);
                streamWriter.Flush();                
            }
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                var result = streamReader.ReadToEnd();              
                auth = JsonConvert.DeserializeObject<AscribeAuthenication>(result);
            }

            return auth;
        }
        public static string ProcessVerbatimData(int projectID)
        {
            //first we want to get atoken
            AscribeAuthenication authToken = GetToken();
            AscribeStudy[] studyList = null;

            if (!string.IsNullOrEmpty(authToken.errors))
            {
                //return an error message
                return CMM.JSON.jsonWrite(true, "Login Error To Ascribe");
            }

            //get list of studies
            studyList = GetStudies(authToken);

            //get all the information first
            for (int studyCounter = 0; studyCounter < studyList.Length; studyCounter++)
            {
                AscribeStudy study = studyList[studyCounter];

                if (projectID > 0)
                {

                    Console.WriteLine("Study: " + study.key + "; PID: " + study.StudyID);
                    if (study.StudyID == projectID.ToString())
                    {
                        if (study.key != 11592)
                        {
                            study.ProcesStudy = true;
                        }
                    }

                    if ((study.key == 11603) && (projectID == 306195))
                    {
                        study.ProcesStudy = true;
                    }
                }
                else
                {
                    study.ProcesStudy = true;
                }

                if (study.ProcesStudy)
                {
                    
                    study.GetQuestions(authToken);

                    for (int questionCounter = 0; questionCounter < study.questions.Length; questionCounter++)
                    {
                        AscribeQuestions question = study.questions[questionCounter];
                        if (question.countResponsesCoded > 0)
                        {
                            question.GetCodeBooks(authToken);
                            question.GetResponses(authToken);                           
                        }
                    }
                }
                
            }


            //now loop th
            for (int studyCounter = 0; studyCounter < studyList.Length; studyCounter++)
            {
                AscribeStudy study = studyList[studyCounter];
               
                if (study.ProcesStudy) 
                {
                    study.ProcessQuestionVerbatims();
                }

            }
            return CMM.JSON.jsonWrite(true, "Verbatims have been processed");
        }       
        public static AscribeStudy[] GetStudies(AscribeAuthenication authToken)
        {

            AscribeStudy[] studyList = null;

           
            
            var httpWebRequest = (HttpWebRequest)WebRequest.Create("https://webservices.languagelogic.net/coder/studies/?statusMask=p");
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "GET";
            httpWebRequest.Headers["cache-control"] = "no-cache";
            httpWebRequest.Headers["authentication"] = authToken.authenticationToken;
            //httpWebRequest.Headers["accept"] = "application/json, text/json, application/xml, text/xml";            

            
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {

                var result = streamReader.ReadToEnd();
                dynamic dyn = JsonConvert.DeserializeObject(result);
                int numStudies = 0;

                foreach (var obj in dyn.studies)
                {
                    numStudies++;
                }

                studyList = new AscribeStudy[numStudies];

                int studyCounter = 0;
                foreach (var obj in dyn.studies)
                {
                    studyList[studyCounter] = new AscribeStudy();
                    foreach (var obj2 in obj)
                    {             
                        switch (obj2.Name)
                        {
                            case "key":
                                studyList[studyCounter].key = obj2.Value;
                                break;
                            case "id":
                                studyList[studyCounter].StudyID = obj2.Value;
                                break;
                            case "status":
                                studyList[studyCounter].status = obj2.Value;
                                break;

                        }
                                              
                    }
                    studyCounter++;

                }
                

            }

            return studyList;
            
        }       
        
        public class SnapShot
        {

            public static string DownloadFileFocusGroup(int projectID)
            {
                CMM.Project project = new Project(projectID, "all");
                string fileName = project.ProjectNameFull + "_Ascribe_SnapShot";            
                fileName = Functions.cmm_replace(fileName, "/", "_");
                fileName = Functions.cmm_replace(fileName, "\\", "_");
                SurveyRoom[] surveyRoomList = SurveyRoom.List(project.SalesOrderID);
                SurveyPost[] surveyPostList = SurveyPost.List(project.ProjectID);
                UserSurvey[] userSurveyList = FocusGroupPlatform.ListOfUserSurveys(project.ProjectID);
                userSurveyList = FocusGroupPlatform.FilterCompletedUserSurveys(userSurveyList);

                //  fileName = "S" + project.ProjectID;
                fileName += ".csv";
                string fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;
                using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                {
                    //write out the headers
                    writer.Write(Functions.writeData("USID", true));
                    writer.Write(Functions.writeData("Room", true));
                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        surveyQuestion.ShowQuestion = true;
                        bool checkPosts = false;
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                                
                                surveyQuestion.ShowQuestion = false;
                                break;
                            case Globals.QUESTIONTYPE_STAR_RATING:
                            case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                            case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                            case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                            case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                           
                           
                                checkPosts = true;
                                break;
                        }

                        if (surveyQuestion.ShowQuestion)
                        {
                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                        }

                        //no let's hide all post that are poll answers
                        //check posts

                        SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                        if (questionType.HasResponseList)
                        {
                            checkPosts = true;
                        }
                        if (checkPosts)
                        {
                            for (int surveyPostCounter = 0; surveyPostCounter < surveyPostList.Length; surveyPostCounter++)
                            {
                                SurveyPost surveyPost = surveyPostList[surveyPostCounter];
                                if (surveyPost.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                                {
                                    //if it's the DataAnswerPost
                                    if (surveyPost.DataAnswer)
                                    {
                                        surveyPost.PostWriteen = true;
                                    }
                                }
                            }
                            //fileter post we don't want
                            surveyPostList = Array.FindAll(surveyPostList, x => x.PostWriteen == false);

                        }


                    }                    
                    writer.WriteLine("");

                    //no loop through all the post
                    for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                    {
                        UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                        SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);

                        //get just the user survey posst
                        bool continueWrite = true;
                        SurveyPost[] userSurveyPostList = Array.FindAll(surveyPostList, x => x.UserSurveyID == userSurvey.UserSurveyID);
                        if (userSurveyPostList.Length == 0)
                        {
                            continueWrite = false;
                        }
                         
                        while (continueWrite)
                        {
                            writer.Write(Functions.writeData(userSurvey.UserSurveyID, true));
                            writer.Write(Functions.writeData(surveyRoom.RoomName, true));

                            for (int surveyQuestionCounter = 0; surveyQuestionCounter < project.SurveyQuestions.Length; surveyQuestionCounter++)
                            {
                                SurveyQuestion surveyQuestion = project.SurveyQuestions[surveyQuestionCounter];
                                if (surveyQuestion.ShowQuestion)
                                {
                                    //loop through the post
                                    string writePostText = "";

                                    //loop through each post
                                    for (int surveyPostCounter = 0; surveyPostCounter < userSurveyPostList.Length; surveyPostCounter++)
                                    {
                                        SurveyPost surveyPost = userSurveyPostList[surveyPostCounter];
                                        if ((surveyPost.PostWriteen == false) && (surveyPost.SurveyQuestionID == surveyQuestion.SurveyQuestionID))
                                        {
                                            writePostText = surveyPost.PostText;
                                            surveyPost.PostWriteen = true;
                                            break;
                                        }
                                    }
                                    writer.Write(Functions.writeData(writePostText, true));
                                }
                                else
                                {
                                    //we want to mark them as writtien
                                    for (int surveyPostCounter = 0; surveyPostCounter < userSurveyPostList.Length; surveyPostCounter++)
                                    {
                                        SurveyPost surveyPost = userSurveyPostList[surveyPostCounter];
                                        if ((surveyPost.PostWriteen == false) && (surveyPost.SurveyQuestionID == surveyQuestion.SurveyQuestionID))
                                        {                                           
                                            surveyPost.PostWriteen = true;
                                            break;
                                        }
                                    }

                                }
                            }
                            writer.WriteLine(""); //end of the line

                            //when we are 
                            userSurveyPostList = Array.FindAll(userSurveyPostList, x => x.PostWriteen == false);
                            if (userSurveyPostList.Length == 0)
                            {
                                continueWrite = false;
                            }                           
                        }                        
                    }
                }
               
                return fullDownloadFilePath;
            }
            public static string DownloadFile(int projectID)
            {
                CMM.Project project = new Project(projectID, "all");
                string fileName = project.ProjectNameFull + "_Ascribe_SnapShot";
                fileName = Functions.cmm_replace(fileName, "/", "_");
                fileName = Functions.cmm_replace(fileName, "\\", "_");
                project.LoadSurveyData();
                project.LoadUserSurveyRecords();
                

                //  fileName = "S" + project.ProjectID;
                fileName += ".csv";
                string fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;
                using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                {
                    //write out the headers
                    writer.Write(Functions.writeData("USID", true));
                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        surveyQuestion.ShowQuestion = false;
                        switch (surveyQuestion.StoreQuestion)                        
                        {
                            case "RACE":
                            case "AGE":
                            case "SEX":
                                surveyQuestion.ShowQuestion = true;
                                break;
                        }

                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                                surveyQuestion.ShowQuestion = true;
                                break;                            
                        }

                        if (surveyQuestion.ShowQuestion)
                        {
                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                        }                       
                    }
                    writer.WriteLine("");

                    //no loop through all the post
                    for (int userSurveyCounter = 0; userSurveyCounter < project.UserSurvey.Length; userSurveyCounter++)
                    {
                        UserSurvey userSurvey = project.UserSurvey[userSurveyCounter];
                        if (userSurvey.FinalStatus == "COM")
                        {
                            writer.Write(Functions.writeData(userSurvey.UserSurveyID, true));

                            for (int surveyQuestionCounter = 0; surveyQuestionCounter < project.SurveyQuestions.Length; surveyQuestionCounter++)
                            {
                                SurveyQuestion surveyQuestion = project.SurveyQuestions[surveyQuestionCounter];
                                if (surveyQuestion.ShowQuestion)
                                {
                                    //loop through the post
                                    string writePostText = userSurvey.GetData(project, surveyQuestion.SurveyQuestionID);                                    
                                    writer.Write(Functions.writeData(writePostText, true));
                                }                               
                            }
                            writer.WriteLine(""); //end of the line

                        }                        
                    }
                }

                return fullDownloadFilePath;
            }
        }

    }
}
