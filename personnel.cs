using DocumentFormat.OpenXml.Wordprocessing;
using GrapeCity.Documents.DX.Direct3D11;
using System;
using System.Data;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.IO;
using System.Reflection;
using System.Web;
using static CMM.Portal;

namespace CMM
{
    public class Personnel
    {
        #region             

        //dion_delete: DigitalCumeTLHAllAccess
        public const int MasterTableID = 8;
        public int PersonnelID = 0;
        public string Name = "";
        public string Nickname = "";
        public string Email = "";
        public string Notes = "";
        public string Login = "";      
        public bool AllAccess= false;       //Station/Format/All Access  
        public string MobileNumber = "";       
        public string DirectNumber = "";
              
        public string NetworkLogin = "";        
        public bool CMMEmployee = false;         
        public string AddedBy = "";       
        public string DateAdded = null;        
        public string Avatar = "";
        public string Title = "";
        public string DateRemoved = null;
        public string RemovedBy = "";
        public string WaitingMessage = "";
        public string WaitingImage = "";
        public string EmailSignature = "";
        public string iHeartMediaName = ""; //djr 7.23.18 FieldID 4158
        public bool MontageAlertEmail = false;
        public bool MusicMeetingSurveyAdmin = false;
        public string ContractorLoginName = ""; //1.16.19
        public bool ContractorAllowIntranet = false; //12.22.19 fid: 6490
        public string ComputerName = ""; //11.1.119  FID6218
        //dion_delete 05.03.26 public bool SendEmailUsingSendGrid = false; //fioeld id 5946

        public string LastConnectActivity = ""; //9265
        public string PreferredMethodOfContact = "";
        public bool HideFromConnectAnalysisReport = false; // 11.16.23 9506
        public int ConnectHomePageOption = 1; //7.12.26
        public string WebTheme = ""; //12.15.26
        public string Birthday = ""; //1.17.26
        public string WorkAnniversary = "";  //1.17.26
        public string OtherCelebrationDate = "";  //6.19.26
        public string OtherCelebrationMessage = "";  //6.19.26


        //connect permissions/settings
        #region
        public bool AllowPreReleaseDataAccess = false; //8296
        public bool GlobalAccess = false;

        public bool AirplayLogAccess = false;

        //dion_delete 9.6.22 public bool ArtistResearchAccess = false;
        public bool ArtistResearchAllAccess = false;

        public bool CalloutCalendarAccess = false;
        public bool CalloutCalendarAllAccess = false;

        public bool BINMeterDataReportAllAccess = false; //10.1.22 - FID: 8550
        public bool BINMeterDataReportEmail = false;//10.1.22 - FID: 8551

        public bool BMackReportPermissions = false; //5.2924 9624

        public bool CalloutMontageHistoryAccess = false;
        public bool CalloutMontageHistoryAllAccess = false;

        public bool CalloutScreenHistoryAccess = false;
        public bool CalloutScreenHistoryAllAccess = false;

        public bool ConsolidatedReportAccess = false;
        public bool ConsolidatedReportAllAccess = false;

        public bool TranscriptAccess = false; //8.19.26
        public bool TranscriptAllAccess = false; //8.19.26        
        public bool GenreAnalysisToolAllAccess = false;//8.24.26


        public bool ExposureReportAccess = false;
        public bool ExposureReportAllAccess = false;

        public bool EarlyIndicatorProgramAccess = false;
        public bool EarlyIndicatorProgramAllAccess = false;
        public bool EarlyIndicatorProgramAdminAccess = false;
        public bool EarlyIndicatorProgramAllowExcelDownload = false;

        public bool ExposureReportWebAccess = false;
        public bool ExposureReportWebAllAccess = false;

        public bool ExposureReportFormatSummarySendEmail = false;  //fid: 6928

        //dion_delete public bool GOSTAccess = false; //fid 6086 - 10.10.19
        //dion_delete  public bool GOSTAllAccess = false;//fid 6087 - 10.10.19
        //dion_delete    public bool GOSTAdminAccess = false; //fid 6106 - 10.11.19

        public bool GSelectorAccess = false;
        public bool GSelectorAllAccess = false;
        public bool GSelectorDeveloperAccess = false;

        public bool GSelectorTicketSystemAccess = false; //9222 - 7.5.23
        public bool GSelectorTicketSystemAllAccess = false; //9223 - 7.5.23
        public bool GSelectorTicketSystemAdminAccess = false; //9224 - 7.5.23
        public bool GSelectorTicketSystemOptOutOfWeeklyEmails = false; //9322 - 9.15.23
        public bool GSelectorTicketSystemReceiveFullWeeklyReport = false; //9224 - 7.5.23


        public bool HVLMarketingMailerSurveyAccess = false; //fid: 7088
        public bool HVLMarketingMailerSurveyAllAccess = false; //fid: 7089
        public bool HVLMarketingMailerSurveyAdminAccess = false; //fid: 7090

        public bool IACMashupAccess = false;  //Field ID: 3998
        public bool IACReportAllAccess = false;
        public bool IACReportOverride = false; //9626 6.1.24

         
        public bool KicksAndKissesReportAccess = false;  //DJR - 7.19.21
        public bool KicksAndKissesReportAllAccess = false; //DJR - 7.19.21


        public bool RatingsLabAccess = false;//12.8.26
        public bool NielsenMarketPermissionsReport = false; //4.20.24

        //dion_delete_  public bool QHChartBuildersAccess = false;  //DJR -2.1.24
        //dion_delete_   public bool QHChartBuildersAllAccess = false; //DJR - 2.1.24
        //dion_delete_   public bool QHChartBuildersEmail = false; //4.20.24

        public bool RatingsBuilderReportAccess = false;  //DJR - 7.21.21
       //dion_delete public bool RatingsBuilderReportAllAccess = false; //DJR - 7.21.21

      public bool RatingsDashboardSummaryReportAccess = false;//9697 - 11.21.24

        public bool LabelHistoryAccess = false;
        public bool HookApprovalAccess = false; //10.25.18
        public bool HookApprovalEmail = false; //10.25.18

        public string MediaMonitorAPIToken = ""; //fld7844
        public bool MediaMonitorAPIAccess = false;

        public bool MusicLabPreTestingAccess = false; //9.26.22 - fld8548
        public bool MusicLabPreTestingAllAccess = false;//9.26.22 - fld8549

        //dion_delete   public bool DemoDayPartReportAccess = false;
        //dion_delete   public bool DemoDayPartReportAllAccess = false;
        //dion_delete  public bool DemoDayPartReportEmail = false; //5.24.22 - 8252
        //dion_delete public bool DemoDayPartReportEmailSingle = false; //9.9.22 - 8545

        public bool NielsendDataAccess = false;
        public bool NielsenDataAllAccess = false;
        public bool NielsenReportSendUpdateEmail = true;

        public bool ConsolidatedPushReportAccess = false;  //*dion - needs to change to ConsolidatedPushReportAllAccess (add the All)
        public bool ConsolidatedPushReportStationBreakout = false;

        public bool PushNotificationsReportAllAccess = false; //FID7332 - 3.9.21

        //dion_delete    public bool QHChartBuilderAccess = false;
        //dion_delete  public bool QHChartBuilderAllAccess = false;
        //dion_delete public bool QHChartBuilderEmail = false;//4.20.24

        public bool ResearchMashupAccess = false;
        public bool ResearchPlannerAccess = false; //fid 5947 7.30.19

        public bool ResearchFrequencyAccess = false;
        public bool ResearchFrequencyAllAccess = false;
        public bool ResearchFrequencyEmail = false; //6.21.23

        public bool TableauFeedbackRequestAccess = false; //6.16.26 - 10757


        public bool TLRStreamingToolAccess = false; //9.12.25- 10191
        public bool TLRStreamingToolAdminAccess = false; //11.15.25
        public bool ToFromReportAccess = false; //10.8.25 - 10229
        public bool ToFromReportAllAccess = false; //11.17.25 - 10373

        public bool ScopeAccess = false;

        public bool SideBySideLogAllAccess = false;

        public bool SocialMediaHandleAllAccess = false; //Field ID 5394
        public bool SocialMediaSummaryReportAccess = false; //fid 7985 - 3.2.22

        public bool SocialDashboardAccess = false; //Field ID 8304 - 6.15.22
        public bool SocialDashboardAllAccess = false; //fid 8305 - 6.15.22

        public bool StationMonitorReportAllAccess = false; //fid 8567 - 10.12.22
        public bool StationMonitorProgrammingTypeEmail = false;//fid 9170 - 6.24.23

        public bool MarcReports = false; //fid: 9245 - 7.8.23

        public bool MediaMonitorMeterReportAccess = false; //fld 8414
        public bool MediaMonitorMeterReportAllAccess = false; //fld 8415
        public bool MediaMonitorMeterReportSendEmail = false; //fld 8416
        public bool MediaMonitorMeterSummaryReportSendEmail = false; //fld 8448
        public bool MediaMonitorMeterReportFormatAccess = false; //fld 8661 - 12.13.22
        public bool MediaMonitorMeterReportFormatSendEmail = false; //fld 8971 - 3.14.23

        public bool TonyTravattoReportAccess = false; //fld 8417
        public bool TonyTravattoReportAllAccess = false; //fld 8418
        public bool TonyTravattoReportSendEmail = false; //fld 8419

        public bool TritonWeeklyDigitalReportEmail = false; //fld 9592  3.2.24
        public bool TritonWeeklyDigitalReportAllAccessEmail = false; //9595 3.12.24

        public bool SongAveragingAccess = false;
        public bool SongAveragingAllAccess = false;

        public bool SongHistoryAccess = false;

        public bool SongRotationTrackerAccess = false;
        public bool SongRotationTrackerAllAccess = false;

        public bool TalentRenewalSubmissionAccess = false; //fid 8027 - 3.12.22

        //dion_delete      public bool MarketHighlightReportAccess = false; //fid9263 8.3.23
        //dion_delete      public bool MarketHighlightReportAllAccess = false; //fid9264 8.3.23
        //dion_delete public bool  MarketHighlightReportEmail = false; //4.20.24

        public bool VoiceTrackReportAccess = false; //9349 10.8.23
        public bool VoiceTrackReportAllAccess = false; //9350 10.8.23

        public bool IHeartTrendReportAdminAccess = false; //9368 - 10.13.23
        public bool IHeartTrendReportAccess = false; //9412 - 10.18.23
        public bool IHeartTrendReportAllAccess = false; //9368 - 10.13.23

        //dion_delete public bool IHeartTrendReportEmailWhenAvailable = false; //9368 - 10.13.23
        //dion_delete 05.3.26 public bool IHeartTrendReportEmailByGroup = false; //9368 - 10.13.23
        //dion_Delete 05.03.26 public bool IHeartTrendReportEmailWeekly = false; //9368 - 10.13.23
        //dion_delete 9.22.24 public bool iHeartTrendReportZipFile = false;  //9567 - 2.13.24
        public bool IHeartTrendReportFullBookOnly = false; //10.26.24
        public bool IHeartTrendReportSingleFile = false;//10.26.24

        public int IHeartTrendPDFRequestTypeID = 0; //10.20.25
        public bool iHeartTrendSendDiaryReportEmails = false; //4.11.26 - Field:  10575
        public bool IHeartFormatRollupReportAllAccess = false; //9536 - 01.10.24
        public bool IHeartFormatRollupReport = false; //9535 - 01.10.24
        public bool iHeartFormatRollupSendEmail = false; //10576 - 4.11.26

        //dion_delete public bool IHeartFormatCenterReportAllAccess = false; //9548 - 1.22.24
        public bool iHeartAIBetaReportAllAccess = false; //9549 - 1.22.24
        public bool MediabaseSongSpinAccess = false; //connect: mediabase song/spin information application

        public bool SpinsScoresAccess = false;
        public bool SpinsScoresAllAccess = false;
        public bool SpinsScoresSendEmails = false;

        public bool SpinsToExcelAccess = false;

        public bool SongsToBeAddedSurveyRequestAccess = false;

        public bool MarketingPromotionsSurveyRequestAccess = false; //fid 6951

        public bool StationReviewAllAccess = false;
        public bool StationReviewAccess = false;

        public bool NielsenMarketSummaryReportsEmail = false; //9638 6.16.24

        public bool PresetStationReportAccess = false; //1.29.25
        public bool LocalDigitalGoalReportAccess = false; //1.29.25
        public bool MixerPowerSheetAccess = false; //3.10.25
        public bool ProjectTrackerAccess = false; //3.10.25
        public bool ProjectTrackerAllAccess = false; //3.10.25

        //dion_Delete    public bool ZipCodePerformanceReportAccess = false; //fid7245
        //dion_Delete    public bool ZipCodePerformanceReportAllAccess = false; //fid7246

        //dion_delete   public bool TallyDataPullAccess = false; //fld: 7450
        //dion_delete      public bool TallyDataPullAllAccess = false; //fld: 7451
        //dion_delete     public bool TallyAdminAccess = false;
        //dion_delete public bool TallyProgramBuilderAccess = false; //fld: 7666

        //dion_delete public bool iHeartTrendsCustomReportsAccess = false; //fld: 10612 4.25.26
        public bool iHeartTrendsCustomReportsAllAccess = false; //fld: 10614 4.25.26
        public bool iHeartTrendsCustomReportsManageReportAccess = false; //fld: 10613 4.25.26

        public bool CategoryArchitectureExposureReportAccess = false; //fld: 7558 9.14.21
        public bool CategoryArchitectureExposureReportAllAccess = false; //fld: 7559 9.14.21
        public bool CategoryArchitectureExposureReportSendWeeklyEmail = false; //fld 7973 2.22.22

        public bool MyStationAllAccess = false; //fld 7718 - 11.2.21
        public bool MyStationAccess = false;    //fld 7717-  11.2.21


        public bool TritonDigitalListeningAllAccess = false; //8077 3.24.22
        public bool TritonDigitalListeningAccess = false; //8078 - 3.24.22
        public bool TritonDigitalListeningMonthlyReport = false; //8079 - 3.24.22
        public bool TritonDigitalListeningYOYAllAccess = false; //8191 - 3.31.22
        public bool TritonDigitalListeningMonthlyTalentAllAccess = false;//9086 6.1.23


        public bool NielsenSummaryReportAccess = false; //8682 - 1.4.23
        public bool NielsenSummaryReportAllAccess = false; //8683 - 1.4.23

        public bool SuperBowlSquareAdminAccess = false; //8802

        public bool Worksheet3MinuteAccess = false; //9711 - 12.20.24
        public bool LinerCMSAccess = false; //9712 - 12.20.24

        //dion_delete public bool PanelTurnoverAllAccess = false; //9864 - 4.28.25
        //dion_delete  public bool PanelTurnoverAccess = false; //9863 - 4.28.25

        public bool AQHGrowthReportAccess = false; //9891 - 4.30.25
        public bool AQHGrowthReportAllAccess = false; //9892 - 4.30.25

        //coming
        public bool ViewTestDataAllAccess = false; //Field ID: 3999   

        //project submission - added djr 11.25.19
        public bool ProjectSubmissionAllAccess = false;
        public bool ProjectSubmissionCreativeTestingAccess = false;
        public bool ProjectSubmissionTalentGPSAccess = false;
        public bool ProjectSubmissionLocalPerceptualAccess = false;
        public bool ProjectSubmissionOMTAccess = false;
        //dion delete public bool ProjectSubmissionAVAccess = false;

        //action plan settings
        public bool ActionPlanAllAccess = false;
        public bool ActionPlanAccess = false;
        public bool ActionPlanAdminAccess = false; //4.29.25

        public bool ActionPlanEVPPGetReminderEmails = false;
        public int ActionPlanFrequencyType = 0;
        public string ActionPlanFrequencyTypeNextRunDate = "";
        public string ActionPlanFrequencyTypeDayOfWeek = "";
        public int ActionPlanFrequencyTypeSub = 0; //1=Specific Days, 2=Specific Weeks
        public string ActionPlanFrequencyTypeDayOfMonth = "";
        public string ActionPlanFrequencyTypeWeek = "";
        public string ActionPlanFrequencyTypeDayOfWeekMonth = "";
        public int ActionPlanFrequencyTypeEverWeekNum = 0;
        public bool AllowActionPlanCustomize = false;
        public string ActionPlanDeliveryLastSent = "";
        public bool ActionPlanDeliverySendNow = false;
        #endregion

        //Custom StyleSheet
         public string StyleSheetFont = "";
         public string StyleSheetPanelBackgroundColor = "";
         public string StyleSheetPanelFontColor = "";
        public string StyleSheetHeaderBackgroundColor = "";
        public string StyleSheetHeaderFontColor = "";

        public int StyleSheetPanelOptionType = 0;
        
        //search defaults
        public bool SearchStationDefault = false;
        public bool SearchSalesOrderDefault = false;
        public bool SearchProjectDefault = false;
        public bool SearchPersonnelDefault = false;
        public bool SearchClientDefault = false;
        public bool SearchMarketDefault = false;
        public bool SearchSurveyPanelDefault = false;
        public bool SearchUserIDDefault = false;
        public bool SearchUserSurveyDefault = false;
        public bool SearchKnowledgeBaseDefault = false;

        //focus group and moderator settings
        public string FGPEmailName = "";
        public string FGPEmailFrom = "";
        public bool FocusGroupModerator = false;
        public bool FocusGroupProjectManager = false;
        public bool ModeratorSettingShowUserTags = false;
        public bool ModeratorSettingShowRoomColors = false;
        public bool ModeratorSettingShowUserRoomNames = false;
        public bool ModeratorSettingShowDateTime = false;
        public bool ModeratorFreezeLeftColumn = false;
        public bool ModeratorShowRecentPostsFirst = false;

        //This is for connect to so it doesn't have to check it everytime
        public CMM.Personnel.PersonnelJobs[] PersonnelJobList = null;


        //for Erik Tomlin Tracking
        public bool ConnectPermissionsTracking = false;

        //dion_delete public bool YourRatingsReportsSendScheduleEmail = false; //5.3.26 - 10616
        public bool YourRatingsReportsSendScheduleEmailOptOut = false; //5.22.26 - 10658
        public bool EventMeasurementCalendarAccess = false; //5.27.26
        public bool EventMeasurementCalendarDefaultEmailList = false; //5.26.26

        //for ratings report  emails - 6.8.25
        //dion_delete     public int YourRatingsReportEmailType = 0;
        //dion_delete    public bool AlertNewReportCumeDensity = false;
        //dion_delete   public bool AlertNewReportDemoDaypart = false;
        //dion_delete   public bool AlertNewReportMarketHighlight = false;
        //dion_delete   public bool AlertNewReportMonthlyCAR = false;
        //dion_delete    public bool AlertNewReportPPMOccasions = false;
        //dion_delete   public bool AlertNewReportPanelTurnover = false;
        //dion_delete   public bool AlertNewReportQHChartBuilder = false;
        //dion_delete    public bool AlertNewReportRatingsDashboard = false;
        //dion_delete        public bool AlertNewReportEarlyWarning = false;
        //dion_deletepublic bool AlertNewReportAQHGrowth = false;
        //dion_deletepublic bool AlertNewReportCPRInsight = false;
        //dion_deletepublic bool AlertNewReportKicksAndKisses = false;
        //dion_deletepublic bool AlertNewReportRatingsBuilder = false;
        //dion_deletepublic bool AlertNewReportTrends = false;
        //dion_deletepublic bool AlertNewReport3MWorksheet = false;
        //dion_deletepublic bool AlertNewReportAtAGlance = false;
        //dion_delete public bool QHChartBuilderAccess = false; //DJr 7.19.21 - FID: 7408
        //dion_delete  public bool QHChartBuilderAllAccess = false; //DJr 7.19.21 - FID: 7409
        //dion_delete   public bool QHChartBuilderEmail = false;//9.6.22 - 8542
        //dion_delete  public bool QHChartBuilderEmailSingle = false; //10.6.22 8556
        //dion_delete 05.03.26 public bool KicksAndKissesReportSendEmail = false; //DJR - 3.2.24 - 9590
        //dion_delete  public bool KicksAndKissesReportSendZipEmail = false; //DJR - 3.2.24 - 9591
        //dion_delete public bool KicksAndKissesReportSendSummaryEmail = false; //3.2.24 9593

        //dion_deletepublic bool AtAGlanceReportAccess = false; //5.14.25
        //dion_deletepublic bool AtAGlanceReportAllAccess = false; //5.14.25

        //dion_deletepublic bool EarlyWarningReportAccess = false; //5.14.25
        //dion_deletepublic bool EarlyWarningReportAllAccess = false; //5.14.25


        //dion_deletepublic bool MonthlyCARReportAccess = false; //5.14.25
        //dion_deletepublic bool MonthlyCARReportAllAccess = false; //5.14.25





        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;

        //filtering
        public bool ValidRecord = false;

        #endregion

        //****************************************************************************************************************
        public Personnel()
        {

        }
        public Personnel(int personnelID, bool showRecord = false)
		{
            Load(personnelID, showRecord);
		}
        public Personnel(string email, bool showRecord = false)
        {
            Load(email, showRecord);
        }
        //****************************************************************************************************************

        #region      
        private void Load(int personnelID, bool showRecord)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            if (personnelID > 0)
            {
                try
                {
                    
                    data.StoredProcedure = "Personnel_Process";
                    data.AddParam("@Type", "personnel-information");
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@ShowRecord", CMM.Functions.CBoolToNumber(showRecord));
                    dt = data.GetData(true, "Personnel.LoadData");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Personnel.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("PersonnelID", personnelID.ToString());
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
            
        }
        private void Load(string email,bool showRecord)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            if (!string.IsNullOrEmpty(email))
            {
                try
                {

                    data.StoredProcedure = "Personnel_Process";
                    data.AddParam("@Type", "personnel-information-by-email");
                    data.AddParam("@Email", email);
                    data.AddParam("@ShowRecord", CMM.Functions.CBoolToNumber(showRecord));
                    dt = data.GetData(true, "Personnel.LoadData");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Personnel.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Email", email.ToString());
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

        }
        public void LoadRecord(DataRow row, string additionalFields = "")
        {
            string localFunction = "Personnel.LoadRecord()";
            try
            {
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.Name = DatabaseConnect.DataRowField(row, "Name", localFunction);
                this.Nickname = DatabaseConnect.DataRowField(row, "Nickname", localFunction);
                this.Email = DatabaseConnect.DataRowField(row, "Email", localFunction);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", localFunction);
                this.Login = DatabaseConnect.DataRowField(row, "Login", localFunction);

                this.AllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllAccess", localFunction));

                this.MobileNumber = DatabaseConnect.DataRowField(row, "MobileNumber", localFunction);
                this.DirectNumber = DatabaseConnect.DataRowField(row, "DirectNumber", localFunction);
                this.LabelHistoryAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LabelHistoryAccess", localFunction));
                this.NetworkLogin = DatabaseConnect.DataRowField(row, "NetworkLogin", localFunction);
                this.CMMEmployee = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CMMEmployee", localFunction));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded", localFunction));
                this.Avatar = DatabaseConnect.DataRowField(row, "Avatar", localFunction);
                this.LastConnectActivity = DatabaseConnect.DataRowField(row, "LastConnectActivity", localFunction);

                this.HideFromConnectAnalysisReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromConnectAnalysisReport", localFunction));

                this.Birthday = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Birthday", localFunction));
                this.WorkAnniversary = Functions.cmm_date(DatabaseConnect.DataRowField(row, "WorkAnniversary", localFunction));
                this.OtherCelebrationDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "OtherCelebrationDate", localFunction));
                this.OtherCelebrationMessage = DatabaseConnect.DataRowField(row, "OtherCelebrationMessage", localFunction);

                this.SongHistoryAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongHistoryAccess", localFunction));
                this.SongRotationTrackerAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongRotationTrackerAccess", localFunction));
                this.SongRotationTrackerAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongRotationTrackerAllAccess", localFunction));

                this.TalentRenewalSubmissionAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TalentRenewalSubmissionAccess", localFunction));


                this.NielsenMarketPermissionsReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenMarketPermissionsReport", localFunction));

                //dion_delete  this.MarketHighlightReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketHighlightReportAccess", localFunction));
                //dion_delete  this.MarketHighlightReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketHighlightReportAllAccess", localFunction));
                //dion_delete  this.MarketHighlightReportEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketHighlightReportEmail", localFunction));

                this.VoiceTrackReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "VoiceTrackReportAccess", localFunction));
                this.VoiceTrackReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "VoiceTrackReportAllAccess", localFunction));
                //dion_delete_ this.IHeartTrendReportAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportAdminAccess", localFunction));
                this.iHeartFormatRollupSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartFormatRollupSendEmail", localFunction));
                this.iHeartTrendSendDiaryReportEmails = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendSendDiaryReportEmails", localFunction));

                this.IHeartTrendReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportAllAccess", localFunction));
                this.IHeartTrendReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportAccess", localFunction));
                this.IHeartTrendReportAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportAdminAccess", localFunction));
                //dion_delete this.IHeartTrendReportEmailWeekly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportEmailWeekly", localFunction));
                //090818  this.DateRemoved = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateRemoved", localFunction));
                this.IHeartTrendReportFullBookOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportFullBookOnly", localFunction));
                this.IHeartTrendReportSingleFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendReportSingleFile", localFunction));
                this.IHeartTrendPDFRequestTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendPDFRequestTypeID", localFunction));



                this.IHeartFormatRollupReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartFormatRollupReport", localFunction));
                this.IHeartFormatRollupReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartFormatRollupReportAllAccess", localFunction));
                //dion_Delete this.IHeartFormatCenterReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartFormatCenterReportAllAccess", localFunction));
                this.iHeartAIBetaReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartAIBetaReportAllAccess", localFunction));


                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);

                this.SearchStationDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchStationDefault", localFunction));
                this.SearchSalesOrderDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchSalesOrderDefault", localFunction));
                this.SearchProjectDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchProjectDefault", localFunction));
                this.SearchPersonnelDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchPersonnelDefault", localFunction));
                this.SearchClientDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchClientDefault", localFunction));
                this.SearchMarketDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchMarketDefault", localFunction));
                this.SearchSurveyPanelDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchSurveyPanelDefault", localFunction));
                this.SearchUserIDDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchUserIDDefault", localFunction));
                this.SearchUserSurveyDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchUserSurveyDefault", localFunction));
                this.SearchKnowledgeBaseDefault = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchKnowledgeBaseDefault", localFunction));
                this.Title = DatabaseConnect.DataRowField(row, "Title", localFunction);
                this.ScopeAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScopeAccess", localFunction));

                this.WaitingImage = DatabaseConnect.DataRowField(row, "WaitingImage", localFunction);
                this.SpinsScoresSendEmails = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinsScoresSendEmails", localFunction));
                this.GlobalAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GlobalAccess", localFunction));
                this.AllowPreReleaseDataAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowPreReleaseDataAccess", localFunction));
                this.AllowActionPlanCustomize = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowActionPlanCustomize", localFunction));
                this.ActionPlanDeliveryLastSent = DatabaseConnect.DataRowField(row, "ActionPlanDeliveryLastSent", localFunction);
                this.ActionPlanDeliverySendNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanDeliverySendNow", localFunction));
                this.StyleSheetFont = DatabaseConnect.DataRowField(row, "StyleSheetFont", localFunction);
                this.StyleSheetPanelBackgroundColor = DatabaseConnect.DataRowField(row, "StyleSheetPanelBackgroundColor", localFunction);
                this.StyleSheetPanelFontColor = DatabaseConnect.DataRowField(row, "StyleSheetPanelFontColor", localFunction);
                this.StyleSheetHeaderBackgroundColor = DatabaseConnect.DataRowField(row, "StyleSheetHeaderBackgroundColor", localFunction);
                this.StyleSheetHeaderFontColor = DatabaseConnect.DataRowField(row, "StyleSheetHeaderFontColor", localFunction);
                this.StyleSheetPanelOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StyleSheetPanelOptionType"));
                this.ConsolidatedPushReportStationBreakout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedPushReportStationBreakout"));
                this.EmailSignature = DatabaseConnect.DataRowField(row, "EmailSignature");
                this.FGPEmailName = DatabaseConnect.DataRowField(row, "FGPEmailName");
                this.FGPEmailFrom = DatabaseConnect.DataRowField(row, "FGPEmailFrom");
                this.FocusGroupProjectManager = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupProjectManager"));
                this.FocusGroupModerator = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupModerator"));
                this.iHeartMediaName = DatabaseConnect.DataRowField(row, "iHeartMediaName");


                //connect permissions/settings
                #region
                this.ActionPlanAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanAllAccess"));
                this.ActionPlanAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanAccess"));
                this.ActionPlanAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanAdminAccess"));
                this.AirplayLogAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AirplayLogAccess"));

                this.ArtistResearchAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ArtistResearchAllAccess"));

                this.BINMeterDataReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BINMeterDataReportAllAccess"));
                this.BINMeterDataReportEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BINMeterDataReportEmail"));

                this.BMackReportPermissions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BMackReportPermissions"));

                this.CalloutCalendarAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutCalendarAccess"));
                this.CalloutCalendarAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutCalendarAllAccess"));

                this.CalloutMontageHistoryAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutMontageHistoryAccess"));
                this.CalloutMontageHistoryAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutMontageHistoryAllAccess"));
                this.CalloutScreenHistoryAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutScreenHistoryAccess"));
                this.CalloutScreenHistoryAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CalloutScreenHistoryAllAccess"));
                this.ConsolidatedReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedReportAccess"));
                this.ConsolidatedReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedReportAllAccess"));

                this.TranscriptAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TranscriptAccess"));
                this.TranscriptAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TranscriptAllAccess"));
                this.GenreAnalysisToolAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GenreAnalysisToolAllAccess"));

                //dion_delete         this.QHChartBuilderAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderAccess"));
                //dion_delete  this.QHChartBuilderAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderAllAccess"));
                //dion_delete   this.QHChartBuilderEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderEmail"));
                //dion_delete   this.QHChartBuilderEmailSingle = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderEmailSingle"));

                //dion_delete  this.DemoDayPartReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoDayPartReportAccess"));
                //dion_delete     this.DemoDayPartReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoDayPartReportAllAccess"));
                //dion_delete    this.DemoDayPartReportEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoDayPartReportEmail"));
                //dion_delete    this.DemoDayPartReportEmailSingle = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoDayPartReportEmailSingle"));


                this.EarlyIndicatorProgramAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EarlyIndicatorProgramAccess"));
                this.EarlyIndicatorProgramAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EarlyIndicatorProgramAllAccess"));
                this.EarlyIndicatorProgramAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EarlyIndicatorProgramAdminAccess"));
                this.EarlyIndicatorProgramAllowExcelDownload = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EarlyIndicatorProgramAllowExcelDownload"));

                this.ExposureReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureReportAccess"));
                this.ExposureReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureReportAllAccess"));

                this.ExposureReportWebAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureReportWebAccess"));
                this.ExposureReportWebAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureReportWebAllAccess"));
                this.ExposureReportFormatSummarySendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExposureReportFormatSummarySendEmail"));

                this.GSelectorAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorAccess"));
                this.GSelectorAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorAllAccess"));
                this.GSelectorDeveloperAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorDeveloperAccess"));

                this.GSelectorTicketSystemAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTicketSystemAccess"));
                this.GSelectorTicketSystemAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTicketSystemAllAccess"));
                this.GSelectorTicketSystemAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTicketSystemAdminAccess"));
                this.GSelectorTicketSystemOptOutOfWeeklyEmails = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTicketSystemOptOutOfWeeklyEmails"));
                this.GSelectorTicketSystemReceiveFullWeeklyReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GSelectorTicketSystemReceiveFullWeeklyReport"));


                this.HVLMarketingMailerSurveyAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HVLMarketingMailerSurveyAccess"));
                this.HVLMarketingMailerSurveyAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HVLMarketingMailerSurveyAdminAccess"));
                this.HVLMarketingMailerSurveyAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HVLMarketingMailerSurveyAllAccess"));

                this.KicksAndKissesReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KicksAndKissesReportAccess"));
                this.KicksAndKissesReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KicksAndKissesReportAllAccess"));

                this.RatingsLabAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RatingsLabAccess"));
                //dion_delete this.KicksAndKissesReportSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KicksAndKissesReportSendEmail"));
                //dion_delete  this.KicksAndKissesReportSendZipEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KicksAndKissesReportSendZipEmail"));
                //dion_delete   this.KicksAndKissesReportSendSummaryEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "KicksAndKissesReportSendSummaryEmail"));

                //dion_delete_  this.QHChartBuildersAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuildersAccess"));
                //dion_delete_    this.QHChartBuildersAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuildersAllAccess"));
                //dion_delete_    this.QHChartBuildersEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuildersEmail"));


                this.TritonWeeklyDigitalReportEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonWeeklyDigitalReportEmail"));
                this.TritonWeeklyDigitalReportAllAccessEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonWeeklyDigitalReportAllAccessEmail"));


                this.RatingsBuilderReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RatingsBuilderReportAccess"));
                //dion_delete  this.RatingsBuilderReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RatingsBuilderReportAllAccess"));

                this.RatingsDashboardSummaryReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RatingsDashboardSummaryReportAccess"));

                this.ResearchMashupAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchMashupAccess"));

                this.ConsolidatedPushReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedPushReportAccess"));

                this.IACReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IACReportAllAccess"));
                this.IACReportOverride = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IACReportOverride"));

                this.NielsendDataAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsendDataAccess"));
                this.NielsenDataAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenDataAllAccess"));

                this.SideBySideLogAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SideBySideLogAllAccess"));

                this.SongAveragingAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongAveragingAccess"));
                this.SongAveragingAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongAveragingAllAccess"));

                this.SpinsScoresAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinsScoresAccess"));
                this.SpinsScoresAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinsScoresAllAccess"));

                //dion_delete   this.QHChartBuilderAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderAccess"));
                //dion_delete   this.QHChartBuilderAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderAllAccess"));
                //dion_delete   this.QHChartBuilderEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QHChartBuilderEmail"));

                this.HookApprovalAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HookApprovalAccess"));
                this.HookApprovalEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HookApprovalEmail"));

                this.PushNotificationsReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PushNotificationsReportAllAccess"));
                this.SpinsToExcelAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinsToExcelAccess"));
                this.SongsToBeAddedSurveyRequestAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SongsToBeAddedSurveyRequestAccess"));
                this.MarketingPromotionsSurveyRequestAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketingPromotionsSurveyRequestAccess"));
                this.MediabaseSongSpinAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediabaseSongSpinAccess"));

                this.SocialMediaHandleAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialMediaHandleAllAccess"));
                this.SocialMediaSummaryReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialMediaSummaryReportAccess"));


                this.SocialDashboardAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialDashboardAccess"));
                this.SocialDashboardAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialDashboardAllAccess"));

                this.StationMonitorReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationMonitorReportAllAccess"));
                this.StationMonitorProgrammingTypeEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationMonitorProgrammingTypeEmail"));

                this.MarcReports = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarcReports"));


                this.MediaMonitorMeterReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterReportAccess"));
                this.MediaMonitorMeterReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterReportAllAccess"));
                this.MediaMonitorMeterSummaryReportSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterSummaryReportSendEmail"));
                this.MediaMonitorMeterReportSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterReportSendEmail"));
                this.MediaMonitorMeterReportFormatAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterReportFormatAccess"));
                this.MediaMonitorMeterReportFormatSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorMeterReportFormatSendEmail"));

                this.MusicLabPreTestingAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabPreTestingAccess"));
                this.MusicLabPreTestingAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabPreTestingAllAccess"));


                this.TonyTravattoReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TonyTravattoReportAccess"));
                this.TonyTravattoReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TonyTravattoReportAllAccess"));
                this.TonyTravattoReportSendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TonyTravattoReportSendEmail"));




                this.ActionPlanEVPPGetReminderEmails = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanEVPPGetReminderEmails"));

                this.ResearchPlannerAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchPlannerAccess"));

                this.ResearchFrequencyAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchFrequencyAccess"));
                this.ResearchFrequencyAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchFrequencyAllAccess"));
                this.ResearchFrequencyEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchFrequencyEmail"));

                this.StationReviewAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationReviewAccess"));
                this.StationReviewAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationReviewAllAccess"));

                //dion_delete  this.iHeartTrendsCustomReportsAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendsCustomReportsAccess"));
                this.iHeartTrendsCustomReportsAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendsCustomReportsAllAccess"));
                this.iHeartTrendsCustomReportsManageReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "iHeartTrendsCustomReportsManageReportAccess"));

                this.NielsenMarketSummaryReportsEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenMarketSummaryReportsEmail"));

                this.TableauFeedbackRequestAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TableauFeedbackRequestAccess"));

                this.TLRStreamingToolAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TLRStreamingToolAccess"));
                this.TLRStreamingToolAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TLRStreamingToolAdminAccess"));
                this.ToFromReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ToFromReportAccess"));
                this.ToFromReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ToFromReportAllAccess"));

                this.PresetStationReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PresetStationReportAccess"));
                this.LocalDigitalGoalReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LocalDigitalGoalReportAccess"));
                this.MixerPowerSheetAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MixerPowerSheetAccess"));
                this.ProjectTrackerAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectTrackerAccess"));
                this.ProjectTrackerAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectTrackerAllAccess"));

                this.CategoryArchitectureExposureReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CategoryArchitectureExposureReportAccess"));
                this.CategoryArchitectureExposureReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CategoryArchitectureExposureReportAllAccess"));
                this.CategoryArchitectureExposureReportSendWeeklyEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CategoryArchitectureExposureReportSendWeeklyEmail"));

                this.MyStationAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MyStationAccess"));
                this.MyStationAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MyStationAllAccess"));

                this.TritonDigitalListeningAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonDigitalListeningAccess"));
                this.TritonDigitalListeningAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonDigitalListeningAllAccess"));
                this.TritonDigitalListeningMonthlyReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonDigitalListeningMonthlyReport"));
                this.TritonDigitalListeningYOYAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonDigitalListeningYOYAllAccess"));
                this.TritonDigitalListeningMonthlyTalentAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TritonDigitalListeningMonthlyTalentAllAccess"));


                this.NielsenSummaryReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenSummaryReportAccess"));
                this.NielsenSummaryReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenSummaryReportAllAccess"));

                this.SuperBowlSquareAdminAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SuperBowlSquareAdminAccess"));
                this.Worksheet3MinuteAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Worksheet3MinuteAccess"));
                this.LinerCMSAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LinerCMSAccess"));

                //dion_delete  this.PanelTurnoverAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PanelTurnoverAccess"));
                //dion_delete this.PanelTurnoverAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PanelTurnoverAllAccess"));

                this.AQHGrowthReportAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AQHGrowthReportAccess"));
                this.AQHGrowthReportAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AQHGrowthReportAllAccess"));


                //Project Submissions
                this.ProjectSubmissionAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectSubmissionAllAccess"));
                this.ProjectSubmissionCreativeTestingAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectSubmissionCreativeTestingAccess"));
                this.ProjectSubmissionTalentGPSAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectSubmissionTalentGPSAccess"));
                this.ProjectSubmissionLocalPerceptualAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectSubmissionLocalPerceptualAccess"));
                this.ProjectSubmissionOMTAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectSubmissionOMTAccess"));
               
                //frequency settigs
                this.ActionPlanFrequencyType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanFrequencyType"));
                this.ActionPlanFrequencyTypeSub = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeSub"));
                this.ActionPlanFrequencyTypeDayOfMonth = DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeDayOfMonth");
                this.ActionPlanFrequencyTypeDayOfWeek = DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeDayOfWeek");
                this.ActionPlanFrequencyTypeDayOfWeekMonth = DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeDayOfWeekMonth");
                this.ActionPlanFrequencyTypeNextRunDate = DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeNextRunDate");
                this.ActionPlanFrequencyTypeEverWeekNum = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeEverWeekNum"));
                this.ActionPlanFrequencyTypeWeek = DatabaseConnect.DataRowField(row, "ActionPlanFrequencyTypeWeek");

                this.NielsenReportSendUpdateEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenReportSendUpdateEmail"));

                this.IACMashupAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IACMashupAccess"));
                this.ViewTestDataAllAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ViewTestDataAllAccess"));
                this.MontageAlertEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MontageAlertEmail"));
                this.MusicMeetingSurveyAdmin = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicMeetingSurveyAdmin"));
                this.ContractorLoginName = DatabaseConnect.DataRowField(row, "ContractorLoginName");
                this.ContractorAllowIntranet = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ContractorAllowIntranet"));
                this.ComputerName = DatabaseConnect.DataRowField(row, "ComputerName");
                this.PreferredMethodOfContact = DatabaseConnect.DataRowField(row, "PreferredMethodOfContact");
                this.WebTheme = DatabaseConnect.DataRowField(row, "WebTheme");
                this.ConnectHomePageOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConnectHomePageOption"));
                #endregion

                //DATAACCESS
                if (string.IsNullOrEmpty(this.WaitingImage))
                {
                    this.WaitingImage = "loader.gif";
                }

                //moderator
                this.ModeratorSettingShowDateTime = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorSettingShowDateTime", localFunction));
                this.ModeratorSettingShowRoomColors = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorSettingShowRoomColors", localFunction));
                this.ModeratorSettingShowUserRoomNames = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorSettingShowUserRoomNames", localFunction));
                this.ModeratorSettingShowUserTags = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorSettingShowUserTags", localFunction));
                this.ModeratorFreezeLeftColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorFreezeLeftColumn", localFunction));
                this.ModeratorShowRecentPostsFirst = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ModeratorShowRecentPostsFirst", localFunction));

                this.MediaMonitorAPIToken = DatabaseConnect.DataRowField(row, "MediaMonitorAPIToken", localFunction);
                this.MediaMonitorAPIAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorAPIAccess", localFunction));

                this.WaitingMessage = DatabaseConnect.DataRowField(row, "WaitingMessage");


                this.ConnectPermissionsTracking = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConnectPermissionsTracking", localFunction));
                this.YourRatingsReportsSendScheduleEmailOptOut = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "YourRatingsReportsSendScheduleEmailOptOut", localFunction));
                this.EventMeasurementCalendarAccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EventMeasurementCalendarAccess", localFunction));
                this.EventMeasurementCalendarDefaultEmailList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EventMeasurementCalendarDefaultEmailList", localFunction));
            }

            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

         public string StyleSheet()
        {
            string styleSheet = "";
            string fontName = GlobalSettings.GetValue(117);

            if (string.IsNullOrEmpty(this.StyleSheetFont))
            {
                this.StyleSheetFont = fontName;
            }

            switch (this.StyleSheetPanelOptionType)
            {
                case 0: //standard
                    this.StyleSheetPanelBackgroundColor = "#337ab7";
                    this.StyleSheetPanelFontColor = "#FFFFFF";
                    this.StyleSheetHeaderBackgroundColor = "#B62532";
                    this.StyleSheetHeaderFontColor = "#FFFFFF";
                    break;
                case 1://Red/White
                    this.StyleSheetPanelBackgroundColor = "#B62532";
                    this.StyleSheetPanelFontColor = "#FFFFFF";
                    this.StyleSheetHeaderBackgroundColor = "#B62532";
                    this.StyleSheetHeaderFontColor = "#FFFFFF";
                    break;
                case 2: //Blakc/White
                    this.StyleSheetPanelBackgroundColor = "#000000";
                    this.StyleSheetPanelFontColor = "#FFFFFF";
                    this.StyleSheetHeaderBackgroundColor = "#B62532";
                    this.StyleSheetHeaderFontColor = "#FFFFFF";
                    break;
                case 3: //Gray/Black
                    this.StyleSheetPanelBackgroundColor = "#D0D0D0";
                    this.StyleSheetPanelFontColor = "#FFFFFF";
                    this.StyleSheetHeaderBackgroundColor = "#B62532";
                    this.StyleSheetHeaderFontColor = "#FFFFFF";
                    break;
                case 4: //custom
                    //the custom values are already pulled in
                    break;
            }

            styleSheet += "<style>" + System.Environment.NewLine;

            //build the pannel and buttons
            styleSheet += ".navbar" + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetHeaderFontColor + "; background-color: " + this.StyleSheetHeaderBackgroundColor + "; border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += ".navbar-brand" + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetHeaderFontColor + " !important}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += ".card-cmm" + System.Environment.NewLine;
            styleSheet += "{border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;
            styleSheet += ".card-cmm > .card-header" + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetPanelFontColor + "; background-color: " + this.StyleSheetPanelBackgroundColor + "; border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += ".card-cmm > .card-header + .panel-collapse > .card-body " + System.Environment.NewLine;
            styleSheet += "{border-top-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += ".card-cmm > .card-header .badge " + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetPanelBackgroundColor + "; background-color: " + this.StyleSheetPanelFontColor + "}" + System.Environment.NewLine + System.Environment.NewLine;


            //build the buttons
            styleSheet += "/* Buttons */" + System.Environment.NewLine;
            styleSheet += ".btn-cmm " + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetPanelFontColor + "; background-color: " + this.StyleSheetPanelBackgroundColor + "; border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += "a.btn-cmm:link, a.btn-cmm:visited, a.btn-cmm:hover, a.btn-cmm:active";
            styleSheet += "{color: " + this.StyleSheetPanelFontColor + "; background-color: " + this.StyleSheetPanelBackgroundColor + "; border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            styleSheet += ".panel-cmm > .card-header a.btn-cmm:link, a.btn-cmm:visited, a.btn-cmm:hover, a.btn-cmm:active";
            styleSheet += "{color: " + this.StyleSheetPanelFontColor + "; background-color: " + this.StyleSheetPanelBackgroundColor + "; border-color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;


            //Info Box (Lighter Black Font)
            string infoBoxColor = Functions.LightenColor(this.StyleSheetPanelBackgroundColor);

            styleSheet += "/* info-box */" + System.Environment.NewLine;
            styleSheet += ".alert-cmm " + System.Environment.NewLine;
            styleSheet += "{color: " + this.StyleSheetPanelFontColor + "; background-color: " + infoBoxColor + "; border-color: " + infoBoxColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            //build the navbar
            styleSheet += "/* NavBar */" + System.Environment.NewLine;
            styleSheet += ".navbar-cmm " + System.Environment.NewLine;
            styleSheet += "{background-color: " + this.StyleSheetPanelBackgroundColor + "; color: " + this.StyleSheetPanelBackgroundColor + "}" + System.Environment.NewLine + System.Environment.NewLine;

            //build the Font
            styleSheet += "/* Font */" + System.Environment.NewLine;
            styleSheet += "body" + System.Environment.NewLine;
            styleSheet += "{font-family: " + this.StyleSheetFont + " !important;}" + System.Environment.NewLine + System.Environment.NewLine;


            //build the edit

            styleSheet += ".label_header{font-weight: bold; color:  #000000; cursor: pointer;}";
            styleSheet += ".label_header a:active{color: #000000; }";
            styleSheet += ".label_header a:link{color: #000000;}";
            styleSheet += ".label_header a:hover{color: #000000;}";
            styleSheet += ".label_header a:visited{color:#000000;}";

            styleSheet += ".edit{color: #000000; cursor: pointer;}";
            styleSheet += ".non-edit{color: red}";
            styleSheet += ".field-alert{color: green}";
            styleSheet += "</style>";

            return styleSheet;
        }

        public static DropDownData[] DropDownList(Personnel[] personnelList, string headerName = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (string.IsNullOrEmpty(headerName))
            {
                dropDownList = new CMM.DropDownData[personnelList.Length];
            }
            else
            {
                dropDownList = new CMM.DropDownData[personnelList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerName;
                recordCounter++;
            }

           

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = personnelList[counter].PersonnelID.ToString();
                dropDownList[recordCounter].DropDownDescription = personnelList[counter].Name;
                recordCounter++;

            }

            return dropDownList;

        }
        public static DropDownData[] SearchDropDown(string searchText)
        {
            Personnel[] personnelList = Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[personnelList.Length];

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = personnelList[counter].PersonnelID.ToString();
                dropDownList[counter].DropDownDescription = personnelList[counter].Name;

            }

            return dropDownList;

        }

        public static string WriteListOfEmails(Personnel[] personnelList)
        {
            string emailList = "";

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                Personnel personnel = personnelList[counter];

                if (!string.IsNullOrEmpty(emailList))
                {
                    emailList += ";";
                }

                emailList += personnel.Email;
            }

            return emailList;
        }

        public static bool IsEVPP(int personnelID)
        {
            CMM.Personnel[] personnelList = CMM.Personnel.ListByJobTitle("EVPP");
            personnelList = Array.FindAll(personnelList, x => x.PersonnelID == personnelID);

            if (personnelList.Length > 0)
            {
                return true;
            }

            return false;

        }
        public static bool IsSVPP(int personnelID)
        {
            CMM.Personnel[] personnelList = CMM.Personnel.ListByJobTitle("SVPP");
            personnelList = Array.FindAll(personnelList, x => x.PersonnelID == personnelID);

            if (personnelList.Length > 0)
            {
                return true;
            }

            return false;

        }
        public static bool IsProgramDirector(int personnelID)
        {
            CMM.Personnel[] personnelList = CMM.Personnel.ListByJobTitle("Program Director");
            personnelList = Array.FindAll(personnelList, x => x.PersonnelID == personnelID);

            if (personnelList.Length > 0)
            {
                return true;
            }

            return false;

        }
        public static bool IsActionPlanUser(int personnelID)
        {
            CMM.Personnel[] personnelList = CMM.Personnel.ListByJobTitle("Action Plan User");
            personnelList = Array.FindAll(personnelList, x => x.PersonnelID == personnelID);

            if (personnelList.Length > 0)
            {
                return true;
            }

            return false;

        }

        public string GetFieldValue(int fieldID, string fieldName = "")
        {
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.PersonnelID, fieldID);


            return fieldValue;


        }
        public string GetAvatar(int width = 100, int height = 100, bool canChange = false, string shape = "round", string floatObject = "")
        {
            string roundShape = "border-radius: 45px;";

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            GlobalSettings avatarSetting = new GlobalSettings("AvatarPath");

            string path = avatarSetting.GlobalSettingValue;
            path += this.PersonnelID + "\\";
            Functions.DirectoryCreate(path);
            string avatarCode;

            string fullAvatarPath = path + this.Avatar;
            

            //check if it exists
            if ((!Functions.FileExists(fullAvatarPath)) || (string.IsNullOrEmpty(this.Avatar)))
            {
                this.Avatar = "default.jpg";

                avatarCode = "<div id=\"avatar\" style=\"background-image: url(" + Functions.WebsiteRootLocation() + "vd-Avatars/" + this.Avatar + "); ";
                avatarCode += "background-size: 100% 100%; background-repeat:no-repeat;  width:" + width + "px; height:" + height + "px !important; margin-top: -1px;";
            }
            else
            {
                avatarCode = "<div id=\"avatar\" style=\"background-image: url(" + Functions.WebsiteRootLocation() + "vd-Avatars/" + this.PersonnelID + "/" + this.Avatar + "); ";
                avatarCode += "background-size: 100% 100%; background-repeat:no-repeat;  width:" + width + "px; height:" + height + "px !important; margin-top: -1px;";
            }
	       
	        if (shape == "round")
            {
                avatarCode += roundShape;
            }
            
	        if (!string.IsNullOrEmpty(floatObject))
            {
		        if (floatObject == "left")
                {
			        avatarCode += "margin-right: .5em; float: " + floatObject;
                }
                else
                {
			        avatarCode += "margin-top: -1.5em; margin-bottom: 4px; margin-left: .5em; float: " + floatObject;
                }
            }

            avatarCode += "\"";           
            avatarCode +="></div>";


            return avatarCode;
        }

        public static Personnel Find(Personnel[] personnelList, int personnelID)
        {
            CMM.Personnel personnel = new Personnel();

            for (int counter = 0; counter < personnelList.Length; counter ++)
            {
                CMM.Personnel findPersonnel = personnelList[counter];
                
                if (findPersonnel.PersonnelID == personnelID)
                {
                    return findPersonnel;
                }
            }
            return personnel;
        }

        public static Personnel FindExact(string personnelName)
        {
            CMM.Personnel personnel = new Personnel();

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-find-exact");
                data.AddParam("@PersonnelName", personnelName);
                dt = data.GetData(true, "Personnel.FindExact");
                foreach (DataRow row in dt.Rows)
                {
                    personnel.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Personnel.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Email", personnelName);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


            return personnel;
        }
        public static string AvatarUpload()
        {
            int iUploadedCnt = 0;
            int personnelID = CMM.Functions.cmm_cint(CMM.Functions.FormData("PersonnelID"));
            Personnel personnel = new Personnel(personnelID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            GlobalSettings avatarSetting = new GlobalSettings("AvatarPath");


            string path = avatarSetting.GlobalSettingValue;
            path += personnelID + "\\";
            Functions.DirectoryCreate(path);

            CMM.Functions.cmm_write("path: " + path);
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    string fullPath = path + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        iUploadedCnt = iUploadedCnt + 1;

                        personnel.Update("Avatar", fileName);
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
        public static string WaitingImageUpload()
        {
            int iUploadedCnt = 0;
            int personnelID = CMM.Functions.cmm_cint(CMM.Functions.FormData("PersonnelID"));
            Personnel personnel = new Personnel(personnelID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            GlobalSettings avatarSetting = new GlobalSettings("AvatarPath");


            string path = avatarSetting.GlobalSettingValue;
            path += personnelID + "\\";
            Functions.DirectoryCreate(path);

            path += "WaitingImages\\";
            Functions.DirectoryCreate(path);

          
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    string fullPath = path + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(path + fileName);
                        iUploadedCnt = iUploadedCnt + 1;

                        personnel.Update("WaitingImage", fileName);
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }

        public bool ShowConnectSubmissionSection()
        {
           

            if (CreativeTesting.Access(this))
            {
                return true;
            }

            if (LocalPerceptual.Access(this))
            {
                return true;
            }

            if (OMTSubmission.Access(this))
            {
                return true;
            }

            if (TalentGPS.Access(this))
            {
                return true;
            }

            return false;
        }
        public string WaitingImageLink()
        {            
            string imageLink = "";

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            GlobalSettings avatarSetting = new GlobalSettings("AvatarPath");

            string path = avatarSetting.GlobalSettingValue;
            path += this.PersonnelID + "\\";
            Functions.DirectoryCreate(path);

            path += "WaitingImages\\";
            Functions.DirectoryCreate(path);

            string fullWaitingImagePath = path + this.WaitingImage;

            //check if it exists
            if ((!Functions.FileExists(fullWaitingImagePath)) || (string.IsNullOrEmpty(this.WaitingImage)))
            {
                this.WaitingImage = "waiting.gif";
                imageLink = Functions.WebsiteRootLocation() + "vd-Avatars/" + this.WaitingImage;
            }
            else
            {
                imageLink = Functions.WebsiteRootLocation() + "vd-Avatars/" + this.PersonnelID + "/WaitingImages/" + this.WaitingImage;
            }
            


            return imageLink;
        }
       
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue)
        {
            //get the previous value
            string previousValue = CMM.Data.GetData(Personnel.MasterTableID, fieldName, this.PersonnelID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(Personnel.MasterTableID, fieldName);

            //if it's password, then do something special
            switch (fieldName)
            {
                case "PasswordHash":                                    
                    this.UpdatePassword(fieldValue.ToString());
                    return;
                default:
                    CMM.Data.UpdateField(Personnel.MasterTableID, fieldName, this.PersonnelID, fieldValue);
                    break;
            }
                      
            if (adminField.TrackChanges)
            {               
                Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PERSONNEL, Globals.ALERT_TYPE_FIELD_CHANGE, 0, this.PersonnelID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }       
        }
        public static void Update(int personnelID, string fieldName, object fieldValue)
        {
            Personnel personnel = new Personnel(personnelID);            
            personnel.Update(fieldName, fieldValue);            
        }

       
        public void UpdatePassword(string password)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-change-password");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@Password", password);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Personnel.UpdatePassword()", Functions.WebsiteRootLocation());
                log.AddNote("PersonnelID", this.PersonnelID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        

        public static string JavaScriptOptions(int personnelID)
        {
            CMM.Personnel personnel = new CMM.Personnel(personnelID);

            string javascript = "{\"msg\": \"" + personnel.WaitingMessage + "\", \"image\":\"" + personnel.WaitingImage + "\"}";
            return javascript;

        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();


            //if we don't have a name, then do nothing
            if (string.IsNullOrEmpty(this.Name))
            {
                return;
            }

            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-add");
                data.AddParam("@PersonnelName", this.Name);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PersonnelID = data.NewID(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Personnel.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            CMM.Email email = new Email(CMM.Email.INTRANET, 0);
            email.EmailRequestID = 6;
            email.Subject = "Intranet Report - Personnel Added: " + this.Name;
	        email.Message +=  "<strong>"  + this.Name + "</strong> was added to the system.<br/><br/>";
	        email.Message += "<strong>Added By: </strong>" + Functions.CurrentUser() +  "<br/>";
	        email.Message += "<strong>Added Date: </strong>" + Functions.Today() + "<br/><br/>";
            email.Message += "<strong>Link: </strong>" + this.Link("View Personnel Page") + "<br/><br/>";

            email.Send();

            Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PERSONNEL, Globals.ALERT_TYPE_CREATED, 0, this.PersonnelID);

        }
        public static string Add(string personnelName = "")
        {
            Personnel personnel = new Personnel();

            if (string.IsNullOrEmpty(personnelName))
            {
                personnelName = Functions.FormData("PersonnelName");
            }

            if (string.IsNullOrEmpty(personnelName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name");
            }

            personnel.Name = personnelName;
            personnel.Add();

            return CMM.JSON.jsonWrite(true, personnel.PersonnelID.ToString());
        }
        public static string Remove(int personnelID)
        {
            Personnel personnel = new CMM.Personnel(personnelID);
            personnel.Remove();
            return CMM.JSON.jsonWrite(true, "success");
        }
        public void Remove()
        {
            if (this.PersonnelID == 0)
            {
                return;
            }

            Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PERSONNEL, Globals.ALERT_TYPE_REMOVED , 0, this.PersonnelID);

            DatabaseConnect data = new DatabaseConnect();

            CMM.Email email = new Email(CMM.Email.INTRANET, 0);
            email.EmailRequestID = 6;
            email.Subject = "Intranet Report - Personnel Removed: " + this.Name;
            email.Message = "<strong>" + this.Name + "</strong> was removed from the system.<br/><br/>";
            email.Message += "<strong>Removed By: </strong>" + Functions.CurrentUser() + "<br/>";
            email.Message += "<strong>Removed Date: </strong>" + Functions.Today() + "<br/><br/>";

            email.Send();



            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-remove");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Personnel.Delete()", Functions.WebsiteRootLocation());
                log.AddNote("PersonnelID", this.PersonnelID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (!string.IsNullOrEmpty(this.Email))
            {
                this.Update("Email", "");
            }

            if (!string.IsNullOrEmpty(this.NetworkLogin))
            {
                this.Update("NetworkLogin", "");
            }

        }
        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Personnel(this.PersonnelID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.Personnel(this.PersonnelID, this.Name, true, newPage);
            }

        }
        #endregion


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
                fieldID = AdminField.GetFieldID(Personnel.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.PersonnelID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        #region

        public int NumAlerts()
        {

            CMM.Alerts.AlertUserSettingLog[] alertLogList = CMM.Personnel.MyAlertLog(this.PersonnelID);
            return alertLogList.Length;

        }
        public string UpdateActionPlanEmailSettings()
        {
            int actionPlanFrequencyType = CMM.Functions.cmm_cint(CMM.Functions.FormData("ActionPlanFrequencyType"));
            int actionPlanFrequencyTypeSub = CMM.Functions.cmm_cint(CMM.Functions.FormData("ActionPlanFrequencyTypeSub"));
            string actionPlanFrequencyTypeDayOfMonth = Functions.FormData("ActionPlanFrequencyTypeDayOfMonth");
            string actionPlanFrequencyTypeDayOfWeek = Functions.FormData("ActionPlanFrequencyTypeDayOfWeek");
            string actionPlanFrequencyTypeDayOfWeekMonth = Functions.FormData("ActionPlanFrequencyTypeDayOfWeekMonth");
            string actionPlanFrequencyTypeNextRunDate = CMM.Functions.FormDataDate("ActionPlanFrequencyTypeNextRunDate");
            int actionPlanFrequencyTypeEverWeekNum = CMM.Functions.cmm_cint(CMM.Functions.FormData("ActionPlanFrequencyTypeEverWeekNum"));
            string actionPlanFrequencyTypeWeek = Functions.FormData("ActionPlanFrequencyTypeWeek");
            bool actionPlanDeliverySendNow = Functions.cmm_cbool(CMM.Functions.FormData("ActionPlanDeliverySendNow"));

            switch (actionPlanFrequencyType)
            {
                case 0: //
                    #region
                    actionPlanFrequencyTypeSub = 0;
                    actionPlanFrequencyTypeDayOfMonth = "";
                    actionPlanFrequencyTypeDayOfWeek = "";
                    actionPlanFrequencyTypeEverWeekNum = 0;
                    actionPlanFrequencyTypeWeek = "";
                    actionPlanFrequencyTypeDayOfWeekMonth = "";
                    #endregion
                    break;
                case 1: //one time
                    #region
                    //make sure there is a date
                    if (string.IsNullOrEmpty(actionPlanFrequencyTypeNextRunDate))
                    {
                        return CMM.JSON.jsonWrite(false, "You need to enter the date you want the report");
                    }

                    //make sure the date isn't in the past
                    if (Functions.DateInPast(actionPlanFrequencyTypeNextRunDate))
                    {
                        return CMM.JSON.jsonWrite(false, "The date you entered is in the past");
                    }

                    //we are good, so blank out the other options
                    actionPlanFrequencyTypeSub = 0;
                    actionPlanFrequencyTypeDayOfMonth = "";
                    actionPlanFrequencyTypeDayOfWeek = "";
                    actionPlanFrequencyTypeEverWeekNum = 0;
                    actionPlanFrequencyTypeWeek = "";
                    actionPlanFrequencyTypeDayOfWeekMonth = "";
                    break;
                #endregion
                case 2: //Every Week
                    #region
                    if (actionPlanFrequencyTypeEverWeekNum == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to enter Num Weeks");
                    }

                    //make sure they select a day of the week
                    if (string.IsNullOrEmpty(actionPlanFrequencyTypeDayOfWeek))
                    {
                        return CMM.JSON.jsonWrite(false, "You need to select at least one day of the week");
                    }

                    //we are good, so reset the other variables
                    actionPlanFrequencyTypeSub = 0;
                    actionPlanFrequencyTypeDayOfMonth = "";
                    actionPlanFrequencyTypeWeek = "";
                    actionPlanFrequencyTypeNextRunDate = "";
                    actionPlanFrequencyTypeDayOfWeekMonth = "";
                    #endregion
                    break;
                case 3: //Every Month
                    #region
                    actionPlanFrequencyTypeDayOfWeek = "";
                    actionPlanFrequencyTypeNextRunDate = "";
                    actionPlanFrequencyTypeEverWeekNum = 0;
                    switch (actionPlanFrequencyTypeSub)
                    {
                        case 1: //EveryMonth
                            #region
                            if (string.IsNullOrEmpty(actionPlanFrequencyTypeDayOfMonth))
                            {
                                return CMM.JSON.jsonWrite(false, "You need to select at least one Day Of The Month");
                            }
                            //we are good, so blank out the other options
                            actionPlanFrequencyTypeWeek = "";                            
                            #endregion
                            break;
                        case 2: //SpecificWeeks
                            #region
                            if (string.IsNullOrEmpty(actionPlanFrequencyTypeWeek))
                            {
                                return CMM.JSON.jsonWrite(false, "You need to select at least one week option");
                            }
                            if (string.IsNullOrEmpty(actionPlanFrequencyTypeDayOfWeekMonth))
                            {
                                return CMM.JSON.jsonWrite(false, "You need to select at least one week option");
                            }
                            //we are good, so blank out the other options                           
                            actionPlanFrequencyTypeNextRunDate = "";
                            actionPlanFrequencyTypeEverWeekNum = 0;
                            #endregion
                            break;
                        default:
                            return CMM.JSON.jsonWrite(false, "You need to select a day or week option");
                    }
                    #endregion
                    break;

            }

            //load the report
            this.Update("ActionPlanFrequencyType", actionPlanFrequencyType);
            this.Update("ActionPlanFrequencyTypeSub", actionPlanFrequencyTypeSub);
            this.Update("ActionPlanFrequencyTypeDayOfMonth", actionPlanFrequencyTypeDayOfMonth);
            this.Update("ActionPlanFrequencyTypeDayOfWeek", actionPlanFrequencyTypeDayOfWeek);
            this.Update("ActionPlanFrequencyTypeDayOfWeekMonth", actionPlanFrequencyTypeDayOfWeekMonth);
            this.Update("ActionPlanFrequencyTypeNextRunDate", actionPlanFrequencyTypeNextRunDate);
            this.Update("ActionPlanFrequencyTypeEverWeekNum", actionPlanFrequencyTypeEverWeekNum);
            this.Update("ActionPlanFrequencyTypeWeek", actionPlanFrequencyTypeWeek);

            this.Update("ActionPlanDeliverySendNow", Functions.CBoolToNumber(actionPlanDeliverySendNow));



            //now that we ahve everythign setup and saved
            //let's reload the record, and compute the next day the report should run
            Personnel emailPersonnel = new Personnel(this.PersonnelID);
            string nextRunDate = Functions.ComputeNextRunDate(emailPersonnel.ActionPlanDeliveryLastSent, emailPersonnel.ActionPlanFrequencyTypeNextRunDate, emailPersonnel.ActionPlanFrequencyType, emailPersonnel.ActionPlanFrequencyTypeSub, emailPersonnel.ActionPlanFrequencyTypeEverWeekNum, emailPersonnel.ActionPlanFrequencyTypeDayOfWeek, emailPersonnel.ActionPlanFrequencyTypeDayOfMonth, emailPersonnel.ActionPlanFrequencyTypeWeek, emailPersonnel.ActionPlanFrequencyTypeDayOfWeekMonth);
            emailPersonnel.Update("ActionPlanFrequencyTypeNextRunDate", nextRunDate);


            if (actionPlanDeliverySendNow)
            {
                return CMM.JSON.jsonWrite(true, "Your settings have been saved, you should receive a copy within 30 minutes");
            }

            //now we need to compute the next run date
            return CMM.JSON.jsonWrite(true, "Settings Have Been Saved!");




        }



        public string UpdateStyleSettings()
        {
            if (this.StyleSheetPanelOptionType != 4) //Custom
            {
                this.StyleSheetPanelBackgroundColor = "#000000";
                this.StyleSheetPanelFontColor = "#FFFFFF";
            }

            this.Update("StyleSheetPanelOptionType", this.StyleSheetPanelOptionType);
            this.Update("StyleSheetPanelBackgroundColor", this.StyleSheetPanelBackgroundColor);
            this.Update("StyleSheetPanelFontColor", this.StyleSheetPanelFontColor);
            this.Update("StyleSheetFont", this.StyleSheetFont);
            this.Update("StyleSheetHeaderBackgroundColor", this.StyleSheetHeaderBackgroundColor);
            this.Update("StyleSheetHeaderFontColor", this.StyleSheetHeaderFontColor);

            return CMM.JSON.jsonWrite(true, "Your settings have been saved");



        }
        public static Personnel[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            } 
            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Personnel.List");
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

       
        public static Personnel[] CompleteList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;
            
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-complete-list");               
                dt = data.GetData(true, "Personnel.List");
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

        public static Personnel[] ReportPermissionList(string reportType, ref string reportName)
        {

            Personnel[] personnelList = CompleteList();

            switch (reportType)
            {
                case "cmm-employee":
                    reportName = "CMM Employee";
                    personnelList = Array.FindAll(personnelList, x => x.CMMEmployee == true);
                    break;
                case "global-all-access":
                    reportName = "Global All Access";
                    personnelList = Array.FindAll(personnelList, x => x.GlobalAccess == true);
                    break;
                case "all-access":
                    reportName = "All Access (Station/Format/Market)";
                    personnelList = Array.FindAll(personnelList, x => x.AllAccess == true);
                    break;
                case "airplay-logs":
                    reportName = "Airplay Logs (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.AirplayLogAccess == true);
                    break;
                case "aqh-growth-report-access":
                    reportName = "AQH Growth Report (Access)";
                    personnelList = Array.FindAll(personnelList, x => x.AQHGrowthReportAccess == true);
                    break;
                case "aqh-growth-report-all-access":
                    reportName = "AQH Growth Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.AQHGrowthReportAllAccess == true);
                    break;
                
                case "artist-testing-all-access":
                    reportName = "Artist Testing (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ArtistResearchAllAccess == true);
                    break;
                case "bin-meter-report-all-access":
                    reportName = "BIN Meter Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.BINMeterDataReportAllAccess == true);
                    break;

                case "bin-meter-report-send-email":
                    reportName = "BIN Meter Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ArtistResearchAllAccess == true);
                    break;

                case "bmack-report-permissions":
                    reportName = "BMack Report Permission";
                    personnelList = Array.FindAll(personnelList, x => x.BMackReportPermissions == true);
                    break;

                case "callout-calendar-access":
                    reportName = "Callout Calendar Access";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutCalendarAccess == true);
                    break;
                case "callout-calendar-all-access":
                    reportName = "Callout Calendar (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutCalendarAllAccess == true);
                    break;
                case "callout-montage-history-access":
                    reportName = "Callout Montage History Access";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutMontageHistoryAccess == true);
                    break;
                case "callout-montage-history-all-access":
                    reportName = "Callout Montage History (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutMontageHistoryAllAccess == true);
                    break;
                case "selector-sync-access":
                    reportName = "Selector Sync Ticket Access";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorTicketSystemAccess == true);
                    break;

                case "selector-sync-all-access":
                    reportName = "Selector Sync (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorTicketSystemAllAccess == true);
                    break;
                case "selector-sync-admin-access":
                    reportName = "Selector Sync (Admin Access)";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorTicketSystemAdminAccess == true);
                    break;
                case "selector-sync-opt-out-weekly-email":
                    reportName = "Selector Sync Opt-Out of Weekly Emails";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorTicketSystemOptOutOfWeeklyEmails == true);
                    break;
                case "selector-sync-full-weekly-email":
                    reportName = "Selector Sync Full Weekly Email";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorTicketSystemReceiveFullWeeklyReport == true);
                    break;

                case "montage-alert-email":
                    reportName = "Montage Alert ";
                    personnelList = Array.FindAll(personnelList, x => x.MontageAlertEmail == true);
                    break;
                case "callout-screen-history-access":
                    reportName = "Callout Screen History Access";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutScreenHistoryAccess == true);
                    break;
                case "callout-screen-history-all-access":
                    reportName = "Callout Screen History (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.CalloutScreenHistoryAllAccess == true);
                    break;
                case "consolidated-research-access":
                    reportName = "Consolidated Research Access";
                    personnelList = Array.FindAll(personnelList, x => x.ConsolidatedReportAccess == true);
                    break;
                case "consolidated-research-all-access":
                    reportName = "Consolidated Research Access (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ConsolidatedReportAllAccess == true);
                    break;
               
                          
                case "exposure-report-access":
                    reportName = "Exposure Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.ExposureReportAccess == true);
                    break;
                case "exposure-report-all-access":
                    reportName = "Exposure Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ExposureReportAllAccess == true);
                    break;
                case "exposure-web-access":
                    reportName = "Exposure Web Access";
                    personnelList = Array.FindAll(personnelList, x => x.ExposureReportWebAccess == true);
                    break;
                case "exposure-web-all-access":
                    reportName = "Exposure Web (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ExposureReportWebAllAccess == true);
                    break;
                case "exposure-web-weekly-format-email":
                    reportName = "Send Weekly Format Summary Email";
                    personnelList = Array.FindAll(personnelList, x => x.ExposureReportFormatSummarySendEmail == true);
                    break;
                case "exposure-web-architecture-access":
                    reportName = "Architecture XRay Access";
                    personnelList = Array.FindAll(personnelList, x => x.CategoryArchitectureExposureReportAccess == true);
                    break;
                case "exposure-web-architecture-all-access":
                    reportName = "Architecture XRay (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.CategoryArchitectureExposureReportAllAccess == true);
                    break;
                case "exposure-web-architecture-weekly-report":
                    reportName = "Architecture XRay (Weekl Email)";
                    personnelList = Array.FindAll(personnelList, x => x.CategoryArchitectureExposureReportSendWeeklyEmail == true);
                    break;                
                case "genre-analysis-tool-all-access":
                    reportName = "Transcript Access";
                    personnelList = Array.FindAll(personnelList, x => x.GenreAnalysisToolAllAccess == true);
                    break;
                case "gselector-access":
                    reportName = "G-Selector";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorAccess == true);
                    break;
                case "gselector-all-access":
                    reportName = "G-Selector (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorAllAccess == true);
                    break;
                case "gselector-developer-access":
                    reportName = "G-Selector Developer Access";
                    personnelList = Array.FindAll(personnelList, x => x.GSelectorDeveloperAccess == true);
                    break;
                                                      
                case "iac-mashup":
                    reportName = "IAC Mashup";
                    personnelList = Array.FindAll(personnelList, x => x.IACMashupAccess == true);
                    break;
                case "iac-report-access":
                    reportName = "IAC Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.IACReportAllAccess == true);
                    break;
                case "iac-report-override":
                    reportName = "IAC Report Override";
                    personnelList = Array.FindAll(personnelList, x => x.IACReportOverride == true);
                    break;
                    
                case "iheart-trend-report-access":
                    reportName = "iHeartTrend Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.IHeartTrendReportAccess == true);
                    break;
                case "iheart-trend-report-all-access":
                    reportName = "iHeartTrend Report - All Access";
                    personnelList = Array.FindAll(personnelList, x => x.IHeartTrendReportAllAccess == true);
                    break;
                case "iheart-trend-send-diary-email":
                    reportName = "iHeartTrend Send Diary Report Emails";
                    personnelList = Array.FindAll(personnelList, x => x.iHeartTrendSendDiaryReportEmails == true);
                    break;
                
                case "iheart-trend-format-rollup-report":
                    reportName = "iHeartTrend - Format Rollup";
                    personnelList = Array.FindAll(personnelList, x => x.IHeartFormatRollupReport == true);
                    break;
                case "iheart-trend-format-rollup-send-email":
                    reportName = "iHeartTrend - Format Rollup - Send Emails When Report Available";
                    personnelList = Array.FindAll(personnelList, x => x.iHeartFormatRollupSendEmail == true);
                    break;
                case "iheart-trend-format-rollup-report-all-access":
                    reportName = "iHeartTrend - Format Rollup (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.IHeartFormatRollupReportAllAccess == true);
                    break;
                
                case "iheart-trend-ai-beta-report-all-access":
                    reportName = "iHeartTrend - AI Beta (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.iHeartAIBetaReportAllAccess == true);
                    break;

                case "kicks-and-kisses-access":
                    reportName = "Kicks and Kisses Access";
                    personnelList = Array.FindAll(personnelList, x => x.KicksAndKissesReportAccess == true);
                    break;
                case "kicks-and-kisses-all-access":
                    reportName = "Kicks and Kisses (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.KicksAndKissesReportAllAccess == true);
                    break;
               
                    
                case "label-song-history-access":
                    reportName = "Label Song History";
                    personnelList = Array.FindAll(personnelList, x => x.LabelHistoryAccess == true);
                    break;

                case "liner-cms-access":
                    reportName = "Line CMS Access";
                    personnelList = Array.FindAll(personnelList, x => x.LinerCMSAccess == true);
                    break;
                case "local-digital-goals-report":
                    reportName = "Local Digital Goals Report";
                    personnelList = Array.FindAll(personnelList, x => x.LocalDigitalGoalReportAccess == true);
                    break;

                case "marketing-promotion-survey-access":
                    reportName = "Marketing/Promotions Survey Access";
                    personnelList = Array.FindAll(personnelList, x => x.MarketingPromotionsSurveyRequestAccess == true);
                    break;
                case "mediabase-song-spin-access":
                    reportName = "Mediabase Song Spin Information Access";
                    personnelList = Array.FindAll(personnelList, x => x.MediabaseSongSpinAccess == true);
                    break;
                case "media-monitor-meter-report-access":
                    reportName = "Media Monitor Meter Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.MediaMonitorMeterReportAccess == true);
                    break;
                case "media-monitor-meter-report-all-access":
                    reportName = "Media Monitor Meter Report All Access";
                    personnelList = Array.FindAll(personnelList, x => x.MediaMonitorMeterReportAllAccess == true);
                    break;
                case "media-monitor-meter-report-market-email":
                    reportName = "Media Monitor Meter Report - Market Email";
                    personnelList = Array.FindAll(personnelList, x => x.MediaMonitorMeterReportSendEmail == true);
                    break;
                case "media-monitor-meter-report-format-email":
                    reportName = "Media Monitor Meter Report - Format Email";
                    personnelList = Array.FindAll(personnelList, x => x.MediaMonitorMeterReportFormatSendEmail == true);
                    break;
                case "media-monitor-meter-report-summary-email":
                    reportName = "Media Monitor Meter Report - Summary Email";
                    personnelList = Array.FindAll(personnelList, x => x.MediaMonitorMeterSummaryReportSendEmail == true);
                    break;
                case "nielsen-early-monitor-predictor-report-access":
                    reportName = "Nielsen Early Monitor Predictor - Access";
                    personnelList = Array.FindAll(personnelList, x => x.TonyTravattoReportAccess == true);
                    break;
                case "nielsen-early-monitor-predictor-report-all-access":
                    reportName = "Nielsen Early Monitor Predictor - All Access";
                    personnelList = Array.FindAll(personnelList, x => x.TonyTravattoReportAllAccess == true);
                    break;
                case "nielsen-early-monitor-predictor-report-market-email":
                    reportName = "Nielsen Early Monitor Predictor - Market Email";
                    personnelList = Array.FindAll(personnelList, x => x.TonyTravattoReportSendEmail == true);
                    break;
                case "musiclab-pretesting-access":
                    reportName = "MusicLab PreTesting Report";
                    personnelList = Array.FindAll(personnelList, x => x.MusicLabPreTestingAccess == true);
                    break;
                case "musiclab-pretesting-all-access":
                    reportName = "MusicLab PreTesting Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.MusicLabPreTestingAllAccess == true);
                    break;
                case "my-station-access":
                    reportName = "myStation Access";
                    personnelList = Array.FindAll(personnelList, x => x.MyStationAccess == true);
                    break;
                case "mixer-power-sheet-access":
                    reportName = "Mixer Power Sheet Access";
                    personnelList = Array.FindAll(personnelList, x => x.MixerPowerSheetAccess == true);
                    break;
                case "my-station-all-access":
                    reportName = "myStation All Access";
                    personnelList = Array.FindAll(personnelList, x => x.MyStationAllAccess == true);
                    break;
                case "new-hook-approval-access":
                    reportName = "New Hook Approval";
                    personnelList = Array.FindAll(personnelList, x => x.HookApprovalAccess == true);
                    break;
                case "new-hook-approval-email":
                    reportName = "New Hook Approval - Email List";
                    personnelList = Array.FindAll(personnelList, x => x.HookApprovalEmail == true);
                    break;
                case "nielsen-access":
                    reportName = "Nielsen CPR/Insight Access";
                    personnelList = Array.FindAll(personnelList, x => x.NielsendDataAccess == true);
                    break;
                case "nielsen-all-access":
                    reportName = "Nielsen CPR/Insight (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.NielsenDataAllAccess == true);
                    break;
                case "nielsen-update-email-list":
                    reportName = "Nielsen CPR/Insight Access - Update Email List";
                    personnelList = Array.FindAll(personnelList, x => x.NielsenReportSendUpdateEmail == true);
                    break;
                case "nielsen-market-permissions-report":
                    reportName = "Nielsen Market Permissions Report";
                    personnelList = Array.FindAll(personnelList, x => x.NielsenMarketPermissionsReport == true);
                    break;
                case "nielsen-market-group-summary-report":
                    reportName = "Nielsen Market Group Summary Report";
                    personnelList = Array.FindAll(personnelList, x => x.NielsenMarketSummaryReportsEmail == true);
                    break;
                
                case "preset-station-report":
                    reportName = "Preset Station Report";
                    personnelList = Array.FindAll(personnelList, x => x.PresetStationReportAccess == true);
                    break;
                case "project-tracker":
                    reportName = "Project Tracker";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectTrackerAccess == true);
                    break;
                case "project-tracker-all-access":
                    reportName = "Project Tracker (Acll Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectTrackerAllAccess == true);
                    break;
                case "push-report-access":
                    reportName = "Push Consolidated Access";
                    personnelList = Array.FindAll(personnelList, x => x.ConsolidatedPushReportAccess == true);
                    break;
                case "push-report-station-breakout-access":
                    reportName = "Push Consolidated - Station Breakout Access";
                    personnelList = Array.FindAll(personnelList, x => x.ConsolidatedPushReportStationBreakout == true);
                    break;
                case "push-report-all-access":
                    reportName = "Push Consolidated (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ConsolidatedPushReportAccess == true);
                    break;
                case "push-notification-all-access":
                    reportName = "Push Notification Reports (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.PushNotificationsReportAllAccess == true);
                    break;
               
                case "ratings-builder-access":
                    reportName = "Ratings Builder Access";
                    personnelList = Array.FindAll(personnelList, x => x.RatingsBuilderReportAccess == true);
                    break;
                case "ratings-dashboard-summary-access":
                    reportName = "Ratings Dashboard Summary Access";
                    personnelList = Array.FindAll(personnelList, x => x.RatingsDashboardSummaryReportAccess == true);
                    break;



                case "reach-frequency-access":
                    reportName = "Reach & Frequency";
                    personnelList = Array.FindAll(personnelList, x => x.ResearchFrequencyAccess == true);
                    break;
                case "reach-frequency-all-access":
                    reportName = "Ratings Builder (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ResearchFrequencyAllAccess == true);
                    break;
                case "research-mashup":
                    reportName = "Research Mashup";
                    personnelList = Array.FindAll(personnelList, x => x.ResearchMashupAccess == true);
                    break;
                case "research-planner":
                    reportName = "Research Planner";
                    personnelList = Array.FindAll(personnelList, x => x.ResearchPlannerAccess == true);
                    break;
                case "scope-access":
                    reportName = "Scope";
                    personnelList = Array.FindAll(personnelList, x => x.ScopeAccess == true);
                    break;
                case "sidebyside-access":
                    reportName = "Side By Side (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SideBySideLogAllAccess == true);
                    break;
                case "social-dashboard-access":
                    reportName = "Social Dashboard";
                    personnelList = Array.FindAll(personnelList, x => x.SocialDashboardAccess == true);
                    break;
                case "social-dashboard-all-access":
                    reportName = "Social Dashbaord (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SocialDashboardAllAccess == true);
                    break;
                case "social-media-account-access":
                    reportName = "Social Media Accounts (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SocialMediaHandleAllAccess == true);
                    break;

                case "song-averaging-access":
                    reportName = "Song Averaging";
                    personnelList = Array.FindAll(personnelList, x => x.SongAveragingAccess == true);
                    break;
                case "song-averaging-all-access":
                    reportName = "Song Averaging (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SongAveragingAllAccess == true);
                    break;
                case "song-history-access":
                    reportName = "Song History (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SongHistoryAccess == true);
                    break;
                case "song-rotation-tracker-access":
                    reportName = "Song Rotation Tracker";
                    personnelList = Array.FindAll(personnelList, x => x.SongRotationTrackerAccess == true);
                    break;
                case "songs-to-be-added-request-access":
                    reportName = "Songs To Be Added Survey Request (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SongsToBeAddedSurveyRequestAccess == true);
                    break;
                ;
                case "song-rotation-tracker-all-access":
                    reportName = "Song Rotation Tracker (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SongRotationTrackerAllAccess == true);
                    break;
                case "spins-scores-access":
                    reportName = "Spins Scores";
                    personnelList = Array.FindAll(personnelList, x => x.SpinsScoresAccess == true);
                    break;
                case "spins-scores-all-access":
                    reportName = "Spins Scores (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.SpinsScoresAllAccess == true);
                    break;
                case "spins-to-excel":
                    reportName = "Spins To Excel";
                    personnelList = Array.FindAll(personnelList, x => x.SpinsToExcelAccess == true);
                    break;
                case "station-monitor-all-access":
                    reportName = "Station Monitor (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.StationMonitorReportAllAccess == true);
                    break;
                case "station-monitor-send-emails":
                    reportName = "Station Monitor (Send Emails)";
                    personnelList = Array.FindAll(personnelList, x => x.StationMonitorProgrammingTypeEmail == true);
                    break;

                    
                case "station-review-access":
                    reportName = "Station Review Access";
                    personnelList = Array.FindAll(personnelList, x => x.StationReviewAccess == true);
                    break;
                case "station-review-all-access":
                    reportName = "Station Review (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.StationReviewAllAccess == true);
                    break;
                
                case "iheart-trends-custom-report-all-access":
                    reportName = "iHeartTrends Custom Report AllAccess";
                    personnelList = Array.FindAll(personnelList, x => x.iHeartTrendsCustomReportsAllAccess == true);
                    break;
                case "iheart-trends-custom-report-manage-reports-access":
                    reportName = "iHeartTrends Custom Report Manage Access";
                    personnelList = Array.FindAll(personnelList, x => x.iHeartTrendsCustomReportsManageReportAccess == true);
                    break;
                case "tableau-feedback-request-access":
                    reportName = "Tableau Feedback Request Access";
                    personnelList = Array.FindAll(personnelList, x => x.TableauFeedbackRequestAccess == true);
                    break;
                case "tlr-streaming-tool-access":
                    reportName = "TLR Streaming Tool Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.TLRStreamingToolAccess == true);
                    break;
                case "tlr-streaming-tool-admin-access":
                    reportName = "TLR Streaming Tool Report Admin Access";
                    personnelList = Array.FindAll(personnelList, x => x.TLRStreamingToolAdminAccess == true);
                    break;
                case "to-from-report-access":
                    reportName = "To From Report Access";
                    personnelList = Array.FindAll(personnelList, x => x.ToFromReportAccess == true);
                    break;
                case "to-from-report-all-access":
                    reportName = "To From Report (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ToFromReportAllAccess == true);
                    break;
                case "transcript-access":
                    reportName = "Transcript Access";
                    personnelList = Array.FindAll(personnelList, x => x.TranscriptAccess == true);
                    break;
                case "transscript-all-access":
                    reportName = "Transcript Access";
                    personnelList = Array.FindAll(personnelList, x => x.TranscriptAllAccess == true);
                    break;
                case "action-plan-access":
                    reportName = "Action Plan";
                    personnelList = Array.FindAll(personnelList, x => x.ActionPlanAccess == true);
                    break;

                case "action-plan-all-access":
                    reportName = "Action Plan (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ActionPlanAllAccess == true);
                    break;
                case "action-plan-admin-access":
                    reportName = "Action Plan (Admin Access)";
                    personnelList = Array.FindAll(personnelList, x => x.ActionPlanAdminAccess == true);
                    break;

                case "project-submission-creative-testing":
                    reportName = "Creative Testing Project Submission";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectSubmissionCreativeTestingAccess == true);
                    break;
                case "project-submission-local-perceptual":
                    reportName = "Local Perceptual Project Submission";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectSubmissionLocalPerceptualAccess == true);
                    break;
                case "project-submission-omt":
                    reportName = "OMT Project Submission";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectSubmissionOMTAccess == true);
                    break;
                case "project-submission-talent-gps":
                    reportName = "Talent GPS Project Submission";
                    personnelList = Array.FindAll(personnelList, x => x.ProjectSubmissionTalentGPSAccess == true);
                    break;

                case "music-meeting-access":
                    reportName = "Music Meeting (Coming()";
                    personnelList = Array.FindAll(personnelList, x => x.PersonnelID == 0);
                    break;
                case "music-meeting-admin-access":
                    reportName = "Music Meeting (Admin)";
                    personnelList = Array.FindAll(personnelList, x => x.MusicMeetingSurveyAdmin == true);
                    break;
                case "triton-digital-access":
                    reportName = "Triton Digital Access";
                    personnelList = Array.FindAll(personnelList, x => x.TritonDigitalListeningAccess == true);
                    break;
                case "triton-digital-all-access":
                    reportName = "Triton Digital All Access";
                    personnelList = Array.FindAll(personnelList, x => x.TritonDigitalListeningAllAccess == true);
                    break;
                case "triton-digital-monthly-report":
                    reportName = "Triton Digital Monthly Report";
                    personnelList = Array.FindAll(personnelList, x => x.TritonDigitalListeningMonthlyReport == true);
                    break;
                case "triton-digital-yoy-report":
                    reportName = "Triton Digital YoY Report";
                    personnelList = Array.FindAll(personnelList, x => x.TritonDigitalListeningYOYAllAccess == true);
                    break;
                case "triton-weekly-digital-report-email":
                    reportName = "Triton Digital Weekly Report Email";
                    personnelList = Array.FindAll(personnelList, x => x.TritonWeeklyDigitalReportEmail == true);
                    break;
                case "triton-weekly-digital-report-email-all-access":
                    reportName = "Triton Digital Weekly Report Email (All Access)";
                    personnelList = Array.FindAll(personnelList, x => x.TritonWeeklyDigitalReportAllAccessEmail == true);
                    break;
                case "worksheet-three-minute-access":
                    reportName = "3M Worksheet";
                    personnelList = Array.FindAll(personnelList, x => x.Worksheet3MinuteAccess == true);
                    break;                
                





                default:
                    reportName = "Can't Find Report Type";
                    personnelList = Array.FindAll(personnelList, x => x.PersonnelID == 0);
                    break;
            }

            return personnelList;

        }
        public static Personnel[] ConnectAppPermissions(int cmmAppID, bool removeCMMEmployees = false)
        {

            Personnel[] personnelList = CompleteList();

            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];
                personnel.ValidRecord = false;

                //if they have a network login, we'll assume that have some permission
                if (!string.IsNullOrEmpty(personnel.NetworkLogin))
                {
                    personnel.ValidRecord = true;
                }

                //if they have global access
                if (personnel.GlobalAccess)
                {
                    personnel.ValidRecord = true;
                }
            }

            //now loop through each app
            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];
                bool hasAccess = false;

                switch (cmmAppID)
                {
                    case 21: //QH Chart
                        hasAccess = CMM.QHChartBuilder.Connect.Access(personnel);
                        break;                   
                }

                if (hasAccess)
                {
                    personnel.ValidRecord = hasAccess;
                }
            }

            personnelList = Array.FindAll(personnelList, x => x.ValidRecord == true);

            //if we want to remove cmm employees
            if (removeCMMEmployees)
            {
                personnelList = Array.FindAll(personnelList, x => x.CMMEmployee == false);
            }


            return personnelList;

        }

        public static Personnel[] ListByJobTitle(string jobTitleName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-list-by-job-title");
                data.AddParam("@JobTitleName", jobTitleName);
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


        public int DELETE_AllAccesType()
        {                     
            if ((this.AllAccess) | (this.GlobalAccess))
            {
               return 1;
            }

            return 0;
        }

    

        public class PTOSummary
        {
            public int NumDays = 0;
             public string Type = "";
            public string FullHalf = "";
             public string Date = "";
            public int PersonnelPTOID = 0;
            public int PersonnelID = 0;

            public PTOSummary() { }
        }

      

       

        public static PTOSummary[] GetPTOHistory(int personnelID, int year)
        {


            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel.PTOSummary[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "PTO_Process";
                data.AddParam("@Type", "pto-personnel-history");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@Year", year);
                dt = data.GetData(true, "GetHistsory");
                theList = new Personnel.PTOSummary[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Personnel.PTOSummary();
                    theList[counter].Type = DatabaseConnect.DataRowField(row, "PTO_Type", "GetPTOInformation.Load");
                    theList[counter].FullHalf = DatabaseConnect.DataRowField(row, "PTO_Full_Half", "GetPTOInformation.Load");
                    theList[counter].Date = Functions.cmm_date(DatabaseConnect.DataRowField(row, "PTO_Date", "GetPTOInformation.Load"));
                    theList[counter].PersonnelPTOID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Personnel_PTO_ID", "GetPTOInformation.Load"));
                    theList[counter].PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "GetPTOInformation.Load"));
                    
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Personnel.GetPTOInformation()", Functions.WebsiteRootLocation());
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

        public static Personnel[] DuplicateEmailList()
        {
            //DJR 9.16.18
            //this will get a list of all the duplicate emails in the intranet

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = new Personnel[0];
            int counter = 0;
            string localFunction = "Personnel.DuplicateEmailList";
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-duplicate-email-list");
                dt = data.GetData(true, localFunction);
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
        public static Personnel[] NoEmailList()
        {
            //DJR 9.16.18
            //this will get a list of all the personnel records on the intranet that don't have emails

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = new Personnel[0];
            int counter = 0;
            string localFunction = "Personnel.NoEmailList";
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-no-email-list");
                dt = data.GetData(true, localFunction);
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


        public static string Favorites()
        {
            int _userID = Functions.IntranetUserID();
            string _pageURL = Functions.ServerVariable("URL");
            string _html = "";
            string _URL = "";
            string _pageFile = "";
            string _queryString = HttpContext.Current.Server.UrlEncode(Functions.ServerVariable("QUERY_STRING"));
            string _linkName = "";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            string pageFile = Functions.ServerVariable("URL");
            string host = Functions.ServerVariable("HTTP_HOST");
            string fullPage = "http://" + host + pageFile;
            fullPage = Functions.cmm_replace(fullPage, Functions.WebsiteRootLocation(), "");
            CMM.AdminPages page = new CMM.AdminPages(fullPage,0);


            _html += "<a class=\"dropdown-item pointer\" onClick=\"myIntranetAdd('prompt','intranetPage'," + page.PageID + ", '" + _queryString + "')\">Add As Favorite</a>";
            _html += "<a class=\"dropdown-item pointer\" href=\"" + Functions.WebsiteRootLocation() + "myintranet/myintranet-main.aspx\">MyFavorites - Home Page</a>";
            _html += "<a class=\"dropdown-item\" href=\"#\">----------</a>";

            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-favorite-list");
                data.AddParam("@PersonnelID", _userID.ToString());
                dt = data.GetData(true, "Personnel.Favorites");

                foreach (DataRow row in dt.Rows)
                {
                    _pageURL = Functions.cmm_cstr(row["PageUrl"]);
                    _pageFile = Functions.cmm_cstr(row["PageFile"]);
                    _queryString = Functions.cmm_cstr(row["QueryString"]);
                    _linkName = Functions.cmm_cstr(row["LinkName"]);
                    

                    if (_pageURL == "")
                    {
                        _URL = Functions.WebsiteRootLocation() + _pageFile;
                    }
                    else
                    {
                        _URL = _pageURL;
                    }
					
                    if (_queryString != "")
                    {
                        _URL += "?" + _queryString;
                    }

                    _html += "<a class=\"dropdwon-item\" href=\"" + _URL + "\">" + _linkName + "</a>";
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Personnel.Favorites", Functions.WebsiteRootLocation());
                log.AddNote("PersonnelID", _userID.ToString());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

	
            return _html;
	    }

        public static string FavoritesNew()
        {
            int _userID = Functions.IntranetUserID();
            string _pageURL = Functions.ServerVariable("URL");
            string _html = "";
            string _URL = "";
            string _pageFile = "";
            string _queryString = HttpContext.Current.Server.UrlEncode(Functions.ServerVariable("QUERY_STRING"));
            string _linkName = "";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            string pageFile = Functions.ServerVariable("URL");
            string host = Functions.ServerVariable("HTTP_HOST");
            string fullPage = "http://" + host + pageFile;
            fullPage = Functions.cmm_replace(fullPage, Functions.WebsiteRootLocation(), "");
            CMM.AdminPages page = new CMM.AdminPages(fullPage, 0);

      
            _html += "<a class=\"pointer dropdown-item\" onClick=\"myIntranetAdd('prompt','intranetPage'," + page.PageID + ", '" + _queryString + "')\">Add As Favorite</a>";
            _html += "<a class=\"pointer dropdown-item\" href=\"" + Functions.WebsiteRootLocation() + "myintranet/myintranet-index.aspx\">MyFavorites - Home Page</a>";
         
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-favorite-list");
                data.AddParam("@PersonnelID", _userID.ToString());
                dt = data.GetData(true, "Personnel.Favorites");

                foreach (DataRow row in dt.Rows)
                {
                    _pageURL = Functions.cmm_cstr(row["PageUrl"]);
                    _pageFile = Functions.cmm_cstr(row["PageFile"]);
                    _queryString = Functions.cmm_cstr(row["QueryString"]);
                    _linkName = Functions.cmm_cstr(row["LinkName"]);


                    if (_pageURL == "")
                    {
                        _URL = Functions.WebsiteRootLocation() + _pageFile;
                    }
                    else
                    {
                        _URL = _pageURL;
                    }

                    if (_queryString != "")
                    {
                        _URL += "?" + _queryString;
                    }

                    _html += "<a class=\"pointer dropdown-item\" href=\"" + _URL + "\">" + _linkName + "</a>";
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Personnel.Favorites", Functions.WebsiteRootLocation());
                log.AddNote("PersonnelID", _userID.ToString());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


       

            return _html;
        }

        public static string LoadByLogin(object username, object password)
        {
            String domainAndUsername =  "usa\\" + username;
            DirectoryEntry entry = new DirectoryEntry("", domainAndUsername, password.ToString());
            DatabaseConnect data = new DatabaseConnect();
            int personnelID = 0;
            Personnel personnel = null;
            string jsonReturn = "";
            bool found = false;

            try
            {	//Bind to the native AdsObject to force authentication.			
                Object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);

                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();

                if (null == result)
                {
                    found = false;
                }
                else
                {
                    found = true;
                }

            }
            catch
            {
                found = false;
            }

            if (found)
            {
                try
                {
                    
                    data.StoredProcedure = "Personnel_Process";
                    data.AddParam("@Type", "personnel-networklogin-cmm");
                    data.AddParam("@NetworkLogin", username);
                    personnelID = Functions.cmm_cint(data.GetField("PersonnelID", true, "Personnel.LoadByLogin"));
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("Personnel.LoadByLogin", Functions.WebsiteRootLocation());
                    log.AddNote("username", username);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                if (personnelID > 0)
                {
                    personnel = new Personnel(personnelID);
                    personnel.NetworkLogin = Functions.cmm_replace(personnel.NetworkLogin, "usa\\", "");
                    jsonReturn = "{\"ok\": \"true\", \"data\": {\"username\": \"" + personnel.NetworkLogin + "\", \"name\": \"" + personnel.Name + "\"}}";
                }
                else
                {
                    jsonReturn = "{\"ok\": \"false\"}";
                }
            }
            else
            {
                jsonReturn = "{\"ok\": \"false\"}";
            }

        return jsonReturn;

            
        }
      

        public static string ResetPassword(string userName, string newPassword)
        {
            try
            {
                using (var context = new PrincipalContext(ContextType.Domain))
                {


                    using (var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, userName))
                    {

                        user.SetPassword(newPassword);
                    }
                }
            }        
            catch (Exception ex)
            {
                return ex.Message;
            }
           
            return "";
        }
        public static string LoadByLoginGetID(string username, string password, bool cmmEmployee)
        {
            String domainAndUsername = "usa\\" + username;

            DirectoryEntry entry = new DirectoryEntry("", domainAndUsername, password);
            DatabaseConnect data = new DatabaseConnect();
            int personnelID = 0;
            bool found = false;

            try
            {	//Bind to the native AdsObject to force authentication.			
                Object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);
                
                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();

                if (null == result)
                {
                    found = false;
                }
                else
                {
                    found = true;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("LoadByLoginGetID", Functions.WebsiteRootLocation());               
                log.AddNote("Error", ex.Message);
                log.AddNote("UserName", username);
                log.AddNote("CMM",  cmmEmployee.ToString());
                log.sendEmail = false;
                log.ErrorLog();
                
                found = false;
            }
       
            if (found)
            {
                try
                {
                    
                    
                    data.StoredProcedure = "Personnel_Process";
                    data.AddParam("@Type", "personnel-networklogin");
                    data.AddParam("@NetworkLogin", domainAndUsername);
                    personnelID = Functions.cmm_cint(data.GetField("PersonnelID", true, "Personnel.LoadByLogin"));
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("Personnel.LoadByLogin", Functions.WebsiteRootLocation());
                    log.AddNote("username", username);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }


                if (personnelID > 0)
                {
                    Personnel tempPersonnel = new CMM.Personnel(personnelID);

                    if (cmmEmployee)
                    {
                        if (tempPersonnel.CMMEmployee)
                        {
                            return personnelID.ToString();
                        }
                        else
                        {
                            return  "error";
                        }
                    }
                    else
                    {
                        if (tempPersonnel.PersonnelID > 0)
                        {
                            return personnelID.ToString();
                        }
                        else
                        {
                            return  "error";
                        }
                    }
                   
                }
                else
                {
                    return "error";
                }

            }
            else
            {
                return "error";
            }
        }

        public static int LoadByContractorLogin(object username, object password)
        {
            DatabaseConnect data = new DatabaseConnect();
            int personnelID = 0;

            try
            {
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-contractor-login");
                data.AddParam("@UserName", username);
                data.AddParam("@Password", password);
                personnelID = Functions.cmm_cint(data.GetField("PersonnelID", true, "Personnel.LoadByLogin"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Personnel.LoadByLogin", Functions.WebsiteRootLocation());
                log.AddNote("username", username);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return personnelID;
            
        }







        public static Personnel.EmailPermission[] GetEmailRequestList(int personnelID)
         {
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             Personnel.EmailPermission[] theList = null;
             int counter = 0;

             try
             {
                 
                 data.StoredProcedure = "Personnel_Process";
                 data.AddParam("@Type", "personnel-email-request-list");
                 data.AddParam("@PersonnelID", personnelID);
                 dt = data.GetData(true, "Personnel.GetEmailRequestList");
                 theList = new Personnel.EmailPermission[dt.Rows.Count];

                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new Personnel.EmailPermission();
                     theList[counter].LoadRecord(row);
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
         public static Personnel.SurveyPanelList[] SurveyPanelPermissionList(int personnelID)
         {
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
             Personnel.SurveyPanelList[] theList = null;
             int counter = 0;
             CMM.Personnel personnel = new CMM.Personnel(personnelID);

             try
             {
                 
                 data.StoredProcedure = "Personnel_Process";
                 data.AddParam("@Type", "personnel-surveypanel-permissions-list");
                 data.AddParam("@PersonnelID", personnelID);
                 data.AddParam("@AllAccess", Functions.CBoolToNumber(personnel.CMMEmployee));
                 dt = data.GetData(true, "Personnel.GetSurveyPanelList");
                 theList = new Personnel.SurveyPanelList[dt.Rows.Count];

                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new Personnel.SurveyPanelList();
                     theList[counter].LoadRecord(row);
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
         
        public static Personnel[] ModeratorList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;          
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-moderator-list");
                dt = data.GetData(true, "Personnel.ModeratorList");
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

        public static Personnel[] ProjectManagerList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-project-manager-list");
                dt = data.GetData(true, "Personnel.ProjectManagerList");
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
        public static Alerts.AlertUserSettingLog[] MyAlertLog(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Alerts.AlertUserSettingLog[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-myalert-log");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, "Personnel.MyAlertLog");
                theList = new Alerts.AlertUserSettingLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Alerts.AlertUserSettingLog();
                    theList[counter].LoadRecord(row, "Personnel.MyAlertLog");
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

         
         public static AdminPages.VisitLog[] WebPageVisitLog(int personnelID)
         {
             DatabaseConnect data = new DatabaseConnect();
             DataTable dt = null;
            AdminPages.VisitLog[] theList = null;
             int counter = 0;
            string localFunction = "Personnel.WebPageVisitLog";

             try
             {
                 
                 data.StoredProcedure = "Personnel_Process";
                 data.AddParam("@Type", "personnel-connect-webpage-log");
                 data.AddParam("@PersonnelID", personnelID);
                 dt = data.GetData(true, localFunction);
                 theList = new AdminPages.VisitLog[dt.Rows.Count];

                 foreach (DataRow row in dt.Rows)
                 {
                     theList[counter] = new AdminPages.VisitLog();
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
        #endregion


      
        /******************************************************************************************************/
        /******************************************************************************************************/
        /******************************************************************************************************/
        /******************************************************************************************************/
        public class EmailPermission
        {
            private int MasterTableID = 179;

            public int EmailPermissionID = 0;
            public int EmailRequestID = 0;
            public int PersonnelID = 0;

            public EmailPermission() { }
            public EmailPermission(int emailPermissionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                if (emailPermissionID > 0)
                {
                    try
                    {

                        data.StoredProcedure = "AdminEmailRequests_Processes";
                        data.AddParam("@Type", "emailrequest-personnel-information");
                        data.AddParam("@EmailPermissionID", emailPermissionID);
                        dt = data.GetData(true, "EmailRequestList.LoadData");

                        foreach (DataRow row in dt.Rows)
                        {
                            this.LoadRecord(row);
                            break;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("EmailRequestList.LoadData", Functions.WebsiteRootLocation());
                        log.AddNote("EmailPermissionID", emailPermissionID.ToString());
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

            }
            public void LoadRecord(DataRow row)
            {

                try
                {
                    this.EmailPermissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailPermissionID", "EmailRequestList.LoadData"));
                    this.EmailRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailRequestID", "EmailRequestList.LoadData"));

                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "EmailRequestList.LoadData"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("EmailRequestList.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {                
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.EmailPermissionID, fieldValue);                
            }


            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                
                try
                {

                    data.StoredProcedure = "AdminEmailRequests_Processes";
                    data.AddParam("@Type", "emailrequest-personnel-add");
                    data.AddParam("@EmailRequestID", this.EmailRequestID);
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.EmailPermissionID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("Personnel.EmailRequestList.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    data.Dispose();
                    return CMM.JSON.jsonWrite(false, ex.Message);
                }
                finally
                {
                    data.Dispose();
                }
                return CMM.JSON.jsonWrite(true, "success");
            }

             public string Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());


                return CMM.JSON.jsonWrite(true, "success");
            }

            public static Personnel.EmailPermission[] AffectedByPersonnel(int personnelID = 0)
            {
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                Personnel.EmailPermission[] theList = null;
                int counter = 0;
                string localFunction = "Personnel.EmailPermission.AffectedByPersonnel";
                try
                {
                    data.StoredProcedure = "AdminEmailRequests_Processes";
                    data.AddParam("@type", "emailrequest-affected-by-personnel");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, localFunction);
                    theList = new Personnel.EmailPermission[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.EmailPermission();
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
                    data.Dispose();
                    dt.Dispose();
                }

                return theList;
            }

        }
        public class SurveyPanelList
        {

            public int PersonnelSurveyPanelPermissionID = 0;
            public int SurveyPanelID = 0;
            public int PersonnelID = 0;

            public SurveyPanelList() { }
            public SurveyPanelList(int personnelSurveyPanelPermissionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                if (personnelSurveyPanelPermissionID > 0)
                {
                    try
                    {
                        data.StoredProcedure = "Personnel_Process";
                        data.AddParam("@Type", "personnel-surveypanel-information");
                        data.AddParam("@PersonnelSurveyPanelPermissionID", personnelSurveyPanelPermissionID);
                        dt = data.GetData(true, "SurveyPanelList.LoadData");

                        foreach (DataRow row in dt.Rows)
                        {
                            this.LoadRecord(row);
                            break;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("SurveyPanelList.LoadData", Functions.WebsiteRootLocation());
                        log.AddNote("PersonnelSurveyPanelPermissionID", personnelSurveyPanelPermissionID.ToString());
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
            }
            public void LoadRecord(DataRow row)
            {

                try
                {
                    this.PersonnelSurveyPanelPermissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelSurveyPanelPermissionID", "SurveyPanelList.LoadData"));
                    this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "SurveyPanelList.LoadData"));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "SurveyPanelList.LoadData"));

                }
                catch (Exception ex)
                {
                    Log log = new Log("SurveyPanelList.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }
              
       

        public class PersonnelJobs
        {
            private const int MasterTableID = 181;

            public const int JOB_TITLE_BUILDER = 134;
            public const int JOB_TITLE_LOG_SCHEDULER = 131;
            public const int JOB_TITLE_PROGRAM_DIRECTOR = 119;
            public const int JOB_TITLE_SVPP = 50;
            public const int JOB_TITLE_EVPP = 10;

            /******************************************************************************************************/
            public int PersonnelJobID = 0;
            public int PersonnelID = 0;
            public int JobTitleID = 0;
            public int StationID = 0;
            public int FormatID = 0;
            public int MarketID = 0;
            //dion_delete 6.10.26 public int IHeartProgrammingTypeID = 0;
            public int CriticalMassMediaAppID = 0;
            public int ProjectID = 0;
            public int ConsolidatedReportID = 0;

            public bool InValidEntry = false;

            //non-db
            public CMM.Personnel Personnel = null;

            /******************************************************************************************************/

            /******************************************************************************************************/
            public PersonnelJobs() { }
            public PersonnelJobs(int personnelJobID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "stationpersonnel-information");
                    data.AddParam("@PersonnelJobID", personnelJobID);
                    dt = data.GetData(true, "StationPersonnel()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("StationPersonnel()", Functions.WebsiteRootLocation());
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
                try
                {
                    this.PersonnelJobID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelJobID"));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                    this.JobTitleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "JobTitleID"));
                    this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID"));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                    this.ConsolidatedReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedReportID"));
                    this.InValidEntry = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "InValidEntry"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("PersonnelJobs.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(PersonnelJobs.MasterTableID, fieldName, this.PersonnelJobID, fieldValue, trackChanges);
            }
            public static string Update(int personnelJobID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                PersonnelJobs personnelJob = new PersonnelJobs(personnelJobID);
                personnelJob.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public void Remove()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "stationpersonnel-remove");
                    data.AddParam("@PersonnelJobID", this.PersonnelJobID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    Log log = new Log("StationPersonnel.Delete()", Functions.WebsiteRootLocation());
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
            public static string Remove(int personnelJobID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "stationpersonnel-remove");
                    data.AddParam("@PersonnelJobID", personnelJobID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    Log log = new Log("StationPersonnel.Delete()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                return CMM.JSON.jsonWrite(true, "success");

            }
            public static string Remove(string personnelJobIDList)
            {
                string[] listArray = Functions.Split(personnelJobIDList);
                for (int counter = 0; counter < listArray.Length; counter++)
                {
                    int personnelJobID = Functions.cmm_cint(listArray[counter]);
                    if (personnelJobID > 0)
                    {
                        Remove(personnelJobID);
                    }
                }
                return CMM.JSON.jsonWrite(true, "success");
            }
            public static string Add()
            {
                int stationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
                int marketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));
                int formatID = CMM.Functions.cmm_cint(CMM.Functions.FormData("FormatID"));
                int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
                int consolidatedReportID  = CMM.Functions.cmm_cint(CMM.Functions.FormData("ConsolidatedReportID"));
                int criticalMassMediaAppID = CMM.Functions.cmm_cint(CMM.Functions.FormData("CriticalMassMediaAppID"));
                int iHeartProgrammingTypeID = CMM.Functions.cmm_cint(CMM.Functions.FormData("IHeartProgrammingTypeID"));
                int personnelID = CMM.Functions.cmm_cint(CMM.Functions.FormData("PersonnelID"));
                int jobTitleID = CMM.Functions.cmm_cint(CMM.Functions.FormData("JobTitleID"));
             
                if (personnelID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem finding the user");
                }

                if (jobTitleID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a title");
                }

                if ((stationID == 0) && (formatID == 0) && (marketID == 0) && (projectID == 0) && (criticalMassMediaAppID == 0) && (iHeartProgrammingTypeID == 0) && (consolidatedReportID == 0))
                {
                    return CMM.JSON.jsonWrite(false, "Please select an option from the drop down box");
                }


                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "stationpersonnel-add");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@MarketID", marketID);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@PersonnelID", personnelID);
                    data.AddParam("@JobTitleID", jobTitleID);
                    data.AddParam("@ProjectID", projectID);
                    data.AddParam("@ConsolidatedReportID", consolidatedReportID);
                    data.AddParam("@CriticalMassMediaAppID", criticalMassMediaAppID);
                    data.AddParam("@iHeartProgrammingTypeID", iHeartProgrammingTypeID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    Log log = new Log("StationPersonnel.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
                return CMM.JSON.jsonWrite(true, "success");

            }
            /******************************************************************************************************/

            /******************************************************************************************************/
            public static Personnel.PersonnelJobs[] AllJobListByStation(int stationID)
            {
               
                Personnel.PersonnelJobs[] personnelJobList = null;
                CMM.Station station = new CMM.Station(stationID);

                CMM.Personnel.PersonnelJobs[] stationList = CMM.Personnel.PersonnelJobs.JobListByStation(stationID);
                CMM.Personnel.PersonnelJobs[] formatList = CMM.Personnel.PersonnelJobs.JobListByFormat(station.FormatID);
                CMM.Personnel.PersonnelJobs[] marketList = CMM.Personnel.PersonnelJobs.JobListByMarket(station.MarketID);

                personnelJobList = new PersonnelJobs[stationList.Length + formatList.Length + marketList.Length];
                int recordCounter = 0;

                for (int counter = 0; counter < stationList.Length; counter++)
                {
                    personnelJobList[recordCounter] = stationList[counter];
                    recordCounter++;
                }

                for (int counter = 0; counter < formatList.Length; counter++)
                {
                    personnelJobList[recordCounter] = formatList[counter];
                    recordCounter++;
                }

                for (int counter = 0; counter < marketList.Length; counter++)
                {
                    personnelJobList[recordCounter] = marketList[counter];
                    recordCounter++;
                }

                return personnelJobList;
            }

            public static Personnel.PersonnelJobs[] JobListByPersonnel(int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-personnelid");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, "Personnel.JobListByPersonnel");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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

            public static Market[] MarketListbyFormat(int personnelID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Market[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "user-market-list-based-on-format-permissions");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, "Personnel.JobListByPersonnel");
                    theList = new Market[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Market();
                        theList[counter].LoadRecord(row);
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

            public static Personnel.PersonnelJobs[] JobListByPersonnelByApp(int personnelID, int criticalMassMediaAppID)
            {
                CMM.Personnel.PersonnelJobs[] jobTitleList = JobListByPersonnel(personnelID);
                jobTitleList = Array.FindAll(jobTitleList, x => x.CriticalMassMediaAppID == criticalMassMediaAppID);
                return jobTitleList;

            }
            public static Personnel.PersonnelJobs[] JobListByStation(int stationID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-stationid");
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, "Personnel.JobListByStation");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel.PersonnelJobs[] CompleteList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-complete");
                    dt = data.GetData(true, "Personnel.CompleteList");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel.PersonnelJobs[] JobListByFormat(int formatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-formatid");
                    data.AddParam("@FormatID", formatID);
                    dt = data.GetData(true, "Personnel.JobListByFormat");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel.PersonnelJobs[] JobListByMarket(int marketID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-marketid");
                    data.AddParam("@MarketID", marketID);
                    dt = data.GetData(true, "Personnel.JobListByMarket");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel.PersonnelJobs[] JobListByJobTitle(int jobTitleID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-jobtitleid");
                    data.AddParam("@JobTitleID", jobTitleID);
                    dt = data.GetData(true, "Personnel.JobListByJobTitle");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel.PersonnelJobs[] AffectedByStation(int stationID = 0)
            {
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;
                string localFunction = "Personnel.PersonnelJobs.AffectedByStation";
                try
                {
                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@type", "job-list-affected-by-station");
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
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
                    data.Dispose();
                    dt.Dispose();
                }

                return theList;
            }
            public static Personnel.PersonnelJobs[] AffectedByPersonnel(int personnelID = 0)
            {
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;
                string localFunction = "Personnel.PersonnelJobs.AffectedByPersonnel";
                try
                {
                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@type", "job-list-affected-by-personnel");
                    data.AddParam("@PersonnelID", personnelID);
                    dt = data.GetData(true, localFunction);
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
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
                    data.Dispose();
                    dt.Dispose();
                }

                return theList;
            }
            
            public static Personnel.PersonnelJobs[] DuplicateRecords ()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel.PersonnelJobs[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "JobTitle_Process";
                    data.AddParam("@Type", "job-title-personnel-duplicate-list");
                    dt = data.GetData(true, "Personnel.DuplicateRecords");
                    theList = new Personnel.PersonnelJobs[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel.PersonnelJobs();
                        theList[counter].LoadRecord(row);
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
            public static Personnel[] UniqueUsersByJobTitle(int jobTitleID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "job-list-by-jobtitleid-unique-users");
                    data.AddParam("@JobTitleID", jobTitleID);
                    dt = data.GetData(true, "Personnel.JobListByJobTitle");
                    theList = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel();
                        theList[counter].LoadRecord(row);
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

            public static Personnel[] UserListWithNetworkLogin()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] theList = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "personnel-list-with-netork-login");
                    dt = data.GetData(true, "Personnel.UserListWithNetworkLogin");
                    theList = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Personnel();
                        theList[counter].LoadRecord(row);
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
            public static string StationPersonnelListByJobTitleMultiple(int stationID, int formatID, int marketID, string jobTitle)
            {

                string[] jobTitleArray = Functions.Split(jobTitle, ",");
                string finalList = "";

                for (int counter = 0; counter < jobTitleArray.Length; counter++)
                {
                    string tempJobTitle = Functions.cmm_cstr(jobTitleArray[counter]);
                    string findUser = "";
                    if (!string.IsNullOrEmpty(tempJobTitle))
                    {
                        findUser = StationPersonnelListByJobTitle(stationID, formatID, marketID, tempJobTitle);
                        if ((!string.IsNullOrEmpty(findUser) && (findUser != finalList)))
                        {
                            if (!string.IsNullOrEmpty(finalList))
                            {
                                finalList += ",";
                            }

                            finalList += findUser;
                        }
                    }

                }

                return finalList;
            }
            public static string StationPersonnelListByJobTitle(int stationID, int formatID, int marketID, string jobTitle, string listType = "")
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string contactList = "";

                try
                {

                    data.StoredProcedure = "PersonnelJob_Process";
                    data.AddParam("@Type", "stationpersonnel-jobtitle");
                    data.AddParam("@StationID", stationID);
                    data.AddParam("@MarketID", marketID);
                    data.AddParam("@FormatID", formatID);
                    data.AddParam("@JobTitle", jobTitle);
                    dt = data.GetData(true, "Station.StationPersonnelList");
                    foreach (DataRow row in dt.Rows)
                    {
                        int personnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "Station.StationPersonnelListByJobTitle"));
                        string personnelName = DatabaseConnect.DataRowField(row, "Name", "Station.StationPersonnelListByJobTitle");
                        string personnelEmail = DatabaseConnect.DataRowField(row, "Email", "Station.StationPersonnelListByJobTitle");

                        if (!string.IsNullOrEmpty(contactList))
                        {
                            contactList += ";";
                        }

                        switch (listType)
                        {
                            case "link":
                                contactList += CMM.Links.Personnel(personnelID, personnelName);
                                break;
                            case "email":
                                contactList += personnelEmail;
                                break;
                            case "id":
                                contactList += personnelID;
                                break;
                            default:
                                contactList += personnelName;
                                break;

                        }
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Station.StationPersonnelListByJobTitle", Functions.WebsiteRootLocation());
                    log.AddNote("StationID", stationID);
                    log.AddNote("JobTitle", jobTitle);
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                    data.Dispose();
                }

                return contactList;
            }         

            public static Personnel[] StationPersonnelListByJobTitleAsPersonnelList(int stationID, int formatID, int marketID, string jobTitle)
            {
                string personnelIDList = StationPersonnelListByJobTitle(stationID, formatID, marketID, jobTitle, "id");
                string[] personnelArray = Functions.Split(personnelIDList, ";");

                CMM.Personnel[] personneList = new Personnel[personnelArray.Length];

               for (int counter = 0; counter < personneList.Length; counter++)
                {
                    personneList[counter] = new Personnel();
                    personneList[counter].ValidRecord = false;

                }

               for (int counter = 0; counter < personnelArray.Length; counter++)
                {
                    int personnelID = Functions.cmm_cint(personnelArray[counter]);
                   
                    if (personnelID > 0)
                    {
                        personneList[counter] = new Personnel(personnelID);
                        personneList[counter].ValidRecord = true;
                    }
                }

                personneList = Array.FindAll(personneList, x => x.ValidRecord == true);

                return personneList;
            }
            /******************************************************************************************************/

        }
        /******************************************************************************************************/

        
    }

   
}
