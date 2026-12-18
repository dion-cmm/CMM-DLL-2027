
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class QuickDataPull
    {

        //dion_delete - remove Denis_Process (stored procedure)

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 233;
        /*************************************************************************/

        public int ProjectID = 0;
        public string ProjectName = "";

        public int SalesOrderID = 0;
        public string SalesOrderName = "";
        public int SalesOrderYear = 0;
        public int SalesOrderFormatID = 0;

        public int FormatID = 0;
        public int ProjectTypeID = 0;
        public string ProjectTypeName = "";

        public bool IsStealthProject = false;

        public int SurveyQuestionID = 0;
        public string StoreQuestion = "";
        public string EnglishText = "";
        public string InFieldDate = "";


        public bool ValidRecord = false;

        public QuickDataPull() { }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "QuickDataPull.LoadRecord(" + function + ")";

            try
            {
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName", function);
                this.IsStealthProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsStealthProject", function));

                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", function));
                this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", function);
                this.SalesOrderYear = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderYear", function));
                this.SalesOrderFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderFormatID", function));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));

                this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                this.ProjectTypeName = DatabaseConnect.DataRowField(row, "ProjectTypeName", function);

                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", function));
                this.StoreQuestion = DatabaseConnect.DataRowField(row, "StoreQuestion", function);
                this.EnglishText = DatabaseConnect.DataRowField(row, "EnglishText", function);
                this.InFieldDate = DatabaseConnect.DataRowField(row, "InFieldDate", function);

            }

            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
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
        public static string DION_DELETE_GetFullPath(int personnelID, string fileName)
        {
            /*create teh folder/file structure for the report*/

            string folderPath = "";
            folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(folderPath);

            folderPath += "quick-data\\";
            Functions.DirectoryCreate(folderPath);

            return folderPath + fileName;

        }
        public static void DION_DELETE_CreateExcel(int year, bool projectTypeAll, string projectTypeList, bool formatAll, string formatList, string questionLabelSearch, string questionTextSearch, int filterOptionID, bool includeStealthProjects)
        {
            int personnelID = Functions.IntranetUserID();
            string fileName = "quick-data" + Functions.DateTimeStamp() + ".xlsx";

            string fullPath = DION_DELETE_GetFullPath(personnelID, fileName);

            int rowIndex = 0;
            int columnIndex = 0;

            CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
            cmmExcelFile.SetUser(personnelID);

            //get the data
            QuickDataPull[] initialList = InitialList(year, questionLabelSearch, questionTextSearch, filterOptionID, includeStealthProjects);
            FieldList[] fieldLlist = FieldList.GetList();

            /******************************/
            //Header Row
            /******************************/
            #region
            columnIndex = -1; //start at -1 so we can increment to zero

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "", 220);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 220);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "", 220);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Project Type", "", 220);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "SalesOrder", "", 220);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Project", "", 183);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Actual In\nField Date", "", 183);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "USID", "", 75);

            

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Age", "", 75);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Sex", "", 75);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Race", "", 75);

            for (int fieldCounter = 0; fieldCounter < fieldLlist.Length; fieldCounter++)
            {
                FieldList field = fieldLlist[fieldCounter];

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, field.ExcelHeader, "", 75);

            }
            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Question Label", "", 75);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Question Text", "", 75);

            columnIndex++;
            cmmExcelFile.WriteCellDataHeader(columnIndex, "Answer", "", 75);

            #endregion

            int currentProjectID = 0;
            bool processProject = false;
            CMM.Project project = new Project();
            CMM.Project qualifierProject = new Project();

            CMM.SalesOrder salesOrder = new SalesOrder();
            CMM.Market market = new Market();
            CMM.Format format = new Format();
            CMM.Station station = new Station();
            CMM.ProjectType projectType = new ProjectType();

            for (int initialCounter = 0; initialCounter < initialList.Length; initialCounter++)
            {
                QuickDataPull initialRecord = initialList[initialCounter];

                if (currentProjectID != initialRecord.ProjectID)
                {
                    processProject = true;

                    project = new Project(initialRecord.ProjectID);


                    salesOrder = new SalesOrder(project.SalesOrderID);

                    if (!projectTypeAll)
                    {
                        if (string.IsNullOrEmpty(projectTypeList))
                        {
                            processProject = false;
                        }
                        else
                        {
                            processProject = Functions.cmm_findValue(salesOrder.ProjectTypeID, projectTypeList);

                        }
                    }
                    if ((!formatAll) && (processProject))
                    {
                        if (string.IsNullOrEmpty(formatList))
                        {
                            processProject = false;
                        }
                        else
                        {
                            processProject = Functions.cmm_findValue(salesOrder.FormatID, projectTypeList);
                        }
                    }

                    if (processProject)
                    {
                        market = new Market(salesOrder.MarketID);
                        format = new Format(salesOrder.FormatID);
                        station = new Station(salesOrder.StationID);
                        projectType = new ProjectType(salesOrder.ProjectTypeID);

                        project.LoadAll();
                        project.LoadSurveyData();
                        project.LoadUserSurveyRecords();

                        if (project.FocusGroupMODGuide)
                        {
                            int qualifierProjectID = salesOrder.GetQualifierProjectID();
                            qualifierProject = new Project(qualifierProjectID);
                            qualifierProject.LoadAll();
                            qualifierProject.LoadSurveyData();
                            qualifierProject.LoadUserSurveyRecords();

                        }
                    }
                }

                if (processProject)
                {
                    for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                    #region
                    {
                        //****************************************************************************************************************
                        //create some local variables to used with a shortcut to the usersurvey record
                        //****************************************************************************************************************
                        CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                        int qualifierUserSurveyID = userSurvey.QualifierUserSurveyID;
                        CMM.UserSurvey qualifierUserSurvey = new UserSurvey();
                        if (qualifierUserSurveyID > 0)
                        {
                            qualifierUserSurvey = new CMM.UserSurvey(qualifierUserSurveyID);
                            qualifierUserSurvey.LoadSurveyData(qualifierProject.UserData);
                        }

                        columnIndex = -1;
                        if ((!userSurvey.WalkThrough) & (userSurvey.FinalStatus == "COM"))
                        {
                            //****************************************************************************************************************
                            //load the survey questions to the userSurvey Record, for easier processing (usin usersurvey methods)
                            //and load the data specifically for the user
                            //****************************************************************************************************************
                            userSurvey.SurveyQuestion = project.SurveyQuestions;
                            userSurvey.LoadSurveyData(project.UserData);

                            rowIndex++;

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, market.MarketName); //market

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, station.StationName); //station

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, format.FormatName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectType.ProjectTypeName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, project.ProjectNameFull);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.InFieldDate, "date");


                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, userSurvey.UserSurveyID);

                            string age = userSurvey.GetData(project, "AGE");
                            if (string.IsNullOrEmpty(age))
                            {
                                age = userSurvey.GetData(project, "VB_AGE");
                            }

                            if ((string.IsNullOrEmpty(age)) && (project.FocusGroupMODGuide))
                            {
                                age = qualifierUserSurvey.GetData(qualifierProject, "AGE");
                            }

                            if ((string.IsNullOrEmpty(age)) && (project.FocusGroupMODGuide))
                            {
                                age = qualifierUserSurvey.GetData(qualifierProject, "VB_AGE");
                            }

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, age); //age

                            SurveyQuestion sexSurveyQuestion = project.GetSurveyQuestion("SEX");
                            string sex = userSurvey.GetData(sexSurveyQuestion.SurveyQuestionID, true, false);

                            if ((string.IsNullOrEmpty(sex)) && (project.FocusGroupMODGuide))
                            {
                                sex = qualifierUserSurvey.GetData(qualifierProject, "SEX");
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, sex); //sex

                            SurveyQuestion raceSurveyQuestion = project.GetSurveyQuestion("RACE");
                            string race = userSurvey.GetData(raceSurveyQuestion.SurveyQuestionID, true, false);
                            if ((string.IsNullOrEmpty(race)) && (project.FocusGroupMODGuide))
                            {
                                race = qualifierUserSurvey.GetData(qualifierProject, "RACE");
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, race); //race


                            for (int fieldCounter = 0; fieldCounter < fieldLlist.Length; fieldCounter++)
                            {
                                FieldList field = fieldLlist[fieldCounter];

                                SurveyQuestion fieldSurveyQuestion = project.GetSurveyQuestion(field.SurveyLabel);
                                string fieldData = userSurvey.GetData(fieldSurveyQuestion.SurveyQuestionID, true, false);                                
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData); 
                            }

                            SurveyQuestion answerSurveyQuestion = project.GetSurveyQuestion(initialRecord.SurveyQuestionID);
                            string answer = userSurvey.GetData(answerSurveyQuestion.SurveyQuestionID, true, false);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, answerSurveyQuestion.StoreQuestion); //question label

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, answerSurveyQuestion.EnglishText); //question text

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, answer); //answer

                        }


                    }//DownloadData
                    #endregion

                    cmmExcelFile.Save();
                }

                currentProjectID = initialRecord.ProjectID;
            }
            //save the file;
            cmmExcelFile.Save();



            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(personnelID);
          //dion_delete_  downloadLog.FileType = "quick-data";
           // downloadLog.Update("FileType", downloadLog.FileType);
            downloadLog.FileName = fileName;
            downloadLog.Update("FileName", downloadLog.FileName);
            downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
            string downloadLink = downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download File");

            //send email to whomever is supposed to be getting the IAC Report
            //and attach the email;                
            Personnel personnel = new Personnel(personnelID);
            Email email = new Email(CMM.Email.INTRANET, 148); //airplay log
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_REPORT]", downloadLink);
            email.To = personnel.Email;
            email.CriticalMassMediaAppID = QuickDataPull.CriticalMassMediaAppID;
            email.Send();


        }

        /*************************************************************************/
        public static QuickDataPull[] InitialList(int year, string questionLabelSearch, string questionTextSearch, int filterOption, bool includeStealthProject)
        {            
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            QuickDataPull[] dataList = new QuickDataPull[0];
            int counter = 0;
            string localFunction = "QuickDataPull.InitialList()";

            try
            {
                questionLabelSearch = Functions.cmm_replace(questionLabelSearch, "_", "[_]");
                data.StoredProcedure = "QuickDataPull_Process";
                data.AddParam("@Type", "quick-data-pull-initial-data");
                data.AddParam("@QuestionLabelSearch", questionLabelSearch);
                data.AddParam("@QuestionTextSearch", questionTextSearch);
                data.AddParam("@Year", year);
                data.AddParam("@FilterOption", filterOption);
                dt = data.GetData(true, localFunction);
                dataList = new QuickDataPull[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    dataList[counter] = new QuickDataPull();
                    dataList[counter].LoadRecord(row, localFunction);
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

            //if we don't want to include stelath then rmoeve
            if (!includeStealthProject)
            {
                dataList = Array.FindAll(dataList, x => x.IsStealthProject == false);

            }
            return dataList;

        }
        /*************************************************************************/


        /*************************************************************************/
        public static QuickDataPull[] GetSearchResults()
        {
            QuickDataPull[] searchResults = null;

            bool boolYearAll = CMM.Functions.FormDataBool("YearAll");
            int year = Functions.FormDataNumber("Year");

            bool projectAll = CMM.Functions.FormDataBool("ProjectTypeAll");
            bool formatAll = CMM.Functions.FormDataBool("FormatAll");

            string projectTypeList = CMM.Functions.FormData("ProjectTypeID");
            string[] projectTypeArray = Functions.Split(projectTypeList);

            string formatList = CMM.Functions.FormData("FormatID");
            string[] formatArray = Functions.Split(formatList);

            string questionLabelSearch = CMM.Functions.FormData("QuestionLabelSearch");
            string questionTextSearch = CMM.Functions.FormData("QuestionTextSearch");
            int filterOption = CMM.Functions.FormDataNumber("FilterOption");
            int processType = CMM.Functions.FormDataNumber("ProcessType");

            bool includeStealthProjects = CMM.Functions.FormDataBool("IncludeStealthProjects");

            searchResults = GetSearchResults(year, questionLabelSearch, questionTextSearch, filterOption, includeStealthProjects);
            searchResults = QuickDataPull.SetValidStatus(searchResults, false);

            if (year != 0)
            {
                for (int counter = 0; counter < searchResults.Length; counter++)
                {
                    QuickDataPull record = searchResults[counter];
                    if (record.SalesOrderYear >= year)
                    {
                        record.ValidRecord = true;
                    }
                }
                searchResults = Array.FindAll(searchResults, x => x.ValidRecord);
                searchResults = QuickDataPull.SetValidStatus(searchResults, false);
            }

            if (!projectAll)
            {
                for (int counter = 0; counter < searchResults.Length; counter++)
                {
                    QuickDataPull record = searchResults[counter];

                    for (int projectTypeCounter = 0; projectTypeCounter < projectTypeArray.Length; projectTypeCounter++)
                    {
                        int projectTypeID = Functions.cmm_cint(projectTypeArray[projectTypeCounter]);
                        if (projectTypeID == record.ProjectTypeID)
                        {
                            record.ValidRecord = true;
                        }
                    }                    
                }
                searchResults = Array.FindAll(searchResults, x => x.ValidRecord);
                searchResults = QuickDataPull.SetValidStatus(searchResults, false);
            }

            if (!formatAll)
            {
                for (int counter = 0; counter < searchResults.Length; counter++)
                {
                    QuickDataPull record = searchResults[counter];

                    for (int formatCounter = 0; formatCounter < formatArray.Length; formatCounter++)
                    {
                        int formatID = Functions.cmm_cint(formatArray[formatCounter]);
                        if ((formatID == record.SalesOrderFormatID) || ( formatID == record.FormatID))
                        {
                            record.ValidRecord = true;
                        }
                    }
                }
                searchResults = Array.FindAll(searchResults, x => x.ValidRecord);
                searchResults = QuickDataPull.SetValidStatus(searchResults, false);
            }


            return searchResults;
        }
        public static QuickDataPull[] GetSearchResults(int year, string questionLabelSearch, string questionTextSearch, int filterOption, bool includeStealthProjects)
        {
            QuickDataPull[] searchResults = InitialList(year, questionLabelSearch, questionTextSearch, filterOption, includeStealthProjects);
            return searchResults;
        }
        /*************************************************************************/


        public class FieldList
        {
            public int QuickDataPullFieldListID = 0;
            public string SurveyLabel = "";
            public string ExcelHeader = "";

            public FieldList() { }
            public FieldList(int quarterlyPullFieldID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "QuickDataPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-information");
                    data.AddParam("@QuarterlyPullFieldID", quarterlyPullFieldID);
                    dt = data.GetData(true, "FieldList()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "FieldList();");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("ProjectType.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("QuarterlyPullFieldID", quarterlyPullFieldID);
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
            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.QuickDataPullFieldListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuickDataPullFieldListID", function));
                    this.SurveyLabel = DatabaseConnect.DataRowField(row, "SurveyLabel", function);
                    this.ExcelHeader = DatabaseConnect.DataRowField(row, "ExcelHeader", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log("QuarterlyDataPUll.fieldList.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static void Add(int projectTypeID, int formatID, string tableFieldName, string surveyFieldName, bool hasCallLetters)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "QuickDataPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-add");
                    data.AddParam("@TableFieldName", tableFieldName);
                    data.AddParam("@SurveyFieldName", surveyFieldName);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("FieldList.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    data.Dispose();
                }
            }
         
            public static void Remove(int quarterlyPullFieldID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "QuickDataPull_Process";
                    data.AddParam("@Type", "quarterlypull-field-list-remove");
                    data.AddParam("@QuarterlyPullFieldID", quarterlyPullFieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("FieldList.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
                finally
                {
                    data.Dispose();
                }
            }


            public static FieldList[] GetList()
            {
        
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuickDataPull.FieldList[] dataList = new QuickDataPull.FieldList[0];
                int counter = 0;
                string localFunction = "QuickDataPull.InitialList()";

                try
                {
                    data.StoredProcedure = "QuickDataPull_Process";
                    data.AddParam("@Type", "quick-data-pull-field-list");
                    dt = data.GetData(true, localFunction);
                    dataList = new QuickDataPull.FieldList[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        dataList[counter] = new QuickDataPull.FieldList();
                        dataList[counter].LoadRecord(row, localFunction);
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

                return dataList;

            }

           

        }

        public class InitialData
        {
            public int SalesOrderID = 0;
            public int ProjectID = 0;
            public int SurveyQuestionID = 0;

            public InitialData() { }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "InitialData.LoadRecord(" + function + ")";

                try
                {
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", function));
                }

                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }
        public class Excel
        {

            public static void CreateExcel()
            {
                int year = CMM.Functions.FormDataNumber("Year");
                bool projectTypeAll = CMM.Functions.FormDataBool("ProjectTypeAll");
                string projectTypeList = CMM.Functions.FormData("ProjectTypeID");
                bool formatAll = CMM.Functions.FormDataBool("FormatAll");
                string formatList = CMM.Functions.FormData("FormatID");
                string questionLabelSearch = CMM.Functions.FormData("QuestionLabelSearch");
                string questionTextSearch = CMM.Functions.FormData("QuestionTextSearch");
                int filterOption = CMM.Functions.FormDataNumber("FilterOption");
                int processType = CMM.Functions.FormDataNumber("ProcessType");
                bool includeStealthProjects = CMM.Functions.FormDataBool("IncludeStealthProjects");

                CreateExcel(year, projectTypeAll, projectTypeList, formatAll, formatList, questionLabelSearch, questionTextSearch, filterOption, includeStealthProjects);
            }
            public static void CreateExcel(int year, bool projectTypeAll, string projectTypeList, bool formatAll, string formatList, string questionLabelSearch, string questionTextSearch, int filterOptionID, bool includeStealthProjects)
            {
                int personnelID = Functions.IntranetUserID();
                string fileName = "quick-data" + Functions.DateTimeStamp() + ".xlsx";
                string fullPath = GetFullPath(personnelID, fileName);

                int rowIndex = 0;
                int columnIndex = 0;

                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false);
                cmmExcelFile.SetUser(personnelID);

                //get the data
                QuickDataPull[] initialList = InitialList(year, questionLabelSearch, questionTextSearch, filterOptionID, includeStealthProjects);
                CMM.QuickDataPull.FieldList[] fieldLlist = CMM.QuickDataPull.FieldList.GetList();


                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1; //start at -1 so we can increment to zero

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Project Type", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "SalesOrder", "", 220);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Project", "", 183);
                
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Stealth", "", 100);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "USID", "", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Age", "", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Sex", "", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Race", "", 75);


                for (int fieldCounter = 0; fieldCounter < fieldLlist.Length; fieldCounter++)
                {
                    CMM.QuickDataPull.FieldList field = fieldLlist[fieldCounter];

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, field.ExcelHeader, "", 75);

                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Question Label", "", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Question Text", "", 75);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Answer", "", 75);

                #endregion

                int currentProjectID = 0;
                bool processProject = false;
                CMM.Project project = new Project();
                CMM.Project qualifierProject = new Project();

                CMM.SalesOrder salesOrder = new SalesOrder();
                CMM.Market market = new Market();
                CMM.Format format = new Format();
                CMM.Station station = new Station();
                CMM.ProjectType projectType = new ProjectType();

                for (int initialCounter = 0; initialCounter < initialList.Length; initialCounter++)
                {
                    QuickDataPull initialRecord = initialList[initialCounter];

                    if (initialRecord.ProjectID == 306516)
                    {
                        Console.WriteLine("dionx");
                    }
                    if (currentProjectID != initialRecord.ProjectID)
                    {
                        processProject = true;

                        project = new Project(initialRecord.ProjectID);


                        salesOrder = new SalesOrder(project.SalesOrderID);

                        if (!projectTypeAll)
                        {
                            if (string.IsNullOrEmpty(projectTypeList))
                            {
                                processProject = false;
                            }
                            else
                            {
                                processProject = Functions.cmm_findValue(salesOrder.ProjectTypeID, projectTypeList);
                            }
                        }
                        if ((!formatAll) && (processProject))
                        {
                            if (string.IsNullOrEmpty(formatList))
                            {
                                processProject = false;
                            }
                            else
                            {
                                processProject = Functions.cmm_findValue(salesOrder.FormatID, formatList);
                            }
                        }

                        if (processProject)
                        {
                            market = new Market(salesOrder.MarketID);
                            format = new Format(salesOrder.FormatID);
                            station = new Station(salesOrder.StationID);
                            projectType = new ProjectType(salesOrder.ProjectTypeID);

                            project.LoadAll();
                            project.LoadSurveyData();
                            project.LoadUserSurveyRecords();

                            if (project.FocusGroupMODGuide)
                            {
                                int qualifierProjectID = salesOrder.GetQualifierProjectID();
                                qualifierProject = new Project(qualifierProjectID);
                                qualifierProject.LoadAll();
                                qualifierProject.LoadSurveyData();
                                qualifierProject.LoadUserSurveyRecords();

                            }
                        }
                    }

                    if (processProject)
                    {
                        for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                        #region
                        {
                            //****************************************************************************************************************
                            //create some local variables to used with a shortcut to the usersurvey record
                            //****************************************************************************************************************
                            CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                            int qualifierUserSurveyID = userSurvey.QualifierUserSurveyID;
                            CMM.UserSurvey qualifierUserSurvey = new UserSurvey();
                            if (qualifierUserSurveyID > 0)
                            {
                                qualifierUserSurvey = new CMM.UserSurvey(qualifierUserSurveyID);
                                qualifierUserSurvey.LoadSurveyData(qualifierProject.UserData);
                            }

                            columnIndex = -1;
                            if ((!userSurvey.WalkThrough) & (userSurvey.FinalStatus == "COM"))
                            {
                                //****************************************************************************************************************
                                //load the survey questions to the userSurvey Record, for easier processing (usin usersurvey methods)
                                //and load the data specifically for the user
                                //****************************************************************************************************************
                                userSurvey.SurveyQuestion = project.SurveyQuestions;
                                userSurvey.LoadSurveyData(project.UserData);

                                rowIndex++;

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, market.MarketName); //market

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, station.StationName); //station

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, format.FormatName);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, projectType.ProjectTypeName);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, salesOrder.SalesOrderName);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, project.ProjectNameFull);

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(project.IsStealthProject));
                                cmmExcelFile.CellAlignment("center");

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, userSurvey.UserSurveyID);

                                /*******************************************************************/
                                /* AGE */
                                /*******************************************************************/
                                #region
                                string age = userSurvey.GetData(project, "AGE");
                                if (string.IsNullOrEmpty(age))
                                {
                                    age = userSurvey.GetData(project, "VB_AGE");
                                }

                                if ((string.IsNullOrEmpty(age)) && (project.FocusGroupMODGuide))
                                {
                                    age = qualifierUserSurvey.GetData(qualifierProject, "AGE");
                                }

                                if ((string.IsNullOrEmpty(age)) && (project.FocusGroupMODGuide))
                                {
                                    age = qualifierUserSurvey.GetData(qualifierProject, "VB_AGE");
                                }

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(age)); //age
                                #endregion


                                /*******************************************************************/
                                /* SEX */
                                /*******************************************************************/
                                #region
                                SurveyQuestion sexSurveyQuestion = project.GetSurveyQuestion("SEX");
                                string sex = userSurvey.GetData(sexSurveyQuestion.SurveyQuestionID, true, false);

                                if ((string.IsNullOrEmpty(sex)) && (project.FocusGroupMODGuide))
                                {
                                    sex = qualifierUserSurvey.GetData(qualifierProject, "SEX");
                                }
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, sex); //sex
                                #endregion


                                /*******************************************************************/
                                /* RACE */
                                /*******************************************************************/
                                #region
                                SurveyQuestion raceSurveyQuestion = project.GetSurveyQuestion("RACE");
                                string race = userSurvey.GetData(raceSurveyQuestion.SurveyQuestionID, true, false);
                                if ((string.IsNullOrEmpty(race)) && (project.FocusGroupMODGuide))
                                {
                                    race = qualifierUserSurvey.GetData(qualifierProject, "RACE");
                                }
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, race); //race
                                #endregion

                                /*******************************************************************/
                                /* OTHER FIELDS */
                                /*******************************************************************/
                                #region
                                for (int fieldCounter = 0; fieldCounter < fieldLlist.Length; fieldCounter++)
                                {
                                    CMM.QuickDataPull.FieldList field = fieldLlist[fieldCounter];

                                    SurveyQuestion fieldSurveyQuestion = project.GetSurveyQuestion(field.SurveyLabel);
                                    string fieldData = userSurvey.GetData(fieldSurveyQuestion.SurveyQuestionID, true, false);
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, fieldData);
                                }

                                SurveyQuestion answerSurveyQuestion = project.GetSurveyQuestion(initialRecord.SurveyQuestionID);
                                string answer = userSurvey.GetData(answerSurveyQuestion.SurveyQuestionID, true, false);
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, answerSurveyQuestion.StoreQuestion); //question label

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, answerSurveyQuestion.EnglishText); //question text

                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, answer); //answer
                                #endregion

                            }


                        }//DownloadData
                        #endregion

                        cmmExcelFile.Save();
                    }

                    currentProjectID = initialRecord.ProjectID;
                }

                /*******************************************************************/
                /*Save File */
                /*******************************************************************/
                cmmExcelFile.Save();



                /*******************************************************************/
                /* Build Download */
                /*******************************************************************/
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = CMM.QuickDataPull.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = fileName;
                downloadLog.Update("FileName", downloadLog.FileName);
                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                string downloadLink = downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download File");
                #endregion

                /*******************************************************************/
                /* Send Email */
                /*******************************************************************/
                #region
                //send email to whomever is supposed to be getting the IAC Report
                //and attach the email;                
                Personnel personnel = new Personnel(personnelID);
                Email email = new Email(CMM.Email.INTRANET, 148); //airplay log
                email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_REPORT]", downloadLink);
                email.To = personnel.Email;
                email.Send();
                #endregion

            }


            public static QuickDataPull.InitialData[] DION_DELETE_InitialList(int year, string questionLabelSearch, string questionTextSearch, int filterOption)
            {
                
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                QuickDataPull.InitialData[] dataList = new QuickDataPull.InitialData[0];
                int counter = 0;
                string localFunction = "QuickDataPull.InitialData.InitialList()";

                try
                {


                    data.StoredProcedure = "Denis_Process";
                    data.AddParam("@Type", "denis-initial-data");
                    questionLabelSearch = Functions.cmm_replace(questionLabelSearch, "_", "[_]");
                    data.AddParam("@QuestionLabelSearch", questionLabelSearch);
                    data.AddParam("@QuestionTextSearch", questionTextSearch);
                    data.AddParam("@Year", year);
                    data.AddParam("@FilterOption", filterOption);
                    dt = data.GetData(true, localFunction);
                    dataList = new QuickDataPull.InitialData[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        dataList[counter] = new QuickDataPull.InitialData();
                        dataList[counter].LoadRecord(row, localFunction);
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

                return dataList;

            }

            public static string GetFullPath(int personnelID, string fileName)
            {
                /*create teh folder/file structure for the report*/

                                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += "quick-data\\";
                Functions.DirectoryCreate(folderPath);

                return folderPath + fileName;

            }

        }
    }


}
