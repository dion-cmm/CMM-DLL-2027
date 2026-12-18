using System;
using System.Data;
using System.IO;
using System.Linq;
using static CMM.IHeartTrendSingleFileReport;

namespace CMM
{
    public class Analyst
    {
        public Analyst() { }
      
        /*************************************************************************/

        /*************************************************************************/
        public static void ProccessAllSecondaryProducts()
        {
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(53); //53 = AppID
            cmmProcessingApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmProcessingApp.AllowProcessing())
            {
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmProcessingApp.UpdateProcessingLog();
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);
                return;
            }

            //tag the starting process
            cmmProcessingApp.TagStartingProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Process has started";
            cmmProcessingApp.UpdateProcessingLog();
            #endregion
       
            //Close the processing log
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            //process the music lab files if there are any to do
            MusicLab.ProcessMusicLabFiles();
        }
        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public class Version
        {
            public int AnalystVersionID = 0;
            public string VersionNumber = "";
            public bool VersionConfirmed = false;

            public Version() { }

            public Version(string versionNumber)

            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-version-information-by-version");
                    data.AddParam("@VersionNumber", versionNumber);
                    dt = data.GetData(true, "Analyst.Files()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Analyst.Files()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Analyst.Files", Functions.WebsiteRootLocation());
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
            public void LoadRecord(System.Data.DataRow row, string function)
            {
                try
                {
                    this.AnalystVersionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnalystVersionID", function));
                    this.VersionNumber = DatabaseConnect.DataRowField(row, "VersionNumber", function);
                    this.VersionConfirmed = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "VersionConfirmed", function));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Analyst.Files", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Add()
            {
                //the fileName is so I can send email and se what 
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-version-add");
                    data.AddParam("@VersionNumber", this.VersionNumber);
                    this.AnalystVersionID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("Analyst.Version.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

            }
        }
       
        /*************************************************************************/
        /*************************************************************************/
        public class Songs
        {
            public int MediabaseSongID = 0;
            public int SongID = 0;
            public string Artist = "";
             public string Title = "";
            public int StationCount = 1;
            public Analyst.Breakouts[] Breakouts = null;
            public bool Checked = false;
            public int TestSongID = 0;

            public Songs() { }

            public void GetStationCountFromTitle()
            {
                this.StationCount = 1;
                int lastLoc = 0;

                try
                {
                    if (this.Title.Length > 0)
                    {
                        //make sure the title is trimmed up
                        this.Title = Functions.cmm_cstr(this.Title);

                        //Find the last location of a parthensis (
                        lastLoc = Functions.FindStringLocation(this.Title, "(", true);
                        if (lastLoc > 0)
                        {

                            string countValue = Functions.cmm_right(this.Title, this.Title.Length - lastLoc);
                            int stationCount = 0;
                            countValue = Functions.cmm_replace(countValue, "(", "");
                            countValue = Functions.cmm_replace(countValue, ")", "");
                            stationCount = CMM.Functions.cmm_cint(countValue);
                            if (stationCount > 1)
                            {
                                this.StationCount = stationCount;
                            }

                        }

                    }
                }
                catch
                {

                }
                finally
                {

                }

            }
        }

        /*************************************************************************/
        /*************************************************************************/
        public class Files
        {

            //DION_DELETE_

            private int MasterTableID = 81;

            public int AnalystFileID = 0;
            public string FileName = "";
            public string FullPath = "";
            public int AnalystProjectType = 0;
            public int ProjectTypeID = 0;
             public string Station = "";
            public int Month = 0;
            public int Day = 0;
            public int Year = 0;
            public int ProjectID = 0;
             public string TestDate = "";
             public string DateCreated = null;
             public string DateProcessed = null;
             public string DateReprocessed = null;
            public bool ProcessFile = false;
            public bool ReProcessFile = false;
            public bool ValidateFile = false;
            public bool BadFile = false;
            public string BadFileMessage = "";
            public bool IgnoreFile = false;
            public bool FileCopiedToWorkFlow = false;

            public Files() { }
            public Files(int analystFileID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analylst-file-information");
                    data.AddParam("@AnalystFileID", analystFileID);
                    dt = data.GetData(true, "Analyst.Files()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Analyst.Files()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Analyst.Files", Functions.WebsiteRootLocation());
                    log.AddNote("AnalystFileID", AnalystFileID);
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
                    this.AnalystFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnalystFileID", function));
                    this.FileName = DatabaseConnect.DataRowField(row, "FileName", function);
                    this.FullPath = DatabaseConnect.DataRowField(row, "FullPath", function);
                    this.Station = DatabaseConnect.DataRowField(row, "Station", function);
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.AnalystProjectType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectType", function));
                    this.DateCreated = DatabaseConnect.DataRowField(row, "DateCreated", function);
                    this.DateProcessed = DatabaseConnect.DataRowField(row, "DateProcessed", function);
                    this.DateReprocessed = DatabaseConnect.DataRowField(row, "DateReprocessed", function);
                    this.ProcessFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessFile", function));
                    this.ReProcessFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReProcessFile", function));
                    this.ValidateFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ValidateFile", function));
                    this.BadFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BadFile", function));
                    this.BadFileMessage = DatabaseConnect.DataRowField(row, "BadFileMessage", function);
                    this.IgnoreFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreFile", function));
                    this.TestDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "TestDate", function));
                    this.FileCopiedToWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FileCopiedToWorkFlow", function));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Analyst.Files", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string previousValue = "";
                string fieldLabel = fieldName;

                if (trackChanges)
                {
                    previousValue = this.Get(fieldName);
                }

                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.AnalystFileID, fieldValue);
            }
            public static void Update(int AnalystFileID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                Analyst.Files file = new Analyst.Files(AnalystFileID);
                file.Update(fieldName, fieldValue, trackChanges);
            }
             public string Get(string fieldName)
            {
                return Project.Get(this.AnalystFileID, fieldName);
            }

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ 
            public static Analyst.Files ParseFileName(string fileName)
            {
                string remainingString = "";
                Analyst.Files fileData = new Files();

                remainingString = Functions.cmm_left(fileName, fileName.Length - 4);

                switch (remainingString.Length)
                {
                    case 7:
                        fileData.Station = Functions.cmm_left(remainingString, 3);
                        remainingString = Functions.cmm_right(remainingString, remainingString.Length - 3);
                        break;
                    case 8:
                        fileData.Station = Functions.cmm_left(remainingString, 4);
                        remainingString = Functions.cmm_right(remainingString, remainingString.Length - 4);
                        break;
                }

                fileData.Station = Functions.cmm_replace(fileData.Station, "-", "");

                int testNumber = Functions.cmm_cint(Functions.cmm_left(remainingString, 2));
                if (testNumber > 0)
                {
                    fileData.AnalystProjectType = 2;   //OMT
                    fileData.ProjectTypeID = Globals.OMT;
                    fileData.Month = Functions.cmm_cint(Functions.cmm_left(remainingString, 2));
                    fileData.Year = Functions.cmm_cint(Functions.cmm_right(remainingString, 2));
                    fileData.TestDate = Functions.cmm_date(fileData.Month + "/1/" + fileData.Year);
                }
                else
                {
                    fileData.AnalystProjectType = 1; //callout
                    fileData.ProjectTypeID = Globals.CALLOUT;
                    string tempMonth = Functions.cmm_left(remainingString, 1);
                    remainingString = Functions.cmm_right(remainingString, remainingString.Length - 1);
                    string tempDay = Functions.cmm_left(remainingString, 1);
                    remainingString = Functions.cmm_right(remainingString, remainingString.Length - 1);
                    fileData.Year = Functions.cmm_cint(Functions.cmm_left(remainingString, 2));
                    switch (tempMonth)
                    {
                        #region
                        case "A":
                            fileData.Month = 1;
                            break;
                        case "B":
                            fileData.Month = 2;
                            break;
                        case "C":
                            fileData.Month = 3;
                            break;
                        case "D":
                            fileData.Month = 4;
                            break;
                        case "E":
                            fileData.Month = 5;
                            break;
                        case "F":
                            fileData.Month = 6;
                            break;
                        case "G":
                            fileData.Month = 7;
                            break;
                        case "H":
                            fileData.Month = 8;
                            break;
                        case "I":
                            fileData.Month = 9;
                            break;
                        case "J":
                            fileData.Month = 10;
                            break;
                        case "K":
                            fileData.Month = 11;
                            break;
                        case "L":
                            fileData.Month = 12;
                            break;
                            #endregion
                    }

                    switch (tempDay)
                    {
                        #region
                        case "1":
                            fileData.Day = 1;
                            break;
                        case "2":
                            fileData.Day = 2;
                            break;
                        case "3":
                            fileData.Day = 3;
                            break;
                        case "4":
                            fileData.Day = 4;
                            break;
                        case "5":
                            fileData.Day = 5;
                            break;
                        case "6":
                            fileData.Day = 6;
                            break;
                        case "7":
                            fileData.Day = 7;
                            break;
                        case "8":
                            fileData.Day = 8;
                            break;
                        case "9":
                            fileData.Day = 9;
                            break;
                        case "A":
                            fileData.Day = 10;
                            break;
                        case "B":
                            fileData.Day = 11;
                            break;
                        case "C":
                            fileData.Day = 12;
                            break;
                        case "D":
                            fileData.Day = 13;
                            break;
                        case "E":
                            fileData.Day = 14;
                            break;
                        case "F":
                            fileData.Day = 15;
                            break;
                        case "G":
                            fileData.Day = 16;
                            break;
                        case "H":
                            fileData.Day = 17;
                            break;
                        case "I":
                            fileData.Day = 18;
                            break;
                        case "J":
                            fileData.Day = 19;
                            break;
                        case "K":
                            fileData.Day = 20;
                            break;
                        case "L":
                            fileData.Day = 21;
                            break;
                        case "M":
                            fileData.Day = 22;
                            break;
                        case "N":
                            fileData.Day = 23;
                            break;
                        case "O":
                            fileData.Day = 24;
                            break;
                        case "P":
                            fileData.Day = 25;
                            break;
                        case "Q":
                            fileData.Day = 26;
                            break;
                        case "R":
                            fileData.Day = 27;
                            break;
                        case "S":
                            fileData.Day = 28;
                            break;
                        case "T":
                            fileData.Day = 29;
                            break;
                        case "U":
                            fileData.Day = 30;
                            break;
                        case "V":
                            fileData.Day = 31;
                            break;
                            #endregion
                    }
                    fileData.TestDate = Functions.cmm_date(fileData.Month + "/" + fileData.Day + "/" + fileData.Year);
                }

                return fileData;
            }
            public void FindProject()
            {
                //based on all the file information (station, type, month for OMT)
                //check to see if it exists in the intranet
                DatabaseConnect data = new DatabaseConnect();
                CMM.Project project = new CMM.Project();
                DataTable dt = null;
                string localFunction = "Analyst.Fiels.FindProject";
                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-find-project");
                    data.AddParam("@Station", this.Station);
                    data.AddParam("@ReportDueDate", this.TestDate);
                    data.AddParam("@ProjectType", this.AnalystProjectType);
                    data.AddParam("@Month", this.Month);
                    data.AddParam("@Year", Functions.GetYear(this.TestDate));
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        project.LoadRecord(row);
                        this.ProjectID = project.ProjectID;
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
                    data.Dispose();
                }


                if (this.ProjectID == 0)
                {
                    //let's find the sales order of  this porject
                    CMM.SalesOrder salesOrder = Analyst.Files.FindSalesOrderV2(this);
                    if (salesOrder.SalesOrderID > 0)
                    {
                        int tempProjectID = Project.AddCalloutReport(salesOrder.SalesOrderID, this.TestDate);
                        salesOrder.RenumberReports(); //renumber the proejcts to keep things cllean
                        this.FindProject();                        
                    }

                }
            }

            public string FindPossibleProjects()
            {
                //based on all the file information (station, type, month for OMT)
                //check to see if it exists in the intranet
                DatabaseConnect data = new DatabaseConnect();
                CMM.Project project = new CMM.Project();
                DataTable dt = null;
                string localFunction = "Analyst.Files.FindPossibleProjects";
                Project[] projectList = null;
                int counter = 0;
                string projectMessage = "";

                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-possible-projects-omt");
                    data.AddParam("@Station", this.Station);
                    data.AddParam("@ProjectType", this.AnalystProjectType);
                    dt = data.GetData(true, localFunction);
                    projectList = new Project[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        projectList[counter] = new Project();
                        projectList[counter].LoadRecord(row);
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
                    data.Dispose();
                }


                if (projectList.Length == 0)
                {
                    projectMessage = "Couldn't Find Any Possible Projects";
                }
                else
                {
                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        CMM.Project cmmProject = projectList[projectCounter];
                        CMM.SalesOrder cmmSalesOrder = new CMM.SalesOrder(cmmProject.SalesOrderID);
                        string budgetMonth = Functions.GetMonthName(cmmSalesOrder.BudgetedMonth);
                        string budgetYear = cmmSalesOrder.SalesOrderYear.ToString();

                        string writeSalesOrderMessage = "";

                        writeSalesOrderMessage = cmmSalesOrder.Link();
                        writeSalesOrderMessage += "<br>BUDGET SETTINGS: " + budgetMonth + "-" + budgetYear;
                        writeSalesOrderMessage += "<hr>";

                        projectMessage += writeSalesOrderMessage;
                    }
                }

                return projectMessage;
            }
            public void FindProjectByFileName(string fileName)
            {
                //based on all the file information (station, type, month for OMT)
                //check to see if it exists in the intranet
                DatabaseConnect data = new DatabaseConnect();
                CMM.Project project = new CMM.Project();
                DataTable dt = null;
                string localFunction = "Analyst.Fiels.FindProjectByFileName";
                try
                {

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-find-project-by-file-name");
                    data.AddParam("@FileName", fileName);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        project.LoadRecord(row);
                        this.ProjectID = project.ProjectID;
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
                    data.Dispose();
                }

            }


            public static SalesOrder FindSalesOrderV2(Analyst.Files analystFile)
            {
                string localFunction = "Analyst.FindSalesOrderV2";
                DatabaseConnect data = new DatabaseConnect();
                SalesOrder salesOrder = new CMM.SalesOrder();
                DataTable dt = null;
                
                try
                {

                    int projectYear = Functions.GetYear(analystFile.TestDate);
                    int projectMonth = Functions.GetMonthNumber(analystFile.TestDate);

                    data.StoredProcedure = "ConnectAnalyst_Process";
                    data.AddParam("@Type", "connect-analyst-find-salesorder-v2");
                    data.AddParam("@Station", analystFile.Station);
                    data.AddParam("@ProjectTypeID", analystFile.ProjectTypeID);
                    data.AddParam("@Year", projectYear);
                    data.AddParam("@Month", projectMonth);
                    dt = data.GetData(true,localFunction);

                    foreach (DataRow row in dt.Rows)
                    {
                        salesOrder.LoadRecord(row, localFunction);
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
                    data.Dispose();
                }

                return salesOrder;
            }



        }

        /*************************************************************************/
        /*************************************************************************/
        public class Breakouts
        {
            public int BreakoutID = 0;
            public int NumRespondents = 0;
            public string BreakoutName = "";
            //public stringAnalystBreakoutName = "";
             public string TempRespondents = "";
            public int TestBreakoutID = 0;
            public bool HideBreakout = false;
            public bool MusicLabExportBreakout = true;
            public int[] Scores = new int[11];
            public Breakouts() { }

            public void SplitBreakout()
            {
                //we want to find the breakout nameand the number of records

                int locationOfParenthesis = Functions.FindStringLocation(this.BreakoutName, "(", true);

                string tempBreakoutName = Functions.cmm_left(this.BreakoutName, locationOfParenthesis - 1);
                string tempBreakoutCount = Functions.cmm_right(this.BreakoutName, this.BreakoutName.Length - locationOfParenthesis + 1);
                tempBreakoutCount = Functions.cmm_replace(tempBreakoutCount, "(", "");
                tempBreakoutCount = Functions.cmm_replace(tempBreakoutCount, ")", "");

                this.BreakoutName = Functions.cmm_cstr(tempBreakoutName);
                this.NumRespondents = Functions.cmm_cint(tempBreakoutCount);
            }

        }

        /*************************************************************************/
        /*************************************************************************/
        public class Upload
        {

            /*************************************************************************/
            // the path of the uploaded files
            /*************************************************************************/
            public static string AnalystFileUploadPath()
            {

                GlobalSettings connectUpload = new GlobalSettings(167);

                string path = connectUpload.GlobalSettingValue;
                Functions.DirectoryCreate(path);

                return path;

            }

            /*************************************************************************/
            // The two functions below are used from connect
            /*************************************************************************/
            public static string UploadFiles()
            {
                int uploadCount = 0;

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string uploadPath = AnalystFileUploadPath();
                Functions.DirectoryCreate(uploadPath);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(uploadPath + fileName))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(uploadPath + fileName);
                            uploadCount++;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (uploadCount > 0)
                {
                    return CMM.JSON.jsonWrite(true, uploadCount + " File(s) Have been uploaded");
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Upload Failed");
                }
            }
            public static string[] UploadedFileList()
            {
                /*************************************************************************/
                //get's a list of files that are in the upload folder 
                /*************************************************************************/
                string uploadPath = AnalystFileUploadPath();

                FileInfo[] todaysFiles = new DirectoryInfo(uploadPath).GetFiles();
                string[] fileList = new string[todaysFiles.Length];

                for (int counter = 0; counter < todaysFiles.Length; counter++)
                {
                    FileInfo fileInfo = todaysFiles[counter];
                    fileList[counter] = fileInfo.Name;
                }
                return fileList;
            }
            /*************************************************************************/

            /*************************************************************************/
            // this is the process that is triggered from Connect when all the
            // files are uploaded
            /*************************************************************************/
            public static void ProcesssFiles(string exportFolder = "", bool sendUploadEmail = true)
            {

                /*************************************************************************/
                //send the email if we want
                /*************************************************************************/
                #region
                if (sendUploadEmail)
                {
                    string[] uploadFileList = UploadedFileList();
                    string uploadPath = AnalystFileUploadPath();
                    int numCalloutFiles = 0;
                    int numOMTFiles = 0;
                    string calloutFileList = "";
                    string omtFileList = "";

                    for (int fileCounter = 0; fileCounter < uploadFileList.Length; fileCounter++)
                    {
                        string fileName = uploadFileList[fileCounter];
                        CMM.Analyst.Files analystFile = CMM.Analyst.Files.ParseFileName(fileName);

                        string extension = Functions.LowerCase(Functions.cmm_right(fileName, 4));

                        if (extension == ".ihm")
                        {
                            switch (analystFile.ProjectTypeID)
                            {
                                case CMM.Globals.CALLOUT:
                                    numCalloutFiles++;
                                    calloutFileList += fileName + "<br>";
                                    break;
                                case CMM.Globals.OMT:
                                    numOMTFiles++;
                                    omtFileList += fileName + "<br>";
                                    break;
                            }
                        }
                    }

                    if (numCalloutFiles > 0)
                    {
                        CMM.Email emailCallout = new Email(Email.CONNECT, 186);
                        emailCallout.EmailRequestID = 168;
                        emailCallout.Message = Functions.cmm_replace(emailCallout.Message, "[TOTAL_FILES]", numCalloutFiles);
                        emailCallout.Message = Functions.cmm_replace(emailCallout.Message, "[FILE_LIST]", calloutFileList);
                        emailCallout.Send();
                    }

                    if (numOMTFiles > 0)
                    {
                        CMM.Email emailOMT = new Email(Email.CONNECT, 227);
                        emailOMT.EmailRequestID = 188;
                        emailOMT.Message = Functions.cmm_replace(emailOMT.Message, "[TOTAL_FILES]", numOMTFiles);
                        emailOMT.Message = Functions.cmm_replace(emailOMT.Message, "[FILE_LIST]", omtFileList);
                        emailOMT.Send();
                    }
                }
                #endregion

                /*************************************************************************/
                //setup variables
                /*************************************************************************/
                #region
                string analystFilePath = Globals.AnalystFiles();
                #endregion

                /*************************************************************************/
                //set the Analyst Processign Global Variable
                /*************************************************************************/
                #region
                CMM.GlobalSettings globalSettings = new GlobalSettings(229);
                globalSettings.Update("GlobalSettingValue", "getdate()", false);
                #endregion

                /*************************************************************************/
                //Now Process all the files
                /*************************************************************************/
                int numCallout = ProcessFileList();

                /*************************************************************************/
                //if we have more than one callout then process for musiclab
                /*************************************************************************/
                if (numCallout >= 0) //dion
                {
                    /*************************************************************************/
                    //clear out the music lab log
                    /*************************************************************************/
                    #region
                    GlobalSettings musicLabProcessing = new GlobalSettings(215);
                    musicLabProcessing.Update("GlobalSettingValue", "");
                    #endregion

                    /*************************************************************************/
                    //Let's reset the settings
                    /*************************************************************************/
                    #region
                    /*************************************************************************/
                    //now set the other options to not ready to process
                    /*************************************************************************/
                    GlobalSettings calloutConsolidatedAllowProcessing = new GlobalSettings(217);
                    calloutConsolidatedAllowProcessing.Update("GlobalSettingValue", "0");

                    GlobalSettings omtConsolidatedAllowProcessing = new GlobalSettings(220);
                    omtConsolidatedAllowProcessing.Update("GlobalSettingValue", "0");
                    #endregion

                    /*************************************************************************/
                    //process the callout
                    /*************************************************************************/
                    MusicLab.ProcessFilesbyProjectType(Globals.CALLOUT, exportFolder);

                    /*************************************************************************/
                    //process the OMT
                    /*************************************************************************/
                    MusicLab.ProcessFilesbyProjectType(Globals.OMT, exportFolder);

                    /*************************************************************************/
                    //process the OMT
                    /*************************************************************************/
                    MusicLab.SendOutProcessedEmail();

                    //Mark the Log, so we know it's still running
                    globalSettings = new GlobalSettings(229);
                    globalSettings.Update("GlobalSettingValue", "getdate()", false);

                    //let's create all the consoldiated projects (we won't export to music lab yet)
                    #region
                    //let's create the "Consolidated Callout Projects" and mark them ready for Processing (Music Lab)
                    ConsolidatedCallout.Process(exportFolder);
                    calloutConsolidatedAllowProcessing.Update("GlobalSettingValue", "1");

                    //let's create the "Consolidated OMT Projects" and mark them ready for Processing (Music Lab)
                    ConsolidatedOMT.Process(exportFolder);
                    omtConsolidatedAllowProcessing.Update("GlobalSettingValue", "1");

                    //we are done, so now let's initialize the spin process
                    CMM.SongSpinProcessing.TestDateSpins.InitializeProcessing();

                    //turn on the processing variable to start the process again
                    CMM.SongSpinProcessing.TestDateSpins.UpdateProcessingVariable(true);

                    //trigger the Music Lab Process to begin running
                    GlobalSettings globalSettingConsolidatedCallout = new GlobalSettings(204);
                    DateTime timeNow = DateTime.Now;
                    timeNow = timeNow.AddMinutes(-1);
                    globalSettingConsolidatedCallout.Update("GlobalSettingValue", timeNow.ToString());
                    #endregion

                    /*************************************************************************/
                    //SEND MATT REPORT -  7.28.25
                    /*************************************************************************/
                    #region
                    string todaysDate = Functions.Today();
                    int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);
                    string reportDate = todaysDate;
                    bool sendReport = false;
                    if (dayOfWeek == Globals.DAY_OF_WEEK_FRIDAY)
                    {
                        //add three days to get to Monday
                        reportDate = Functions.DateAdd(reportDate, "d", 3);
                        sendReport = true;
                    }

                    if (dayOfWeek == Globals.DAY_OF_WEEK_SUNDAY)
                    {
                        //add three days to get to Monday
                        reportDate = Functions.DateAdd(reportDate, "d", 1);
                        sendReport = true;
                    }

                    if (dayOfWeek == Globals.DAY_OF_WEEK_MONDAY)
                    {
                        //add three days to get to Monday
                        reportDate = Functions.DateAdd(reportDate, "d", 0);
                        sendReport = true;
                    }

                    if (sendReport)
                    {
                        CMM.Reports.MattWeeklyGenreReport.CreateReport(reportDate);
                        CMM.GenreContemporaryCheck.CreateReport();
                    }

                    #endregion
                }

            }

            /*************************************************************************/
            // this will loop through all the files in the folder and process them
            // and add them to the intranet
            /*************************************************************************/
            public static int ProcessFileList()
            {
                /*************************************************************************/
                /* Set Variables */
                /*************************************************************************/
                #region
                string uploadPath = AnalystFileUploadPath();

                string uploadProcessedFolder = uploadPath + "processed\\";
                Functions.DirectoryCreate(uploadProcessedFolder);

                string uploadBadFileFolder = uploadPath + "bad files\\";
                Functions.DirectoryCreate(uploadBadFileFolder);

                string analystFilePath = Globals.AnalystFiles();

                bool continueProcess = true;
                int numCallout = 0;
                #endregion

                /*************************************************************************/
                //clear out old analyst processed folder
                /*************************************************************************/
                #region
                Functions.CleanFolder(uploadProcessedFolder, 72);
                Functions.CleanFilesFromFolder(uploadProcessedFolder, 72);
                #endregion

                /*************************************************************************/
                //let's run the process to process all the files
                /*************************************************************************/
                #region
                do
                {
                    /*************************************************************************/
                    //get a list of all the .IHM Files in the folder, each time, in case I'm running two processes
                    //this is checked each time to make sure if the process is running more than once, 
                    //then it only processes newer files
                    /*************************************************************************/
                    FileInfo[] fileList = new DirectoryInfo(uploadPath).EnumerateFiles().Where(x => x.Extension == ".IHM").ToArray();

                    /*************************************************************************/
                    //if there are no files to process we are done
                    /*************************************************************************/
                    if (fileList.Length == 0)
                    {
                        continueProcess = false;
                    }

                    /*************************************************************************/
                    //if we have files to process
                    /*************************************************************************/
                    if (fileList.Length > 0)
                    {
                        string fileErrorMessage = "";

                        /*************************************************************************/
                        //get the first file in the list
                        /*************************************************************************/
                        FileInfo fileInfo = fileList[0];

                        /*************************************************************************/
                        //get folder paths for copying later
                        /*************************************************************************/
                        string analystFilePathFullName = analystFilePath + fileInfo.Name;
                        string uploadProcessedFileFullName = uploadProcessedFolder + fileInfo.Name;
                        string badProcessingFilefullName = uploadBadFileFolder + fileInfo.Name;

                        /*************************************************************************/
                        //setup the analyst file information
                        /*************************************************************************/
                        #region
                        CMM.Analyst.Files analystFile = CMM.Analyst.Files.ParseFileName(fileInfo.Name);

                        if (analystFile.AnalystProjectType == 2)
                        {
                            //1.10.25
                            analystFile.FindProjectByFileName(fileInfo.Name);
                        }

                        if (analystFile.ProjectID == 0)
                        {

                            analystFile.FindProject();
                        }

                        
                        #endregion


                        /*************************************************************************/
                        //only continue if we have a project id
                        /*************************************************************************/
                        if (analystFile.ProjectID > 0)
                        {
                            /*************************************************************************/
                            //move the file to the analyst folder
                            /*************************************************************************/
                            Functions.FileCopy(fileInfo.FullName, analystFilePathFullName, true);

                            /*************************************************************************/
                            //process the specific file
                            /*************************************************************************/
                            fileErrorMessage = ProcessIndividualFile(analystFilePathFullName, analystFile.ProjectID, ref numCallout);

                            /*************************************************************************/
                            //if process was successful
                            /*************************************************************************/
                            if (string.IsNullOrEmpty(fileErrorMessage))
                            {
                                /*************************************************************************/
                                //if file exists in the bad folder, remove it so I'm not alerted again
                                //DJR 7.19.21
                                /*************************************************************************/
                                #region
                                string checkBadFileFolder = uploadBadFileFolder + analystFile.FileName;
                                if (Functions.FileExists(checkBadFileFolder))
                                {
                                    Functions.FileRemove(checkBadFileFolder);
                                }
                                #endregion
                            }
                            else
                            {
                                /*************************************************************************/
                                //if there was a problem with the file, then mark the log and move the file
                                /*************************************************************************/
                                #region                                
                                string badFileFullPath = uploadBadFileFolder + fileInfo.Name;
                                Functions.FileCopy(analystFilePathFullName, badProcessingFilefullName);
                                CMM.Project cmmProject = new Project(analystFile.ProjectID);

                                Email errorEmail = new Email(EmailProductType.INTRANET, 114);
                                if (analystFile.AnalystProjectType == 2) //OMT
                                {
                                    errorEmail.EmailRequestID = 212;

                                }
                                else //Callout
                                {
                                    errorEmail.EmailRequestID = 213;
                                }
                                errorEmail.Subject = Functions.cmm_replace(errorEmail.Subject, "[PROJECT_NAME]", cmmProject.ProjectNameFull);
                                errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[PROJECT_NAME]", cmmProject.ProjectNameFull);
                                errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[FILE_NAME]", fileInfo.Name);
                                errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[ERROR_MESSAGE]", fileErrorMessage);
                                errorEmail.Send();
                                #endregion
                            }
                        }
                        else
                        {
                            string possibleProjectMatches = "N/A";

                            if (analystFile.AnalystProjectType == 2)
                            {
                                possibleProjectMatches = analystFile.FindPossibleProjects();
                            }

                            /*************************************************************************/
                            //move the file for processing
                            /*************************************************************************/
                            Functions.FileCopy(fileInfo.FullName, badProcessingFilefullName, true);

                            //otherwise let's send an email and move the file
                            CMM.Email errorEmail = new CMM.Email(Email.INTRANET, 114);
                            errorEmail.EmailRequestID = 207;
                            string errorMessage = "Couldn't find project for this file, most likely .IHM file labeled wrong";
                            errorMessage += "<br><br><strong>NOTE: project is searched for in the Intranet based on the file Name.";
                            errorMessage += "<br>The Accounting Month (for OMT) and the Sales Order year, need to match the last 4 characters of the file name.</strong>";
                            errorEmail.Subject = Functions.cmm_replace(errorEmail.Subject, "[PROJECT_NAME]", fileInfo.Name);
                            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[PROJECT_NAME]", "N/A");
                            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[FILE_NAME]", fileInfo.Name);
                            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[ERROR_MESSAGE]", errorMessage);
                            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[POSSIBLE_PROJECTS]", possibleProjectMatches);
                            errorEmail.Send();
                        }
                        
                        /*************************************************************************/
                        //Mark the Log, so we know it's not still running
                        /*************************************************************************/
                        CMM.GlobalSettings globalSettings = new GlobalSettings(229);
                        globalSettings.Update("GlobalSettingValue", "getdate()", false);
                    }

                } while (continueProcess);


                #endregion

                return numCallout;
            }

            /**************************************************************************/
            /*  This is the process that actually reads the file and creates a reprot */
            /**************************************************************************/
            public static string ProcessIndividualFile(string fullfilePath, int projectID, ref int numCallout)
            {
                //setup the analyst messsage
                JSONMessage finalResult = new JSONMessage();
                finalResult.success = true;
                string analystStationName = "";
                int totalBadSongs = 0;

                //setup the variables to figure out what we are going to process  
                #region
                string songIDMessage = "";
                Analyst.Breakouts[] analystBreakouts = new Analyst.Breakouts[0];
                int numFormatLength = 0;
                string errorMessage = "";
                #endregion

                try
                {

                    //get the project and the sales order information
                    CMM.Project project = new CMM.Project(projectID);
                    CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                    CMM.Station cmmStation = new Station(salesOrder.StationID);

                    //just get the calls and not the band
                    string stationCalls = cmmStation.StationName;
                    stationCalls = Functions.cmm_replace(stationCalls, "-FM", "");
                    stationCalls = Functions.cmm_replace(stationCalls, "-AM", "");

                    //reset the test information                    
                    project.ResetTestInformation();
                    project.Update("TestDate", "");
                    project.Update("Description", "");
                    project.Update("ReleaseData", false);
                    project.Update("MusicLabProcess", false);
                    project.Update("MusicLabProcessSuccess", false);
                    project.Update("MusicLabProcessMessage", "");
                    project.Update("ReportPostedDate", "");
                    project.Update("NumSongs", 0);

                    //First we want to parse the analyst file and create the test information
                    try
                    {
                        int readLineNumber = 0;
                        //read the file
                        using (StreamReader parser = new StreamReader(fullfilePath))
                        {
                            #region
                            //parse the first set of lines
                            readLineNumber++;
                            string version = parser.ReadLine();

                            readLineNumber++;
                            string station = parser.ReadLine();
                            analystStationName = station;

                            readLineNumber++;
                            string market = parser.ReadLine();

                            readLineNumber++;
                            parser.ReadLine();//this is slogan

                            readLineNumber++;
                            string date = parser.ReadLine();


                            //let's check if this is a new file versio
                            CMM.Analyst.Version checkVersion = new CMM.Analyst.Version(version);
                            if (checkVersion.AnalystVersionID == 0)
                            {
                                //new version
                                //so add it
                                checkVersion.VersionNumber = version;
                                checkVersion.Add();

                                CMM.Email email = new Email(Email.INTRANET, 0);
                                email.To = Globals.MASTER_EMAIL;
                                email.Subject = "New Analyst Version File";
                                email.Message += "<strong>File: </strong>" + fullfilePath + "<br/>";
                                email.Message += "<strong>Version: </strong>" + version + "<br/><br/>";
                                email.Send();
                                checkVersion = new CMM.Analyst.Version(version);
                            }
                            if (!checkVersion.VersionConfirmed)
                            {                               
                                return "There is a new version of analyst that needs to be checked. File Not Processed";
                            }

                            //read the song line and initialize the Song Clas
                            readLineNumber++;
                            int songCount = Functions.cmm_cint(parser.ReadLine());
                            Songs[] songs = new Songs[songCount];

                            //get other values from the file
                            readLineNumber++;
                            int scaleCount = Functions.cmm_cint(parser.ReadLine());

                            readLineNumber++;
                            int numAnalystBreakouts = Functions.cmm_cint(parser.ReadLine());

                            readLineNumber++;
                            numFormatLength = Functions.cmm_cint(parser.ReadLine());

                            //build the project name based on the project type
                            switch (salesOrder.ProjectTypeID)
                            {
                                case Globals.CALLOUT:
                                    project.Description = stationCalls + " Callout " + Functions.cmm_date(date);
                                    break;
                                case Globals.OMT:
                                    project.Description = stationCalls + " OMT " + Functions.cmm_date(date);
                                    break;
                            }

                            //update the project test date and description
                            project.TestDate = Functions.cmm_date(date);
                            project.Update("TestDate", project.TestDate);
                            project.Update("Description", project.Description);

                            //read the ScaleCount - don't do anything with this 
                            for (int counter = 1; counter <= scaleCount; counter++)
                            {
                                readLineNumber++;
                                string scale = parser.ReadLine();
                            }

                            //red the breakouts from the file
                            analystBreakouts = new Analyst.Breakouts[numAnalystBreakouts];
                            for (int analystBreakoutCounter = 0; analystBreakoutCounter < numAnalystBreakouts; analystBreakoutCounter++)
                            {
                                #region
                                //read the current breakout
                                readLineNumber++;
                                string breakout = parser.ReadLine();
                                
                                analystBreakouts[analystBreakoutCounter] = new Analyst.Breakouts();
                                analystBreakouts[analystBreakoutCounter].BreakoutName = breakout;
                                analystBreakouts[analystBreakoutCounter].SplitBreakout();

                                //if the breakout starts with an * then we want to HideBreakout
                                if ((Functions.cmm_left(analystBreakouts[analystBreakoutCounter].BreakoutName, 1) == "*"))
                                {
                                    analystBreakouts[analystBreakoutCounter].HideBreakout = true;
                                    analystBreakouts[analystBreakoutCounter].MusicLabExportBreakout = false;
                                }

                                if ((Functions.cmm_left(breakout, 1) == "*") && ((Functions.cmm_right(analystBreakouts[analystBreakoutCounter].BreakoutName, 1) == "*")))
                                {
                                    analystBreakouts[analystBreakoutCounter].MusicLabExportBreakout = true;
                                }

                                //clean up the name
                                analystBreakouts[analystBreakoutCounter].BreakoutName = Functions.cmm_replace(analystBreakouts[analystBreakoutCounter].BreakoutName, "*", "");
                                analystBreakouts[analystBreakoutCounter].BreakoutID = CMM.Breakout.FindAnalystBreakout(analystBreakouts[analystBreakoutCounter].BreakoutName);

                                //if we don't have a breakout ID, then let's add it
                                if (analystBreakouts[analystBreakoutCounter].BreakoutID == 0)
                                {
                                    CMM.Breakout newBreakout = new CMM.Breakout();
                                    newBreakout.BreakoutName = analystBreakouts[analystBreakoutCounter].BreakoutName;
                                    newBreakout.Add();

                                    //5.8.20 Add The Analyst Breakout Name
                                    newBreakout.Update("AnalystBreakoutName", newBreakout.BreakoutName);

                                    analystBreakouts[analystBreakoutCounter].BreakoutID = newBreakout.BreakoutID;
                                }

                                //add the breakout for the project
                                Project.BreakoutAdd(project.ProjectID, analystBreakouts[analystBreakoutCounter].BreakoutID);
                                #endregion
                            }

                            //load all the project Breakotus
                            Test.TestBreakouts[] testBreakoutList = Test.TestBreakouts.GetTestBreakouts(project.ProjectID);
                            for (int breakoutCounter = 0; breakoutCounter < analystBreakouts.Length; breakoutCounter++)
                            {
                                #region
                                Analyst.Breakouts analystBreakout = analystBreakouts[breakoutCounter];
                                
                                for (int testBreakoutCounter = 0; testBreakoutCounter < testBreakoutList.Length; testBreakoutCounter++)
                                {
                                    Test.TestBreakouts testBreakout = testBreakoutList[testBreakoutCounter];
                                    if (testBreakout.BreakoutID == analystBreakout.BreakoutID)
                                    {
                                        analystBreakout.TestBreakoutID = testBreakout.TestBreakoutID;
                                        testBreakout.Update("Actual", analystBreakout.NumRespondents);

                                        if (analystBreakout.HideBreakout)
                                        {
                                            testBreakout.Update("ExportBreakout", "0");
                                        }

                                        if (analystBreakout.MusicLabExportBreakout)
                                        {
                                            testBreakout.Update("MusicLabExportBreakout", "1");

                                        }
                                        break;
                                    }

                                    if (analystBreakout.BreakoutID == 1)
                                    {
                                        project.Update("NumRespondents", analystBreakout.NumRespondents);
                                    }
                                }
                                #endregion
                            }

                            //based on the version, might have to do something different
                            switch (version)
                            {
                                #region
                                case "2.1": //March 2016
                                case "ve2.1":
                                    //this just reads the lines but does't do anything with it
                                    //just to get to the songs

                                    readLineNumber++;
                                    int numPods = Functions.cmm_cint(parser.ReadLine());

                                    for (int counter = 0; counter < numPods; counter++)
                                    {
                                        readLineNumber++;
                                        string temp = parser.ReadLine();
                                    }

                                    break;
                                    #endregion
                            }

                            //now loop through all the songs and get the informatoin
                            for (int counter = 0; counter < songCount; counter++)
                            {
                                #region                        
                                readLineNumber++;
                                string song = parser.ReadLine();
                                song = Functions.cmm_cstr(song);

                                int hookExchangeHookID = 0;
                                int hookExchangeSongID = 0;
                                CMM.Song cmmSong = new CMM.Song();
                                try
                                {
                                    songs[counter] = new Analyst.Songs();
                                    songs[counter].Breakouts = new Analyst.Breakouts[numAnalystBreakouts];
                                    songs[counter].Title = Functions.cmm_cstr(Functions.cmm_mid(song, 0, 35));
                                    songs[counter].Artist = Functions.cmm_cstr(Functions.cmm_mid(song, 35, 40));

                                    if (song.Length >=123)
                                    {
                                        songs[counter].MediabaseSongID = Functions.cmm_cint(Functions.cmm_mid(song, 123, 10));
                                    }
                                    else
                                    {
                                        songs[counter].MediabaseSongID = 0;
                                    }
                                    //8.30.17 - Get the Consolidated Score
                                    songs[counter].GetStationCountFromTitle();

                                    //get the song -= 8.23.22
                                    cmmSong = CMM.Song.SongByMediabaseSongID(songs[counter].MediabaseSongID);

                                    if (cmmSong.CMMSongID == 0)
                                    {
                                        cmmSong = CMM.Song.FindMatch(songs[counter].Artist, songs[counter].Title);
                                    }
                                   
                                    //if we still don't have a song ID, then let's try and find it through the Alternate match
                                    //4.13.23
                                    if (cmmSong.CMMSongID == 0)
                                    {
                                        int tempMediabaseSongID = CMM.Song.FindAlternateMatch(songs[counter].Artist, songs[counter].Title);

                                        if (tempMediabaseSongID > 0)
                                        {
                                            cmmSong = CMM.Song.SongByMediabaseSongID(tempMediabaseSongID);
                                        }
                                    }

                                    //assign the mediabase to the song
                                    if (cmmSong.MasterMediabaseSongID > 0)
                                    {
                                        //5.9.23 - to handel things like Taylor Version 
                                        songs[counter].MediabaseSongID = cmmSong.MasterMediabaseSongID;
                                    }
                                    else
                                    {
                                        songs[counter].MediabaseSongID = cmmSong.MediabaseSongID;
                                    }

                                    //12.28.18 - DJR - Started Tracking this information
                                    hookExchangeSongID = Functions.cmm_cint(Functions.cmm_mid(song, 106, 8));
                                    hookExchangeHookID = Functions.cmm_cint(Functions.cmm_mid(song, 114, 8));

                                }
                                catch (Exception ex)
                                {
                                    errorMessage += "Error: " + ex.Message + "<br>";
                                    errorMessage += "Song #" + (counter + 1);
                                }
                                finally
                                {

                                }

                                //make sure we have a SongID in our system
                                if (cmmSong.MediabaseSongID > 0)
                                {
                                    
                                    songs[counter].TestSongID = project.AddSong(cmmSong.CMMSongID, songs[counter].MediabaseSongID, songs[counter].StationCount, hookExchangeSongID, hookExchangeHookID);
                                    songs[counter].SongID = cmmSong.CMMSongID;
                                }
                                else
                                {
                                    int songCounter = counter + 1;
                                    totalBadSongs++;

                                    string searchArtist = songs[counter].Artist;
                                    string searchTitle = songs[counter].Title;

                                    if (searchArtist.Length > 5)
                                    {
                                        searchArtist = Functions.cmm_left(searchArtist, 5);
                                    }

                                    if (searchTitle.Length > 5)
                                    {
                                        searchTitle = Functions.cmm_left(searchTitle, 5);
                                    }


                                    songIDMessage += "<br>Line #: " + readLineNumber + " | Song #" + songCounter + " | " + songs[counter].Artist + "-" + songs[counter].Title + " | " + "<a href=\"http://intranet.criticalmassmedia.com/songs/song-search-index.aspx?SearchArtist=" + searchArtist + "&SearchTitle=" + searchTitle + "\">Intranet Link</a>";
                                }


                                for (int breakoutCounter = 0; breakoutCounter < numAnalystBreakouts; breakoutCounter++)
                                {
                                    #region
                                    songs[counter].Breakouts[breakoutCounter] = new Analyst.Breakouts();
                                    songs[counter].Breakouts[breakoutCounter].TestBreakoutID = analystBreakouts[breakoutCounter].TestBreakoutID;
                                    songs[counter].Breakouts[breakoutCounter].BreakoutID = analystBreakouts[breakoutCounter].BreakoutID;

                                    readLineNumber++;
                                    string breakoutLine = parser.ReadLine();

                                    string[] breakoutScores = Functions.Split(breakoutLine, numFormatLength);

                                    for (int counter2 = 0; counter2 < breakoutScores.Length; counter2++)
                                    {
                                        if (counter2 <= 9)
                                        {
                                            songs[counter].Breakouts[breakoutCounter].Scores[counter2] = Functions.cmm_cint(breakoutScores[counter2]);
                                        }
                                    }
                                    #endregion
                                }
                                #endregion
                            }

                            //update the number fo songs
                            project.Update("NumSongs", songCount);

                            //if there was a problem with any of the song ids
                            if (!string.IsNullOrEmpty(songIDMessage))
                            {
                                string songListMessage = "";

                                songListMessage = "There was <strong>" + totalBadSongs + " BAD SONG</strong> that didn't have MBSongID or couldn't be matched up.<br><br>";
                                songListMessage += "You can either update the file with the proper MBSID or add the Artist\\Title combination to the Alternate Title\\Artist section on the song page.<br>";
                                songListMessage += "You will then need to upload the file again via Connect and the UPLOAD ANALYST process.";
                                songListMessage += songIDMessage;

                                //update the number fo songs
                                project.Update("NumSongs", 0);

                                return songListMessage;
                            }

                            //run through the test songs and add the scores
                            Test.TestSongs[] testSongList = Test.TestSongs.GetTestSongs(project.ProjectID);
                            for (int testSongCounter = 0; testSongCounter < testSongList.Length; testSongCounter++)
                            {
                                #region
                                Test.TestSongs testSong = testSongList[testSongCounter];
                            
                                for (int songCounter = 0; songCounter < songs.Length; songCounter++)
                                {

                                    Songs song = songs[songCounter];
                                    if (song.TestSongID == testSong.TestSongID)
                                    {
                                        for (int breakoutCounter = 0; breakoutCounter < song.Breakouts.Length; breakoutCounter++)
                                        {
                                            if (song.Breakouts[breakoutCounter].BreakoutID == 428006)
                                            {
                                                Console.WriteLine("dionx");
                                            }
                                            CMM.Test.TestScores.AddScores(project.ProjectID, song.Breakouts[breakoutCounter].BreakoutID, testSong.TestSongID, song.Breakouts[breakoutCounter].Scores[0], song.Breakouts[breakoutCounter].Scores[1], song.Breakouts[breakoutCounter].Scores[2], song.Breakouts[breakoutCounter].Scores[3], song.Breakouts[breakoutCounter].Scores[4], song.Breakouts[breakoutCounter].Scores[5], song.Breakouts[breakoutCounter].Scores[7], song.Breakouts[breakoutCounter].Scores[8], song.Breakouts[breakoutCounter].Scores[9]);
                                        }
                                        song.Checked = true;
                                    }
                                }
                                #endregion
                            }

                            #endregion
                        }
                    }
                    catch (Exception ex)
                    {
                        //if at anytime there was an error processing the file, 
                        //the whole process has to end
                        string errorMessage1 = "";
                        errorMessage1 = "There was a problem running the Analyst Process: " + ex.Message + "<br>";
                        errorMessage1 += songIDMessage;
                        return errorMessage1;
                    }

                    //let's clean up the TestSongs with the Medibase Song ID
                    CMM.SongSpinProcessing.SpinsToDate.UpdateDuplicateMediabase(project.ProjectID);

                    //if we got this far, then the analyst process has run, it's the other processes that might be having issues
                    project.Update("AnalystFileProcessed", 1);
                    project.Update("AnalystMessage", "getdate()");

                    #region
                    project.Update("ReportPostedDate", "getdate()");


                    bool updateReleaseData = true;
                    bool processMusicLab = true;

                    if (project.MusicLabDontProcess)
                    {
                        processMusicLab = false;
                    }

                    if (project.IsStealthProject)
                    {
                        updateReleaseData = false;
                    }

                    //do quinitiles - 3.18.19
                    //updated 11.7.19 - only do straight 20 percent on OMT
                    switch (salesOrder.ProjectTypeID)
                    {
                        case CMM.Globals.CALLOUT:
                            Test.TestData.UpdateQuintiles(project.ProjectID);

                            //DJR 7.25.22 - requested by Elizabetj
                            CMM.CalloutScreen.SendImplementationEmail(salesOrder.StationID);
                            numCallout++;
                            break;
                        case CMM.Globals.OMT:
                            if (project.QuintileSetupID > 0)
                            {
                                CMM.Quintile.QuintileSetup.ProcessProject(project.ProjectID, project.QuintileSetupID);
                            }
                            updateReleaseData = false;


                            //load the test data to make sure we have data
                            CMM.Test.TestData testData = new Test.TestData(project.ProjectID);

                            bool omtDataValid = true;
                            string omtDataValidMessage = "";

                            if (testData.songList.Length==0)
                            {
                                omtDataValid = false;
                                omtDataValidMessage = "There's a problem with the data.  NO SONGS were added to the system";
                                return omtDataValidMessage;
                            }

                            if (testData.testScores.Length == 0)
                            {
                                omtDataValid = false;
                                omtDataValidMessage = "There's a problem with the data.  NO SONG SCORESE were found<br>This usually means a bad data file.  Check With SAMMA";
                                return omtDataValidMessage;
                            }

                            if (omtDataValid)
                            {
                                //look for the OMT Zip file
                                ProcessOMTZipFile(analystStationName, project.ProjectID);

                                CMM.OMTSortSheet.CreateBreakoutWorksheet(project.ProjectID, 0, 0, 3);
                                CMM.OMTSortSheet.GenreSheet.BuildReport(project.ProjectID);
                            }


                            break;
                    }
                    #endregion

                    if (updateReleaseData)
                    {
                        project.Update("ReleaseData", 1);
                        project.Update("ReleaseDate", "getdate()");

                    }

                    //if we want to process NPG Toolkit
                    if (processMusicLab)
                    {                      
                        #region
                        //rest the project valuse
                        project.Update("MusicLabProcess", 1);
                        project.Update("MusicLabProcessSuccess", 0);
                        project.Update("MusicLabProcessMessage", "");
                        #endregion                        
                    } 


                    //looks like we got this far, so we should know if we have any issues            
                    return "";
                }

                catch (Exception ex)
                {
                    string errorMessagse2 = "";
                    errorMessagse2 = "Couldn't Find the file (" + ex.Message + ")";
                    return errorMessagse2;

                }
            }


            public static void ProcessOMTZipFile(string stationName, int projectID)
            {
                string uploadPath = AnalystFileUploadPath();
                FileInfo[] todaysFiles = new DirectoryInfo(uploadPath).EnumerateFiles().Where(x => x.Extension == ".zip").ToArray();
                string[] fileList = new string[todaysFiles.Length];
                string uploadProcessedFolder = uploadPath + "processed\\";

                try

                {
                    for (int counter = 0; counter < todaysFiles.Length; counter++)
                    {
                        FileInfo fileInfo = todaysFiles[counter];
                        string fileName = fileInfo.Name;

                        int findLocation = Functions.FindStringLocation(fileName, stationName);
                        if (findLocation >= 0)
                        {
                            //extract the file
                            bool success = CMM.RawDataFile.ExtractZipfile(fileInfo.FullName, projectID);
                            if (success)
                            {
                                CMM.RawDataFile.ProcessRawDataFile(projectID);
                                string copyTo = uploadProcessedFolder + fileName;
                                Functions.FileCopy(fileInfo.FullName, copyTo, true);
                            }
                        }
                    }
                }
                finally
                {

                }
               
            }
            public static void CheckIfSystemNeedsToRun()
            {
                //update the processing log timer
                GlobalSettings globalSettings = new GlobalSettings(229);
                //get the current time
                string dateTimeNow = DateTime.Now.ToString();

                //if we have a date time,, then we need to see iit's bben an hour
                if (!string.IsNullOrEmpty(globalSettings.GlobalSettingValue))
                {
                    //see if the time is in the past
                    int minuteDifference = Functions.cmm_dateDiff(dateTimeNow, globalSettings.GlobalSettingValue, "min");

                    //if >60 minutes then in the past so run
                    if (minuteDifference > 60)
                    {
                        //go ahead and re-start the process
                        ProcesssFiles();
                    }
                }
            }
            /*************************************************************************/
        }


    }
}
