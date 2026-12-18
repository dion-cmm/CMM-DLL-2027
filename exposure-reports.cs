using System;
using System.Data;
using System.IO;

namespace CMM
{

    public class ExposureReport
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 8;
        /*************************************************************************/

        //**************************************************************************************//
        public ExposureReport() { }       
        //**************************************************************************************//

        //**************************************************************************************//
        public static string UpdateSettings()
        {
            int stepNumber = CMM.Functions.FormDataNumber("ExposureReportStepNumber");
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            string reportName = Functions.FormData("ReportName");
            CMM.ResearchAnalystReport exposureReport = new ResearchAnalystReport(researchAnalystReportID);
            CMM.Personnel personnel = new Personnel(personnelID);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            switch (stepNumber)
            {
                case 1: //report name
                    #region
                    //make sure we have a report name
                    if (string.IsNullOrEmpty(reportName))
                    {
                        return JSON.jsonWrite(false, cmmApp.GetHelpText(824));
                    }

                    if (researchAnalystReportID == 0)
                    {
                        exposureReport.PersonnelID = personnelID;
                        exposureReport.ResearchAnalystReportTypeID = CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT;
                        exposureReport.Add();
                    }
                    else
                    {
                        //grab the one we are working on
                        exposureReport = new ResearchAnalystReport(researchAnalystReportID);
                    }

                    if (exposureReport.ResearchAnalystReportID == 0)
                    {
                        return JSON.jsonWrite(false, "There was a problem initializing Exposure Report");
                    }
                    //let's update the report name and move on
                    exposureReport.Update("ReportName", reportName);
                    exposureReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
                case 5: //secheudled
                    exposureReport.FrequencyType = CMM.FrequencyRun.FREQUENCY_TYPE_NOW;
                    exposureReport.Update("FrequencyType", exposureReport.FrequencyType);
                    ResearchAnalystReport.ComputeNextRunDate(exposureReport.ResearchAnalystReportID);
                    break;
            }
            return JSON.jsonWrite(true, exposureReport.ResearchAnalystReportID.ToString());

        }
        //**************************************************************************************//
       
        //**************************************************************************************//
        //permsission
        //**************************************************************************************//
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ExposureReport.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if (personnel.GlobalAccess)
            {
                return true;
            }

            if (personnel.ExposureReportAllAccess)
            {
                return true;
            }

            if (personnel.ExposureReportAccess)
            {
                return true;
            }
            

            //otherwise they have don't have aaccess
            return false;
        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "ExposureReport.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-station-list");
            //    data.AddParam("@AllowCallout", CMM.Functions.CBoolToNumber(ExposureReport.AllowCallout()));
              //  data.AddParam("@AllowOMT", CMM.Functions.CBoolToNumber(ExposureReport.AllowOMT()));
                //data.AddParam("@AllowCustomConsolidatedCallout", CMM.Functions.CBoolToNumber(ExposureReport.AllowCustomConsolidatedCallout()));
//                data.AddParam("@AllowCustomConsolidatedOMT", CMM.Functions.CBoolToNumber(ExposureReport.AllowCustomConsolidatedOMT()));
  //              data.AddParam("@AllowConsolidatedCallout", CMM.Functions.CBoolToNumber(ExposureReport.AllowConsolidatedCallout()));
    //            data.AddParam("@AllowConsolidatedOMT", CMM.Functions.CBoolToNumber(ExposureReport.AllowConsolidatedOMT()));
      //          data.AddParam("@ShowStationWithMediabaseSpins", 0);

                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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
        public static CMM.Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            CMM.Station[] productStationList = FullStationList();

           //now filter out the stations that the user has access to from the list of available stations
                productStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.ExposureReportAllAccess);
           

            //return the list
            return productStationList;
        }
        #endregion
        //**************************************************************************************//

        //**************************************************************************************//   
        public class GenerateReport
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 63;
            /*************************************************************************/

            public static void ProcessReports()
            {

                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(GenerateReport.CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmApp.AllowProcessing())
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
                cmmApp.CurrentProcessingMessage = "Begin Processing....";
                cmmApp.UpdateProcessingLog();

                cmmApp.CurrentProcessingMessage = "Purge Old Reports....";
                cmmApp.UpdateProcessingLog();
                int purgeWeeks = Functions.cmm_cint(GlobalSettings.GetValue(135)); //Exposure Purge
                ResearchAnalystReport.PurgeReports(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT, purgeWeeks);

                #endregion
                cmmApp.CurrentProcessingMessage = "Getting reports to process....";
                cmmApp.UpdateProcessingLog();
                ResearchAnalystReport[] exposureReportList = ResearchAnalystReport.ListToProcess(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT);

                //let's loop through all the reports and mark them as being created
                for (int counter = 0; counter < exposureReportList.Length; counter++)
                {
                    ResearchAnalystReport report = exposureReportList[counter];
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_BEING_CREATED); //being created
                    report.Update("PersonnelFileDownloadID", 0);
                    report.Update("ProcessStartTime", DateTime.Now);
                }

                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed - Loaded " + exposureReportList.Length + " report(s) to run";
                cmmApp.UpdateProcessingLog(true, true);

                //now let's start to create them
                for (int counter = 0; counter < exposureReportList.Length; counter++)
                {
                    //reloading the full exposure report settingds, just in case there are mutliple processes running
                    //and there are duplicates 
                    int researchAnalystReportID = exposureReportList[counter].ResearchAnalystReportID;

                    ResearchAnalystReport exposureReport = new ResearchAnalystReport(researchAnalystReportID);

                    CMM.Personnel personnel = new Personnel(exposureReport.PersonnelID);

                    #region
                    //now we will run a log for each one, to make sure the process hasn't stopped 
                    cmmApp = new CriticalMassMediaApp(ExposureReport.CriticalMassMediaAppID);
                    cmmApp.UpdateLastAccessed();

                    //if we don't allow processing then abort
                    if (!cmmApp.AllowProcessing())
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
                    cmmApp.CurrentProcessingMessage = "Begin Processing: ReportID: " + exposureReport.ResearchAnalystReportID + " for " + personnel.Name + "....";
                    cmmApp.UpdateProcessingLog();
                    #endregion

                    GenerateReport.Build(exposureReport, false);

                    cmmApp.TagFinishedProcess();
                    cmmApp.CurrentProcessingMessage = "Completed";
                    cmmApp.UpdateProcessingLog(true, true);                    
                }

                string processingFolder = Globals.ClientSaveAsPath() + "exposure-report-processing\\";
                string[] dirs = System.IO.Directory.GetDirectories(processingFolder);
                int numDirectories = dirs.Length;

                string errorReportList = "";
                /* see if we need to do anything further */
                if ((exposureReportList.Length >= 1) || (numDirectories > 1))
                {

                    bool sendEmail = false;
                    for (int directoryCounter = 0; directoryCounter < dirs.Length; directoryCounter++)
                    {
                        string directoryName = dirs[directoryCounter];
                        DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);

                        int folderNumber = Functions.cmm_cint(directoryInfo.Name);

                        //see if we have a valid folder and if there are files in the direcotry
                        if (folderNumber > 0)
                        {
                            string[] directoryFiles = Directory.GetFiles(directoryName);
                            if (directoryFiles.Length == 0)
                            {
                                Functions.RemoveDirectory(directoryName);
                            }
                            else
                            {
                                sendEmail = true;
                            }
                        }

                    }


                    if (sendEmail)
                    {
                        //when it's all said an done, then send out a summary email
                        Email email = new Email(Email.INTRANET, 104);
                        email.EmailRequestID = 145;

                        string errorMessage = "";
                        if (!string.IsNullOrEmpty(errorReportList))
                        {
                            errorMessage = "<strong>Following Reports Had Problems</strong><br>" + errorReportList;
                        }


                        email.Subject = "Exposure Reports Need Macro Run";
                        email.Message = CMM.Functions.cmm_replace(email.Message, "[EXPOSURE_LIST]", "");
                        email.Message = CMM.Functions.cmm_replace(email.Message, "[EXPOSURE_ERROR_LIST]", "");
                        email.Message = CMM.Functions.cmm_replace(email.Message, "[SIDE_BY_SIDE_LIST]", "");
                        email.Message = CMM.Functions.cmm_replace(email.Message, "[SIDE_BY_SIDE_ERROR_LIST]", "");
                        email.CriticalMassMediaAppID = CMM.ExposureReport.CriticalMassMediaAppID;
                        email.Send();
                    }
                    

                }
                
                //now run the post process
                PostProcessReports();
                return;
            }
            /*************************************************************************/
            /*  Process Report Setting */
            /*************************************************************************/
            public static void Build(int researchAnalystReportID, bool validateSpinsDates = true)
            {
                ResearchAnalystReport exposureReport = new ResearchAnalystReport(researchAnalystReportID);
                GenerateReport.Build(exposureReport, validateSpinsDates);

                
            }
            private static void Build(ResearchAnalystReport report, bool validateSpinsDates = true)
            {
                //-----------------------------------------------------------------------------------------
                //this is the function that actually gets all the data before it sends it excel creation
                //-----------------------------------------------------------------------------------------
                int stepNumber = 0;
                int totalNumSteps = 34;

                //-----------------------------------------------------------------------------------------
                //set report status and initialize
                //-----------------------------------------------------------------------------------------
                stepNumber++;
                report.UpdateProcessingStatus("Initializing..", stepNumber, totalNumSteps);
                report.SetReportStatus();

                //-----------------------------------------------------------------------------------------
                //Setup the file name and folder
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                report.UpdateProcessingStatus("Setup File Information..", stepNumber, totalNumSteps);
                report.GetFullPath();
                if (!report.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //get the folder path
                //-----------------------------------------------------------------------------------------
                #region
                string folderPath = Globals.ClientSaveAsPath() + report.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += "exposure-report\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += "processing\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += report.ResearchAnalystReportID + "\\";
                Functions.RemoveDirectory(folderPath, true);
                Functions.DirectoryCreate(folderPath);
                #endregion

                //-----------------------------------------------------------------------------------------
                //load stations - always load first to make sure the other processes have proper stations
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                report.UpdateProcessingStatus("Loading Stations..", stepNumber, totalNumSteps);
                report.LoadStations();
                if (!report.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //create report for each station
                //-----------------------------------------------------------------------------------------
                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                    BuildStation(report, reportStation, validateSpinsDates);
                }

                report.ProcessSuccess = true;
                report.ProcessErrorMessage = "good";

                //if we have success, then we want to move it to the processceing
                if (report.ProcessSuccess)
                {
                    string copyToFolderPath = Globals.ClientSaveAsPath() + "exposure-report-processing\\";
                    copyToFolderPath += report.ResearchAnalystReportID + "\\";

                    //let's remove the folder first'
                    try
                    {
                        Functions.RemoveDirectory(copyToFolderPath, true);
                    }
                    finally { }

                    //copy files
                    try
                    {

                        int numFiles = Functions.NumFilesInDirectory(folderPath);
                        if (numFiles > 0)
                        {
                            //try and recreate it
                            try
                            {
                                Functions.DirectoryCreate(copyToFolderPath);
                            }
                            finally
                            {

                            }

                            Functions.CopyFolder(folderPath, copyToFolderPath);
                        }
                    }
                    finally
                    {

                    }

                    //remove the original folder
                    Functions.RemoveDirectory(folderPath, true);

                    report.Update("ReportStatusMessage", "");
                    report.Update("FrequencyLastRunDate", "getdate()");
                    report.ReportStatus = CMM.ReportStatus.REPORT_STATUS_WAITING_FOR_SECONDARY_PROCESS;
                    report.Update("ReportStatus", report.ReportStatus);

                    report.FrequencyType = CMM.FrequencyRun.FREQUENCY_TYPE_NONE;
                    report.Update("FrequencyType", report.FrequencyType);
                    report.FrequencyNextRunDate = "";
                    report.Update("FrequencyNextRunDate", report.FrequencyNextRunDate);
                }
                else
                {
                    report.ReportStatusMessage = report.ProcessErrorMessage;
                    report.Update("ReportStatusMessage", report.ProcessErrorMessage);

                    report.FrequencyType = CMM.FrequencyRun.FREQUENCY_TYPE_NONE;
                    report.Update("FrequencyType", report.FrequencyType);
                    report.FrequencyNextRunDate = "";
                    report.Update("FrequencyNextRunDate", report.FrequencyNextRunDate);

                    if (report.ProcessSendEmail)
                    {
                        report.ReportStatus = CMM.ReportStatus.REPORT_STATUS_ERROR;
                        report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_ERROR); //Errorr
                    }
                }
            }
            private static void BuildStation(ResearchAnalystReport exposureReport, ResearchAnalystReport.Station reportStation, bool validateSpinsDates = true)
            {
                //because we are doing a seperate station each time will we clear out some data
                //and get variables that will we need later
                #region
                bool autoGenerateBreakouts = false;
                bool autoGenerateSpinOptions = false;

                exposureReport.UniqueSongList = new NPG.Song[0];
                exposureReport.ProjectList = null;
                exposureReport.BreakoutList = null;
                CMM.Station station = reportStation.StationInformation;
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(station.MediabaseStationID);

                exposureReport.MediabaseFormatIDGRC = mediabaseStation.MediabaseFormatID;

                #endregion

                //load the breakouts and see if we want to generate our own
                #region
                exposureReport.LoadBreakouts();
                if (exposureReport.BreakoutList.Length == 0)
                {
                    autoGenerateBreakouts = true;
                }
                #endregion

                //load the spin options and see if we want to autogenerate
                #region
                exposureReport.LoadSpinOptions();
                if (exposureReport.SpinOptionList.Length == 0)
                {
                    autoGenerateSpinOptions = true;
                }
                #endregion

                //load the projects and then filter out the ones for that station
                #region
                exposureReport.LoadProjects();                
                exposureReport.ProjectList = Array.FindAll(exposureReport.ProjectList, x => x.StationID == reportStation.StationID);
                CMM.NPG.LoadAllProjectInformation(exposureReport.ProjectList);
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //let's load the breakouts
                #region
                if (autoGenerateBreakouts)
                {
                    //remove all of them just in case
                    exposureReport.BreakoutRemoveAll();

                    CMM.ResearchAnalystReport.Breakout addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 45721; //Total POP
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.OMT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE);
                    addBreakout.Update("ShowOrder", 1);

                    addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 75513; //CORE
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.OMT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE);
                    addBreakout.Update("ShowOrder", 2);


                    addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 45721; //Total POP
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.CALLOUT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE);
                    addBreakout.Update("ShowOrder", 3);

                    addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 75513; //CORE
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.CALLOUT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE);
                    addBreakout.Update("ShowOrder", 4);

                    //individual scores
                    addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 45721; //Total POP
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.OMT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE);
                    addBreakout.Update("ShowOrder", 5);

                    addBreakout = new ResearchAnalystReport.Breakout();
                    addBreakout.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addBreakout.BreakoutScaleID = 45721; //Total POP
                    addBreakout.StationID = reportStation.StationID;
                    addBreakout.Add();
                    addBreakout.Update("ProjectTypeID", Globals.CALLOUT);
                    addBreakout.Update("ColumnType", ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE);
                    addBreakout.Update("ShowOrder", 6);

                    exposureReport.LoadBreakouts();
                }
                
                //now that we have them all, make sure we have station ones only
                for (int breakoutCounter = 0; breakoutCounter < exposureReport.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = exposureReport.BreakoutList[breakoutCounter];

                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE)
                    {
                        if (reportBreakout.StationID == 0)
                        {
                            reportBreakout.StationID = reportStation.StationID;
                        }
                    }
                }

                //filter out station specific ones
                exposureReport.BreakoutList = Array.FindAll(exposureReport.BreakoutList, x => x.StationID == reportStation.StationID);

                //check if there was any problems
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //let's load the spin options
                #region
                if (autoGenerateSpinOptions) //standard
                {
                    //remove them all just in case
                    exposureReport.SpinOptionRemoveAll();

                    //Last 7 Days - 6am-Mid
                    ResearchAnalystReport.SpinOption addSpinOption = new ResearchAnalystReport.SpinOption();
                    addSpinOption.StationID = reportStation.StationID;
                    addSpinOption.ResearchAnalystReportID = exposureReport.ResearchAnalystReportID;
                    addSpinOption.Add();
                    addSpinOption.SpinDateRangeOption = 2; //Last X Days
                    addSpinOption.Update("SpinDateRangeOption", addSpinOption.SpinDateRangeOption);
                    addSpinOption.SpinLastNumDays = 7; //7Days
                    addSpinOption.Update("SpinLastNumDays", addSpinOption.SpinLastNumDays);
                    addSpinOption.SpinDayPartOption = 2; //6am=Mid
                    addSpinOption.Update("SpinDayPartOption", addSpinOption.SpinDayPartOption);
                    addSpinOption.SpinDateRangeOption = 2; //Last X Days
                    addSpinOption.Update("StationID", addSpinOption.StationID);

                    //load them
                    exposureReport.LoadSpinOptions();
                }
                //now that we have them all, make sure we have station ones only
                for (int spinOptionCounter = 0; spinOptionCounter < exposureReport.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption reportSpinOption = exposureReport.SpinOptionList[spinOptionCounter];

                    if (reportSpinOption.ColumnType == ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS)
                    {
                        if (reportSpinOption.StationID == 0)
                        {
                            reportSpinOption.StationID = reportStation.StationID;
                        }
                    }
                }

                //filter out station specific ones
                exposureReport.SpinOptionList = Array.FindAll(exposureReport.SpinOptionList, x => x.StationID == reportStation.StationID);

                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //Compute The Spin Dates
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.ComputeSpinDates();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                /* validate spin dates*/
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.ValidDateSpinDates(validateSpinsDates);
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //now let's get the station airplays and then get the unique song list and load the song information
                #region
                try
                {
                    for (int spinOptionCounter = 0; spinOptionCounter < exposureReport.SpinOptionList.Length; spinOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption spinOption = exposureReport.SpinOptionList[spinOptionCounter];

                        CMM.MediabaseAirPlayLogs[] airplayList = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(station.MediabaseStationID, spinOption.SpinStartDate, spinOption.SpinEndDate);
                        NPG.Song[] airplayUniqueList = NPG.GetUniqueSongListFromAirPlayLogs(airplayList);

                        exposureReport.UniqueSongList = NPG.CombineTwoNPGSongList(exposureReport.UniqueSongList, airplayUniqueList, true);

                    }
                }
                catch
                {
                    //break;
                }

                //now let's add all the songs from the tests and get a unique file
                for (int projectCounter = 0; projectCounter < exposureReport.ProjectList.Length; projectCounter++)
                {
                    CMM.ResearchAnalystReport.Project npgProject = exposureReport.ProjectList[projectCounter];

                    Test.TestData testData = npgProject.ProjectInfo.TestData;
                    npgProject.TestInfo = testData;
                    NPG.Song[] npgTestSongList = NPG.GetNPGSongListFromTestSongList(testData.testSongs);

                    //combine the current Song List with the Test Song List and get unique records ("true")
                    exposureReport.UniqueSongList = NPG.CombineTwoNPGSongList(exposureReport.UniqueSongList, npgTestSongList, true);
                }
                #endregion

                //now that we have all the unique songs, let's load teh song information
                exposureReport.UniqueSongList = NPG.Song.LoadAllSongInformation(exposureReport.UniqueSongList);

                //-----------------------------------------------------------------------------------------
                //based on all the stations and then spin options, load the spin counts
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.LoadStationSpinCounts();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //Need to assign songs to the each breakout so we can do counts
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.AssignSongsToProjects();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion
                //-----------------------------------------------------------------------------------------
                //Need to assign songs to the each breakout so we can do counts
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.AssignSongsToBreakouts();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //now for each breakout
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.AssignProjectsToBreakouts();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //Calculate Test Counts
                //-----------------------------------------------------------------------------------------
                #region 
                exposureReport.GetTestCountsByProjects();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion


                //-----------------------------------------------------------------------------------------
                //now get the scores for each song in each project in each breakouts
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.SetScoresToBreakoutProjects();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //now get the scores for each song in each project in each breakouts
                //-----------------------------------------------------------------------------------------
                #region
                exposureReport.SetOverallMostRecentQuintileForSongExposureReport(45721);
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //tage the Genre/GRC/Tempo
                //-----------------------------------------------------------------------------------------
                #region           
                exposureReport.SetGenreTempoCRG();
                if (!exposureReport.ProcessSuccess)
                {
                    return;
                }
                #endregion

                              
                //-----------------------------------------------------------------------------------------
                //color the year
                //-----------------------------------------------------------------------------------------
                #region
                try
                {
                    exposureReport.UniqueSongList = NPG.SetQuintileByYear(exposureReport.UniqueSongList, reportStation.StationID);
                }
                catch
                {

                }
                #endregion

                //so now let's 
                ExposureReport.Excel.GenerateExcelFile1(exposureReport, reportStation);

                //after the report is built, then if we are auotgenenerating breakouts, then remove them
                if (autoGenerateBreakouts)
                {
                    exposureReport.BreakoutRemoveAll();
                }

                if (autoGenerateSpinOptions)
                {
                    exposureReport.SpinOptionRemoveAll();
                }
            }


            /*************************************************************************/
            /*  Post Process */
            /*************************************************************************/
            public static string PostProcessReports()
            {
                //this will loop through the processed folder, and move all reports in this folder to the user folder and then 
                //send out an email, letting the user know their report is ready

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + "exposure-report-processing\\processed\\";

                Functions.DirectoryCreate(folderPath);

                // Put all file names in root directory into array.
                string[] filesToProcess = System.IO.Directory.GetFiles(folderPath);

                int numberOfReports = 0;

                foreach (string name in filesToProcess)
                {
                    numberOfReports++;

                    string reportFileName = name;
                    // Get Attributes for file.
                    System.IO.FileInfo fileInfo = new System.IO.FileInfo(reportFileName);

                    if ((fileInfo.Extension == ".xls") || (fileInfo.Extension == ".xlsx") || (fileInfo.Extension == ".xlsm"))
                    {
                        string parseName = fileInfo.Name;
                        parseName = Functions.cmm_left(parseName, parseName.Length - 5); //get rid of extentsion
                        parseName = Functions.cmm_replace(parseName, "_report", "");
                        parseName = Functions.cmm_replace(parseName, "_Report", "");
                        int reportID = Functions.cmm_cint(parseName);

                        ResearchAnalystReport exposureReport = new ResearchAnalystReport(reportID);

                        string copyToFolderPath = "";
                        string copyToFullPath = "";

                        copyToFolderPath = Globals.ClientSaveAsPath() + exposureReport.PersonnelID + "\\";
                        Functions.DirectoryCreate(copyToFolderPath);

                        copyToFolderPath = copyToFolderPath += "exposure-report\\";
                        Functions.DirectoryCreate(copyToFolderPath);

                        copyToFolderPath += exposureReport.ResearchAnalystReportID + "\\";
                        Functions.DirectoryCreate(copyToFolderPath);

                        string fileName = Functions.CleanFileName(exposureReport.ReportName);
                        fileName += "_" + Functions.DateTimeStamp() + ".xlsm";

                        copyToFullPath = copyToFolderPath + fileName;
                        Functions.FileCopy(reportFileName, copyToFullPath, true);

                        //let's build the file download
                        #region
                        CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                        downloadLog = CMM.FileDownloadLog.Add(exposureReport.PersonnelID);

                        downloadLog.CriticalMassMediaAppID = ExposureReport.CriticalMassMediaAppID;
                        downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                        downloadLog.FileName = fileName;
                        downloadLog.Update("FileName", downloadLog.FileName);

                        downloadLog.ReportID = exposureReport.ResearchAnalystReportID;
                        downloadLog.Update("ReportID", downloadLog.ReportID);
                        exposureReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD);
                        exposureReport.Update("ReportStatusMessage", "");
                            exposureReport.Update("PersonnelFileDownloadID", downloadLog.PersonnelFileDownloadID);

                        #endregion
                        //don't send email if it's been removed
                        if (string.IsNullOrEmpty(exposureReport.DateRemoved))
                        {
                            //send email to whomever is supposed to be getting the IAC Report
                            //and attach the email;
                            Personnel personnel = new Personnel(exposureReport.PersonnelID);
                            Email email = new Email(Email.CONNECT, 103); //exposuretemplate
                            email.To = personnel.Email;

                            //make updates to subject and message
                            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", exposureReport.ReportName);
                            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", exposureReport.ReportName);
                            email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Exposure Report"));
                            email.CriticalMassMediaAppID = ExposureReport.CriticalMassMediaAppID;
                            email.Send();
                        }
                    }
                    else
                    {
                        try
                        {
                            Functions.FileRemove(fileInfo.FullName);
                        }
                        catch
                        {

                        }
                    }


                }


                string processingFolder = Globals.ClientSaveAsPath() + "exposure-report-processing\\";
                string[] dirs = System.IO.Directory.GetDirectories(processingFolder);
                for (int directoryCounter = 0; directoryCounter < dirs.Length; directoryCounter++)
                {
                    string directoryPath = dirs[directoryCounter];
                    DirectoryInfo directoryInfo = new DirectoryInfo(directoryPath);
                    string directoryName = directoryInfo.Name;
                    int directoryNameNumber = Functions.cmm_cint(directoryName);

                    if (directoryNameNumber > 0)
                    {
                        FileInfo[] fileList = directoryInfo.GetFiles();
                        if (fileList.Length == 0)
                        {
                            Functions.RemoveDirectory(directoryPath);
                        }
                    }
                }

                


                return "";
            }
        }
        //**************************************************************************************//        

        //**************************************************************************************//        
        public class Excel
        {
            public static void GenerateExcelFile1(ResearchAnalystReport exposureReport, ResearchAnalystReport.Station reportStation)
            {

                //create the folder path
                string folderPath = "";                  
                CMM.Station cmmStation = new CMM.Station(reportStation.StationID);

                #region
                try
                {
                    folderPath = Globals.ClientSaveAsPath() + exposureReport.PersonnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += "exposure-report\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += "processing\\";
                    Functions.DirectoryCreate(folderPath);

                    folderPath += exposureReport.ResearchAnalystReportID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    string fileName = cmmStation.StationName + ".xlsm";
                    string fullPath = folderPath + fileName;
                    exposureReport.FullFilePath = fullPath;
                }
                catch
                {
                    exposureReport.ProcessErrorMessage = "There was a problem getting filename information";
                    exposureReport.ProcessSuccess = false;
                    return;

                }
                #endregion
                int rowIndex = 0;
                int columnIndex = 0;
                int rank = 0;

                try
                {

                    //remove the file if already exists
                    CMM.Functions.FileRemove(exposureReport.FullFilePath);

                    //initializer the file
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(exposureReport.FullFilePath, false);

                    cmmExcelFile.FreezeHeader();

                    /******************************/
                    //create styles
                    /******************************/
                    #region
                    cmmExcelFile.CreateStyle("QUINTILE1_CHANGE", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE2_CHANGE", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE3_CHANGE", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE4_CHANGE", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE5_CHANGE", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("GSelectorChange", exposureReport.FontStyleID);
                    cmmExcelFile.CreateStyle("HeaderBlankColumn", exposureReport.FontStyleID);
                    #endregion

                    /******************************/
                    //Header Row
                    /******************************/
                    #region

                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Rnk");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Artist", "Artist");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Title", "Title");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Year", "Year");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "MBSID");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "CRG", "crg");


                    if (exposureReport.ShowTempo)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Tempo");
                    }

                    if (exposureReport.ShowGenre)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre");
                    }

                    if (exposureReport.ShowGenreBroad)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre Broad");
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Tests");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Most Recent\nPOP\nQuintile");

                    //Write Out The Breakouts
                    for (int breakoutCounter = 0; breakoutCounter < exposureReport.BreakoutList.Length; breakoutCounter++)
                    {
                        ResearchAnalystReport.Breakout reportBreakout = exposureReport.BreakoutList[breakoutCounter];
                        BreakoutScale breakoutScale = new BreakoutScale(reportBreakout.BreakoutScaleID);
                        string projectTypeHeader = "C/O";
                        if (reportBreakout.ProjectTypeID == Globals.OMT)
                        {
                            projectTypeHeader = "OMT";
                        }

                        switch (reportBreakout.ColumnType)
                        {
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:

                                //loop through all the projects
                                for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project npgProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                    if (npgProject.ShowScores)
                                    {
                                        BreakoutScale breakoutScale1 = new BreakoutScale(reportBreakout.BreakoutScaleID);
                                        CMM.Project project = npgProject.ProjectInfo;
                                        SalesOrder salesOrder = project.salesOrder;
                                        CMM.Station projectStation = salesOrder.StationInformation;
                                        string writeProjectName = "";
                                        string testDate = "";
                                        if (npgProject.ProjectInfo.salesOrder.ProjectTypeID == Globals.CALLOUT)
                                        {
                                            testDate = CMM.Functions.cmm_date(project.TestDate);
                                            testDate = CMM.Functions.cmm_leadingZeros(CMM.Functions.GetMonthNumber(testDate), 2) + "/" + CMM.Functions.cmm_leadingZeros(CMM.Functions.GetDayOfMonth(testDate), 2) + "/" + CMM.Functions.cmm_right(CMM.Functions.GetYear(testDate), 2);
                                            writeProjectName = projectStation.GetCalls() + "\n" + testDate + "\n" + breakoutScale1.WriteFullName();
                                        }
                                        else
                                        {
                                            testDate = CMM.Functions.cmm_date(project.TestDate);
                                            string testYear = CMM.Functions.cmm_right(CMM.Functions.GetYear(testDate), 2);
                                            string testMonth = CMM.Functions.GetMonthName(CMM.Functions.GetMonthNumber(testDate));
                                            testMonth = Functions.cmm_left(testMonth, 3);
                                            writeProjectName = projectStation.GetCalls() + "\n" + testMonth + testYear + "\n" + breakoutScale1.WriteFullName();
                                        }


                                        columnIndex++;
                                        cmmExcelFile.WriteCellDataHeader(columnIndex, writeProjectName, "", 110);
                                    }
                                }
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                                columnIndex++;
                                string mostRecentScoreHeader = cmmStation.GetCalls() + "\n";
                                mostRecentScoreHeader += "Most Recent Score\n";
                                mostRecentScoreHeader += projectTypeHeader + "\n";
                                mostRecentScoreHeader += breakoutScale.WriteFullName();

                                cmmExcelFile.WriteCellDataHeader(columnIndex, mostRecentScoreHeader, "", 110);
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                                columnIndex++;
                                string averageScoreHeader = cmmStation.GetCalls() + "\n";
                                averageScoreHeader += "Avg Last " + reportBreakout.ShowAverageLastReports + "\n";
                                averageScoreHeader += projectTypeHeader + "\n";
                                averageScoreHeader += breakoutScale.WriteFullName();

                                cmmExcelFile.WriteCellDataHeader(columnIndex, averageScoreHeader, "", 110);
                                break;
                        }
                    }

                    columnIndex++; //add blank column between spins

                    //spin options
                    for (int spinOptionCounter = 0; spinOptionCounter < exposureReport.FinalSpinOptionList.Length; spinOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption spinOption = exposureReport.FinalSpinOptionList[spinOptionCounter];
                        CMM.Station cmmSpinStation = new CMM.Station(spinOption.StationID);

                        columnIndex++;
                        string spinExcelHeader = spinOption.WriteExcelDateExposureOption();
                        cmmExcelFile.WriteCellDataHeader(columnIndex, cmmSpinStation.StationName + "\n" + spinExcelHeader);
                    }

                    #endregion

                    //count how many options/breakouts we want to show we need               
                    for (int songCounter = 0; songCounter < exposureReport.UniqueSongList.Length; songCounter++)
                    {
                        #region
                        NPG.Song npgSong = exposureReport.UniqueSongList[songCounter];

                        rank++;
                        rowIndex++;

                        //rank
                        columnIndex = 0;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, rank, "rank");

                        //artist
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.ArtistName());

                        //title
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.SongTitle);


                        //Year
                        columnIndex++;
                        if (Functions.cmm_isNumeric(npgSong.SongInformation.SongYear))
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(npgSong.SongInformation.SongYear), "Year");
                        }
                        else
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.SongYear, "Year");
                        }

                        //MediabaseSongID
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.MediabaseSongID);

                        //GRC
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.GRC, "crg");

                        //Tempo
                        if (exposureReport.ShowTempo)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.TempoName);
                        }

                        //Genre
                        if (exposureReport.ShowGenre)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.GenreName);

                        }

                        if (exposureReport.ShowGenreBroad)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.BroadGenreName);

                        }

                        //NumberMonitorStations
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.TotalProjectsTested);

                        //Most Recent Quintile
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", npgSong.MostRecentStyleName);


                        //let's do all the breakouts
                        #region
                        for (int breakoutCounter = 0; breakoutCounter <  exposureReport.BreakoutList.Length; breakoutCounter++)
                        {
                            ResearchAnalystReport.Breakout reportBreakout = exposureReport.BreakoutList[breakoutCounter];

                            switch (reportBreakout.ColumnType)
                            {
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                                    #region

                                    //need to loop through the projects to keep things in order
                                    for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                                    {
                                        CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                        NPG.Song[] breakoutProjectSongList = breakoutProject.SongList;

                                        if (breakoutProject.ShowScores)
                                        {
                                            columnIndex++;
                                            NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(breakoutProjectSongList, npgSong.MediabaseSongID);
                                            if (breakoutProjectSong.SongScore >= 0)
                                            {
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, breakoutProjectSong.SongScore, "", breakoutProjectSong.SongScoreStyleName);
                                            }
                                        }
                                    }
                                    #endregion
                                    break;
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                                    #region
                                    columnIndex++;

                                    NPG.Song breakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                                    if (breakoutSong.MostRecentScore >= 0)
                                    {
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, breakoutSong.MostRecentScore, "", breakoutSong.MostRecentStyleName);
                                    }


                                    break;
                                #endregion
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                                    #region
                                    columnIndex++;

                                    NPG.Song averageBreakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                                    if (averageBreakoutSong.AverageScore > 0)
                                    {
                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, averageBreakoutSong.AverageScore, "", "");
                                    }


                                    break;
                                    #endregion
                            }
                        }
                        #endregion

                        //spins
                        columnIndex++; //extra space in between scores and spins



                        //spin options
                        for (int spinOptionCounter = 0; spinOptionCounter < exposureReport.FinalSpinOptionList.Length; spinOptionCounter++)
                        {
                            ResearchAnalystReport.SpinOption spinOption = exposureReport.FinalSpinOptionList[spinOptionCounter];
                            CMM.Song.SpinsToDate[] spinList = spinOption.SongSpinCountList;

                            CMM.Song.SpinsToDate songSpinInformation = CMM.Song.SpinsToDate.FindRecord(spinList, npgSong.MediabaseSongID);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, songSpinInformation.ComputedSpinCount, "", "");
                        }




                        #endregion
                    }

                    //save the file
                    cmmExcelFile.Save();

                    //set the processing essage
                    exposureReport.ProcessSuccess = true;
                }
                catch (Exception ex)
                {
                    Log log = new Log("CMM.ExposureReportExcel.CreateSpreadhseet", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    //
                    exposureReport.ProcessSuccess = false;
                    exposureReport.ProcessErrorMessage = ex.Message;
                }

            }
        }
        //**************************************************************************************//
    }

   

    


}
