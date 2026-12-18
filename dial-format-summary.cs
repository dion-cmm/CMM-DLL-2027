using DocumentFormat.OpenXml.Bibliography;
using GrapeCity.Documents.Pdf.Operators;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class DialFormatSummaryReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 274;
        /*************************************************************************/


        /*************************************************************************/
        /*   LISTS */
        /*************************************************************************/
        #region
        public static Years[] GetAvailableYearList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Years[] list = null;
            int counter = 0;
            string localFunction = "DialFormatSummaryReport.GetAvailableYearList()";

            try
            {

                data.StoredProcedure = "DialFormatSummary_Processes";
                data.AddParam("@Type", "dial-format-summary-year-list");
                dt = data.GetData(true, localFunction);
                list = new Years[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Years();
                    list[counter].LoadRecord(row);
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

            return list;
        }

        public static Project[] GetAvaiableProjectList(int year)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = null;
            int counter = 0;
            string localFunction = "DialFormatSummaryReport.GetAvaiableProjectList()";

            try
            {

                data.StoredProcedure = "DialFormatSummary_Processes";
                data.AddParam("@Type", "dial-format-summary-salesorder-list");
                data.AddParam("@Year", year);
                dt = data.GetData(true, localFunction);
                list = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
                    list[counter].LoadRecord(row);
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

            return list;

        }
        #endregion

        /*************************************************************************/
        /*   REPORT GENERATION */
        /*************************************************************************/
        #region
        public static void GenerateReport(string projectIDList, string definitionName = "Total")
        {
            /****************************************************/
            // get the user to create report for
            /****************************************************/
            int personnelID = Functions.IntranetUserID();

            /****************************************************/
            // get an array of Projects
            /****************************************************/
            string[] projectArray = Functions.Split(projectIDList);

            /****************************************************/
            // get reference to the app
            /****************************************************/
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(DialFormatSummaryReport.CriticalMassMediaAppID);
            cmmApp.Update("LastAccessedDate", "getdate()");

            /****************************************************/
            // setup the Project Setup for each project
            /****************************************************/
            #region
            DialFormatSummaryReport.ProjectSetup[] projectSetupList = new ProjectSetup[projectArray.Length];
            for (int counter = 0; counter < projectArray.Length; counter++)
            {
                /****************************************************/
                // initialize the setup
                /****************************************************/
                projectSetupList[counter] = new ProjectSetup();

                /****************************************************/
                // get the project ID to work with
                /****************************************************/
                int projectID = Functions.cmm_cint(projectArray[counter]);

                /****************************************************/
                // if we have a valid project id, then load information
                /****************************************************/
                if (projectID > 0)
                {
                    projectSetupList[counter].Project = new Project(projectID);
                    projectSetupList[counter].Project.LoadSalesOrder();
                    projectSetupList[counter].ValidRecord = true;

                    CMM.Project project = projectSetupList[counter].Project;
                    CMM.SalesOrder salesOrder = project.salesOrder;

                    projectSetupList[counter].Station = new Station(salesOrder.StationID);
                }


            }
            #endregion

            /****************************************************/
            // if for some reason we had back records, filter them out
            /****************************************************/
            projectSetupList = Array.FindAll(projectSetupList, x => x.ValidRecord);

            /****************************************************/
            // for each valid Project Setup, load the definitions          
            /****************************************************/
            for (int counter = 0; counter < projectSetupList.Length; counter++)
            {
                /****************************************************/
                // reference to the setup          
                /****************************************************/
                ProjectSetup projectSetup = projectSetupList[counter];

                /****************************************************/
                // load the definitions for the project         
                /****************************************************/
                CMM.AudienceDefinition[] audienceDefinitionList = CMM.AudienceDefinition.List(projectSetup.Project.ProjectID);

                /****************************************************/
                // loop through all the definitions and get the
                // //questions and numbers for TOTAL
                /****************************************************/
                for (int definitionCounter = 0; definitionCounter < audienceDefinitionList.Length; definitionCounter++)
                {
                    /****************************************************/
                    // for each valid Project Setup, load the definitions          
                    /****************************************************/
                    CMM.AudienceDefinition audienceDefinition = audienceDefinitionList[definitionCounter];
                    audienceDefinition.ValidRecord = false;

                    /****************************************************/
                    // flag valid records that match the definition name          
                    /****************************************************/
                    string audienceDefinitionName = Functions.UpperCase(audienceDefinition.AudienceDefinitionName);
                    if (audienceDefinitionName == Functions.UpperCase(definitionName))
                    {
                        audienceDefinition.ValidRecord = true;
                        audienceDefinition.DefinitionSurveyQuestionList = CMM.AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion.ListBySurveyAudienceDefinitionID(audienceDefinition.SurveyAudienceDefinitionID);

                    }
                }

                /****************************************************/
                // Now filter out only the Valid Records, and
                // save it ot the project setup
                /****************************************************/
                #region
                audienceDefinitionList = Array.FindAll(audienceDefinitionList, x => x.ValidRecord);
                projectSetup.AudienceDefinitionList = audienceDefinitionList;
                #endregion
            }

            /****************************************************/
            // Now that we have all the projects and definitions
            // figure out what formats we are using
            /****************************************************/
            CMM.Format[] formatList = GetValidFormatList(projectSetupList);

            /****************************************************/
            // Now we have everything setup, let's create the 
            // Excel File, and return the value
            /****************************************************/
            CMM.CMMExcel cmmExcel = DialFormatSummaryReport.Excel.CreateExcel(projectSetupList, formatList, cmmApp, personnelID);

            /****************************************************/
            // Send Out File
            /****************************************************/
            CMM.DialFormatSummaryReport.Email.SendEmail(cmmExcel, personnelID);

        }

        public static CMM.Format[] GetValidFormatList(DialFormatSummaryReport.ProjectSetup[] projectSetupList)
        {
            /****************************************************/
            // Load the complete format list
            /****************************************************/
            CMM.Format[] formatList = CMM.Format.List();

            /****************************************************/
            // loop through each format and see if one of the 
            // projects is for that format
            /****************************************************/
            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
            {
                /****************************************************/
                // get reference to format and initialize validRecord
                // value
                /****************************************************/
                CMM.Format cmmFormat = formatList[formatCounter];
                cmmFormat.ValidRecord = false;

                /****************************************************/
                // loop through each project and get the station
                // record and match up Format.  If the same as the 
                // current format, then ValidRecord=true
                /****************************************************/
                for (int projectCounter = 0; projectCounter < projectSetupList.Length; projectCounter++)
                {
                    DialFormatSummaryReport.ProjectSetup projectSetup = projectSetupList[projectCounter];

                    if (projectSetup.Station.FormatID == cmmFormat.FormatID)
                    {
                        cmmFormat.ValidRecord = true;
                    }
                }
            }

            /****************************************************/
            // filter out the Valid Formats
            /****************************************************/
            formatList = Array.FindAll(formatList, x => x.ValidRecord);

            /****************************************************/
            // return the list
            /****************************************************/
            return formatList;
        }
        #endregion

        /************************************************************************************/
        /************************************************************************************/
        public class ProjectSetup
        {
            public CMM.Project Project = null;
            public CMM.AudienceDefinition[] AudienceDefinitionList = null;
            public CMM.Station Station = null;
            public bool ValidRecord = false;

            public ProjectSetup()
            {

            }

        }

        /************************************************************************************/
        /************************************************************************************/
        public class Excel
        {

            public static string GetFullFilePath(int personnelID, CriticalMassMediaApp cmmApp)
            {
                string filePath = Globals.ClientSaveAsPath();
                filePath += personnelID + "\\";
                Functions.DirectoryCreate(filePath);

                filePath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(filePath);

                filePath += "DialFormatSummary_Report_" + Functions.DateTimeStamp() + ".xlsx";

                return filePath;
            }
            public static CMM.CMMExcel CreateExcel(DialFormatSummaryReport.ProjectSetup[] projectSetupList, CMM.Format[] formatList, CMM.CriticalMassMediaApp cmmApp, int personnelID)
            {
                
                /****************************************************/
                // initialize some variables
                /****************************************************/
                int rowIndex = 0;
                int columnIndex = 0;
                string fullFilePath = "";
                CMM.CMMExcel cmmExcelFile = new CMMExcel() ;

                try
                {
                    /****************************************************/
                    // get the full file path
                    /****************************************************/
                    fullFilePath = GetFullFilePath(personnelID, cmmApp);


                    /****************************************************/
                    // initialize the cmmexcel file
                    /****************************************************/
                    cmmExcelFile = new CMMExcel(fullFilePath, false);
                    cmmExcelFile.FreezeHeader();
                    cmmExcelFile.SetZoom(75);

                    /****************************************************/
                    // CREATE PROJECT LIST TAB
                    /****************************************************/
                    #region
                    cmmExcelFile.UpdateTabName("Project List");

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Project ID", "", 100);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Project", "project", 350);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Project Type", "", 150);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 150);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "market");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "year");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Survey Question", "",125);

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Definition Name", "");
                    
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Avg", "");

                    #endregion

                    /******************************/
                    //Write out Projects
                    /******************************/
                    #region
                    //count how many options/breakouts we want to show we need               
                    for (int projectCounter = 0; projectCounter < projectSetupList.Length; projectCounter++)
                    {
                        CMM.DialFormatSummaryReport.ProjectSetup projectSetup = projectSetupList[projectCounter];
                        CMM.Project project = projectSetup.Project;
                        CMM.SalesOrder salesOrder = project.salesOrder;
                        CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);
                        CMM.Station station = projectSetup.Station;
                        CMM.Format format = new Format(station.FormatID);
                        CMM.Market market = new Market(station.MarketID);

                        for (int definitionCounter = 0; definitionCounter < projectSetup.AudienceDefinitionList.Length; definitionCounter++)
                        {
                            CMM.AudienceDefinition audienceDefinition = projectSetup.AudienceDefinitionList[definitionCounter];

                            for (int subCounter = 0; subCounter < audienceDefinition.DefinitionSurveyQuestionList.Length; subCounter++)
                            {
                                CMM.AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion audienceSurveyQuestion = audienceDefinition.DefinitionSurveyQuestionList[subCounter];
                                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(audienceSurveyQuestion.SurveyQuestionID);

                                rowIndex++;

                                //project id
                                columnIndex = 0;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, project.ProjectID);

                                //project name
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, project.ProjectNameFull, "project");

                                //project type
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectType.ProjectTypeName);

                                //station
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, station.StationName);

                                //format
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, format.FormatName);

                                //market
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, market.MarketName);

                                //year
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderYear);

                                //survey question
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, surveyQuestion.StoreQuestion);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, audienceDefinition.AudienceDefinitionName);


                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, audienceSurveyQuestion.SurveyAudienceDefinitionSurveyQuestionAverage);

                            }
                        }
                    }
                    #endregion
                    #endregion


                    /****************************************************/
                    // CREATE RESULTS TAB
                    /****************************************************/
                    #region
                    cmmExcelFile.NewWorkSheet(1, "Format Results");
                    rowIndex = 0;

                    /******************************/
                    //Header Row
                    /******************************/
                    #region
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");

                    columnIndex ++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Average", "", 75);

                    #endregion

                    /******************************/
                    //DATA
                    /******************************/
                    #region
                    for (int formatCounter = 0; formatCounter < formatList.Length;  formatCounter++)
                    {
                        CMM.Format format = formatList[formatCounter];

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, format.FormatName);

                        /***********************************************/
                        //Compute the average based on the format
                        /***********************************************/
                        int averageValue = GetAverage(format.FormatID, projectSetupList);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, averageValue);
                    }
                    #endregion

                    #endregion

                    /***********************************************/
                    //Compute the average based on the format
                    /***********************************************/
                    cmmExcelFile.Save();

                }
                catch
                {

                }

                return cmmExcelFile;

            }


            public static int GetAverage(int formatID, ProjectSetup[] projectSetupList)
            {
                /***************************************************************************************/
                //This function will bring in the format ID and then loop all the projects and
                //find the ones that match that project.
                //Then loop through the definitions and get the average
                /***************************************************************************************/

                /***************************************************************************************/
                //initialize some variables
                /***************************************************************************************/
                int totalValue = 0;
                int totalRecords = 0;

                /***************************************************************************************/
                //Filter out the projects that match the format we want
                /***************************************************************************************/
                CMM.DialFormatSummaryReport.ProjectSetup[] filterProjectSetup = Array.FindAll(projectSetupList, x => x.Station.FormatID == formatID);
                
                /***************************************************************************************/
                //loop through each project
                /***************************************************************************************/
                for (int counter = 0; counter < filterProjectSetup.Length; counter++)
                {
                    ProjectSetup projectSetup = filterProjectSetup[counter];

                    /***************************************************************************************/
                    //loop through each definition and compute the number of records and value
                    /***************************************************************************************/
                    for (int definitionCounter = 0; definitionCounter < projectSetup.AudienceDefinitionList.Length; definitionCounter++)
                    {
                        CMM.AudienceDefinition audienceDefinition = projectSetup.AudienceDefinitionList[definitionCounter];

                        for (int subCounter = 0; subCounter < audienceDefinition.DefinitionSurveyQuestionList.Length; subCounter++)
                        {
                            CMM.AudienceDefinition.SurveyAudienceDefinitionSurveyQuestion record = audienceDefinition.DefinitionSurveyQuestionList[subCounter];

                            totalRecords++;
                            totalValue += record.SurveyAudienceDefinitionSurveyQuestionAverage;
                        }
                    }
                }

                /***************************************************************************************/
                //compute the average
                /***************************************************************************************/
                int averageValue = Functions.cmm_cint(Functions.cmm_divide(totalValue, totalRecords));

                /***************************************************************************************/
                //return the average
                /***************************************************************************************/
                return averageValue;
            }
        }

        /************************************************************************************/
        /************************************************************************************/
        public class Email
        {
            
            public static void SendEmail(CMM.CMMExcel cmmExcel, int personnelID)
            {
                CMM.Personnel personnel = new CMM.Personnel(personnelID);

                CMM.Email cmmEmail = new CMM.Email(CMM.Email.INTRANET, 360);
                cmmEmail.To = personnel.Email;

                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.AttachmentLocation = cmmExcel.SaveFileName;
                cmmEmail.Send();

            }

        }
    }
}
