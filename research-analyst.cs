
using GrapeCity.Documents.Pdf.Annotations;
using System;
using System.Data;
using System.Linq;

namespace CMM
{
    public class ResearchAnalystReport
    {
        //DION_DELETE - remove exclude weekends
        /* DION_DELETE public bool GRCColorG = false;
         public bool GRCColorR = false;
         public bool GRCColorC = false;
         public bool GRCColorX = false;
         */
        // public string ReportProcessingStage = ""; //2.28.22:  So we can see how the report is processing
       // public bool ShowSongCategory = false;


        #region
        /*************************************************************************/
        public const int RESEARCH_ANALYST_REPORT_ALL = 0;
        public const int RESEARCH_ANALYST_REPORT_TYPE_MASHUP = 2;
        public const int RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG = 3;
        public const int RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT = 4;
        public const int RESEARCH_ANALYST_AIRPLAY_LOG = 5;
        public const int RESEARCH_ANALYST_PUSH_CONSOLIDATED = 6;
        public const int RESEARCH_ANALYST_SONG_ROTATION_TRACKER = 7;
        public const int RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_FORMAT_SUMMARY = 8;
        public const int RESEARCH_ANALYST_GENRE_CLUSTER_HOOK = 9;
        /*************************************************************************/

        /*************************************************************************/
        public const int RESEARCH_ANALYST_PROJECT_TYPE_DATE_TYPE_REPORTS = 1;
        public const int RESEARCH_ANALYST_PROJECT_TYPE_DATE_TYPE_WEEKS = 2;
        public const int RESEARCH_ANALYST_PROJECT_TYPE_DATE_TYPE_MONTHS = 3;
        public const int RESEARCH_ANALYST_PROJECT_TYPE_DATE_TYPE_YEARS = 4;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 368; //ResearchAnalystReport
        /*************************************************************************/

        /*************************************************************************/
        public int ResearchAnalystReportID = 0;
        public int ResearchAnalystReportTypeID = 0;
        public int PersonnelID = 0;
         public string ReportName = "";
        public bool SendEmailWhenComplete = false;
        public string ProcessStartTime = "";

        //DION_DELETE 
        //dion_Delete public int PrimaryStationID = 0;
        //dion_Delete public int SafeListID = 0;
        //dion_Delete public bool SafeListColorYes = false;
        //dion_Delete public bool SafeListColorNo = false;
        //dion_Delete public int GSelectorServerDatabaseID = 0;
        //dion_Delete public int GSelectorServerSchedulerDatabaseID = 0;
        //dion_Delete  public int GSelectorDatabaseTypeOption = 1;


        /* projec settings */
        public string ProjectsByTypeDateCustom = "";
        public int ProjectsByTypeDate = 1;
        public int ProjectsByTypeNumber = 0;
        public int ProjectsByTypeMostRecentType = 0;

        public bool ProjectsIHeartMediaOnly = false;
        public bool ProjectsAutoGenerate = false;
        public bool ProjectExceptions = false;
        public int ProjectExceptionCalloutDays = 0;
        public int ProjectExceptionOMTDays = 0;
        public int ProjectMostRecentCallout = 0;
        public int ProjectMostRecentOMT = 0;
        public bool CustomFieldOrder = false;


      //dion_delete_  public int YearQuintileSetupID = 0;
       //_dion_delete_ public int YearQuintileSetupTypeID = 0;
        public int MediabaseFormatIDGRC = 0;
        public CMM.Mediabase.MediabaseFormat MediabaseFormat = new Mediabase.MediabaseFormat();

        public bool GroupProjectsByStation = false;
        public int FontStyleID = 2;
        public bool ReportDefaultSettingsInitialized = false;

        public int ZoomPercentage = 0;
        public bool IncludeGSelectorFullReport = false; //9.6.26

        //Color Options
        public bool ColorSpins = false;
        public bool ColorCRG = false;
        public bool ColorGSelector = false;
        public bool ColorSongScores = false;
        public bool ColorYear = false;
        public bool ColorTAA = false;
        public bool ColorArtistTitleCurrent = false; //9.9.25 - Per Elizabeth
        public bool ColorArtistTitleRecurrent = false;//9.9.25 - Per Elizabeth
        public bool ColorArtistTitleGold = false;//9.9.25 - Per Elizabeth


        public bool ShowPeakChartWeek = false;
        public bool ShowPeakChartPosition = false;

        //control/monitor download usage
        public int PersonnelFileDownloadID = 0;
        public string LastDownloaded = "";
        public int TimesDownloaded = 0;

        //frequencdy/report status
        public int FrequencyType = 0;
        public int FrequencyTypeSub = 0;
        public string FrequencyTypeDayOfMonth = "";
        public string FrequencyTypeDayOfWeek = "";
        public string FrequencyTypeMonthDayOfWeek = "";
        public int FrequencyTypeEverWeekNum = 0;
        public string FrequencyTypeWeek = "";
        public bool FrequencyTypeCreateNow = false;
        public string FrequencyNextRunDate = "";
        public string FrequencyLastRunDate = "";
       //DION_DELETE public bool WaitForSpinsProcessToRun = false;
        public int FrequencyTypeWaitForTAAFormat = 0; //this is the format id
        public string FrequencyMessage = "";
        public int ShowOrder = 0;

        public bool ShowSpotBreaks = false; //3.13.23

        //new project type settings
        public bool ProjectsProjectTypeCallout = false;
        public int ProjectsProjectTypeCalloutMostRecent = 0;
        public int ProjectsProjectTypeCalloutMaxDays = 0;
        public int ProjectsProjectTypeCalloutMostRecentDateType = 0;

        public bool ProjectsProjectTypeOMT = false;
        public int ProjectsProjectTypeOMTMostRecent = 0;
        public int ProjectsProjectTypeOMTMaxDays = 0;
        public int ProjectsProjectTypeOMTMostRecentDateType = 0;

        public bool ProjectsProjectTypeConsolidatedCallout = false;
        public int ProjectsProjectTypeConsolidatedCalloutMostRecent = 0;
        public int ProjectsProjectTypeConsolidatedCalloutMaxDays = 0;
        public int ProjectsProjectTypeConsolidatedCalloutMostRecentDateType = 0;

        public bool ProjectsProjectTypeConsolidatedOMT = false;
        public int ProjectsProjectTypeConsolidatedOMTMostRecent = 0;
        public int ProjectsProjectTypeConsolidatedOMTMaxDays = 0;
        public int ProjectsProjectTypeConsolidatedOMTMostRecentDateType = 0;

        public bool ProjectsProjectTypeCustomConsolidatedCallout = false;
        public int ProjectsProjectTypeCustomConsolidatedCalloutMostRecent = 0;
        public int ProjectsProjectTypeCustomConsolidatedCalloutMaxDays = 0;
        public int ProjectsProjectTypeCustomConsolidatedCalloutMostRecentDateType = 0;

        public bool ProjectsProjectTypeCustomConsolidatedOMT = false;
        public int ProjectsProjectTypeCustomConsolidatedOMTMostRecent = 0;
        public int ProjectsProjectTypeCustomConsolidatedOMTMaxDays = 0;
        public int ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType = 0;

        public int ReportStatus = 0;
        public string ReportStatusMessage = "";
        public bool SaveReport = false;
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public int AppendToProjectID = 0; //8.6.22

        //breakout scale options
        public bool BreakoutScale1UNF = false;
        public bool BreakoutScale2NEG = false;
        public bool BreakoutScale3DDL = false;
        public bool BreakoutScale4NOP = false;
        public bool BreakoutScale5LIK = false;
        public bool BreakoutScale6FAV = false;
        public bool BreakoutScale7POP = false;
        public bool BreakoutScale8PTL = false;
        public bool BreakoutScale9POP2 = false;

        public bool RunGraphMacro = false;
        public bool ShowGRC = true;
        public bool ShowGenreBroad = false; //11.11.23
        public bool ShowGenre = false;
        public bool ShowTempo = false;
        public bool ShowTAA = false;
        public bool ShowTAARank = false;
        public bool ShowTAADate = false;
        public string TAADate = "";
        public bool ShowTAAAverage = false; //decided by using for TAA AVerage

        public bool ShowAirplayHour00 = true;
        public bool ShowAirplayHour01 = true;
        public bool ShowAirplayHour02 = true;
        public bool ShowAirplayHour03 = true;
        public bool ShowAirplayHour04 = true;
        public bool ShowAirplayHour05 = true;
        public bool ShowAirplayHour06 = true;
        public bool ShowAirplayHour07 = true;
        public bool ShowAirplayHour08 = true;
        public bool ShowAirplayHour09 = true;
        public bool ShowAirplayHour10 = true;
        public bool ShowAirplayHour11 = true;
        public bool ShowAirplayHour12 = true;
        public bool ShowAirplayHour13 = true;
        public bool ShowAirplayHour14 = true;
        public bool ShowAirplayHour15 = true;
        public bool ShowAirplayHour16 = true;
        public bool ShowAirplayHour17 = true;
        public bool ShowAirplayHour18 = true;
        public bool ShowAirplayHour19 = true;
        public bool ShowAirplayHour20 = true;
        public bool ShowAirplayHour21 = true;
        public bool ShowAirplayHour22 = true;
        public bool ShowAirplayHour23 = true;

        public bool PostOMTSpinsToDate = false;
        public bool PostOMTSpins6amMid = false;
        public bool PostOMTSpins6am7pm = false;

        //gselector settings
        public bool ShowGSelectorCategory = false;
        public bool ShowGSelectorTempo = false;
        public bool ShowGSelectorMood = false;
        public bool ShowGSelectorEnergy = false;
        public bool ShowGSelectorSoundCode = false;
        public bool ShowGSelectorGenre = false;
        public bool ShowGSelectorTheme = false; //added 2.16.22
        public bool ShowGSelectorSchedule = false;
        public bool ShowGSelectorMusicPointID = false;
        public bool ShowGSelectorContent = false;


        /*
         * public bool ShowGSelectorLogDate = false;
         public string GSelectorLogDate1 = "";
        public bool GSelectorLogDate1UseMostRecent = false;
        public bool GSelectorLogDate1CreateTabLog = false;
         public string GSelectorLogDate2 = "";
        public bool GSelectorLogDate2UseMostRecent = false;
        public bool GSelectorLogDate2CreateTabLog = false;
         public string GSelectorLogDate3 = "";
        public bool GSelectorLogDate3UseMostRecent = false;
        public bool GSelectorLogDate3CreateTabLog = false;
        public bool GSelectorProcessMostRecentLog = false;
        */

        //airplay logs
        public bool ShowArtistFirstNameLastName = false;
        public bool ShowFirstMonitoredDate = false;
        public bool ShowSpinsLastUpdatedDate = false;
       //dion_delete public bool ShowSpinsToDate = false;
        public bool ShowRecordLabelGroup = false;
        public bool ShowRecordLabel= false;
        //dion_delete   public bool AirplayCreateSummaryOnly = false;
        public bool AirplayCreateSummaryTab = false;
        public bool IncludeIndividualStationTabs = false;

        public bool StationDivider = false;  //3.3.22
        //side by side
        public bool RemoveSongsWithNoScores = false;
        public bool ShowNumTestsCount = true;  //this is a non-db field

        //ssong rotation tracker (non-db fields)
        public bool DP1 = false;
        public bool DP2 = false;
        public bool DP3 = false;
        public bool DP4 = false;
        public bool DP5 = false;
         public string StartDate = "";
         public string EndDate = "";
        public int ToleranceMinutes = 0;
        public int MinimnumNumConflicts = 0;
        public int MinimnumNumSameTimeConflicts = 0;

        public bool StationSettingHeartMediaOnly = false;
        public int StationSettingMarketRank = 0;
        public int StationSettingMediabaseFormatID = 0;
        public bool StationSettingResearchDataOnly = false;

        public ResearchAnalystReport.Station[] StationList = null;
        public ResearchAnalystReport.Breakout[] BreakoutList = null;
        public NPG.Song[] UniqueSongList = null;
        public CMM.ResearchAnalystReport.Project[] ProjectList = null;
        public ResearchAnalystReport.Field[] FieldList = null;
        public CMM.Song.SpinsToDate[] SpinsToDateList = null; //this is used for the SpinsToDate, FirstMonitored type fields (primary station)
        public CMM.MediabaseChartRank.PeakWeekResults[] PeakWeekList = null;


        //for side by side logs - track most songs
        public int[] MaxSongsInHourlyPart = new int[24];
        
       //dion_delete public bool PullSpinsToDateData = false;

        //spin option are global and will be run for each station in the station list
        public ResearchAnalystReport.SpinOption[] SpinOptionList = null;
        public ResearchAnalystReport.SpinOption[] FinalSpinOptionList = null;
        public ResearchAnalystReport.AirplayLog[] AirplayLogs = null;
        public ResearchAnalystReport.GSelector[] GSelectorList = null;


        public ResearchAnalystReport.Genre[] GenreList = null;
        public TAA[] AverageTAAList = null;
        public bool AverageTAALoaded = false;

        public CMM.Personnel PersonnelInformation = null;

        //for file processing        
        public string FullFilePath = "";
        public string FileName = "";

        //processing
        public bool ProcessSuccess = false;
         public string ProcessErrorMessage = "";
        public bool ProcessSendEmail = true;

        //check for error - non db fiels
        public bool InValidStep = false;
        public string InValidStepMessage = "";
        public int InValidStepNumber = 0;
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /* Load Initial Report Settings */
        /************************************************************************************************/
        #region
        public ResearchAnalystReport()
        {

        }
        public ResearchAnalystReport(int researchAnalystReportID)
        {
            string localFunction = "ResearchAnalystReport()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-information");
                data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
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
            string localFunction = "ResearchAnalystReport.LoadRecord(" + function + ")";

            try
            {
                this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                this.ResearchAnalystReportTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportTypeID", localFunction));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", localFunction);
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
          //dion_Delete      this.PrimaryStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PrimaryStationID", localFunction));
                this.ProjectsByTypeDate = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsByTypeDate", localFunction));
                this.ProjectsByTypeMostRecentType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsByTypeMostRecentType", localFunction));
                this.ProjectsByTypeNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsByTypeNumber", localFunction));
                this.ProjectsByTypeDateCustom = DatabaseConnect.DataRowField(row, "ProjectsByTypeDateCustom", localFunction);
                this.ProjectsAutoGenerate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsAutoGenerate", localFunction));
                this.ProjectExceptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectExceptions", localFunction));
                this.ProjectExceptionCalloutDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectExceptionCalloutDays", localFunction));
                this.ProjectExceptionOMTDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectExceptionOMTDays", localFunction));
                this.ProjectMostRecentCallout = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectMostRecentCallout", localFunction));
                this.ProjectMostRecentOMT = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectMostRecentOMT", localFunction));

                this.CustomFieldOrder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomFieldOrder", localFunction));

        this.FrequencyTypeWaitForTAAFormat = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyTypeWaitForTAAFormat", localFunction));
                this.SendEmailWhenComplete = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendEmailWhenComplete", localFunction));

                this.ProcessStartTime = DatabaseConnect.DataRowField(row, "ProcessStartTime", localFunction);

                this.StationSettingHeartMediaOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationSettingHeartMediaOnly", localFunction));
                this.StationSettingMarketRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSettingMarketRank", localFunction));
                this.StationSettingMediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationSettingMediabaseFormatID", localFunction));
                this.StationSettingResearchDataOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationSettingResearchDataOnly", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.AppendToProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AppendToProjectID", localFunction));


             //   this.YearQuintileSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "YearQuintileSetupID", localFunction));
             //   this.YearQuintileSetupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "YearQuintileSetupTypeID", localFunction));
                this.MediabaseFormatIDGRC = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatIDGRC", localFunction));
                this.GroupProjectsByStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GroupProjectsByStation", localFunction));
                this.FontStyleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontStyleID", localFunction));
                this.ReportDefaultSettingsInitialized = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReportDefaultSettingsInitialized", localFunction));
                this.IncludeGSelectorFullReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeGSelectorFullReport", localFunction));
                this.ColorYear = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorYear", localFunction));

                //safe list options
                //dion_Delete       this.SafeListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SafeListID", localFunction));
                //dion_Delete       this.SafeListColorYes = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SafeListColorYes", localFunction));
                //dion_Delete       this.SafeListColorNo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SafeListColorNo", localFunction));

                //create report options
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus", localFunction));
                this.ReportStatusMessage = DatabaseConnect.DataRowField(row, "ReportStatusMessage", localFunction);

                //report download options
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.LastDownloaded = DatabaseConnect.DataRowField(row, "LastDownloaded", localFunction);
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded", localFunction));

                //breakout scale options
                this.BreakoutScale1UNF = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale1UNF", localFunction));
                this.BreakoutScale2NEG = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale2NEG", localFunction));
                this.BreakoutScale3DDL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale3DDL", localFunction));
                this.BreakoutScale4NOP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale4NOP", localFunction));
                this.BreakoutScale5LIK = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale5LIK", localFunction));
                this.BreakoutScale6FAV = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale6FAV", localFunction));
                this.BreakoutScale7POP = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale7POP", localFunction));
                this.BreakoutScale8PTL = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale8PTL", localFunction));
                this.BreakoutScale9POP2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutScale9POP2", localFunction));
                this.SaveReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SaveReport", localFunction));

                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                //frequency
                this.FrequencyType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyType", localFunction));
                this.FrequencyTypeSub = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyTypeSub", localFunction));
                this.FrequencyTypeEverWeekNum = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FrequencyTypeEverWeekNum", localFunction));
                this.FrequencyTypeDayOfMonth = DatabaseConnect.DataRowField(row, "FrequencyTypeDayOfMonth", localFunction);
                this.FrequencyTypeDayOfWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeDayOfWeek", localFunction);
                this.FrequencyTypeMonthDayOfWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeMonthDayOfWeek", localFunction);
                this.FrequencyTypeWeek = DatabaseConnect.DataRowField(row, "FrequencyTypeWeek", localFunction);
                this.FrequencyTypeCreateNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FrequencyTypeCreateNow", localFunction));
                this.FrequencyNextRunDate = DatabaseConnect.DataRowField(row, "FrequencyNextRunDate", localFunction);
                this.FrequencyLastRunDate = DatabaseConnect.DataRowField(row, "FrequencyLastRunDate", localFunction);
              //  this.WaitForSpinsProcessToRun = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WaitForSpinsProcessToRun", localFunction));

                this.ZoomPercentage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ZoomPercentage", localFunction));
                if (this.ZoomPercentage == 0)
                {
                    this.ZoomPercentage = 100;
                }
                this.ColorSpins = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorSpins", localFunction));
                this.ColorCRG = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorCRG", localFunction));
                this.ColorGSelector = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorGSelector", localFunction));
                this.ColorSongScores = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorSongScores", localFunction));
                this.ColorTAA = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorTAA", localFunction));
                this.ColorArtistTitleCurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorArtistTitleCurrent", localFunction));
                this.ColorArtistTitleRecurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorArtistTitleRecurrent", localFunction));
                this.ColorArtistTitleGold = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorArtistTitleGold", localFunction));


                this.ShowPeakChartPosition = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowPeakChartPosition", localFunction));
                this.ShowPeakChartWeek = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowPeakChartWeek", localFunction));

                this.RunGraphMacro = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RunGraphMacro", localFunction));
                this.ShowGenre = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGenre", localFunction));
                this.ShowGenreBroad = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGenreBroad", localFunction));
                this.ShowTempo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTempo", localFunction));
                this.ShowTAA = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAA", localFunction));
                this.ShowTAARank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAARank", localFunction));
                this.ShowTAAAverage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAAAverage", localFunction));
                this.ShowTAADate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAADate", localFunction));
                this.TAADate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "TAADate", localFunction));
                this.RemoveSongsWithNoScores = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RemoveSongsWithNoScores", localFunction));
                this.ShowAirplayHour00 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour00", localFunction));
                this.ShowAirplayHour01 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour01", localFunction));
                this.ShowAirplayHour02 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour02", localFunction));
                this.ShowAirplayHour03 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour03", localFunction));
                this.ShowAirplayHour04 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour04", localFunction));
                this.ShowAirplayHour05 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour05", localFunction));
                this.ShowAirplayHour06 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour06", localFunction));
                this.ShowAirplayHour07 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour07", localFunction));
                this.ShowAirplayHour08 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour08", localFunction));
                this.ShowAirplayHour09 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour09", localFunction));
                this.ShowAirplayHour10 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour10", localFunction));
                this.ShowAirplayHour11 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour11", localFunction));
                this.ShowAirplayHour12 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour12", localFunction));
                this.ShowAirplayHour13 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour13", localFunction));
                this.ShowAirplayHour14 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour14", localFunction));
                this.ShowAirplayHour15 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour15", localFunction));
                this.ShowAirplayHour16 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour16", localFunction));
                this.ShowAirplayHour17 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour17", localFunction));
                this.ShowAirplayHour18 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour18", localFunction));
                this.ShowAirplayHour19 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour19", localFunction));
                this.ShowAirplayHour20 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour20", localFunction));
                this.ShowAirplayHour21 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour21", localFunction));
                this.ShowAirplayHour22 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour22", localFunction));
                this.ShowAirplayHour23 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAirplayHour23", localFunction));

                this.PostOMTSpinsToDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PostOMTSpinsToDate", localFunction));
                this.PostOMTSpins6amMid = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PostOMTSpins6amMid", localFunction));
                this.PostOMTSpins6am7pm = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PostOMTSpins6am7pm", localFunction));

                this.ShowArtistFirstNameLastName = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowArtistFirstNameLastName", localFunction));
                this.ShowFirstMonitoredDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFirstMonitoredDate", localFunction));
                this.ShowSpinsLastUpdatedDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSpinsLastUpdatedDate", localFunction));
                this.ShowGRC = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGRC", localFunction));
              //dion_delete  this.ShowSpinsToDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSpinsToDate", localFunction));
                this.ShowRecordLabel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowRecordLabel", localFunction));
                this.ShowRecordLabelGroup = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowRecordLabelGroup", localFunction));
                this.IncludeIndividualStationTabs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeIndividualStationTabs", localFunction));
                this.AirplayCreateSummaryTab = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AirplayCreateSummaryTab", localFunction));
                this.StationDivider = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationDivider", localFunction));

                //gselector
                this.ShowGSelectorCategory = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorCategory", localFunction));
                this.ShowGSelectorTempo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorTempo", localFunction));
                this.ShowGSelectorMood = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorMood", localFunction));
                this.ShowGSelectorEnergy = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorEnergy", localFunction));
                this.ShowGSelectorSoundCode = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorSoundCode", localFunction));
                this.ShowGSelectorGenre = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorGenre", localFunction));
                this.ShowGSelectorContent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorContent", localFunction));
                this.ShowGSelectorTheme = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorTheme", localFunction));
                this.ShowGSelectorSchedule = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorSchedule", localFunction));
   //             this.ShowGSelectorLogDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorLogDate", localFunction));
                this.ShowGSelectorMusicPointID = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGSelectorMusicPointID", localFunction));


                //       this.GSelectorLogDate1 = DatabaseConnect.DataRowField(row, "GSelectorLogDate1", localFunction);
                //     this.GSelectorLogDate1UseMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate1UseMostRecent", localFunction));
                //   this.GSelectorLogDate1CreateTabLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate1CreateTabLog", localFunction));
                // this.GSelectorLogDate2 = DatabaseConnect.DataRowField(row, "GSelectorLogDate2", localFunction);
                //                this.GSelectorLogDate2UseMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate2UseMostRecent", localFunction));
                //              this.GSelectorLogDate2CreateTabLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate2CreateTabLog", localFunction));
                //            this.GSelectorLogDate3 = DatabaseConnect.DataRowField(row, "GSelectorLogDate3", localFunction);
                //          this.GSelectorLogDate3UseMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate3UseMostRecent", localFunction));
                //        this.GSelectorLogDate3CreateTabLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDate3CreateTabLog", localFunction));
                //      this.GSelectorProcessMostRecentLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorProcessMostRecentLog", localFunction));
                //dion_Delete   this.GSelectorServerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseID", localFunction));
                //dion_Delete         this.GSelectorServerSchedulerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerSchedulerDatabaseID", localFunction));
                //dion_Delete         this.GSelectorDatabaseTypeOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorDatabaseTypeOption", localFunction));

                //new project types
                this.ProjectsProjectTypeCallout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCallout", localFunction));
                this.ProjectsProjectTypeCalloutMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCalloutMostRecent", localFunction));
                this.ProjectsProjectTypeCalloutMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCalloutMaxDays", localFunction));
                this.ProjectsProjectTypeCalloutMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCalloutMostRecentDateType", localFunction));

                this.ProjectsProjectTypeOMT = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeOMT", localFunction));
                this.ProjectsProjectTypeOMTMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeOMTMostRecent", localFunction));
                this.ProjectsProjectTypeOMTMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeOMTMaxDays", localFunction));
                this.ProjectsProjectTypeOMTMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeOMTMostRecentDateType", localFunction));

                this.ProjectsProjectTypeConsolidatedCallout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedCallout", localFunction));
                this.ProjectsProjectTypeConsolidatedCalloutMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedCalloutMostRecent", localFunction));
                this.ProjectsProjectTypeConsolidatedCalloutMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedCalloutMaxDays", localFunction));
                this.ProjectsProjectTypeConsolidatedCalloutMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedCalloutMostRecentDateType", localFunction));

                this.ProjectsProjectTypeConsolidatedOMT = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedOMT", localFunction));
                this.ProjectsProjectTypeConsolidatedOMTMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedOMTMostRecent", localFunction));
                this.ProjectsProjectTypeConsolidatedOMTMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedOMTMaxDays", localFunction));
                this.ProjectsProjectTypeConsolidatedOMTMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeConsolidatedOMTMostRecentDateType", localFunction));

                this.ProjectsProjectTypeCustomConsolidatedCallout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedCallout", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedCalloutMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedCalloutMostRecent", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedCalloutMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedCalloutMaxDays", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedCalloutMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedCalloutMostRecentDateType", localFunction));

                this.ProjectsProjectTypeCustomConsolidatedOMT = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedOMT", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedOMTMostRecent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedOMTMostRecent", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedOMTMaxDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedOMTMaxDays", localFunction));
                this.ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType", localFunction));

                this.FrequencyMessage = DatabaseConnect.DataRowField(row, "FrequencyMessage", localFunction);
                this.ShowSpotBreaks = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSpotBreaks", localFunction));

                if (this.MediabaseFormatIDGRC > 0)
                {
                    this.MediabaseFormat = new Mediabase.MediabaseFormat(this.MediabaseFormatIDGRC);
                }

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
        /************************************************************************************************/

        /************************************************************************************************/
        /* General Update Settings */
        /************************************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ResearchAnalystReport.MasterTableID, fieldName, this.ResearchAnalystReportID, fieldValue, trackChanges);
        }
        public static void Update(int researchAnalystReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);
            report.Update(fieldName, fieldValue, trackChanges);
        }
        public string Update()
        {
            this.Update("ReportName", this.ReportName);         
            return CMM.JSON.jsonWrite(true, this.ResearchAnalystReportID.ToString());
        }
        public void UpdateProcessingStatus(string processingStatus, int stepNumber, int totalNumSteps, bool showSteps = true)
        {
            DateTime dateTimeNow = DateTime.Now;
            string timeStamp = Functions.cmm_time(dateTimeNow.ToString());
            string finalWrite = "";

            if (showSteps)
            {
                finalWrite = timeStamp + ": Step " + stepNumber + " of " + totalNumSteps + ": " + processingStatus;
            }
            else
            {
                finalWrite = timeStamp + ": " + processingStatus;

            }
            this.Update("ReportStatusMessage", finalWrite);
        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /*  Add/Remove/Copy Setttings */
        /************************************************************************************************/
        #region
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@ResearchAnalystReportTypeID", this.ResearchAnalystReportTypeID);
                this.ResearchAnalystReportID = data.NewID(true);
            }
            finally
            {
                data.Dispose();
            }
        }

        public static void RemoveSelected(string researchAnalystReportIDList)
        {
            string[] arrayResearchAnalystReportList = Functions.Split(researchAnalystReportIDList);

            for (int counter = 0; counter < arrayResearchAnalystReportList.Length; counter++)
            {
                int researchAnalystReportID = Functions.cmm_cint(arrayResearchAnalystReportList[counter]);
                if (researchAnalystReportID > 0)
                {
                    Remove(researchAnalystReportID);
                }
            }

        }
        public void Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
        }
        public static void Remove(int researchAnalystReportID)
        {
            CMM.ResearchAnalystReport researchAnalystReport = new CMM.ResearchAnalystReport(researchAnalystReportID);
            researchAnalystReport.Remove();
        }
        public static string Copy(int researchAnalystReportID, string copyReportName)
        {
            DatabaseConnect data = new DatabaseConnect();
            int newResearchAnalystReportID = 0;
            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-copy");
                data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                newResearchAnalystReportID = data.NewID(true);
            }
            finally
            {
                data.Dispose();
            }

            CMM.ResearchAnalystReport copyResearchAnalystReport = new CMM.ResearchAnalystReport(newResearchAnalystReportID);
            copyResearchAnalystReport.Update("ReportName", copyReportName);

            //because of the airplay logs we need to redo them
            CMM.ResearchAnalystReport.AirplayLog[] airplayLogList = ResearchAnalystReport.AirplayLog.List(researchAnalystReportID);
            for (int airplayCounter = 0; airplayCounter < airplayLogList.Length; airplayCounter++)
            {
                CMM.ResearchAnalystReport.AirplayLog airplayLog = airplayLogList[airplayCounter];
                airplayLog.LoadStations();

                CMM.ResearchAnalystReport.AirplayLog newAirPlayLog = new CMM.ResearchAnalystReport.AirplayLog();
                newAirPlayLog.ResearchAnalystReportID = newResearchAnalystReportID;
                newAirPlayLog.Add();
                newAirPlayLog.Update("ShowOrder", airplayLog.ShowOrder);
                newAirPlayLog.Update("TabName", airplayLog.TabName);

                for (int stationCounter = 0; stationCounter < airplayLog.StationList.Length; stationCounter++)
                {
                    CMM.ResearchAnalystReport.AirplayLogStation airplayLogStation = airplayLog.StationList[stationCounter];

                    CMM.ResearchAnalystReport.AirplayLogStation newAirplayLogStation = new AirplayLogStation();
                    newAirplayLogStation.ResearchAnalystReportAirplayLogID = newAirPlayLog.ResearchAnalystReportAirplayLogID;
                    newAirplayLogStation.StationID = airplayLogStation.StationID;
                    newAirplayLogStation.AirplayLogDate = airplayLogStation.AirplayLogDate;
                    newAirplayLogStation.AirplayLogDateYesterday = airplayLogStation.AirplayLogDateYesterday;
                    newAirplayLogStation.Add();
                }
            }
            return copyResearchAnalystReport.ResearchAnalystReportID.ToString();
        }
        /************************************************************************************************/
        public bool ShowColorTAAOptions()
        {
            bool showOptions = false;
            if (this.StationList == null)
            {
                this.LoadStations();
            }

            for (int counter = 0; counter < this.StationList.Length; counter++)
            {
                ResearchAnalystReport.Station reportStation = this.StationList[counter];
                if ((reportStation.ShowTAA) || (reportStation.UseForTAAAverage))
                {
                    showOptions = true;
                }
            }
            return showOptions;
        }
        public bool ShowColorGSelectorOptions()
        {
            if (this.GSelectorList == null)
            {
                this.LoadGSelectorOptions();
            }

            if (this.GSelectorList.Length == 0)
            {
                return false;
            }
            return true;
           
        }
        public bool ShowColorSpinOptions()
        {
            if (this.SpinOptionList == null)
            {
                this.LoadSpinOptions();
            }

            if (this.SpinOptionList.Length == 0)
            {
                return false;
            }
            return true;

        }
        public bool ShowColorScoresOptions()
        {
            if (this.BreakoutList == null)
            {
                this.LoadBreakouts();
            }

            if (this.BreakoutList.Length == 0)
            {
                return false;
            }
            return true;

        }

        /************************************************************************************************/
        public static ResearchAnalystReport[] AffectedByStation(int stationID , int reportType )
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ResearchAnalystReport[] theList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReport.AffectedByStation";
            try
            {
                data.StoredProcedure = "Montage_Processes";
                data.AddParam("@type", "research-analyst-report-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new ResearchAnalystReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ResearchAnalystReport();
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
                data.Dispose();
                dt.Dispose();
            }

            theList = Array.FindAll(theList, x => x.ResearchAnalystReportTypeID == reportType);


            return theList;
        }
        public static ResearchAnalystReport GenerateReport(int researchAnalystReportID, bool validateSpinsDates = true, bool sendEmail = true)
        {
            ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);
           
            switch (researchAnalystReport.ResearchAnalystReportTypeID)
            {
                case RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG:
                    SideBySideLog.GenerateReport.Build(researchAnalystReport.ResearchAnalystReportID, validateSpinsDates);
                    break;
                case RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT:
                    ExposureReport.GenerateReport.Build(researchAnalystReport.ResearchAnalystReportID, true);
                    break;
                case RESEARCH_ANALYST_REPORT_TYPE_MASHUP:
                    researchAnalystReport = ResearchMashup.GenerateReport.Build(researchAnalystReportID, validateSpinsDates, sendEmail);
                    break;
                case RESEARCH_ANALYST_AIRPLAY_LOG:
                    CMM.AirplayLog.GenerateReport.Build(researchAnalystReportID);
                    break;
            }
            return researchAnalystReport;
        }
        public int GenerateReportProcesses(bool validateSpinsDates, int stepNumber, int totalNumSteps)
        {

            //-----------------------------------------------------------------------------------------
            //load stations - always load first to make sure the other processes have proper stations
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Stations..", stepNumber, totalNumSteps); 
            this.LoadStations();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load the airplay logs
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Airplay Logs..", stepNumber, totalNumSteps);
            this.LoadAirplayLogs(true, true); //load the stations for each log and the daily spins
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load the breakouts
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Breakouts..", stepNumber, totalNumSteps);
            this.LoadBreakouts();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load the projects
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Projects..", stepNumber, totalNumSteps);
            //if we want to auto generate the projects, then do that now
            if (this.ProjectsAutoGenerate)
            {
                this.ProjectsAutoPickProjects();
                this.ProjectsUpdateShowOrder();
            }

            this.LoadProjectsByDate(true); //load the tests by test date (decsc) for most recent porpuss
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load gselector
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading GSelector Options..", stepNumber, totalNumSteps);
            this.LoadGSelectorOptions();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load fields
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Fields..", stepNumber, totalNumSteps);
            this.LoadFields();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //load the spin options and compute the dates
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Spins Options..", stepNumber, totalNumSteps);
            this.LoadSpinOptions();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }

            stepNumber++;
            this.UpdateProcessingStatus("Compute Spin Options Dates..", stepNumber, totalNumSteps);
            this.ComputeSpinDates();

            #endregion

            //-----------------------------------------------------------------------------------------
            /* validate spin dates*/
            //-----------------------------------------------------------------------------------------                        
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Validating Spins Dates..", stepNumber, totalNumSteps);
            this.ValidDateSpinDates(validateSpinsDates);
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //based on all the stations and then spin options, load the spin counts
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Loading Station Spin Counts..", stepNumber, totalNumSteps);
            this.LoadStationSpinCounts();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //now get a list of all the songs from test data and spin counts and dupe them out
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Getting Unique Song List and Song Information..", stepNumber, totalNumSteps);
            this.GetUniqueSongs(true);
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //Tag Airplay Logs have valid songs (in unique list)
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Remove Bad Songs from Airplay Logs (if Applicable)..", stepNumber, totalNumSteps);
            this.RemoveBadSongsFromAirplayLog();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //sort by artist title
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Sorting By Artist/Title..", stepNumber, totalNumSteps);
            NPG.Song.SortByArtistTitle(this.UniqueSongList);
            #endregion

            //-----------------------------------------------------------------------------------------
            //Record label Information
            //-----------------------------------------------------------------------------------------
            #region     
            stepNumber++;
            this.UpdateProcessingStatus("Load Record Lable Information (If Applicable)..", stepNumber, totalNumSteps);
            this.LoadRecordLabelInformation(this.UniqueSongList);
            #endregion

            //-----------------------------------------------------------------------------------------
            //tag the Genre/GRC/Tempo before we seperate out to proper locations
            //-----------------------------------------------------------------------------------------
            #region  
            stepNumber++;
            this.UpdateProcessingStatus("Set Genre/Tempo/GRC..", stepNumber, totalNumSteps);
            this.SetGenreTempoCRG();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion
      

            //-----------------------------------------------------------------------------------------
            //color year
            //-----------------------------------------------------------------------------------------
            #region   
            stepNumber++;
            this.UpdateProcessingStatus("Color Song Year..", stepNumber, totalNumSteps);
            this.SetSongYearColor();
            #endregion

            //-----------------------------------------------------------------------------------------
            //We should now have a unique song list with all the information needed for those songs
            //-----------------------------------------------------------------------------------------

            //-----------------------------------------------------------------------------------------
            //set the unique song list to each station
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Set Song List to each station..", stepNumber, totalNumSteps);
            this.SetStationUniqueSongList();
            #endregion

            //-----------------------------------------------------------------------------------------
            //tag gselector settings
            //-----------------------------------------------------------------------------------------
            #region                
            stepNumber++;
            this.UpdateProcessingStatus("Set GSelector Settings..", stepNumber, totalNumSteps);
            this.SetGSelectorSettingsV2();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //set TAA Scores
            //-----------------------------------------------------------------------------------------
            #region                
            stepNumber++;
            this.UpdateProcessingStatus("Set TAA..", stepNumber, totalNumSteps);
            this.SetTAAScore_V2();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //Compute Station Counts And Averages (Spins)
            //-----------------------------------------------------------------------------------------
            #region                
            stepNumber++;
            this.UpdateProcessingStatus("Compute Station Counts and Averages..", stepNumber, totalNumSteps);
            this.ComputeStationCountsAndAverages();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //color all the spin opsion
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Color Spin Options..", stepNumber, totalNumSteps);
            this.ComputeStationSpinAveragesQuintiles();
            this.ColorSpinOptions();
            #endregion

            //-----------------------------------------------------------------------------------------
            //Need to assign songs to the each breakout so we can do counts
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Assign Songs To Breakouts..", stepNumber, totalNumSteps);
            this.AssignSongsToBreakouts();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //now for each breakout
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Assign Projects To Breakouts..", stepNumber, totalNumSteps);
            this.AssignProjectsToBreakouts();
            this.AssignSongsToBreakoutProjects();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

           

            //-----------------------------------------------------------------------------------------
            //now get the scores for each song in each project in each breakouts
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Set Scores to Breakout Projects..", stepNumber, totalNumSteps);
            this.SetScoresToBreakoutProjects();  
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //color the breakout quinitils
            //-----------------------------------------------------------------------------------------
            #region
            stepNumber++;
            this.UpdateProcessingStatus("Color Breakout Quintiles..", stepNumber, totalNumSteps);
            this.SetQuintilesForBreakouts();
            #endregion

            //-----------------------------------------------------------------------------------------
            //Calculate Test Counts
            //-----------------------------------------------------------------------------------------
            #region 
            stepNumber++;
            this.UpdateProcessingStatus("Get Test Counts By Project..", stepNumber, totalNumSteps);
            this.GetTestCountsByProjects();
            if (!this.ProcessSuccess)
            {
                return stepNumber;
            }
            #endregion

            //-----------------------------------------------------------------------------------------
            //Order Projects back to original order
            //-----------------------------------------------------------------------------------------
            #region
            this.SetProjectOrder();
            #endregion

            //-----------------------------------------------------------------------------------------
            //If we havse SpinsToDate Fields we want to show, then we need to load the
            //spins to date log for the main station
            //-----------------------------------------------------------------------------------------
            #region
            this.LoadSpinsToDateFieldOptions();
            #endregion

            //-----------------------------------------------------------------------------------------
            //Get Peak Stats
            //-----------------------------------------------------------------------------------------
            #region
            this.SetPeakWeekValues();
            #endregion

            return stepNumber;
        }


        public bool ShowSpinsToDateMessage()
        {
            bool showSpinsMessage = false;
            if (this.SpinOptionList == null)
            {
                this.LoadSpinOptions();
            }

            for (int counter = 0; counter < this.SpinOptionList.Length; counter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[counter];
                if (spinOption.SpinDateRangeOption == ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE)
                {
                    showSpinsMessage = true;
                }
            }

            return showSpinsMessage;
        }
        /************************************************************************************************/
        /* List */
        /************************************************************************************************/
        public static ResearchAnalystReport[] ListByPersonnel(int personnelID, int researchAnalystReportTypeID = RESEARCH_ANALYST_REPORT_TYPE_MASHUP)
        {
            string localFunction = "researchAnalystReport.ListByPersonnel";
            ResearchAnalystReport[] list = new ResearchAnalystReport[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-list-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@ResearchAnalystReportTypeID", researchAnalystReportTypeID);
                dt = data.GetData(true, localFunction);
                list = new ResearchAnalystReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResearchAnalystReport();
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


            //for airplay logs we only want to get the ones that ar emarked save
            if (researchAnalystReportTypeID == RESEARCH_ANALYST_AIRPLAY_LOG)
            {
                list = Array.FindAll(list, x => x.SaveReport == true);
            }
            return list;

        }
        public static ResearchAnalystReport[] ListToProcess(int researchAnalystReportTypeID = RESEARCH_ANALYST_REPORT_TYPE_MASHUP)
        {
            string localFunction = "ResearchAnalystReport.ListToProcess";
            ResearchAnalystReport[] list = new ResearchAnalystReport[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-process-list");
                data.AddParam("@ResearchAnalystReportTypeID", researchAnalystReportTypeID);
                dt = data.GetData(true, localFunction);
                list = new ResearchAnalystReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResearchAnalystReport();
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
        public static ResearchAnalystReport[] CompleteReportList(int researchAnalystReportTypeID = RESEARCH_ANALYST_REPORT_TYPE_MASHUP)
        {
            string localFunction = "ResearchAnalystReport.CompleteReportList";
            ResearchAnalystReport[] list = new ResearchAnalystReport[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-complete-list");
                data.AddParam("@ResearchAnalystReportTypeID", researchAnalystReportTypeID);
                dt = data.GetData(true, localFunction);
                list = new ResearchAnalystReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResearchAnalystReport();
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
        /************************************************************************************************/

        public static void PurgeReports(int researchAnalystReportTypeID, int numWeeks)
        {
            string localFunction = "ResearchAnalystReport.Cleanup()";
            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-clean-up");
                data.AddParam("@NumWeeks", numWeeks);
                data.AddParam("@ResearchAnalystReportTypeID", researchAnalystReportTypeID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static void TriggerToRunReport(int researchAnalystReportID)
        {
            CMM.ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);
            researchAnalystReport.TriggerToRunReport();
        }
        public void TriggerToRunReport()
        {
            this.Update("FrequencyNextRunDate", "getdate()");
            this.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);

        }        /************************************************************************************************/

        #endregion
        /************************************************************************************************/

        /************************************************************************************************/

            public static ResearchAnalystReport[] GetReportsByProjectID(int projectID)
        {
            string localFunction = "ResearchAnalystReport.GetReportsByProjectID()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.ResearchAnalystReport[] researchAnalystReportList = new ResearchAnalystReport[0];
            int counter = -1;
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-find-report-by-projectid");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                researchAnalystReportList = new ResearchAnalystReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    counter++;
                    researchAnalystReportList[counter] = new ResearchAnalystReport();
                    researchAnalystReportList[counter].LoadRecord(row, localFunction);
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

            return researchAnalystReportList;
        }
        public string WriteNextRunDate()
        {
            string nextRunDate = CMM.Functions.cmm_date(this.FrequencyNextRunDate);
            if (string.IsNullOrEmpty(nextRunDate))
            {
                nextRunDate = this.FrequencyMessage;
            }

            if (string.IsNullOrEmpty(nextRunDate))
            {
                nextRunDate = "N/A";
            }

            return nextRunDate;
        }

        public static void ReOrderList()
        {
            
            string[] reportIDArray = Functions.Split(Functions.FormData("ResearchAnalystReportID"));

            int showOrder = 0;
            for (int counter = 0; counter < reportIDArray.Length; counter++)
            {
                int researchAnalystReportID = Functions.cmm_cint(reportIDArray[counter]);
                showOrder++;
                ResearchAnalystReport.Update(researchAnalystReportID, "ShowOrder", showOrder);
            }
        }
        public static string UpdateSettings()
        {
            int stepNumber = CMM.Functions.cmm_cint(CMM.Functions.FormData("SaveSettingStep"));
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            CMM.ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);
            CMM.Personnel personnel = new Personnel(personnelID);

            switch (stepNumber)
            {
                case 1: //report name
                    #region
                    string reportName = Functions.FormData("ReportName");
                    int researchAnalystReportTypeID = CMM.Functions.FormDataNumber("researchAnalystReportTypeID");
                    //make sure we have a report name
                    if (string.IsNullOrEmpty(reportName))
                    {
                        return JSON.jsonWrite(false, "You need to enter a name for the report");
                    }

                    if (researchAnalystReportID == 0)
                    {
                        researchAnalystReport.PersonnelID = personnelID;
                        researchAnalystReport.Add();
                        researchAnalystReport.Update("ResearchAnalystReportTypeID", researchAnalystReportTypeID);
                    }
                    else
                    {
                        //grab the one we are working on
                        researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);
                    }

                    if (researchAnalystReport.ResearchAnalystReportID == 0)
                    {
                        return JSON.jsonWrite(false, "There was a problem initializing your OMT WorkSheet");
                    }
                    //let's update the report name and move on
                    researchAnalystReport.Update("ReportName", reportName);
                    break;
                #endregion               
                case 2: //station(s)
                    #region
                    //nothing to do hear. Processing done on station level
                    break;
                #endregion
                case 4: //Projects
                    break;
                case 5: //Breakouts
                   
                case 6: //Spins Information
                    
                    break;
                case 7: //SafeList
                    
                case 9: //Finsihed
                    #region
                    break;
                    #endregion;
            }


            return JSON.jsonWrite(true, researchAnalystReport.ResearchAnalystReportID.ToString());

        }
        
        public static void UpdateFrequencySetttings()
        {
            #region          
            int frequencyTypeWaitForTAAFormat = CMM.Functions.FormDataNumber("FrequencyTypeWaitForTAAFormat");
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            int frequencyType = CMM.Functions.FormDataNumber("FrequencyType");
            int frequencyTypeSub = CMM.Functions.FormDataNumber("FrequencyTypeSub");
            string frequencyTypeDayOfMonth = Functions.FormData("FrequencyTypeDayOfMonth");
            string frequencyTypeDayOfWeek = Functions.FormData("FrequencyTypeDayOfWeek");
            string frequencyTypeMonthDayOfWeek = Functions.FormData("FrequencyTypeMonthDayOfWeek");
            string frequencyDateToRun = CMM.Functions.cmm_date(Functions.FormData("FrequencyDateToRun"));
            int frequencyTypeEverWeekNum = CMM.Functions.FormDataNumber("FrequencyTypeEverWeekNum");
            int frequencyTypeCreateNow = CMM.Functions.FormDataNumber("FrequencyTypeCreateNow");
            string frequencyTypeWeek = Functions.FormData("FrequencyTypeWeek");
            int appendToProjectID = CMM.Functions.FormDataNumber("AppendToProjectID");

            CMM.ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);

            switch (frequencyType)
            {
                case 1: //one time
                    #region                  
                    //we are good, so blank out the other options
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyTypeCreateNow = 1;
                    break;
                #endregion
                case 2: //Every Week
                    #region                    
                    //we are good, so reset the other variables
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 3: //Every Month
                    #region
                    switch (frequencyTypeSub)
                    {
                        case 1: //specific days
                            #region                            
                            //we are good, so blank out the other options
                            frequencyTypeWeek = "";
                            frequencyTypeDayOfWeek = "";
                            frequencyTypeMonthDayOfWeek = "";
                            #endregion
                            break;
                    }
                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 4: //right now
                    #region
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    #endregion
                    break;
                case 5: //Whenever Project is Ready
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    break;
                case 6: //TAA
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    break;
                case 7: //apend
                    frequencyTypeSub = 0;
                    frequencyTypeDayOfMonth = "";
                    frequencyTypeDayOfWeek = "";
                    frequencyTypeMonthDayOfWeek = "";
                    frequencyTypeWeek = "";
                    frequencyDateToRun = "";
                    break;
            }
            report.Update("FrequencyType", frequencyType);
            report.Update("FrequencyTypeSub", frequencyTypeSub);
            report.Update("FrequencyTypeDayOfMonth", frequencyTypeDayOfMonth);
            report.Update("FrequencyTypeDayOfWeek", frequencyTypeDayOfWeek);
            report.Update("FrequencyTypeEverWeekNum", frequencyTypeEverWeekNum);
            report.Update("FrequencyTypeWeek", frequencyTypeWeek);
            report.Update("FrequencyTypeMonthDayOfWeek", frequencyTypeMonthDayOfWeek);
            report.Update("FrequencyTypeCreateNow", frequencyTypeCreateNow);
            report.Update("FrequencyTypeWaitForTAAFormat", frequencyTypeWaitForTAAFormat);

            report.Update("appendToProjectID", appendToProjectID);
            #endregion;
        }
        public bool SpinsToDateCheck()
        {
            //this is accessed fromt eh web site to see if we need to display SpinsToDate
            bool spinsToDateCheck = false;

            this.LoadSpinOptions();
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                switch (spinOption.SpinDateRangeOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                        spinsToDateCheck = true;
                        break;
                }
            }


            return spinsToDateCheck;
        }

        /************************************************************************************************/

        /************************************************************************************************/
        public static string ReportTypeName(int researchAnalystReportTypeID)
        {
            string reportTypeName = "N/A";

            switch (researchAnalystReportTypeID)
            {
                case ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_EXPOSURE_REPORT:
                    reportTypeName = "Exposure Report";
                    break;
                case ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG:
                    reportTypeName = "Side By Side Log";
                    break;
                case ResearchAnalystReport.RESEARCH_ANALYST_AIRPLAY_LOG:
                    reportTypeName = "Airplay Log";
                    break;
                case ResearchAnalystReport.RESEARCH_ANALYST_PUSH_CONSOLIDATED:
                    reportTypeName = "Push Consolidated";
                    break;
                case ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_MASHUP:
                    reportTypeName = "Mashup";
                    break;
                case ResearchAnalystReport.RESEARCH_ANALYST_SONG_ROTATION_TRACKER:
                    reportTypeName = "Song Rotation Tracker";
                    break;
            }

            return reportTypeName;
        }
         public string ReportTypeName()
        {
            return ReportTypeName(this.ResearchAnalystReportTypeID);
        }
        
        /************************************************************************************************/

        /************************************************************************************************/
        /* Music Point Matching */
        /************************************************************************************************/
        public void MusicPointMappingTableClear()
        {
            /* DJR - 8.20.20 */
            /* This will will clear out the table */
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-music-point-clear-out-table");
                data.AddParam("@ResearchAnalystReportTypeID", this.ResearchAnalystReportTypeID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }
        }
        public void MusicPointMappingTableAdd(int musicPointID)
        {
            /* DJR - 8.20.20 */
            /* This will will clear out the table */
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-music-point-add-to-table");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@MusicPointID", musicPointID);
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }
        }
      
      
        /************************************************************************************************/
        /* Project Settings */
        /************************************************************************************************/
        #region             
        public void LoadProjects(bool loadTestData = false)
        {
            //this will get the project list and load the test data
            this.ProjectList = CMM.ResearchAnalystReport.Project.List(this.ResearchAnalystReportID);
            this.RemoveProjectsWithByStation();


            if (loadTestData)
            {
                for (int counter = 0; counter < this.ProjectList.Length; counter++)
                {
                    CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[counter];
                    reportProject.TestInfo = new CMM.Test.TestData(reportProject.ProjectID);
                }
            }
        }
        public void LoadProjectsByDate(bool loadTestData = false)
        {
            try
            {
                //this will get the project list and load the test data
                this.ProjectList = CMM.ResearchAnalystReport.Project.ListByDate(this.ResearchAnalystReportID);
                this.RemoveProjectsWithByStation();

                if (loadTestData)
                {
                    for (int counter = 0; counter < this.ProjectList.Length; counter++)
                    {
                        CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[counter];
                        reportProject.TestInfo = new CMM.Test.TestData(reportProject.ProjectID);
                    }
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Problem loading projects";
            }
        }
        public void RemoveProjectsWithByStation()
        {

            if (this.StationList == null)
            {
                this.LoadStations();
            }

            for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
            {
                ResearchAnalystReport.Project reportProject = this.ProjectList[projectCounter];
                CMM.Project cmmProject = reportProject.ProjectInfo;
                CMM.SalesOrder salesOrder = cmmProject.SalesOrderInformation;
                reportProject.ValidRecord = false;

                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                    if (reportStation.StationID == salesOrder.StationID)
                    {
                        if (reportStation.ShowResearchScores)
                        {
                            reportProject.ValidRecord = true;

                        }
                    }
                }
            }

            for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
            {
                ResearchAnalystReport.Project reportProject = this.ProjectList[projectCounter];
                if (!reportProject.ValidRecord)
                {
                    ResearchAnalystReport.Project.Remove(reportProject.ResearchAnalystReportProjectID);
                }
               
            }

           this.ProjectList = Array.FindAll(this.ProjectList, x => x.ValidRecord);

        }
        public void SetProjectOrder()
        {
            //get the reports in the order wanted
            ResearchAnalystReport.Project[] projectList = ResearchAnalystReport.Project.List(this.ResearchAnalystReportID);

            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
            {
                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];

                if (reportBreakout.ColumnType == Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE)
                {
                    for (int breakoutProjectCounter = 0;  breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                    {
                        ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                        breakoutProject.ShowOrder = -1;

                        for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                        {
                            ResearchAnalystReport.Project project = projectList[projectCounter];

                            if (breakoutProject.ResearchAnalystReportProjectID == project.ResearchAnalystReportProjectID)
                            {
                                breakoutProject.ShowOrder = project.ShowOrder;
                                break;
                            }
                        }
                    }


                    reportBreakout.ProjectList = reportBreakout.ProjectList.OrderBy(a => a.ShowOrder).ToList().ToArray();

                }
            }

            

        }
        /*------------------------------------------------------------------------------*/
        public static void ProjectAdd(int researchAnalystReportID, int projectID)
        {
            CMM.ResearchAnalystReport.Project project = new CMM.ResearchAnalystReport.Project();
            project.ResearchAnalystReportID = researchAnalystReportID;
            project.ProjectID = projectID;
            project.Add();
           
        }
        public static void ProjectAddBulk(int researchAnalystReportID, string projectList)
        {
            string[] projectArray = Functions.Split(projectList);

            for (int counter = 0; counter < projectArray.Length; counter++)
            {
                int projectID = Functions.cmm_cint(projectArray[counter]);
                if (projectID > 0)
                {
                    ProjectAdd(researchAnalystReportID, projectID);
                }
            }
        }
        /*------------------------------------------------------------------------------*/
        public static void ProjectRemove(int researchAnalystReportProjectID)
        {
            CMM.ResearchAnalystReport.Project.Remove(researchAnalystReportProjectID);

        }
        public static void ProjectRemoveBulk(int researchAnalystReportID, string recordList)
        {
            string[] recordArray = Functions.Split(recordList);

            for (int counter = 0; counter < recordArray.Length; counter++)
            {
                int researchAnalystReportProjectID = Functions.cmm_cint(recordArray[counter]);

                if (researchAnalystReportProjectID > 0)
                {
                    ResearchAnalystReport.ProjectRemove(researchAnalystReportProjectID);
                }
            }
        }
        /*------------------------------------------------------------------------------*/
        public static void ProjectSettingsUpdate(int researchAnalystReportID)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);
            report.ProjectSettingsUpdate();
        }
        public void ProjectSettingsUpdate()
        {
            bool projectsAutoGenerate = Functions.FormDataBool("ProjectsAutoGenerate");
            if (projectsAutoGenerate != this.ProjectsAutoGenerate)
            {
                this.ProjectsAutoGenerate = projectsAutoGenerate;
                this.Update("ProjectsAutoGenerate", this.ProjectsAutoGenerate);
            }

            int projectsByTypeDate = Functions.FormDataNumber("ProjectsByTypeDate");
            if (projectsByTypeDate != this.ProjectsByTypeDate)
            {
                this.ProjectsByTypeDate = projectsByTypeDate;
                this.Update("ProjectsByTypeDate", Functions.FormDataNumber("ProjectsByTypeDate"));
            }

            int projectsByTypeNumber = Functions.FormDataNumber("ProjectsByTypeNumber");
            if (projectsByTypeNumber != this.ProjectsByTypeNumber)
            {
                this.ProjectsByTypeNumber = projectsByTypeNumber;
                this.Update("ProjectsByTypeNumber", this.ProjectsByTypeNumber);
            }

            int projectsByTypeMostRecentType = Functions.FormDataNumber("ProjectsByTypeMostRecentType");
            if (projectsByTypeMostRecentType != this.ProjectsByTypeMostRecentType)
            {
                this.ProjectsByTypeMostRecentType = projectsByTypeMostRecentType;
                this.Update("projectsByTypeMostRecentType", this.ProjectsByTypeMostRecentType);
            }

            string projectsByTypeDateCustom = Functions.FormDataDate("ProjectsByTypeDateCustom");
            if (projectsByTypeDateCustom != this.ProjectsByTypeDateCustom)
            {
                this.ProjectsByTypeDateCustom = projectsByTypeDateCustom;
                this.Update("ProjectsByTypeDateCustom", this.ProjectsByTypeDateCustom);
            }


            if (projectsAutoGenerate)
            {
                bool projectsProjectTypeCallout = Functions.FormDataBool("ProjectsProjectTypeCallout"); ;
                int projectsProjectTypeCalloutMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeCalloutMostRecent");
                int projectsProjectTypeCalloutMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeCalloutMaxDays");
                int projectsProjectTypeCalloutMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeCalloutMostRecentDateType");
                this.Update("ProjectsProjectTypeCallout", projectsProjectTypeCallout);
                this.Update("ProjectsProjectTypeCalloutMostRecent", projectsProjectTypeCalloutMostRecent);
                this.Update("ProjectsProjectTypeCalloutMaxDays", projectsProjectTypeCalloutMaxDays);
                this.Update("ProjectsProjectTypeCalloutMostRecentDateType", projectsProjectTypeCalloutMostRecentDateType);

                bool projectsProjectTypeOMT = Functions.FormDataBool("ProjectsProjectTypeOMT"); ;
                int projectsProjectTypeOMTMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeOMTMostRecent");
                int projectsProjectTypeOMTMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeOMTMaxDays");
                int projectsProjectTypeOMTMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeOMTMostRecentDateType");
                this.Update("ProjectsProjectTypeOMT", projectsProjectTypeOMT);
                this.Update("ProjectsProjectTypeOMTMostRecent", projectsProjectTypeOMTMostRecent);
                this.Update("ProjectsProjectTypeOMTMaxDays", projectsProjectTypeOMTMaxDays);
                this.Update("ProjectsProjectTypeOMTMostRecentDateType", projectsProjectTypeOMTMostRecentDateType);

                bool projectsProjectTypeConsolidatedCallout = Functions.FormDataBool("ProjectsProjectTypeConsolidatedCallout"); ;
                int projectsProjectTypeConsolidatedCalloutMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedCalloutMostRecent");
                int projectsProjectTypeConsolidatedCalloutMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedCalloutMaxDays");
                int projectsProjectTypeConsolidatedCalloutMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedCalloutMostRecentDateType");
                this.Update("ProjectsProjectTypeConsolidatedCallout", projectsProjectTypeConsolidatedCallout);
                this.Update("ProjectsProjectTypeConsolidatedCalloutMostRecent", projectsProjectTypeConsolidatedCalloutMostRecent);
                this.Update("ProjectsProjectTypeConsolidatedCalloutMaxDays", projectsProjectTypeConsolidatedCalloutMaxDays);
                this.Update("ProjectsProjectTypeConsolidatedCalloutMostRecentDateType", projectsProjectTypeConsolidatedCalloutMostRecentDateType);

                bool projectsProjectTypConsolidatedeOMT = Functions.FormDataBool("ProjectsProjectTypeConsolidatedOMT"); ;
                int projectsProjectTypeConsolidatedOMTMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedOMTMostRecent");
                int projectsProjectTypeConsolidatedOMTMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedOMTMaxDays");
                int projectsProjectTypeConsolidatedOMTMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeConsolidatedOMTMostRecentDateType");
                this.Update("ProjectsProjectTypeConsolidatedOMT", projectsProjectTypConsolidatedeOMT);
                this.Update("ProjectsProjectTypeConsolidatedOMTMostRecent", projectsProjectTypeConsolidatedOMTMostRecent);
                this.Update("ProjectsProjectTypeConsolidatedOMTMaxDays", projectsProjectTypeConsolidatedOMTMaxDays);
                this.Update("ProjectsProjectTypeConsolidatedOMTMostRecentDateType", projectsProjectTypeConsolidatedOMTMostRecentDateType);

                bool projectsProjectTypeCustomConsolidatedCallout = Functions.FormDataBool("ProjectsProjectTypeCustomConsolidatedCallout"); ;
                int projectsProjectTypeCustomConsolidatedCalloutMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedCalloutMostRecent");
                int projectsProjectTypeCustomConsolidatedCalloutMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedCalloutMaxDays");
                int projectsProjectTypeCustomConsolidatedCalloutMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedCalloutMostRecentDateType");
                this.Update("ProjectsProjectTypeCustomConsolidatedCallout", projectsProjectTypeCustomConsolidatedCallout);
                this.Update("ProjectsProjectTypeCustomConsolidatedCalloutMostRecent", projectsProjectTypeCustomConsolidatedCalloutMostRecent);
                this.Update("ProjectsProjectTypeCustomConsolidatedCalloutMaxDays", projectsProjectTypeCustomConsolidatedCalloutMaxDays);
                this.Update("ProjectsProjectTypeCustomConsolidatedCalloutMostRecentDateType", projectsProjectTypeCustomConsolidatedCalloutMostRecentDateType);

                bool projectsProjectTypeCustomConsolidatedOMT = Functions.FormDataBool("ProjectsProjectTypeCustomConsolidatedOMT"); ;
                int projectsProjectTypeCustomConsolidatedOMTMostRecent = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedOMTMostRecent");
                int projectsProjectTypeCustomConsolidatedOMTMaxDays = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedOMTMaxDays");
                int projectsProjectTypeCustomConsolidatedOMTMostRecentDateType = CMM.Functions.FormDataNumber("ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType");
                this.Update("ProjectsProjectTypeCustomConsolidatedOMT", projectsProjectTypeCustomConsolidatedOMT);
                this.Update("ProjectsProjectTypeCustomConsolidatedOMTMostRecent", projectsProjectTypeCustomConsolidatedOMTMostRecent);
                this.Update("ProjectsProjectTypeCustomConsolidatedOMTMaxDays", projectsProjectTypeCustomConsolidatedOMTMaxDays);
                this.Update("ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType", projectsProjectTypeCustomConsolidatedOMTMostRecentDateType);

            }
            
           
        }
       
       

        /*------------------------------------------------------------------------------*/
        public CMM.Project[] ProjectListUsingBreakoutScale(int breakoutScaleID, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReport.ProjectListUsingBreakoutScale";

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-project-list-by-breakout-scale");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@BreakoutScaleID", breakoutScaleID);
                dt = data.GetData(true, localFunction);
                projectList = new CMM.Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new CMM.Project();
                    projectList[counter].LoadRecord(row, localFunction);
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

            return projectList;
        }
        /*------------------------------------------------------------------------------*/
        public void AssignSongsToProjects()
        {
            //loop through each selected breakout and attached all the unique songs we can compute scres
            for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
            {
                CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[projectCounter];

                reportProject.SongList = new NPG.Song[this.UniqueSongList.Length];

                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    reportProject.SongList[songCounter] = this.UniqueSongList[songCounter].DeepCopy();
                }
            }
        }

        public void AssignSongsToGSelector()
        {
            //loop through each selected breakout and attached all the unique songs we can compute scres
            for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
            {
                CMM.ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                gSelectorOption.UniqueSongList = new NPG.Song[this.UniqueSongList.Length];

                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    gSelectorOption.UniqueSongList[songCounter] = this.UniqueSongList[songCounter].DeepCopy();
                }
            }
        }
        /*------------------------------------------------------------------------------*/
        public void ProjectsUpdateShowOrder()
        {
            this.LoadProjects();
            CMM.ResearchAnalystReport.Project.UpdateProjectShowOrder(this.ProjectList);
        }

        public static void ProjectsAutoPickProjects(int researchAnalystReportID)
        {
            ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);
            researchAnalystReport.ProjectsAutoPickProjects();

        }

        public CMM.Project[] ProjectAvailableListByStationPreRelease(int stationID)
        {
            string localFunction = "ResearchAnalystReport.ProjectAvailableListByStationPreRelease";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;
        
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-projects-prerelease");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@ProjectTypeID", Globals.OMT);
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                projectList = new CMM.Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new CMM.Project();
                    projectList[counter].LoadRecord(row, localFunction);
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
            

            //load the current proejcts
            this.LoadProjects();


            //don't show any projects that already exists
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];
                project.FilterRecord = true;

                for (int reportProjectCounter = 0; reportProjectCounter < this.ProjectList.Length; reportProjectCounter++)
                {
                    CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[reportProjectCounter];
                    if (project.ProjectID == reportProject.ProjectID)
                    {
                        project.FilterRecord = false;
                    }
                }
            }

            //get rid of the already existing ones
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);


            //return the list
            return projectList;
        }
        public CMM.Project[] ProjectAvailableListByStationNonReleased(int stationID)
        {
            string localFunction = "ResearchAnalystReport.ProjectAvailableListByStationNonReleased";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-projects-non-released");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@ProjectTypeID", Globals.OMT);
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                projectList = new CMM.Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new CMM.Project();
                    projectList[counter].LoadRecord(row, localFunction);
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


            //load the current proejcts
            this.LoadProjects();


            //don't show any projects that already exists
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];
                project.FilterRecord = true;

                for (int reportProjectCounter = 0; reportProjectCounter < this.ProjectList.Length; reportProjectCounter++)
                {
                    CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[reportProjectCounter];
                    if (project.ProjectID == reportProject.ProjectID)
                    {
                        project.FilterRecord = false;
                    }
                }
            }

            //get rid of the already existing ones
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);


            //return the list
            return projectList;
        }
        public CMM.Project[] ProjectAvailableListByStation(int projectTypeID, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReport.AvailableProjectList";
            string testDate = "";
            string todaysDate = CMM.Functions.Today();
            string storedProcedure = "";

            switch (this.ProjectsByTypeDate)
            {
                case 1: //All Available REports
                    storedProcedure = "research-analyst-report-available-projectsV2";
                    testDate = "1/1/2000";
                    break;
                case 2: //Since Last OMT
                    if (projectTypeID == Globals.OMT)
                    {
                        storedProcedure = "research-analyst-report-available-projects-most-recent";
                    }
                    else
                    {
                        storedProcedure = "research-analyst-report-available-projects-most-recent-since-omt";
                    }
                    break;
                case 3: //All OMT and Callout In Last Year
                    storedProcedure = "research-analyst-report-available-projectsV2";
                    testDate = Functions.DateAdd(todaysDate, "year", -1);
                    break;
                case 4: // Most Recnet
                    storedProcedure = "research-analyst-report-available-projectsV2";
                    testDate = "1/1/2000";
                    break;
                case 5: //Cuostom
                    storedProcedure = "research-analyst-report-available-projectsV2";
                    testDate = this.ProjectsByTypeDateCustom;
                    if (string.IsNullOrEmpty(testDate))
                    {
                        testDate = Functions.cmm_firstDayOfMonth(Functions.Today());
                    }
                    break;
            }
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", storedProcedure);
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@TestDate", CMM.Functions.cmm_date(testDate));
                dt = data.GetData(true, localFunction);
                projectList = new CMM.Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new CMM.Project();
                    projectList[counter].LoadRecord(row, localFunction);
             //       projectList[counter].SalesOrderInformation.LoadRecord(row, localFunction);
              //      projectList[counter].SalesOrderInformation.StationInformation.LoadRecord(row);
                    counter++;
                }

                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    CMM.Project project = projectList[projectCounter];

                    if (project.SalesOrderInformation.SalesOrderID == 0)
                    {
                        int salesOrderID = project.SalesOrderID;

                        project.SalesOrderInformation = new SalesOrder(salesOrderID);
                        project.SalesOrderInformation.StationInformation = new CMM.Station(project.SalesOrderInformation.StationID);

                        for (int projectCounter2 = (projectCounter+1); projectCounter2 < projectList.Length; projectCounter2++)
                        {
                            CMM.Project project2 = projectList[projectCounter2];
                            if (project2.SalesOrderID == salesOrderID)
                            {
                                if (project2.SalesOrderInformation.SalesOrderID == 0)
                                {
                                    project2.SalesOrderInformation = project.SalesOrderInformation;
                                }
                            }

                        }
                    }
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


            //based on Most Recent Settings
            if (this.ProjectsByTypeDate == 4)
            {
                //turn all filters off
                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    CMM.Project project = projectList[projectCounter];
                    project.FilterRecord = false;
                }

                if (this.StationList == null)
                {
                    this.LoadStations();
                }

                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                    int numReports = 0;

                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        CMM.Project project = projectList[projectCounter];

                        //kif we are at a new station, reset
                        if (project.SalesOrderInformation.StationID == reportStation.StationID)
                        {
                            switch (this.ProjectsByTypeMostRecentType)
                            {
                                case 1: //Reports
                                    if (numReports < this.ProjectsByTypeNumber)
                                    {
                                        project.FilterRecord = true;
                                        numReports++;
                                    }
                                    break;
                                case 2: //weeks
                                    int weekDiff = Functions.cmm_dateDiff(todaysDate, project.TestDate, "w");
                                    if (weekDiff <= this.ProjectsByTypeNumber)
                                    {
                                        project.FilterRecord = true;
                                    }
                                    break;
                                case 3: //months
                                    string checkMonthDate = Functions.DateAdd(todaysDate, "month", -this.ProjectsByTypeNumber);
                                    int monthDiff = Functions.cmm_dateDiff(project.TestDate, checkMonthDate, "d");
                                    if (monthDiff >= 0)
                                    {
                                        project.FilterRecord = true;
                                    }
                                    break;
                                case 4: //years
                                    string checkYearDate = Functions.DateAdd(todaysDate, "year", -this.ProjectsByTypeNumber);
                                    int yearDiff = Functions.cmm_dateDiff(project.TestDate, checkYearDate, "d");
                                    if (yearDiff >= 0)
                                    {
                                        project.FilterRecord = true;
                                    }
                                    break;
                            }
                        }
                    }
                }


                projectList = Array.FindAll(projectList, x => x.FilterRecord == true);


            }

            //load the current proejcts
            this.LoadProjects();


            //don't show any projects that already exists
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];
                project.FilterRecord = true;

                for (int reportProjectCounter = 0; reportProjectCounter < this.ProjectList.Length; reportProjectCounter++)
                {
                    CMM.ResearchAnalystReport.Project reportProject = this.ProjectList[reportProjectCounter];
                    if (project.ProjectID == reportProject.ProjectID)
                    {
                        project.FilterRecord = false;
                    }
                }
            }

            //get rid of the already existing ones
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);


            //return the list
            return projectList;
        }

        public CMM.Project[] ProjectAvailableListAutoGenerate(int projectTypeID, int mostRecentDateType, int mostRecentNumber, int mostRecentMaxDays, int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReport.AvailableProjectList";
            string todaysDate = Functions.Today();
            int numReports = 0;

            //get the full list
            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-projects");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@StationID", stationID);
                data.AddParam("@TestDate", CMM.Functions.cmm_date("1/1/2000"));
                dt = data.GetData(true, localFunction);
                projectList = new CMM.Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new CMM.Project();
                    projectList[counter].LoadRecord(row, localFunction);
                    projectList[counter].SalesOrderInformation.LoadRecord(row, localFunction);
                    projectList[counter].SalesOrderInformation.StationInformation.LoadRecord(row);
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

            //turn all filters off
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];
                project.FilterRecord = false;
            }


            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];

                switch (mostRecentDateType)
                {
                    case 1: //Reports
                        if (numReports < mostRecentNumber)
                        {
                            project.FilterRecord = true;
                            numReports++;
                        }
                        else
                        {
                            break; //don't counting
                        }
                        break;
                    case 2: //weeks
                        string weekAdjustedDate = Functions.DateAdd(todaysDate, "week", -mostRecentNumber);
                        int weekDateDiff = Functions.cmm_dateDiff(project.TestDate, weekAdjustedDate, "day");
                        if (weekDateDiff >= 0)
                        {
                            project.FilterRecord = true;
                        }                        
                        break;
                    case 3: //months
                        string monthAdjustedDate = Functions.DateAdd(todaysDate, "month", -mostRecentNumber);
                        int monthDateDiff = Functions.cmm_dateDiff(project.TestDate, monthAdjustedDate, "day");
                        if (monthDateDiff >= 0)
                        {
                            project.FilterRecord = true;
                        }
                        break;
                    case 4: //years
                        string yearAdjustedDate = Functions.DateAdd(todaysDate, "year", -mostRecentNumber);
                        int yearDateDiff = Functions.cmm_dateDiff(project.TestDate, yearAdjustedDate, "day");
                        if (yearDateDiff >= 0)
                        {
                            project.FilterRecord = true;
                        }
                        break;
                }
            }

            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //only if we have a max days
            if (mostRecentMaxDays > 0)
            {
                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    CMM.Project project = projectList[projectCounter];
                    project.FilterRecord = false;

                    int dayDiff = Functions.cmm_dateDiff(todaysDate, project.TestDate, "d");
                    if (dayDiff <= mostRecentMaxDays)
                    {
                        project.FilterRecord = true;
                    }
                }
            }

            //filter out again
            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            //return the completed list
            return projectList;
        }
        public void ProjectsAutoPickProjects()
        {
            //remove all projects
            CMM.ResearchAnalystReport.Project.RemoveAll(this.ResearchAnalystReportID);

            if (this.StationList == null)
            {
                this.LoadStations();
            }

            for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
            {
                ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                //only for the stations that we want scores
                if (reportStation.ShowResearchScores)
                {
                    //if we want to do callout
                    if (this.ProjectsProjectTypeCallout)
                    {
                        //get teh callout project list and add to the report
                        #region
                        CMM.Project[] calloutProjectList = ProjectAvailableListAutoGenerate(Globals.CALLOUT, this.ProjectsProjectTypeCalloutMostRecentDateType, this.ProjectsProjectTypeCalloutMostRecent, this.ProjectsProjectTypeCalloutMaxDays, reportStation.StationID);
                        for (int projectCounter = 0; projectCounter < calloutProjectList.Length; projectCounter++)
                        {
                            CMM.Project project = calloutProjectList[projectCounter];
                            ResearchAnalystReport.ProjectAdd(this.ResearchAnalystReportID, project.ProjectID);
                        }
                        #endregion
                    }

                    if (this.ProjectsProjectTypeOMT)
                    {

                        //get list of omt projects to add to the report
                        #region
                        CMM.Project[] projectLIst = ProjectAvailableListAutoGenerate(Globals.OMT, this.ProjectsProjectTypeOMTMostRecentDateType, this.ProjectsProjectTypeOMTMostRecent, this.ProjectsProjectTypeOMTMaxDays, reportStation.StationID);
                        for (int projectCounter = 0; projectCounter < projectLIst.Length; projectCounter++)
                        {
                            CMM.Project project = projectLIst[projectCounter];
                            ResearchAnalystReport.ProjectAdd(this.ResearchAnalystReportID, project.ProjectID);
                        }
                        #endregion

                    }

                    if (this.ProjectsProjectTypeConsolidatedCallout)
                    {

                        //get list of omt projects to add to the report
                        #region
                        CMM.Project[] projectList = ProjectAvailableListAutoGenerate(Globals.CONSOLIDATED_CALLOUT, this.ProjectsProjectTypeConsolidatedCalloutMostRecentDateType, this.ProjectsProjectTypeConsolidatedCalloutMostRecent, this.ProjectsProjectTypeConsolidatedCalloutMaxDays, reportStation.StationID);
                        for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                        {
                            CMM.Project project = projectList[projectCounter];
                            ResearchAnalystReport.ProjectAdd(this.ResearchAnalystReportID, project.ProjectID);
                        }
                        #endregion

                    }

                    if (this.ProjectsProjectTypeConsolidatedOMT)
                    {
                        //get list of omt projects to add to the report
                        #region
                        CMM.Project[] projectList = ProjectAvailableListAutoGenerate(Globals.CONSOLIDATED_OMT, this.ProjectsProjectTypeCustomConsolidatedOMTMostRecentDateType, this.ProjectsProjectTypeConsolidatedOMTMostRecent, this.ProjectsProjectTypeConsolidatedOMTMaxDays, reportStation.StationID);
                        for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                        {
                            CMM.Project project = projectList[projectCounter];
                            ResearchAnalystReport.ProjectAdd(this.ResearchAnalystReportID, project.ProjectID);
                        }
                        #endregion

                    }

                }
            }
            
        }
        public int MostRecentOMTProject()
        {
            int masterStationID = this.GetMasterStation();

            for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
            {
                CMM.ResearchAnalystReport.Project npgProject = this.ProjectList[projectCounter];
                
                if (npgProject.ProjectInfo.salesOrder == null)
                {
                    npgProject.ProjectInfo.LoadSalesOrder();
                }
                if (npgProject.ProjectInfo.salesOrder.StationID == masterStationID )
                {
                    if (npgProject.ProjectInfo.salesOrder.ProjectTypeID == Globals.OMT)
                    {
                        return npgProject.ProjectID;

                    }

                }
            }

            return 0;
        }
        public int MostRecentCalloutProject()
        {
            int masterStationID = this.GetMasterStation();

            for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
            {
                CMM.ResearchAnalystReport.Project npgProject = this.ProjectList[projectCounter];

                if (npgProject.ProjectInfo.salesOrder.StationID == masterStationID)
                {
                    if (npgProject.ProjectInfo.salesOrder.ProjectTypeID == Globals.CALLOUT)
                    {
                        return npgProject.ProjectID;

                    }

                }
            }

            return 0;
        }
        #endregion
        /************************************************************************************************/
        
        /************************************************************************************************/
        /* CRG Settings */
        /************************************************************************************************/
        #region   
        public static void UpdateCRGSettings(int researchAnalystReportID)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);
            report.UpdateCRGSettings();
        }
        public void UpdateCRGSettings()
        {
            this.ShowGRC = CMM.Functions.FormDataBool("ShowGRC");
            this.ShowTempo = CMM.Functions.FormDataBool("ShowTempo");
            this.ShowGenre = CMM.Functions.FormDataBool("ShowGenre");
            this.ShowGenreBroad = CMM.Functions.FormDataBool("ShowGenreBroad");
            this.MediabaseFormatIDGRC = CMM.Functions.FormDataNumber("MediabaseFormatIDGRC");
            this.ShowPeakChartWeek = CMM.Functions.FormDataBool("ShowPeakChartWeek");
            this.ShowPeakChartPosition = CMM.Functions.FormDataBool("ShowPeakChartPosition");


            this.Update("ShowGRC", this.ShowGRC);
            this.Update("MediabaseFormatIDGRC", this.MediabaseFormatIDGRC);
            this.Update("ShowGenre", this.ShowGenre);
            this.Update("ShowGenreBroad", this.ShowGenreBroad);
            this.Update("ShowTempo", this.ShowTempo);

            this.Update("ShowPeakChartWeek", this.ShowPeakChartWeek);
            this.Update("ShowPeakChartPosition", this.ShowPeakChartPosition);


        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /* Font Settings */
        /************************************************************************************************/
        #region   
        public static void UpdateFontSettings(int researchAnalystReportID, int fontStyleID)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);
            report.Update("FontStyleID", fontStyleID);
        }
        #endregion

        /************************************************************************************************/
        /* Additional Field  Settings */
        /************************************************************************************************/
        #region   
        public static void UupdateAdditionalFieldSettings(int researchAnalystReportID)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);

            report.ShowArtistFirstNameLastName = Functions.FormDataBool("ShowArtistFirstNameLastName");
            report.Update("ShowArtistFirstNameLastName", report.ShowArtistFirstNameLastName);

            report.ShowFirstMonitoredDate = Functions.FormDataBool("ShowFirstMonitoredDate");
            report.Update("ShowFirstMonitoredDate", report.ShowFirstMonitoredDate);

        //   report.ShowSpinsToDate = Functions.FormDataBool("ShowSpinsToDate");
          //  report.Update("ShowSpinsToDate", report.ShowSpinsToDate);

            report.ShowSpinsLastUpdatedDate = Functions.FormDataBool("ShowSpinsLastUpdatedDate");
            report.Update("ShowSpinsLastUpdatedDate", report.ShowSpinsLastUpdatedDate);

            report.ShowRecordLabelGroup = Functions.FormDataBool("ShowRecordLabelGroup");
            report.Update("ShowRecordLabelGroup", report.ShowRecordLabelGroup);

            report.ShowRecordLabel = Functions.FormDataBool("ShowRecordLabel");
            report.Update("ShowRecordLabel", report.ShowRecordLabel);

            report.ColorYear = Functions.FormDataBool("ColorYear");
            report.Update("ColorYear", report.ColorYear);

            report.ColorSpins = Functions.FormDataBool("ColorSpins");
            report.Update("ColorSpins", report.ColorSpins);

            report.ColorCRG = Functions.FormDataBool("ColorCRG");
            report.Update("ColorCRG", report.ColorCRG);

            report.ColorArtistTitleCurrent = Functions.FormDataBool("ColorArtistTitleCurrent");
            report.Update("ColorArtistTitleCurrent", report.ColorArtistTitleCurrent);

            report.ColorArtistTitleRecurrent = Functions.FormDataBool("ColorArtistTitleRecurrent");
            report.Update("ColorArtistTitleRecurrent", report.ColorArtistTitleRecurrent);

            report.ColorArtistTitleGold = Functions.FormDataBool("ColorArtistTitleGold");
            report.Update("ColorArtistTitleGold", report.ColorArtistTitleGold);


            report.ColorGSelector = Functions.FormDataBool("ColorGSelector");
            report.Update("ColorGSelector", report.ColorGSelector);


            report.ColorSongScores = Functions.FormDataBool("ColorSongScores");
            report.Update("ColorSongScores", report.ColorSongScores);

            report.ColorTAA = Functions.FormDataBool("ColorTAA");
            report.Update("ColorTAA", report.ColorTAA);


            report.ZoomPercentage = Functions.FormDataNumber("ZoomPercentage");
            report.Update("ZoomPercentage", report.ZoomPercentage);

        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        /* Extra Functions for Process */
        /************************************************************************************************/

        public int GetMasterStation()
        {
            int masterStationID = 0;

            if (this.StationList == null)
            {
                this.LoadStations();
            }
            if (this.StationList.Length > 0)
            {
                masterStationID = this.StationList[0].StationID;

            }

            return masterStationID;
        }
        public void SetSongYearColor()
        {
            if (!this.ColorYear)
            {
                return;
            }

           int stationID = this.GetMasterStation();
           NPG.SetQuintileByYear(this.UniqueSongList, stationID);

        }
        public void RemoveHourlyPartsSchedulerLog()
        {
            try
            {
                //loop through each station
                for (int airplayCounter = 0; airplayCounter < this.AirplayLogs.Length; airplayCounter++)
                {
                    ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayCounter];

                    for (int stationCounter = 0; stationCounter < reportAirplayLog.StationList.Length; stationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayLogStation = reportAirplayLog.StationList[stationCounter];

                        //if it's not NULL, then let's process
                        if (airplayLogStation.ScheduleLog != null)
                        {
                            //loop through all the spins for this station
                            for (int spinCounter = 0; spinCounter < airplayLogStation.ScheduleLog.Length; spinCounter++)
                            {
                                CMM.GSelectorScheduleLog scheduleLog = airplayLogStation.ScheduleLog[spinCounter];
                                scheduleLog.ValidRecord = false; //initialize

                                DateTime dateTime = CMM.Functions.cmm_dateTimeNotNullable(scheduleLog.ScheduledTime);

                                switch (dateTime.Hour)
                                {
                                    case 0: // 12-1259
                                        if (ShowAirplayHour00)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 1: // 12-1259
                                        if (ShowAirplayHour01)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 2: // 12-1259
                                        if (ShowAirplayHour02)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 3: // 12-1259
                                        if (ShowAirplayHour03)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 4: // 12-1259
                                        if (ShowAirplayHour04)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 5: // 12-1259
                                        if (ShowAirplayHour05)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 6: // 12-1259
                                        if (ShowAirplayHour06)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 7: // 12-1259
                                        if (ShowAirplayHour07)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 8: // 12-1259
                                        if (ShowAirplayHour08)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 9: // 12-1259
                                        if (ShowAirplayHour09)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 10: // 12-1259
                                        if (ShowAirplayHour10)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 11: // 12-1259
                                        if (ShowAirplayHour11)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 12: // 12-1259
                                        if (ShowAirplayHour12)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 13: // 12-1259
                                        if (ShowAirplayHour13)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 14: // 12-1259
                                        if (ShowAirplayHour14)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 15: // 12-1259
                                        if (ShowAirplayHour15)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 16: // 12-1259
                                        if (ShowAirplayHour16)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 17: // 12-1259
                                        if (ShowAirplayHour17)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 18: // 12-1259
                                        if (ShowAirplayHour18)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 19: // 12-1259
                                        if (ShowAirplayHour19)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 20: // 12-1259
                                        if (ShowAirplayHour20)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 21: // 12-1259
                                        if (ShowAirplayHour21)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 22: // 12-1259
                                        if (ShowAirplayHour22)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;
                                    case 23: // 12-1259
                                        if (ShowAirplayHour23)
                                        {
                                            scheduleLog.ValidRecord = true;
                                        }
                                        break;

                                }

                            }

                            airplayLogStation.ScheduleLog = Array.FindAll(airplayLogStation.ScheduleLog, x => x.ValidRecord == true);
                        }

                       
                    }
                }
            }
            catch 
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem removing the hourly logs";
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        /* GSelector Functionality */
        /************************************************************************************************/
        #region  
        public void SetGSelectorSchedulerLog()
        {            
            for (int counter = 0; counter < this.AirplayLogs.Length; counter++)
            {
                ResearchAnalystReport.AirplayLog airplayLog = this.AirplayLogs[counter];

                for (int stationCounter = 0; stationCounter < airplayLog.StationList.Length; stationCounter++)
                {
                    AirplayLogStation airplayLogStation = airplayLog.StationList[stationCounter];

                    for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
                    {
                        ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                        if (gSelectorOption.UserForStationID == airplayLogStation.StationID)
                        {
                            if (airplayLogStation.ScheduleLog == null)
                            {
                                string logDate = airplayLogStation.AirplayLogDate;
                                airplayLogStation.ScheduleLog = CMM.GSelectorScheduleLog.GetDataByGSelectorServer(gSelectorOption.GSelectorServerDatabaseID, logDate, false);
                                
                                
                                //3.16.23
                                airplayLogStation.ScheduleLog = CMM.GSelectorScheduleLog.TagByAlternateMediabaseSongID(airplayLogStation.ScheduleLog);

                                airplayLogStation.ScheduleLog = GSelectorScheduleLog.MergeMasterMediabaseSongs(airplayLogStation.ScheduleLog);

                                //tag the actual order
                                int actualOrder = 0;
                                for (int dailyLogCounter = 0; dailyLogCounter < airplayLogStation.DailyLog.Length; dailyLogCounter++)
                                {
                                    CMM.MediabaseAirPlayLogs airPlayLog = airplayLogStation.DailyLog[dailyLogCounter];
                                    actualOrder++;
                                    airPlayLog.ActualSongOrder = actualOrder;
                                }

                                //now tag the scheduled order
                                for (int dailyLogCounter = 0; dailyLogCounter < airplayLogStation.DailyLog.Length; dailyLogCounter++)
                                {
                                    CMM.MediabaseAirPlayLogs airPlayLog = airplayLogStation.DailyLog[dailyLogCounter];

                                    int scheduledOrder = 0;
                                    for (int scheduleCounter = 0; scheduleCounter < airplayLogStation.ScheduleLog.Length; scheduleCounter++)
                                    {
                                        scheduledOrder++;
                                        CMM.GSelectorScheduleLog scheduleEvent = airplayLogStation.ScheduleLog[scheduleCounter];

                                        if (airPlayLog.MediabaseSongID == scheduleEvent.MediabaseSongID)
                                        {
                                            string airplayTime = Functions.cmm_time(airPlayLog.MonitorDateTime);
                                            string scheduleTime = Functions.cmm_time(scheduleEvent.ScheduledTime);

                                            int minDiff = Functions.cmm_timeDiff(airplayTime, scheduleTime, "m");
                                            if (minDiff < 0)
                                            {
                                                minDiff = (minDiff * -1); //get positive
                                            }

                                            if (minDiff < 30)
                                            {
                                                airPlayLog.ScheduledSongOrder = scheduledOrder;
                                                airPlayLog.SongFound = true;
                                                scheduleEvent.SongFound = true;
                                                break;
                                            }
                                        }
                                    }
                                }

                            }

                        }
                    }
                    


                }
            }


            this.RemoveHourlyPartsSchedulerLog();

            
        }
        public static CMM.DropDownData[] GetPrimaryGSelectorDatabaseList(int researchAnalystReportID)
        {
            CMM.ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);


            //return the list
            return researchAnalystReport.GetPrimaryGSelectorDatabaseList();
        }
        public CMM.DropDownData[] GetPrimaryGSelectorDatabaseList()
        {
            //get station list
            this.LoadStations();

            //get list of GSelector Primary
            CMM.CMMGSelectorServerStation[] primaryDatabaseList = CMM.CMMGSelectorServerStation.ListOfPrimaryDatabases();

            //loop through the primary and see if any match the station list and keep them
            for (int databaseCounter = 0; databaseCounter < primaryDatabaseList.Length; databaseCounter++)
            {
                CMM.CMMGSelectorServerStation primaryDatabase = primaryDatabaseList[databaseCounter];
                primaryDatabase.ValidRecord = false;

                //search the satation list and if there is a match then market hte primary database
                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                    if (reportStation.StationInformation.GSelectorServerDatabaseID == primaryDatabase.GSelectorServerDatabaseID)
                    {
                        primaryDatabase.ValidRecord = true;
                        break;
                    }
                }
            }

            //after figuring out which ones are primary, filter out
            primaryDatabaseList = Array.FindAll(primaryDatabaseList, x => x.ValidRecord == true);

            CMM.DropDownData[] gSelectorDropDownList = CMM.CMMGSelectorServerStation.DropDownList(primaryDatabaseList, "--- NONE -- ");


            return gSelectorDropDownList;
        }
        #endregion

        /************************************************************************************************/

        /************************************************************************************************/

        /************************************************************************************************/
        /* Genre Options */
        /************************************************************************************************/
        public static void GenreOptionAdd(int genreClusterReportID, string genreList)
        {
            string[] genreArray = Functions.Split(genreList);

            for (int counter = 0; counter < genreArray.Length; counter++)
            {
                int genreID = Functions.cmm_cint(genreArray[counter]);

                if (genreID > 0)
                {

                    ResearchAnalystReport.Genre genreOption = new ResearchAnalystReport.Genre();
                    genreOption.GenreID = genreID;
                    genreOption.ResearchAnalystReportID = genreClusterReportID;
                    genreOption.Add();
                }
            }
        }
        public static void GenreOptionRemove(string genreClusterReportGenreOptionList)
        {
            string[] genreClusterReportGenreOptionArray = Functions.Split(genreClusterReportGenreOptionList);

            for (int counter = 0; counter < genreClusterReportGenreOptionArray.Length; counter++)
            {
                int genreClusterReportGenreOptionID = Functions.cmm_cint(genreClusterReportGenreOptionArray[counter]);

                if (genreClusterReportGenreOptionID > 0)
                {
                    ResearchAnalystReport.Genre.Remove(genreClusterReportGenreOptionID);
                }
            }
        }
        /************************************************************************************************/


        /************************************************************************************************/
        public void RemoveSongsThatDontMeetMinimums1()
        {
            //DION??
            //intially mark all songs in the main unique list as true
            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.UniqueSongList[songCounter];
                npgSong.ValidRecord = true;
            }

            //now loop through all the spin options and find any songs that don't meet requirements
            this.RemoveSongsBasedOnMinimumSpins1();

            //now remove all the songs from breakouts
         //   this.RemoveSongsBasedOnBreakoutMinimums();


            //now that we have a final master list

            //remove them for all spin options
            this.RemoveSongsFromAllSpinOptions();

            //remove them from all thebreakouts
        //    this.RemoveSongsFromAllBreakouts();
        }
        public void RemoveSongFromMasterList(int mediabaseSongID)
        {
            //remove them from the master list
            #region
            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.UniqueSongList[songCounter];
                npgSong.ValidRecord = true;

                //if we found the song, remove it from the master list
                if (npgSong.MediabaseSongID == mediabaseSongID)
                {
                    npgSong.ValidRecord = false;
                    break;
                }
            }

            //now filter out any bad records
            this.UniqueSongList = Array.FindAll(this.UniqueSongList, x => x.ValidRecord == true);
            #endregion


            //now remove them from all breakouts and proejcts
        }
        public void RemoveSongsBasedOnMinimumSpins1()
        {
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                NPG.Song[] spinOptionSongList = spinOption.SongList;

                //if we have a minium spins option
                if (spinOption.MinSpinsRequired > 0)
                {
                    switch (spinOption.ColumnType)
                    {
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                            #region                           
                            for (int songCounter = 0; songCounter < spinOptionSongList.Length; songCounter++)
                            {
                                NPG.Song npgSong = spinOptionSongList[songCounter];
                                npgSong.ValidRecord = true;

                                if (npgSong.SpinAverageStationsAllSpinCount < spinOption.MinSpinsRequired)
                                {
                                    RemoveSongFromMasterList(npgSong.MediabaseSongID);
                                }
                            }

                            #endregion
                            break;
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                            #region                           
                            for (int songCounter = 0; songCounter < spinOptionSongList.Length; songCounter++)
                            {
                                NPG.Song npgSong = spinOptionSongList[songCounter];
                                npgSong.ValidRecord = true;

                                if (npgSong.SpinAverageStationsSpunSpinCount < spinOption.MinSpinsRequired)
                                {
                                    RemoveSongFromMasterList(npgSong.MediabaseSongID);
                                }
                            }

                            #endregion
                            break;                      
                    }                    
                }
            }

            for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
            {

                //dion??
                ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[spinOptionCounter];
                Song.SpinsToDate[] spinToDateList = finalSpinOption.SongSpinCountList;

                //if we have a minium spins option
                if (finalSpinOption.MinSpinsRequired > 0)
                {
                    switch (finalSpinOption.ColumnType)
                    {
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                            #region                           
                            for (int spinToDateCounter = 0; spinToDateCounter < spinToDateList.Length; spinToDateCounter++)
                            {
                                Song.SpinsToDate record = spinToDateList[spinToDateCounter];
                                if (record.ComputedSpinCount < finalSpinOption.MinSpinsRequired)
                                {
                                    RemoveSongFromMasterList(record.MediabaseSongID);
                                }
                            }

                            #endregion
                            break;                       
                    }
                }
            }
        }
        public void RemoveSongsFromAllSpinOptions()
        {
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                NPG.Song[] spinOptionSongList = spinOption.SongList;

                for (int songCounter = 0; songCounter < spinOptionSongList.Length; songCounter++)
                {
                    NPG.Song npgSong= spinOptionSongList[songCounter];
                    npgSong.ValidRecord = this.SongExistsInUniqueList(npgSong.MediabaseSongID);
                }

                spinOption.SongList = Array.FindAll(spinOption.SongList, x => x.ValidRecord == true);

            }

            for (int finalSpinOptionCounter = 0; finalSpinOptionCounter < this.FinalSpinOptionList.Length; finalSpinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[finalSpinOptionCounter];
                Song.SpinsToDate[] spinToDateList = finalSpinOption.SongSpinCountList;

                for (int spinCounter = 0; spinCounter < spinToDateList.Length; spinCounter++)
                {
                    Song.SpinsToDate record = spinToDateList[spinCounter];
                    record.ValidRecord = this.SongExistsInUniqueList(record.MediabaseSongID);
                }
                finalSpinOption.SongSpinCountList = Array.FindAll(finalSpinOption.SongSpinCountList, x => x.ValidRecord == true);

            }
        }
        public void RemoveSongsBasedOnBreakoutMinimums()
        {
            //this will look at all the breakouts/scores/tests adn remove songs
            //loop through each selected breakout and attached all the project data
            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
            {
                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];

                switch (reportBreakout.ColumnType)
                {
                    case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                        #region
                        if (reportBreakout.MinTestsRequired > 0)
                        {
                            NPG.Song[] songList = reportBreakout.SongList;

                            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                            {
                                NPG.Song npgSong = songList[songCounter];
                                if (npgSong.TotalProjectsTested < reportBreakout.MinTestsRequired)
                                {
                                    this.RemoveSongFromMasterList(npgSong.MediabaseSongID);
                                }
                            }


                        }

                        if (reportBreakout.AverageMinimumStationsRequired > 0)
                        {
                            NPG.Song[] songList = reportBreakout.SongList;

                            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                            {
                                NPG.Song npgSong = songList[songCounter];
                                if (npgSong.AverageScoreStationCount < reportBreakout.AverageMinimumStationsRequired)
                                {
                                    this.RemoveSongFromMasterList(npgSong.MediabaseSongID);
                                }
                            }
                        }
                        #endregion
                        break;
                }
                

            }
        }
        public void RemoveSongsFromAllBreakouts()
        {
            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
            {
                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                NPG.Song[] songList = reportBreakout.SongList;

                for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];
                    npgSong.ValidRecord = this.SongExistsInUniqueList(npgSong.MediabaseSongID);
                }
                reportBreakout.SongList = Array.FindAll(songList, x => x.ValidRecord == true);
            }


        }
        public bool SongExistsInUniqueList(int mediabaseSongID)
        {
            //this will take in a MBSID and look at the master list and see if the song exists
            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.UniqueSongList[songCounter];
                if (npgSong.MediabaseSongID == mediabaseSongID)
                {
                    return true;
                }

            }

            //if son isn't found
            return false;
        }
        /************************************************************************************************/

        public bool ShowHourlyDayPart(int hourlyCounter)
        {
            bool showHourlyData = false;

            switch (hourlyCounter)
            {
                case 0:
                    if (this.ShowAirplayHour00)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 1:
                    if (this.ShowAirplayHour01)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 2:
                    if (this.ShowAirplayHour02)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 3:
                    if (this.ShowAirplayHour03)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 4:
                    if (this.ShowAirplayHour04)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 5:
                    if (this.ShowAirplayHour05)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 6:
                    if (this.ShowAirplayHour06)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 7:
                    if (this.ShowAirplayHour07)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 8:
                    if (this.ShowAirplayHour08)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 9:
                    if (this.ShowAirplayHour09)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 10:
                    if (this.ShowAirplayHour10)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 11:
                    if (this.ShowAirplayHour11)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 12:
                    if (this.ShowAirplayHour12)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 13:
                    if (this.ShowAirplayHour13)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 14:
                    if (this.ShowAirplayHour14)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 15:
                    if (this.ShowAirplayHour15)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 16:
                    if (this.ShowAirplayHour16)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 17:
                    if (this.ShowAirplayHour17)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 18:
                    if (this.ShowAirplayHour18)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 19:
                    if (this.ShowAirplayHour19)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 20:
                    if (this.ShowAirplayHour20)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 21:
                    if (this.ShowAirplayHour21)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 22:
                    if (this.ShowAirplayHour22)
                    {
                        showHourlyData = true;
                    }
                    break;
                case 23:
                    if (this.ShowAirplayHour23)
                    {
                        showHourlyData = true;
                    }
                    break;
            }

            return showHourlyData;
        }
   
        /************************************************************************************************/
        public void SetOverallMostRecentQuintileForSongExposureReport(int breakoutScaleID)
        {
            //let's find the breakouts
            ResearchAnalystReport.Breakout[] reportBreakoutList = Array.FindAll(this.BreakoutList, x => x.BreakoutScaleID == breakoutScaleID);

            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                NPG.Song npgSong = this.UniqueSongList[songCounter];
                bool songTagged = false;

                if (!songTagged)
                {
                    for (int breakoutCounter = 0; breakoutCounter < reportBreakoutList.Length; breakoutCounter++)
                    {
                        if (songTagged)
                        {
                            break;
                        }
                        CMM.ResearchAnalystReport.Breakout reportBreakout = reportBreakoutList[breakoutCounter];

                        //need to look at all the songs for the breakout
                        for (int breakoutSongCounter = 0; breakoutSongCounter < reportBreakout.SongList.Length; breakoutSongCounter++)
                        {
                            if (songTagged)
                            {
                                break;
                            }
                            NPG.Song breakoutSong = reportBreakout.SongList[breakoutSongCounter];

                            if (breakoutSong.MediabaseSongID == npgSong.MediabaseSongID)
                            {
                                for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                    NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(breakoutProject.SongList, breakoutSong.MediabaseSongID);
                                    if (breakoutProjectSong.SongScore > 0)
                                    {
                                        npgSong.MostRecentScore = breakoutProjectSong.SongScore;
                                        npgSong.MostRecentStyleName = breakoutProjectSong.SongScoreStyleName;

                                        //dion

                                        songTagged = true;
                                        break; //don't need to look any further
                                    }

                                }
                                break;

                            }


                        }
                    }
                    
                }
                           
            }
        }
        /************************************************************************************************/

            public void LoadGenreOptions()
        {
            try
            {
                this.GenreList = ResearchAnalystReport.Genre.List(this.ResearchAnalystReportID);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem loading Genre Options";
            }
        }

        /*-----------------------------------------------------------------------------------------------*/
        public void LoadGSelectorOptions()
        {
            try
            {
                this.GSelectorList = ResearchAnalystReport.GSelector.List(this.ResearchAnalystReportID);

                for (int counter = 0; counter < this.GSelectorList.Length; counter++)
                {
                    ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[counter];
                    gSelectorOption.ValidRecord = true;
                    if (gSelectorOption.GSelectorServerDatabaseID == 0)
                    {
                        ResearchAnalystReport.GSelectorRemove(gSelectorOption.ResearchAnalystReportGSelectorID);
                        gSelectorOption.ValidRecord = false;
                    }

                    if (gSelectorOption.ValidRecord)
                    {
                        gSelectorOption.GSelectorDatabase = new CMMGSelectorServerStation(gSelectorOption.GSelectorServerDatabaseID);
                        gSelectorOption.StationInformation = new CMM.Station(gSelectorOption.UserForStationID);
                    }
                }

                this.GSelectorList = Array.FindAll(this.GSelectorList, x => x.ValidRecord == true);

               
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem loading GSelector Options";
            }
        }

        /*-----------------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------------*/
        public void LoadSpinOptions()
        {
            try
            {
                this.SpinOptionList = ResearchAnalystReport.SpinOption.List(this.ResearchAnalystReportID);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem loading Spin Options";
            }
        }
        public void LoadSpinOptionsByStation(int stationID)
        {
            try
            {
                this.SpinOptionList = ResearchAnalystReport.SpinOption.ListByStation(this.ResearchAnalystReportID, stationID);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem loading Spin Options";
            }
        }
        public void ComputeSpinDates()
        {
            try
            {
                //figure out how ma y
                for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                    spinOption.ComputeSpinDates();                    
                };
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem computing spin dates";
            }
        
        }
        public void LoadStationSpinCounts(bool loadCounts = true)
        {
            try
            {
                //get the total number of options
                int numOptions = 0;

                //let's make sure the DayPart and the WeekDay settings are set
                for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                    spinOption.SetDayPartWeekDayValues();
                }

                //figure out how many unique spin options we will need
                for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];                    
                    switch (spinOption.SpinDateRangeOption)
                    {
                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                            numOptions++;                            
                            break;
                        default:
                            //if station = ALL, then add how many stations are in the list
                            if (spinOption.StationID == 0)
                            {
                                numOptions += this.StationList.Length;
                            }
                            else
                            {
                                numOptions++;
                            }
                            break;
                    }
                };

                //intialize the total number of Spin Options
                this.FinalSpinOptionList = new ResearchAnalystReport.SpinOption[numOptions];

                //now set up each spin option
                int optionCounter = 0;
                for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];
                    switch (spinOption.SpinDateRangeOption)
                    {
                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                            this.FinalSpinOptionList[optionCounter] = new SpinOption();
                            this.FinalSpinOptionList[optionCounter] = spinOption.DeepCopy();
                            this.FinalSpinOptionList[optionCounter].StationID = spinOption.StationID;
                            this.FinalSpinOptionList[optionCounter].StationInformation = new CMM.Station(spinOption.StationID);
                            optionCounter++;
                            break;
                        default:
                            if (spinOption.StationID > 0)
                            {
                                this.FinalSpinOptionList[optionCounter] = new SpinOption();
                                this.FinalSpinOptionList[optionCounter] = spinOption.DeepCopy();
                                this.FinalSpinOptionList[optionCounter].StationID = spinOption.StationID;
                                this.FinalSpinOptionList[optionCounter].StationInformation = new CMM.Station(spinOption.StationID);
                                optionCounter++;
                            }
                            else
                            {
                                //if it's all stations, we need to add one for each station
                                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                                {
                                    CMM.ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                                    this.FinalSpinOptionList[optionCounter] = new SpinOption();
                                    this.FinalSpinOptionList[optionCounter] = spinOption.DeepCopy();
                                    this.FinalSpinOptionList[optionCounter].StationID = reportStation.StationID;
                                    this.FinalSpinOptionList[optionCounter].StationInformation = reportStation.StationInformation;
                                    optionCounter++;
                                }
                            }
                            break;
                    }                  
                }

                //for each spin option, load the spin counts
                if (loadCounts)
                {
                    for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
                    {
                        CMM.ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[spinOptionCounter];
                        CMM.Station cmmStation = finalSpinOption.StationInformation;

                        switch (finalSpinOption.SpinDateRangeOption)
                        {
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                //load station information
                                finalSpinOption.SongSpinCountList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);
                                break;
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                //load station information

                                CMM.Song.SpinsToDate[] mainList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);

                                string nextDate = Functions.DateAdd(finalSpinOption.SpinEndDate, "d", 1);
                                string lastSpinsProcessDate = CMM.Functions.cmm_date(GlobalSettings.GetValue(4));
                                string lastDate = Functions.cmm_date(lastSpinsProcessDate);

                                CMM.Song.SpinsToDate[] remainingList = CMM.Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(cmmStation.MediabaseStationID, nextDate, lastDate);


                                for (int mainCounter = 0; mainCounter < mainList.Length; mainCounter++)
                                {
                                    CMM.Song.SpinsToDate mainSpinsToDate = mainList[mainCounter];

                                    for (int remainingCounter = 0; remainingCounter < remainingList.Length; remainingCounter++)
                                    {
                                        CMM.Song.SpinsToDate remainingSpinsToDate = remainingList[remainingCounter];

                                        if (remainingSpinsToDate.MediabaseSongID == mainSpinsToDate.MediabaseSongID)
                                        {
                                            mainSpinsToDate.SpinsDP1 = mainSpinsToDate.SpinsDP1 - remainingSpinsToDate.SpinsDP1;
                                            mainSpinsToDate.SpinsDP2 = mainSpinsToDate.SpinsDP2 - remainingSpinsToDate.SpinsDP2;
                                            mainSpinsToDate.SpinsDP3 = mainSpinsToDate.SpinsDP3 - remainingSpinsToDate.SpinsDP3;
                                            mainSpinsToDate.SpinsDP4 = mainSpinsToDate.SpinsDP4 - remainingSpinsToDate.SpinsDP4;
                                            mainSpinsToDate.SpinsDP5 = mainSpinsToDate.SpinsDP5 - remainingSpinsToDate.SpinsDP5;
                                            break;
                                        }

                                    }
                                }
                                finalSpinOption.SongSpinCountList = mainList;
                                break;

                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                //load market spin information
                                //8.13.23 - make sure market spins are updated
                                CMM.Mediabase.MediabaseStation mediabaseStation = new CMM.Mediabase.MediabaseStation(cmmStation.MediabaseStationID);
                                CMM.SongSpinProcessing.MarketSpinsToDateProcess.ProcessStation(mediabaseStation);

                                finalSpinOption.SongSpinCountList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);
                                break;
                            default:
                                //load station information
                                finalSpinOption.SongSpinCountList = CMM.Song.SpinsToDate.GetSpinCountsByDateRangeMediabase(cmmStation.MediabaseStationID, finalSpinOption);
                                break;
                        }

                        //djr 6.18.23
                        finalSpinOption.SongSpinCountList = CMM.Song.SpinsToDate.MatchBackVersions(finalSpinOption.SongSpinCountList);

                        //now let's compute the computed spins
                        for (int songCounter = 0; songCounter < finalSpinOption.SongSpinCountList.Length; songCounter++)
                        {
                            CMM.Song.SpinsToDate spinCount = finalSpinOption.SongSpinCountList[songCounter];

                            switch (finalSpinOption.SpinDateRangeOption)
                            {
                                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                    switch (finalSpinOption.SpinDayPartOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                                            spinCount.ComputedSpinCount = spinCount.MarketSpinsToDate;
                                            break;
                                        default:
                                            spinCount.ComputedSpinCount = -1;
                                            break;
                                    }
                                    break;
                                default:
                                    switch (finalSpinOption.SpinDayPartOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                                            spinCount.ComputedSpinCount = Mediabase.ComputeSpinsAll(spinCount.SpinsDP1, spinCount.SpinsDP2, spinCount.SpinsDP3, spinCount.SpinsDP4, spinCount.SpinsDP5);
                                            break;
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                                            spinCount.ComputedSpinCount = Mediabase.ComputeSpins6aMid(spinCount.SpinsDP1, spinCount.SpinsDP2, spinCount.SpinsDP3, spinCount.SpinsDP4, spinCount.SpinsDP5);
                                            break;
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                                            spinCount.ComputedSpinCount = Mediabase.ComputeSpins6a7p(spinCount.SpinsDP1, spinCount.SpinsDP2, spinCount.SpinsDP3, spinCount.SpinsDP4, spinCount.SpinsDP5);
                                            break;
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                                            spinCount.ComputedSpinCount = Mediabase.ComputeSpinsCustom(finalSpinOption.DP1, spinCount.SpinsDP1, finalSpinOption.DP2, spinCount.SpinsDP2, finalSpinOption.DP3, spinCount.SpinsDP3, finalSpinOption.DP4, spinCount.SpinsDP4, finalSpinOption.DP5, spinCount.SpinsDP5);
                                            break;
                                        case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                                            spinCount.ComputedSpinCount = Mediabase.ComputeSpinsCustom(finalSpinOption.DP1, spinCount.SpinsDP1, finalSpinOption.DP2, spinCount.SpinsDP2, finalSpinOption.DP3, spinCount.SpinsDP3, finalSpinOption.DP4, spinCount.SpinsDP4, finalSpinOption.DP5, spinCount.SpinsDP5);
                                            break;
                                    }
                                    break;
                            }
                        }

                        //now based on the MinRequire3d Spins, filter out the songs we want
                        finalSpinOption.SongSpinCountList = Array.FindAll(finalSpinOption.SongSpinCountList, x => x.ComputedSpinCount >= finalSpinOption.MinSpinsRequired);

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Problem loading station spin counts";
            }

        }
        public void LoadSpinsToDateFieldOptions()
        {
            this.SpinsToDateList = new Song.SpinsToDate[0];

            //if we want to show any of these fields
            if ((this.ShowFirstMonitoredDate) || (this.ShowSpinsLastUpdatedDate))
            {
                //then we need to get the spins to date of the main station
                CMM.Station cmmStation = new CMM.Station();


                ///if we have at least one station, then the first one is the main one
                if (this.StationList.Length > 0)
                {
                    cmmStation = this.StationList[0].StationInformation;
                }

                if (cmmStation.StationID > 0)
                {
                    this.SpinsToDateList = CMM.Song.SpinsToDate.GetSpinsToDateByStation(cmmStation.MediabaseStationID);

                    for (int spinCounter = 0; spinCounter < this.SpinsToDateList.Length; spinCounter++)
                    {
                        CMM.Song.SpinsToDate spinsToDate = this.SpinsToDateList[spinCounter];
                        spinsToDate.ComputedSpinCount = CMM.Mediabase.ComputeSpinsAll(spinsToDate.SpinsDP1, spinsToDate.SpinsDP2, spinsToDate.SpinsDP3, spinsToDate.SpinsDP4, spinsToDate.SpinsDP5);
                    }
                }               
            }
        }
        //****************************************************************************************************************
        public void ComputeStationCountsAndAverages()
        {

            //so for each spinoption, copy over song list, so we can have an average for that spin option
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                spinOption.SongList = new NPG.Song[this.UniqueSongList.Length];
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    spinOption.SongList[songCounter] = this.UniqueSongList[songCounter].DeepCopy();
                }   
            }

            //now loop through each spin option
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];                

                //for each song in that spin option
                for (int songCounter = 0; songCounter < spinOption.SongList.Length; songCounter++)
                {
                    NPG.Song npgSong = spinOption.SongList[songCounter];
                    npgSong.ValidRecord = true; //initialize the record to be valid

                    int mediabaseSongID = npgSong.MediabaseSongID;
                   
                    //now loop through allthe final spin options and see if we have matches
                    for (int finalSpinOptionCounter = 0; finalSpinOptionCounter < this.FinalSpinOptionList.Length; finalSpinOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[finalSpinOptionCounter];

                        if (finalSpinOption.ResearchAnalystReportSpinOptionID == spinOption.ResearchAnalystReportSpinOptionID)
                        {
                            for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                            {
                                ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                                if ((reportStation.ShowSpins) && (finalSpinOption.StationID == reportStation.StationID))
                                {                               
                                    //find the song list
                                    CMM.Song.SpinsToDate[] findSpinCount = Array.FindAll(finalSpinOption.SongSpinCountList, x => x.MediabaseSongID == mediabaseSongID);

                                    for (int findCounter = 0; findCounter < findSpinCount.Length; findCounter++)
                                    {
                                        CMM.Song.SpinsToDate foundSpinCount = findSpinCount[findCounter];

                                        if (foundSpinCount.ComputedSpinCount > 0)
                                        {
                                            //kkeep track of only the stations that spun
                                            npgSong.SpinAverageStationsSpunCount++;
                                            npgSong.TotalSpins += foundSpinCount.ComputedSpinCount;
                                            npgSong.SpinAverageStationsSpunSpinCount = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(npgSong.TotalSpins, npgSong.SpinAverageStationsSpunCount), 0));                                            
                                        }
                                    }

                                    //compute the average for 
                                    //keep track of total stations
                                    npgSong.SpinAverageStationsAllCount++;
                                    npgSong.SpinAverageStationsAllSpinCount = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(npgSong.TotalSpins, npgSong.SpinAverageStationsAllCount), 0));
                                }
                            }
                        }
                    }

                    //if we have a filter on the minimum spins required
                    if (spinOption.MinSpinsRequired > 0)
                    {
                        switch (spinOption.ColumnType)
                        {
                            case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                                if (npgSong.SpinAverageStationsAllSpinCount < spinOption.MinSpinsRequired)
                                {
                                    npgSong.ValidRecord = false;
                                }
                                break;
                            case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                                if (npgSong.SpinAverageStationsSpunSpinCount < spinOption.MinSpinsRequired)
                                {
                                    npgSong.ValidRecord = false;
                                }
                                break;
                        }
                    }                    
                }
            }

        }
        public void ComputeStationSpinAveragesQuintiles()
        {           
            //now loop through each spin option
            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                spinOption.SongList = NPG.SetRankBySpinAverageSpunStations(spinOption.SongList);
                spinOption.SongList = NPG.SetQuintileBySongSpinAverageSpunStations(spinOption.SongList);

                spinOption.SongList = NPG.SetRankBySpinAverageAllStations(spinOption.SongList);
                spinOption.SongList = NPG.SetQuintileBySongSpinAverageAllStations(spinOption.SongList);


            }

        }
        //****************************************************************************************************************

        
        public void ColorSpinOptions()
        {
            for (int finalSpinOptionCounter = 0; finalSpinOptionCounter < this.FinalSpinOptionList.Length; finalSpinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[finalSpinOptionCounter];
                finalSpinOption.SongSpinCountList = NPG.SetQuintileBySongSpinCount(finalSpinOption.SongSpinCountList);              
            }
            
        }

        public void SetStationUniqueSongList()
        {
            try
            {
                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                    reportStation.StationSongList = new NPG.Song[this.UniqueSongList.Length];

                    for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                    {
                        NPG.Song npgSong = this.UniqueSongList[songCounter];

                        reportStation.StationSongList[songCounter] = new NPG.Song();
                        reportStation.StationSongList[songCounter] = npgSong.DeepCopy();
                    }

                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a initializing";
            }
        }


        public void SetStationTAADates()
        {
            //first we want to get the scores
            try
            {
                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                    if (reportStation.TAAList == null)
                    {
                        reportStation.TAAList = new TAA[0]; //make sure we have something even if it's nothing

                        //even if we don't want to show it, we need to see if we need to get the data for Average
                        if ((reportStation.ShowTAA) || (reportStation.UseForTAAAverage))
                        {
                            //get the date list of the station
                            CMM.TAAScore.TAAScoreDate[] taaScoreDateList = CMM.TAAScore.TAAScoreDate.List(reportStation.StationID);

                            bool mostRecentTAA = false;

                            //only do something if we have a list
                            if (taaScoreDateList.Length > 0)
                            {
                                //setup # of references for the number of TAAs we want
                                reportStation.TAAList = new TAA[reportStation.ShowTAAWeeks];

                                //need to find the starting point
                                int currentTAAOption = -1;
                                if (string.IsNullOrEmpty(reportStation.ShowTAADate))
                                {
                                    //if most recent then it would be the first option
                                    currentTAAOption = 0;
                                    mostRecentTAA = true;
                                }
                                else
                                {
                                    //loop through each date and find the starting location
                                    for (int taaCounter = 0; taaCounter < taaScoreDateList.Length; taaCounter++)
                                    {
                                        CMM.TAAScore.TAAScoreDate taaDate = taaScoreDateList[taaCounter];
                                        if (Functions.cmm_date(taaDate.ScoreDate) == Functions.cmm_date(reportStation.ShowTAADate))
                                        {
                                            currentTAAOption = taaCounter;
                                            break;
                                        }
                                    }
                                }

                                //assign the dates to the TAA List
                                for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                                {
                                    reportStation.TAAList[taaCounter] = new TAA();

                                    //get the date to work with
                                    if (currentTAAOption >= 0)
                                    {
                                        CMM.TAAScore.TAAScoreDate useTAADate = taaScoreDateList[currentTAAOption];
                                        currentTAAOption++;

                                        reportStation.TAAList[taaCounter].TAADate = Functions.cmm_date(useTAADate.ScoreDate);
                                        reportStation.TAAList[taaCounter].MostRecent = mostRecentTAA;
                                    }
                                }



                            }
                        }

                        if (reportStation.UseForTAAAverage)
                        {
                            this.ShowTAAAverage = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem setting TAA Score: " + ex.Message;
            }

            //now do the average
            try
            {
                //initialize
                this.AverageTAAList = new TAA[0];

                //only do this if we want to show averages
                if (this.ShowTAAAverage)
                {
                    //let's set an initial set
                    //let's loop through all the station and taa weeks
                    this.AverageTAAList = new TAA[100];
                    for (int taaCounter = 0; taaCounter < this.AverageTAAList.Length; taaCounter++)
                    {
                        this.AverageTAAList[taaCounter] = new TAA();
                        this.AverageTAAList[taaCounter].TAADate = "";
                        this.AverageTAAList[taaCounter].ValidRecord = false;
                    }

                    //loop through all station and taa list 
                    bool mostRecentAverage = false;
                    for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                    {
                        ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                        if (reportStation.UseForTAAAverage)
                        {
                            for (int stationTAACounter = 0; stationTAACounter < reportStation.TAAList.Length; stationTAACounter++)
                            {
                                ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[stationTAACounter];

                                if (stationTAA.MostRecent)
                                {
                                    mostRecentAverage = true;
                                }
                                //get easy reference to date
                                string taaDate = Functions.cmm_date(stationTAA.TAADate);

                                //as long as we have a date, let's see if we can find it in the list
                                if (!string.IsNullOrEmpty(taaDate))
                                {
                                    bool dateFound = false;
                                    for (int taaAverageCounter = 0; taaAverageCounter < this.AverageTAAList.Length; taaAverageCounter++)
                                    {
                                        ResearchAnalystReport.TAA averageTAA = this.AverageTAAList[taaAverageCounter];

                                        if (Functions.cmm_date(averageTAA.TAADate) == (taaDate))
                                        {
                                            dateFound = true;
                                        }
                                    }

                                    //now if we didn't find the date, let's add it
                                    if (!dateFound)
                                    {
                                        for (int taaAverageCounter = 0; taaAverageCounter < this.AverageTAAList.Length; taaAverageCounter++)
                                        {
                                            ResearchAnalystReport.TAA averageTAA = this.AverageTAAList[taaAverageCounter];

                                            if (string.IsNullOrEmpty(averageTAA.TAADate))
                                            {
                                                averageTAA.TAADate = taaDate;
                                                averageTAA.ValidRecord = true;
                                                averageTAA.MostRecent = mostRecentAverage;
                                                break;
                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }

                    //we shoudl now have a list of unique dates, so filter out the records we don't want
                    this.AverageTAAList = Array.FindAll(this.AverageTAAList, x => x.ValidRecord);
                    
                }


            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem setting TAA Average Score";
            }

            this.AverageTAALoaded = true;
        }

        public void SetTAAScore_V2()
        {
            //first we want to get the scores
            try
            {
                if (!this.AverageTAALoaded)
                {
                    this.SetStationTAADates();
                }

                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                    //if we have a setup for TAA Average
                    if (reportStation.UseForTAAAverage)
                    {
                       this.ShowTAAAverage = true;
                    }
                    
                    //even if we don't want to show it, we need to see if we need to get the data for Average
                    if ((reportStation.ShowTAA) || (reportStation.UseForTAAAverage))
                    {
                        //now set the unique songs for each TAA Set
                        reportStation.SetTAAUniqueSongList();

                        //now get the scores and the difference
                        for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                        {
                            ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[taaCounter];

                            stationTAA.TAAScoreList = CMM.TAAScore.ListByStationByDate(reportStation.StationID, stationTAA.TAADate);
                            stationTAA.TAASongList = NPG.Song.TagSongsTAAByStationScoreDate(stationTAA.TAASongList, stationTAA.TAAScoreList, reportStation.StationID);
                            stationTAA.TAASongList = NPG.SetRankByTAAScore(stationTAA.TAASongList);

                            //if we want to do the difference
                            if (reportStation.ShowTAADifference)
                            {
                                //can only do difference if it's the second one
                                if (taaCounter > 0)
                                {
                                    int previousCounter = taaCounter - 1;

                                    ResearchAnalystReport.TAA previousTAAStation = reportStation.TAAList[previousCounter];

                                    previousTAAStation.HasTAADifference = true;
                                    previousTAAStation.DifferenceHeader = previousTAAStation.TAADate + "-" + stationTAA.TAADate;
                                    previousTAAStation.TAASongList = NPG.SetDifferenceByTAASCore(previousTAAStation.TAASongList, stationTAA.TAASongList);
                                }
                            }
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem setting TAA Score: " + ex.Message;
            }

            //now do the average
            try
            {
                //only do this if we want to show averages
                if (this.ShowTAAAverage)
                {                    
                    for (int averageTAACounter = 0; averageTAACounter < this.AverageTAAList.Length; averageTAACounter++)
                    {
                        ResearchAnalystReport.TAA averageTAA = this.AverageTAAList[averageTAACounter];
                        string averageTAADate = Functions.cmm_date(averageTAA.TAADate);

                        //let's create unique list for Average TAA
                        averageTAA.TAASongList = new NPG.Song[this.UniqueSongList.Length];
                        for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                        {
                            NPG.Song npgSong = this.UniqueSongList[songCounter];
                            averageTAA.TAASongList[songCounter] = npgSong.DeepCopy();
                        }

                        //now loop through each station again and find
                        for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                        {
                            ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                            
                            if (reportStation.UseForTAAAverage)
                            {
                                for (int stationTAACounter = 0; stationTAACounter < reportStation.TAAList.Length; stationTAACounter++)
                                {
                                    ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[stationTAACounter];

                                    //if we find the date
                                    if (Functions.cmm_date(stationTAA.TAADate) == averageTAADate)
                                    {
                                        averageTAA.TAASongList = NPG.Song.TagSongsTAAAverageByStationScoreDate(averageTAA.TAASongList, stationTAA.TAAScoreList);
                                    }
                                }
                            }
                                                   
                        }

                        //now the we have a unique song list, let's get the avearges
                        averageTAA.TAASongList = NPG.Song.TagSongsTAAAverageQuintiles(averageTAA.TAASongList);

                    }
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem setting TAA Average Score";
            }
        }



        public string ValidateFormatQuintileColoring(int quintileSetupTypeID = 15)
        {
            //quintileSetupTypeID - 15 - Callout Format
            //quintileSetupTypeID - 16 - TAA Format
            string returnMessage = "";
            bool hasErrors = false;

            CMM.Format[] validFormatList = CMM.Quintile.QuintileSetup.AvailableFormatListByType(quintileSetupTypeID); //15 is callout, 16 is taa

            if (this.StationList == null)
            {
                this.LoadStations();
            }
            for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
            {
                CMM.ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                CMM.Station cmmStation = new CMM.Station(reportStation.StationID);
                
                bool validFormat = false;
                for (int formatCounter = 0; formatCounter < validFormatList.Length;formatCounter++)
                {
                    CMM.Format cmmFormat = validFormatList[formatCounter];
                    if (cmmFormat.FormatID == cmmStation.FormatID)
                    {
                        validFormat = true;
                        break;
                    }
                }

                if (!validFormat)
                {
                    if (!string.IsNullOrEmpty(returnMessage))
                    {
                        returnMessage += "<br>";
                    }

                    CMM.Format stationFormat = new Format(cmmStation.FormatID);

                    if (string.IsNullOrEmpty(stationFormat.FormatName))
                    {
                        stationFormat.FormatName = "N/A";
                    }
                    returnMessage += cmmStation.StationName + " (" + stationFormat.FormatName + ")";
                    hasErrors = true;
                }

                

            }

            if (!hasErrors)
            {
                returnMessage = "All are stations are fine";
            }
            else
            {
                returnMessage = "The following stations don't have a matching format in the quintile setup<br>" + returnMessage;

            }

            return returnMessage;
        }

        public void SetCRGColor()
        {

            if (this.ColorCRG)
            {
                //if we still want to color
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = this.UniqueSongList[songCounter];
                    npgSong.GRCStyleName = Quintile.SetGRCStyleName(npgSong.GRC);
                }
            }

            if (this.ColorArtistTitleCurrent)
            {
                //if we still want to color
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = this.UniqueSongList[songCounter];
                    if (npgSong.GRC == "C")
                    {
                        npgSong.ArtistTitleStyleName = Quintile.SetGRCStyleName(npgSong.GRC);
                    }
                }
            }
            if (this.ColorArtistTitleRecurrent)
            {
                //if we still want to color
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = this.UniqueSongList[songCounter];
                    if (npgSong.GRC == "R")
                    {
                        npgSong.ArtistTitleStyleName = Quintile.SetGRCStyleName(npgSong.GRC);
                    }
                }
            }
            if (this.ColorArtistTitleGold)
            {
                //if we still want to color
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = this.UniqueSongList[songCounter];
                    if (npgSong.GRC == "G")
                    {
                        npgSong.ArtistTitleStyleName = Quintile.SetGRCStyleName(npgSong.GRC);
                    }
                }
            }

        }

        public void SetPeakWeekValues()
        {
            this.PeakWeekList = CMM.MediabaseChartRank.PeakWeekResults.ListByMediabaseFormat(this.MediabaseFormatIDGRC);
            NPG.Song.SetPeakWeekValues(this.UniqueSongList, this.PeakWeekList);

        }
        /*-----------------------------------------------------------------------------------------------*/
        public void LoadStations()
        {
            try
            {
                //will load CMM Station information at the same time
                this.StationList = ResearchAnalystReport.Station.List(this.ResearchAnalystReportID);
                
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem loading the Station List";
            }
        }
        /*-----------------------------------------------------------------------------------------------*/
        public void LoadBreakouts()
        {
            try
            {
                this.BreakoutList = ResearchAnalystReport.Breakout.List(this.ResearchAnalystReportID);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Couldn't load Breakouts";
            }
        }
        public void LoadBreakoutsByStation(int stationID)
        {
            try
            {
                this.BreakoutList = ResearchAnalystReport.Breakout.ListByStation(this.ResearchAnalystReportID, stationID);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Couldn't load Breakouts";
            }
        }
        public void LoadAirplayLogs(bool loadStations = false, bool loadStationAirplayLogs = false)
        {
            try
            {
                this.AirplayLogs = ResearchAnalystReport.AirplayLog.List(this.ResearchAnalystReportID);

                //loop through all the airplay logs
                for (int counter = 0; counter < this.AirplayLogs.Length; counter++)
                {
                    ResearchAnalystReport.AirplayLog airplayLog = this.AirplayLogs[counter];

                    //loat the stations
                    airplayLog.LoadStations();

                    //we want to check the stations and make sure that all stations are part of the the Report Station List
                    #region
                    bool foundChange = false;

                    //make sure we have all the stations
                    for (int airplayStationCounter = 0; airplayStationCounter < airplayLog.StationList.Length; airplayStationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayLogStation = airplayLog.StationList[airplayStationCounter];

                        bool stationFound = false;
                        for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                        {
                            ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                            if (airplayLogStation.StationID == reportStation.StationID)
                            {
                                stationFound = true;
                            }
                        }

                        if (!stationFound)
                        {
                            ResearchAnalystReport.AirplayLogStation.Remove(airplayLogStation.ResearchAnalystReportAirplayLogStationID);
                            foundChange = true;
                        }
                    }

                    //if we had to remove stations, then reload
                    if (foundChange)
                    {
                        airplayLog.LoadStations();
                    }
                    #endregion

                    //now looop through all the stations and set the Log Date (if yesterday)
                    //and assign CMM.Station to the station
                    for (int airplayStationCounter = 0; airplayStationCounter < airplayLog.StationList.Length; airplayStationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayLogStation = airplayLog.StationList[airplayStationCounter];

                        //if the record is yesterdays date, then set it
                        if (airplayLogStation.AirplayLogDateYesterday)
                        {
                            airplayLogStation.AirplayLogDate = Functions.Yesterday();
                        }

                        //update the StationInformation record based onthe Report Station
                        for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                        {
                            CMM.ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];

                            if (reportStation.StationID == airplayLogStation.StationID)
                            {
                                airplayLogStation.StationInformation = reportStation.StationInformation;
                            }
                        }


                    }


                    //if we want toload aiprlay logs
                    if (loadStationAirplayLogs)
                    {
                        airplayLog.LoadStationsAirplayLogs(this.ShowSpotBreaks);
                    }
                }


            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Couldn't load Airplay Logs";
            }
        }
        public void AssignSongsToBreakouts()
        {
            try
            {

                //loop through each selected breakout and attached all the unique songs we can compute scres
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];

                    reportBreakout.SongList = new NPG.Song[this.UniqueSongList.Length];

                    for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                    {
                        NPG.Song npgSong = this.UniqueSongList[songCounter];

                        reportBreakout.SongList[songCounter] = npgSong.DeepCopy();
                    }
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem assigning songs to breakouts";

            }
        }
        public void AssignProjectsToBreakouts()
        {
            try
            {
                //loop through each selected breakout and attached all the project data
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];

                    if (reportBreakout.ProjectList == null)
                    {
                        reportBreakout.ProjectList = new CMM.ResearchAnalystReport.Project[this.ProjectList.Length];

                        //check for all valid projects (based on station and project type)
                        for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
                        {

                            reportBreakout.ProjectList[projectCounter] = this.ProjectList[projectCounter].DeepCopy();
                            reportBreakout.ProjectList[projectCounter].ValidRecord = false;

                            CMM.Project cmmProject = reportBreakout.ProjectList[projectCounter].ProjectInfo;
                            CMM.SalesOrder cmmSalesOder = cmmProject.SalesOrderInformation;

                            switch (reportBreakout.ColumnType)
                            {
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT:
                                    if ((reportBreakout.StationID == cmmSalesOder.StationID) || (reportBreakout.StationID == 0))
                                    {
                                        if (reportBreakout.ProjectTypeID == cmmSalesOder.ProjectTypeID)
                                            reportBreakout.ProjectList[projectCounter].ValidRecord = true;
                                    }
                                    break;
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                                    if (reportBreakout.ProjectTypeID == cmmSalesOder.ProjectTypeID)
                                    {
                                        reportBreakout.ProjectList[projectCounter].ValidRecord = true;
                                    }
                                    break;
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                                    if ((reportBreakout.StationID == cmmSalesOder.StationID) || (reportBreakout.StationID == 0))
                                    {
                                        if (reportBreakout.ProjectTypeID == cmmSalesOder.ProjectTypeID)
                                        {
                                            reportBreakout.ProjectList[projectCounter].ValidRecord = true;
                                        }

                                    }
                                    break;
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP:
                                    if ((reportBreakout.StationID == cmmSalesOder.StationID) || (reportBreakout.StationID == 0))
                                    {
                                        if (reportBreakout.ProjectTypeID == cmmSalesOder.ProjectTypeID)
                                        {
                                            reportBreakout.ProjectList[projectCounter].ValidRecord = true;
                                        }

                                    }
                                    break;
                                case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                                    if ((reportBreakout.StationID == cmmSalesOder.StationID) && (reportBreakout.ProjectTypeID == cmmSalesOder.ProjectTypeID))
                                    {
                                        reportBreakout.ProjectList[projectCounter].ValidRecord = true;
                                    }
                                    break;
                            }
                        }

                        //filter out bad project
                        reportBreakout.ProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ValidRecord == true);
                    }
                   
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem assigning projects to breakouts";
            }

        }

        public void AssignSongsToBreakoutProjects()
        {
            try
            {
                //loop through each selected breakout and attached all the project data
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];

                    if (reportBreakout.ProjectList != null)
                    {

                        //check for all valid projects (based on station and project type)
                        for (int projectCounter = 0; projectCounter < reportBreakout.ProjectList.Length; projectCounter++)
                        {
                            //copy the song list
                            reportBreakout.ProjectList[projectCounter].SongList = new NPG.Song[this.UniqueSongList.Length];
                            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                            {
                                NPG.Song npgSong = this.UniqueSongList[songCounter];
                                reportBreakout.ProjectList[projectCounter].SongList[songCounter] = npgSong.DeepCopy();
                            }

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem assigning projects to breakouts: " + ex.Message;
            }

        }

        public void SetScoresToBreakoutProjects()
        {
            try
            {
                //loop through each selected breakout and attached all the project data
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    ResearchAnalystReport.BreakoutMap[] reportBreakoutMapList = ResearchAnalystReport.BreakoutMap.List(reportBreakout.ResearchAnalystReportBreakoutID);

                    for (int projectCounter = 0; projectCounter < reportBreakout.ProjectList.Length; projectCounter++)
                    {
                        CMM.ResearchAnalystReport.Project npgProject = reportBreakout.ProjectList[projectCounter];
                        NPG.Song[] songList = npgProject.SongList;

                        songList = NPG.SetSongScores(songList, npgProject, reportBreakout.BreakoutScaleID, reportBreakoutMapList);
                        npgProject.SongList = songList;
                    }
                }

                //now compute the total number of projects for the breakout, if the breakout is station based
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;

                    if ((reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT))
                    {
                        CMM.ResearchAnalystReport.Project[] projectTypPojectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.ProjectTypeID == reportBreakout.ProjectTypeID);

                        if (reportBreakout.StationID > 0)
                        {

                            //just get the projects forr the station
                            CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.StationID == reportBreakout.StationID);

                            reportBreakoutSongList = NPG.Song.CalculateNumberOfTestsByBreakoutScale(reportBreakoutSongList, stationProjectList, reportBreakout);
                        }
                        else
                        {
                            reportBreakoutSongList = NPG.Song.CalculateNumberOfTestsByBreakoutScale(reportBreakoutSongList, projectTypPojectList, reportBreakout);
                        }
                    }

                }
               
                //let's compute the most recent
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;

                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE)
                    {
                        //need to look at all the songs for the breakout
                        for (int songCounter = 0; songCounter < reportBreakoutSongList.Length; songCounter++)
                        {
                            NPG.Song breakoutSong = reportBreakoutSongList[songCounter];
                            int mediabaseSongID = breakoutSong.MediabaseSongID;

                            for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                            {
                                CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(breakoutProject.SongList, mediabaseSongID);
                                if (breakoutProjectSong.SongScore > 0)
                                {
                                    breakoutSong.MostRecentScore = breakoutProjectSong.SongScore;
                                    breakoutSong.MostRecentStyleName = breakoutProjectSong.SongScoreStyleName;
                                    breakoutSong.ProjectID = breakoutProjectSong.ProjectID;

                                    CMM.SalesOrder salesOrder = breakoutProject.ProjectInfo.SalesOrderInformation;
                                    CMM.Station cmmStation = new CMM.Station(salesOrder.StationID);


                                    CMM.Quintile.QuintileSetup[] formatQuintileList = new Quintile.QuintileSetup[0];
                                    
                                    switch (salesOrder.ProjectTypeID)
                                    {
                                        case CMM.Globals.CALLOUT:
                                            formatQuintileList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, cmmStation.FormatID);
                                            break;
                                        case CMM.Globals.OMT:
                                            formatQuintileList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(17, cmmStation.FormatID);
                                            break;
                                    }

                                    
                                    int formatQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(formatQuintileList, breakoutProjectSong.SongScore, breakoutProjectSong.GRC);

                                    breakoutSong.MostRecentFormatQuintileStyleName = Quintile.SetQuintileStyleName(formatQuintile, true);
                                    break; //don't need to look any further
                                }

                            }

                        }
                    }
                    

                }

                //let's do average 
                //loop through all the breakouts
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;

                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE)
                    {
                        //if we are working on all stations combined
                        if (reportBreakout.StationID == 0)
                        {
                            //need to look at all the songs for the breakout
                            for (int songCounter = 0; songCounter < reportBreakoutSongList.Length; songCounter++)
                            {
                                NPG.Song reportBreakoutSong = reportBreakoutSongList[songCounter];

                                //loop through each station
                                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                                {
                                    int stationProjectCounter = 0;
                                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                                    CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.StationID == reportStation.StationID);

                                    //loop through all the breakotus and try and find the score and keep tally
                                    for (int stationBreakoutProjectCounter = 0; stationBreakoutProjectCounter < stationProjectList.Length; stationBreakoutProjectCounter++)
                                    {
                                        CMM.ResearchAnalystReport.Project stationBreakoutProject = stationProjectList[stationBreakoutProjectCounter];
                                        NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(stationBreakoutProject.SongList, reportBreakoutSong.MediabaseSongID);

                                        if (breakoutProjectSong.SongScore > 0)
                                        {
                                            stationProjectCounter++;
                                            if (stationProjectCounter == 1)
                                            {
                                                reportBreakoutSong.AverageScoreStationCount++; //only increment the station counter once
                                            }
                                            reportBreakoutSong.AverageScoreTestCount++;
                                            reportBreakoutSong.AverageScoreTotal += breakoutProjectSong.SongScore;
                                        }

                                        if ((stationProjectCounter >= reportBreakout.ShowAverageLastReports) && (reportBreakout.ShowAverageLastReports > 0))
                                        {
                                            break; //we are done
                                        }
                                    }
                                }

                                //after we have looped through if we have a valid number of tests give it a score
                                if (reportBreakoutSong.AverageScoreTestCount >= reportBreakout.MinTestsRequired)
                                {
                                    reportBreakoutSong.AverageScore = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(reportBreakoutSong.AverageScoreTotal, reportBreakoutSong.AverageScoreTestCount), 0));
                                }
                                else
                                {
                                    reportBreakoutSong.AverageScore = -1;
                                }

                                //check to make sure we have enough stations
                                if  (reportBreakoutSong.AverageScoreStationCount < reportBreakout.AverageMinimumStationsRequired)
                                {
                                    reportBreakoutSong.AverageScore = -1;
                                }
                            }
                        }

                        //if we are working with a single station
                        if (reportBreakout.StationID > 0)
                        {
                            CMM.Station cmmStation = new CMM.Station(reportBreakout.StationID);
                            CMM.Quintile.QuintileSetup[] formatQuintileList = CMM.Quintile.QuintileSetup.FormatQuintileListByFormat(15, cmmStation.FormatID);

                            //need to look at all the songs for the breakout
                            for (int songCounter = 0; songCounter < reportBreakoutSongList.Length; songCounter++)
                            {
                                NPG.Song reportBreakoutSong = reportBreakoutSongList[songCounter];
                                                               
                                //just get the projects forr the station
                                CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.StationID == reportBreakout.StationID);

                                //loop through all the breakotus and try and find the score and keep tally
                                for (int stationBreakoutProjectCounter = 0; stationBreakoutProjectCounter < stationProjectList.Length; stationBreakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project stationBreakoutProject = stationProjectList[stationBreakoutProjectCounter];
                                    NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(stationBreakoutProject.SongList, reportBreakoutSong.MediabaseSongID);

                                    if (breakoutProjectSong.SongScore > 0)
                                    {
                                        reportBreakoutSong.AverageScoreTestCount++;
                                        reportBreakoutSong.AverageScoreTotal += breakoutProjectSong.SongScore;
                                    }

                                    //after we have looped through if we have a valid number of tests give it a score
                                    if (reportBreakoutSong.AverageScoreTestCount >= reportBreakout.MinTestsRequired)
                                    {
                                        reportBreakoutSong.AverageScore = Functions.cmm_cint(Functions.RoundDownAt5(Functions.cmm_divide(reportBreakoutSong.AverageScoreTotal, reportBreakoutSong.AverageScoreTestCount), 0));
                                    }
                                    else
                                    {
                                        reportBreakoutSong.AverageScore = -1;
                                    }
                                    int formatQuintile = CMM.Quintile.QuintileSetup.GetQuintileFromScore(formatQuintileList, reportBreakoutSong.AverageScore, breakoutProjectSong.GRC);
                                    reportBreakoutSong.AverageScoreFormatQuintileStyleName = Quintile.SetQuintileStyleName(formatQuintile, true);

                                    if (reportBreakoutSong.AverageScoreTestCount >= reportBreakout.ShowAverageLastReports)
                                    {

                                        break; //we are done
                                    }



                                }
                               
                            }
                        }                  
                    }
                }


                //let's do Quintile Rollup
                //loop through all the breakouts
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;

                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP)
                    {
                        //if we are working on all stations combined
                        if (reportBreakout.StationID == 0)
                        {
                            //need to look at all the songs for the breakout
                            for (int songCounter = 0; songCounter < reportBreakoutSongList.Length; songCounter++)
                            {
                                NPG.Song reportBreakoutSong = reportBreakoutSongList[songCounter];

                                //loop through each station
                                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                                {
                                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                                    CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.StationID == reportStation.StationID);

                                    //loop through all the breakotus and try and find the score and keep tally
                                    for (int stationBreakoutProjectCounter = 0; stationBreakoutProjectCounter < stationProjectList.Length; stationBreakoutProjectCounter++)
                                    {
                                        CMM.ResearchAnalystReport.Project stationBreakoutProject = stationProjectList[stationBreakoutProjectCounter];
                                        NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(stationBreakoutProject.SongList, reportBreakoutSong.MediabaseSongID);

                                        if (breakoutProjectSong.SongScoreQuintile > 0)
                                        {
                                            reportBreakoutSong.QuintileRollupProjectCount++;
                                            reportBreakoutSong.QuintileRollupTotalValue += breakoutProjectSong.SongScoreQuintile;
                                        }
                                    }
                                }

                                //after we have looped through if we have a valid number of tests give it a score
                                if (reportBreakoutSong.QuintileRollupProjectCount > 0)
                                {
                                    reportBreakoutSong.QuintileRollupValue = Functions.RoundDownAt5(Functions.cmm_divide(reportBreakoutSong.QuintileRollupTotalValue, reportBreakoutSong.QuintileRollupProjectCount), 3);
                                }
                                else
                                {
                                    reportBreakoutSong.QuintileRollupValue = -1;
                                }

                            }
                            reportBreakoutSongList = NPG.SetQuintileByQuintileRollup(reportBreakoutSongList);
                        }


                        //if we are working with a single station
                        if (reportBreakout.StationID > 0)
                        {
                            //need to look at all the songs for the breakout
                            for (int songCounter = 0; songCounter < reportBreakoutSongList.Length; songCounter++)
                            {
                                NPG.Song reportBreakoutSong = reportBreakoutSongList[songCounter];

                                //just get the projects forr the station
                                CMM.ResearchAnalystReport.Project[] stationProjectList = Array.FindAll(reportBreakout.ProjectList, x => x.ProjectInfo.salesOrder.StationID == reportBreakout.StationID);

                                //loop through all the breakotus and try and find the score and keep tally
                                for (int stationBreakoutProjectCounter = 0; stationBreakoutProjectCounter < stationProjectList.Length; stationBreakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project stationBreakoutProject = stationProjectList[stationBreakoutProjectCounter];
                                    NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(stationBreakoutProject.SongList, reportBreakoutSong.MediabaseSongID);

                                    if (breakoutProjectSong.SongScoreQuintile > 0)
                                    {
                                        reportBreakoutSong.QuintileRollupProjectCount++;
                                        reportBreakoutSong.QuintileRollupTotalValue += breakoutProjectSong.SongScoreQuintile;
                                    }
                                }

                                //after we have looped through if we have a valid number of tests give it a score
                                if (reportBreakoutSong.QuintileRollupProjectCount > 0)
                                {
                                    reportBreakoutSong.QuintileRollupValue = Functions.RoundDownAt5(Functions.cmm_divide(reportBreakoutSong.QuintileRollupTotalValue, reportBreakoutSong.QuintileRollupProjectCount), 3);
                                    
                                }
                                else
                                {
                                    reportBreakoutSong.QuintileRollupValue = -1;
                                }

                            }
                            reportBreakoutSongList = NPG.SetQuintileByQuintileRollup(reportBreakoutSongList);
                        }
                    }
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem applying scores";
            }
           
        }
        public void SetQuintilesForBreakouts()
        {
            try
            {               
                //let's do average 
                //loop through all the breakouts
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;

                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE)
                    {                      
                        reportBreakout.SongList = NPG.SetRankByAverageScore(reportBreakoutSongList);

                        reportBreakout.SongList = NPG.SetQuintileByAverageScoreRank(reportBreakoutSongList);
                        reportBreakout.SongList = NPG.SetQuintileByAverageScore(reportBreakoutSongList);
                    }
                }

            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem applying scores";
            }

        }

        
        public void SetGenreTempoCRG()
        {
            try
            {
                this.UniqueSongList = NPG.Song.SetGenreTempoCRG(this.UniqueSongList, this.MediabaseFormatIDGRC);
                this.SetCRGColor();
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem applying Tempo, Genre, and GRC";
            }
        }

       
        public void SetGSelectorSettingsV2()
        {
            int gSelectorRecordNumber = 0;
            string mostRecentDate = "";

            //let's figure out how many options we really need based on most recent weeks
            int totalOptions = 0;
            for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
            {
                ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                if (gSelectorOption.GSelectorLogDate == "01/01/00")
                {
                    totalOptions = totalOptions + gSelectorOption.MostRecentWeeks;
                }
                else
                {
                    totalOptions++;
                }
            }

            //crdeate reference to new list
            CMM.ResearchAnalystReport.GSelector[] newList = new CMM.ResearchAnalystReport.GSelector[totalOptions];


            for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
            {
                ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];
                mostRecentDate = "";


                if (gSelectorOption.GSelectorLogDate == "01/01/00")
                {
                    for (int mostRecentCounter = 1; mostRecentCounter <= gSelectorOption.MostRecentWeeks; mostRecentCounter++)
                    {
                        newList[gSelectorRecordNumber] = new GSelector();
                        newList[gSelectorRecordNumber] = gSelectorOption.DeepCopy();

                        if (string.IsNullOrEmpty(mostRecentDate))
                        {
                           if (gSelectorOption.GSelectorDatabase.PrimaryDatabase)
                            {
                                mostRecentDate = CMM.SongStationGSelectorSettting.GetMostRecentDate(gSelectorOption.GSelectorServerDatabaseID);
                                newList[gSelectorRecordNumber].GSelectorLogDate = mostRecentDate;
                            }
                           
                        }
                        else
                        {
                            mostRecentDate = CMM.SongStationGSelectorSettting.GetMostRecentDateSinceDate(gSelectorOption.GSelectorServerDatabaseID, mostRecentDate);
                            newList[gSelectorRecordNumber].GSelectorLogDate = mostRecentDate;
                        }
                        
                        gSelectorRecordNumber++;
                    }                    
                }
                else
                {
                    mostRecentDate = "";
                    newList[gSelectorRecordNumber] = new GSelector();
                    newList[gSelectorRecordNumber] = gSelectorOption.DeepCopy();
                    gSelectorRecordNumber++;

                }                
            }

            for (int gSelectorCounter = 0; gSelectorCounter < newList.Length; gSelectorCounter++)
            {
                ResearchAnalystReport.GSelector gSelectorOption = newList[gSelectorCounter];
                gSelectorOption.ValidRecord = true;

                if (string.IsNullOrEmpty(gSelectorOption.GSelectorLogDate))
                {
                    gSelectorOption.ValidRecord = false;

                }
            }
            newList = Array.FindAll(newList, x => x.ValidRecord == true);
            this.GSelectorList = newList;

            //make sure they have their own list
            this.AssignSongsToGSelector();

            for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
            {
                ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                //bad records will have been removed during the LoadGSeslectorOptions
                gSelectorOption.UniqueSongList = NPG.Song.SetGSelectorSettings(gSelectorOption.UniqueSongList, gSelectorOption);                
            }          

            int currentResearchAnalystReportGSelectorID = 0;

            for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
            {
                ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                int compareCounter = gSelectorCounter + 1;

                if ((gSelectorOption.HighlightChanges) && (compareCounter != this.GSelectorList.Length))
                {
                    ResearchAnalystReport.GSelector gSelectorOptionCompare = this.GSelectorList[compareCounter];

                    if (gSelectorOption.ResearchAnalystReportGSelectorID == gSelectorOptionCompare.ResearchAnalystReportGSelectorID)
                    {
                        this.SetGselectorChanges(gSelectorOption, gSelectorOptionCompare);
                    }
                }


                currentResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
            }
        }
        public void SetGselectorChanges(ResearchAnalystReport.GSelector gSelectorOption, ResearchAnalystReport.GSelector gSelectorOption2)
        {

            for (int songCounter = 0; songCounter < gSelectorOption.UniqueSongList.Length; songCounter++)
            {
                NPG.Song song1 = gSelectorOption.UniqueSongList[songCounter];

                NPG.Song song2 = NPG.Song.FindByMediabaseSongID(gSelectorOption2.UniqueSongList, song1.MediabaseSongID);

                if (song1.GSelectorCategory != song2.GSelectorCategory)
                {
                    song1.GSelectorCategoryChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorTempo != song2.GSelectorTempo)
                {
                    song1.GSelectorTempoChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorMood != song2.GSelectorMood)
                {
                    song1.GSelectorMoodChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorEnergy != song2.GSelectorEnergy)
                {
                    song1.GSelectorEnergyChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorSoundCode != song2.GSelectorSoundCode)
                {
                    song1.GSelectorSoundCodeChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorGenre != song2.GSelectorGenre)
                {
                    song1.GSelectorGenreChangeStyleName = "GSelectorChange";
                }

                if (song1.GSelectorTheme != song2.GSelectorTheme)
                {
                    song1.GSelectorThemeChangeStyleName = "GSelectorChange";
                }

            }
        }

        

        public void RemoveHourlyParts()
        {
            try
            {
                //loop through each station
                for (int airplayCounter = 0; airplayCounter < this.AirplayLogs.Length; airplayCounter++)
                {
                    ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayCounter];

                    for (int stationCounter = 0; stationCounter < reportAirplayLog.StationList.Length; stationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayLogStation = reportAirplayLog.StationList[stationCounter];


                        //loop through all the spins for this station
                        for (int spinCounter = 0; spinCounter < airplayLogStation.DailyLog.Length; spinCounter++)
                        {
                            CMM.MediabaseAirPlayLogs spin = airplayLogStation.DailyLog[spinCounter];
                            spin.ValidRecord = false; //initialize

                            DateTime dateTime = CMM.Functions.cmm_dateTimeNotNullable(spin.MonitorDateTime);

                            switch (dateTime.Hour)
                            {
                                case 0: // 12-1259
                                    if (ShowAirplayHour00)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 1: // 12-1259
                                    if (ShowAirplayHour01)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 2: // 12-1259
                                    if (ShowAirplayHour02)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 3: // 12-1259
                                    if (ShowAirplayHour03)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 4: // 12-1259
                                    if (ShowAirplayHour04)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 5: // 12-1259
                                    if (ShowAirplayHour05)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 6: // 12-1259
                                    if (ShowAirplayHour06)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 7: // 12-1259
                                    if (ShowAirplayHour07)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 8: // 12-1259
                                    if (ShowAirplayHour08)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 9: // 12-1259
                                    if (ShowAirplayHour09)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 10: // 12-1259
                                    if (ShowAirplayHour10)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 11: // 12-1259
                                    if (ShowAirplayHour11)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 12: // 12-1259
                                    if (ShowAirplayHour12)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 13: // 12-1259
                                    if (ShowAirplayHour13)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 14: // 12-1259
                                    if (ShowAirplayHour14)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 15: // 12-1259
                                    if (ShowAirplayHour15)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 16: // 12-1259
                                    if (ShowAirplayHour16)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 17: // 12-1259
                                    if (ShowAirplayHour17)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 18: // 12-1259
                                    if (ShowAirplayHour18)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 19: // 12-1259
                                    if (ShowAirplayHour19)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 20: // 12-1259
                                    if (ShowAirplayHour20)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 21: // 12-1259
                                    if (ShowAirplayHour21)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 22: // 12-1259
                                    if (ShowAirplayHour22)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;
                                case 23: // 12-1259
                                    if (ShowAirplayHour23)
                                    {
                                        spin.ValidRecord = true;
                                    }
                                    break;

                            }

                        }

                        airplayLogStation.DailyLog = Array.FindAll(airplayLogStation.DailyLog, x => x.ValidRecord == true);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem removing the hourly logs";
            }
        }
        public void ComputeHourlyParts(ResearchAnalystReport.AirplayLog airplayLog)
        {
            try
            {
                for (int hourlyCounter = 0; hourlyCounter < this.MaxSongsInHourlyPart.Length; hourlyCounter++)
                {
                    //initilaze the hourly counters
                    this.MaxSongsInHourlyPart[hourlyCounter] = new int();
                    this.MaxSongsInHourlyPart[hourlyCounter] = 0;


                    //loop through each station and find th max number of songs in that hour
                    for (int airplayStationCounter = 0; airplayStationCounter < airplayLog.StationList.Length; airplayStationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayStation = airplayLog.StationList[airplayStationCounter];

                        //get the number of songs that are in that hourly counter for that station
                    //    int numSongs = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airplayStation.DailyLog, hourlyCounter, hourlyCounter);
                        int numSongs = CMM.MediabaseAirPlayLogs.SongCountByHourly(airplayStation.DailyLog, hourlyCounter, hourlyCounter);

                        //if the number of songs is greater than the previous value, then change the number
                        if (numSongs > this.MaxSongsInHourlyPart[hourlyCounter])
                        {
                            this.MaxSongsInHourlyPart[hourlyCounter] = numSongs;
                        }
                    }
                }
            }
            catch
            {
             //   this.ProcessingSuccess = false;
              //  this.ProcessingMessage = ex.Message;
            }
        }
        public void ComputeHourlyPartsScheduleLog(CMM.MediabaseAirPlayLogs[] airplayLog, CMM.GSelectorScheduleLog[] scheduleLog)
        {
            try
            {
                for (int hourlyCounter = 0; hourlyCounter < this.MaxSongsInHourlyPart.Length; hourlyCounter++)
                {
                    //initilaze the hourly counters
                    this.MaxSongsInHourlyPart[hourlyCounter] = new int();
                    this.MaxSongsInHourlyPart[hourlyCounter] = 0;

                    //get the number of songs that are in that hourly counter for that station
                    //         int numSongs = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airplayLog, hourlyCounter, hourlyCounter);
                             int numSongs = CMM.MediabaseAirPlayLogs.SongCountByHourly(airplayLog, hourlyCounter, hourlyCounter);
                    this.MaxSongsInHourlyPart[hourlyCounter] = numSongs;

                 
                    //get the number of songs that are in that hourly counter for that station
                    numSongs = GSelectorScheduleLog.SongCountByHourly(scheduleLog, hourlyCounter, hourlyCounter);

                    //if the number of songs is greater than the previous value, then change the number
                    if (numSongs > this.MaxSongsInHourlyPart[hourlyCounter])
                    {
                        this.MaxSongsInHourlyPart[hourlyCounter] = numSongs;
                    }


                }
            }
            catch 
            {
                //   this.ProcessingSuccess = false;
                //  this.ProcessingMessage = ex.Message;
            }
        }
        /*-----------------------------------------------------------------------------------------------*/
        

        
        /*-----------------------------------------------------------------------------------------------*/
      
        public void GetTestCountsByProjects()
        {
            try
            {
                this.UniqueSongList = NPG.Song.CalculateNumberOfTestsByProject(this.UniqueSongList, this.ProjectList);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem getting test counts";
            }           
        }

        public void GetUniqueSongs(bool loadSongInformation = false)
        {
            //initialize
            CMM.NPG.Song[] unqiueSongList = new NPG.Song[0];

            try
            {
                if (this.FinalSpinOptionList != null)
                {
                    for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption spinOption = this.FinalSpinOptionList[spinOptionCounter];

                        if (spinOption.IncludeInSongList)
                        {
                            if (spinOption.SpinDateRangeOption != ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE)
                            {
                                CMM.NPG.Song[] spinSongList = CMM.NPG.GetUniqueSongListFromSpinCount(spinOption.SongSpinCountList);

                                //add it to the previous list
                                unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, spinSongList, true);
                            }
                        }
                        
                        
                    }
                }
            
                //llop through each project list and add those songs to the list as well
                if (this.ProjectList != null)
                {
                    for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
                    {
                        Test.TestData testData = this.ProjectList[projectCounter].TestInfo;
                        CMM.NPG.Song[] testSongList = CMM.NPG.GetNPGSongListFromTestSongList(testData.testSongs);
                        
                        unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, testSongList, true);
                    }
                }
            
                //loopt through all the daily lgs
                if (this.AirplayLogs != null)
                {
                    for (int airplayCounter = 0; airplayCounter < this.AirplayLogs.Length; airplayCounter++)
                    {
                        ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayCounter];
                        for (int stationCounter = 0; stationCounter < reportAirplayLog.StationList.Length; stationCounter++)
                        {
                            ResearchAnalystReport.AirplayLogStation reportAirplayLogStation = reportAirplayLog.StationList[stationCounter];
                            NPG.Song[] uniqueAirplaySongList = CMM.NPG.GetUniqueSongListFromAirPlayLogs(reportAirplayLogStation.DailyLog);
                            unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, uniqueAirplaySongList, true);

                        }
                    }

                }

                //remove songs with no mediabase ID
                unqiueSongList = Array.FindAll(unqiueSongList, x => x.MediabaseSongID > 0);
                if (loadSongInformation)
                {                    
                    unqiueSongList = CMM.NPG.Song.LoadAllSongInformation(unqiueSongList);
                }
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the unique song list";
            }
           

            this.UniqueSongList = unqiueSongList;

        }

        public void LoadRecordLabelInformation(NPG.Song[] songList)
        {
            if ((this.ShowRecordLabelGroup) || (this.ShowRecordLabel))
            {
                return;
            }

            RecordLabel[] recordLabelList = RecordLabel.List();
            RecordLabelGroup[] recordLabelGroupList = RecordLabelGroup.List();

            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                NPG.Song song = songList[songCounter];

                RecordLabel recordLabel = CMM.RecordLabel.Find(song.SongInformation.RecordLabelID, recordLabelList);
                RecordLabelGroup recordLabelGroup = CMM.RecordLabelGroup.Find(recordLabel.RecordLabelGroupID, recordLabelGroupList);

                song.SongInformation.RecordLabel = recordLabel.RecordLabelName;
                song.SongInformation.RecordLabelGroup = recordLabelGroup.RecordLabelGroupName;               
            }
        }

        public void GetUniqueSongsByTestScore()
        {
            //initialize            
            CMM.NPG.Song[] unqiueSongList = new NPG.Song[0];
            try
            {               
                //llop through each project list and add those songs to the list as well
                for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
                {
                    Test.TestData testData = this.ProjectList[projectCounter].TestInfo;
                    CMM.NPG.Song[] testSongList = CMM.NPG.GetNPGSongListFromTestSongList(testData.testSongs);

                    //add it to the current list
                    //add it to the previous list
                    unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, testSongList, true);
                }
                
                unqiueSongList = Array.FindAll(unqiueSongList, x => x.MediabaseSongID > 0);                
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the unique song list";
            }


            this.UniqueSongList = unqiueSongList;

        }
        public void GetUniqueSongsBySpinOptions()
        {
            //initialize
            CMM.NPG.Song[] unqiueSongList = new NPG.Song[0];
            try
            {

                for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption spinOption = this.FinalSpinOptionList[spinOptionCounter];

                    CMM.NPG.Song[] spinSongList = CMM.NPG.GetUniqueSongListFromSpinCount(spinOption.SongSpinCountList);

                    //add it to the previous list
                    unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, spinSongList, true);
                }
                
                

                unqiueSongList = Array.FindAll(unqiueSongList, x => x.MediabaseSongID > 0);
                
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the unique song list";
            }


            this.UniqueSongList = unqiueSongList;

        }
        public void GetUniqueSongsByAirplayLog()
        {
            //initialize
            CMM.NPG.Song[] unqiueSongList = new NPG.Song[0];
            try
            {                
                //loopt through all the daily lgs
                for (int airplayCounter = 0; airplayCounter < this.AirplayLogs.Length; airplayCounter++)
                {
                    ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayCounter];
                    for (int stationCounter = 0; stationCounter < reportAirplayLog.StationList.Length; stationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation reportAirplayLogStation = reportAirplayLog.StationList[stationCounter];
                        NPG.Song[] uniqueAirplaySongList = CMM.NPG.GetUniqueSongListFromAirPlayLogs(reportAirplayLogStation.DailyLog);
                        unqiueSongList = CMM.NPG.CombineTwoNPGSongList(unqiueSongList, uniqueAirplaySongList, true);

                    }
                }

                unqiueSongList = Array.FindAll(unqiueSongList, x => x.MediabaseSongID > 0);                
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the unique song list";
            }


            this.UniqueSongList = unqiueSongList;

        }
        public void RemoveBadSongsFromAirplayLog()
        {

            for (int airplayLogCounter = 0; airplayLogCounter < this.AirplayLogs.Length; airplayLogCounter++)
            {
                ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayLogCounter];
                for (int airplayLogStationCounter = 0; airplayLogStationCounter < reportAirplayLog.StationList.Length; airplayLogStationCounter++)
                {
                    ResearchAnalystReport.AirplayLogStation reportAirplayLogStation = reportAirplayLog.StationList[airplayLogStationCounter];

                    for (int dailyLogCounter = 0; dailyLogCounter < reportAirplayLogStation.DailyLog.Length; dailyLogCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = reportAirplayLogStation.DailyLog[dailyLogCounter];

                        airPlayLog.ValidRecord = false;

                        for (int npgSongCounter = 0; npgSongCounter < this.UniqueSongList.Length; npgSongCounter++)
                        {
                            NPG.Song npgSong = this.UniqueSongList[npgSongCounter];

                            if (npgSong.MediabaseSongID == airPlayLog.MediabaseSongID)
                            {
                                airPlayLog.ValidRecord = true;
                            }
                        }

                        //DJR 3.12.23 - if it's  spot break
                        if (airPlayLog.SpotBreak)
                        {
                            airPlayLog.ValidRecord = true;

                        }
                    }

                    reportAirplayLogStation.DailyLog = Array.FindAll(reportAirplayLogStation.DailyLog, x => x.ValidRecord == true);
                }
            }

        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void ComputeSongRotationTracking()
        {

            //get the airplay log station.  It will always be the first ont
            CMM.ResearchAnalystReport.AirplayLog airplayLog = this.AirplayLogs[0];

            //loop through every unique song

            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                CMM.NPG.Song npgSong = this.UniqueSongList[songCounter];

                //we want to loop through each day of the report
                for (int currentDayCounter = 0; currentDayCounter < airplayLog.StationList.Length; currentDayCounter++)
                {
                    CMM.ResearchAnalystReport.AirplayLogStation currentDayLog = airplayLog.StationList[currentDayCounter];

                    //filter out all the logs for that mediabase song id
                    //get only the songs that are valid
                    CMM.MediabaseAirPlayLogs[] currentMediabaseDayLog = Array.FindAll(currentDayLog.DailyLog, x => x.MediabaseSongID == npgSong.MediabaseSongID);

                    //now loop through that log and for each record 
                    for (int songLogCounter = 0; songLogCounter < currentMediabaseDayLog.Length; songLogCounter++)
                    {
                        CMM.MediabaseAirPlayLogs airPlayLog = currentMediabaseDayLog[songLogCounter];
                        int dayPart = Mediabase.ComputeDayPart(airPlayLog.MonitorDateTime);

                        //let's see if we want to check this daypart
                        bool continueProcessing = false;
                        switch (dayPart)
                        {
                            case 1:
                                if (this.DP1)
                                {
                                    continueProcessing = true;
                                }
                                break;
                            case 2:
                                if (this.DP2)
                                {
                                    continueProcessing = true;
                                }
                                break;
                            case 3:
                                if (this.DP3)
                                {
                                    continueProcessing = true;
                                }
                                break;
                            case 4:
                                if (this.DP4)
                                {
                                    continueProcessing = true;
                                }
                                break;
                            case 5:
                                if (this.DP5)
                                {
                                    continueProcessing = true;
                                }
                                break;
                        }

                        if (continueProcessing)
                        {
                            //then we want to loop and look at other days after
                            int startNextDayCounter = currentDayCounter + 1;
                            for (int nextDayCounter = startNextDayCounter; nextDayCounter < airplayLog.StationList.Length; nextDayCounter++)
                            {
                                CMM.ResearchAnalystReport.AirplayLogStation nextDayLog = airplayLog.StationList[nextDayCounter];
                                //filter out all the logs for that mediabase song id
                                //get only the songs that are valid
                                CMM.MediabaseAirPlayLogs[] nextDayMediabaseDayLog = Array.FindAll(nextDayLog.DailyLog, x => x.MediabaseSongID == airPlayLog.MediabaseSongID);

                                for (int nextDaySongLogCounter = 0; nextDaySongLogCounter < nextDayMediabaseDayLog.Length; nextDaySongLogCounter++)
                                {
                                    CMM.MediabaseAirPlayLogs nextDayAirPlayLog = nextDayMediabaseDayLog[nextDaySongLogCounter];
                                    int nextDayPart = Mediabase.ComputeDayPart(nextDayAirPlayLog.MonitorDateTime);

                                    if (nextDayPart == dayPart)
                                    {
                                        DateTime currentDateTime = new DateTime(2020, 1, 1, Functions.cmm_cint(Functions.TimeHour(airPlayLog.MonitorDateTime)), Functions.cmm_cint(Functions.TimeMinute(airPlayLog.MonitorDateTime)), 0);
                                        DateTime nextDateTime = new DateTime(2020, 1, 1, Functions.cmm_cint(Functions.TimeHour(nextDayAirPlayLog.MonitorDateTime)), Functions.cmm_cint(Functions.TimeMinute(nextDayAirPlayLog.MonitorDateTime)), 0);

                                        int minuteDifference = Functions.cmm_dateDiff(currentDateTime.ToString(), nextDateTime.ToString(), "m");
                                        minuteDifference = Math.Abs(minuteDifference);

                                        if (minuteDifference <= this.ToleranceMinutes)
                                        {
                                            if (npgSong.RotationTrackerLog == null)
                                            {
                                                npgSong.RotationTrackerLog = new RotationTracker[0];
                                            }
                                            int numLogRecords = npgSong.RotationTrackerLog.Length;
                                            Array.Resize(ref npgSong.RotationTrackerLog, numLogRecords + 1);

                                            //add the record
                                            npgSong.RotationTrackerLog[numLogRecords] = new RotationTracker();
                                            switch (dayPart)
                                            {
                                                case 1:
                                                    npgSong.RotationTrackerLog[numLogRecords].DP1 = true;
                                                    break;
                                                case 2:
                                                    npgSong.RotationTrackerLog[numLogRecords].DP2 = true;
                                                    break;
                                                case 3:
                                                    npgSong.RotationTrackerLog[numLogRecords].DP3 = true;
                                                    break;
                                                case 4:
                                                    npgSong.RotationTrackerLog[numLogRecords].DP4 = true;
                                                    break;
                                                case 5:
                                                    npgSong.RotationTrackerLog[numLogRecords].DP5 = true;
                                                    break;
                                            }
                                            npgSong.RotationTrackerLog[numLogRecords].OriginalDateTime = airPlayLog.MonitorDateTime;
                                            npgSong.RotationTrackerLog[numLogRecords].ConflictDateTime = nextDayAirPlayLog.MonitorDateTime;


                                        }
                                    }
                                }
                            }

                        }
                    }

                    
                }

            }
        }

        /************************************************************************************************/

        /************************************************************************************************/
        public void LoadSongSpinDateInformation()
        {
            Song.SpinMonitorDates[] monitorList = null;

            int masterStationID = this.GetMasterStation();
            CMM.Station cmmStation = new CMM.Station(masterStationID);

            int mediabaseStationID = cmmStation.MediabaseStationID;

            monitorList = Song.SpinMonitorDates.GetMonitorDatesMediabase(mediabaseStationID);

            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
            {
                CMM.NPG.Song npgSong = this.UniqueSongList[songCounter];

                string firstMonitoredDate = GetFirstMonitoredDate(monitorList, npgSong.MediabaseSongID);
                string lastMonitoredDate = GetLastMonitoredDate(monitorList, npgSong.MediabaseSongID);

                if (!string.IsNullOrEmpty(Functions.cmm_date(firstMonitoredDate)))
                {
                    npgSong.FirstMonitoredDate = Functions.cmm_date(firstMonitoredDate);
                }

                if (!string.IsNullOrEmpty(Functions.cmm_date(lastMonitoredDate)))
                {
                    npgSong.LastMonitoredDate = Functions.cmm_date(lastMonitoredDate);
                }

            }            
        }
         public string GetFirstMonitoredDate(Song.SpinMonitorDates[] monitorList, int mediabaseSongID)
        {
            string monitorDate = "N/A";

            for (int counter = 0; counter < monitorList.Length; counter++)
            {
                Song.SpinMonitorDates record = monitorList[counter];
                if (record.MediabaseSongID == mediabaseSongID)
                {
                    monitorDate = CMM.Functions.cmm_date(record.FirstMonitoredDate);
                    break;
                }
            }

            if (string.IsNullOrEmpty(monitorDate))
            {
                monitorDate = "";
            }

            return monitorDate;
        }
         public string GetLastMonitoredDate(Song.SpinMonitorDates[] monitorList, int mediabaseSongID)
        {
            string monitorDate = "N/A";

            for (int counter = 0; counter < monitorList.Length; counter++)
            {
                Song.SpinMonitorDates record = monitorList[counter];
                if (record.MediabaseSongID == mediabaseSongID)
                {
                    monitorDate = CMM.Functions.cmm_date(record.LastUpdated);
                    break;
                }
            }

            if (string.IsNullOrEmpty(monitorDate))
            {
                monitorDate = "";
            }

            return monitorDate;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        /* Process Report */
        /************************************************************************************************/
        public static void ComputeNextRunDate(int researchAnalystReportID, bool postRun = false)
        {
            ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);

            //if we want to create it now
            if (researchAnalystReport.FrequencyTypeCreateNow)
            {
                researchAnalystReport.Update("FrequencyNextRunDate", Functions.Today());
                researchAnalystReport.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED);
                researchAnalystReport.Update("ReportStatusMessage", "N/A");
            }
            else
            {
                researchAnalystReport.FrequencyNextRunDate = "";

                if (postRun)
                {
                    if (researchAnalystReport.FrequencyType == CMM.FrequencyRun.FREQUENCY_TYPE_ONETIME)
                    {
                        researchAnalystReport.FrequencyType = CMM.FrequencyRun.FREQUENCY_TYPE_NONE;
                    }
                }
               
                CMM.FrequencyRun frequencyRun = CMM.FrequencyRun.ComputeNextRunDate(researchAnalystReport);
                researchAnalystReport.Update("FrequencyNextRunDate", frequencyRun.FrequencyNextRunDate);
                researchAnalystReport.Update("FrequencyMessage", frequencyRun.FrequencyMessages);
            }
        }

        public void SetReportStatus()
        {
            /*---------------------------------------------------------------------------------------------*/
            //Make Sure The statuss are updated (possibly did this above, but this is to make sure again)  */
            /*---------------------------------------------------------------------------------------------*/
            this.ProcessSuccess = true;
            switch (this.ReportStatus)
            {
                case CMM.ReportStatus.REPORT_STATUS_BEING_CREATED:
                case CMM.ReportStatus.REPORT_STATUS_IN_QUEUE:
                case CMM.ReportStatus.REPORT_STATUS_WAITING_TO_BE_CREATED:
                    this.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_BEING_CREATED);
                    this.Update("ReportStatusMessage", "");
                    this.Update("PersonnelFileDownloadID", 0);
                    break;
                default:
                    break;
            }

            //-----------------------------------------------------------------------------------------
            //Let's make sure the user still exists */
            //-----------------------------------------------------------------------------------------
            Personnel personnel = new Personnel(this.PersonnelID);
            this.PersonnelInformation = personnel;

            //if user can't be found then remove the report
            if (personnel.PersonnelID == 0)
            {
                this.Remove();
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "User no longer valid";
                return;
            }

        }



        public void ValidDateSpinDates(bool validateSpinsDates)
        {

            if (!validateSpinsDates)
            {
                return;
            }
            //before we do anything we want to see if it's okay based on the date to run side by side logs
            //djr 7.29.18
            //let's get the date of the last Spins Process and Spins to Date
            #region
            bool validSpinDates = true;

            string lastSpinsProcessDate = CMM.Functions.cmm_date(GlobalSettings.GetValue(4));
            string todaysDate = CMM.Functions.cmm_date(Functions.Today());

            //get yesterdays spin date, which would be the last date with have spin information for
            string dayBeforeSpinDate = Functions.cmm_date(lastSpinsProcessDate);
            dayBeforeSpinDate = Functions.DateAdd(dayBeforeSpinDate, "d", -1);
           
            //if we are still valid do do spins, let's check airplay logs and spin options
            if (validSpinDates)
            {
                if (this.AirplayLogs != null)
                {
                    for (int reportAirplayLogCounter = 0; reportAirplayLogCounter < this.AirplayLogs.Length; reportAirplayLogCounter++)
                    {
                        ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[reportAirplayLogCounter];

                        for (int reportAirplayStationCounter = 0; reportAirplayStationCounter < reportAirplayLog.StationList.Length; reportAirplayStationCounter++)
                        {
                            ResearchAnalystReport.AirplayLogStation reportAirplayStation = reportAirplayLog.StationList[reportAirplayStationCounter];
                            

                            string logDate = Functions.cmm_date(reportAirplayStation.AirplayLogDate);

                           
                            int dateDiff = Functions.cmm_dateDiff(dayBeforeSpinDate, logDate, "d");
                            if (dateDiff < 0)
                            {
                                validSpinDates = false;
                            }
                        }
                    }
                }

                if (this.SpinOptionList != null)
                {
                    for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                        switch (spinOption.SpinDateRangeOption)
                        {
                            case SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                            case SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                break;
                            case SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:

                                //check if the end date isn't ready
                                int dateDiff = Functions.cmm_dateDiff(dayBeforeSpinDate, spinOption.SpinEndDate, "d");
                                if (dateDiff < 0)
                                {
                                    validSpinDates = false;
                                }

                                break;
                            default:
                                #region
                                //check if the start date isn't ready
                                int dateDiff1 = Functions.cmm_dateDiff(dayBeforeSpinDate, spinOption.SpinStartDate, "d");
                                if (dateDiff1 < 0)
                                {
                                    validSpinDates = false;
                                }

                                //check if the end date isn't ready
                                dateDiff = Functions.cmm_dateDiff(dayBeforeSpinDate, spinOption.SpinEndDate, "d");
                                if (dateDiff < 0)
                                {
                                    validSpinDates = false;
                                }
                                break;
                                #endregion
                        }
                    }
                }

            }         
            
            //if it's not valid, then let's tag the reporrt
            if (!validSpinDates)
            {
                this.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_WAITING_FOR_SPINS);
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "Spins not available for today, YET!";
                this.ProcessSendEmail = false;
            }


            #endregion
        }
        
        /************************************************************************************************/

        /************************************************************************************************/
        public void SortedSongList()
        {

            for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
            {
                ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];

                //if we foudn the field
                if (reportField.PrimarySort)
                {
                    switch (reportField.ResearchAnalystFieldID)
                    {
                        case ResearchAnalystField.FIELD_ARTIST:
                            //sort by artist
                            NPG.Song.SortByArtistTitle(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_YEAR:
                            NPG.Song.SortByYear(this.UniqueSongList);
                            return ;
                        
                        case ResearchAnalystField.FIELD_SONG_FIRST_MONITORED_DATE:
                            NPG.Song.SortByFirstMonitoredDate(this.UniqueSongList);
                            return ;
                        case ResearchAnalystField.FIELD_SONG_LAST_MONITORED_DATE:
                            NPG.Song.SortByLastMonitoredDate(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_MBSID:
                             NPG.Song.SortByMediabaseSongID(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_GRC:
                            NPG.Song.SortByGRCCode(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_GENRE:
                            NPG.Song.SortByGenre(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_TEMPO:
                            NPG.Song.SortByTempo(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_RECORD_LABEL:
                            NPG.Song.SortByRecordLabel(this.UniqueSongList);
                            return;
                        case ResearchAnalystField.FIELD_RECORD_LABEL_GROUP:
                            NPG.Song.SortByRecordLabelGroup(this.UniqueSongList);
                            return;
                       
                            
                    }

                    if (reportField.ResearchAnalystReportBreakoutID > 0)
                    {
                        if (reportField.BreakoutMostRecent)
                        {
                            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                            {
                                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                                if (reportBreakout.ResearchAnalystReportBreakoutID == reportField.ResearchAnalystReportBreakoutID)
                                {
                                    NPG.Song[]  reportBreakoutSongList = reportBreakout.SongList;
                                    this.UniqueSongList = NPG.Song.SortByScoreMostRecent(this.UniqueSongList, reportBreakoutSongList);
                                }
                            }
                        }

                        if (reportField.BreakoutAverage)
                        {
                            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                            {
                                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                                if (reportBreakout.ResearchAnalystReportBreakoutID == reportField.ResearchAnalystReportBreakoutID)
                                {
                                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;
                                    this.UniqueSongList = NPG.Song.SortByScoreAverage(this.UniqueSongList, reportBreakoutSongList);
                                }

                            }
                        }
                        
                        if (reportField.BreakoutAverageRank)
                        {
                            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                            {
                                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                                if (reportBreakout.ResearchAnalystReportBreakoutID == reportField.ResearchAnalystReportBreakoutID)
                                {
                                    NPG.Song[] reportBreakoutSongList = reportBreakout.SongList;
                                    this.UniqueSongList = NPG.Song.SortByScoreAverageRank(this.UniqueSongList, reportBreakoutSongList);                                    
                                }

                            }
                        }
                    }

                    if (reportField.ResearchAnalystReportSpinOptionID > 0)
                    {
                        if (reportField.SpinCounts)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[spinOptionCounter];
                                Song.SpinsToDate[] songSpinCountList = finalSpinOption.SongSpinCountList;

                                if (finalSpinOption.StationID == reportField.StationID)
                                {
                                    this.UniqueSongList = NPG.Song.SortBySpinCount(this.UniqueSongList, songSpinCountList);
                                }
                            }
                        }

                        if (reportField.SpinCountsRank)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption finalSpinOption = this.FinalSpinOptionList[spinOptionCounter];
                                Song.SpinsToDate[] songSpinCountList = finalSpinOption.SongSpinCountList;

                                if (finalSpinOption.StationID == reportField.StationID)
                                {
                                    this.UniqueSongList = NPG.Song.SortBySpinCountRank(this.UniqueSongList, songSpinCountList);
                                }
                            }
                        }                                               

                        if (reportField.SpinAverageStationsSpun)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                                if (reportField.ResearchAnalystReportSpinOptionID == spinOption.ResearchAnalystReportSpinOptionID)
                                {
                                    NPG.Song[] spinOptionSongList = spinOption.SongList;
                                    this.UniqueSongList = NPG.Song.SortBySpinAverageSpunStations(this.UniqueSongList, spinOptionSongList);
                                }
                            }
                        }

                        if (reportField.SpinAverageStationsSpunRank)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                                if (reportField.ResearchAnalystReportSpinOptionID == spinOption.ResearchAnalystReportSpinOptionID)
                                {
                                    NPG.Song[] spinOptionSongList = spinOption.SongList;
                                    this.UniqueSongList = NPG.Song.SortBySpinAverageSpunStationsRank(this.UniqueSongList, spinOptionSongList);
                                }
                            }
                        }

                        if (reportField.SpinAverageStationsAll)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                                if (reportField.ResearchAnalystReportSpinOptionID == spinOption.ResearchAnalystReportSpinOptionID)
                                {
                                    NPG.Song[] spinOptionSongList = spinOption.SongList;
                                    this.UniqueSongList = NPG.Song.SortBySpinAverageAllStations(this.UniqueSongList, spinOptionSongList);
                                }
                            }
                        }

                        if (reportField.SpinAverageStationsAllRank)
                        {
                            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
                            {
                                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinOptionCounter];

                                if (reportField.ResearchAnalystReportSpinOptionID == spinOption.ResearchAnalystReportSpinOptionID)
                                {
                                    NPG.Song[] spinOptionSongList = spinOption.SongList;
                                    this.UniqueSongList = NPG.Song.SortBySpinAverageAllStationsRank(this.UniqueSongList, spinOptionSongList);
                                }
                            }
                        }


                    }
                }
            }

        }
        public NPG.Song FindSong(int mediabaseSongID)
        {
            NPG.Song npgSong = new NPG.Song();

            for (int counter = 0; counter < this.UniqueSongList.Length; counter++)
            {
                NPG.Song findSong = this.UniqueSongList[counter];
                if (findSong.MediabaseSongID == mediabaseSongID)
                {
                    return findSong;
                }



            }
            return npgSong;
        }
        public ResearchAnalystReport.Breakout FindReportBreakout(int researchAnalystReportBreakoutID)
        {
            ResearchAnalystReport.Breakout reportBreakout = new Breakout();

            for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
            {
                ResearchAnalystReport.Breakout checkBreakout = this.BreakoutList[breakoutCounter];
                if (checkBreakout.ResearchAnalystReportBreakoutID == researchAnalystReportBreakoutID)
                {
                    reportBreakout = checkBreakout;
                    break;
                }
            }

            return reportBreakout;
        }
        public ResearchAnalystReport.Project FindReportBreakoutProject(ResearchAnalystReport.Breakout reportBreakout, int projectID)
        {
            ResearchAnalystReport.Project reportProject = new ResearchAnalystReport.Project();

            for (int projectCounter = 0; projectCounter < reportBreakout.ProjectList.Length; projectCounter++)
            {
                ResearchAnalystReport.Project checkProject = reportBreakout.ProjectList[projectCounter];
                if (checkProject.ProjectID == projectID)
                {
                    reportProject = checkProject;
                    break;
                }
            }

            return reportProject;
        }
        public ResearchAnalystReport.SpinOption FindReportFinalSpinOption(int researchAnalystReportSpinOptionID, int stationID)
        {
            ResearchAnalystReport.SpinOption reportSpinOption = new SpinOption();

            for (int spinOptionCounter = 0; spinOptionCounter < this.FinalSpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption checkSpinOption = this.FinalSpinOptionList[spinOptionCounter];
                if ((checkSpinOption.ResearchAnalystReportSpinOptionID == researchAnalystReportSpinOptionID) && (checkSpinOption.StationID == stationID))
                {
                    reportSpinOption = checkSpinOption;
                    break;
                }
            }

            return reportSpinOption;
        }
        public ResearchAnalystReport.SpinOption FindReportSpinOption(int researchAnalystReportSpinOptionID)
        {
            ResearchAnalystReport.SpinOption reportSpinOption = new SpinOption();

            for (int spinOptionCounter = 0; spinOptionCounter < this.SpinOptionList.Length; spinOptionCounter++)
            {
                ResearchAnalystReport.SpinOption checkSpinOption = this.SpinOptionList[spinOptionCounter];
                if (checkSpinOption.ResearchAnalystReportSpinOptionID == researchAnalystReportSpinOptionID)
                {
                    reportSpinOption = checkSpinOption;
                    break;
                }
            }

            return reportSpinOption;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        /* Other */
        /************************************************************************************************/

        public static CMM.Breakout[] BreakoutMapBreakoutList(int researchAnalystReportID, int stationID)
        {
            //dion_delete - might not need this anumore
            string localFunction = "researchAnalystReport.BreakoutMapBreakoutList";
            CMM.Breakout[] list = new CMM.Breakout[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-breakout-map-breakout-list");
                data.AddParam("@researchAnalystReportID", researchAnalystReportID);
                data.AddParam("@stationID", stationID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Breakout[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Breakout();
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

        public static CMM.Breakout[] BreakoutMapBreakoutListByProjectID(int projectID)
        {
            string localFunction = "researchAnalystReport.BreakoutMapBreakoutListByProjectID";
            CMM.Breakout[] list = new CMM.Breakout[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-breakout-map-breakout-list-by-projectid");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Breakout[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Breakout();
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
        public DropDownData[] ProjectTypeDropDown(bool showAllOption = true)
        {
            ProjectType[] tempProjectTypeList = null;

            if (this.ProjectsAutoGenerate)
            {
                int optionCounter = -1;

                tempProjectTypeList = new ProjectType[10];
                for (int counter = 0; counter < tempProjectTypeList.Length; counter++)
                {
                    tempProjectTypeList[counter] = new ProjectType();
                }

                bool allowCallout = Functions.cmm_cbool(GlobalSettings.GetValue(165));
                bool allowOMT = Functions.cmm_cbool(GlobalSettings.GetValue(166));
                bool allowConsolidatedCallout = Functions.cmm_cbool(GlobalSettings.GetValue(161));
                bool allowConsolidatedOMT = Functions.cmm_cbool(GlobalSettings.GetValue(162));
                bool allowCustomConsolidatedCallout = Functions.cmm_cbool(GlobalSettings.GetValue(163));
                bool allowCustomConsolidatedOMT = Functions.cmm_cbool(GlobalSettings.GetValue(164));

                //figure out how many options
                if ((allowCallout) && (this.ProjectsProjectTypeCallout))
                {
                    optionCounter++;
                    tempProjectTypeList[optionCounter] = new ProjectType(CMM.Globals.CALLOUT);
                }
                if ((allowOMT) && (this.ProjectsProjectTypeOMT))
                {
                    optionCounter++;
                    tempProjectTypeList[optionCounter] = new ProjectType(CMM.Globals.OMT);
                }
                if ((allowConsolidatedCallout) && (this.ProjectsProjectTypeConsolidatedCallout))
                {
                    optionCounter++;
                    tempProjectTypeList[optionCounter] = new ProjectType(CMM.Globals.CONSOLIDATED_CALLOUT);
                }
                if ((allowConsolidatedOMT)  && (this.ProjectsProjectTypeConsolidatedOMT))
                {
                    optionCounter++;
                    tempProjectTypeList[optionCounter] = new ProjectType(CMM.Globals.CONSOLIDATED_OMT);
                }
               

                tempProjectTypeList = Array.FindAll(tempProjectTypeList, x => x.ProjectTypeID > 0);

            }
            else
            {
                tempProjectTypeList = GetProjectTypeList(this.ResearchAnalystReportID);
            }


            CMM.ProjectType[] finalProjectTypeList = null;

            if (showAllOption)
            {
                finalProjectTypeList = new ProjectType[tempProjectTypeList.Length + 1];

                int rowCounter = -1;

                rowCounter++;
                finalProjectTypeList[rowCounter] = new CMM.ProjectType();
                finalProjectTypeList[rowCounter].ProjectTypeID = 0;
                finalProjectTypeList[rowCounter].ProjectTypeName = "All";

                for (int counter = 0; counter < tempProjectTypeList.Length; counter++)
                {
                    CMM.ProjectType projectType = tempProjectTypeList[counter];
                    rowCounter++;
                    finalProjectTypeList[rowCounter] = new CMM.ProjectType();
                    finalProjectTypeList[rowCounter].ProjectTypeID = projectType.ProjectTypeID;
                    finalProjectTypeList[rowCounter].ProjectTypeName = projectType.ProjectTypeName;

                }
            }

            else
            {
                finalProjectTypeList = tempProjectTypeList;

            }

            DropDownData[] dropDownList = CMM.ProjectType.DropDownList(finalProjectTypeList);
            


            return dropDownList;
        }
        public static CMM.ProjectType[] GetProjectTypeList(int researchAnalystReportID)
        {
            string localFunction = "researchAnalystReport.BreakoutMapBreakoutList";
            CMM.ProjectType[] list = new CMM.ProjectType[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type","research-analyst-report-project-type-list");
                data.AddParam("@researchAnalystReportID", researchAnalystReportID);
                dt = data.GetData(true, localFunction);
                list = new CMM.ProjectType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.ProjectType();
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
        public void RemoveSongsWithOutBreakout()
        {
            if (!this.RemoveSongsWithNoScores)
            {
                return;
            }
                try
            {

                //use the main station
                //now let's load the scores we need for the Most Recent and the Average Breakotus
                for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = this.UniqueSongList[songCounter];
                    npgSong.ValidRecord = false;
                    
                    //loop through all the breakouts
                    for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                    {
                        ResearchAnalystReport.Breakout sideBySideLogBreakout = this.BreakoutList[breakoutCounter];

                        //need to loop through the projects to keep things in order
                        for (int breakoutProjectCounter = 0; breakoutProjectCounter < sideBySideLogBreakout.ProjectList.Length; breakoutProjectCounter++)
                        {
                            CMM.ResearchAnalystReport.Project breakoutProject = sideBySideLogBreakout.ProjectList[breakoutProjectCounter];
                            NPG.Song[] breakoutProjectSongList = breakoutProject.SongList;

                            NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(breakoutProjectSongList, npgSong.MediabaseSongID);
                            if (breakoutProjectSong.SongScore >= 0)
                            {
                                npgSong.ValidRecord = true;
                            }
                        }
                    }

                    
                }

                //get only the songs that are valid
                this.UniqueSongList = Array.FindAll(this.UniqueSongList, x => x.ValidRecord == true);

                //now loop through all the airplay logs
                for (int airplayCounter = 0; airplayCounter < this.AirplayLogs.Length; airplayCounter++)
                {
                    ResearchAnalystReport.AirplayLog reportAirplayLog = this.AirplayLogs[airplayCounter];
                    for (int airplayStationCounter = 0; airplayStationCounter < reportAirplayLog.StationList.Length; airplayStationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation reportAirplayLogStation = reportAirplayLog.StationList[airplayStationCounter];

                        for (int logCounter = 0; logCounter < reportAirplayLogStation.DailyLog.Length; logCounter++)
                        {
                            CMM.MediabaseAirPlayLogs airPlayLog = reportAirplayLogStation.DailyLog[logCounter];

                            
                            airPlayLog.ValidRecord = false;

                            for (int songCounter = 0; songCounter < this.UniqueSongList.Length; songCounter++)
                            {
                                NPG.Song npgSong = this.UniqueSongList[songCounter];

                                if (npgSong.MediabaseSongID == airPlayLog.MediabaseSongID)
                                {
                                    airPlayLog.ValidRecord = true;
                                    break;
                                }
                            }
                        }
                        reportAirplayLogStation.DailyLog = Array.FindAll(reportAirplayLogStation.DailyLog, x => x.ValidRecord == true);
                    }
                }                
            }
            catch 
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem removing songs without scores";
            }
        }
        public void SortProjectsByShowOrder()
        {
            try
            {
                this.ProjectList = CMM.ResearchAnalystReport.Project.SortByShowOrder(this.ProjectList);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem sorting the projects";
            }
        }
        public CMM.DropDownData[] MediabaseFormatDropDownList()
        {
            Mediabase.MediabaseFormat[] mediabaseFormatList = Mediabase.MediabaseFormat.List();           
            return Mediabase.MediabaseFormat.DropDownList(mediabaseFormatList, "-- All --");
        }
        public CMM.DropDownData[] MediabaseMarketDropDownList()
        {
            MediabaseMarket[] mediabaseMarketList = MediabaseMarket.List();
            return MediabaseMarket.DropDownList(mediabaseMarketList, "-- All Markets --");
        }
         public string GetReportStatus()
        {
            return CMM.ReportStatus.GetReportStatusName(this.ReportStatus);
        }
        public void GetFullPath()
        {
            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp();

                switch (this.ResearchAnalystReportTypeID)
                {
                    case RESEARCH_ANALYST_AIRPLAY_LOG:
                        cmmApp = new CriticalMassMediaApp(CMM.AirplayLog.CriticalMassMediaAppID);
                        folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                        Functions.DirectoryCreate(folderPath);
                        break;
                    case RESEARCH_ANALYST_REPORT_TYPE_MASHUP:
                        cmmApp = new CriticalMassMediaApp(CMM.ResearchMashup.CriticalMassMediaAppID);
                        folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                        Functions.DirectoryCreate(folderPath);
                        break;
                    case RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG:
                        cmmApp = new CriticalMassMediaApp(CMM.SideBySideLog.CriticalMassMediaAppID);
                        folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                        Functions.DirectoryCreate(folderPath);                         
                        break;
                    case RESEARCH_ANALYST_SONG_ROTATION_TRACKER:
                        cmmApp = new CriticalMassMediaApp(CMM.SongRotationTracker.CriticalMassMediaAppID);
                        folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                        Functions.DirectoryCreate(folderPath);
                        break;
                  
                    default:
                        folderPath += "misc\\";
                        break;
                }

                folderPath += this.ResearchAnalystReportID + "\\";
                Functions.DirectoryCreate(folderPath);

                string fileName = Functions.CleanFileName(this.ReportName);
                string timeStamp = Functions.DateTimeStamp(true);
                fileName += "_" + timeStamp;
                fileName += ".xlsx";

                this.FileName = fileName;
                this.FullFilePath = folderPath + this.FileName;

                Functions.FileRemove(this.FullFilePath);
            }
            catch
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = "There was a problem creating the folder structure";
            }
            

        }
         public string DownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON, string linkCaption = "icon")
        {
            string link = "";

            if ((this.PersonnelFileDownloadID > 0) && (this.ReportStatus == CMM.ReportStatus.REPORT_STATUS_DOWNLOAD))
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, linkCaption);
            }

            return link;
        }
        public int SetDefaultFormat()
        {
            int mediabaseformatID = 0;

            this.LoadStations();

            if (this.StationList.Length > 0)
            {
                ResearchAnalystReport.Station reportStation = this.StationList[0];
                CMM.Station cmmStation = new CMM.Station(reportStation.StationID);
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);

                mediabaseformatID = mediabaseStation.MediabaseFormatID;
                this.Update("MediabaseFormatIDGRC", mediabaseformatID);

            }
          

            return mediabaseformatID;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CMM.Station[] AvailableStationList(bool allowCallout, bool allowOMT, bool allowConsolidatedCallout, bool allowConsolidatedOMT,bool allowCustomConsolidatedCallout, bool allowCustomConsolidatedOMT)
        {                     
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Station[] theList = null;
            string localFunction = "ResarchAnalystReport.AvailableStationList";
            int counter = 0;

            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-available-station-list");
                data.AddParam("@AllowCallout", Functions.CBoolToNumber(allowCallout));
                data.AddParam("@AllowOMT", Functions.CBoolToNumber(allowOMT));
                data.AddParam("@AllowConsolidatedCallout", Functions.CBoolToNumber(allowConsolidatedCallout));
                data.AddParam("@AllowConsolidatedOMT", Functions.CBoolToNumber(allowConsolidatedOMT));
                dt = data.GetData(true, localFunction);
                theList = new CMM.Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMM.Station();
                    theList[counter].LoadRecord(row);
                    theList[counter].OwnerInformation.LoadRecord(row);
                    theList[counter].FormatInformation.LoadRecord(row);
                    theList[counter].MarketInformation.LoadRecord(row);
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

            return theList;

        }

        


        /************************************************************************************************/
        public CMM.Station[] AvailableStationList(int mediabaseFormatID, int marketRank, bool iHeartMediaOnly, bool researchDataOnly, string stationSearch, bool allowCallout = true, bool allowOMT = true, bool allowConsolidatedCallout = false, bool allowConsolidatedOMT = false, bool allowCustomConsolidatedCallout = false, bool allowCustomConsolidatedOMT = false)
        {
            //get the ALL Available stations based on the projects allowed
            CMM.Station[] stationList = AvailableStationList(allowCallout, allowOMT, allowConsolidatedCallout, allowConsolidatedOMT, allowCustomConsolidatedCallout, allowCustomConsolidatedCallout);

            CMM.Mediabase.MediabaseStation[] mediabaseStationList = CMM.Mediabase.MediabaseStation.List();
            CMM.Mediabase.MediabaseFormat[] mediabaseFormatList = CMM.Mediabase.MediabaseFormat.List();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                CMM.Mediabase.MediabaseStation mediabaseStation = CMM.Mediabase.MediabaseStation.Find(mediabaseStationList, cmmStation.MediabaseStationID);
                CMM.Mediabase.MediabaseFormat mediabaseFormat = CMM.Mediabase.MediabaseFormat.FindByID(mediabaseFormatList, mediabaseStation.MediabaseFormatID);
                cmmStation.MediabaseFormatInformation = mediabaseFormat;

                CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmStation.MarketInformation.NielsenMarketID);
                cmmStation.NielsenMarketInformation = nielsenMarket;
            }

            if (!string.IsNullOrEmpty(stationSearch))
            {
                stationSearch = Functions.LowerCase(stationSearch);
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station station = stationList[stationCounter];
                    station.ValidRecord = false;

                    if (Functions.cmm_stringExists(Functions.LowerCase(station.StationName), stationSearch))
                    {
                        station.ValidRecord = true;
                    }

                    if (Functions.cmm_stringExists(Functions.LowerCase(station.MarketInformation.MarketName), Functions.LowerCase(stationSearch)))
                    {
                        station.ValidRecord = true;
                    }

                    if (Functions.cmm_stringExists(Functions.LowerCase(station.OwnerInformation.OwnerName), Functions.LowerCase(stationSearch)))
                    {
                        station.ValidRecord = true;
                    }

                    if (Functions.cmm_stringExists(Functions.LowerCase(station.FormatInformation.FormatName), Functions.LowerCase(stationSearch)))
                    {
                        station.ValidRecord = true;
                    }
                }
                //get rid of the market rank = 0
                stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            }
            else
            {
                //mediabase format
                if (mediabaseFormatID > 0)
                {
                    stationList = CMM.Station.RemoveNonMediabaseFormat(stationList, mediabaseFormatID);
                }

                //iHeartMediaOnly
                if (iHeartMediaOnly)
                {
                    stationList = CMM.Station.FilterIHeartMediaOnly(stationList);
                }

                //researchDataOnly
                if (researchDataOnly)
                {
                    stationList = CMM.Station.RemoveStationsWithNoResearch(stationList);
                }

                if (marketRank > 0)
                {
                   stationList = Array.FindAll(stationList, x => x.NielsenMarketInformation.NielsenMarketRank <= marketRank);
                }
            }
           
            ResearchAnalystReport.Station[] otherStationList = ResearchAnalystReport.Station.List(this.ResearchAnalystReportID);
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station station = stationList[stationCounter];
                station.ValidRecord = true;

                //now let's get the competitor station list and make sure those stations don't show
                for (int competitorCounter = 0; competitorCounter < otherStationList.Length; competitorCounter++)
                {
                    ResearchAnalystReport.Station competitor = otherStationList[competitorCounter];
                    if (competitor.StationID == station.StationID)
                    {
                        station.ValidRecord = false;
                    }
                }
            }
            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);



            

            //update the settings
            this.StationSettingsUpdate();


            //return the list
            return stationList;
        }

        public static int StationAdd(int researchAnalystReportID, int stationID, bool reOrder = true)
        {
            ResearchAnalystReport researchAnalystReport = new ResearchAnalystReport(researchAnalystReportID);


            ResearchAnalystReport.Station reportStation = new Station();
            reportStation.ResearchAnalystReportID = researchAnalystReportID;
            reportStation.StationID = stationID;
            reportStation.Add();

            if (researchAnalystReport.ResearchAnalystReportTypeID == ResearchAnalystReport.RESEARCH_ANALYST_REPORT_TYPE_SIDE_BY_SIDE_LOG)
            {
                reportStation.Update("ShowTAA",1);
            }

            if (reOrder)
            {
                ResearchAnalystReport.Station.ReOrder(researchAnalystReportID);
            }
            return reportStation.ResearchAnalystReportStationID;
        }
        public static void StationAddBulk(int researchAnalystReportID, string stationList)
        {
            string[] stationArray = Functions.Split(stationList);

            int showOrder = 255;

            for (int counter = 0; counter < stationArray.Length; counter++)
            {
                int stationID = Functions.cmm_cint(stationArray[counter]);
                if (stationID > 0)
                {
                    showOrder++;
                    int researchAnalystReportStationID = StationAdd(researchAnalystReportID, stationID, false);
                    CMM.ResearchAnalystReport.Station.Update(researchAnalystReportStationID, "ShowOrder", showOrder++);
                }
            }

            ResearchAnalystReport.Station.ReOrder(researchAnalystReportID);
        }
        public static void StationRemove(int researchAnalystReportStationID)
        {
            ResearchAnalystReport.Station.Remove(researchAnalystReportStationID);
        }
        public static void StationRemove(int researchAnalystReportID, int researchAnalystReportStationID)
        {
            ResearchAnalystReport.Station.Remove(researchAnalystReportStationID);
            ResearchAnalystReport.Station.ReOrder(researchAnalystReportID);

        }
        public static void StationRemoveBulk(string stationList)
        {
            string[] stationArray = Functions.Split(stationList);

            for (int counter = 0; counter < stationArray.Length; counter++)
            {
                int researchAnalystReportStationID = Functions.cmm_cint(stationArray[counter]);
                if (researchAnalystReportStationID > 0)
                {
                    StationRemove(researchAnalystReportStationID);
                }
            }

        }

       
        public static void StationRemoveBulk(int researchAnalystReportID, string stationList)
        {
            StationRemoveBulk(stationList);
           
            ResearchAnalystReport.Station.ReOrder(researchAnalystReportID);
        }

        public static void GSelectorRemove(int researchAnalystReportGSelectorID)
        {
            ResearchAnalystReport.GSelector.Remove(researchAnalystReportGSelectorID);
        }
        public static void GSelectorRemoveBulk(int researchAnalystReportID, string gSelecctorList)
        {
            GSelectorRemoveBulk(gSelecctorList);            
        }
        public static void GSelectorRemoveBulk(string gSelecctorList)
        {
            string[] gSelectorArray = Functions.Split(gSelecctorList);

            for (int counter = 0; counter < gSelectorArray.Length; counter++)
            {
                int researchAnalystReportGSelectorID = Functions.cmm_cint(gSelectorArray[counter]);
                if (researchAnalystReportGSelectorID > 0)
                {
                    GSelectorRemove(researchAnalystReportGSelectorID);
                }
            }

        }
        public void StationSettingsUpdate()
        {
            this.Update("StationSettingHeartMediaOnly", Functions.FormDataNumber("StationSettingHeartMediaOnly"));

            int marketRank = Functions.FormDataNumber("StationSettingMarketRank");
            if (marketRank > 255)
            {
                marketRank = 255;
            }
            this.Update("StationSettingMarketRank", marketRank);
            this.Update("StationSettingMediabaseFormatID", Functions.FormDataNumber("StationSettingMediabaseFormatID"));
            this.Update("StationSettingResearchDataOnly", Functions.FormDataNumber("StationSettingResearchDataOnly"));
        }
        /************************************************************************************************/

        /************************************************************************************************/
        
        /************************************************************************************************/

        /************************************************************************************************/
        public static void BreakoutAdd(int researchAnalystReportID, int breakoutScaleID, int defaultProjectTypeID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-breakout-add");
                data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                data.AddParam("@BreakoutScaleID", breakoutScaleID);
                data.AddParam("@ProjectTypeID", defaultProjectTypeID);
                data.Execute();

            }
            catch (Exception ex)
            {
                CMM.Functions.cmm_write(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            ResearchAnalystReport.Breakout.ReOrder(researchAnalystReportID);
        }
        public static void BreakoutAddBulk(int researchAnalystReportID, string breakoutScaleList, int defaultProjectTypeID = 0)
        {
            string[] breakoutScaleArray = Functions.Split(breakoutScaleList);

            for (int counter = 0; counter < breakoutScaleArray.Length; counter++)
            {
                int breakoutScaleID = Functions.cmm_cint(breakoutScaleArray[counter]);
                if (breakoutScaleID > 0)
                {
                    BreakoutAdd(researchAnalystReportID, breakoutScaleID, defaultProjectTypeID);
                }
            }
        }
        public static void BreakoutRemove(int researchAnalystReportBreakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-breakout-remove");
                data.AddParam("@ResearchAnalystReportBreakoutID", researchAnalystReportBreakoutID);
                data.Execute();

            }
            finally
            {
                data.Dispose();
            }
        }
        public static void BreakoutRemoveBulk(string researchAnalystReportBreakoutList)
        {
            string[] breakoutArray = Functions.Split(researchAnalystReportBreakoutList);

            for (int counter = 0; counter < breakoutArray.Length; counter++)
            {
                int researchAnalystReportBreakoutID = Functions.cmm_cint(breakoutArray[counter]);
                if (researchAnalystReportBreakoutID > 0)
                {
                    BreakoutRemove(researchAnalystReportBreakoutID);
                }
            }


        }
        public void BreakoutRemoveAll()
        {
            this.LoadBreakouts();
            for (int counter = 0; counter < this.BreakoutList.Length; counter++)
            {
                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[counter];

                ResearchAnalystReport.BreakoutRemove(reportBreakout.ResearchAnalystReportBreakoutID);
                
            }
        }
        public void BreakoutRemoveAllByStation(int stationID)
        {
            this.LoadBreakoutsByStation(stationID);
            for (int counter = 0; counter < this.BreakoutList.Length; counter++)
            {
                ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[counter];

                ResearchAnalystReport.BreakoutRemove(reportBreakout.ResearchAnalystReportBreakoutID);               
            }
        }

        public static void BreakoutUpdateBulk()
        {
            //get the id
            string researchAnalystReportBreakoutList = CMM.Functions.FormData("ResearchAnalystReportBreakoutID");
            string[] researchAnalystReportBreakoutArray = Functions.Split(researchAnalystReportBreakoutList);

            for (int counter = 0; counter < researchAnalystReportBreakoutArray.Length; counter++)
            {
                int researchAnalystReportBreakoutID = Functions.cmm_cint(researchAnalystReportBreakoutArray[counter]);
                if (researchAnalystReportBreakoutID > 0)
                {
                    CMM.ResearchAnalystReport.Breakout reportBreakout = new Breakout(researchAnalystReportBreakoutID);
                    int stationID = CMM.Functions.FormDataNumber("StationID" + researchAnalystReportBreakoutID);
                    int columnType = CMM.Functions.FormDataNumber("ColumnType" + researchAnalystReportBreakoutID);

                    reportBreakout.Update("ShowAverageLastReports", CMM.Functions.FormDataNumber("ShowAverageLastReports" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ShowAverageLastReportsRank", CMM.Functions.FormDataNumber("ShowAverageLastReportsRank" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("AverageMinimumStationsRequired", CMM.Functions.FormDataNumber("AverageMinimumStationsRequired" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ColorFormatQuintile", CMM.Functions.FormDataNumber("ColorFormatQuintile" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("QuintileRollup", CMM.Functions.FormDataNumber("QuintileRollup" + researchAnalystReportBreakoutID));


                    reportBreakout.Update("ShowTestCounts", CMM.Functions.FormDataNumber("ShowTestCounts" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ProjectTypeID", CMM.Functions.FormDataNumber("ProjectTypeID" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("MinTestsRequired", CMM.Functions.FormDataNumber("MinTestsRequired" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ColumnType", columnType);

                    if (columnType == CMM.ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE)
                    {
                        stationID = 0;

                    }
                    reportBreakout.Update("StationID", stationID);                    
                }
            }
        }

        public static void GSelectorUpdateBulk()
        {
            //get the id
            string researchAnalystReportGSselectorList = CMM.Functions.FormData("ResearchAnalystReportGSelectorID");
            string[] researchAnalystReportGSelectorArray = Functions.Split(researchAnalystReportGSselectorList);

            for (int counter = 0; counter < researchAnalystReportGSelectorArray.Length; counter++)
            {
                int researchAnalystReportGSelectorID = Functions.cmm_cint(researchAnalystReportGSelectorArray[counter]);
                if (researchAnalystReportGSelectorID > 0)
                {
                    CMM.ResearchAnalystReport.GSelector reportGSelector = new GSelector(researchAnalystReportGSelectorID);

                    reportGSelector.Update("ShowCategory", CMM.Functions.FormDataNumber("ShowCategory_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowTempo", CMM.Functions.FormDataNumber("ShowTempo_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowMood", CMM.Functions.FormDataNumber("ShowMood_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowEnergy", CMM.Functions.FormDataNumber("ShowEnergy_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowSoundCode", CMM.Functions.FormDataNumber("ShowSoundCode_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowTheme", CMM.Functions.FormDataNumber("ShowTheme_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowContent", CMM.Functions.FormDataNumber("ShowContent_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowGenre", CMM.Functions.FormDataNumber("ShowGenre_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowMusicPointID", CMM.Functions.FormDataNumber("ShowMusicPointID_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("ShowScheduleLog", CMM.Functions.FormDataNumber("ShowScheduleLog_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("CreateTabLog", CMM.Functions.FormDataNumber("CreateTabLog_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("GroupByField", CMM.Functions.FormDataNumber("GroupByField_" + researchAnalystReportGSelectorID));
                    reportGSelector.Update("HighlightChanges", CMM.Functions.FormDataNumber("HighlightChanges_" + researchAnalystReportGSelectorID));


                    int mostRecentWeeks = CMM.Functions.FormDataNumber("MostRecentWeeks_" + researchAnalystReportGSelectorID);
                    if (mostRecentWeeks == 0)
                    {
                        mostRecentWeeks = 1;                        
                    }
                    reportGSelector.Update("MostRecentWeeks", mostRecentWeeks);


                }
            }
        }
        public static void SideBySideLogBreakoutUpdateBulk()
        {

            //get the id
            string researchAnalystReportBreakoutList = CMM.Functions.FormData("ResearchAnalystReportBreakoutID");
            string[] researchAnalystReportBreakoutArray = Functions.Split(researchAnalystReportBreakoutList);

            int showOrder = 0;
            for (int counter = 0; counter < researchAnalystReportBreakoutArray.Length; counter++)
            {
                int researchAnalystReportBreakoutID = Functions.cmm_cint(researchAnalystReportBreakoutArray[counter]);
                if (researchAnalystReportBreakoutID > 0)
                {
                    CMM.ResearchAnalystReport.Breakout reportBreakout = new Breakout(researchAnalystReportBreakoutID);

                    showOrder++;
                    reportBreakout.Update("ShowOrder", showOrder);

                    int stationID = CMM.Functions.FormDataNumber("StationID" + researchAnalystReportBreakoutID);
                    reportBreakout.Update("StationID", stationID);
                    reportBreakout.Update("ProjectTypeID", CMM.Functions.FormDataNumber("ProjectTypeID" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ColumnType", CMM.Functions.FormDataNumber("ColumnType" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("ShowAverageLastReports", CMM.Functions.FormDataNumber("ShowAverageLastReports" + researchAnalystReportBreakoutID));
                    reportBreakout.Update("MinTestsRequired", CMM.Functions.FormDataNumber("MinTestsRequired" + researchAnalystReportBreakoutID));                   
                }
            }
        }
        public CMM.BreakoutScale[] AvailableBreakoutList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.BreakoutScale[] breakoutScaleList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReport.AvailableBreakoutList()";

            if (this.ProjectsAutoGenerate)
            {
                this.ProjectsAutoPickProjects();
            }
            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-breakout-available-list");
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                dt = data.GetData(true, localFunction);
                breakoutScaleList = new CMM.BreakoutScale[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    breakoutScaleList[counter] = new CMM.BreakoutScale();
                    breakoutScaleList[counter].LoadRecord(row);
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

            //let's filter out the records we don't want
            for (int breakoutCounter = 0; breakoutCounter < breakoutScaleList.Length; breakoutCounter++)
            {
                CMM.BreakoutScale breakout = breakoutScaleList[breakoutCounter];
                breakout.FilterRecord = false;

                if ((breakout.BreakoutScaleNameID == 1) && (this.BreakoutScale1UNF))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 2) && (this.BreakoutScale2NEG))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 3) && (this.BreakoutScale3DDL))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 4) && (this.BreakoutScale4NOP))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 5) && (this.BreakoutScale5LIK))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 6) && (this.BreakoutScale6FAV))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 7) && (this.BreakoutScale7POP))
                {
                    breakout.FilterRecord = true;
                }

                if ((breakout.BreakoutScaleNameID == 8) && (this.BreakoutScale8PTL))
                {
                    breakout.FilterRecord = true;
                }
                if ((breakout.BreakoutScaleNameID == 9) && (this.BreakoutScale9POP2))
                {
                    breakout.FilterRecord = true;
                }
            }

            //remove the station
            breakoutScaleList = Array.FindAll(breakoutScaleList, x => x.FilterRecord == true);


            //get a list of all the different project counts
            ResearchAnalystReport.Breakout.ProjectCount[] projectCountList = ResearchAnalystReport.Breakout.ProjectCount.List(this.ResearchAnalystReportID);

            //get pojrect counts
            for (int breakoutCounter = 0; breakoutCounter < breakoutScaleList.Length; breakoutCounter++)
            {
                CMM.BreakoutScale breakout = breakoutScaleList[breakoutCounter];
                for (int projectCounter = 0; projectCounter < projectCountList.Length; projectCounter++)
                {
                    ResearchAnalystReport.Breakout.ProjectCount record = projectCountList[projectCounter];
                    if (breakout.BreakoutScaleID == record.BreakoutScaleID)
                    {
                        switch (record.ProjectTypeID)
                        {
                            case 4: //callout
                                breakout.NumCalloutProjects++;
                                break;
                            case 103://omt
                                breakout.NumOMTProjects++;
                                break;
                        }
                    }
                }
            }

            return breakoutScaleList;
        }
        public static void BreakoutScaleUpdate()
        {
            int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);

            report.Update("BreakoutScale1UNF", CMM.Functions.FormDataNumber("BreakoutScale1UNF"));
            report.Update("BreakoutScale2NEG", CMM.Functions.FormDataNumber("BreakoutScale2NEG"));
            report.Update("BreakoutScale3DDL", CMM.Functions.FormDataNumber("BreakoutScale3DDL"));
            report.Update("BreakoutScale4NOP", CMM.Functions.FormDataNumber("BreakoutScale4NOP"));
            report.Update("BreakoutScale5LIK", CMM.Functions.FormDataNumber("BreakoutScale5LIK"));
            report.Update("BreakoutScale6FAV", CMM.Functions.FormDataNumber("BreakoutScale6FAV"));
            report.Update("BreakoutScale7POP", CMM.Functions.FormDataNumber("BreakoutScale7POP"));
            report.Update("BreakoutScale8PTL", CMM.Functions.FormDataNumber("BreakoutScale8PTL"));
            report.Update("BreakoutScale9POP2", CMM.Functions.FormDataNumber("BreakoutScale9POP2"));


        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static string SpinOptionAdd(int researchAnalystReportID)
        {
            //the kind of option (6am-Mid), pre-built, custom
            int spinDayPartOption = CMM.Functions.FormDataNumber("SpinDayPartOption");

            int spinDateRangeOption = CMM.Functions.FormDataNumber("SpinDateRangeOption");
            string spinStartDate = CMM.Functions.FormDataDate("SpinsStartDate");
            string spinEndDate = CMM.Functions.FormDataDate("SpinsEndDate");
            string spinLastDate = CMM.Functions.FormDataDate("SpinsLastDate");
            int spinLastNumDays = CMM.Functions.FormDataNumber("spinLastNumDays");
            bool dp1 = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinDP1"));
            bool dp2 = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinDP2"));
            bool dp3 = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinDP3"));
            bool dp4 = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinDP4"));
            bool dp5 = CMM.Functions.cmm_cbool(CMM.Functions.FormData("SpinDP5"));  //DION - conver cbool(formData  to FormDataBoool
            bool monday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Monday"));
            bool tuesday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Tuesday"));
            bool wednesday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Wednesday"));
            bool thursday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Thursday"));
            bool friday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Friday"));
            bool saturday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Saturday"));
            bool sunday = CMM.Functions.cmm_cbool(CMM.Functions.FormData("Sunday"));
            int stationID = CMM.Functions.FormDataNumber("AddSpinOptionStationID");
            bool excludeWeekends = CMM.Functions.FormDataBool("ExcludeWeekends");
            int spinCountDayPartID = 0;


            
            if (spinDateRangeOption == 0)
            {
                return JSON.jsonWrite(false, "You need to select a Spin Date Range");
            }
            if (spinDayPartOption == 0)
            {
                return JSON.jsonWrite(false, "You need to select a Daypart Option");
            }

            if (spinDayPartOption == 5) //prebuilt
            {
                spinCountDayPartID = CMM.Functions.FormDataNumber("SpinCountDayPartID");
            }

            if (spinDateRangeOption == ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE)
            {
                if ((string.IsNullOrEmpty(spinStartDate)) || (string.IsNullOrEmpty(spinEndDate)))
                {
                    return JSON.jsonWrite(false, "You need to enter a valid date range");
                }

                //if the second date is before the 1st one, switch
                if (Functions.cmm_dateDiff(spinStartDate, spinEndDate, "d") > 1)
                {
                    string tempDate = spinEndDate;
                    spinEndDate = spinStartDate;
                    spinStartDate = tempDate;
                }
            }

            if (spinDayPartOption == ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM)
            {
                if ((!dp1) && (!dp2) && (!dp3) && (!dp4) && (!dp5))
                {
                    return JSON.jsonWrite(false, "You need to enter select at least 1 Daypart");
                }

                switch (spinDateRangeOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                        if ((!monday) && (!tuesday) && (!wednesday) && (!thursday) && (!friday) && (!saturday) && (!sunday))
                        {
                            return JSON.jsonWrite(false, "You need to select at least one day of the week");

                        }
                        break;

                    }
                

                   
            }

            
            ResearchAnalystReport.SpinOption addSpinOption = new SpinOption();
            addSpinOption.ResearchAnalystReportID = researchAnalystReportID;
            addSpinOption.Add();
            addSpinOption.Update("StationID", stationID);
            addSpinOption.Update("spinDayPartOption", spinDayPartOption);
            addSpinOption.Update("SpinDateRangeOption", spinDateRangeOption);
            switch (spinDateRangeOption)
            {
                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                    addSpinOption.Update("SpinStartDate", spinStartDate);
                    addSpinOption.Update("SpinEndDate", spinEndDate);
                    break;
                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                    addSpinOption.Update("SpinLastNumDays", spinLastNumDays);
                    break;
                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                    addSpinOption.Update("ShowNumStations", false);
                    addSpinOption.Update("IncludeInSongList", 0);
                    break;
                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                    addSpinOption.Update("IncludeInSongList", 0);
                    break;
                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                    addSpinOption.Update("SpinEndDate", spinLastDate);
                    break;

            }


            addSpinOption.Update("spinCountDayPartID", spinCountDayPartID);
            switch (spinDayPartOption)
            {
                case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                    addSpinOption.Update("DP1", Functions.CBoolToNumber(dp1));
                    addSpinOption.Update("DP2", Functions.CBoolToNumber(dp2));
                    addSpinOption.Update("DP3", Functions.CBoolToNumber(dp3));
                    addSpinOption.Update("DP4", Functions.CBoolToNumber(dp4));
                    addSpinOption.Update("DP5", Functions.CBoolToNumber(dp5));
                    addSpinOption.Update("Monday", monday);
                    addSpinOption.Update("Tuesday", tuesday);
                    addSpinOption.Update("Wednesday", wednesday);
                    addSpinOption.Update("Thursday", thursday);
                    addSpinOption.Update("Friday", friday);
                    addSpinOption.Update("Saturday", saturday);
                    addSpinOption.Update("Sunday", sunday);

                    string customName = Functions.FormData("CustomDaypartName");
                    if (!string.IsNullOrEmpty(customName))
                    {
                        addSpinOption.Update("CustomDaypartName", customName);

                    }

                    break;
                case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                    break;
                default:
                    if (excludeWeekends)
                    {
                        addSpinOption.Update("ExcludeWeekends", excludeWeekends);

                    }
                    break;

            }
            

            

            return JSON.jsonWrite(true, "success");


        }
        public static void SpinOptionRemove(int researchAnalystReportSpinOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-report-spin-option-remove");
                data.AddParam("@ResearchAnalystReportSpinOptionID", researchAnalystReportSpinOptionID);
                data.Execute();

            }
            finally
            {
                data.Dispose();
            }
        }
        public static void SpinOptionRemoveBulk(string researchAnalystReportSpinOptionList)
        {
            string[] spinOptionArray = Functions.Split(researchAnalystReportSpinOptionList);

            for (int counter = 0; counter < spinOptionArray.Length; counter++)
            {
                int researchAnalystReportSpinOptionID = Functions.cmm_cint(spinOptionArray[counter]);
                if (researchAnalystReportSpinOptionID > 0)
                {
                    SpinOptionRemove(researchAnalystReportSpinOptionID);
                }
            }
        }

        
        public void SpinOptionRemoveAll()
        {
            this.LoadSpinOptions();

            for (int spinCounter = 0; spinCounter < this.SpinOptionList.Length; spinCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinCounter];
                ResearchAnalystReport.SpinOptionRemove(spinOption.ResearchAnalystReportSpinOptionID);
            }
        }
        public void SpinOptionRemoveAllByStation(int stationID)
        {
            this.LoadSpinOptionsByStation(stationID);

            for (int spinCounter = 0; spinCounter < this.SpinOptionList.Length; spinCounter++)
            {
                ResearchAnalystReport.SpinOption spinOption = this.SpinOptionList[spinCounter];
                ResearchAnalystReport.SpinOptionRemove(spinOption.ResearchAnalystReportSpinOptionID);
            }
        }
        public static void SpinOptionUpdateBulk()
        {
            //get the id
            string researchAnalystReportSpinOptionList = CMM.Functions.FormData("ResearchAnalystReportSpinOptionID");

            string[] researchAnalystReportSpinOptionArray = Functions.Split(researchAnalystReportSpinOptionList);

            for (int counter = 0; counter < researchAnalystReportSpinOptionArray.Length; counter++)
            {
                int researchAnalystReportSpinOptionID = Functions.cmm_cint(researchAnalystReportSpinOptionArray[counter]);

                if (researchAnalystReportSpinOptionID > 0)
                {
                    CMM.ResearchAnalystReport.SpinOption reportSpinOption = new SpinOption(researchAnalystReportSpinOptionID);

                    int columnType = CMM.Functions.FormDataNumber("ColumnType" + researchAnalystReportSpinOptionID);
                    reportSpinOption.Update("ColumnType", columnType);
                    reportSpinOption.Update("MinSpinsRequired", CMM.Functions.FormDataNumber("MinSpinsRequired" + researchAnalystReportSpinOptionID));
                   
                    switch (columnType)
                    {
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                            if (reportSpinOption.SpinDateRangeOption == ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE)
                            {
                                int stationID = CMM.Functions.FormDataNumber("SpinOptionStationID" + researchAnalystReportSpinOptionID);
                                reportSpinOption.Update("StationID", stationID);

                            }
                            else
                            {
                                int stationID = CMM.Functions.FormDataNumber("SpinOptionStationID" + researchAnalystReportSpinOptionID);

                                //if specific station then we don't show the number of stations
                                if (stationID > 0)
                                {
                                    reportSpinOption.Update("ShowNumStations", 0);
                                }
                                else
                                {
                                    reportSpinOption.Update("ShowNumStations", CMM.Functions.FormDataNumber("ShowNumStations" + researchAnalystReportSpinOptionID));
                                }
                                reportSpinOption.Update("ShowStationSpinsRank", CMM.Functions.FormDataNumber("ShowStationSpinsRank" + researchAnalystReportSpinOptionID));
                                reportSpinOption.Update("ShowAverageStationsSpunRank", 0);
                                reportSpinOption.Update("ShowAverageStationsAllRank", 0);
                                reportSpinOption.Update("StationID", stationID);
                            }
                           
                            break;
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                            reportSpinOption.Update("ShowAverageStationsAllRank", CMM.Functions.FormDataNumber("ShowAverageStationsAllRank" + researchAnalystReportSpinOptionID));
                            reportSpinOption.Update("ShowStationSpinsRank", 0);
                            reportSpinOption.Update("ShowAverageStationsSpunRank", 0);
                            reportSpinOption.Update("StationID", 0);
                            reportSpinOption.Update("ShowNumStations", 0);
                            break;
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                            reportSpinOption.Update("ShowAverageStationsSpunRank", CMM.Functions.FormDataNumber("ShowAverageStationsSpunRank" + researchAnalystReportSpinOptionID));
                            reportSpinOption.Update("ShowStationSpinsRank", 0);
                            reportSpinOption.Update("ShowAverageStationsAllRank", 0);
                            reportSpinOption.Update("StationID", 0);
                            reportSpinOption.Update("ShowNumStations", 0);
                            break;

                    }


                    reportSpinOption.Update("IncludeInSongList", CMM.Functions.FormDataNumber("IncludeInSongList" + researchAnalystReportSpinOptionID));
                   
                }
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        /************************************************************************************************/

        /************************************************************************************************/
        public void LoadFields()
        {
            this.FieldList = ResearchAnalystReport.Field.List(this.ResearchAnalystReportID);
        }
        public void BuildFieldList(bool loadSpinCounts = true)
        {
            bool fieldFound = false;

            try
            {
                //get default analyst fields
                ResearchAnalystField[] defaultFieldList = ResearchAnalystField.List();
                ResearchAnalystReport.Field addField = new ResearchAnalystReport.Field();
                
                //load the report fields
                #region
                this.LoadFields();

                //Load the other options
                if (this.StationList == null)
                {
                    this.LoadStations();
                }

                if(!this.AverageTAALoaded)
                {
                    this.SetStationTAADates();
                }

                if (this.BreakoutList == null)
                {
                    this.LoadBreakouts();
                }

                if (this.GSelectorList == null)
                {
                    this.LoadGSelectorOptions();

                }

                if (this.SpinOptionList == null)
                {
                    this.LoadSpinOptions();

                }

                if (this.ProjectList == null)
                {
                    this.LoadProjects();

                }
                this.AssignProjectsToBreakouts();

                this.ComputeSpinDates();

                if (this.FinalSpinOptionList == null)
                {
                    this.LoadStationSpinCounts(loadSpinCounts);
                }
                
                #endregion

                //let's look at all the default fields and see if they shoudl be removed or added
                #region
                bool addedNewField = false;
                for (int defaultCounter = 0; defaultCounter < defaultFieldList.Length; defaultCounter++)
                {
                    ResearchAnalystField defaultField = defaultFieldList[defaultCounter];
                    fieldFound = false;
                 
                    bool searchForField = false;
                    bool fieldCheckedForView = false;

                    if (defaultField.ShowColumn)
                    {
                        searchForField = true;
                        fieldCheckedForView = true;
                    }
                    else
                    {
                        switch (defaultField.ResearchAnalystFieldID)
                        {
                            case ResearchAnalystField.FIELD_GRC:
                                fieldCheckedForView = this.ShowGRC;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_GENRE:
                                fieldCheckedForView = this.ShowGenre;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_TEMPO:
                                fieldCheckedForView = this.ShowTempo;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_SONG_FIRST_MONITORED_DATE:
                                fieldCheckedForView = this.ShowFirstMonitoredDate;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_SONG_LAST_MONITORED_DATE:
                                fieldCheckedForView = this.ShowSpinsLastUpdatedDate;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_RECORD_LABEL:
                                fieldCheckedForView = this.ShowRecordLabel;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_RECORD_LABEL_GROUP:
                                fieldCheckedForView = this.ShowRecordLabelGroup;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_PEAK_CHART_POSITION:
                                fieldCheckedForView = this.ShowPeakChartPosition;
                                searchForField = true;
                                break;
                            case ResearchAnalystField.FIELD_PEAK_CHART_WEEK:
                                fieldCheckedForView = this.ShowPeakChartWeek;
                                searchForField = true;
                                break;

                        }
                    }

                    //loop through all the report fields and see if it was found
                    if (searchForField)
                    {
                        for (int reportFieldCounter = 0; reportFieldCounter < this.FieldList.Length; reportFieldCounter++)
                        {
                            ResearchAnalystReport.Field reportField = this.FieldList[reportFieldCounter];

                            if (reportField.ResearchAnalystFieldID == defaultField.ResearchAnalystFieldID)
                            {
                                fieldFound = true;

                                //if we found the field, but it's not checked to be viewed, then remove it
                                if (!fieldCheckedForView)
                                {
                                    reportField.Remove();
                                    addedNewField = true;
                                }
                                break;
                            }
                        }
                    }
                    
                    if ((!fieldFound) && (fieldCheckedForView))
                    {
                        ResearchAnalystReport.Field newField = new Field();
                        newField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                        newField.Add();

                        newField.Update("ResearchAnalystFieldID", defaultField.ResearchAnalystFieldID);
                        newField.Update("ShowOrder", defaultField.ShowOrder);
                        newField.Update("ShowColumn", true);
                        newField.Update("PrimarySort", Functions.CBoolToNumber(defaultField.PrimarySort));

                        addedNewField = true;
                    }
                }
                #endregion

                //reorder and reload only if we added new fields
                if (addedNewField)
                {
                    ResearchAnalystReport.Field.ReOrder(this.ResearchAnalystReportID);

                    //reload the fields
                    this.LoadFields();
                }
                
                
                //initiall mark them all good dion???
                for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
                {
                    ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];
                    reportField.ValidField = false;

                    if (reportField.BlankColumn)
                    {
                        reportField.ValidField = true;

                    }

                    if (reportField.ResearchAnalystFieldID > 0)
                    {
                        for (int defaultCounter = 0; defaultCounter < defaultFieldList.Length; defaultCounter++)
                        {
                            ResearchAnalystField defaultField = defaultFieldList[defaultCounter];
                            if (defaultField.ResearchAnalystFieldID == reportField.ResearchAnalystFieldID)
                            {
                                reportField.ValidField = true;
                            }
                        }
                    }
                }

                //get the next show order count
                int showOrder = this.FieldList.Length;
                showOrder++;

                //let's add station TAA Fields
                int taaCounter = 0;
                #region
                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                    bool mostRecentRecord = false;
                    taaCounter = 0;
                    //if we don't have a date, then it's the most recent
                    if (string.IsNullOrEmpty(reportStation.ShowTAADate))
                    {
                        mostRecentRecord = true;
                    }

                    if (reportStation.ShowTAA)
                    {
                        for (int taaStationCounter = 0; taaStationCounter < reportStation.TAAList.Length; taaStationCounter++)
                        {
                            ResearchAnalystReport.TAA stationTaa = reportStation.TAAList[taaStationCounter];
                            taaCounter++;

                            if (reportStation.ShowTAA)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportStationID = reportStation.ResearchAnalystReportStationID;
                                addField.StationTAA = true;

                                if (mostRecentRecord)
                                {
                                    addField.StationTAAMostRecent = true;
                                    addField.StationTAAMostRecentWeek = taaCounter;
                                }
                                else
                                {
                                    addField.StationTAADate = stationTaa.TAADate;
                                }

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportStationID", addField.ResearchAnalystReportStationID);
                                    addField.Update("StationTAA", addField.StationTAA);
                                    addField.Update("StationTAAMostRecent", addField.StationTAAMostRecent);
                                    addField.Update("StationTAAMostRecentWeek", addField.StationTAAMostRecentWeek);
                                    addField.Update("StationTAADate", addField.StationTAADate);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                            if (reportStation.ShowTAARank)
                            {
                                addField = new Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportStationID = reportStation.ResearchAnalystReportStationID;
                                addField.StationTAARank = reportStation.ShowTAARank;

                                if (mostRecentRecord)
                                {
                                    addField.StationTAAMostRecent = true;
                                    addField.StationTAAMostRecentWeek = taaCounter;
                                }
                                else
                                {
                                    addField.StationTAADate = stationTaa.TAADate;
                                }
                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportStationID", addField.ResearchAnalystReportStationID);
                                    addField.Update("StationTAARank", addField.StationTAARank);
                                    addField.Update("StationTAAMostRecent", addField.StationTAAMostRecent);
                                    addField.Update("StationTAAMostRecentWeek", addField.StationTAAMostRecentWeek);
                                    addField.Update("StationTAADate", addField.StationTAADate);
                                    addField.Update("ShowColumn", true);
                                }

                            }

                            //only after the second one
                            if ((reportStation.ShowTAADifference) && (taaStationCounter > 0))
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportStationID = reportStation.ResearchAnalystReportStationID;
                                addField.StationTAAShowDifference = reportStation.ShowTAADifference;

                                if (mostRecentRecord)
                                {
                                    addField.StationTAAMostRecent = true;
                                    addField.StationTAAMostRecentWeek = taaStationCounter;
                                }
                                else
                                {
                                    addField.StationTAADate = stationTaa.TAADate;
                                }
                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportStationID", addField.ResearchAnalystReportStationID);
                                    addField.Update("StationTAAShowDifference", addField.StationTAAShowDifference);
                                    addField.Update("StationTAAMostRecent", addField.StationTAAMostRecent);
                                    addField.Update("StationTAAMostRecentWeek", addField.StationTAAMostRecentWeek);
                                    addField.Update("StationTAADate", addField.StationTAADate);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                        }
                    }

                }
                #endregion

                //let's add station TAA Average Fields
                #region
                taaCounter = 0;
                for (int taaAverageCounter = 0; taaAverageCounter < this.AverageTAAList.Length; taaAverageCounter++)
                {
                    ResearchAnalystReport.TAA taaAverage = this.AverageTAAList[taaAverageCounter];

                    addField = new ResearchAnalystReport.Field();
                    addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                    addField.TAAAverage = true;

                    if (taaAverage.MostRecent)
                    {
                        taaCounter++;
                        addField.TAAAverageMostRecent = true;
                        addField.TAAAverageMostRecentWeek = taaCounter;
                    }
                    else
                    {
                        addField.TAAAverageDate = taaAverage.TAADate;
                    }

                    //make sure we don't already have this field
                    addField.CheckIfFieldExists(this.FieldList);
                    if (addField.NewField)
                    {
                        addField.Add();
                        showOrder++;
                        addField.ShowOrder = showOrder;
                        addField.Update("ShowOrder", addField.ShowOrder);
                        addField.Update("TAAAverage", addField.TAAAverage);
                        addField.Update("TAAAverageMostRecent", addField.TAAAverageMostRecent);
                        addField.Update("TAAAverageMostRecentWeek", addField.TAAAverageMostRecentWeek);
                        addField.Update("TAAAverageDate", addField.TAAAverageDate);
                        addField.Update("ShowColumn", true);
                    }
                }
                #endregion

                //let's add breakout fields
                #region
                for (int breakoutCounter = 0; breakoutCounter < this.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = this.BreakoutList[breakoutCounter];
                    CMM.Station station = new CMM.Station(reportBreakout.StationID);

                    //let's look for project counter
                    #region
                    // optionExist = false;
                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT)
                    {

                        addField = new ResearchAnalystReport.Field();
                        addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                        addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                        addField.BreakoutStationID = reportBreakout.StationID;
                        addField.BreakoutNumProjects = true;

                        //make sure we don't already have this field
                        addField.CheckIfFieldExists(this.FieldList);
                        if (addField.NewField)
                        {
                            addField.Add();
                            showOrder++;
                            addField.ShowOrder = showOrder;
                            addField.Update("ShowOrder", addField.ShowOrder);
                            addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                            addField.Update("BreakoutStationID", addField.BreakoutStationID);
                            addField.Update("BreakoutNumProjects", addField.BreakoutNumProjects);
                            addField.Update("ShowColumn", true);
                        }
                    }
                    #endregion

                    //let's look for individula scores
                    #region
                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE)
                    {
                        if (this.ProjectsAutoGenerate)
                        {
                            if (this.ProjectsProjectTypeCallout)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                                addField.BreakoutStationID = reportBreakout.StationID;
                                addField.ProjectTypeID = Globals.CALLOUT;
                                addField.AutoGenerateProjects = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                    addField.Update("ProjectTypeID", addField.ProjectTypeID);
                                    addField.Update("AutoGenerateProjects", addField.AutoGenerateProjects);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                            if (this.ProjectsProjectTypeOMT)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                                addField.BreakoutStationID = reportBreakout.StationID;
                                addField.ProjectTypeID = Globals.OMT;
                                addField.AutoGenerateProjects = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                    addField.Update("ProjectTypeID", addField.ProjectTypeID);
                                    addField.Update("AutoGenerateProjects", addField.AutoGenerateProjects);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                            if (this.ProjectsProjectTypeConsolidatedCallout)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                                addField.BreakoutStationID = reportBreakout.StationID;
                                addField.ProjectTypeID = Globals.CONSOLIDATED_CALLOUT;
                                addField.AutoGenerateProjects = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                    addField.Update("ProjectTypeID", addField.ProjectTypeID);
                                    addField.Update("AutoGenerateProjects", addField.AutoGenerateProjects);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                            if (this.ProjectsProjectTypeConsolidatedOMT)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                                addField.BreakoutStationID = reportBreakout.StationID;
                                addField.ProjectTypeID = Globals.CONSOLIDATED_OMT;
                                addField.AutoGenerateProjects = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                    addField.Update("ProjectTypeID", addField.ProjectTypeID);
                                    addField.Update("AutoGenerateProjects", addField.AutoGenerateProjects);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                        
                        }
                        else
                        {
                            for (int projectCounter = 0; projectCounter < reportBreakout.ProjectList.Length; projectCounter++)
                            {
                                ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[projectCounter];

                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                                addField.ProjectID = breakoutProject.ProjectID;
                                addField.BreakoutShowScore = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                    addField.Update("ProjectID", addField.ProjectID);
                                    addField.Update("BreakoutShowScore", addField.BreakoutShowScore);
                                    addField.Update("ShowColumn", true);
                                }

                            }
                        }
                  
                    }
                    #endregion

                    //let's look for Most Recent
                    #region
                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE)
                    {

                        addField = new ResearchAnalystReport.Field();
                        addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                        addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                        addField.BreakoutStationID = reportBreakout.StationID;
                        addField.BreakoutMostRecent = true;

                        //make sure we don't already have this field
                        addField.CheckIfFieldExists(this.FieldList);
                        if (addField.NewField)
                        {
                            addField.Add();
                            showOrder++;
                            addField.ShowOrder = showOrder;
                            addField.Update("ShowOrder", addField.ShowOrder);
                            addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                            addField.Update("BreakoutStationID", addField.BreakoutStationID);
                            addField.Update("BreakoutMostRecent", addField.BreakoutMostRecent);
                            addField.Update("ShowColumn", true);
                        }                        
                    }
                    #endregion

                    //let's look for AVerage (Score)
                    #region
                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE)
                    {
                        addField = new ResearchAnalystReport.Field();
                        addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                        addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                        addField.BreakoutStationID = reportBreakout.StationID;
                        addField.BreakoutAverage = true;

                        //make sure we don't already have this field
                        addField.CheckIfFieldExists(this.FieldList);
                        if (addField.NewField)
                        {
                            addField.Add();
                            showOrder++;
                            addField.ShowOrder = showOrder;
                            addField.Update("ShowOrder", addField.ShowOrder);
                            addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                            addField.Update("BreakoutStationID", addField.BreakoutStationID);
                            addField.Update("BreakoutAverage", addField.BreakoutAverage);
                            addField.Update("ShowColumn", true);
                        }

                        if (reportBreakout.ShowAverageLastReportsRank)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                            addField.BreakoutStationID = reportBreakout.StationID;
                            addField.BreakoutAverageRank = true;

                            //make sure we don't already have this field
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                                addField.Update("BreakoutStationID", addField.BreakoutStationID);
                                addField.Update("BreakoutAverageRank", addField.BreakoutAverageRank);
                                addField.Update("ShowColumn", true);
                            }
                        }
                    }
                    #endregion

                    //let's look for Quintile 
                    #region
                    if (reportBreakout.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP)
                    {
                        addField = new ResearchAnalystReport.Field();
                        addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                        addField.ResearchAnalystReportBreakoutID = reportBreakout.ResearchAnalystReportBreakoutID;
                        addField.BreakoutStationID = reportBreakout.StationID;
                        addField.BreakoutQuintile = true;

                        //make sure we don't already have this field
                        addField.CheckIfFieldExists(this.FieldList);
                        if (addField.NewField)
                        {
                            addField.Add();
                            showOrder++;
                            addField.ShowOrder = showOrder;
                            addField.Update("ShowOrder", addField.ShowOrder);
                            addField.Update("ResearchAnalystReportBreakoutID", addField.ResearchAnalystReportBreakoutID);
                            addField.Update("BreakoutStationID", addField.BreakoutStationID);
                            addField.Update("BreakoutQuintile", addField.BreakoutQuintile);
                            addField.Update("ShowColumn", true);
                        }                        
                    }
                    #endregion
                }
                #endregion

                //let's add spinoption fields
                #region
                try
                {
                    for (int spinOption = 0; spinOption < this.SpinOptionList.Length; spinOption++)
                    {
                        ResearchAnalystReport.SpinOption reportSpinOption = this.SpinOptionList[spinOption];

                        ResearchAnalystReport.SpinOption[] filteredSpinOptionList = Array.FindAll(this.FinalSpinOptionList, x => x.ResearchAnalystReportSpinOptionID == reportSpinOption.ResearchAnalystReportSpinOptionID);

                        if (reportSpinOption.ColumnType == ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS)
                        {
                            if (reportSpinOption.ShowNumStations)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                                addField.SpinStationID = 0;
                                addField.SpinNumStations = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                    addField.Update("SpinStationID", addField.SpinStationID);
                                    addField.Update("SpinNumStations", addField.SpinNumStations);
                                    addField.Update("ShowColumn", true);
                                }
                            }

                            for (int finalSpinCounter = 0; finalSpinCounter < filteredSpinOptionList.Length; finalSpinCounter++)
                            {
                                ResearchAnalystReport.SpinOption filteredSpinOption = filteredSpinOptionList[finalSpinCounter];

                                //spin counts
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                                addField.SpinStationID = filteredSpinOption.StationID;
                                addField.SpinCounts = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                    addField.Update("SpinStationID", addField.SpinStationID);
                                    addField.Update("SpinCounts", addField.SpinCounts);
                                    addField.Update("ShowColumn", true);
                                }


                                if (filteredSpinOption.ShowStationSpinsRank)
                                {
                                    addField = new ResearchAnalystReport.Field();
                                    addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                    addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                                    addField.SpinStationID = filteredSpinOption.StationID;
                                    addField.SpinCountsRank = true;

                                    //make sure we don't already have this field
                                    addField.CheckIfFieldExists(this.FieldList);
                                    if (addField.NewField)
                                    {
                                        addField.Add();
                                        showOrder++;
                                        addField.ShowOrder = showOrder;
                                        addField.Update("ShowOrder", addField.ShowOrder);
                                        addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                        addField.Update("SpinStationID", addField.SpinStationID);
                                        addField.Update("SpinCountsRank", addField.SpinCountsRank);
                                        addField.Update("ShowColumn", true);
                                    }
                                }
                            }

                        }

                        if (reportSpinOption.ColumnType == ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS)
                        {

                            //spin counts
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                            addField.SpinAverageStationsSpun = true;

                            //make sure we don't already have this field
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                addField.Update("SpinAverageStationsSpun", addField.SpinAverageStationsSpun);
                                addField.Update("ShowColumn", true);
                            }


                            if (reportSpinOption.ShowAverageStationsSpunRank)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                                addField.SpinAverageStationsSpunRank = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                    addField.Update("SpinAverageStationsSpunRank", addField.SpinAverageStationsSpunRank);
                                    addField.Update("ShowColumn", true);
                                }
                            }
                        }

                        if (reportSpinOption.ColumnType == ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS)
                        {

                            //spin counts
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                            addField.SpinAverageStationsAll = true;

                            //make sure we don't already have this field
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                addField.Update("SpinAverageStationsAll", addField.SpinAverageStationsAll);
                                addField.Update("ShowColumn", true);
                            }


                            if (reportSpinOption.ShowAverageStationsAllRank)
                            {
                                addField = new ResearchAnalystReport.Field();
                                addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                                addField.ResearchAnalystReportSpinOptionID = reportSpinOption.ResearchAnalystReportSpinOptionID;
                                addField.SpinAverageStationsAllRank = true;

                                //make sure we don't already have this field
                                addField.CheckIfFieldExists(this.FieldList);
                                if (addField.NewField)
                                {
                                    addField.Add();
                                    showOrder++;
                                    addField.ShowOrder = showOrder;
                                    addField.Update("ShowOrder", addField.ShowOrder);
                                    addField.Update("ResearchAnalystReportSpinOptionID", addField.ResearchAnalystReportSpinOptionID);
                                    addField.Update("SpinAverageStationsAllRank", addField.SpinAverageStationsAllRank);
                                    addField.Update("ShowColumn", true);
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                  
                }
                #endregion

                //let's to gselector fields
                #region
                for (int gSelectorCounter = 0; gSelectorCounter < this.GSelectorList.Length; gSelectorCounter++)
                {
                    ResearchAnalystReport.GSelector gSelectorOption = this.GSelectorList[gSelectorCounter];

                    //gseletor number of weeks
                    for (int weekCounter = 1; weekCounter <= gSelectorOption.MostRecentWeeks; weekCounter++)
                    {
                        bool mostRecent = false;
                        int mostRecentCounter = 0;
                        string logDate = "";

                        //get the date if needed
                        if (gSelectorOption.GSelectorLogDate == "01/01/00")
                        {
                            mostRecent = true;
                            mostRecentCounter = weekCounter;
                        }
                        else
                        {
                            logDate = gSelectorOption.GSelectorLogDate;
                        }

                        //now for each GSelector Field
                        if (gSelectorOption.ShowCategory)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorCategory = gSelectorOption.ShowCategory;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorCategory", addField.GSelectorCategory);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowTempo)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorTempo = gSelectorOption.ShowTempo;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorTempo", addField.GSelectorTempo);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowMood)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorMood = gSelectorOption.ShowMood;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorMood", addField.GSelectorMood);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowEnergy)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorEnergy = gSelectorOption.ShowEnergy;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorEnergy", addField.GSelectorEnergy);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowSoundCode)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorSoundCode = gSelectorOption.ShowSoundCode;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorSoundCode", addField.GSelectorSoundCode);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowGenre)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorGenre = gSelectorOption.ShowGenre;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorGenre", addField.GSelectorGenre);
                                addField.Update("ShowColumn", true);
                            }
                        }
                        if (gSelectorOption.ShowTheme)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorTheme = gSelectorOption.ShowTheme;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorTheme", addField.GSelectorTheme);
                                addField.Update("ShowColumn", true);
                            }


                        }
                        if (gSelectorOption.ShowContent)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorContent = gSelectorOption.ShowContent;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorContent", addField.GSelectorContent);
                                addField.Update("ShowColumn", true);
                            }


                        }
                        if (gSelectorOption.ShowMusicPointID)
                        {
                            addField = new ResearchAnalystReport.Field();
                            addField.ResearchAnalystReportID = this.ResearchAnalystReportID;
                            addField.ResearchAnalystReportGSelectorID = gSelectorOption.ResearchAnalystReportGSelectorID;
                            addField.GSelectorMostRecent = mostRecent;
                            addField.GSelectorMostRecentWeekNum = mostRecentCounter;
                            addField.GSelectorLogDate = logDate;
                            addField.GSelectorMusicPointID = gSelectorOption.ShowMusicPointID;
                            addField.CheckIfFieldExists(this.FieldList);
                            if (addField.NewField)
                            {
                                addField.Add();
                                showOrder++;
                                addField.ShowOrder = showOrder;
                                addField.Update("ShowOrder", addField.ShowOrder);
                                addField.Update("ResearchAnalystReportGSelectorID", addField.ResearchAnalystReportGSelectorID);
                                addField.Update("GSelectorMostRecent", addField.GSelectorMostRecent);
                                addField.Update("GSelectorMostRecentWeekNum", addField.GSelectorMostRecentWeekNum);
                                addField.Update("GSelectorLogDate", addField.GSelectorLogDate);
                                addField.Update("GSelectorMusicPointID", addField.GSelectorMusicPointID);
                                addField.Update("ShowColumn", true);
                            }
                        }
                    }
                }
                #endregion

                /**************************************************************************/
                /* Let's remove any fields that may no longer be valid */
                /**************************************************************************/
                #region           
                //now llope through all the fields and remove the ones that arent' valid
                for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
                {
                    ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];
                    if (!reportField.ValidField)
                    {
                    reportField.Remove();
                    }
                }

                //let's reorder
                ResearchAnalystReport.Field.ReOrder(this.ResearchAnalystReportID);

                this.LoadFields();
                #endregion

            }
            catch (Exception ex)
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = ex.Message;
            }
            


        }
        public static void BuildFieldList(int researchAnalystReportID)
        {
            ResearchAnalystReport report = new ResearchAnalystReport(researchAnalystReportID);
            report.BuildFieldList();

        }
        public void SetFieldHeaders()
        {
            ResearchAnalystField[] defaultList = ResearchAnalystField.List();
            CMM.Station cmmStation = new CMM.Station();

            for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
            {
                ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];
                reportField.ValidField = true;

                bool fieldNamed = false;
                string fieldHeader = "";

                if (!string.IsNullOrEmpty(reportField.FieldHeader))
                {
                    fieldNamed = true;

                }
                //if it's a standard field
                if ((reportField.ResearchAnalystFieldID > 0) && (!fieldNamed))
                {
                    ResearchAnalystField findField = ResearchAnalystField.Find(defaultList, reportField.ResearchAnalystFieldID);
                    reportField.FieldHeader = findField.FieldHeader;
                    fieldNamed = true;
                }

                //let's see the ones that have IDs
                if (!fieldNamed)
                {
                    if (reportField.ResearchAnalystReportStationID > 0)
                    {
                        ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.Find(this.StationList, reportField.ResearchAnalystReportStationID);
                        cmmStation = reportStation.StationInformation;

                        if (reportField.StationTAA)
                        {
                            if (reportField.StationTAAMostRecent)
                            {
                                fieldHeader = cmmStation.StationName + " | MOST RECENT #" + reportField.StationTAAMostRecentWeek + " | TAA | Score";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                fieldHeader = cmmStation.StationName + " | " + reportField.StationTAADate + " | TAA | Score";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }

                        if (reportField.StationTAARank)
                        {
                            if (reportField.StationTAAMostRecent)
                            {
                                fieldHeader = cmmStation.StationName + " | MOST RECENT #" + reportField.StationTAAMostRecentWeek + " | TAA | Rank";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                fieldHeader = cmmStation.StationName + " | " + reportField.StationTAADate + " | TAA | Rank";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }

                        if (reportField.StationTAAShowDifference)
                        {

                            if (reportField.StationTAAMostRecent)
                            {
                                fieldHeader = cmmStation.StationName + " | MOST RECENT #(" + reportField.StationTAAMostRecentWeek + "-" + (reportField.StationTAAMostRecentWeek + 1) + ") | TAA  | Diff";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                fieldHeader = cmmStation.StationName + " | " + reportField.StationTAADate + " | TAA | Diff";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }

                    }

                    if (reportField.TAAAverage)
                    {
                        fieldHeader = reportField.TAAAverageDate + " | TAA | Avg";
                        reportField.FieldHeader = fieldHeader;
                        fieldNamed = true;
                    }

                    if (reportField.ResearchAnalystReportBreakoutID > 0)
                    {
                        ResearchAnalystReport.Breakout reportBreakout = ResearchAnalystReport.Breakout.Find(this.BreakoutList, reportField.ResearchAnalystReportBreakoutID);
                        CMM.ProjectType projectType = new ProjectType(reportBreakout.ProjectTypeID);

                        CMM.BreakoutScale breakoutScale = new BreakoutScale(reportBreakout.BreakoutScaleID);
                        string writeBreakoutScaleName = breakoutScale.WriteFullName();

                        if (reportField.BreakoutNumProjects)
                        {
                            if (reportField.BreakoutStationID > 0)
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.BreakoutStationID);
                                if ((reportStation.StationID > 0) && (reportStation.StationID == reportField.BreakoutStationID))
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | # Projects | " + writeBreakoutScaleName;
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;
                                }
                            }
                            else
                            {
                                projectType = new CMM.ProjectType(reportBreakout.ProjectTypeID);
                                fieldHeader = "Total | " + projectType.ResearchMashupProjectLabel + " | # Projects | " + writeBreakoutScaleName;
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }

                        /*--------------------------------------------------------*/
                        /*  Individual Projects */
                        /*--------------------------------------------------------*/
                        #region
                        //look at individiual projects and StationID == 0 (All)
                        if (reportField.AutoGenerateProjects)
                        {
                            projectType = new ProjectType(reportField.ProjectTypeID);
                            fieldHeader = "Auto Projects: " + projectType.ProjectTypeName;
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;

                        }
                        else
                        {
                            if ((reportField.BreakoutShowScore))
                            {
                                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                                {
                                    ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                                    cmmStation = reportStation.StationInformation;

                                    if (reportStation.ShowResearchScores)
                                    {
                                        //now loop through all the projects for this station
                                        for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
                                        {
                                            ResearchAnalystReport.Project researchProject = this.ProjectList[projectCounter];
                                            if (researchProject.ProjectID == reportField.ProjectID)
                                            {
                                                if (researchProject.ShowScores)
                                                {
                                                    CMM.Project project = researchProject.ProjectInfo;
                                                    CMM.SalesOrder salesOrder = project.SalesOrderInformation;
                                                    if ((salesOrder.StationID == reportStation.StationID) && (salesOrder.ProjectTypeID == reportBreakout.ProjectTypeID))
                                                    {
                                                        string testDate = project.TestDate;
                                                        fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | " + testDate + " | " + writeBreakoutScaleName;
                                                        reportField.FieldHeader = fieldHeader;
                                                        fieldNamed = true;
                                                    }
                                                }
                                            }

                                        }

                                    }
                                }

                            }
                        }
                        #endregion

                        /*--------------------------------------------------------*/
                        /*  Most Recent Projects */
                        /*--------------------------------------------------------*/
                        #region                   
                        //look at most recent projects and StationID > 0
                        if (reportField.BreakoutMostRecent)
                        {
                            ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.BreakoutStationID);
                            if ((reportStation.StationID == reportField.BreakoutStationID) && (reportField.BreakoutStationID > 0))
                            {
                                cmmStation = reportStation.StationInformation;
                                fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | Most Recent | " + writeBreakoutScaleName;
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }
                        #endregion

                        /*--------------------------------------------------------*/
                        /*  Average Score Projects */
                        /*--------------------------------------------------------*/
                        #region
                        //look at most average projects 
                        if ((reportField.BreakoutAverage))
                        {
                            if (reportField.BreakoutStationID == 0)
                            {
                                fieldHeader = "All | " + projectType.ResearchMashupProjectLabel + " | Avg Last " + reportBreakout.ShowAverageLastReports + " | " + writeBreakoutScaleName;
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.BreakoutStationID);
                                if (reportStation.StationID > 0)
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | Avg Last " + reportBreakout.ShowAverageLastReports + " | " + writeBreakoutScaleName;
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;
                                }
                            }
                        }

                        if ((reportField.BreakoutAverageRank))
                        {
                            if (reportField.BreakoutStationID == 0)
                            {
                                fieldHeader = "All | " + projectType.ResearchMashupProjectLabel + " | Avg Last " + reportBreakout.ShowAverageLastReports + " | Rank | " + writeBreakoutScaleName;
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.BreakoutStationID);
                                if (reportStation.StationID > 0)
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | Avg Last " + reportBreakout.ShowAverageLastReports + " | Rank | " + writeBreakoutScaleName;
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;
                                }
                            }
                        }
                        #endregion

                        /*--------------------------------------------------------*/
                        /*  Quintile */
                        /*--------------------------------------------------------*/
                        #region
                        //look at most average projects 
                        if ((reportField.BreakoutQuintile))
                        {
                            if (reportField.BreakoutStationID == 0)
                            {
                                fieldHeader = "All | " + projectType.ResearchMashupProjectLabel + " | Quin RU | " + writeBreakoutScaleName;
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.BreakoutStationID);
                                if (reportStation.StationID > 0)
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + projectType.ResearchMashupProjectLabel + " | Quin RU | " + writeBreakoutScaleName;
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;
                                }
                            }
                        }
                        #endregion
                    }

                    if (reportField.ResearchAnalystReportSpinOptionID > 0)
                    {
                        ResearchAnalystReport.SpinOption reportSpinOption = ResearchAnalystReport.SpinOption.Find(this.SpinOptionList, reportField.ResearchAnalystReportSpinOptionID);
                        string writeDateRange = reportSpinOption.WriteExcelDateRangeHeader("");

                        if (reportField.SpinCounts)
                        {
                            if (reportField.SpinStationID == 0)
                            {
                                fieldHeader = "All | " + writeDateRange + " | Spins";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.SpinStationID);
                                if (reportStation.StationID > 0)
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + writeDateRange + " | Spins";
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;

                                }
                            }
                        }

                        if (reportField.SpinCountsRank)
                        {
                            if (reportField.SpinStationID == 0)
                            {
                                fieldHeader = "All | " + writeDateRange + " | Rank";
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                            else
                            {
                                ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportField.SpinStationID);
                                if (reportStation.StationID > 0)
                                {
                                    cmmStation = reportStation.StationInformation;
                                    fieldHeader = cmmStation.StationName + " | " + writeDateRange + " | Rank";
                                    reportField.FieldHeader = fieldHeader;
                                    fieldNamed = true;
                                }
                            }
                        }

                        if (reportField.SpinNumStations)
                        {
                            fieldHeader = "All Stations | " + writeDateRange + " | Count";
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;
                        }

                        if (reportField.SpinAverageStationsSpun)
                        {
                            fieldHeader = "Spuns Stations | " + writeDateRange + " | Avg Spins";
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;
                        }

                        if (reportField.SpinAverageStationsSpunRank)
                        {
                            fieldHeader = "Spuns Stations | " + writeDateRange + " | Avg Rank";
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;
                        }

                        if (reportField.SpinAverageStationsAll)
                        {
                            fieldHeader = "All Stations | " + writeDateRange + " | Avg Spins";
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;
                        }

                        if (reportField.SpinAverageStationsAllRank)
                        {
                            fieldHeader = "All Stations | " + writeDateRange + " | Avg Spins";
                            reportField.FieldHeader = fieldHeader;
                            fieldNamed = true;

                        }
                    }

                    if (reportField.ResearchAnalystReportGSelectorID > 0)
                    {
                        ResearchAnalystReport.GSelector reportGSelector = ResearchAnalystReport.GSelector.Find(this.GSelectorList, reportField.ResearchAnalystReportGSelectorID);
                        ResearchAnalystReport.Station reportStation = ResearchAnalystReport.Station.FindByStationID(this.StationList, reportGSelector.UserForStationID);
                        bool gSelectorMostRecent = reportField.GSelectorMostRecent;


                        if (reportStation.StationID > 0)
                        {
                            cmmStation = reportGSelector.StationInformation;

                            if (reportField.GSelectorCategory)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Category | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Category | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }

                            if (reportField.GSelectorTempo)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Tempo | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Tempo | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }

                            if (reportField.GSelectorMood)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Mood | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Mood | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;

                            }

                            if (reportField.GSelectorEnergy)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Energy | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Energy | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;

                            }

                            if (reportField.GSelectorSoundCode)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Sound Code | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Sound Code | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;

                            }

                            if (reportField.GSelectorGenre)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Genre | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Genre | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }

                            if (reportField.GSelectorTheme)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Theme | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Theme | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }

                            if (reportField.GSelectorMusicPointID)
                            {
                                if (gSelectorMostRecent)
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Music Point | Week Of | MOST RECENT" + reportField.GSelectorMostRecentWeekNum;
                                }
                                else
                                {
                                    fieldHeader = cmmStation.StationName + " | GSelector | Music Point | Week Of | " + reportGSelector.GSelectorLogDate;
                                }
                                reportField.FieldHeader = fieldHeader;
                                fieldNamed = true;
                            }
                        }

                    }


                }

                if (reportField.BlankColumn)
                {
                    reportField.FieldHeader = "BLANK COLUMN";
                    

                    fieldNamed = true;
                }

                //let's do the rest
                if (!fieldNamed)
                {

                    reportField.FieldHeader = "BAD FIELD";
                    reportField.Remove();
                    reportField.ValidField = false;

                }
                

            }

            this.FieldList = Array.FindAll(this.FieldList, x => x.ValidField == true);

        }
        public ResearchAnalystReport.Field[] ColumnsToShow()
        {
            ResearchAnalystReport.Field[] fieldList = Array.FindAll(this.FieldList, x => x.ShowColumn == true);
            return fieldList;

        }
        public ResearchAnalystReport.Field[] ColumnsToHide()
        {
            ResearchAnalystReport.Field[] fieldList = Array.FindAll(this.FieldList, x => x.ShowColumn != true);
            return fieldList;

        }
        public static void SetPrimarySort(int researchAnalystReportID, int researchAnalystReportFieldID)
        {
            ResearchAnalystReport.Field.SetSortOrder(researchAnalystReportID, researchAnalystReportFieldID);
        }
        public void SetPrimarySort(int researchAnalystReportFieldID)
        {
            ResearchAnalystReport.Field.SetSortOrder(this.ResearchAnalystReportID, researchAnalystReportFieldID);
        }
        public static void FieldReOrder()
        {
            int researchAnalalystID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
            string[] researchAnalaystFieldIDArrray = Functions.Split(Functions.FormData("FieldReorderResearchAnalystReportFieldID"));


            int showOrder = 0;

            for (int fieldCounter = 0; fieldCounter < researchAnalaystFieldIDArrray.Length; fieldCounter++)
            {
                int researchAnalaystFieldID = Functions.cmm_cint(researchAnalaystFieldIDArrray[fieldCounter]);
                showOrder++;
                ResearchAnalystReport.Field.Update(researchAnalaystFieldID, "ShowOrder", showOrder);
            }


            ResearchAnalystReport.Field.ReOrder(researchAnalalystID);
        }
        public void SetExcelField()
        {
            //only ge the columns to show
            this.FieldList = this.ColumnsToShow();

            //initialize for 500 fields
            ResearchAnalystReport.Field[] newFieldOrder = new ResearchAnalystReport.Field[10500];
            for (int fieldCounter = 0; fieldCounter < newFieldOrder.Length; fieldCounter++)
            {
                newFieldOrder[fieldCounter] = new Field();
                newFieldOrder[fieldCounter].ValidField = false;
            }

            int columnNumber = -1;
            //now loop through all the original fields        
            for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
            {
                ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];

                //check if it's a blank column
                if (reportField.BlankColumn)
                {
                    columnNumber++;
                    newFieldOrder[columnNumber] = reportField;
                    newFieldOrder[columnNumber].ValidField = true;
                    newFieldOrder[columnNumber].HeaderStyleName = "HeaderBlankColumn";
                }

                //if it's an alayst field then just copy the field stuff over
                if (reportField.ResearchAnalystFieldID > 0)
                {
                    columnNumber++;
                    newFieldOrder[columnNumber] = reportField;
                    newFieldOrder[columnNumber].ValidField = true;
                }

                if (reportField.ResearchAnalystReportBreakoutID > 0)
                {
                    CMM.ResearchAnalystReport.Breakout reportBreakout = new ResearchAnalystReport.Breakout(reportField.ResearchAnalystReportBreakoutID);
                    CMM.BreakoutScale breakoutScale = new BreakoutScale(reportBreakout.BreakoutScaleID);

                    //if we are looking at the # of Projects
                    if (reportField.BreakoutNumProjects)
                    {
                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField;
                        CMM.Station station = null;
                        if (reportBreakout.StationID > 0)
                        {
                            station = new CMM.Station(reportBreakout.StationID);
                        }

                        newFieldOrder[columnNumber].ValidField = true;
                    }

                    /*--------------------------------------------------------*/
                    /*  Individual Projects */
                    /*--------------------------------------------------------*/
                    #region
                    //look at individiual projects and StationID == 0 (All)
                    if ((reportField.BreakoutIndividualProjects))
                    {
                        for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                        {
                            ResearchAnalystReport.Station reportStation = this.StationList[stationCounter];
                            if (reportStation.ShowResearchScores)
                            {
                                //now loop through all the projects for this station
                                for (int projectCounter = 0; projectCounter < this.ProjectList.Length; projectCounter++)
                                {
                                    ResearchAnalystReport.Project researchProject = this.ProjectList[projectCounter];
                                    if (researchProject.ShowScores)
                                    {
                                        CMM.Project project = new CMM.Project(researchProject.ProjectID);
                                        CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                                        CMM.Station station = new CMM.Station(salesOrder.StationID);

                                        string testDate = "";

                                        if ((salesOrder.StationID == reportStation.StationID) && (salesOrder.ProjectTypeID == reportBreakout.ProjectTypeID))
                                        {
                                            switch (reportBreakout.ProjectTypeID)
                                            {
                                                case Globals.CALLOUT:
                                               
                                                case Globals.CONSOLIDATED_CALLOUT:
                                                    testDate = project.TestDate;
                                                    break;
                                                case Globals.OMT:
                                                case Globals.CONSOLIDATED_OMT:
                                              
                                                    testDate = Functions.cmm_left(Functions.GetMonthName(Functions.GetMonthNumber(project.TestDate), false), 3) + " " + Functions.GetYear(project.TestDate);
                                                    break;
                                            }
                                            columnNumber++;
                                            newFieldOrder[columnNumber] = reportField.DeepCopy();
                                            newFieldOrder[columnNumber].StationID = reportStation.StationID;
                                            newFieldOrder[columnNumber].ProjectID = project.ProjectID;
                                            newFieldOrder[columnNumber].FieldHeader = reportBreakout.ExcelHeaderScores(station, breakoutScale);
                                            newFieldOrder[columnNumber].FieldHeader = Functions.cmm_replace(newFieldOrder[columnNumber].FieldHeader, "TEST SCORES:", testDate);
                                            newFieldOrder[columnNumber].FieldHeader = ProjectType.GetMashupProjectTypeName(reportBreakout.ProjectTypeID) + "\n" + Functions.cmm_replace(newFieldOrder[columnNumber].FieldHeader, "TEST SCORES:", testDate);

                                            newFieldOrder[columnNumber].ValidField = true;
                                        }

                                    }
                                }

                            }
                        }

                    }
                    #endregion

                    /*--------------------------------------------------------*/
                    /*  Most Recent Projects */
                    /*--------------------------------------------------------*/
                    #region                   
                    //look at most recent projects and StationID > 0
                    if ((reportField.BreakoutMostRecent) && (reportField.StationID > 0))
                    {
                        CMM.Station station = new CMM.Station(reportField.StationID);

                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                        newFieldOrder[columnNumber].StationID = reportField.StationID;
                        newFieldOrder[columnNumber].ValidField = true;
                        //        newFieldOrder[columnNumber].FieldHeader = reportBreakout.ExcelHeaderMostRecent(station, breakoutScale);
                    }
                    #endregion

                    /*--------------------------------------------------------*/
                    /*  Average Score Projects */
                    /*--------------------------------------------------------*/
                    #region
                    //look at most average projects 
                    if ((reportField.BreakoutAverage) && (reportField.StationID == 0))
                    {
                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                        newFieldOrder[columnNumber].StationID = 0;
                        newFieldOrder[columnNumber].ValidField = true;
                    }

                    if ((reportField.BreakoutAverageRank) && (reportField.StationID == 0))
                    {
                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                        newFieldOrder[columnNumber].StationID = 0;
                        newFieldOrder[columnNumber].ValidField = true;
                    }

                    //look at most average projects 
                    if ((reportField.BreakoutAverage) && (reportField.StationID > 0))
                    {
                        CMM.Station station = new CMM.Station(reportField.StationID);

                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                        newFieldOrder[columnNumber].ValidField = true;

                    }

                    //look at most average projects 
                    if ((reportField.BreakoutAverageRank) && (reportField.StationID > 0))
                    {
                        CMM.Station station = new CMM.Station(reportField.StationID);

                        columnNumber++;
                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                        newFieldOrder[columnNumber].ValidField = true;

                    }
                    #endregion
                }

                //do the spin options
                if (reportField.ResearchAnalystReportSpinOptionID > 0)
                {
                    CMM.ResearchAnalystReport.SpinOption spinOption = new ResearchAnalystReport.SpinOption(reportField.ResearchAnalystReportSpinOptionID);

                    switch (spinOption.ColumnType)
                    {

                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                            switch (spinOption.SpinDateRangeOption)
                            {
                                case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                    #region


                                    if ((reportField.SpinCounts) && (reportField.StationID > 0))
                                    {
                                        columnNumber++;
                                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                                        newFieldOrder[columnNumber].ValidField = true;
                                        newFieldOrder[columnNumber].StationID = reportField.StationID;
                                    }

                                    #endregion
                                    break;
                                default:
                                    #region
                                    if (reportField.SpinNumStations)
                                    {
                                        columnNumber++;
                                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                                        //         newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderSpinCountsNumStation();
                                        newFieldOrder[columnNumber].ValidField = true;
                                    }

                                    if ((reportField.SpinCounts) && (reportField.StationID > 0))
                                    {
                                        CMM.Station station = new CMM.Station(reportField.StationID);
                                        columnNumber++;
                                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                                        newFieldOrder[columnNumber].ValidField = true;
                                        newFieldOrder[columnNumber].StationID = reportField.StationID;
                                        //         newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderSpinCounts(station);
                                    }

                                    if ((reportField.SpinCountsRank) && (reportField.StationID > 0))
                                    {
                                        CMM.Station station = new CMM.Station(reportField.StationID);
                                        columnNumber++;
                                        newFieldOrder[columnNumber] = reportField.DeepCopy();
                                        newFieldOrder[columnNumber].ValidField = true;
                                        newFieldOrder[columnNumber].StationID = reportField.StationID;
                                        //     newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderSpinCountsRank(station);
                                    }
                                    #endregion
                                    break;

                            }

                            break;
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                            #region
                            if (reportField.SpinAverageStationsSpun)
                            {
                                columnNumber++;
                                newFieldOrder[columnNumber] = reportField.DeepCopy();
                                //    newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderAverageSpinsSpunStations();
                                newFieldOrder[columnNumber].ValidField = true;
                            }

                            if (reportField.SpinAverageStationsSpunRank)
                            {
                                columnNumber++;
                                newFieldOrder[columnNumber] = reportField.DeepCopy();
                                //    newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderAverageSpinsSpunStationsRank();
                                newFieldOrder[columnNumber].ValidField = true;
                            }
                            #endregion
                            break;
                        case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                            #region
                            if (reportField.SpinAverageStationsAll)
                            {
                                columnNumber++;
                                newFieldOrder[columnNumber] = reportField.DeepCopy();
                                //        newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderAverageSpinsAllStations();
                                newFieldOrder[columnNumber].ValidField = true;
                            }

                            if (reportField.SpinAverageStationsAllRank)
                            {
                                columnNumber++;
                                newFieldOrder[columnNumber] = reportField.DeepCopy();
                                //   newFieldOrder[columnNumber].FieldHeader = spinOption.WriteExcelHeaderAverageSpinsAllStationsRank();
                                newFieldOrder[columnNumber].ValidField = true;
                            }
                            break;
                            #endregion
                    }
                }
            }

            //now that we are done get rid of the fields we don't need
            newFieldOrder = Array.FindAll(newFieldOrder, x => x.ValidField == true);
            this.FieldList = newFieldOrder;
        }
        public bool ShowField(int researchAnalystFieldID)
        {
            for (int fieldCounter = 0; fieldCounter < this.FieldList.Length; fieldCounter++)
            {
                ResearchAnalystReport.Field reportField = this.FieldList[fieldCounter];
                if (reportField.ResearchAnalystFieldID == researchAnalystFieldID)
                {
                    return reportField.ShowColumn;
                }
            }

            return false;
        }
        public static void FieldAddBlankColumn(int researchAnalystFieldID)
        {
            CMM.ResearchAnalystReport.Field reportField = new Field(researchAnalystFieldID);

            ResearchAnalystReport.Field newField = new Field();
            newField.ResearchAnalystReportID = reportField.ResearchAnalystReportID;
            newField.Add();
            newField.Update("ShowOrder", reportField.ShowOrder);
            newField.Update("TempShowOrder", -1);
            newField.Update("BlankColumn", 1);
            newField.Update("ShowColumn", 1);
            string fieldHeader = "";
            newField.Update("FieldHeader", fieldHeader);


            //reorder
            ResearchAnalystReport.Field.ReOrder(reportField.ResearchAnalystReportID);

        } 

        
        /************************************************************************************************/



        /************************************************************************************************/
        /* Connect Access/Permissions */
        /************************************************************************************************/
        public static bool Access(Personnel personnel)
        {

            //if they have global access the have access to everything
            if ((personnel.GlobalAccess))
            {
                return true;
            }

            return false;
        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "report.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "omt-worksheet-available-stations");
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
      //      CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.OMTWorksheetAccess);

            //return the list
            return productStationList;
        }
    

        /************************************************************************************************/
        /************************************************************************************************/
        /************************************************************************************************/
        public class Station
        {
            /************************************************************************************************/
            public const int MasterTableID = 366; //ResearchAnalystReportStation
            /************************************************************************************************/

            /************************************************************************************************/
            public int ResearchAnalystReportStationID = 0;
            public int ResearchAnalystReportID = 0;
            public int StationID = 0;
            public bool ShowResearchScores = false;
            public bool ShowSpins = false;
            public bool IsPrimaryStation = false;
            public int ShowOrder = 0;
            public bool HasProjects = false;
            public bool UseForTAAAverage = false;
            public bool ShowTAA = false;
             public string ShowTAADate = "";
            public int ShowTAAWeeks = 0;
            public bool ShowTAADifference = false;
            public bool ShowTAARank = false;

         

            //the SpinOptionList is not specific to the Station.  It uses the Report Global Setting
            //and copies to each station
            public CMM.ResearchAnalystReport.SpinOption[] SpinOptionList = null;
            public CMM.Station StationInformation = new CMM.Station();

            public CMM.MediabaseAirPlayLogs[] DayPlayLog = null;
            public CMM.MediabaseAirPlayLogs[] SpinsList = null;
          //dion_delete  public CMM.Song.SpinsToDate[] SpinsToDateList = null;
            public CMM.ResearchAnalystReport.TAA[] TAAList = null;




            //for Side By Side Logs
             public string SpinOptionStartDate = "";
             public string SpinOptionEndDate = "";

            //for exposure reports
            public int ProjectOptionType = 0;
            public int BreakoutOptionType = 0;
            public int SpinOptionType = 0;
             public string SpinStartDate = "";
             public string SpinEndDate = "";

            public CMM.NPG.Song[] StationSongList = null;

            /************************************************************************************************/

            /************************************************************************************************/
            public Station()
            {

            }
            public Station(int researchAnalystReportStationID)
            {
                string localFunction = "ResearchAnalystReport.Station()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-information");
                    data.AddParam("@ResearchAnalystReportStationID", researchAnalystReportStationID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.LoadRecord(" + function + ")";
                try
                {
                    this.ResearchAnalystReportStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportStationID"));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID"));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                    this.ShowResearchScores = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowResearchScores"));
                    this.ShowSpins = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSpins"));
                    this.IsPrimaryStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsPrimaryStation"));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                    this.HasProjects = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasProjects"));
                    this.ProjectOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectOptionType"));
                    this.BreakoutOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutOptionType"));
                    this.SpinOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinOptionType"));
                    this.SpinStartDate = DatabaseConnect.DataRowField(row, "SpinStartDate");
                    this.SpinEndDate = DatabaseConnect.DataRowField(row, "SpinEndDate");
                    this.UseForTAAAverage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseForTAAAverage"));
                    this.ShowTAA = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAA"));
                    this.ShowTAADate = DatabaseConnect.DataRowField(row, "ShowTAADate");
                    this.ShowTAAWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowTAAWeeks"));
                    this.ShowTAADifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAADifference"));
                    this.ShowTAARank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTAARank"));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static void Add(int researchAnalystReportID, int stationID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-add");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch 
                {
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-add-return-id");
                    data.AddParam("@StationID", this.StationID);
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    this.ResearchAnalystReportStationID = data.NewID(true);
                }
                catch 
                {
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void Remove(int researchAnalystReportStationID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-remove");
                    data.AddParam("@ResearchAnalystReportStationID", researchAnalystReportStationID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static ResearchAnalystReport.Station Find(ResearchAnalystReport.Station[] theList, int researchAnalystReportStationID)
            {
                ResearchAnalystReport.Station findRecord = new Station();

                for (int counter= 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.Station checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportStationID == researchAnalystReportStationID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }
            public static ResearchAnalystReport.Station FindByStationID(ResearchAnalystReport.Station[] theList, int stationID)
            {
                ResearchAnalystReport.Station findRecord = new Station();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.Station checkRecord = theList[counter];
                    if (checkRecord.StationID == stationID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }
            public static void Update(int researchAnalystReportStationID, string fieldName, object fieldValue)
            {
                ResearchAnalystReport.Station reportStation = new CMM.ResearchAnalystReport.Station(researchAnalystReportStationID);
                reportStation.Update(fieldName, fieldValue);
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.Station.MasterTableID, fieldName, this.ResearchAnalystReportStationID, fieldValue, trackChanges);
            }
            public static void UpdateOptions(int researchAnalystReportStationID, string taaDate)
            {
                ResearchAnalystReport.Station.Update(researchAnalystReportStationID, "ShowTAADate", taaDate);                 

            }
            /************************************************************************************************/

            public void SetTAAUniqueSongList()
            {
                try
                {
                    

                    for (int taaCounter = 0; taaCounter < this.TAAList.Length; taaCounter++)
                    {
                        ResearchAnalystReport.TAA stationTAA = this.TAAList[taaCounter];

                        stationTAA.TAASongList = new NPG.Song[this.StationSongList.Length];

                        for (int songCounter = 0; songCounter < this.StationSongList.Length; songCounter++)
                        {
                            NPG.Song npgSong = this.StationSongList[songCounter];

                            stationTAA.TAASongList[songCounter] = new NPG.Song();
                            stationTAA.TAASongList[songCounter] = npgSong.DeepCopy();
                        }
                    }                        
                }
                catch
                {
                }
            }
            /************************************************************************************************/
            public static void RemovePrimaryStation(int researchAnalystReportID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-remove-primary");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static ResearchAnalystReport.Station[] List(int researchAnalystReportID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.Station[] theList = null;
                string localFunction = "ResarchAnalystReport.Station.List";
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.Station();
                        theList[counter].LoadRecord(row, localFunction);
                        theList[counter].StationInformation.LoadRecord(row);
                        theList[counter].StationInformation.MarketInformation.LoadRecord(row);
                        theList[counter].StationInformation.MediabaseFormatInformation.LoadRecord(row, localFunction);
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

                return theList;

            }
            public static ResearchAnalystReport.Station[] ListWithSelectedProjects(int researchAnalystReportID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.Station[] theList = null;
                string localFunction = "ResarchAnalystReport.Station.ListWithSelectedProjects";
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-list-with-selected-projects");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.Station();
                        theList[counter].LoadRecord(row, localFunction);
                        theList[counter].StationInformation.LoadRecord(row);
                        theList[counter].StationInformation.MarketInformation.LoadRecord(row);
                        theList[counter].StationInformation.MediabaseFormatInformation.LoadRecord(row, localFunction);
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

                return theList;

            }
            public static CMM.Station[] CMMStationList(int researchAnalystReportID, bool filterOutResearchScores = false, bool filterOutSpinStations = false, bool filterOnlyWithSelectedProjects = false)
            {
                ResearchAnalystReport.Station[] reportStationList = null;

                if (filterOnlyWithSelectedProjects)
                {
                    reportStationList = ListWithSelectedProjects(researchAnalystReportID);
                }
                else
                {
                    reportStationList = List(researchAnalystReportID);
                }
                if (filterOutResearchScores)
                {
                    reportStationList = Array.FindAll(reportStationList, x => x.ShowResearchScores == true);
                }

                if (filterOutSpinStations)
                {
                    reportStationList = Array.FindAll(reportStationList, x => x.ShowSpins == true);
                }



                CMM.Station[] cmmStationList = new CMM.Station[reportStationList.Length];

                for (int counter = 0; counter < reportStationList.Length; counter++)
                {
                    ResearchAnalystReport.Station reportStation = reportStationList[counter];
                    cmmStationList[counter] = new CMM.Station(reportStation.StationID);
                }

                return cmmStationList;
            }
            public static CMM.Station[] CMMStationMarketList(CMM.Station[] stationList)
            {
                //remove Consolidated and National Stations
                stationList = CMM.Station.RemoveConsolidatedMarketStations(stationList);
                stationList = CMM.Station.RemoveNationalStations(stationList);

                CMM.Station[] newStationList = new CMM.Station[stationList.Length];

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++ )
                {
                    CMM.Station station = stationList[stationCounter];
                    newStationList[stationCounter] = new CMM.Station(station.StationID);

                    CMM.Market market = new Market(newStationList[stationCounter].MarketID);
                    newStationList[stationCounter].StationName += " (" + market.MarketName + ")";
                }
               
                return newStationList;
            }
            public static ResearchAnalystReport.Station[] FilterOutPrimaryStation(ResearchAnalystReport.Station[] stationList)
            {

                stationList = Array.FindAll(stationList, x => x.IsPrimaryStation == false);


                return stationList;
            }
            public static ResearchAnalystReport.Station[] FilterStationsWithProject(ResearchAnalystReport.Station[] stationList)
            {

                stationList = Array.FindAll(stationList, x => x.HasProjects == true);


                return stationList;
            }
            public static void UpdateStationShowOrder()
            {
                string[] researchAnalystReportStationIDArray = CMM.Functions.Split(CMM.Functions.FormData("ResearchAnalystReportStationID"));

                int showOrder = 1; //start with one because the Primary Station = 1

                for (int counter = 0; counter < researchAnalystReportStationIDArray.Length; counter++)
                {
                    int researchAnalystReportStationID = CMM.Functions.cmm_cint(researchAnalystReportStationIDArray[counter]);
                    if (researchAnalystReportStationID > 0)
                    {
                        showOrder++;
                        ResearchAnalystReport.Station.Update(researchAnalystReportStationID, "ShowOrder", showOrder);

                    }
                }
            }
            public static void ReOrder(int researchAnalystReportID)
            {
                ResearchAnalystReport.Station[] stationList = List(researchAnalystReportID);
                int showOrder = 0;

                for (int counter = 0; counter < stationList.Length; counter++)
                {
                    ResearchAnalystReport.Station reportStation = stationList[counter];
                    showOrder++;
                    reportStation.Update("ShowOrder", showOrder);
                }
            }
            public static void TagStationsWithProjects(int researchAnalystReportID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-station-tag-with-projects");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch
                {
                }
                finally
                {
                    data.Dispose();
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
          
            }

            /************************************************************************************************/
            /************************************************************************************************/
            /************************************************************************************************/
            public class SpinOption
        {
            public const int SPIN_DATE_OPTION_STATION_SPINS_TO_DATE = 1;
            public const int SPIN_DATE_OPTION_LAST_X_DAYS = 2;
            public const int SPIN_DATE_OPTION_CUSTOM_DATE_RANGE = 3;
            public const int SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE = 4;
            public const int SPIN_DATE_OPTION_WEEK_AFTER_IMPLEMENTATION = 5;
            public const int SPIN_DATE_OPTION_TILL_SPECIFIC_DATE = 6;

            public const int SPIN_DAYPART_OPTION_ALLDAY = 1;
            public const int SPIN_DAYPART_OPTION_6AMMID = 2;
            public const int SPIN_DAYPART_OPTION_6AM7PM = 3;
            public const int SPIN_DAYPART_OPTION_CUSTOM = 4;
            public const int SPIN_DAYPART_OPTION_PRE_BUILT = 5;

            /*************************************************************************/
           // public const int SPIN_COLUMN_TYPE_TOTAL_OPTION_COUNT = 3;

            public const int SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS = 1;
            public const int SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS = 2;
            public const int SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS = 3;
            /*************************************************************************/

            /************************************************************************************************/
            public const int MasterTableID = 367; /*ResearchAnalystReportStationSpinOption*/
            /************************************************************************************************/

            /************************************************************************************************/
            public int ResearchAnalystReportSpinOptionID = 0;
            public int ResearchAnalystReportID = 0;

            //Date Options
            public string SpinStartDate = "";
            public string SpinEndDate = "";
            public bool DP1 = false; //Mid-6am
            public bool DP2 = false; //6am-10am
            public bool DP3 = false; //10am-3pm
            public bool DP4 = false; //3pm-7pm
            public bool DP5 = false; //7pm-Mid

            public bool Monday = false;
            public bool Tuesday = false;
            public bool Wednesday = false;
            public bool Thursday = false;
            public bool Friday = false;
            public bool Saturday = false;
            public bool Sunday = false;
            public int SpinCountDayPartID = 0;

            public int SpinLastNumDays = 0;
            public int SpinDateRangeOption = 0;
            public int SpinDayPartOption = 0;
            public bool IncludeInSongList = false; //6.22.22


            public int ShowOrder = 0;
            public string FieldHeader = "";
            public int QuintileSetupTypeID = 0;
            public int QuintileSetupID = 0;

            //options
            public int ColumnType = 0;
            public bool ShowNumStations = false;
            public int StationID = 0;
            public int MarketID = 0;
            public int MinSpinsRequired = 0;
            public bool ShowAverageStationsSpunRank = false;
            public bool ShowStationSpinsRank = false;
            public bool ShowAverageStationsAllRank = false;
            public string CustomDaypartName = "";

            //non-db
            public CMM.Song.SpinsToDate[] SongSpinCountList = null;
            public NPG.Song[] SongList = null;
            public CMM.Station StationInformation = null;

            public int TotalSpinCount = 0;
            public int TotalNumberStations = 0;
            public int AverageSpinCount = 0;

            /************************************************************************************************/

            /************************************************************************************************/
            public SpinOption()
            {

            }
            public SpinOption(int researchAnalystReportSpinOptionID)
            {
                string localFunction = "ResearchAnalystReport.SpinOption()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-spin-option-information");
                    data.AddParam("@ResearchAnalystReportSpinOptionID", researchAnalystReportSpinOptionID);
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

                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.SpinOption.LoadRecord(" + function + ")";
                try
                {
                    this.ResearchAnalystReportSpinOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportSpinOptionID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.SpinDateRangeOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinDateRangeOption", localFunction));
                    this.SpinDayPartOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinDayPartOption", localFunction));
                    this.DP1 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP1", localFunction));
                    this.DP2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP2", localFunction));
                    this.DP3 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP3", localFunction));
                    this.DP4 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP4", localFunction));
                    this.DP5 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DP5", localFunction));
                    this.ShowNumStations = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowNumStations", localFunction));
                    this.QuintileSetupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupTypeID", localFunction));
                    this.QuintileSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupID", localFunction));
                    this.SpinStartDate = DatabaseConnect.DataRowField(row, "SpinStartDate", localFunction);
                    this.SpinEndDate = DatabaseConnect.DataRowField(row, "SpinEndDate", localFunction);
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));
                    this.MinSpinsRequired = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinSpinsRequired", localFunction));
                    this.SpinLastNumDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinLastNumDays", localFunction));
                    this.ShowAverageStationsAllRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAverageStationsAllRank", localFunction));
                    this.ShowAverageStationsSpunRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAverageStationsSpunRank", localFunction));
              //      this.ExcludeWeekends = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExcludeWeekends", localFunction));
                 //   this.AirplayCreateSummaryTab = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AirplayCreateSummaryTab", localFunction));
                   // this.AirplayCreateSummaryOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AirplayCreateSummaryOnly", localFunction));
                    this.ShowStationSpinsRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowStationSpinsRank", localFunction));
                    this.ColumnType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColumnType", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                    this.CustomDaypartName = DatabaseConnect.DataRowField(row, "CustomDaypartName", localFunction);

                    this.Monday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Monday", localFunction));
                    this.Tuesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Tuesday", localFunction));
                    this.Wednesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Wednesday", localFunction));
                    this.Thursday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Thursday", localFunction));
                    this.Friday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Friday", localFunction));
                    this.Saturday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Saturday", localFunction));
                    this.Sunday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Sunday", localFunction));
                    this.SpinCountDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinCountDayPartID", localFunction));
                    this.IncludeInSongList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeInSongList", localFunction)); 


                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-spin-option-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    data.AddParam("@StationID", this.StationID);
                    this.ResearchAnalystReportSpinOptionID = Functions.cmm_cint(data.NewID(true));

                }
                catch
                {
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static void Remove(int researchAnalystReportSpinOptionID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-spin-option-remove");
                    data.AddParam("@ResearchAnalystReportSpinOptionID", researchAnalystReportSpinOptionID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.SpinOption.MasterTableID, fieldName, this.ResearchAnalystReportSpinOptionID, fieldValue, trackChanges);
            }
            /************************************************************************************************/
            public static void Update(int researchAnalystReportSpinOptionID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.ResearchAnalystReport.SpinOption sppinOption = new SpinOption(researchAnalystReportSpinOptionID);
                sppinOption.Update(fieldName, fieldValue, trackChanges);
            }
            public static void UpdateSpinsShowOrder()
            {
                string researchAnalystReportSpinOptionIDList = CMM.Functions.FormData("ResearchAnalystReportSpinOptionID");
                UpdateSpinsShowOrder(researchAnalystReportSpinOptionIDList);

            }
            public static void UpdateSpinsShowOrder(string researchAnalystReportSpinOptionIDList)
            {
                string[] researchAnalystReportSpinOptionArray = CMM.Functions.Split(researchAnalystReportSpinOptionIDList);
                int showOrder = 0;
                for (int counter = 0; counter < researchAnalystReportSpinOptionArray.Length; counter++)
                {
                    int researchAnalystReportSpinOptionID = Functions.cmm_cint(researchAnalystReportSpinOptionArray[counter]);
                    if (researchAnalystReportSpinOptionID > 0)
                    {
                        showOrder++;
                        CMM.ResearchAnalystReport.SpinOption.Update(researchAnalystReportSpinOptionID, "ShowOrder", showOrder);

                    }
                }
            }


            public static ResearchAnalystReport.SpinOption Find(ResearchAnalystReport.SpinOption[] theList, int researchAnalystReportSpinOptionID)
            {
                ResearchAnalystReport.SpinOption findRecord = new SpinOption();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.SpinOption checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportSpinOptionID == researchAnalystReportSpinOptionID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }
            public static ResearchAnalystReport.SpinOption Find(ResearchAnalystReport.SpinOption[] theList, int researchAnalystReportSpinOptionID, int stationID)
            {
                ResearchAnalystReport.SpinOption findRecord = new SpinOption();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.SpinOption checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportSpinOptionID == researchAnalystReportSpinOptionID)
                    {
                        if(checkRecord.StationID == stationID)
                        {
                            return checkRecord;
                        }
                    }
                }

                return findRecord;
            }
            /************************************************************************************************/
            public static ResearchAnalystReport.SpinOption[] List(int researchAnalystReportID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.SpinOption[] theList = null;
                string localFunction = "ResarchAnalystReport.SpinOption.List";
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-spin-option-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.SpinOption[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.SpinOption();
                        theList[counter].LoadRecord(row, localFunction);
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

                return theList;

            }
            public static ResearchAnalystReport.SpinOption[] ListByStation(int researchAnalystReportID, int stationID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.SpinOption[] theList = null;
                string localFunction = "ResarchAnalystReport.SpinOption.ListByStation";
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-spin-option-list-by-station");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.SpinOption[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.SpinOption();
                        theList[counter].LoadRecord(row, localFunction);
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

                return theList;

            }
            public string WriteOption()
            {
                string writeOption = "";

                switch (this.SpinDateRangeOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                        writeOption = "Spins To Date: ";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                        writeOption = "Market Spins To Date: ";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                        writeOption = "Beginning till: " + Functions.cmm_date(this.SpinEndDate) + " ";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:

                        writeOption = "Last " + this.SpinLastNumDays + " Days: ";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                        writeOption = Functions.cmm_date(this.SpinStartDate) + "-" + CMM.Functions.cmm_date(this.SpinEndDate) + ": ";
                        break;

                }

                switch (this.SpinDayPartOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                        writeOption += "6a-7p";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                        writeOption += "6a-Mid";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                        writeOption += "All Day";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                        string dpWrite = "";
                        if (!string.IsNullOrEmpty(this.CustomDaypartName))
                        {
                            dpWrite = this.CustomDaypartName;
                            writeOption += dpWrite;
                        }
                        else
                        {
                            if (this.DP1)
                            {
                                dpWrite = "DP1";
                            }
                            if (this.DP2)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP2";
                            }
                            if (this.DP3)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP3";
                            }
                            if (this.DP4)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP4";
                            }
                            if (this.DP5)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP5";
                            }

                            string dayOfWeekWrite = "";
                            if (this.Monday)
                            {
                                dayOfWeekWrite += "Mon";
                            }
                            if (this.Tuesday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Tue";

                            }
                            if (this.Wednesday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Wed";

                            }
                            if (this.Thursday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Thr";

                            }
                            if (this.Friday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Fri";

                            }
                            if (this.Saturday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Sat";

                            }
                            if (this.Sunday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Sun";

                            }
                            writeOption += dpWrite + " " + dayOfWeekWrite;
                        }

                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                        SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);
                        writeOption += spinCountDayPart.SpinCountDayPartName;
                        break;

                }
                return writeOption;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string WriteExcelDateRangeHeader(string optionHeader)
            {
                string writeHeader = "";

                //start the deader if we have one
                if (!string.IsNullOrEmpty(optionHeader))
                {
                    writeHeader = optionHeader + " | ";
                }

                switch (this.SpinDateRangeOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                        #region
                        writeHeader += "Spins To Date | ";
                        break;
                    #endregion
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                        #region                        
                        writeHeader += "Spins To Date | ";
                        break;
                    #endregion
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                        #region                        
                        writeHeader += "Till " + CMM.Functions.cmm_date(this.SpinEndDate) + " | ";
                        break;
                    #endregion

                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                        #region                        
                        writeHeader += "Last " + this.SpinLastNumDays + " Days | ";
                        writeHeader += CMM.Functions.cmm_date(this.SpinStartDate) + " - | " + CMM.Functions.cmm_date(this.SpinEndDate) + " | ";
                        break;
                    #endregion
                    default:
                        #region                                            
                        writeHeader += CMM.Functions.cmm_date(this.SpinStartDate) + " - | " + CMM.Functions.cmm_date(this.SpinEndDate) + " | ";
                        break;
                        #endregion
                }

                switch (this.SpinDayPartOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                        writeHeader += "6a-7p";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                        writeHeader += "6a-Mid";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                        writeHeader += "All Day";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                        #region
                        string dpWrite = "";

                        if (!string.IsNullOrEmpty(this.CustomDaypartName))
                        {
                            writeHeader += this.CustomDaypartName; 
                        }
                        else
                        {
                            if (this.DP1)
                            {
                                dpWrite = "DP1";
                            }
                            if (this.DP2)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP2";
                            }
                            if (this.DP3)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP3";
                            }
                            if (this.DP4)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP4";
                            }
                            if (this.DP5)
                            {
                                if (!string.IsNullOrEmpty(dpWrite))
                                {
                                    dpWrite += "+";
                                }
                                dpWrite += "DP5";
                            }

                            string dayOfWeekWrite = "";
                            if (this.Monday)
                            {
                                dayOfWeekWrite += "Mon";
                            }
                            if (this.Tuesday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Tue";

                            }
                            if (this.Wednesday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Wed";

                            }
                            if (this.Thursday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Thr";

                            }
                            if (this.Friday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Fri";

                            }
                            if (this.Saturday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Sat";

                            }
                            if (this.Sunday)
                            {
                                if (!string.IsNullOrEmpty(dayOfWeekWrite))
                                {
                                    dayOfWeekWrite += ",";
                                }
                                dayOfWeekWrite += "Sun";

                            }
                            writeHeader += dpWrite + "\n" + dayOfWeekWrite;
                        }
                        
                        break;
                    #endregion
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                        SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);
                        writeHeader += spinCountDayPart.SpinCountDayPartName;

                        break;

                }
                
                return writeHeader;
            }
            public string WriteExcelDateExposureOption(string stationCalls = "")
            {
                string writeHeader = "";

                switch (this.SpinDateRangeOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                        writeHeader = "Spins To Date\n";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                        writeHeader = "Market\nSpins To Date\n";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                        writeHeader = "Till " + CMM.Functions.cmm_date(this.SpinEndDate)  + "\n";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                        writeHeader = "Last " + this.SpinLastNumDays + " Days\n";
                        writeHeader += CMM.Functions.cmm_date(this.SpinStartDate) + "-\n" + CMM.Functions.cmm_date(this.SpinEndDate) + "\n";
                        break;
                    default:
                        writeHeader = CMM.Functions.cmm_date(this.SpinStartDate) + "-\n" + CMM.Functions.cmm_date(this.SpinEndDate) + "\n";
                        break;
                }

                 writeHeader += "Mon-Sun\n";
                

                switch (this.SpinDayPartOption)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                        writeHeader += "6a-7p";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                        writeHeader += "6a-Mid";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                        writeHeader += "All Day";
                        break;
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                        #region
                        string dpWrite = "";
                        if (this.DP1)
                        {
                            dpWrite = "DP1";
                        }
                        if (this.DP2)
                        {
                            if (!string.IsNullOrEmpty(dpWrite))
                            {
                                dpWrite += "+";
                            }
                            dpWrite += "DP2";
                        }
                        if (this.DP3)
                        {
                            if (!string.IsNullOrEmpty(dpWrite))
                            {
                                dpWrite += "+";
                            }
                            dpWrite += "DP3";
                        }
                        if (this.DP4)
                        {
                            if (!string.IsNullOrEmpty(dpWrite))
                            {
                                dpWrite += "+";
                            }
                            dpWrite += "DP4";
                        }
                        if (this.DP5)
                        {
                            if (!string.IsNullOrEmpty(dpWrite))
                            {
                                dpWrite += "+";
                            }
                            dpWrite += "DP5";
                        }


                        string dayOfWeekWrite = "";
                        if (this.Monday)
                        {
                            dayOfWeekWrite += "Mon";
                        }
                        if (this.Tuesday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Tue";

                        }
                        if (this.Wednesday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Wed";

                        }
                        if (this.Thursday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Thr";

                        }
                        if (this.Friday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Fri";

                        }
                        if (this.Saturday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Sat";

                        }
                        if (this.Sunday)
                        {
                            if (!string.IsNullOrEmpty(dayOfWeekWrite))
                            {
                                dayOfWeekWrite += ",";
                            }
                            dayOfWeekWrite += "Sun";

                        }
                        writeHeader += dpWrite + " " + dayOfWeekWrite;
                        break;
                    #endregion
                    case ResearchAnalystReport.SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                        SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);
                        writeHeader += spinCountDayPart.SpinCountDayPartName;
                        break;


                }


                if (!string.IsNullOrEmpty(stationCalls))
                {
                    writeHeader = stationCalls + "\n" + writeHeader;
                }
                return writeHeader;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string WriteExcelHeaderAverageSpinsAllStations()
            {
                string writeHeader = "";
                writeHeader += this.WriteExcelDateRangeHeader("All Stations");
                writeHeader += " | Avg Spins";
                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            public string WriteExcelHeaderAverageSpinsAllStationsRank()
            {
                string writeHeader = "";
                writeHeader += this.WriteExcelDateRangeHeader("All Stations");
                writeHeader += " | Avg Rank";
                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string WriteExcelHeaderAverageSpinsSpunStations()
            {
                string writeHeader = "";
                writeHeader += this.WriteExcelDateRangeHeader("Spun Stations");
                writeHeader += " | Avg Spins";

                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            public string WriteExcelHeaderAverageSpinsSpunStationsRank()
            {
                string writeHeader = "";
                writeHeader += this.WriteExcelDateRangeHeader("Spun Stations");
                writeHeader += " | Avg Rank";
                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string WriteExcelHeaderSpinCountsNumStation()
            {
                string writeHeader = "";
                writeHeader += this.WriteExcelDateRangeHeader("All Stations");
                writeHeader += " | Count";
                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            public string WriteExcelHeaderSpinCounts()
            {

                string writeHeader = "";
                string writeStationMarket = "";

                if (this.StationInformation != null)
                {
                    CMM.Station cmmStation = this.StationInformation;

                    writeStationMarket = cmmStation.StationName;
                    if (this.SpinDateRangeOption == SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE)
                    {
                        CMM.Market cmmMarket = new Market(cmmStation.MarketID);

                        writeStationMarket = cmmMarket.MarketName;
                    }
                }
                
               
                writeHeader += this.WriteExcelDateRangeHeader(writeStationMarket);
                writeHeader += " | Spins";

                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
           
            public string WriteExcelHeaderSpinCountsRank()
            {
                string writeHeader = "";
                CMM.Station cmmStation = this.StationInformation;
                writeHeader += this.WriteExcelDateRangeHeader(cmmStation.StationName);
                 writeHeader += " | Rank";
                if (this.MinSpinsRequired > 0)
                {
                    writeHeader += " | Min (" + this.MinSpinsRequired + ")";
                }
                return writeHeader;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public ResearchAnalystReport.SpinOption DeepCopy()
            {
                ResearchAnalystReport.SpinOption spinOption = (ResearchAnalystReport.SpinOption)this.MemberwiseClone();
                return spinOption;
            }
            public void ComputeSpinDates()
            {
                //set the DATES
                switch (this.SpinDateRangeOption)
                {
                    case SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                        this.SpinEndDate = Functions.DateAdd(Functions.Today(), "d", -1); //get yesterday
                        this.SpinStartDate = "1/1/1980";
                        break;
                    case SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                        this.SpinStartDate = "1/1/1980";
                        break;
                    case SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                        this.SpinEndDate = Functions.DateAdd(Functions.Today(), "d", -1); //get yesterday
                        int numDays = this.SpinLastNumDays - 1;
                        this.SpinStartDate = Functions.DateAdd(this.SpinEndDate, "d", -numDays);
                        break;
                    case SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                        //what they all ready are
                        break;
                }              
            }
            public void SetDayPartWeekDayValues()
            {
                //set the DAY OF WEEK
                switch (this.SpinDateRangeOption)
                {
                    //for market and spins to date, it's every day
                    case SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                    case SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                        this.Monday = true;
                        this.Tuesday = true;
                        this.Wednesday = true;
                        this.Thursday = true;
                        this.Friday = true;
                        this.Saturday = true;
                        this.Sunday = true;
                        break;
                    default:
                        //otherwise, it's whatever the setting is set
                        switch (this.SpinDayPartOption)
                        {
                            case SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                            case SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                            case SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                                this.Monday = true;
                                this.Tuesday = true;
                                this.Wednesday = true;
                                this.Thursday = true;
                                this.Friday = true;
                                this.Saturday = true;
                                this.Sunday = true;
                                break;
                            case SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                                //what the settings already are
                                break;
                            case SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                                //bet the spin count option 
                                SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);

                                this.Monday = spinCountDayPart.Monday;
                                this.Tuesday = spinCountDayPart.Tuesday;
                                this.Wednesday = spinCountDayPart.Wednesday;
                                this.Thursday = spinCountDayPart.Thursday;
                                this.Friday = spinCountDayPart.Friday;
                                this.Saturday = spinCountDayPart.Saturday;
                                this.Sunday = spinCountDayPart.Sunday;
                                break;


                        }
                        break;
                }

                //set the DayParts
                switch (this.SpinDayPartOption)
                {
                    case SpinOption.SPIN_DAYPART_OPTION_ALLDAY:
                        this.DP1 = true;
                        this.DP2 = true;
                        this.DP3 = true;
                        this.DP4 = true;
                        this.DP5 = true;
                        break;
                    case SpinOption.SPIN_DAYPART_OPTION_6AMMID:
                        this.DP1 = false;
                        this.DP2 = true;
                        this.DP3 = true;
                        this.DP4 = true;
                        this.DP5 = true;
                        break;
                    case SpinOption.SPIN_DAYPART_OPTION_6AM7PM:
                        this.DP1 = false;
                        this.DP2 = true;
                        this.DP3 = true;
                        this.DP4 = true;
                        this.DP5 = false;
                        break;
                    case SpinOption.SPIN_DAYPART_OPTION_CUSTOM:
                        //what the settings already are
                        break;
                    case SpinOption.SPIN_DAYPART_OPTION_PRE_BUILT:
                        //bet the spin count option 
                        SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);

                        this.DP1 = spinCountDayPart.DP1;
                        this.DP2 = spinCountDayPart.DP2;
                        this.DP3 = spinCountDayPart.DP3;
                        this.DP4 = spinCountDayPart.DP4;
                        this.DP5 = spinCountDayPart.DP5;
                        break;
                }
            }
       
            /************************************************************************************************/

        }

        /*************************************************************************/
        /*************************************************************************/
        public class Breakout
        {
            /*************************************************************************/
            public const int BREAKOUT_COLUMN_TYPE_TOTAL_OPTION_COUNT = 4;

            public const int BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE = 1;
            public const int BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE = 2;
            public const int BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE = 3;
            public const int BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP = 4;
            public const int BREAKOUT_COLUMN_TYPE_PROJECT_COUNT = 5;

            /*************************************************************************/
            public const int MasterTableID = 363; //ResearchAnalystReportBreakout
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportBreakoutID = 0;
            public int ResearchAnalystReportID = 0;
            public int BreakoutScaleID = 0;
            public int ShowOrder = 0;
            public int QuintileSetupTypeID = 0;
            public int QuintileSetupID = 0;
            public int StationID = 0;
            public int ShowAverageLastReports = 0;
            public bool ShowAverageLastReportsRank = false;
            public int AverageMinimumStationsRequired = 0;
            //DION_DELETE public bool QuintileRollup = false;
            public bool ColorFormatQuintile = false;

            public bool ShowTestCounts = false;
            public int MinTestsRequired = 0;
            
            public int NumCalloutProjects = 0;
            public int NumOMTProjects = 0;
            public int ProjectTypeID = 0;

            public int ColumnType = 1;

            //This will be a computed amount
            public NPG.Song[] SongList = null;
            public int NumTests = 0;

            //used for doing the Average Computation
            public int TotalScore = 0;
            public int TotalProjects = 0;


            
            public CMM.ResearchAnalystReport.Project[] ProjectList = null;


            //variables so we only have to pull once
            public CMM.BreakoutScale BreakoutScale = null;
            public CMM.ProjectType ProjectType = null;
            public CMM.Station StationInformation = new CMM.Station();
            public string ProjectTypeHeader = "";
            public string BreakoutFullName = "";

            /*************************************************************************/

            /*************************************************************************/
            public Breakout() { }
            public Breakout(int researchAnalystReportBreakoutID)
            {
                string localFunction = "ResearchAnalystReport.Breakout()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-information");
                    data.AddParam("@ResearchAnalystReportBreakoutID", researchAnalystReportBreakoutID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.Breaout.LoadRecord(" + function + ")";

                try
                {
                    this.ResearchAnalystReportBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportBreakoutID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.BreakoutScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleID", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                    this.QuintileSetupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupTypeID", localFunction));
                    this.QuintileSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupID", localFunction));
                    this.ShowAverageLastReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowAverageLastReports", localFunction));
                    this.ShowAverageLastReportsRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAverageLastReportsRank", localFunction));
                    this.ColorFormatQuintile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorFormatQuintile", localFunction));
                    this.AverageMinimumStationsRequired = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AverageMinimumStationsRequired", localFunction));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", localFunction));
                    this.ShowTestCounts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTestCounts", localFunction));
                    this.MinTestsRequired = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinTestsRequired", localFunction));
                    this.ColumnType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColumnType", localFunction));

                    if (this.ColumnType == ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE)
                    {
                        if (this.StationID > 0)
                        {
                            this.StationID = 0;
                            this.Update("StationID", this.StationID);
                        }
                    }

                    this.ProjectType = new ProjectType(this.ProjectTypeID);
                    this.BreakoutScale = new BreakoutScale(this.BreakoutScaleID);
                    this.ProjectTypeHeader = this.ProjectType.ResearchMashupProjectLabel;
                    this.BreakoutFullName = this.BreakoutScale.WriteFullName();
                    if (this.StationID > 0)
                    {
                        this.StationInformation = new CMM.Station(this.StationID);
                    }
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
            public void Add()
            {
                string localFunction = "ResearchAnalystReport.Breakout.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    data.AddParam("@BreakoutScaleID", this.BreakoutScaleID);
                    data.AddParam("@StationID", this.StationID);
                    this.ResearchAnalystReportBreakoutID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.Breakout.MasterTableID, fieldName, this.ResearchAnalystReportBreakoutID, fieldValue, trackChanges);
            }
            public static void Update(int researchAnalystReportBrekaoutID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.ResearchAnalystReport.Breakout breakout = new Breakout(researchAnalystReportBrekaoutID);
                breakout.Update(fieldName, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportBreakoutID)
            {
                string localFunction = "ResearchAnalystReport.Breakout.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-remove");
                    data.AddParam("@ResearchAnalystReportBreakoutID", researchAnalystReportBreakoutID);
                    data.Execute();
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
            public static ResearchAnalystReport.Breakout[] List(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Breakout.List";
                ResearchAnalystReport.Breakout[] list = new ResearchAnalystReport.Breakout[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.Breakout[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.Breakout();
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


            public static void UpdateBreakoutShowOrder()
            {
                string researchAnalystReportBreakoutIDList = CMM.Functions.FormData("ResearchAnalystReportBreakoutID");
                UpdateBreakoutShowOrder(researchAnalystReportBreakoutIDList);

            }
            public static void UpdateBreakoutShowOrder(string researchAnalystReportBreakoutIDList)
            {
                string[] researchAnalystReportBreakoutArray = CMM.Functions.Split(researchAnalystReportBreakoutIDList);
                int showOrder = 0;
                for (int counter = 0; counter < researchAnalystReportBreakoutArray.Length; counter++)
                {
                    int researchAnalystReportBreakoutID = Functions.cmm_cint(researchAnalystReportBreakoutArray[counter]);
                    if (researchAnalystReportBreakoutID > 0)
                    {
                        showOrder++;
                        CMM.ResearchAnalystReport.Breakout.Update(researchAnalystReportBreakoutID, "ShowOrder", showOrder);

                    }
                }
            }

            public static void ReOrder(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Breakout.ReOrder()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-reorder");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static ResearchAnalystReport.Breakout[] ListByStation(int researchAnalystReportID, int stationID)
            {
                string localFunction = "ResearchAnalystReport.Breakout.ListByStation";
                ResearchAnalystReport.Breakout[] list = new ResearchAnalystReport.Breakout[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-list-by-station");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.Breakout[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.Breakout();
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
            public static ResearchAnalystReport.Breakout[] TagProjectCount(int researchAnalystReportID, ResearchAnalystReport.Breakout[] reportBreakoutList)
            {
                ResearchAnalystReport.Breakout.ProjectCount[] projectCountList = ResearchAnalystReport.Breakout.ProjectCount.List(researchAnalystReportID);

                for (int breakoutCounter = 0; breakoutCounter < reportBreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = reportBreakoutList[breakoutCounter];
                    for (int projectCounter = 0; projectCounter < projectCountList.Length; projectCounter++)
                    {
                        ResearchAnalystReport.Breakout.ProjectCount reportProject = projectCountList[projectCounter];                

                        if (reportBreakout.StationID == reportProject.StationID)
                        {
                            if (reportBreakout.BreakoutScaleID == reportProject.BreakoutScaleID)
                            {
                                if ((reportBreakout.ProjectTypeID == 0) || (reportBreakout.ProjectTypeID == reportProject.ProjectTypeID))
                                {
                                    switch (reportProject.ProjectTypeID)
                                    {
                                        case 4: //callout

                                            reportBreakout.NumCalloutProjects++;
                                            break;
                                        case 103://omt
                                            reportBreakout.NumOMTProjects++;
                                            break;
                                    }
                                }
                                   
                            }
                        }
                        
                    }
                }

                return reportBreakoutList;
            }
             public string ExcelHeaderScores(CMM.Station station, CMM.BreakoutScale breakoutScale)
            {
                string projectHeader = "";
                string stationHeader = "";
                string breakoutHeader = "";

                if (station != null)
                {
                    stationHeader = station.StationName + " ";
                }

                projectHeader = "TEST SCORES: ";

                breakoutHeader = breakoutScale.BreakoutName + " " + breakoutScale.ScaleName;

                return stationHeader + projectHeader + breakoutHeader;

            }
             public string ExcelHeaderNumProjects(CMM.Station station, CMM.BreakoutScale breakoutScale)
            {
                string projectHeader = "";
                string stationHeader = "";
                string testHeader = "";
                string breakoutHeader = "";

                if (station != null)
                {
                    stationHeader = station.StationName + " | ";
                }
                else
                {
                    stationHeader = "All Stations | ";
                }

                //get the project type
                projectHeader = ProjectType.GetMashupProjectTypeName(this.ProjectTypeID);
                projectHeader += " | ";                

                testHeader = "# Projects | ";

                breakoutHeader = breakoutScale.BreakoutName + " " + breakoutScale.ScaleName;
                return stationHeader + projectHeader + testHeader + breakoutHeader;

            }
             public string ExcelHeaderMostRecent(CMM.Station station, CMM.BreakoutScale breakoutScale)
            {
                string projectTypeHeader = "";
                string stationHeader = "";
                string mostRecentHeader = "";
                string breakoutHeader = "";

                if (station != null)
                {
                    stationHeader = station.StationName + " | ";
                }

                projectTypeHeader = CMM.ProjectType.GetMashupProjectTypeName(this.ProjectTypeID);
                projectTypeHeader += " | ";
                

                mostRecentHeader = "Most Recent | ";

                breakoutHeader = breakoutScale.BreakoutName + " " + breakoutScale.ScaleName;
                return stationHeader + projectTypeHeader + mostRecentHeader + breakoutHeader;

            }
             public string ExcelHeaderAverage(CMM.Station station, CMM.BreakoutScale breakoutScale)
            {
                string projectTypeHeader = "";
                string stationHeader = "";
                string breakoutHeader = "";
                string averageHeader = "";

                if (station != null)
                {
                    stationHeader = station.StationName + " | ";
                }
                else
                {
                    stationHeader = "All Stations | ";
                }

                projectTypeHeader = ProjectType.GetMashupProjectTypeName(this.ProjectTypeID);
                projectTypeHeader += " | ";

                if (this.ShowAverageLastReports > 1)
                {
                    averageHeader = "Avg | Last " + this.ShowAverageLastReports + " | ";
                }
                else
                {
                    averageHeader = "Avg | Last | ";

                }

                breakoutHeader = breakoutScale.BreakoutName + " " + breakoutScale.ScaleName;

                return stationHeader + projectTypeHeader + averageHeader + breakoutHeader;

            }
             public string ExcelHeaderAverageRank(CMM.Station station, CMM.BreakoutScale breakoutScale)
            {
                string projectTypeHeader = "";
                string stationHeader = "";
                string breakoutHeader = "";
                string averageHeader = "";

                if (station != null)
                {
                    stationHeader = station.StationName + " | ";
                }
                else
                {
                    stationHeader = "All Stations | ";
                }

                projectTypeHeader = ProjectType.GetMashupProjectTypeName(this.ProjectTypeID);
                projectTypeHeader += " | ";
               
                if (this.ShowAverageLastReports > 1)
                {
                    averageHeader = "Avg | Last " + this.ShowAverageLastReports + " | Rank | ";
                }
                else
                {
                    averageHeader = "Avg | Last | Rank | ";

                }

                breakoutHeader = breakoutScale.BreakoutName + " " + breakoutScale.ScaleName;

                return stationHeader + projectTypeHeader + averageHeader + breakoutHeader;

            }
            public static ResearchAnalystReport.Breakout Find(ResearchAnalystReport.Breakout[] theList, int researchAnalystReportBreakoutID)
            {
                ResearchAnalystReport.Breakout findRecord = new Breakout();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.Breakout checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportBreakoutID == researchAnalystReportBreakoutID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }

            public NPG.Song FindSong(int mediabaseSongID)
            {
                NPG.Song npgSong = new NPG.Song();

                for (int songCounter = 0; songCounter < this.SongList.Length; songCounter++)
                {
                    NPG.Song findSong = this.SongList[songCounter];
                    if (findSong.MediabaseSongID == mediabaseSongID)
                    {
                        return findSong;
                    }
                }

                return npgSong;
            }
           
            /*************************************************************************/
            /*************************************************************************/


            /*************************************************************************/
            /*************************************************************************/
            /*************************************************************************/
            public class ProjectCount
            {
                /* This class is used to 
                /*************************************************************************/
                public int ProjectTypeID = 0;
                public int BreakoutScaleID = 0;
                public int StationID = 0;
                /*************************************************************************/

                /*************************************************************************/
                public ProjectCount()
                { }
                public void LoadRecord(DataRow row, string function)
                {
                    string localFunction = "Breakout.ProjectCount.LoadRecord";

                    try
                    {
                        this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID"));
                        this.BreakoutScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleID", function));
                        this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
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
                public static ResearchAnalystReport.Breakout.ProjectCount[] List(int researchAnalystReportID)
                {
                    string localFunction = "ResearchAnalystReport.Breakout.ProjectCount.List";
                    ResearchAnalystReport.Breakout.ProjectCount[] list = new ResearchAnalystReport.Breakout.ProjectCount[0];
                    DatabaseConnect data = new DatabaseConnect();
                    System.Data.DataTable dt = null;
                    int counter = 0;

                    try
                    {
                        data.StoredProcedure = "ResearchAnalystReport_Process";
                        data.AddParam("@Type", "research-analyst-report-breakout-list-with-project-counts");
                        data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                        dt = data.GetData(true, localFunction);
                        list = new ResearchAnalystReport.Breakout.ProjectCount[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new ResearchAnalystReport.Breakout.ProjectCount();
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
            }
        }

        /*************************************************************************/
        /*************************************************************************/
        public class BreakoutMap
        {
            /*************************************************************************/
            public const int MasterTableID = 380; //ResearchAnalystReportBreakoutMap
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportBreakoutMapID = 0;
            public int ResearchAnalystReportBreakoutID = 0;
            public int StationID = 0;          
            public int MapToBreakoutID = 0;
            public int ProjectID = 0;

            /*************************************************************************/

            /*************************************************************************/
            public BreakoutMap() { }
            public BreakoutMap(int researchAnalystBreakoutMapID)
            {
                string localFunction = "ResearchAnalystReport.BreakoutMap()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-map-information");
                    data.AddParam("@ResearchAnalystBreakoutMapID", researchAnalystBreakoutMapID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.Breaout.LoadRecord(" + function + ")";

                try
                {
                    this.ResearchAnalystReportBreakoutMapID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportBreakoutMapID", localFunction));
                    this.ResearchAnalystReportBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportBreakoutID", localFunction));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.MapToBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MapToBreakoutID", localFunction));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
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
            public void Add()
            {
                if (this.ProjectID == 0 )
                {
                    return;
                }

                if (this.ResearchAnalystReportBreakoutID == 0)
                {
                    return;
                }

                string localFunction = "ResearchAnalystReport.BreakoutMap.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-map-add-v2");
                    data.AddParam("@ResearchAnalystReportBreakoutID", this.ResearchAnalystReportBreakoutID);
                    data.AddParam("@ProjectID", this.ProjectID);
                    data.AddParam("@BreakoutID", this.MapToBreakoutID);
                    this.ResearchAnalystReportBreakoutMapID = Functions.cmm_cint(data.NewID(true));                    
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.BreakoutMap.MasterTableID, fieldName, this.ResearchAnalystReportBreakoutMapID, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportBreakoutMapID)
            {
                string localFunction = "ResearchAnalystReport.Breakout.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-map-remove");
                    data.AddParam("@ResearchAnalystReportBreakoutMapID", researchAnalystReportBreakoutMapID);
                    data.Execute();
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
            public static ResearchAnalystReport.BreakoutMap[] List(int researchAnalystReportBreakoutID)
            {
                string localFunction = "ResearchAnalystReport.BreakoutMap.List";
                ResearchAnalystReport.BreakoutMap[] list = new ResearchAnalystReport.BreakoutMap[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-breakout-map-list-v2");
                    data.AddParam("@ResearchAnalystReportBreakoutID", researchAnalystReportBreakoutID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.BreakoutMap[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.BreakoutMap();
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


            /*************************************************************************/
            /*************************************************************************/
            /*************************************************************************/
            public class ProjectCount
            {
                /* This class is used to 
                /*************************************************************************/
                public int ProjectTypeID = 0;
                public int BreakoutScaleID = 0;
                public int StationID = 0;
                /*************************************************************************/

                /*************************************************************************/
                public ProjectCount()
                { }
                public void LoadRecord(DataRow row, string function)
                {
                    string localFunction = "Breakout.ProjectCount.LoadRecord";

                    try
                    {
                        this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID"));
                        this.BreakoutScaleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutScaleID", function));
                        this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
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
                public static ResearchAnalystReport.Breakout.ProjectCount[] List(int researchAnalystReportID)
                {
                    string localFunction = "ResearchAnalystReport.Breakout.ProjectCount.List";
                    ResearchAnalystReport.Breakout.ProjectCount[] list = new ResearchAnalystReport.Breakout.ProjectCount[0];
                    DatabaseConnect data = new DatabaseConnect();
                    System.Data.DataTable dt = null;
                    int counter = 0;

                    try
                    {
                        data.StoredProcedure = "ResearchAnalystReport_Process";
                        data.AddParam("@Type", "research-analyst-report-breakout-list-with-project-counts");
                        data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                        dt = data.GetData(true, localFunction);
                        list = new ResearchAnalystReport.Breakout.ProjectCount[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new ResearchAnalystReport.Breakout.ProjectCount();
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
            }
        }

        /*************************************************************************/
        /*************************************************************************/
        public class Field
        {
            /*************************************************************************/
            public const int MasterTableID = 364; //ResearchAnalystReportField
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportFieldID = 0;
            public int ResearchAnalystReportID = 0;
            public int ResearchAnalystFieldID = 0;
            public int ResearchAnalystReportBreakoutID = 0;
            public int ResearchAnalystReportSpinOptionID = 0;
            public int ResearchAnalystReportStationID = 0;
            public int StationID = 0;
            public int MarketID = 0;

            public string FieldHeader = "";
            public bool ShowColumn = false;
            public int ShowOrder = 0;

            public bool BreakoutMostRecent = false;
            public bool BreakoutNumProjects = false;
            public bool BreakoutAverage = false;
            public bool BreakoutAverageRank =  false;
            public int BreakoutAverageProjectCount = 0;
            public bool BreakoutIndividualProjects = false;
            public bool BreakoutShowScore = false;
            public int BreakoutStationID = 0;
            public bool BreakoutQuintile = false;

            public bool SpinNumStations = false;

            public bool SpinCounts = false;
            public bool SpinCountsRank = false;

            public bool SpinAverageStationsAll = false;
            public bool SpinAverageStationsAllRank = false;

            public bool SpinAverageStationsSpun = false;
            public bool SpinAverageStationsSpunRank = false;
            public int SpinStationID = 0;           

            public bool BlankColumn = false;
            public bool PrimarySort = false;
            public int ProjectID = 0;
            public bool AutoFit = false;
            public int FieldWidth = 0;
            public bool NewField = false;
            public int ResearchAnalystReportGSelectorID = 0;


            public bool GSelectorCategory = false;
            public bool GSelectorTempo = false;
            public bool GSelectorMood = false;
            public bool GSelectorEnergy = false;
            public bool GSelectorSoundCode = false;
            public bool GSelectorGenre = false;
            public bool GSelectorTheme = false;
            public bool GSelectorContent = false;
            public bool GSelectorMusicPointID = false;
            public bool GSelectorMostRecent = false;
            public int GSelectorMostRecentWeekNum = 0;
            public string GSelectorLogDate = "";


            public bool StationTAA = false;
            public bool StationTAAMostRecent = false;
            public int StationTAAMostRecentWeek = 0;
            public string StationTAADate = "";
            public bool StationTAAShowDifference = false;
            public bool StationTAARank= false;

            public bool TAAAverage = false;
            public bool TAAAverageMostRecent = false;
            public int TAAAverageMostRecentWeek = 0;
            public string TAAAverageDate = "";


            public int ProjectTypeID = 0;
            public bool AutoGenerateProjects = false;

            //non-db
            public string HeaderStyleName = "CMM_HEADER";

            //
            public bool ValidField = false; //this will be used to decide if the field still exisgts
            public int ExcelColumnOrder = 0;

            /*************************************************************************/

            /*************************************************************************/
            public Field() { }
            public Field(int researchAnalystReportFieldID)
            {
                string localFunction = "ResearchAnalystReport.Field()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-information");
                    data.AddParam("@ResearchAnalystReportFieldID", researchAnalystReportFieldID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.Field.LoadRecord(" + function + ")";

                try
                {
                    this.ResearchAnalystReportFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportFieldID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.ResearchAnalystFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystFieldID", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                    this.ResearchAnalystReportBreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportBreakoutID", localFunction));
                    this.ResearchAnalystReportSpinOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportSpinOptionID", localFunction));
                    this.ResearchAnalystReportStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportStationID", localFunction));
                    this.FieldHeader = DatabaseConnect.DataRowField(row, "FieldHeader", localFunction);
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.ShowColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowColumn", localFunction));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));

                    this.BreakoutMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutMostRecent", localFunction));
                    this.BreakoutAverage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutAverage", localFunction));
                    this.BreakoutAverageRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutAverageRank", localFunction));
                    this.BreakoutAverageProjectCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutAverageProjectCount", localFunction));
                    this.BreakoutNumProjects = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutNumProjects", localFunction));
                    this.BreakoutIndividualProjects = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutIndividualProjects", localFunction));
                    this.BreakoutShowScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutShowScore", localFunction));
                    this.BreakoutStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutStationID", localFunction));
                    this.BreakoutQuintile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BreakoutQuintile", localFunction));

                    this.StationTAARank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationTAARank", localFunction));
                    this.SpinNumStations = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinNumStations", localFunction));

                    this.SpinCounts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinCounts", localFunction));
                    this.SpinCountsRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinCountsRank", localFunction));

                    this.SpinAverageStationsAll = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinAverageStationsAll", localFunction));
                    this.SpinAverageStationsAllRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinAverageStationsAllRank", localFunction));

                    this.SpinAverageStationsSpun = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinAverageStationsSpun", localFunction));
                    this.SpinAverageStationsSpunRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinAverageStationsSpunRank", localFunction));
                    this.SpinStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinStationID", localFunction));
                    this.BlankColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BlankColumn", localFunction));
                    this.PrimarySort = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PrimarySort", localFunction));
                    this.AutoFit = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AutoFit", localFunction));
                    this.FieldWidth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldWidth", localFunction));
                    this.NewField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewField", localFunction));
                    this.ResearchAnalystReportGSelectorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportGSelectorID", localFunction));
                    this.GSelectorCategory = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorCategory", localFunction));
                    this.GSelectorTempo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTempo", localFunction));
                    this.GSelectorMood = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorMood", localFunction));
                    this.GSelectorEnergy = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorEnergy", localFunction));
                    this.GSelectorSoundCode = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorSoundCode", localFunction));
                    this.GSelectorGenre = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorGenre", localFunction));
                    this.GSelectorTheme = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTheme", localFunction));
                    this.GSelectorContent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorContent", localFunction));
                    this.GSelectorMusicPointID = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorMusicPointID", localFunction));
                    this.GSelectorMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorMostRecent", localFunction));
                    this.GSelectorLogDate = DatabaseConnect.DataRowField(row, "GSelectorLogDate", localFunction);
                    this.GSelectorMostRecentWeekNum = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorMostRecentWeekNum", localFunction));


                    this.StationTAA = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationTAA", localFunction));
                    this.StationTAAMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationTAAMostRecent", localFunction));
                    this.StationTAADate = DatabaseConnect.DataRowField(row, "StationTAADate", localFunction);
                    this.StationTAAMostRecentWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationTAAMostRecentWeek", localFunction));
                    this.StationTAAShowDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationTAAShowDifference", localFunction));



                    this.TAAAverage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TAAAverage", localFunction));
                    this.TAAAverageMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TAAAverageMostRecent", localFunction));
                    this.TAAAverageDate = DatabaseConnect.DataRowField(row, "TAAAverageDate", localFunction);
                    this.TAAAverageMostRecentWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TAAAverageMostRecentWeek", localFunction));


                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", localFunction));
                    this.AutoGenerateProjects = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AutoGenerateProjects", localFunction));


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
            public void Add()
            {
                string localFunction = "ResearchAnalystReport.Field.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    this.ResearchAnalystReportFieldID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();                    
                }
            }
            public static void Update(int researchAnalystReportFieldID, string fieldName, object fieldValue)
            {
                CMM.ResearchAnalystReport.Field reportField = new ResearchAnalystReport.Field(researchAnalystReportFieldID);
                reportField.Update(fieldName, fieldValue);
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                
                CMM.Data.UpdateField(ResearchAnalystReport.Field.MasterTableID, fieldName, this.ResearchAnalystReportFieldID, fieldValue, trackChanges);                
            }
            public static void Remove(int researchAnalystReportFieldID)
            {
                string localFunction = "ResearchAnalystReport.Field.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-remove");
                    data.AddParam("@ResearchAnalystReportFieldID", researchAnalystReportFieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void RemoveAll(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Field.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-remove-all");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Remove()
            {
                Remove(this.ResearchAnalystReportFieldID);
            }
            public ResearchAnalystReport.Field DeepCopy()
            {
                ResearchAnalystReport.Field reportField = (ResearchAnalystReport.Field)this.MemberwiseClone();
                return reportField;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static void ReOrder(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Field.ReOrder()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-reorder");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void SetSortOrder(int researchAnalystReportID, int researchAnalystReportFieldID)
            {
                string localFunction = "ResearchAnalystReport.Field.ResetSortOrder()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-set-sort-order");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.AddParam("@ResearchAnalystReportFieldID", researchAnalystReportFieldID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void FieldHeaderUpdate(int researchAnalystReportFieldID, string fieldHeaderName)
            {
                CMM.ResearchAnalystReport.Field reportField = new CMM.ResearchAnalystReport.Field(researchAnalystReportFieldID);

                

                reportField.Update("FieldHeader", fieldHeaderName);
            }
            /*************************************************************************/

            /*************************************************************************/

            public static ResearchAnalystReport.Field[] List(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Field.List";
                ResearchAnalystReport.Field[] list = new ResearchAnalystReport.Field[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-field-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.Field[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.Field();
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
            public bool AllowEdit()
            {
                if (this.BlankColumn)
                {
                    return false;
                }
                if (this.ResearchAnalystReportBreakoutID > 0)
                {
                    if (this.BreakoutIndividualProjects)
                    {
                        return false;
                    }
                }
                return true;
            }
            public bool AllowSort()
            {
                if (this.PrimarySort)
                {
                    return false;
                }

                if (this.BlankColumn)
                {
                    return false;
                }
                if (this.ResearchAnalystReportBreakoutID > 0)
                {
                    if ((this.BreakoutIndividualProjects) || (this.BreakoutNumProjects))
                    {
                        return false;
                    }

                }

                if (this.ResearchAnalystReportSpinOptionID > 0)
                {
                    if (this.SpinNumStations)
                    {
                        return false;
                    }
                }

                switch (this.ResearchAnalystFieldID)
                {
                    case ResearchAnalystField.FIELD_MBSID:
                    case ResearchAnalystField.FIELD_GENRE:
                    case ResearchAnalystField.FIELD_TEMPO:
                    case ResearchAnalystField.FIELD_GRC:
                    case ResearchAnalystField.FIELD_TITLE:
                        return false;
                }
                return true;
            }

            public void CheckIfFieldExists(ResearchAnalystReport.Field[] currentList)
            {
                this.NewField = true;

                for (int currentCounter = 0; currentCounter < currentList.Length; currentCounter++)
                {
                    ResearchAnalystReport.Field reportField = currentList[currentCounter];

                    //if we want to check a gselector
                    if (this.ResearchAnalystReportGSelectorID > 0)
                    {
                        this.NewField = true;

                        //if we found the same ID
                        if (reportField.ResearchAnalystReportGSelectorID == this.ResearchAnalystReportGSelectorID)
                        {
                            if (reportField.GSelectorMostRecent == this.GSelectorMostRecent)
                            {
                                if (reportField.GSelectorMostRecentWeekNum == this.GSelectorMostRecentWeekNum)
                                {
                                    if (reportField.GSelectorLogDate == this.GSelectorLogDate)
                                    {
                                        if ((reportField.GSelectorCategory == this.GSelectorCategory) && 
                                            (reportField.GSelectorTempo == this.GSelectorTempo) &&
                                            (reportField.GSelectorMood == this.GSelectorMood) &&
                                            (reportField.GSelectorEnergy == this.GSelectorEnergy) &&
                                            (reportField.GSelectorSoundCode == this.GSelectorSoundCode) &&
                                            (reportField.GSelectorGenre == this.GSelectorGenre) &&
                                            (reportField.GSelectorTheme == this.GSelectorTheme) &&
                                            (reportField.GSelectorMusicPointID == this.GSelectorMusicPointID))
                                        {
                                            //then this already exists
                                            this.NewField = false;
                                            reportField.ValidField = true; 
                                            break;
                                        }
                                    }
                                }
                            }

                        }
                    }

                    //if we want to check a station TAA and we found the same 
                    if ((this.ResearchAnalystReportStationID > 0) && (reportField.ResearchAnalystReportStationID == this.ResearchAnalystReportStationID))
                    {
                        //check all the fields and if they match, this isn't new
                        if ((reportField.StationTAA == this.StationTAA) &&
                        (reportField.StationTAAMostRecent == this.StationTAAMostRecent) &&
                        (reportField.StationTAAMostRecentWeek == this.StationTAAMostRecentWeek) &&
                        (reportField.StationTAADate == this.StationTAADate) &&
                        (reportField.StationTAAShowDifference == this.StationTAAShowDifference) &&
                        (reportField.StationTAARank == this.StationTAARank))
                        {
                            //then this already exists
                            this.NewField = false;
                            reportField.ValidField = true;
                            break;
                        }
                    }

                    //for TAA Average Fields
                    if (this.TAAAverage)
                    {
                        //check all the fields and if they match, this isn't new
                        if ((reportField.TAAAverageMostRecent == this.TAAAverageMostRecent) &&
                        (reportField.TAAAverageMostRecentWeek == this.TAAAverageMostRecentWeek) &&
                        (reportField.TAAAverageDate == this.TAAAverageDate))
                        {
                            //then this already exists
                            this.NewField = false;
                            reportField.ValidField = true;
                            break;
                        }
                    }

                    //if we want to check a station TAA and we found the same 
                    if ((this.ResearchAnalystReportBreakoutID > 0) && (reportField.ResearchAnalystReportBreakoutID == this.ResearchAnalystReportBreakoutID))
                    {
                        if (reportField.AutoGenerateProjects)
                        {
                            //check all the fields and if they match, this isn't new
                            if ((reportField.ProjectTypeID == this.ProjectTypeID) &&
                                (reportField.AutoGenerateProjects == this.AutoGenerateProjects))
                            {
                                //then this already exists
                                this.NewField = false;
                                reportField.ValidField = true;
                                break;
                            }
                        }
                        else
                        {
                            //check all the fields and if they match, this isn't new
                            if ((reportField.BreakoutShowScore == this.BreakoutShowScore) &&
                                (reportField.BreakoutStationID == this.BreakoutStationID) &&
                                (reportField.BreakoutNumProjects == this.BreakoutNumProjects) &&
                                (reportField.BreakoutMostRecent == this.BreakoutMostRecent) &&
                                (reportField.BreakoutAverage == this.BreakoutAverage) &&
                                (reportField.BreakoutAverageRank == this.BreakoutAverageRank) &&
                                (reportField.BreakoutQuintile == this.BreakoutQuintile) && 
                                (reportField.ProjectID == this.ProjectID))
                            {
                                //then this already exists
                                this.NewField = false;
                                reportField.ValidField = true;
                                break;
                            }


                        }

                    }

                    //if we want to check a station TAA and we found the same 
                    if ((this.ResearchAnalystReportSpinOptionID > 0) && (reportField.ResearchAnalystReportSpinOptionID == this.ResearchAnalystReportSpinOptionID))
                    {
                        //check all the fields and if they match, this isn't new
                        if ((reportField.SpinStationID == this.SpinStationID) &&
                            (reportField.SpinCounts == this.SpinCounts) &&
                            (reportField.SpinCountsRank == this.SpinCountsRank) &&
                            (reportField.SpinNumStations == this.SpinNumStations) && 
                            (reportField.SpinAverageStationsSpun == this.SpinAverageStationsSpun) &&
                            (reportField.SpinAverageStationsSpunRank == this.SpinAverageStationsSpunRank) &&
                            (reportField.SpinAverageStationsAll == this.SpinAverageStationsAll) &&
                            (reportField.SpinAverageStationsAllRank == this.SpinAverageStationsAllRank))
                        {
                            //then this already exists
                            this.NewField = false;
                            reportField.ValidField = true;
                            break;
                        }
                    }

                }

            }
            /*************************************************************************/


        }

        /*************************************************************************/
        /*************************************************************************/
        public class AirplayLog
        {
            /*************************************************************************/
            public const int MasterTableID = 391; //ResearchAnalystReportAirplayLOg
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportAirplayLogID = 0;
            public int ResearchAnalystReportID = 0;
            public string TabName = "";
            public int ShowOrder = 0;

            public int GSelectorServerDatabaseID = 0;

            //Non-db
            public AirplayLogStation[] StationList = null;
           

            /*************************************************************************/

            /*************************************************************************/
            public AirplayLog() { }
            public AirplayLog(int researchAnalystReportAirplayLogID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLog()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-information");
                    data.AddParam("@ResearchAnalystReportAirplayLogID", researchAnalystReportAirplayLogID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.AirplayLog.LoadRecord(" + function + ")";

                try
                {
                    this.ResearchAnalystReportAirplayLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportAirplayLogID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.TabName = DatabaseConnect.DataRowField(row, "TabName", localFunction);
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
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
            public void Add()
            {
                string localFunction = "ResearchAnalystReport.AirplayLog.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    this.ResearchAnalystReportAirplayLogID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.AirplayLog.MasterTableID, fieldName, this.ResearchAnalystReportAirplayLogID, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportAirplayLogID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLog.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-remove");
                    data.AddParam("@ResearchAnalystReportAirplayLogID", researchAnalystReportAirplayLogID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static string UpdateTabName(int researchAnalystReportAirplayLogID, string tabName)
            {
                if (string.IsNullOrEmpty(tabName))
                {
                    tabName = "SBS Log";
                }

                CMM.ResearchAnalystReport.AirplayLog airplayLog = new AirplayLog(researchAnalystReportAirplayLogID);
                airplayLog.Update("TabName", tabName);

                
                return JSON.jsonWrite(true, airplayLog.ResearchAnalystReportAirplayLogID.ToString());
            }
            /*************************************************************************/

            /*************************************************************************/

            public static string ProcessNewAirplayOption()
            {
                //try and get the ID
                int researchAnalystReportAirplayLogID = CMM.Functions.FormDataNumber("ResearchAnalystReportAirplayLogID");
                int researchAnalystReportID = CMM.Functions.FormDataNumber("ResearchAnalystReportID");
                string tabName = CMM.Functions.FormData("TabName");
                string airplayLogDate = CMM.Functions.FormDataDate("AirplayLogDate");
                bool airplayLogDateYesterday = CMM.Functions.FormDataBool("AirplayLogDateYesterday");
                string[] stationListArray = CMM.Functions.Split(Functions.FormData("AddAirplayStationLogID"));

                //if there is no tab name, then create auto name and regardless, replace slashes, with daashes
                #region
                if (string.IsNullOrEmpty(tabName))
                {
                    tabName = "Log " + airplayLogDate;
                }
                tabName = Functions.cmm_replace(tabName, "/", "-");
                #endregion

                //let's add one
                if (researchAnalystReportAirplayLogID == 0)
                {
                    CMM.ResearchAnalystReport.AirplayLog airplayLog = new AirplayLog();
                    airplayLog.ResearchAnalystReportID = researchAnalystReportID;
                    airplayLog.Add();
                    airplayLog.Update("TabName", tabName);
                    researchAnalystReportAirplayLogID = airplayLog.ResearchAnalystReportAirplayLogID;
                }

                //now that we either have the new ID we can add the stations
                for (int stationCounter = 0; stationCounter < stationListArray.Length; stationCounter++)
                {
                    int stationID = Functions.cmm_cint(stationListArray[stationCounter]);
                    if (stationID > 0)
                    {
                        CMM.ResearchAnalystReport.AirplayLogStation airplayLogStation = new AirplayLogStation();
                        airplayLogStation.ResearchAnalystReportAirplayLogID = researchAnalystReportAirplayLogID;
                        airplayLogStation.StationID = stationID;
                        airplayLogStation.AirplayLogDate = airplayLogDate;
                        airplayLogStation.AirplayLogDateYesterday = airplayLogDateYesterday;
                        airplayLogStation.Add();
                    }
                }

                return CMM.JSON.jsonWrite(true, researchAnalystReportAirplayLogID.ToString());

            }
            /*************************************************************************/

            /*************************************************************************/
            public void LoadStations()
            {
                //load the station records associated with this log
                this.StationList = AirplayLogStation.List(this.ResearchAnalystReportAirplayLogID);                                 
            }
            public void LoadStationsAirplayLogs(bool loadSpotBreaks)
            {               
                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    CMM.ResearchAnalystReport.AirplayLogStation airplayLogStation = this.StationList[stationCounter];
                    airplayLogStation.LoadDailyLogs(loadSpotBreaks);
                }
            }

            public static ResearchAnalystReport.AirplayLog[] List(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLog.List";
                ResearchAnalystReport.AirplayLog[] list = new ResearchAnalystReport.AirplayLog[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.AirplayLog[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.AirplayLog();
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
        }

        /*************************************************************************/
        /*************************************************************************/
        public class AirplayLogStation
        {

            /*************************************************************************/
            public const int MasterTableID = 392; //ResearchAnalystReportAirplayLogStation
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportAirplayLogStationID = 0;
            public int ResearchAnalystReportAirplayLogID = 0;
            public int StationID = 0;
            public string AirplayLogDate = "";
            public int ShowOrder = 0;
            public bool AirplayLogDateYesterday = false;

            //non-db
            public CMM.MediabaseAirPlayLogs[] DailyLog = null;
            public CMM.GSelectorScheduleLog[] ScheduleLog = null;
            public CMM.Station StationInformation = null;

            //for side by side log
            public int StartLogColumn = 0;


            //this is for validation that we have current logs
            public bool CurrentLogAvailable = false;
            /*************************************************************************/

            /*************************************************************************/
            public AirplayLogStation() { }
            public AirplayLogStation(int researchAnalystReportAirplayLogStationID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLogStation()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-station-information");
                    data.AddParam("@ResearchAnalystReportAirplayLogStationID", researchAnalystReportAirplayLogStationID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.Breaout.LoadRecord(" + function + ")";

                try
                {
                    this.ResearchAnalystReportAirplayLogStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportAirplayLogStationID", localFunction));
                    this.ResearchAnalystReportAirplayLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportAirplayLogID", localFunction));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                    this.AirplayLogDate = DatabaseConnect.DataRowField(row, "AirplayLogDate", localFunction);
                    this.AirplayLogDateYesterday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AirplayLogDateYesterday", localFunction));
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
            public void Add()
            {
                string localFunction = "ResearchAnalystReport.AirplayLogStation.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-station-add");
                    data.AddParam("@ResearchAnalystReportAirplayLogID", this.ResearchAnalystReportAirplayLogID);
                    data.AddParam("@StationID", this.StationID);
                    this.ResearchAnalystReportAirplayLogStationID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }

                if (this.ResearchAnalystReportAirplayLogStationID > 0)
                {
                    this.Update("AirplayLogDate", this.AirplayLogDate);
                    this.Update("AirplayLogDateYesterday", Functions.CBoolToNumber(this.AirplayLogDateYesterday));
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.AirplayLogStation.MasterTableID, fieldName, this.ResearchAnalystReportAirplayLogStationID, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportAirplayLogStationID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLogStation.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-station-remove");
                    data.AddParam("@ResearchAnalystReportAirplayLogStationID", researchAnalystReportAirplayLogStationID);
                    data.Execute();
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
            public static ResearchAnalystReport.AirplayLogStation[] List(int researchAnalystReportAirplayLogID)
            {
                string localFunction = "ResearchAnalystReport.AirplayLogStation.List";
                ResearchAnalystReport.AirplayLogStation[] list = new ResearchAnalystReport.AirplayLogStation[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-airplay-log-station-list");
                    data.AddParam("@ResearchAnalystReportAirplayLogID", researchAnalystReportAirplayLogID);
                    dt = data.GetData(true, localFunction);
                    list = new ResearchAnalystReport.AirplayLogStation[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new ResearchAnalystReport.AirplayLogStation();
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


            public void CombineDailyLogWithBreaks(CMM.MediabaseWebService.GetBreaks[] breakList)
            {
                int numRecords = this.DailyLog.Length;
                // + breakList.Length; 

                for (int logCounter = 0; logCounter < this.DailyLog.Length; logCounter++)
                {
                    CMM.MediabaseAirPlayLogs airplayLog = this.DailyLog[logCounter];
                    airplayLog.dtStartTime = Functions.GetDateTime(airplayLog.MonitorDateTime);
                }

                Array.Resize(ref this.DailyLog, numRecords + breakList.Length);
              
                for (int counter = 0; counter < breakList.Length; counter++)

                {
                    CMM.MediabaseWebService.GetBreaks getBreak = breakList[counter];
                    this.DailyLog[numRecords] = new MediabaseAirPlayLogs();

                    this.DailyLog[numRecords].MediabaseStationID = getBreak.MediabaseStationID;
                    this.DailyLog[numRecords].MonitorDateTime = getBreak.StartTime.ToString();
                    this.DailyLog[numRecords].dtStartTime = getBreak.StartTime;
                    this.DailyLog[numRecords].dtEndTime = getBreak.EndTime;
                    this.DailyLog[numRecords].SpotBreak = true;

                    this.DailyLog[numRecords].HourPart = Functions.GetHour(this.DailyLog[numRecords].MonitorDateTime);


                    numRecords++;
                }


                Array.Sort(this.DailyLog, delegate (MediabaseAirPlayLogs x, MediabaseAirPlayLogs y) { return x.dtStartTime.CompareTo(y.dtStartTime); });

            }
            public void LoadDailyLogs(bool loadSpotBreaks)
            {
                //get the cmm station and the log date in a better format
                CMM.Station station = this.StationInformation;

                //load the logs
                this.DailyLog = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(station.MediabaseStationID, this.AirplayLogDate, this.AirplayLogDate);

                this.DailyLog = CMM.MediabaseAirPlayLogs.MergeMasterMediabaseSongs(this.DailyLog);

                if (loadSpotBreaks)
                {
                    try
                    {
                        CMM.MediabaseWebService.GetBreaks[] breakList = CMM.MediabaseWebService.GetBreaks.Get(station.MediabaseStationID, this.AirplayLogDate, this.AirplayLogDate);
                        this.CombineDailyLogWithBreaks(breakList);
                    }
                    catch
                    {
                        //dion
                        Console.Write("Here");
                    }
                }


            }
            /*************************************************************************/

            /*************************************************************************/
            public static AirplayLogStation[] ValidateCurrentLogs(AirplayLogStation[] airplayLogStationList)
            {
                for (int counter = 0; counter < airplayLogStationList.Length; counter++)
                {
                    AirplayLogStation airplayLogStation = airplayLogStationList[counter];
                    airplayLogStation.ValidateCurrentLog();
                }

                return airplayLogStationList;
            }

            public void ValidateCurrentLog()
            {
                CMM.Station station = new CMM.Station(this.StationID);

                string startDate = "";

                if (this.AirplayLogDateYesterday)
                {
                    startDate = Functions.Yesterday();
                }
                else
                {
                    startDate = this.AirplayLogDate;
                }

                //if there isn't a starte date, then don't proceeds
                if (string.IsNullOrEmpty(startDate))
                {
                    return;
                }

                //if there isn't a mediabase station, don't proceed
                if (station.MediabaseStationID == 0)
                {
                    return;
                }

                //get list of dates
                 CMM.MediabaseAirPlayLogs.DailySpinsDateRange[] dateList = MediabaseAirPlayLogs.DailySpinsDateRange.ValidateDateRangeMediabaseStation(station.MediabaseStationID, startDate, startDate,false);

                //loop through all the dates and see if we have data
                for (int dateCounter = 0; dateCounter < dateList.Length; dateCounter++)
                {
                    CMM.MediabaseAirPlayLogs.DailySpinsDateRange dateRecord = dateList[dateCounter];

                    //if we found the date then check if it has records
                    if ((Functions.cmm_date(dateRecord.GroupDate) == Functions.cmm_date(startDate)))
                    {
                        //if it has records, then it's valid
                        if (dateRecord.NumRecords > 0)
                        {
                            this.CurrentLogAvailable = true;
                        }
                    }
                }
            }
            /*************************************************************************/

        }

        /*************************************************************************/
        /*************************************************************************/
        public class Project
        {
            /*************************************************************************/
            public const int MasterTableID = 365; //ResearchAnalystReportProject                                                 
            /*************************************************************************/

            /*************************************************************************/
            public int ResearchAnalystReportProjectID = 0;
            public int ResearchAnalystReportID = 0;
            public int ProjectID = 0;
            public int StationID = 0;
            public int ShowOrder = 0;
            public bool ShowScores = true;

            public CMM.Project ProjectInfo = null;
            public CMM.Test.TestData TestInfo = null;
            public NPG.Song[] SongList = null;


            public int SummaryColumn = 0;
            //for filtering
            public bool ValidRecord = false;

            /*************************************************************************/

            /*************************************************************************/
            public Project() { }
            public Project(int researchAnalystReportProjectID)
            {
                string localFunction = "CMM.NPG.Project()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-information");
                    data.AddParam("@ResearchAnalystReportProjectID", researchAnalystReportProjectID);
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
                    
                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "NPG.Project(" + function + ")";

                try
                {
                    this.ResearchAnalystReportProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportProjectID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                    this.ShowScores = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowScores", localFunction));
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
            public void Add()
            {
                string localFunction = "NPG.Project.Add()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    data.AddParam("@ProjectID", this.ProjectID);
                    this.ResearchAnalystReportProjectID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(CMM.ResearchAnalystReport.Project.MasterTableID, fieldName, this.ResearchAnalystReportProjectID, fieldValue, trackChanges);
            }
            public static void Update(int researchAnalystReportProjectID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.ResearchAnalystReport.Project npgProject = new Project(researchAnalystReportProjectID);
                npgProject.Update(fieldName, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportProjectID)
            {
                string localFunction = "CMM.NPG.Project.Remove()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-remove");
                    data.AddParam("@ResearchAnalystReportProjectID", researchAnalystReportProjectID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void RemoveAll(int researchAnalystReportID)
            {
                string localFunction = "CMM.NPG.Project.RemoveAll()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-remove-all");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static void RemoveAllByStation(int researchAnalystReportID, int stationID)
            {
                string localFunction = "CMM.NPG.Project.RemoveAll()";
                try
                {
                    DatabaseConnect data = new DatabaseConnect();
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-remove-all-by-station");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.AddParam("@StationID", stationID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public CMM.ResearchAnalystReport.Project DeepCopy()
            {
                CMM.ResearchAnalystReport.Project project = (CMM.ResearchAnalystReport.Project)this.MemberwiseClone();
                return project;
            }
            /*************************************************************************/

            /*************************************************************************/
            public static DropDownData[] DropDownList(ResearchAnalystReport.Project[] projectList)
            {
                DropDownData[] dropDownList = new DropDownData[projectList.Length + 1];
                int recordCounter = 0;


                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = "--- Select Project ---";


                for (int counter = 0; counter < projectList.Length; counter++)
                {
                    recordCounter++;
                    ResearchAnalystReport.Project reportProject = projectList[counter];
                    CMM.Project cmmProject = new CMM.Project(reportProject.ProjectID);

                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = reportProject.ProjectID.ToString();
                    dropDownList[recordCounter].DropDownDescription = cmmProject.Description ;
                }

                return dropDownList;

            }
            public static CMM.ResearchAnalystReport.Project[] List(int researchAnalystReportID)
            {
                string localFunction = "CMM.NPG.Project.List";
                CMM.ResearchAnalystReport.Project[] list = new CMM.ResearchAnalystReport.Project[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-list-V2");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);

                    dt = data.GetData(true, localFunction);
                    list = new CMM.ResearchAnalystReport.Project[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.ResearchAnalystReport.Project();
                        list[counter].LoadRecord(row, localFunction);

                        list[counter].ProjectInfo = new CMM.Project();
                        list[counter].ProjectInfo.LoadRecord(row, localFunction);
                        list[counter].ProjectInfo.SalesOrderInformation.LoadRecord(row, localFunction);
                        list[counter].ProjectInfo.SalesOrderInformation.ProjectTypeInformation.LoadRecord(row);
                        list[counter].ProjectInfo.SalesOrderInformation.StationInformation.LoadRecord(row);
                        list[counter].ProjectInfo.SalesOrderInformation.StationInformation.MediabaseFormatInformation.LoadRecord(row, localFunction);
                        list[counter].ProjectInfo.SalesOrderInformation.StationInformation.MarketInformation.LoadRecord(row);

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
            public static CMM.ResearchAnalystReport.Project[] ListByDate(int researchAnalystReportID, int stationID = 0)
            {
                string localFunction = "CMM.NPG.Project.ListByDate";
                CMM.ResearchAnalystReport.Project[] list = new CMM.ResearchAnalystReport.Project[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReport_Process";
                    data.AddParam("@Type", "research-analyst-report-project-list-by-date");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    list = new CMM.ResearchAnalystReport.Project[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.ResearchAnalystReport.Project();
                        list[counter].LoadRecord(row, localFunction);

                        list[counter].ProjectInfo = new CMM.Project();
                        list[counter].ProjectInfo.LoadRecord(row, localFunction);
                        list[counter].ProjectInfo.SalesOrderInformation.LoadRecord(row, localFunction);
                        list[counter].ProjectInfo.SalesOrderInformation.ProjectTypeInformation.LoadRecord(row);
                        list[counter].ProjectInfo.SalesOrderInformation.StationInformation.LoadRecord(row);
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
            public static void UpdateProjectShowOrder(CMM.ResearchAnalystReport.Project[] projectList)
            {
                int showOrder = 0;
                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    CMM.ResearchAnalystReport.Project npgProject = projectList[projectCounter];
                    showOrder++;
                    npgProject.ShowOrder = showOrder;
                    npgProject.Update("ShowOrder", npgProject.ShowOrder);

                }
                string researchAnalystReportProjectIDList = CMM.Functions.FormData("ResearchAnalystReportProjectID");
                UpdateProjectShowOrder(researchAnalystReportProjectIDList);

            }
            public static void UpdateProjectShowOrder()
            {
                string researchAnalystReportProjectIDList = CMM.Functions.FormData("ResearchAnalystReportProjectID");
                UpdateProjectShowOrder(researchAnalystReportProjectIDList);

            }
            public static void UpdateProjectShowOrder(string researchAnalystReportProjectIDList)
            {
                string[] researchAnalystReportProjectArray = CMM.Functions.Split(researchAnalystReportProjectIDList);
                int showOrder = 0;
                for (int counter = 0; counter < researchAnalystReportProjectArray.Length; counter++)
                {
                    int researchAnalystReportProjectID = Functions.cmm_cint(researchAnalystReportProjectArray[counter]);
                    if (researchAnalystReportProjectID > 0)
                    {
                        showOrder++;
                        CMM.ResearchAnalystReport.Project.Update(researchAnalystReportProjectID, "ShowOrder", showOrder);

                    }
                }
            }
            public static CMM.ResearchAnalystReport.Project[] SortByShowOrder(CMM.ResearchAnalystReport.Project[] projectList)
            {
                Array.Sort(projectList, delegate (CMM.ResearchAnalystReport.Project x, CMM.ResearchAnalystReport.Project y) { return x.ShowOrder.CompareTo(y.ShowOrder); });
                return projectList;

            }

            public static ResearchAnalystReport.Project Find(ResearchAnalystReport.Project[] theList, int researchAnalystReportProjectID)
            {
                ResearchAnalystReport.Project findRecord = new Project();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.Project checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportProjectID == researchAnalystReportProjectID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }
            public static ResearchAnalystReport.Project FindByProjectID(ResearchAnalystReport.Project[] theList, int projectID)
            {
                ResearchAnalystReport.Project findRecord = new Project();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.Project checkRecord = theList[counter];
                    if (checkRecord.ProjectID == projectID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }
            /*************************************************************************/

        }

        /*************************************************************************/
        /*************************************************************************/
        public class Genre
        {

            /************************************************************************************************/
            private const int MasterTableID = 432;
            /************************************************************************************************/

            /************************************************************************************************/
            public int ResearchAnalystReportGenreID = 0;
            public int ResearchAnalystReportID = 0;
            public int GenreID = 0;

            /************************************************************************************************/

            /************************************************************************************************/
            public Genre() { }
            public Genre(int researchAnalystReportGenreID)
            {
                string localFunction = "ResearchAnalystReport.Genre({)";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReportGenre_Processes";
                    data.AddParam("@Type", "research-analyst-genre-information");
                    data.AddParam("@ResearchAnalystReportGenreID", researchAnalystReportGenreID);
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
                string localFunction = "GenreAnalysis.GenreOption.LoadRecord(" + function + ")";
                try
                {
                    this.ResearchAnalystReportGenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportGenreID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "ResearchAnalystReport.Genre.Add()";

                //check for errors
                #region

                if (this.GenreID == 0)
                {
                    return JSON.jsonWrite(false, "Please select a genre");
                }

                if (this.ResearchAnalystReportID == 0)
                {
                    return JSON.jsonWrite(false, "Please select a report");
                }
                #endregion

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGenre_Processes";
                    data.AddParam("@Type", "research-analyst-genre-add");
                    data.AddParam("@GenreID", this.GenreID);
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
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

                return JSON.jsonWrite(true, "");
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(ResearchAnalystReport.Genre.MasterTableID, fieldName, this.ResearchAnalystReportGenreID, fieldValue);
            }
            public static void Update(int researchAnalystReportGenreID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ResearchAnalystReport.Genre researchAnalystReportGenre = new ResearchAnalystReport.Genre(researchAnalystReportGenreID);
                researchAnalystReportGenre.Update(fieldName, fieldValue, trackChanges);
            }
            public static void Remove(int researchAnalystReportGenreID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "ResearchAnalyst.Genre.Remove()";

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGenre_Processes";
                    data.AddParam("@Type", "research-analyst-genre-remove");
                    data.AddParam("@ResearchAnalystReportGenreID", researchAnalystReportGenreID);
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

                return;
            }
            public static void Remove(int researchAnalystReportID, int genreID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "ResearchAnalyst.Genre.Remove()";

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGenre_Processes";
                    data.AddParam("@Type", "research-analyst-genre-remove");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    data.AddParam("@GenreID", genreID);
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

                return;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static ResearchAnalystReport.Genre[] List(int researchAnalystReportID)
            {
                string localFunction = "ResearchAnalystReport.Genre.List";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.Genre[] theList = new ResearchAnalystReport.Genre[0];
                int counter = 0;
                try
                {
                    data.StoredProcedure = "ResearchAnalystReportGenre_Processes";
                    data.AddParam("@Type", "research-analyst-genre-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.Genre[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.Genre();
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
                    data.Dispose();
                }

                return theList;
            }

            /************************************************************************************************/
        }

        /************************************************************************************************/
        /************************************************************************************************/
        /************************************************************************************************/
        public class GSelector
        {

            /************************************************************************************************/
            public const int MasterTableID = 526; /*ResearchAnalystReportGSelector*/
            /************************************************************************************************/

            /************************************************************************************************/
            public int ResearchAnalystReportGSelectorID = 0;
            public int ResearchAnalystReportID = 0;
    
            public int GSelectorServerDatabaseID = 0;

            public int UserForStationID = 0;
            public bool GroupByField = false;

            public string GSelectorLogDate = "";
            public bool ShowCategory = false;
            public bool ShowTempo = false;
            public bool ShowMood = false;
            public bool ShowEnergy = false;
            public bool ShowSoundCode = false;
            public bool ShowGenre = false;
            public bool ShowTheme = false;
            public bool ShowContent = false;

           // public bool ShowLogDate = false;
            public bool ShowMusicPointID = false;
            public bool HighlightChanges = false;
            public int MostRecentWeeks = 0;

            public bool ShowScheduleLog = false;
            public bool CreateTabLog = false;
            public int ShowOrder = 0;

            public NPG.Song[] UniqueSongList = null;
            public CMM.CMMGSelectorServerStation GSelectorDatabase = null;
            public CMM.Station StationInformation = null;

            public bool ValidRecord = false;

            /************************************************************************************************/

            /************************************************************************************************/
            public GSelector()
            {

            }
            public GSelector(int researchAnalystReportGSelectorID)
            {
                string localFunction = "ResearchAnalystReport.GSelector()";
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;

                try
                {
                    data.StoredProcedure = "ResearchAnalystReportGSelector_Process";
                    data.AddParam("@Type", "research-analyst-report-gselector-information");
                    data.AddParam("@ResearchAnalystReportGSelectorID", researchAnalystReportGSelectorID);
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

                    return;
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }
            }
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "ResearchAnalystReport.SpinOption.LoadRecord(" + function + ")";
                try
                {
                    this.ResearchAnalystReportGSelectorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportGSelectorID", localFunction));
                    this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID", localFunction));
                    //  this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.GSelectorServerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseID", localFunction));
                    // this.GSelectorLogDateUseMostRecent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorLogDateUseMostRecent", localFunction));
                    this.GSelectorLogDate = DatabaseConnect.DataRowField(row, "GSelectorLogDate", localFunction);

                    this.ShowCategory = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowCategory", localFunction));
                    this.ShowTempo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTempo", localFunction));
                    this.ShowMood = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMood", localFunction));
                    this.ShowEnergy = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowEnergy", localFunction));
                    this.ShowSoundCode = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSoundCode", localFunction));
                    this.ShowGenre = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGenre", localFunction));
                    this.ShowTheme = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowTheme", localFunction));
                    this.ShowContent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowContent", localFunction));
                    this.ShowMusicPointID = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMusicPointID", localFunction));
                    this.CreateTabLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CreateTabLog", localFunction));
                    this.HighlightChanges = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HighlightChanges", localFunction));
                    this.MostRecentWeeks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MostRecentWeeks", localFunction));
                    this.ShowScheduleLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowScheduleLog", localFunction));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));


                    this.GroupByField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GroupByField", localFunction));
                    this.UserForStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserForStationID", localFunction));
                }
                
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public string Add()
            {

                if (this.GSelectorServerDatabaseID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Need to select a valid database");
                }

                if (string.IsNullOrEmpty(this.GSelectorLogDate))
                {
                    return CMM.JSON.jsonWrite(false, "Need to select a log date");
                }

                if (this.UserForStationID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Need to select <strong>Station To Use For</strong>");

                }
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGSelector_Process";
                    data.AddParam("@Type", "research-analyst-report-gselector-add");
                    data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                    data.AddParam("@GSelectorServerDatabaseID", this.GSelectorServerDatabaseID);
                    this.ResearchAnalystReportGSelectorID = data.NewID(true);

                    if (this.ResearchAnalystReportGSelectorID > 0)
                    {
                        this.Update("GSelectorLogDate", this.GSelectorLogDate);
                        this.Update("ShowCategory", this.ShowCategory);
                        this.Update("ShowTempo", this.ShowTempo);
                        this.Update("ShowMood", this.ShowMood);
                        this.Update("ShowEnergy", this.ShowEnergy);
                        this.Update("ShowSoundCode", this.ShowSoundCode);
                        this.Update("ShowGenre", this.ShowGenre);
                        this.Update("ShowTheme", this.ShowTheme);
                        this.Update("ShowContent", this.ShowContent);
                        this.Update("ShowMusicPointID", this.ShowMusicPointID);
                        this.Update("UserForStationID", this.UserForStationID);
                    }
                }
                catch
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");

                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, this.ResearchAnalystReportGSelectorID.ToString());

            }
            public static void Remove(int researchAnalystReportGSelectorID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGSelector_Process";
                    data.AddParam("@Type", "research-analyst-report-gselector-remove");
                    data.AddParam("@ResearchAnalystReportGSelectorID", researchAnalystReportGSelectorID);
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(ResearchAnalystReport.GSelector.MasterTableID, fieldName, this.ResearchAnalystReportGSelectorID, fieldValue, trackChanges);
            }
            public static void Update(int researchAnalystReportGSelectorID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.ResearchAnalystReport.GSelector gSelectorOption = new GSelector(researchAnalystReportGSelectorID);
                gSelectorOption.Update(fieldName, fieldValue, trackChanges);
            }
            /************************************************************************************************/

            public static ResearchAnalystReport.GSelector Find(ResearchAnalystReport.GSelector[] theList, int researchAnalystReportGSelectorID)
            {
                ResearchAnalystReport.GSelector findRecord = new GSelector();

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    ResearchAnalystReport.GSelector checkRecord = theList[counter];
                    if (checkRecord.ResearchAnalystReportGSelectorID == researchAnalystReportGSelectorID)
                    {
                        return checkRecord;
                    }
                }

                return findRecord;
            }

            public static void UpdateGSelectorShowOrder()
            {
                string researchAnalystReportGSelectorIDList = CMM.Functions.FormData("ResearchAnalystReportGSelectorID");
                UpdateGSelectorShowOrder(researchAnalystReportGSelectorIDList);

            }
            public static void UpdateGSelectorShowOrder(string researchAnalystReportGSelectorIDList)
            {
                string[] researchAnalystReportGSelecctorArray = CMM.Functions.Split(researchAnalystReportGSelectorIDList);
                int showOrder = 0;
                for (int counter = 0; counter < researchAnalystReportGSelecctorArray.Length; counter++)
                {
                    int ResearchAnalystReportGSelectorID = Functions.cmm_cint(researchAnalystReportGSelecctorArray[counter]);
                    if (ResearchAnalystReportGSelectorID > 0)
                    {
                        showOrder++;
                        CMM.ResearchAnalystReport.GSelector.Update(ResearchAnalystReportGSelectorID, "ShowOrder", showOrder);

                    }
                }
            }
            public ResearchAnalystReport.GSelector DeepCopy()
            {
                ResearchAnalystReport.GSelector gSelectorOption = (ResearchAnalystReport.GSelector)this.MemberwiseClone();
                return gSelectorOption;
            }
            /************************************************************************************************/
            public static ResearchAnalystReport.GSelector[] List(int researchAnalystReportID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ResearchAnalystReport.GSelector[] theList = null;
                string localFunction = "ResarchAnalystReport.GSelector.List";
                int counter = 0;

                try
                {

                    data.StoredProcedure = "ResearchAnalystReportGSelector_Process";
                    data.AddParam("@Type", "research-analyst-report-gselector-list");
                    data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                    dt = data.GetData(true, localFunction);
                    theList = new ResearchAnalystReport.GSelector[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ResearchAnalystReport.GSelector();
                        theList[counter].LoadRecord(row, localFunction);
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

                return theList;

            }


            public string WriteLogDate()
            {
                string writeLogDate = "";

                if (this.GSelectorLogDate == "01/01/00")
                {
                    writeLogDate = "Recent";
                }
                else
                {
                    writeLogDate = this.GSelectorLogDate;
                }

                return writeLogDate;
            }

        }

        /************************************************************************************************/
        /************************************************************************************************/
        /************************************************************************************************/
        public class TAA
        {
            public string TAADate = "";          
            public NPG.Song[] TAASongList = null;
            public CMM.TAAScore[] TAAScoreList = null;

            public bool HasTAADifference = false;
            public string DifferenceHeader = "";
            public bool MostRecent = false;

            //side by side log
            public int SummaryColumn = 0;
            public bool ValidRecord = false;
            /************************************************************************************************/

            /************************************************************************************************/
            public TAA()
            {

            }
            /************************************************************************************************/


        }


        /************************************************************************************************/
        /************************************************************************************************/
        /************************************************************************************************/
        public class ExcelHelp
        {

            /************************************************************************************************/
            /*  WRITE HEADERS */
            /************************************************************************************************/
            /* Spefic fields */
            #region
            public static int WriteBlankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex)
            {
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "","blank");
                return columnIndex;
            }
            public static int WriteStationCallsHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                columnIndex++;
                string fieldHeader = "Station";

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteRankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string fieldHeader = "Rnk";
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteArtistHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string fieldHeader = "Artist";
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteTitleHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string fieldHeader = "Title";
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteSongYearHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string fieldHeader = "Year";
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteMBSIDHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string fieldHeader = "MBSID";
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    fieldHeader = customFieldHeader;
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                return columnIndex;
            }
            public static int WriteRecordLabelGroupHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                if (report.ShowRecordLabelGroup)
                {
                    string fieldHeader = "Record\nLabel\nGroup";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                }
                return columnIndex;
            }
            public static int WriteRecordLabelHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                if (report.ShowRecordLabel)
                {
                    string fieldHeader = "Record\nLabel";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                }
                return columnIndex;
            }
            public static int WriteCRGHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                if (report.ShowGRC)
                {
                    string fieldHeader = "CRG";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader, "crg");
                }
                return columnIndex;
            }
            public static int WriteCMMGenereHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(report.MediabaseFormatIDGRC);
                if (report.ShowGenre)
                {
                    string fieldHeader = "CMM Genre";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader, "Genre");
                }
                return columnIndex;
            }
            public static int WriteCMMGenereBroadHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(report.MediabaseFormatIDGRC);
                if (report.ShowGenreBroad)
                {
                    string fieldHeader = "CMM Genre Broad";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader, "Genre");
                }
                return columnIndex;
            }
            public static int WriteCMMTempoHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)            
            {
                CMM.Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(report.MediabaseFormatIDGRC);

                if (report.ShowTempo)
                {
                    string fieldHeader = mediabaseFormat.MediabaseFormatName + "\nCMM\nTempo";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, fieldHeader);
                }
                return columnIndex;
            }
            public static int WriteFirstMonotiredHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string stationMarketName, string customFieldHeader)
            {
                string writeCellHeader = "";
                if (report.ShowFirstMonitoredDate)
                {
                    writeCellHeader = stationMarketName + "\n";
                    writeCellHeader += "Spins\nFirst Monitored";

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeCellHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeCellHeader, "", 70);
                }
                return columnIndex;
            }
            public static int WriteSpinsLastUpdatedHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string stationMarketName, string customFieldHeader)
            {
                string writeCellHeader = "";

                if (report.ShowSpinsLastUpdatedDate)
                {

                    writeCellHeader = stationMarketName + "\n";
                    writeCellHeader += "Spins\nLast Updated";

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeCellHeader = customFieldHeader;
                    }

                    columnIndex++;

                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeCellHeader, "", 70);
                }
                return columnIndex;
            }
            public static int WriteSongSpecialFieldHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, int stationID)
            {
                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                    CMM.Station station = reportStation.StationInformation;

                    if ((reportStation.StationID == stationID) || (stationID == 0))
                    {
                        //dion_delete  columnIndex =  DION_DELETE_WriteSpinsToDateHeader(report, cmmExcelFile, columnIndex, station.StationName);
                        columnIndex = WriteFirstMonotiredHeader(report, cmmExcelFile, columnIndex, station.StationName, "");
                        columnIndex = WriteSpinsLastUpdatedHeader(report, cmmExcelFile, columnIndex, station.StationName, "");
                        break;
                    }
                }

                return columnIndex;
            }
            #endregion

            /*--------------------------------------------------------------------------------------------------------------*/
            /* TAA Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteTAADateScoreHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string customFieldHeader)
            {
                CMM.Station cmmStation = reportStation.StationInformation;

                if (reportStation.ShowTAA)
                {
                    columnIndex++;
                    string fieldHeader = cmmStation.StationName + "\n[TAA_DATE]\nTAA\n[TAA_FIELD]";

                    //if we have a custom header
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[TAA_DATE]", Functions.cmm_date(stationTAA.TAADate));
                    writeFieldHeader = Functions.cmm_replace(writeFieldHeader, "[TAA_FIELD]", "Score");
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }

                return columnIndex;
            }
            public static int WriteTAADateRankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string customFieldHeader)
            {
                CMM.Station cmmStation = reportStation.StationInformation;

                if (reportStation.ShowTAARank)
                {
                    string fieldHeader = cmmStation.StationName + "\n[TAA_DATE]\nTAA\n[TAA_FIELD]";

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }

                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[TAA_DATE]", Functions.cmm_date(stationTAA.TAADate));
                    writeFieldHeader = Functions.cmm_replace(writeFieldHeader, "[TAA_FIELD]", "Rank");
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }

                return columnIndex;
            }
            public static int WriteTAADateDifferenceHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string customFieldHeader)
            {
                CMM.Station cmmStation = reportStation.StationInformation;

                if (reportStation.ShowTAA)
                {
                    if (stationTAA.HasTAADifference)
                    {
                        string fieldHeader = cmmStation.StationName + "\n[TAA_DATE]\nTAA\n[TAA_FIELD]";


                        if (!string.IsNullOrEmpty(customFieldHeader))
                        {
                            fieldHeader = customFieldHeader;
                        }
                        columnIndex++;
                        string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[TAA_DATE]", stationTAA.DifferenceHeader);
                        writeFieldHeader = Functions.cmm_replace(writeFieldHeader, "[TAA_FIELD]", "Diff");

                        cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                    }
                }

                return columnIndex;
            }
            public static int WriteTAAAverageHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.TAA averageTAA, string customFieldHeader)
            {
                if (report.ShowTAAAverage)
                {
                    string fieldHeader = "[TAA_DATE]\nTAA\n[TAA_FIELD]";
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        fieldHeader = customFieldHeader;
                    }
                    string writeFieldHeader = "";

                    columnIndex++;
                    writeFieldHeader = Functions.cmm_replace(fieldHeader, "[TAA_DATE]", Functions.cmm_date(averageTAA.TAADate));
                    writeFieldHeader = Functions.cmm_replace(writeFieldHeader, "[TAA_FIELD]", "Avg");
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteTAAHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, int stationID)
            {
                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                    CMM.Station cmmStation = reportStation.StationInformation;

                    //only show the header for matching station id or All Stations (StationID = 0)
                    if ((reportStation.StationID == stationID) || (stationID == 0))
                    {
                        if (reportStation.ShowTAA)
                        {
                            for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                            {
                                ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[taaCounter];

                                //write out RANK 
                                columnIndex = WriteTAADateDifferenceHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, "");

                                //write out RANK 
                                columnIndex = WriteTAADateRankHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, "");

                                //write out SCORE 
                                columnIndex = WriteTAADateScoreHeader(report, cmmExcelFile, columnIndex, reportStation, stationTAA, "");
                            }
                        }
                    }



                }

                //write out averages
                if (report.ShowTAAAverage)
                {
                    for (int taaAverageCounter = 0; taaAverageCounter < report.AverageTAAList.Length; taaAverageCounter++)
                    {
                        ResearchAnalystReport.TAA averageTAA = report.AverageTAAList[taaAverageCounter];
                        columnIndex = WriteTAAAverageHeader(report, cmmExcelFile, columnIndex, averageTAA, "");                        
                    }
                }

                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Spin Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteSpinOptionStationsSpunsHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                if (reportSpinOption.ShowNumStations)
                {
                    string spinExcelHeader = reportSpinOption.WriteExcelHeaderSpinCountsNumStation();
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        spinExcelHeader = customFieldHeader;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 85);
                }

                return columnIndex;
            }
            public static int WriteSpinOptionSpinCountHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                string spinExcelHeader = reportSpinOption.WriteExcelHeaderSpinCounts();

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    spinExcelHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);

                return columnIndex;
            }
            public static int WriteSpinOptionSpinCountRankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                //now check to see if we have a rank
                if (reportSpinOption.ShowStationSpinsRank)
                {
                    string spinExcelHeader = reportSpinOption.WriteExcelHeaderSpinCountsRank();

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        spinExcelHeader = customFieldHeader;
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);

                }

                return columnIndex;
            }
            public static int WriteSpinOptionAverageStationsSpunHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                string spinExcelHeader = reportSpinOption.WriteExcelHeaderAverageSpinsSpunStations();

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    spinExcelHeader = customFieldHeader;
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);

                return columnIndex;
            }
            public static int WriteSpinOptionAverageStationsSpunRankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                if (reportSpinOption.ShowAverageStationsSpunRank)
                {
                    string spinExcelHeader = reportSpinOption.WriteExcelHeaderAverageSpinsSpunStationsRank();

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        spinExcelHeader = customFieldHeader;
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);
                }

                return columnIndex;
            }
            public static int WriteSpinOptionAverageAllStationsHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                string spinExcelHeader = reportSpinOption.WriteExcelHeaderAverageSpinsAllStations();

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    spinExcelHeader = customFieldHeader;
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);

                return columnIndex;
            }
            public static int WriteSpinOptionAverageAllStationsRankHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string customFieldHeader)
            {
                if (reportSpinOption.ShowAverageStationsAllRank)
                {
                    string  spinExcelHeader = reportSpinOption.WriteExcelHeaderAverageSpinsAllStationsRank();

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        spinExcelHeader = customFieldHeader;
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinExcelHeader, "", 75);
                }

                return columnIndex;
            }
            public static int WriteSpinOptionAllHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, int stationID)
            {
                //we first need to run through the original ones to check if we have multipe stations/markets
                for (int spinOptionCounter = 0; spinOptionCounter < report.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption originalSpinOption = report.SpinOptionList[spinOptionCounter];

                    //now just filter out the Final Spin Option list with those that are the same
                    ResearchAnalystReport.SpinOption[] filteredOptionList = Array.FindAll(report.FinalSpinOptionList, x => x.ResearchAnalystReportSpinOptionID == originalSpinOption.ResearchAnalystReportSpinOptionID);

                    //for the original spin option, we want to see if we have the # Stations Spun Option
                    switch (originalSpinOption.ColumnType)
                    {
                        //first need to see if we have Station Spin Counts
                        case CMM.ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                            columnIndex = WriteSpinOptionStationsSpunsHeader(report, cmmExcelFile, rowIndex, columnIndex, originalSpinOption, "");
                            break;
                    }

                    //now run the filtered options for Spin Counts only (and this might be multiple stations/markets)
                    for (int filterOptionCounter = 0; filterOptionCounter < filteredOptionList.Length; filterOptionCounter++)
                    {
                        ResearchAnalystReport.SpinOption filterOption = filteredOptionList[filterOptionCounter];

                        ///see iff we are doing a specific station or all stations
                        if ((filterOption.StationID == stationID) || (stationID == 0))
                        {
                            CMM.Station cmmStation = filterOption.StationInformation;
                            CMM.Market cmmMarket = cmmStation.MarketInformation;

                            //to start we will only be doing columns with Spin Counts
                            switch (filterOption.ColumnType)
                            {
                                case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                                    switch (filterOption.SpinDateRangeOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                            columnIndex = WriteSpinOptionSpinCountHeader(report, cmmExcelFile, rowIndex, columnIndex, filterOption, "");
                                            columnIndex = WriteSpinOptionSpinCountRankHeader(report, cmmExcelFile, rowIndex, columnIndex, filterOption, "");
                                            break;
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                            columnIndex = WriteSpinOptionSpinCountHeader(report, cmmExcelFile, rowIndex, columnIndex, filterOption, "");
                                            break;
                                    }
                                    break;
                                default: //teh rest
                                    //do nothing till the next stage
                                    break;
                            }
                        }
                    }

                    //only if we are doing all stations
                    if (stationID == 0)
                    {//now we can print out the Averages
                        switch (originalSpinOption.ColumnType)
                        {
                            case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                                switch (originalSpinOption.SpinDateRangeOption)
                                {
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                        columnIndex = WriteSpinOptionAverageStationsSpunHeader(report, cmmExcelFile, rowIndex, columnIndex, originalSpinOption, "");
                                        columnIndex = WriteSpinOptionAverageStationsSpunRankHeader(report, cmmExcelFile, rowIndex, columnIndex, originalSpinOption, "");                                        
                                        break;
                                }
                                break;
                            case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                                switch (originalSpinOption.SpinDateRangeOption)
                                {
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                    case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                        columnIndex = WriteSpinOptionAverageAllStationsHeader(report, cmmExcelFile, rowIndex, columnIndex, originalSpinOption, "");
                                        columnIndex = WriteSpinOptionAverageAllStationsRankHeader(report, cmmExcelFile, rowIndex, columnIndex, originalSpinOption, "");
                                        break;
                                }
                                break;
                        }

                    }
                }
                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Side By Side Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteAirplayLogDateHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string stationName, string logDate)
            {
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, stationName + "\n" + logDate + "\nLog Time", "", 175);

                return columnIndex;
            }
            public static int WriteScheduleActualPlayLogHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.AirplayLogStation airplayLogStation)
            {
                columnIndex++;
                string actualOrderHeader = "Actual\nPlay\nOrder";
                cmmExcelFile.WriteCellDataHeader(columnIndex, actualOrderHeader, "number");

                columnIndex++;
                string scheduledOrderHeader = "Schdl\nPlay\nOrder";
                cmmExcelFile.WriteCellDataHeader(columnIndex, scheduledOrderHeader, "number");


                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Breakout Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteBreakoutProjectCountHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string customFieldHeader)
            {
                string projectCountHeader = "";
                string projectTypeHeader = reportBreakout.ProjectTypeHeader;
                string breakoutFullName = reportBreakout.BreakoutFullName;

                //if it's station based, pull from the breakout
                if (reportBreakout.StationID > 0)
                {
                    CMM.Station cmmStation = reportBreakout.StationInformation;
                    projectCountHeader = cmmStation.GetCalls() + "\n";
                }
                else
                {
                    projectCountHeader = "Total\n";
                }

                projectCountHeader += projectTypeHeader + "\n";
                projectCountHeader += "# Projects\n";
                projectCountHeader += breakoutFullName;

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    projectCountHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, projectCountHeader, "", 60);

                return columnIndex;
            }
            public static int WriteBreakoutIndividualScoreHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, int projectID, string customFieldHeader)
            {
                CMM.ResearchAnalystReport.Project npgProject = CMM.ResearchAnalystReport.Project.FindByProjectID(reportBreakout.ProjectList, projectID);

                if (npgProject.ShowScores)
                {
                    CMM.Project project = npgProject.ProjectInfo;
                    SalesOrder salesOrder = project.salesOrder;
                    string projectTypeHeader = reportBreakout.ProjectTypeHeader;
                    string breakoutFullName = reportBreakout.BreakoutFullName;

                    //if All Stations or the station id matches the breakout id
                    //5.6.20
                    if ((reportBreakout.StationID == 0) || (reportBreakout.StationID == salesOrder.StationID))
                    {
                        CMM.Station projectStation = new CMM.Station(salesOrder.StationID);
                        string writeProjectName = "";
                        string testDate = "";

                        switch (npgProject.ProjectInfo.salesOrder.ProjectTypeID)
                        {
                            case Globals.CALLOUT:
                           
                            case Globals.CONSOLIDATED_CALLOUT:
                                testDate = CMM.Functions.cmm_date(project.TestDate);
                                testDate = CMM.Functions.cmm_leadingZeros(CMM.Functions.GetMonthNumber(testDate), 2) + "/" + CMM.Functions.cmm_leadingZeros(CMM.Functions.GetDayOfMonth(testDate), 2) + "/" + CMM.Functions.cmm_right(CMM.Functions.GetYear(testDate), 2);
                                writeProjectName = projectStation.GetCalls() + "\n" + projectTypeHeader + "\n" + testDate + "\n" + breakoutFullName;
                                break;
                            case Globals.OMT:
                            case Globals.CONSOLIDATED_OMT:
                           
                                testDate = CMM.Functions.cmm_date(project.TestDate);
                                string testYear = CMM.Functions.cmm_right(CMM.Functions.GetYear(testDate), 2);
                                string testMonth = CMM.Functions.GetMonthName(CMM.Functions.GetMonthNumber(testDate));
                                testMonth = Functions.cmm_left(testMonth, 3);
                                writeProjectName = projectStation.GetCalls() + "\n" + projectTypeHeader + "\n" + testMonth + testYear + "\n" + breakoutFullName;
                                break;
                        }

                        if (!string.IsNullOrEmpty(customFieldHeader))
                        {
                            writeProjectName = customFieldHeader;
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeProjectName, "", 110);

                        if (reportBreakout.ColorFormatQuintile)
                        {
                            writeProjectName += "\nFmtRnge";
                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, writeProjectName, "", 110);
                        }
                    }

                }
                return columnIndex;
            }
            public static int WriteBreakoutMostRecentScoreHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, int stationID, string customFieldHeader)
            {
                string projectTypeHeader = reportBreakout.ProjectTypeHeader;
                CMM.Station cmmStation = reportBreakout.StationInformation;

                string mostRecentScoreHeader = "";
                mostRecentScoreHeader = cmmStation.GetCalls() + "\n";
                mostRecentScoreHeader += projectTypeHeader + "\n";
                mostRecentScoreHeader += "Most Recent\n";
                mostRecentScoreHeader += reportBreakout.BreakoutFullName;

                columnIndex++;
                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    mostRecentScoreHeader = customFieldHeader;
                }
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, mostRecentScoreHeader, "", 110);

                if (reportBreakout.ColorFormatQuintile)
                {
                    columnIndex++;
                    mostRecentScoreHeader += "\nFmtRnge";
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, mostRecentScoreHeader, "", 110);
                }

                return columnIndex;
            }
            public static int WriteBreakoutAverageScoreHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string customFieldHeader)
            {
                string averageScoreHeader = "";
                string projectTypeHeader = reportBreakout.ProjectTypeHeader;
                string breakoutScaleFullName = reportBreakout.BreakoutFullName;

                if (reportBreakout.StationID > 0)
                {
                    CMM.Station cmmStation = reportBreakout.StationInformation;
                    averageScoreHeader = cmmStation.GetCalls() + "\n";
                }
                else
                {
                    averageScoreHeader = "All\n";
                }
                averageScoreHeader += projectTypeHeader + "\n";
                averageScoreHeader += "Avg Last " + reportBreakout.ShowAverageLastReports + "\n";
                averageScoreHeader += breakoutScaleFullName;

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    averageScoreHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, averageScoreHeader, "", 110);

                if (reportBreakout.ColorFormatQuintile)
                {
                    averageScoreHeader += "\nFmtRnge";
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, averageScoreHeader, "", 110);
                }
                return columnIndex;
            }
            public static int WriteBreakoutQuintileRollupHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string customFieldHeader)
            {
                string quintileHeader = "";
                string projectTypeHeader = reportBreakout.ProjectTypeHeader;
                string breakoutFullName = reportBreakout.BreakoutFullName;

                if (reportBreakout.StationID > 0)
                {
                    CMM.Station cmmStation = reportBreakout.StationInformation;
                    quintileHeader = cmmStation.GetCalls() + "\n";
                }
                else
                {
                    quintileHeader = "All\n";
                }
                quintileHeader += projectTypeHeader + "\n";
                quintileHeader += "Quin RU\n";
                quintileHeader += breakoutFullName;

                if (!string.IsNullOrEmpty(customFieldHeader))
                {
                    quintileHeader = customFieldHeader;
                }
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, quintileHeader, "", 110);
                return columnIndex;
            }
            public static int WriteBreakoutHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, int stationID, string customFieldHeader)
            {

                //Write Out The Breakouts
                for (int breakoutCounter = 0; breakoutCounter < report.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = report.BreakoutList[breakoutCounter];
                    switch (reportBreakout.ColumnType)
                    {
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT:
                            #region
                            columnIndex = WriteBreakoutProjectCountHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, customFieldHeader);
                            #endregion
                            break;
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                            #region
                            //loop through all the projects
                            for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                            {
                                CMM.ResearchAnalystReport.Project npgProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                columnIndex = WriteBreakoutIndividualScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, npgProject.ProjectID, customFieldHeader);
                           }
                            #endregion
                            break;
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                            #region
                            for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                            {
                                ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];

                                if ((reportBreakout.StationID == 0 ) || (reportStation.StationID == reportBreakout.StationID))
                                {
                                    columnIndex = WriteBreakoutMostRecentScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, reportStation.StationID, customFieldHeader);
                                }
                            }
                            #endregion
                            break;
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                            #region
                            columnIndex = WriteBreakoutAverageScoreHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, customFieldHeader);
                            #endregion
                            break;
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP:
                            #region
                            columnIndex = WriteBreakoutQuintileRollupHeader(report, cmmExcelFile, rowIndex, columnIndex, reportBreakout, customFieldHeader);
                            break;
                            #endregion
                    }
                }


                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Gselector Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteGSelectorCategoryHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;

                string fieldHeader = gSelectorServer.GSelectorStationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowCategory) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Category");

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorTempoHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowTempo) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Tempo");

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorMoodHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowMood) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Mood");

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorEnergyHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowEnergy) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Energy");

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorSoundCodeHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowSoundCode) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Sound Code");

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorGenreHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowGenre) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Genre");
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorContentHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowContent) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Content");
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader,"",125);
                }
                return columnIndex;
            }
            public static int WriteGSelectorThemeHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowTheme) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Theme");
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }
            public static int WriteGSelectorMusicPointHeader(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string customFieldHeader)
            {
                CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                CMM.Station cmmStation = gSelectorOption.StationInformation;
                string fieldHeader = cmmStation.StationName + "\nGSelector\n[GSELECTOR_FIELD]\nWeek Of\n" + gSelectorOption.GSelectorLogDate;

                if ((gSelectorOption.ShowMusicPointID) && (cmmStation.StationID > 0))
                {
                    columnIndex++;
                    string writeFieldHeader = Functions.cmm_replace(fieldHeader, "[GSELECTOR_FIELD]", "Music Point");
                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }
                return columnIndex;
            }

            public static int WriteGSelectorHeadersV2(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, int stationID)
            {
                for (int gSelectorCounter = 0; gSelectorCounter < report.GSelectorList.Length; gSelectorCounter++)
                {
                    ResearchAnalystReport.GSelector gSelectorOption = report.GSelectorList[gSelectorCounter];
                    CMM.CMMGSelectorServerStation gSelectorServer = gSelectorOption.GSelectorDatabase;
                    CMM.Station cmmStation = gSelectorOption.StationInformation;

                    if ((cmmStation.StationID == stationID) || (stationID == 0))
                    {

                        columnIndex =WriteGSelectorCategoryHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorTempoHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorMoodHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorEnergyHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorSoundCodeHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorGenreHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorThemeHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorContentHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                        columnIndex = WriteGSelectorMusicPointHeader(report, cmmExcelFile, columnIndex, gSelectorOption, "");
                    }                   
                }

                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Peak Chart Headers */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WritePeakChartWeekHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string writeFieldHeader = "";

                if (report.ShowPeakChartWeek)
                {
                    columnIndex++;
                    if (!string.IsNullOrEmpty(report.MediabaseFormat.MediabaseFormatName))
                    {
                        writeFieldHeader += report.MediabaseFormat.MediabaseFormatName + "\n";
                    }
                    writeFieldHeader += "Most Recent\nPeak Date";

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }
                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }               
                return columnIndex;
            }
            public static int WritePeakChartPositionkHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex, string customFieldHeader)
            {
                string writeFieldHeader = "";
               
                if (report.ShowPeakChartPosition)
                {
                    columnIndex++;
                    if (!string.IsNullOrEmpty(report.MediabaseFormat.MediabaseFormatName))
                    {
                        writeFieldHeader += report.MediabaseFormat.MediabaseFormatName + "\n";
                    }
                    writeFieldHeader += "Most Recent\nPeak Position";

                    if (!string.IsNullOrEmpty(customFieldHeader))
                    {
                        writeFieldHeader = customFieldHeader;
                    }

                    cmmExcelFile.WriteCellDataHeader(columnIndex, writeFieldHeader);
                }

                return columnIndex;
            }
            public static int WritePeakWeekHeaders(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int columnIndex)
            {
                columnIndex = WritePeakChartWeekHeaders(report, cmmExcelFile, columnIndex, "");
                columnIndex = WritePeakChartPositionkHeaders(report, cmmExcelFile, columnIndex, "");
                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /************************************************************************************************/
            /*  WRITE DATA */
            /************************************************************************************************/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Individual Data Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteBlankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex)
            {
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "blank");
                return columnIndex;
            }
            public static int WriteStationCallsCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, string stationCalls, int rowIndex, int columnIndex)
            {
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, stationCalls, "station");

                return columnIndex;
            }
            public static int WriteRankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rankValue, int rowIndex, int columnIndex)
            {
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, rankValue,"rank");

                return columnIndex;
            }

            /*************************************************************************************/
            public static int WriteArtistNameCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {
                columnIndex++;
                if (report.ShowArtistFirstNameLastName)
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.ArtistInformation.ArtistFirstLast,"artist", styleName);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.ArtistName(),"artist", styleName);
                }
                return columnIndex;
            }
            public static int WriteArtistNameCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {
                columnIndex = WriteArtistNameCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, npgSong.ArtistTitleStyleName);
                return columnIndex;
            }
            /*************************************************************************************/

            /*************************************************************************************/
            public static int WriteSongTitleCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.SongTitle,"title", styleName);
                return columnIndex;
            }
            public static int WriteSongTitleCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {
                columnIndex = WriteSongTitleCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, npgSong.ArtistTitleStyleName);
                
                return columnIndex;
            }
            /*************************************************************************************/

            public static int WriteSongYearCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {
                columnIndex++;
                if (Functions.cmm_isNumeric(npgSong.SongInformation.SongYear))
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(npgSong.SongInformation.SongYear), "year", npgSong.YearStyleName);
                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.SongYear, "year", npgSong.YearStyleName);
                }
                return columnIndex;
            }
            
            public static int WriteRecordLabelGroupCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName = "")
            {
                if (report.ShowRecordLabelGroup)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.RecordLabelGroup, "record-label-group");
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "record-label-group", styleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteRecordLabelCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName = "")
            {
                if (report.ShowRecordLabel)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.RecordLabel, "record-label");
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "record-label", styleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteMBSIDCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName = "")
            {
               columnIndex++;
               cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.SongInformation.MediabaseSongID,"mbsid", styleName);
                return columnIndex;
            }
            public static int WriteCRGCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string writeStyleName = "")
            {
                //GRC
                if (report.ShowGRC)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(writeStyleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.GRC, "crg", npgSong.GRCStyleName);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "",writeStyleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteCMMGenreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName = "")
            {              
                if (report.ShowGenre)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.GenreName, "genre");
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteCMMGenreBroadCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName = "")
            {
                if (report.ShowGenreBroad)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.BroadGenreName, "genre");
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteCMMTempoCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string writeStyleName = "")
            {                
                if (report.ShowTempo)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(writeStyleName))
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, npgSong.TempoName, "tempo");
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", writeStyleName);
                    }
                }
                return columnIndex;
            }


            public static int WriteSpotBreakCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, string writeValue, int rowIndex, int columnIndex, string styleName = "")
            {
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                return columnIndex;
            }
            
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* TAA Data Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteTAADateScoreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (reportStation.ShowTAA)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song taaSong = CMM.NPG.Song.FindByMediabaseSongID(stationTAA.TAASongList, npgSong.MediabaseSongID);
                        columnIndex++;

                        if (report.ColorTAA)
                        {
                            styleName = taaSong.TAAStyleName;
                        }
                        cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, taaSong.TAAScore, styleName);
                        stationTAA.SummaryColumn = columnIndex;
                    }
                    else
                    {
                        columnIndex++;

                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, 0, "", styleName);
                        stationTAA.SummaryColumn = columnIndex;

                    }
                }
                
                return columnIndex;
            }
            public static int WriteTAADateRankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string styleName)
            {
                if (reportStation.ShowTAARank)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                        NPG.Song taaSong = CMM.NPG.Song.FindByMediabaseSongID(stationTAA.TAASongList, npgSong.MediabaseSongID);

                        columnIndex++;
                        cmmExcelFile.WriteCellDataTAARank(rowIndex, columnIndex, taaSong.TAARank);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataTAARank(rowIndex, columnIndex,0,styleName);
                    }
                }              
                return columnIndex;
            }
            public static int WriteTAADateDifferenceCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Station reportStation, ResearchAnalystReport.TAA stationTAA, string styleName)
            {
                if (stationTAA.HasTAADifference)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                        NPG.Song taaSong = CMM.NPG.Song.FindByMediabaseSongID(stationTAA.TAASongList, npgSong.MediabaseSongID);
                        if (report.ColorTAA)
                        {
                            styleName = taaSong.TAADifferenceStyleName;
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellDataTAADifference(rowIndex, columnIndex, taaSong.TAADifference, styleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataTAADifference(rowIndex, columnIndex, 0, styleName);


                    }
                }                
                return columnIndex;
            }
            public static int WriteTAAAverageScoreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.TAA averageTAA)
            {
                string styleName = "";

                //write out averages
                if (report.ShowTAAAverage)
                {
                    //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                    NPG.Song taaSong = CMM.NPG.Song.FindByMediabaseSongID(averageTAA.TAASongList, npgSong.MediabaseSongID);

                    if (report.ColorTAA)
                    {
                        styleName = taaSong.TAAAverageStyleName;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, taaSong.TAAAverage, styleName);

                }
                return columnIndex;
            }
            public static int WriteTAACell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, int stationID,string styleName)
            {
                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];

                    if ((reportStation.StationID == stationID) || (stationID == 0))
                    {
                        if (reportStation.ShowTAA)
                        {
                            for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                            {
                                ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[taaCounter];

                                if (string.IsNullOrEmpty(styleName))
                                {
                                    //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                                    NPG.Song taaSong = CMM.NPG.Song.FindByMediabaseSongID(stationTAA.TAASongList, npgSong.MediabaseSongID);

                                    columnIndex = WriteTAADateDifferenceCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTAA, "");
                                    columnIndex = WriteTAADateRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTAA, "");
                                    columnIndex = WriteTAADateScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportStation, stationTAA, "");
                                }
                                else
                                {
                                    columnIndex = WriteTAADateDifferenceCell(report, cmmExcelFile, null, rowIndex, columnIndex, reportStation, stationTAA, styleName);
                                    columnIndex = WriteTAADateRankCell(report, cmmExcelFile, null, rowIndex, columnIndex, reportStation, stationTAA, styleName);
                                    columnIndex = WriteTAADateScoreCell(report, cmmExcelFile, null, rowIndex, columnIndex, reportStation, stationTAA, styleName);

                                }
                            }
                        }
                    }
                }


                //write out averages
                if (report.ShowTAAAverage)
                {
                    for (int taaAverageCounter = 0; taaAverageCounter < report.AverageTAAList.Length; taaAverageCounter++)
                    {
                        ResearchAnalystReport.TAA averageTAA = report.AverageTAAList[taaAverageCounter];

                        NPG.Song taaSong = new NPG.Song();
                        if (npgSong != null)
                        {
                            //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                            taaSong = CMM.NPG.Song.FindByMediabaseSongID(averageTAA.TAASongList, npgSong.MediabaseSongID);
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellDataTAADifference(rowIndex, columnIndex, taaSong.TAAAverage, taaSong.TAAAverageStyleName);

                    }
                }
                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Log/Schedule Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteLogTimeCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string monitorDateTime, string styleName = "")
            {
                columnIndex++;
                string writeData = CMM.Functions.cmm_time(monitorDateTime, false);
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeData, "time", styleName);
                return columnIndex;
            }
            public static int WriteScheduleActualPlayLogCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.AirplayLogStation airplayLogStation, CMM.MediabaseAirPlayLogs airplayLogRecord, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, airplayLogRecord.ActualSongOrder, "number");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataGSelectorScheduleOrder(rowIndex, columnIndex, airplayLogRecord.ScheduledSongOrder, "number");
                }
                else
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","",styleName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);

                }

                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Breakout Data Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteBeakoutProjectCountCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    NPG.Song breakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                    int numProjectsTested = breakoutSong.TotalProjectsTested;

                    columnIndex++;
                    if (numProjectsTested > 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, numProjectsTested, "project-count");
                    }
                }
                else
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);                   
                }

                return columnIndex;
            }
            public static int WriteBeakoutScoreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, int projectID, string styleName)
            {
                CMM.ResearchAnalystReport.Project breakoutProject = CMM.ResearchAnalystReport.Project.FindByProjectID(reportBreakout.ProjectList, projectID);

                CMM.SalesOrder salesOrder = new SalesOrder(breakoutProject.ProjectInfo.SalesOrderID);

                if ((reportBreakout.StationID == 0) || (reportBreakout.StationID == salesOrder.StationID))
                {
                    NPG.Song[] breakoutProjectSongList = breakoutProject.SongList;

                    if (breakoutProject.ShowScores)
                    {
                        if (string.IsNullOrEmpty(styleName))
                        {
                            NPG.Song breakoutProjectSong = NPG.Song.FindByMediabaseSongID(breakoutProjectSongList, npgSong.MediabaseSongID);
                            if (breakoutProjectSong.SongScore >= -1)
                            {
                                if (report.ColorSongScores)
                                {
                                    styleName = breakoutProjectSong.SongScoreStyleName;
                                }
                                columnIndex++;
                                cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, breakoutProjectSong.SongScore, styleName);
                                breakoutProject.SummaryColumn = columnIndex;


                                if (reportBreakout.ColorFormatQuintile)
                                {
                                    if (report.ColorSongScores)
                                    {
                                        styleName = breakoutProjectSong.SongScoreFormatStyleName;
                                    }
                                    columnIndex++;
                                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, breakoutProjectSong.SongScore, styleName);
                                }
                            }
                            else
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "");

                                if (reportBreakout.ColorFormatQuintile)
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "");
                                }
                            }
                        }
                        else
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);

                            if (reportBreakout.ColorFormatQuintile)
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                            }
                        }
                    }
                    
                }

                return columnIndex;
            }
            public static int WriteBeakoutMostRecentScoreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, int stationID, string styleName)
            {

                if ((reportBreakout.StationID == 0) || (stationID == reportBreakout.StationID))
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song breakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                        if (breakoutSong.MostRecentScore >= 0)
                        {
                            if (report.ColorSongScores)
                            {
                                styleName = breakoutSong.MostRecentStyleName;
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, breakoutSong.MostRecentScore, styleName);

                            if (reportBreakout.ColorFormatQuintile)
                            {
                                if (report.ColorSongScores)
                                {
                                    styleName = breakoutSong.MostRecentFormatQuintileStyleName;
                                }
                                columnIndex++;
                                cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, breakoutSong.MostRecentScore, styleName);

                            }

                        }
                        else
                        {
                            //blnak
                            columnIndex++;

                            if (reportBreakout.ColorFormatQuintile)
                            {
                                columnIndex++;
                            }
                        }
                        
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                        if (reportBreakout.ColorFormatQuintile)
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                        }
                    }

                }
                return columnIndex;
            }
            public static int WriteBeakoutAverageScoreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string styleName)
            {

                if (string.IsNullOrEmpty(styleName))
                {
                    NPG.Song averageBreakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                    if (averageBreakoutSong.AverageScore > 0)
                    {
                        if (report.ColorSongScores)
                        {
                            styleName = averageBreakoutSong.AverageScoreStyleName;
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, averageBreakoutSong.AverageScore, styleName);

                        if (reportBreakout.ColorFormatQuintile)
                        {
                            if (report.ColorSongScores)
                            {
                                styleName = averageBreakoutSong.AverageScoreFormatQuintileStyleName;
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, averageBreakoutSong.AverageScore, styleName);

                        }
                    }
                    else
                    {
                        styleName = Quintile.SetQuintileStyleName(0, true);
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                        
                        if (reportBreakout.ColorFormatQuintile)
                        {
                            if (report.ColorSongScores)
                            {
                                styleName = averageBreakoutSong.AverageScoreFormatQuintileStyleName;
                            }
                            columnIndex++;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, averageBreakoutSong.AverageScore, styleName);
                        }
                    }
                }
                else
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                    
                    if (reportBreakout.ColorFormatQuintile)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, 0, styleName);
                    }
                }


                return columnIndex;
            }
            public static int WriteBeakoutQuintileRollupCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.Breakout reportBreakout, string styleName)
            {
                columnIndex++;

                if (string.IsNullOrEmpty(styleName))
                {
                    NPG.Song quintileBreakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                    if (quintileBreakoutSong.QuintileRollupValue > 0)
                    {
                        if (report.ColorSongScores)
                        {
                            styleName = quintileBreakoutSong.QuintileRollupStyleName;
                        }
                        cmmExcelFile.WriteCellDataQuintileRollUp(rowIndex, columnIndex, quintileBreakoutSong.QuintileRollupValue, styleName);
                    }

                }
                else
                {
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);

                }
                return columnIndex;
            }

            public static int WriteBreakoutCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {
                //let's do all the breakouts
                #region
                for (int breakoutCounter = 0; breakoutCounter < report.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = report.BreakoutList[breakoutCounter];

                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song breakoutSong = NPG.Song.FindByMediabaseSongID(reportBreakout.SongList, npgSong.MediabaseSongID);

                        switch (reportBreakout.ColumnType)
                        {
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT:
                                #region
                                columnIndex = WriteBeakoutProjectCountCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, "");
                                #endregion
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                                #region
                                //need to loop through the projects to keep things in order
                                for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                    columnIndex = WriteBeakoutScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, breakoutProject.ProjectID, "");
                                }
                                #endregion
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                                #region
                                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                                {
                                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                                    columnIndex = WriteBeakoutMostRecentScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, reportStation.StationID, "");
                                }
                                break;
                            #endregion
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                                #region
                                columnIndex = WriteBeakoutAverageScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, "");
                                break;
                            #endregion
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP:
                                #region
                                columnIndex = WriteBeakoutQuintileRollupCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, "");
                                break;
                                #endregion
                        }
                    }
                    else
                    {
                        switch (reportBreakout.ColumnType)
                        {
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_PROJECT_COUNT:
                                #region
                                columnIndex = WriteBeakoutProjectCountCell(report, cmmExcelFile, null, rowIndex, columnIndex, reportBreakout, styleName);
                                #endregion
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                                #region
                                //need to loop through the projects to keep things in order
                                for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                                {
                                    CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                    columnIndex = WriteBeakoutScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, breakoutProject.ProjectID, styleName);
                                }
                                #endregion
                                break;
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                                #region
                                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                                {
                                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                                    columnIndex = WriteBeakoutMostRecentScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, reportStation.StationID, styleName);
                                }
                                break;
                            #endregion
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_AVERAGE_SCORE:
                                #region
                                columnIndex = WriteBeakoutAverageScoreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, styleName);
                                break;
                            #endregion
                            case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_QUINTILE_ROLLUP:
                                #region
                                columnIndex = WriteBeakoutQuintileRollupCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, reportBreakout, styleName);
                                break;
                                #endregion
                        }

                    }
                }
                #endregion

                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Song Data Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            /*--------------------------------------------------------------------------------------------------------------*/
            public static int WriteSongSpecialFieldCells(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {

                CMM.Song.SpinsToDate spinsToDate = CMM.Song.SpinsToDate.FindRecord(report.SpinsToDateList, npgSong.MediabaseSongID);
               // columnIndex = DION_DELETE_WriteSongSpinsToDateCell(report, cmmExcelFile, rowIndex, columnIndex, spinsToDate);
                columnIndex = WriteSongFirstMonitoredDateCell(report, cmmExcelFile, rowIndex, columnIndex, spinsToDate);
                columnIndex = WriteSongLastUpdatedCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, spinsToDate);

                return columnIndex;
            }
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            public static int WriteSongFirstMonitoredDateCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {
                CMM.Song.SpinsToDate spinsToDate = CMM.Song.SpinsToDate.FindRecord(report.SpinsToDateList, npgSong.MediabaseSongID);
                columnIndex = WriteSongFirstMonitoredDateCell(report, cmmExcelFile, rowIndex, columnIndex, spinsToDate);
                return columnIndex;
            }
            public static int WriteSongFirstMonitoredDateCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, Song.SpinsToDate spinsToDate)
            {
                if (report.ShowFirstMonitoredDate)
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(spinsToDate.FirstMonitoredDate), "date", "");
                }
                return columnIndex;
            }/*--------------------------------------------------------------------------------------------------------------*/
             /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            public static int WriteSongLastUpdatedCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex)
            {
                CMM.Song.SpinsToDate spinsToDate = CMM.Song.SpinsToDate.FindRecord(report.SpinsToDateList, npgSong.MediabaseSongID);
                columnIndex = WriteSongLastUpdatedCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, spinsToDate);
                return columnIndex;
            }
            public static int WriteSongLastUpdatedCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, Song.SpinsToDate spinsToDate)
            {
                if (report.ShowSpinsLastUpdatedDate)
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(spinsToDate.LastUpdated), "date", "");
                }
                return columnIndex;
            }
            /*--------------------------------------------------------------------------------------------------------------*/
            #endregion

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Side By Side Summary Fields */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static void WriteSideBySideTAAASummaryRow(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int startHour, int endHour, CMM.MediabaseAirPlayLogs[] airPlayLogList)
            {

                for (int stationCounter = 0; stationCounter < report.StationList.Length; stationCounter++)
                {
                    ResearchAnalystReport.Station reportStation = report.StationList[stationCounter];
                    if (reportStation.ShowTAA)
                    {
                        for (int taaCounter = 0; taaCounter < reportStation.TAAList.Length; taaCounter++)
                        {
                            ResearchAnalystReport.TAA stationTAA = reportStation.TAAList[taaCounter];
                            NPG.Song[] taaSongList = stationTAA.TAASongList;

                            double averageTAAScore = SideBySideLog.AverageByTAASCoreHourlyRange(airPlayLogList, startHour, endHour, taaSongList);
                            if (averageTAAScore <= 0)
                            {
                                averageTAAScore = 0;
                            }

                            cmmExcelFile.WriteCellDataTAAScore(rowIndex, stationTAA.SummaryColumn, averageTAAScore, "SBS_GOLD_CENTER");
                        }
                    }
                    
                }                
            }
            public static void WriteSideBySideBreakoutSummaryRow(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int startHour, int endHour, CMM.MediabaseAirPlayLogs[] airPlayLogList)
            {
                
                 #region
                for (int breakoutCounter = 0; breakoutCounter < report.BreakoutList.Length; breakoutCounter++)
                {
                    ResearchAnalystReport.Breakout reportBreakout = report.BreakoutList[breakoutCounter];

                    switch (reportBreakout.ColumnType)
                    {                       
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_INDIVIDUAL_SCORE:
                            #region

                            //need to loop through the projects to keep things in order
                            for (int breakoutProjectCounter = 0; breakoutProjectCounter < reportBreakout.ProjectList.Length; breakoutProjectCounter++)
                            {
                                CMM.ResearchAnalystReport.Project breakoutProject = reportBreakout.ProjectList[breakoutProjectCounter];
                                CMM.SalesOrder salesOrder = new SalesOrder(breakoutProject.ProjectInfo.SalesOrderID);

                                if ((reportBreakout.StationID == 0) || (salesOrder.StationID == reportBreakout.StationID))
                                {
                                    NPG.Song[] breakoutProjectSongList = breakoutProject.SongList;

                                    if (breakoutProject.ShowScores)
                                    {
                                        int averageScore = SideBySideLog.AverageByTestScoreHourlyRange(airPlayLogList, startHour, endHour, breakoutProjectSongList);
                                        cmmExcelFile.WriteCellDataSongScore(rowIndex, breakoutProject.SummaryColumn, averageScore,  "SBS_GOLD_CENTER");
                                    }
                                }                                                    
                            }
                            #endregion
                            break;
                        case ResearchAnalystReport.Breakout.BREAKOUT_COLUMN_TYPE_MOST_RECENT_SCORE:
                            #region
                            if (reportBreakout.StationID > 0)
                            {
                                int averageMostRecentScore = SideBySideLog.AverageByMostRecentScoreHourlyRange(airPlayLogList, startHour, endHour, reportBreakout.SongList);
                              //  cmmExcelFile.WriteCellDataSongScore(rowIndex, breakoutProject.SummaryColumn, averageMostRecentScore, "SBS_GOLD_CENTER");

                            }
                            break;
                            #endregion                        
                    }
                }
                #endregion
               
            }
            public static int WriteSideBySideSummaryRow(CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, string writeValue)
            {
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", "SBS_GOLD_CENTER");                
                return columnIndex;
            }
            public static void WriteSideBySideSummaryRowBlock(CMM.CMMExcel cmmExcelFile, int rowIndex, int startColumnIndex, int endColumnIndex ,string writeValue)
            {
                int columnIndex = startColumnIndex;
                for (int summaryColumn = startColumnIndex; summaryColumn <= endColumnIndex; summaryColumn++)
                {
                    WriteSideBySideSummaryRow(cmmExcelFile, rowIndex, summaryColumn, writeValue);
                    columnIndex++;
                }
            }
            public static void WriteCRGSummaryRow(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, int startHour, int endHour, CMM.MediabaseAirPlayLogs[] airPlayLogList)
            {

                int totalRecords = CMM.MediabaseAirPlayLogs.SongCountByHourlyWithOutSpotBreaks(airPlayLogList, startHour, endHour);
                int currentRecords = CMM.MediabaseAirPlayLogs.SongCountByGRCHourly(report.UniqueSongList, airPlayLogList, "C", startHour, endHour);
                int goldRecords = CMM.MediabaseAirPlayLogs.SongCountByGRCHourly(report.UniqueSongList, airPlayLogList, "G", startHour, endHour);
                int recurrentRecords = CMM.MediabaseAirPlayLogs.SongCountByGRCHourly(report.UniqueSongList, airPlayLogList, "R", startHour, endHour);

                int cPercentage = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(CMM.Functions.cmm_divide(currentRecords, totalRecords) * 100));
                int gPercentage = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(CMM.Functions.cmm_divide(goldRecords, totalRecords) * 100));
                int rPercentage = CMM.Functions.cmm_cint(CMM.Functions.cmm_round(CMM.Functions.cmm_divide(recurrentRecords, totalRecords) * 100));


                string writeData = "   C: " + cPercentage + "%  R: " + rPercentage + "%  G:  " + gPercentage + "%";
                CMM.ResearchAnalystReport.ExcelHelp.WriteSideBySideSummaryRow(cmmExcelFile, rowIndex, columnIndex, writeData);
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* GSelector Data Field */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteGSelectorCategoryCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {

                if (gSelectorOption.ShowCategory)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                        if (report.ColorGSelector)
                        {
                            if (!String.IsNullOrEmpty(gSelector.GSelectorCategoryChangeStyleName))
                            {
                                switch (gSelector.GSelectorCagtegoryStyleName)
                                {
                                    case "QUINTILE1":
                                        styleName = "QUINTILE1_CHANGE";
                                        break;
                                    case "QUINTILE2":
                                        styleName = "QUINTILE2_CHANGE";
                                        break;
                                    case "QUINTILE3":
                                        styleName = "QUINTILE3_CHANGE";
                                        break;
                                    case "QUINTILE4":
                                        styleName = "QUINTILE4_CHANGE";
                                        break;
                                    case "QUINTILE5":
                                        styleName = "QUINTILE5_CHANGE";
                                        break;
                                    default:
                                        styleName = gSelector.GSelectorCategoryChangeStyleName;

                                        break;
                                }
                            }
                            else
                            {
                                styleName = gSelector.GSelectorCagtegoryStyleName;
                            }
                        }
                        else
                        {
                            styleName = gSelector.GSelectorCategoryChangeStyleName;
                        }

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorCategory, "gselector-category", styleName);

                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-category", styleName);
                    }
                }                
                return columnIndex;
            }
            public static int WriteGSelectorTempoCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {

                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowTempo)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorTempo, "gselector-tempo", gSelector.GSelectorTempoChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-tempo", styleName);
                    }
                }                
                return columnIndex;
            }
            public static int WriteGSelectorMoodCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowMood)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorMood, "gselector-mood", gSelector.GSelectorMoodChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-mood", styleName);

                    }
                }
                return columnIndex;
            }
            public static int WriteGSelectorEnergyCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowEnergy)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorEnergy, "gselector-energy", gSelector.GSelectorEnergyChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-energy", styleName);

                    }
                }

                return columnIndex;
            }
            public static int WriteGSelectorSoundCodeCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowSoundCode)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorSoundCode, "gselector-soundcode", gSelector.GSelectorSoundCodeChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex,"", "gselector-soundcode", styleName);

                    }
                }
                
                return columnIndex;
            }
            public static int WriteGSelectorGenreCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowGenre)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorGenre, "gselector-genre", gSelector.GSelectorGenreChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-genre", styleName);
                    }
                }
                return columnIndex;
            }
            public static int WriteGSelectorThemeCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption,string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowTheme)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSelectorTheme, "gselector-theme", gSelector.GSelectorThemeChangeStyleName);
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-theme", styleName);
                    }
                }
                
                return columnIndex;
            }
            public static int WriteGSelectorContentCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                try
                {
                    if (gSelectorOption.ShowContent)
                    {

                        if (string.IsNullOrEmpty(styleName))
                        {
                            NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.GSselectorContent, "gselector-content");
                        }
                        else
                        {
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-content", styleName);
                        }
                    }
                }

               
                    catch
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-content", styleName);
                    }


                return columnIndex;
            }
            public static int WriteGSelectorMusicPointCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.GSelector gSelectorOption, string styleName)
            {
                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                if (gSelectorOption.ShowMusicPointID)
                {
                    if (string.IsNullOrEmpty(styleName))
                    {
                        NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, gSelector.MusicPointID, "gselector-musicpoint");
                    }
                    else
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "gselector-musicpoint", styleName);

                    }
                }
                
                return columnIndex;
            }
            public static int WriteGSelectorAllValuesCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, int stationID, string styleName)
            {
                for (int gSelectorCounter = 0; gSelectorCounter < report.GSelectorList.Length; gSelectorCounter++)
                {
                    ResearchAnalystReport.GSelector gSelectorOption = report.GSelectorList[gSelectorCounter];
                    CMM.CMMGSelectorServerStation gSelectorDatabase = gSelectorOption.GSelectorDatabase;
                    CMM.Station cmmStation = gSelectorOption.StationInformation;

                    if ((cmmStation.StationID == stationID) || (stationID == 0))
                    {
                       
                        if (string.IsNullOrEmpty(styleName))
                        {
                            //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                            NPG.Song gSelector = CMM.NPG.Song.FindByMediabaseSongID(gSelectorOption.UniqueSongList, npgSong.MediabaseSongID);

                            columnIndex = WriteGSelectorCategoryCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorTempoCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorMoodCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorEnergyCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorSoundCodeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorGenreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorThemeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorContentCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorMusicPointCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                        }
                        else
                        {
                            columnIndex = WriteGSelectorCategoryCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorTempoCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorMoodCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorEnergyCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorSoundCodeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorGenreCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorThemeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                            columnIndex = WriteGSelectorContentCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, "");
                            columnIndex = WriteGSelectorMusicPointCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, gSelectorOption, styleName);
                        }

                    }

                }
                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Spin Option Data Field */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WriteSpinOptionStationCountCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.NPG.Song[] spinOptionSongList = reportSpinOption.SongList;
                    CMM.NPG.Song spinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(spinOptionSongList, npgSong.MediabaseSongID);

                    if (reportSpinOption.ShowNumStations)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSpinsNumStations(rowIndex, columnIndex, spinOptionSongInformation.SpinAverageStationsSpunCount);
                    }
                }
                else
                {
                    if (reportSpinOption.ShowNumStations)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);
                    }
                }

                return columnIndex;
            }
            public static int WriteSpinOptionStationSpinCountsCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.Song.SpinsToDate[] filterSpinOptionList = reportSpinOption.SongSpinCountList;
                    CMM.Song.SpinsToDate filterSpinSongInformation = CMM.Song.SpinsToDate.FindRecord(filterSpinOptionList, npgSong.MediabaseSongID);

                    if (report.ColorSpins)
                    {
                        styleName = filterSpinSongInformation.SpinStyleName;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, filterSpinSongInformation.ComputedSpinCount, styleName);

                }
                else
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", styleName);
                }

                return columnIndex;
            }
            public static int WriteSpinOptionStationSpinCountsRankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.Song.SpinsToDate[] filterSpinOptionList = reportSpinOption.SongSpinCountList;
                    CMM.Song.SpinsToDate filterSpinSongInformation = CMM.Song.SpinsToDate.FindRecord(filterSpinOptionList, npgSong.MediabaseSongID);

                    //now check to see if we have a rank
                    if (reportSpinOption.ShowStationSpinsRank)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSpinsRank(rowIndex, columnIndex, filterSpinSongInformation.SpinRank);
                    }
                }
                else
                {

                    //now check to see if we have a rank
                    if (reportSpinOption.ShowStationSpinsRank)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","",styleName);
                    }
                }

                return columnIndex;
            }

            public static int WriteSpinOptionAverageByStationSpunsCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {

                    CMM.NPG.Song[] spinOptionSongList = reportSpinOption.SongList;
                    CMM.NPG.Song spinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(spinOptionSongList, npgSong.MediabaseSongID);

                    if (report.ColorSpins)
                    {
                        styleName = spinOptionSongInformation.SpinAverageStationsSpunStyleName;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, spinOptionSongInformation.SpinAverageStationsSpunSpinCount, styleName);

                }
                else

                {

                   
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", styleName);

                }
                return columnIndex;
            }
            public static int WriteSpinOptionAverageByStationSpunsRankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.NPG.Song[] spinOptionSongList = reportSpinOption.SongList;
                    CMM.NPG.Song spinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(spinOptionSongList, npgSong.MediabaseSongID);

                    if (reportSpinOption.ShowAverageStationsSpunRank)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSpinsRank(rowIndex, columnIndex, spinOptionSongInformation.SpinAverageStationsSpunRank);
                    }
                }
                else
                {
                   
                    if (reportSpinOption.ShowAverageStationsSpunRank)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","",styleName);
                    }
                }

                return columnIndex;
            }

            public static int WriteSpinOptionAverageAllStationsCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.NPG.Song[] spinOptionSongList = reportSpinOption.SongList;
                    CMM.NPG.Song spinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(spinOptionSongList, npgSong.MediabaseSongID);

                    if (report.ColorSpins)
                    {
                        styleName = spinOptionSongInformation.SpinAverageStationsAllStyleName;
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, spinOptionSongInformation.SpinAverageStationsAllSpinCount, styleName);
                }
                else
                {
                    
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", styleName);

                }
                return columnIndex;
            }
            public static int WriteSpinOptionAverageAllStationsRankCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption reportSpinOption, string styleName)
            {
                if (string.IsNullOrEmpty(styleName))
                {
                    CMM.NPG.Song[] spinOptionSongList = reportSpinOption.SongList;
                    CMM.NPG.Song spinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(spinOptionSongList, npgSong.MediabaseSongID);

                    if (reportSpinOption.ShowAverageStationsAllRank)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSpinsRank(rowIndex, columnIndex, spinOptionSongInformation.SpinAverageStationsAllRank);
                    }
                }
                else
                {
                   
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","",styleName);
                 
                }
                

                return columnIndex;
            }

            public static int WriteSpinOptionCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, int stationID, string styleName)
            {

                //we first need to run through the original ones to check if we have multipe stations/markets
                for (int spinOptionCounter = 0; spinOptionCounter < report.SpinOptionList.Length; spinOptionCounter++)
                {
                    ResearchAnalystReport.SpinOption originalSpinOption = report.SpinOptionList[spinOptionCounter];

                    //now just filter out the Final Spin Option list with those that are the same
                    ResearchAnalystReport.SpinOption[] filteredOptionList = Array.FindAll(report.FinalSpinOptionList, x => x.ResearchAnalystReportSpinOptionID == originalSpinOption.ResearchAnalystReportSpinOptionID);

                    if (string.IsNullOrEmpty(styleName))
                    {
                        CMM.NPG.Song[] originalSpinOptionSongList = originalSpinOption.SongList;
                        CMM.NPG.Song originalSpinOptionSongInformation = CMM.NPG.Song.FindByMediabaseSongID(originalSpinOptionSongList, npgSong.MediabaseSongID);

                        //for the original spin option, we want to see if we have the # Stations Spun Option
                        switch (originalSpinOption.ColumnType)
                        {
                            case CMM.ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                                if ((originalSpinOption.StationID == 0) && (stationID == 0))
                                {
                                    columnIndex = WriteSpinOptionStationCountCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, "");
                                }
                                break;
                        }

                        //now run the filtered options for Spin Counts only (and this might be multiple stations/markets)
                        for (int filterOptionCounter = 0; filterOptionCounter < filteredOptionList.Length; filterOptionCounter++)
                        {
                            ResearchAnalystReport.SpinOption filterOption = filteredOptionList[filterOptionCounter];
                            CMM.Song.SpinsToDate[] filterSpinOptionList = filterOption.SongSpinCountList;
                            CMM.Song.SpinsToDate filterSpinSongInformation = CMM.Song.SpinsToDate.FindRecord(filterSpinOptionList, npgSong.MediabaseSongID);

                            ///see iff we are doing a specific station or all stations
                            if ((filterOption.StationID == stationID) || (stationID == 0))
                            {
                                //to start we will only be doing columns with Spin Counts
                                switch (filterOption.ColumnType)
                                {
                                    case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                                        switch (filterOption.SpinDateRangeOption)
                                        {
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                                columnIndex = WriteSpinOptionStationSpinCountsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, "");
                                                columnIndex = WriteSpinOptionStationSpinCountsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, "");
                                                break;
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                                columnIndex = WriteSpinOptionStationSpinCountsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, "");
                                                break;
                                        }
                                        break;
                                    default: //teh rest
                                             //do nothing till the next stage
                                        break;
                                }
                            }
                        }

                        //now we can print out the Averages
                        if (stationID == 0)
                        {
                            switch (originalSpinOption.ColumnType)
                            {
                                case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                                    switch (originalSpinOption.SpinDateRangeOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                            columnIndex = WriteSpinOptionAverageByStationSpunsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, "");
                                            columnIndex = WriteSpinOptionAverageByStationSpunsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, "");
                                            break;
                                    }
                                    break;
                                case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                                    switch (originalSpinOption.SpinDateRangeOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                            columnIndex = WriteSpinOptionAverageAllStationsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, "");
                                            columnIndex = WriteSpinOptionAverageAllStationsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption,"");
                                            break;
                                    }
                                    break;
                            }
                        }
                    }
                    else
                    {
                        //for the original spin option, we want to see if we have the # Stations Spun Option
                        switch (originalSpinOption.ColumnType)
                        {
                            case CMM.ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                                if ((originalSpinOption.StationID == 0) && (stationID == 0))
                                {
                                    columnIndex = WriteSpinOptionStationCountCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, styleName);
                                }
                                break;
                        }

                        //now run the filtered options for Spin Counts only (and this might be multiple stations/markets)
                        for (int filterOptionCounter = 0; filterOptionCounter < filteredOptionList.Length; filterOptionCounter++)
                        {
                            ResearchAnalystReport.SpinOption filterOption = filteredOptionList[filterOptionCounter];

                            ///see iff we are doing a specific station or all stations
                            if ((filterOption.StationID == stationID) || (stationID == 0))
                            {
                                //to start we will only be doing columns with Spin Counts
                                switch (filterOption.ColumnType)
                                {
                                    case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                                        switch (filterOption.SpinDateRangeOption)
                                        {
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                                columnIndex = WriteSpinOptionStationSpinCountsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, styleName);
                                                columnIndex = WriteSpinOptionStationSpinCountsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, styleName);
                                                break;
                                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                                columnIndex = WriteSpinOptionStationSpinCountsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, filterOption, styleName);
                                                break;
                                        }
                                        break;
                                    default: //teh rest
                                             //do nothing till the next stage
                                        break;
                                }
                            }
                        }

                        //now we can print out the Averages
                        if (stationID == 0)
                        {
                            switch (originalSpinOption.ColumnType)
                            {
                                case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_SPUN_STATIONS:
                                    switch (originalSpinOption.SpinDateRangeOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                            columnIndex = WriteSpinOptionAverageByStationSpunsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, styleName);
                                            columnIndex = WriteSpinOptionAverageByStationSpunsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, styleName);
                                            break;
                                    }
                                    break;
                                case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_AVERAGE_BY_ALL_STATIONS:
                                    switch (originalSpinOption.SpinDateRangeOption)
                                    {
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                                        case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                            columnIndex = WriteSpinOptionAverageAllStationsCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, styleName);
                                            columnIndex = WriteSpinOptionAverageAllStationsRankCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, originalSpinOption, styleName);
                                            break;
                                    }
                                    break;
                            }
                        }
                    }
                }
                return columnIndex;
            }
            public static int WriteSpinOptionSpinCountColumnCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, ResearchAnalystReport.SpinOption spinOption)
            {
                CMM.Song.SpinsToDate[] spinOptionSongList = spinOption.SongSpinCountList;
                CMM.Song.SpinsToDate spinOptionSongInformation = CMM.Song.SpinsToDate.FindRecord(spinOptionSongList, npgSong.MediabaseSongID);

                                    //to start we will only be doing columns with Spin Counts
                switch (spinOption.ColumnType)
                {
                    case ResearchAnalystReport.SpinOption.SPIN_COLUMN_TYPE_STATION_SPIN_COUNTS:
                        switch (spinOption.SpinDateRangeOption)
                        {
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_STATION_SPINS_TO_DATE:
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_LAST_X_DAYS:
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_TILL_SPECIFIC_DATE:
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_CUSTOM_DATE_RANGE:
                                columnIndex++; //next column regardless
                                string styleName = "";
                                if (report.ColorSpins)
                                {
                                    styleName = spinOptionSongInformation.SpinStyleName;
                                }
                                cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, spinOptionSongInformation.ComputedSpinCount, styleName);

                                //now check to see if we have a rank
                                if (spinOption.ShowStationSpinsRank)
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellDataSpinsRank(rowIndex, columnIndex, spinOptionSongInformation.SpinRank);
                                }
                                break;
                            case ResearchAnalystReport.SpinOption.SPIN_DATE_OPTION_MARKET_SPINS_TO_DATE:
                                columnIndex++;
                                cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, spinOptionSongInformation.ComputedSpinCount);
                                break;

                        }
                        break;
                    default: //teh rest
                             //do nothing till the next stage
                        break;
                }


                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/

            /*--------------------------------------------------------------------------------------------------------------*/
            /* Peak Chart Data Field */
            /*--------------------------------------------------------------------------------------------------------------*/
            #region
            public static int WritePeakChartPositionCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {
                
                if (report.ShowPeakChartPosition)
                {
                    columnIndex++;

                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellDataPeakValue(rowIndex, columnIndex, npgSong.PeakRankMostRecent);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);
                    }
                }

                return columnIndex;
            }
            public static int WritePeakChartWeekCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {

                if (report.ShowPeakChartWeek)
                {
                    columnIndex++;
                    if (string.IsNullOrEmpty(styleName))
                    {
                        cmmExcelFile.WriteCellDataPeakWeek(rowIndex, columnIndex, npgSong.PeakWeekMostRecent);
                    }
                    else
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "","", styleName);
                    }
                }                

                return columnIndex;
            }
            public static int WritePeakValueCell(CMM.ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, NPG.Song npgSong, int rowIndex, int columnIndex, string styleName)
            {
                columnIndex = WritePeakChartWeekCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, styleName);
                columnIndex = WritePeakChartPositionCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, styleName);
                return columnIndex;
            }
            #endregion
            /*--------------------------------------------------------------------------------------------------------------*/


            /*********************************************************************/
            //   CREATE EXTRA TABS
            /*********************************************************************/
            public static int CreateNotesTab(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, string notes)
            {
                if (string.IsNullOrEmpty(notes))
                {
                    return currentWorkSheetNumber;
                }

                string[] notesArray = Functions.Split(notes, "\n");
                int rowIndex = 0;
                int columnIndex = 0;

                //setup excel and create the tab
                #region
                currentWorkSheetNumber++; //increment to create new sheet
                string tabName = "Notes";
                cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                cmmExcelFile.SetZoom(report.ZoomPercentage);
                //freeze columns  DION?
                #endregion

                //write out the header lines
                rowIndex = 0;
                cmmExcelFile.WriteCellHeader(rowIndex, 0, "Notes", "", 500);

                for (int noteCounter = 0; noteCounter < notesArray.Length; noteCounter++)
                {
                    string writeNote = notesArray[noteCounter];

                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeNote);

                }


                //all done, so return the worksheet number
                return currentWorkSheetNumber;
            }
            public static int CreateGSelectorLog(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber)
            {
                /*********************************************************************/
                //let's see if we want to do any g-selector logs
                /*********************************************************************/
                for (int gSelectorCounter = 0; gSelectorCounter < report.GSelectorList.Length; gSelectorCounter++)
                {
                    ResearchAnalystReport.GSelector reportGSelector = report.GSelectorList[gSelectorCounter];
                    CMM.Station cmmStation = reportGSelector.StationInformation;
                    CMM.CMMGSelectorServerStation gSelectorDatabase = reportGSelector.GSelectorDatabase;

                    int rowIndex = 0;  //reset the row indexd
                                       //check if we want to create a log record
                    if (reportGSelector.CreateTabLog)
                    {
                        //get the song list  DION - this might have already existsed
                        CMM.SongStationGSelectorSettting[] songList = CMM.SongStationGSelectorSettting.ListByLogDateByStationDatabase(reportGSelector.GSelectorServerDatabaseID, reportGSelector.GSelectorLogDate);

                        //setup excel and create the tab
                        #region
                        currentWorkSheetNumber++; //increment to create new sheet
                        string logDate = Functions.cmm_date(reportGSelector.GSelectorLogDate);
                        string formatedLogDate = Functions.cmm_replace(logDate, "/", "-");
                        string tabName = currentWorkSheetNumber + " - GSelector Log " + formatedLogDate;
                        cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                        cmmExcelFile.SetZoom(report.ZoomPercentage);
                        #endregion


                        //provide information headers
                        #region 
                        cmmExcelFile.WriteCellData(rowIndex, 1, "Station:" + cmmStation.StationName);

                        rowIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, 1, "Database: " + gSelectorDatabase.GSelectorStationName);
                        #endregion

                        //write out the header lines
                        #region
                        rowIndex++; //blank lines
                        rowIndex++; //blank line
                        cmmExcelFile.WriteCellHeader(rowIndex, 0, "Category", "", 75);
                        cmmExcelFile.WriteCellHeader(rowIndex, 1, "Title", "title");
                        cmmExcelFile.WriteCellHeader(rowIndex, 2, "Artist", "artist");
                        cmmExcelFile.WriteCellHeader(rowIndex, 3, "Tempo", "", 60);
                        cmmExcelFile.WriteCellHeader(rowIndex, 4, "Energy", "", 60);
                        cmmExcelFile.WriteCellHeader(rowIndex, 5, "Mood", "", 60);
                        cmmExcelFile.WriteCellHeader(rowIndex, 6, "Sound Code", "", 200);
                        cmmExcelFile.WriteCellHeader(rowIndex, 7, "Genre", "", 125);
                        cmmExcelFile.WriteCellHeader(rowIndex, 8, "MBSID", "mbsid");
                        cmmExcelFile.WriteCellHeader(rowIndex, 9, "Music\nPoint ID", "number", 80);
                        cmmExcelFile.WriteCellHeader(rowIndex, 10, "Map to\nMBSID", "", 100);
                        #endregion

                        //write out the song date
                        #region
                        for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                        {
                            SongStationGSelectorSettting record = songList[songCounter];

                            //some variables to use to write artist/title
                            string artistName = "";
                            string songTitle = "";

                            //need to find the song and the proper way to write Artist Title
                            #region
                            //based on the record let's see if we can find the song information from the Unique list
                            NPG.Song npgSong = NPG.Song.FindByMediabaseSongID(report.UniqueSongList, record.MediabaseSongID);

                            //if we found the song then pull the information from there
                            if (npgSong.MediabaseSongID > 0)
                            {
                                artistName = npgSong.SongInformation.ArtistName();
                                songTitle = npgSong.SongInformation.SongTitle;
                            }
                            else
                            {
                                //we couldn't find it in our unique list so let's see if we can find it in the database
                                int cmmSongID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);

                                //if we found the song then get the information for that song
                                if (cmmSongID > 0)
                                {
                                    CMM.Song cmmSong = new Song(cmmSongID);
                                    CMM.Artist cmmArtist = new Artist(cmmSong.ArtistID);
                                    artistName = cmmArtist.ArtistName;
                                    songTitle = cmmSong.SongTitle;
                                }
                                else
                                {
                                    //otherwise we can't find it, so use the record information
                                    artistName = record.ArtistName;
                                    songTitle = record.SongTitle;
                                }
                            }
                            #endregion

                            //we now have the Artist Title the way we want it
                            //write out the rest of the information
                            #region
                            rowIndex++;
                            int columnIndex = -1;

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorCategory, "category");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, songTitle);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistName);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorTempo, "number");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorEnergy, "number");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorMood, "number");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorSoundCode);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.GSelectorGenre);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MusicPointID);

                            //if we don't have a MBSID, let's create a link to map it
                            if (record.MediabaseSongID == 0)
                            {
                                CMM.MusicPointLog musicPointLog = CMM.MusicPointLog.GetByMusicPointID(record.MusicPointID);

                                if (musicPointLog.MusicPointID > 0)
                                {
                                    report.MusicPointMappingTableAdd(record.MusicPointID);

                                    string hyperLink = "http://intranet.criticalmassmedia.com/music-point/music-point-index.aspx?MusicPointID=" + record.MusicPointID + "&ResearchAnalystReportID=" + report.ResearchAnalystReportID;
                                    columnIndex++;
                                    cmmExcelFile.WriteCellDataHyperLink(rowIndex, columnIndex, hyperLink, "Map Song");
                                }
                                else
                                {
                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "");
                                }

                            }
                            #endregion
                        }
                        #endregion

                    }
                }

                //all done, so return the worksheet number
                return currentWorkSheetNumber;
            }
            public static int CreateGSelectorHoldLog(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber)
            {
                /*********************************************************************/
                //let's see if we want to do any g-selector logs
                /*********************************************************************/
                for (int gSelectorCounter = 0; gSelectorCounter < report.GSelectorList.Length; gSelectorCounter++)
                {
                    ResearchAnalystReport.GSelector reportGSelector = report.GSelectorList[gSelectorCounter];
                    CMM.Station cmmStation = reportGSelector.StationInformation;
                    CMM.CMMGSelectorServerStation gSelectorDatabase = reportGSelector.GSelectorDatabase;

                    int rowIndex = 0;  //reset the row indexd
                                       //check if we want to create a log record

                    //get the song list  DION - this might have already existsed
                    CMM.GSelectorSongs[] songList = CMM.GSelectorCoding.GetSongListByStationID(cmmStation.StationID);
                    songList = songList.OrderBy(a => a.Artist).ThenBy(a => a.Title).ToList().ToArray();

                    //setup excel and create the tab
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = currentWorkSheetNumber + " - GSelector Hold Log";
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.SetZoom(report.ZoomPercentage);
                    #endregion


                    //provide information headers
                    #region 
                    cmmExcelFile.WriteCellData(rowIndex, 1, "Station:" + cmmStation.StationName);

                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, 1, "Database: " + gSelectorDatabase.GSelectorStationName);
                    #endregion

                    //write out the header lines
                    #region
                    rowIndex++; //blank lines
                    rowIndex++; //blank line
                    cmmExcelFile.WriteCellHeader(rowIndex, 0, "Category", "", 75);
                    cmmExcelFile.WriteCellHeader(rowIndex, 1, "Category Group", "", 150);
                    cmmExcelFile.WriteCellHeader(rowIndex, 2, "Artist", "artist");
                    cmmExcelFile.WriteCellHeader(rowIndex, 3, "Title", "title");
                    cmmExcelFile.WriteCellHeader(rowIndex, 4, "MBSID", "mbsid");
                    cmmExcelFile.WriteCellHeader(rowIndex, 5, "Music\nPoint ID", "number", 80);
                    #endregion

                    //write out the song date
                    #region
                    for (int songCounter = 0; songCounter < songList.Length; songCounter++)
                    {
                        CMM.GSelectorSongs record = songList[songCounter];

                        string categoryGroup = Functions.UpperCase(record.CategoryGroup);
                        bool showRecord = false;

                        if (Functions.cmm_stringExists(categoryGroup, "HOLD"))
                            {
                            showRecord = true;
                        }
                        //some variables to use to write artist/title
                        string artistName = "";
                        string songTitle = "";

                        //need to find the song and the proper way to write Artist Title
                        #region
                        //based on the record let's see if we can find the song information from the Unique list
                        NPG.Song npgSong = NPG.Song.FindByMediabaseSongID(report.UniqueSongList, record.MediabaseSongID);

                        //if we found the song then pull the information from there
                        if (npgSong.MediabaseSongID > 0)
                        {
                            artistName = npgSong.SongInformation.ArtistName();
                            songTitle = npgSong.SongInformation.SongTitle;
                        }
                        else
                        {
                            //we couldn't find it in our unique list so let's see if we can find it in the database
                            int cmmSongID = CMM.Song.SongIDByMediabaseSongID(record.MediabaseSongID);

                            //if we found the song then get the information for that song
                            if (cmmSongID > 0)
                            {
                                CMM.Song cmmSong = new Song(cmmSongID);
                                CMM.Artist cmmArtist = new Artist(cmmSong.ArtistID);
                                artistName = cmmArtist.ArtistName;
                                songTitle = cmmSong.SongTitle;
                            }
                            else
                            {
                                //otherwise we can't find it, so use the record information
                                artistName = record.Artist;
                                songTitle = record.Title;
                            }
                        }
                        #endregion

                        //we now have the Artist Title the way we want it
                        //write out the rest of the information
                        #region
                        if (showRecord)
                        {
                            rowIndex++;
                            int columnIndex = -1;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.Category, "category");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.CategoryGroup, "");
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistName);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, songTitle);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MediabaseSongID);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MediaID);
                        }
                        #endregion
                    }
                    #endregion


                }

                //all done, so return the worksheet number
                return currentWorkSheetNumber;
            }
            public static int CreateSchedulerLog(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber)
            {

                //now let's create each tab              
                for (int airplayLogCounter = 0; airplayLogCounter < report.AirplayLogs.Length; airplayLogCounter++)
                {
                    //get the sheet to work with
                    ResearchAnalystReport.AirplayLog airplayLog = report.AirplayLogs[airplayLogCounter];
                    for (int stationCounter = 0; stationCounter < airplayLog.StationList.Length; stationCounter++)
                    {
                        ResearchAnalystReport.AirplayLogStation airplayLogStation = airplayLog.StationList[stationCounter];
                        CMM.MediabaseAirPlayLogs[] stationDailyLog = airplayLogStation.DailyLog;
                        GSelectorScheduleLog[] scheduledLogList = airplayLogStation.ScheduleLog;
                        CMM.Station cmmStation = airplayLogStation.StationInformation;


                        //only do it if we have a scheudle log
                        if (scheduledLogList != null)
                        {
                            int rowIndex = 0;
                            int maxColumnNumber = 0;
                            int actualOrder = 0;
                            int scheduleOrder = 0;
                            currentWorkSheetNumber++;


                            //create the tab
                            #region
                            string scheduleDate = Functions.cmm_date(airplayLogStation.AirplayLogDate);
                            string formatedScheduleDate = Functions.cmm_replace(scheduleDate, "/", "-");
                            string tabName = currentWorkSheetNumber + " - Sch vs Act " + formatedScheduleDate;
                            cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                            cmmExcelFile.SetZoom(report.ZoomPercentage);

                            cmmExcelFile.FreezePane(2, 0);
                            #endregion


                            CMM.NPG.Song[] schedulerSongList = Array.FindAll(report.UniqueSongList, x => x.MediabaseSongID > 0);
                            schedulerSongList = NPG.Song.SetCategoryName(schedulerSongList, cmmStation.StationID, true);
                            schedulerSongList = NPG.Song.SetCategoryNameByDate(schedulerSongList, cmmStation.StationID, true, scheduleDate);


                            //the header
                            #region
                            cmmExcelFile.MergeHeaderColumns(0, 0, 7, cmmStation.StationName + " Scheduled (" + scheduleDate + ")");
                            cmmExcelFile.MergeHeaderColumns(0, 8, 7, cmmStation.StationName + " Actual (" + scheduleDate + ")");


                            rowIndex = 1;
                            int columnIndex = -1;

                            columnIndex++;  //0
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Order", "", 75);

                            columnIndex++; //1
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Log Time", "", 85);

                            columnIndex++;//2
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "", 220);

                            columnIndex++; //3
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "", 183);

                            columnIndex++; //4
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "", 70);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Most Recent\nCategory", "", 70);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, scheduleDate + "\nCategory", "", 70);

                            columnIndex++; //6
                            maxColumnNumber = columnIndex;

                            //Actual 
                            columnIndex++; //7
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Order", "", 75);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Log Time", "", 85);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "", 220);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "", 183);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "", 70);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Most Recent\nCategory", "", 70);

                            columnIndex++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, scheduleDate + "\nCategory", "", 70);
                            #endregion

                            //reset and get counts per hours
                            report.ComputeHourlyPartsScheduleLog(stationDailyLog, scheduledLogList);


                            int startRow = rowIndex++;
                            //loop through each hourly counter and then see if we want to show it based on settings
                            for (int hourlyCounter = 0; hourlyCounter < report.MaxSongsInHourlyPart.Length; hourlyCounter++)
                            {
                                bool showHourlyRecord = ShowHourlyRecord(report, hourlyCounter);
                                if (showHourlyRecord)
                                {
                                    int maxSongsInHourlyPart = report.MaxSongsInHourlyPart[hourlyCounter];
                                    //Get the text for the current hour to work with
                                    string hourlyText = Functions.HourlyName(hourlyCounter);

                                    rowIndex = startRow;

                                    

                                    if (scheduledLogList != null)
                                    {
                                        //we want to get a list of NPG Songs
                                       
                                        
                                        for (int scheduleCounter = 0; scheduleCounter < scheduledLogList.Length; scheduleCounter++)
                                        {
                                            GSelectorScheduleLog scheduleLog = scheduledLogList[scheduleCounter];
                                            bool showRecord = false;
                                            if (hourlyCounter == scheduleLog.HourPart)
                                            {
                                                showRecord = true;
                                            }

                                            if (showRecord)
                                            {
                                                //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                                                NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(report.UniqueSongList, scheduleLog.MediabaseSongID);

                                                string artistName = "";
                                                string songTitle = "";
                                                string songStyle = "";
                                                string mostRecentSongCategory = "";
                                                string dateSongCategory = "";

                                                if (!scheduleLog.SongFound)
                                                {
                                                       songStyle = "QUINTILE3";
                                                }

                                                //if we don't have the song in our list
                                                if (npgSong.MediabaseSongID == 0)
                                                {
                                                    artistName = scheduleLog.ArtistName;
                                                    songTitle = scheduleLog.SongTitle;

                                                    if (string.IsNullOrEmpty(songTitle))
                                                    {
                                                        if (!string.IsNullOrEmpty(scheduleLog.UnscheduledCategoryGroup))
                                                        {
                                                            artistName = "UnScheduled Log";
                                                            songTitle = scheduleLog.UnscheduledCategoryGroup;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    artistName = npgSong.SongInformation.ArtistName();
                                                    songTitle = npgSong.SongInformation.SongTitle;
                                                }


                                                //set the song category
                                                CMM.NPG.Song categorySong = CMM.NPG.Song.FindByMediabaseSongID(schedulerSongList, npgSong.MediabaseSongID);
                                                mostRecentSongCategory = categorySong.SongCategoryName;
                                                dateSongCategory = categorySong.SongCategoryNameByDate;

                                                rowIndex++;
                                                columnIndex = -1;
                                                scheduleOrder++;

                                                //Actual Order 
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, scheduleOrder, "number", songStyle);

                                                //LogTime                                         
                                                columnIndex++;
                                                string writeData = CMM.Functions.cmm_time(scheduleLog.ScheduledTime, false);
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeData, "time", songStyle);

                                                //Artist
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistName, "Title", songStyle);

                                                //title
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, songTitle, "Title", songStyle);

                                                //MBSID
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, scheduleLog.MediabaseSongID, "number", songStyle);

                                                //Most Recent Category
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, mostRecentSongCategory, "category", songStyle);


                                                //Category by Date
                                                columnIndex++;
                                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, dateSongCategory, "category", songStyle);
                                                if (scheduleLog.MediabaseSongID == 0)
                                                {
                                                    CMM.MusicPointLog musicPointLog = CMM.MusicPointLog.GetByMusicPointID(scheduleLog.MediaID);

                                                    if (musicPointLog.MusicPointID > 0)
                                                    {
                                                        report.MusicPointMappingTableAdd(scheduleLog.MediaID);
                                                        string hyperLink = "http://intranet.criticalmassmedia.com/music-point/music-point-index.aspx?MusicPointID=" + musicPointLog.MusicPointID + "&ResearchAnalystReportID=" + report.ResearchAnalystReportID;
                                                        columnIndex++;
                                                        cmmExcelFile.WriteCellDataHyperLink(rowIndex, columnIndex, hyperLink, "Map Song");
                                                    }
                                                    else
                                                    {
                                                        columnIndex++;
                                                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "");
                                                    }

                                                }

                                               
                                            }
                                        }


                                        rowIndex = startRow;
                                        //we want to get a list of NPG Songs
                                        CMM.NPG.Song[] actualSongList = Array.FindAll(report.UniqueSongList, x => x.MediabaseSongID > 0);
                                        actualSongList = NPG.Song.SetCategoryName(actualSongList, cmmStation.StationID);


                                        for (int actualCounter = 0; actualCounter < stationDailyLog.Length; actualCounter++)
                                        {
                                            string songStyle = "";
                                            //get reference to the log
                                            CMM.MediabaseAirPlayLogs airplayLogRecord = airplayLogStation.DailyLog[actualCounter];
                                            bool showRecord = false;

                                            if (hourlyCounter == airplayLogRecord.HourPart)
                                            {
                                                showRecord = true;
                                            }

                                            if (showRecord)
                                            {
                                                if (!airplayLogRecord.SpotBreak)
                                                {
                                                    //find the song we are looking for (and remove any songs that don't have a valid MBSID)
                                                    NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(report.UniqueSongList, airplayLogRecord.MediabaseSongID);

                                                    if (!airplayLogRecord.SongFound)
                                                    {
                                                        songStyle = "ScheduleLog";
                                                    }
                                                    actualOrder++;
                                                    columnIndex = maxColumnNumber;
                                                    rowIndex++;

                                                    //set the song category
                                                    CMM.NPG.Song categorySong = CMM.NPG.Song.FindByMediabaseSongID(actualSongList, npgSong.MediabaseSongID);
                                                    string mostRecentSongCategory = categorySong.SongCategoryName;
                                                    string dateSongCategory = categorySong.SongCategoryNameByDate;



                                                    //Actual Order 
                                                    columnIndex++;
                                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, actualOrder, "number", songStyle);

                                                    //LogTime  
                                                    columnIndex = ExcelHelp.WriteLogTimeCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, airplayLogRecord.MonitorDateTime, songStyle);

                                                    //Artist
                                                    columnIndex = ExcelHelp.WriteArtistNameCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, songStyle);

                                                    //title
                                                    columnIndex = ExcelHelp.WriteSongTitleCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, songStyle);

                                                    //MBSID
                                                    columnIndex = ExcelHelp.WriteMBSIDCell(report, cmmExcelFile, npgSong, rowIndex, columnIndex, songStyle);

                                                    //Most Recent category
                                                    columnIndex++;
                                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, mostRecentSongCategory, "category", songStyle);

                                                    //category by date
                                                    columnIndex++;
                                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, dateSongCategory, "category", songStyle);
                                                }
                                                else
                                                {
                                                    string spotBreakClass = "SBS_SPOT_BREAK";
                                                    string spotBreakWrite = "Spot Break";
                                                    string spotBreakDuration = airplayLogRecord.SpotBreakWriteDuration();

                                                    columnIndex = maxColumnNumber;
                                                    rowIndex++;

                                                    //Actual Order 
                                                    columnIndex++;
                                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", spotBreakClass);

                                                    //LogTime  
                                                    columnIndex = ExcelHelp.WriteLogTimeCell(report, cmmExcelFile, null, rowIndex, columnIndex, airplayLogRecord.MonitorDateTime, spotBreakClass);

                                                    //Artist
                                                    columnIndex = ExcelHelp.WriteSpotBreakCell(report, cmmExcelFile, spotBreakWrite, rowIndex, columnIndex, spotBreakClass);

                                                    //title
                                                    columnIndex = ExcelHelp.WriteSpotBreakCell(report, cmmExcelFile, spotBreakDuration, rowIndex, columnIndex, spotBreakClass);

                                                    //MBSID
                                                    columnIndex = ExcelHelp.WriteSpotBreakCell(report, cmmExcelFile, "", rowIndex, columnIndex, spotBreakClass);

                                                    //category
                                                    columnIndex++;
                                                }
                                            }


                                        }


                                        startRow += maxSongsInHourlyPart + 1;

                                        #region
                                        columnIndex = -1;

                                        columnIndex++; //0 - order
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, hourlyText, "text", "SBS_GOLD_CENTER");

                                        columnIndex++; //1 - Time
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //2 - Artist
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //3 - Title
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //4 - MBSID
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //5 - Category
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //6 - blank
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        /***********************************************/
                                        //ACTUAL SECTION
                                        /***********************************************/
                                        #region
                                        columnIndex++; //7 - Order
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //8 - Log Time
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //9 - Artist
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //10 - title
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "text", "SBS_GOLD_CENTER");

                                        columnIndex++; //12 - MBSIDE
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");

                                        columnIndex++; //13 - Category
                                        cmmExcelFile.WriteCellData(startRow, columnIndex, "", "", "SBS_GOLD_CENTER");
                                        #endregion
                                        /***********************************************/
                                        /***********************************************/

                                        #endregion
                                    }

                                }


                            }

                        }

                    }
                }

                //all done, so return the worksheet number
                return currentWorkSheetNumber;
            }

            /*********************************************************************/
            //   CREATE WIDGET TABS
            /*********************************************************************/

            /*********************************************************************/
            public static int CreateWidgetTabs(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber)
            {
                CMM.ResearchAnalystReportWidget[] reportWidgetList = CMM.ResearchAnalystReportWidget.List(report.ResearchAnalystReportID);


                for (int counter = 0; counter < reportWidgetList.Length; counter++)
                {
                    CMM.ResearchAnalystReportWidget reportWidget = reportWidgetList[counter];

                    switch (reportWidget.ResearchAnalystWidgetID)
                    {
                        case 1: //Category By Hour
                            //dionx currentWorkSheetNumber = Create_AirplayLog(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            currentWorkSheetNumber = Create_CategoryByHour(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;
                        case 2: //Hour By Category
                            currentWorkSheetNumber = Create_HourByCategory(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;
                        case 3: //Category By Day Of Week
                            currentWorkSheetNumber = Create_CategoryByDayOfWeek(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;
                        case 4: //Day Of Week  by Category
                            currentWorkSheetNumber = Create_DayOfWeekByCategory(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;
                        case 5: //Category by Date
                            currentWorkSheetNumber = Create_CategoryByDates(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;
                        case 6: //Date by Category
                            currentWorkSheetNumber = Create_DatesByCategory(report, cmmExcelFile, currentWorkSheetNumber, reportWidget);
                            break;


                    }
                }

                return currentWorkSheetNumber;
            }
            public static CMM.ResearchAnalystWidget.CategoryData[] GetCategoryData(int cmmStationID, string startDate, string endDate)
            {
                CMM.Station cmmStation = new CMM.Station(cmmStationID);
                CMM.Mediabase.MediabaseStation mediabaseStation = new Mediabase.MediabaseStation(cmmStation.MediabaseStationID);


                CMM.MediabaseAirPlayLogs[] airplayLogList = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(cmmStation.MediabaseStationID, startDate, endDate);
                CMM.NPG.Song[] npgSongList = CMM.NPG.Song.UniqueSongListFromMediabaseAirplayLogs(airplayLogList);
                npgSongList = CMM.NPG.Song.SetCategoryName(npgSongList, cmmStation.StationID, true);

                CMM.SongCategory[] songCategoryList = CMM.NPG.GetUniqueCategoryListFromSongList(npgSongList);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = CMM.ResearchAnalystWidget.CategoryData.InitializeFromCategoryList(songCategoryList, startDate, endDate);

                categoryDataList = CMM.ResearchAnalystWidget.CategoryData.BuildCounters(categoryDataList, airplayLogList, npgSongList);

                return categoryDataList;
            }
            /*********************************************************************/

            public static int Create_AirplayLog(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {
                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_AirplayLog";
                int rowIndex = 0;
                int columnIndex = 0;
                int numUniqueSongs = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.MediabaseAirPlayLogs[] airplayLogList = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(cmmStation.MediabaseStationID, startDate, endDate);
                CMM.NPG.Song[] npgSongList = CMM.NPG.Song.UniqueSongListFromMediabaseAirplayLogs(airplayLogList);
                npgSongList = CMM.NPG.Song.LoadAllSongInformation(npgSongList);
                npgSongList = CMM.NPG.Song.SetCategoryName(npgSongList, cmmStation.StationID, true);



                try
                {
                    /**************************************************/
                    //Setup file
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = "Airplay_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(0, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Header Row
                    /**************************************************/
                    #region
                    rowIndex = 0;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Date");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Hour Part ");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Day Of Week ");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Category ");


                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID ");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist ");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title ");

                    #endregion

                    /**************************************************/
                    //Write out data
                    /**************************************************/
                    #region
                    for (int counter = 0; counter < airplayLogList.Length; counter++)
                    {
                        CMM.MediabaseAirPlayLogs mediabaseAirPlayLogs = airplayLogList[counter];
                        CMM.NPG.Song npgSong = CMM.NPG.Song.FindByMediabaseSongID(npgSongList, mediabaseAirPlayLogs.MediabaseSongID);

                        if (npgSong.MediabaseSongID > 0)
                        {
                            rowIndex++;
                            columnIndex = -1;


                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediabaseAirPlayLogs.MonitorDateTime, "datetime");

                            int hourPart = Functions.GetHour(mediabaseAirPlayLogs.MonitorDateTime);
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourPart);
                            cmmExcelFile.CellAlignment("center");

                            int dayOfWeek = mediabaseAirPlayLogs.DayOfWeek;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayOfWeek);
                            cmmExcelFile.CellAlignment("center");

                            string songCategory = npgSong.SongCategoryName;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, songCategory.ToString(), "category");
                            cmmExcelFile.CellAlignment("center");

                            int mediabaseSongID = npgSong.MediabaseSongID;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, mediabaseSongID, "mbsid");

                            string artistName = npgSong.SongInformation.ArtistName();
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, artistName, "artist");

                            string songTitle = npgSong.SongInformation.SongTitle;
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, songTitle, "title");
                        }
                    }
                    #endregion


                    /**************************************************/
                    //save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
            public static int Create_HourByCategory(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {
                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_HourByCategory";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);



                try
                {
                    /**************************************************/
                    //Setup file
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary Header
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Header Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "Hour");

                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Category: " + songCategory.SongCategoryName);
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, "Category: " + songCategory.SongCategoryName);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Hrs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Cat");

                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Write out data
                    /**************************************************/
                    #region
                    for (int hour = 0; hour < 24; hour++)
                    {
                        int totalHourSpins = 0;
                        string hourlyText = Functions.HourlyName(hour);
                        int totalUniqueSongsByHour = CMM.ResearchAnalystWidget.CategoryData.UniqueSongsByHour(categoryDataList, hour);
                        /**************************************************/
                        //Initialize Row/Column Indexes
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;

                        /**************************************************/
                        //Write Hour Column
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourlyText);
                        cmmExcelFile.CellAlignment("center");

                        /**************************************************/
                        //Write out Category Sections
                        /**************************************************/
                        for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                        {

                            CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                            string styleName = "ALTERNATE_ROW_ODD";

                            int hourCategorySpinCount = categoryData.Hour[hour];
                            totalHourSpins += hourCategorySpinCount;
                            double spinPecentage = categoryData.PercentOfHour(categoryDataList, hour);
                            double percentageOfCategory = categoryData.PercentOfCategoryByHour(hour);

                            int hourCategorUniqueSongCount = categoryData.UniqueSongsByHour(hour);

                            /**************************************************/
                            //check if we need to change Style Name
                            /**************************************************/
                            if (Functions.GetModValue(categoryCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_EVEN";
                            }

                            //unique songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourCategorUniqueSongCount, "", styleName);

                            //hour spins
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourCategorySpinCount, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, spinPecentage, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                        }


                        /**************************************************/
                        //Write out TOTAL COLUMNS
                        /**************************************************/
                        #region
                        /**************************************************/
                        //Write out UNIQUE SONG TOTAL BY HOUR
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalUniqueSongsByHour, "number", "CMM_HEADER_ALT");

                        /**************************************************/
                        //Write out TOTAL SPINS BY HOUR
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalHourSpins, "number", "CMM_HEADER_ALT");
                        #endregion
                    }
                    #endregion

                    /**************************************************/
                    //TOTAL ROW
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "CMM_HEADER_ALT");
                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        int totalCategorySpins = categoryData.TotalByCategoryByHour();
                        grandTotalSpins += totalCategorySpins;
                        int totalCategoryUniqueSongs = categoryData.NumUniqueSongsByCategory();

                        //total unique songs
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategoryUniqueSongs, "center", "CMM_HEADER_ALT");

                        //total category spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategorySpins, "center", "CMM_HEADER_ALT");

                        //% of hrs
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                        //total % of category
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                    }

                    //grand total unique songs
                    int grandTotalUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.TotalUniqueSongs(categoryDataList);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //grand total uniqu spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");
                    #endregion

                    /**************************************************/
                    //save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
           
            public static int Create_CategoryByHour(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {
                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_CategoryByHour";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalUniqueSongs = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);

                try
                {
                    /**************************************************/
                    //setup excel and create the tab
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary header
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //master header row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "CAT", "category");

                    for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                    {
                        string hourlyText = Functions.HourlyName(hourCounter);

                        columnIndex++;
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, "Hour: " + hourlyText);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Cat");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Hr");
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");
                    #endregion

                    /**************************************************/
                    //Write Out Data
                    /**************************************************/
                    #region
                    rowIndex++;
                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        /**************************************************/
                        //Set Variables
                        /**************************************************/
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;
                        int totalCatagorySpins = 0;

                        /**************************************************/
                        //Initialize Row/Column Indexes
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;
                        
                        /**************************************************/
                        //Write Out Category
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, songCategory.SongCategoryName);
                        cmmExcelFile.CellAlignment("center");

                        /**************************************************/
                        //Write Out Hourly Sections
                        /**************************************************/
                        for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                        {
                            string styleName = "ALTERNATE_ROW_ODD";
                            int hourSpinCount = categoryData.Hour[hourCounter];
                            totalCatagorySpins += hourSpinCount;
                            int categoryHourUniqueSongs  = categoryData.UniqueSongsByHour(hourCounter);
                            double percentOfHour = categoryData.PercentOfHour(categoryDataList, hourCounter);
                            double percentageOfCategory = categoryData.PercentOfCategoryByHour(hourCounter);

                            /**************************************************/
                            //See if we need to change the Style
                            /**************************************************/
                            if (Functions.GetModValue(hourCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_EVEN";
                            }

                            /**************************************************/
                            //Write Out Hourly Data
                            /**************************************************/
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryHourUniqueSongs, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, hourSpinCount, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentOfHour, "percent-one-decimal", styleName);

                        }

                        /**************************************************/
                        //Write out Category Totals
                        /**************************************************/

                        /**************************************************/
                        //unique category songs
                        /**************************************************/
                        int categoryUniqueSongs = categoryData.CategorySongList.Length;
                        grandTotalUniqueSongs += categoryUniqueSongs;
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryUniqueSongs, "number", "CMM_HEADER_ALT");

                        /**************************************************/
                        //total category spins
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCatagorySpins, "number", "CMM_HEADER_ALT");
                    }
                    #endregion

                    /**************************************************/
                    //Write TOTALS
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "CMM_HEADER_ALT");
                    for (int hourCounter = 0; hourCounter < 24; hourCounter++)
                    {
                        int totalSpinsByHour = CMM.ResearchAnalystWidget.CategoryData.TotalByHour(categoryDataList, hourCounter);
                        grandTotalSpins += totalSpinsByHour;

                        //unique songs by hour
                        int categoryByHourUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.UniqueSongsByHour(categoryDataList, hourCounter);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryByHourUniqueSongs, "center", "CMM_HEADER_ALT");

                        //total spins per hour
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpinsByHour, "center", "CMM_HEADER_ALT");

                        //total spins per hour
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                        //total spins per hour
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");
                    }

                    //unique songs
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");

                    #endregion



                    /**************************************************/
                    //save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
            public static int Create_CategoryByDayOfWeek(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {
                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_CategoryByDayOfWeek";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);

                try
                {
                    /**************************************************/
                    //setup excel and create the tab
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary Header
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Master Header Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "CAT", "category");

                    for (int dayOfWeekCounter = 1; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                    {
                        string writeDayOfWeek = CMM.DayOfWeek.GetDayOfWeekName(dayOfWeekCounter);

                        columnIndex++;
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, writeDayOfWeek);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Cat");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf DOW");
                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Write out the data
                    /**************************************************/
                    #region
                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;

                        /**************************************************/
                        //Initialize Row/Column Index
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;

                        /**************************************************/
                        //Write Category Column
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, songCategory.SongCategoryName);
                        cmmExcelFile.CellAlignment("center");

                        /**************************************************/
                        //Write out Day Of Week Sections
                        /**************************************************/
                        for (int dayOfWeekCounter = 1; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                        {
                            int dayOfWeekSpins = categoryData.DayOfWeek[dayOfWeekCounter];
                            string styleName = "ALTERNATE_ROW_EVEN";
                            double percentOfDayOfWeek = categoryData.PercentOfDayOfWeek(categoryDataList, dayOfWeekCounter);
                            double percentageOfCategory = categoryData.PercentOfCategoryByDayOfWeek(dayOfWeekCounter);
                            int dayOfWeekUniqueSongs = categoryData.NumUniqueSongsByDayOfWeek(dayOfWeekCounter);

                            /**************************************************/
                            //check if we need to change style
                            /**************************************************/
                            if (Functions.GetModValue(dayOfWeekCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_ODD";
                            }

                            //unique songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayOfWeekUniqueSongs, "", styleName);

                            //total spins
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayOfWeekSpins, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentOfDayOfWeek, "percent-one-decimal", styleName);
                        }

                        //Unique Songs
                        columnIndex++;
                        int totalCategoryUniqueSongs = categoryData.NumUniqueSongsByCategory();
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategoryUniqueSongs, "number", "CMM_HEADER_ALT");

                        //total Spins
                        columnIndex++;
                        int totalCategorySpins = categoryData.TotalByCategoryByHour();
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategorySpins, "number", "CMM_HEADER_ALT");

                    }
                    #endregion

                    /**************************************************/
                    //TOTAL ROW
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "CMM_HEADER_ALT");
                    for (int dayOfWeekCounter = 1; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                    {
                        int totalByDayOfWeek = CMM.ResearchAnalystWidget.CategoryData.TotalByDayOfWeek(categoryDataList, dayOfWeekCounter);
                        grandTotalSpins += totalByDayOfWeek;

                        int uniqueSongsByDayOfWeek = CMM.ResearchAnalystWidget.CategoryData.NumUniqueSongsByDayOfWeek(categoryDataList, dayOfWeekCounter);

                        //unique songs
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, uniqueSongsByDayOfWeek, "center", "CMM_HEADER_ALT");

                        //spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalByDayOfWeek, "center", "CMM_HEADER_ALT");

                        //% of cat
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                        //% of dow
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                    }

                    //unique songs
                    int totalUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.TotalUniqueSongs(categoryDataList);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");
                    #endregion

                    /**************************************************/
                    //save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
            public static int Create_DayOfWeekByCategory(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {
                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_DayOfWeekByCategory";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);

                try
                {
                    /**************************************************/
                    //Setup Excel
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary Header
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Header Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "Hour");

                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Category: " + songCategory.SongCategoryName);
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, "Category: " + songCategory.SongCategoryName);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unqiue\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf DOW");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf CAT");

                    }

                    //unique songs
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                    rowIndex++;
                    #endregion


                    /**************************************************/
                    //Write out the data
                    /**************************************************/
                    #region
                    for (int dayOfWeekCounter = 1; dayOfWeekCounter < CMM.DayOfWeek.REPORT_STATUS_TOTAL_OPTIONS; dayOfWeekCounter++)
                    {

                        string dayOfWeekName = CMM.DayOfWeek.GetDayOfWeekName(dayOfWeekCounter);
                        int totalDayOfWeekSpins = 0;

                        /**************************************************/
                        //Initialize Row/column Index
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;

                        /**************************************************/
                        //Write out day of week column
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayOfWeekName, "dayofweek");
                        cmmExcelFile.CellAlignment("center");


                        /**************************************************/
                        //Write out category sections
                        /**************************************************/
                        for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                        {
                            CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                            string styleName = "ALTERNATE_ROW_ODD";

                            int dayOfWeekSpins = categoryData.DayOfWeek[dayOfWeekCounter];
                            totalDayOfWeekSpins += dayOfWeekSpins;
                            double percentageOfDayOfWeek = categoryData.PercentOfDayOfWeek(categoryDataList, dayOfWeekCounter);
                            double percentageOfCategory = categoryData.PercentOfCategoryByDayOfWeek(dayOfWeekCounter);
                            int categoryUniqueSongsByDayOfWeek = categoryData.NumUniqueSongsByDayOfWeek(dayOfWeekCounter);

                            /**************************************************/
                            //see if we need to change style name
                            /**************************************************/
                            if (Functions.GetModValue(categoryCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_EVEN";
                            }

                            //unique songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryUniqueSongsByDayOfWeek, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dayOfWeekSpins, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfDayOfWeek, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                        }

                        //total unique songs
                        int numUniqueSongsByDayOfWeek = CMM.ResearchAnalystWidget.CategoryData.NumUniqueSongsByDayOfWeek(categoryDataList, dayOfWeekCounter);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, numUniqueSongsByDayOfWeek, "number", "CMM_HEADER_ALT");

                        //total spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalDayOfWeekSpins, "number", "CMM_HEADER_ALT");
                    }
                    #endregion

                    /**************************************************/
                    //TOTAL Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "CMM_HEADER_ALT");

                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        int totalCategorySpins = categoryData.TotalByCategoryByDayOfWeek();
                        grandTotalSpins += totalCategorySpins;

                        //unique songs
                        int numCategoryUniqueSongs = categoryData.NumUniqueSongsByCategory();

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, numCategoryUniqueSongs, "center", "CMM_HEADER_ALT");

                        //total spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategorySpins, "center", "CMM_HEADER_ALT");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                    }

                    //unqiue songs
                    int totalUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.TotalUniqueSongs(categoryDataList);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");
                    #endregion


                    /**************************************************/
                    //Save File
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
            public static int Create_CategoryByDates(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {

                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_CategoryByDates";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);

                int numDays = Functions.cmm_dateDiff(endDate, startDate, endDate);
                numDays++;

                try
                {
                    /**************************************************/
                    //Setup Excel
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");
                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary Header
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Header Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "CAT", "category");

                    for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                    {
                        string spinsDate = Functions.DateAdd(startDate, "d", dayCounter);

                        string writeDay = CMM.Functions.GetDayOfWeekName(spinsDate) + " " + spinsDate;

                        columnIndex++;
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, writeDay);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Cat");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Day");
                    }


                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");


                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Write out the data
                    /**************************************************/
                    #region
                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;

                        /**************************************************/
                        //Initialize Row/Colum index
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;

                        /**************************************************/
                        //Write out the Category Column
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, songCategory.SongCategoryName);
                        cmmExcelFile.CellAlignment("center");

                        /**************************************************/
                        //Write out the Date Options
                        /**************************************************/
                        for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                        {
                            string spinsDate = Functions.DateAdd(startDate, "d", dayCounter);

                            string styleName = "ALTERNATE_ROW_ODD";
                            int dateSpins = categoryData.DateList[dayCounter].NumSpins;
                            double percentageOfCategory = categoryData.PercentOfCategoryByDate(dayCounter);
                            double percentOfDate = categoryData.PercentOfDate(categoryDataList, dayCounter);
                            int categoryUniqueSongsByDate = categoryData.NumUniqueSongsByDate(spinsDate);

                            /**************************************************/
                            //check if we need to change style
                            /**************************************************/
                            if (Functions.GetModValue(dayCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_EVEN";
                            }

                            //unique songs
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryUniqueSongsByDate, "", styleName);

                            //spins
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dateSpins, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentOfDate, "percent-one-decimal", styleName);
                        }

                        //unique songs
                        columnIndex++;
                        int totalCategoryUniqueSongs = categoryData.NumUniqueSongsByCategory();

                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategoryUniqueSongs, "number", "CMM_HEADER_ALT");

                        //spins
                        columnIndex++;
                        int totalCategorySpins = categoryData.TotalByCategoryByDate();
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategorySpins, "number", "CMM_HEADER_ALT");

                    }
                    #endregion

                    /**************************************************/
                    //TOTAL Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;
                    
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "CMM_HEADER_ALT");
                    
                    for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                    {
                        string spinsDate = Functions.DateAdd(startDate, "d", dayCounter);

                        int totalByDate = CMM.ResearchAnalystWidget.CategoryData.TotalByDate(categoryDataList, dayCounter);
                        grandTotalSpins += totalByDate;

                        int uniqueSongsByDate = CMM.ResearchAnalystWidget.CategoryData.NumUniqueSongsByDate(categoryDataList, spinsDate);
                        
                        //unique songs
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, uniqueSongsByDate, "center", "CMM_HEADER_ALT");

                        //total spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalByDate, "center", "CMM_HEADER_ALT");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");

                    }

                    //unique songs
                    columnIndex++;
                    int totalUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.TotalUniqueSongs(categoryDataList);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");
                    #endregion

                    /**************************************************/
                    //Save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
            public static int Create_DatesByCategory(ResearchAnalystReport report, CMM.CMMExcel cmmExcelFile, int currentWorkSheetNumber, CMM.ResearchAnalystReportWidget reportWidget)
            {

                string localFunction = "ResearchAnalyst.Report.ExcelHelp.Create_DatesByCategory";
                int rowIndex = 0;
                int columnIndex = 0;
                int grandTotalSpins = 0;

                CMM.Station cmmStation = new CMM.Station(reportWidget.CMMStationID);
                string startDate = Functions.cmm_date(reportWidget.StartDate);
                string endDate = Functions.cmm_date(reportWidget.EndDate);

                CMM.ResearchAnalystWidget.CategoryData[] categoryDataList = GetCategoryData(cmmStation.StationID, startDate, endDate);
                CMM.ResearchAnalystWidget researchAnalystWidget = new ResearchAnalystWidget(reportWidget.ResearchAnalystWidgetID);
                int numDays = Functions.cmm_dateDiff(endDate, startDate, endDate);
                numDays++;

                try
                {
                    /**************************************************/
                    //Set Up Excel
                    /**************************************************/
                    #region
                    currentWorkSheetNumber++; //increment to create new sheet
                    string tabName = researchAnalystWidget.ResearchAnalystWidgetTabName + "_" + cmmStation.StationName + "_" + currentWorkSheetNumber;
                    cmmExcelFile.NewWorkSheet(currentWorkSheetNumber, tabName);
                    cmmExcelFile.FreezePane(5, 1);
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD");
                    cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN");
                    cmmExcelFile.CreateStyle("CMM_HEADER_ALT");

                    rowIndex = -1;
                    columnIndex = -1;
                    #endregion

                    /**************************************************/
                    //Summary
                    /**************************************************/
                    #region
                    columnIndex = 1;
                    rowIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Station: " + cmmStation.StationName);

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Date Range: " + startDate + "-" + endDate);

                    //blank
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Header Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = 0;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "Date");

                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        CMM.SongCategory songCategory = categoryData.SongCategory;

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Category: " + songCategory.SongCategoryName);
                        cmmExcelFile.MergeHeaderColumns(rowIndex, columnIndex, 4, "Category: " + songCategory.SongCategoryName);

                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf Date");

                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "%\nOf CAT");

                    }

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "# Unique\nSongs");

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Total");
                    cmmExcelFile.WriteCellDataHeader(rowIndex + 1, columnIndex, "#\nSpins");
                    rowIndex++;
                    #endregion

                    /**************************************************/
                    //Write Data
                    /**************************************************/
                    #region
                    for (int dayCounter = 0; dayCounter < numDays; dayCounter++)
                    {
                        string spinsDate = Functions.DateAdd(startDate, "d", dayCounter);
                        string writeDay = CMM.Functions.GetDayOfWeekName(spinsDate) + " " + spinsDate;
                        int totalDateSpins = 0;

                        /**************************************************/
                        //Initialize Row/Column INdexes
                        /**************************************************/
                        rowIndex++;
                        columnIndex = -1;

                        /**************************************************/
                        //Write out Date Column
                        /**************************************************/
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeDay, "date");
                        cmmExcelFile.CellAlignment("center");

                        for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                        {
                            CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                            string styleName = "ALTERNATE_ROW_ODD";

                            int dateSpins = categoryData.DateList[dayCounter].NumSpins;
                            totalDateSpins += dateSpins;
                            double percentageOfDate = categoryData.PercentOfDate(categoryDataList, dayCounter);
                            double percentageOfCategory = categoryData.PercentOfCategoryByDate(dayCounter);
                            int categoryUniqueSongsByDate = categoryData.NumUniqueSongsByDate(spinsDate);

                            /**************************************************/
                            //Check if we want to change style
                            /**************************************************/
                            if (Functions.GetModValue(categoryCounter, 2) == 0)
                            {
                                styleName = "ALTERNATE_ROW_EVEN";
                            }

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, categoryUniqueSongsByDate, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, dateSpins, "", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfDate, "percent-one-decimal", styleName);

                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageOfCategory, "percent-one-decimal", styleName);

                        }

                        //unique songs
                        int uniqueSongsByDate = CMM.ResearchAnalystWidget.CategoryData.NumUniqueSongsByDate(categoryDataList, spinsDate);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, uniqueSongsByDate, "number", "CMM_HEADER_ALT");

                        //total spins
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalDateSpins, "number", "CMM_HEADER_ALT");
                    }
                    #endregion

                    /**************************************************/
                    //TOTAL Row
                    /**************************************************/
                    #region
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Total Spins", "", "CMM_HEADER_ALT");

                    for (int categoryCounter = 0; categoryCounter < categoryDataList.Length; categoryCounter++)
                    {
                        CMM.ResearchAnalystWidget.CategoryData categoryData = categoryDataList[categoryCounter];
                        int totalCategorySpins = categoryData.TotalByCategoryByDate();
                        grandTotalSpins += totalCategorySpins;
                        int numUniqueCategorySongs = categoryData.NumUniqueSongsByCategory();

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, numUniqueCategorySongs, "center", "CMM_HEADER_ALT");
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalCategorySpins, "center", "CMM_HEADER_ALT");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "center", "CMM_HEADER_ALT");
                    }

                    //unique songs
                    int totalUniqueSongs = CMM.ResearchAnalystWidget.CategoryData.TotalUniqueSongs(categoryDataList);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalUniqueSongs, "number", "CMM_HEADER_ALT");

                    //total spins
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, grandTotalSpins, "number", "CMM_HEADER_ALT");
                    #endregion



                    /**************************************************/
                    //save the file
                    /**************************************************/
                    cmmExcelFile.Save();

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                }

                return currentWorkSheetNumber;
            }
        }

        public static bool ShowHourlyRecord(CMM.ResearchAnalystReport report, int hourlyCounter )
        {
            bool showHourlyRecord = false;

            switch (hourlyCounter)
            {
                case 0: // 12-1259
                    if (report.ShowAirplayHour00)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 1: // 12-1259
                    if (report.ShowAirplayHour01)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 2: // 12-1259
                    if (report.ShowAirplayHour02)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 3: // 12-1259
                    if (report.ShowAirplayHour03)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 4: // 12-1259
                    if (report.ShowAirplayHour04)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 5: // 12-1259
                    if (report.ShowAirplayHour05)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 6: // 12-1259
                    if (report.ShowAirplayHour06)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 7: // 12-1259
                    if (report.ShowAirplayHour07)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 8: // 12-1259
                    if (report.ShowAirplayHour08)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 9: // 12-1259
                    if (report.ShowAirplayHour09)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 10: // 12-1259
                    if (report.ShowAirplayHour10)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 11: // 12-1259
                    if (report.ShowAirplayHour11)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 12: // 12-1259
                    if (report.ShowAirplayHour12)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 13: // 12-1259
                    if (report.ShowAirplayHour13)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 14: // 12-1259
                    if (report.ShowAirplayHour14)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 15: // 12-1259
                    if (report.ShowAirplayHour15)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 16: // 12-1259
                    if (report.ShowAirplayHour16)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 17: // 12-1259
                    if (report.ShowAirplayHour17)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 18: // 12-1259
                    if (report.ShowAirplayHour18)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 19: // 12-1259
                    if (report.ShowAirplayHour19)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 20: // 12-1259
                    if (report.ShowAirplayHour20)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 21: // 12-1259
                    if (report.ShowAirplayHour21)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 22: // 12-1259
                    if (report.ShowAirplayHour22)
                    {
                        showHourlyRecord = true;
                    }
                    break;
                case 23: // 12-1259
                    if (report.ShowAirplayHour23)
                    {
                        showHourlyRecord = true;
                    }
                    break;

            }

            return showHourlyRecord;
        }




        
    }


    /*************************************************************************/
                                        /*************************************************************************/
    public class ResearchAnalystField
    {
        public const int FIELD_MBSID = 1;
        public const int FIELD_ARTIST = 2;
        public const int FIELD_TITLE = 3;
        public const int FIELD_YEAR = 4;
        public const int FIELD_GRC = 5;
        public const int FIELD_GENRE = 6;
        public const int FIELD_TEMPO = 7;
       // public const int FIELD_CATEGORY = 8;
       // public const int FIELD_SAFELIST = 9;
       // public const int FIELD_TAASCORE = 10;
       // public const int FIELD_TAASCORE_DATE = 11;
        public const int FIELD_SONG_FIRST_MONITORED_DATE = 12;
        public const int FIELD_SONG_LAST_MONITORED_DATE = 13;
       // public const int FIELD_TAASCORE_RANK = 14;
        public const int FIELD_RECORD_LABEL = 15;
        public const int FIELD_RECORD_LABEL_GROUP = 16;
        // public const int FIELD_GSELECTOR_CATEGORY = 17;
        // public const int FIELD_GSELECTOR_TEMPO = 18;
        // public const int FIELD_GSELECTOR_MOOD = 19;
        // public const int FIELD_GSELECTOR_ENERGY = 20;
        // public const int FIELD_GSELECTOR_SOUND_CODE= 21;
        //public const int FIELD_GSELECTOR_GENRE = 22;
        // public const int FIELD_TAASCORE_AVERAGE = 23;
        //  public const int FIELD_GSELECTOR_THEME = 24;
          public const int FIELD_PEAK_CHART_WEEK = 25;
          public const int FIELD_PEAK_CHART_POSITION = 26;
        public const int FIELD_GENRE_BROAD = 27;

        /*************************************************************************/
        public const int MasterTableID = 369; //ResearchAnalystField
        /*************************************************************************/

        /*************************************************************************/
        public int ResearchAnalystFieldID = 0;
        public int ShowOrder = 0;
        public bool ShowColumn = false;
        public string FieldHeader = "";
        public bool PrimarySort = false;
        /*************************************************************************/

        /*************************************************************************/
        public ResearchAnalystField() { }
        public ResearchAnalystField(int researchAnalystFieldID)
        {
            string localFunction = "ResearchAnalystField()";
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-field-information");
                data.AddParam("@ResearchAnalystFieldID", researchAnalystFieldID);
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
                
                return;
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
        }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "ResearchAnalystReport.Field.LoadRecord(" + function + ")";

            try
            {
                this.ResearchAnalystFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystFieldID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.ShowColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowColumn", localFunction));
                this.FieldHeader = DatabaseConnect.DataRowField(row, "FieldHeader", localFunction);
                this.PrimarySort = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PrimarySort", localFunction));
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
            CMM.Data.UpdateField(ResearchAnalystField.MasterTableID, fieldName, this.ResearchAnalystFieldID, fieldValue, trackChanges);
        }      
        /*************************************************************************/

        /*************************************************************************/
        public static ResearchAnalystField[] List()
        {
            string localFunction = "ResearchAnalystField.List";
            ResearchAnalystField[] list = new ResearchAnalystField[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ResearchAnalystReport_Process";
                data.AddParam("@Type", "research-analyst-field-list");
                dt = data.GetData(true, localFunction);
                list = new ResearchAnalystField[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResearchAnalystField();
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
        public static ResearchAnalystField Find(ResearchAnalystField[] fieldList, int researchAnalystFieldID)
        {
            ResearchAnalystField findResearchAnalystField = new ResearchAnalystField();

            for (int counter = 0; counter < fieldList.Length; counter++)
            {
                ResearchAnalystField checkField = fieldList[counter];

                if (checkField.ResearchAnalystFieldID == researchAnalystFieldID)
                {
                    return checkField;
                }
            }
            return findResearchAnalystField;
        }
        /*************************************************************************/
    }
    
}
