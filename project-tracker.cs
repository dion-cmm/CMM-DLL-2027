using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace CMM
{
    public class ProjectTracker
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 247;
        /*************************************************************************/
        //****************************************************************************************************************
        public const int MasterTableID = 610;
        //****************************************************************************************************************

        /*************************************************************************/
        #region
        public int ProjectTrackerID = 0;
        public int MarketID = 0;
        public string ProjectTrackerText = "";
        public string DateArchived = "";
        public string ArchivedBy = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool HighPriority = false;
        public string StationCalls = "";

        public bool ValidRecord = false;
        public int PersonnelID = 0;
        
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public ProjectTracker() { }
        public ProjectTracker(int projectTrackerID)
        {
            string localFunction = "ProjectTracker()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ProjectTracker_Process";
                data.AddParam("@Type", "project-tracker-information");
                data.AddParam("@ProjectTrackerID", projectTrackerID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "ActionPlan.LoadRecord(" + function + ")";
            try
            {
                this.ProjectTrackerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTrackerID", function));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                this.ProjectTrackerText = DatabaseConnect.DataRowField(row, "ProjectTrackerText", function);
                this.DateArchived = DatabaseConnect.DataRowField(row, "DateArchived", function);
                this.ArchivedBy = DatabaseConnect.DataRowField(row, "ArchivedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", function);
                this.HighPriority = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HighPriority", function));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public void Add()
        {
            string localFunction = "ProjectTracker.Add()";

            DatabaseConnect data = new DatabaseConnect();
            CMM.Personnel personnel = new CMM.Personnel(this.PersonnelID);
            try
            {

                data.StoredProcedure = "ProjectTracker_Process";
                data.AddParam("@Type", "project-tracker-add");
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@UserName", this.AddedBy);
                //data.AddParam("@PersonnelID", this.PersonnelID);
                this.ProjectTrackerID = data.NewID(true);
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
        public static string Add(ProjectTracker projectTracker, bool sendEmail)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ProjectTracker.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //make sure the entered something
            if (string.IsNullOrEmpty(projectTracker.ProjectTrackerText))
            {
                string errorMessage = cmmApp.GetHelpText(3777);

                return CMM.JSON.jsonWrite(false, errorMessage);
            }

            CMM.Personnel personnel = new Personnel(projectTracker.PersonnelID);

            projectTracker.AddedBy = personnel.Name;
            projectTracker.Add();

            projectTracker.Update("ProjectTrackerText", projectTracker.ProjectTrackerText);
            projectTracker.Update("HighPriority", projectTracker.HighPriority);

            if (string.IsNullOrEmpty(projectTracker.StationCalls))
            {
                projectTracker.StationCalls = "N/A";
            }
            projectTracker.Update("StationCalls", projectTracker.StationCalls);


            //if send email
            if (sendEmail)
            {
                #region
                Email.SendNewProjectTrackerEmail(projectTracker.ProjectTrackerID, projectTracker.PersonnelID);
                #endregion
            }

            //return
            return CMM.JSON.jsonWrite(true, projectTracker.ProjectTrackerID.ToString());

        }
        

        public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Archive()
        {
            this.Update("DateArchived", "getdate()");
            this.Update("ArchivedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UnArchive()
        {
            this.Update("DateArchived", "");
            this.Update("ArchivedBy", "");
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ProjectTracker.MasterTableID, fieldName, this.ProjectTrackerID, fieldValue);
        }
        public static string Update(int projectTrackerID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ProjectTracker record = new ProjectTracker(projectTrackerID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string UpdateForm()
        {

            if (string.IsNullOrEmpty(this.ProjectTrackerText))
            {
                return CMM.JSON.jsonWrite(false, "Please enter some text");
            }


            this.Update("ProjectTrackerText", this.ProjectTrackerText);
            this.Update("StationCalls", this.StationCalls);
            this.Update("HighPriority", this.HighPriority);


            return CMM.JSON.jsonWrite(true, this.ProjectTrackerID.ToString());
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static ProjectTracker[] InitializeValidRecord(ProjectTracker[] reportList, bool validRecord = false)
        {
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                ProjectTracker projectTracker = reportList[counter];
                projectTracker.ValidRecord= validRecord;
            }

            return reportList;
        }
        public bool IsArchived()
        {
            bool isArchived = false;

            if (!string.IsNullOrEmpty(this.DateArchived))
            {
                isArchived = true;
            }

            return isArchived;
        }
        public static ProjectTracker[] ListByMarket(int marketID)
        {
            string localFunction = "ProjectTracker.ListByMarket()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ProjectTracker[] theList = new ProjectTracker[0];

            try
            {
                data.StoredProcedure = "ProjectTracker_Process";
                data.AddParam("@Type", "project-tracker-list-by-market");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new ProjectTracker[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ProjectTracker();
                    theList[counter].LoadRecord(row, localFunction);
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
        public static ProjectTracker[] FilterList(ProjectTracker[] reportList, int dateOption, string startDate, string recordTypeValue)
        {
            //make sure one of the record types is selected
            if (string.IsNullOrEmpty(recordTypeValue))
            {
                recordTypeValue = "0";
            }

            string[] recordTypeArray = Functions.Split(recordTypeValue);

            //make sure we havea  start date, though only need for DateOption = 1
            if (string.IsNullOrEmpty(startDate))
            {
                string todaysDate = Functions.Today();

                startDate = CMM.Functions.DateAdd(todaysDate, "y", -1);
            }

            //only if selected dates do we want to filter
            if (dateOption != 0)
            {
                for (int counter= 0; counter < reportList.Length; counter++)
                {
                    CMM.ProjectTracker projectTracker = reportList[counter];
                    projectTracker.ValidRecord = false; ;

                    string dateAdded = Functions.cmm_date(projectTracker.DateAdded);
                    int dateDiff = Functions.cmm_dateDiff(startDate, dateAdded, "d");

                    if (dateDiff <=0 )
                    {
                        projectTracker.ValidRecord = true;
                    }
                }

                reportList = Array.FindAll(reportList, x => x.ValidRecord);
            }

            //reset the ValidRecord
            reportList = ProjectTracker.InitializeValidRecord(reportList, false);

            for (int typeCounter = 0; typeCounter < recordTypeArray.Length; typeCounter++)
            {
                int recordType = Functions.cmm_cint(recordTypeArray[typeCounter]);

                for (int counter= 0; counter < reportList.Length; counter++)
                {
                    ProjectTracker projectTracker = reportList[counter];

                    string dateArchived = Functions.cmm_date(projectTracker.DateArchived);

                    switch (recordType)
                    {
                        case 0: //Non-Archived
                            if (string.IsNullOrEmpty(dateArchived))
                            {
                                projectTracker.ValidRecord = true;
                            }
                            break;
                        case 1: //archive
                            if (!string.IsNullOrEmpty(dateArchived))
                            {
                                projectTracker.ValidRecord = true;
                            }
                            break;
                    }
                }
               
                  
            }

            //filter out records
            reportList = Array.FindAll(reportList, x => x.ValidRecord);

            return reportList;

        }




        public class FollowUp
        {
            //****************************************************************************************************************
            public const int MasterTableID = 611;
            //****************************************************************************************************************

            /*************************************************************************/
            #region
            public int ProjectTrackerFollowUpID = 0;
            public int ProjectTrackerID = 0;
            public string ProjectTrackerFollowUpText = "";
            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";


            public bool ValidRecord = false;
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            #region
            public FollowUp() { }
            public FollowUp(int projectTrackerFollowUpID)
            {
                string localFunction = "ProjectTracker.FollowUp()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-followup-information");
                    data.AddParam("@ProjectTrackerFollowUpID", projectTrackerFollowUpID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, localFunction);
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
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ActionPlan.LoadRecord(" + function + ")";
                try
                {
                    this.ProjectTrackerFollowUpID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTrackerFollowUpID", function));
                    this.ProjectTrackerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTrackerID", function));
                    this.ProjectTrackerFollowUpText = DatabaseConnect.DataRowField(row, "ProjectTrackerFollowUpText", function);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            #region
            public void Add()
            {
                string localFunction = "ProjectTrackerFollowUp.Add()";
                int userID = Functions.ConnectUserID();
                CMM.Personnel personnel = new Personnel(userID);

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-followup-add");
                    data.AddParam("@ProjectTrackerID", this.ProjectTrackerID);
                    data.AddParam("@UserName", personnel.Name);
                    this.ProjectTrackerFollowUpID = data.NewID(true);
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
            public static string Add(int projectTrackerID = 0, string projectTrackerFollowUpText = "", bool sendEmail = false)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ProjectTracker.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                CMM.ProjectTracker.FollowUp followUp = new ProjectTracker.FollowUp();
                followUp.ProjectTrackerID = projectTrackerID;
                followUp.Add();

                followUp.Update("ProjectTrackerFollowUpText", projectTrackerFollowUpText);
               
                //if send email
                if (sendEmail)
                {
                    #region
                    int currentUserID = Functions.ConnectUserID();

                    Email.SendNewProjectTrackerFollowUpEmail(followUp.ProjectTrackerFollowUpID, currentUserID);

                    #endregion
                }

                return CMM.JSON.jsonWrite(true, followUp.ProjectTrackerFollowUpID.ToString());

            }
            public string Remove()
            {
                if (string.IsNullOrEmpty(this.DateRemoved))
                {
                    this.Update("DateRemoved", "getdate()");
                    this.Update("RemovedBy", Functions.CurrentUser());
                }
                return CMM.JSON.jsonWrite(true, "success");
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ProjectTracker.FollowUp.MasterTableID, fieldName, this.ProjectTrackerFollowUpID, fieldValue);
            }
            public static string Update(int projectTrackerFollowUpID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ProjectTracker.FollowUp record = new ProjectTracker.FollowUp(projectTrackerFollowUpID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            public string UpdateFromForm()
            {



                //this.Update("ProjectTrackerText", this.ProjectTrackerText);


                return CMM.JSON.jsonWrite(true, this.ProjectTrackerID.ToString());
            }
            #endregion
            /*************************************************************************/


            /*************************************************************************/
            public static ProjectTracker.FollowUp[] List(int projectTrackerID)
            {
                string localFunction = "ProjectTrackerFollowUp.List()";
                int numRows = 0;
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ProjectTracker.FollowUp[] theList = new ProjectTracker.FollowUp[0];

                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-followup-list");
                    data.AddParam("@ProjectTrackerID", projectTrackerID);
                    dt = data.GetData(true, localFunction);
                    numRows = dt.Rows.Count;
                    theList = new ProjectTracker.FollowUp[numRows];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ProjectTracker.FollowUp();
                        theList[counter].LoadRecord(row, localFunction);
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


        }

        public class FileLog
        {
            //****************************************************************************************************************
            public const int MasterTableID = 612;
            //****************************************************************************************************************

            /*************************************************************************/
            #region
            public int ProjectTrackerFileLogID = 0;
            public int ProjectTrackerID = 0;
            public string FileName = "";
            public string FileDescription = "";
            public int PersonnelFileDownloadID = 0;
            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";


            public bool ValidRecord = false;
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            #region
            public FileLog() { }
            public FileLog(int projectTrackerFileLogID)
            {
                string localFunction = "ProjectTracker.FileLog()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-filelog-information");
                    data.AddParam("@ProjectTrackerFileLogID", projectTrackerFileLogID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, localFunction);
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
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ProjectTrackerFileLog.LoadRecord(" + function + ")";
                try
                {
                    this.ProjectTrackerFileLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTrackerFileLogID", function));
                    this.ProjectTrackerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTrackerID", function));
                    this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", function));
                    this.FileName = DatabaseConnect.DataRowField(row, "FileName", function);
                    this.FileDescription = DatabaseConnect.DataRowField(row, "FileDescription", function);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }
            }
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            #region
            public void Add()
            {
                string localFunction = "ProjectTrackerFileLog.Add()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-filelog-add");
                    data.AddParam("@ProjectTrackerID", this.ProjectTrackerID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.ProjectTrackerFileLogID = data.NewID(true);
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
            public string Remove()
            {
                if (string.IsNullOrEmpty(this.DateRemoved))
                {
                    this.Update("DateRemoved", "getdate()");
                    this.Update("RemovedBy", Functions.CurrentUser());
                }
                return CMM.JSON.jsonWrite(true, "success");
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ProjectTracker.FileLog.MasterTableID, fieldName, this.ProjectTrackerFileLogID, fieldValue);
            }
            public static string Update(int projectTrackerFileLogID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ProjectTracker.FileLog record = new ProjectTracker.FileLog(projectTrackerFileLogID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
          
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            public static ProjectTracker.FileLog[] List(int projectTrackerID)
            {
                string localFunction = "ProjectTrackerFileLog.List()";
                int numRows = 0;
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ProjectTracker.FileLog[] theList = new ProjectTracker.FileLog[0];

                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-filelog-list");
                    data.AddParam("@ProjectTrackerID", projectTrackerID);
                    dt = data.GetData(true, localFunction);
                    numRows = dt.Rows.Count;
                    theList = new ProjectTracker.FileLog[numRows];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ProjectTracker.FileLog();
                        theList[counter].LoadRecord(row, localFunction);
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



            /*************************************************************************/
            public string GetDownloadLink()
            {
                string link = "";

                if (this.PersonnelFileDownloadID > 0)
                {
                    CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                    link = fileDownloadLog.CreateDownloadLink(CMM.FileDownloadLog.DOWNLOAD_TYPE_ICON);
                }

                return link;
            }

            public static string UploadFilePath(int projectTrackerID)
            {
                string path = GlobalSettings.GetValue(396);
                Functions.DirectoryCreate(path);

                path += projectTrackerID + "\\";
                Functions.DirectoryCreate(path);

                return path;
            }
        
            public static string UploadFile()
            {
                string fileDescription = Functions.FormData("FileDescription");
                int projectTrackerID = Functions.FormDataNumber("ProjectTrackerID");
                string uploadPath = UploadFilePath(projectTrackerID);

                int uploadFileCounter = 0;
                System.Web.HttpFileCollection fileCollection = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int fileCounter = 0; fileCounter < fileCollection.Count; fileCounter++)
                {
                    System.Web.HttpPostedFile uploadedFile = fileCollection[fileCounter];

                    if (uploadedFile.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(uploadedFile.FileName);
                        fileName = Functions.CleanFileNameForDownload(fileName);

                        string fullPath = uploadPath + fileName;
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            uploadedFile.SaveAs(fullPath);

                            ProjectTracker.FileLog addFile = new ProjectTracker.FileLog();
                            addFile.ProjectTrackerID = projectTrackerID;
                            addFile.Add();
                            addFile.FileDescription = fileDescription;
                            addFile.Update("FileDescription", addFile.FileDescription);

                            addFile.FileName = fileName;
                            addFile.Update("FileName", addFile.FileName);

                            //add download log
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);

                            fileDownloadLog.FileName = projectTrackerID + "//" + fileName;
                            fileDownloadLog.Update("FileName", fileDownloadLog.FileName);
                            
                            fileDownloadLog.CriticalMassMediaAppID = ProjectTracker.CriticalMassMediaAppID;
                            fileDownloadLog.Update("CriticalMassMediaAppID", fileDownloadLog.CriticalMassMediaAppID);

                            addFile.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                            uploadFileCounter++;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (uploadFileCounter > 0)
                {
                    return CMM.JSON.jsonWrite(true, "File Uploaded Success");
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "Upload Failed");
                }
            }


        }

        public class Email
        {
            public static string WriteLogInformation(ProjectTracker projectTracker)
            {
                string logInformation = "";

                logInformation = Functions.cmm_text(projectTracker.ProjectTrackerText);

                if (projectTracker.StationCalls != "N/A")
                {
                    logInformation += "<br>";
                    logInformation += "<strong>Station: </strong>" + projectTracker.StationCalls;
                }


                return logInformation;
            }
            public static string GetEmailList(int marketID)
            {
                string emaillist = "";

                string evppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(0, 0, marketID, "EVPP", "id");
                string svppList = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(0, 0, marketID, "SVPP", "id");

                string[] evppArray = Functions.Split(evppList);
                string[] svppArray = Functions.Split(svppList);

                for (int counter = 0; counter < evppArray.Length; counter++)
                {
                    int personnelID = Functions.cmm_cint(evppArray[counter]);
                    if (personnelID > 0)
                    {
                        CMM.Personnel personnel = new CMM.Personnel(personnelID);
                        if (!string.IsNullOrEmpty(personnel.Email))
                        {
                            if (!string.IsNullOrEmpty(emaillist))
                            {
                                emaillist += ";";
                            }

                            emaillist += personnel.Email;
                        }
                    }
                }

                for (int counter = 0; counter < svppArray.Length; counter++)
                {
                    int personnelID = Functions.cmm_cint(svppArray[counter]);
                    if (personnelID > 0)
                    {
                        CMM.Personnel personnel = new CMM.Personnel(personnelID);
                        if (!string.IsNullOrEmpty(personnel.Email))
                        {
                            if (!string.IsNullOrEmpty(emaillist))
                            {
                                emaillist += ";";
                            }

                            emaillist += personnel.Email;
                        }
                    }
                }

                return emaillist;
            }
            public static void SendNewProjectTrackerEmail(int projectTrackerID, int personnelID)
            {
                CMM.ProjectTracker projectTracker = new ProjectTracker(projectTrackerID);

                CMM.Market cmmMarket = new CMM.Market(projectTracker.MarketID);
                CMM.Personnel personnel = new Personnel(personnelID);

                string emailList = GetEmailList(projectTracker.MarketID);

                CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 329);
                email.From = personnel.Email;
                email.To = emailList;
                email.Subject = Functions.cmm_replace(email.Subject, "[MARKET]", cmmMarket.MarketName);

                if (projectTracker.HighPriority)
                {
                    email.Subject += " - High Priority";
                }
                email.Message = Functions.cmm_replace(email.Message, "[MARKET]", cmmMarket.MarketName);
                email.Message = Functions.cmm_replace(email.Message, "[ENTERED_BY]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[LOG_INFORMATION]", WriteLogInformation(projectTracker));
                email.CriticalMassMediaAppID = ProjectTracker.CriticalMassMediaAppID;
                email.HighPriority = projectTracker.HighPriority;
                email.Send();

            }
            public static void SendNewProjectTrackerFollowUpEmail(int projectTrackerFollowUpID, int personnelID)
            {
                CMM.ProjectTracker.FollowUp followUp = new FollowUp(projectTrackerFollowUpID);
                CMM.ProjectTracker projectTracker = new ProjectTracker(followUp.ProjectTrackerID);
                CMM.Market cmmMarket = new CMM.Market(projectTracker.MarketID);
                CMM.Personnel personnel = new Personnel(personnelID);

                string emailList = GetEmailList(projectTracker.MarketID);

                CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 330);
                email.From = personnel.Email;
                email.To = emailList;
                email.Subject = Functions.cmm_replace(email.Subject, "[MARKET]", cmmMarket.MarketName);
                email.Message = Functions.cmm_replace(email.Message, "[LOG_INFORMATION]", Functions.cmm_text(projectTracker.ProjectTrackerText));
                email.Message = Functions.cmm_replace(email.Message, "[ADDED_BY]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[FOLLOW_UP_TEXT]", Functions.cmm_text(followUp.ProjectTrackerFollowUpText));
                email.CriticalMassMediaAppID = ProjectTracker.CriticalMassMediaAppID;
                email.Send();

            }

        }
        public class Excel
        {
            /*************************************************************************/
            public const int CriticalMassMediaAppID = 251;
            /*************************************************************************/

            public static string GetFullNamePath(int personnelID, string marketName)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ProjectTracker.Excel.CriticalMassMediaAppID);

                string fullPath = "";
                try
                {
                    /*create teh folder/file structure for the report*/

                    string folderPath = "";
                    folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string excelFileName = "ProjectTracker_";
                    excelFileName += marketName;
                    excelFileName += "_" + Functions.DateTimeStamp() + ".xlsx";

                    excelFileName = Functions.CleanFileNameForDownload(excelFileName);

                    fullPath = folderPath + excelFileName;
                }
                catch
                {
                }

                return fullPath;
            }


            public static FileDownloadLog CreateSingleExcelFile(int projectTrackerID)
            {
                CMM.ProjectTracker projectTracker = new ProjectTracker(projectTrackerID);

                CMM.ProjectTracker[] projectTrackerList = new ProjectTracker[1];
                projectTrackerList[0] = projectTracker;

                return CreateExcelFile(projectTracker.MarketID, projectTrackerList);

            }
            public static FileDownloadLog CreateExcelFile(int marketID, ProjectTracker[] projectTrackerList)
            {
                //get the app help list
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ProjectTracker.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                //get user id
                int userID = Functions.ConnectUserID();

                //get the market
                CMM.Market cmmMarket = new Market(marketID);

                //initialize variables
                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog();

                //create the file name and download id and lable (specific if a projecT)
                #region
                string fullFileName = CMM.ProjectTracker.Excel.GetFullNamePath(userID, cmmMarket.MarketName);
                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFileName, false);

                string fileName = CMM.Functions.GetFileName(cmmExcel.SaveFileName);
                fileDownloadLog = CMM.FileDownloadLog.Add(userID); ;
                fileDownloadLog.Update("CriticalMassMediaAppID", CMM.ProjectTracker.Excel.CriticalMassMediaAppID);
                fileDownloadLog.Update("FileName", fileName);
                #endregion


                //build the header column
                #region              
                int columnIndex = -1;


                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3826, false), "text", 80); //date added

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3827, false), "text", 1503); //added by

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, cmmApp.GetHelpText(3828, false), "text", 400); //text

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up\nDate", "date", 80);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up\nAdded By", "name", 150);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Follow-Up Information", "", 400);
                #endregion


                int rowCounter = 0;
                for (int counter = 0; counter < projectTrackerList.Length; counter++)
                {
                    CMM.ProjectTracker projectTracker = projectTrackerList[counter];
                    CMM.ProjectTracker.FollowUp[] followUpList = ProjectTracker.FollowUp.List(projectTracker.ProjectTrackerID);

                    rowCounter++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, CMM.Functions.cmm_date(projectTracker.DateAdded), "date"); //date added

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, projectTracker.AddedBy, "name"); //added by

                    columnIndex++;
                    cmmExcel.WriteCellData(rowCounter, columnIndex, projectTracker.ProjectTrackerText, "text"); //log information

                    int followUpStarterColummn = columnIndex;
                    for (int followUpCounter = 0; followUpCounter < followUpList.Length; followUpCounter++)
                    {
                        CMM.ProjectTracker.FollowUp followUp = followUpList[followUpCounter];
                        columnIndex = followUpStarterColummn;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, CMM.Functions.cmm_date(followUp.DateAdded), "date"); //date added

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, followUp.AddedBy, "name"); //added by

                        columnIndex++;
                        cmmExcel.WriteCellData(rowCounter, columnIndex, followUp.ProjectTrackerFollowUpText, "text"); //log information

                        //blank line
                        rowCounter++;

                    }

                    //blank line
                    rowCounter++;
                }


                cmmExcel.Save();

                return fileDownloadLog;


            }
        }
        //****************************************************************************************************************
        //****************************************************************************************************************
        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ProjectTracker.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }

                #endregion


                //if they have global access the have access to everything
                if ((personnel.ProjectTrackerAccess) || (personnel.ProjectTrackerAllAccess) || (personnel.GlobalAccess))
                {
                   // return true;
                }

                //this is temporary
                if ((personnel.ProjectTrackerAccess))
                {
                     return true;
                }
                return false;
            }

            public static Market[] GetMarketList(Personnel personnel)
            {

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList();

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, false);

                //return the list
                return filteredMarketList;
            }

            public static Market[] GetAvailableMarketList()
            {
                //this gets all the available markets that currently have a report
                string localFunction = "ProjectTracker.GetAvailableMarketList";

                Market[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ProjectTracker_Process";
                    data.AddParam("@Type", "project-tracker-market-list");
                    dt = data.GetData(true, localFunction);
                    marketList = new Market[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        marketList[counter] = new Market();
                        marketList[counter].LoadRecord(row);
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
                return marketList;
            }
        }
    }
}
