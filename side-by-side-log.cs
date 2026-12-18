using System;
using System.Data;

namespace CMM
{
    //global setting for purge setting = 129

    public class SideBySideLog
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 25;
        /*************************************************************************/

        /*************************************************************************/
        public static string UpdateSettings()
        {
            int stepNumber = CMM.Functions.FormDataNumber("SideBySideLogStepNumber");
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            string reportName = Functions.FormData("ReportName");
            CMM.ResearchAnalystReport sideBySideLog = new ResearchAnalystReport(researchAnalystReportID);
            CMM.Personnel personnel = new Personnel(personnelID);
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SideBySideLog.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();
            switch (stepNumber)
            {
                case 1: //report name
                    #region
                    //make sure we have a report name
                    if (string.IsNullOrEmpty(reportName))
                    {                       
                        return JSON.jsonWrite(false, cmmApp.GetHelpText(805));
                    }

                    if (researchAnalystReportID == 0)
                    {
                        sideBySideLog.PersonnelID = personnelID;
                        sideBySideLog.ResearchAnalystReportTypeID = 3; //Side By Side Long
                        sideBySideLog.Add();
                        sideBySideLog.Update("ShowSpotBreaks", 1);
                    }
                    else
                    {
                        //grab the one we are working on
                        sideBySideLog = new ResearchAnalystReport(researchAnalystReportID);
                    }

                    if (sideBySideLog.ResearchAnalystReportID == 0)
                    {
                        return JSON.jsonWrite(false, "There was a problem initializing your Side By Side Report");
                    }
                    //let's update the report name and move on
                    sideBySideLog.Update("ReportName", reportName);
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
               
                case 2: //additional station(s)
                    #region
                    //this is all done via sub forms

                    if (!sideBySideLog.ReportDefaultSettingsInitialized)
                    {
                        sideBySideLog.Update("ReportDefaultSettingsInitialized", 1);
                        sideBySideLog.Update("ProjectsByTypeDate", 7);
                    }

                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
                case 3: //Airplay Log Dates
                    #region
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                //this is all done via sub-forms
                #endregion
                case 4: //Projects
                    #region
                    sideBySideLog.ProjectSettingsUpdate();
                    sideBySideLog.ProjectsUpdateShowOrder();
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;
                case 5: //Breakouts
                    #region
                    //this is all done via-subforms
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion
                case 6: //Spins Information
                    #region
                    //this is all done by sub-forms
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;
                case 7: //Aditional Settingss
                    #region
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);
                    break;
                #endregion;
               
                case 10: //Finsihed
                    #region
                    break;
                    #endregion;
            }


            return JSON.jsonWrite(true, sideBySideLog.ResearchAnalystReportID.ToString());

        }
        /*************************************************************************/

        /*************************************************************************/
        /* Allow Project Types */
        /*************************************************************************/
        #region
        public static bool AllowCallout()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(187));
            return allowProjectType;
        }
        public static bool AllowOMT()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(188));
            return allowProjectType;
        }
        public static bool AllowCustomConsolidatedCallout()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(189));
            return allowProjectType;
        }
        public static bool AllowCustomConsolidatedOMT()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(190));
            return allowProjectType;
        }
        public static bool AllowConsolidatedCallout()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(191));
            return allowProjectType;
        }
        public static bool AllowConsolidatedOMT()
        {
            bool allowProjectType = Functions.cmm_cbool(GlobalSettings.GetValue(192));
            return allowProjectType;
        }
        #endregion

        /*************************************************************************/
        
        /*************************************************************************/

        /*************************************************************************/
        /*  Computing functions for the report
        /*************************************************************************/
        #region
        public static int AverageByTestScoreHourlyRange(CMM.MediabaseAirPlayLogs[] airPlayLogs, int startHour, int endHour, NPG.Song[] songList)
        {
            int numSongs = 0;
            int totalScore = 0;

            //get the songs by the hourly range
            CMM.MediabaseAirPlayLogs[] hourlyAirPlayLogs = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogs, startHour, endHour, true);

            for (int airplayCounter = 0; airplayCounter < hourlyAirPlayLogs.Length; airplayCounter++)
            {
                CMM.MediabaseAirPlayLogs airplayLog = hourlyAirPlayLogs[airplayCounter];

                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(songList, airplayLog.MediabaseSongID);

                if (breakoutProjectSong.SongScore >=0)
                {
                    totalScore += breakoutProjectSong.SongScore;
                    numSongs++;
                }
            }


            double averageScore = Functions.cmm_divide(totalScore, numSongs);
            int averageScoreInt = Functions.cmm_cint(Functions.cmm_round(averageScore));


            return averageScoreInt;
        }
        public static int AverageByMostRecentScoreHourlyRange(CMM.MediabaseAirPlayLogs[] airPlayLogs, int startHour, int endHour, NPG.Song[] songList)
        {
            int numSongs = 0;
            int totalScore = 0;

            //get the songs by the hourly range
            CMM.MediabaseAirPlayLogs[] hourlyAirPlayLogs = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogs, startHour, endHour, true);

            for (int airplayCounter = 0; airplayCounter < hourlyAirPlayLogs.Length; airplayCounter++)
            {
                CMM.MediabaseAirPlayLogs airplayLog = hourlyAirPlayLogs[airplayCounter];

                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(songList, airplayLog.MediabaseSongID);

                if (breakoutProjectSong.MostRecentScore >= 0)
                {
                    totalScore += breakoutProjectSong.MostRecentScore;
                    numSongs++;
                }
            }


            double averageScore = Functions.cmm_divide(totalScore, numSongs);
            int averageScoreInt = Functions.cmm_cint(Functions.cmm_round(averageScore));


            return averageScoreInt;
        }
        public static int AverageByAverageScoreHourlyRange(CMM.MediabaseAirPlayLogs[] airPlayLogs, int startHour, int endHour, NPG.Song[] songList)
        {
            int numSongs = 0;
            int totalScore = 0;

            //get the songs by the hourly range
            CMM.MediabaseAirPlayLogs[] hourlyAirPlayLogs = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogs, startHour, endHour, true);

            for (int airplayCounter = 0; airplayCounter < hourlyAirPlayLogs.Length; airplayCounter++)
            {
                CMM.MediabaseAirPlayLogs airplayLog = hourlyAirPlayLogs[airplayCounter];

                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(songList, airplayLog.MediabaseSongID);

                if (breakoutProjectSong.AverageScore > 0)
                {
                    totalScore += breakoutProjectSong.AverageScore;
                    numSongs++;
                }
            }


            double averageScore = Functions.cmm_divide(totalScore, numSongs);
            int averageScoreInt = Functions.cmm_cint(Functions.cmm_round(averageScore));


            return averageScoreInt;
        }
        public static double AverageByTAASCoreHourlyRange(CMM.MediabaseAirPlayLogs[] airPlayLogs, int startHour, int endHour, NPG.Song[] songList)
        {
            int numSongs = 0;
            double totalTAA = 0;

            //get the songs by the hourly range
            CMM.MediabaseAirPlayLogs[] hourlyAirPlayLogs = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogs, startHour, endHour, true);

            for (int airplayCounter = 0; airplayCounter < hourlyAirPlayLogs.Length; airplayCounter++)
            {
                CMM.MediabaseAirPlayLogs airplayLog = hourlyAirPlayLogs[airplayCounter];

                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(songList, airplayLog.MediabaseSongID);

                if (breakoutProjectSong.TAAScore > 0)
                {
                    totalTAA += breakoutProjectSong.TAAScore;
                    numSongs++;
                }
            }


            double averageScore = Functions.cmm_divide(totalTAA, numSongs);
            // double averageScoreDouble = Functions.cmm_round(averageScore, 3);


            return averageScore;
        }
        public static double AverageByTAASCoreHourlyRangeV2(CMM.MediabaseAirPlayLogs[] airPlayLogs, int startHour, int endHour, NPG.Song[] songList)
        {
            int numSongs = 0;
            double totalTAA = 0;

            //get the songs by the hourly range
            CMM.MediabaseAirPlayLogs[] hourlyAirPlayLogs = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogs, startHour, endHour, true);

            for (int airplayCounter = 0; airplayCounter < hourlyAirPlayLogs.Length; airplayCounter++)
            {
                CMM.MediabaseAirPlayLogs airplayLog = hourlyAirPlayLogs[airplayCounter];

                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(songList, airplayLog.MediabaseSongID);

                if (breakoutProjectSong.TAAScore > 0)
                {
                    totalTAA += breakoutProjectSong.TAAScore;
                    numSongs++;
                }
            }


            double averageScore = Functions.cmm_divide(totalTAA, numSongs);
            // double averageScoreDouble = Functions.cmm_round(averageScore, 3);


            return averageScore;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* Email
        /*************************************************************************/
        #region
        public static void SendReportErrorEmail(ResearchAnalystReport researchAnalystReport)
        {
            //the email template to work with
            Email errorEmail = new Email(Email.CONNECT, 122); //side by side error;

           // get the user to send the email to
            Personnel personnel = new Personnel(researchAnalystReport.PersonnelID);

            errorEmail.EmailRequestID = 145;
            errorEmail.To = Globals.MASTER_EMAIL;
            errorEmail.Subject = Functions.cmm_replace(errorEmail.Subject, "[REPORT_NAME]", researchAnalystReport.ReportName);
            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[REPORT_NAME]", researchAnalystReport.ReportName);
            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[REPORT_ID]", researchAnalystReport.ResearchAnalystReportID);
            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[USER_NAME]", personnel.Name);
            errorEmail.Message = Functions.cmm_replace(errorEmail.Message, "[ERROR_MESSAGE]", researchAnalystReport.ReportStatusMessage);
            errorEmail.CriticalMassMediaAppID = SideBySideLog.CriticalMassMediaAppID;
            errorEmail.Send();
        }
        public static void SendReportEmail(ResearchAnalystReport sideBySideLog)
        {
            //build the new email
            Email email = new Email(Email.CONNECT, 102); //side by side

            //and who to send it to
            Personnel personnel = new Personnel(sideBySideLog.PersonnelID);

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", sideBySideLog.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", sideBySideLog.ReportName);
            email.To = personnel.Email;

            //get the download log
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(sideBySideLog.PersonnelFileDownloadID);
            email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Side By Side Log"));
            email.CriticalMassMediaAppID = SideBySideLog.CriticalMassMediaAppID;
            email.Send();           
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SideBySideLog.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion
            
            
            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.SideBySideLogAllAccess))
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "SideBySideLog.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-station-list");
                data.AddParam("@AllowCallout", CMM.Functions.CBoolToNumber(SideBySideLog.AllowCallout()));
                data.AddParam("@AllowOMT", CMM.Functions.CBoolToNumber(SideBySideLog.AllowOMT()));
                data.AddParam("@AllowCustomConsolidatedCallout", CMM.Functions.CBoolToNumber(SideBySideLog.AllowCustomConsolidatedCallout()));
                data.AddParam("@AllowCustomConsolidatedOMT", CMM.Functions.CBoolToNumber(SideBySideLog.AllowCustomConsolidatedOMT()));
                data.AddParam("@AllowConsolidatedCallout", CMM.Functions.CBoolToNumber(SideBySideLog.AllowConsolidatedCallout()));
                data.AddParam("@AllowConsolidatedOMT", CMM.Functions.CBoolToNumber(SideBySideLog.AllowConsolidatedOMT()));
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
            CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.SideBySideLogAllAccess);

            //return the list
            return filteredStationList;
        }
     
        #endregion
        /*************************************************************************/


        public class GenerateReport
        {
            /*************************************************************************/
            /*  Process Report Setting */
            /*************************************************************************/
            public static void Build(int researchAnalystReportID, bool validateSpinsDate)
            {
                ResearchAnalystReport sideBySideLog = new ResearchAnalystReport(researchAnalystReportID);
                ProcessReport(sideBySideLog, validateSpinsDate);
                ResearchAnalystReport.Update(researchAnalystReportID, "ProcessStartTime", "");

                if (sideBySideLog.ProcessSuccess)
                {
                    sideBySideLog.Update("FrequencyLastRunDate", "getdate()");
                    sideBySideLog.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                    sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD);

                    //let's build the file download
                    #region
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(sideBySideLog.PersonnelID);
                    downloadLog.FileName = sideBySideLog.FileName;

                    downloadLog.CriticalMassMediaAppID = SideBySideLog.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.Update("FileName", downloadLog.FileName);
                    downloadLog.ReportID = sideBySideLog.ResearchAnalystReportID;
                    downloadLog.Update("ReportID", downloadLog.ReportID);

                    sideBySideLog.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    sideBySideLog.Update("PersonnelFileDownloadID", sideBySideLog.PersonnelFileDownloadID);


                    //turn of the Create Now process
                    sideBySideLog.Update("FrequencyTypeCreateNow", 0);
                    
                    //compute the next run date
                    ResearchAnalystReport.ComputeNextRunDate(sideBySideLog.ResearchAnalystReportID, true);

                    //send out the email that it's finished
                    SideBySideLog.SendReportEmail(sideBySideLog);
                    #endregion
                }
                else
                {
                    sideBySideLog.ReportStatusMessage = sideBySideLog.ProcessErrorMessage;
                    sideBySideLog.Update("ReportStatusMessage", sideBySideLog.ProcessErrorMessage);

                    if (sideBySideLog.ProcessSendEmail)
                    {
                        sideBySideLog.ReportStatus = CMM.ReportStatus.REPORT_STATUS_ERROR;
                        sideBySideLog.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_ERROR); //Errorr

                        SideBySideLog.SendReportErrorEmail(sideBySideLog);
                    }
                }
            }
            private static void ProcessReport(ResearchAnalystReport sideBySideLog, bool validateSpinsDates)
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
                sideBySideLog.UpdateProcessingStatus("Initializing..", stepNumber, totalNumSteps);
                sideBySideLog.SetReportStatus();

                //-----------------------------------------------------------------------------------------
                //Setup the file name and folder
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Setup File Information..", stepNumber, totalNumSteps);
                sideBySideLog.GetFullPath();
                if (!sideBySideLog.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //Clear out the Music Point Matching Table
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Clear out the Music Point Matching Table..", stepNumber, totalNumSteps);
                sideBySideLog.MusicPointMappingTableClear();
                #endregion

                //-----------------------------------------------------------------------------------------
                //this will run all the processes and return the step number
                //-----------------------------------------------------------------------------------------
                stepNumber = sideBySideLog.GenerateReportProcesses(validateSpinsDates, stepNumber, totalNumSteps);

                //-----------------------------------------------------------------------------------------
                //now do some SxS Log specific things
                //-----------------------------------------------------------------------------------------
                
                //-----------------------------------------------------------------------------------------
                //Remove Hourly Parts
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Remove Hourly Parts..", stepNumber, totalNumSteps);
                sideBySideLog.RemoveHourlyParts();
                if (!sideBySideLog.ProcessSuccess)
                {
                    return;
                }
                #endregion

                //-----------------------------------------------------------------------------------------
                //  ShowGSelectorSchedule and remove hourly parts
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Update GSelector Scheduler..", stepNumber, totalNumSteps);
                sideBySideLog.SetGSelectorSchedulerLog(); //DION??
                #endregion

                //-----------------------------------------------------------------------------------------
                //Remove Breakouts
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Remove Songs With No Scores (If Applicable)..", stepNumber, totalNumSteps);
                sideBySideLog.RemoveSongsWithOutBreakout();
                if (!sideBySideLog.ProcessSuccess)
                {
                    return;
                }
                #endregion


                //-----------------------------------------------------------------------------------------
                //so far so good, let's create the excel version of the report
                //-----------------------------------------------------------------------------------------
                #region
                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Creating Excel Sheet..", stepNumber, totalNumSteps);
                SideBySideLog.Excel.GenerateExcelFile(sideBySideLog);
                if (!sideBySideLog.ProcessSuccess)
                {
                    return;
                }
                #endregion

                stepNumber++;
                sideBySideLog.UpdateProcessingStatus("Report Complete", stepNumber, totalNumSteps, false);
                sideBySideLog.ProcessSuccess = true;
                sideBySideLog.ProcessErrorMessage = "good";

                
            }
            /*************************************************************************/


        }
        /*************************************************************************/
        /*************************************************************************/
        public class API
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 69;
            /*************************************************************************/

            public static void ProcessReports()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SideBySideLog.API.CriticalMassMediaAppID);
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
                int purgeWeeks = Functions.cmm_cint(GlobalSettings.GetValue(129)); //SBS Purge
                ResearchAnalystReport.PurgeReports(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG, purgeWeeks);

                #endregion

                /********************************************************/
                /* Get the reports */
                /********************************************************/
                cmmApp.CurrentProcessingMessage = "Getting reports to process....";
                cmmApp.UpdateProcessingLog();
                ResearchAnalystReport[] sideBySideReportList = ResearchAnalystReport.ListToProcess(ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG);

                /********************************************************/
                //let's loop through all the reports and mark them as being created
                int queueCounter = 0;
                for (int counter = 0; counter < sideBySideReportList.Length; counter++)
                {
                    queueCounter++;
                    ResearchAnalystReport report = sideBySideReportList[counter];
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_IN_QUEUE); //being created
                    report.Update("PersonnelFileDownloadID", 0);
                }

                /********************************************************/
                /* close the processing log */
                /********************************************************/
                cmmApp.TagFinishedProcess();
                cmmApp.CurrentProcessingMessage = "Completed - Loaded " + sideBySideReportList.Length + " report(s) to run";
                cmmApp.UpdateProcessingLog(true, true);

                //now begin creating each one
                for (int counter = 0; counter < sideBySideReportList.Length; counter++)
                {
                    //get the side by side to work with
                    ResearchAnalystReport sideBySideLog = sideBySideReportList[counter];
                    CMM.Personnel personnel = new Personnel(sideBySideLog.PersonnelID);

                    #region
                    //now we will run a log for each one, to make sure the process hasn't stopped 
                    cmmApp = new CriticalMassMediaApp(SideBySideLog.CriticalMassMediaAppID);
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
                    cmmApp.CurrentProcessingMessage = "Begin Processing: ReportID: " + sideBySideLog.ResearchAnalystReportID + " for " + personnel.Name + "....";
                    cmmApp.UpdateProcessingLog();
                    #endregion

                    //now attempt to generate the report
                    SideBySideLog.GenerateReport.Build(sideBySideLog.ResearchAnalystReportID, true);

                    cmmApp.TagFinishedProcess();
                    cmmApp.CurrentProcessingMessage = "Completed";
                    cmmApp.UpdateProcessingLog(true, true);

                }
            }
        }
        /*************************************************************************/
        /*************************************************************************/
        public class Excel
        {
            public static void GenerateExcelFile(ResearchAnalystReport sideBySideLog)
            {
                try
               {
                    int rowIndex = 0;
                    int columnIndex = 0;
                    int maxColumns = 0;
                    int worksheetCounter = -1;

                    CMM.CMMExcel cmmExcelFile = new CMMExcel(sideBySideLog.FullFilePath, false, sideBySideLog.FontStyleID);

                    string writeData = "";
                    cmmExcelFile.SetZoom(sideBySideLog.ZoomPercentage);
                    /******************************/
                    //create styles
                    /******************************/
                    #region
                    cmmExcelFile.CreateStyle("SBS_GOLD_CENTER", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("SBS_BLACK_CENTER", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE1_CHANGE", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE2_CHANGE", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE3_CHANGE", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE4_CHANGE", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE5_CHANGE", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("GSelectorChange", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("HeaderBlankColumn", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("ScheduleLog", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("SBS_SPOT_BREAK", sideBySideLog.FontStyleID);
                    cmmExcelFile.CreateStyle("SBS_SPOT_BREAK_SAME_FONT", sideBySideLog.FontStyleID);
                    
                    #endregion

                    //now let's create each tab
                    for (int tabCounter = 0; tabCounter < sideBySideLog.AirplayLogs.Length; tabCounter++)
                    {
                        //get the sheet to work with
                        ResearchAnalystReport.AirplayLog airplayLog = sideBySideLog.AirplayLogs[tabCounter];
                        
                        //variable to keep track of the first station in the airplay log
                        int initialStationID = 0;

                        //let' compute the DayPart
                        #region
                        sideBySideLog.ComputeHourlyParts(airplayLog);
                        #endregion

                        //make sure we have a valid tab name
                        #region
                        string tabName = airplayLog.TabName;
                        if (string.IsNullOrEmpty(tabName))
                        {
                            tabName = "SBS Log";
                            airplayLog.Update("TabName", tabName);
                        }
                        if (sideBySideLog.AirplayLogs.Length > 1)
                        {
                            tabName = (tabCounter + 1) + " - " + tabName;
                        }
                        #endregion

                        /***************************************************************************/
                        //keep track of worksheet/tabs and create new tab/worksheet
                        /***************************************************************************/
                        worksheetCounter++;
                        cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                        cmmExcelFile.FreezePane(1, 4); //freeze

                        /******************************/
                        //Build Header Row
                        /******************************/
                        #region
                        rowIndex = 0; //Tag the first row
                        columnIndex = -1; //start at -1 so we can increment to zero

                        /*********************************************************************/
                        //loop and get each station in the list and write out the headers
                        /*********************************************************************/
                        for (int airplayStationCounter = 0; airplayStationCounter < airplayLog.StationList.Length; airplayStationCounter++)
                        {
                            ResearchAnalystReport.AirplayLogStation airplayStation = airplayLog.StationList[airplayStationCounter];
                            CMM.Station cmmStation = airplayStation.StationInformation; //easy reference

                            //track the first initial station
                            if (initialStationID == 0)
                            {
                                initialStationID = cmmStation.StationID;
                            }
                            
                            //track where this column starts for this log
                            airplayStation.StartLogColumn = columnIndex;

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteAirplayLogDateHeader(sideBySideLog, cmmExcelFile, columnIndex, cmmStation.StationName, Functions.cmm_date(airplayStation.AirplayLogDate));

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTitleHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereHeader(sideBySideLog, cmmExcelFile, columnIndex, "");
                            
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereBroadHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupHeader(sideBySideLog, cmmExcelFile, columnIndex, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorHeadersV2(sideBySideLog, cmmExcelFile, columnIndex, 0);

                            //only the first record gets these
                            if (airplayStationCounter == 0)
                            {
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteScheduleActualPlayLogHeader(sideBySideLog, cmmExcelFile, columnIndex, airplayStation);
                            }

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAAHeaders(sideBySideLog, cmmExcelFile, columnIndex, 0);

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBreakoutHeader(sideBySideLog, cmmExcelFile, rowIndex, columnIndex, 0, "");

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionAllHeaders(sideBySideLog, cmmExcelFile, rowIndex, columnIndex, 0);

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakWeekHeaders(sideBySideLog, cmmExcelFile, columnIndex);

                            if (maxColumns < columnIndex)
                            {
                                maxColumns = columnIndex;
                            }

                            //set the row height of th header row
                            cmmExcelFile.RowHeight(0, 100);
                        }
                        #endregion

                        /*********************************************************************/
                        //Now loop through each station, and write out the play logs
                        /*********************************************************************/
                        for (int airplayStationCounter = 0; airplayStationCounter < airplayLog.StationList.Length; airplayStationCounter++)
                        {
                            //Get the station to work with and reset the row index back to 0 (0 is header row so first increment will be 1)
                            ResearchAnalystReport.AirplayLogStation airplayStation = airplayLog.StationList[airplayStationCounter];
                            CMM.MediabaseAirPlayLogs[] airPlayLogList = airplayStation.DailyLog;
                            rowIndex = 0; //Tag the first row

                            //loop through each hourly counter and then see if we want to show it based on settings
                            for (int hourlyCounter = 0; hourlyCounter < sideBySideLog.MaxSongsInHourlyPart.Length; hourlyCounter++)
                            {
                                //let's decid if we want to show this hour
                                bool showHourlyData = sideBySideLog.ShowHourlyDayPart(hourlyCounter);
                                int numStationSongsInHourlyPart = CMM.MediabaseAirPlayLogs.SongCountByHourly(airPlayLogList, hourlyCounter, hourlyCounter);
                                int numStationSongsInHourlyPartWithOutSpotBreaks = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airPlayLogList, hourlyCounter, hourlyCounter);

                                //Get the text for the current hour to work with
                                string hourlyText = Functions.HourlyName(hourlyCounter); 

                                if (showHourlyData)
                                {
                                    //get a list of the songs in the log for this hour
                                    CMM.MediabaseAirPlayLogs[] hourlyAirplayLogList = CMM.MediabaseAirPlayLogs.AirplayLogsByHour(airPlayLogList, hourlyCounter, hourlyCounter, true);

                                    //write all the songs during that daypart for the the current station
                                    for (int airplayLogCounter = 0; airplayLogCounter < hourlyAirplayLogList.Length; airplayLogCounter++)
                                    {
                                        #region
                                        //get reference to the log
                                        CMM.MediabaseAirPlayLogs airplayLogRecord = hourlyAirplayLogList[airplayLogCounter];


                                        columnIndex = airplayStation.StartLogColumn; //get the column to start at
                                        rowIndex++; //start new row

                                        if (!airplayLogRecord.SpotBreak)
                                        {
                                            //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                                            NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(sideBySideLog.UniqueSongList, airplayLogRecord.MediabaseSongID);

                                            //write out the row starting tat the station column


                                            //LogTime                                         
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteLogTimeCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, airplayLogRecord.MonitorDateTime);

                                            //Artist
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistNameCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //Title
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongTitleCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //MBSID
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //Year
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //CRG
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //tempo
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //genre
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //genre
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //ShowRecordLabel
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            //ShowRecordLabelGroup
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex,"");

                                            //gselector settings
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorAllValuesCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, 0, "");

                                            //only the first record gets these
                                            if (airplayStationCounter == 0)
                                            {
                                                //Actual/scheudle order
                                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteScheduleActualPlayLogCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, airplayStation, airplayLogRecord, "");
                                            }

                                            //TAA information
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAACell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, 0, "");

                                            //breakout information
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBreakoutCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, "");

                                            //spin options
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, 0, "");

                                            //peak
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakValueCell(sideBySideLog, cmmExcelFile, npgSong, rowIndex, columnIndex, "");
                                        }
                                        else
                                        {
                                            string spotBreakStyle = "SBS_SPOT_BREAK";
                                            string spotBreakSameFontStyle = "SBS_SPOT_BREAK_SAME_FONT";
                                            string spotBreakWrite = "Spot Break";
                                            string spotBreakDuration = airplayLogRecord.SpotBreakWriteDuration();

                                            //LogTime                                         
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteLogTimeCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, airplayLogRecord.MonitorDateTime, spotBreakStyle);

                                            //Artist
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpotBreakCell(sideBySideLog, cmmExcelFile, spotBreakWrite, rowIndex, columnIndex, spotBreakStyle);

                                            //Title
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpotBreakCell(sideBySideLog, cmmExcelFile, spotBreakDuration, rowIndex, columnIndex, spotBreakStyle);

                                            //MBSID
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpotBreakCell(sideBySideLog, cmmExcelFile, "", rowIndex, columnIndex, spotBreakStyle);

                                            //Year
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpotBreakCell(sideBySideLog, cmmExcelFile, "", rowIndex, columnIndex, spotBreakStyle);

                                            //CRG
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //tempo
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //genre
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //genre
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //ShowRecordLabel
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //ShowRecordLabelGroup
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakStyle);

                                            //gselector settings
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorAllValuesCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, 0, spotBreakStyle);


                                            //only the first record gets these
                                            if (airplayStationCounter == 0)
                                            {

                                                //Actual/scheudle order
                                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteScheduleActualPlayLogCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, airplayStation, airplayLogRecord, spotBreakStyle);
                                            }

                                            //TAA information
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAACell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, 0, spotBreakSameFontStyle);

                                            //breakout information
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBreakoutCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakSameFontStyle);

                                            //spin options
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, 0, spotBreakSameFontStyle);

                                            //peak
                                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakValueCell(sideBySideLog, cmmExcelFile, null, rowIndex, columnIndex, spotBreakSameFontStyle);

                                        }
                                        #endregion
                                    }

                                    //for any extra songs that might have plaed in the dtime frae
                                    if (numStationSongsInHourlyPart < sideBySideLog.MaxSongsInHourlyPart[hourlyCounter])
                                    {
                                        int startPoint = numStationSongsInHourlyPart + 1;
                                        for (int extraRow = startPoint; extraRow <= sideBySideLog.MaxSongsInHourlyPart[hourlyCounter]; extraRow++)
                                        {
                                            rowIndex++;
                                        }

                                    }

                                    /****************************************************************/
                                    //hourlypart summary row
                                    /****************************************************************/
                                    #region
                                    rowIndex++;
                                    columnIndex = airplayStation.StartLogColumn + 1;

                                    //make all the summary rows the summary row color with no data
                                    CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRowBlock(cmmExcelFile, rowIndex, columnIndex, maxColumns, "");

                                    //now write the summary
                                    writeData = hourlyText + ": " + numStationSongsInHourlyPartWithOutSpotBreaks + " Played";
                                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRow(cmmExcelFile, rowIndex, columnIndex, writeData);

                                    //need to move two columns over
                                    columnIndex++;
                                    columnIndex++;
                                    CMM.ResearchAnalystReport.ExcelHelp.WriteCRGSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, columnIndex, hourlyCounter, hourlyCounter, airPlayLogList);

                                    CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideTAAASummaryRow(sideBySideLog, cmmExcelFile, rowIndex, hourlyCounter, hourlyCounter, airPlayLogList);
                                    
                                    CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideBreakoutSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, hourlyCounter, hourlyCounter, airPlayLogList);

                                    #endregion
                                }
                            }

                            //do final summary after hourly 23
                            #region

                            //6am-mid
                            #region
                            rowIndex++;
                            columnIndex = airplayStation.StartLogColumn + 1;
                            int songCounter6amMid = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airPlayLogList, 6, 23);

                            //make all the summary rows the summary row color with no data
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRowBlock(cmmExcelFile, rowIndex, columnIndex, maxColumns, "");

                            //write out summary
                            writeData = "6AM-MID " + songCounter6amMid + " Played";
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRow(cmmExcelFile, rowIndex, columnIndex, writeData);


                            columnIndex++;
                            columnIndex++;
                            CMM.ResearchAnalystReport.ExcelHelp.WriteCRGSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, columnIndex, 6, 23, airPlayLogList);
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideTAAASummaryRow(sideBySideLog, cmmExcelFile, rowIndex, 6, 23, airPlayLogList);
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideBreakoutSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, 6, 23, airPlayLogList);
                            
                            #endregion

                            //6am-7pm
                            #region
                            rowIndex++;
                            columnIndex = airplayStation.StartLogColumn + 1;
                            int songCounter6am7pm = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airPlayLogList, 6, 19);

                            //make all the summary rows the summary row color with no data
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRowBlock(cmmExcelFile, rowIndex, columnIndex, maxColumns, "");

                            //write out summary
                            writeData = "6AM-7PM " + songCounter6am7pm + " Played";
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRow(cmmExcelFile, rowIndex, columnIndex, writeData);

                            columnIndex++;
                            columnIndex++;
                            CMM.ResearchAnalystReport.ExcelHelp.WriteCRGSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, columnIndex, 6, 19, airPlayLogList);
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideTAAASummaryRow(sideBySideLog, cmmExcelFile, rowIndex, 6, 19, airPlayLogList);
                            CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideBreakoutSummaryRow(sideBySideLog, cmmExcelFile, rowIndex, 6, 19, airPlayLogList);
                            #endregion

                            cmmExcelFile.Save();

                            #endregion
                        }
                    }

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateSchedulerLog(sideBySideLog, cmmExcelFile, worksheetCounter);

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateGSelectorLog(sideBySideLog, cmmExcelFile, worksheetCounter);

                    //9.6.26
                    if (sideBySideLog.IncludeGSelectorFullReport)
                    {
                        //create the GSelector Log
                        worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateGSelectorHoldLog(sideBySideLog, cmmExcelFile, worksheetCounter);
                    }

                    //create the Widget Tabs
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateWidgetTabs(sideBySideLog, cmmExcelFile, worksheetCounter);

                    //create the Notes Tab
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateNotesTab(sideBySideLog, cmmExcelFile, worksheetCounter, "");


                    cmmExcelFile.Save();

                }

               catch (Exception ex)
               {
                  sideBySideLog.ProcessSuccess = false;
                    sideBySideLog.ProcessErrorMessage = "There was a problem creating the excel file: " + ex.Message;
                }
            }
        }
       
    }
}
