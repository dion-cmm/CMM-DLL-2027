using DocumentFormat.OpenXml.Presentation;
using System;
using System.Linq;
using System.Text;
using static CMM.AudienceDefinition;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class Presentation
    {
        public int SurveyQuestionID = 0;
        public SurveyQuestion SurveyQuestion = new SurveyQuestion();
        public UserSurvey[] UserSurveyList = null;
        public SurveyRoom[] SurveyRoomList = null;
        public SurveyPost[] SurveyPostList = null;
        public UserSurveyData[] UserSurveyDataList = null;
        public HeatMap[] HeatMapData = null;
        public UserSurveyData[] TuneOutData = null;

         public string HeatMapFile = "";
        public int ProjectTypeID = 0;

         public string SurveyRoomShowList = "";
        public bool ShowPosts = true;
        public bool ShowPollAnswers = true;
        public bool ShowChart = true;
        public bool ShowDialProcess = false;
        public bool ShowTuneOutProcess = false;

        public bool ShowUserTags = true;
        public bool ShowUserScreenName = true;
        public bool ShowUserScreenNameImage = true;
        public bool ShowRoomName = true;
        public bool ShowRoomColor = true;
        public bool ShowAllUsers = true;
        public string UserSurveyShowList = "";
         public string SurveyQuestionResponseShowList = "";
        public bool ShowAllParticipants = true;
        public string IntervalStop = "";
        public bool HeatMapShowGood = false;
        public bool HeatMapShowBad = false;
        public bool HeatMapColorPosts = false;
        public int HeatMapLowTolerance = 0;
        public int HeatMapHighTolerance = 0;
        public int HeatMapCompletePictureRadius = 5;
        public int HeatMapSmallPictureRadius = 20;

        //private
        private int ModeratorID = 0;
        private int ObserverID = 0;
        private int ProjectManagerID = 0;
        private int UserSurveyID = 0;
        private int SurveyRoomID = 0;

        public Presentation()
        {

        }
        public Presentation(int surveyQuestionID)
        {
            this.SurveyQuestionID = surveyQuestionID;            
            this.SetSurveyQuestion(this.SurveyQuestionID);
            Project project = new Project(this.SurveyQuestion.ProjectID);
            this.SurveyRoomList = SurveyRoom.List(project.SalesOrderID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            this.ProjectTypeID = salesOrder.ProjectTypeID;

            if (this.ProjectTypeID == CMM.Globals.FOCUSBLOG)
            {
                this.UserSurveyList = FocusGroupPlatform.ListOfUserSurveys(project.ProjectID);
            }
            else
            {
                project.LoadUserSurveyRecords();
                this.UserSurveyList = project.UserSurvey;
            }
            
            Cookies.SetCookie("sqid", this.SurveyQuestionID);            
        }

        //login based options
        public static void PresentationLoginPage()
        {
            string page = "presentation/index.aspx";
            Functions.Redirect(page);
        }
        public static bool PresentationCookieValid()
        {
            int projectID = CMM.Functions.cmm_cint(Cookies.GetCookie("pid"));
            string presentationCode = Cookies.GetCookie("pc");
            bool presentationDirectLogin = Functions.cmm_cbool(Cookies.GetCookie("pc_dl"));

            if (projectID == 0)
            {
                return false;
            }

            if (presentationDirectLogin)
            {
                return true;
            }

            if ((projectID == 0) || (string.IsNullOrEmpty(presentationCode)))

            {
                return false;
            }
            return PresentationLoginValid(projectID, presentationCode);            
        }
        public static int GetProjectID()
        {
            return CMM.Functions.cmm_cint(Cookies.GetCookie("pid"));
        }
        public static int GetProjectSQID()
        {
            return CMM.Functions.cmm_cint(Cookies.GetCookie("sqid"));
        }
        public static bool PresentationLoginValid(int projectID = 0, string presentationCode = "", bool directLogin = false)
        {
            if (projectID == 0)
            {
                projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));              
            }
            if (projectID == 0)
            {
                projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("pid"));
            }

            if (string.IsNullOrEmpty(presentationCode))
            {
                presentationCode = CMM.Functions.FormData("PresentationCode");
            }
            if (string.IsNullOrEmpty(presentationCode))
            {
                presentationCode = CMM.Functions.FormData("pc");
            }

            if (projectID == 0)
            {
                return false;
            }

            if (!directLogin)
            {
                if ((projectID == 0) || (string.IsNullOrEmpty(presentationCode)))

                {
                    return false;
                }
            }
            

            //get the proeject information
            Project project = new Project(projectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            //upper case both, so we can compare them
            salesOrder.ConnectPresentationCode = Functions.UpperCase(salesOrder.ConnectPresentationCode);
            presentationCode = Functions.UpperCase(presentationCode);

            if (directLogin)
            {
                Cookies.SetCookie("pid", projectID);
                Cookies.SetCookie("pc_dl", "1");

            }
            else
            {
                if (presentationCode == salesOrder.ConnectPresentationCode)
                {
                    Cookies.SetCookie("pid", projectID);
                    Cookies.SetCookie("pc", presentationCode);

                    return true;
                }
            }
            

            return false;
        }
        public static string PresentationLogin()
        {
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            string presentationCode = CMM.Functions.FormData("PresentationCode");

            if (projectID == 0)
            {
                return JSON.jsonWrite(false, "Please enter a Project ID");
            }

            if (string.IsNullOrEmpty(presentationCode))
            {
                return JSON.jsonWrite(false, "Please enter a Presentation Code");
            }

            bool valid = PresentationLoginValid(projectID, presentationCode);

            if (!valid)
            {
                return JSON.jsonWrite(false, "Incorrect Combination of ID and Code");
            }

            Cookies.SetCookie("pid", projectID);
            Cookies.SetCookie("pc", presentationCode);
            Cookies.SetCookie("pc_dl", "0");

            return JSON.jsonWrite(true, "success");

        }

       
        public static void PresentationProjectPage()
        {
            string page = "presentation/presentation.aspx";
            Functions.Redirect(page);
        }
       
        //filter records
        public void FilterData()
        {
            //if we have special quesiton types, make sure we have a setting
            switch (this.SurveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    #region
                    //turn off Poll Answers
                    this.ShowPollAnswers = false;

                    if (string.IsNullOrEmpty(this.IntervalStop))
                    {
                        string[] intervalStops = Functions.Split(this.SurveyQuestion.MediaStopIntervals);
                        if (intervalStops.Length > 0)
                        {
                            this.IntervalStop = intervalStops[0];
                        }
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                    this.HeatMapData = HeatMap.ListBySurveyQuestion(this.SurveyQuestionID);

                    this.ShowPollAnswers = false;
                    this.ShowChart = false;
                    break;
                case Globals.QUESTIONTYPE_STAR_RATING:
                    //build a response list
                    if (this.SurveyQuestion.ResponseList.Length == 0)
                    {
                        //if we don't have one, then let's create one 
                        int numStars = this.SurveyQuestion.Param_MaxValue;
                        for (int responseCounter = 0; responseCounter < numStars; responseCounter++)
                        {
                            ResponseList responseOption = new ResponseList();
                            responseOption.SurveyQuestionID = this.SurveyQuestion.SurveyQuestionID;
                            int optionValue = responseCounter + 1;
                            responseOption.OptionValue = optionValue.ToString();
                            if (optionValue == 1)
                            {
                                responseOption.EnglishOptionText = "1 Star";
                            }
                            else

                            {
                                responseOption.EnglishOptionText = optionValue + " Stars";
                            }
                            responseOption.Add();
                        }
                        this.SurveyQuestion.GetResponseList();
                    }
                   
                    break;
                case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                    #region
                    this.ShowChart = false;
                    this.ShowPollAnswers = false;
                    //load the Heatmap
                    this.HeatMapData = HeatMap.ListBySurveyQuestion(this.SurveyQuestionID);
                    break;
                #endregion
               
                case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                    this.ShowPollAnswers = false;
                    this.ShowChart = false; ;
                    this.ShowPosts = false;
                    this.ShowDialProcess = true;

                    //check to see if there is tune out data
                    this.TuneOutData = this.SurveyQuestion.LoadTuneOutData();
                    if (this.TuneOutData.Length > 0)
                    {
                        this.ShowTuneOutProcess = true;
                    }
                    break;
                default:
                    SurveyQuestionType questionType = this.SurveyQuestion.SurveyQuestionType;
                    if (!questionType.HasResponseList)
                    {
                        this.ShowChart = false;
                    }
                    break;
            }


            //filter out all the Room Users
            if (this.ProjectTypeID == CMM.Globals.FOCUSBLOG)
            {
                this.UserSurveyList = FocusGroupPlatform.FilterSurveyRoomUserSurveys(this.UserSurveyList, this.SurveyRoomShowList);
            }            


            //now filter out selected users
            if (!this.ShowAllUsers)
            {
                for (int counter = 0; counter < this.UserSurveyList.Length; counter++)
                {
                    UserSurvey userSurvey = this.UserSurveyList[counter];
                    userSurvey.FilteredRecord = false;
                    if (Functions.cmm_findValue(userSurvey.UserSurveyID, this.UserSurveyShowList))
                    {
                        userSurvey.FilteredRecord = true;
                    }
                }

            }
            this.UserSurveyList = Array.FindAll(this.UserSurveyList, x => x.FilteredRecord == true);

            //if we wanto show only completed
            if (!this.ShowAllParticipants)
            {
                this.UserSurveyList = Array.FindAll(this.UserSurveyList, x => x.FinalStatus == "COM");
            }

            //filter out responseList
            for (int counter = 0; counter < this.SurveyQuestion.ResponseList.Length; counter++)
            {
                ResponseList responseItem = this.SurveyQuestion.ResponseList[counter];
                responseItem.ChartShowOption = false;
                if (string.IsNullOrEmpty(this.SurveyQuestionResponseShowList))
                {
                    responseItem.ChartShowOption = true;
                }
                else
                {
                    if (Functions.cmm_findValue(this.SurveyQuestionResponseShowList, responseItem.SurveyQuestionResponseID))
                    {
                        responseItem.ChartShowOption = true;
                    }
                }
                responseItem.ActualSample = 0;

            }

            //now filter out all the users that don't have a valid answer
            if (this.SurveyQuestion.ResponseList.Length > 0)
            {
                for (int counter = 0; counter < this.UserSurveyList.Length; counter++)
                {
                    UserSurvey userSurvey = this.UserSurveyList[counter];
                    userSurvey.LoadSurveyData();
                    userSurvey.FilteredRecord = false;
                    string userAnswer = this.GetUserAnswer(userSurvey);
                    
                    for (int responseCounter = 0; responseCounter < this.SurveyQuestion.ResponseList.Length; responseCounter++)
                    {
                        ResponseList responseItem = this.SurveyQuestion.ResponseList[responseCounter];
                        if (responseItem.ChartShowOption)
                        {
                            if (responseItem.OptionValue == userAnswer)
                            {
                       
                                userSurvey.FilteredRecord = true;
                            }
                        }

                    }

                }
                this.UserSurveyList = Array.FindAll(this.UserSurveyList, x => x.FilteredRecord == true);

            }

            //filter out the survey rooms
            

            this.SurveyRoomList = SurveyRoom.FilterRoomList(this.SurveyRoomList, this.SurveyRoomShowList);

            //if heatmap doesn't isn't null, then let's filter out only the data we want
            if (this.HeatMapData != null)
            {
                for (int counter = 0; counter < this.HeatMapData.Length; counter++)
                {
                    HeatMap heatMap = this.HeatMapData[counter];
                    heatMap.FilteredRecord = false;
                    for (int userSurveyCounter = 0; userSurveyCounter < this.UserSurveyList.Length; userSurveyCounter++)
                    {
                        UserSurvey userSurvey = this.UserSurveyList[userSurveyCounter];
                        if (heatMap.UserSurveyID == userSurvey.UserSurveyID)
                        {
                            heatMap.FilteredRecord = true;
                            break;
                        }
                    }
                }
                this.HeatMapData = Array.FindAll(this.HeatMapData, x => x.FilteredRecord == true);

                //now loop through the good and the bad
                for (int counter = 0; counter < this.HeatMapData.Length; counter++)
                {
                    HeatMap heatMap = this.HeatMapData[counter];
                    heatMap.FilteredRecord = false;
                    switch (heatMap.LikeDislike)
                    {
                        case 1:   //like
                            if (this.HeatMapShowGood)
                            {
                                heatMap.FilteredRecord = true;
                            }
                            break;
                        case 0: //dislike
                            if (this.HeatMapShowBad)
                            {
                                heatMap.FilteredRecord = true;
                            }
                            break;
                    }
                }
                this.HeatMapData = Array.FindAll(this.HeatMapData, x => x.FilteredRecord == true);
            
                //if we have special quesiton types, make sure we have a setting
                switch (this.SurveyQuestion.SurveyQuestionTypeID)
                {                   
                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        this.HeatMapData = this.HeatMapData.OrderByDescending(x => x.TimeLoc).ToArray();
                        break;
                    case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        #region
                        //create the individual posts
                        //let's create individual images
                        string mediaFilePath = mediaFilePath = Media.SurveyMediaProjectPath(this.SurveyQuestion.ProjectID) + "\\" + this.SurveyQuestion.Param_Filename;
                        string extension = Functions.cmm_right(mediaFilePath, 4);
                        string saveAsFileName = "";
                        string fullSaveAsPath = "";
                        for (int counter = 0; counter < this.HeatMapData.Length; counter++)
                        {
                            HeatMap heatMap = this.HeatMapData[counter];
                            saveAsFileName = this.SurveyQuestion.Param_Filename;
                            saveAsFileName = Functions.cmm_replace(saveAsFileName, extension, "");
                            saveAsFileName += "_heatmapID_" + heatMap.HeatMapID + extension;
                            fullSaveAsPath = Media.SurveyMediaProjectPath(this.SurveyQuestion.ProjectID) + "\\" + saveAsFileName;
                            heatMap.HeatMapFile = Media.SurveyMediaFilePath(this.SurveyQuestion.ProjectID, saveAsFileName);

                       //     if (!Functions.FileExists(fullSaveAsPath))
                       //     {
                                HeatMap[] heatMapIndividual = Array.FindAll(this.HeatMapData, x => x.HeatMapID == heatMap.HeatMapID);
                                HeatMap.BuildHeatMap(mediaFilePath, fullSaveAsPath, heatMapIndividual, this.HeatMapSmallPictureRadius);
                                heatMap.HeatMapFile = Media.SurveyMediaFilePath(this.SurveyQuestion.ProjectID, saveAsFileName);
                          //  }
                        }

                        //create the UserSurveyID map                
                        #region
                        for (int userSurveyCounter = 0; userSurveyCounter < this.UserSurveyList.Length; userSurveyCounter++)
                        {
                            UserSurvey userSurvey = this.UserSurveyList[userSurveyCounter];
                            saveAsFileName = this.SurveyQuestion.Param_Filename;
                            saveAsFileName = Functions.cmm_replace(saveAsFileName, extension, "");
                            saveAsFileName += "_heatmap_usid_" + userSurvey.UserSurveyID + extension;
                            fullSaveAsPath = Media.SurveyMediaProjectPath(this.SurveyQuestion.ProjectID) + "\\" + saveAsFileName;

                            HeatMap[] heatMapUserSurveyList = Array.FindAll(this.HeatMapData, x => x.UserSurveyID == userSurvey.UserSurveyID);
                            HeatMap.BuildHeatMap(mediaFilePath, fullSaveAsPath, heatMapUserSurveyList, this.HeatMapSmallPictureRadius);
                            userSurvey.HeatMapFile = Media.SurveyMediaFilePath(this.SurveyQuestion.ProjectID, saveAsFileName);

                        }
                        #endregion


                        saveAsFileName = this.SurveyQuestion.Param_Filename;
                        saveAsFileName = Functions.cmm_replace(saveAsFileName, extension, "");
                        saveAsFileName += "_heatmap_" + Functions.DateTimeStamp() + extension;

                        fullSaveAsPath = Media.SurveyMediaProjectPath(this.SurveyQuestion.ProjectID) + "\\" + saveAsFileName;
                        HeatMap.BuildHeatMap(mediaFilePath, fullSaveAsPath, this.HeatMapData, this.HeatMapCompletePictureRadius);
                        this.HeatMapFile = Media.SurveyMediaFilePath(this.SurveyQuestion.ProjectID, saveAsFileName);
                        break;
                        #endregion
                }
               
            }
        }
        public SurveyRoom FindSurveyRoom(int surveyRoomID)
        {
            SurveyRoom surveyRoom = new SurveyRoom();
            for (int counter = 0; counter < this.SurveyRoomList.Length; counter++)
            {
                SurveyRoom checkSurveyRoom = this.SurveyRoomList[counter];                
                if (checkSurveyRoom.SurveyRoomID == surveyRoomID)
                {
                    return checkSurveyRoom;
                }
            }

            return surveyRoom;
        }
        public UserSurvey FindUserSurvey(int userSurveyID)
        {
            UserSurvey userSurvey = new UserSurvey();
            for (int counter = 0; counter < this.UserSurveyList.Length; counter++)
            {
                UserSurvey checkUserSurvey = this.UserSurveyList[counter];               
                if (checkUserSurvey.UserSurveyID == userSurveyID)
                {
                    return checkUserSurvey;
                }
            }

            return userSurvey;
        }
        public void FilterSurveyPostByQuestion()
        {
            this.SurveyPostList = Array.FindAll(this.SurveyPostList, x => x.SurveyQuestionID == this.SurveyQuestionID);
        }
        public void FilterSurveyPostByUserSurvey()
        {
            //initialize them all
            for (int counter = 0; counter < this.SurveyPostList.Length; counter++)
            {
                SurveyPost surveyPost = this.SurveyPostList[counter];
                surveyPost.ShowPost = false;
            }
            for (int userSurveyCounter =0; userSurveyCounter < this.UserSurveyList.Length; userSurveyCounter++)
            {
                UserSurvey userSurvey = this.UserSurveyList[userSurveyCounter];
                for (int counter = 0; counter < this.SurveyPostList.Length; counter++)
                {
                    SurveyPost surveyPost = this.SurveyPostList[counter];
                    if (surveyPost.UserSurveyID == userSurvey.UserSurveyID)
                    {
                        surveyPost.ShowPost = true;
                    }
                    
                }
            }

            this.SurveyPostList = Array.FindAll(this.SurveyPostList, x => x.ShowPost == true);
        }
        public void FilterUserSurveyGetData()
        {
            //get the data
            this.UserSurveyDataList = this.SurveyQuestion.GetFGPData();

            //filter out based on question
            this.UserSurveyDataList = Array.FindAll(this.UserSurveyDataList, x => x.SurveyQuestionID == this.SurveyQuestionID);

            //now let's filter out based on user
            for (int counter = 0; counter < this.UserSurveyDataList.Length; counter++)
            {
                UserSurveyData userSurveyData = this.UserSurveyDataList[counter];
                userSurveyData.FilteredRecord = false;

                for (int userSurveyCounter = 0; userSurveyCounter < this.UserSurveyList.Length; userSurveyCounter++)
                {
                    UserSurvey userSurvey = this.UserSurveyList[userSurveyCounter];
                    if (userSurveyData.UserSurveyID == userSurvey.UserSurveyID)
                    {
                        userSurveyData.FilteredRecord = true;
                    }
                }
            }

            this.UserSurveyDataList = Array.FindAll(this.UserSurveyDataList, x => x.FilteredRecord == true);

        }

        //
         public string HeaderText()
        {
            string headerText = "";
            switch (this.SurveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    string[] intervals = Functions.Split(this.SurveyQuestion.MediaStopIntervals);

                    headerText = "This Video/Audio had planned stops at second marks ";
                    for (int counter = 0; counter < intervals.Length; counter++)
                    {
                        string interval = intervals[counter];
                        if (counter > 1)
                        {
                            headerText += ", ";
                        }
                        headerText += "<span class\"something\" onClick=\"presentationSkipToMedia('" + interval + "')\">" + interval;
                    }
                    headerText += "<br>Click on the Interval above to jump to that location";
                    break;
            }

            return headerText;
        }

        /*Get Information*/
         public string GetUserAnswer(UserSurvey userSurvey)
        {
            string userAnswer = userSurvey.GetData(this.SurveyQuestion.SurveyQuestionID);

            //for certain quesiton types, we ahve to do some tricks to get the answers
            switch (this.SurveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    //for interval, need to split out the answer and see if we can get the response
                    if (!string.IsNullOrEmpty(userAnswer))
                    {
                        string[] intervalAnswers = Functions.Split(userAnswer, "|"); //rhis will split out each stopping point
                        userAnswer = ""; //reset the user interval
                                         //now let's find the interval
                        for (int intervalCounter = 0; intervalCounter < intervalAnswers.Length; intervalCounter++)
                        {
                            string[] answer = Functions.Split(intervalAnswers[intervalCounter], ";"); //this will breakout the answer

                            if (answer.Length > 0)
                            {
                                string checkIntervalStop = CMM.Functions.cmm_cstr(answer[0]);
                                //if we foudn the interval stop
                                if (checkIntervalStop == this.IntervalStop)
                                {
                                    //then the user answer is the answer at that spot
                                    userAnswer = CMM.Functions.cmm_cstr(answer[1]);
                                    return userAnswer;
                                }
                            }

                        }
                    }
                   
                    break;
            }

            return userAnswer;
        }
        public void SetSurveyQuestion(int surveyQuestionID)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            surveyQuestion.GetResponseList();
            this.SurveyQuestion = surveyQuestion;
        }




        
        public string BuildResponse()
        {
            bool doPieChart = true;
            bool doBarChart = true;
            bool showChartOption = true;
            int optionCounter = 0;
            //now build a chart
            string chartText = "";

            switch (this.SurveyQuestion.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    #region
                    chartText += "<div id=\"table-interval-" + this.SurveyQuestion.SurveyQuestionID + "\">";
                    chartText += "<table class=\"table table-bordered\">";
                    chartText += "<tr class=\"table-header\">";
                    chartText += "<th class=\"text-center\"></th>";
                    chartText += "<th>Interval (Secs)</th>";                  
                    chartText += "</tr>";

                    string[] intervalList = Functions.Split(this.SurveyQuestion.MediaStopIntervals);
                    for (int counter = 0; counter < intervalList.Length; counter++)
                    {
                        string interval = intervalList[counter];
                        if ((string.IsNullOrEmpty(this.IntervalStop)) && (counter==0))
                        {
                            this.IntervalStop = interval;
                        }
                        chartText += "<tr>";
                        chartText += "<td width=\"100\" class=\"text-center\"><input type=\"radio\" name=\"IntervalStop\" " + Functions.Checked(interval, this.IntervalStop) + " value =\"" + interval + "\"></td>";
                        chartText += "<td><span class=\"pointer\" onClick=\"heatMapGotoTimeLoc('media-player'," + interval + ")\">" + interval + " secs</span></td>";
                        chartText += "</tr>";
                    }                   
                    chartText += "</table>";
                    chartText += "</div>"; //table-chart
                  
                    break;
                    #endregion
                default:
                    break;
            }

            //loop throug all the data, find out if it's the proper room, and computer
            //numer of record
            int completeTotalSample = 0;
            for (int counter = 0; counter < this.UserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = this.UserSurveyList[counter];
                userSurvey.LoadSurveyData(true);
                string userAnswer = this.GetUserAnswer(userSurvey);
                for (int responseCounter = 0; responseCounter < this.SurveyQuestion.ResponseList.Length; responseCounter++)
                {
                    ResponseList responseItem = this.SurveyQuestion.ResponseList[responseCounter];
                    if (responseItem.OptionValue == userAnswer)
                    {
                        responseItem.ActualSample++;
                        completeTotalSample++;
                    }
                }
                           
            }

            if (showChartOption)
            {
                chartText += "<div class=\"btn-group\" role=\"group\">";
                chartText += "<button type=\"button\" class=\"btn btn-cmm\" onClick=\"presentationShowChart(" + this.SurveyQuestion.SurveyQuestionID + ", 'table');\">Table Chart</button>";
                chartText += "<button type=\"button\" class=\"btn btn-cmm\" onClick=\"presentationShowChart(" + this.SurveyQuestion.SurveyQuestionID + ", 'pie');\">Pie Chart</button>";
                chartText += "<button type=\"button\" class=\"btn btn-cmm\" onClick=\"presentationShowChart(" + this.SurveyQuestion.SurveyQuestionID + ", 'bar');\">Bar Chart</button>";
                chartText += "</div>";
                chartText += "<br><br>";

                chartText += "<div id=\"table-chart-" + this.SurveyQuestion.SurveyQuestionID + "\">";
                chartText += "<table class=\"table table-bordered table-cmm table-striped\">";
                chartText += "<thead class=\"thead-dark\">";
                    chartText += "<tr>";
                        chartText += "<th class=\"text-center\">Show</th>";
                        chartText += "<th>Response</th>";
                        chartText += "<th class=\"text-center\">#</th>";
                        chartText += "<th class=\"text-center\">%</th>";
                    chartText += "</tr>";
                chartText += "</thead>";

                //reset all the values
                for (int counter = 0; counter < this.SurveyQuestion.ResponseList.Length; counter++)
                {
                    ResponseList responseItem = this.SurveyQuestion.ResponseList[counter];                    
                    chartText += "<tr>";
                    chartText += "<td width=\"100\" class=\"text-center\"><input type=\"checkbox\" name=\"SurveyQuestionResponseID\" " + Functions.Checked(responseItem.ChartShowOption) + " value =\"" + responseItem.SurveyQuestionResponseID + "\"></td>";
                    chartText += "<td>" + responseItem.OptionValue + ": " + responseItem.EnglishOptionText + "</td>";
                    chartText += "<td class=\"text-center\" width=\"100\">" + responseItem.ActualSample + "</td>";
                    chartText += "<td class=\"text-center\" width=\"100\">" + CMM.Functions.cmm_percentage(CMM.Functions.cmm_divide(responseItem.ActualSample, completeTotalSample), 2) + "</td>";
                    chartText += "</tr>";
                }
                chartText += "<tr class=\"table-footer\">";
                chartText += "<td class=\"text-center\" width=\"100\"></td>";
                chartText += "<td>Totals</td>";
                chartText += "<td class=\"text-center\" width=\"100\">" + completeTotalSample + "</td>";
                chartText += "<td class=\"text-center\" width=\"100\"></td>";
                chartText += "</tr>";
                chartText += "</table>";
                chartText += "</div>"; //table-chart

            }
        //    doPieChart = false;
          //  doBarChart = false;

            chartText += "<div class=\"row\"><div class=\"col-12 col-xl-6 offset-xl-3\">";
            chartText += "<br><br><div id=\"bar-chart-" + this.SurveyQuestion.SurveyQuestionID + "\" style=\"display:;\"></div>";
            chartText += "<br><br><div id=\"pie-chart-" + this.SurveyQuestion.SurveyQuestionID + "\" style=\"display:;\"></div>";
            chartText += " </div></div>";
            //now build the pie chart
            chartText += "<script type=\"text/javascript\">" + System.Environment.NewLine;
            chartText += "google.charts.load('current', { 'packages':['corechart','bar']});" + System.Environment.NewLine;

            if (doPieChart)
            {
                chartText += "google.charts.setOnLoadCallback(drawPieChart);" + System.Environment.NewLine + System.Environment.NewLine;
            }

            if (doBarChart)
            {
                chartText += "google.charts.setOnLoadCallback(drawBarChart);" + System.Environment.NewLine + System.Environment.NewLine;

            }

            if (doPieChart)
            {
                chartText += "function drawPieChart()" + System.Environment.NewLine;
                chartText += "{" + System.Environment.NewLine;
                chartText += "     var data = google.visualization.arrayToDataTable([" + System.Environment.NewLine;
                chartText += "          ['Answer', 'Responses']," + System.Environment.NewLine;

                optionCounter = 0;
                for (int counter = 0; counter < this.SurveyQuestion.ResponseList.Length; counter++)
                {
                    ResponseList responseItem = this.SurveyQuestion.ResponseList[counter];
                    if (responseItem.ChartShowOption)
                    {
                        optionCounter++;
                        string responseText = Functions.cmm_javascript(responseItem.EnglishOptionText);
                        responseText = Functions.cmm_replace(responseText, "/", "-");
                        responseText = Functions.cmm_replace(responseText, "'", "");

                        if (optionCounter == this.SurveyQuestion.ResponseList.Length)
                        {
                            chartText += "          ['" + responseText + "', " + responseItem.ActualSample + "]" + System.Environment.NewLine;
                        }
                        else
                        {
                            chartText += "          ['" + responseText + "', " + responseItem.ActualSample + "]," + System.Environment.NewLine;

                        }
                    }
                   
                }
                chartText += "     ]);" + System.Environment.NewLine;

                chartText += "     var options = {" + System.Environment.NewLine;
                chartText += "          width: '800px'," + System.Environment.NewLine;
                chartText += "          chartArea: {'width': '90%', 'height': '80%'}" + System.Environment.NewLine;
                chartText += "     };" + System.Environment.NewLine + System.Environment.NewLine;

                chartText += "    var chart = new google.visualization.PieChart(document.getElementById('pie-chart-" + this.SurveyQuestion.SurveyQuestionID + "'));" + System.Environment.NewLine;
                chartText += "    chart.draw(data, options);" + System.Environment.NewLine;

                if (showChartOption)
                {
                    chartText += "    $('#pie-chart-" + this.SurveyQuestion.SurveyQuestionID + "').hide();" + System.Environment.NewLine;
                }
                chartText += "}" + System.Environment.NewLine;
            }

            if (doBarChart)
            {
                chartText += "function drawBarChart()" + System.Environment.NewLine;
                chartText += "{" + System.Environment.NewLine;
                chartText += "     var data = google.visualization.arrayToDataTable([" + System.Environment.NewLine;
                chartText += "          ['Answer', 'Responses',]," + System.Environment.NewLine;
                optionCounter = 0;
                string responseeChartOptions = "";
                int maxOptions = 0;

                for (int counter = 0; counter < this.SurveyQuestion.ResponseList.Length; counter++)
                {
                    ResponseList responseItem = this.SurveyQuestion.ResponseList[counter];
                    if (responseItem.ChartShowOption)
                    {
                        optionCounter++;
                    string responseText = Functions.cmm_javascript(responseItem.EnglishOptionText);
                        responseText = Functions.cmm_replace(responseText, "/", "-");
                        responseText = Functions.cmm_replace(responseText, "'", "");
                        //     double percentage = CMM.Functions.cmm_divide(responseItem.ActualSample, completeTotalSample);
                        //   percentage = CMM.Functions.cmm_round(percentage * 100, 0);
                        if (maxOptions < responseItem.ActualSample)
                    {
                        maxOptions = responseItem.ActualSample;
                    }

                    if (responseItem.ActualSample > 0)
                    {
                        if (!string.IsNullOrEmpty(responseeChartOptions))
                        {
                            responseeChartOptions += "," + System.Environment.NewLine;
                        }
                        responseeChartOptions += "          ['" + responseText + "', " + responseItem.ActualSample + "]";
                    }
                    }
                    


                }

                int maxValue = maxOptions;
                int midValue = 0;
                while ((maxValue % 10) != 0)
                {
                    maxValue++;
                }
                midValue = Functions.cmm_cint(Functions.cmm_divide(maxValue, 2));


                chartText += responseeChartOptions + System.Environment.NewLine;

                chartText += "     ]);" + System.Environment.NewLine;

                chartText += "     var options = {" + System.Environment.NewLine;
                chartText += "          chartArea: { width: '50%'}," + System.Environment.NewLine;
          //      chartText += "          width: '600', " + System.Environment.NewLine;
            //    chartText += "          height: '400', " + System.Environment.NewLine;              
                chartText += "          bars: 'horizontal', " + System.Environment.NewLine;
                chartText += "          hAxis: " + System.Environment.NewLine;
                chartText += "          {" + System.Environment.NewLine;
                chartText += "               minValue: 0," + System.Environment.NewLine;
                chartText += "               maxValue: " + maxValue + ", " + System.Environment.NewLine;
                chartText += "               ticks: [0, " + midValue + "," + maxValue + "]" + System.Environment.NewLine;
                chartText += "          }," + System.Environment.NewLine;
                chartText += "     };" + System.Environment.NewLine;

                chartText += "     var chart = new google.visualization.BarChart(document.getElementById('bar-chart-" + this.SurveyQuestion.SurveyQuestionID + "'));" + System.Environment.NewLine;

                chartText += "     chart.draw(data, options);" + System.Environment.NewLine;

                if (showChartOption)
                {
                    chartText += "    $(\'#bar-chart-" + this.SurveyQuestion.SurveyQuestionID + "').hide();" + System.Environment.NewLine;
                }
                chartText += "}" + System.Environment.NewLine;
            }




            chartText += "</script>";

            return chartText;
        }
         public string PollAnswers()
        {
            //get list of users for this project and filter out the rooms
            StringBuilder pollAnswerText = new StringBuilder();
           
            for (int counter = 0; counter < this.UserSurveyList.Length; counter++)
            {
                UserSurvey userSurvey = this.UserSurveyList[counter];
                userSurvey.LoadSurveyData(true);
                string userData = userSurvey.SurveyDataAnswer(this.SurveyQuestion);
                userData = userSurvey.SurveyDataAnswerOptionText(this.SurveyQuestion, userData, true);                
                if (!string.IsNullOrEmpty(userData))
                {
                    pollAnswerText.Append(this.BuildUserDataBox(userSurvey, userData));
                }                
            }

            return pollAnswerText.ToString();
        }
         public string HeatMapResults()
        {
            StringBuilder writePost = new StringBuilder();
            if (this.HeatMapData == null)
            {
               
                return "";
            }

            //hide the ones that were marekd higde
            this.HeatMapData = Array.FindAll(this.HeatMapData, x => x.HideComment == false);
            for (int counter = 0; counter < this.HeatMapData.Length; counter++)
            {
                HeatMap heatMap = this.HeatMapData[counter];
                UserSurvey userSurvey = FindUserSurvey(heatMap.UserSurveyID);
                string colorClass = "";
               
                string writeHeatMapText = "";
                switch (heatMap.LikeDislike)
                {
                    case 1:
                        writeHeatMapText = "<strong>GOOD</strong>";
                        if (this.HeatMapColorPosts)
                        {
                            colorClass = "heat-map-good";
                        }
                        break;
                    case 0:
                        writeHeatMapText = "<strong>BAD</strong>";
                        if (this.HeatMapColorPosts)
                        {
                            colorClass = "heat-map-bad";
                        }
                        break;
                }
                writePost.Append("<div id=\"heat-map-post-" + heatMap.HeatMapID + "\">");


                //if we have special quesiton types, make sure we have a setting
                switch (this.SurveyQuestion.SurveyQuestionTypeID)
                {
                    case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        writeHeatMapText += "<br>";
                        writeHeatMapText += "<span class=\"pointer\" onClick=\"heatMapGotoTimeLoc('media-player', " + heatMap.TimeLoc +  ")\">" + heatMap.TimeLoc + " sec(s)</span><br>" + heatMap.Comment + "<br>";
                        writeHeatMapText += "<br><button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapcHideComment(" + heatMap.HeatMapID + ", false);\">Hide Comment</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapcHideComment(" + heatMap.HeatMapID + ", true);\">Hide Comment (Refresh)</button>&nbsp;&nbsp;";
                        break;
                    case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        writeHeatMapText += "<br>";
                        writeHeatMapText += heatMap.Comment + "<br>";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapShowSpecificImage(" + heatMap.HeatMapID + ",'" + heatMap.HeatMapFile + "');\">Show Specific Image</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapShowSpecificImage(" + heatMap.HeatMapID + ",'" + userSurvey.HeatMapFile + "');\">Show All Participant Clicks</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapShowSpecificImageClose(" + heatMap.HeatMapID + ");\">Close Image Box</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapcHideComment(" + heatMap.HeatMapID + ", false);\">Hide Comment</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<button type=\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"heatMapcHideComment(" + heatMap.HeatMapID + ", true);\">Hide Comment (Refresh)</button>&nbsp;&nbsp;";
                        writeHeatMapText += "<br><br>";
                        writeHeatMapText += "<div id=\"heat-map-image-show-box-" + heatMap.HeatMapID + "\"><img  src=''/  id=\"heat-map-image-show-" + heatMap.HeatMapID + "\"></div>";
                        break;
                }

                writePost.Append(this.BuildUserDataBox(userSurvey, writeHeatMapText, colorClass));
                writePost.Append("</div>");
            }

            return writePost.ToString();
        }

         public string TuneOutResults(bool allowEdit = true)
        {
            StringBuilder writePost = new StringBuilder();
            if (this.TuneOutData == null)
            {
                this.TuneOutData = new UserSurveyData[0];
                return "";
            }

            //hide the ones that were marekd higde
            Array.Sort(this.TuneOutData, delegate (UserSurveyData x, UserSurveyData y) { return x.MediaTime.CompareTo(y.MediaTime); });
          

            for (int counter = 0; counter < this.TuneOutData.Length; counter++)
            {
                bool showRecord = false;

                UserSurveyData userSurveyData = this.TuneOutData[counter];
                UserSurvey userSurvey = FindUserSurvey(userSurveyData.UserSurveyID);
                if ((userSurvey.FinalStatus == "COM") && (!userSurvey.WalkThrough))
                {
                    showRecord = true;

                }
                if (showRecord)
                {

                }

                int mediaTime = Functions.cmm_cint(userSurveyData.MediaTime);
                writePost.Append("<div id=\"tune-out-post-" + userSurveyData.DataID + "\" class=\"tune-out-post\">");
                writePost.Append("<br>");
                if (allowEdit)
                {
                    writePost.Append("<span class=\"pointer\" onClick=\"tuneOutUpdateData('prompt', " + userSurveyData.DataID + ")\">" + mediaTime + " sec(s): " + userSurveyData.Answer2 + "</span><br>");
                }
                else
                {
                    writePost.Append("<span class=\"pointer\">" + mediaTime + " sec(s): " + userSurveyData.Answer2 + "</span><br>");
                }
                writePost.Append("</div>");
            }

            return writePost.ToString();
        }
         public string SurveyPostCreateList()
        {
            this.SurveyPostList = CMM.SurveyPost.List(this.SurveyQuestion.ProjectID);
            this.FilterSurveyPostByQuestion();
            this.FilterSurveyPostByUserSurvey();
                        
            return WritePostText(this.SurveyPostList);
        }
        public string WritePostText(SurveyPost[] surveyPostList, int surveyPostID = 0)
        {
            StringBuilder writePost = new StringBuilder();          
            SurveyPost[] currentPostThread = null;

            if (surveyPostID > 0)
            {
                currentPostThread = Array.FindAll(surveyPostList, x => x.FollowUpSurveyPostID == surveyPostID);
            }
            else
            {
                currentPostThread = surveyPostList;
            }              

            for (int postCounter = 0; postCounter < currentPostThread.Length; postCounter++)
            {
                CMM.SurveyPost surveyPost = currentPostThread[postCounter];

                bool showPost = true;

                //if we aren't showing the poll answers, then will show the poll answer post
                if ((this.ShowPollAnswers) && (surveyPost.DataAnswer))
                {
                    showPost = false;
                }

                if (showPost)
                {
                    CMM.UserSurvey postUserSurvey = new CMM.UserSurvey();
                    StringBuilder tempPostText = new StringBuilder();

                    this.ObserverID = surveyPost.ObserverID;
                    this.ModeratorID = surveyPost.ModeratorID;
                    this.ProjectManagerID = surveyPost.ProjectManagerID;
                    this.SurveyRoomID = surveyPost.SurveyRoomID;
                    this.UserSurveyID = surveyPost.UserSurveyID;
                    if (this.UserSurveyID > 0)
                    {
                        postUserSurvey = this.FindUserSurvey(this.UserSurveyID);

                        //if it's a poll answer, then we will bold it
                        if (surveyPost.DataAnswer)
                        {
                            surveyPost.PostText = "<strong>(Poll Question) " + surveyPost.PostText + "</strong>";
                        }
                        surveyPost.PostText = "<span style=\"display: none;\">" + surveyPost.SurveyPostID + "</span>" + surveyPost.PostText;
                        writePost.Append(BuildUserDataBox(postUserSurvey, surveyPost.PostText));
                 //       writePost.Append(WritePostText(surveyPostList, surveyPost.SurveyPostID));
                    }
                }                                                   
            }

            return writePost.ToString();
        }

        //
        public string BuildUserDataBox(UserSurvey userSurvey, string writeData, string boxClass = "")
        {
            StringBuilder sbWriteData = new StringBuilder();
            
            sbWriteData.Append("<div class=\"discussion-question " + boxClass + "\">" + System.Environment.NewLine);
            sbWriteData.Append("     <div class=\"screen-name-box-discussion\">" + System.Environment.NewLine);

            if ((this.ShowUserScreenName) || (this.ShowUserScreenNameImage))
            {
                //initialize
                CMM.ScreenNames screenName = new CMM.ScreenNames();
              
                if (userSurvey.UserSurveyID > 0)
                {
                    screenName = new CMM.ScreenNames(userSurvey.ScreenNameID);                    
                }

                if (this.ShowUserScreenName)
                {
                    if (this.ObserverID > 0)
                    {
                        Personnel observer = new Personnel(this.ObserverID);
                        sbWriteData.Append("            <span class=\"screen-name-box-text\"><strong>Observer (" + observer.Name + ") Comment to Moderator</strong></span><br>");
                    }
                    if (this.ProjectManagerID > 0)
                    {
                        Personnel projectManager = new Personnel(this.ProjectManagerID);
                        sbWriteData.Append("            <span class=\"screen-name-box-text\"><strong>Project Manager (" + projectManager.Name + ") Comment To Moderator</strong></span><br>");
                    }
                    if (this.ModeratorID > 0)
                    {
                        Personnel moderator = new Personnel(this.ModeratorID);
                        sbWriteData.Append("            <span class=\"screen-name-box-text\">Moderator (" + moderator.FGPEmailName + ")</span><br>");
                    }
                    if (userSurvey.UserSurveyID > 0)
                    {
                        sbWriteData.Append("            <span class=\"screen-name-box-text\"><strong>" + screenName.ScreenName + "</strong></span>");
                    }
                }
            }

            if ((this.ShowUserTags) || (this.ShowRoomName))
            {
                sbWriteData.Append("<span class=\"float-end\">");


                if ((this.ShowUserTags) && (userSurvey.UserSurveyID > 0))
                {
                    SurveyRoom surveyRoom = FindSurveyRoom(userSurvey.RoomID);
                    string userTag = SurveyPostUserTag.WriteOutUserTagData(userSurvey);

                    if (this.ShowRoomColor)
                    {
                        userTag = surveyRoom.WriteText(userTag);
                    }

                    sbWriteData.Append("<em>" + userTag + "</em><br>");
                }                

                if ((this.ShowRoomName) && (userSurvey.RoomID > 0))
                {
                    SurveyRoom surveyRoom = FindSurveyRoom(userSurvey.RoomID);
                    if (surveyRoom.SurveyRoomID > 0)
                    {
                        sbWriteData.Append("<em>" + surveyRoom.RoomName + "</em>");
                    }                    
                }
                sbWriteData.Append("</span>");
            }
            sbWriteData.Append("<br>");

            sbWriteData.Append("            " + CMM.Functions.cmm_text(CMM.Functions.HTMLDecode(writeData)));
            sbWriteData.Append("            <br>");
            sbWriteData.Append("     </div>");
            sbWriteData.Append("</div>");

            return sbWriteData.ToString();
        }        
        public static string DirectLink(int userID, int projectID, int surveyQuestionID = 0, string questionLabel = "")
        {
            string link = Functions.WebsiteConnect() + "/presentation/presentation-direct-link.aspx?uid=" + Hashcode.EncodeValue(userID) + " &huid=" + Hashcode.EncodeValue(userID);

            link += "&pid=" + Hashcode.EncodeValue(projectID);

            if (surveyQuestionID > 0)
            {
                link += "&sqid=" + Hashcode.EncodeValue(surveyQuestionID);
            }

            if (!string.IsNullOrEmpty(questionLabel))
            {
                link += "&qtag=" + questionLabel;
            }

            return link;

        }
        public static void DirectLinkLogin()
        {
            long userID = Hashcode.DecodeValue(Functions.FormData("uid"));
            long userCheckID = Hashcode.DecodeValue(Functions.FormData("huid"));
            long projectID = Hashcode.DecodeValue(Functions.FormData("pid"));
            long sqid = Hashcode.DecodeValue(Functions.FormData("sqid"));

            if (userID == 0)
            {
                PresentationLoginPage();
            }

            if (userID != userCheckID)
            {
                PresentationLogin();
            }

            if (projectID == 0)
            {
                PresentationLogin();
            }

            CMM.Personnel personnel = new Personnel(Functions.cmm_cint(userID));
            if (!personnel.CMMEmployee)
            {
                PresentationLogin();
            }

            Cookies.SetCookie("pid", projectID);
            Cookies.SetCookie("sqid", sqid);

            PresentationProjectPage();            
        }

        /********************************************************************************************/
        /*    Dial Setttups *.
        /********************************************************************************************/

         public string DialYAxisText()
        {
            CMM.SurveyQuestion surveyQuestion = this.SurveyQuestion;

            string axisText = surveyQuestion.DialLeftText + "................." + surveyQuestion.DialMiddleText + "................." + surveyQuestion.DialRightText;
            return axisText;
        }
        public string BuildDialChart()
        {
            string chartInformation = "";


            return chartInformation;
        }
        public static DropDownData[] DialSurveyQuestionList(int projectID)
        {
            SurveyQuestion[] surveyQuestionList = CMM.SurveyQuestion.SurveyQuestionList(projectID, "dial");

            return SurveyQuestion.DropDownList(surveyQuestionList);
        }

        public static void DionTest()
        {
            string surveyQuestionResponseText = "";

            CMM.Presentation presentation = new CMM.Presentation(765448);

            //now pull in form values into the class
            presentation.ShowChart = true;

            //user settings
            presentation.ShowAllParticipants = false;

            CMM.Project project = new CMM.Project(309205, "all");
            CMM.UserSurvey userSurvey = new CMM.UserSurvey();
            bool finalQuestion = false;
            presentation.SurveyQuestion.SurveyQuestionFinalText(userSurvey, project, finalQuestion, false);
            presentation.SurveyQuestion.SurveySetupResponseList(userSurvey, project);
            presentation.FilterData(); //no filter out users based on settings


            if (presentation.ShowChart)
            {
                 surveyQuestionResponseText = presentation.BuildResponse();
            }


            string presentationHeader = presentation.HeaderText();

        }


    }
}
