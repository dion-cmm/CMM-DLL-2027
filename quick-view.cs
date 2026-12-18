
using DocumentFormat.OpenXml.Office2013.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static CMM.RawDataImport;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class QuickView
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 267;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int MasterSurveyQuestionID = 0;
        public bool IsMatrix = false;

        //question setup
        public QuickView.Question[] QuestionSetup = null;



        public QuickView() { }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public static string DirectLink(int userID, int projectID)
        {
            string link = Functions.WebsiteConnect() + "/quick-view/quick-view-direct-link.aspx?uid=" + Hashcode.EncodeValue(userID) + " &huid=" + Hashcode.EncodeValue(userID);
            link += "&pid=" + Hashcode.EncodeValue(projectID);

            CMM.Project project = new Project(projectID);
            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);

            if (!projectType.AllowQuickViewOption)
            {
                string errorDiv = "<div class='alert alert-cmm text-center'>Quick View Not Available</div>";
                return errorDiv;
            }

            //otherwise, return the button

            string buttonLink = "<div class='d-grid'>";
            buttonLink += "<a href='" + link + "' class='btn btn-cmm btn-sm' target='_blank'>Direct Link</a>";
            buttonLink += "</div>";

            return buttonLink;

        }
        public static int DirectLinkLogin()
        {
            long userID = Hashcode.DecodeValue(Functions.FormData("uid"));
            long userCheckID = Hashcode.DecodeValue(Functions.FormData("huid"));
            int projectID = Functions.cmm_cint(Hashcode.DecodeValue(Functions.FormData("pid")));
        
            if (userID == 0)
            {
                return 0;
            }

            if (userID != userCheckID)
            {
                return 0;
            }

            if (projectID == 0)
            {
                return 0;
            }

            CMM.Project project = new Project(projectID);
            if (project.ProjectID == 0)
            {
                return 0;
            }

            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);

            if (!projectType.AllowQuickViewOption)
            {
                return 0;
            }

            CMM.Personnel personnel = new Personnel(Functions.cmm_cint(userID));
            if (!personnel.CMMEmployee)
            {
                return 0;
            }


            return projectID;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static Project[] GetProjectList(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;
            int counter = 0;
            int searchNumber = Functions.cmm_cint(searchText);
            int year = Functions.GetYear(Functions.Today());
            year--;
            try
            {

                data.StoredProcedure = "QuickView_Process";
                data.AddParam("@Type", "quick-view-project-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                data.AddParam("@Year", year);

                dt = data.GetData(true, "Project.Search");
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, "QuickView.GetProjectList");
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

            return projectList;

        }
        public static QuickDataPull[] SetValidStatus(QuickDataPull[] pullList, bool validStatus)
        {

            for (int counter = 0; counter < pullList.Length; counter++)
            {
                QuickDataPull record = pullList[counter];
                record.ValidRecord = validStatus;
            }

            return pullList;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static SurveyQuestion[] GetSurveyQuestionList(CMM.Project project)
        {
            //load the questions
            project.LoadQuestions();

            //get easier to use list
            CMM.SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                surveyQuestion.ValidRecord = false;
                CMM.SurveyQuestionType questionType = new CMM.SurveyQuestionType(surveyQuestion.SurveyQuestionTypeID);

                if (questionType.AllowQuickViewOption)
                {
                    surveyQuestion.ValidRecord = true;
                }

                //but if we don't want the question to be in quickview
                if (!surveyQuestion.AllowInQuickView)
                {
                    surveyQuestion.ValidRecord = false;
                }


            }

            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord == true);

            //return the list
            return surveyQuestionList;
        }
        public static QuickView GetResults(int surveyQuestionID)
        {
            QuickView quickView = new QuickView();
            quickView.MasterSurveyQuestionID = surveyQuestionID;
            CMM.SurveyQuestion masterSurveyQuestion = new SurveyQuestion(surveyQuestionID);
            //check to see if it's a matrix
            if (masterSurveyQuestion.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_MATRIX)
            {
                quickView.IsMatrix = true;
            }

            CMM.Project cmmProject = new Project(masterSurveyQuestion.ProjectID, "all");
            cmmProject.LoadUserSurveyRecords();
            CMM.UserSurvey[] userSurveyList = cmmProject.UserSurvey;
            userSurveyList = Array.FindAll(userSurveyList, x => x.WalkThrough == false);
            userSurveyList = Array.FindAll(userSurveyList, x => x.FinalStatus == "COM");
            cmmProject.LoadSurveyData();
            CMM.UserSurveyData[] userSurveyData = cmmProject.UserData;

            masterSurveyQuestion.GetResponseList();
            CMM.ResponseList[] responseList = masterSurveyQuestion.ResponseList;

            //maybe it's a single question within a matrix
            if (responseList.Length == 0)
            {
                CMM.SurveyQuestion[] surveyQuestionList = GetSurveyQuestionList(cmmProject);

                int matrixSurveyQuestionID = 0;
                for (int counter = 0; counter < surveyQuestionList.Length; counter++)
                {
                    CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                    if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_MATRIX)
                    {
                        matrixSurveyQuestionID = surveyQuestion.SurveyQuestionID;
                    }

                    if (quickView.MasterSurveyQuestionID == surveyQuestion.SurveyQuestionID)
                    {
                        CMM.SurveyQuestion tempSurveyQuestion = new SurveyQuestion(matrixSurveyQuestionID);
                        tempSurveyQuestion.GetResponseList();
                        responseList = tempSurveyQuestion.ResponseList;
                        break;
                    }

                }
            }


            if (quickView.IsMatrix)
            {
                //let's get all the sub questions
                CMM.SurveyQuestion[] surveyQuestionList = GetSurveyQuestionList(cmmProject);
                quickView.QuestionSetup = new Question[surveyQuestionList.Length];

                //initialize the Question Setup
                for (int counter = 0; counter < quickView.QuestionSetup.Length; counter++)
                {
                    quickView.QuestionSetup[counter] = new Question();
                    quickView.QuestionSetup[counter].ValidRecord = false;
                }

                //loop until we find the Matrix
                bool matrixFound = false;
                for (int questionCounter = 0; questionCounter < surveyQuestionList.Length; questionCounter++)
                {
                    CMM.SurveyQuestion tempSurveyQuestion = surveyQuestionList[questionCounter];

                    if (tempSurveyQuestion.SurveyQuestionID ==  quickView.MasterSurveyQuestionID)
                    {
                        matrixFound = true;
                    }
                    else
                    {
                        //if we are in the matrix
                        if (matrixFound)
                        {
                            //check to see if we are at the end
                            if (tempSurveyQuestion.BlockSurveyQuestionID == quickView.MasterSurveyQuestionID)
                            {
                                break;
                            }
                            else
                            {
                                quickView.QuestionSetup[questionCounter].ValidRecord = true;
                                quickView.QuestionSetup[questionCounter].SurveyQuestionID = tempSurveyQuestion.SurveyQuestionID;
                            }
                        }
                    }
                   
                }


                quickView.QuestionSetup = Array.FindAll(quickView.QuestionSetup, x => x.ValidRecord == true);
            }
            else
            {
                quickView.QuestionSetup = new Question[1];
                quickView.QuestionSetup[0] = new Question();
                quickView.QuestionSetup[0].SurveyQuestionID = quickView.MasterSurveyQuestionID;
            }


            for (int questionCounter =0;  questionCounter < quickView.QuestionSetup.Length; questionCounter++)
            {
                CMM.QuickView.Question quickViewQuestion = quickView.QuestionSetup[questionCounter];
                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(quickViewQuestion.SurveyQuestionID);
                quickViewQuestion.SurveyQuestionText = surveyQuestion.EnglishText;

                //filter out the data for just that question
                CMM.UserSurveyData[] questionUserSurveyData = Array.FindAll(userSurveyData, x => x.SurveyQuestionID == quickViewQuestion.SurveyQuestionID);

                //find only the good data
                for (int userDataCounter = 0; userDataCounter < questionUserSurveyData.Length; userDataCounter++)
                {
                    CMM.UserSurveyData userData = questionUserSurveyData[userDataCounter];
                    userData.FilteredRecord = false;

                    for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                    {
                        CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                        if (userSurvey.UserSurveyID == userData.UserSurveyID)
                        {
                            userData.FilteredRecord = true;
                            break;
                        }
                    }
                }
                
                //filter it out
                questionUserSurveyData = Array.FindAll(questionUserSurveyData, x => x.FilteredRecord);

                

                CMM.QuickView.DataList[] dataList = new DataList[responseList.Length];

                for (int counter = 0; counter < responseList.Length; counter++)
                {
                    CMM.ResponseList responseOption = responseList[counter];
                    dataList[counter] = new DataList();
                    dataList[counter].ResponseOption = responseOption.OptionValue;
                    dataList[counter].ResponseText = responseOption.EnglishOptionText;
                }

                //now loop through all the data
                int totalResponses = 0;
                for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                {
                    CMM.QuickView.DataList dataRecord = dataList[dataCounter];

                    for (int userDataCounter = 0; userDataCounter < questionUserSurveyData.Length; userDataCounter++)
                    {
                        CMM.UserSurveyData userData = questionUserSurveyData[userDataCounter];

                        string[] userDataArray = Functions.Split(userData.Answer);
                        for (int arrayCounter = 0; arrayCounter < userDataArray.Length; arrayCounter++)
                        {
                            string arrayAnswer = Functions.cmm_cstr(userDataArray[arrayCounter]);
                            if (!string.IsNullOrEmpty(arrayAnswer))
                            {
                                if (arrayAnswer == dataRecord.ResponseOption)
                                {
                                    dataRecord.NumResponses++;
                                    totalResponses++;
                                }
                            }
                        }
                        
                    }
                }

                for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                {
                    CMM.QuickView.DataList dataRecord = dataList[dataCounter];
                    dataRecord.PercentResponses = Functions.cmm_divide(dataRecord.NumResponses, totalResponses);

                }

                quickViewQuestion.DataListOptions = dataList;

            }

            return quickView;
        }
        /*************************************************************************/

        public static string GetMatrixHeader(CMM.Project cmmProject, int surveyQuestionID)
        {
            string matrixHeader = "";

            CMM.SurveyQuestion[] surveyQuestionList = GetSurveyQuestionList(cmmProject);

            int matrixSurveyQuestionID = 0;
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_MATRIX)
                {
                    matrixSurveyQuestionID = surveyQuestion.SurveyQuestionID;
                }

                if (surveyQuestionID == surveyQuestion.SurveyQuestionID)
                {
                    CMM.SurveyQuestion matrixSurveyQuestion = new SurveyQuestion(matrixSurveyQuestionID);
                    matrixHeader = matrixSurveyQuestion.EnglishText;
                    matrixHeader += "<hr>";
                    break;
                }

            }


            return matrixHeader;
        }

        public string BuildCharts()
        {
            bool doPieChart = true;
            bool doBarChart = true;
            int optionCounter = 0;
            //now build a chart
            string chartText = "";


            if (this.IsMatrix)
            {
                CMM.SurveyQuestion masterSurveyQuestion = new SurveyQuestion(this.MasterSurveyQuestionID);
                masterSurveyQuestion.GetResponseList(0);
                CMM.ResponseList[] responseList = masterSurveyQuestion.ResponseList;
                doPieChart = false;
                doBarChart = false;

                /***************************************************************************/
                /* TABLE CHART*/
                /***************************************************************************/
                #region
                chartText += "<div id=\"table-chart-" + this.MasterSurveyQuestionID + "\">";

                //start the table and table header
                #region
                chartText += "     <table class=\"table table-bordered\">";
                chartText += "          <tr class=\"table-header\">";
                chartText += "               <th class=\"text-center\">Question</th>";
                for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                {
                    CMM.ResponseList responseRecord = responseList[responseCounter];
                    string writeHeader = responseRecord.OptionValue + "<br>" + responseRecord.EnglishOptionText;

                    chartText += "           <th class=\"text-center\" width=\"75\">" + writeHeader + "</th>";

                }
                chartText += "           </tr>";
                #endregion
                //loop through all the questions
                for (int questionCounter = 0; questionCounter < this.QuestionSetup.Length; questionCounter++)
                {
                    CMM.QuickView.Question quickViewQuestion = this.QuestionSetup[questionCounter];

                    chartText += "       <tr>";
                    chartText += "            <td class=\"text-start\">" + quickViewQuestion.SurveyQuestionText + "</td>";

                    for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                    {
                        CMM.ResponseList responseRecord = responseList[responseCounter];

                        for (int counter = 0; counter < quickViewQuestion.DataListOptions.Length; counter++)
                        {
                            DataList responseItem = quickViewQuestion.DataListOptions[counter];

                            if (responseItem.ResponseOption == responseRecord.OptionValue)
                            {
                                chartText += "            <td class=\"text-center\" width=\"100\">" + responseItem.NumResponses + " (" + CMM.Functions.cmm_percentage(responseItem.PercentResponses, 2) + ")</td>";
                            }
                        }
                    }

                        //loop through all the data option and build the rows
                        

                    chartText += "       </tr>";

                }


                //finish off gthe table-DIV
                #region
                chartText += "</div>"; //table-chart
                #endregion

                /***************************************************************************/
                #endregion
                /***************************************************************************/

            }
            else
            {
                CMM.QuickView.Question quickViewQuestion = this.QuestionSetup[0];
                int totalSample = 0;

                //build the button/chart selector
                #region
                chartText += "<div class=\"btn-group\" role=\"group\">";
                chartText += "     <button type=\"button\" class=\"btn btn-cmm\" onClick=\"quickViewShowChart(" + this.MasterSurveyQuestionID + ", 'table');\">Table Chart</button>";
                chartText += "     <button type=\"button\" class=\"btn btn-cmm\" onClick=\"quickViewShowChart(" + this.MasterSurveyQuestionID + ", 'pie');\">Pie Chart</button>";
                chartText += "     <button type=\"button\" class=\"btn btn-cmm\" onClick=\"quickViewShowChart(" + this.MasterSurveyQuestionID + ", 'bar');\">Bar Chart</button>";
                chartText += "</div>";
                chartText += "<br><br>";
                #endregion

                /***************************************************************************/
                /* TABLE CHART*/
                /***************************************************************************/
                #region
                chartText += "<div id=\"table-chart-" + this.MasterSurveyQuestionID + "\">";

                //start the table and table header
                #region
                chartText += "     <table class=\"table table-bordered\">";
                chartText += "          <tr class=\"table-header\">";
                chartText += "               <th class=\"text-center\">#</th>";
                chartText += "               <th class=\"text-center\">%</th>";
                chartText += "               <th>Response</th>";
                chartText += "           </tr>";
                #endregion

                //loop through all the data option and build the rows
                for (int counter = 0; counter < quickViewQuestion.DataListOptions.Length; counter++)
                {
                    DataList responseItem = quickViewQuestion.DataListOptions[counter];
                    chartText += "       <tr>";
                    chartText += "            <td class=\"text-center\" width=\"100\">" + responseItem.NumResponses + "</td>";
                    chartText += "            <td class=\"text-center\" width=\"100\">" + CMM.Functions.cmm_percentage(responseItem.PercentResponses, 2) + "</td>";
                    chartText += "            <td class=\"text-start\">" + responseItem.ResponseOption + ": " + responseItem.ResponseText + "</td>";
                    chartText += "       </tr>";
                    totalSample += responseItem.NumResponses;
                }

                //build the table footer
                #region
                chartText += "            <tr class=\"table-footer\">";
                chartText += "                 <td class=\"text-center\" width=\"100\">" + totalSample + "</td>";
                chartText += "                 <td class=\"text-center\" width=\"100\"></td>";
                chartText += "                 <td></td>";
                chartText += "            </tr>";
                chartText += "      </table>";
                #endregion

                //finish off gthe table-DIV
                #region
                chartText += "</div>"; //table-chart
                #endregion

                /***************************************************************************/
                #endregion
                /***************************************************************************/




                chartText += "<div class=\"row\"><div class=\"col-12\">";
                chartText += "<br><br><div id=\"bar-chart-" + this.MasterSurveyQuestionID + "\" style=\"display:;\"></div>";
                chartText += "<br><br><div id=\"pie-chart-" + this.MasterSurveyQuestionID + "\" style=\"display:;\"></div>";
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
                    optionCounter = 0;

                    chartText += "function drawPieChart()" + System.Environment.NewLine;
                    chartText += "{" + System.Environment.NewLine;

                    //this is the data portion
                    chartText += "     var data = google.visualization.arrayToDataTable([" + System.Environment.NewLine;
                    chartText += "          ['Answer', 'Responses']," + System.Environment.NewLine;
                    for (int counter = 0; counter < quickViewQuestion.DataListOptions.Length; counter++)
                    {
                        DataList responseItem = quickViewQuestion.DataListOptions[counter];
                        optionCounter++;
                        string responseText = Functions.cmm_javascript(responseItem.ResponseText);
                        responseText = Functions.cmm_replace(responseText, "/", "-");
                        responseText = Functions.cmm_replace(responseText, "'", "");

                        if (responseText.Length > 20)
                        {
                            responseText = Functions.cmm_left(responseText, 20);
                            responseText += "...";
                        }
                        //responseText += "(" + responseItem.NumResponses + " | " + Functions.cmm_percentage(responseItem.PercentResponses, 0) + ")";

                        if (optionCounter == quickViewQuestion.DataListOptions.Length)
                        {
                            chartText += "          ['" + responseText + "', " + responseItem.NumResponses + "]" + System.Environment.NewLine;
                        }
                        else
                        {
                            chartText += "          ['" + responseText + "', " + responseItem.NumResponses + "]," + System.Environment.NewLine;

                        }



                    }
                    chartText += "     ]);" + System.Environment.NewLine;

                    //this is the options
                    chartText += "     var options = {" + System.Environment.NewLine;
                    chartText += "          width: '5000px'," + System.Environment.NewLine;
                    chartText += "          chartArea: {'width': '100%', 'height': '100%'}" + System.Environment.NewLine;
                    chartText += "     };" + System.Environment.NewLine + System.Environment.NewLine;

                    chartText += "    var chart = new google.visualization.PieChart(document.getElementById('pie-chart-" + this.MasterSurveyQuestionID + "'));" + System.Environment.NewLine;
                    chartText += "    chart.draw(data, options);" + System.Environment.NewLine;
                    chartText += "    $('#pie-chart-" + this.MasterSurveyQuestionID + "').hide();" + System.Environment.NewLine;

                    chartText += "}" + System.Environment.NewLine;
                }

                optionCounter = 0;
                string responseeChartOptions = "";
                int maxOptions = 0;

                if (doBarChart)
                {
                    chartText += "function drawBarChart()" + System.Environment.NewLine;
                    chartText += "{" + System.Environment.NewLine;
                    chartText += "     var data = google.visualization.arrayToDataTable([" + System.Environment.NewLine;
                    chartText += "          ['Answer', 'Responses',]," + System.Environment.NewLine;

                    for (int counter = 0; counter < quickViewQuestion.DataListOptions.Length; counter++)
                    {
                        DataList responseItem = quickViewQuestion.DataListOptions[counter];
                        optionCounter++;
                        string responseText = Functions.cmm_javascript(responseItem.ResponseText);
                        responseText = Functions.cmm_replace(responseText, "/", "-");
                        responseText = Functions.cmm_replace(responseText, "'", "");
                        if (responseText.Length > 20)
                        {
                            responseText = Functions.cmm_left(responseText, 20);
                            responseText += "...";
                        }
                        //responseText += "(" + responseItem.NumResponses + " | " + Functions.cmm_percentage(responseItem.PercentResponses, 0) + ")";
                        if (maxOptions < responseItem.NumResponses)
                        {
                            maxOptions = responseItem.NumResponses;
                        }

                        if (responseItem.NumResponses > 0)
                        {
                            if (!string.IsNullOrEmpty(responseeChartOptions))
                            {
                                responseeChartOptions += "," + System.Environment.NewLine;
                            }
                            responseeChartOptions += "          ['" + responseText + "', " + responseItem.NumResponses + "]";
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
                    chartText += "          chartArea: { width: '65%'}," + System.Environment.NewLine;
                    chartText += "          bars: 'horizontal', " + System.Environment.NewLine;
                    chartText += "          hAxis: " + System.Environment.NewLine;
                    chartText += "          {" + System.Environment.NewLine;
                    chartText += "               minValue: 0," + System.Environment.NewLine;
                    chartText += "               maxValue: " + maxValue +  System.Environment.NewLine;
                    chartText += "          }," + System.Environment.NewLine;
                    chartText += "     };" + System.Environment.NewLine;

                    chartText += "     var chart = new google.visualization.BarChart(document.getElementById('bar-chart-" + this.MasterSurveyQuestionID + "'));" + System.Environment.NewLine;

                    chartText += "     chart.draw(data, options);" + System.Environment.NewLine;
                    chartText += "    $(\'#bar-chart-" + this.MasterSurveyQuestionID + "').hide();" + System.Environment.NewLine;

                    chartText += "}" + System.Environment.NewLine;
                }




                chartText += "</script>";
            }


            return chartText;
        }

public class Question
{
public int SurveyQuestionID = 0;
public string SurveyQuestionText = "";
public CMM.QuickView.DataList[] DataListOptions = null;
public bool ValidRecord = false;
}
public class DataList
{
public string ResponseOption = "";
public string ResponseText = "";
public int NumResponses = 0;
public double PercentResponses = 0;

public DataList() { }





}
}


}
