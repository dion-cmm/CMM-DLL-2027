

using GrapeCity.Documents.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using static CMM.SuperBowlSquare;
using static CMM.TallyBookData.Schema;
using static CMM.TallyPPMWeeklyReports.Schema;

namespace CMM
{
    public class IHeartTrendReports
    {    /*************************************************************************/
        public const int CriticalMassMediaAppID = 224;
        public const int MasterTableID = 584;
        /*************************************************************************/

        /*************************************************************************/
        public const int TALLY_FORMAT_ROLLUP_REPORT_ID = 65;
        public const int TALLY_FORMAT_ROLLUP_REPORT_GROUP_ID = 112;

        public const int TALLY_IHEART_TREND_REPORT_ID = 54;
        public const int TALLY_RANKER_SHARE_REPORT_GROUP_ID = 110;
        public const int TALLY_DAYPART_DEMO_REPORT_GROUP_ID = 97;
        public const int TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID = 109;
        public const int TALLY_CUME_DAYPART_REPORT_GROUP_ID = 103;
        public const int TALLY_OWNER_REPORT_GROUP_ID = 104;
        public const int TALLY_NEWS_TALK_REPORT_GROUP_ID = 119;
        public const int TALLY_QUARTER_REPORT_GROUP_ID = 238;
        /*************************************************************************/


        /*************************************************************************/
        public static void ReSetFullReportSettings(bool fullBook, NielsenCalendar weeklyCalendar, NielsenCalendar fullBookCalendar)
        {
            //this will update the market settings to show that there are new reports to be created
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "IHeartTrendReport_Process";
                if (fullBook)
                {
                    data.AddParam("@Type", "iheart-trend-report-reset-settings-full-book");
                }
                else
                {
                    data.AddParam("@Type", "iheart-trend-report-reset-settings-weekly");
                }
                data.AddParam("@NielsenCalendarID", weeklyCalendar.NielsenCalendarID);
                data.AddParam("@FullBookNielsenCalendarID", fullBookCalendar.NielsenCalendarID);

                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
            finally
            {
                data.Dispose();
            }


            //update format report Settings
            //this is done for each week, since these reports run weekly
            CMM.GlobalSettings.Update(340, "GlobalSettingValue", 1); //Turn on to build reports
            CMM.GlobalSettings.Update(341, "GlobalSettingValue", ""); //Report Send Time

            if (fullBook)
            {
                //reset format center
                CMM.GlobalSettings.Update(339, "GlobalSettingValue", ""); //filename
                CMM.GlobalSettings.Update(331, "GlobalSettingValue", 0); //report sent
                CMM.GlobalSettings.Update(343, "GlobalSettingValue", ""); //Last Ran
                CMM.GlobalSettings.Update(344, "GlobalSettingValue", ""); //Last Sent
            }
        }
        public static bool AllGroupsComplete()
        {
            //this will look to see if all available markets in all groups have been built
            //this means.  By default we will say true and we will validate below
            bool groupsComplete = true;

            //get list of all the nielsen markts.
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            //not filter out only those that are part of a group (PPM)
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

            //looop through markets and check to see if that have a file donwload
            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];

                if (nielsenMarket.IHeartTrendReportDownloadID == 0)
                {
                    groupsComplete = false;
                    break;
                }
            }
          

            return groupsComplete;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static void BuildAllReports(bool demoTesting = false, int versionNumber = 2)
        {
            /*************************************************************************/
            /*************************************************************************/
            //this function is called from the Tally.CheckForNewBooks();
            //or directly through an API
            /*************************************************************************/
            /*************************************************************************/


            /*************************************************************************/
            //setup the app settings
            /*************************************************************************/
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CMM.IHeartTrendReports.CriticalMassMediaAppID);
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

            /*************************************************************************/
            //check to see if we are full book, otherwise weekly
            /*************************************************************************/
            bool isFullBook = CMM.NielsenCalendar.IsFullBook();

            /*************************************************************************/
            //make sure groups are built - Weekly
            /*************************************************************************/
            CMM.IHeartTrendReports.MasterReports.BuildReports(isFullBook, demoTesting, cmmProcessingApp, versionNumber);

            /*************************************************************************/
            //5.27.25 - if it's a FULL Book, then we want to create a Single File Report
            //7.25.25 - since it only looks for full book files, it will run even in non-full books
            //7.25.25 - since it only looks for full book files, it will run even in non-full books
            /*************************************************************************/
            CMM.IHeartTrendSingleFileReport.CreateReport.BuildReports(demoTesting);

            /*************************************************************************/
            //build the Format - Weekly 
            /*************************************************************************/
            CMM.IHeartTrendsFormatRollup.BuildReports(0);

            /*************************************************************************/
            //let's check if there are reports that should've been created but haven't yet
            /*************************************************************************/
            SendDelayedReportEmail(demoTesting);

            /*************************************************************************/
            //turn off processing
            /*************************************************************************/
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.AppendProcessingMessage = "Completed";
            cmmProcessingApp.AppendProcessingLog();
            #endregion

            
        }
        public static NielsenMarket[] SendDelayedReportEmailMarketList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenMarket[] list = null;
            int counter = 0;
            string localFunction = "CMM.IHeartTrendReports.SendDelayedReportEmailMarketList()";

            try
            {
                data.StoredProcedure = "IHeartTrendReport_Process";
                data.AddParam("@Type", "iheart-trend-report-delayed-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenMarket();
                    list[counter].LoadRecord(row, localFunction);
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

            return list;
        }
        public static void SendDelayedReportEmail(bool demoTesting = false)
        {
            //7.16.23
            CMM.NielsenMarket[] nielsenMarketList =  SendDelayedReportEmailMarketList();

            //if we don't have anything 
            if (nielsenMarketList.Length == 0)
            {
                return;
            }

            string marketList = "";

           for (int counter = 0; counter <  nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];

                marketList += "<br>";
                marketList += nielsenMarket.NielsenMarketName;
            }

            //build the new email
            Email email = new Email(Email.CONNECT, 301);
            email.CriticalMassMediaAppID = IHeartTrendReports.CriticalMassMediaAppID;  
            
            if (demoTesting)
            {
                email.To = Globals.MASTER_EMAIL;
            }
            else
            {
                email.EmailRequestID = 204;
            }

            //make updates to subject and message
            email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", marketList);
            email.Send();
        }
        /*************************************************************************/

        public static Market[] FullMarketList()
        {
            //this gets all the available markets that reports can be made for
            string localFunction = "IHeartTrends.FullMarketnList";

            Market[] marketList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendReport_Process";
                data.AddParam("@Type", "iheart-trend-report-full-market-list");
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

        public static Market[] MarketPermissionList(CMM.Market[] productMarketList, Personnel personnel)
        {

            if (productMarketList == null)
            {
                productMarketList = FullMarketList();

            }
            //now filter out the stations that the user has access to from the list of available stations
            Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

            //return the list
            return filteredMarketList;
        }

        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /*  some extra functionctions */
        /*************************************************************************/
        public static string GetPersonnelZipFolder(Personnel personnel, CriticalMassMediaApp cmmApp)
        {

            //get their personnel folder
            string personelFolder = CMM.Globals.ClientSaveAsPath();
            personelFolder += personnel.PersonnelID + "\\";
            Functions.DirectoryCreate(personelFolder);

            //create folder for personnel folder
            personelFolder += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(personelFolder);

            string tempFileFolder = personelFolder + Functions.CreateTempFolder();
            Functions.DirectoryCreate(tempFileFolder);
            Functions.RemoveDirectory(tempFileFolder, true);
            Functions.DirectoryCreate(tempFileFolder);

            return tempFileFolder;

        }
        public static string GetPersonnelFolder(Personnel personnel, CriticalMassMediaApp cmmApp)
        {

            //get their personnel folder
            string personelFolder = CMM.Globals.ClientSaveAsPath();
            personelFolder += personnel.PersonnelID + "\\";
            Functions.DirectoryCreate(personelFolder);

            //create folder for personnel folder
            personelFolder += cmmApp.DownloadFileTypeFolder + "\\";
            Functions.DirectoryCreate(personelFolder);

            return personelFolder;

        }
        public static string GetLatestTimeDate(string currentTimeDate, string marketReleaseTime)
        {
            string newDateTime = currentTimeDate;


            if (!string.IsNullOrEmpty(marketReleaseTime))
            {
                if (string.IsNullOrEmpty(currentTimeDate))
                {
                    newDateTime = marketReleaseTime;
                }
                else
                {
                    int timeDiff = Functions.cmm_timeDiff(currentTimeDate, marketReleaseTime, "min");
                    if (timeDiff < 0)
                    {
                        newDateTime = marketReleaseTime;
                    }
                }
            }

            return newDateTime;
        }
        

        public static string GetIHeartTrendsReportPath(CMM.FileDownloadLog fileDownloadLog)
        {

            string sourceFullPath = CMM.GlobalSettings.GetValue(399);
            sourceFullPath += fileDownloadLog.FileName;

            return sourceFullPath;
        }
        
        /*************************************************************************/
        /*************************************************************************/
        public static bool CopyFileToZipFolder(string zipFilePath, string copyFile)
        {
            FileInfo fileInfo = new FileInfo(copyFile);
            string fileName = fileInfo.Name;

            string zipFullPath = zipFilePath + fileName;

            Functions.FileCopy(copyFile, zipFullPath, false);

            return true;
        }
        /*************************************************************************/
        /*************************************************************************/
        /*************************************************************************/
        public class MasterReports
        {

            //this class handles the building of the Standard Reports
            //the one that has 5 reports

            /*************************************************************************/
            public static NielsenMarket[] GetListOfReportsToCreate()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenMarket[] list = null;
                int counter = 0;
                string localFunction = "CMM.IHeartTrendReports.GetListOfReportsToCreate()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-list-to-process");
                    dt = data.GetData(true, localFunction);
                    list = new NielsenMarket[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new NielsenMarket();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
            /*************************************************************************/

            


            /*************************************************************************/
            /* CLEAN FOLDER */
            /*************************************************************************/
            #region
            public static void CleanFolder(TallyReport tallyReport)
            {
                string connectFolder = GlobalSettings.GetValue(399);
                string marketFolder = connectFolder + tallyReport.IHeartTrendReportMarketID + "\\";

                //get list of directories and remove them
                string[] directoryList = Directory.GetDirectories(marketFolder);
                for (int counter = 0; counter < directoryList.Length; counter++)
                {
                    string directoryName = directoryList[counter];

                    Functions.RemoveDirectory(directoryName, true);
                }

                string fileName = tallyReport.FileName;
                string fileNameEnd = Functions.cmm_right(fileName, 6);
                bool fullBook = false;

                if (fileNameEnd == "FB.zip")
                {
                    fullBook = true;
                }

                string[] fileList = Directory.GetFiles(marketFolder);

                for (int counter = 0; counter < fileList.Length; counter++)
                {
                    string directoryFileName = fileList[counter];

                    FileInfo fileInfo = new FileInfo(directoryFileName);

                    //only if we aren't dealing with the current file
                    if (fileInfo.Name != fileName)
                    {
                        string checkFullBook = Functions.UpperCase(Functions.cmm_right(fileInfo.Name, 6));
                        bool removeFile = true;

                        //if it's a full book, delete all files
                        if (fullBook)
                        {
                            if (checkFullBook == "K4.ZIP")
                            {
                                //don't delete
                                removeFile = false;
                            }                            
                        }
                        else
                        {
                            if (checkFullBook == "FB.ZIP")
                            {
                                //don't delete
                                removeFile = false;
                            }                                                                                   
                        }

                        if (removeFile)
                        {
                            Functions.FileRemove(directoryFileName);
                        }
                    }

                }

            }
            public static void CleanFolder(int tallyReportID, int numberHours = 288)
            {
                //numhours by default = 288 hours or 12 days

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(IHeartTrendReports.CriticalMassMediaAppID);

                /*create teh folder/file structure for the report*/
                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + "0\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += tallyReportID + "\\";
                Functions.DirectoryCreate(folderPath);

                //remove any folders that are over NUMHOURS old
                Functions.CleanFolder(folderPath, numberHours, true);

                //get a list of all the folders in this directory
                string[] processDirectoryList = Directory.GetDirectories(folderPath);
                for (int directoryCounter = 0; directoryCounter < processDirectoryList.Length; directoryCounter++)
                {
                    string directoryName = processDirectoryList[directoryCounter];
                    Functions.CleanFilesFromFolder(directoryName, numberHours);
                }

                //now cleanup anything in the main folder
                Functions.CleanFilesFromFolder(folderPath, numberHours);

            }
            #endregion
            /*************************************************************************/
            /*************************************************************************/


            public static bool CheckIfServerProcess(string awsServer)
            {
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                bool allowProcessing = true;

                //check for demo uses (when no AWS Server will get tagge
                if (string.IsNullOrEmpty(awsServer))
                {
                    return allowProcessing;
                }
                for (int counter = 0; counter < nielsenMarketList.Length; counter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];

                    if (nielsenMarket.AWSTrendServerBuildOn == awsServer)
                    {
                        allowProcessing = false;
                        break;
                    }

                }

                return allowProcessing;

            }
            /**********************************************************************************************************/
            public static void BuildReports(bool fullBook, bool demoTest, CMM.CriticalMassMediaApp cmmProcessingApp, int versionNumber)
            {
                /*************************************************************************/
                //Variables
                /*************************************************************************/
                #region
                bool continueProcessing = true;
                string awsServer = "";
                bool validServerToProcessOn = false;
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.NielsenCalendar currentNielsenCalendar = new NielsenCalendar();
                NielsenMarket[] nielsenMarketList = new NielsenMarket[0];
                string writeMessage = "";
                int maxNumReportsToProcessPerServer = 10;
                int numReportsProcessed = 0;
                #endregion

                /*************************************************************************/
                //get the AWS Server, and see if there is already a process running
                //if so, then abort the process
                /*************************************************************************/
                #region
                /*************************************************************************/
                //Get the server
                /*************************************************************************/
                awsServer = Functions.WebServer();
                if (string.IsNullOrEmpty(awsServer))
                {
                    awsServer = "Testing";
                }

                /*************************************************************************/
                //see if the server is already running reports
                /*************************************************************************/
                validServerToProcessOn = CheckIfServerProcess(awsServer);

                /*************************************************************************/
                //if it's a demo test, then override and run anyways
                /*************************************************************************/
                if (demoTest)
                {
                    validServerToProcessOn = true;
                }

                /*************************************************************************/
                //if not valid to process, then about the process
                /*************************************************************************/
                if ((!validServerToProcessOn))
                {
                    cmmProcessingApp.AppendProcessingMessage = "Server " + awsServer + " - Already Building Reports";
                    cmmProcessingApp.AppendProcessingLog();
                    return;
                }

                /*************************************************************************/
                //Set the number of reports that can run on a server at a time
                /*************************************************************************/               
                switch (awsServer)
                {                    
                    case "Testing":
                        maxNumReportsToProcessPerServer = 1;
                        break;
                }
                #endregion

                /*************************************************************************/
                //check to see if we have any abandon reports
                //2.15.26
                /*************************************************************************/
                CheckForAbandonedReports();

                /*************************************************************************/
                //keep running as long as we have reports to run
                /*************************************************************************/
                while (continueProcessing)
                {
                    /*************************************************************************/
                    //get a list of the markets to create
                    /*************************************************************************/
                    nielsenMarketList = GetListOfReportsToCreate();

                    /*************************************************************************/
                    //if we have more than one market, then continue
                    //we are only pulling one market a time, since we will be looping
                    //through the process until there are no files to build
                    /*************************************************************************/
                    if (nielsenMarketList.Length > 0)
                    {
                        /*************************************************************************/
                        //get the market to work with
                        /*************************************************************************/
                        NielsenMarket nielsenMarket = nielsenMarketList[0];

                        /*************************************************************************/
                        //get the most recent calenar to work with for that market
                        /*************************************************************************/
                        currentNielsenCalendar = CMM.TallyBookData.MostRecentCalendarByMarket(nielsenMarket.NielsenMarketID);

                        /*************************************************************************/
                        //update the processing log
                        /*************************************************************************/
                        cmmProcessingApp.AppendProcessingMessage = awsServer + " | Processing:  | " + nielsenMarket.NielsenMarketName;
                        cmmProcessingApp.AppendProcessingLog();

                        /*************************************************************************/
                        //because there might be a loop, let's get an update and make sure another
                        //process isn't running it, reload to verify
                        /*************************************************************************/
                        nielsenMarket = new CMM.NielsenMarket(nielsenMarket.NielsenMarketID);

                        /*************************************************************************/
                        //get the CMM Market based on the NielsneMarket
                        /*************************************************************************/
                        CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);


                        /*************************************************************************/
                        //if we still want to build this report, then continue on
                        /*************************************************************************/
                        if (nielsenMarket.IHeartTrendReportBuildReport)


                        {
                            /*************************************************************************/
                            //start the log tracker
                            /*************************************************************************/
                            string dateNow = DateTime.Now.ToString();
                            string writeStatus = dateNow + " | Begin Process";
                            nielsenMarket.Update("TrendReportStatus", writeStatus);

                            /*************************************************************************/
                            //update the webserver running - 10.20.25
                            /*************************************************************************/
                            nielsenMarket.Update("AWSTrendServerBuildOn", awsServer);

                            /*************************************************************************/
                            //update the lastActivity - 10.20.25
                            /*************************************************************************/
                            nielsenMarket.Update("LastTrendReportActivity", "");

                            /*************************************************************************/
                            //now build the report
                            /*************************************************************************/
                            bool reportSuccess = BuildReport(nielsenMarket, cmmMarket, currentNielsenCalendar, demoTest);

                            /*************************************************************************/
                            //refresh and get the last nielsen market, so we can append status
                            /*************************************************************************/
                            nielsenMarket = new NielsenMarket(nielsenMarket.NielsenMarketID);

                            /*************************************************************************/
                            //if report was successful, then mark completed
                            /*************************************************************************/
                            #region
                            if (reportSuccess)
                            {
                                /*************************************************************************/
                                //Updated Time Stamp for Completion
                                /*************************************************************************/
                                dateNow = DateTime.Now.ToString();
                                writeStatus = "";
                                writeStatus += dateNow + " | Full Process Complete";
                                writeStatus += System.Environment.NewLine;
                                writeStatus += nielsenMarket.TrendReportStatus;
                                nielsenMarket.Update("TrendReportStatus", writeStatus);

                                /*************************************************************************/
                                //reset webserver - 10.20.25
                                /*************************************************************************/
                                nielsenMarket.Update("AWSTrendServerBuildOn", "");

                                /*************************************************************************/
                                //update the lastActivity - 10.20.25
                                /*************************************************************************/
                                nielsenMarket.Update("LastTrendReportActivity", "");

                                /*************************************************************************/
                                //track the number of reports that can run
                                /*************************************************************************/
                                numReportsProcessed++;

                                /*************************************************************************/
                                //if it's week 4, then we want to reset the market so that it can build 
                                //full Book
                                /*************************************************************************/
                                if (currentNielsenCalendar.BookWeek == 4)
                                {
                                    nielsenMarket.Update("WeeklyBotFileBeingProcessed", null);
                                    nielsenMarket.Update("TrendReportStatus", "Week 4 Complete");
                                    nielsenMarket.Update("IHeartTrendReportDownloadID", 0);
                                    nielsenMarket.Update("PDFAttachmentFilesSent", false);

                                    string releaseTime = "";
                                    CMM.NielsenCalendar fullNielsenCalendar = new CMM.NielsenCalendar(currentNielsenCalendar.BookYear, currentNielsenCalendar.BookMonth, 99);
                                    releaseTime = IHeartTrendReports.MasterReports.ComputeNextRunDate(fullNielsenCalendar, nielsenMarket);
                                    nielsenMarket.Update("iHeartTrendReportSendTime", releaseTime);
                                    nielsenMarket.Update("IHeartTrendReportBuildReport", false);
                                }
                            }
                            else
                            {
                                /*************************************************************************/
                                //Updated Time Stamp for Error
                                /*************************************************************************/
                                dateNow = DateTime.Now.ToString();
                                writeStatus = "";
                                writeStatus += dateNow + " | PROCESS FAILED";
                                writeStatus += System.Environment.NewLine;
                                writeStatus += nielsenMarket.TrendReportStatus;
                                nielsenMarket.Update("TrendReportStatus", writeStatus);

                                /*************************************************************************/
                                //update the webserver - 10.20.25
                                /*************************************************************************/
                                nielsenMarket.Update("AWSTrendServerBuildOn", "");

                                /*************************************************************************/
                                //So it doesn't get stuck in a loop, mark and error report as completed
                                /*************************************************************************/
                                numReportsProcessed++;

                            }
                            #endregion
                        }
                        else
                        {
                            /*************************************************************************/
                            //Update that we are alredy processing
                            /*************************************************************************/
                            writeMessage += " | " + nielsenMarket.NielsenMarketName + " Already Processing";
                            cmmProcessingApp.AppendProcessingMessage = writeMessage;
                            cmmProcessingApp.AppendProcessingLog();
                        }

                        /*************************************************************************/
                        //if the number of reports to process on the server exceeds, then turn 
                        //of the process
                        /*************************************************************************/
                        if (numReportsProcessed >= maxNumReportsToProcessPerServer)
                        {
                            continueProcessing = false;
                        }
                    }
                    else
                    {
                        /*************************************************************************/
                        //if we don't have any markets to process, then abort the loop
                        /*************************************************************************/
                        continueProcessing = false;
                    }
                }

                /*************************************************************************/
                //when done, send out any QA Approval Emails
                /*************************************************************************/
                SendOutQAApproval();
            }
            public static bool BuildReport(CMM.NielsenMarket nielsenMarket, CMM.Market cmmMarket, CMM.NielsenCalendar currentCalendar, bool demoTest)
            {
                string errorMessage = "";

                /*************************************************************************/
                //get the id of the template report to build adn load the report
                /*************************************************************************/
                #region
                int tallyReportID = Functions.cmm_cint(GlobalSettings.GetValue(324));
                CMM.TallyReport iHeartTrendReport = new TallyReport(tallyReportID);
                #endregion

                try
                {
                    /*************************************************************************/
                    //if it's full book, then we don't want to run while other things might be running
                    /*************************************************************************/
                    if (((currentCalendar.FullBook) && (nielsenMarket.GroupNumber != 1)) && (!demoTest))
                    {
                        //get prvious date
                        string previousReleaseDateTime = Functions.DateAdd(nielsenMarket.iHeartTrendReportSendTime, "d", -1);
                        string previousDate = Functions.cmm_date(previousReleaseDateTime);

                        //make the date 3p 
                        DateTime checkDateTime = new DateTime(Functions.GetYear(previousDate), Functions.GetMonthNumber(previousDate), Functions.GetDayOfMonth(previousDate), 15, 0, 0);

                        //if there is time before the checkdatetime, then we don't want to build
                        int timeDiff = Functions.cmm_dateDiff(checkDateTime.ToString(), Functions.Now(), "min");
                        //dionx
                        if (1 == 2)
                        {
                            if (timeDiff > 0)
                            {
                                string messageStatus = "Process will begin at: 3pm";
                                nielsenMarket.Update("TrendReportStatus", messageStatus);
                                nielsenMarket.Update("AWSTrendServerBuildOn", "");
                                return false;
                            }
                        }

                    }

                    /*************************************************************************/
                    //turn it off so it won't run again
                    /*************************************************************************/
                    if (!demoTest)
                    {
                        nielsenMarket.Update("IHeartTrendReportBuildReport", false);
                    }


                    //set it as an IHeartTrendREport and the market (the market will change in the builder)
                    iHeartTrendReport.IHeartTrendReportMarketID = nielsenMarket.NielsenMarketID;
                    iHeartTrendReport.PersonnelID = 0;
                    iHeartTrendReport.IHeartTrendReportIsFullBook = currentCalendar.FullBook;
                    iHeartTrendReport.IHeartTrendReportNielsenCalendarID = currentCalendar.NielsenCalendarID;

                    /*************************************************************************/
                    //Start The Log Tracker
                    /*************************************************************************/
                    #region
                    string dateNow = DateTime.Now.ToString();
                    string writeStatus = "";
                    writeStatus += dateNow + " | Starting";
                    writeStatus += System.Environment.NewLine;
                    nielsenMarket.Update("TrendReportStatus", writeStatus);
                    nielsenMarket.Update("iHeartTrendQAApprovalSent", 0);
                    #endregion

                    /*************************************************************************/
                    //update the lastActivity - 10.20.25
                    /*************************************************************************/
                    nielsenMarket.Update("LastTrendReportActivity", "getdate()");

                    /*************************************************************************/
                    //begin building the reports
                    /*************************************************************************/
                    TallyReport.GenerateReport.Create(iHeartTrendReport, 0, currentCalendar.FullBook);

                    /*************************************************************************/
                    //reload the nielsenMarke in case anything changed while the report was running
                    //like new Cume Density files were uploaded
                    /*************************************************************************/
                    nielsenMarket = new NielsenMarket(nielsenMarket.NielsenMarketID);

                    /*************************************************************************/
                    //if the report build was successful update the information
                    /*************************************************************************/
                    if (iHeartTrendReport.ProcessSuccess)
                    {
                        dateNow = DateTime.Now.ToString();
                        writeStatus = "";
                        writeStatus += dateNow + " | Ended";
                        writeStatus += System.Environment.NewLine;
                        writeStatus += nielsenMarket.TrendReportStatus;
                        nielsenMarket.Update("TrendReportStatus", writeStatus);

                        if (!demoTest)
                        {
                            nielsenMarket.Update("IHeartTrendReportDownloadID", iHeartTrendReport.PersonnelFileDownloadID);
                            nielsenMarket.Update("IHeartTrendReportLastNielsenCalendarID", iHeartTrendReport.IHeartTrendReportNielsenCalendarID);
                            nielsenMarket.Update("IHeartTrendReportLastCreated", "getdate()");

                            string calendarName = currentCalendar.WriteCalendarFullDate();
                            string reportName = cmmMarket.MarketName + " " + calendarName;

                            CMM.IHeartTrendMarketReport trendMarketReport = new IHeartTrendMarketReport();
                            trendMarketReport.MarketID = cmmMarket.MarketID;
                            trendMarketReport.Month = currentCalendar.BookMonth;
                            trendMarketReport.Year = currentCalendar.BookYear;
                            trendMarketReport.ReportName = reportName;
                            trendMarketReport.NielsenCalendarID = currentCalendar.NielsenCalendarID;

                            if (currentCalendar.FullBook)
                            {
                                trendMarketReport.Week = 0;
                            }
                            else
                            {
                                trendMarketReport.Week = currentCalendar.BookWeek;
                            }
                            trendMarketReport.Add();
                            trendMarketReport.Update("PersonnelFileDownloadID", iHeartTrendReport.PersonnelFileDownloadID);


                            /*************************************************************************/
                            //see if we want to create a Single File Report
                            //7.25.26
                            /*************************************************************************/
                            #region
                            bool initializeSingFileReport = false;
                            if (nielsenMarket.NielsenPPMDiaryTypeID==CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                            {
                                //if it's PPM and Full Book, then yes
                                if (currentCalendar.FullBook)
                                {
                                    initializeSingFileReport = true;
                                }
                            }
                            else

                            {
                                //otherwise, diary will always be true
                                initializeSingFileReport = true;
                            }
                            if (initializeSingFileReport)
                            {
                                initializeSingFileReport = true;
                                //5.27.25 - Initialize a new record for the single file
                                CMM.IHeartTrendSingleFileReport.InitializeNewReport(nielsenMarket, cmmMarket, currentCalendar);
                            }
                            #endregion
                            
                            //now extract the files
                            IHeartTrendReports.PDFAttachment.ExtractPDF(nielsenMarket.NielsenMarketID);

                            //For PPM, Send out emails
                            if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                            {
                                //now send out the pdfs
                                IHeartTrendReports.PDFAttachment.SendOutEmails(nielsenMarket.NielsenMarketID);
                            }

                        }
                    }                    
                }
                catch (Exception e)
                {
                    errorMessage = e.Message;
                    iHeartTrendReport.ProcessSuccess = false;
                }

                /*************************************************************************/
                //if there was a problem
                /*************************************************************************/
                #region
                if (!iHeartTrendReport.ProcessSuccess)
                {                   
                    /*************************************************************************/
                    //reload the market, to get most updated data
                    /*************************************************************************/
                    nielsenMarket = new NielsenMarket(nielsenMarket.NielsenMarketID);

                    /*************************************************************************/
                    //mark the log as failed
                    /*************************************************************************/
                    string dateNow = DateTime.Now.ToString();
                    string writeStatus = "";
                    writeStatus += dateNow + " | Failed: " + errorMessage;
                    writeStatus += System.Environment.NewLine;
                    writeStatus += nielsenMarket.TrendReportStatus;
                    nielsenMarket.Update("TrendReportStatus", writeStatus);

                    
                }
                #endregion

                /*************************************************************************/
                //REturn the status success
                /*************************************************************************/
                return iHeartTrendReport.ProcessSuccess;
            }
            /**********************************************************************************************************/

            public static bool BuildReportOnDemand(int nielsenMarketID, int tallyReportGroupID = 0)
            {
                bool isFullBook = false;
                //get the id of the template report to build
                int tallyReportID = Functions.cmm_cint(GlobalSettings.GetValue(324));
                bool reportSuccess = false;
                CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);

                CMM.NielsenCalendar nielsenCalendar = CMM.TallyBookData.MostRecentCalendarByMarket(nielsenMarketID);
                if (nielsenCalendar.NielsenCalendarID == 0)
                {
                    nielsenCalendar = NielsenCalendar.GetCurrentNielsenCalendar();
                }
                

                if (nielsenCalendar.BookWeek == 99)
                {
                    isFullBook = true;
                }

                //load the template report 
                CMM.TallyReport iHeartTrendReport = new TallyReport(tallyReportID);

                //set it as an IHeartTrendREport and the market (the market will change in the builder)
                iHeartTrendReport.IHeartTrendReportMarketID = nielsenMarketID;
                iHeartTrendReport.PersonnelID = 0;
                iHeartTrendReport.IHeartTrendReportNielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                iHeartTrendReport.IHeartTrendReportIsFullBook = isFullBook;

                string dateNow = DateTime.Now.ToString();
                string writeStatus = "";
                writeStatus += dateNow + " | Starting - ON DEMAND";
                writeStatus += System.Environment.NewLine;
                writeStatus += nielsenMarket.TrendReportStatus;
                nielsenMarket.Update("TrendReportStatus", writeStatus);

                //begin building
                TallyReport.GenerateReport.Create(iHeartTrendReport, tallyReportGroupID, isFullBook);

                //reload the nielsenMarke in case anything changed while the report was running
                //like new Cume Density files were uploaded
                nielsenMarket = new NielsenMarket(nielsenMarketID);
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarketID);

                //if the report build was successful update the information
                if (iHeartTrendReport.ProcessSuccess)
                {
                    dateNow = DateTime.Now.ToString();
                    writeStatus = "";
                    writeStatus += dateNow + " | Ended";
                    writeStatus += System.Environment.NewLine;
                    writeStatus += nielsenMarket.TrendReportStatus;
                    nielsenMarket.Update("TrendReportStatus", writeStatus);

                    nielsenMarket.Update("IHeartTrendReportDownloadID", iHeartTrendReport.PersonnelFileDownloadID);
                    nielsenMarket.Update("IHeartTrendReportLastCreated", "getdate()");

                    if (tallyReportGroupID == 0)
                    {
                        string calendarName = nielsenCalendar.WriteCalendarFullDate();
                        string reportName = cmmMarket.MarketName + " " + calendarName;

                        CMM.IHeartTrendMarketReport trendMarketReport = new IHeartTrendMarketReport();
                        trendMarketReport.MarketID = cmmMarket.MarketID;
                        trendMarketReport.Month = nielsenCalendar.BookMonth;
                        trendMarketReport.Year = nielsenCalendar.BookYear;
                        trendMarketReport.ReportName = reportName;

                        if (isFullBook)
                        {
                            trendMarketReport.Week = 0;
                        }
                        else
                        {
                            trendMarketReport.Week = nielsenCalendar.BookWeek;
                        }
                        trendMarketReport.Add();
                        trendMarketReport.Update("PersonnelFileDownloadID", iHeartTrendReport.PersonnelFileDownloadID);


                        //now extract the files
                        IHeartTrendReports.PDFAttachment.ExtractPDF(nielsenMarketID);
                    }
                    reportSuccess = true;

                }
                else
                {
                    dateNow = DateTime.Now.ToString();
                    writeStatus = "";
                    writeStatus += dateNow + " | ON DEMAND FAILED";
                    writeStatus += System.Environment.NewLine;
                    writeStatus += nielsenMarket.TrendReportStatus;
                    nielsenMarket.Update("TrendReportStatus", writeStatus);

                    //otherwise, turn it back on
                    nielsenMarket.Update("IHeartTrendReportBuildReport", false);
                    reportSuccess = false;

                }
                return reportSuccess;
            }
            public static void ResetReportBuild(int nielsenMarketID)
            {
                /*************************************************************************/
                // This will reset a report to be triggered for building                            
                /*************************************************************************/
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "IheartTrendReports.MasterReports.ResetReportBuild()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trends-report-reset-market");
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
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
            /*   ABANDON REPORTS */
            /*************************************************************************/
            #region
            public static NielsenMarket[] GetAbandonedReportList()
            {
                /*************************************************************************/
                // This will look for any reports that don't have  DonwloadID and have
                // last activity over 1hour                              
                /*************************************************************************/

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenMarket[] list = null;
                int counter = 0;
                string localFunction = "IheartTrendReports.MasterReports.GetAbandonedReportList()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-abandoned-report-list");
                    dt = data.GetData(true, localFunction);
                    list = new NielsenMarket[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new NielsenMarket();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
            public static void CheckForAbandonedReports()
            {
                /*************************************************************************/
                // get list of abandonr markets                              
                /*************************************************************************/
                CMM.NielsenMarket[] nielsenMarketList = GetAbandonedReportList();

                /*************************************************************************/
                // if there are no markets, then return, we are done                           
                /*************************************************************************/
                if (nielsenMarketList.Length == 0)
                {
                    return;
                }

                /*************************************************************************/
                // if we have markets, then lets reset some values, to get them started
                // again and send an email
                /*************************************************************************/
                string writeMarketList = "";
                for (int counter = 0; counter < nielsenMarketList.Length; counter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                    DateTime dateTime = DateTime.Now;
                    string lastActivityInformation = "";
                    string reportDueTimeInformation = "";
                    int numMinutesActivity = 0;

                    if (!string.IsNullOrEmpty(nielsenMarket.LastTrendReportActivity))
                    {
                        numMinutesActivity = Functions.cmm_dateDiff(dateTime.ToString(), nielsenMarket.LastTrendReportActivity, "minutes");
                        if (numMinutesActivity > 60)
                        {
                            lastActivityInformation += "<br>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Looks Stuck</strong><br>";
                            lastActivityInformation += "<br&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Last Activity:</strong> " + nielsenMarket.LastTrendReportActivity + " was " + Functions.cmm_number(numMinutesActivity) + " minutes ago";
                            lastActivityInformation += "<br>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Report Has Been Re-Triggered</strong> " + nielsenMarket.LastTrendReportActivity + " was " + Functions.cmm_number(numMinutesActivity) + " minutes ago";
                            ResetReportBuild(nielsenMarket.NielsenMarketID);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(nielsenMarket.iHeartTrendReportSendTime))
                        {

                            int numMinutesDue = Functions.cmm_dateDiff(dateTime.ToString(), nielsenMarket.iHeartTrendReportSendTime, "minutes");
                            if (numMinutesDue > 60)
                            {
                                reportDueTimeInformation += "<br>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Over Due</strong>";
                                reportDueTimeInformation += "<br&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Last Activity:</strong> " + nielsenMarket.LastTrendReportActivity + " was " + Functions.cmm_number(numMinutesActivity) + " minutes ago";
                            }
                        }
                    }

                    //write the market
                    writeMarketList += "<hr>" + nielsenMarket.NielsenMarketName + "<strong>: Due At: " + nielsenMarket.iHeartTrendReportSendTime;

                    //if we last activity issues, write it out
                    if (!string.IsNullOrEmpty(lastActivityInformation))
                    {
                        writeMarketList += lastActivityInformation + "<br>";
                    }

                    if (!string.IsNullOrEmpty(reportDueTimeInformation))
                    {
                        writeMarketList += reportDueTimeInformation + "<br>";
                        writeMarketList += "Report NOT RE-TRIGGERED, must do manually<br>";
                    }

                }

                /*************************************************************************/
                // Send out email
                /*************************************************************************/
                CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 359);
                cmmEmail.EmailRequestID = 226;
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MARKET_LIST]", writeMarketList);
                cmmEmail.Send();

            }
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            /*                COMPUTE NEXT RUN DATE                                  */
            /*************************************************************************/
            #region
            public static string ComputeNextRunDate(NielsenCalendar nielsenCalendar, NielsenMarket nielsenMarket)
            {
                string nextRunDateTime = "";
                if (nielsenCalendar.NielsenCalendarID == 0)
                {
                    return "";
                }
                string releaseDate = "";
                switch (nielsenMarket.GroupNumber)
                {
                    case 1:
                        releaseDate = nielsenCalendar.Group1ReleaseDate;
                        break;
                    case 2:
                        releaseDate = nielsenCalendar.Group2ReleaseDate;
                        break;
                    case 3:
                        releaseDate = nielsenCalendar.Group3ReleaseDate;
                        break;
                    case 4:
                        releaseDate = nielsenCalendar.Group4ReleaseDate;
                        break;
                    default:
                        releaseDate = Functions.Today();
                        releaseDate = Functions.DateAdd(releaseDate, "d", -2);
                        return releaseDate;
                }

                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                DateTime dateTime = new DateTime();


                int year = Functions.GetYear(releaseDate);
                int month = Functions.GetMonthNumber(releaseDate);
                int day = Functions.GetDayOfMonth(releaseDate);
                
                //Get the hours difference 
                int hour = 12;
                int hourDiff = TimeZone.GetHoursBehindBasedOnEastern(cmmMarket);

                hour = hour + hourDiff;
                dateTime = new DateTime(year, month, day, hour, 0, 0);
                
                //now convert to a string
                nextRunDateTime = dateTime.ToString();

                return nextRunDateTime;

            }
            public static string ComputeNextRunDate(NielsenMarket nielsenMarket, string releaseDate, CMM.Market[] cmmMarketList = null)
            {
                string nextRunDateTime = "";

                if (cmmMarketList == null)
                {
                    cmmMarketList = CMM.Market.List();
                }
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                DateTime dateTime = new DateTime();


                int year = Functions.GetYear(releaseDate);
                int month = Functions.GetMonthNumber(releaseDate);
                int day = Functions.GetDayOfMonth(releaseDate);
                
                //get the hour difference from Eastern
                int hour = 12;
                int hourDiff = TimeZone.GetHoursBehindBasedOnEastern(cmmMarket);
                hour = hour + hourDiff;
                
                dateTime = new DateTime(year, month, day, hour, 0, 0);
                //now convert to a string
                nextRunDateTime = dateTime.ToString();

                return nextRunDateTime;

            }
            #endregion
            /*************************************************************************/

            /*************************************************************************/
            /*                 QA APPROVAL                                           */
            /*************************************************************************/
            public static void SendOutQAApproval(bool demoTest = false)
            {
                //get a list of all markets
                NielsenMarket[] nielsenMarketList = NielsenMarket.List();

                //filter out only reports that are ready
                NielsenMarket[] filteredNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.IHeartTrendReportDownloadID > 0);

                //only those that haven't been sent
                filteredNielsenMarketList = Array.FindAll(filteredNielsenMarketList, x => x.iHeartTrendQAApprovalSent == false);

                //if we don't have any, then do nothing
                if (filteredNielsenMarketList.Length == 0)
                {
                    return;
                }

                //build the link
                string downloadLink = "";
                CMM.Market[] cmmMarketList = CMM.Market.List();

                for (int marketCounter = 0; marketCounter < filteredNielsenMarketList.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = filteredNielsenMarketList[marketCounter];
                    CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketCode(cmmMarketList, nielsenMarket.NielsenMarketCode);

                    //get the download log
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(nielsenMarket.IHeartTrendReportDownloadID);

                    if (!string.IsNullOrEmpty(downloadLink))
                    {
                        downloadLink += "<br>";
                    }

                    downloadLink += downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, cmmMarket.MarketName, 0);
                    nielsenMarket.Update("iHeartTrendQAApprovalSent", 1);
                }

                if (!string.IsNullOrEmpty(downloadLink))
                {
                    CMM.Email cmmEmail = new Email(Email.INTRANET, 281);
                    cmmEmail.EmailRequestID = 201;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[DOWNLOAD_LINKS]", downloadLink);
                    cmmEmail.CriticalMassMediaAppID = IHeartTrendReports.CriticalMassMediaAppID;
                    cmmEmail.Send();
                }

            }
            /*************************************************************************/

            /*************************************************************************/
            /*                 NON-PPM Report Available Email                        */
            /*************************************************************************/
            #region
            public static Personnel[] DiaryReportsGetUserList(int nielsenMarketID, bool demoTest = false)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] list = null;
                int counter = 0;
                string localFunction = "CMM.IHeartTrendReports.DiaryReportsGetUserList()";

                if (demoTest)
                {
                    list = new Personnel[1];
                    list[0] = new Personnel(36353);
                    return list;
                }

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-send-diary-email-personnel-list");
                    dt = data.GetData(true, localFunction);
                    list = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Personnel();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
            


        
            #endregion
            /*************************************************************************/


                /*************************************************************************/
                /*                  RE-USABLE FUNCTIONS                                  */
                /*************************************************************************/
            public static IHeartTrendReportRequest[] GetListOfValidReportRequest(CMM.Personnel personnel, CMM.Market[] userCMMMarketPermissions)
            {
                /*********************************************************/
                // Get list of report Request for the user
                /*********************************************************/
                CMM.IHeartTrendReportRequest[] reportRequestList = CMM.IHeartTrendReportRequest.ListByUser(personnel.PersonnelID);

                /*********************************************************/
                // loop through each request and filter out the valid markets
                /*********************************************************/
                for (int requestCounter = 0; requestCounter < reportRequestList.Length; requestCounter++)
                {
                    /*********************************************************/
                    // quick reference and initialize the ValidRecord value
                    /*********************************************************/
                    CMM.IHeartTrendReportRequest reportRequest = reportRequestList[requestCounter];
                    reportRequest.ValidRecord = false;

                    /*********************************************************/
                    // if all markets, then it's valid
                    /*********************************************************/
                    if (reportRequest.MarketOptionType == 1) //all markets
                    {
                        reportRequest.ValidRecord = true;
                    }
                    else
                    {
                        /*********************************************************/
                        //otherwise, loop through market permission list and see
                        //if that market is in their request
                        /*********************************************************/
                        for (int cmmMarketCounter = 0; cmmMarketCounter < userCMMMarketPermissions.Length; cmmMarketCounter++)
                        {
                            CMM.Market cmmMarket = userCMMMarketPermissions[cmmMarketCounter];

                            if (cmmMarket.MarketID == reportRequest.MarketID)
                            {
                                reportRequest.ValidRecord = true;
                            }

                        }
                    }
                }

                /*********************************************************/
                //filter out the good request
                /*********************************************************/
                reportRequestList = Array.FindAll(reportRequestList, x => x.ValidRecord == true);

                /*********************************************************/
                //return results
                /*********************************************************/
                return reportRequestList;
            }
            public static string GetMarketTempZipfolder(CMM.Market cmmMarket, CMM.FileDownloadLog fileDownloadLog, CMM.CriticalMassMediaApp cmmApp)
            {

                //let's get the ZIP file name and get the folder ID
                string zipFileName = fileDownloadLog.FileName;
                string[] arryZipFileName = Functions.Split(zipFileName, "_");
                string folderFile = arryZipFileName[arryZipFileName.Length - 1];
                folderFile = Functions.cmm_replace(folderFile, ".zip", "");
                folderFile = cmmMarket.MarketID + "_" + folderFile;


                //let's unzip the market file
                string unZipFullFilePath = Globals.ClientSaveAsPath() + "0\\";
                CMM.Functions.DirectoryCreate(unZipFullFilePath);

                unZipFullFilePath += cmmApp.DownloadFileTypeFolder + "\\";
                CMM.Functions.DirectoryCreate(unZipFullFilePath);

                unZipFullFilePath += "54\\";
                CMM.Functions.DirectoryCreate(unZipFullFilePath);


                unZipFullFilePath += folderFile + "\\";

                return unZipFullFilePath;
            }
            public static void RemoveTemporaryMarketFolders(CMM.NielsenMarket[] nielsenMarketList, CMM.CriticalMassMediaApp cmmApp)
            {
                /*************************************************************************/
                // Get rid of the temporary folders that was created during the process
                /*************************************************************************/

                /*************************************************************************/
                // Get CMM Market list from the nielsen list
                /*************************************************************************/
                CMM.Market[] cmmMarketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

                /*************************************************************************/
                // loop through each market
                /*************************************************************************/
                for (int marketCounter = 0; marketCounter < cmmMarketList.Length; marketCounter++)
                {
                    //quick reference to the market
                    CMM.Market cmmMarket = cmmMarketList[marketCounter];

                    //get the nielsen market we are working with
                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                    //get the zip file that has all the files
                    CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(nielsenMarket.IHeartTrendReportDownloadID);

                    //get the folder we are workign with
                    string marketFolder = GetMarketTempZipfolder(cmmMarket, fileDownloadLog, cmmApp);

                    //now try and remove the the directy and files
                    if (Functions.DirectoryExists(marketFolder))
                    {

                        try
                        {
                            Functions.RemoveDirectory(marketFolder, true);
                        }
                        finally
                        {

                        }
                    }

                }

            }
            public static CMM.Personnel[] FilterOutPersonnelBasedOnFullBook(CMM.Personnel[] personnelList, bool isFullBook, bool hasReportRequest)
            {
                /*********************************************************/
                //if it's not a full book, and RequestList, then filter 
                //out users who only want full books
                /*********************************************************/
                #region
                if ((!isFullBook) && (hasReportRequest))
                {
                    personnelList = Array.FindAll(personnelList, x => x.IHeartTrendReportFullBookOnly == false);
                }
                #endregion

                return personnelList;
            }
            /*************************************************************************/

        }

     
        public class PDFAttachment
        {

            //this will use the Report Request to send out PDF Files for those that
            //request it

           
            public static void SendOutEmails(int nielsenMarketID, bool demoTest = false)
            {
                /***********************************************************/
                //10.21.25 - changed the process to handle custom requests
                /***********************************************************/

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendReports.CriticalMassMediaAppID);

                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
                CMM.NielsenMarket[] nielsenMarketList = new NielsenMarket[1];
                nielsenMarketList[0] = new NielsenMarket();
                nielsenMarketList[0] = nielsenMarket;
                CMM.Market[] cmmMarketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

                ///make sure we have reports
                if (nielsenMarket.IHeartTrendReportDownloadID == 0)
                {
                    return;
                }

                //if already sent out, then don't do
                if ((nielsenMarket.PDFAttachmentFilesSent) && (!demoTest))
                {
                    return;
                }


                //get list of the standard PDFS, since this is the most common, we don't have to load every time for every user
                CMM.IHeartTrendReportSubType[] standardPDFList = CMM.IHeartTrendReportSubType.PDFSendList();

                //get list of users
                CMM.Personnel[] personnelList = PDFAttachmentWhenAvailablePersonnelList(demoTest);

                //loop through the personnel and send them the email
                for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
                {
                    CMM.Personnel personnel = personnelList[personnelCounter];
                    CMM.Market cmmMarket = PDFAttachmentWhenAvailableMarketPermissionList(nielsenMarketList, cmmMarketList, personnel, demoTest);

                    if (cmmMarket.MarketID > 0)
                    {
                        //send out the email
                        PDFAttachmentWhenAvailableSendPersonnelEmail(personnel, cmmApp, nielsenMarket, cmmMarket, standardPDFList);
                    }

                }

                //when done, update markets as sent 
                PDFAttachmentWhenAvilableUpdateMarketsAsSent(nielsenMarketList, demoTest);



            }

            /*************************************************************************/
                /**    WHEN AVAILABLE PROCESSING                                        **/
                /*************************************************************************/
            public static NielsenMarket[] PDFAttachmentWhenAvailableMarketsToSend(ReleaseTime releaseTime, bool demoTest)
            {
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();

                //find all the ones that have this release time                
                for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                {
                    NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];
                    nielsenMarket.ValidRecord = false;

                    if (nielsenMarket.iHeartTrendReportSendTime == releaseTime.iHeartTrendReportSendTime)
                    {
                        nielsenMarket.ValidRecord = true;

                    }
                }

                //get only the valid nielsen markets
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == true);

                //if we have no markets
                if (nielsenMarketList.Length == 0)
                {
                    return nielsenMarketList;
                }

                //let's go through again and make sure they are all valid
                for (int nielsenMarketCounter = 0; nielsenMarketCounter < nielsenMarketList.Length; nielsenMarketCounter++)
                {
                    NielsenMarket nielsenMarket = nielsenMarketList[nielsenMarketCounter];
                    nielsenMarket.ValidRecord = false;

                    if (demoTest)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                    else
                    {
                        if ((nielsenMarket.IHeartTrendReportDownloadID > 0) && (!nielsenMarket.PDFAttachmentFilesSent))
                        {
                            nielsenMarket.ValidRecord = true;
                        }
                    }

                }

                //get only the valid nielsen markets
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == true);

                //return the list
                return nielsenMarketList;
            }
            public static Personnel[] PDFAttachmentWhenAvailablePersonnelList(bool demoTest)
            {
                //initialize
                Personnel[] personnelList = null;

                //get list of those that want emails but only if we markets to send to
                //if it's a demo then it's just me
                if (demoTest)
                {
                    personnelList = new Personnel[1];
                    personnelList[0] = new Personnel(36353);
                    //personnelList[1] = new Personnel(39712);
                }
                else
                {
                    personnelList = CMM.IHeartTrendReportRequest.ListOfUsers(); //get list of users
                }

                return personnelList;
            }
            public static void PDFAttachmentWhenAvilableUpdateMarketsAsSent(NielsenMarket[] nielsenMarketList, bool demoTest)
            {
                //when all is done update the markets as sent out
                if (!demoTest)
                {
                    for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                        nielsenMarket.Update("PDFAttachmentFilesSent", true);
                    }
                }
            }
       

            public static CMM.Market PDFAttachmentWhenAvailableMarketPermissionList(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, CMM.Personnel personnel, bool demoTest)
            {
                CMM.Market[] userMarketPermissionList = CMM.IHeartTrendReports.MarketPermissionList(cmmMarketList, personnel);

                //filter out only the valid markets
                userMarketPermissionList = Array.FindAll(userMarketPermissionList, x => x.ValidRecord);

                if (userMarketPermissionList.Length > 0)
                {
                    return userMarketPermissionList[0];
                }
                else
                {
                    CMM.Market noMarket = new Market();
                    return noMarket;
                }
            }

   
            public static void PDFAttachmentWhenAvailableSendPersonnelEmail(CMM.Personnel personnel, CriticalMassMediaApp cmmApp, NielsenMarket nielsenMarket, CMM.Market cmmMarket, CMM.IHeartTrendReportSubType[] standardList)
            {
                //variable to store the list
                string attachmentList = "";
                string attachmentTracker = "";
                int emailVerbiageID = 0;
                CMM.IHeartTrendReportSubType[] reportSubTypeList = null;


                //let's make sure we know which ones we want based on their delivery type
                switch (personnel.IHeartTrendPDFRequestTypeID)
                {
                    case CMM.IHeartTrendReportRequestType.IHEART_TRENDS_PDF_REQUEST_TYPE_NO_REPORTS:
                        //we don't want to do anything
                        return;
                    case CMM.IHeartTrendReportRequestType.IHEART_TRENDS_PDF_REQUEST_TYPE_STANDARD_REPORTS:
                        //set to the standard list
                        reportSubTypeList = standardList;
                        emailVerbiageID = 314;
                        break;
                    case CMM.IHeartTrendReportRequestType.IHEART_TRENDS_PDF_REQUEST_TYPE_CUSTOM_REPORTS:
                        //we need to get the custom reports
                        reportSubTypeList = PDFAttachmentWenAvailbleGetCustomList(personnel, cmmMarket);
                        emailVerbiageID = 349;
                        break;
                }

                string marketFolder = GlobalSettings.GetValue(399);
                marketFolder += nielsenMarket.NielsenMarketID + "\\";
                marketFolder += "Email_Attachment\\PDF\\";

                bool directoryExists = Functions.DirectoryExists(marketFolder);

                if (directoryExists)
                {
                    string[] fileList = Directory.GetFiles(marketFolder);


                    //loop through the list and try and find the files
                    for (int pdfCounter=  0; pdfCounter < reportSubTypeList.Length; pdfCounter++)
                    {
                        CMM.IHeartTrendReportSubType pdfOption = reportSubTypeList[pdfCounter];

                        for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                        {
                            string fileName = fileList[fileCounter];


                            string checkFileName = Functions.cmm_replace(fileName, "_", " ");
                             checkFileName = Functions.cmm_replace(checkFileName, "  ", " ");

                            Console.WriteLine(checkFileName);
                            if (Functions.cmm_stringExists(checkFileName, pdfOption.FileName))
                            {
                                if (!string.IsNullOrEmpty(attachmentList))
                                {
                                    attachmentList += ";";
                                    attachmentTracker += "<br>";
                                }

                                FileInfo fileInfo = new FileInfo(fileName);
                                attachmentList += fileName;
                                attachmentTracker += fileInfo.Name ;
                            }
                            
                        }

                    }
              
                    //if we have nothing to write, then don't do anything
                    if (!string.IsNullOrEmpty(attachmentList))
                    {
                        //adjust the send time
                        string sendTime = Functions.DateAdd(nielsenMarket.iHeartTrendReportSendTime, "min", -10);

                        //build the new email based on the verbiage ID
                        Email email = new CMM.Email(Email.CONNECT, emailVerbiageID); //iheart trends report

                        //build the TO
                        email.To = personnel.Email;

                        //make updates to subject and message
                        email.Subject = Functions.cmm_replace(email.Subject, "[MARKET_NAME]", cmmMarket.MarketName);
                        email.Message = Functions.cmm_replace(email.Message, "[MARKET_NAME]", cmmMarket.MarketName);
                        email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                        email.Message = Functions.cmm_replace(email.Message, "[PDF_LIST]", attachmentTracker);
                        email.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                        email.AttachmentLocation = attachmentList;
                        //schedule the log
                        CMM.EmailScheduleLog.BuildFromEmail(email, sendTime);
                    }
                }


            }

            public static CMM.IHeartTrendReportSubType[] PDFAttachmentWenAvailbleGetCustomList(CMM.Personnel personnel, CMM.Market cmmMarket)
            {
                //we will get the complete list that is availble
                IHeartTrendReportSubType[] masterList = CMM.IHeartTrendReportSubType.List();

                //get the user list
                CMM.IHeartTrendReportRequest[] userRequestList = CMM.IHeartTrendReportRequest.ListByUser(personnel.PersonnelID);

                //let's filter out user request list by market or all markets
                for (int userRequestCounter = 0; userRequestCounter < userRequestList.Length; userRequestCounter++)
                {
                    CMM.IHeartTrendReportRequest userRequest = userRequestList[userRequestCounter];
                    userRequest.ValidRecord = false;

                    //if 
                    if ((userRequest.MarketID == 0) && (userRequest.MarketOptionType == 1))
                    {
                        userRequest.ValidRecord = true ;
                    }

                    if ((userRequest.MarketID == cmmMarket.MarketID) && (userRequest.MarketOptionType == 2))
                    {
                        userRequest.ValidRecord = true;
                    }
                }

                //filter out the good ones
                userRequestList = Array.FindAll(userRequestList, x => x.ValidRecord == true);

                //now loop through the MASTER list and return only the ones that match up
                for (int masterCounter = 0; masterCounter < masterList.Length; masterCounter++)
                {
                    IHeartTrendReportSubType masterRecord = masterList[masterCounter];
                    masterRecord.ValidRecord = false;

                    for (int userCounter = 0; userCounter < userRequestList.Length; userCounter++)
                    {
                        CMM.IHeartTrendReportRequest  userRequest = userRequestList[userCounter];

                        if (masterRecord.IHeartTrendReportSubTypeID == userRequest.IHeartTrendReportSubTypeID)
                        {
                            masterRecord.ValidRecord = true;
                        }
                    }
                }

                //now we have figure out which master list we want, so filter them out
                //filter out the good ones
                masterList = Array.FindAll(masterList, x => x.ValidRecord == true);

                //return the list
                return masterList;
            }

            public static void ExtractPDF(int nielsenMarketID)
            {
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

                if (nielsenMarket.IHeartTrendReportDownloadID == 0)
                {
                    return;
                }
                
                //get the fileDownloadLog
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(nielsenMarket.IHeartTrendReportDownloadID);
                if (fileDownloadLog.PersonnelFileDownloadID == 0)
                {
                    return;
                }

                //get the source path
                string sourceFullPath = CMM.IHeartTrendReports.GetIHeartTrendsReportPath(fileDownloadLog);

                //get some file info 
                FileInfo fileInfo = new FileInfo(sourceFullPath);
                string tempSourceFileName = fileInfo.Name;
                string tempSourceDirectory = fileInfo.DirectoryName;
                string finalZipFolder = tempSourceDirectory + "\\Email_Attachment\\";

                //remove the folder (and it's files)
                Functions.RemoveDirectory(finalZipFolder, true);

                //re-create the file
                Functions.DirectoryCreate(finalZipFolder);

                //extra the files
                System.IO.Compression.ZipFile.ExtractToDirectory(sourceFullPath, finalZipFolder);

                string[] fileList = Directory.GetFiles(finalZipFolder);
                for (int counter = 0; counter < fileList.Length; counter++)
                {
                    string fileName = fileList[counter];
                    Functions.FileRemove(fileName);
                }



            }
        }
        /*************************************************************************/
        /*************************************************************************/

    
        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel)
            {
                


                if ((personnel.IHeartTrendReportAccess) || (personnel.IHeartTrendReportAllAccess))
                {
                    return true;
                }



                return false;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static NielsenMarket[] GetAvailableDownloadList(Personnel personnel)
            {
                //get list of nielsen markets that have reports available
                NielsenMarket[] nielsenMarketList = ListOfAvailableReports();

                //get list of markets that can be downloaded (not permission based)
                Market[] productMarketList = GetAvailableMarketList(nielsenMarketList);

                //based on the persmissions and the markets available, get available markets
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(productMarketList, personnel, personnel.IHeartTrendReportAllAccess);

                //now loop through each report and give access only to the ones that are available
                for (int counter = 0; counter < nielsenMarketList.Length; counter++)
                {
                    NielsenMarket report = nielsenMarketList[counter];
                    report.ValidRecord = false;

                    for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                    {

                        CMM.Market cmmMarket = filteredMarketList[marketCounter];
                        if (report.NielsenMarketID == cmmMarket.NielsenMarketID)
                        {
                            report.ValidRecord = true;
                        }
                    }
                }

                //filter out the good reports
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == true);

                //return the list
                return nielsenMarketList;
            }
            public static NielsenMarket[] ListOfAvailableReports()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                NielsenMarket[] list = null;
                int counter = 0;
                string localFunction = "CMM.IHeartTrendReports.ListOfAvailableReports()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-list-of-available-reports");
                    dt = data.GetData(true, localFunction);
                    list = new NielsenMarket[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new NielsenMarket();
                        list[counter].LoadRecord(row, localFunction);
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

                return list;
            }
            public static Market[] GetAvailableMarketList(NielsenMarket[] nielsenMarketList)
            {
                CMM.Market[] marketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

                return marketList;
            }
            /*************************************************************************/
        }

        public class PDFConvert
        {

            public static string ConvertFile(string filename = "")
            {
                filename = Globals.ClientSaveAsPath();
                filename += "36353\\";
                filename += "test\\";
                //filename += "Cume_Report_New_York.xlsx";
                //  filename += "Demo_Report_New_York.xlsx";
                //filename += "Owner_Report_New_York.xlsx";
                //filename += "Ranker_Cume_and_TSL_Report_New_York.xlsx";
                filename += "Ranker_Share_Report_New_York.xlsx";

                CMM.CMMExcel.ConvertToPDF(filename);


                return "";
            }


            /*************************************************************************/
            /*    STANDARD IHEART TRENDS REPORT TO PDF */
            /*************************************************************************/
            public static void Convert_StandardIHeartTrendsReport_ToPDF_Initialize(CMM.TallyReport tallyReport, CMM.TallyReportGroup reportGroup)
            {
                string fullFilePath = tallyReport.FullFilePath;
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, tallyReport.IHeartTrendReportMarketID);
                CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(tallyReport.IHeartTrendReportNielsenCalendarID);

                //open the file
                CMMExcel cmmExcel = CreateExcelPDFFile(fullFilePath);

                CMM.TallyDemoStandard[] demoStandardList = CMM.TallyDemoStandard.TallyDemoList();

                for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                {
                    cmmExcel.SetCurrentWorksheet(worksheetCounter);

                    string demoName = cmmExcel.CMMCurrentWorksheet.Name;
                    Console.WriteLine(demoName);

                    if ((demoName != "Error Log") && (demoName != "Station Log"))
                    {
                        CMM.TallyDemoStandard demoStandard = CMM.TallyDemoStandard.Find(demoStandardList, demoName);

                        //let's make a new file for this demo

                        FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);
                        string demoFileName = fileInfo.Name;
                        demoFileName = Functions.cmm_replace(demoFileName, fileInfo.Extension, "");

                        string tempMarketName = cmmMarket.MarketName;
                        string reportName = Functions.cmm_replace(demoFileName, tempMarketName, "");
                        string newFileName = "";
                        if (!string.IsNullOrEmpty(demoStandard.IHeartTrendsName))
                        {
                            newFileName = tempMarketName + " " + demoStandard.IHeartTrendsName + " " + reportName;
                        }
                        else
                        {
                            newFileName = tempMarketName + " " + demoName + " " + reportName;
                        }

                        demoFileName = newFileName + fileInfo.Extension;
                        demoFileName = Functions.cmm_replace(demoFileName, "  ", " ");

                        string demoFullPathName = fileInfo.Directory + "\\" + demoFileName;

                        Functions.FileRemove(demoFullPathName);
                        Functions.FileCopy(fullFilePath, demoFullPathName, false);

                        //now let's process this file
                        //Convert_RankerCumeReport_ToPDF(demoFullPathName, demoName, cmmMarket);
                        //now let's process this file
                        Convert_StandardIHeartTrendsReport_ToPDF(tallyReport, reportGroup, nielsenCalendar, demoFullPathName, demoName, cmmMarket);

                    }
                }

                Functions.FileRemove(cmmExcel.SaveFileName);
            }
            public static void Convert_StandardIHeartTrendsReport_ToPDF(CMM.TallyReport tallyReport, CMM.TallyReportGroup reportGroup, CMM.NielsenCalendar nielsenCalendar, string fullFilePath, string demoName, CMM.Market cmmMarket)
            {
                int weekNum = -1;
                bool has5Weeks = CMM.NielsenCalendar.Has5Weeks();
                int zoomPercentage = 60;
                int deleteColumn1 = -1;
                int deleteColumn2 = -1;
                int numYearlyBooks = 0;
                string excelColumnLetter = "";
                int numStations = 0;
                int removeTopRows = -1;
                int maxStationsPerPage = -1;

                string verticalBreak_01 = "";
                string verticalBreak_02 = "";
                string verticalBreak_03 = "";
                string verticalBreak_04 = "";
                int verticalBreakout_01_ColumnNumber = -1;
                int verticalBreakout_02_ColumnNumber = -1;
                int verticalBreakout_03_ColumnNumber = -1;
                int verticalBreakout_04_ColumnNumber = -1;

                CMM.NielsenMarket nielsenMarket = new NielsenMarket(tallyReport.IHeartTrendReportMarketID);

                /*********************************************************/
                //figure out what week it is
                /*********************************************************/
                #region
                weekNum = nielsenCalendar.BookWeek;
                if (weekNum == 99)
                {
                    weekNum = 0;
                }
                #endregion

                /*********************************************************/
                //open the file and check we have a sheet
                /*********************************************************/
                #region
                CMMExcel cmmExcel = GetTabSheet(fullFilePath, demoName);
                if (cmmExcel.CMMWorkbook.Worksheets.Count != 1)
                {
                    return;
                }
                #endregion

                /*********************************************************/
                //get the sheet and initialize it
                /*********************************************************/
                #region
                IWorksheet sheet = cmmExcel.CMMWorkbook.Worksheets[0];

                /*********************************************************/
                //remove top rows
                /*********************************************************/
                switch (reportGroup.TallyReportGroupID)
                {
                    case CMM.IHeartTrendReports.TALLY_RANKER_SHARE_REPORT_GROUP_ID:
                        removeTopRows = 5;
                        if (weekNum == 0)
                        {
                            zoomPercentage = 50;
                        }
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID:
                        removeTopRows = 4;
                        break;
                    case CMM.IHeartTrendReports.TALLY_DAYPART_DEMO_REPORT_GROUP_ID:
                        removeTopRows = 4;
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_DAYPART_REPORT_GROUP_ID:
                        removeTopRows = 4;
                        break;
                    case CMM.IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID:
                        removeTopRows = 4;
                        break;
                    case CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID:
                        removeTopRows = 4;
                        break;
                }
                if (removeTopRows > 0)
                {
                    sheet = DeleteTopRow(sheet, removeTopRows);
                }

                /*********************************************************/
                //set zoom
                /*********************************************************/
                sheet = Initialize(sheet, zoomPercentage);

                /*********************************************************/
                //remove first columne
                /*********************************************************/
                sheet = DeleteColumns(sheet, "0");

                /*********************************************************/
                //save changes
                /*********************************************************/
                cmmExcel.Save();
                #endregion
                
                /*********************************************************/
                //let's remove columns and set page breaks
                /*********************************************************/
                #region     
                switch (reportGroup.TallyReportGroupID)
                {
                    case CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID:
                        #region
                        //for OWNER we don't have WEEKLY
                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                                #region
                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];

                                    switch (reportGroupBook.GroupTypeID)
                                    {
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                                            if (reportGroupBook.NumBooks > 10)
                                            {
                                                numYearlyBooks = reportGroupBook.NielsenCalenderList.Length;

                                            }
                                            break;

                                        case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                                            deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                            verticalBreakout_02_ColumnNumber = deleteColumn1;

                                            break;

                                    }
                                }
                                #endregion
                                break;
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                                #region
                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];

                                    switch (reportGroupBook.GroupTypeID)
                                    {                                        
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                                            deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                            verticalBreakout_02_ColumnNumber = deleteColumn1;
                                            break;
                                    }
                                }
                                #endregion
                                break;

                        }

                        #endregion
                        break;
                    default:
                        #region        
                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                #region
                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];

                                    switch (reportGroupBook.GroupTypeID)
                                    {
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                                            if (reportGroupBook.WeeklyDataOption == CMM.TallyReportGroupBook.WEEKLY_DATA_OPTION_CURRENT_MONTH_ONLY)
                                            {
                                                deleteColumn2 = reportGroupBook.LastColumnOfBookGroup;
                                                verticalBreakout_01_ColumnNumber = deleteColumn2;
                                            }

                                            if (reportGroupBook.NumBooks > 10)
                                            {
                                                numYearlyBooks = reportGroupBook.NielsenCalenderList.Length;

                                            }
                                            break;
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                                            
                                                deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                                verticalBreakout_02_ColumnNumber = deleteColumn1 - 1;

                                            break;
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS:
                                            deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                            verticalBreakout_02_ColumnNumber = deleteColumn1 - 1;

                                            break;
                                    }
                                }
                                #endregion

                                switch (weekNum)
                                {
                                    case 1:
                                    case 2:
                                        zoomPercentage = 60;
                                        break;
                                    case 3:
                                        zoomPercentage = 55;
                                        break;
                                    case 4:
                                    case 99:
                                        zoomPercentage = 50;
                                        break;
                                }
                                break;
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                                #region
                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];

                                    switch (reportGroupBook.GroupTypeID)
                                    {
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                                            if (reportGroupBook.NumBooks > 10)
                                            {
                                                //numYearlyBooks = reportGroupBook.NielsenCalenderList.Length;
                                            }

                                            if (reportGroupBook.NumBooks == 2)
                                            {
                                                deleteColumn2 = reportGroupBook.LastColumnOfBookGroup;
                                                verticalBreakout_01_ColumnNumber = deleteColumn2;
                                            }
                                            break;
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                                            deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                            verticalBreakout_02_ColumnNumber = deleteColumn1 - 1;
                                            break;
                                    }
                                }
                                #endregion
                                break;
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                            
                                #region
                                for (int bookCounter = 0; bookCounter < reportGroup.BookDataList.Length; bookCounter++)
                                {
                                    CMM.TallyReportGroupBook reportGroupBook = reportGroup.BookDataList[bookCounter];

                                    switch (reportGroupBook.GroupTypeID)
                                    {                                        
                                        case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                                            deleteColumn1 = reportGroupBook.LastColumnOfBookGroup;
                                            verticalBreakout_02_ColumnNumber = deleteColumn1;
                                            break;
                                    }
                                }
                                #endregion
                                break;

                        }
                        break;
                        #endregion
                }

                //adjust the zoom perecent
                sheet = SetZoom(sheet, zoomPercentage);

                //now we want to remove the columns, we have to delete the highest first
                if (deleteColumn1 != -1)
                {
                    deleteColumn1--;
                    sheet = DeleteColumns(sheet, deleteColumn1.ToString());
                    cmmExcel.Save();
                }

                if (deleteColumn2 != -1)
                {
                    deleteColumn2--;
                    sheet = DeleteColumns(sheet, deleteColumn2.ToString());
                    cmmExcel.Save();
                }
                



                if (verticalBreakout_01_ColumnNumber > 0)
                {
                    excelColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(verticalBreakout_01_ColumnNumber); //End of Recently Weekly
                    if (!string.IsNullOrEmpty(excelColumnLetter))
                    {
                        verticalBreak_01 = excelColumnLetter + "1";
                        sheet = SetVerticalBreaks(sheet, verticalBreak_01);
                    }
                }

                if (verticalBreakout_02_ColumnNumber > 0)
                {
                    excelColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(verticalBreakout_02_ColumnNumber);  //End of YoY
                    if (!string.IsNullOrEmpty(excelColumnLetter))
                    {
                        verticalBreak_02 = excelColumnLetter + "1";
                        sheet = SetVerticalBreaks(sheet, verticalBreak_02);
                    }
                }

                if (verticalBreakout_02_ColumnNumber > 0)
                {
                    verticalBreakout_03_ColumnNumber = verticalBreakout_02_ColumnNumber + numYearlyBooks;
                    excelColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(verticalBreakout_03_ColumnNumber);  //Mid of Yearly
                    if (!string.IsNullOrEmpty(excelColumnLetter))
                    {
                        verticalBreak_03 = excelColumnLetter + "1";
                        sheet = SetVerticalBreaks(sheet, verticalBreak_03);
                    }

                    verticalBreakout_04_ColumnNumber = verticalBreakout_03_ColumnNumber + numYearlyBooks; //this will allow for Holiday
                    excelColumnLetter = CMM.CMMExcel.ColumnIndexToColumnLetter(verticalBreakout_04_ColumnNumber);  //End
                    if (!string.IsNullOrEmpty(excelColumnLetter))
                    {
                        verticalBreak_04 = excelColumnLetter + "1";
                        sheet = SetVerticalBreaks(sheet, verticalBreak_04);
                    }
                }


                cmmExcel.Save();
                #endregion

                /*********************************************************/
                //setup the margines
                /*********************************************************/
                #region
                sheet.PageSetup.TopMargin = 72;  //54 = .75 72 =  1.00                                        
                sheet.PageSetup.HeaderMargin = 36;

                sheet.PageSetup.RightMargin = 18;
                sheet.PageSetup.LeftMargin = 18;

                sheet.PageSetup.FooterMargin = 18;
                sheet.PageSetup.BottomMargin = 18;
                #endregion

                /*********************************************************/
                //setup the rest of the page breaks
                /*********************************************************/
                #region
                switch (reportGroup.TallyReportGroupID)
                {
                    case CMM.IHeartTrendReports.TALLY_RANKER_SHARE_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "Ranker Share - " + demoName, "MS 6a-Mid | AQH Share");

                        sheet.PageSetup.PrintTitleColumns = "$A:$C";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        maxStationsPerPage = -1;
                        #endregion
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_PERSONS_TSL_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "CUME Persons TSL - " + demoName, "MS 6a-Mid");

                        sheet.PageSetup.PrintTitleColumns = "$A:$A";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                switch (weekNum)
                                {
                                    case 1:
                                    case 2:
                                        maxStationsPerPage = 5;
                                        break;
                                    case 3:
                                        maxStationsPerPage = 5;
                                        break;
                                    case 4:
                                    case 99:
                                        maxStationsPerPage = 5;
                                        break;
                                }
                                break;
                            default:
                                maxStationsPerPage = 8;
                                break;

                        }
                        #endregion
                        break;
                    case CMM.IHeartTrendReports.TALLY_DAYPART_DEMO_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "Daypart Demo Report - " + demoName, "AQH Share");

                        sheet.PageSetup.PrintTitleColumns = "$A:$A";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                maxStationsPerPage = 6;
                                break;
                            default:
                                maxStationsPerPage = 7;
                                break;

                        }

                        #endregion
                        break;
                    case CMM.IHeartTrendReports.TALLY_CUME_DAYPART_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "CUME Daypart Report - " + demoName, "Avg Weekly Cume");

                        sheet.PageSetup.PrintTitleColumns = "$A:$A";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                switch (weekNum)
                                {
                                    case 1:
                                    case 2:
                                        maxStationsPerPage = 6;
                                        break;
                                    case 3:
                                        maxStationsPerPage = 7;
                                        break;
                                    case 4:
                                    case 99:
                                        maxStationsPerPage = 7;
                                        break;
                                }
                                break;
                            default:
                                maxStationsPerPage = 7;
                                break;

                        }

                        #endregion
                        break;
                    case CMM.IHeartTrendReports.TALLY_NEWS_TALK_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "News-Talk Report - " + demoName, "AQH Share");

                        sheet.PageSetup.PrintTitleColumns = "$A:$A";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                switch (weekNum)
                                {
                                    case 1:
                                    case 2:
                                        maxStationsPerPage = 5;
                                        break;
                                    case 3:
                                        maxStationsPerPage = 6;
                                        break;
                                    case 4:
                                    case 99:
                                        maxStationsPerPage = 6;
                                        break;
                                }
                                break;
                            default:
                                maxStationsPerPage = 6;
                                break;

                        }
                        #endregion
                        break;
                    case CMM.IHeartTrendReports.TALLY_OWNER_REPORT_GROUP_ID:
                        #region
                        sheet = WriteOutHeaders(sheet, cmmMarket.MarketName, "Owner Report MS 6a-Mid", demoName);

                        sheet.PageSetup.PrintTitleColumns = "$A:$A";
                        sheet.PageSetup.PrintTitleRows = "$1:$4";

                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                                maxStationsPerPage = 7;
                                break;
                            default:
                                maxStationsPerPage = 8;
                                break;

                        }
                        #endregion
                        break;
                }


                //if we want to make sure there is only X amount of Stations on a page (so the data doesnt get cuttoff)
                if (maxStationsPerPage > 0)
                {

                    for (int rowIndex = 3; rowIndex < sheet.RowCount; rowIndex++)
                    {
                        string rowData = CMM.CMMExcel.GetCellDataFromSheet(sheet, rowIndex, 0);

                        if (string.IsNullOrEmpty(rowData))
                        {
                            numStations++;
                            if (numStations == maxStationsPerPage)
                            {
                                sheet.HPageBreaks.Add(sheet.Range[rowIndex + 1, 3]);
                                numStations = 0;
                            }
                        }
                    }
                }

                sheet.PageSetup.CenterHorizontally = true;
                #endregion

                /*********************************************************/
                //Save the File
                /*********************************************************/
                cmmExcel.Save();

                /*********************************************************/
                //Convert to PDF
                /*********************************************************/
                CMM.CMMExcel.ConvertToPDF(fullFilePath);

                /*********************************************************/
                //Remove File
                /*********************************************************/
                CMM.Functions.FileRemove(fullFilePath);
            }

            /*************************************************************************/
            public static void Convert_FormatRollupReport(string fullFilePath)
            {
                if (string.IsNullOrEmpty(fullFilePath))
                {
                    fullFilePath = Globals.ClientSaveAsPath();
                    fullFilePath += "36353\\";
                    fullFilePath += "pdf_test_2\\";
                    fullFilePath += "Owner_Report_New_York.xlsx";
                }

                /******************************************************/
                /* Get reference to the file
                /******************************************************/
                CMMExcel cmmExcel = CreateExcelPDFFile(fullFilePath);

                /******************************************************/
                /* Getthe market
                /******************************************************/
                for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                {
                    cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[worksheetCounter];

                    string demoName = cmmExcel.CMMCurrentWorksheet.Name;
                    Console.WriteLine(demoName);

                    if (demoName != "Error Log")
                    {
                        //let's make a new file for this demo


                        //for CumeReport make a copy and use that as the copy
                        FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);
                        string demoFileName = fileInfo.Name;
                        demoFileName = Functions.cmm_replace(demoFileName, fileInfo.Extension, "");
                        demoFileName += "_" + demoName + fileInfo.Extension;

                        string demoFullPathName = fileInfo.Directory + "\\" + demoFileName;

                        Functions.FileRemove(demoFullPathName);
                        Functions.FileCopy(fullFilePath, demoFullPathName, false);

                        //now let's process this file
                        Convert_FormatRollupReport_ToPDF(demoFullPathName, demoName);
                    }
                }


                 Functions.FileRemove(cmmExcel.SaveFileName);


            }
            public static void Convert_FormatRollupReport_ToPDF(string fullFilePath, string demoName)
            {

                //open the file
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);
                cmmExcel.SaveFileName = fullFilePath;
                //remove sheets until we get the one that we want
                bool sheetRemoved = false;
                bool firstTime = true;

                while ((sheetRemoved) || (firstTime))
                {
                    firstTime = false;
                    sheetRemoved = false;

                    for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                    {
                        cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[worksheetCounter];
                        string tabName = cmmExcel.CMMCurrentWorksheet.Name;

                        if (tabName != demoName)
                        {
                            cmmExcel.CMMCurrentWorksheet.Delete();
                            sheetRemoved = true;
                            break;
                        }

                    }
                }

                if (cmmExcel.CMMWorkbook.Worksheets.Count != 1)
                {
                    return;
                }

                IWorksheet sheet = cmmExcel.CMMWorkbook.Worksheets[0];

                //iniitalize the sheet and the Zoom Percent
                sheet = Initialize(sheet, 65);

                //let's remove the top rows
                sheet = DeleteTopRow(sheet, 6);

                cmmExcel.Save();

                //let's figure out which week it is
                #region
                //$AV - Col 47 is blank - then Week 1
                //$AX - Col 49 is blank - then Week 2
                //$AZ - Col 51 is blank - Then Week 3
                //otherwise full book 
                int weekNum = -1;

                string weekCheckData = CMM.CMMExcel.GetCellDataFromSheet(sheet, 2, 39);

                weekCheckData = CMM.CMMExcel.GetCellDataFromSheet(sheet, 2, 40);

                if (string.IsNullOrEmpty(weekCheckData))
                {
                    weekNum = 1;
                }

                if (weekNum == -1)
                {
                    weekCheckData = CMM.CMMExcel.GetCellDataFromSheet(sheet, 2, 42);
                    if (string.IsNullOrEmpty(weekCheckData))
                    {
                        weekNum = 2;
                    }
                }
                if (weekNum == -1)
                {
                    weekCheckData = CMM.CMMExcel.GetCellDataFromSheet(sheet, 2, 44);
                    if (string.IsNullOrEmpty(weekCheckData))
                    {
                        weekNum = 3;
                    }
                }
                if (weekNum == -1)
                {
                    weekNum = 0; //fullwek
                }
                #endregion

                //let's remove columns
                switch (weekNum)
                {
                    case 1:
                        sheet = DeleteColumns(sheet, "25, 13, 0");
                        cmmExcel.Save();
                        sheet = SetVerticalBreaks(sheet, "M1, X1, AE1, AL1");
                        break;
                    case 2:
                        sheet = DeleteColumns(sheet, "27, 15, 0");
                        sheet = SetVerticalBreaks(sheet, "J1, V1, AJ1, AX1");
                        break;
                    case 3:
                        sheet = DeleteColumns(sheet, "29, 17, 0");
                        sheet = SetVerticalBreaks(sheet, "L1, X1, AL1, AZ1");
                        break;
                    default:
                        sheet = SetVerticalBreaks(sheet, "O1, AB1, AP1, BD1");
                        sheet = DeleteColumns(sheet, "31, 19, 0");
                        break;
                }


                //setup the page break

                //SET HEADERRS
                sheet = WriteOutHeaders(sheet, demoName, "Format Rollup", "MS 6a-Mid");


                //columns ro repeat
                sheet.PageSetup.PrintTitleColumns = "$A:$D";

                //row to report
                sheet.PageSetup.PrintTitleRows = "$1:$3";


                sheet.PageSetup.TopMargin = 72;  //54 = .75 72 =  1.00                                        
                sheet.PageSetup.HeaderMargin = 36;

                sheet.PageSetup.RightMargin = 18;
                sheet.PageSetup.LeftMargin = 18;

                sheet.PageSetup.FooterMargin = 18;
                sheet.PageSetup.BottomMargin = 18;


                //5 stations per page break
                int numStations = 0;
                for (int rowIndex = 3; rowIndex < sheet.RowCount; rowIndex++)
                {
                    string rowData = CMM.CMMExcel.GetCellDataFromSheet(sheet, rowIndex, 0);

                    if (string.IsNullOrEmpty(rowData))
                    {
                        numStations++;
                        if (numStations == 5)
                        {
                            sheet.HPageBreaks.Add(sheet.Range[rowIndex + 1, 3]);
                            numStations = 0;
                        }
                    }
                }




                cmmExcel.Save();



                CMM.CMMExcel.ConvertToPDF(fullFilePath);

                //remove the Excel File
                    CMM.Functions.FileRemove(fullFilePath);
            }
            /*************************************************************************/


            public static CMM.CMMExcel CreateExcelPDFFile(string fullFilePath)
            {
                /*********************************************/
                //get the file info for this file
                /*********************************************/
                FileInfo fileInfo = new FileInfo(fullFilePath);

                /*********************************************/
                //get the file name
                /*********************************************/
                string fileName = fileInfo.Name;

                /*********************************************/
                //build the copy path
                /*********************************************/
                string copyFullPath = fileInfo.DirectoryName;

                copyFullPath += "\\PDF\\";
                Functions.DirectoryCreate(copyFullPath);

                copyFullPath += fileName;

                /*********************************************/
                //remove file if it already exists
                /*********************************************/
                Functions.FileRemove(copyFullPath);

                /*********************************************/
                //copy the file
                /*********************************************/
                Functions.FileCopy(fullFilePath, copyFullPath, false);


                /*********************************************/
                //open the file and get reference
                /*********************************************/
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: copyFullPath);
                cmmExcel.SaveFileName = copyFullPath;

                /*********************************************/
                //return the record
                /*********************************************/
                return cmmExcel;

            }
            public static CMM.CMMExcel GetTabSheet(string fullFilePath, string findTabName)
            {
                //open the file
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);
                cmmExcel.SaveFileName = fullFilePath;


                bool sheetRemoved = false;
                bool firstTime = true;

                while ((sheetRemoved) || (firstTime))
                {
                    firstTime = false;
                    sheetRemoved = false;

                    for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                    {
                        cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[worksheetCounter];
                        string tabName = cmmExcel.CMMCurrentWorksheet.Name;

                        if (tabName != findTabName)
                        {
                            cmmExcel.CMMCurrentWorksheet.Delete();
                            sheetRemoved = true;
                            break;
                        }

                    }
                }
                return cmmExcel;
            }
            public static IWorksheet Initialize(IWorksheet sheet, int zoomScale)
            {
                // Set bestFitColumns/bestFitRows as true.
                sheet.PageSetup.Orientation = PageOrientation.Landscape;

                //let's unfreeze panes
                sheet.UnfreezePanes();

                sheet.PageSetup.IsPercentScale = true;
                sheet.PageSetup.Zoom = zoomScale;

                return sheet;


            }

            public static IWorksheet SetZoom(IWorksheet sheet, int zoomScale)
            {
                sheet.PageSetup.IsPercentScale = true;
                sheet.PageSetup.Zoom = zoomScale;

                return sheet;
            }

            public static IWorksheet DeleteColumns(IWorksheet sheet, string columnNumbers)
            {
                string[] columnArray = Functions.Split(columnNumbers);

                for (int counter = 0; counter < columnArray.Length; counter++)
                {
                    int columnIndex = Functions.cmm_cint(columnArray[counter]);
                    sheet.Columns[columnIndex].Delete();

                }

                return sheet;


            }
            public static IWorksheet WriteOutHeaders(IWorksheet sheet, string leftHeader, string centerHeader, string rightHeader)
            {
                //Header
                string fontSize = "24";
                string writeFontSize = "&" + fontSize;

                string fontBold = "&B";

                string fontType = "\"Century Gothic\"";
                string writeFontType = "&" + fontType;

                string fontColor = "FF0000";
                string writeFontColor = "&K" + fontColor;

                sheet.PageSetup.LeftHeader = writeFontType + fontBold + writeFontSize + writeFontColor + leftHeader;
                sheet.PageSetup.CenterHeader = writeFontType + fontBold + writeFontSize + writeFontColor + centerHeader;
                sheet.PageSetup.RightHeader = writeFontType + fontBold + writeFontSize + writeFontColor + rightHeader;


                sheet.PageSetup.CenterFooter = "&P of &N";

                return sheet;
            }

            public static IWorksheet DeleteTopRow(IWorksheet sheet, int numRows)
            {
                //let's remove rows
                for (int rowCounter = 1; rowCounter <= numRows; rowCounter++)
                {
                    //because we are deleing, row [1] will be come row [0]
                    sheet.Rows[0].Delete();
                }

                return sheet;
            }

            public static IWorksheet SetVerticalBreaks(IWorksheet sheet, string breakList)
            {
                string[] breakArray = Functions.Split(breakList);

                sheet.FixedPageBreaks = true;

                for (int counter = 0; counter < breakArray.Length; counter++)
                {
                    string breakValue = Functions.cmm_cstr(breakArray[counter]);

                    sheet.VPageBreaks.Add(sheet.Range[breakValue]);
                }


                return sheet;
            }
        }

        public class ReleaseTime
        {
            //this is a simple class that will store the release times available
            public string iHeartTrendReportSendTime = "";
            public int GroupNumber = 0;
            public ReleaseTime()
            {

            }
            public void LoadRecord(DataRow row)
            {
                string localFunction = "ReleaseTime.LoadRecord()";

                try
                {
                    this.iHeartTrendReportSendTime = DatabaseConnect.DataRowField(row, "iHeartTrendReportSendTime");
                    this.GroupNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GroupNumber"));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static ReleaseTime[] GetAvailableReleseTimes(bool demoTesting)
            {
                //this gets all the available stations that have a report
                string localFunction = "IHeartTrends.ReleaseTime.GetAvailableReleseTimes";

                ReleaseTime[] releaseTimeList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "IHeartTrendReport_Process";
                    if (demoTesting)
                    {
                        data.AddParam("@Type", "iheart-trend-report-list-to-send-by-time-demo");
                    }
                    else
                    {
                        data.AddParam("@Type", "iheart-trend-report-list-to-send-by-time");
                    }
                    dt = data.GetData(true, localFunction);
                    releaseTimeList = new ReleaseTime[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        releaseTimeList[counter] = new ReleaseTime();
                        releaseTimeList[counter].LoadRecord(row);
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
                return releaseTimeList;
            }
            public static ReleaseTime[] GetAvailableReleseTimesPDF(bool demoTesting)
            {
                //this gets all the available stations that have a report
                string localFunction = "IHeartTrends.ReleaseTime.GetAvailableReleseTimesPDF";

                ReleaseTime[] releaseTimeList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "IHeartTrendReport_Process";
                    if (demoTesting)
                    {
                        data.AddParam("@Type", "iheart-trend-report-list-to-send-by-time-demo");
                    }
                    else
                    {
                        data.AddParam("@Type", "iheart-trend-report-list-to-send-by-time-pdf");
                    }
                    dt = data.GetData(true, localFunction);
                    releaseTimeList = new ReleaseTime[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        releaseTimeList[counter] = new ReleaseTime();
                        releaseTimeList[counter].LoadRecord(row);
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
                return releaseTimeList;
            }

        }

        public class Validate
        {
            //this will be a class to verify that a report can run
            public static CMM.TallyDayPartStandard[] ListOfReportDayParts()
            {
                //get the Report Template ID
                int tallyReportID = Functions.cmm_cint(GlobalSettings.GetValue(324));

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                TallyDayPartStandard[] theList = null;
                int counter = 0;
                string localFunction = "IHeartTrendReports.Validate.ListOfReportDayParts()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-list-of-valid-dayparts");
                    data.AddParam("@TallyReportID", tallyReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new TallyDayPartStandard[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new TallyDayPartStandard();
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
            public static CMM.TallyDayPartStandard[] ListOfMarketCalendarDayParts(int nielsenMarketID, int nielsenCalendarID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                TallyDayPartStandard[] theList = null;
                int counter = 0;
                string localFunction = "IHeartTrendReports.Validate.ListOfReportDayParts()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-market-calendar-dayparts");
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
                    dt = data.GetData(true, localFunction);
                    theList = new TallyDayPartStandard[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new TallyDayPartStandard();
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

            public static CMM.TallyDemoStandard[] ListOfReportDemos()
            {
                //get the Report Template ID
                int tallyReportID = Functions.cmm_cint(GlobalSettings.GetValue(324));

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                TallyDemoStandard[] theList = null;
                int counter = 0;
                string localFunction = "IHeartTrendReports.Validate.ListOfReportDemos()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-list-of-valid-demos");
                    data.AddParam("@TallyReportID", tallyReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new TallyDemoStandard[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new TallyDemoStandard();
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
            public static CMM.TallyDemoStandard[] ListOfMarketCalendarDemos(int nielsenMarketID, int nielsenCalendarID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                TallyDemoStandard[] theList = null;
                int counter = 0;
                string localFunction = "IHeartTrendReports.Validate.ListOfMarketCalendarDemos()";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-market-calendar-demos");
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
                    dt = data.GetData(true, localFunction);
                    theList = new TallyDemoStandard[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new TallyDemoStandard();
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




            public static string ValidateCheckDataExists(int nielsenMarketID, int nielsenCalendarID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "IheartTrendReports.Validate.ValidateCheckDataExists()";
                int numRecords = 0;
                string processingMessage = "";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-data-exists");
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    dt = data.GetData(true, localFunction);
                    foreach (DataRow row in dt.Rows)
                    {
                        numRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    processingMessage = ex.Message;

                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }


                //make sure there is at least 1000 records
                if (numRecords > 1000)
                {
                    return processingMessage;
                }
                else
                {
                    processingMessage = "Validation Error: 01 | There are " + numRecords + " record(s) in the data";
                    return processingMessage;
                }
            }
            public static string ValidateNoDuplicateData(int nielsenMarketID, int nielsenCalendarID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "IheartTrendReports.Validate.ValidateNoDuplicateData()";
                int numRecords = 0;
                string processingMessage = "";

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-validate-duplicate-records");
                    data.AddParam("@NielsenMarketID", nielsenMarketID);
                    data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                    dt = data.GetData(true, localFunction);
                    numRecords = dt.Rows.Count;
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    processingMessage = ex.Message;
                    return processingMessage;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }


                //if we have more than 1 duplicate record, then it's bad
                if (numRecords > 0)
                {
                    processingMessage = "Validation Error: 02 |There are " + numRecords + " duplicate record(s)";
                    return processingMessage;
                }
                else
                {
                    return processingMessage;
                }
            }
            public static string ValidateDayparts(int nielsenMarketID, int nielsenCalendarID)
            {
                string processingMessage = "";

                //this get's a list of the day parts that are needed in the reports
                CMM.TallyDayPartStandard[] reportDaypartList = ListOfReportDayParts();

                //this will get a list of dayparts that are in the data for the Market/Calendar
                CMM.TallyDayPartStandard[] marketCalendarDayPartList = ListOfMarketCalendarDayParts(nielsenMarketID, nielsenCalendarID);

                //loop through and mark all the valid dayparts
                for (int counter = 0; counter < reportDaypartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard reportDayPart = reportDaypartList[counter];
                    reportDayPart.ValidRecord = false;

                    for (int dataDayPartCounter = 0; dataDayPartCounter < marketCalendarDayPartList.Length; dataDayPartCounter++)
                    {
                        CMM.TallyDayPartStandard dataDayPart = marketCalendarDayPartList[dataDayPartCounter];
                        if (reportDayPart.TallyDayPartStandardID == dataDayPart.TallyDayPartStandardID)
                        {
                            reportDayPart.ValidRecord = true;
                        }
                    }
                }

                //get rid of the valid day parts
                reportDaypartList = Array.FindAll(reportDaypartList, x => x.ValidRecord==false);

                //if we have none left then we are good
                if (reportDaypartList.Length == 0)
                {
                    return processingMessage;
                }

                //loop through again and show a list of the dayparts that aren't in the data
                for (int counter = 0; counter < reportDaypartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard dayPart = reportDaypartList[counter];

                    processingMessage += dayPart.DayPartStandardName + " (" + dayPart.TallyDayPartStandardID + ")<br>";
                }

                return processingMessage;

            }
            public static string ValidateDemos(int nielsenMarketID, int nielsenCalendarID)
            {
                string processingMessage = "";

                CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(nielsenCalendarID);

                //this get's a list of the day parts that are needed in the reports
                CMM.TallyDemoStandard[] reportDemoList = ListOfReportDemos();

                //this will get a list of dayparts that are in the data for the Market/Calendar
                CMM.TallyDemoStandard[] marketCalendarDemoList = ListOfMarketCalendarDemos(nielsenMarketID, nielsenCalendarID);

                //loop through and mark all the valid dayparts
                for (int counter = 0; counter < reportDemoList.Length; counter++)
                {
                    CMM.TallyDemoStandard reportDemo = reportDemoList[counter];
                    reportDemo.ValidRecord = false;

                    for (int dataDemoCounter = 0; dataDemoCounter < marketCalendarDemoList.Length; dataDemoCounter++)
                    {
                        CMM.TallyDemoStandard dataDemo = marketCalendarDemoList[dataDemoCounter];
                        if (reportDemo.TallyDemoStandardID == dataDemo.TallyDemoStandardID)
                        {
                            reportDemo.ValidRecord = true;
                        }

                        if (reportDemo.HasHispanic)
                        {
                            if (!nielsenMarket.HasHispanicInTally)
                            {
                                reportDemo.ValidRecord = true;
                            }
                        }
                    }
                }

                //get rid of the valid day parts
                reportDemoList = Array.FindAll(reportDemoList, x => x.ValidRecord == false);

                //if we have none left then we are good
                if (reportDemoList.Length == 0)
                {
                    return processingMessage;
                }

                //loop through again and show a list of the dayparts that aren't in the data
                for (int counter = 0; counter < reportDemoList.Length; counter++)
                {
                    CMM.TallyDemoStandard demo = reportDemoList[counter];

                    if (nielsenCalendar.BookWeek != 99)
                    {
                        if (!demo.HasWeeklyData)
                        {
                            processingMessage += demo.DemoStandardName + " (" + demo.TallyDemoStandardID + ")<br>";
                        }
                    }
                }

                if (!string.IsNullOrEmpty(processingMessage))
                {
                    processingMessage = "Validation Error: 04<br>" + processingMessage;
                }

                return processingMessage;

            }
            public static bool ValidateReportBeforeProcessing(CMM.NielsenMarket nielsenMarket, bool isFullBook)
            {
                CMM.NielsenCalendar nielsenCalendar = null;

                //we only need to validate if it's PPM, for weeklies etc.
                if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                {
                    return true;
                }

                //get the current calendar
                if (isFullBook)
                {
                    nielsenCalendar = CMM.NielsenCalendar.GetLastFullBookNielsenCalendar();
                }
                else
                {
                    nielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();
                }

                bool validRecord = true;
                string processingMessage = "";

                //let's make sure we have data
                #region
                processingMessage = ValidateCheckDataExists(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);
                if (!string.IsNullOrEmpty(processingMessage))
                {
                    //send email
                    SendEmail(nielsenMarket.NielsenMarketID, nielsenCalendar, processingMessage);
                    validRecord = false;
                    return validRecord;
                }
                #endregion

                //make sure we have no duplicates
                #region
                processingMessage = ValidateNoDuplicateData(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);
                if (!string.IsNullOrEmpty(processingMessage))
                {
                    //send email
                   // SendEmail(nielsenMarket.NielsenMarketID, nielsenCalendar, processingMessage);
                    validRecord = false;
                    return validRecord;
                }
                #endregion

                //make sure we have dayparts
                #region
                //dionx
                processingMessage = ValidateDayparts(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);
                if (!string.IsNullOrEmpty(processingMessage))
                {
                    //send email
                   // SendEmail(nielsenMarketID, nielsenCalendar, processingMessage);
                   // validRecord = false;
                //    return validRecord;
                }
                #endregion

                //make sure we have valid demos
                #region
                processingMessage = ValidateDemos(nielsenMarket.NielsenMarketID, nielsenCalendar.NielsenCalendarID);
                if (!string.IsNullOrEmpty(processingMessage))
                {
                    //send email
                    //SendEmail(nielsenMarket.NielsenMarketID, nielsenCalendar, processingMessage);
                    validRecord = false;
                    return validRecord;
                }
                #endregion

                return true;
            }

            public static void SendEmail(int nielsenMarketID, CMM.NielsenCalendar nielsenCalendar, string validationMessage)
            {
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

                string writeCalender = nielsenCalendar.WriteCalendarDate();

                //build the new email
                Email email = new Email(Email.CONNECT, 344);

                //and who to send it to
                Personnel personnel = new Personnel(36353);
                email.To = personnel.Email;

                //make updates to subject and message
                email.Subject = Functions.cmm_replace(email.Subject, "[MARKET]", nielsenMarket.NielsenMarketName);
                email.Message = Functions.cmm_replace(email.Message, "[MARKET]", nielsenMarket.NielsenMarketName);
                email.Message = Functions.cmm_replace(email.Message, "[CALENDAR_ID]", nielsenCalendar.NielsenCalendarID);
                email.Message = Functions.cmm_replace(email.Message, "[CALENDAR_INFO]", writeCalender);
                email.Message = Functions.cmm_replace(email.Message, "[VALIDATION_MESSAGE]", validationMessage);               
                email.Send();
            }

        }
    }
}
