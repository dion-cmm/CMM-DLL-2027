using CMM.TallyService;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
namespace CMM
{
    public class GenreAnalysisAutomationReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 268;
        /*************************************************************************/
       
        /*************************************************************************/
        public const int MasterTableID = 643;
        /*************************************************************************/

        /*************************************************************************/
        /*  REPORT/TAB TYPES */
        /*************************************************************************/
        private const int REPORT_TYPE_MASTER = 1;
        private const int REPORT_TYPE_GENRE = 2;
        private const int REPORT_TYPE_BROAD_GENRE= 3;
        private const int REPORT_TYPE_ERA = 4;
        /*************************************************************************/

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        #region
        public int GenreAnalysisAutomationReportID = 0;
        public int StationID = 0;
        public int FormatID = 0;
        public string AnalysisDate = "";
        public string CompareDate = "";
        public int PersonnelFileDownloadID = 0;
        public int IHMCompetitorStationID = 0;

        public string DateAdded = "";
        public string DateRemoved = "";

        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* Loaders/Add/Update/Remove */
        /*************************************************************************/
        #region
        public GenreAnalysisAutomationReport() { }
        public GenreAnalysisAutomationReport(int genreAnalysisAutomationReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysisAutomationReport(int)";
            try
            {

                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-information");
                data.AddParam("@GenreAnalysisAutomationReportID", genreAnalysisAutomationReportID);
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
            string localFunction = "GenreAnalysisAutomationReport.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisAutomationReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisAutomationReportID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.AnalysisDate = DatabaseConnect.DataRowField(row, "AnalysisDate", localFunction);
                this.CompareDate = DatabaseConnect.DataRowField(row, "CompareDate", localFunction);
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.IHMCompetitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHMCompetitorStationID", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(GenreAnalysisAutomationReport.MasterTableID, fieldName, this.GenreAnalysisAutomationReportID, fieldValue);
        }
        public static void Update(int genreAnalysisAutomationReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisAutomationReport record = new GenreAnalysisAutomationReport(genreAnalysisAutomationReportID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@IHMCompetitorStationID", this.IHMCompetitorStationID);
                data.AddParam("@AnalysisDate", this.AnalysisDate);
                data.AddParam("@CompareDate", this.CompareDate);
                this.GenreAnalysisAutomationReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            
            return CMM.JSON.jsonWrite(true, this.GenreAnalysisAutomationReportID.ToString());
        }

        public static void DeletePreviousRecords(int formatID, string analysisDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-delete");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@AnalysisDate", analysisDate);
                data.Execute();
            }
            catch (Exception ex)
            {
            }
            finally
            {
                data.Dispose();
            }

        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
        }
        /*************************************************************************/
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* ?? */
        /*************************************************************************/
        #region
        
        public static Station[] GetStationList()
        {
            /*************************************************************************/
            /* Called From The Intranet */
            /*************************************************************************/

            string localFunction = "GenreAnalysisAutomationReport.GetStationList";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-station-list");
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row);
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
        public static Station[] GetStationList(int formatID)
        {
            //get a list of all the formats, and filter out genre build
            CMM.Station[] stationList = CMM.Station.CompleteList();

            //filter out just the formats
            stationList = CMM.GenreAnalysisAutomationReport.GetStationList(stationList, formatID);

            return stationList;
        }

        public static Station[] GetStationList(CMM.Station[] stationList, int formatID)
        {
            /*************************************************************************/
            /* Called From The Intranet */
            /*************************************************************************/

            //filter out just the formats
            stationList = Array.FindAll(stationList, x => x.FormatID == formatID);

            //filter out just the ones that want the report
            stationList = Array.FindAll(stationList, x => x.AllowForGenreAnalysisFormatReport);

            return stationList;
        }
        public static Format[] GetFormatsToProcessList()
        {
            /*************************************************************************/
            /* Called From The Intranet */
            /*************************************************************************/

            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.GenreAnalysisAllowBuild);

            return formatList;

        }
        public static string GetNextRunDate(CMM.Format cmmFormat)
        {
            /*************************************************************************/
            /* Called From The Intranet */
            /*************************************************************************/

            string nextRunDate = "";

            if (string.IsNullOrEmpty(cmmFormat.GenreAnalysisLastReportBuildDate))
            {
                nextRunDate = "N/A";
            }
            else
            {
                nextRunDate = Functions.DateAdd(cmmFormat.GenreAnalysisLastReportBuildDate, "d", cmmFormat.GenreAnalysisDaysBetweenReport);
            }
            return nextRunDate;
        }
        public static Station[] GetStationListByFormat(int formatID)
        {
            /*************************************************************************/
            /* Called From The Intranet */
            /*************************************************************************/

            string localFunction = "GenreAnalysisAutomationReport.GetStationListByFormat";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-station-list-by-format");
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row);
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
        #endregion


        /*************************************************************************/
        /* LIST */
        /*************************************************************************/
        #region
       
        public static CMM.GenreAnalysisAutomationReport[] GetReportListByFormatByAnalsyisDate(int formatID, string analysisDate)
        {
            string localFunction = "GenreAnalysisAutomationReport.GetReportListByFormatByAnalsyisDate";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisAutomationReport[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "GenreAnalysisAutomationReport_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-list-by-format-by-analysis-date");
                data.AddParam("@FormatID", formatID);
                data.AddParam("@AnalysisDate", analysisDate);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisAutomationReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisAutomationReport();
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* Need Functions */
        /*************************************************************************/
        #region
        public static string GetCurrentWeek(CMM.Format format)
        {
            string todaysDate = Functions.Today();
            int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);
            switch (dayOfWeek)
            {
                case Globals.DAY_OF_WEEK_SATURDAY:
                    todaysDate = Functions.DateAdd(todaysDate, "d", 2);
                    break;
                case Globals.DAY_OF_WEEK_SUNDAY:
                    todaysDate = Functions.DateAdd(todaysDate, "d", 1);
                    break;
            }

            string mondaysDate = Functions.cmm_mondaysDate(todaysDate);
            mondaysDate = Functions.DateAdd(mondaysDate, "d", -7);

            return mondaysDate;
        }
        public static string GetCompareWeek(CMM.Format format)
        {
            string currentWeek = GetCurrentWeek(format);
            int numWeeks = format.GenreAnalysisReportCompareWeeksPrior * (-1);
            string compareWeek = Functions.DateAdd(currentWeek, "w", numWeeks);

            return compareWeek;
        }
        public static bool ValidateRunReport(CMM.Format cmmFormat)
        {
            bool runReport = false;
            string todaysDate = Functions.Today();

            /*************************************************************************/
            //just in case, see if this format even has Allow Build Option
            /*************************************************************************/
            if (!cmmFormat.GenreAnalysisAllowBuild)
            {
                runReport = false;
            }

            /*************************************************************************/
            //if there is no last build date, then we need to build it
            /*************************************************************************/
            if (string.IsNullOrEmpty(cmmFormat.GenreAnalysisLastReportBuildDate))
            {
                runReport = true;
            }
            else
            {
                /*************************************************************************/
                //Comnpute Date Diff and see if we want to run report
                /*************************************************************************/
                int dateDiff = Functions.cmm_dateDiff(todaysDate, Functions.cmm_date(cmmFormat.GenreAnalysisLastReportBuildDate));
                if (dateDiff >= cmmFormat.GenreAnalysisDaysBetweenReport)
                {
                    runReport = true;
                }
            }


            /*************************************************************************/
            //return result
            /*************************************************************************/
            return runReport;
        }
        public static Format[] GetOnlyRunnableFormatList(CMM.Format[] cmmFormatList)
        {
            for (int counter = 0; counter < cmmFormatList.Length; counter++)
            {
                Format format = cmmFormatList[counter];
                format.ValidRecord = false;

                bool runReport = ValidateRunReport(format);
                if (runReport)
                {
                    format.ValidRecord = true;
                }

            }

            cmmFormatList = Array.FindAll(cmmFormatList, x => x.ValidRecord);

            return cmmFormatList;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* PROCESS */
        /*************************************************************************/
        #region
        public static void ProcessReports()
        {
            /*************************************************************************/
            //THIS is called from the API page
            /*************************************************************************/

            /*************************************************************************/
            //get reference to app
            /*************************************************************************/
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            /*************************************************************************/
            //get a list of all the formats, and filter out genre build, formatss
            /*************************************************************************/
            CMM.Format[] formatList = CMM.Format.List();
            formatList = Array.FindAll(formatList, x => x.GenreAnalysisAllowBuild == true);

            /*************************************************************************/
            //now only get the formats that are runnable
            /*************************************************************************/
            formatList = GetOnlyRunnableFormatList(formatList);

            /*************************************************************************/
            //if we don't have any formats to run
            /*************************************************************************/
            if (formatList.Length == 0)
            {
                cmmApp.CurrentProcessingMessage = "Nothing To Run";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
            }

            /*************************************************************************/
            //get the full station list, and filter out the ones that can be built
            /*************************************************************************/
            CMM.Station[] completeStationList = CMM.Station.CompleteList();
            completeStationList = Array.FindAll(completeStationList, x => x.AllowForGenreAnalysisFormatReport);

            /*************************************************************************/
            //loop through each format and see if we want to build it
            /*************************************************************************/
            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
            {
                /*************************************************************************/
                //get access to list format
                /*************************************************************************/
                CMM.Format reportFormat = formatList[formatCounter];

                /*************************************************************************/
                //reload the format fresh to make sure that we have updated information
                /*************************************************************************/
                CMM.Format format = new CMM.Format(reportFormat.FormatID);

                /*************************************************************************/
                //double check to see if it's time to run the report
                /*************************************************************************/
                bool runReport = ValidateRunReport(format);

                /*************************************************************************/
                //if we want to run the report
                /*************************************************************************/
                if (runReport)
                {
                    /*************************************************************************/
                    //update the run time - just in case another routine is running
                    /*************************************************************************/
                    format.Update("GenreAnalysisLastReportBuildDate", "getdate()");

                    /*************************************************************************/
                    //get the dates to run
                    /*************************************************************************/
                    string analysisWeek = GetCurrentWeek(format);
                    string compareWeek = GetCompareWeek(format);

                    /*************************************************************************/
                    //run all the reports for that format
                    /*************************************************************************/
                    ProcessFormat(format, analysisWeek, compareWeek, completeStationList, cmmApp);

                }
            }

            /*************************************************************************/
            //Process is Complete
            /*************************************************************************/
            cmmApp.CurrentProcessingMessage = "Process Already Completed For Today";
            cmmApp.UpdateProcessingLog();
            cmmApp.TagFinishedProcess();

        }              
        public static void ProcessFormat(Format cmmFormat, string analysisWeek = "", string compareWeek = "", CMM.Station[] completeStationList = null, CriticalMassMediaApp cmmApp = null)
        {
            /*************************************************************************/
            //This is the engine that will drive the running of the format report
            /*************************************************************************/

            /*************************************************************************/
            //variables
            /*************************************************************************/
            string todaysDate = Functions.Today();

            /*************************************************************************/
            //VALIDATE DATES - Make sure we have dates
            /*************************************************************************/
            #region
            analysisWeek = Functions.cmm_date(analysisWeek);
            if (string.IsNullOrEmpty(analysisWeek))
            {
                analysisWeek = GetCurrentWeek(cmmFormat);
            }
            analysisWeek = Functions.cmm_mondaysDate(analysisWeek);

            compareWeek = Functions.cmm_date(compareWeek);
            if (string.IsNullOrEmpty(compareWeek))
            {
                compareWeek = GetCompareWeek(cmmFormat);
            }
            compareWeek = Functions.cmm_mondaysDate(compareWeek);
            #endregion

            /*************************************************************************/
            //Delete Previous Records with thesame FormatID and Week
            /*************************************************************************/
            DeletePreviousRecords(cmmFormat.FormatID, analysisWeek);

            /*************************************************************************/
            //Make sure we have a refernece to the App
            /*************************************************************************/
            if (cmmApp == null)
            {
                //get reference to app
                cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
                cmmApp.UpdateLastAccessed();
            }

            /*************************************************************************/
            //Make sure we have the complete station list
            /*************************************************************************/
            if (completeStationList == null)
            {
                completeStationList = GetStationList(cmmFormat.FormatID);
            }

            /*************************************************************************/
            //Let's get the Master Genre Analysis Report for this format
            /*************************************************************************/
            CMM.GenreAnalysisReport masterGenreAnalysisReport = new GenreAnalysisReport(cmmFormat.GenreAnalysisReportTemplateID);

            /*************************************************************************/
            //now let's start the process by filtering out stations with that format
            //And Only those stations that we want to do the Report For
            //And Only IHM Stations
            /*************************************************************************/
            CMM.Station[] filteredStationList = Array.FindAll(completeStationList, x => x.FormatID == cmmFormat.FormatID);
            filteredStationList = Array.FindAll(filteredStationList, x => x.AllowForGenreAnalysisFormatReport == true);
            filteredStationList = Array.FindAll(filteredStationList, x => x.OwnerID == Globals.OWNER_IHEARTMEDIA);

            /*************************************************************************/
            //now loop through each station in the list
            /*************************************************************************/
            for (int stationCounter = 0; stationCounter < filteredStationList.Length; stationCounter++)
            {
                /*************************************************************************/
                //get reference to the station to process
                /*************************************************************************/
                CMM.Station cmmStation = filteredStationList[stationCounter];
                Console.WriteLine("Station #" + (stationCounter) + " of " + filteredStationList.Length  + " | " + cmmStation.StationName);

                /*************************************************************************/
                //process that station
                /*************************************************************************/
                ProcessStationReports(masterGenreAnalysisReport, cmmStation, cmmFormat, analysisWeek, compareWeek, cmmStation);

                /*************************************************************************/
                //now do all the compeitotr stations for that station
                /*************************************************************************/
                CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.MainList(cmmStation.StationID);
                for (int competitorCounter = 0; competitorCounter < stationCompetitorList.Length; competitorCounter++)
                {
                    CMM.StationCompetitor stationCompetitor = stationCompetitorList[competitorCounter];
                    CMM.Station cmmCompetitorStation = new Station(stationCompetitor.CompetitorStationID);

                    /*************************************************************************/
                    //Run Report For Compeittors
                    /*************************************************************************/
                    Console.WriteLine("-- Competitor Station #" + (competitorCounter) + " of " + stationCompetitorList.Length + " | " + cmmCompetitorStation.StationName);
                    ProcessStationReports(masterGenreAnalysisReport, cmmCompetitorStation, cmmFormat, analysisWeek, compareWeek, cmmStation);

                }

            }

            /*************************************************************************/
            //done so let's build the summary email, and get the Download ID From it
            /*************************************************************************/
            CMM.FileDownloadLog fileDownloadLog = SendFormatSummaryEmail(cmmFormat, analysisWeek, compareWeek, masterGenreAnalysisReport);

            /*************************************************************************/
            //update the format to the most recent download
            /*************************************************************************/
            cmmFormat.Update("GenreAnalysisReportDownloadID", fileDownloadLog.PersonnelFileDownloadID);
        }
        public static void ProcessStationReports(CMM.GenreAnalysisReport masterGenreAnalysisReport, CMM.Station cmmStation, CMM.Format cmmFormat, string analysisWeek, string compareWeek, CMM.Station ihmStation)
        {

            /*************************************************************************/
            //get the template to use and setup the settings
            //we will use the format from the ihm station (because sometimes competitors
            //might be a slightly differnt format and that will affect the pull for reports
            /*************************************************************************/
            CMM.GenreAnalysisAutomationReport automationReport = new GenreAnalysisAutomationReport();
            automationReport.AnalysisDate = analysisWeek;
            automationReport.CompareDate = compareWeek;
            automationReport.StationID = cmmStation.StationID;
            automationReport.FormatID = ihmStation.FormatID;
            automationReport.IHMCompetitorStationID = ihmStation.StationID;
            automationReport.Add();


            /*************************************************************************/
            //get the template to use and setup the settings
            /*************************************************************************/
            CMM.GenreAnalysisReport genreAnalysisReport = new GenreAnalysisReport(cmmFormat.GenreAnalysisReportTemplateID);
            genreAnalysisReport.DoGenreAnalysis = masterGenreAnalysisReport.DoGenreAnalysis;
            genreAnalysisReport.DoBroadGenreAnalysis = masterGenreAnalysisReport.DoBroadGenreAnalysis;
            genreAnalysisReport.DoEraAnalysis = masterGenreAnalysisReport.DoEraAnalysis;
            genreAnalysisReport.AutomationReport = automationReport;


            /*************************************************************************/
            //settings are set, so run the report and update the Download ID of the 
            //file created
            /*************************************************************************/
            ProcessStation(genreAnalysisReport, cmmStation, cmmFormat, analysisWeek, compareWeek);
            automationReport.Update("PersonnelFileDownloadID", genreAnalysisReport.TemplatePersonnelFileDownloadID);
        }
        public static void ProcessStation(CMM.GenreAnalysisReport genreAnalysisReport, CMM.Station cmmStation, CMM.Format cmmFormat, string currentWeek, string compareWeek)
        {
            /*************************************************************************/
            //Initialize a TRACKER, log
            /*************************************************************************/
            CMM.GenreAnalysisAutomationReportTracker addAutomationReport = new GenreAnalysisAutomationReportTracker();

            /*************************************************************************/
            //reset the analysis report settings for the station to run
            /*************************************************************************/
            genreAnalysisReport.TemplateStationID = cmmStation.StationID;
            genreAnalysisReport.CMMFormat = cmmFormat;
            genreAnalysisReport.CurrentWeek = currentWeek;
            genreAnalysisReport.CompareWeek = compareWeek;

            /*************************************************************************/
            //generate the report, then return back to the previous function
            /*************************************************************************/
            CMM.GenreAnalysisReport.GenerateReport(genreAnalysisReport);
        }
        /*************************************************************************/
        /* EMAIL */
        /*************************************************************************/
        public static CMM.FileDownloadLog SendFormatSummaryEmail(CMM.Format cmmFormat, string currentWeek, string compareWeek, CMM.GenreAnalysisReport genreAnalysisReport)
        {
            /*************************************************************************/
            //get reference to app
            /*************************************************************************/
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(CMM.GenreAnalysisAutomationReportTracker.CriticalMassMediaAppID);

            /*************************************************************************/
            //get list of Stations for this Format and Analysis Week
            /*************************************************************************/
            CMM.GenreAnalysisAutomationReport[] summaryReportStationList = CMM.GenreAnalysisAutomationReport.GetReportListByFormatByAnalsyisDate(cmmFormat.FormatID, currentWeek);

            /*************************************************************************/
            //set some variables
            /*************************************************************************/
            int numStationsAnalyzed = summaryReportStationList.Length;
            int numTotalAlerts = 0;

            /*************************************************************************/
            //Build the Master Excel File and return # of Total Alerts
            /*************************************************************************/
            CMM.FileDownloadLog fileDownloadLog = BuildFormatSummaryExcel(cmmApp, cmmFormat, summaryReportStationList, genreAnalysisReport, ref numTotalAlerts);

            /*************************************************************************/
            //Send Email
            /*************************************************************************/
            #region
            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 346);
            email.EmailRequestID = 222;
            email.Subject = Functions.cmm_replace(email.Subject, "[FORMAT]", cmmFormat.FormatName);
            email.Subject = Functions.cmm_replace(email.Subject, "[DATE]", CMM.Functions.cmm_date(CMM.Functions.Today()));
            email.Message = Functions.cmm_replace(email.Message, "[FORMAT]", cmmFormat.FormatName);
            email.Message = Functions.cmm_replace(email.Message, "[TEMPLATE_NAME]",  genreAnalysisReport.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[GENRE_THRESHOLD]", cmmFormat.GenreAnalysisGenrePlusMinusAlertRange + "%");
            email.Message = Functions.cmm_replace(email.Message, "[BROAD_GENRE_THRESHOLD]", cmmFormat.GenreAnalysisBroadGenrePlusMinusAlertRange + "%");
            email.Message = Functions.cmm_replace(email.Message, "[ERA_THRESHOLD]", cmmFormat.GenreAnalysisEraPlusMinusAlertRange + "%");
            email.Message = Functions.cmm_replace(email.Message, "[STATIONS_ANALYZED]", numStationsAnalyzed);
            email.Message = Functions.cmm_replace(email.Message, "[NUM_ALERTS]", numTotalAlerts);

            string currentRange = CMM.Functions.cmm_date(currentWeek) + "-" + CMM.Functions.cmm_date(CMM.Functions.FridaysDateFromMondaysDate(currentWeek));
            string compareRange = CMM.Functions.cmm_date(compareWeek) + "-" + CMM.Functions.cmm_date(CMM.Functions.FridaysDateFromMondaysDate(compareWeek));

            email.Message = Functions.cmm_replace(email.Message, "[CURRENT_RANGE]", currentRange);
            email.Message = Functions.cmm_replace(email.Message, "[COMPARE_RANGE]", compareRange);

            string downloadLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Analysis Report");
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLink);
            email.CriticalMassMediaAppID = CMM.GenreAnalysisAutomationReportTracker.CriticalMassMediaAppID;
            email.Send();
            #endregion

            /*************************************************************************/
            //Return the File Download ID
            /*************************************************************************/
            return fileDownloadLog; ;

        }
        /*************************************************************************/
        /* EXCEL */
        /*************************************************************************/
        public static CMM.FileDownloadLog BuildFormatSummaryExcel(CMM.CriticalMassMediaApp cmmApp, CMM.Format format, CMM.GenreAnalysisAutomationReport[] summaryReportStationList, CMM.GenreAnalysisReport genreAnalysisReport,  ref int numStationsWithAlerts)
        {
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
            CMM.Format[] formatList = CMM.Format.List();
            CMM.Market[] marketList = CMM.Market.List();
            CMM.Station[] stationList = CMM.Station.CompleteList();
            CMM.Owner[] ownerList = CMM.Owner.List();
            CMM.Genre[] genreList = CMM.Genre.List();
            CMM.GenreBroad[] broadGenreList = CMM.GenreBroad.List();
            CMM.EraType[] eraTypeList = CMM.EraType.List();

            try
            {

                int rowIndex = 0;
                int columnIndex = 0;
                int filterColumnIndex = 0;
                string todaysDate = Functions.Today();
                int worksheetCounter = -1;

                string filePath = Globals.ClientSaveAsPath();
                filePath += "0\\";
                Functions.DirectoryCreate(filePath);

                filePath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(filePath);

                string formatName = format.FormatName;
                formatName = Functions.cmm_replace(formatName, " ", "_");

                string year = Functions.cmm_cstr(Functions.GetYear(todaysDate));
                string month = Functions.cmm_leadingZeros(Functions.GetMonthNumber(todaysDate),2);
                string day = Functions.cmm_leadingZeros(Functions.GetDayOfMonth(todaysDate), 2);
                string dateFormat = year + "_" + month + "_" + day;

                filePath += "Genre_Format_Analysis_" + formatName + "_" + dateFormat + ".xlsx";
                Functions.FileRemove(filePath);

                CMM.CMMExcel cmmExcelFile = new CMMExcel(filePath, false);
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_GREEN");
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_RED");

                for (int tabCounter = 1; tabCounter <= 4; tabCounter++)
                {
                    bool buildSheet = false;
                    string tabName = "";
                    switch (tabCounter)
                    {
                        case 1: //Master
                            buildSheet = true;
                            tabName = "Master";
                            break;
                        case 2: //Genre
                            if (genreAnalysisReport.DoGenreAnalysis)
                            {
                                buildSheet = true;
                                tabName = "Genre Analsyis";
                            }
                            break;
                        case 3: //Broad Genre
                            if (genreAnalysisReport.DoBroadGenreAnalysis)
                            {
                                buildSheet = true;
                                tabName = "Broad Genre Analsyis";
                            }
                            break;
                        case 4: //Era 
                            if (genreAnalysisReport.DoEraAnalysis)
                            {
                                buildSheet = true;
                                tabName = "Era Analsyis";
                            }
                            break;
                    }


                    if (buildSheet)
                    {

                        worksheetCounter++;
                        cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                        cmmExcelFile.FreezePane(1, 2); //freeze

                        /******************************/
                        //Header Row
                        /******************************/
                        #region
                        columnIndex = 0;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "View\nReport", "", 140);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "station");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Market", "market");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Owner", "owner");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Format", "format");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "iHM\nComp", "yesno", 85);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "iHM\nMaster", "station");

                        if ((genreAnalysisReport.DoGenreAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_GENRE)))
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Genre", "genre");
                        }

                        if ((genreAnalysisReport.DoBroadGenreAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_BROAD_GENRE)))
                          {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Broad Genre", "broad genre");
                        }

                        if ((genreAnalysisReport.DoEraAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_ERA)))
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(columnIndex, "Era", "era");
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Analysis\nWeek");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Compare\nWeek", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Spin %\nDiff", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Spin %\nDiff\nAbs", "");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(columnIndex, "Triggered", "", 85);
                        filterColumnIndex = columnIndex;

                        #endregion

                        /******************************/
                        //Data
                        /******************************/
                        #region
                        for (int reportCounter = 0; reportCounter < summaryReportStationList.Length; reportCounter++)
                        {
                            CMM.GenreAnalysisAutomationReport automationReport = summaryReportStationList[reportCounter];
                            CMM.Station cmmStation = CMM.Station.FindStation(stationList, automationReport.StationID);
                            CMM.Station ihmStation = CMM.Station.FindStation(stationList, automationReport.IHMCompetitorStationID);

                            CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);
                            CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                            CMM.Owner cmmOwner = CMM.Owner.Find(ownerList, cmmStation.OwnerID);

                            CMM.FileDownloadLog reportFileDownloadLog = new CMM.FileDownloadLog(automationReport.PersonnelFileDownloadID);
                            string downloadLink = reportFileDownloadLog.DownloadLink();

                            bool isCompetitor = false;
                            if (automationReport.StationID != automationReport.IHMCompetitorStationID)
                            {
                                isCompetitor = true;
                            }
                            CMM.GenreAnalysisAutomationReportTracker[] reportTrackerList = GenreAnalysisAutomationReportTracker.GetTrackerList(automationReport.GenreAnalysisAutomationReportID);

                            switch (tabCounter)
                            {
                                case REPORT_TYPE_MASTER:
                                    //use all of them
                                    break;
                                case REPORT_TYPE_GENRE:
                                    reportTrackerList = Array.FindAll(reportTrackerList, x => x.GenreID >0);
                                    break;
                                case REPORT_TYPE_BROAD_GENRE:
                                    reportTrackerList = Array.FindAll(reportTrackerList, x => x.BroadGenreID > 0);
                                    break;
                                case REPORT_TYPE_ERA:
                                    reportTrackerList = Array.FindAll(reportTrackerList, x => x.EraTypeID > 0);
                                    break;

                            }
                            for (int trackerCounter = 0; trackerCounter < reportTrackerList.Length; trackerCounter++)
                            {
                                CMM.GenreAnalysisAutomationReportTracker reportTracker = reportTrackerList[trackerCounter];

                                string genreName = "N/A";
                                string broadGenreName = "N/A";
                                string eraName = "N/A";
                                bool alertTriggered = false;
                                bool alertNegative = false;

                                if (reportTracker.ChangeAmount < 0)
                                {
                                    alertNegative = true;
                                }
                                double absoluteChangeValue = reportTracker.ChangeAmount;
                                absoluteChangeValue *= 100;
                                absoluteChangeValue = Functions.AbsoluteNumber(absoluteChangeValue);
                                absoluteChangeValue = Functions.cmm_round(absoluteChangeValue);



                                if (reportTracker.GenreID > 0)
                                {
                                    CMM.Genre genre = CMM.Genre.Find(genreList, reportTracker.GenreID);
                                    genreName = genre.GenreName;
                                    if (absoluteChangeValue >= cmmFormat.GenreAnalysisGenrePlusMinusAlertRange)
                                    {
                                        alertTriggered = true;
                                        
                                        //only tracke total alerts on master report
                                        if (tabCounter == REPORT_TYPE_MASTER)
                                        {
                                            numStationsWithAlerts++;
                                        }
                                    }
                                }

                                if (reportTracker.BroadGenreID > 0)
                                {
                                    CMM.GenreBroad genreBroad = CMM.GenreBroad.Find(broadGenreList, reportTracker.BroadGenreID);
                                    broadGenreName = genreBroad.GenreBroadName;
                                    if (absoluteChangeValue >= cmmFormat.GenreAnalysisBroadGenrePlusMinusAlertRange)
                                    {
                                        alertTriggered = true;
                                        //only tracke total alerts on master report
                                        if (tabCounter == REPORT_TYPE_MASTER)
                                        {
                                            numStationsWithAlerts++;
                                        }
                                    }
                                }

                                if (reportTracker.EraTypeID > 0)
                                {
                                    CMM.EraType eraType = CMM.EraType.Find(eraTypeList, reportTracker.EraTypeID);
                                    eraName = eraType.EraTypeName;
                                    if (absoluteChangeValue >= cmmFormat.GenreAnalysisEraPlusMinusAlertRange)
                                    {
                                        alertTriggered = true;
                                        //only tracke total alerts on master report
                                        if (tabCounter == REPORT_TYPE_MASTER)
                                        {
                                            numStationsWithAlerts++;
                                        }
                                    }
                                }

                                //Link
                                rowIndex++;
                                columnIndex = 0;
                                cmmExcelFile.WriteCellDataHyperLink(rowIndex, columnIndex, downloadLink, "View Report");

                                //station
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmStation.StationName, "station");

                                //market
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName, "market");

                                //owner
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmOwner.OwnerName, "owner");

                                //format
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "format");

                                //IsCompeitor
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(isCompetitor), "");
                                cmmExcelFile.CellAlignment("center");

                                //Compeitor
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, ihmStation.StationName, "station");

                                //genre
                                if ((genreAnalysisReport.DoGenreAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_GENRE)))
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreName, "genre");
                                }

                                //broad genre
                                if ((genreAnalysisReport.DoBroadGenreAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_BROAD_GENRE)))
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, broadGenreName, "genre");
                                }

                                //era 
                                if ((genreAnalysisReport.DoEraAnalysis) && ((tabCounter == REPORT_TYPE_MASTER) || (tabCounter == REPORT_TYPE_ERA)))
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, eraName, "era");
                                }

                                //analysis Week
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(automationReport.AnalysisDate), "date");

                                //compare week
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(automationReport.CompareDate), "date");

                                //spin %
                                string writeStyle = "";

                                if (alertNegative)
                                {
                                    writeStyle = "GENRE_REPORT_GENRE_RED";
                                }
                                else
                                {
                                    writeStyle = "GENRE_REPORT_GENRE_GREEN";
                                }
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, reportTracker.ChangeAmount, "percentage", writeStyle);

                                //spin % Diff/Absolute
                                double writePercent = Functions.cmm_divide(absoluteChangeValue, 100);
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writePercent, "percentage");

                                //alert
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(alertTriggered));
                                cmmExcelFile.CellAlignment("center");


                            }
                        }
                        #endregion


                    }




                    //set the filter
                    cmmExcelFile.SetFilter(0, rowIndex + 1, 0, columnIndex + 1, filterColumnIndex, "Yes");



                    /******************************/
                    //Save The File
                    /******************************/
                    cmmExcelFile.Save();




                    /******************************/
                    //Build the Download Log
                    /******************************/

                    downloadLog = CMM.FileDownloadLog.Add(0);

                    downloadLog.CriticalMassMediaAppID = CMM.GenreAnalysisAutomationReportTracker.CriticalMassMediaAppID;
                    downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                    FileInfo fileInfo = new FileInfo(cmmExcelFile.SaveFileName);
                    downloadLog.FileName = fileInfo.Name;
                    downloadLog.Update("FileName", downloadLog.FileName);

                }
            }

            catch
            {

            }

            return downloadLog;


        }
     

        #endregion
        /*************************************************************************/


    }
}
