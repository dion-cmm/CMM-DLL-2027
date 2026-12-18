using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class WorkFlow
    {

        public static void CleanUpFile(string folderPath)
        {
            // Recursively get file names for all files in a directory.
            // ... Use EnumerateFiles to accommodate large result count.
            int numFiles = 0;
            foreach (string file in Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories))
            {
                FileInfo fileInfo = new FileInfo(file);
           
                bool removeFolder = false;

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Abscribe"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_Abscribe"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_Abscribe"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Ascribe"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_Ascribe"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_Ascribe"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Analyst Data"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_Analyst Data"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_Analyst Data"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "MScore"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_MScore"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_MScore"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Steve Casey (csv)"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_Steve Casey (csv)"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_Steve Casey (csv)"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "MusicLab"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_MusicLab"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_MusicLab"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "XML Files"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_XML Files"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_XML Files"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "SongPredictor"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_SongPredictor"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_SongPredictor"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Cornerstone"))
                {
                    removeFolder = true;
                }

                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "Cornerstone"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_Cornerstone"))
                {
                    removeFolder = true;
                }
                if (Functions.cmm_stringExists(fileInfo.DirectoryName, "xx_xx_Cornerstone"))
                {
                    removeFolder = true;
                }
                if (removeFolder)
                {
                  
                    Functions.RemoveDirectory(fileInfo.DirectoryName, true);
                }
                else
                {
                    numFiles++;

                }

            }
        }


        public static void CleanUpNew(string folderPath)
        {
            CMM.Functions.cmm_write(folderPath,false,true);
            
            string[] dirs = Directory.GetDirectories(folderPath);

            foreach (string dir in dirs)
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(dir);

                //to the recursion
                CleanUpNew(directoryInfo.FullName);

                int numFiles = CleanUpFileCount(directoryInfo.FullName);
                if (numFiles == 0)
                {
                    string fullDirectoryName = directoryInfo.FullName;

                    string directoryName = directoryInfo.Name;                   

                    fullDirectoryName = Functions.cmm_replace(fullDirectoryName, directoryName, "");
                    directoryName = "xx_" + directoryName;

                    string newDirectoryName = fullDirectoryName + directoryName;
                    Functions.MoveFolder(directoryInfo.FullName, newDirectoryName);
                }

            }
        }

        public static int CleanUpFileCount(string folderPath)
        {
            int numFiles = 0;
            foreach (string file in Directory.EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories))
            {
                FileInfo fileInfo = new FileInfo(file);
                numFiles++;

            }
            return numFiles;
        }
        public class Files
        {
            public string FileName = "";
            public string FullPath = "";


           
        }
        public class Directories
        {
             public string DirectoryPath = "";
             public string DirectoryName = "";
            public Directories[] SubDirectories = null;
            public WorkFlow.Files[] Files = null;

        }
        public class Folders
        {
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public const int MasterTableID = 241;
            public int WorkFlowFolderID = 0;
            public string FolderName = "";
            public bool HideFromWorkFlow = false;

            public string DateAdded = "";
            public string AddedBy = "";

            //for rendering 1.20.26
            public CMM.FieldDataRendering FieldDataRendering = null;


            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             


            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public Folders() { }
            public Folders(int workFlowFolderID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-folder-information");
                    data.AddParam("@WorkFlowFolderID", workFlowFolderID);
                    dt = data.GetData(true, "WorkFlow.Folders()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "WorkFlow.Folders()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("WorkFlow.Folders()", Functions.WebsiteRootLocation());
                    log.AddNote("WorkFlowFolderID", workFlowFolderID);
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
                    this.WorkFlowFolderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WorkFlowFolderID", function));
                    this.FolderName = DatabaseConnect.DataRowField(row, "FolderName", function);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.HideFromWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromWorkFlow", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("WorkFlow.Folders.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(Folders.MasterTableID, fieldName, this.WorkFlowFolderID, fieldValue,trackChanges);
            }
            public static void Update(int workFlowFolderID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                Folders folder = new Folders(workFlowFolderID);
                folder.Update(fieldName, fieldValue, trackChanges);
            }                      
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                if (string.IsNullOrEmpty(this.FolderName))
                {
                    return CMM.JSON.jsonWrite(false, "Enter a Folder Name");
                }

                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-folder-add");
                    data.AddParam("@FolderName", this.FolderName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.WorkFlowFolderID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("WorkFlow.Folder.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, this.WorkFlowFolderID.ToString());


            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //***************************************************************
            // Get The Rendered Data
            //***************************************************************
            #region
            public string RenderField(string fieldName)
            {
                //***************************************************************
                // If the FieldDataRendering class isn't loaded then load values
                //***************************************************************
                if (this.FieldDataRendering == null)
                {
                    this.FieldDataRendering = new FieldDataRendering();
                }

                //***************************************************************
                // let's get the field name, if it's numeric, then that's the ID
                //***************************************************************
                int fieldID = Functions.cmm_cint(fieldName);
                if (fieldID == 0)
                {
                    fieldID = AdminField.GetFieldID(CMM.WorkFlow.Folders.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
                }

                //***************************************************************
                // Let's render the data
                //***************************************************************
                string renderValue = RenderField(fieldID);

                return renderValue;
            }
            public string RenderField(int fieldID, string fieldName = "")
            {
                //***************************************************************
                // If the FieldDataRendering class isn't loaded then load values
                //***************************************************************
                if (this.FieldDataRendering == null)
                {
                    this.FieldDataRendering = new FieldDataRendering();
                }

                //***************************************************************
                // Get the rendered value
                //***************************************************************
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.WorkFlowFolderID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static CMM.WorkFlow.Folders[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Folders[] theList = new Folders[0];
                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-folder-list");
                    dt = data.GetData(true, "WorkFlow.Folders.List");
                    theList = new Folders[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Folders();
                        theList[counter].LoadRecord(row, "WorkFlow.Folders.List");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("WorkFlow.Folders.List", Functions.WebsiteRootLocation());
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
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        }
        public class HideProjects
        {
            private int MasterTableID = 0;
            

            public int WorkFlowHideID = 0;
            public int PersonnelID = 0;
            public int SalesOrderID = 0;
            public int ProjectID = 0;
            public bool HideProject = false;
            public bool ExcludeProject = false;

            public HideProjects()
            {

            }
            public HideProjects(int userID, int salesOrderID, int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-information");
                    data.AddParam("@UserID", userID);
                    data.AddParam("@SalesOrderID", salesOrderID);
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, "HideProjects.Load()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "HideProjects.Load()");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("HideProjects.Load()", Functions.WebsiteRootLocation());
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
            public HideProjects(int workFlowHideID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-information");
                    data.AddParam("@WorkFlowHideID", workFlowHideID);
                    dt = data.GetData(true, "HideProjects.Load()");
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "HideProjects.Load()");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("HideProjects.Load()", Functions.WebsiteRootLocation());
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
                    this.WorkFlowHideID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WorkFlowHideID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.HideProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideProject", function));
                    this.ExcludeProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExcludeProject", function));

                }
                catch (Exception ex)
                {
                    Log log = new Log("WorkFlow.HideProjects.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static HideProjects[] ListByProject(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                HideProjects[] theList = new HideProjects[0];
                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-by-project");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, "WorkFlow.HideProjects.ListByProject");
                    theList = new HideProjects[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new HideProjects();
                        theList[counter].LoadRecord(row, "WorkFlow.HideProjects.ListByProject");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("WorkFlow.HideProjects.ListByProject", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return theList;
            }
            public static HideProjects[] ListByUser(int userID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                HideProjects[] theList = new HideProjects[0];
                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-by-user");
                    data.AddParam("@UserID", userID);
                    dt = data.GetData(true, "WorkFlow.HideProjects.ListByUser");
                    theList = new HideProjects[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new HideProjects();
                        theList[counter].LoadRecord(row, "WorkFlow.HideProjects.ListByUser");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("WorkFlow.HideProjects.ListByUser", Functions.WebsiteRootLocation());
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
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                
                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-add");
                    data.AddParam("@UserID", this.PersonnelID);
                    data.AddParam("@SalesOrderID", this.SalesOrderID);
                    data.AddParam("@ProjectID", this.ProjectID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.WorkFlowHideID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("HideProjects.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                


            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WorkFlowHideID, fieldValue);
            }
            public static void Update(int workFlowHideID, string fieldName, object fieldValue, bool trackChanges = false)
            { 
                HideProjects field = new HideProjects(workFlowHideID);
                field.Update(fieldName, fieldValue, trackChanges);
            }
           
            public  string Remove()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    
                    data.StoredProcedure = "WorkFlow_Processes";
                    data.AddParam("@Type", "workflow-hidden-projects-remove");
                    data.AddParam("@WorkFlowHideID", this.WorkFlowHideID );
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("HideProjects.Remove()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return JSON.jsonWrite(true, "success");
            }

            public static string HideProjectProcess()
            {
                int userID = Functions.cmm_cint(Functions.FormData("UserID"));
                int salesOrderID = Functions.cmm_cint(Functions.FormData("SalesOrderID"));
                int projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
                bool hideProject = Functions.cmm_cbool(Functions.FormData("HideProject"));

                //see if we have one
                HideProjects project = new HideProjects(userID, salesOrderID, projectID);

                //if we have one
                if (project.WorkFlowHideID == 0)
                {
                    project.PersonnelID = userID;
                    project.SalesOrderID = salesOrderID;
                    project.ProjectID = projectID;
                    project.Add();
                }

                project.Update("HideProject", Functions.CBoolToNumber(hideProject));

                project = new HideProjects(project.WorkFlowHideID);
                if ((!project.ExcludeProject) & (!project.HideProject))
                {
                    project.Remove();
                }

                return JSON.jsonWrite(true, "success");
            }

            public static string ExcludeProjectProcess()
            {
                int userID = Functions.cmm_cint(Functions.FormData("UserID"));
                int salesOrderID = Functions.cmm_cint(Functions.FormData("SalesOrderID"));
                int projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
                bool excludeProject = Functions.cmm_cbool(Functions.FormData("HideProject"));

                //see if we have one
                HideProjects project = new HideProjects(userID, salesOrderID, projectID);

                //if we have one
                if (project.WorkFlowHideID == 0)
                {
                    project.PersonnelID = userID;
                    project.SalesOrderID = salesOrderID;
                    project.ProjectID = projectID;
                    project.Add();
                }

                project.Update("ExcludeProject", Functions.CBoolToNumber(excludeProject));

                project = new HideProjects(project.WorkFlowHideID);
                if ((!project.ExcludeProject) & (!project.HideProject))
                {
                    project.Remove();
                }

                return JSON.jsonWrite(true, "success");
            }

        }
        public class Report:Project
        {
             
            public string OMTChecklistNotes = "";
            public string OMTChecklistNotesDate = "";

            public Report() { }

            public static Report[] List()
            {
                int counter = 0;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Report[] list = null;

                
                data.StoredProcedure = "OMT_Checklist_Process";
                data.AddParam("@Type", "omt-checklist-list");
                dt = data.GetData(true, "OMTCheckList.Load");
                list = new Report[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Report();
                    list[counter].ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", "CMM.Reports.OMTCheckList.Load"));
                    list[counter].OMTChecklistNotes = DatabaseConnect.DataRowField(row, "Note", "CMM.Reports.OMTCheckList.Load");
                    list[counter].OMTChecklistNotesDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateNotesAdded", "CMM.Reports.OMTCheckList.Load"));

                    counter++;
                }

                return list;
            }

           
        }
        public static bool Access(int personnelID, Personnel personnel = null)
        {
            if (personnel == null)
            {
                personnel = new Personnel(personnelID);
            }
            

            Station[] reportList = PermissionList(personnelID);

            if (reportList.Length > 0)
            {
                return true;
            }

            return false;
        }
        public static Station[] PermissionList(int personnelID)
        {
            //*DION??
            Personnel personnel = new Personnel(personnelID);

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            int allAccess = 0;
            

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "SVPPTool_Process";
                data.AddParam("@Type", "svpp-station-permission-list");
                data.AddParam("@AllAccess", allAccess);
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, "WorkFlow.PermissionList");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("WorkFlow.PermissionList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return list;
        }
        public static string CreatePath(Project project, string specialPath = "", bool creatFolders = true)
        {
            string finalPath = "";
           
            //make sure there is ap roject
            if (project.ProjectID == 0)
            {
                return "";
            }

            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            //don't include FocusGroup projects other than Screener
            //so find the screener project
            if ((project.FocusGroupMODGuide) || ( project.FocusGroupQualifierProject))
            {
                int projectID = salesOrder.GetScreenerSurveyProjectID();
                project = new Project(projectID);
            }

            Station station = new Station(salesOrder.StationID);
            Market market = new Market(salesOrder.MarketID);
            ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);
            Years year = new Years(salesOrder.Year);

            //let's figure out if we don't want to even create the folders
            #region
            //if we want to hide it from workflow for any of the options, then return nothing
            if ((project.HideInWorkFlow) || (salesOrder.HideInWorkflow) || (station.HideInWorkFlow) || (market.HideInWorkFlow) || (projectType.HideInWorkFlow) || (year.HideInWorkFlow))
            {
                return "";
            }

            //If we don't have a market name, then let's move on
            if (string.IsNullOrEmpty(market.WorkFlowMarketName) || (market.MarketID == 0) || (station.StationID == 0) || (projectType.ProjectTypeID == 0) || (string.IsNullOrEmpty(year.Year.ToString())))
            {               
                return "";
            }
            
            #endregion

            try
            {                
              
                //store the current work flow path
                string currentWorkFlowPath = project.CurrentWorkFlowPath;
               
                //get the default folderlist
                Folders[] folderList = Folders.List();

                //initialize path
                finalPath = Globals.WorkFlowPath();

                //market name
                finalPath += market.WorkFlowMarketName + "\\";
                finalPath = Functions.cmm_replace(finalPath, "/", "_");

                //station name
                finalPath += station.StationName + "\\";
                finalPath = Functions.cmm_replace(finalPath, "/", "_");
               
                //year
                finalPath += salesOrder.Year + "\\";
                finalPath = Functions.cmm_replace(finalPath, "/", "_");

                //projecttype
                finalPath += projectType.ProjectTypeName + "\\";
                finalPath = Functions.cmm_replace(finalPath, "/", "_");

                //now create the folder
                CMM.Functions.DirectoryCreate(finalPath);

                if (!string.IsNullOrEmpty(project.ProjectNameFull))
                {
                    string projectPath = finalPath + project.ProjectNameFull + "\\";
                    string nickNamePath = finalPath + project.ProjectNameFull + " - " + project.ProjectNameFull + "\\";

                    //see if folder exists, with just the project ID
                    //if it does then we want to check
                    //if we have the nickname field
                    if (Functions.DirectoryExists(projectPath))
                    {
                        //if the project nickname isn't blank
                        if (!string.IsNullOrEmpty(project.ProjectNameFull) & ((project.ProjectNameFull != project.ProjectNameFull)))
                        {
                            //rename folder

                            Functions.DirectoryRename(projectPath, nickNamePath);
                            finalPath = nickNamePath + "\\";
                        }
                        else
                        {
                            finalPath = projectPath;
                        }
                    }
                    else //the project path doesn't exists
                    {
                        //check if the nickname path already exists
                        if (Functions.DirectoryExists(nickNamePath))
                        {
                            finalPath = nickNamePath;
                        }
                        else
                        {
                            //let's see if a folder with the projectID and somenickname exists
                            //get the directory list in the sales order folder
                            Directories[] directoryList = GetDirectoryList(finalPath);

                            bool directoryRenamed = false;
                            if (directoryList != null)
                            {
                                for (int counter = 0; counter < directoryList.Length; counter++)
                                {
                                    #region
                                    Directories directory = directoryList[counter];
                                    if (Functions.cmm_stringExists(directory.DirectoryName, project.ProjectNameFull))
                                    {

                                        Functions.DirectoryRename(directory.DirectoryPath, nickNamePath);
                                        finalPath = nickNamePath;
                                        directoryRenamed = true;
                                        break;
                                    }
                                    #endregion
                                }
                            }
                            if (!directoryRenamed)
                            {
                                //if the folder doesn't exists
                                //if the project nickname isn't blank
                                if (!string.IsNullOrEmpty(project.ProjectNameFull) & ((project.ProjectNameFull != project.ProjectNameFull)))
                                {
                                    //rename folder
                                    string newCheckProjectPath = finalPath + project.ProjectNameFull + " - " + project.ProjectNameFull + "\\";
                                    finalPath = newCheckProjectPath;
                                }
                                else
                                {
                                    finalPath = projectPath;
                                }
                            }



                        }

                    }

                    finalPath = Functions.cmm_replace(finalPath, "/", "_");
                    if (creatFolders)
                    {
                        Functions.DirectoryCreate(finalPath);
                    }

                    for (int counter = 0; counter < folderList.Length; counter++)
                    {
                        #region
                        Folders folder = folderList[counter];
                        if (!folder.HideFromWorkFlow)
                        {

                            //create sub folders
                            if (!string.IsNullOrEmpty(folder.FolderName))
                            {
                                string subFolder = finalPath + folder.FolderName;
                                if (creatFolders)
                                {
                                    Functions.DirectoryCreate(subFolder);
                                }
                            }
                        }

                        #endregion
                    }

                    if (!string.IsNullOrEmpty(specialPath))
                    {
                        finalPath += specialPath + "\\";
                        if (creatFolders)
                        {
                            Functions.DirectoryCreate(finalPath);
                        }
                        return finalPath;
                    }
                }
                
            }
            catch (Exception ex)
            {

                Log log = new Log("WorkFlow.CreatePath", Functions.WebsiteRootLocation());

                log.AddNote("Error", ex.Message);
                log.sendEmail = false;
                log.ErrorLog();
                
            }

            return finalPath;


        }
        public static string ConvertToLink(Files file)
        {
            string link = "";

            link = Functions.cmm_replace(file.FullPath, Globals.WorkFlowPath(), "");

            link = "<a target =\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-Workflow/" + link + "\">" + file.FileName + "</a>";
            return link;

        }
        public static string ConvertToLink(string file)
        {
            string link = "";

            link = Functions.cmm_replace(file, Globals.WorkFlowPath(), "");

            link = "<a target =\"_blank\" href=\"file://" + file + "\" class=\"btn btn-sm btn-primary\">Open Folder</a>";
            return link;

        }
        public static WorkFlow.Files[] GetFileList(string path)
        {
            // Put all file names in root directory into array.
            string[] fileListString = Directory.GetFiles(path);
            Files[] fileList = null;

            fileList = new Files[fileListString.Length];

            for (int counter = 0; counter < fileListString.Length; counter++)
            {
                fileList[counter] = new Files();
                FileInfo file = new FileInfo(fileListString[counter]);

                fileList[counter].FullPath = file.FullName;
                fileList[counter].FileName = file.Name;
            }
           

            return fileList;
        }
        public static WorkFlow.Directories[] GetDirectoryList(SalesOrder salesOrder, Project project =null, string directoryPath = "")
        {
            //*dion - remove salesOrder
            Directories[] masterList = null;

            //don't include FocusGroup projects other than Screener
            if ((project.FocusGroupMODGuide) || (project.FocusGroupQualifierProject))
            {
                SalesOrder tempSalesOrder = new SalesOrder(project.SalesOrderID);
                int screenerProjectID = tempSalesOrder.GetScreenerSurveyProjectID();
                project = new Project(screenerProjectID);                
            }
                        
            string workFlowPath = WorkFlow.CreatePath(project);

            if (string.IsNullOrEmpty(workFlowPath))
            {
                masterList = new Directories[0];
                return masterList;
            }
            string[] directoryList = null;
            string checkPath = "";

            //check 
            if (string.IsNullOrEmpty(directoryPath))
            {
                checkPath = workFlowPath;
            }

            else
            {
                checkPath = directoryPath;
            }



            // Put all file names in root directory into array.
            directoryList = Directory.GetDirectories(checkPath);

            if (directoryList.Length == 0)
            {
                return null;
            }

            masterList = new Directories[directoryList.Length];

            for (int counter = 0; counter < directoryList.Length; counter++)
            {
                masterList[counter] = new Directories();

                DirectoryInfo di = new DirectoryInfo(directoryList[counter]);

                masterList[counter].DirectoryPath = directoryList[counter];
                masterList[counter].DirectoryName = di.Name;
                masterList[counter].SubDirectories = GetDirectoryList(salesOrder, project, masterList[counter].DirectoryPath);
                masterList[counter].Files = GetFileList(masterList[counter].DirectoryPath);

            }
            


            return masterList;
        }

        public static string GetSalesOrderPath(int salesOrderID)
        {
            string salesOrderPath = "";
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            Station station = new Station(salesOrder.StationID);
            ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);
            Market market = new Market(station.MarketID);

            //initialize path
            salesOrderPath = Globals.WorkFlowPath();

            //market name
            salesOrderPath += market.WorkFlowMarketName + "\\";
            salesOrderPath = Functions.cmm_replace(salesOrderPath, "/", "_");

            //station name
            salesOrderPath += station.StationName + "\\";
            salesOrderPath = Functions.cmm_replace(salesOrderPath, "/", "_");

            //year
            salesOrderPath += salesOrder.Year + "\\";
            salesOrderPath = Functions.cmm_replace(salesOrderPath, "/", "_");

            //projecttype
            salesOrderPath += projectType.ProjectTypeName + "\\";
            salesOrderPath = Functions.cmm_replace(salesOrderPath, "/", "_");

            return salesOrderPath;
        }
        public static WorkFlow.Directories[] GetDirectoryList(string directoryPath)
        {
            Directories[] masterList = null;
            string[] directoryList = null;
            try
            {
                directoryList = Directory.GetDirectories(directoryPath);

                if (directoryList.Length == 0)
                {
                    return null;
                }

                masterList = new Directories[directoryList.Length];

                for (int counter = 0; counter < directoryList.Length; counter++)
                {
                    masterList[counter] = new Directories();

                    DirectoryInfo di = new DirectoryInfo(directoryList[counter]);

                    masterList[counter].DirectoryPath = directoryList[counter];
                    masterList[counter].DirectoryName = di.Name;
                }
            }
            catch (Exception ex)
            {
                Functions.SendErrorMessage("CMM.Workflow.GetDirectoryListing", ex.Message);
            }
            return masterList;
        }
        public static string WriteFolderStructure(Directories[] directoryList, int level = 0, string dirDiv = "")
        {
            string writeDirectory = "";

            if (directoryList == null)
            {
                return "";
            }           
            
            level++;
            for (int counter = 0; counter < directoryList.Length; counter++)
            {
                string currentDirDiv = "";

                if (string.IsNullOrEmpty(dirDiv))
                {
                    dirDiv = "dir_0";
                }

                currentDirDiv = dirDiv +  "_" + counter;

                Directories directory = directoryList[counter];
                string writeSpace = "";

                for (int indentCounter = 0; indentCounter < level; indentCounter++)
                {
                    writeSpace += "&nbsp;&nbsp;&nbsp;&nbsp;";
                }

                if (directory.Files.Length > 0)
                {
                    writeDirectory += writeSpace + "<span id=\"" + currentDirDiv + "\"><span id=\"" + currentDirDiv + "_open\" class=\"pointer bi bi-folder2-open\" style=\"display: none;\" onClick=\"salesOrderWorkFlowFolderShowHide('" + currentDirDiv + "', 'close');\" ></span><span id=\"" + currentDirDiv + "_close\" class=\"pointer bi bi-folder-fill\" onClick=\"salesOrderWorkFlowFolderShowHide('" + currentDirDiv + "', 'open');\"></span>&nbsp;" + directory.DirectoryName + " (" + directory.Files.Length + ")<br>";

                }
                else
                {
                    writeDirectory += writeSpace + "<span id=\"" + currentDirDiv + "\"><span id=\"" + currentDirDiv + "_open\" class=\"pointer bi bi-folder2-open\" style=\"display: none;\" onClick=\"salesOrderWorkFlowFolderShowHide('" + currentDirDiv + "', 'close');\" ></span><span id=\"" + currentDirDiv + "_close\" class=\"pointer bi bi-folder-fill\" onClick=\"salesOrderWorkFlowFolderShowHide('" + currentDirDiv + "', 'open');\"></span>&nbsp;" + directory.DirectoryName + "<br>";

                }



                //start of the file structure
                writeDirectory += "<span id=\"" + currentDirDiv + "_subfiles\" style=\"display: none;\">";
                if (directory.Files.Length > 0)
                {
                    writeSpace += "&nbsp;&nbsp;&nbsp;&nbsp;";
                }
                for (int fileCounter = 0; fileCounter < directory.Files.Length; fileCounter++)
                {
                    Files file = directory.Files[fileCounter];
                    writeDirectory += writeSpace + "<span class=\"bi bi-file-earmark-fill pointer\"></span>&nbsp;" + ConvertToLink(file) + "<br>";
                }
                writeDirectory += "</span>"; //_subfiles this is files


                //start of the folder structure
                writeDirectory += "<span id=\"" + currentDirDiv + "_subfolders\" style=\"display: none;\">";
                writeDirectory += WriteFolderStructure(directory.SubDirectories, level, currentDirDiv);
                writeDirectory += "</span>"; //_subfolder structure

                writeDirectory += "</span>";
            }


            return writeDirectory;
        }

        /**************************************************************************************************************************/
        /*                                                 CLEAN UP PROCESSES                                                     */
        /**************************************************************************************************************************/
        #region
        public static void CleanUp()
        {
            string workFlowMainPath = CMM.Globals.WorkFlowPath();
            string archivePath = workFlowMainPath + "_archive\\";

            //create the archive folder if it doesn't exist
            CMM.Functions.DirectoryCreate(archivePath);           

            //let's begin the process
            CleanUpMarketList(workFlowMainPath, archivePath);            
        }
        public static void CleanUpMarketList(string workFlowMainPath, string archivePath)
        {
            Directories[] marketDirectoryList = GetDirectoryList(workFlowMainPath);

            //get the full market list, so we can see if we can find it
            Market[] marketList = Market.List();
                             
            //first we are going to get rid of bad market folders
            #region
            if (marketDirectoryList != null)
            {
                for (int counter = 0; counter < marketDirectoryList.Length; counter++)
                {
                    #region
                    Directories directory = marketDirectoryList[counter];
                    string directoryName = CMM.Functions.cmm_replace(directory.DirectoryName, "_", "/"); ;
                    Market foundMarket = new Market();
                    bool moveFolder = false;

                    //ignore the ardchive filder
                    if (!Functions.cmm_stringExists(directoryName, "archive"))
                    {
                        for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                        {
                            Market market = marketList[marketCounter];

                            //let's ee if we find the market name
                            if (Functions.LowerCase(market.WorkFlowMarketName) == Functions.LowerCase(directoryName))
                            {
                                foundMarket = market;
                                break;
                            }

                        }

                        //if we found the market
                        if (foundMarket.MarketID > 0)
                        {
                            //let's find out if we want to hide the market
                            if (foundMarket.HideInWorkFlow)
                            {
                                moveFolder = true;
                            }
                        }
                        else
                        {
                            moveFolder = true;
                        }

                        if (moveFolder)
                        {
                            try
                            {
                                string destinationFolder = archivePath + directoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                                Directory.Move(directory.DirectoryPath, destinationFolder);
                            }
                            catch (Exception ex)
                            {
                                CMM.Functions.cmm_write(ex.Message);
                            }
                        }
                        else
                        {
                            //let's check if we need to clean out the folder
                            if (foundMarket.MarketID > 0)
                            {
                                CleanUpStationList(archivePath, directory, foundMarket);
                            }

                        }
                    }
                    #endregion
                }
            }
           
            #endregion
            
        }
        public static void CleanUpStationList(string archivePath, Directories marketDirectory, Market market)
        {         
            //get the station list for that market
            Station[] stationList = Market.StationList(market.MarketID, true);           
            //get the list of stations in the directory
            Directories[] stationDirectoryList = GetDirectoryList(marketDirectory.DirectoryPath);

            //************************************************************************************
            //loop thorugh each directory and figure out if we need to keep it or move it                        
            //************************************************************************************
            #region
            if (stationDirectoryList != null)
            {
                for (int stationCounter = 0; stationCounter < stationDirectoryList.Length; stationCounter++)
                {
                    Directories stationDirectory = stationDirectoryList[stationCounter];
                    string stationDirectoryName = stationDirectory.DirectoryName;
                    Station foundStation = new Station();
                    bool moveFolder = false;

                    //now let's see if we find the station
                    for (int stationListCounter = 0; stationListCounter < stationList.Length; stationListCounter++)
                    {
                        Station station = stationList[stationListCounter];

                        if (station.StationName == stationDirectoryName)
                        {
                            foundStation = station;
                            break;
                        }
                    }

                    //if we found it
                    if (foundStation.StationID > 0)
                    {
                        if (foundStation.HideInWorkFlow)
                        {
                            moveFolder = true;
                        }
                    }
                    else
                    {
                        //if station doesn't exists in that market
                        moveFolder = true;
                    }

                    //if we want to move the station folder
                    if (moveFolder)
                    {
                        try
                        {
                            string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + stationDirectoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                            Directory.Move(stationDirectory.DirectoryPath, destinationFolder);
                        }
                        catch (Exception ex)
                        {
                            CMM.Functions.cmm_write(ex.Message);
                        }
                    }
                    else
                    {
                        CleanUpYearList(archivePath, stationDirectory, market, foundStation);
                    }
                }
            }
            else
            {
                //if there are no sub folders, then we can get rid of it
                try
                {
                    string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                    Directory.Move(marketDirectory.DirectoryPath, destinationFolder);
                }
                catch (Exception ex)
                {
                    CMM.Functions.cmm_write(ex.Message);
                }

            }
            #endregion            
        }
        public static void CleanUpYearList(string archivePath, Directories stationDirectory, Market market, Station station)
        {

            //************************************************************************************
            //get the year directory list for that station and loop through them
            //************************************************************************************
            #region
            Directories[] yearDirectoryList = GetDirectoryList(stationDirectory.DirectoryPath);
            
            if (yearDirectoryList != null)
            {
                Years[] yearList = Years.List();

                for (int yearDirectoryCounter = 0; yearDirectoryCounter < yearDirectoryList.Length; yearDirectoryCounter++)
                {
                    //get some directotry information
                    Directories yearDirectory = yearDirectoryList[yearDirectoryCounter];
                    string yearDirectoryName = yearDirectory.DirectoryName;
                    bool moveFolder = false;
                    Years foundYear = new Years();

                    //now let's see if we can match up the directory year, with a year in our system
                    for (int yearCounter = 0; yearCounter < yearList.Length; yearCounter++)
                    {
                        Years year = yearList[yearCounter];

                        if (year.Year.ToString() == yearDirectoryName)
                        {
                            foundYear = year;
                            break;
                        }

                    }

                    if (!string.IsNullOrEmpty(foundYear.Year.ToString()))
                    {
                        if (foundYear.HideInWorkFlow)
                        {
                            moveFolder = true;
                        }
                    }
                    else
                    {
                        moveFolder = true;
                    }

                    //if we want to move the station folder
                    if (moveFolder)
                    {
                        try
                        {
                            string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + yearDirectoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                            Directory.Move(yearDirectory.DirectoryPath, destinationFolder);
                        }
                        catch (Exception ex)
                        {
                            CMM.Functions.cmm_write(ex.Message);
                        }
                    }
                    else
                    {
                        CleanUpProjectTypeList(archivePath, yearDirectory, market, station, foundYear);
                    }
                }
            }
            else
            {
                //if there are no sub folders, then we can get rid of it
                try
                {
                    string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_"  + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                    Directory.Move(stationDirectory.DirectoryPath, destinationFolder);
                }
                catch (Exception ex)
                {
                    CMM.Functions.cmm_write(ex.Message);
                }

            }
            #endregion



        }
        public static void CleanUpProjectTypeList(string archivePath, Directories yearDirectory, Market market, Station station, Years year)
        {
            //************************************************************************************
            //now that we have gone through all the years, let's now go through all the project types
            //and see what we want to keep, and what we want to get rid of
            //************************************************************************************         
            ProjectType[] projectTypeList = ProjectType.List();            
            Directories[] projectTypeDirectoryList = GetDirectoryList(yearDirectory.DirectoryPath);
                    
            if (projectTypeDirectoryList != null)
            {
                for (int projectDirectoryCounter = 0; projectDirectoryCounter < projectTypeDirectoryList.Length; projectDirectoryCounter++)
                {
                    Directories projectTypeDirectory = projectTypeDirectoryList[projectDirectoryCounter];
                    string projectTypeDirectoryName = projectTypeDirectory.DirectoryName;
                    bool moveFolder = false;
                    ProjectType foundProjectType = new ProjectType();

                    //now let's see if we can match up the directory year, with a year in our system
                    for (int projectTypeCounter = 0; projectTypeCounter < projectTypeList.Length; projectTypeCounter++)
                    {
                        ProjectType projectType = projectTypeList[projectTypeCounter];

                        if (projectType.ProjectTypeName == projectTypeDirectoryName)
                        {
                            foundProjectType = projectType;
                            break;
                        }

                    }

                    if (foundProjectType.ProjectTypeID > 0)
                    {
                        if (foundProjectType.HideInWorkFlow)
                        {
                            moveFolder = true;
                        }
                    }
                    else
                    {
                        moveFolder = true;
                    }

                    //if we want to move the station folder
                    if (moveFolder)
                    {
                        try
                        {
                            string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + year.Year + "_" + projectTypeDirectoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                            Directory.Move(projectTypeDirectory.DirectoryPath, destinationFolder);
                        }
                        catch (Exception ex)
                        {
                            CMM.Functions.cmm_write(ex.Message);
                        }
                    }
                    else
                    {
                        CleanUpProjectList(archivePath, projectTypeDirectory, market, station, year, foundProjectType);
                    }
                }
            }    
            else
            {
                //if there are no sub folders, then we can get rid of it
                try
                {
                    string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + year.Year + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                    Directory.Move(yearDirectory.DirectoryPath, destinationFolder);
                }
                catch (Exception ex)
                {
                    CMM.Functions.cmm_write(ex.Message);
                }

            }
        }
        public static void CleanUpProjectList(string archivePath, Directories projectTypeDirectory, Market market, Station station, Years year, ProjectType projectType)
        {
            //************************************************************************************
            //now that we have gone through all the years, let's now go through all the project types
            //and see what we want to keep, and what we want to get rid of
            //************************************************************************************               
            Directories[] projectList = GetDirectoryList(projectTypeDirectory.DirectoryPath);
                  
            if (projectList != null)
            {
                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    Directories projectDirectory = projectList[projectCounter];
                    string projectDirectoryName = projectDirectory.DirectoryName;
                    bool moveFolder = false;
                    CMM.Project project = new Project();

                    //now we want to get the project id from the project directory name
                    //based on spaces
                    string[] projectNameParse = Functions.Split(projectDirectoryName, " ");
                    string projectName = projectNameParse[0];

                    if (Functions.cmm_left(projectName, 1) == "P")
                    {
                        projectName = Functions.cmm_replace(projectName, "P", "");
                        int projectID = CMM.Functions.cmm_cint(projectName);
                        if (projectID == 0)
                        {
                            moveFolder = true;
                            project = new Project(projectID);
                        }

                        if (!moveFolder)
                        {
                            if (projectNameParse.Length <= 2)
                            {
                                moveFolder = true;
                            }
                        }

                        if (!moveFolder)
                        {
                            if (string.IsNullOrEmpty(projectNameParse[2]))
                            {
                                moveFolder = true;
                            }
                        }

                    }
                    else
                    {
                        moveFolder = true;
                    }

                    //if we want to move the station folder
                    if (moveFolder)
                    {
                        try
                        {
                            string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + year.Year + "_" + projectType.ProjectTypeName + "_" + projectDirectoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                            Directory.Move(projectDirectory.DirectoryPath, destinationFolder);
                        }
                        catch (Exception ex)
                        {
                            CMM.Functions.cmm_write(ex.Message);
                        }
                    }
                    else
                    {
                        CleanUpSubFolderList(archivePath, projectDirectory, market, station, year, projectType, project);
                    }

                }
            }
            else
            {
                //if there are no sub folders, then we can get rid of it
                try
                {
                    string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + year.Year + "_" + projectType.ProjectTypeName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                    Directory.Move(projectTypeDirectory.DirectoryPath, destinationFolder);
                }
                catch (Exception ex)
                {
                    CMM.Functions.cmm_write(ex.Message);
                }

            }
        }
        public static void CleanUpSubFolderList(string archivePath, Directories projectDirectory, Market market, Station station, Years year, ProjectType projectType, Project project)
        {
            //************************************************************************************
            //now that we have gone through all the years, let's now go through all the project types
            //and see what we want to keep, and what we want to get rid of
            //************************************************************************************

            CMM.WorkFlow.Folders[] workFlowDirectories = CMM.WorkFlow.Folders.List();
            Directories[] subFolderList = GetDirectoryList(projectDirectory.DirectoryPath);
          
            if (subFolderList != null)
            {
                for (int folderCounter = 0; folderCounter < subFolderList.Length; folderCounter++)
                {
                    Directories folderDirectory = subFolderList[folderCounter];
                    string folderDirectoryName = folderDirectory.DirectoryName;
                    bool moveFolder = false;

                    //let's ee if we can find the folder
                    for (int workflowCounter = 0; workflowCounter < workFlowDirectories.Length; workflowCounter++)
                    {
                        CMM.WorkFlow.Folders workFlowFolder = workFlowDirectories[workflowCounter];

                        if (CMM.Functions.LowerCase(workFlowFolder.FolderName) == CMM.Functions.LowerCase(folderDirectoryName))
                        {
                            if (workFlowFolder.HideFromWorkFlow)
                            {
                                moveFolder = true;
                                break;
                            }
                        }

                        if (Functions.cmm_stringExists(folderDirectoryName, "_removed"))
                        {
                            moveFolder = true;
                            break;
                        }
                    }

                    //if we want to move the station folder
                    if (moveFolder)
                    {
                        try
                        {
                            string destinationFolder = archivePath + CMM.Functions.cmm_replace(market.WorkFlowMarketName, "/", "_") + "_" + station.StationName + "_" + year.Year + "_" + projectType.ProjectTypeName + "_" + folderDirectoryName + "_" + CMM.Functions.GetYear() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(Functions.Today()), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(Functions.Today()), 2);
                            Directory.Move(folderDirectory.DirectoryPath, destinationFolder);
                        }
                        catch (Exception ex)
                        {
                            CMM.Functions.cmm_write(ex.Message);
                        }
                    }
                       
                }
            }
            
        }
        public static void RemoveSubFolder(string removeFolderList)
        {
            string workFlowMainPath = CMM.Globals.WorkFlowPath();
            string[] removeFolderArray = Functions.Split(removeFolderList);

            Directories[] marketDirectoryList = GetDirectoryList(workFlowMainPath);

            //first we are going to get rid of bad market folders
            #region
            if (marketDirectoryList != null)
            {
                for (int counter = 0; counter < marketDirectoryList.Length; counter++)
                {
                    #region
                    Directories marketDirectory = marketDirectoryList[counter];
                    string directoryName = CMM.Functions.cmm_replace(marketDirectory.DirectoryName, "_", "/"); ;

                    //ignore the ardchive filder
                    if (!Functions.cmm_stringExists(directoryName, "archive"))
                    {
                    
                        Directories[] stationDirectoryList = GetDirectoryList(marketDirectory.DirectoryPath);

                        if (stationDirectoryList != null)
                        {
                            for (int stationCounter = 0; stationCounter < stationDirectoryList.Length; stationCounter++)
                            {
                                Directories stationDirectory = stationDirectoryList[stationCounter];

                         
                                Directories[] yearDirectoryList = GetDirectoryList(stationDirectory.DirectoryPath);

                                if (yearDirectoryList !=null)
                                {
                                    for (int yearCounter = 0; yearCounter < yearDirectoryList.Length; yearCounter++)
                                    {
                                        Directories yearDirectory = yearDirectoryList[yearCounter];

                                        Directories[] projectTypeList = GetDirectoryList(yearDirectory.DirectoryPath);

                                        if (projectTypeList != null)
                                        {
                                            for (int projectTypeCounter = 0; projectTypeCounter < projectTypeList.Length; projectTypeCounter++)
                                            {
                                                Directories projectTypeDirectory = projectTypeList[projectTypeCounter];

                                                Directories[] projectList = GetDirectoryList(projectTypeDirectory.DirectoryPath);

                                                if (projectList != null)
                                                {
                                                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                                                    {
                                                        Directories projectDirectory = projectList[projectCounter];

                                                        Directories[] subFolderList = GetDirectoryList(projectDirectory.DirectoryPath);

                                                        if (subFolderList != null)
                                                        {
                                                            for (int subFolderCounter = 0; subFolderCounter < subFolderList.Length; subFolderCounter++)
                                                            {
                                                                Directories subFolderDirectory = subFolderList[subFolderCounter];


                                                                for (int folderCounter = 0; folderCounter < removeFolderArray.Length; folderCounter++)
                                                                {
                                                                    string removeFolderName = Functions.cmm_cstr(removeFolderArray[folderCounter]);

                                                                    if (Functions.UpperCase(subFolderDirectory.DirectoryName) == Functions.UpperCase(removeFolderName))
                                                                    {

                                                                        CMM.Functions.RemoveDirectory(subFolderDirectory.DirectoryPath, true);
                                                                    }
                                                                }


                                                            }

                                                        }

                                                    }
                                                }


                                            }

                                        }

                                    }

                                }


                            }

                        }
                       

                    }
                    #endregion
                }
            }

            #endregion

        }
        #endregion


        /**************************************************************************************************************************/
        /*                                                 #search                                                   */
        /**************************************************************************************************************************/
        #region
       
        #endregion
    }

}
