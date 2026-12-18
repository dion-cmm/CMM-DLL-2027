using DocumentFormat.OpenXml.Bibliography;
using GrapeCity.Documents.DX.Direct2D;
using System;
using System.Data;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using static CMM.C5i;
namespace CMM
{
    /****************************************************************************************************/
    public class C5i
    {
        public int ProjectID = 0;
        public string ProjectName = "";

        public int Year = 0;
        public string StationCalls = "";
        public string FormatName = "";
        public string MarketName = "";
        public string ProjectType = "";

        public C5i.SurveyQuestion[] Questions = null;
        public C5i.User[] Respondents = null;
       
        
        public C5i()
        {

        }

        public static string CreateProject(int projectID, string fileType)
        {
            string finalResult = "";

            switch (Functions.UpperCase(fileType))
            {
                case "JSON":
                case "J":
                    fileType = "JSON";
                    break;
                case "XML":
                case "X":
                    fileType = "XML";
                    break;
                default:
                    fileType = "JSON";
                    break;
            }

            CMM.C5i projectResult = new C5i();

            if (projectID > 0)
            {
                projectResult = BuildProject(projectID);
            }

            switch (fileType)
            {
                case "JSON":
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(projectResult.GetType());
                    using (MemoryStream stream = new MemoryStream())
                    {
                        serializer.WriteObject(stream, projectResult);
                        finalResult = Encoding.Default.GetString(stream.ToArray());
                    }
                    break;
                case "XML":
                    System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(projectResult.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        xmlSerializer.Serialize(textWriter, projectResult);
                        finalResult = textWriter.ToString();
                    }
                    break;
            }
            



            return finalResult;
        }

        public static CMM.C5i BuildProject(int projectID)
        {
            CMM.Project project = new Project(projectID, "all");
            CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
            CMM.Station cmmStation = new Station(salesOrder.StationID);
            CMM.Market cmmMarket = new Market(cmmStation.MarketID);
            CMM.Format cmmFormat = new Format(cmmStation.FormatID);
            CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);

            CMM.C5i projectResults = new CMM.C5i();
            projectResults.ProjectID = projectID;
            projectResults.ProjectName = project.ProjectNameFull;
            projectResults.StationCalls = cmmStation.StationName;
            projectResults.FormatName = cmmFormat.FormatName;
            projectResults.MarketName = cmmMarket.MarketName;
            projectResults.ProjectType = projectType.ProjectTypeName;
            projectResults.Year = salesOrder.Year;

            CMM.SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                surveyQuestion.ValidRecord = false;

                CMM.SurveyQuestionType surveyQuestionType = surveyQuestion.SurveyQuestionType;
                if (surveyQuestionType.HasResponseList)
                {
                    surveyQuestion.ValidRecord = true;
                }
            }

            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord);
            projectResults.Questions = new SurveyQuestion[surveyQuestionList.Length];
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                CMM.SurveyQuestion masterSurveyQuestion = CMM.SurveyQuestion.Find(project.SurveyQuestions, surveyQuestion.SurveyQuestionID);

                projectResults.Questions[counter] = new SurveyQuestion();
                projectResults.Questions[counter].QuestionID = surveyQuestion.SurveyQuestionID;
                projectResults.Questions[counter].QuestionText = surveyQuestion.EnglishText;
                projectResults.Questions[counter].QuestionLabel = surveyQuestion.StoreQuestion;

                CMM.ResponseList[] responseList = masterSurveyQuestion.ResponseList;

                projectResults.Questions[counter].ResponseItems = new ResponseList[responseList.Length];
                for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                {
                    CMM.ResponseList responseOption = responseList[responseCounter];

                    projectResults.Questions[counter].ResponseItems[responseCounter] = new ResponseList();
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseID = responseOption.SurveyQuestionResponseID;
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseValue = responseOption.OptionValue;
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseText = responseOption.EnglishOptionText;

                }
            }


            CMM.SurveyPanel[] surveyPanelList = CMM.SurveyPanel.List();
            project.LoadUserSurveyRecords();
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;
            userSurveyList = Array.FindAll(userSurveyList, x => x.FinalStatus == "COM");
            userSurveyList = Array.FindAll(userSurveyList, x => x.WalkThrough == false);

            projectResults.Respondents = new User[userSurveyList.Length];
            for (int userCounter = 0; userCounter < userSurveyList.Length; userCounter++)
            {
                CMM.UserSurvey userSurvey = userSurveyList[userCounter];
                CMM.SurveyPanel surveyPanel = CMM.SurveyPanel.Find(surveyPanelList, userSurvey.SurveyPanelID);

                projectResults.Respondents[userCounter] = new User();
                projectResults.Respondents[userCounter].RespondentID = userSurvey.UserSurveyID;
                projectResults.Respondents[userCounter].SurveyPanelID = surveyPanel.SurveyPanelID;
                projectResults.Respondents[userCounter].SurveyPanel = surveyPanel.SurveyPanelName;

                projectResults.Respondents[userCounter].RespondentQuestions = new C5i.UserQuestionData[surveyQuestionList.Length];

                for (int questionCounter = 0; questionCounter < surveyQuestionList.Length; questionCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = surveyQuestionList[questionCounter];
                    CMM.ResponseList[] responseList = surveyQuestion.ResponseList;

                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter] = new C5i.UserQuestionData();
                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].QuestionID = surveyQuestion.SurveyQuestionID;



                    string userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID);

                    string[] arrayUserData = Functions.Split(userData);

                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers = new UserQuestionAnswer[arrayUserData.Length];

                    for (int responseCounter = 0; responseCounter < arrayUserData.Length; responseCounter++)
                    {
                        string responseValue = Functions.cmm_cstr(arrayUserData[responseCounter]);

                        //find the response 
                        for (int tempCounter = 0; tempCounter < responseList.Length; tempCounter++)
                        {
                            CMM.ResponseList response = responseList[tempCounter];

                            projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter] = new UserQuestionAnswer();

                            if (response.OptionValue == responseValue)
                            {
                                projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter].ResponseID = response.SurveyQuestionResponseID;
                                projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter].ResponseValue = response.OptionValue;
                                break;
                            }
                        }
                    }


                }

            }

            return projectResults;




           
        }
        public static string CreateProject(int projectID)
        {
            CMM.Project project = new Project(projectID, "all");
            CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
            CMM.Station cmmStation = new Station(salesOrder.StationID);
            CMM.Market cmmMarket = new Market(cmmStation.MarketID);
            CMM.Format cmmFormat = new Format(cmmStation.FormatID);
            CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);

            string returnResults = "";

            CMM.C5i projectResults = new CMM.C5i();
            projectResults.ProjectID = projectID;
            projectResults.ProjectName = project.ProjectNameFull;
            projectResults.StationCalls = cmmStation.StationName;
            projectResults.FormatName = cmmFormat.FormatName;
            projectResults.MarketName = cmmMarket.MarketName;
            projectResults.ProjectType = projectType.ProjectTypeName;
            projectResults.Year = salesOrder.Year;

            CMM.SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++ )
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                surveyQuestion.ValidRecord = false;

                CMM.SurveyQuestionType surveyQuestionType = surveyQuestion.SurveyQuestionType;
                if (surveyQuestionType.HasResponseList)
                {
                    surveyQuestion.ValidRecord = true;
                }
            }

            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord);
            projectResults.Questions = new SurveyQuestion[surveyQuestionList.Length];
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                CMM.SurveyQuestion masterSurveyQuestion = CMM.SurveyQuestion.Find(project.SurveyQuestions, surveyQuestion.SurveyQuestionID);

                projectResults.Questions[counter] = new SurveyQuestion();
                projectResults.Questions[counter].QuestionID = surveyQuestion.SurveyQuestionID;
                projectResults.Questions[counter].QuestionText = surveyQuestion.EnglishText;
                projectResults.Questions[counter].QuestionLabel = surveyQuestion.StoreQuestion;

                CMM.ResponseList[] responseList = masterSurveyQuestion.ResponseList;

                projectResults.Questions[counter].ResponseItems = new ResponseList[responseList.Length];
                for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                {
                    CMM.ResponseList responseOption = responseList[responseCounter];

                    projectResults.Questions[counter].ResponseItems[responseCounter] = new ResponseList();
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseID = responseOption.SurveyQuestionResponseID;
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseValue = responseOption.OptionValue;
                    projectResults.Questions[counter].ResponseItems[responseCounter].ResponseText = responseOption.EnglishOptionText;

                }
            }


            CMM.SurveyPanel[] surveyPanelList = CMM.SurveyPanel.List();
            project.LoadUserSurveyRecords();
            CMM.UserSurvey[] userSurveyList = project.UserSurvey;
            userSurveyList = Array.FindAll(userSurveyList, x => x.FinalStatus == "COM");
            userSurveyList = Array.FindAll(userSurveyList, x => x.WalkThrough == false);

            projectResults.Respondents = new User[userSurveyList.Length];
            for (int userCounter = 0; userCounter < userSurveyList.Length; userCounter++)
            {
                CMM.UserSurvey userSurvey = userSurveyList[userCounter];
                CMM.SurveyPanel surveyPanel = CMM.SurveyPanel.Find(surveyPanelList, userSurvey.SurveyPanelID);

                projectResults.Respondents[userCounter] = new User();
                projectResults.Respondents[userCounter].RespondentID = userSurvey.UserSurveyID;
                projectResults.Respondents[userCounter].SurveyPanelID = surveyPanel.SurveyPanelID;
                projectResults.Respondents[userCounter].SurveyPanel = surveyPanel.SurveyPanelName;

                projectResults.Respondents[userCounter].RespondentQuestions = new C5i.UserQuestionData[surveyQuestionList.Length];

                for (int questionCounter = 0; questionCounter < surveyQuestionList.Length; questionCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = surveyQuestionList[questionCounter];
                    CMM.ResponseList[] responseList = surveyQuestion.ResponseList;

                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter] = new C5i.UserQuestionData();
                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].QuestionID = surveyQuestion.SurveyQuestionID;
                    


                    string userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID);

                    string[] arrayUserData = Functions.Split(userData);

                    projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers = new UserQuestionAnswer[arrayUserData.Length];
                    
                    for (int responseCounter = 0; responseCounter < arrayUserData.Length; responseCounter++)
                    {
                        string responseValue = Functions.cmm_cstr(arrayUserData[responseCounter]);

                        //find the response 
                        for (int tempCounter = 0; tempCounter < responseList.Length; tempCounter++)
                        {
                            CMM.ResponseList response = responseList[tempCounter];

                            projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter] = new UserQuestionAnswer();
                            
                            if (response.OptionValue == responseValue)
                            {
                                projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter].ResponseID = response.SurveyQuestionResponseID;
                                projectResults.Respondents[userCounter].RespondentQuestions[questionCounter].Answers[responseCounter].ResponseValue = response.OptionValue;
                                break;
                            }
                        }
                    }


                }

            }


            

            System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(projectResults.GetType());
            using (StringWriter textWriter = new StringWriter())
            {
                xmlSerializer.Serialize(textWriter, projectResults);
                returnResults = textWriter.ToString();
            }

            DataContractJsonSerializer serializer = new DataContractJsonSerializer(projectResults.GetType());
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.WriteObject(stream, projectResults);
                string jsonResult = Encoding.Default.GetString(stream.ToArray());
            }


            return returnResults;
        }
        public class SurveyQuestion
        {
            public int QuestionID = 0;
            public string QuestionText = "";
            public string QuestionLabel = "";

            public C5i.ResponseList[] ResponseItems = null;

            /*************************************************************************/
            public SurveyQuestion() { }
            /*************************************************************************/

            
        }

        public class ResponseList
        {
            public int ResponseID = 0;
            public string ResponseValue = "";
            public string ResponseText = "";


            /*************************************************************************/
            public ResponseList() { }
            /*************************************************************************/
        }

        public class User
        {
            public int RespondentID = 0;
            public int SurveyPanelID = 0;
            public string SurveyPanel = "";

            public C5i.UserQuestionData[] RespondentQuestions= null;

            public User()
            {

            }
        }

        public class UserQuestionData
        {
            public int QuestionID = 0;
            public UserQuestionAnswer[] Answers = null;

            public UserQuestionData()
            { }
        }

        public class UserQuestionAnswer
        {
            public int ResponseID = 0;
            public string ResponseValue = "";

            public UserQuestionAnswer()
            { }
        }

    }

}
