
using System.IO;
using System;
using System.Data;
namespace CMM
{
    public class CleanUp
    {

        //dion_delete  MediabaseStation.CMMStationID

        //*delete   Station.StationNameAlternate1 = "";//7800
        //*delete   StationStationNameAlternate2 = "";//7801
        //*delete   StationStationNameAlternate3 = ""; //7802
        //*delete     StationGSelectorCategoryDatabaseID = 0;  //7752 
        //dion_delte Station.NielsenMarketID = 0; //4162
        //dion_delte Station.NielsenFormatID = 0; //8154 - 3.29.22
        //dion_delte Station.MediabaseOwnerID = 0; //8154 - 3.29.22
        //dion_delete        Station.MediabaseMarketID = 0; //5582
        //dion_delete         public int Station.MediabaseFormatID = 0; //5583
        //dion_delete   public int CMMMarketID = 0; //fid 8218

        //dion delete from Station table
        //for TAA Scale(Spoke)
        //  public double TAAColorScaleRedLower = 0;
        //  public double TAAColorScaleRedUpper = 0;
        //  public double TAAColorScaleYellowLower = 0;
        //  public double TAAColorScaleYellowUpper = 0;
        //  public double TAAColorScaleGreenLower = 0;
        //    public double TAAColorScaleGreenUpper = 0;

        /******************************************************************************************/
        private const int CriticalMassMediaAppID = 73;
        public const int MasterTableID = 614;
        /******************************************************************************************/

        public int AdminCleanUpID = 0;
        public string AdminCleanUpName = "";
        public string FolderPath = "";
        public bool IncludeSubFolders = false;
        public int NumDays = 0;
        public int GlobalSettingID = 0;
        public string LastCleaned = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public int CriticalmassMediaAppID = 0;
        public bool Enabled = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;



        /*************************************************************************/
        #region
        public CleanUp() { }
        public CleanUp(int adminCleanUpID)
        {
            string localFunction = "CleanUp()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminCleanUp_Process";
                data.AddParam("@Type", "admin-cleanup-information");
                data.AddParam("@AdminCleanUpID", adminCleanUpID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            string localFunction = "CleanUp.LoadRecord()";


            try
            {
                this.AdminCleanUpID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminCleanUpID"));
                this.FolderPath = DatabaseConnect.DataRowField(row, "FolderPath");
                this.AdminCleanUpName = DatabaseConnect.DataRowField(row, "AdminCleanUpName");
                this.NumDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumDays"));
                this.GlobalSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GlobalSettingID"));
                this.CriticalmassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalmassMediaAppID"));
                this.IncludeSubFolders = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeSubFolders"));
                this.Enabled = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Enabled"));
                this.LastCleaned = DatabaseConnect.DataRowField(row, "LastCleaned");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CleanUp.MasterTableID, fieldName, this.AdminCleanUpID, fieldValue);
        }
        public static string Update(int adminCleanUpID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CleanUp record = new CleanUp(adminCleanUpID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "CleanUp.Add()";


            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AdminCleanUpName))
            {
                return CMM.JSON.jsonWrite(false, "Invalid Name");

            }
            try
            {

                data.StoredProcedure = "AdminCleanUp_Process";
                data.AddParam("@Type", "admin-cleanup-add");
                data.AddParam("@AdminCleanUpName", this.AdminCleanUpName);
                this.AdminCleanUpID = data.NewID();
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

            if (this.AdminCleanUpID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.AdminCleanUpID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Clean Up Option");
            }



        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, this.AdminCleanUpID.ToString());

        }
        #endregion
        /*************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.CleanUp.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.AdminCleanUpID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static CleanUp[] List()
        {
            string localFunction = "CleanUp.List";

            CleanUp[] cleanupList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "AdminCleanUp_Process";
                data.AddParam("@Type", "admin-cleanup-list");
                dt = data.GetData(true, localFunction);
                cleanupList = new CleanUp[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    cleanupList[counter] = new CleanUp();
                    cleanupList[counter].LoadRecord(row);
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
            return cleanupList;
        }
        public static CMM.CriticalMassMediaApp[] GetAppList()
        {
            /*************************************************************************/
            // 1.5.25
            // Get a list of all the CMM Apps and then filter out the ones that 
            // don't have proper settings
            /*************************************************************************/
            CMM.CriticalMassMediaApp[] appList = CMM.CriticalMassMediaApp.List();
            appList = Array.FindAll(appList, x => x.CleanDropFolder == true);
            appList = Array.FindAll(appList, x => x.CleanDropFolderNumDays > 0);

            return appList;
        }

        public static string ProcessAppOptions(string processingMessage)
        {

            return  "";
            /*************************************************************************/
            /* Get List Of Folders to Clean Up, and only the Enabled ones */
            /*************************************************************************/
            CMM.CriticalMassMediaApp[] appList = GetAppList();

            /*************************************************************************/
            /* loop through each clean up option and clean out the folders */
            /*************************************************************************/
            for (int counter = 0; counter < appList.Length; counter++)
            {
                CMM.CriticalMassMediaApp cmmApp = appList[counter];
                string folderPath = "";
                bool cleanSubFolders = cmmApp.CleanDropFolderIncludeSubfolders;
                int numHours = cmmApp.CleanDropFolderNumDays * 24; //24 hours in a day

                //get the folder for the drop folder
                if (cmmApp.DropFolderGlobalSettingID > 0)
                {
                    folderPath = CMM.GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);
                }

                //check if the folder exists, and if it does, continue
                bool folderExists = Functions.DirectoryExists(folderPath);
                if (folderExists)
                {
                    processingMessage += cmmApp.AppName;
                    //remove any folders that are over NUMHOURS old
                    if (cleanSubFolders)
                    {
                        Functions.CleanFilesFromFolderIncludingSubDirectories(folderPath, numHours);
                    }
                    else
                    {
                        Functions.CleanFilesFromFolder(folderPath, numHours);
                    }
                    //update the last cleaned date
                    cmmApp.Update("CleanDropFolderLastCleaned", "getdate()");
                }
                else
                {
                    processingMessage += "FAILED: NO FOLDER | " + cmmApp.AppName;

                }
            }



            return processingMessage;
        }
        public static string ProcessCleanUpOptions(string processingMessage)
        {
            /*************************************************************************/
            /* Get List Of Folders to Clean Up, and only the Enabled ones */
            /*************************************************************************/
            CMM.CleanUp[] cleanUpList = CMM.CleanUp.List();
            cleanUpList = Array.FindAll(cleanUpList, x => x.Enabled == true);
            cleanUpList = Array.FindAll(cleanUpList, x => x.NumDays > 0);

            /*************************************************************************/
            /* loop through each clean up option and clean out the folders */
            /*************************************************************************/
            for (int counter = 0; counter < cleanUpList.Length; counter++)
            {
                CMM.CleanUp cleanUp = cleanUpList[counter];
                string folderPath = "";
                bool cleanSubFolders = cleanUp.IncludeSubFolders;
                int numHours = cleanUp.NumDays * 24; //24 hours in a day

                if (cleanUp.GlobalSettingID > 0)
                {
                    folderPath = CMM.GlobalSettings.GetValue(cleanUp.GlobalSettingID);
                }
                else
                {
                    folderPath = cleanUp.FolderPath;
                }

                //check if the folder exists, and if it does, continue
                bool folderExists = Functions.DirectoryExists(folderPath);
                if (folderExists)
                {
                    //remove any folders that are over NUMHOURS old
                    if (cleanSubFolders)
                    {
                        Functions.CleanFilesFromFolderIncludingSubDirectories(folderPath, numHours);
                    }
                    else
                    {
                        Functions.CleanFilesFromFolder(folderPath, numHours);
                    }
                    //update the last cleaned date
                    cleanUp.Update("LastCleaned", "getdate()");

                    processingMessage += "CleanUp: " + cleanUp.AdminCleanUpName;
                }
                else
                {
                    cleanUp.Update("Enabled", false);
                    processingMessage += "FAILED | NO FOLDER | CleanUp: " + cleanUp.AdminCleanUpName;

                }



            }



            return processingMessage;
        }




        public static void Process()
        {
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CleanUp.CriticalMassMediaAppID);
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

            string processingMessage = "";
            bool processingSuccess = false;
            string startTime = DateTime.Now.ToString();

            //blank out the processing log
            CMM.GlobalSettings globalSettings = new CMM.GlobalSettings(366);
            globalSettings.Update("GlobalSettingValue", "");

            processingMessage += "<strong>Start Time:</strong> " + startTime + "<br>";
            globalSettings.Update("GlobalSettingValue", processingMessage, false);

            try
            {
                /*************************************************************************/
                //let's do folder cleanup ups
                /*************************************************************************/
                #region
                /*************************************************************************/
                //let's do the APP Opptions
                /*************************************************************************/
                processingMessage += ProcessAppOptions(processingMessage);
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //let's do the CLEAN UP Opptions
                /*************************************************************************/
                //processingMessage += ProcessCleanUpOptions(processingMessage);
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //clean up User Data Downloads
                /*************************************************************************/
                CMM.CleanUp.UserDataDownloadRootFolder(360);
                processingMessage += "<strong>User Data Download Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //clean up the Survey Media Folder
                /*************************************************************************/
                CMM.Project.CleanUp_SurveyMediaFiles();
                processingMessage += "<strong>Survey Media Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                #endregion

                /*************************************************************************/
                //let's do database cleanup
                /*************************************************************************/
                #region
                //Change Logs
                ChangeLog.CleanUp();  //variable 247 - 24months
                processingMessage += "<strong>Change Logs:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //purge the records---Value 160 - Currently 12 weeks
                /*************************************************************************/
                CMM.CriticalMassMediaAppProcessingLog.PurgeRecords();
                processingMessage += "<strong>Purge Records:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //Web Page Visists
                /*************************************************************************/
                AdminPages.CleanUp(); //variable 248 - 18months
                processingMessage += "<strong>Admin Pages:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //clean up the GSelectorCoding
                /*************************************************************************/
                CMM.CMMGSelectorServerStation.CleanUp.RunCleanUp();
                processingMessage += "<strong>GSelector Coding Records:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //get rid of tiny urls
                /*************************************************************************/
                CMM.TinyURL.CleanUp(24);
                processingMessage += "<strong>Tiny URL:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);


                /*************************************************************************/
                //clean up the GSelector Coding Event
                /*************************************************************************/
                CMM.GSelectorCoding.Event.CleanUp(100); //100 days
                processingMessage += "<strong>GSelector Coding Event Log:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);

                /*************************************************************************/
                //bad test data
                /*************************************************************************/
                CMM.Test.CleanUp.Process();
                processingMessage += "<strong>Bad Test Data:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);


                #endregion








                //FINISHED
                processingMessage += "<strong>Finished:</strong> " + DateTime.Now.ToString() + "<br>";
                globalSettings.Update("GlobalSettingValue", processingMessage, false);


                if (1 == 2)
                {

                    /*************************************************************************/
                    //OTHER FOLDERS
                    /*************************************************************************/
                    CMM.CleanUp.NielsenInsight(9500); //13 months
                    processingMessage += "<strong>Nielsen Insight Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.NielsenCPR(9500); //13 months
                    processingMessage += "<strong>Nielsen CPR Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.KicksAndKisses(8760); //1 year
                    processingMessage += "<strong>Kicks and Kisses Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.ResearchFrequency(8760); //1yr
                    processingMessage += "<strong>Research Frequency Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.CumeDensity(1080); //45 days
                    processingMessage += "<strong>Cume Density Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.DemoDaypartIndex(1080); //45
                    processingMessage += "<strong>Demo Day Part Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.QHChartBuilders(2160); //90 days
                    processingMessage += "<strong>Ratings Dashboards:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.RatingsBuilder(2160); //90 days
                    processingMessage += "<strong>Ratings Builder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.QHChartBuilder(1080); //45 days
                    processingMessage += "<strong>QH Chart Builder Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.ZapReports(1080); //45 days
                    processingMessage += "<strong>Zap Reports Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.MarketHighlights(4320); //6 months - 180 days
                    processingMessage += "<strong>Market Highlights Folder:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    CMM.CleanUp.ArchitectureXray(4320); //6 months - 180 days
                    processingMessage += "<strong>Arch XRay Folders:</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);



                    //3M Worksheet files
                    CMM.Worksheet3m.CleanUp.RunProcess();
                    processingMessage += "<strong>3M Worksheet (BOT Files):</strong> " + DateTime.Now.ToString() + "<br>";
                    globalSettings.Update("GlobalSettingValue", processingMessage, false);

                    //walkthrough data

                    //airplay logs
                    //
                    CMM.MediabaseAirPlayLogs.CleanUp.Process();
                    processingMessage += "<strong>Mediabase Airplay Logs:</strong> " + DateTime.Now.ToString() + "<br>";

                    //G
                    CMM.SongStationGSelectorSettting.CleanUp(); //variable 253 - 36months
                    processingMessage += "<strong>GSelector Logs:</strong> " + DateTime.Now.ToString() + "<br>";

                    //4.11.22 - Consolidated Proejct (Project Type ID = 132,133,134,135)
                    CMM.ConsolidatedProcessing.MonthlyCleanUp();
                    processingMessage += "<strong>Consolidate Test Reports:</strong> " + DateTime.Now.ToString() + "<br>";

                    //7.30.22 - Cleanup SurveyPostReadLog
                    //CMM.SurveyPostReadLog.CleanUp();
                    processingMessage += "<strong>Survey Post Read Log:</strong> " + DateTime.Now.ToString() + "<br>";

                } //1==2
                processingSuccess = true;
            }
            catch (Exception ex)
            {
                processingMessage += "<hr>";
                processingMessage += "ERROR: " + ex.Message;
            }


            /*************************************************************************************************************/
            string endTime = DateTime.Now.ToString();

            //Close the processing log
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion


            //build the new email
            Email email = new Email(Email.INTRANET, 198);
            email.To = Globals.MASTER_EMAIL;
            //make updates to subject and message
            email.Message = Functions.cmm_replace(email.Message, "[START_TIME]", startTime);
            email.Message = Functions.cmm_replace(email.Message, "[END_TIME]", endTime);
            email.Message = Functions.cmm_replace(email.Message, "[PROCESS_STEPS]", processingMessage);

            if (processingSuccess)
            {
                email.Subject = Functions.cmm_replace(email.Subject, "[PROCESS_SUCCESS]", "Success");
            }
            else
            {
                email.Subject = Functions.cmm_replace(email.Subject, "[PROCESS_SUCCESS]", "FAILED");
            }
            email.Send();
            /*************************************************************************************************************/


        }



        public static void StationReviewZip(int numHours = 24)
        {
            //numhours by default = 24 hours or 1 days

            //get the main folder
            string processedFolder = CMM.StationReview.ZipFolder();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void NielsenInsight(int numHours = 9500)
        {
            //numhours by default = 9500 - apprx 13 months

            //get the main folder
            string processedFolder = GlobalSettings.GetValue(89); //nielsen ingsiht


            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void NielsenCPR(int numHours = 9500)
        {
            //numhours by default = 9500 - apprx 13 months

            //get the main folder
            string processedFolder = GlobalSettings.GetValue(87); //nielsen CPR


            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void KicksAndKisses(int numHours = 8760)
        {
            //numhours by default = 8760 1yr

            //get the main folder
            string processedFolder = Globals.KicksAndKissesReporFilePath();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void ResearchFrequency(int numHours = 8760)
        {
            //numhours by default = 8760 1yr

            //get the main folder
            string processedFolder = Globals.ResearchFrequencyReportRawFilePath();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void CumeDensity(int numHours = 2160)
        {
            //numhours by default =2160 90 days

            //get the main folder
            string processedFolder = CMM.CumeDensityReport.ReportFolder();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void DemoDaypartIndex(int numHours = 2160)
        {
            //numhours by default =2160 90 days

            //get the main folder
            string processedFolder = DemoDaypartReport.ReportFolder();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void QHChartBuilders(int numHours = 2160)
        {
            //numhours by default =2160 90 days

            //get the main folder
            string processedFolder = GlobalSettings.GetValue(345);

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void RatingsBuilder(int numHours = 2160)
        {
            //numhours by default =2160 90 days
            return;

            //get the main folder
            string processedFolder = CMM.RatingsBuilderReports.ReportFolder();


            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void QHChartBuilder(int numHours = 1080)
        {
            //numhours by default = 1080 45 days

            //get the main folder
            string processedFolder = Globals.QHChartBuilderServerPath();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void ZapReports(int numHours = 1080)
        {
            //numhours by default = 1080 45 days

            //get the main folder
            string processedFolder = ZapReport.FolderLocation();
            processedFolder += "\\processed\\";

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }
        public static void MarketHighlights(int numHours = 4320)
        {
            //numhours by default = 4320 - 6 months

            //get the main folder
            string processedFolder = GlobalSettings.GetValue(319);

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }

        public static void ArchitectureXray(int numHours = 4320)
        {
            //numhours by default = 4320 - 6 months

            //get the main folder
            string processedFolder = Globals.ArchitectureXRayPath();

            //remove any folders that are over NUMHOURS old
            Functions.CleanFolder(processedFolder, numHours, true);

            //get a list of all the folders in this directory
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string directoryName = processDirectoryList[directoryCounter];
                Functions.CleanFilesFromFolder(directoryName, numHours);
            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }


        public static void UserDataDownloadRootFolder(int numHours = 720)
        {
            //numhours by default = 720 hours or 30 days

            //get the main folder
            string processedFolder = Globals.ClientSaveAsPath();

            //get a list of all the folders in this directory (user folders
            string[] processDirectoryList = Directory.GetDirectories(processedFolder);
            for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
            {
                string userDirectoryName = processDirectoryList[directoryCounter];


                Console.WriteLine(directoryCounter + " of " + processDirectoryList.Length + ": " + userDirectoryName);

                //get all the folders within the UserFolder
                string[] userDirectoryList = Directory.GetDirectories(userDirectoryName);

                //loop thorough all the folders inside the user folder
                for (int userDirectoryCounter = 0; userDirectoryCounter < userDirectoryList.Length; userDirectoryCounter++)
                {
                    string userSubDirectoryName = userDirectoryList[userDirectoryCounter];
                    Functions.CleanFilesFromFolder(userSubDirectoryName, numHours);

                    string[] userReportDirectoryList = Directory.GetDirectories(userSubDirectoryName);
                    for (int userReportDirectoryCounter = 0; userReportDirectoryCounter < userReportDirectoryList.Length; userReportDirectoryCounter++)
                    {
                        string userReportDirectoryName = userReportDirectoryList[userReportDirectoryCounter];
                        Functions.CleanFilesFromFolder(userReportDirectoryName, numHours);

                        string[] userReportSubDirectoryList = Directory.GetDirectories(userReportDirectoryName);
                        for (int userReportSubDirectoryCounter = 0; userReportSubDirectoryCounter < userReportSubDirectoryList.Length; userReportSubDirectoryCounter++)
                        {
                            string userReportSubDirectoryName = userReportSubDirectoryList[userReportSubDirectoryCounter];
                            Functions.CleanFilesFromFolder(userReportSubDirectoryName, numHours);

                            string[] subDirectoryfileList = Directory.GetFiles(userReportSubDirectoryName);
                            if (subDirectoryfileList.Length == 0)
                            {
                                Functions.RemoveDirectory(userReportSubDirectoryName);
                            }
                        }
                        string[] fileList = Directory.GetFiles(userReportDirectoryName);
                        if (fileList.Length == 0)
                        {
                            Functions.RemoveDirectory(userReportDirectoryName);
                        }
                    }

                    string[] subDirectoryFileList = Directory.GetFiles(userSubDirectoryName);
                    if (subDirectoryFileList.Length == 0)
                    {
                        Functions.RemoveDirectory(userSubDirectoryName);
                    }
                }

                //now clean out their root folder
                Functions.CleanFilesFromFolder(userDirectoryName, numHours);

                DirectoryInfo directoryInfo = new DirectoryInfo(userDirectoryName);
                int personnelID = CMM.Functions.cmm_cint(directoryInfo.Name);
                if (personnelID > 0)
                {
                    CMM.Personnel checkPersonnel = new CMM.Personnel(personnelID);

                    //if we can't find the user record delete the whole directory
                    if (checkPersonnel.PersonnelID == 0)
                    {
                        Functions.RemoveDirectory(userDirectoryName, true);
                    }
                }

            }

            //now cleanup anything in the main folder
            Functions.CleanFilesFromFolder(processedFolder, numHours);
        }

    }
}
