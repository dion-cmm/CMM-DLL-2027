using System;
using System.Data;
using System.IO;
using System.Runtime.CompilerServices;
using GrapeCity.Documents.DX.Direct2D;
using Microsoft.VisualBasic.FileIO;
using static CMM.ResearchAnalystReport;
using static CMM.Test;
using System.Linq;
using static CMM.NPG;

namespace CMM
{
    public class RawDataFile
    {
        /*************************************************************************/
        public int MasterTableID = 246;
        /*************************************************************************/

        public int RawDataFileID = 0;
        public string RawDataFilePath = ""; //without the master path
        public string RawDataFileModifiedDate = "";
        public int ProjectID = 0;
        public bool IgnoreFile = false;
        public bool FileMoved = false;
        public bool ProcessFile = false;
        public string DateAdded = "";


        /*************************************************************************/
        public RawDataFile()
        {

        }
        public RawDataFile(int rawDataFileID)
        {
            string localFunction = "RawDatafile(int)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "raw-data-file-information");
                data.AddParam("@RawDataFileID", rawDataFileID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("RawDataFileID", rawDataFileID);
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
        /*************************************************************************/

        /*************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.RawDataFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RawDataFileID"));
                this.RawDataFilePath = DatabaseConnect.DataRowField(row, "RawDataFilePath");
                this.RawDataFileModifiedDate = DatabaseConnect.DataRowField(row, "RawDataFileModifiedDate");
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.IgnoreFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreFile"));
                this.FileMoved = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FileMoved"));
                this.ProcessFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessFile"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Add()
        {
            string localFunction = "RawDataFile.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "rawdata-file-add");
                this.RawDataFileID = data.NewID(true);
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
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.RawDataFileID, fieldValue);
        }
        /*************************************************************************/
        public static RawDataFile[] List()
        {
            string localFunction = "RawDataFile.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RawDataFile[] fileList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "rawdata-get-fulllist");
                dt = data.GetData(true, localFunction);
                fileList = new RawDataFile[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    fileList[counter] = new RawDataFile();
                    fileList[counter].LoadRecord(row, localFunction);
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

            return fileList;

        }
        public static bool FileExists(RawDataFile[] fileList, string currentFile)
        {
            bool fileExists = false;

            for (int counter = 0; counter < fileList.Length; counter++)
            {
                RawDataFile file = fileList[counter];
                if (file.RawDataFilePath == currentFile)
                {
                    fileExists = true;
                }

            }
            return fileExists;
        }
        public static string ReadFilesList()
        {
            //get the current list
            RawDataFile[] fileList = RawDataFile.List();

            //now we want to loop through all the files in the raw data files folder
            GlobalSettings rawDataGlobalSetting = new GlobalSettings(38);
            string readFilePath = rawDataGlobalSetting.GlobalSettingValue;

            //get max weeks to look back
            GlobalSettings rawDataMaxWeeks = new GlobalSettings(39);
            int maxWeeks = CMM.Functions.cmm_cint(rawDataMaxWeeks.GlobalSettingValue);

            //look for all zip files
            string[] fileEntries = Directory.GetFiles(readFilePath, "*.zip", System.IO.SearchOption.AllDirectories);
            foreach (string file in fileEntries)
            {
                FileInfo fileInfo = new FileInfo(file);

                //how old is file
                int numWeeks = Functions.cmm_dateDiff(Functions.Today(), CMM.Functions.cmm_date(fileInfo.LastAccessTime), "week");

                //only look at files that are less than six months old
                if (numWeeks < maxWeeks)
                {
                    //get file name and remove the local path
                    string fileName = fileInfo.FullName;
                    fileName = Functions.cmm_replace(fileName, readFilePath, "");

                    //if the file doesn't exist int he database
                    if (!FileExists(fileList, fileName))
                    {
                        //let's add it
                        RawDataFile newFile = new RawDataFile();
                        newFile.Add();
                        newFile.Update("RawDataFilePath", fileName);
                        newFile.Update("RawDataFileModifiedDate", fileInfo.LastAccessTime);
                    }
                }
            }

            return "";

        }
        public static string ExtractZipFile(RawDataFile rawDataFile)
        {
            try
            {                
                Project project = new Project(rawDataFile.ProjectID);

                if (project.ProjectID == 0)
                {
                    return "No Project Associated";
                }

                GlobalSettings rawDataPath = new GlobalSettings(38);

                string workFlowPath = WorkFlow.CreatePath(project, "Raw Data Files", true);
                string originalFilePath = rawDataPath.GlobalSettingValue + rawDataFile.RawDataFilePath;

                System.IO.Compression.ZipFile.ExtractToDirectory(originalFilePath, workFlowPath);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "";


        }
        public static bool ExtractZipfile(string fullFilePath, int projectID)
        {
            bool success = true;
            try
            {
                Project project = new Project(projectID);

                if (project.ProjectID == 0)
                {
                    return false;
                }

                string workFlowPath = WorkFlow.CreatePath(project, "Raw Data Files", true);
                
                //make sure folder is removed
                Functions.RemoveDirectory(workFlowPath, true);
                
                //recreate the folder
                Functions.DirectoryCreate(workFlowPath);

                //extract
                System.IO.Compression.ZipFile.ExtractToDirectory(fullFilePath, workFlowPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                success = false;
            }
            return success;
        }
        public static string ProcessRawDataFile(int projectID, bool removeSurveyQuestions = true, bool resetHookList=true, int surveyPanelID = Globals.SURVEYPANEL_SAMMA, bool removeSurveyData = true)
        {
            //create a class to hold   
            RawDataImport importData = new RawDataImport();
            importData.ProjectID = projectID;
            Project project = new Project(projectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            importData.RemoveUseSurveyData = removeSurveyData;
            importData.RemoveUserSurveyRecords = removeSurveyData;
            try
            {
                //
                string workFlowPath = CMM.WorkFlow.CreatePath(project, "Raw Data Files");
                CMM.WorkFlow.Files[] fileList = CMM.WorkFlow.GetFileList(workFlowPath);
             
                //loop through the files in the folder and get the full file name for 
                //each type
                for (int counter = 0; counter < fileList.Length; counter++)
                {
                    #region
                    WorkFlow.Files file = fileList[counter];
                    string lowerFileName = Functions.LowerCase(file.FileName);

                    if (Functions.FindStringLocation(lowerFileName, "rawdata.csv") > 0)
                    {
                        importData.RawDataFile = file.FullPath;
                    }

                    if (Functions.FindStringLocation(lowerFileName, "template") > 0)
                    {
                        importData.TemplateFile = file.FullPath;
                    }

                    if (Functions.FindStringLocation(lowerFileName, "datamap") > 0)
                    {
                        importData.DataMapFile = file.FullPath;
                    }

                    if (Functions.FindStringLocation(lowerFileName, ".ini") > 0)
                    {
                        importData.INIFile = file.FullPath;
                    }
                    #endregion
                }

                #region
                if (string.IsNullOrEmpty(importData.RawDataFile))
                {
                    return CMM.JSON.jsonWrite(false, "Can't find Raw Data file");
                }

                if (string.IsNullOrEmpty(importData.TemplateFile))
                {
                    return CMM.JSON.jsonWrite(false, "Can't find Template file");
                }

                if (string.IsNullOrEmpty(importData.DataMapFile))
                {
                    return CMM.JSON.jsonWrite(false, "Can't find Data Map file");
                }
                #endregion

                //Parse the Tempalte File
                importData.ParseTemplateFile();
                JSONMessage validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(importData.ProcessingMessage);

                if (!validData.success)
                {
                    return validData.message;
                }

                //parse the DataMap File
                importData.ProcessingMessage = "";
                importData.ParseDataMapFile();
                if (!validData.success)
                {
                    return validData.message;
                }

                //Parse the INI File
                importData.ParseINIFile();
                validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(importData.ProcessingMessage);
                if (!validData.success)
                {
                    return validData.message;
                }

                importData.ProcessingMessage = "";
                if (removeSurveyQuestions)
                {
                    //clear out all the questions
                    importData.ResetSurveyData(project);
                    if (!validData.success)
                    {
                        return validData.message;
                    }

                    //clear out the user survey data
                    importData.ResetUserSurveyData(project, surveyPanelID);
                    if (!validData.success)
                    {
                        return validData.message;
                    }


                    importData.ProcessingMessage = "";
                    importData.CreateSurvey(project, surveyPanelID);
                    if (!validData.success)
                    {
                        return validData.message;
                    }
                }

                importData.ProcessingMessage = "";

                switch (surveyPanelID)
                {
                    case Globals.SURVEYPANEL_SAMMA:
                        importData.ParseDataFileSamma(project, surveyPanelID);
                        break;
                    default:
                        importData.ParseDataFile(project, surveyPanelID);
                        break;
                }

                //process the breakout 
                CMM.RawDataImport.ProcessBreakoutRawData(project.ProjectID);

                //process fit data if we have it
                CMM.RawDataImport.ProcessSongFamiliarRawData(project.ProjectID);

                //this will update showing that the data has been processed
                project.Update("RawDataProcessedDate", "getdate()", true);
            }
          
            catch (Exception ex)
            {
                return salesOrder + ": " + project.ProjectNameFull + ": Failed: " + ex.Message;
            }
            return salesOrder + ": " + project.ProjectNameFull + ": Success";
        }
        public static RawDataFile[] RawDataFileList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            RawDataFile[] theList = null;
            int rowCounter = 0;

            try
            {

                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "rawdata-get-file-list");
                dt = data.GetData(true, "RawDataFile.RawDataFileList");
                theList = new RawDataFile[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new RawDataFile();
                    theList[rowCounter].LoadRecord(row, "RawDataFileList");
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("RawDataFile.RawDataFileList", Functions.WebsiteRootLocation());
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
        public static string IgnoreProjectFile(int projectID)
        {
            Project project = new Project(projectID);
            if (project.ProjectID > 0)
            {
                project.Update("RawDataIgnore", 1);                
            }

            return CMM.JSON.jsonWrite(true, projectID.ToString());

        }
        public static string IgnoreRawDataFile(int rawDataFileID)
        {
            RawDataFile rawDataFile = new RawDataFile(rawDataFileID);
            if (rawDataFileID > 0)
            {
                rawDataFile.Update("IgnoreFile", 1);
            }

            return CMM.JSON.jsonWrite(true, rawDataFileID.ToString());

        }
        public static Project[] FindPotentialProjects(int rawDataFileID)
        {
            Project[] projectList = null;
            RawDataFile rawDataFile = new RawDataFile(rawDataFileID);
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;

            //get the left 4 characters
            string[] filenameArray = Functions.Split(rawDataFile.RawDataFilePath, "\\");

           
            

            try
            {
                string fileName = Functions.cmm_cstr(filenameArray[filenameArray.Length - 1]);

                string stationName = Functions.cmm_cstr(Functions.cmm_left(fileName, 4));
                stationName = CMM.Functions.cmm_replace(stationName, " ", "");
                stationName = CMM.Functions.cmm_replace(stationName, "_", "");
                stationName = CMM.Functions.cmm_replace(stationName, "-", "");

                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "rawdata-find-project-list");
                data.AddParam("@StationName", stationName);
                dt = data.GetData(true, "RawDataFile.RawDataFileList");
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[rowCounter] = new Project();
                    projectList[rowCounter].LoadRecord(row, "FindPotentialProjects");
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("RawDataFile.FindPotentialProjects", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            

            return projectList;
        }
        public static string MatchToProject(int rawDataFileID, int projectID)
        {
            RawDataFile rawDataFile = new RawDataFile(rawDataFileID);

            if (projectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Project");
            }

            //update the file information
            rawDataFile.ProjectID = projectID;
            rawDataFile.Update("ProjectID", rawDataFile.ProjectID);

            //extract the file
            string results = ExtractZipFile(rawDataFile);

            if (string.IsNullOrEmpty(results))
            {
                return CMM.JSON.jsonWrite(true, rawDataFileID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, results);

            }



        }
        public static string BulkProcessing()
        {
            //get list of projectID
            string[] projectList = Functions.Split(Functions.FormData("ProjectID"));
            string finalResult = "";

            for (int counter = 0;  counter < projectList.Length; counter++)
            {
                int projectID = Functions.cmm_cint(projectList[counter]);
                string result = ProcessRawDataFile(projectID);
                finalResult += result + "<br>";
            }

            finalResult += "<br><br>Refresh the Page to see Updates";

            return finalResult;
        }
    }
    public class RawDataImport
    {        
    
        public int PodID = 0;
        public int ProjectID = 0;
        public ResponseList[] responseList = null;
        public Question[] questions = null;
        public SongHeader[] songHeader = null;
        public SongData[] songData = null;
        public DataMap[] dataMap = null;
        public DemoMap[] demoMap = null;

        public string[] RawDataColumns = null;

        //files
         public string TemplateFile = "";
         public string DataMapFile = "";
         public string RawDataFile = "";
         public string HookDataFile = "";
        public string INIFile = "";

        //processing options
        public bool RemoveSurveyQuestions = false;
        public bool RemoveUserSurveyRecords = false;
        public bool RemoveUseSurveyData = false;
        public bool RemoveHookData = false;
        public bool ExportSteveCasey = false;

         public string ProcessingMessage = "";

        public class ResponseList
        {
             public string ResponseOption = "";
             public string ResponseText = "";
            public int SurveyQuestionResponseID = 0;
        }
        public class Question
        {
            public string QuestionText = "";
            public ResponseList[] Response = null;
            public int NumResponses = 0;
             public string ProcessingStage = "";
            public int CurrentResponseCounter = 0;
            public int SurveyQuestionID = 0;
            public string QuestionCode = "";

        }

        public class Fit
        {
            public const int FIT_SCORE_SCALE_1 = 1;
            public const int FIT_SCORE_SCALE_2 = 2;
            public const int FIT_SCORE_SCALE_3 = 3;
            public const int FIT_SCORE_SCALE_4 = 4;
            public const int FIT_SCORE_SCALE_5 = 5;
            public const int FIT_SCORE_SCALE_4_AND_5 = 6;
            public const int FIT_SCORE_SCALE_1_AND_2 = 7;
            public const int FIT_SCORE_SCALE_3_AND_4_AND_5 = 8;
            public const int FIT_SCORE_SCALE_1_AND_2_AND_3 = 9;
            public const int FIT_SCORE_SCALE_4_AND_5_NOT_1_NOT_2 = 10;

            public int TestSongID = 0;
            public int TotalUserRecords = 0;
            public int Fit1Counter = 0;
            public int Fit2Counter = 0;
            public int Fit3Counter = 0;
            public int Fit4Counter = 0;
            public int Fit5Counter = 0;

            public bool ValidRecord = false;

            public  Fit()
            {

            }



            public static Fit FindRecord(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = new Fit();
                fitRecord.ValidRecord = false;

                Fit[] filterList = Array.FindAll(fitList, x => x.TestSongID == testSongID);

                if (filterList.Length == 1)
                {
                    filterList[0].ValidRecord = true;
                    return filterList[0];
                }

                return fitRecord;
            }
            public static int ComputeValue(int totalScore, int totalUserRecords)
            {
                int finalValue = 0;
                double computeValue = Functions.cmm_divide(totalScore, totalUserRecords);
                computeValue = computeValue * 100;
                computeValue = Functions.cmm_round(computeValue);

                finalValue = Functions.cmm_cint(computeValue);

                return finalValue;
            }
            public static int Compute_Fit1(int testSongID, Fit[] fitList)
            {
                //DONT FIT
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit1Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit2(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit2Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit3(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit3Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit4(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit4Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit5(int testSongID, Fit[] fitList)
            {
                //FITS PERF
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit5Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit4_AND_5(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit4Counter + fitRecord.Fit5Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit1_AND_2(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit1Counter + fitRecord.Fit2Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit3_AND_4_AND_5(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit3Counter + fitRecord.Fit4Counter + fitRecord.Fit5Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit1_AND_2_AND_3(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit1Counter + fitRecord.Fit2Counter + fitRecord.Fit3Counter;
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }
            public static int Compute_Fit4_AND_5_NOT_1_AND_2(int testSongID, Fit[] fitList)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = (fitRecord.Fit4Counter + fitRecord.Fit5Counter) - (fitRecord.Fit1Counter + fitRecord.Fit2Counter);
                    finalValue = ComputeValue(totalRecords, fitRecord.TotalUserRecords);
                }

                return finalValue;

            }

            public static int Compute_Fit4_AND_5(int testSongID, Fit[] fitList, int breakoutCounter)
            {
                Fit fitRecord = FindRecord(testSongID, fitList);
                int finalValue = 0;

                if (fitRecord.ValidRecord)
                {
                    int totalRecords = fitRecord.Fit4Counter + fitRecord.Fit5Counter;
                    finalValue = ComputeValue(totalRecords, breakoutCounter);
                }

                return finalValue;

            }
        }
        public class SongHeader
        {
            public string FieldName = "";
        }
        public class SongData
        {
            public SongHeader[] Data = null;

        }
        public class DataMap
        {
            public string Question = "";
             public string ColumnName = "";
            public bool IsSong = false;
        }

        public class DemoMap
        {
            public int BreakoutID = 0;
            public int DemoNumber = 0;
            public string DemoName = "";
            public string EvalCriteria = "";
            public int NumQuestions = 0;

            public DemoMapQuestion[] DemoQuestionList = null;
            
        }

        public class DemoMapQuestion
        {
            public int NumResponses = 0;
            public string QuestionCode = "";
            public string ValidResponses = "";

        }


        public class DataColumns
        {
             public string ColumnHeader = "";
             public string ColumnMap = "";
            public string FieldOption = "";

        }
        
        public void ParseTemplateFile()
        {
            try
            {
                TextFieldParser parser = new TextFieldParser(this.TemplateFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                int lineNumber = 0;
                int numSongs = 0;

                int tempCounter = 0;
                int songCounter = 0;
                bool readingSongs = false;
                int questionLineNumber = 0;
                int numQuestions = 0;
                int questionCounter = 0;               
                int customQuestions = 0;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        #region
                        case 1:  //version
                        case 2: //blank
                            break;
                        case 3: //numsongs
                            #region
                            numSongs = CMM.Functions.cmm_cint(fields[0]);
                            this.songData = new SongData[numSongs];
                            break;
                        #endregion
                        case 4: //song header
                            #region
                            this.songHeader = new SongHeader[fields.Length];
                            tempCounter = 0;
                            foreach (string field in fields)
                            {
                                this.songHeader[tempCounter] = new SongHeader();
                                this.songHeader[tempCounter].FieldName = field;
                                tempCounter++;
                            }
                            readingSongs = true;
                            break;
                        #endregion
                        default:
                            #region
                            //now we are in the guts of the data
                            if ((songCounter < numSongs) & (readingSongs))
                            {
                                this.songData[songCounter] = new SongData();
                                this.songData[songCounter].Data = new SongHeader[this.songHeader.Length];
                                tempCounter = 0;
                                foreach (string field in fields)
                                {
                                    this.songData[songCounter].Data[tempCounter] = new SongHeader();
                                    this.songData[songCounter].Data[tempCounter].FieldName = field;
                                    tempCounter++;
                                }
                                songCounter++;
                            }
                            else
                            {
                                readingSongs = false;
                                                               
                                //check if this is the beginning of custom fields (Cornerstono).  Generally 5 rows of 
                                if (lineNumber == (numSongs + 5))
                                {
                                    #region                                    

                                    //# of demos - legacy
                                    customQuestions = CMM.Functions.cmm_cint(fields[0]);
                                    for (int customCounter = 1; customCounter <= customQuestions; customCounter++)
                                    {
                                        lineNumber++;
                                        fields = parser.ReadFields();
                                    }

                                    //numer of stations
                                    lineNumber++;
                                    fields = parser.ReadFields();
                                    customQuestions = CMM.Functions.cmm_cint(fields[0]);
                                    for (int customCounter = 1; customCounter <= customQuestions; customCounter++)
                                    {
                                        lineNumber++;
                                        fields = parser.ReadFields();
                                    }

                                    //numer of categorires
                                    lineNumber++;
                                    fields = parser.ReadFields();
                                    customQuestions = CMM.Functions.cmm_cint(fields[0]);
                                    for (int customCounter = 1; customCounter <= customQuestions; customCounter++)
                                    {
                                        lineNumber++;
                                        fields = parser.ReadFields();
                                    }

                                    //numer of geos
                                    lineNumber++;
                                    fields = parser.ReadFields();
                                    customQuestions = CMM.Functions.cmm_cint(fields[0]);
                                    for (int customCounter = 1; customCounter <= customQuestions; customCounter++)
                                    {
                                        lineNumber++;
                                        fields = parser.ReadFields();
                                    }

                                    //numer of ethnicities
                                    lineNumber++;
                                    fields = parser.ReadFields();
                                    customQuestions = CMM.Functions.cmm_cint(fields[0]);
                                    for (int customCounter = 1; customCounter <= customQuestions; customCounter++)
                                    {
                                        lineNumber++;
                                        fields = parser.ReadFields();
                                    }
                                    #endregion

                                }                                
                                else
                                {

                                    if (questionLineNumber == 0)
                                    {
                                        numQuestions = CMM.Functions.cmm_cint(fields[0]);
                                        this.questions = new Question[numQuestions];
                                    }
                                    else
                                    {
                                        if (questionCounter < numQuestions)
                                        {
                                            if (this.questions[questionCounter] == null)
                                            {
                                                //this initias the quesitons
                                                this.questions[questionCounter] = new Question();
                                                this.questions[questionCounter].QuestionText = fields[0];
                                                this.questions[questionCounter].ProcessingStage = "QuestionText";
                                            }
                                            else
                                            {
                                                switch (this.questions[questionCounter].ProcessingStage)
                                                {
                                                    case "QuestionText":
                                                        this.questions[questionCounter].NumResponses = CMM.Functions.cmm_cint(fields[0]);
                                                        this.questions[questionCounter].ProcessingStage = "ResponseCount";
                                                        this.questions[questionCounter].Response = new ResponseList[this.questions[questionCounter].NumResponses];
                                                        this.questions[questionCounter].CurrentResponseCounter = 0;
                                                        this.questions[questionCounter].QuestionCode = "XQ" + (questionCounter + 1);
                                                        break;
                                                    case "ResponseCount":
                                                        //now read in responses 
                                                        this.questions[questionCounter].Response[this.questions[questionCounter].CurrentResponseCounter] = new ResponseList();
                                                        this.questions[questionCounter].Response[this.questions[questionCounter].CurrentResponseCounter].ResponseOption = fields[0];
                                                        this.questions[questionCounter].Response[this.questions[questionCounter].CurrentResponseCounter].ResponseText = fields[1];
                                                        this.questions[questionCounter].CurrentResponseCounter++;

                                                        if (this.questions[questionCounter].CurrentResponseCounter == this.questions[questionCounter].NumResponses)
                                                        {
                                                            this.questions[questionCounter].ProcessingStage = "Finished";
                                                            questionCounter++;
                                                        }
                                                        break;
                                                }
                                            }
                                        }


                                    }

                                    questionLineNumber++;

                                }
                            }
                            break;
                            #endregion
                            #endregion
                    }

                }

                parser.Close();
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem parsing the file: " +  this.TemplateFile + "; Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");
        }
        public void ParseDataMapFile()
        {
            
            try
            {
                TextFieldParser parser = new TextFieldParser(this.DataMapFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                int lineNumber = 0;
                int questionCounter = 0;

                //we want to find out how many lines there are
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                }
                parser.Close();

                //now build
                this.dataMap = new DataMap[lineNumber - 3];
                parser = new TextFieldParser(this.DataMapFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                lineNumber = 0;

                bool hispanicFound = false;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                        case 2:
                        case 3:
                            //ignore
                            break;
                        default:
                            string columnName = fields[1];

                            if (columnName == "HISPANIC")
                            {
                                if (hispanicFound)
                                {
                                    columnName = "NON-HISPANIC";
                                }
                                hispanicFound = true;
                            }
                            this.dataMap[questionCounter] = new DataMap();
                            this.dataMap[questionCounter].Question = fields[0];
                            this.dataMap[questionCounter].ColumnName = columnName;
                            questionCounter++;
                            break;
                    }
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem parsing the data map file: " + this.DataMapFile + "; Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");
        }

        public void ParseINIFile()
        {

            Test.TestBreakouts[] testBreakoutList = Test.TestBreakouts.GetTestBreakouts(this.ProjectID);
            for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
            {
                Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                testBreakout.Breakout = new Breakout(testBreakout.BreakoutID);
            }


            try
            {
                TextFieldParser parser = new TextFieldParser(this.INIFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                int lineNumber = 0;
                int numDemos = 0;
                
                //we want to find out where the demos start
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();                    

                    if (Functions.FindStringLocation(fields[0], "DemoID") == 0)
                    {
                        numDemos++;
                    }
                }
                parser.Close();


                //now build
                this.demoMap = new DemoMap[numDemos];
                parser = new TextFieldParser(this.INIFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                lineNumber = 0;

                int demoCounter = -1;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;

                    string[] fields = parser.ReadFields();
                    string fieldName = fields[0];
                    string fieldValue = "";
                    if (fields.Length > 1)
                    {
                        fieldValue = fields[1];
                    }

                    int demoID = 0;
                    //if we are at a new demo
                    if (Functions.FindStringLocation(fieldName, "DemoID") == 0)
                    {
                        demoID = Functions.cmm_cint(Functions.cmm_replace(fieldName, "DemoID", ""));

                        demoCounter++;
                        this.demoMap[demoCounter] = new DemoMap();
                        this.demoMap[demoCounter].DemoNumber = demoCounter + 1;

                        //find the DemoName
                        string findField = "DemoName" + demoID;

                        string demoName = FindRowData(this.INIFile, findField);
                        demoName = Functions.cmm_replace(demoName, "*", "");
                        int breakoutID = 0;
                        for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                        {
                            Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                            if (Functions.LowerCase(testBreakout.Breakout.BreakoutName) == Functions.LowerCase(demoName))
                            {
                                breakoutID = testBreakout.Breakout.BreakoutID;
                                break;
                            }

                            if (Functions.LowerCase(testBreakout.Breakout.AnalystBreakoutName) == Functions.LowerCase(demoName))
                            {
                                breakoutID = testBreakout.Breakout.BreakoutID;
                                break;
                            }
                        }

                        this.demoMap[demoCounter].DemoName = fieldValue;
                        this.demoMap[demoCounter].BreakoutID = breakoutID;

                        if (breakoutID == 0)
                        {                            
                            Console.WriteLine("dionx");
                        }

                        string evalCriteriaFieldName = "EvalCriteria" + demoID;
                        string evalCriteriaFieldValue = FindRowData(this.INIFile, evalCriteriaFieldName);
                        this.demoMap[demoCounter].EvalCriteria = evalCriteriaFieldValue;

                        string numberQuestionsFieldName = "Number of Questions" + demoID;
                        int numberOfQuestionsFieldValue = Functions.cmm_cint(FindRowData(this.INIFile, numberQuestionsFieldName));
                        this.demoMap[demoCounter].NumQuestions = numberOfQuestionsFieldValue;
                        this.demoMap[demoCounter].DemoQuestionList = new DemoMapQuestion[numberOfQuestionsFieldValue];

                        string demoIDFull = Functions.cmm_leadingZeros(demoID.ToString(), 3);

                        int questionIndex = 0;
                        for (int questionCounter1 = 0; questionCounter1 < this.demoMap[demoCounter].DemoQuestionList.Length; questionCounter1++)
                        {
                            questionIndex++;
                            string sQuestionCounter = Functions.cmm_leadingZeros(questionIndex, 3);

                            string numberResponsesFieldName = "Number of Responses" + demoIDFull + sQuestionCounter;
                            int numberResponsesFieldValue = Functions.cmm_cint(FindRowData(this.INIFile, numberResponsesFieldName));
                            this.demoMap[demoCounter].DemoQuestionList[questionCounter1] = new DemoMapQuestion();
                            this.demoMap[demoCounter].DemoQuestionList[questionCounter1].NumResponses = numberResponsesFieldValue;


                            string questionCodeFieldName = "Question Code" + demoIDFull + sQuestionCounter;
                            string questionCodeFieldValue = FindRowData(this.INIFile, questionCodeFieldName);
                            this.demoMap[demoCounter].DemoQuestionList[questionCounter1].QuestionCode = questionCodeFieldValue;

                            for (int validResponseCounter = 1; validResponseCounter <= numberResponsesFieldValue; validResponseCounter++)
                            {
                                string sResponseCounter = Functions.cmm_leadingZeros(validResponseCounter, 3);
                                string validResponseFieldName = "Valid Responses" + demoIDFull + sQuestionCounter + sResponseCounter;
                                string validResponseFieldValue = FindRowData(this.INIFile, validResponseFieldName);

                                string validResponses = this.demoMap[demoCounter].DemoQuestionList[questionCounter1].ValidResponses;
                                if (!string.IsNullOrEmpty(validResponses))
                                {
                                    validResponses += ",";
                                }
                                validResponses += validResponseFieldValue;
                                this.demoMap[demoCounter].DemoQuestionList[questionCounter1].ValidResponses = validResponses;

                            }
                        }

                    }
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem parsing the data map file: " + this.INIFile + "; Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");
        }

        public static void ParseINIFile(int projectID, string filePath)
        {
            //This is a test
            RawDataImport rawDataImport = new RawDataImport();

            Test.TestBreakouts[] testBreakoutList = Test.TestBreakouts.GetTestBreakouts(projectID);
            for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
            {
                Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                testBreakout.Breakout = new Breakout(testBreakout.BreakoutID);
            }

            try
            {
                TextFieldParser parser = new TextFieldParser(filePath);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                int lineNumber = 0;

                int demoLineStart = 0;
                int numDemos = 0;
                //we want to find out where the demos start
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();

                    if (fields[0] == "DemoID1")
                    {
                        demoLineStart = lineNumber;
                    }

                    if (Functions.FindStringLocation(fields[0], "DemoID") == 0)
                    {
                        numDemos++;
                    }
                }
                parser.Close();


                //now build
                rawDataImport.demoMap = new DemoMap[numDemos];
                parser = new TextFieldParser(filePath);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters("=");
                lineNumber = 0;

                int demoCounter = -1;
                int questionCounter = -1;
                int responseCounter = -1;
                bool foundDemo = false;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;

             
                    string[] fields = parser.ReadFields();
                    string fieldName = fields[0];
                    string fieldValue = "";

                    if (fields.Length > 1)
                    {
                        fieldValue = fields[1];
                    }

                    int demoID = 0;
                    //if we are at a new demo
                    if (Functions.FindStringLocation(fieldName, "DemoID") == 0)
                    {
                        demoID = Functions.cmm_cint(Functions.cmm_replace(fieldName, "DemoID", ""));

                        demoCounter++;
                        rawDataImport.demoMap[demoCounter] = new DemoMap();
                        rawDataImport.demoMap[demoCounter].DemoNumber = demoCounter + 1;
                        foundDemo = true;

                        //find the DemoName
                        string findField = "DemoName" + demoID;
                        string demoName = FindRowData(filePath, findField);
                        demoName = Functions.cmm_replace(demoName, "*", "");
                        int breakoutID = 0;
                        for (int breakoutCounter = 0; breakoutCounter < testBreakoutList.Length; breakoutCounter++)
                        {
                            Test.TestBreakouts testBreakout = testBreakoutList[breakoutCounter];
                            if (Functions.LowerCase(testBreakout.Breakout.BreakoutName) == Functions.LowerCase(demoName))
                            {
                                breakoutID = testBreakout.Breakout.BreakoutID;
                                break;
                            }
                        }

                        rawDataImport.demoMap[demoCounter].DemoName = fieldValue;
                        rawDataImport.demoMap[demoCounter].BreakoutID = breakoutID;

                        string evalCriteriaFieldName = "EvalCriteria" + demoID;
                        string evalCriteriaFieldValue = FindRowData(filePath, evalCriteriaFieldName);
                        rawDataImport.demoMap[demoCounter].EvalCriteria = evalCriteriaFieldValue;

                        string numberQuestionsFieldName = "Number of Questions" + demoID;
                        int numberOfQuestionsFieldValue = Functions.cmm_cint(FindRowData(filePath, numberQuestionsFieldName));
                        rawDataImport.demoMap[demoCounter].NumQuestions = numberOfQuestionsFieldValue;
                        rawDataImport.demoMap[demoCounter].DemoQuestionList = new DemoMapQuestion[numberOfQuestionsFieldValue];

                        string demoIDFull = Functions.cmm_leadingZeros(demoID.ToString(), 3);

                        int questionIndex = 0;
                        for (int questionCounter1 =0; questionCounter1 < rawDataImport.demoMap[demoCounter].DemoQuestionList.Length; questionCounter1++)
                        {
                            questionIndex++;
                            string sQuestionCounter = Functions.cmm_leadingZeros(questionIndex, 3);

                            string numberResponsesFieldName = "Number of Responses" + demoIDFull + sQuestionCounter;
                            int numberResponsesFieldValue = Functions.cmm_cint(FindRowData(filePath, numberResponsesFieldName));
                            rawDataImport.demoMap[demoCounter].DemoQuestionList[questionCounter1] = new DemoMapQuestion();
                            rawDataImport.demoMap[demoCounter].DemoQuestionList[questionCounter1].NumResponses = numberResponsesFieldValue;


                            string questionCodeFieldName = "Question Code" + demoIDFull + sQuestionCounter;
                            string questionCodeFieldValue = FindRowData(filePath, questionCodeFieldName);
                            rawDataImport.demoMap[demoCounter].DemoQuestionList[questionCounter1].QuestionCode = questionCodeFieldValue;

                            for (int validResponseCounter = 1; validResponseCounter <= numberResponsesFieldValue; validResponseCounter++)
                            {
                                string sResponseCounter = Functions.cmm_leadingZeros(validResponseCounter, 3);
                                string validResponseFieldName = "Valid Responses" + demoIDFull + sQuestionCounter + sResponseCounter;
                                string validResponseFieldValue = FindRowData(filePath, validResponseFieldName);

                                string validResponses = rawDataImport.demoMap[demoCounter].DemoQuestionList[questionCounter1].ValidResponses;
                                if (!string.IsNullOrEmpty(validResponses))
                                {
                                    validResponses += ",";
                                }
                                validResponses += validResponseFieldValue;
                                rawDataImport.demoMap[demoCounter].DemoQuestionList[questionCounter1].ValidResponses = validResponses;

                            }
                        }

                    }                   
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                rawDataImport.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem parsing the data map file: " + rawDataImport.DataMapFile + "; Error: " + ex.Message);
                return;
            }
            rawDataImport.ProcessingMessage = CMM.JSON.jsonWrite(true, "");
        }
        public static string FindRowData(string filePath, string fieldName)
        {
            string fieldData = "";


            TextFieldParser parser  = new TextFieldParser(filePath);
            parser.TextFieldType = FieldType.Delimited;
            parser.HasFieldsEnclosedInQuotes = true;
            parser.SetDelimiters("=");
           int  lineNumber = 0;

            while (!parser.EndOfData)
            {
                //Processing row
                lineNumber++;

                string[] fields = parser.ReadFields();
                string fileFieldName = fields[0];

                if (fileFieldName == fieldName)
                {
                    if (fields.Length > 1)
                    {
                        fieldData = fields[1];
                        break;
                    }
                }               
            }
            parser.Close();
            return fieldData;

        }
        public void ResetSurveyData(Project project)
        {
            try
            {
                Project surveyProject = new Project(project.ProjectID, "all");

                for (int counter = 0; counter < surveyProject.SurveyQuestions.Length; counter++)
                {
                    #region
                    SurveyQuestion surveyQuestion = surveyProject.SurveyQuestions[counter];
                    surveyQuestion.Remove(surveyProject.ProjectID);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem removing survey questions.  Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");
        }
        public void ResetUserSurveyData(Project project, int surveyPanelID)
        {
            try
            {
                project.LoadUserSurveyRecords();

                for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                {
                    #region
                    UserSurvey userSurvey = project.UserSurvey[counter];
                    if (userSurvey.SurveyPanelID == surveyPanelID)
                    {
                        #region
                        if (this.RemoveUseSurveyData)
                        {
                            userSurvey.RemoveAllData();
                        }

                        if (this.RemoveUserSurveyRecords)
                        {
                            userSurvey.Remove();
                        }
                        #endregion
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem removing survey data.  Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");

        }
        public void CreateSurvey(Project project, int surveyPanelID)
        {
            int coreSurveyQuestionID = 0;
            string artistGlobalSetting = GlobalSettings.GetValue(40);

            string[] artistTags = Functions.Split(artistGlobalSetting);

            try
            {

                project.Update("Language", Globals.LANGUAGE_ENGLISH);
                SurveyQuestion surveyQuestionRace = null;


                if (surveyPanelID == CMM.Globals.SURVEYPANEL_SAMMA)
                {
                    surveyQuestionRace = new SurveyQuestion();
                    surveyQuestionRace.Add(project.ProjectID);
                    surveyQuestionRace.Update("QuestionOrder", this.questions.Length + 4);
                    surveyQuestionRace.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_RESPONSELIST);
                    surveyQuestionRace.Update("EnglishText", "Race");
                    surveyQuestionRace.Update("StoreQuestion", "RACE");
                   
                    CMM.ResponseList newResponse1 = new CMM.ResponseList();
                    
                    newResponse1.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse1.EnglishOptionText = "White";
                    newResponse1.OptionValue = "1";                  
                    newResponse1.Add();
                    CMM.ResponseList newResponse2 = new CMM.ResponseList();
                    newResponse2.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse2.EnglishOptionText = "Black";
                    newResponse2.OptionValue = "2";
                    newResponse2.Add();
                    CMM.ResponseList newResponse3 = new CMM.ResponseList();
                    newResponse3.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse3.EnglishOptionText = "Hispanic";
                    newResponse3.OptionValue = "3";
                    newResponse3.Add();
                    CMM.ResponseList newResponse4 = new CMM.ResponseList();
                    newResponse4.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse4.EnglishOptionText = "Asian";
                    newResponse4.OptionValue = "4";
                    newResponse4.Add();
                    CMM.ResponseList newResponse5 = new CMM.ResponseList();
                    newResponse5.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse5.EnglishOptionText = "Other";
                    newResponse5.OptionValue = "5";
                    newResponse5.Add();
                    CMM.ResponseList newResponse6 = new CMM.ResponseList();
                    newResponse6.SurveyQuestionID = surveyQuestionRace.SurveyQuestionID;
                    newResponse6.EnglishOptionText = "Prefer Not To Say";
                    newResponse6.OptionValue = "6";
                    newResponse6.Add();
                }
           

                for (int counter = 0; counter < this.questions.Length; counter++)
                {
                    #region
                    Question question = this.questions[counter];
                    string storeQuestion = "";
                   
                    SurveyQuestion surveyQuestion = new SurveyQuestion();
                    surveyQuestion.Add(project.ProjectID);
                    surveyQuestion.Update("QuestionOrder", counter + 1);
                    question.SurveyQuestionID = surveyQuestion.SurveyQuestionID;

                    question.QuestionText = Functions.cmm_replace(question.QuestionText, "RATE ARTIST: ", "");
                    question.QuestionText = Functions.cmm_cstr(question.QuestionText);
                    surveyQuestion.Update("EnglishText", question.QuestionText);
                    switch (Functions.LowerCase(this.dataMap[counter].ColumnName))
                    {
                        #region
                        case "ethnicity":
                            storeQuestion = "RACE";
                            break;
                        case "gender":
                                storeQuestion = "SEX";
                            break;
                        case "p1":
                        case "core":
                            // storeQuestion = "CORE";
                            storeQuestion = "CORE";

                            coreSurveyQuestionID = surveyQuestion.SurveyQuestionID;
                            break;
                        case "county":                            
                            surveyQuestion.Update("StoreQuestionDataMap", "County");
                            break;
                        default:
                            storeQuestion = this.dataMap[counter].ColumnName;
                           

                            //check to see if it's an artist questions
                            for (int artistCounter = 0; artistCounter < artistTags.Length; artistCounter++)
                            {
                                string artistTag = artistTags[artistCounter];

                                if (Functions.FindStringLocation(Functions.UpperCase(storeQuestion), Functions.UpperCase(artistTag)) > 0)
                                {
                                    surveyQuestion.Update("DataProcessingField", "Artist");
                                    //storeQuestion = Functions.cmm_replace(storeQuestion, artistTag, "");
                                    break;
                                }
                            }

                            break;
                            #endregion
                    }

                    surveyQuestion.Update("StoreQuestion", CMM.Functions.UpperCase(storeQuestion));
                    switch (Functions.LowerCase(storeQuestion))
                    {
                        #region
                        case "age":
                            surveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_VERBATIM_TEXT);
                            break;
                        default:                          
                            surveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_RESPONSELIST);
                            for (int responseCounter = 0; responseCounter < question.Response.Length; responseCounter++)
                            {
                                #region
                                ResponseList response = question.Response[responseCounter];
                                CMM.ResponseList newResponse = new CMM.ResponseList();
                                int stationID = 0;

                                newResponse.SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                                newResponse.EnglishOptionText = response.ResponseText;
                                newResponse.OptionValue = response.ResponseOption;

                                if (storeQuestion == "CORE")
                                {
                                    CMM.Station cmmStation = Station.FindStationExact_V2(response.ResponseText);
                                    stationID = cmmStation.StationID;
                                }

                                newResponse.StationID = stationID;
                                newResponse.Add();
                                #endregion
                            }
                            break;
                            #endregion
                    }
                    #endregion
                }

               
                SurveyQuestion surveyQuestionCume= new SurveyQuestion();
                surveyQuestionCume.Add(project.ProjectID);
                surveyQuestionCume.Update("QuestionOrder", this.questions.Length + 2);
                surveyQuestionCume.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_RESPONSELIST);
                surveyQuestionCume.Update("EnglishText", "Combined Cume");
                surveyQuestionCume.Update("StoreQuestion", "CUME");

                //create the SongData Storage Question
                SurveyQuestion surveyQuestionSongData = new SurveyQuestion();
                surveyQuestionSongData.Add(project.ProjectID);
                surveyQuestionSongData.Update("QuestionOrder", this.questions.Length + 2);
                surveyQuestionSongData.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_VERBATIM_TEXT);
                surveyQuestionSongData.Update("EnglishText", "ALL SONG DATA");
                surveyQuestionSongData.Update("StoreQuestion", "ALL_SONG_DATA");

                //create the Familiar Song Storage Question
                SurveyQuestion surveyFamiliarSongData = new SurveyQuestion();
                surveyFamiliarSongData.Add(project.ProjectID);
                surveyFamiliarSongData.Update("QuestionOrder", this.questions.Length + 3);
                surveyFamiliarSongData.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_VERBATIM_TEXT);
                surveyFamiliarSongData.Update("EnglishText", "ALL FAMILIAR DATA");
                surveyFamiliarSongData.Update("StoreQuestion", "ALL_FAMILIAR_DATA");

                //re-order the questions
                CMM.SurveyQuestion.ReOrder(project.ProjectID);

                //if we get to this point reload all the questions
                project.LoadQuestions();
                int questionOrder = project.SurveyQuestions.Length;

                //now use the Demo Map to create questions
                for (int counter = 0; counter < this.demoMap.Length; counter++)
                {
                    DemoMap demoMap = this.demoMap[counter];

                    questionOrder++;

                    SurveyQuestion breakoutSurveyQuestion = new SurveyQuestion();
                    breakoutSurveyQuestion.Add(project.ProjectID);
                    breakoutSurveyQuestion.Update("QuestionOrder", questionOrder);
                    breakoutSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_BREAKOUT);
                    breakoutSurveyQuestion.Update("EnglishText", "Breakout");
                    breakoutSurveyQuestion.Update("StoreQuestion", "BO_" + Functions.UpperCase(demoMap.DemoName));
                    breakoutSurveyQuestion.Update("BreakoutID", demoMap.BreakoutID);

                    CMM.ResponseList newResponse1 = new CMM.ResponseList();
                    newResponse1.SurveyQuestionID = breakoutSurveyQuestion.SurveyQuestionID;
                    newResponse1.EnglishOptionText = "Yes";
                    newResponse1.OptionValue = "1";
                    newResponse1.Add();

                    CMM.ResponseList newResponse2 = new CMM.ResponseList();
                    newResponse2.SurveyQuestionID = breakoutSurveyQuestion.SurveyQuestionID;
                    newResponse2.EnglishOptionText = "No";
                    newResponse2.OptionValue = "0";
                    newResponse2.Add();

                    //add a new filter
                    CMM.Filters newFilter = new CMM.Filters();

                    //now add the filters
                    for (int demoQuestionCounter = 0; demoQuestionCounter < demoMap.DemoQuestionList.Length; demoQuestionCounter++) 
                    {
                        DemoMapQuestion demoMapQuestion = demoMap.DemoQuestionList[demoQuestionCounter];
                        int surveyQuestionID = 0;

                        if (demoMap.EvalCriteria == "-1")
                        {
                            newFilter = new CMM.Filters(); 
                            newFilter.SurveyQuestionID = breakoutSurveyQuestion.SurveyQuestionID;
                            newFilter.AddV2();
                        }
                        else
                        {
                            if (newFilter.SurveyOptionID == 0)
                            {
                                newFilter = new CMM.Filters();
                                newFilter.SurveyQuestionID = breakoutSurveyQuestion.SurveyQuestionID;
                                newFilter.AddV2();
                            }
                        }
                        //find the question
                        for (int codeCounter = 0; codeCounter < this.questions.Length; codeCounter++)
                        {
                            Question question = this.questions[codeCounter];

                            if (question.QuestionCode == demoMapQuestion.QuestionCode)
                            {
                                surveyQuestionID = question.SurveyQuestionID;
                                break;
                            }
                        }


                        if (surveyQuestionID > 0)
                        {


                            CMM.FilterOptions newOptionParam = new CMM.FilterOptions();
                            newOptionParam.SurveyOptionID = newFilter.SurveyOptionID;
                            newOptionParam.OptionSurveyQuestionID = surveyQuestionID;
                            newOptionParam.OptionSurveyQuotaID = 0;
                            newOptionParam.OptionValues = demoMapQuestion.ValidResponses;
                            newOptionParam.OptionOperator = "=";
                            newOptionParam.Add();
                        }
                    }

                }

                //re-order the questions
                CMM.SurveyQuestion.ReOrder(project.ProjectID);

                string notes = project.Notes;
                if (!string.IsNullOrEmpty(notes))
                {
                    notes += System.Environment.NewLine;
                }

                notes += "This survey and data was created via the Raw Data Process on " + DateTime.Now + " by " + Functions.CurrentUser();
                project.Update("Notes", notes);
                project.Close();

                project.LoadAll();
                SurveyQuestion surveyQuestionCheckCore = project.GetSurveyQuestion("CORE");
                for (int counter = 0; counter< surveyQuestionCheckCore.ResponseList.Length; counter++)
                {
                    CMM.ResponseList response = surveyQuestionCheckCore.ResponseList[counter];
                    if (response.StationID == 0)
                    {
                        this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There are stations that aren't tagged properly");
                        return;
                    }
                }              
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem creating Survey Builder Setup.  Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");


        }    
        
        public static void ProcessBreakoutRawData(int projectID)
        {
            CMM.Project project = new CMM.Project(projectID);
            project.LoadAll();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            UserSurvey[] userSurveyList = project.UserSurvey;

            SurveyQuestion[] surveyQuestionList = project.SurveyQuestions;
            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_BREAKOUT);

            for (int userSurveyCounter = 0;  userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
            {
                CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                for (int surveyQuestionCounter = 0; surveyQuestionCounter < surveyQuestionList.Length; surveyQuestionCounter++)
                {
                    CMM.SurveyQuestion surveyQuestion = surveyQuestionList[surveyQuestionCounter];

                    string userAnswer = "0";
                    
                    bool validAnswer = ResearchFM.ValidateOptions(userSurvey, project, surveyQuestion.SurveyQuestionID, 0, 0, 0, 0);
                    if (validAnswer)
                    {
                        userAnswer = "1";
                    }
                    userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, userAnswer, "", 1);

                }
            }
        }

        public static string ProcessSongDataBreakoutRawData(int surveyQuestionID)
        {
            //used in the survey builder on the intranet

            SurveyQuestion mainSurveyQuestion = new SurveyQuestion(surveyQuestionID);
            int projectID = mainSurveyQuestion.ProjectID;
            CMM.Project project = new CMM.Project(projectID);
            project.LoadAll();
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            UserSurvey[] userSurveyList = project.UserSurvey;

            SurveyQuestion surveyQuestionSongData = project.GetSurveyQuestion("ALL_SONG_DATA");
            SurveyQuestion surveyQuestionFamiliarData = project.GetSurveyQuestion("ALL_FAMILIAR_DATA");
            SurveyQuestion surveyQuestionBreakout = project.GetSurveyQuestion(surveyQuestionID);

            for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
            {
                CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                userSurvey.ValidRecord = false;

                bool validAnswer = ResearchFM.ValidateOptions(userSurvey, project, surveyQuestionBreakout.SurveyQuestionID, 0, 0, 0, 0);
                userSurvey.ValidRecord = validAnswer;
            }

            //only get the User Survey Records that are valid
            userSurveyList = Array.FindAll(userSurveyList, x => x.ValidRecord);


            //see if we can find the breakout
            //add the breakout for the project
            Project.BreakoutAdd(projectID, surveyQuestionBreakout.BreakoutID);

            TestData testData = new TestData(projectID);

            int testBreakoutID = 0;
            for (int breakoutCounter = 0; breakoutCounter < testData.testBreakouts.Length; breakoutCounter++)
            {
                Test.TestBreakouts testBreakouts = testData.testBreakouts[breakoutCounter];
                if (testBreakouts.BreakoutID == surveyQuestionBreakout.BreakoutID)
                {
                    testBreakoutID = testBreakouts.TestBreakoutID;
                    break;
                }
            }
            Test.TestBreakouts testBreakout = new TestBreakouts(testBreakoutID);
            testBreakout.Update("Actual", userSurveyList.Length);



            int numTestSongs = testData.testSongs.Length; 
            for (int songCounter = 0; songCounter < testData.testSongs.Length; songCounter++)
            {
                CMM.Test.TestSongs testSong = testData.testSongs[songCounter];
                int totalUNF = 0;   //Score 1
                int totalNEG = 0;   //Score 2
                int totalDDL = 0;   //Score 3
                int totalNOP = 0;   //Score 4
                int totalLIK = 0;   //Score 5;
                int totalFAV = 0;   //score 6

                int totalRecords = 0;
                for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];

                    //get the song data for the user
                    string songData = userSurvey.GetData(surveyQuestionSongData.SurveyQuestionID);

                    if (songData.Length < numTestSongs)
                    {
                        //problem
                    }

                    try
                    {
                        string songValue = Functions.cmm_cstr(songData[songCounter]);

                        switch (songValue)
                        {
                            case "1":
                                totalRecords++;
                                totalUNF++;
                                break;
                            case "2":
                                totalRecords++;
                                totalNEG++;
                                break;
                            case "3":
                                totalDDL++;
                                totalRecords++;
                                break;
                            case "4":
                                totalNOP++;
                                totalRecords++;
                                break;
                            case "5":
                                totalLIK++;
                                totalRecords++;
                                break;
                            case "6":
                                totalFAV++;
                                totalRecords++;
                                break;                            
                        }

                    }
                   finally
                    { }

                }

                //now that we are done let's compute

                double computedValue = 0;

                computedValue = Functions.cmm_divide(totalUNF, totalRecords);
                computedValue = computedValue * 100;
                int finalValueUNF = Functions.cmm_cint(computedValue);

                computedValue = Functions.cmm_divide(totalNEG, totalRecords);
                computedValue = computedValue * 100;
                int finalValueNEG = Functions.cmm_cint(computedValue);

                computedValue = Functions.cmm_divide(totalDDL, totalRecords);
                computedValue = computedValue * 100;
                int finalValueDDL = Functions.cmm_cint(computedValue);

                computedValue = Functions.cmm_divide(totalNOP, totalRecords);
                computedValue = computedValue * 100;
                int finalValueNOP = Functions.cmm_cint(computedValue);

                computedValue = Functions.cmm_divide(totalLIK, totalRecords);
                computedValue = computedValue * 100;
                int finalValueLIK = Functions.cmm_cint(computedValue);

                computedValue = Functions.cmm_divide(totalFAV, totalRecords);
                computedValue = computedValue * 100;
                int finalValueFAV = Functions.cmm_cint(computedValue);

                computedValue = (.5 * totalNOP) + totalLIK + (1.5 * totalFAV);
                computedValue = Functions.cmm_divide(computedValue, totalRecords);
                computedValue = computedValue * 100;
                int finalValuePOP = Functions.cmm_cint(computedValue);

                computedValue = (.5 * totalNOP) + totalLIK + (1.5 * totalFAV);
                computedValue = Functions.cmm_divide(computedValue, (totalRecords - totalUNF));
                computedValue = computedValue * 100;
                int finalValuePTL = Functions.cmm_cint(computedValue);

                CMM.Test.TestScores.AddScores(projectID, surveyQuestionBreakout.BreakoutID, testSong.TestSongID, finalValueUNF, finalValueNEG, finalValueDDL, finalValueNOP, finalValueLIK, finalValueFAV, finalValuePOP, finalValuePTL, 0);
                
            }


            //when all all is done quintile color it
            //Get the test and the quintile setup
            CMM.Quintile.QuintileSetup quintileSetup = new CMM.Quintile.QuintileSetup(project.QuintileSetupID);
            BreakoutScaleName[] breakoutScaleNameList = BreakoutScaleName.List();
            CMM.Quintile.QuintileSetup.ProcessTestBreakout(quintileSetup, testBreakoutID, breakoutScaleNameList);

            return CMM.JSON.jsonWrite(true, "Done");

        }

        public static void ProcessSongFamiliarRawData(int projectID)
        {
            CMM.RawDataImport.Fit[] fitList = new Fit[0];
            CMM.Breakout[] breakoutList = CMM.Breakout.BreakoutsWithFit();

            CMM.Project project = new CMM.Project(projectID);
            project.LoadAll();           

            //get the famiar data question
            SurveyQuestion surveyQuestionFamiliarData = project.GetSurveyQuestion("ALL_FAMILIAR_DATA");

            //if we dont' have a valid, then we are done
            if (surveyQuestionFamiliarData.SurveyQuestionID== 0)
            {
                return;
            }

            //load the rest of the stuff
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            //get better access to User Survey List
            UserSurvey[] userSurveyList = project.UserSurvey;

            //get a list of test songs, then make sure it's in the proper order (1...)
            CMM.Test.TestSongs[] testSongList = CMM.Test.TestSongs.GetTestSongs(projectID);
            CMM.Test.TestBreakouts[] testBreakoutList = CMM.Test.TestBreakouts.GetTestBreakouts(projectID);

            testSongList = testSongList.OrderBy(t => t.TestSongID).ToArray();

            //setup fit

            for (int breakoutCounter = 0; breakoutCounter < breakoutList.Length; breakoutCounter++)
            {
                CMM.Breakout breakout = breakoutList[breakoutCounter];
                int breakoutID = breakout.BreakoutID;

                CMM.Test.TestBreakouts processTestBreakout = CMM.Test.TestBreakouts.FindByBreakoutID(testBreakoutList, breakoutID);
                CMM.SurveyQuestion proecessSurveyQuestion = new SurveyQuestion();
                
                //loop through each song and initialize the fit values
                int totalSongs = testSongList.Length;
                fitList = new Fit[testSongList.Length];

                for (int songCounter = 0; songCounter < testSongList.Length; songCounter++)
                {
                    CMM.Test.TestSongs testSong = testSongList[songCounter];

                    //setup the fit
                    fitList[songCounter] = new Fit();
                    fitList[songCounter].TestSongID = testSong.TestSongID;
                }

                //make sure we have a valid test breaakout
                if (processTestBreakout.TestBreakoutID > 0)
                {             
                    //find the survey question for this breakokut
                    for (int surveyQuestionCounter = 0; surveyQuestionCounter < project.SurveyQuestions.Length; surveyQuestionCounter++)
                    {
                        CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[surveyQuestionCounter];
                        if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_BREAKOUT)
                        {
                            if (surveyQuestion.BreakoutID == breakoutID)
                            {
                                proecessSurveyQuestion = surveyQuestion;
                                break;
                            }
                        }
                    }

                    //only if we found a surcvey qustion
                    if (proecessSurveyQuestion.SurveyQuestionID > 0)
                    {
                        //now loop through each userSurveyRecord and process the fit values
                        int totalUserRecords = 0;
                        for (int userSurveyCounter = 0; userSurveyCounter < userSurveyList.Length; userSurveyCounter++)
                        {
                            CMM.UserSurvey userSurvey = userSurveyList[userSurveyCounter];
                            bool processRecord = true;

                            bool processData = Functions.cmm_cbool(userSurvey.GetData(project, proecessSurveyQuestion.SurveyQuestionID));

                            if (processData)
                            {
                                string familiarData = userSurvey.GetData(project, surveyQuestionFamiliarData.SurveyQuestionID);

                                if (string.IsNullOrEmpty(familiarData))
                                {
                                    processRecord = false;
                                }

                                if (processRecord)
                                {
                                    if (familiarData.Length != totalSongs)
                                    {
                                        processRecord = false;
                                    }
                                }

                                //if we are good to go
                                if (processRecord)
                                {
                                    totalUserRecords++;

                                    for (int dataCounter = 0; dataCounter < familiarData.Length; dataCounter++)
                                    {
                                        //get the value
                                        int familiarDataValue = CMM.Functions.cmm_cint(familiarData[dataCounter]);
                                        CMM.RawDataImport.Fit fitRecord = fitList[dataCounter];

                                        switch (familiarDataValue)
                                        {
                                            case 1:
                                                fitRecord.Fit1Counter++;
                                                fitRecord.ValidRecord = true;
                                                break;
                                            case 2:
                                                fitRecord.Fit2Counter++;
                                                fitRecord.ValidRecord = true;
                                                break;
                                            case 3:
                                                fitRecord.Fit3Counter++;
                                                fitRecord.ValidRecord = true;
                                                break;
                                            case 4:
                                                fitRecord.Fit4Counter++;
                                                fitRecord.ValidRecord = true;
                                                break;
                                            case 5:
                                                fitRecord.Fit5Counter++;
                                                fitRecord.ValidRecord = true;
                                                break;
                                        }
                                    }
                                }
                            }
                        }

                        //when all done, loop through the fits again and add total users
                        for (int fitCounter = 0; fitCounter < fitList.Length; fitCounter++)
                        {
                            CMM.RawDataImport.Fit fitRecord = fitList[fitCounter];
                            fitRecord.TotalUserRecords = totalUserRecords;
                        }


                        fitList = Array.FindAll(fitList, x => x.ValidRecord == true);

                        if (fitList.Length > 0)

                        {
                            CMM.Breakout[] fitBreakoutList = CMM.Breakout.FitBreakoutsByBreakout(breakoutID);

                            for (int fitBreakoutCounter = 0; fitBreakoutCounter < fitBreakoutList.Length; fitBreakoutCounter++)
                            {
                                CMM.Breakout fitBreakout = fitBreakoutList[fitBreakoutCounter];
                                int fitBreakoutID = fitBreakout.BreakoutID;

                                //add the test breakout
                                Project.BreakoutAdd(project.ProjectID, fitBreakoutID);

                                CMM.Test.TestBreakouts[] newTestBreakoutList = CMM.Test.TestBreakouts.GetTestBreakouts(project.ProjectID);
                                CMM.Test.TestBreakouts newTestBreakout = CMM.Test.TestBreakouts.FindByBreakoutID(newTestBreakoutList, fitBreakoutID);

                                newTestBreakout.Update("Actual", totalUserRecords);

                                for (int songCounter = 0; songCounter < testSongList.Length; songCounter++)
                                {
                                    CMM.Test.TestSongs testSong = testSongList[songCounter];
                                    int fitValue = 0;

                                    switch(fitBreakout.FitScaleTypeID)
                                    {
                                        case Fit.FIT_SCORE_SCALE_1:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit1(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_2:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit2(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_3:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit3(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_4:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit4(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_5:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit5(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_1_AND_2:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit1_AND_2(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_1_AND_2_AND_3:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit1_AND_2_AND_3(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_3_AND_4_AND_5:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit3_AND_4_AND_5(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_4_AND_5:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit4_AND_5(testSong.TestSongID, fitList);
                                            break;
                                        case Fit.FIT_SCORE_SCALE_4_AND_5_NOT_1_NOT_2:
                                            fitValue = CMM.RawDataImport.Fit.Compute_Fit4_AND_5_NOT_1_AND_2(testSong.TestSongID, fitList);
                                            break;
                                    }
                                    CMM.Test.TestScores.AddFitScore(project.ProjectID, fitBreakoutID, testSong.TestSongID, fitValue);
                                }
                            }
                        }

                        
                    }
                }
            }
            return;
        }
        public void ParseDataFile(Project project, int surveyPanelID)
        {
            try
            {
                project = new Project(project.ProjectID, "all");
                TextFieldParser parser = new TextFieldParser(this.RawDataFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                int lineNumber = 0;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                            this.RawDataColumns = fields;
                            break;
                    }
                    break;
                }
                parser.Close();
                parser = new TextFieldParser(this.RawDataFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                lineNumber = 0;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                            break;
                        default:
                            //create new USID
                            string respondentID = fields[0];
                            int userSurveyID = UserSurvey.CreateUserSurveyIDV2(project, surveyPanelID, respondentID, "", "", "","","",false, 0, Globals.MOBILE_OS_RAWDATA,0,0);
                            string cumeData = "";
                            UserSurvey userSurvey = new UserSurvey(userSurveyID);
                            {
                                for (int counter = 1; counter < fields.Length; counter++)
                                {
                                    string userData = fields[counter];
                                    string questionLabel = this.RawDataColumns[counter];
                                    switch (CMM.Functions.UpperCase(CMM.Functions.cmm_left(questionLabel, 4)))
                                    {
                                        case "CUME":
                                            SurveyQuestion surveyQuestionCume = project.GetSurveyQuestion("CUME");
                                            string tempQuestionLabel = CMM.Functions.cmm_replace(CMM.Functions.UpperCase(questionLabel), "CUME", "");
                                            tempQuestionLabel = CMM.Functions.cmm_replace(CMM.Functions.UpperCase(tempQuestionLabel), "R", "");
                                            int cumeNumber = CMM.Functions.cmm_cint(tempQuestionLabel);
                                            if (surveyQuestionCume.SurveyQuestionID > 0)
                                            {
                                                if (userData == "1")
                                                {
                                                    if (!string.IsNullOrEmpty(cumeData))
                                                    {
                                                        cumeData += ",";
                                                    }
                                                    cumeData += cumeNumber.ToString();
                                                }
                                            }
                                            break;
                                               
                                        default:
                                            SurveyQuestion surveyQuestion = project.GetSurveyQuestion(questionLabel);
                                            if (surveyQuestion.SurveyQuestionID == 0)
                                            {
                                                questionLabel = Functions.cmm_replace(questionLabel, " ", "_");
                                                surveyQuestion = project.GetSurveyQuestion(questionLabel);
                                            }
                                            if (surveyQuestion.SurveyQuestionID > 0)
                                            {
                                                userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, userData, "", 0);
                                            }
                                            break;
                                    }
                                }
                            }

                            SurveyQuestion surveyQuestionCumeUpdate = project.GetSurveyQuestion("CUME");
                            userSurvey.WriteData(project, surveyQuestionCumeUpdate.SurveyQuestionID, 0, cumeData, "", 1, "");

                            userSurvey.Update("FinalStatus", "COM");
                            break;
                    }
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem processing the Raw Data File: " + this.RawDataFile + ";  Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");


        }
        public void ParseDataFileSamma(Project project, int surveyPanelID)
        {
            try
            {
                project.LoadAll();

                int respondentID = 0;
                

                TextFieldParser parser = new TextFieldParser(this.RawDataFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                int lineNumber = 0;

                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                            this.RawDataColumns = fields;
                            break;
                    }
                    break;
                }
                parser.Close();


                parser = new TextFieldParser(this.RawDataFile);
                parser.TextFieldType = FieldType.Delimited;
                parser.HasFieldsEnclosedInQuotes = true;
                parser.SetDelimiters(",");
                lineNumber = 0;
                while (!parser.EndOfData)
                {
                    //Processing row
                    lineNumber++;
                    string[] fields = parser.ReadFields();
                    switch (lineNumber)
                    {
                        case 1:
                            break;
                        default:
                            //create new USID
                            //with SAMMA data, the first column isn't respondent number, so we have to create one
                            respondentID++;
                            int userSurveyID = UserSurvey.CreateUserSurveyIDV2(project, surveyPanelID, respondentID.ToString(), "", "", "","","",false, 0, Globals.MOBILE_OS_RAWDATA, 0,0);
                            string cumeData = "";

                            UserSurvey userSurvey = new UserSurvey(userSurveyID);
                            SurveyQuestion surveyQuestionSongData = project.GetSurveyQuestion("ALL_SONG_DATA");
                            SurveyQuestion surveyQuestionFamiliarData = project.GetSurveyQuestion("ALL_FAMILIAR_DATA");
                            
                            string songData = "";
                            string familiarData = "";

                            bool processSongData = true;
                            for (int counter = 0; counter < fields.Length; counter++)
                            {
                                #region
                                string userData = fields[counter];
                                string questionLabel = this.RawDataColumns[counter];



                                questionLabel = Functions.UpperCase(questionLabel);
                                questionLabel = Functions.cmm_replace(questionLabel, " ", "_");
                                SurveyQuestion surveyQuestion = null;


                                int questionType = 0; //0 = regular, 1 = song; 2=familear

                                if (CMM.Functions.UpperCase(CMM.Functions.cmm_left(questionLabel, 4)) == "SONG")
                                {
                                    questionType = 1;
                                }

                                if (CMM.Functions.UpperCase(CMM.Functions.cmm_left(questionLabel, 8)) == "FAMILIAR")
                                {
                                    questionType = 2;
                                }

                                switch (questionType)
                                {
                                    case 1: //song
                                        #region
                                        //want to make sure we aren't doing it twice (so an issue with a raw data file)
                                        string tempQuestionLabel = Functions.UpperCase(questionLabel);
                                        tempQuestionLabel = Functions.cmm_replace(tempQuestionLabel, "SONG", "");
                                        int songNumber = Functions.cmm_cint(tempQuestionLabel);

                                        if ((songNumber == 1) && (!string.IsNullOrEmpty(songData)))
                                        {
                                            processSongData = false;
                                        }
                                        
                                        if (processSongData)
                                        {
                                            if (string.IsNullOrEmpty(userData))
                                            {
                                                userData = "X";
                                            }
                                            songData += userData;

                                        }

                                        break;
                                    #endregion
                                    case 2: //Familiar
                                        #region
                                        if (string.IsNullOrEmpty(userData))
                                        {
                                            userData = "X";
                                        }
                                        int userFamiliarData = Functions.cmm_cint(userData);
                                        userFamiliarData++;

                                        familiarData += userFamiliarData.ToString();
                                        break;
                                    #endregion                                    
                                    default:
                                        surveyQuestion = project.GetSurveyQuestion(questionLabel);

                                        if (surveyQuestion.SurveyQuestionID > 0)
                                        {
                                            userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, userData, "", 0);
                                        }

                                        //non-hispanice
                                        if (questionLabel == "HISPANIC")
                                        {
                                            questionLabel = "NON-HISPANIC";
                                            surveyQuestion = project.GetSurveyQuestion(questionLabel);

                                            if (surveyQuestion.SurveyQuestionID > 0)
                                            {
                                                userSurvey.WriteData(project, surveyQuestion.SurveyQuestionID, 0, userData, "", 0);
                                            }

                                            SurveyQuestion surveyQuestionRace = project.GetSurveyQuestion("RACE");

                                            if (surveyQuestionRace.SurveyQuestionID > 0)
                                            {
                                                if (userData == "1")
                                                {
                                                    //hard code hispanic "#"
                                                    userSurvey.WriteData(project, surveyQuestionRace.SurveyQuestionID, 0, "3", "", 1);
                                                }
                                            }
                                        }                                        
                                        break;
                                }

                                switch (CMM.Functions.UpperCase(CMM.Functions.cmm_right(questionLabel, 5)))
                                {
                                    case "RACE1":
                                        #region
                                        SurveyQuestion surveyQuestionRace = project.GetSurveyQuestion("RACE");
                                           
                                        if (surveyQuestionRace.SurveyQuestionID > 0)
                                        {
                                            if (((!string.IsNullOrEmpty(userData)) && (userData!="99")))
                                            {
                                                userSurvey.WriteData(project, surveyQuestionRace.SurveyQuestionID, 0, userData, "", 0);
                                            }
                                        }
                                        break;
                                        #endregion
                                }

                                
                                switch (CMM.Functions.UpperCase(CMM.Functions.cmm_right(questionLabel, 4)))
                                {
                                    case "CUME":
                                        #region
                                        SurveyQuestion surveyQuestionCume = project.GetSurveyQuestion("CUME");                                            
                                        if (surveyQuestionCume.SurveyQuestionID > 0)
                                        {
                                            if (!string.IsNullOrEmpty(userData))
                                            {
                                                if (!string.IsNullOrEmpty(cumeData))
                                                {
                                                    cumeData += ",";
                                                }
                                                cumeData += userData;
                                            }                                                                                            
                                        }
                                        break;
                                        #endregion
                                }
                                #endregion
                            }
                           

                            SurveyQuestion surveyQuestionCumeUpdate = project.GetSurveyQuestion("CUME");
                            if (surveyQuestionCumeUpdate.SurveyQuestionID > 0)

                            {
                                userSurvey.WriteData(project, surveyQuestionCumeUpdate.SurveyQuestionID, 0, cumeData, "", 1, "");
                            }


                            //after all is done write, song Data
                            userSurvey.WriteData(project, surveyQuestionSongData.SurveyQuestionID, 0, songData, "", 1, "");

                            //after all is done write, familiar Data
                            userSurvey.WriteData(project, surveyQuestionFamiliarData.SurveyQuestionID, 0, familiarData, "", 1, "");


                            userSurvey.Update("FinalStatus", "COM");
                            break;
                    }
                }
                parser.Close();
            }
            catch (Exception ex)
            {
                this.ProcessingMessage = CMM.JSON.jsonWrite(false, "There was a problem processing the Raw Data File: " + this.RawDataFile + ";  Error: " + ex.Message);
                return;
            }
            this.ProcessingMessage = CMM.JSON.jsonWrite(true, "");


        }
        public static Project[] RawDataProjectList(bool showOMTOnly = true)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = null;
            int rowCounter = 0;

            try
            {
                
                data.StoredProcedure = "RawData_Process";
                data.AddParam("@Type", "rawdata-report-list");
                data.AddParam("@Omt", Functions.CBoolToNumber(showOMTOnly));
                dt = data.GetData(true, "RawDataImport.RawDataProjectList");
                theList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new Project();
                    theList[rowCounter].LoadRecord(row);                    
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("RawDataImport.RawDataProjectList", Functions.WebsiteRootLocation());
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
        public static bool HasRawData(Project project)
        {
            try
            {
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                string workFlowPath = CMM.WorkFlow.CreatePath(project);
                workFlowPath += "\\Raw Data Files\\";

                WorkFlow.Files[] files = WorkFlow.GetFileList(workFlowPath);

                if (files.Length > 0)
                {
                    return true;
                }
            }
            catch
            {
                
            }
           

            return false;

        }

       
    }
}
