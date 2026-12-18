using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class StationReview
    {        
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 148;
        /*************************************************************************/

        public StationReview()
        {

        }

        public static Project[] List(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Project[] stationReviewProjectList = null;
            string localFunction = "StationReview.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-project-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                stationReviewProjectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewProjectList[rowCounter] = new Project();
                    stationReviewProjectList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewProjectList;
        }

        public static Project[] List(int personnelID, int year, string stationReviewFilterType, int marketID, int formatID, int stationID, string stationReviewProjectStatusTypeList, string quarter, int marketRank, int evppID, int svppID, int stationReviewTypeID)
        {
            //get the full list 
            Project[] stationReviewProjectList = List(stationReviewTypeID);
            Station[] stationPermissionList = null;

            //if we have a personnel id (means it coming from connect, then get their permissio nlist
            if (personnelID > 0)
            {
                Personnel personnel = new Personnel(personnelID);
                stationPermissionList = StationReview.StationPermissionList(personnel, stationReviewTypeID);
            }

            //filter based on type Station Review Tyep
            stationReviewProjectList = Array.FindAll(stationReviewProjectList, x => x.StationReviewTypeID == stationReviewTypeID);
            
           

            for (int projectCounter = 0; projectCounter < stationReviewProjectList.Length; projectCounter++)
            {
                //get reference to the project and load the sales order
                Project stationReviewProject = stationReviewProjectList[projectCounter];
                stationReviewProject.FilterRecord = false;
                stationReviewProject.LoadSalesOrder();

                //based on the the complete status, turn on the records filter
                #region

                if (stationReviewProjectStatusTypeList == "0")
                {
                    stationReviewProject.FilterRecord = true;
                }
                else
                {
                    string[] stationReviewProjectStatusTypeArray = Functions.Split(stationReviewProjectStatusTypeList);

                    for (int counter = 0; counter < stationReviewProjectStatusTypeArray.Length; counter++)
                    {
                        int stationReviewProjectStatusTypeID = Functions.cmm_cint(stationReviewProjectStatusTypeArray[counter]);

                        if (stationReviewProject.StationReviewProjectStatusTypeID == stationReviewProjectStatusTypeID)
                        {
                            stationReviewProject.FilterRecord = true;
                        }
                    }
                }
                
                #endregion

                //if it's still filtered, let's check the year information
                if (stationReviewProject.FilterRecord)
                {
                    if ((year != 0) && (stationReviewProject.salesOrder.Year != year))
                    {
                        stationReviewProject.FilterRecord = false;
                    }

                    if ((quarter != "") && (stationReviewProject.salesOrder.SalesOrderQuarter != quarter))
                    {
                        stationReviewProject.FilterRecord = false;

                    }
                }

                //if we are still valid on the filter, let's check the other information (market, staiton, format)
                if ((stationReviewProject.FilterRecord) && (stationReviewFilterType != "All"))
                {
                    //get the station information for the project
                    CMM.Station station = new Station(stationReviewProject.salesOrder.StationID);
                    
                    switch (stationReviewFilterType)
                    {
                        case "Market":
                            if (station.MarketID != marketID)
                            {
                                stationReviewProject.FilterRecord = false;
                            }
                            break;
                        case "MarketRank":
                            CMM.Market market = new Market(station.MarketID);
                            CMM.NielsenMarket nielsenMarket = new NielsenMarket(market.NielsenMarketID);
                            if ((nielsenMarket.NielsenMarketRank > marketRank) && (nielsenMarket.NielsenMarketRank > 0))
                            {
                                stationReviewProject.FilterRecord = false;
                            }
                            break;
                        case "Format":
                            if (station.FormatID != formatID)
                            {
                                stationReviewProject.FilterRecord = false;
                            }
                            break;
                        case "Station":
                            if (station.StationID != stationID)
                            {
                                stationReviewProject.FilterRecord = false;
                            }
                            break;
                        case "EVPP":
                            string stationEVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id");
                            int stationEVPPID = Functions.cmm_cint(stationEVPP);
                            if (stationEVPPID != evppID)
                            {
                                stationReviewProject.FilterRecord = false;
                            }
                            break;
                        case "SVPP":
                            string stationSVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "SVPP", "id");
                            int stationSVPPID = Functions.cmm_cint(stationSVPP);
                            if (stationSVPPID != svppID)
                            {
                                stationReviewProject.FilterRecord = false;
                            }                            
                            break;
                    }
                }

                //if we are connect, then filter out
                if (personnelID > 0)
                {

                    bool permissionFound = false;
                    for (int permissionCounter = 0; permissionCounter < stationPermissionList.Length; permissionCounter++)
                    {
                        Station permissionStation = stationPermissionList[permissionCounter];

                        if (permissionStation.StationID == stationReviewProject.salesOrder.StationID)
                        {
                            permissionFound = true;
                        }

                    }
                
                    if (!permissionFound)
                        {
                        stationReviewProject.FilterRecord = false;
                    }
                }

            }

            //filter based on options
            stationReviewProjectList = Array.FindAll(stationReviewProjectList, x => x.FilterRecord == true); 



            return stationReviewProjectList;
        }

        public static Market[] StationReviewMarketList(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Market[] marketList = null;
            string localFunction = "StationReview.StationReviewMarketList";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-market-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                marketList = new Market[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    marketList[rowCounter] = new Market();
                    marketList[rowCounter].LoadRecord(row);
                    rowCounter++;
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

            return marketList;

        }
        public static String[] StationReviewYearList(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            string[] yearList = null;
            string localFunction = "StationReview.StationReviewYearList";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-year-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                yearList = new string[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    yearList[rowCounter] = DatabaseConnect.DataRowField(row, "SalesOrderYear", localFunction);
                    rowCounter++;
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

            return yearList;

        }

        public static string GenerateDirectLink(int projectID)
        {
            string link = "";

            link = Functions.WebsiteConnect() + "station-review/station-review-index.aspx";
            string projectEncode = Hashcode.EncodeValue(projectID);

            link += "?sr=" + projectEncode;
            return link;
        }

        public static int GetProjectIDFromDirectLink(string linkData)
        {
            if (!String.IsNullOrEmpty(linkData))
            {
                int projectID = Functions.cmm_cint(Hashcode.DecodeValue(linkData));
                return projectID;
            }

            return 0;
        }

        public static DropDownData[] StationReviewYearDropDownList(int stationReviewTypeID)
        {
            string[] yearList = StationReviewYearList(stationReviewTypeID);

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[yearList.Length + 1];

            int recordCounter = 0;

            dropDownList[recordCounter] = new CMM.DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "-- All --";
            recordCounter++;

            for (int counter = 0; counter < yearList.Length; counter++)
            {
                string year = yearList[counter];

                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = year;
                dropDownList[recordCounter].DropDownDescription = year;
                recordCounter++;
            }

            return dropDownList;
        }
        public static DropDownData[] StationReviewMarketDropDownList(int stationReviewTypeID)
        {
            Market[] marketList = StationReviewMarketList(stationReviewTypeID);
            return CMM.Market.DropDownList(marketList);
        }
        public static Format[] StationReviewFormatList(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Format[] formatList = null;
            string localFunction = "StationReview.StationReviewFormatList";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-format-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                formatList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    formatList[rowCounter] = new Format();
                    formatList[rowCounter].LoadRecord(row);
                    rowCounter++;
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

            return formatList;

        }
        public static DropDownData[] StationReviewFormatDropDownList(int stationReviewTypeID)
        {
            Format[] formatList = StationReviewFormatList(stationReviewTypeID);
            return CMM.Format.DropDownList(formatList);
        }
        public static Station[] StationReviewStationList(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Station[] stationList = null;
            string localFunction = "StationReview.StationReviewStationList";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-station-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    stationList[rowCounter] = new Station();
                    stationList[rowCounter].LoadRecord(row);
                    rowCounter++;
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

            return stationList;

        }
        public static DropDownData[] StationReviewStationDropDownList(int stationReviewTypeID)
        {
            Station[] stationList = StationReviewStationList(stationReviewTypeID);
            return CMM.Station.DropDownList(stationList);
        }
        /*************************************************************************/
        /*************************************************************************/
        public static void AddDefaults(Project project)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewCategorySetup.AddDefaults()";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-add-defaults");
                data.AddParam("@ProjectID", project.ProjectID);
                data.AddParam("@UserName", Functions.CurrentUser());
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

        

        /*************************************************************************/
        //zip options
        /*************************************************************************/
        public static string ZipFolder()
        {
            int personnelID = 0;
            string zipFullPath = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(zipFullPath);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationReview.CriticalMassMediaAppID);
            zipFullPath += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(zipFullPath);

            return zipFullPath;

        }
        public static string ZipTempDirectory(int projectID)
        {
            string zipFullPath = ZipFolder();

            string zipDirectory = zipFullPath + projectID + "_" + Functions.DateTimeStamp() + "\\";
            Functions.DirectoryCreate(zipDirectory);

            return zipDirectory;
        }

        public static string ZipFiles(int projectID)
        {

            //clean out old files
            CleanFolder();

            string fileLink = "";
            CMM.Project project = new Project(projectID);

            string zipFileName = project.ProjectName;
            zipFileName = Functions.CleanFileName(zipFileName) + "_" + Functions.DateTimeStamp();
            zipFileName += ".zip";

            //get path
            string zipFullPath = StationReview.ZipFolder();

            //get the zi Director
            string zipDirectory = ZipTempDirectory(projectID);

            string zipCompletePathFileName = zipFullPath + zipFileName;

            CMM.StationReviewGroupSetup[] stationReviewGroupSetupList = CMM.StationReviewGroupSetup.ListByProject(projectID);
            CMM.StationReviewCategorySetup[] stationReviewCategorySetupList = CMM.StationReviewCategorySetup.ListByProject(projectID);


            int totalFiles = 0;
            for (int counter = 0; counter < stationReviewGroupSetupList.Length; counter++)
            {
                CMM.StationReviewGroupSetup stationReviewGroupSetup = stationReviewGroupSetupList[counter];
                CMM.StationReviewGroupType stationReviewGroupType = new CMM.StationReviewGroupType(stationReviewGroupSetup.StationReviewGroupTypeID);

                CMM.StationReviewCategorySetup[] newStationReviewCategorySetupList = CMM.StationReviewCategorySetup.ListByGroupSetupID(stationReviewCategorySetupList, stationReviewGroupSetup.StationReviewGroupSetupID);

                for (int categoryCounter = 0; categoryCounter < newStationReviewCategorySetupList.Length; categoryCounter++)
                {
                    StationReviewCategorySetup stationReviewCategorySetup = newStationReviewCategorySetupList[categoryCounter];
                    StationReviewCategorySetupFile[] fileList = StationReviewCategorySetupFile.ListByCategorySetupID(stationReviewCategorySetup.StationReviewCategorySetupID);

                    for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                    {
                        StationReviewCategorySetupFile stationReviewCategorySetupFile = fileList[fileCounter];

                        string setupFilePath = stationReviewCategorySetupFile.FilePath();
                        string copyFilePath = zipDirectory + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;
                        Functions.FileCopy(setupFilePath, copyFilePath);
                        totalFiles++;
                    }
                }

            }



            if (totalFiles == 0)
            {
                //now remove the temp folder
                Functions.RemoveDirectory(zipDirectory, true);
                return "No Files To Zip";
            }

            //else
            ZipFile.CreateFromDirectory(zipDirectory, zipCompletePathFileName);

            //now remove the temp folder
            Functions.RemoveDirectory(zipDirectory, true);

            //let's build the file download

            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(0);

            downloadLog.CriticalMassMediaAppID = StationReview.CriticalMassMediaAppID;
            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

            downloadLog.FileName = zipFileName;
            downloadLog.Update("FileName", downloadLog.FileName);

            fileLink = downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);

            return fileLink;
        }
        public static void CleanFolder()
        {
            CMM.CleanUp.StationReviewZip();
        }
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationReview.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.StationReviewAllAccess) || (personnel.StationReviewAccess))
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
        public static Station[] FullStationList(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            string localFunction = "StationReview.FullStationList(" + stationReviewTypeID + ")";
            int counter = 0;
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-full-station-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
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
        public static Station[] StationPermissionList(Personnel personnel, int stationReviewTypeID)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList(stationReviewTypeID);

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.StationReviewAllAccess);

            //return the list
            return filteredStationList;

        }
        #endregion
        /*************************************************************************/
    }
    public class StationReviewGroupSetup
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public const int MasterTableID = 429;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewGroupSetupID = 0;
        public int ProjectID = 0;
        public int StationReviewGroupTypeID = 0;
        public int StationReviewStatusCodeTypeID = 0;
        public string AnalysisReview = "";
        public string AnalysisReviewCMM = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string StationReviewStatusCodeUpdatedDate = "";
        public int StationReviewStatusCodeUpdatedBy = 0;

        //for filtering
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewGroupSetup(int stationReviewGroupSetupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewGroupSetup(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-setup-information");
                data.AddParam("@StationReviewGroupSetupID", stationReviewGroupSetupID);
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
        public StationReviewGroupSetup()
        {

        }

        public static StationReviewGroupSetup GetRecordByProjectGroupType(int projectID, int stationReviewGroupTypeID)
        {
            StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup();
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewGroupSetup(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-setup-information-by-project-group-type-id");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@StationReviewGroupTypeID", stationReviewGroupTypeID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewGroupSetup.LoadRecord(row, localFunction);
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

            return stationReviewGroupSetup;
        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "GenreFormat.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewGroupSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewGroupSetupID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.StationReviewGroupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewGroupTypeID", localFunction));
                this.StationReviewStatusCodeTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewStatusCodeTypeID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AnalysisReview = DatabaseConnect.DataRowField(row, "AnalysisReview", localFunction);
                this.AnalysisReviewCMM = DatabaseConnect.DataRowField(row, "AnalysisReviewCMM", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.StationReviewStatusCodeUpdatedDate = DatabaseConnect.DataRowField(row, "StationReviewStatusCodeUpdatedDate", localFunction);
                this.StationReviewStatusCodeUpdatedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewStatusCodeUpdatedBy", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewGroupSetup.MasterTableID, fieldName, this.StationReviewGroupSetupID, fieldValue, trackChanges);

            switch (fieldName)
            {
                case "StationReviewStatusCodeTypeID":
                    this.Update("StationReviewStatusCodeUpdatedDate", "getdate()");
                    this.Update("StationReviewStatusCodeUpdatedBy", Functions.IntranetUserID());
                    break;
            }
        }
        public static string Update(int stationReviewGroupSetupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewGroupSetupID);
            stationReviewGroupSetup.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewGroupSetup.Add()";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-setup-add");
                data.AddParam("@ProjectiD", this.ProjectID);
                data.AddParam("@StationReviewGroupTypeID", this.StationReviewGroupTypeID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewGroupSetupID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewGroupSetupID.ToString());

        }
        public static void Remove(int stationReviewGroupSetupID)
        {
            StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewGroupSetupID);
            stationReviewGroupSetup.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewGroupSetup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewGroupSetupID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        public static StationReviewGroupSetup[] ListByProject(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewGroupSetup[] stationReviewGroupSetupList = null;
            string localFunction = "StationReviewGroupSetup.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-setup-list-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                stationReviewGroupSetupList = new StationReviewGroupSetup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewGroupSetupList[rowCounter] = new StationReviewGroupSetup();
                    stationReviewGroupSetupList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewGroupSetupList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   



        #endregion

        public string WriteStatusCode()
        {

            string statusCode = "";
            StationReviewStatusCodeType stationReviewStatusCodeType = new StationReviewStatusCodeType(this.StationReviewStatusCodeTypeID);

            statusCode = "<span style=\"color: " + stationReviewStatusCodeType.StationReviewStatusCodeTypeColor + "\" class=\"bi bi-circle-fill pointer\"></span>";

            return statusCode;
        }

        public static string ZipFiles(int stationReviewGroupSetupID)
        {
            //clean out old files
            StationReview.CleanFolder();


            int personnelID = 0;

            string fileLink = "";
            StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewGroupSetupID);
            CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);

            string zipFileName = project.ProjectName;
            zipFileName = Functions.CleanFileName(zipFileName) + "_" + Functions.DateTimeStamp();
            zipFileName += ".zip";

            string zipFullPath = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(zipFullPath);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.StationReview.CriticalMassMediaAppID);
            zipFullPath += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(zipFullPath);

            string zipDirectory = zipFullPath + project.ProjectID + "_" + Functions.DateTimeStamp() + "\\";
            Functions.DirectoryCreate(zipDirectory);

            string zipCompletePathFileName = zipFullPath + zipFileName;
           
            CMM.StationReviewCategorySetup[] stationReviewCategorySetupList = CMM.StationReviewCategorySetup.ListByProject(stationReviewGroupSetup.ProjectID);
            stationReviewCategorySetupList = StationReviewCategorySetup.ListByGroupSetupID(stationReviewCategorySetupList, stationReviewGroupSetupID);
            for (int setupCounter = 0; setupCounter < stationReviewCategorySetupList.Length; setupCounter++)
            {
                StationReviewCategorySetup stationReviewCategorySetup = stationReviewCategorySetupList[setupCounter];
                StationReviewCategorySetupFile[] fileList = StationReviewCategorySetupFile.ListByCategorySetupID(stationReviewCategorySetup.StationReviewCategorySetupID);

                for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++ )
                {
                    StationReviewCategorySetupFile stationReviewCategorySetupFile = fileList[fileCounter];

                    string setupFilePath = stationReviewCategorySetupFile.FilePath();
                    string copyFilePath = zipDirectory + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;
                    Functions.FileCopy(setupFilePath, copyFilePath);
                }

            }


            ZipFile.CreateFromDirectory(zipDirectory, zipCompletePathFileName);


            //now remove the temp folder
            Functions.RemoveDirectory(zipDirectory,true);

            //let's build the file download

            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(personnelID);

            downloadLog.CriticalMassMediaAppID = StationReview.CriticalMassMediaAppID;
            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

            downloadLog.FileName = zipFileName;
            downloadLog.Update("FileName", downloadLog.FileName);

            fileLink = downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);

            return fileLink;
        }
    }

    public class StationReviewCategorySetup
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public const int MasterTableID = 434;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewCategorySetupID = 0;
        public int StationReviewGroupSetupID = 0;
        public int StationReviewCategoryTypeID = 0;
        public int StationReviewStatusCodeTypeID = 0;
         public string DateClaimed = "";
        public int ClaimedBy = 0;
        public string AnalysisReview = "";
        public string AnalysisReviewCMM = "";
        public string AnalysisReviewImage = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string StationReviewStatusCodeUpdatedDate = "";
        public int StationReviewStatusCodeUpdatedBy = 0;

        //for filtering
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewCategorySetup(int stationReviewCategorySetupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewCategorySetup(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-information");
                data.AddParam("@StationReviewCategorySetupID", stationReviewCategorySetupID);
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
        public StationReviewCategorySetup()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewCategorySetup.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewCategorySetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCategorySetupID", localFunction));
                this.StationReviewGroupSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewGroupSetupID", localFunction));
                this.StationReviewCategoryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCategoryTypeID", localFunction));
                this.StationReviewStatusCodeTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewStatusCodeTypeID", localFunction));                
                this.DateClaimed = DatabaseConnect.DataRowField(row, "DateClaimed", localFunction);
                this.ClaimedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ClaimedBy", localFunction));
                this.AnalysisReview = DatabaseConnect.DataRowField(row, "AnalysisReview", localFunction);
                this.AnalysisReviewCMM = DatabaseConnect.DataRowField(row, "AnalysisReviewCMM", localFunction);
                this.AnalysisReviewImage = DatabaseConnect.DataRowField(row, "AnalysisReviewImage", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.StationReviewStatusCodeUpdatedDate = DatabaseConnect.DataRowField(row, "StationReviewStatusCodeUpdatedDate", localFunction);
                this.StationReviewStatusCodeUpdatedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewStatusCodeUpdatedBy", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewCategorySetup.MasterTableID, fieldName, this.StationReviewCategorySetupID, fieldValue, trackChanges);

            switch (fieldName)
            {
                case "StationReviewStatusCodeTypeID":
                    this.Update("StationReviewStatusCodeUpdatedDate", "getdate()");
                    this.Update("StationReviewStatusCodeUpdatedBy", Functions.IntranetUserID());
                    break;                
            }
        }
        public static string Update(int stationReviewCategorySetupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(stationReviewCategorySetupID);
            stationReviewCategorySetup.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewCategorySetup.Add()";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-add");
                data.AddParam("@StationReviewGroupSetupID", this.StationReviewGroupSetupID);
                data.AddParam("@StationReviewCategoryTypeID", this.StationReviewCategoryTypeID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewCategorySetupID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewCategorySetupID.ToString());

        }
        public static void Add(int projectID)
        {
            string[] stationReviewCategoryTypeArray = Functions.Split(Functions.FormData("StationReviewCategoryTypeID"));

            //get the current list
            StationReviewCategorySetup[] stationReviewCategorySetupList = StationReviewCategorySetup.ListByProject(projectID);

            for (int counter = 0; counter < stationReviewCategoryTypeArray.Length; counter++)
            {
                int stationReviewCategoryTypeID = Functions.cmm_cint(stationReviewCategoryTypeArray[counter]);

                if (stationReviewCategoryTypeID > 0 )
                {
                    StationReviewCategoryType stationReviewCategoryType = new StationReviewCategoryType(stationReviewCategoryTypeID);

                    //let's get the form value and see if it's checked
                    bool isChecked = Functions.FormDataBool("StationReviewCategoryTypeID_" + stationReviewCategoryTypeID);

                    //let's see if it already exists
                    bool alreadyExists = false;
                    for (int setupCounter = 0; setupCounter < stationReviewCategorySetupList.Length; setupCounter++)
                    {
                        StationReviewCategorySetup stationReviewCategorySetupCheck = stationReviewCategorySetupList[setupCounter];
                        if (stationReviewCategorySetupCheck.StationReviewCategoryTypeID == stationReviewCategoryTypeID)
                        {
                            alreadyExists = true;

                            //if it already exists and it's no longer checked we need to remove
                            if ((alreadyExists) && (!isChecked))
                            {
                                stationReviewCategorySetupCheck.Remove();
                            }
                            break;
                        }
                    }


                    //if it's checked and doesn't already exists, then added
                    if ((isChecked) && (!alreadyExists))
                    {
                        //let's see if we already have a group Type
                        #region
                        StationReviewGroupSetup stationReviewGroupSetup = StationReviewGroupSetup.GetRecordByProjectGroupType(projectID, stationReviewCategoryType.StationReviewGroupTypeID);

                        //if not found, we need to add
                        if (stationReviewGroupSetup.StationReviewGroupSetupID == 0)
                        {
                            stationReviewGroupSetup.ProjectID = projectID;
                            stationReviewGroupSetup.StationReviewGroupTypeID = stationReviewCategoryType.StationReviewGroupTypeID;
                            stationReviewGroupSetup.Add();
                        }
                        #endregion

                        //now let's add it to the category setup
                        StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup();
                        stationReviewCategorySetup.StationReviewCategoryTypeID = stationReviewCategoryTypeID;
                        stationReviewCategorySetup.StationReviewGroupSetupID = stationReviewGroupSetup.StationReviewGroupSetupID;
                        stationReviewCategorySetup.Add();
                    }
                   
                   
                }
            }
        }
        public static void Remove(int stationReviewCategorySetupID)
        {
            StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(stationReviewCategorySetupID);
            stationReviewCategorySetup.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewCategorySetup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewCategorySetupID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        public static StationReviewCategorySetup[] ListByProject(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewCategorySetup[] stationReviewCategorySetupList = null;
            string localFunction = "StationReviewCategorySetup.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-list-by-project");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                stationReviewCategorySetupList = new StationReviewCategorySetup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewCategorySetupList[rowCounter] = new StationReviewCategorySetup();
                    stationReviewCategorySetupList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewCategorySetupList;
        }

        public static StationReviewCategorySetup[] ListByGroupSetupID(StationReviewCategorySetup[] stationReviewCategorySetupList, int stationReviewGroupSetupID)
        {
            StationReviewCategorySetup[] newStationReviewCategorySetupList  = Array.FindAll(stationReviewCategorySetupList, x => x.StationReviewGroupSetupID == stationReviewGroupSetupID); ;


            return newStationReviewCategorySetupList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        #endregion

        public string WriteStatusCode()
        {

            string statusCode = "";
            StationReviewStatusCodeType stationReviewStatusCodeType = new StationReviewStatusCodeType(this.StationReviewStatusCodeTypeID);

            statusCode = "<span style=\"color: " + stationReviewStatusCodeType.StationReviewStatusCodeTypeColor + "\" class=\"bi bi-circle-fill pointer\"></span>";

            return statusCode;
        }

        public static string ZipFiles(int stationReviewCategorySetupID)
        {
            //clean out old files
            StationReview.CleanFolder();

            int personnelID = 0;

            string fileLink = "";
            StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(stationReviewCategorySetupID);
            StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewCategorySetup.StationReviewGroupSetupID);
            CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);

            string zipFileName = project.ProjectName;
            zipFileName = Functions.CleanFileName(zipFileName) + "_" + Functions.DateTimeStamp();
            zipFileName += ".zip";

            string zipFullPath = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(zipFullPath);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationReview.CriticalMassMediaAppID);
            zipFullPath += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(zipFullPath);

            string zipDirectory = zipFullPath + project.ProjectID + "_" + Functions.DateTimeStamp() + "\\";
            Functions.DirectoryCreate(zipDirectory);

            string zipCompletePathFileName = zipFullPath + zipFileName;

            StationReviewCategorySetupFile[] fileList = StationReviewCategorySetupFile.ListByCategorySetupID(stationReviewCategorySetup.StationReviewCategorySetupID);

            int totalFiles = 0;
            for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
            {
                StationReviewCategorySetupFile stationReviewCategorySetupFile = fileList[fileCounter];

                string setupFilePath = stationReviewCategorySetupFile.FilePath();
                string copyFilePath = zipDirectory + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;
                Functions.FileCopy(setupFilePath, copyFilePath);
                totalFiles++;
            }

           
            if (totalFiles == 0)
            {
                //now remove the temp folder
                Functions.RemoveDirectory(zipDirectory, true);
                return "No Files To Zip";
            }

            //else
            ZipFile.CreateFromDirectory(zipDirectory, zipCompletePathFileName);

            //now remove the temp folder
            Functions.RemoveDirectory(zipDirectory, true);

            //let's build the file download

            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            downloadLog = CMM.FileDownloadLog.Add(personnelID);

            downloadLog.CriticalMassMediaAppID = StationReview.CriticalMassMediaAppID;
            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

            downloadLog.FileName = zipFileName;
            downloadLog.Update("FileName", downloadLog.FileName);

            fileLink = downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);

            return fileLink;
        }
    }


    public class StationReviewCategorySetupFile
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 435;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewCategorySetupFileID = 0;
        public int StationReviewCategorySetupID = 0;
         public string StationReviewCategorySetupFileDescription = "";
         public string StationReviewCategorySetupFileName = "";
        public string ArchivedDate = "";
         public string DateAdded = "";
        public string AddedBy = "";

        //for filtering
        public bool ValidRecord = false;
        #endregion

        #region
        public StationReviewCategorySetupFile(int stationReviewCategorySetupFileID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewCategorySetupFile(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-file-information");
                data.AddParam("@StationReviewCategorySetupFileID", stationReviewCategorySetupFileID);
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
        public StationReviewCategorySetupFile()
        {

        }
        #endregion

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewCategorySetupFile.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewCategorySetupFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCategorySetupFileID", localFunction));
                this.StationReviewCategorySetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCategorySetupID", localFunction));
                this.StationReviewCategorySetupFileDescription = DatabaseConnect.DataRowField(row, "StationReviewCategorySetupFileDescription", localFunction);
                this.StationReviewCategorySetupFileName = DatabaseConnect.DataRowField(row, "StationReviewCategorySetupFileName", localFunction);
                this.ArchivedDate = DatabaseConnect.DataRowField(row, "ArchivedDate", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewCategorySetupFile.MasterTableID, fieldName, this.StationReviewCategorySetupFileID, fieldValue, trackChanges);
        }
        public static string Update(int StationReviewCategorySetupFileID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewCategorySetupFile stationReviewCategorySetupFile = new StationReviewCategorySetupFile(StationReviewCategorySetupFileID);
            stationReviewCategorySetupFile.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewCategorySetupFile.Add()";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-file-add");
                data.AddParam("@StationReviewCategorySetupID", this.StationReviewCategorySetupID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewCategorySetupFileID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            if (this.StationReviewCategorySetupFileID > 0)
            {
                this.Update("StationReviewCategorySetupFileDescription", this.StationReviewCategorySetupFileDescription);
                this.Update("StationReviewCategorySetupFileName", this.StationReviewCategorySetupFileName);

            }

            return CMM.JSON.jsonWrite(true, this.StationReviewCategorySetupFileID.ToString());

        }
        public static void Remove(int stationReviewCategorySetupFileID)
        {
            StationReviewCategorySetupFile stationReviewCategorySetupFile = new StationReviewCategorySetupFile(stationReviewCategorySetupFileID);
            stationReviewCategorySetupFile.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            //only if it's not archived (which means it's already in the folder)
            if (string.IsNullOrEmpty(this.ArchivedDate))
            {
                StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(this.StationReviewCategorySetupID);
                StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewCategorySetup.StationReviewGroupSetupID);
                CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);


                //get the work flow path
                string workFlowPath = CMM.WorkFlow.CreatePath(project, "Station Review");

                //now setup the archive path and move the file
                string workFlowPathArchive = workFlowPath + "_Archive\\";
                Functions.DirectoryCreate(workFlowPathArchive);

                string renameFileOriginalOriginal = workFlowPath + this.StationReviewCategorySetupFileName;

                //only if the file excist
                if (Functions.FileExists(renameFileOriginalOriginal))
                {
                    string renameFileName = "_" + Functions.DateTimeStamp() + "_" + this.StationReviewCategorySetupFileName;
                    string renameFileDestination = workFlowPathArchive + renameFileName;
                    Functions.MoveFolder(renameFileOriginalOriginal, renameFileDestination);
                    this.Update("StationReviewCategorySetupFileName", renameFileName);

                }
            }
            

        }

        
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewCategorySetupFile[] ListByCategorySetupID(int stationReviewCategorySetupID, bool showArchive = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewCategorySetupFile[] stationReviewCategorySetupFileList = null;
            string localFunction = "StationReviewCategorySetupFile.ListByCategorySetupID";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-setup-file-list-by-category-group-id");
                data.AddParam("@StationReviewCategorySetupID", stationReviewCategorySetupID);
                dt = data.GetData(true, localFunction);
                stationReviewCategorySetupFileList = new StationReviewCategorySetupFile[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewCategorySetupFileList[rowCounter] = new StationReviewCategorySetupFile();
                    stationReviewCategorySetupFileList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            if (!showArchive)
            {
                for (int recordCounter = 0; recordCounter < stationReviewCategorySetupFileList.Length; recordCounter++)
                {
                    StationReviewCategorySetupFile stationReviewCategorySetupFile = stationReviewCategorySetupFileList[recordCounter];
                    stationReviewCategorySetupFile.ValidRecord = true;

                    if (!string.IsNullOrEmpty(stationReviewCategorySetupFile.ArchivedDate))
                    {
                        stationReviewCategorySetupFile.ValidRecord = false;
                    }

                }
                stationReviewCategorySetupFileList = Array.FindAll(stationReviewCategorySetupFileList, x => x.ValidRecord);
            }

            return stationReviewCategorySetupFileList;
        }

        public static string UploadFile()
        {
            int stationReviewCategorySetupID = CMM.Functions.FormDataNumber("StationReviewCategorySetupID");
            string fileDescription = Functions.FormData("StationReviewCategorySetupFileDescription");
            CMM.StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(stationReviewCategorySetupID);
            CMM.StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewCategorySetup.StationReviewGroupSetupID);
            CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);

            //get the work flow path
            string workFlowPath = CMM.WorkFlow.CreatePath(project, "Station Review");


            //get the file list
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            //if we don't have any files
            if (hfc.Count == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Files Found");
            }
            
            //get the file (single file)            
            System.Web.HttpPostedFile hpf = hfc[0];

            if (hpf.ContentLength > 0)
            {
                //get the file name and add to the full path name
                string fileName = Path.GetFileName(hpf.FileName);
                string fullPath = workFlowPath + fileName;

                // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                if (!File.Exists(fullPath))
                {
                    // SAVE THE FILES IN THE FOLDER.
                    hpf.SaveAs(fullPath);

                    //now let's add the record
                    StationReviewCategorySetupFile stationReviewCategorySetupFileAdd = new StationReviewCategorySetupFile();
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupID = stationReviewCategorySetupID;
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupFileDescription = fileDescription;
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupFileName = fileName;
                    stationReviewCategorySetupFileAdd.Add();
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "That file already exists");
                }
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string ReUploadFile()
        {
            int stationReviewCategorySetupFileID = Functions.FormDataNumber("stationReviewCategorySetupFileID");
            string fileDescription = Functions.FormData("StationReviewCategorySetupFileDescription");

            CMM.StationReviewCategorySetupFile stationReviewCategorySetupFile = new StationReviewCategorySetupFile(stationReviewCategorySetupFileID);
            CMM.StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(stationReviewCategorySetupFile.StationReviewCategorySetupID);
            CMM.StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewCategorySetup.StationReviewGroupSetupID);
            CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);

            //get the work flow path
            string workFlowPath = CMM.WorkFlow.CreatePath(project, "Station Review");

            //now setup the archive path and move the file
            string workFlowPathArchive = workFlowPath + "_Archive\\";
            Functions.DirectoryCreate(workFlowPathArchive);
            string renameFileOriginalOriginal = workFlowPath + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;
            string renameFileName = "_" + Functions.DateTimeStamp() + "_" + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;
            string renameFileDestination = workFlowPathArchive + renameFileName;
            Functions.MoveFolder(renameFileOriginalOriginal, renameFileDestination);
            stationReviewCategorySetupFile.Update("ArchivedDate", "getdate()");
            stationReviewCategorySetupFile.Update("StationReviewCategorySetupFileName", renameFileName);

            //get the file list
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            //if we don't have any files
            if (hfc.Count == 0)
            {
                return CMM.JSON.jsonWrite(false, "No Files Found");
            }

            //get the file (single file)            
            System.Web.HttpPostedFile hpf = hfc[0];

            if (hpf.ContentLength > 0)
            {
                //get the file name and add to the full path name
                string fileName = Path.GetFileName(hpf.FileName);
                string fullPath = workFlowPath + fileName;

                // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                if (!File.Exists(fullPath))
                {
                    // SAVE THE FILES IN THE FOLDER.
                    hpf.SaveAs(fullPath);

                    //now let's add the record
                    StationReviewCategorySetupFile stationReviewCategorySetupFileAdd = new StationReviewCategorySetupFile();
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupID = stationReviewCategorySetup.StationReviewCategorySetupID;
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupFileDescription = fileDescription;
                    stationReviewCategorySetupFileAdd.StationReviewCategorySetupFileName = fileName;
                    stationReviewCategorySetupFileAdd.Add();
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "That file already exists");
                }
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        public string FilePath()
        {
            CMM.StationReviewCategorySetup stationReviewCategorySetup = new StationReviewCategorySetup(this.StationReviewCategorySetupID);
            CMM.StationReviewGroupSetup stationReviewGroupSetup = new StationReviewGroupSetup(stationReviewCategorySetup.StationReviewGroupSetupID);
            CMM.Project project = new Project(stationReviewGroupSetup.ProjectID);

            string workFlowPath = CMM.WorkFlow.CreatePath(project, "Station Review");
            string fullPath = "";

            if (!string.IsNullOrEmpty(this.ArchivedDate))
            {
                fullPath = workFlowPath + "_Archive\\" + this.StationReviewCategorySetupFileName;
            }
            else
            {
                fullPath = workFlowPath + this.StationReviewCategorySetupFileName;
            }

            return fullPath;
        }
         public string DownloadLink()
        {
            string archivedText = "";

            if (!string.IsNullOrEmpty(this.ArchivedDate))
            {
                archivedText = "(Archived) ";
            }
            string url = Functions.WebsiteRootLocation() + "api/file-download.aspx?StationReviewCategorySetupFileID=" + this.StationReviewCategorySetupFileID;
            string downloadLink = "<a class=\"button pointer station-review-link\" target=\"blank\" href=\"" + url + "\">" + archivedText + this.StationReviewCategorySetupFileDescription + "</a>";

            return downloadLink;
        }

        public static string DownloadLink(int stationReviewCategorySetupFileID)
        {
            StationReviewCategorySetupFile stationReviewCategorySetupFile = new StationReviewCategorySetupFile(stationReviewCategorySetupFileID);

            string fullPath = stationReviewCategorySetupFile.FilePath();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(StationReview.CriticalMassMediaAppID);
            string copyFolder = Globals.ClientSaveAsPath() + cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(copyFolder);
            copyFolder += stationReviewCategorySetupFile.StationReviewCategorySetupFileID + "\\";
            Functions.DirectoryCreate(copyFolder);

            string copyPath = copyFolder + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;

            //copy the file
            Functions.FileCopy(fullPath, copyPath, false);

            //create teh downlooad link
            string downloadLink = Functions.WebsiteRootLocation() + "vd-UserDataDownloads/" + cmmApp.DownloadFileTypeFolder +"/" + stationReviewCategorySetupFile.StationReviewCategorySetupFileID + "/" + stationReviewCategorySetupFile.StationReviewCategorySetupFileName;

            return downloadLink;

        }
    }
    public class StationReviewCategoryType
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 430;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewCategoryTypeID = 0;
         public string StationReviewCategoryTypeName = "";
        public int StationReviewGroupTypeID = 0;
        public bool DefaultRecord = false;
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string StationReviewCategoryNamingConventions = "";
         public string StationReviewCategoryToolTip = "";
         public string StationReviewAdditionalInformation = "";
        public bool HideFromConnect = false;

        //for filtering
        public bool ValidRecord = false;
        public bool IsInProject = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewCategoryType(int stationReviewCategoryTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReview(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-type-information");
                data.AddParam("@StationReviewCategoryTypeID", stationReviewCategoryTypeID);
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
        public StationReviewCategoryType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "GenreFormat.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewCategoryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCategoryTypeID", localFunction));
                this.StationReviewGroupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewGroupTypeID", localFunction));
                this.DefaultRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultRecord", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.StationReviewCategoryTypeName = DatabaseConnect.DataRowField(row, "StationReviewCategoryTypeName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.StationReviewCategoryNamingConventions = DatabaseConnect.DataRowField(row, "StationReviewCategoryNamingConventions", localFunction);
                this.StationReviewCategoryToolTip = DatabaseConnect.DataRowField(row, "StationReviewCategoryToolTip", localFunction);
                this.StationReviewAdditionalInformation = DatabaseConnect.DataRowField(row, "StationReviewAdditionalInformation", localFunction);
                this.HideFromConnect = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromConnect", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewCategoryType.MasterTableID, fieldName, this.StationReviewCategoryTypeID, fieldValue, trackChanges);
        }
        public static string Update(int stationReviewCategoryTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewCategoryType stationReviewCategoryType = new StationReviewCategoryType(stationReviewCategoryTypeID);
            stationReviewCategoryType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewCategoryType.Add()";

            if (this.StationReviewGroupTypeID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Group Type");

            }
            if (string.IsNullOrEmpty(this.StationReviewCategoryTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Category Type Name");

            }
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-type-add");
                data.AddParam("@StationReviewCategoryTypeName", this.StationReviewCategoryTypeName);
                data.AddParam("@StationReviewGroupTypeID", this.StationReviewGroupTypeID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewCategoryTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewCategoryTypeID.ToString());

        }
        public static void Remove(int stationReviewCategoryTypeID)
        {
            StationReviewCategoryType stationReviewCategoryType = new StationReviewCategoryType(stationReviewCategoryTypeID);
            stationReviewCategoryType.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewCategoryType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewCategoryTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewCategoryType[] List(int stationReviewTyepID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewCategoryType[] stationReviewCategoryTypeList = null;
            string localFunction = "StationReviewCategoryType.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-type-list");
                data.AddParam("@StationReviewTypeID", stationReviewTyepID);
                dt = data.GetData(true, localFunction);
                stationReviewCategoryTypeList = new StationReviewCategoryType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewCategoryTypeList[rowCounter] = new StationReviewCategoryType();
                    stationReviewCategoryTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewCategoryTypeList;
        }
        public static StationReviewCategoryType[] ListByProjectID(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewCategoryType[] stationReviewCategoryTypeList = null;
            string localFunction = "StationReviewCategoryType.ListByProjectID";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-category-type-list-");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                stationReviewCategoryTypeList = new StationReviewCategoryType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewCategoryTypeList[rowCounter] = new StationReviewCategoryType();
                    stationReviewCategoryTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewCategoryTypeList;
        }
        public static DropDownData[] DropDownList(int stationReviewTypeID, StationReviewCategoryType[] stationReviewCategoryTypeList = null, string headerRow = "")
        {

            if (stationReviewCategoryTypeList == null)
            {
                stationReviewCategoryTypeList = StationReviewCategoryType.List(stationReviewTypeID);
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (stationReviewCategoryTypeList != null)
            {
                dropDownList = new CMM.DropDownData[stationReviewCategoryTypeList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Category --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < stationReviewCategoryTypeList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = stationReviewCategoryTypeList[counter].StationReviewCategoryTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = stationReviewCategoryTypeList[counter].StationReviewCategoryTypeName;
                }
            }



            return dropDownList;
        }

        public static StationReviewCategoryType[] FilterListRemoveByProjectID(int projectID)
        {
            CMM.Project project = new Project(projectID);
            StationReviewCategorySetup[] stationReviewCategorySetupList = StationReviewCategorySetup.ListByProject(projectID);
            StationReviewCategoryType[] categoryTypeList = StationReviewCategoryType.List(project.StationReviewTypeID);

            for (int counter = 0; counter < categoryTypeList.Length; counter++)
            {
                StationReviewCategoryType stationReviewCategoryType = categoryTypeList[counter];
                stationReviewCategoryType.ValidRecord = true;

                //now loop through the project list and unmarket them
                for (int categorySetupCounter = 0; categorySetupCounter < stationReviewCategorySetupList.Length; categorySetupCounter++)
                {
                    StationReviewCategorySetup stationReviewCategorySetup = stationReviewCategorySetupList[categorySetupCounter];

                    if (stationReviewCategorySetup.StationReviewCategoryTypeID == stationReviewCategoryType.StationReviewCategoryTypeID)
                    {
                        stationReviewCategoryType.ValidRecord = false;
                    }
                }
            }

            categoryTypeList = Array.FindAll(categoryTypeList, x => x.ValidRecord);

            return categoryTypeList;
        }
        public static StationReviewCategoryType[] FilterListTagIfInProject(int projectID)
        {
            Project project = new Project(projectID);

            StationReviewCategorySetup[] stationReviewCategorySetupList = StationReviewCategorySetup.ListByProject(projectID);
            StationReviewCategoryType[] categoryTypeList = StationReviewCategoryType.List(project.StationReviewTypeID);

            for (int counter = 0; counter < categoryTypeList.Length; counter++)
            {
                StationReviewCategoryType stationReviewCategoryType = categoryTypeList[counter];
                stationReviewCategoryType.IsInProject = false;

                //now loop through the project list and unmarket them
                for (int categorySetupCounter = 0; categorySetupCounter < stationReviewCategorySetupList.Length; categorySetupCounter++)
                {
                    StationReviewCategorySetup stationReviewCategorySetup = stationReviewCategorySetupList[categorySetupCounter];

                    if (stationReviewCategorySetup.StationReviewCategoryTypeID == stationReviewCategoryType.StationReviewCategoryTypeID)
                    {
                        stationReviewCategoryType.IsInProject = true;
                    }
                }
            }

            return categoryTypeList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }
    public class StationReviewGroupType
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 427;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewGroupTypeID = 0;
         public string StationReviewGroupTypeName = "";
        public int StationReviewTypeID = 0;
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
        public bool HideFromConnect = false;

        //for filtering
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewGroupType(int stationReviewGroupTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewGroupType(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-type-information");
                data.AddParam("@StationReviewGroupTypeID", stationReviewGroupTypeID);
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
        public StationReviewGroupType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewGroupType.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewGroupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewGroupTypeID", localFunction));
                this.StationReviewGroupTypeName = DatabaseConnect.DataRowField(row, "StationReviewGroupTypeName", localFunction);
                this.StationReviewTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewTypeID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.HideFromConnect = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromConnect", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewGroupType.MasterTableID, fieldName, this.StationReviewGroupTypeID, fieldValue, trackChanges);
        }
        public static string Update(int stationReviewGroupTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewGroupType stationReviewGroupType = new StationReviewGroupType(stationReviewGroupTypeID);
            stationReviewGroupType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewGroupType.Add()";

            if (string.IsNullOrEmpty(this.StationReviewGroupTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Please Enter A Group Type Name");

            }
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-type-add");
                data.AddParam("@StationReviewGroupTypeName", this.StationReviewGroupTypeName);
                data.AddParam("@StationReviewTypeID", this.StationReviewTypeID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewGroupTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewGroupTypeID.ToString());

        }
        public static void Remove(int stationReviewGroupTypeID)
        {
            StationReviewGroupType stationReviewGroupType = new StationReviewGroupType(stationReviewGroupTypeID);
            stationReviewGroupType.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewGroupType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewGroupTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewGroupType[] List(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewGroupType[] stationReviewGroupTypeList = null;
            string localFunction = "StationReviewGroupType.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-group-type-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                stationReviewGroupTypeList = new StationReviewGroupType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewGroupTypeList[rowCounter] = new StationReviewGroupType();
                    stationReviewGroupTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewGroupTypeList;
        }
        public static DropDownData[] DropDownList(int stationReviewID, StationReviewGroupType[] stationReviewGroupTypeList = null)
        {

            if (stationReviewGroupTypeList == null)
            {
                stationReviewGroupTypeList = StationReviewGroupType.List(stationReviewID);
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[stationReviewGroupTypeList.Length];
            int recordCounter = 0;

            if (stationReviewGroupTypeList != null)
            {               
                for (int counter = 0; counter < stationReviewGroupTypeList.Length; counter++)
                {
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = stationReviewGroupTypeList[counter].StationReviewGroupTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = stationReviewGroupTypeList[counter].StationReviewGroupTypeName;
                    recordCounter++;
                }
            }

            return dropDownList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }
    public class StationReviewStatusCodeType
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 428;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewStatusCodeTypeID = 0;
        public int StationReviewTypeID = 0;
         public string StationReviewStatusCodeTypeName = "";
         public string StationReviewStatusCodeTypeColor = "";
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";

        //for filtering
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewStatusCodeType(int stationReviewStatusCodeTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewStatusCodeType(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-code-type-information");
                data.AddParam("@StationReviewStatusCodeTypeID", stationReviewStatusCodeTypeID);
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
        public StationReviewStatusCodeType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewStatusCodeType.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewStatusCodeTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewStatusCodeTypeID", localFunction));
                this.StationReviewStatusCodeTypeName = DatabaseConnect.DataRowField(row, "StationReviewStatusCodeTypeName", localFunction);
                this.StationReviewStatusCodeTypeColor = DatabaseConnect.DataRowField(row, "StationReviewStatusCodeTypeColor", localFunction);
                this.StationReviewTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewTypeID", localFunction));

                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewStatusCodeType.MasterTableID, fieldName, this.StationReviewStatusCodeTypeID, fieldValue, trackChanges);
        }
        public static string Update(int stationReviewStatusCodeTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewStatusCodeType stationReviewStatusCodeType = new StationReviewStatusCodeType(stationReviewStatusCodeTypeID);
            stationReviewStatusCodeType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewStatusCodeType.Add()";

            if (string.IsNullOrEmpty(this.StationReviewStatusCodeTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Enter Status Code Type Name");

            }
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-code-type-add");
                data.AddParam("@StationReviewStatusCodeTypeName", this.StationReviewStatusCodeTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.AddParam("@StationReviewTypeID",this.StationReviewTypeID);
                this.StationReviewStatusCodeTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewStatusCodeTypeID.ToString());

        }
        public static void Remove(int stationReviewStatusCodeTypeID)
        {
            StationReviewStatusCodeType stationReviewStatusCodeType = new StationReviewStatusCodeType(stationReviewStatusCodeTypeID);
            stationReviewStatusCodeType.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewStatusCodeType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewStatusCodeTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewStatusCodeType[] List(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewStatusCodeType[] stationReviewStatusCodeTypeList = null;
            string localFunction = "StationReviewStatusCodeType.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-code-type-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                stationReviewStatusCodeTypeList = new StationReviewStatusCodeType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewStatusCodeTypeList[rowCounter] = new StationReviewStatusCodeType();
                    stationReviewStatusCodeTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewStatusCodeTypeList;
        }
        public static DropDownData[] DropDownList(StationReviewStatusCodeType[] stationReviewStatusCodeTypeList)
        {           
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[stationReviewStatusCodeTypeList.Length];
           
            for (int counter = 0; counter < stationReviewStatusCodeTypeList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = stationReviewStatusCodeTypeList[counter].StationReviewStatusCodeTypeID.ToString();
                dropDownList[counter].DropDownDescription = stationReviewStatusCodeTypeList[counter].StationReviewStatusCodeTypeName;
            }           

            return dropDownList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }
    public class StationReviewProjectStatusType
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 436;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewProjectStatusTypeID = 0;
         public string StationReviewProjectStatusTypeName = "N/A";
        public bool StationReviewProjectStatusTypeComplete = false;
        public int StationReviewTypeID = 0;
        public int ShowOrder = 0;
         public string DateAdded = "";
        public string AddedBy = "";
        public bool DefaultFilterOption = false;
        public bool AllowClientOption = false;
        public bool DefaultClientFilterOption = false;

        //for filtering
        public bool ValidRecord = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public StationReviewProjectStatusType(int stationReviewProjectStatusTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewProjectStatusType(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-project-status-type-information");
                data.AddParam("@StationReviewProjectStatusTypeID", stationReviewProjectStatusTypeID);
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
        public StationReviewProjectStatusType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewProjectStatusCodeType.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewProjectStatusTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewProjectStatusTypeID", localFunction));
                this.StationReviewTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewTypeID", localFunction));
                this.StationReviewProjectStatusTypeName = DatabaseConnect.DataRowField(row, "StationReviewProjectStatusTypeName", localFunction);
                this.StationReviewProjectStatusTypeComplete = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationReviewProjectStatusTypeComplete", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DefaultFilterOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultFilterOption", localFunction));
                this.AllowClientOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowClientOption", localFunction));
                this.DefaultClientFilterOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultClientFilterOption", localFunction));
                
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewProjectStatusType.MasterTableID, fieldName, this.StationReviewProjectStatusTypeID, fieldValue, trackChanges);
        }
        public static string Update(int stationReviewProjectStatusCodeTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewProjectStatusType stationReviewProjectStatusCodeType = new StationReviewProjectStatusType(stationReviewProjectStatusCodeTypeID);
            stationReviewProjectStatusCodeType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewProjectStatusCodeType.Add()";

            if (string.IsNullOrEmpty(this.StationReviewProjectStatusTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Enter Projects Status Type Name");

            }
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-project-status-type-add");
                data.AddParam("@StationReviewProjectStatusTypeName", this.StationReviewProjectStatusTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.AddParam("@StationReviewTypeiD", this.StationReviewTypeID);
                this.StationReviewProjectStatusTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewProjectStatusTypeID.ToString());

        }
        public static void Remove(int stationReviewProjectStatusTypeID)
        {
            StationReviewProjectStatusType stationReviewProjectStatusCodeType = new StationReviewProjectStatusType(stationReviewProjectStatusTypeID);
            stationReviewProjectStatusCodeType.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewProjectStatusType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewProjectStatusTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewProjectStatusType[] List(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewProjectStatusType[] stationReviewProjectStatusCodeTypeList = null;
            string localFunction = "StationReviewProjectStatusType.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-project-status-type-list");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
                dt = data.GetData(true, localFunction);
                stationReviewProjectStatusCodeTypeList = new StationReviewProjectStatusType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewProjectStatusCodeTypeList[rowCounter] = new StationReviewProjectStatusType();
                    stationReviewProjectStatusCodeTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewProjectStatusCodeTypeList;
        }
        public static DropDownData[] DropDownList(StationReviewProjectStatusType[] stationReviewProjectStatusCodeTypeList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[stationReviewProjectStatusCodeTypeList.Length];
          
            for (int counter = 0; counter < stationReviewProjectStatusCodeTypeList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = stationReviewProjectStatusCodeTypeList[counter].StationReviewProjectStatusTypeID.ToString();
                dropDownList[counter].DropDownDescription = stationReviewProjectStatusCodeTypeList[counter].StationReviewProjectStatusTypeName;
            }
           

            return dropDownList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }

    public class StationReviewType
    {
        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        private const int MasterTableID = 442;
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        public int StationReviewTypeID = 0;
         public string StationReviewTypeName = "";
         public string DateAdded = "";
        public string AddedBy = "";
        public bool ViewOnConnect = false;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;
        #endregion

        #region
        public StationReviewType(int stationReviewTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "StationReviewType(int)";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-type-information");
                data.AddParam("@StationReviewTypeID", stationReviewTypeID);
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
        public StationReviewType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "StationReviewType.LoadRecord(" + function + ")";
            try
            {
                this.StationReviewTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewTypeID", localFunction));
                this.StationReviewTypeName = DatabaseConnect.DataRowField(row, "StationReviewTypeName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.ViewOnConnect = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ViewOnConnect", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(StationReviewType.MasterTableID, fieldName, this.StationReviewTypeID, fieldValue, trackChanges);
        }
        public static string Update(int stationReviewTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            StationReviewType stationReviewType = new StationReviewType(stationReviewTypeID);
            stationReviewType.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "StationReviewType.Add()";

            if (string.IsNullOrEmpty(this.StationReviewTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Name");

            }
            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-type-add");
                data.AddParam("@StationReviewTypeName", this.StationReviewTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationReviewTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }


            return CMM.JSON.jsonWrite(true, this.StationReviewTypeID.ToString());

        }
        public static void Remove(int stationReviewTypeID)
        {
            StationReviewType stationReviewType = new StationReviewType(stationReviewTypeID);
            stationReviewType.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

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
                fieldID = AdminField.GetFieldID(CMM.StationReviewType.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationReviewTypeID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static StationReviewType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            StationReviewType[] stationReviewTypeList = null;
            string localFunction = "StationReviewType.List";

            try
            {

                data.StoredProcedure = "StationReview_Process";
                data.AddParam("@Type", "station-review-type-list");
                dt = data.GetData(true, localFunction);
                stationReviewTypeList = new StationReviewType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationReviewTypeList[rowCounter] = new StationReviewType();
                    stationReviewTypeList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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


            return stationReviewTypeList;
        }
        public static StationReviewType[] ListForConnect()
        {

            StationReviewType[] stationReviewTypeList = List();

            stationReviewTypeList = Array.FindAll(stationReviewTypeList, x => x.ViewOnConnect == true);



            return stationReviewTypeList;
        }
        public static DropDownData[] DropDownList(StationReviewType[] stationReviewTypeList = null, string headerRow = "")
        {

            if (stationReviewTypeList == null)
            {
                stationReviewTypeList = StationReviewType.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (stationReviewTypeList != null)
            {
                dropDownList = new CMM.DropDownData[stationReviewTypeList.Length];

                if (!string.IsNullOrEmpty(headerRow))
                {
                    dropDownList = new CMM.DropDownData[stationReviewTypeList.Length + 1];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerRow;
                    recordCounter++;
                }


                for (int counter = 0; counter < stationReviewTypeList.Length; counter++)
                {
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = stationReviewTypeList[counter].StationReviewTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = stationReviewTypeList[counter].StationReviewTypeName;
                    recordCounter++;
                }
            }



            return dropDownList;
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }
}
