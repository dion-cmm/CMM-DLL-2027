using System;
using System.IO;

namespace CMM
{
    public class AirplayLog
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 3;
        /*************************************************************************/
         
        /*******************************************************************************************************/
        public AirplayLog() { }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static string UpdateSettings()
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AirplayLog.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int stepNumber = CMM.Functions.FormDataNumber("AirplayLogStepNumber");

            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            CMM.ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);

            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            CMM.Personnel personnel = new Personnel(personnelID);

            report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

            switch (stepNumber)
            {
                case 1: //report name
                    #region
                    string reportName = Functions.FormData("ReportName");
                    //make sure we have a report name
                    if (string.IsNullOrEmpty(reportName))
                    {
                        return JSON.jsonWrite(false, cmmApp.GetHelpText(2565));
                    }

                    if (researchAnalystReportID == 0)
                    {
                        report.PersonnelID = personnelID;
                        report.ResearchAnalystReportTypeID = ResearchAnalystReport.RESEARCH_ANALYST_AIRPLAY_LOG;
                        report.Add();
                    }
                    else
                    {
                        //grab the one we are working on
                        report = new ResearchAnalystReport(researchAnalystReportID);
                    }

                    if (report.ResearchAnalystReportID == 0)
                    {
                        return JSON.jsonWrite(false, "There was a problem initializing your Side By Side Report");
                    }
                    //let's update the report name and move on
                    report.Update("ReportName", reportName);
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_CONFIGURE_REPORT);

                    break;
                #endregion
                case 5: //Additional Options
                  
                    report.IncludeIndividualStationTabs = CMM.Functions.FormDataBool("IncludeIndividualStationTabs");
                    report.Update("IncludeIndividualStationTabs", report.IncludeIndividualStationTabs);

                    report.AirplayCreateSummaryTab = CMM.Functions.FormDataBool("AirplayCreateSummaryTab");
                    report.Update("AirplayCreateSummaryTab", report.AirplayCreateSummaryTab);
                    break;
                case 6: //save settings
                    report.SaveReport = CMM.Functions.FormDataBool("SaveReport");

                    report.Update("SaveReport", report.SaveReport);
                    report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);

                    break;
               
                case 11: //Finsihed
                    #region
                    break;
                    #endregion;
            }


            return JSON.jsonWrite(true, report.ResearchAnalystReportID.ToString());

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(AirplayLog.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if ((personnel.GlobalAccess) || (personnel.AirplayLogAccess))
            {
                return true;
            }

            return false;
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /*  Log Processing
        /*******************************************************************************************************/
        public static string LogFilePath(string folderName)
        {
            string fullLogFilePath = "";// ProjectSpinsUploadPath();
            fullLogFilePath += folderName + "\\";
            Functions.DirectoryCreate(fullLogFilePath);

            //add the log folder
            fullLogFilePath += "log\\";
            Functions.DirectoryCreate(fullLogFilePath);

            fullLogFilePath += "log.txt";

            return fullLogFilePath;

        }
        public static void WriteLogFile(string folderName, string writeText)
        {
            string fullLogFilePath = LogFilePath(folderName);

            using (StreamWriter outputFile = new StreamWriter(fullLogFilePath, true))
                outputFile.WriteLine(DateTime.Now.ToString() + ": " + writeText);
        }
        public static string ReadLogFile(string folderName)
        {
            string fullLogFilePath = LogFilePath(folderName);
            return Functions.cmm_text(Functions.cmm_readFile(fullLogFilePath));

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static void CleanFolders(int personnelID)
        {

            //djr 8.25.18 - look at the folders and delete and folders older than 2 days older
            string mainFolderPath = ProcessingFolder(personnelID);
            DateTime currentTime = DateTime.Now;
            currentTime = currentTime.AddDays(-2); //subtract two days

            // Make a reference to a directory.
            DirectoryInfo mainDirectory = new DirectoryInfo(mainFolderPath);

            // Get a reference to each directory in that directory.
            DirectoryInfo[] directoryList = mainDirectory.GetDirectories();
            for (int counter = 0; counter < directoryList.Length; counter++)
            {
                DirectoryInfo directory = directoryList[counter];

                try
                {
                    if (directory.CreationTime < currentTime)
                    {

                        directory.Delete(true);
                    }
                }
                finally
                {

                }

            }

        }           
        /*******************************************************************************************************/



        public static string ProcessingFolder(int personnelID)
        {
            string folderName = Globals.ClientSaveAsPath() + personnelID + "\\";
            Functions.DirectoryCreate(folderName);

            folderName += "AirPlayLog\\";
            Functions.DirectoryCreate(folderName);

            return folderName;

        }
        /*******************************************************************************************************/


        /***********************************************************************************************/
        public static string SaveAndCreateReport()
        {
            ResearchAnalystReport airplayLogReport = new ResearchAnalystReport();
            int researchAnalystReportID = Functions.FormDataNumber("ResearchAnalystReportID");
            airplayLogReport = new ResearchAnalystReport(researchAnalystReportID);

            airplayLogReport.SaveReport = Functions.FormDataBool("SaveReport");
            airplayLogReport.Update("SaveReport", airplayLogReport.SaveReport);

            airplayLogReport.SendEmailWhenComplete = Functions.FormDataBool("SendEmailWhenComplete");
            airplayLogReport.Update("SendEmailWhenComplete", airplayLogReport.SendEmailWhenComplete);

            return AirplayLog.GenerateReport.Build(airplayLogReport.ResearchAnalystReportID);
        }              
        public static void SendReportEmail(ResearchAnalystReport airPlayLogReport)
        {
            //build the new email
            Email email = new Email(Email.CONNECT, 138); //airplay log

            //and who to send it to
            Personnel personnel = new Personnel(airPlayLogReport.PersonnelID);

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", airPlayLogReport.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", airPlayLogReport.ReportName);
            email.To = personnel.Email;
            email.CriticalMassMediaAppID = AirplayLog.CriticalMassMediaAppID;

            //get the download log
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(airPlayLogReport.PersonnelFileDownloadID);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Airplay Log"));
            email.Send();

        }
        /*******************************************************************************************************/

        //**************************************************************************************//        
        //**************************************************************************************//        
        public class GenerateReport
        {
            public static string Build(int researchAnalystReportID)
            {
                ResearchAnalystReport airPlayLogReport = new ResearchAnalystReport(researchAnalystReportID);
                 Build(airPlayLogReport);

                //check the status of the generated report
                if (airPlayLogReport.ProcessSuccess)
                {
                    airPlayLogReport.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                    airPlayLogReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD); 
                    airPlayLogReport.Update("FrequencyLastRunDate", "getdate()");
                    //turn of the Create Now process
                    airPlayLogReport.Update("FrequencyTypeCreateNow", 0);

                    #region
                    CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                    downloadLog = CMM.FileDownloadLog.Add(airPlayLogReport.PersonnelID);

                    downloadLog.CriticalMassMediaAppID = AirplayLog.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    downloadLog.FileName = airPlayLogReport.FileName;
                    downloadLog.Update("FileName", downloadLog.FileName);
                    downloadLog.ReportID = airPlayLogReport.ResearchAnalystReportID;
                    downloadLog.Update("ReportID", downloadLog.ReportID);


                    airPlayLogReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    airPlayLogReport.Update("PersonnelFileDownloadID", airPlayLogReport.PersonnelFileDownloadID);
                    #endregion


                    //send out the email that it's finished

                    if (airPlayLogReport.SendEmailWhenComplete)
                    {
                        AirplayLog.SendReportEmail(airPlayLogReport);
                    }

                    return JSON.jsonWrite(true, airPlayLogReport.PersonnelFileDownloadID.ToString());
                }
                else
                {
                    return JSON.jsonWrite(false, airPlayLogReport.ProcessErrorMessage);
                }
            }
            private static void Build(ResearchAnalystReport airPlayLogReport, bool validateSpinsDates = true)
            {
                int stepNumber = 0;
                int totalNumSteps = 30;
                try
                {
                    //-----------------------------------------------------------------------------------------
                    //check if we can process
                    //-----------------------------------------------------------------------------------------
                    #region
                    CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(AirplayLog.CriticalMassMediaAppID);
                    cmmProcessingApp.UpdateLastAccessed();
                    cmmProcessingApp.TagStartingProcess();

                    //initialize the processing status
                    airPlayLogReport.ProcessSuccess = true;

                    //if we don't allow processing then abort
                    if (!cmmProcessingApp.AllowProcessing())
                    {
                        cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                        cmmProcessingApp.UpdateProcessingLog();
                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                        airPlayLogReport.ProcessSuccess = false;

                        return;
                    }
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //clean old folders
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    airPlayLogReport.UpdateProcessingStatus("Cleaning Folders..", stepNumber, totalNumSteps);
                    CleanFolders(airPlayLogReport.PersonnelID);
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //set report status and initialize
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    airPlayLogReport.UpdateProcessingStatus("Initializing..", stepNumber, totalNumSteps);
                    airPlayLogReport.SetReportStatus();
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //Setup the file name and folder
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    airPlayLogReport.UpdateProcessingStatus("Setup File Information..", stepNumber, totalNumSteps);
                    airPlayLogReport.GetFullPath();
                    if (!airPlayLogReport.ProcessSuccess)
                    {
                        return;
                    }
                    #endregion


                    //-----------------------------------------------------------------------------------------
                    //this will run all the processes and return the step number
                    //-----------------------------------------------------------------------------------------
                    stepNumber = airPlayLogReport.GenerateReportProcesses(validateSpinsDates, stepNumber, totalNumSteps);

                    //-----------------------------------------------------------------------------------------
                    //now we have the information, let's built the file 
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    airPlayLogReport.UpdateProcessingStatus("Creating Excel Sheet..", stepNumber, totalNumSteps);
                    CMM.AirplayLog.Excel.GenerateExcelFile(airPlayLogReport);

                    if (airPlayLogReport.ProcessSuccess)
                    {
                        stepNumber++;
                        airPlayLogReport.UpdateProcessingStatus("Report Complete", stepNumber, totalNumSteps, false);
                        airPlayLogReport.ProcessSuccess = true;
                        airPlayLogReport.ProcessErrorMessage = "good";



                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.CurrentProcessingMessage = "Completed";
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                    }

                    #endregion


                }
                catch (Exception ex)
                {
                    airPlayLogReport.ProcessSuccess = false;
                    airPlayLogReport.ProcessErrorMessage = ex.Message;
                    return;

                }


            }
        }
        //**************************************************************************************//        
        //**************************************************************************************//        
        public class Excel
        {
            public static void GenerateExcelFile(ResearchAnalystReport airPlayLogReport)
            {
                string localFunction = "AirplayLog.Excel.GenerateExcelFile";
               
                int rowIndex = 0;
                int columnIndex = 0;
                int rank = 0;
                int worksheetCounter = -1;
                int summaryCounter = 0;

                try
                {
                    //remove the file if already exists
                    CMM.Functions.FileRemove(airPlayLogReport.FullFilePath);
                    //initialize the file
                    #region
                    CMM.CMMExcel cmmExcelFile = new CMMExcel(airPlayLogReport.FullFilePath, false, airPlayLogReport.FontStyleID);
                    cmmExcelFile.FreezeHeader();
                    cmmExcelFile.CreateStyle("QUINTILE1_CHANGE", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE2_CHANGE", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE3_CHANGE", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE4_CHANGE", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("QUINTILE5_CHANGE", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("GSelectorChange", airPlayLogReport.FontStyleID);
                    cmmExcelFile.CreateStyle("HeaderBlankColumn", airPlayLogReport.FontStyleID);
                    cmmExcelFile.SetZoom(airPlayLogReport.ZoomPercentage);
                    #endregion;

                    //if we want a summary tabs
                    if (airPlayLogReport.AirplayCreateSummaryTab)
                    {
                        //loop through each sping option
                        for (int spinCounter = 0; spinCounter < airPlayLogReport.SpinOptionList.Length; spinCounter++)
                        {
                            ResearchAnalystReport.SpinOption reportSpinOption = airPlayLogReport.SpinOptionList[spinCounter];

                            //summaries are only done for spin count columns
                            if (reportSpinOption.ColumnType == ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS)
                            {
                                //filter out the FinalOptions that match this option
                                ResearchAnalystReport.SpinOption[] filteredOptionList = Array.FindAll(airPlayLogReport.FinalSpinOptionList, x => x.ResearchAnalystReportSpinOptionID == reportSpinOption.ResearchAnalystReportSpinOptionID);

                                //create tab name and initialize tab
                                #region
                                worksheetCounter++;
                                summaryCounter++;
                                string tabName = "Summary Tab " + summaryCounter;
                                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                                cmmExcelFile.SetZoom(airPlayLogReport.ZoomPercentage);
                                #endregion

                                /******************************/
                                //Header Row
                                /******************************/
                                #region

                                //reset values
                                rowIndex = 0;
                                columnIndex = -1;

                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTitleHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteStationCallsHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereBroadHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");

                                //again only for spin count
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionSpinCountHeader(airPlayLogReport, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, "");


                                //we don't need this for Airplay Logs
                                #region
                                //for summary we don't do TAA
                        //        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAAHeaders(airPlayLogReport, cmmExcelFile, columnIndex, 0);

                                //now show first monitored dates for each station
                                //columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldHeaders(airPlayLogReport, cmmExcelFile, columnIndex,0);

                                //for summary we don't do GSelector
                                //columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorHeadersV2(airPlayLogReport, cmmExcelFile, columnIndex, 0);
                                #endregion

                                #endregion
                                /******************************/
                                //End Header Row
                                /******************************/

                                //let's loop through all the songs            
                                for (int songCounter = 0; songCounter < airPlayLogReport.UniqueSongList.Length; songCounter++)
                                {
                                    //get the unique son to work with
                                    NPG.Song npgSong = airPlayLogReport.UniqueSongList[songCounter];


                                    //loop through all the spin options and see if any of them have spin counts
                                    for (int filteredSpinOptionCounter = 0; filteredSpinOptionCounter < filteredOptionList.Length; filteredSpinOptionCounter++)
                                    {
                                        ResearchAnalystReport.SpinOption filterSpinOption = filteredOptionList[filteredSpinOptionCounter];
                                        CMM.Station cmmStation = filterSpinOption.StationInformation;
                                        CMM.Song.SpinsToDate[] filterSpinList = filterSpinOption.SongSpinCountList;
                                        CMM.Song.SpinsToDate filterSongInformation = CMM.Song.SpinsToDate.FindRecord(filterSpinList, npgSong.MediabaseSongID);

                                        //only if we have computed spins
                                        if (filterSongInformation.ComputedSpinCount > 0)
                                        {
                                            //reset values
                                            rowIndex++;
                                            columnIndex = -1;

                                            //write out the main cells
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteArtistNameCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongTitleCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongYearCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteMBSIDCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteStationCallsCell(airPlayLogReport, cmmExcelFile, cmmStation.StationName, rowIndex, columnIndex);

                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCRGCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionStationSpinCountsCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex, filterSpinOption,"");


                                            //for summary we don't write out these fields
                                            #region
                                            //columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAACell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex, 0);
                                            //columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldCells(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);                                            
                                            //olumnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex,0);
                                            #endregion
                                        }
                                    }
                                }
                            }
                        }                       
                    }

                    //now let's do a tab for each station
                    if (airPlayLogReport.IncludeIndividualStationTabs)
                    {
                        //create a new tab for each station
                        for (int stationCounter = 0; stationCounter < airPlayLogReport.StationList.Length; stationCounter++)
                        {
                            //get the sheet to work with
                            ResearchAnalystReport.Station reportStation = airPlayLogReport.StationList[stationCounter];
                            CMM.Station cmmStation = reportStation.StationInformation;

                            //reset values
                            rank = 0;
                            rowIndex = 0;
                            columnIndex = -1;
                            worksheetCounter++;

                            string tabName = cmmStation.StationName;
                            if (string.IsNullOrEmpty(tabName))
                            {
                                tabName = "Sheet" + worksheetCounter;
                            }
                            cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                            cmmExcelFile.SetZoom(airPlayLogReport.ZoomPercentage);

                            /******************************/
                            //START Header Row
                            /******************************/
                            #region

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRankHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTitleHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereBroadHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoHeader(airPlayLogReport, cmmExcelFile, columnIndex, "");

                            //let's write out the TAA
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAAHeaders(airPlayLogReport, cmmExcelFile, columnIndex, reportStation.StationID);

                            //let's write out Spin Option Information
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionAllHeaders(airPlayLogReport, cmmExcelFile, rowIndex,columnIndex, 0);

                            //now show first monitored dates for each station
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldHeaders(airPlayLogReport, cmmExcelFile, columnIndex, reportStation.StationID);

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakWeekHeaders(airPlayLogReport, cmmExcelFile, columnIndex);

                            //g-selector settings
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorHeadersV2(airPlayLogReport, cmmExcelFile, columnIndex, reportStation.StationID);

                            #endregion
                            /******************************/
                            //END Header Row
                            /******************************/

                            /******************************/
                            //START WRITE SONG
                            /******************************/

                            //count how many options/breakouts we want to show we need     

                            for (int songCounter = 0; songCounter < reportStation.StationSongList.Length; songCounter++)
                            {
                                NPG.Song npgSong = reportStation.StationSongList[songCounter];
                                NPG.Song reportsong = NPG.Song.FindByMediabaseSongID(airPlayLogReport.UniqueSongList, npgSong.MediabaseSongID);

                                bool writeSongRecord = false;

                                //loop through all the spin options and see if any of them have spin counts                             
                                for (int spinOptionCounter = 0; spinOptionCounter < airPlayLogReport.FinalSpinOptionList.Length; spinOptionCounter++)
                                {
                                    ResearchAnalystReport.SpinOption finalSpinOption = airPlayLogReport.FinalSpinOptionList[spinOptionCounter];

                                    //only do for the current report we are working on
                                    if (finalSpinOption.StationID == reportStation.StationID)
                                    {
                                        CMM.Song.SpinsToDate[] spinList = finalSpinOption.SongSpinCountList;
                                        CMM.Song.SpinsToDate songSpinInformation = CMM.Song.SpinsToDate.FindRecord(spinList, npgSong.MediabaseSongID);
                                        if (songSpinInformation.ComputedSpinCount > 0)
                                        {
                                            writeSongRecord = true;
                                        }
                                    }                                   
                                }

                                //if at any point we had a spin count, then we want to write out the song record
                               
                               if (writeSongRecord)
                                {
                                    //reset values
                                    rowIndex++;
                                    columnIndex = -1;
                                    rank++;

                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteRankCell(airPlayLogReport, cmmExcelFile, rank, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteArtistNameCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongTitleCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongYearCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteMBSIDCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteCRGCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                    //write out the TAA Data
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAACell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation.StationID,"");

                                    //spin option
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex, 0,"");

                                    //now show first monitored dates for each station
                                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldCells(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex);

                                    //need to use the song from the master list
                                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakValueCell(airPlayLogReport, cmmExcelFile, reportsong, rowIndex, columnIndex,"");

                                    //g-selector settings
                                    columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorAllValuesCell(airPlayLogReport, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation.StationID,"");
                                }

                            }
                        }

                    }

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateSchedulerLog(airPlayLogReport, cmmExcelFile, worksheetCounter);

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateGSelectorLog(airPlayLogReport, cmmExcelFile, worksheetCounter);

                    //create the widget tabs
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateWidgetTabs(airPlayLogReport, cmmExcelFile, worksheetCounter);

                    //create the Notes Tab
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateNotesTab(airPlayLogReport, cmmExcelFile, worksheetCounter, "");

                    //save the file
                    cmmExcelFile.Save();

                    //set the processing essage
                    airPlayLogReport.ProcessSuccess = true;
                    airPlayLogReport.ProcessErrorMessage = "Excel File Created";

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("ReportID", airPlayLogReport.ResearchAnalystReportID);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                   

                    airPlayLogReport.ProcessSuccess = false;
                    airPlayLogReport.ProcessErrorMessage = ex.Message;
                }

            }
        }
        //**************************************************************************************//
    }
}
