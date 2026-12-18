using System;
using System.Data;
namespace CMM
{
    //global setting for purge setting = 131

    public class ResearchMashup
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 22;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 358;
        /*************************************************************************/

        /*************************************************************************/
        public int ResearchMashupID = 0;
        public string ReportName = "";
        public int PersonnelID = 0;
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool CreateReport = false;
        public int ReportStatus = 0;
        public int StationID = 0;

        /*************************************************************************/

        /*************************************************************************/
        public ResearchMashup()
        {

        }
        public ResearchMashup(long researchMashupID)
        {
            string localFunction = "ResearchMashup()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "ResearchMashup_Process";
                data.AddParam("@Type", "research-mashup-information");
                data.AddParam("@ResearchMashupID", researchMashupID);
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
            string localFunction = "ResearchMashup(" + function + ")";
            try
            {

                this.ResearchMashupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchMashupID", function));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", function);
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus", function));
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        /* Data Update/Save/Remove
        /*************************************************************************/
        #region
      
        #endregion
        /*************************************************************************/


        /*******************************************************************************************************/
        public static string UpdateSettings()
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ResearchMashup.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int stepNumber = CMM.Functions.FormDataNumber("ResearchMashupStepNumber");

            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            CMM.ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);

            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            CMM.Personnel personnel = new Personnel(personnelID);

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
                        report.ResearchAnalystReportTypeID = ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_MASHUP;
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
                case 8: //FieldOrder
                    report.Update("CustomFieldOrder", Functions.FormDataBool("CustomFieldOrder"));
                    break;
                    
            }


            return JSON.jsonWrite(true, report.ResearchAnalystReportID.ToString());

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static void ProcessReports()
        {

            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(57);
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
            int purgeWeeks = Functions.cmm_cint(GlobalSettings.GetValue(131));
            ResearchAnalystReport.PurgeReports(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_MASHUP, purgeWeeks);

            #endregion
            cmmApp.CurrentProcessingMessage = "Getting reports to process....";
            cmmApp.UpdateProcessingLog();
            ResearchAnalystReport[] reportList = ResearchAnalystReport.ListToProcess(CMM.ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_MASHUP);

            //let's loop through all the reports and mark them as being created
            int queueCounter = 0;
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                queueCounter++;
                ResearchAnalystReport report = reportList[counter];
                report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_IN_QUEUE); //being created
                report.Update("PersonnelFileDownloadID", 0);
                report.Update("ProcessStartTime", DateTime.Now);
            }

            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed - Loaded " + reportList.Length + " report(s) to run";
            cmmApp.UpdateProcessingLog(true, true);

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                //reloading the full side by side report settings, just in case there are mutliple processes running
                //and there are duplicates 
                ResearchAnalystReport report = new ResearchAnalystReport(reportList[counter].ResearchAnalystReportID);

                //check to see if it's time to run the report (today or in the past)
                if (Functions.TimeInPast(report.FrequencyNextRunDate, true))
                {
                    CMM.Personnel personnel = new Personnel(report.PersonnelID);

                    //if that person no longer exists
                    if (personnel.PersonnelID == 0)
                    {
                        report.Remove();
                    }
                    else
                    {

                        #region
                        //now we will run a log for each one, to make sure the process hasn't stopped 
                        cmmApp = new CriticalMassMediaApp(ResearchMashup.CriticalMassMediaAppID);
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
                        cmmApp.CurrentProcessingMessage = "Begin Processing: ReportID: " + report.ResearchAnalystReportID + " for " + personnel.Name + "....";
                        cmmApp.UpdateProcessingLog();
                        #endregion

                        CMM.ResearchMashup.GenerateReport.Build(report.ResearchAnalystReportID);

                        cmmApp.TagFinishedProcess();
                        cmmApp.CurrentProcessingMessage = "Completed ReportID: " + report.ResearchAnalystReportID + " for " + personnel.Name;
                        cmmApp.UpdateProcessingLog(true, true);
                    }


                }
            }

        }
        /*******************************************************************************************************/


        /************************************************************************************************/
        /* Connect Access/Permissions */
        /************************************************************************************************/
        public static bool Access(Personnel personnel)
        {

            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ResearchMashup.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }

            #endregion
          

            if ((personnel.GlobalAccess) || (personnel.ResearchMashupAccess))
            {
                return true;
            }


            return false;
        }


        /************************************************************************************************/
        /************************************************************************************************/
        public class GenerateReport
        {
            /************************************************************************************************/
            /* Generate Report */
            /************************************************************************************************/
            public static ResearchAnalystReport Build(int researchAnalystReportID, bool validateSpinsDates = true, bool sendEmail = true)
            {
                ResearchAnalystReport researchMashupReport = new ResearchAnalystReport(researchAnalystReportID);
                Build(researchMashupReport, validateSpinsDates);
                CMM.Personnel personnel = new Personnel(researchMashupReport.PersonnelID);

                ResearchAnalystReport.Update(researchAnalystReportID, "ProcessStartTime", "");
                if (researchMashupReport.ProcessSuccess)
                {
                    researchMashupReport.Update("FrequencyLastRunDate", "getdate()");
                    researchMashupReport.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                    researchMashupReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_DOWNLOAD);
                    researchMashupReport.Update("FrequencyTypeCreateNow", 0); //turn off the Create Now Options
                    ResearchAnalystReport.ComputeNextRunDate(researchMashupReport.ResearchAnalystReportID, true);


                    if (sendEmail)
                    {
                        //let's build the file download
                        #region
                        CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                        downloadLog = CMM.FileDownloadLog.Add(researchMashupReport.PersonnelID);

                        downloadLog.CriticalMassMediaAppID = ResearchMashup.CriticalMassMediaAppID;
                        downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                        downloadLog.FileName = researchMashupReport.FileName;
                        downloadLog.Update("FileName", downloadLog.FileName);

                        downloadLog.ReportID = researchMashupReport.ResearchAnalystReportID;
                        downloadLog.Update("ReportID", downloadLog.ReportID);

                        researchMashupReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                        researchMashupReport.Update("PersonnelFileDownloadID", researchMashupReport.PersonnelFileDownloadID);


                        downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                        #endregion

                        Email email = null;
                        email = new Email(Email.CONNECT, 127);
                        //make updates to subject and message
                        if (downloadLog.PersonnelFileDownloadID > 0)
                        {
                            email.To = personnel.Email;
                            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", researchMashupReport.ReportName);
                            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", researchMashupReport.ReportName);
                            email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", researchMashupReport.DownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                            email.Message = Functions.cmm_replace(email.Message, "[SERVER]", Functions.WebServer());
                            email.CriticalMassMediaAppID = CMM.ResearchMashup.CriticalMassMediaAppID;
                            email.Send();
                        }


                        /***********************/
                        researchMashupReport.ProcessSuccess = true;
                        researchMashupReport.ProcessErrorMessage = "";
                    }
                  
                    return researchMashupReport;
                }
                else

                {
                    researchMashupReport.ProcessSuccess = false;

                    if (sendEmail)
                    {
                        Email email = new Email(Email.CONNECT, 146);
                        email.To = personnel.Email;
                        email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", researchMashupReport.ReportName);
                        email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", researchMashupReport.ReportName);
                        email.Message = Functions.cmm_replace(email.Message, "[ERROR_MESSAGE]", researchMashupReport.ProcessErrorMessage);
                        email.CriticalMassMediaAppID = ResearchMashup.CriticalMassMediaAppID;
                        email.Send();
                    }
                   
                    return researchMashupReport;
                }
            }
            private static void Build(ResearchAnalystReport researchMashupReport, bool validateSpinsDates = true)
            {
                int stepNumber = 0;
                int totalNumSteps = 33;

                try

                {
                    //-----------------------------------------------------------------------------------------
                    //check if we can process
                    //-----------------------------------------------------------------------------------------
                    #region
                    CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(ResearchMashup.CriticalMassMediaAppID);
                    cmmProcessingApp.UpdateLastAccessed();
                    cmmProcessingApp.TagStartingProcess();

                    //initialize the processing status
                    researchMashupReport.ProcessSuccess = true;

                    //if we don't allow processing then abort
                    if (!cmmProcessingApp.AllowProcessing())
                    {
                        cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                        cmmProcessingApp.UpdateProcessingLog();
                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                        return;
                    }
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //set report status and initialize
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    researchMashupReport.UpdateProcessingStatus("Initializing..", stepNumber, totalNumSteps);
                    researchMashupReport.SetReportStatus();
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //Setup the file name and folder
                    //-----------------------------------------------------------------------------------------
                    #region
                    stepNumber++;
                    researchMashupReport.UpdateProcessingStatus("Setup File Information..", stepNumber, totalNumSteps);
                    researchMashupReport.GetFullPath();
                    if (!researchMashupReport.ProcessSuccess)
                    {
                        return;
                    }
                    #endregion

                    //-----------------------------------------------------------------------------------------
                    //this will run all the processes and return the step number
                    //-----------------------------------------------------------------------------------------
                    stepNumber = researchMashupReport.GenerateReportProcesses(validateSpinsDates, stepNumber, totalNumSteps);
                    if (!researchMashupReport.ProcessSuccess)
                    {
                        return;
                    }
                    //-----------------------------------------------------------------------------------------
                    //get the field list
                    //-----------------------------------------------------------------------------------------
                    #region
                    if (researchMashupReport.CustomFieldOrder)
                    {
                        stepNumber++;
                        researchMashupReport.UpdateProcessingStatus("Build Field List..", stepNumber, totalNumSteps);
                       researchMashupReport.BuildFieldList();
                        researchMashupReport.FieldList = Array.FindAll(researchMashupReport.FieldList, x => x.ShowColumn == true);


                    }
                    if (!researchMashupReport.ProcessSuccess)
                    {
                        return;
                    }
                    #endregion


                    //-----------------------------------------------------------------------------------------
                    //Now we need to remove all songs that meet certain criteria
                    //-----------------------------------------------------------------------------------------        
                    #region
                    stepNumber++;
                    //DION??
                    researchMashupReport.UpdateProcessingStatus("Remove Songs that Don't Meed Miniumus..", stepNumber, totalNumSteps);
                    //       researchMashupReport.RemoveSongsThatDontMeetMinimums();
                    if (!researchMashupReport.ProcessSuccess)
                    {
                        return;
                    }
                    #endregion


                    //now sort the lsit
                    stepNumber++;
                    researchMashupReport.UpdateProcessingStatus("Sort Song List..", stepNumber, totalNumSteps);
                    if (!researchMashupReport.ProcessSuccess)
                    {
                        return;
                    }
                    //-----------------------------------------------------------------------------------------
                    //Let's build the Excel Document
                    //-----------------------------------------------------------------------------------------        
                    ResearchMashup.Excel.GenerateExcelFile(researchMashupReport, stepNumber, totalNumSteps);

                    //-----------------------------------------------------------------------------------------
                    //-----------------------------------------------------------------------------------------
                    stepNumber++;
                    researchMashupReport.UpdateProcessingStatus("Report Complete", stepNumber, totalNumSteps, false);
                    researchMashupReport.ProcessSuccess = true;
                    researchMashupReport.ProcessErrorMessage = "good";

                }

                catch (Exception ex)
                {
                    researchMashupReport.ProcessSuccess = true;
                    researchMashupReport.ProcessErrorMessage = ex.Message;
                    return;

                }

            }
        }
       
        /************************************************************************************************/
        /* Excel Process
        /************************************************************************************************/
        public class Excel
        {
            public static void GenerateExcelFile(ResearchAnalystReport report, int stepNumber, int totalNumSteps)
            {
                int rowIndex = 0;
                int columnIndex = 0;

                stepNumber++;
                report.UpdateProcessingStatus("Building Excel File..", stepNumber, totalNumSteps);

                //create the reference to the file
                CMM.CMMExcel cmmExcelFile = new CMM.CMMExcel(report.FullFilePath, false, report.FontStyleID);
                cmmExcelFile.CreateStyle("QUINTILE1_CHANGE", report.FontStyleID);
                cmmExcelFile.CreateStyle("QUINTILE2_CHANGE", report.FontStyleID);
                cmmExcelFile.CreateStyle("QUINTILE3_CHANGE", report.FontStyleID);
                cmmExcelFile.CreateStyle("QUINTILE4_CHANGE", report.FontStyleID);
                cmmExcelFile.CreateStyle("QUINTILE5_CHANGE", report.FontStyleID);
                cmmExcelFile.CreateStyle("GSelectorChange", report.FontStyleID);
                cmmExcelFile.CreateStyle("HeaderBlankColumn", report.FontStyleID);
                cmmExcelFile.FreezeHeader();
                cmmExcelFile.SetZoom(report.ZoomPercentage);

                int worksheetCounter = 0;
                try
                {
                    /******************************************************************************************/
                    /*******    HEADER                                                                  *******/
                    /*******    Loop through all the fields and print out the header                    *******/
                    /******************************************************************************************/
                    #region
                    columnIndex = -1;

                    CMM.Station cmmStation = new CMM.Station();
                    if (report.CustomFieldOrder)
                    {
                        #region
                        for (int fieldCounter = 0; fieldCounter < report.FieldList.Length; fieldCounter++)
                        {
                            ResearchAnalystReport.Field reportField = report.FieldList[fieldCounter];

                            if (reportField.BlankColumn)
                            {
                                columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBlankHeader (report, cmmExcelFile, columnIndex);

                            }
                            //if we want to standard fields
                            if (reportField.ResearchAnalystFieldID > 0)
                            {
                                switch (reportField.ResearchAnalystFieldID)
                                {
                                    case ResearchAnalystField.FIELD_ARTIST:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_TITLE:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTitleHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_YEAR:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_MBSID:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_RECORD_LABEL_GROUP:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_RECORD_LABEL:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_GRC:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_GENRE:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_GENRE_BROAD:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereBroadHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_TEMPO:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoHeader(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_PEAK_CHART_WEEK:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakChartWeekHeaders(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                    case ResearchAnalystField.FIELD_PEAK_CHART_POSITION:
                                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakChartPositionkHeaders(report, cmmExcelFile, columnIndex, reportField.FieldHeader);
                                        break;
                                }
                            }

                            //let's do TAA Options
                            if (reportField.ResearchAnalystReportStationID > 0)
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.Find(report.StationList, reportField.ResearchAnalystReportStationID);

                                int taaWeekCounter = 0;
                                bool writeTAA = true;
                                for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                                {
                                    ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[taaCounter];

                                    taaWeekCounter++;
                                    if (reportField.StationTAAMostRecent)
                                    {
                                        writeTAA = false;
                                        if (taaWeekCounter == reportField.StationTAAMostRecentWeek)
                                        {
                                            writeTAA = true;
                                        }

                                    }

                                    if (writeTAA)
                                    {
                                        if (reportField.StationTAA)
                                        {
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateScoreHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, reportField.FieldHeader);
                                        }
                                        if (reportField.StationTAARank)
                                        {
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateRankHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, reportField.FieldHeader);
                                        }
                                        if (reportField.StationTAAShowDifference)
                                        {
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateDifferenceHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, reportField.FieldHeader);
                                        }
                                    }
                                  
                                }
                            }

                            if (reportField.TAAAverage)
                            {
                               int taaWeekCounter = 0;
                                for (int taaCounter = 0; taaCounter < report.AverageTAAList.Length; taaCounter++)
                                {
                                    ResearchAnalystReport.TAA taaAverage = report.AverageTAAList[taaCounter];
                                    taaWeekCounter++;

                                    if (reportField.TAAAverageMostRecent)
                                    {
                                        if (reportField.TAAAverageMostRecentWeek == taaWeekCounter)
                                        {
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAAAverageHeader(report, cmmExcelFile, columnIndex, taaAverage, reportField.FieldHeader);
                                        }
                                    }
                                    else
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAAAverageHeader(report, cmmExcelFile, columnIndex, taaAverage, reportField.FieldHeader);
                                    }
                                }
                            }

                            if (reportField.ResearchAnalystReportSpinOptionID > 0)
                            {
                                ResearchAnalystReport.SpinOption reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);

                                if (reportField.SpinNumStations)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionStationsSpunsHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }
                                if (reportField.SpinCounts)
                                {
                                    //we'll override and get the one from the FinalSpinList
                                    reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.FinalSpinOptionList, reportField.ResearchAnalystReportSpinOptionID, reportField.SpinStationID);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionSpinCountHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }
                                if (reportField.SpinCountsRank)
                                {
                                    //we'll override and get the one from the FinalSpinList
                                    reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.FinalSpinOptionList, reportField.ResearchAnalystReportSpinOptionID, reportField.SpinStationID);
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionSpinCountRankHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }

                                if (reportField.SpinAverageStationsSpun)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageStationsSpunHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }
                                if (reportField.SpinAverageStationsSpunRank)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageStationsSpunRankHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }

                                if (reportField.SpinAverageStationsAll)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageAllStationsHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }

                                if (reportField.SpinAverageStationsAllRank)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageAllStationsRankHeader(report, cmmExcelFile, rowIndex, columnIndex, reportSpinOption, reportField.FieldHeader);
                                }
                            }

                            if (reportField.ResearchAnalystReportGSelectorID > 0)
                            {
                                ResearchAnalystReport.GSelector gSelectorOption = ResearchAnalystReport.GSelector.Find(report.GSelectorList, reportField.ResearchAnalystReportGSelectorID);

                                if (reportField.GSelectorCategory)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorCategoryHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorTempo)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorTempoHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorMood)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorMoodHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorEnergy)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorEnergyHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorSoundCode)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorSoundCodeHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorGenre)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorGenreHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorTheme)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorThemeHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                                if (reportField.GSelectorMusicPointID)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorMusicPointHeader(report, cmmExcelFile, columnIndex, gSelectorOption, reportField.FieldHeader);
                                }
                            }

                            if (reportField.ResearchAnalystReportBreakoutID > 0)
                            {
                                ResearchAnalystReport.Breakout reportBreakout = ResearchAnalystReport.Breakout.Find(report.BreakoutList, reportField.ResearchAnalystReportBreakoutID);

                                if (reportField.BreakoutNumProjects)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutProjectCountHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportField.FieldHeader);
                                }
                                if (reportField.BreakoutShowScore)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutIndividualScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportField.ProjectID, reportField.FieldHeader);
                                }

                                if (reportField.BreakoutMostRecent)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutMostRecentScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportField.BreakoutStationID, reportField.FieldHeader);

                                }

                                if (reportField.BreakoutAverage)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutAverageScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportField.FieldHeader);
                                }

                                if (reportField.BreakoutQuintile)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutQuintileRollupHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportField.FieldHeader);

                                }
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        //do standard
                        #region
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteArtistHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTitleHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongYearHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteMBSIDHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteRecordLabelHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCRGHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMGenereBroadHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteCMMTempoHeader(report, cmmExcelFile, columnIndex, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteTAAHeaders(report, cmmExcelFile, columnIndex, 0);


                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteBreakoutHeader(report, cmmExcelFile, rowIndex, columnIndex, 0, "");
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSpinOptionAllHeaders(report, cmmExcelFile, rowIndex, columnIndex, 0);
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldHeaders(report, cmmExcelFile, columnIndex, 0);
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakWeekHeaders(report, cmmExcelFile, columnIndex);
                        columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorHeadersV2(report, cmmExcelFile, columnIndex, 0);

                        #endregion
                    }

                    cmmExcelFile.RowHeight(0, 100);
                    #endregion /*header*/

                    /**********************************************************/
                    /*******    Songs                 *******/
                    /**********************************************************/
                    stepNumber++;
                    report.UpdateProcessingStatus("Excel: Writing Songs..", stepNumber, totalNumSteps);

                    for (int songCounter = 0; songCounter < report.UniqueSongList.Length; songCounter++)
                    {
                        NPG.Song npgSong = report.UniqueSongList[songCounter];

                        if ((songCounter % 75) == 0)
                        {
                            report.UpdateProcessingStatus("Excel: Writing Song " + songCounter + " of " + report.UniqueSongList.Length, stepNumber, totalNumSteps);
                        }
                        //reset values
                        rowIndex++;
                        columnIndex = -1;

                        if (report.CustomFieldOrder)
                        {
                            #region
                            for (int fieldCounter = 0; fieldCounter < report.FieldList.Length; fieldCounter++)
                            {
                                ResearchAnalystReport.Field reportField = report.FieldList[fieldCounter];

                                if (reportField.BlankColumn)
                                {
                                    columnIndex = ResearchAnalystReport.ExcelHelp.WriteBlankCell(report, cmmExcelFile, rowIndex, columnIndex);
                                }
                                //if we want to standard fields
                                if (reportField.ResearchAnalystFieldID > 0)
                                {
                                    switch (reportField.ResearchAnalystFieldID)
                                    {
                                        case ResearchAnalystField.FIELD_ARTIST:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteArtistNameCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_TITLE:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongTitleCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_YEAR:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongYearCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_MBSID:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteMBSIDCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_RECORD_LABEL_GROUP:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_RECORD_LABEL:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_GRC:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCRGCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_GENRE:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_GENRE_BROAD:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_TEMPO:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                                            break;
                                        case ResearchAnalystField.FIELD_PEAK_CHART_WEEK:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WritePeakChartWeekCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex,"");
                                            break;
                                        case ResearchAnalystField.FIELD_PEAK_CHART_POSITION:
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WritePeakChartPositionCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex,"");
                                            break;
                                    }
                                }

                                //let's do TAA Options
                                if (reportField.ResearchAnalystReportStationID > 0)
                                {
                                    ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.Find(report.StationList, reportField.ResearchAnalystReportStationID);
                                    cmmStation = reportStation.StationInformation;

                                    int taaWeekCounter = 0;
                                    bool writeTAA = true;

                                    for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                                    {
                                        ResearchAnalystReport.TAA stationTaa = reportStation.TAAList[taaCounter];

                                        taaWeekCounter++;
                                        if (reportField.StationTAAMostRecent)
                                        {
                                            writeTAA = false;
                                            if (taaWeekCounter == reportField.StationTAAMostRecentWeek)
                                            {
                                                writeTAA = true;
                                            }
                                        }

                                        if (writeTAA)
                                        {
                                            if (reportField.StationTAA)
                                            {
                                                columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTaa, "");
                                            }

                                            if (reportField.StationTAARank)
                                            {
                                                columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTaa, "");
                                            }
                                            if (reportField.StationTAAShowDifference)
                                            {
                                                columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAADateDifferenceCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTaa,"");
                                            }

                                        }
                                    }
                                }

                                if (reportField.TAAAverage)
                                {
                                    int taaWeekCounter = 0;
                                    for (int taaCounter = 0; taaCounter < report.AverageTAAList.Length; taaCounter++)
                                    {
                                        ResearchAnalystReport.TAA averageTAA = report.AverageTAAList[taaCounter];
                                        taaWeekCounter++;

                                        if (reportField.TAAAverageMostRecent)
                                        {
                                            if (reportField.TAAAverageMostRecentWeek == taaWeekCounter)
                                            {
                                                columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAAAverageScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, averageTAA);
                                            }
                                        }
                                        else

                                        {
                                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAAAverageScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, averageTAA);
                                        }


                                    }
                                }

                                if (reportField.ResearchAnalystReportSpinOptionID > 0)
                                {
                                     ResearchAnalystReport.SpinOption reportSpinOption = null;;

                                    if (reportField.SpinNumStations)
                                    {
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionStationCountCell(report, cmmExcelFile, npgSong,rowIndex, columnIndex, reportSpinOption,"");
                                    }
                                    if (reportField.SpinCounts)
                                    {
                                        //we'll override and get the one from the FinalSpinList
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.FinalSpinOptionList, reportField.ResearchAnalystReportSpinOptionID, reportField.SpinStationID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionStationSpinCountsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }
                                    if (reportField.SpinCountsRank)
                                    {
                                        //we'll override and get the one from the FinalSpinList
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.FinalSpinOptionList, reportField.ResearchAnalystReportSpinOptionID, reportField.SpinStationID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionStationSpinCountsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }

                                    if (reportField.SpinAverageStationsSpun)
                                    {
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageByStationSpunsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }
                                    if (reportField.SpinAverageStationsSpunRank)
                                    {
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageByStationSpunsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }

                                    if (reportField.SpinAverageStationsAll)
                                    {
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageAllStationsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }
                                    if (reportField.SpinAverageStationsAllRank)
                                    {
                                        reportSpinOption = ResearchAnalystReport.SpinOption.Find(report.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionAverageAllStationsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportSpinOption,"");
                                    }
                                }

                                if (reportField.ResearchAnalystReportGSelectorID > 0)
                                {
                                    ResearchAnalystReport.GSelector gSelectorOption = ResearchAnalystReport.GSelector.Find(report.GSelectorList, reportField.ResearchAnalystReportGSelectorID);

                                    if (reportField.GSelectorCategory)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorCategoryCell(report, cmmExcelFile,npgSong,rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorTempo)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorTempoCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorMood)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorMoodCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorEnergy)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorEnergyCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorSoundCode)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorSoundCodeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorGenre)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorGenreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorTheme)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorThemeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                    if (reportField.GSelectorMusicPointID)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteGSelectorMusicPointCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption,"");
                                    }
                                }

                                if (reportField.ResearchAnalystReportBreakoutID > 0)
                                {
                                    ResearchAnalystReport.Breakout reportBreakout = ResearchAnalystReport.Breakout.Find(report.BreakoutList, reportField.ResearchAnalystReportBreakoutID);

                                    if (reportField.BreakoutNumProjects)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBeakoutProjectCountCell(report, cmmExcelFile,npgSong, rowIndex, columnIndex, reportBreakout,"");
                                    }
                                    if (reportField.BreakoutShowScore)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBeakoutScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, reportField.ProjectID,"");
                                    }
                                    if (reportField.BreakoutMostRecent)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBeakoutMostRecentScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, reportField.BreakoutStationID,"");
                                    }
                                    if (reportField.BreakoutAverage)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBeakoutAverageScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout,"");
                                    }
                                    if (reportField.BreakoutQuintile)
                                    {
                                        columnIndex = ResearchAnalystReport.ExcelHelp.WriteBeakoutQuintileRollupCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout,"");
                                    }
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region
                            //write out the main cells
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteArtistNameCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongTitleCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSongYearCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteMBSIDCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelGroupCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteRecordLabelCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCRGCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMGenreBroadCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteCMMTempoCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex);


                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteTAACell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, 0,"");
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteBreakoutCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex,"");
                            columnIndex = ResearchAnalystReport.ExcelHelp.WriteSpinOptionCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, 0,"");


                            //now show first monitored dates for each station
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteSongSpecialFieldCells(report, cmmExcelFile, npgSong, rowIndex, columnIndex);

                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WritePeakValueCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex,"");

                            //g-selector settings
                            columnIndex = CMM.ResearchAnalystReport.ExcelHelp.WriteGSelectorAllValuesCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, 0,"");


                            #endregion
                        }

                    }

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateSchedulerLog(report, cmmExcelFile, worksheetCounter);

                    //create the GSelector Log
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateGSelectorLog(report, cmmExcelFile, worksheetCounter);

                    //create the widget tabs
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateWidgetTabs(report, cmmExcelFile, worksheetCounter);

                    //create the Notes Tab
                    worksheetCounter = CMM.ResearchAnalystReport.ExcelHelp.CreateNotesTab(report, cmmExcelFile, worksheetCounter,"");

                    stepNumber++;
                    report.UpdateProcessingStatus("Excel: Saving File...", stepNumber, totalNumSteps);

                    cmmExcelFile.Save();

                    report.ProcessSuccess = true;
                    report.ProcessErrorMessage = "";
                }

                catch (Exception ex)
                {
                    Log log = new Log("CMM.ResearchMashup.Excel.Generate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.AddNote("ReportID", report.ResearchAnalystReportID);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    report.ProcessSuccess = false;
                    report.ProcessErrorMessage = ex.Message;               
               }


            }
        }

    }
}
