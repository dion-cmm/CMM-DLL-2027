


using DocumentFormat.OpenXml.Wordprocessing;
using GrapeCity.Documents.Excel;
using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;

namespace CMM
{
    public class IHeartTrendsFormatRollup
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 272;
        public const int MasterTableID = 645;
        /*************************************************************************/

        /*************************************************************************/
        /* FIELDS */
        /*************************************************************************/
        #region
        public int IHeartTrendFormatRollupID = 0;
        public string ReportName = "";
        public int FormatID = 0;
        public int Year = 0;
        public int Month = 0;
        public int Week = 0;
        public int PersonnelFileDownloadID = 0;
        public bool CurrentReport = false;
        public string AvailableReleaseTime = "";

        //non-db
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public IHeartTrendsFormatRollup() { }
        public IHeartTrendsFormatRollup(int iHeartTrendFormatRollupID)
        {
            string localFunction = "IHeartTrendFormatRollup()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-information");
                data.AddParam("@IHeartTrendFormatRollupID", iHeartTrendFormatRollupID);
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
            string localFunction = "IHeartTrendFormatRollup.LoadRecord()";

            try
            {
                this.IHeartTrendFormatRollupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendFormatRollupID"));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.AvailableReleaseTime = DatabaseConnect.DataRowField(row, "AvailableReleaseTime");
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Week = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Week"));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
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
        /* ACTIONS */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IHeartTrendsFormatRollup.MasterTableID, fieldName, this.IHeartTrendFormatRollupID, fieldValue);
        }
        public static string Update(int iHeartTrendFormatRollupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartTrendsFormatRollup record = new IHeartTrendsFormatRollup(iHeartTrendFormatRollupID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Add()
        {
            string localFunction = "IHeartTrendFormatRollup.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-add-report");
                data.AddParam("@ReportName", this.ReportName);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@Year", this.Year);
                data.AddParam("@Month", this.Month);
                data.AddParam("@Week", this.Week);
                data.AddParam("@AvailableReleaseTime", this.AvailableReleaseTime);
                this.IHeartTrendFormatRollupID = data.NewID();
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

        public void Remove()
        {
            string localFunction = "IHeartTrendFormatRollup.Remove()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-remove-report");
                data.AddParam("@IHeartTrendFormatRollupID", this.IHeartTrendFormatRollupID);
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
        #endregion
        /************************************************/

        /*************************************************************************/
        /* REPORT LIST/OPTIONS */
        /*************************************************************************/
        #region

        /*----------------------------------------------------------------------------*/
        public static IHeartTrendsFormatRollup[] CurrentReportList()
        {
            CMM.NielsenCalendar nielsenCalendar = GetMostRecentDataCalendar();
            IHeartTrendsFormatRollup[] masterReportList = WeeklyReportList();

            if (nielsenCalendar.BookWeek == 90)
            {
                masterReportList = FullBookReportList();
            }
            else
            {
                masterReportList = WeeklyReportList();
            }

            masterReportList = Array.FindAll(masterReportList, x => x.Month == nielsenCalendar.BookMonth);
            masterReportList = Array.FindAll(masterReportList, x => x.Year == nielsenCalendar.BookYear);
            masterReportList = Array.FindAll(masterReportList, x => x.Week == nielsenCalendar.BookWeek);


            return masterReportList;
        }
        public static IHeartTrendsFormatRollup[] WeeklyReportList()
        {
            string localFunction = "IHeartTrendFormatRollup.AllWeeklyReportList";

            IHeartTrendsFormatRollup[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-weekly-available-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendsFormatRollup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendsFormatRollup();
                    reportList[counter].LoadRecord(row);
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
            return reportList;
        }
        public static IHeartTrendsFormatRollup[] FullBookReportList()
        {
            string localFunction = "IHeartTrendFormatRollup.FullBookReportList";

            IHeartTrendsFormatRollup[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-fullbook-available-list");
                dt = data.GetData(true, localFunction);
                reportList = new IHeartTrendsFormatRollup[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new IHeartTrendsFormatRollup();
                    reportList[counter].LoadRecord(row);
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
            return reportList;
        }

        public static NielsenCalendar GetMostRecentDataCalendar()
        {
            /* this is called from connect and gets the most recent calendar there is data for */
            string localFunction = "IHeartTrendFormatRollup.GetMostRecentDataCalendar";

            NielsenCalendar nielsenCalendar = new NielsenCalendar();
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-most-recent-calendar");
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    nielsenCalendar.LoadRecord(row, localFunction);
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
            return nielsenCalendar;
        }
        /*----------------------------------------------------------------------------*/
       
        #endregion

        /*************************************************************************/
        /* REPORT PERMISSIONS */
        /*************************************************************************/
        #region
        public static Format[] GetPermissionFormatList(CMM.Personnel personnel)
        {
            //get format list of just the formats that we all Format Rollup Build
            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.IHeartMediaFormatRollupAllowBuild);

            Format[] filterFormatList = ConnectPermissions.FilterListBasedOnPermission(formatList, personnel, personnel.IHeartTrendReportAllAccess);
            return filterFormatList;
        }
        /*----------------------------------------------------------------------------*/
        public static IHeartTrendsFormatRollup[] GetAvailableDownloadList(Personnel personnel, int reportType)
        {
            IHeartTrendsFormatRollup[] reportList = new IHeartTrendsFormatRollup[0];
            bool isFullBook = NielsenCalendar.IsFullBook();
            CMM.Format[] cmmFormatList = CMM.Format.List();
            Format[] filteredFormatList = null;


            /**********************************************************************************/
            //get the users format permissions
            /**********************************************************************************/
            filteredFormatList = GetPermissionFormatList(personnel);

            /**********************************************************************************/
            //based on the report type, get the list of reports
            /**********************************************************************************/
            switch (reportType)
            {
                case 1: //full
                    reportList = FullBookReportList();
                    break;
                case 2: //weekly
                    reportList = WeeklyReportList();
                    break;
                case 3: //current
                    reportList = CurrentReportList();
                    break;
            }

            /**********************************************************************************/
            //now loop through each report and mark the one the users have access to
            /**********************************************************************************/
            for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
            {
                IHeartTrendsFormatRollup report = reportList[reportCounter];
                report.ValidRecord = false;

                for (int formatCounter = 0; formatCounter < filteredFormatList.Length; formatCounter++)
                {
                    CMM.Format cmmFormat = filteredFormatList[formatCounter];

                    if (report.FormatID == cmmFormat.FormatID)
                    {
                        report.ValidRecord = true;
                    }
                }
            }

            /**********************************************************************************/
            //filter out the good reports
            /**********************************************************************************/
            reportList = Array.FindAll(reportList, x => x.ValidRecord == true);


            /**********************************************************************************/
            //return the list
            /**********************************************************************************/
            return reportList;
        }

        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* DOWNLOOAD LINK */
        /*************************************************************************/
        #region
        public string GetDownloadLink()
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }
            return link;
        }
        public string GetDownloadLink(NielsenMarket nielsenMarket, bool fullBook)
        {
            //if it's not a full book then can show it
            if (!fullBook)
            {
                return this.GetDownloadLink();
            }

            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, this.CurrentReport, true);

            if (allowRelease)
            {
                return this.GetDownloadLink();
            }
            else
            {
                return "";
            }
        }
        /*************************************************************************/
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /*   PERMISSIONS */
        /*************************************************************************/
        #region
        public static CMM.Format[] GetFormatPermissionList(CMM.Personnel personnel, CMM.Station[] masterStationList)
        {
            //now filter out the stations that the user has access to from the list of available stations
            CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(masterStationList, personnel, personnel.iHeartTrendsCustomReportsAllAccess);
            CMM.Format[] cmmFormatList = TallyReport.Connect.FormatPermissionList(personnel, filteredStationList);

            //figure out what formats they have access to 

            for (int formatCounter = 0; formatCounter < cmmFormatList.Length; formatCounter++)
            {
                CMM.Format cmmFormat = cmmFormatList[formatCounter];
                cmmFormat.ValidRecord = false;


            }
            cmmFormatList = Array.FindAll(cmmFormatList, x => x.ValidRecord == true);


            return cmmFormatList;

        }

        #endregion


        /*************************************************************************/
        /*   REPORT BUILDING */
        /*************************************************************************/
        #region
        public static void BuildReports(int neilsenCalendarID = 0)
        {
            /*************************************************************************/
            /* if NielsenCalendarID > 0....then it's a demo report */
            /*************************************************************************/


            /*************************************************************************/
            // setup a refrene t to Build Repor
            /*************************************************************************/
            bool buildReport = Functions.cmm_cbool(GlobalSettings.GetValue(464));
            bool allGroupsComplete = CMM.IHeartTrendReports.AllGroupsComplete();
            bool demoReport = false;

            /*************************************************************************/
            // This will only create reports when all reports are build for all markets
            // This is built Weekly and Full Book
            /*************************************************************************/
            bool sendEmail = false;
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();
       
            /*************************************************************************/
            //if we have a nielsen calendar ID, then let's load it
            //and set the build report = true
            /*************************************************************************/
            #region
            if (neilsenCalendarID > 0)
            {
                nielsenCalendar = new NielsenCalendar(neilsenCalendarID);
                buildReport = true;
                allGroupsComplete = true;
                demoReport = true;
            }
            else
            {
                nielsenCalendar = NielsenCalendar.GetCurrentNielsenCalendar();
                if (nielsenCalendar.BookWeek == 4)
                {
                    nielsenCalendar = new CMM.NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth);
                }
            }
            #endregion

            /*************************************************************************/
            //check to see if all markets are ready
            //if not then abort the process
            /*************************************************************************/
            #region
            if (!allGroupsComplete)
            {
                return;
            }
            #endregion

            /*************************************************************************/
            /* If we don't want to build the report, then return */
            /*************************************************************************/
            if (!buildReport)
            {
                return;
            }

            /*************************************************************************/
            /* Reference the APP */
            /*************************************************************************/
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(IHeartTrendsFormatRollup.CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            if ((!cmmApp.AllowProcessing()) && (neilsenCalendarID == 0))
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Process has started";
            cmmApp.UpdateProcessingLog();
            #endregion

            /*************************************************************************/
            //get list of formats that we want to build for
            /*************************************************************************/
            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.IHeartMediaFormatRollupAllowBuild == true);

            /*************************************************************************/
            /* if we are here then we want to turn off the BUILD REPORT
            /* only for non DEMO */
            /*************************************************************************/
            if (neilsenCalendarID == 0)
            {
                GlobalSettings.Update(464, "GlobalSettingValue", 0);
            }

            /*************************************************************************/
            /* Get the initial folder to drop to and make sure it exists */
            /*************************************************************************/
            string dropFolder = GlobalSettings.GetValue(cmmApp.DropFolderGlobalSettingID);
            Functions.DirectoryCreate(dropFolder);

            /*************************************************************************/
            /* Get the folder on the server (final drop location) */
            /*************************************************************************/
            string serverFolder = GlobalSettings.GetValue(cmmApp.ReportFolderGlobalSettingID);      

            /*************************************************************************/
            //get the tally report ID
            /*************************************************************************/
            int tallyReportID = Functions.cmm_cint(GlobalSettings.GetValue(336));
            int tallyReportGroupID = Functions.cmm_cint(GlobalSettings.GetValue(337));

            /*************************************************************************/
            //get a list of markets to build reports for
            /*************************************************************************/
            NielsenMarket[] nielsenMarketList = NielsenMarket.ListWithGroupOnly();

            /*************************************************************************/
            //Get the report we are working with and update some parameters
            /*************************************************************************/
            CMM.TallyReport tallyReport = new TallyReport(tallyReportID);
            tallyReport.PersonnelID = 0;
            tallyReport.IHeartTrendReportNielsenCalendarID = nielsenCalendar.NielsenCalendarID;
            tallyReport.IHeartTrendReportIsFullBook = nielsenCalendar.FullBook;
            tallyReport.IHeartTrendReport = true;
            tallyReport.FormatRollupApp = cmmApp;

            /*************************************************************************/
            // We want to setup some settings for the Report Group, to make sure 
            // it includes custom markets and formats
            /*************************************************************************/
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            reportGroup.Update("MarketOption", 2); //Set it to Custom Markets
            reportGroup.Update("FormatOption", 1); //Do All Formats....we'll filter out what markets to produce during CREATE

            /*************************************************************************/
            //remove all the options Station/Market/Format/Owner options
            //so we can customize them (the markets and formats)
            /*************************************************************************/
            CMM.TallyReportGroupStation.RemoveAllOptions(tallyReportGroupID);

            /*************************************************************************/
            //Add All The available markets
            /*************************************************************************/
            #region
            CMM.TallyReportGroupStation addMarketRecord = new TallyReportGroupStation();

            //if we are passing in a CALENDAR ID, then it's a DEMO REPORTS
            if (neilsenCalendarID == 0)
            {
                //add all the nielsen markets we want in the report
                for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                    if (nielsenMarket.IHeartTrendReportDownloadID > 0)
                    {
                        addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                        addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                        addMarketRecord.Add();                        
                    }
                }
            }
            else
            {
                if (1==1) //Add All Markets
                {
                    //add all the nielsen markets we want in the report
                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                        addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                        addMarketRecord.Add();
                    }

                }
                else
                {
                    addMarketRecord = new TallyReportGroupStation();
                    addMarketRecord.NielsenMarketID = 3; //new your
                    addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                    //addMarketRecord.Add();

                    addMarketRecord = new TallyReportGroupStation();
                    addMarketRecord.NielsenMarketID = 9; //Atlanta
                    addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                    //addMarketRecord.Add();


                    nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber == 1);

                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];

                        addMarketRecord.NielsenMarketID = nielsenMarket.NielsenMarketID;
                        addMarketRecord.TallyReportGroupID = tallyReportGroupID;
                        addMarketRecord.Add();

                    }
                }

                    
            }
            #endregion
          
            /*************************************************************************/
            //we are all done, so now build the report, each format will
            //get a seperate file
            /*************************************************************************/
            CMM.TallyReport.GenerateReport.Create(tallyReport);

            /*************************************************************************/
            //Now let's move the files and update the Log
            /*************************************************************************/
            
            if (Functions.DirectoryExists(dropFolder))
            {
                /*************************************************************************/
                //now loop through all the formats again and up
                /*************************************************************************/
                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    /*************************************************************************/
                    //reference to the format
                    /*************************************************************************/
                    CMM.Format cmmFormat = formatList[formatCounter];

                    /*************************************************************************/
                    //Blank Out the Built Date
                    /*************************************************************************/
                    cmmFormat.Update("IHeartMediaFormatRollupLastBuilt", "");

                    /*************************************************************************/
                    //setup some variables we will need to read the file name
                    /*************************************************************************/
                    string findFormatInformation = cmmFormat.FormatID + "_";
                    int findLength = findFormatInformation.Length;

                    /*************************************************************************/
                    //get list of all the files in the drop folder
                    /*************************************************************************/
                    FileInfo[] fileList = new DirectoryInfo(dropFolder).GetFiles();


                    /*************************************************************************/
                    //get the release time
                    /*************************************************************************/
                    string group4ReleaseDate = CMM.Functions.cmm_date(nielsenCalendar.Group4ReleaseDate);
                    int group4ReleaseYear = Functions.GetYear(group4ReleaseDate);
                    int group4ReleaseMonth = Functions.GetMonthNumber(group4ReleaseDate);
                    int group4ReleaseDay = Functions.GetDayOfMonth(group4ReleaseDate);
                    DateTime group4ReleaseDateTime = new DateTime(group4ReleaseYear, group4ReleaseMonth, group4ReleaseDay, 15, 0, 0);

                    /*************************************************************************/
                    //loop through all the files and see if we can find one that matches the
                    //market we are looking at
                    /*************************************************************************/
                    for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                    {
                        /*************************************************************************/
                        //get the file INFO
                        /*************************************************************************/
                        FileInfo fileInfo = fileList[fileCounter];

                        /*************************************************************************/
                        //based on the filename and the preset variables see if we find the file
                        /*************************************************************************/
                        string fileInfoName = fileInfo.Name;
                        string checkFileInfoName = Functions.cmm_left(fileInfoName, findLength);
                        if (checkFileInfoName == findFormatInformation)
                        {
                            /*************************************************************************/
                            //get rid of the format ID at the front of the name, and the extension
                            /*************************************************************************/
                            string newFileName = Functions.cmm_right(fileInfoName, fileInfoName.Length - findLength);
                            newFileName = Functions.cmm_replace(newFileName, ".xlsx", "");
                            newFileName += ".xlsx";

                            /*************************************************************************/
                            //build the folder for the format, remove it and recreate it
                            /*************************************************************************/
                            string formatFolder = serverFolder + "\\" + cmmFormat.FormatID + "\\";
                            Functions.RemoveDirectory(formatFolder, true);
                            Functions.DirectoryCreate(formatFolder);

                            /*************************************************************************/
                            //Move The File
                            /*************************************************************************/
                            string newFullFilePath = formatFolder + "\\" + newFileName;
                            string oldFullFilePath = fileInfo.FullName;
                            Functions.FileCopy(oldFullFilePath, newFullFilePath, true);

                            /*************************************************************************/
                            //let's build the file download
                            /*************************************************************************/
                            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                            downloadLog = CMM.FileDownloadLog.Add(0);

                            downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                            downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                            string downloadFilePath = cmmFormat.FormatID + "\\" + newFileName;
                            downloadLog.FileName = downloadFilePath;
                            downloadLog.Update("FileName", downloadLog.FileName);

                            /*************************************************************************/
                            //Create Format Rollup Log
                            /*************************************************************************/
                            string reportName = cmmFormat.FormatName + " - Format Rollup - " + nielsenCalendar.WriteCalendarFullDate(3);
                            CMM.IHeartTrendsFormatRollup trendFormatReport = new IHeartTrendsFormatRollup();
                            trendFormatReport.FormatID = cmmFormat.FormatID;
                            trendFormatReport.Month = nielsenCalendar.BookMonth;
                            trendFormatReport.Year = nielsenCalendar.BookYear;
                            trendFormatReport.Week = nielsenCalendar.BookWeek;
                            trendFormatReport.ReportName = reportName;
                            trendFormatReport.AvailableReleaseTime = group4ReleaseDateTime.ToString();
                            trendFormatReport.Add();
                            trendFormatReport.Update("PersonnelFileDownloadID", downloadLog.PersonnelFileDownloadID);

                            /*************************************************************************/
                            //Mark the file as built
                            /*************************************************************************/
                            cmmFormat.Update("IHeartMediaFormatRollupLastBuilt", "getdate()");

                            /*************************************************************************/
                            //if we had at least one change then we want to send email
                            /*************************************************************************/
                            if (neilsenCalendarID > 0)
                            {
                                sendEmail = false;
                            }
                            else
                            {

                                sendEmail = true;
                            }

                            /*************************************************************************/
                            //We found the file for the format, so we are done
                            /*************************************************************************/
                            break;
                        }
                    }
                }
            }

            /*************************************************************************/
            //Send Out The Emails
            /*************************************************************************/            
            if (sendEmail)
            {
                SendReminderEmail(demoReport, nielsenCalendar);
            }

            /*************************************************************************/
            //Close out App
            /*************************************************************************/
            cmmApp.TagFinishedProcess();
            cmmApp.AppendProcessingMessage = DateTime.Now.ToString() + " | Process Completed";
            cmmApp.AppendProcessingLog();
            cmmApp.UpdateProcessingLog(true, true);

        }




        public static Personnel[] PermissionList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendFormatRollup_Process";
                data.AddParam("@Type", "iheart-trend-format-rollup-personnel-permission-list");
                dt = data.GetData(true, "Personnel.ListEVPP");
                personnelList = new Personnel[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    personnelList[counter] = new Personnel();
                    personnelList[counter].LoadRecord(row);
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

            return personnelList;

        }
        public static void SendReminderEmail(bool demoReport, CMM.NielsenCalendar nielsenCalendar)
        {
            CMM.Personnel[] personnelList = PermissionList();
            string calendarWriteDate = nielsenCalendar.WriteCalendarFullDate(3);
            CMM.Email cmmEmail = new CMM.Email(0);
            CMM.Personnel personnel = new Personnel();

            if (demoReport)
            {
                personnelList = new Personnel[1];
                personnelList[0] = new Personnel(36353);
            }

            /*************************************************************************/
            //get the release time
            /*************************************************************************/
            string group4ReleaseDate = CMM.Functions.cmm_date(nielsenCalendar.Group4ReleaseDate);
            int group4ReleaseYear = Functions.GetYear(group4ReleaseDate);
            int group4ReleaseMonth = Functions.GetMonthNumber(group4ReleaseDate);
            int group4ReleaseDay = Functions.GetDayOfMonth(group4ReleaseDate);
            DateTime group4ReleaseDateTime = new DateTime(group4ReleaseYear, group4ReleaseMonth, group4ReleaseDay, 15, 0, 0);



            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                personnel = personnelList[counter];
                cmmEmail = new CMM.Email(CMM.Email.CONNECT, 276);
                cmmEmail.To = personnel.Email;
                cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[BOOK_DATE]", calendarWriteDate);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[BOOK_DATE]", calendarWriteDate);
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                cmmEmail.CriticalMassMediaAppID = CMM.IHeartTrendsFormatRollup.CriticalMassMediaAppID;
                CMM.EmailScheduleLog.BuildFromEmail(cmmEmail, group4ReleaseDateTime.ToString());
            }

        }
        #endregion

        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {

                if ((personnel.IHeartFormatRollupReport) || (personnel.IHeartFormatRollupReportAllAccess))
                {
                    return true;
                }


                return false;
            }
            /*****************************************************************/


        }

    }
}
