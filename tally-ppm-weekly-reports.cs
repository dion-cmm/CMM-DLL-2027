using Amazon.S3.Model.Internal.MarshallTransformations;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

using GrapeCity.Documents.DX;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace CMM
{
    public class TallyPPMWeeklyReports
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 215;
        /*************************************************************************/

        public string StationCalls = ""; 
        public int TallyReportWeeklyDataID = 0;
        public int InternalNielsenStationID = 0;
        public int NielsenMarketID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int TallyDayPartStandardID = 0;
        public int TallyDemoStandardID = 0;
        public int NielsenCalendarID = 0;
        public double EstimateValue = 0;
        public bool FullBook = false;
        public bool ValidRecord = false; //no in db
        public int BookWeek = 0;

        public void LoadRecord(DataRow row)
        {
            try
            {
                this.TallyReportWeeklyDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportWeeklyDataID"));

                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls");
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID"));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID"));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.EstimateValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "EstimateValue"));
                this.FullBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FullBook"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static TallyPPMWeeklyReports[] Initialize(TallyPPMWeeklyReports[] theList)
        {
            for (int counter = 0; counter < theList.Length; counter++)
            {
                theList[counter] = new TallyPPMWeeklyReports();
            }

            return theList;
        }
        public static TallyPPMWeeklyReports[] DION_DELETE_GetData(int bookYear, int bookMonth, int bookWeek, int nielsenMarketID, int tallyEstimateDefinitionID, int tallyDayPartStandardID, int tallyDemoStandardID)
        {
            //this is used for getting weekly data for iHeartTrend Reports
            string localFunction = "CMM.TallyReport.TallyPPMWeeklyReports.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyPPMWeeklyReports[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "TallyReportWeeklyData_Process";
                data.AddParam("@Type", "tally-report-weekly-book-data");
                data.AddParam("@BookYear", bookYear);
                data.AddParam("@BookMonth", bookMonth);
                data.AddParam("@BookWeek", bookWeek);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@TallyEstimateDefinitionID", tallyEstimateDefinitionID);
                data.AddParam("@TallyDayPartStandardID", tallyDayPartStandardID);
                data.AddParam("@TallyDemoStandardID", tallyDemoStandardID);
                dt = data.GetData(true, localFunction);
                theList = new TallyPPMWeeklyReports[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new TallyPPMWeeklyReports();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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
        public static TallyPPMWeeklyReports[] DION_DELETE_GetAPIData(int bookYear, int bookMonth, int bookWeek, int nielsenMarketID)
        {
            //this will load all the Reports
            string localFunction = "TallyPPMWeeklyReports.GetAPIData";

            TallyPPMWeeklyReports[] reportList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TallyReportWeeklyData_Process";
                data.AddParam("@Type", "tally-report-weekly-api-data");
                data.AddParam("@BookYear", bookYear);
                data.AddParam("@BookMonth", bookMonth);
                data.AddParam("@BookWeek", bookWeek);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                reportList = new TallyPPMWeeklyReports[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    reportList[counter] = new TallyPPMWeeklyReports();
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
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                if (this.EstimateValue == Double.NaN)
                {
                    this.EstimateValue = -1;
                }
                
                //let's add to the TallyBookData as well
                //7.8.25
                CMM.TallyBookData tallyBookData = new TallyBookData();
                tallyBookData.InternalNielsenStationID = this.InternalNielsenStationID;
                tallyBookData.NielsenMarketID = this.NielsenMarketID;
                tallyBookData.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
                tallyBookData.TallyDayPartStandardID = this.TallyDayPartStandardID;
                tallyBookData.TallyDemoStandardID = this.TallyDemoStandardID;
                tallyBookData.NielsenCalendarID = this.NielsenCalendarID;
                tallyBookData.EstimateValue = this.EstimateValue;
                tallyBookData.FromFullBook = this.FullBook;
                tallyBookData.BookWeek = this.BookWeek;
                tallyBookData.Add();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }

        public void DION_DELETE_RemoveGroupData()
        {
            DatabaseConnect data = new DatabaseConnect();

            //get the calendar so we know what week it is
            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(this.NielsenCalendarID);

            try
            {
                data.StoredProcedure = "TallyReportWeeklyData_Process";
                data.AddParam("@Type", "tally-report-weekly-data-remove-group");
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@BookWeek", nielsenCalendar.BookWeek);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }

        public static void DION_DELETE_DATA_RemoveOldData()
        {
            //called via the clean up process
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TallyReportWeeklyData_Process";
                data.AddParam("@Type", "tally-report-weekly-remove-old-data");
               
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }
        public static void CleanUpFolder()
        {
            //****************************************************************************
            //int We'll check for 10 days
            //****************************************************************************
            int numHours = 240; //10 days

            //****************************************************************************
            //get the location of where the files exists
            //****************************************************************************
            string folderLocation = CMM.NielsenBot.NielsenFileUploadPathNewVersion();

            //****************************************************************************
            //get the location of where to put the files after successfully processing
            //make sure the folder exists
            //****************************************************************************
            string processedLocation = folderLocation + "processed\\";
            Functions.DirectoryCreate(processedLocation);
            Functions.CleanFilesFromFolderIncludingSubDirectories(processedLocation, numHours);

            //****************************************************************************
            //get the bad files location
            //****************************************************************************
            string badFileLocation = folderLocation + "bad_file\\";
            Functions.DirectoryCreate(badFileLocation);
            Functions.CleanFilesFromFolderIncludingSubDirectories(badFileLocation, numHours);


        }
        public static bool ProcessWeeklyBotFiles(bool overRide = false)
        {
            //setup the application 
            #region
            CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(TallyPPMWeeklyReports.CriticalMassMediaApplicationID);
            cmmProcessingApp.UpdateLastAccessed();
            cmmProcessingApp.TagStartingProcess();

            //if we don't allow processing then abort
            if (!overRide)
            {
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return false;
                }
            }
            #endregion

            //****************************************************************************
            //this function will look for any logs in the PPM/MediaMonitor folder
            //and process through the demos
            //****************************************************************************
            string processingMessage = "";
            bool newFilesProcessed = false;
           

            CMM.TallyDemoStandard[] standardDemoList = CMM.TallyDemoStandard.TallyDemoList();
            CMM.TallyEstimateDefinition[] estimateDefintionList = CMM.TallyEstimateDefinition.List();
            CMM.TallyDayPartStandard[] standarDaypartList = CMM.TallyDayPartStandard.List();
            standarDaypartList = Array.FindAll(standarDaypartList, x => x.MediaMonitor == false); ///7.15.25

            //****************************************************************************
            //get the location of where the files exists
            //****************************************************************************
            string folderLocation = CMM.NielsenBot.NielsenFileUploadPathNewVersion();

            //****************************************************************************
            //get the location of where to put the files after successfully processing
            //make sure the folder exists
            //****************************************************************************
            string processedLocation = folderLocation + "processed\\";
            Functions.DirectoryCreate(processedLocation);

            //****************************************************************************
            //get the location of where to put the files after successfully processing
            //make sure the folder exists
            //****************************************************************************
            string badFileLocation = folderLocation + "bad_file\\";
            Functions.DirectoryCreate(badFileLocation);

            //****************************************************************************
            //get the release date for New York Market
            //****************************************************************************
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(3);
            string releaseDate = Functions.cmm_date(nielsenMarket.iHeartTrendReportSendTime);

            //****************************************************************************
            //get the current calendar, to make sure that's the data we want
            //****************************************************************************
            CMM.NielsenCalendar currentCalendar = new CMM.NielsenCalendar(releaseDate);

            //****************************************************************************
            //get list of markets by group
            //****************************************************************************
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnlyByRelaseDate();
            CMM.Market[] cmmMarketList = CMM.Market.List();


            bool doItAgain = true;

            //****************************************************************************
            //get list of all files in the folder with the proper extiension
            //****************************************************************************
            string[] fileEntries = Directory.GetFiles(folderLocation, "*.xlsx");

            if (fileEntries.Length ==0)
            {
                doItAgain = false;
            }
            while (doItAgain)
            {
                //****************************************************************************
                //reset the Files Processed Tracker
                //****************************************************************************
                newFilesProcessed = false;

                //****************************************************************************
                //try and do them in order first
                //****************************************************************************
                for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                {
                    //load a fresh record
                    NielsenMarket processMarket = new NielsenMarket(nielsenMarketList[marketCounter].NielsenMarketID);

                    //****************************************************************************
                    //loop through each file, one at a time and process the file
                    //****************************************************************************
                    foreach (string fileName in fileEntries)
                    {
                        /**************************************************/
                        /* see if the market file */
                        /**************************************************/
                        #region
                        bool marketFound = Functions.cmm_stringExists(fileName, processMarket.NielsenMarketName);

                        //if not found, then let's try using CMM Name
                        if (!marketFound)
                        {
                            CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, processMarket.NielsenMarketID);
                            marketFound = Functions.cmm_stringExists(fileName, cmmMarket.MarketName);

                            if (!marketFound)
                            {
                                CMM.MediabaseMarket mediabaseMarket = new MediabaseMarket(cmmMarket.MediabaseMarketID);
                                marketFound = Functions.cmm_stringExists(fileName, mediabaseMarket.MediabaseMarketName);
                            }
                        }
                        #endregion

                        /************************************************************************************************/
                        /* check to see this file is already being run
                        /************************************************************************************************/
                        bool continueProcess = true;
                        string processingData = processMarket.WeeklyBotFileBeingProcessed;
                        if (!string.IsNullOrEmpty(processingData))
                        {
                            string dateNow = DateTime.Now.ToString();
                            int numMinutes = Functions.cmm_dateDiff(dateNow, processingData, "m");
                            if ((numMinutes < 25) && (overRide == false))
                            {
                                continueProcess = false;
                            }
                            else
                            {
                                processMarket.Update("WeeklyBotFileBeingProcessed", "");
                            }
                        }

                        //****************************************************************************
                        //as long as the file has a name (just another verifciation
                        //****************************************************************************
                        if ((Functions.FileExists(fileName)) && (marketFound) && (continueProcess))
                        {
                            FileInfo fileInfo = new FileInfo(fileName);

                            //****************************************************************************
                            //process the file
                            //****************************************************************************
                            string fileProcessMessage = ProcessFile(fileInfo, standardDemoList, estimateDefintionList, standarDaypartList, currentCalendar, overRide);

                            //****************************************************************************
                            //if no message came back, then it was successful, so move the file
                            //****************************************************************************
                            if (string.IsNullOrEmpty(fileProcessMessage))
                            {
                                //****************************************************************************
                                //create the copy to location and move the file (remove the source)
                                //****************************************************************************
                                string copyTo = processedLocation + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, copyTo, true);

                                //****************************************************************************
                                //if one or more files ran as needed then market it as New Files Processed
                                //****************************************************************************
                                newFilesProcessed = true;
                            }
                            else
                            {
                                //****************************************************************************
                                //if it failed then add message to processing message
                                //****************************************************************************
                                processingMessage += fileProcessMessage + "<br>";

                                //****************************************************************************
                                //create the copy to location and move the file (remove the source)
                                //****************************************************************************
                                string badFileCopyto = badFileLocation + fileInfo.Name;
                                Functions.FileCopy(fileInfo.FullName, badFileCopyto, true);

                            }
                        }
                    }
                }

                if (newFilesProcessed)
                {
                    fileEntries = Directory.GetFiles(folderLocation, "*.xlsx");
                    if (fileEntries.Length == 0)
                    {
                        doItAgain = false;
                    }
                    else
                    {
                        doItAgain = true;
                    }
                }
                else
                {
                    doItAgain = false;
                }
            }

            //****************************************************************************
            //Check if we need to send out a missing files
            //****************************************************************************
            CMM.NielsenBot.SendOutMissingFilesEmail(processingMessage);

            //****************************************************************************
            //Clean Out All Files - 7.8.26
            //****************************************************************************
            CleanUpFolder();

            //****************************************************************************
            //finish the application
            //****************************************************************************
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed: Processed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion

            return newFilesProcessed;

        }

        
        public static string ProcessFile(FileInfo fileInfo, CMM.TallyDemoStandard[] standardDemoList, CMM.TallyEstimateDefinition[] estimateDefintionList, CMM.TallyDayPartStandard[] standarDaypartList, NielsenCalendar currentCalendar, bool overRide)
        {
            /************************************************************************************************/
            /* This function will pull in the file and open it up and read through each tab and extract the 
             * data */
            /************************************************************************************************/


            /************************************************************************************************/
            /* setup a processing message and other variables */
            /************************************************************************************************/
            string processingMessages = "";
            int dataListIndex = -1;
            CMM.NielsenStation[] nielsenStationList = NielsenStation.List();
            CMM.TallyMonthYear[] tallyMonthYearList = TallyMonthYear.List(0);
            CMM.NielsenMarket nielsenMarket = null;
            CMM.NielsenCalendar releaseCalendar = null;

            try
            {
                /************************************************************************************************/
                /* setup a refernce to the Excel Class and then open file */
                /************************************************************************************************/
                CMM.CMMExcel cmmExcel = new CMMExcel();
                cmmExcel.OpenFile(fileInfo.FullName);

                /************************************************************************************************/
                /* create some temporary data holders and initalize them 
                /************************************************************************************************/
                TallyPPMWeeklyReports[] dataList = new TallyPPMWeeklyReports[5000000];
                dataList = TallyPPMWeeklyReports.Initialize(dataList);


                /************************************************************************************************/
                /* loop through each tab.  Each tab will be a different Demo
                /************************************************************************************************/
                for (int worksheetCounter = 0; worksheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; worksheetCounter++)
                {
                    /************************************************************************************************/
                    /* get the tab/worksheet to work with
                    /************************************************************************************************/
                    GrapeCity.Documents.Excel.IWorksheet workSheet = cmmExcel.CMMWorkbook.Worksheets[worksheetCounter];

                    /*******************************c*****************************************************************/
                    /* get some fields that should be in specific spots on the spreadhsset
                    /************************************************************************************************/
                    string marketName = Functions.cmm_cstr(workSheet.Cells[3, 1].Value);
                    string reportDate = Functions.cmm_cstr(workSheet.Cells[4, 1].Value);
                    string reportDemoName = Functions.cmm_cstr(workSheet.Cells[6, 1].Value);
                    int averageDailyPopulation = Functions.cmm_cint(workSheet.Cells[4, 5].Value);

                    CMM.TallyDemoStandard tallyDemoStandard = CMM.TallyDemoStandard.FindByPPMName(standardDemoList, reportDemoName);

                    /************************************************************************************************/
                    /* let's make sure we have a valid market but finding the CMM Market
                    /************************************************************************************************/
                    CMM.Market cmmMarket = CMM.Market.Find(marketName);

                    /************************************************************************************************/
                    /* if we couldn't find the market then show error
                    /************************************************************************************************/
                    if (cmmMarket.MarketID == 0)
                    {
                        processingMessages = "Can't find CMM Market for: " + marketName + "<br>";
                        break;
                    }

                    if (tallyDemoStandard.TallyDemoStandardID == 0)
                    {
                        processingMessages = "Can't find Demo for: " + reportDemoName + "<br>";

                        CMM.TallyDemoStandard addDemo = new TallyDemoStandard();
                        addDemo.DemoStandardName = reportDemoName;
                        addDemo.Add();
                        addDemo.Update("PPMName", reportDemoName);
                        addDemo.Update("HasWeeklyData", true);
                        addDemo.Update("TallyStandardDemo", true);

                        standardDemoList = CMM.TallyDemoStandard.TallyDemoList();
                        tallyDemoStandard = new TallyDemoStandard(addDemo.TallyDemoStandardID);
                    }

                    if (!tallyDemoStandard.HasWeeklyData)
                    {
                        tallyDemoStandard.Update("HasWeeklyData", true);
                    }
                    
                    nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);
                    
                    /************************************************************************************************/
                    /* based on the report data, find the calendar to work with                              */
                    /************************************************************************************************/
                    releaseCalendar = GetCalendar(reportDate);

                    /************************************************************************************************/
                    /* if calendar couldn't be found then throw error                            */
                    /************************************************************************************************/
                    if (releaseCalendar.NielsenCalendarID == 0)
                    {
                        processingMessages = nielsenMarket.NielsenMarketName + ": Can't find Calendar for: " + reportDate;
                        break;
                    }

                    /************************************************************************************************/
                    /* see if the calendar is the same as it's supposed to be                           */
                    /************************************************************************************************/
                    if (!overRide)
                    {
                        if (releaseCalendar.NielsenCalendarID != currentCalendar.NielsenCalendarID)
                        {
                            string dataCalendar = Functions.GetMonthName(releaseCalendar.BookMonth) + "-" + releaseCalendar.BookYear + " Week " + releaseCalendar.BookWeek;
                            string currentCalendarWrite = Functions.GetMonthName(currentCalendar.BookMonth) + "-" + currentCalendar.BookYear + " Week " + currentCalendar.BookWeek;

                            processingMessages = nielsenMarket.NielsenMarketName + ": Data is for " + dataCalendar + ", but data should be for " + currentCalendarWrite;
                            break;
                        }

                    }

                    /************************************************************************************************/
                    /* if week full we don't need to do anything, because we have full book                   */
                    /************************************************************************************************/
                    //check if we have 5 weeks
                    CMM.NielsenCalendar fullBookCalendar = new CMM.NielsenCalendar(releaseCalendar.BookYear, releaseCalendar.BookMonth, 5);
                    CMM.NielsenCalendar week4Calendar = new CMM.NielsenCalendar(releaseCalendar.BookYear, releaseCalendar.BookMonth, 4);


                    if (fullBookCalendar.NielsenCalendarID > 0)
                    {
                        if (releaseCalendar.BookWeek == 5) 
                        {
                            processingMessages = "";
                            break;
                        }
                    }
                    else
                    {
                        if (releaseCalendar.BookWeek == 4)
                        {
                            //check to see if there is data
                            //demo 10 - Adults 12+
                            //daypart 56 - MS 6a-mID
                            bool hasWeek4Data = CMM.TallyBookData.HasData(nielsenMarket.NielsenMarketID, week4Calendar.NielsenCalendarID, 56, 10);
                            
                            if (hasWeek4Data)
                            {
                                processingMessages = "";
                                break;
                            }
                        }
                    }
                    
                    /************************************************************************************************/
                    /* update the processing date                           */
                    /************************************************************************************************/
                    string awsServer = Functions.WebServer();
                    nielsenMarket.Update("WeeklyBotFileBeingProcessed", "getdate()");
                    nielsenMarket = new NielsenMarket(nielsenMarket.NielsenMarketID);
                    nielsenMarket.Update("WeeklyBotFileBeingProcessed", awsServer + " | " + nielsenMarket.WeeklyBotFileBeingProcessed);


                    /************************************************************************************************/
                    /* if we made it this far, then we can start parsing through the worksheet to get the data      */
                    /************************************************************************************************/
                    int stationRowStart = 0;
                    int outletRow = 0;
                    int estimateColumn = -1;

                    /************************************************************************************************/
                    /* There will never be 1000 rows, so use that has the max to loop through                       */
                    /* and look for the "Outlet" header to figure out where the stations start                    */
                    /************************************************************************************************/
                    for (int rowCounter = 0; rowCounter < 5000; rowCounter++)
                    {
                        string rowHeader = Functions.cmm_cstr(workSheet.Cells[rowCounter, 1].Value);
                        if (rowHeader == "Outlet")
                        {
                            outletRow = rowCounter;
                            stationRowStart = rowCounter + 1;
                            break;
                        }
                    }

                    /************************************************************************************************/
                    /************************************************************************************************/
                    for (int columnCounter = 0; columnCounter < 1000; columnCounter++)
                    {
                        string rowHeader = Functions.cmm_cstr(workSheet.Cells[outletRow, columnCounter].Value);
                        if (rowHeader == "Estimate")
                        {
                            estimateColumn = columnCounter;
                            break;
                        }
                    }

                    /************************************************************************************************/
                    /* using 1000 again, look for each row after "Outlet" until we find "Analyst Totals"         */
                    /* and get the station data for the demo of the worksheet        */
                    /************************************************************************************************/
                    string currentStationCalls = "";

                    for (int rowCounter = stationRowStart; rowCounter < 1000; rowCounter++)
                    {
                        /************************************************************************************************/
                        /* get the station calls      */
                        /************************************************************************************************/
                        string stationCalls = Functions.cmm_cstr(workSheet.Cells[rowCounter, 1].Value);

                        if (stationCalls == "Analysis Total")
                        {
                            break;
                        }


                        if (string.IsNullOrEmpty(stationCalls))
                        {
                            stationCalls = currentStationCalls;
                        }
                        else
                        {
                            currentStationCalls = stationCalls;
                        }
                        NielsenStation nielsenStation = CMM.NielsenStation.Find(nielsenStationList, stationCalls);

                        if (nielsenStation.NielsenStationID > 0)
                        {
                           
                            string estimateName = Functions.cmm_cstr(workSheet.Cells[rowCounter, estimateColumn].Value);
                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.FindByPPMName(estimateDefintionList, estimateName);

                            if (estimateDefinition.TallyEstimateDefinitionID == 0)
                            {
                                processingMessages += "Invalid Estimate: " + estimateName + "<br>";
                            }
                            else
                            {
                                if (!estimateDefinition.HasWeeklyData)
                                {
                                    estimateDefinition.Update("HasWeeklyData", true);
                                }


                                /************************************************************************************************/
                                /* if the station calls are BLANK or we reached "Analysis Total", then we are done  */
                                /************************************************************************************************/
                                #region
                                if (string.IsNullOrEmpty(stationCalls))
                                {
                                    break;
                                }


                                #endregion

                                /* need to loop through each header */
                                for (int columnCounter = estimateColumn + 1; columnCounter < 1000; columnCounter++)
                                {
                                    string rowHeader = Functions.cmm_cstr(workSheet.Cells[outletRow, columnCounter].Value);
                                    if (string.IsNullOrEmpty(rowHeader))
                                    {
                                        break;
                                    }

                                    if (rowHeader != "Rank")
                                    {
                                        CMM.TallyDayPartStandard dayPartStandard = CMM.TallyDayPartStandard.FindByPPMName(standarDaypartList, rowHeader);
                                        if (dayPartStandard.TallyDayPartStandardID == 0)
                                        {
                                            processingMessages += "Daypart Not Found: " + rowHeader + "<br>";

                                            TallyDayPartStandard addDayPart = new TallyDayPartStandard();
                                            addDayPart.AddOverride = true;
                                            addDayPart.DayPartStandardName = rowHeader;
                                            addDayPart.Add();
                                            addDayPart.Update("PPMNameFromFile", addDayPart.DayPartStandardName);
                                            addDayPart.Update("HasWeeklyData", true);

                                            standarDaypartList = TallyDayPartStandard.List();
                                            standarDaypartList = Array.FindAll(standarDaypartList, x => x.MediaMonitor == false);

                                        }
                                        else
                                        {
                                            if (!dayPartStandard.HasWeeklyData)
                                            {
                                                dayPartStandard.Update("HasWeeklyData", true);
                                            }
                                            /************************************************************************************************/
                                            /* if we still have a station then get the share and clean up if it has variables     */
                                            /************************************************************************************************/
                                            string tempShareValue = Functions.cmm_cstr(workSheet.Cells[rowCounter, columnCounter].Value);
                                            tempShareValue = Functions.cmm_replace(tempShareValue, "^", "");
                                            tempShareValue = Functions.cmm_replace(tempShareValue, "~~", "-1");
                                            tempShareValue = Functions.cmm_replace(tempShareValue, ":", ".");
                                            double shareValue = Functions.cmm_csng(tempShareValue);


                                            /************************************************************************************************/
                                            /* add the data to the data list (increasing the index) and marking ValidRecord = true    */
                                            /* so we can filter off of it later  */
                                            /************************************************************************************************/
                                            dataListIndex++;

                                            if (Functions.GetModValue(dataListIndex, 10000) == 0)
                                            {
                                                Console.WriteLine("Data #: " + dataListIndex);
                                            }
                                            dataList[dataListIndex].StationCalls = stationCalls;
                                            dataList[dataListIndex].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                            dataList[dataListIndex].NielsenMarketID = nielsenMarket.NielsenMarketID;

                                            dataList[dataListIndex].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;
                                            dataList[dataListIndex].TallyDemoStandardID = tallyDemoStandard.TallyDemoStandardID;
                                            dataList[dataListIndex].TallyDayPartStandardID = dayPartStandard.TallyDayPartStandardID;

                                            dataList[dataListIndex].NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                                            dataList[dataListIndex].EstimateValue = shareValue;
                                            dataList[dataListIndex].ValidRecord = true;

                                            if (!estimateDefinition.SaveWeeklyData)
                                            {
                                                dataList[dataListIndex].ValidRecord = false;
                                            }

                                            if (!tallyDemoStandard.SaveWeeklyData)
                                            {
                                                dataList[dataListIndex].ValidRecord = false;
                                            }

                                            if (!dayPartStandard.SaveWeeklyData)
                                            {
                                                dataList[dataListIndex].ValidRecord = false;
                                            }

                                            //PUM
                                            if (estimateDefinition.TallyEstimateDefinitionID == 67)
                                            {
                                                dataListIndex++;

                                                dataList[dataListIndex].StationCalls = "Market";
                                                dataList[dataListIndex].InternalNielsenStationID = 0;
                                                dataList[dataListIndex].NielsenMarketID = nielsenMarket.NielsenMarketID;

                                                dataList[dataListIndex].TallyEstimateDefinitionID = 13;
                                                dataList[dataListIndex].TallyDemoStandardID = tallyDemoStandard.TallyDemoStandardID;
                                                dataList[dataListIndex].TallyDayPartStandardID = dayPartStandard.TallyDayPartStandardID;

                                                dataList[dataListIndex].NielsenCalendarID = releaseCalendar.NielsenCalendarID;
                                                dataList[dataListIndex].EstimateValue = averageDailyPopulation;
                                                dataList[dataListIndex].ValidRecord = true;
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }

                /************************************************************************************************/
                /* we are done processing all the tabs, if there is an error message, then we need to quit
                /************************************************************************************************/
                if (!string.IsNullOrEmpty(processingMessages))
                {
                    return processingMessages;
                }
                
                /************************************************************************************************/
                /* If no error message then we are good to go, so filter out just the good ValidRecord = true
                /* records
                /************************************************************************************************/
                dataList = Array.FindAll(dataList, x => x.ValidRecord == true);

                if (dataList.Length == 0)
                {
                    processingMessages = "There is no data in the data file for <strong>" + fileInfo.FullName + "</strong>";
                    return processingMessages;
                }

                /************************************************************************************************/
                /* loop through the remaining records and updatew the Meter Data record
                /************************************************************************************************/
                for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                {
                    /************************************************************************************************/
                    /* easy refernece and initialize a fieldName variable
                    /************************************************************************************************/
                    TallyPPMWeeklyReports ppmData = dataList[dataCounter];

                    ppmData.BookWeek = releaseCalendar.BookWeek;

                    //only for the first one do we want to remove
                    if (dataCounter == 0)
                    {
                        //clear out the data for the market/calendar if there already is data
                        CMM.TallyBookData.RemoveDataMarketCalendar(ppmData.NielsenMarketID, ppmData.NielsenCalendarID);
                    }

                    if (Functions.GetModValue(dataCounter, 1000) == 0)
                    {
                        Console.WriteLine("Save Data #: " + dataCounter + " of " + dataList.Length);
                    }

                    ppmData.Add();
                }



                CMM.TallyMonthYear tallyMonthYear = CMM.TallyMonthYear.Find(tallyMonthYearList, releaseCalendar.BookMonth, releaseCalendar.BookYear);
                string releaseTime = IHeartTrendReports.MasterReports.ComputeNextRunDate(releaseCalendar, nielsenMarket);

                /************************************************************************************************/
                /* blank out the processing date                       */
                /************************************************************************************************/
                nielsenMarket.Update("WeeklyBotFileBeingProcessed", "Done - " + DateTime.Now);

                if (!overRide)
                {
                    switch (releaseCalendar.BookWeek)
                    {
                        case 1:
                            if (!tallyMonthYear.Week1Available)
                            {
                                tallyMonthYear.Update("Week1Available", true);
                            }
                            if (nielsenMarket.iHeartTrendsReportAllowBuild)
                            {
                                nielsenMarket.Update("IHeartTrendReportBuildReport", true);
                                nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessed", true);
                                CMM.TallyReport.TagReportsToProcessAfterNewData(nielsenMarket.NielsenMarketID, releaseCalendar.NielsenCalendarID);
                            }
                            break;
                        case 2:
                            if (!tallyMonthYear.Week2Available)
                            {
                                tallyMonthYear.Update("Week2Available", true);
                            }
                            if (nielsenMarket.iHeartTrendsReportAllowBuild)
                            {
                                nielsenMarket.Update("IHeartTrendReportBuildReport", true);
                                nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessed", true);
                                CMM.TallyReport.TagReportsToProcessAfterNewData(nielsenMarket.NielsenMarketID, releaseCalendar.NielsenCalendarID);
                            }
                            break;
                        case 3:
                            if (!tallyMonthYear.Week3Available)
                            {
                                tallyMonthYear.Update("Week3Available", true);
                            }
                            if (nielsenMarket.iHeartTrendsReportAllowBuild)
                            {
                                nielsenMarket.Update("IHeartTrendReportBuildReport", true);
                                nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessed", true);
                                CMM.TallyReport.TagReportsToProcessAfterNewData(nielsenMarket.NielsenMarketID, releaseCalendar.NielsenCalendarID);
                            }
                            break;
                        case 4:
                            if (!tallyMonthYear.Week4Available)
                            {
                                tallyMonthYear.Update("Week4Available", true);
                            }
                            if (nielsenMarket.iHeartTrendsReportAllowBuild)
                            {
                                nielsenMarket.Update("IHeartTrendReportBuildReport", true);
                                nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessed", true);
                                //CMM.TallyReport.TagReportsToProcessAfterNewData(nielsenMarket.NielsenMarketID, releaseCalendar.NielsenCalendarID);
                            }
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                processingMessages += "Error: " + ex.Message + "<br>";
            }

            return processingMessages;
        }
        public static NielsenCalendar GetCalendar(string reportDate)
        {
            string parseDate = Functions.cmm_right(reportDate, 22);

            parseDate = Functions.cmm_replace(parseDate, "(", "");
            parseDate = Functions.cmm_replace(parseDate, ")", "");

            string startParseDate = Functions.cmm_left(parseDate, 8);
            string endParseDate = Functions.cmm_right(parseDate, 8);

            string startDate = Functions.GetDateFromPPM(startParseDate);
            string endDate = Functions.GetDateFromPPM(endParseDate);

            NielsenCalendar releaseCalendar = new NielsenCalendar(startDate, endDate);


            return releaseCalendar;
        }

        public static NielsenCalendar[] GetAvailableCalendars()
        {


            NielsenCalendar[] nielsenCalendarList = null;
            return nielsenCalendarList;
        }


        public static void DION_DELETE_ProcessMonthlyData(int nielsenMarketID, int bookYear, int bookMonth)
        {
            //this is the original one and will call the specific one
            //get list of demo/daypart/estimates
            CMM.TallyDayPartStandard[] dayPartList = TallyDayPartStandard.List();
            dayPartList = Array.FindAll(dayPartList, x => x.SaveWeeklyData == true);

            CMM.TallyDemoStandard[] demoList = TallyDemoStandard.TallyDemoList();
            demoList = Array.FindAll(demoList, x => x.SaveWeeklyData == true);
            
            CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
            estimateList = Array.FindAll(estimateList, x => x.SaveWeeklyData == true);


            for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
            {
                CMM.TallyDayPartStandard tallyDayPartStandard = dayPartList[dayPartCounter];

                for (int demoPartCounter = 0; demoPartCounter < demoList.Length; demoPartCounter++)
                {
                    CMM.TallyDemoStandard tallyDemoStandard = demoList[demoPartCounter];

                    for (int estimateCounter = 0; estimateCounter < estimateList.Length; estimateCounter++)
                    {
                        CMM.TallyEstimateDefinition tallyEstimateDefinition = estimateList[estimateCounter];

                        //dionx ProcessMonthlylBook(nielsenMarketID, bookYear, bookMonth, 0, tallyDemoStandard.TallyDemoStandardID, tallyEstimateDefinition.TallyEstimateDefinitionID, tallyDayPartStandard.TallyDayPartStandardID);

                    }

                }
            }
        }

        public static void DION_DELETE_ProcessMonthlylBook(int nielsenMarketID, int bookYear, int bookMonth, int bookWeek, int tallyDemoStandardID, int tallyEstimateDefinitionID, int tallyDayPartStandardID)
        {
            var webservice = new CMM.Tally.WebService(Tally.WEBSERVICE_NETWORK);


            CMM.TallyBook tallyBook = new TallyBook(nielsenMarketID, bookMonth, bookYear);

            //initialize the tally data record
            TallyData tallyData = new TallyData();
            tallyData.BookList = new TallyBook[1];
            tallyData.BookList[0] = tallyBook;

            tallyData.MetroSegmentOfAudience = true;


            //set the ethnic values
           // tallyData.TallyReportGroupEthnicID = dataSet.TallyReportGroupEthnicID;
            //tallyData.EthnicName = dataSet.EthnicName;

            //set the demo values
            tallyData.TallyDemoStandardID = tallyDemoStandardID;

            //set the estimate values
            CMM.TallyEstimateDefinition tallyEstimateDefinition = new TallyEstimateDefinition(tallyEstimateDefinitionID);
            tallyData.EstimateType = tallyEstimateDefinition.EstimateDefinitionCode;
            tallyData.TallyEstimateDefinitionID = tallyEstimateDefinitionID;

            //set the day part values
            tallyData.TallyDayPartStandardID = tallyDayPartStandardID;

            //for weeklies
            tallyData.MonthNum = bookMonth;
            tallyData.Year = bookYear;
            tallyData.IsFullBook = true;
            tallyData.NielsenMarketID = nielsenMarketID;
            //get the restuls

            TallyEstimate tallyEstimate = null; //dionx tallyData.GetResults(webservice);

            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(bookYear, bookMonth, 1);

            for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
            {
                CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[counter];

                TallyPPMWeeklyReports ppmData = new TallyPPMWeeklyReports();

                ppmData.StationCalls = stationEstimate.StationCallLetters;
                ppmData.NielsenMarketID = stationEstimate.NielsenMarketID;
                ppmData.EstimateValue = stationEstimate.Value;
                ppmData.TallyDemoStandardID = tallyDemoStandardID;
                ppmData.TallyDayPartStandardID = tallyDayPartStandardID;
                ppmData.TallyEstimateDefinitionID = tallyEstimateDefinitionID;
                ppmData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID;
                ppmData.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                ppmData.FullBook = true;

                ppmData.Add();
            }
        }


        public class Schema
        {
            public Schema.Daypart[] DayPartOptions = null;
            public Schema.Demo[] DemoOptions = null;
            public Schema.Estimate[] EstimateOptions = null;
            public Schema.NielsenMarket[] NielsenMarketOptions = null;

            public class Daypart
            {
                public int DayPartID = 0;
                public string DayPartName = "";

                public Daypart() { }
            }

            public class Demo
            {
                public int DemoID = 0;
                public string DemoName = "";

                public Demo() { }
            }

            public class Estimate

            {
                public int EstimateID = 0;
                public string EstimateName = "";

                public Estimate() { }
            }

            public class NielsenMarket
            {
                public string MarketCode = "";
                public string MarketName = "";

                public NielsenMarket() { }
            }

            public static string GetXML()
            {
                string finalXML = "";

                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.SaveWeeklyData == true);
                dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == false);

                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.TallyDemoList();
                demoList = Array.FindAll(demoList, x => x.SaveWeeklyData == true);

                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                estimateList = Array.FindAll(estimateList, x => x.SaveWeeklyData == true);

                CMM.NielsenMarket[] nielsenMarketLIst = CMM.NielsenMarket.List();

                Schema schema = new Schema();

                schema.DayPartOptions = new Daypart[dayPartList.Length];
                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[counter];

                    schema.DayPartOptions[counter] = new Daypart();
                    schema.DayPartOptions[counter].DayPartID = dayPart.TallyDayPartStandardID;
                    schema.DayPartOptions[counter].DayPartName = dayPart.DayPartStandardName;
                }

                schema.DemoOptions = new Demo[demoList.Length];
                for (int counter = 0; counter < demoList.Length; counter++)
                {
                    CMM.TallyDemoStandard demo = demoList[counter];

                    schema.DemoOptions[counter] = new Demo();
                    schema.DemoOptions[counter].DemoName = demo.DemoStandardName;
                    schema.DemoOptions[counter].DemoID = demo.TallyDemoStandardID;
                }

                schema.EstimateOptions = new Estimate[estimateList.Length];
                for (int counter = 0; counter < estimateList.Length; counter++)
                {
                    CMM.TallyEstimateDefinition estimate = estimateList[counter];

                    schema.EstimateOptions[counter] = new Estimate();
                    schema.EstimateOptions[counter].EstimateName = estimate.PPMNameFromFile;
                    schema.EstimateOptions[counter].EstimateID = estimate.TallyEstimateDefinitionID;

                }
                schema.NielsenMarketOptions = new Schema.NielsenMarket[nielsenMarketLIst.Length];
                for (int counter = 0; counter < nielsenMarketLIst.Length; counter++)
                {
                    CMM.NielsenMarket market = nielsenMarketLIst[counter];

                    schema.NielsenMarketOptions[counter] = new NielsenMarket();
                    schema.NielsenMarketOptions[counter].MarketCode = market.NielsenMarketCode;
                    schema.NielsenMarketOptions[counter].MarketName = market.NielsenMarketName;
                }

                System.Xml.Serialization.XmlSerializer finalSerializer = null;


                finalSerializer = new System.Xml.Serialization.XmlSerializer(schema.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, schema);
                    finalXML = textWriter.ToString();
                }

                return finalXML;
            }
        }
        public class GenerateReport
        {
            public bool ProcessSuccess = false;
            public string ProcessMessage = "";

            //varibale to pass in
            public int BookYear = 0;
            public int BookMonth = 0;
            public int BookWeek = 0;
            public string NielsenMarketCode = "";

            public string EstimateList = "";
            public string DemoList = "";
            public string DaypartList = "";

            //oother variables
            public string MarketName = "";
            public int NielsenMarketID = 0;


            public TallyPPMWeeklyReports.StationRecord[] StationData = null;

            public GenerateReport()
            { }
        

            public string DION_DELETE_BuildReport()
            {
                this.ProcessSuccess = true; //so far

                System.Xml.Serialization.XmlSerializer errorSerializer = null;
                System.Xml.Serialization.XmlSerializer finalSerializer = null;
                string errorXML = "";
                string finalXML = "";

                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.MediaMonitor == false);

                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.TallyDemoList();
                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                
              


                //validate
                #region
                
                //make sure we have valid start date
                if ((this.BookYear == 0) || (this.BookMonth == 0) || (string.IsNullOrEmpty(this.NielsenMarketCode)))
                {
                        this.ProcessSuccess = false;
                        this.ProcessMessage = "Please enter valid variables";                    
                }

                #endregion

                //if we have an issue, then return that
                #region
                if (!this.ProcessSuccess)
                {
                    errorSerializer = new System.Xml.Serialization.XmlSerializer(this.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, this);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }
                #endregion

                //after all is said and done let's go get the data
                #region
                CMM.Owner[] ownerList = CMM.Owner.List();
                CMM.Format[] formatList = CMM.Format.List();
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                CMM.Market[] marketList = CMM.Market.List();

                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketCode(marketList, this.NielsenMarketCode);

                this.MarketName = cmmMarket.MarketName;
                this.NielsenMarketID = cmmMarket.NielsenMarketID;

                CMM.TallyPPMWeeklyReports[] reportList = null; //dionx CMM.TallyPPMWeeklyReports.GetAPIData(this.BookYear, this.BookMonth, this.BookWeek, this.NielsenMarketID);

                #endregion

                //make sure we have data
                if (reportList.Length == 0)
                {
                    this.ProcessSuccess = false;
                    this.ProcessMessage = "No records could be pull";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(this.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, this);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                //let's only get valid data
                if (!string.IsNullOrEmpty(this.DaypartList))
                {
                    string[] dayPartArray = Functions.Split(this.DaypartList);

                    for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                    {
                        CMM.TallyPPMWeeklyReports record = reportList[recordCounter];
                        record.ValidRecord = false;

                        for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                        {
                            int dayPartID = Functions.cmm_cint(dayPartArray[dayPartCounter]);
                            if ((dayPartID > 0) && (dayPartID == record.TallyDayPartStandardID))
                                    {
                                record.ValidRecord = true;
                                break;
                            }
                        }
                    }

                    reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                }

                //let's only get valid data
                if (!string.IsNullOrEmpty(this.DemoList))
                {
                    string[] demoArray = Functions.Split(this.DemoList);

                    for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                    {
                        CMM.TallyPPMWeeklyReports record = reportList[recordCounter];
                        record.ValidRecord = false;

                        for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                        {
                            int demoID = Functions.cmm_cint(demoArray[demoCounter]);
                            if ((demoID > 0) && (demoID == record.TallyDemoStandardID))
                            {
                                record.ValidRecord = true;
                                break;
                            }
                        }
                    }

                    reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                }

                //let's only get valid data
                if (!string.IsNullOrEmpty(this.EstimateList))
                {
                    string[] estimateArray = Functions.Split(this.EstimateList);

                    for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                    {
                        CMM.TallyPPMWeeklyReports record = reportList[recordCounter];
                        record.ValidRecord = false;

                        for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                        {
                            int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);
                            if ((estimateID > 0) && (estimateID == record.TallyEstimateDefinitionID))
                            {
                                record.ValidRecord = true;
                                break;
                            }
                        }
                    }

                    reportList = Array.FindAll(reportList, x => x.ValidRecord == true);

                }



                //let's figure out how many stations there are
                int totalStations = 0;
                int currentNielsenStationID = 0;
                for (int counter = 0; counter <  reportList.Length; counter++)
                {
                    CMM.TallyPPMWeeklyReports record = reportList[counter];

                    if (currentNielsenStationID != record.InternalNielsenStationID)
                    {
                        totalStations++;
                    }

                    currentNielsenStationID = record.InternalNielsenStationID;
                }
                
                //looks like we have data so we need to map the data to the report data
                this.StationData = new TallyPPMWeeklyReports.StationRecord[totalStations];

                currentNielsenStationID = 0;
                int currentStationRecord = -1;
                for (int counter=  0; counter < reportList.Length; counter++)
                {
                    CMM.TallyPPMWeeklyReports record = reportList[counter];

                    if (currentNielsenStationID != record.InternalNielsenStationID)
                    {
                        totalStations++;
                        currentStationRecord++;

                        CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, record.InternalNielsenStationID);
                        CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);
                        CMM.Owner cmmOwner = CMM.Owner.Find(ownerList, cmmStation.OwnerID);
                        CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);

                        this.StationData[currentStationRecord] = new StationRecord();
                        this.StationData[currentStationRecord].NielsenStationID = record.InternalNielsenStationID;
                        this.StationData[currentStationRecord].StationCalls = cmmStation.StationName;
                        this.StationData[currentStationRecord].FormatName = cmmFormat.FormatName;
                        this.StationData[currentStationRecord].OwnerName = cmmOwner.OwnerName;
                        this.StationData[currentStationRecord].ExpandEstimateData(reportList, dayPartList, demoList, estimateList);
                    }

                    currentNielsenStationID = record.InternalNielsenStationID;

                }
             
                this.ProcessMessage = "success";
                finalSerializer = new System.Xml.Serialization.XmlSerializer(this.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    finalSerializer.Serialize(textWriter, this);
                    finalXML = textWriter.ToString();
                }
                return finalXML;
            }

            public static void Test()
            {
                GenerateReport generateReport = new GenerateReport();
                generateReport.BookYear = 2023;
                generateReport.BookMonth = 11;
                generateReport.BookWeek = 3;
                generateReport.NielsenMarketCode = "003";


            }
        }

        public class StationRecord
        {
            public int NielsenStationID = 0;
            public string StationCalls = "";
            public string OwnerName = "";
            public string FormatName = "";

            public EstimateData[] EstimateValues = null;


            public void ExpandEstimateData(CMM.TallyPPMWeeklyReports[] reportList, CMM.TallyDayPartStandard[] dayPartList, CMM.TallyDemoStandard[] demoList, CMM.TallyEstimateDefinition[] estimateList)
            {
                CMM.TallyPPMWeeklyReports[] filteredList = Array.FindAll(reportList, x => x.InternalNielsenStationID == this.NielsenStationID);

                this.EstimateValues = new EstimateData[filteredList.Length];

                for (int counter = 0; counter < filteredList.Length; counter++) 
                {
                    CMM.TallyPPMWeeklyReports record = filteredList[counter];

                    this.EstimateValues[counter] = new EstimateData();

                    CMM.TallyDayPartStandard dayPart = CMM.TallyDayPartStandard.Find(dayPartList, record.TallyDayPartStandardID);
                    CMM.TallyDemoStandard demo = CMM.TallyDemoStandard.Find(demoList, record.TallyDemoStandardID);
                    CMM.TallyEstimateDefinition estimate = CMM.TallyEstimateDefinition.Find(estimateList, record.TallyEstimateDefinitionID);

                    this.EstimateValues[counter].Demo = demo.DemoStandardName;
                    this.EstimateValues[counter].PPMDemo = demo.PPMName;

                    this.EstimateValues[counter].Daypart = dayPart.DayPartStandardName;
                    this.EstimateValues[counter].EstimateType = estimate.DisplayName;
                    this.EstimateValues[counter].EstimateValue = record.EstimateValue.ToString();

                }

            }
        }
        public class EstimateData
        {
            public string Demo = "";
            public string PPMDemo = "";

            public string Daypart = "";
            public  string EstimateType = "";
            public  string EstimateValue = "";

            

            public EstimateData()
            {

            }
         
        }

    }
}
