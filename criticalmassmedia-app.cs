using System;
using System.Data;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security;
namespace CMM
{
    public class CriticalMassMediaApp
    {
        /************************************************************************************************/
        private const int MasterTableID = 398;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CriticalMassMediaAppID = 0;
        public string AppName = "";
         public string ConnectAppTitle = "";
        public int MasterHelpID = 0;
        public string AppDescription = "";//used for the tool-tip
        public int WebsiteTypeID = 0;
        public bool ProcessingAllowed = false;
        public bool CMMProcessingAllowed = false;
        public string LastAccessedDate = "";
        public string WebserverLastRunOn = "";
        public bool TestingMode = false;
  /*Delete*      public string CMMInformation = ""; */
 /*Delete*        public string PermisionsInformation = ""; */
         public string SystemDownMessage = "";
        //for tracking the processing
        public bool ProcessRunning = false;
         public string ProcessLastStartTime = "";
         public string ProcessLastFinishTime = "";
        public bool ProcessAllowMultipleRuns = false;
        public string WebsiteLogo = "";
        public bool TurnOffApplication = false;
        public int ProcessingTimeFrameMinutes = 0;
        public string APILink = "";
        public int KnowledgeBaseID = 0; //3.24.22 FID: 8089
       // dion_delet public int AdminDownloadFileTypeID = 0;
        public int MasterConnectPageID = 0; //9251 - 10.10.23
        public int ResetAfterHours = 0; //9594  3.12.24
        public string RedirectWebPage = ""; //6.12.26 - 10674

        //for downloaindg
        public string DownloadFileTypeFolder = "";
        public string VirtualDirectory = "";
        public bool UseReportID = false;
        public int KeepReportsNumMonths = 0;
        public string FileNameStructure = ""; //6.2.25
        public bool AllowPermissions = false;//11.17.25
        public bool AllowGlobalAccess = false;//11.17.25
        public bool AllowCMMEmployeeAccess = false;//11.17.25

        //file processing
        public int DropFolderGlobalSettingID = 0; //6.2.25
        public int ReportFolderGlobalSettingID = 0; //6.2.25
        public int SkunksFolderGlobalSettingID = 0; //6.2.25
        public bool ProcessFiles = false; //6.2.25
        public int BadFilesEmailRequestID = 0; //6.2.25

        //typical add/remove options
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //
        public bool CleanDropFolder = false;
        public bool CleanDropFolderIncludeSubfolders = false;
        public string CleanDropFolderLastCleaned = "";
        public int CleanDropFolderNumDays = 0;


        //other classes
        public CriticalMassMediaAppHelp[] HelpList = null;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //current processing log for when processing
        public CriticalMassMediaAppProcessingLog CurrentProcessingLog = null;
        public string CurrentProcessingMessage = "";
        public string AppendProcessingMessage = "";

        //random counter
        int RandomCounter = 0;
        /************************************************************************************************/

        /************************************************************************************************/
        public CriticalMassMediaApp() { }
        public CriticalMassMediaApp(int criticalMassMediaAppID)
        {
            string localFunction = "CriticalMassMediaApp(criticalMassMediaAppID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-information");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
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
            try
            {
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", function));
                this.AppName = DatabaseConnect.DataRowField(row, "AppName", function);
                this.ConnectAppTitle = DatabaseConnect.DataRowField(row, "ConnectAppTitle", function);
                this.AppDescription = DatabaseConnect.DataRowField(row, "AppDescription", function);
                this.MasterHelpID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterHelpID", function));
                this.WebsiteTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebsiteTypeID", function));
                this.MasterConnectPageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterConnectPageID", function));
                this.ResetAfterHours = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResetAfterHours", function));


                this.ProcessingAllowed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessingAllowed", function));
                this.CMMProcessingAllowed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CMMProcessingAllowed", function));
                this.LastAccessedDate = DatabaseConnect.DataRowField(row, "LastAccessedDate", function);
                this.WebserverLastRunOn = DatabaseConnect.DataRowField(row, "WebserverLastRunOn", function);
                this.TestingMode = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TestingMode", function));
                /*delete
                 * this.CMMInformation = DatabaseConnect.DataRowField(row, "CMMInformation", function);
                               this.PermisionsInformation = DatabaseConnect.DataRowField(row, "PermisionsInformation", function);
                   */
                this.SystemDownMessage = DatabaseConnect.DataRowField(row, "SystemDownMessage", function);
                this.WebsiteLogo = DatabaseConnect.DataRowField(row, "WebsiteLogo", function);
                this.TurnOffApplication = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TurnOffApplication", function));
                this.ProcessingTimeFrameMinutes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProcessingTimeFrameMinutes", function));
                this.APILink = DatabaseConnect.DataRowField(row, "APILink", function);
                this.RedirectWebPage = DatabaseConnect.DataRowField(row, "RedirectWebPage", function);
                this.KnowledgeBaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KnowledgeBaseID", function));

                //Processing

                this.ProcessLastStartTime = DatabaseConnect.DataRowField(row, "ProcessLastStartTime", function);
                this.ProcessLastFinishTime = DatabaseConnect.DataRowField(row, "ProcessLastFinishTime", function);
                this.ProcessRunning = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessRunning", function));
                this.ProcessAllowMultipleRuns = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessAllowMultipleRuns", function));


                //for downloading
                this.DownloadFileTypeFolder = DatabaseConnect.DataRowField(row, "DownloadFileTypeFolder", function);
                this.VirtualDirectory = DatabaseConnect.DataRowField(row, "VirtualDirectory", function);
                this.UseReportID = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseReportID", function));
                this.KeepReportsNumMonths = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KeepReportsNumMonths", function));

                this.FileNameStructure = DatabaseConnect.DataRowField(row, "FileNameStructure", function);
                this.AllowGlobalAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowGlobalAccess", function));
                this.AllowPermissions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowPermissions", function));
                this.AllowCMMEmployeeAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowCMMEmployeeAccess", function));


                //file processing
                this.DropFolderGlobalSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DropFolderGlobalSettingID", function));
                this.ReportFolderGlobalSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportFolderGlobalSettingID", function));
                this.SkunksFolderGlobalSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SkunksFolderGlobalSettingID", function));
                this.BadFilesEmailRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BadFilesEmailRequestID", function));
                this.ProcessFiles = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessFiles", function));


                //Cleaning options
                this.CleanDropFolder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CleanDropFolder", function));
                this.CleanDropFolderIncludeSubfolders = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CleanDropFolderIncludeSubfolders", function));
                this.CleanDropFolderLastCleaned = DatabaseConnect.DataRowField(row, "CleanDropFolderLastCleaned", function);
                this.CleanDropFolderNumDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CleanDropFolderNumDays", function));

                //
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("Alerts.AlertFieldType.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }       
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaApp.Add()";

            if (string.IsNullOrEmpty(this.AppName))
            {
                return JSON.jsonWrite(false, "No App Name");
            }

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-add");
                data.AddParam("@AppName", this.AppName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CriticalMassMediaAppID = data.NewID(true);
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


            return JSON.jsonWrite(true, this.CriticalMassMediaAppID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CriticalMassMediaApp.MasterTableID, fieldName, this.CriticalMassMediaAppID, fieldValue);
        }
        public static void Update(int criticalMassMediaAppID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CriticalMassMediaApp criticalMassMediaApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            criticalMassMediaApp.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {

            CriticalMassMediaApp criticalMassMediaApp = new CriticalMassMediaApp(this.CriticalMassMediaAppID);
            criticalMassMediaApp.Update("DateRemoved", "getdate()");
            criticalMassMediaApp.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.CriticalMassMediaApp.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.CriticalMassMediaAppID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        public string BuildConnectLink(string sizeType = "full-size", bool allowFavorite =  false)
        {
            return BuildConnectLink(this.CriticalMassMediaAppID, sizeType, allowFavorite);
        }
        public string BuildConnectLink_V2(string sizeType = "full-size", bool allowFavorite = false)
        {
            return BuildConnectLink_V2(this.CriticalMassMediaAppID, sizeType, allowFavorite);
        }
        public string BuildConnectLink_V3(string sizeType = "full-size", bool allowFavorite = false)
        {
            return BuildConnectLink_V3(this.CriticalMassMediaAppID, sizeType, allowFavorite);
        }
        public static string BuildConnectLink(int criticalMassMediaAppID, string sizeType = "full-size", bool allowFavorite = true)
        {
            string link = "";
            int userID = Functions.ConnectUserID();

            //Get the APPLICATION settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            string webSite = cmmApp.RedirectWebPage;
            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            #endregion

            //if it's a testing server, we want to put the "dev" in front
            #region
            bool testingServer = Functions.DebugStatus();
            if (testingServer)
            {
                webSite = Functions.cmm_replace(webSite, "https://connect.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/");
                webSite = Functions.cmm_replace(webSite, "https://intranet.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/intranet.criticalmassmedia.com/");
            }
            #endregion

            string menuItemSearch = "menuItemSearch";
            if (allowFavorite)
            {
                link = "<div onMouseOut=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"d-grid gap-2\">";
                link += "               <div class=\"text-start cmm-app-favorite-link\" onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\" >";
                link += "                    <span id=\"show-favorite-app-" + criticalMassMediaAppID + "\" style=\"display: none\">";
                link += "                         <span class=\"bi bi-heart-fill pointer\" onClick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'add-favorite');\">";
                link += "                         </span>";
                link += "                    </span>&nbsp;";
                link += "               </div>";
            }
            else
            {
                link = "<div onMouseOut=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div  onMouseOver=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"d-grid gap-2\">";
                link += "               <div class=\"text-start cmm-app-favorite-link\" onMouseOver=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\" >";
                link += "                    <span id=\"show-delete-favorite-app-" + criticalMassMediaAppID + "\" style=\"display: none\">";
                link += "                         <span class=\"bi bi-trash-fill pointer\" onClick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'remove-favorite');\">";
                link += "                         </span>";
                link += "                    </span>&nbsp;";
                link += "               </div>";
                menuItemSearch = "";
            }



            link += "               <div class=\"" + menuItemSearch +" app-center-div btn btn-cmm-app-link\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"GoToLink('" + webSite + "')\">" + appTitle;
            link += "               </div>";
            link += "          </div>";
            link += "     </div>";
            link += "</div>";


            switch (sizeType)
            {
                case "full-size":
                    link = "<div class=\"col-6 col-lg-2 col-md-3 col-sm-4 app-center-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
                case "two-grid-wide":
                    link = "<div class=\"col-6 col-lg-4 col-md-6 col-sm-4 app-center-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
                case "three-grid-wide":
                    link = "<div class=\"col-6 col-lg-6 col-md-6 col-sm-4 app-center-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
            }

            return link;
        }
        public static string BuildConnectLink_V2(int criticalMassMediaAppID, string sizeType = "full-size", bool allowFavorite = true)
        {
            string link = "";
            int userID = Functions.ConnectUserID();

            //Get the APPLICATION settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            string webSite = cmmApp.RedirectWebPage;
            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            #endregion

            //if it's a testing server, we want to put the "dev" in front
            #region
            bool testingServer = Functions.DebugStatus();
            if (testingServer)
            {
                webSite = Functions.cmm_replace(webSite, "https://connect.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/");
                webSite = Functions.cmm_replace(webSite, "https://intranet.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/intranet.criticalmassmedia.com/");
            }
            #endregion

            string menuItemSearch = "menuItemSearch";
            if (allowFavorite)
            {
                link = "";
                link += "<div onMouseOut=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"menuItemSearch btn-app btn-cmm-app-link\" id=\"cmmApp" + criticalMassMediaAppID + "\">";
                link += "               <div class=\"text-end\" style=\"font-size: 17px; height: 14%;\">";
                link += "                    <span id=\"show-favorite-app-" + criticalMassMediaAppID + "\" class=\"bi bi-heart-fill pointer\" style=\"display: none;\" onclick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'add-favorite');\">";
                link += "                    </span>";
                link += "                </div>";
                link += "                <div class=\"app-center-div\" style=\"height: 72%\" onclick=\"GoToLink('" + webSite + "')\">" + appTitle + "</div>";
                link += "                <div style=\"height: 14%\">";
                link += "                </div>";
                link += "           </div>";
                link += "      </div>";
                link += "</div>";
            }
            else
            {
                link = "";
                link += "<div onMouseOut=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div onMouseOver=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"btn-app btn-cmm-app-link\" id=\"cmmApp" + criticalMassMediaAppID + "\">";
                link += "               <div class=\"text-end\" style=\"font-size: 17px; height: 14%;\">";
                link += "                    <span id=\"show-delete-favorite-app-" + criticalMassMediaAppID + "\" class=\"bi bi-trash-fill pointer\" style=\"display: none;\" onclick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'remove-favorite');\">";
                link += "                    </span>";
                link += "                </div>";
                link += "                <div class=\"app-center-div\" style=\"height: 72%\" onclick=\"GoToLink('" + webSite + "')\">" + appTitle + "</div>";
                link += "                <div style=\"height: 14%\">";
                link += "                </div>";
                link += "           </div>";
                link += "      </div>";
                link += "</div>";
                menuItemSearch = "";
            }
 
              
            switch (sizeType)
            {
                case "full-size":
                    link = "<div class=\"col-6 col-xl-2 col-lg-3 col-md-4 col-sm-4\"><div class=\"app-center-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div><br></div>";
                    break;
                case "two-grid-wide":
                    link = "<div class=\"col-6 col-xl-4 col-lg-6 col-md-4 col-sm-4\"><div class=\"app-center-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div><br></div>";
                    break;
                
                
            }

            return link;
        }
        
        public static string BuildConnectLink_V3(int criticalMassMediaAppID, string sizeType = "full-size", bool allowFavorite = true)
        {
            string link = "";
            int userID = Functions.ConnectUserID();

            //Get the APPLICATION settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            string webSite = cmmApp.RedirectWebPage;
            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            #endregion

            //if it's a testing server, we want to put the "dev" in front
            #region
            bool testingServer = Functions.DebugStatus();
            if (testingServer)
            {
                webSite = Functions.cmm_replace(webSite, "https://connect.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/");
                webSite = Functions.cmm_replace(webSite, "https://intranet.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/intranet.criticalmassmedia.com/");
            }
            #endregion

            string menuItemSearch = "menuItemSearch";
            if (allowFavorite)
            {

                link = "<div class=\"btn btn-cmm-app-link-outer app-center-div\" onmouseover=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\" onMouseOut=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').hide();\">";
                link += "     <span id=\"show-favorite-app-" + criticalMassMediaAppID + "\" class=\"cmm-app-favorite-link\" style=\"display: none;\">";
                link += "          <span class=\"bi bi-heart-fill pointer\" onclick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'add-favorite');\">";
                link += "          </span>";
                link += "     </span>";
                link += "     <div class=\"btn-cmm-app-link\">";                
            }
            else
            {
                link = "<div class=\"btn btn-cmm-app-link-outer app-center-div\" onmouseover=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\" onMouseOut=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').hide();\">";
                link += "     <span id=\"show-delete-favorite-app-" + criticalMassMediaAppID + "\" class=\"cmm-app-favorite-link\" style=\"display: none;\">";
                link += "          <span class=\"bi bi-trash-fill pointer\" onclick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'remove-favorite');\">";
                link += "          </span>";
                link += "     </span>";
                link += "     <div class=\"btn-cmm-app-link\">";
                
                menuItemSearch = "";
            }


            link += "               <div class=\"" + menuItemSearch + " btn btn-cmm-app-link\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"GoToLink('" + webSite + "')\">" + appTitle;
            link += "               </div>";
            link += "          </div>";
            link += "     </div>";


            switch (sizeType)
            {
                case "full-size":
                    link = "<div class=\"col-6 col-lg-2 col-md-3 col-sm-4 cmm-app-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
                case "two-grid-wide":
                    link = "<div class=\"col-6 col-lg-4 col-md-6 col-sm-4 cmm-app-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
                case "three-grid-wide":
                    link = "<div class=\"col-6 col-lg-6 col-md-6 col-sm-4 cmm-app-div\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "_div\">" + link + "</div>";
                    break;
            }

            return link;
        }
        //***************************************************************
        // Favorites
        //***************************************************************
        #region
        public static void AddFavorite(int cmmAppID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaApp.AddFavorite()";

            if ((cmmAppID == 0) || (personnelID == 0))
            {
                return;
            }
            try
            {
                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-favorite-add");
                data.AddParam("@CriticalMassMediaAppID", cmmAppID);
                data.AddParam("@PersonnelID", personnelID);
                data.Execute();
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

        public static void RemoveFavorite(int cmmAppID, int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaApp.RemoveFavorite()";

            if ((cmmAppID == 0) || (personnelID == 0))
            {
                return;
            }
            try
            {
                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-favorite-remove");
                data.AddParam("@CriticalMassMediaAppID", cmmAppID);
                data.AddParam("@PersonnelID", personnelID);
                data.Execute();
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

        public static CriticalMassMediaApp[] FavoriteList(int personnelID)
        {
            string localFunction = "CriticalMassMediaApp.FavoriteList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaApp[] theList = new CriticalMassMediaApp[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-favorite-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaApp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaApp();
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
                data.Dispose();
            }

            return theList;
        }

        #endregion

        /************************************************************************************************/
        public static CriticalMassMediaApp[] List(int websiteTypeID = -1)
        {
            string localFunction = "CriticalMassMediaApp.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaApp[] theList = new CriticalMassMediaApp[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-list");
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaApp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaApp();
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
                data.Dispose();
            }

            if (websiteTypeID > 0)
            {
                theList = Array.FindAll(theList, x => x.WebsiteTypeID == websiteTypeID);

            }
            return theList;
        }

        public static CriticalMassMediaApp[] AllowPermissionsList(string searchText)
        {
            string localFunction = "CriticalMassMediaApp.ListAllowPermissionsList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaApp[] theList = new CriticalMassMediaApp[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-allow-permission-list");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaApp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaApp();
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
                data.Dispose();
            }

            return theList;
        }
        public static DropDownData[] DropDownList(CriticalMassMediaApp[] applicationList = null)
        {

            if (applicationList == null)
            {
                applicationList = List();
            }

            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[applicationList.Length];
            for (int counter = 0; counter < applicationList.Length; counter++)
            {
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = applicationList[counter].CriticalMassMediaAppID.ToString();
                dropDownList[rowCounter].DropDownDescription = applicationList[counter].AppName;
                rowCounter++;
            }

            return dropDownList;

        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.CriticalMassMediaApp(this.CriticalMassMediaAppID, caption);
            }
            else
            {
                return CMM.Links.CriticalMassMediaApp(this.CriticalMassMediaAppID, this.AppName);
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void UpdateLastAccessed()
        {
            this.Update("LastAccessedDate", "getdate()");

            string webServer = Functions.WebServer();

            this.Update("WebserverLastRunOn", webServer);
        }
        public bool AllowProcessing()
        {
            //if we don't allow processing
            if (!this.ProcessingAllowed)
            {
                return false;
            }


            //let's see if we need to reset
            #region
            if (this.ResetAfterHours > 0)
            {
                int numberOfHours = Functions.cmm_dateDiff(Functions.Now(), this.ProcessLastStartTime, "h");
                if (numberOfHours >= this.ResetAfterHours)
                {
                    this.ProcessRunning = false;
                    this.Update("ProcessRunning", false);
                }
            }
           
            #endregion
            //if the process is running and we can't have multiple runs, then don't run it again
            if ((this.ProcessRunning) && (!this.ProcessAllowMultipleRuns))
            {
                return false;
            }

            return true;
        }

        public string BuildConnectEntryLink(int userID)
        {
            string entryLink = "";

            string userString1 = Hashcode.EncodeValue(userID);
            string userString2 = Hashcode.EncodeValueSecondValue(userID, userString1);

            entryLink = Functions.WebsiteConnect();
            entryLink += "index.aspx?";

            entryLink += "rappid=" + this.CriticalMassMediaAppID + "&qqq=" + userString1 + "&www=" + userString2;

            return entryLink;
        }
        public static string BuildConnectEntryLink(int cmmAppID, int userID)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(cmmAppID);

            return cmmApp.BuildConnectEntryLink(userID);
        }

        public static string BuildRedirectLink(int cmmAppID, string userTag1, string userTag2)
        {
            //this is the link that is built on the Connect site
            string redirectLink = "";

            if (userTag1 == userTag2)
            {
                return redirectLink = "";
            }

            int userID1 = Functions.cmm_cint(Hashcode.DecodeValue(userTag1));
            int userID2 = Functions.cmm_cint(Hashcode.DecodeValue(userTag2));

            if (userID1 != userID2)
            {
                return redirectLink = "";
            }

            //login
            CMM.Processes.USALogin.ConnectLogin("", "", userID1);

            switch (cmmAppID)
            {
                case CMM.IHeartTrendReportRequest.CriticalMassMediaAppID:
                    redirectLink = Functions.WebsiteConnect();
                    redirectLink += "iheart-trends-report-request/iheart-trends-report-request-index.aspx";
                    break;
                case CMM.YourRatingsReport.CriticalMassMediaAppID:
                    redirectLink = Functions.WebsiteConnect();
                    redirectLink += "your-ratings-report/your-ratings-report-index.aspx";
                    break;
            }
            return redirectLink;
        }
        public void TagStartingProcess()
        {
            this.Update("ProcessRunning", true);
            this.Update("ProcessLastStartTime", "getdate()");

            //create a processing log
            CriticalMassMediaAppProcessingLog processingLog = new CriticalMassMediaAppProcessingLog();
            processingLog.CriticalMassMediaAppID = this.CriticalMassMediaAppID;
            processingLog.Add();

            this.CurrentProcessingLog = processingLog;
            string processingServer = Functions.WebServer();

            this.CurrentProcessingLog.Update("ProcessingServer", processingServer);
        }
        public void TagFinishedProcess()
        {
            this.Update("ProcessRunning", false);
            this.Update("ProcessLastFinishTime", "getdate()");
        }
        public void AppendProcessingLog()
        {
            CriticalMassMediaAppProcessingLog processingLog = this.CurrentProcessingLog;

            if (!string.IsNullOrEmpty(this.CurrentProcessingMessage))
            {
                this.CurrentProcessingMessage = "<br>" + this.CurrentProcessingMessage;
            }

            this.CurrentProcessingMessage = this.AppendProcessingMessage + this.CurrentProcessingMessage;

            if (processingLog != null)
            {
                processingLog.Update("ProcessingStatus", this.CurrentProcessingMessage);
                processingLog.Update("ProcessingLastUpdated", "getdate()");               
            }
        }
        public void UpdateProcessingLog(bool isFinished = false, bool isSuccessfull = false)
        {
            CriticalMassMediaAppProcessingLog processingLog = this.CurrentProcessingLog;

            if (processingLog != null)
            {
                processingLog.Update("ProcessingStatus", this.CurrentProcessingMessage);
                processingLog.Update("ProcessingLastUpdated", "getdate()");
                if (isFinished)
                {
                    processingLog.Update("ProcessingEndTime", "getdate()");
                }

                if (isSuccessfull)
                {
                    processingLog.Update("ProcessSuccess", 1);
                }
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void LoadHelpList()
        {
            this.HelpList = CriticalMassMediaAppHelp.List(this.CriticalMassMediaAppID);
        }
         public string GetHelpText(int helpID, bool includeAdminTag = true, string findValue = "", string replaceValue = "")
        {
            string helpText = "";
            this.RandomCounter++;

            int randomNumber = Functions.RandomNumber(10000, this.RandomCounter);
            string adminText = "<span id='application-help-admin-" + helpID + "-" + randomNumber + "' class='application-help-admin' style='display: none;'>[ID: " + helpID + "] </span>";
            for (int counter = 0; counter < this.HelpList.Length; counter++)
            {
                CriticalMassMediaAppHelp appHelp = this.HelpList[counter];
                if (appHelp.CriticalMassMediaAppHelpID == helpID)
                {
                    if (!string.IsNullOrEmpty(findValue))
                    {
                        appHelp.Replace(findValue, replaceValue);
                    }

                    helpText = Functions.HTMLDecode(appHelp.CriticalMassMediaAppHelpText);
                    break;
                }
            }

            if (includeAdminTag)
            {
                helpText = adminText + helpText;
            }

            //create links to files if neccessary
            helpText = this.GetFileLink(helpText);

            helpText = Functions.cmm_replace(helpText, "&lt;", "<");
            helpText = Functions.cmm_replace(helpText, "&gt;", ">");



            return helpText;
        }

        public CMM.AdminPages.SummaryVisitLog[] NotAccessedApplication(CMM.AdminPages.SummaryVisitLog[] visitLogList)
        {
            //get list of people with permissions.
            Personnel[] personnelList = Personnel.ConnectAppPermissions(this.CriticalMassMediaAppID, true);


            CMM.AdminPages.SummaryVisitLog[] finalSummaryVistList = new AdminPages.SummaryVisitLog[personnelList.Length];

            for (int personnelCounter = 0; personnelCounter < finalSummaryVistList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];

                finalSummaryVistList[personnelCounter] = new AdminPages.SummaryVisitLog();
                finalSummaryVistList[personnelCounter].PersonnelID = personnel.PersonnelID;
                finalSummaryVistList[personnelCounter].Name = personnel.Name;

                for (int logCounter = 0; logCounter < visitLogList.Length; logCounter++)
                {
                    CMM.AdminPages.SummaryVisitLog visitLog = visitLogList[logCounter];
                    if (visitLog.PersonnelID == personnel.PersonnelID)
                    {
                        finalSummaryVistList[personnelCounter].NumVisits = visitLog.NumVisits;
                        finalSummaryVistList[personnelCounter].FirstVisit = visitLog.FirstVisit;
                        finalSummaryVistList[personnelCounter].LastVisit = visitLog.LastVisit;

                        break;
                    }
                }


            }
            //loop throuh everyone that has access
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];
                personnel.ValidRecord = true; 

                //now loop through the people that have access, if there is a match mark them FALSE
                //so they won't be in the lsit
                for (int viewedCounter = 0; viewedCounter < visitLogList.Length; viewedCounter++)
                {
                    CMM.AdminPages.SummaryVisitLog vistLog = visitLogList[viewedCounter];
                    if (vistLog.PersonnelID == personnel.PersonnelID)
                    {
                        personnel.ValidRecord = false;
                    }
                }

            }


            finalSummaryVistList = finalSummaryVistList.OrderByDescending(t => t.NumVisits).ThenBy(t=> t.Name).ToArray();

            return finalSummaryVistList;
        }
        public string GetMainHelpText()
        {
            if (this.HelpList == null)
            {
                this.LoadHelpList();
            }

            return GetHelpText(this.MasterHelpID, false);
        }
         public string GetLogoLink()
        {
            string logoLink = "";

            if (!string.IsNullOrEmpty(this.WebsiteLogo))
            {
                logoLink = CMM.Functions.WebsiteRootLocation() + "images/" + this.WebsiteLogo;
            }
            else

            {

                logoLink = logoLink = CMM.Functions.WebsiteRootLocation() + "images/logo/logo.png";
            }

            return logoLink;
        }
         public string GetFileLink(string helpText)
        {

            //search for [FILE_###]
            bool findLink = true;
            while (findLink)
            {
                int findLocation = Functions.FindStringLocation(helpText, "[FILE_");

                //if nothing is found
                if (findLocation == -1)
                {
                    findLink = false;
                    break;
                }

                //find the file numnbe
                int breakoutLocation = Functions.FindStringLocation(findLocation, helpText, "]");
                int textLength = breakoutLocation - findLocation + 2;

                //this will get the full breakout information ex. [FILE_1]
                string helpBracket = Functions.cmm_mid(helpText, findLocation, textLength);

                if (Functions.cmm_left(helpBracket, 1) == ">")
                {
                    helpBracket = Functions.cmm_replace(helpBracket, ">", "");

                }
                string findFileNumber = Functions.cmm_replace(helpBracket, ";[FILE_", "");
                findFileNumber = Functions.cmm_replace(findFileNumber, "[FILE_", "");

                findFileNumber = Functions.cmm_replace(findFileNumber, "]", "");

                //get the help file number
                int helpFileNumber = Functions.cmm_cint(findFileNumber);
                CMM.CriticalMassMediaAppHelpFile appHelpFile = new CriticalMassMediaAppHelpFile(helpFileNumber);
                string fileExtenstion = Functions.LowerCase(Functions.cmm_right(appHelpFile.FileName, 3));

                string fileLink = "";
                string fileFolder = "ApplicationHelpFiles/" + this.CriticalMassMediaAppID + "/";

                switch (fileExtenstion)
                {
                    case "pdf":
                        fileLink = Links.DocumentPDFLink(appHelpFile.FileName, fileFolder);
                        break;
                    case "wav":
                    case "mp3":
                        fileLink = Links.DocumentAudioLink(appHelpFile.FileName, fileFolder);
                        break;
                    case "mp4":
                        fileLink = Links.DocumentVideoLink(appHelpFile.FileName, fileFolder);
                        break;
                    case "jpg":
                    case "gif":
                    case "png":
                        fileLink = Links.DocumentImageLink(appHelpFile.FileName, fileFolder);
                         break;
                    default:
                        fileLink = Links.DocumentDocumentLink(appHelpFile.FileName, fileFolder);
                        break;
                }


                helpText = Functions.cmm_replace(helpText, helpBracket, fileLink);

            }

            return helpText;
                  
        }
        public static string GetConnectApplicationName(int criticalMassMediaAppID, string notes = "")
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            return cmmApp.ConnectAppTitle;
        }
       
        /************************************************************************************************/

        /************************************************************************************************/
        public static EmailTemplateVerbiage[] EmailTemplateVerbiageList(int criticalMassMediaAppID)
        {
            EmailTemplateVerbiage[] emailTemplateVerbiageList = EmailTemplateVerbiage.List(0);
            emailTemplateVerbiageList = Array.FindAll(emailTemplateVerbiageList, x => x.CriticalMassMediaAppID==criticalMassMediaAppID);

            return emailTemplateVerbiageList;
        }
        public static GlobalSettings[] GlobalSettingList(int criticalMassMediaAppID)
        {
            GlobalSettings[] globalSettingList = GlobalSettings.List();
            globalSettingList = Array.FindAll(globalSettingList, x => x.CritcalMassMediaAppID == criticalMassMediaAppID);

            return globalSettingList;
        }
        public static AdminPages[] WebPageList(int criticalMassMediaAppID)
        {
            AdminPages[] adminPageList = AdminPages.List();
            adminPageList = Array.FindAll(adminPageList, x => x.CriticalMassMediaAppID == criticalMassMediaAppID);

            return adminPageList;
        }

        public static CMM.CriticalMassMediaApp Find(CMM.CriticalMassMediaApp[] cmmAppList, int criticalMassMediaAppID)
        {
            for (int counter = 0; counter < cmmAppList.Length; counter++)
            {
                CMM.CriticalMassMediaApp cmmApp = cmmAppList[counter];
                if (cmmApp.CriticalMassMediaAppID == criticalMassMediaAppID)
                {
                    return cmmApp;
                }
            }

            CMM.CriticalMassMediaApp noCMMApp = new CriticalMassMediaApp();
            return noCMMApp;

        }
        public static CMM.FileDownloadLog[] FileDownloadList(int criticalMassMediaAppID)
        {
            CMM.FileDownloadLog[] logList = CMM.FileDownloadLog.ListByApp(criticalMassMediaAppID);
            return logList;
        }
        public static CMM.EmailLog[] EmailSendList(int criticalMassMediaAppID)
        {
            CMM.EmailLog[] logList = CMM.EmailLog.ListByAppID(criticalMassMediaAppID);
            return logList;
        }
        public static CriticalMassMediaAppProcessingLog[] ProcessingLogList(int criticalMassMediaAppID)
        {
            CriticalMassMediaAppProcessingLog[] processingLogList = CriticalMassMediaAppProcessingLog.List(criticalMassMediaAppID);
            return processingLogList;
        }
        public static CriticalMassMediaAppProcessingLog[] ProcessingLogListFull()
        {
            CriticalMassMediaAppProcessingLog[] processingLogList = CriticalMassMediaAppProcessingLog.List();
            return processingLogList;
        }

        /************************************************************************************************/
        public static void PastProcessingTimeLog()
        {

            CriticalMassMediaApp[] appList = PastProcessingTimeLogList();

            string emailBuilder = "";
            bool hasRecords = false;

            for (int counter = 0; counter < appList.Length; counter++)
            {
                CMM.CriticalMassMediaApp cmmApp = appList[counter];

                emailBuilder += cmmApp.AppName + " (" + cmmApp.CriticalMassMediaAppID + ") hasn't run since: " + cmmApp.LastAccessedDate + "<br><br>";
                hasRecords = true;
            }

            if (hasRecords)
            {
                CMM.Email email = new Email(Email.INTRANET, 159);
                email.EmailRequestID = 161;
                email.Message = Functions.cmm_replace(email.Message, "[APP_LIST]", emailBuilder);
                email.Send();
            }

            
        }
        public static CriticalMassMediaApp[] PastProcessingTimeLogList()
        {

            string localFunction = "CriticalMassMediaApp.PastProcessingTimeLogList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaApp[] theList = new CriticalMassMediaApp[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-past-last-processing-log");
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaApp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaApp();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/



        public bool ConnectAppAccess(CMM.Personnel personnel, bool appAccess, bool appAllAccess)
        {

            /**************************************************************/
            /* if they have app access, then they are valid */
            /**************************************************************/
            if (appAccess)
            {
                return true;
            }

            /**************************************************************/
            /* if they app ALL ACCESS, then they are valid */
            /**************************************************************/
            if (appAllAccess)
            {
                return true;
            }

            /**************************************************************/
            //If the APP Alllows Glbal Access and User Has Global Access
            /**************************************************************/
            if ((this.AllowGlobalAccess) && (personnel.GlobalAccess))
            {
                return true;
            }

            /**************************************************************/
            //If the APP Alllows Employee Acccess and User is CMM Employee
            /**************************************************************/
            if ((this.AllowCMMEmployeeAccess) && (personnel.CMMEmployee))
            {
                return true;
            }

            /**************************************************************/
            //if they app allows specific permission
            /**************************************************************/
            if (this.AllowPermissions)
            {
                /**************************************************************/
                //if haven't loaded the Personnel Job List, then load it now
                /**************************************************************/
                if (personnel.PersonnelJobList == null)
                {
                    personnel.PersonnelJobList = CMM.Personnel.PersonnelJobs.JobListByPersonnel(personnel.PersonnelID);
                }

                //filter out only the ones for this app
                CMM.Personnel.PersonnelJobs[] jobList = Array.FindAll(personnel.PersonnelJobList, x => x.PersonnelID > 0); ;
                jobList = Array.FindAll(jobList, x => x.CriticalMassMediaAppID == this.CriticalMassMediaAppID);
                //if they have permissions for this app, then the are valid
                if (jobList.Length > 0)
                {
                    return true;
                }

            }

            /**************************************************************/
            //otherwise we don't have permissions
            /**************************************************************/
            return false;

        }
    }

    /************************************************************************************************/
    /************************************************************************************************/
    public class CriticalMassMediaAppHelp
    {
        /************************************************************************************************/
        private const int MasterTableID = 399;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CriticalMassMediaAppHelpID = 0;
        public int CriticalMassMediaAppID = 0;
         public string CriticalMassMediaAppHelpText = "";
        public bool InternalHelpOnly = false;

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /************************************************************************************************/

        /************************************************************************************************/
        public CriticalMassMediaAppHelp() { }
        public CriticalMassMediaAppHelp(int criticalMassMediaAppHelpID)
        {
            string localFunction = "CriticalMassMediaAppHelp(criticalMassMediaAppHelpID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-information");
                data.AddParam("@CriticalMassMediaAppHelpID", criticalMassMediaAppHelpID);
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
            string localFunction = "CriticalMassMediaAppHelp.LoadRecord(" + function + ")";
            try
            {
                this.CriticalMassMediaAppHelpID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppHelpID", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));
                this.CriticalMassMediaAppHelpText = DatabaseConnect.DataRowField(row, "CriticalMassMediaAppHelpText", localFunction);
                this.InternalHelpOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "InternalHelpOnly", localFunction));               
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaAppHelp.Add()";

            if (string.IsNullOrEmpty(this.CriticalMassMediaAppHelpText))
            {
                return JSON.jsonWrite(false, "You need to enter some text");
            }

            try
            {
                
                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CriticalMassMediaAppHelpID = data.NewID(true);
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


            if (this.CriticalMassMediaAppHelpID > 0)
            {
                this.Update("CriticalMassMediaAppHelpText", this.CriticalMassMediaAppHelpText);
            }
            return JSON.jsonWrite(true, this.CriticalMassMediaAppHelpID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CriticalMassMediaAppHelp.MasterTableID, fieldName, this.CriticalMassMediaAppHelpID, fieldValue);
        }
        public static void Update(int criticalMassMediaAppHelpID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CriticalMassMediaAppHelp criticalMassMediaAppHelp = new CriticalMassMediaAppHelp(criticalMassMediaAppHelpID);
            criticalMassMediaAppHelp.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {

            CriticalMassMediaAppHelp criticalMassMediaAppHelp = new CriticalMassMediaAppHelp(this.CriticalMassMediaAppHelpID);
            criticalMassMediaAppHelp.Update("DateRemoved", "getdate()");
            criticalMassMediaAppHelp.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        public string Update()
        {

            this.Update("CriticalMassMediaAppHelpText", this.CriticalMassMediaAppHelpText);

            return JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/


        public void Replace(string findValue, string replaceValue)
        {
            this.CriticalMassMediaAppHelpText = Functions.cmm_replace(this.CriticalMassMediaAppHelpText, findValue, replaceValue);
        }
        /************************************************************************************************/
        public static CriticalMassMediaAppHelp[] List(int criticalMassMediaAppID)
        {
            string localFunction = "CriticalMassMediaAppHelp.List(" + criticalMassMediaAppID + ")";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaAppHelp[] theList = new CriticalMassMediaAppHelp[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaAppHelp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaAppHelp();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/
    }
    /************************************************************************************************/
    /************************************************************************************************/

    /************************************************************************************************/
    /************************************************************************************************/
    public class CriticalMassMediaAppHelpFile
    {
        /************************************************************************************************/
        private const int MasterTableID = 404;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CriticalMassMediaAppHelpFileID = 0;
        public int CriticalMassMediaAppID = 0;
        public string FileName = "";
        public int FileType = 0;

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /************************************************************************************************/

        /************************************************************************************************/
        public CriticalMassMediaAppHelpFile() { }
        public CriticalMassMediaAppHelpFile(int criticalMassMediaAppHelpFileID)
        {
            string localFunction = "CriticalMassMediaAppHelpFile(criticalMassMediaAppHelpFileID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-file-information");
                data.AddParam("@CriticalMassMediaAppHelpFileID", criticalMassMediaAppHelpFileID);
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
            string localFunction = "CriticalMassMediaAppHelpFile.LoadRecord(" + function + ")";
            try
            {
                this.CriticalMassMediaAppHelpFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppHelpFileID", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));
                this.FileType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FileType", localFunction));
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "FileName.Add()";           

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-file-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CriticalMassMediaAppHelpFileID = data.NewID(true);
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


            if (this.CriticalMassMediaAppHelpFileID > 0)
            {
                this.Update("FileName", this.FileName);
            }
            return JSON.jsonWrite(true, this.CriticalMassMediaAppHelpFileID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CriticalMassMediaAppHelpFile.MasterTableID, fieldName, this.CriticalMassMediaAppHelpFileID, fieldValue);
        }
        public static void Update(int criticalMassMediaAppHelpFileID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CriticalMassMediaAppHelpFile criticalMassMediaAppHelpFile = new CriticalMassMediaAppHelpFile(criticalMassMediaAppHelpFileID);
            criticalMassMediaAppHelpFile.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {

            CriticalMassMediaAppHelpFile criticalMassMediaAppHelpFile = new CriticalMassMediaAppHelpFile(this.CriticalMassMediaAppHelpFileID);
            criticalMassMediaAppHelpFile.Update("DateRemoved", "getdate()");
            criticalMassMediaAppHelpFile.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        
        /************************************************************************************************/

        /************************************************************************************************/
        public static CriticalMassMediaAppHelpFile[] List(int criticalMassMediaAppID)
        {
            string localFunction = "CriticalMassMediaAppHelpFile.List(" + criticalMassMediaAppID + ")";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaAppHelpFile[] theList = new CriticalMassMediaAppHelpFile[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-help-file-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaAppHelpFile[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaAppHelpFile();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/

        public static string Upload()
        {
            int iUploadedCnt = 0;
            int criticalMassMediaAppID = Functions.FormDataNumber("CriticalMassMediaAppID");

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string documentPath = Globals.IntranetDocumentsPath();

            //link to thelp file path
            documentPath += "ApplicationHelpFiles\\";
            Functions.DirectoryCreate(documentPath);

            //link to application pat
            documentPath += criticalMassMediaAppID + "\\";
            Functions.DirectoryCreate(documentPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    string fullPath = documentPath + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        iUploadedCnt = iUploadedCnt + 1;

                        CriticalMassMediaAppHelpFile appHelpFile = new CriticalMassMediaAppHelpFile();
                        appHelpFile.CriticalMassMediaAppID = criticalMassMediaAppID;
                        appHelpFile.FileName = fileName;
                        appHelpFile.Add();
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
    }
    /************************************************************************************************/
    /************************************************************************************************/


    /************************************************************************************************/
    /************************************************************************************************/
    public class CriticalMassMediaAppProcessingLog
    {
        /************************************************************************************************/
        private const int MasterTableID = 400;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CriticalMassMediaAppProcessingLogID = 0;
        public int CriticalMassMediaAppID = 0;        
         public string ProcessingStartTime = "";
         public string ProcessingEndTime = "";
         public string ProcessingLastUpdated = "";
         public string ProcessingStatus = "";
        public int PersonnelID = 0;
        public int ResearchAnalystReportID = 0;
        public string ProcessingServer = "";

        public bool ProcessSuccess = false;
        /************************************************************************************************/

        /************************************************************************************************/
        public CriticalMassMediaAppProcessingLog() { }
        public CriticalMassMediaAppProcessingLog(int criticalMassMediaAppProcessingLogID)
        {
            string localFunction = "CriticalMassMediaAppProcessingLog(criticalMassMediaAppProcessingLogID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-information");
                data.AddParam("@CriticalMassMediaAppProcessingLogID", criticalMassMediaAppProcessingLogID);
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
            string localFunction = "CriticalMassMediaAppProcessingLog.LoadRecord(" + function + ")";
            try
            {
                this.CriticalMassMediaAppProcessingLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "criticalMassMediaAppProcessingLogID", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));
                this.ProcessingStartTime = DatabaseConnect.DataRowField(row, "ProcessingStartTime", localFunction);
                this.ProcessingEndTime = DatabaseConnect.DataRowField(row, "ProcessingEndTime", localFunction);
                this.ProcessingLastUpdated = DatabaseConnect.DataRowField(row, "ProcessingLastUpdated", localFunction);
                this.ProcessingServer = DatabaseConnect.DataRowField(row, "ProcessingServer", localFunction);
                this.ProcessingStatus = DatabaseConnect.DataRowField(row, "ProcessingStatus", localFunction);
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                this.ProcessSuccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessSuccess", localFunction));

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaAppProcessingLog.Add()";
           
            try
            {
                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                this.CriticalMassMediaAppProcessingLogID = data.NewID(true);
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


            if (this.CriticalMassMediaAppProcessingLogID > 0)
            {
            }
            return JSON.jsonWrite(true, this.CriticalMassMediaAppProcessingLogID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CriticalMassMediaAppProcessingLog.MasterTableID, fieldName, this.CriticalMassMediaAppProcessingLogID, fieldValue);
        }
        public static void Update(int criticalMassMediaAppProcessingLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CriticalMassMediaAppProcessingLog criticalMassMediaAppStepHelp = new CriticalMassMediaAppProcessingLog(criticalMassMediaAppProcessingLogID);
            criticalMassMediaAppStepHelp.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {

            CriticalMassMediaAppProcessingLog criticalMassMediaAppStepHelp = new CriticalMassMediaAppProcessingLog(this.CriticalMassMediaAppProcessingLogID);
            return JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CriticalMassMediaAppProcessingLog[] List(int criticalMassMediaAppID)
        {
            string localFunction = "CriticalMassMediaAppProcessingLog.List(" + criticalMassMediaAppID + ")";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaAppProcessingLog[] theList = new CriticalMassMediaAppProcessingLog[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaAppProcessingLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaAppProcessingLog();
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
                data.Dispose();
            }

            return theList;
        }
        public static CriticalMassMediaAppProcessingLog[] List()
        {
            string localFunction = "CriticalMassMediaAppProcessingLog.List(all)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaAppProcessingLog[] theList = new CriticalMassMediaAppProcessingLog[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-list-all");               
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaAppProcessingLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaAppProcessingLog();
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
                data.Dispose();
            }

            return theList;
        }
        public static void PurgeRecords()
        {
            string localFunction = "CriticalMassMediaAppProcessingLog.CleanUp";
            int purgeWeeks = Functions.cmm_cint(GlobalSettings.GetValue(160));

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-logs-purge");
                data.AddParam("@PurgeWeeks", purgeWeeks);
                data.Execute();                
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
        /************************************************************************************************/
    }
    /************************************************************************************************/
    /************************************************************************************************/

    /************************************************************************************************/
    /************************************************************************************************/
    public class CriticalMassMediaAppUpdateLog
    {
        /************************************************************************************************/
        private const int MasterTableID = 400;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CriticalMassMediaAppStepProcessingLogID = 0;
        public int CriticalMassMediaAppID = 0;
         public string ProcessingStartTime = "";
         public string ProcessingEndTime = "";
         public string ProcessingLastUpdated = "";
         public string ProcessingStatus = "";
        /************************************************************************************************/

        /************************************************************************************************/
        public CriticalMassMediaAppUpdateLog() { }
        public CriticalMassMediaAppUpdateLog(int criticalMassMediaAppStepProcessingLogID)
        {
            string localFunction = "CriticalMassMediaAppProcessingLog(criticalMassMediaAppStepProcessingLogID)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-information");
                data.AddParam("@CriticalMassMediaAppStepProcessingLogID", criticalMassMediaAppStepProcessingLogID);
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
            string localFunction = "CriticalMassMediaAppStepHelp.LoadRecord(" + function + ")";
            try
            {
                this.CriticalMassMediaAppStepProcessingLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppStepProcessingLogID", localFunction));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID", localFunction));
                this.ProcessingStartTime = DatabaseConnect.DataRowField(row, "ProcessingStartTime", localFunction);
                this.ProcessingEndTime = DatabaseConnect.DataRowField(row, "ProcessingEndTime", localFunction);
                this.ProcessingLastUpdated = DatabaseConnect.DataRowField(row, "ProcessingLastUpdated", localFunction);
                this.ProcessingStatus = DatabaseConnect.DataRowField(row, "ProcessingStatus", localFunction);

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "CriticalMassMediaAppProcessingLog.Add()";

            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-add");
                data.AddParam("@CriticalMassMediaAppID", this.CriticalMassMediaAppID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.CriticalMassMediaAppStepProcessingLogID = data.NewID(true);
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


            if (this.CriticalMassMediaAppStepProcessingLogID > 0)
            {
            }
            return JSON.jsonWrite(true, this.CriticalMassMediaAppStepProcessingLogID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CriticalMassMediaAppUpdateLog.MasterTableID, fieldName, this.CriticalMassMediaAppStepProcessingLogID, fieldValue);
        }
        public static void Update(int criticalMassMediaAppProcessingLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CriticalMassMediaAppProcessingLog criticalMassMediaAppStepHelp = new CriticalMassMediaAppProcessingLog(criticalMassMediaAppProcessingLogID);
            criticalMassMediaAppStepHelp.Update(fieldName, fieldValue, trackChanges);
        }
         public string Remove()
        {

            CriticalMassMediaAppProcessingLog criticalMassMediaAppStepHelp = new CriticalMassMediaAppProcessingLog(this.CriticalMassMediaAppStepProcessingLogID);
            return JSON.jsonWrite(true, "success");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CriticalMassMediaAppProcessingLog[] List(int criticalMassMediaAppID)
        {
            string localFunction = "CriticalMassMediaAppProcessingLog.List(" + criticalMassMediaAppID + ")";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CriticalMassMediaAppProcessingLog[] theList = new CriticalMassMediaAppProcessingLog[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "CriticalMassMediaApp_Process";
                data.AddParam("@Type", "criticalmassmedia-app-processing-log-list");
                data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                dt = data.GetData(true, localFunction);
                theList = new CriticalMassMediaAppProcessingLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CriticalMassMediaAppProcessingLog();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/
    }
    /************************************************************************************************/
    /************************************************************************************************/




}
