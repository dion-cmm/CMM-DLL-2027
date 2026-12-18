using GrapeCity.Documents.DX.Direct3D11;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Text;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;

namespace CMM
{

    public class Project
    {
        #region        
        public const int MasterTableID = 1;
        //------------------------------------------------------------------------------------------------//

        public int ProjectID = 0;
        public int SalesOrderID = 0;
        public string ProjectName = "";
        public string HookDueDate = null;
        public string ReportDueDate = null;
        public string HookEnteredDate = null;
        public int ProjectedConversions = 0;
        public int TotalConversions = 0;
        public string ReportPostedDate = null;
        public int CreateFormatID = 0;
        public string AddedBy = "";
        public string DateAdded = null;
        public Boolean ProjectTracker_Show = false;
        public string ProjectTracker_Last_Update = null;
        public string RawDataProcessedDate = "";
        public bool RawDataIgnore = false;
        public string StationReviewKeyFindings = ""; //2.8.26
        public string StationReviewMusicHeadlines = ""; //2.8.26


        public bool HideActionPlan = false;
        public bool ActionPlanTurnOffAlerts = false;
        public string ActionPlanAlertEmailSent1 = "";
        public string ActionPlanAlertEmailSent2 = "";
        public string ActionPlanAlertEmailSent3 = "";
        public string ActionPlanAlertEmailSent4 = "";

        public bool IgnoreTestCheck = false;    //This is used when the report is run to see if there are any tests missing
        public SalesOrder salesOrder = null; //*DION - check this....there is one With SAlesOrderInfromarion already
        public string SalesOrderName = "";
        public string CurrentWorkFlowPath = "";
        public int QuintileSetupID = 0;
        //dion_delette public int ProjectTSLDQCount = 0; //track TSL DQas  fld 8321
        public string DateEmailClearedFromData = ""; //8192 - 4.2.22
        //Computed Fields
        public bool ValuesComputed = false;
        public double LateHookCost = 0;
        public int PhoneRemainingConversions = 0;
        public int WebRemainingConversions = 0;
        public double PhoneCost = 0;
        public double PhoneActualCost = 0;
        public double WebCost = 0;
        public double WebActualCost = 0;
        public double TotalCost = 0;
        public double TotalActualCost = 0;
        public double TotalActualFieldingCost = 0;
        public double PhoneCurrentCPH = 0;
        public int TotalSample = 0;
        public string CreatedFormat = "";
        public string CreatedStation = "";
        public bool HideInWorkFlow = false;
        public string StationReviewCompleted = "";
        public int StationReviewProjectStatusTypeID = 0;
        public string StationReviewDueDate = "";
        public int StationReviewCompletedBy = 0;
        public int StationReviewTypeID = 0;
        public bool ConvertedToNewSurveyBuilder = false;

        public bool CheckForCookie = false;
        public bool IsStealthProject = false; //5.23.22 - fld 8248 - per Eliz F
        public string StealthProjectNotes = ""; //5.23.22 - fld 8250- per Eliz F

        //connect files
        public string SummaryReportFile = "";
        public string SummaryReportFileLink = "";
        public bool summaryReportFileExists = false;
        public string PerceptualReportFile = "";
        public string PerceptualReportFileLink = "";
        public bool perceptualReportFileExists = false;


        //special survey panel options
        public string DynataCode = ""; //7385


        //used for copying surveys (bulk copy callout)
        public int CopySurveyID = 0;
        public string CopySurveyName = "";


        public string ContractLaborNotes = "";
        public double ContractLaborCost = 0;
        //dion_delete    public int SurveyVersion = 0;
        public int SurveyStyleID = 1; //default

        //quintiles - 11.6.19
        public string QuintileColoringDate = "";
        public string QuintileColoringBy = "";
        public string QuintileColoringType = "";
        public int QuintileYearSetupID = 0;


        //ConnectTest
        public string Description = "";
        public string TestDate = null;
        public int RevisionNumber = 0;
        public string LastRevisionDate = null;
        public bool ReleaseData = false;
        public string ReleaseDate = "";
        public bool PreReleaseData = false; //8297
        public bool AllowForConsolidatedReports = false;
        public int NumSongs = 0;
        public int NumRespondents = 0;
        public bool HideFromList = false;
        public int ProjectTypeID = 0;
        public int StationID = 0;
        public string StationCalls = "";
        public int MarketID = 0;

        public int DialDefaultChartSize = 700; //this is used for the dial testing during Presentation

        public string ReleaseToConnectMessage = "";

        public string ConsolidatedPushMessage = "";


        public string BreakoutDataFileUploaded = "";
        public string BreakoutDataFileMessage = "";

        public string SpinsReportRequest = "";
        public bool SpinsReportPriority = false;

        //SURVEY Fields
        public string SurveyRandomCode = "";
        public int RewardValue = 0;

        public string SurveyStartDate = "";
        public string SurveyEndDate = "";
        public int SurveyProgressBarLevel = 0;  //5.1.19 - FID 5609
        public int SurveyBrandingID = 0; //5919 - 7/19/19
        public string ProjectLogo = ""; //5958
        public string SurveyCompleted = null;
        public int SurveyLength = 0;
        public bool SurveyCenterLogo = false; //9662
        public bool AllowBilingual = false;
        public int Language = 0;
        public int StyleSheetTypeID = 0;
        public int MasterSurveyID = 0;
        public int Stats_NumStarts = 0;
        public int Stats_WebCompletes = 0;
        public int Stats_DNQs = 0;
        public string Stats_LastUpdated = null;
        public string SurveyBuiltBy = "";
        public string CustomSurveyEntryPage = ""; //Added 3.6.2020 - FID:  6667

        public string VerbatimCodingBy = ""; //Added 6.14.18 - Denis  (Field ID 4060)
        public string VerbatimCodingCompleteDate = "";
        public string DataProcessingCompleteDate = "";
        public string DataProcessingBy = ""; //Added 6.14.18 - Denis (Field ID 4061)
        public string ReportCreatedBy = ""; //Added 6.14.18 - Denis (Field ID 4063)
        public string ReportCreatedDate = ""; //Added 6.14.18 - Denis (Field ID 4064)
        public string SoftLaunchDate = ""; //Added 6.14.18 - Denis (Field ID 4062) 



        //custom consolidated
        public string CustomConsolidatedProjectsUsed = ""; //fid: 6330 - 11.23.19

        public QuotaGroup[] Quotas = null;
        public Filters[] Filters = null;
        public ResponseList[] ResponseList = null;
        public SurveyQuestion[] SurveyQuestions = null;
        public CustomParam[] CustomParams = null;
        public Messages[] Messages = null;
        public CustomMessages[] CustomMessages = null;
        public UserSurvey[] UserSurvey = null;
        public UserSurveyData[] UserData = null;
        public Test.TestData TestData = null;

        //Focus Group Options
        public bool FocusGroupScreenerProject = false;
        public bool FocusGroupQualifierProject = false;
        public bool FocusGroupMODGuide = false;
        public bool AllowMediaUpload = false; //7.27.20 FID 6981



        public int mediaSecs = 0;
        public bool hasMedia = false;
        public int ValidationErrors = 0;
        public int ValidationErrorsQuestions = 0;
        public int DefaultStartLanguage = Globals.LANGUAGE_ENGLISH;
        public double SurveyQuotaAlertThresholdPercentage = 17;
        //dion_delete  public string RedirectLink = "";
        //dion_delete public string RedirectLinkWindow = "_self";
        public string DateReportDue = null;

        public string ReportingDate = ""; //djr 11.8.18

        public string ExposureReportFormatSummary = ""; //used for the Exposure
        public bool DefaultRecord = false; //Exposure Report


        //

        //not db
        #region
        public bool FilterRecord = false;
        public bool ValidRecord = false;

        public int NumWalkThroughs
        {
            get
            {
                return GetNumWalkthroughs();
            }
            set
            { }
        }
        public int AvgDuration
        {
            get
            {
                return GetAvgDuration();
            }
            set
            { }
        }
        public int AvgCompletionTime
        {
            get
            {
                return GetAvgCompletionTime();
            }
            set
            { }
        }
        public int ModeCompletionTimeCount
        {
            get
            {
                // return GetModeCompletionTime();
                return 0;
            }
            set
            { }
        }
        public int ModeCompletionTime = 0;
        public int MinCompletionTimeCount
        {
            get
            {
                //  return GetMinCompletionTime();
                return 0;
            }
            set
            { }
        }
        public int MinCompletionTime = 0;
        public int TemplateSampleSize = 0;
        public int TemplateMarketID = 0;
        public string TemplateMarketName = "";
        public string TemplateFormatName = "";
        #endregion

        public int MinSurveyLength = 0;
        [DataMember]
        public bool Language_AllowChange = false;
        public int HoldRewardsHours = 0;
        public int EmailVersion = 0;
        public bool RDG_ClearData = false;
        public string RDG_CurrentStatus = "";
        public string RDG_TimeStarted = null;
        public string RDG_TimeEnded = null;
        public bool RDG_HookData = false;
        public int RDG_NumRecordsToProcess = 0;
        public int MasterTemplateSurveyID = 0;
        public bool MasterTemplateSurveyDone = false;
        public string WalkthroughNotes = "";
        public string Notes = "";


        //Ascribe data
        public string AscribeFileLastUpload = "";
        public bool AscribeAllowUpload = false;
        public string AscribeVerbatimProcessed = "";
        public int AscribeVerbatimNumRecords = 0;
        public string AscribeProjectFileUpload = "";


        //Analyst Processing Fields
        #region
        public bool NPGToolkitProcess = false;
        public bool NPGToolkitProcessSuccess = false;
        public string NPGToolKitProcessMessage = "";
        public string NPGToolkitProcessStartTime = "";


        public bool MusicLabProcess = false;
        public bool MusicLabProcessSuccess = false;
        public string MusicLabProcessMessage = "";
        //*delete    public string MusicLabProcessStartTime = ""; */
        public bool MusicLabDontProcess = false;


        public int AnalystFileID = 0;
        public string AnalystFileName = "";
        public bool AnalystFileProcessed = false;
        public string AnalystMessage = "";

        #endregion

        //dion_delete public bool ByPassIPX = false;
        public int HookLinkTypeID = 0;
        public string PDFHeader = "";

        //NON-DB Fields
        #region
        public string ProjectNameWithID = "";//non db-field
        public string ProjectNameFull = "";//non db-field

        #endregion
        //for filtering
        public bool ShowRecord = true;

        public int NumRecords = 0;

        public SalesOrder SalesOrderInformation = new SalesOrder();
        //  public CMM.Station StationInformation = new CMM.Station();


        //for rendering values
        #region
        CMM.AdminField[] adminFieldList = null; //dionx
        CMM.AdminTable AdminTable = null; //dionx
        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #endregion
        #region
        public Project()
        {

        }

        public Project(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-information");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "Project.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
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
        public Project(int projectID, string loadOptions = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-information");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, "Project.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            string[] listLoadOptions = Functions.Split(loadOptions, ",");

            for (int counter = 0; counter < listLoadOptions.Length; counter++)
            {
                string option = listLoadOptions[counter];

                switch (Functions.LowerCase(option))
                {
                    case "questionsonly":
                        this.LoadQuestions();
                        break;
                    case "questions":
                        this.LoadQuestions();
                        this.LoadResponseList();
                        break;
                    case "filters":
                        this.LoadFilters();
                        break;
                    case "quotas":
                        this.LoadQuotas();
                        break;
                    case "params":
                        this.LoadParams();
                        break;
                    case "messages":
                        this.LoadMessages();
                        break;
                    case "custommessages":
                        this.LoadCustomMessages();
                        break;
                    case "all":
                        this.LoadQuestions();
                        this.LoadFilters();
                        this.LoadResponseList();
                        this.LoadQuotas();
                        this.LoadParams();
                        this.LoadMessages();
                        this.LoadCustomMessages();  //sometimes hangs
                        break;



                }
            }
        }
        public void LoadRecord(DataRow row, string function = "")
        {
            try
            {
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.ProjectName = DatabaseConnect.DataRowField(row, "ProjectName");

                this.ProjectNameWithID = "P" + this.ProjectID;
                if (this.ProjectID == 0)
                {
                    this.ProjectNameFull = "N/A";
                }

                if (this.ProjectNameWithID != this.ProjectName)
                {
                    this.ProjectNameFull = this.ProjectNameWithID + " - " + this.ProjectName;
                }
                else
                {
                    this.ProjectNameFull = this.ProjectNameWithID;
                }


                this.HookDueDate = DatabaseConnect.DataRowField(row, "HookDueDate");
                this.ReportDueDate = DatabaseConnect.DataRowField(row, "ReportDueDate");
                this.HookEnteredDate = DatabaseConnect.DataRowField(row, "HookEnteredDate");
                this.ProjectedConversions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectedConversions"));
                this.TotalConversions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalConversions"));
                this.ReportPostedDate = DatabaseConnect.DataRowField(row, "ReportPostedDate");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.ProjectTracker_Show = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectTracker_Show"));
                this.ProjectTracker_Last_Update = DatabaseConnect.DataRowField(row, "ProjectTracker_Last_Update");
                this.StationReviewKeyFindings = DatabaseConnect.DataRowField(row, "StationReviewKeyFindings");
                this.StationReviewMusicHeadlines = DatabaseConnect.DataRowField(row, "StationReviewMusicHeadlines");

                this.DefaultStartLanguage = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DefaultStartLanguage"));
                this.CreatedFormat = DatabaseConnect.DataRowField(row, "CreatedFormat");
                this.CreatedStation = DatabaseConnect.DataRowField(row, "CreatedStation");
                this.CreateFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CreateFormatID"));
                this.AnalystFileProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AnalystFileProcessed"));

                this.ContractLaborNotes = DatabaseConnect.DataRowField(row, "ContractLaborNotes");
                this.ContractLaborCost = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ContractLaborCost"));
                this.SurveyStyleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyStyleID"));
                //dion_Delete this.SurveyVersion = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyVersion"));

                this.QuintileSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileSetupID"));
                //dion_delete this.ProjectTSLDQCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTSLDQCount"));
                this.IgnoreTestCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreTestCheck"));

                this.RawDataProcessedDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "RawDataProcessedDate"));
                this.RawDataIgnore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RawDataIgnore"));
                this.CurrentWorkFlowPath = DatabaseConnect.DataRowField(row, "CurrentWorkFlowPath");
                this.HideInWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkFlow"));
                this.StationReviewCompleted = DatabaseConnect.DataRowField(row, "StationReviewCompleted");
                this.StationReviewProjectStatusTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewProjectStatusTypeID"));
                this.StationReviewDueDate = DatabaseConnect.DataRowField(row, "StationReviewDueDate");
                this.StationReviewCompletedBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewCompletedBy"));
                this.StationReviewTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationReviewTypeID"));
                this.DynataCode = DatabaseConnect.DataRowField(row, "DynataCode");
                this.CheckForCookie = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CheckForCookie"));
                this.IsStealthProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsStealthProject"));
                this.StealthProjectNotes = DatabaseConnect.DataRowField(row, "StealthProjectNotes");
                this.ConvertedToNewSurveyBuilder  = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConvertedToNewSurveyBuilder"));

                this.DialDefaultChartSize = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialDefaultChartSize", function));
                //This is the TEST Fields
                this.Description = DatabaseConnect.DataRowField(row, "Description", function);
                this.TestDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "TestDate", function));
                this.RevisionNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RevisionNumber", function));
                this.LastRevisionDate = DatabaseConnect.DataRowField(row, "LastRevisionDate", function);
                this.ReleaseData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReleaseData", function));
                this.ReleaseDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ReleaseDate", function));
                this.PreReleaseData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PreReleaseData", function));
                this.AllowForConsolidatedReports = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForConsolidatedReports", function));
                this.NumSongs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumSongs", function));
                this.NumRespondents = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRespondents", function));
                this.HideFromList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromList", function));
                this.HideActionPlan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideActionPlan", function));
                this.ActionPlanTurnOffAlerts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActionPlanTurnOffAlerts", function));
                this.ActionPlanAlertEmailSent1 = DatabaseConnect.DataRowField(row, "ActionPlanAlertEmailSent1", function);
                this.ActionPlanAlertEmailSent2 = DatabaseConnect.DataRowField(row, "ActionPlanAlertEmailSent2", function);
                this.ActionPlanAlertEmailSent3 = DatabaseConnect.DataRowField(row, "ActionPlanAlertEmailSent3", function);
                this.ActionPlanAlertEmailSent4 = DatabaseConnect.DataRowField(row, "ActionPlanAlertEmailSent4", function);

                this.ReleaseToConnectMessage = DatabaseConnect.DataRowField(row, "ReleaseToConnectMessage", function);
                this.ReportingDate = DatabaseConnect.DataRowField(row, "ReportingDate", function); //djr 11.8.18

                this.ConsolidatedPushMessage = DatabaseConnect.DataRowField(row, "ConsolidatedPushMessage", function);


                this.BreakoutDataFileUploaded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "BreakoutDataFileUploaded", function));
                this.BreakoutDataFileMessage = DatabaseConnect.DataRowField(row, "BreakoutDataFileMessage", function);
                this.AnalystMessage = DatabaseConnect.DataRowField(row, "AnalystMessage", function);

                this.SpinsReportRequest = DatabaseConnect.DataRowField(row, "SpinsReportRequest", function);
                this.SpinsReportPriority = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpinsReportPriority", function));
                this.SurveyBuiltBy = DatabaseConnect.DataRowField(row, "SurveyBuiltBy");
                this.CustomSurveyEntryPage = DatabaseConnect.DataRowField(row, "CustomSurveyEntryPage");
                this.VerbatimCodingCompleteDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "VerbatimCodingCompleteDate"));
                this.DataProcessingCompleteDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DataProcessingCompleteDate"));

                this.VerbatimCodingBy = DatabaseConnect.DataRowField(row, "VerbatimCodingBy");
                this.DataProcessingBy = DatabaseConnect.DataRowField(row, "DataProcessingBy");
                this.SoftLaunchDate = DatabaseConnect.DataRowField(row, "SoftLaunchDate");
                this.ReportCreatedBy = DatabaseConnect.DataRowField(row, "ReportCreatedBy");
                this.ReportCreatedDate = DatabaseConnect.DataRowField(row, "ReportCreatedDate");


                this.CustomConsolidatedProjectsUsed = DatabaseConnect.DataRowField(row, "CustomConsolidatedProjectsUsed");

                //Analyst Procewssing Fields
                #region

                this.NPGToolkitProcess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NPGToolkitProcess", function));
                this.NPGToolkitProcessSuccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NPGToolkitProcessSuccess", function));
                this.NPGToolKitProcessMessage = DatabaseConnect.DataRowField(row, "NPGToolKitProcessMessage", function);
                this.NPGToolkitProcessStartTime = DatabaseConnect.DataRowField(row, "NPGToolKitProcessMessage", function); ;


                this.MusicLabProcess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabProcess", function));
                this.MusicLabProcessSuccess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabProcessSuccess", function));
                this.MusicLabProcessMessage = DatabaseConnect.DataRowField(row, "MusicLabProcessMessage", function);
                /*delete       this.MusicLabProcessStartTime = DatabaseConnect.DataRowField(row, "MusicLabProcessStartTime", function); */
                this.MusicLabDontProcess = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MusicLabDontProcess", function));



                this.AnalystFileID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnalystFileID", function));
                this.AnalystFileName = DatabaseConnect.DataRowField(row, "AnalystFileName", function);

                #endregion


                //SURVEY STUFF
                this.SurveyRandomCode = DatabaseConnect.DataRowField(row, "SurveyRandomCode");

                //make sure there is a Survey Random Code
                if (string.IsNullOrEmpty(this.SurveyRandomCode))
                {
                    this.SurveyRandomCode = Functions.RandomCode(5);
                    this.Update("SurveyRandomCode", this.SurveyRandomCode);
                }
                this.RewardValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardValue"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.SurveyStartDate = DatabaseConnect.DataRowField(row, "SurveyStartDate");
                this.SurveyEndDate = DatabaseConnect.DataRowField(row, "SurveyEndDate");
                this.SurveyProgressBarLevel = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyProgressBarLevel"));
                this.SurveyBrandingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyBrandingID"));
                this.ProjectLogo = DatabaseConnect.DataRowField(row, "ProjectLogo");

                this.SurveyCompleted = DatabaseConnect.DataRowField(row, "SurveyCompleted");
                this.SurveyLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyLength"));
                this.SurveyCenterLogo = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SurveyCenterLogo"));
                this.AllowBilingual = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowBilingual"));
                this.Language = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Language"));
                this.StyleSheetTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StyleSheetTypeID"));
                this.MasterSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterSurveyID"));
                this.Stats_NumStarts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Stats_NumStarts"));
                this.Stats_WebCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Stats_WebCompletes"));
                this.Stats_DNQs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Stats_DNQs"));
                this.Stats_LastUpdated = DatabaseConnect.DataRowField(row, "Stats_LastUpdated");
                this.MinSurveyLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinSurveyLength"));
                this.Language_AllowChange = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Language_AllowChange"));
                this.WalkthroughNotes = DatabaseConnect.DataRowField(row, "WalkthroughNotes");
                this.Notes = DatabaseConnect.DataRowField(row, "Notes");
                this.MasterTemplateSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterTemplateSurveyID"));
                this.MasterTemplateSurveyDone = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MasterTemplateSurveyDone"));
                this.HookLinkTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HookLinkTypeID"));
                this.PDFHeader = DatabaseConnect.DataRowField(row, "PDFHeader");
                this.AscribeFileLastUpload = DatabaseConnect.DataRowField(row, "AscribeFileLastUpload");
                this.AscribeAllowUpload = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AscribeAllowUpload"));
                this.AscribeVerbatimProcessed = DatabaseConnect.DataRowField(row, "AscribeVerbatimProcessed");
                this.AscribeVerbatimNumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AscribeVerbatimNumRecords"));
                this.AscribeProjectFileUpload = DatabaseConnect.DataRowField(row, "AscribeProjectFileUpload");

                this.FocusGroupScreenerProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupScreenerProject"));
                this.FocusGroupQualifierProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupQualifierProject"));
                this.FocusGroupMODGuide = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupMODGuide"));
                this.AllowMediaUpload = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowMediaUpload"));

                //quinitle
                this.QuintileColoringBy = DatabaseConnect.DataRowField(row, "QuintileColoringBy");
                this.QuintileColoringDate = DatabaseConnect.DataRowField(row, "QuintileColoringDate");
                this.QuintileColoringType = DatabaseConnect.DataRowField(row, "QuintileColoringType");
                this.QuintileYearSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileYearSetupID"));

                this.DateEmailClearedFromData = DatabaseConnect.DataRowField(row, "DateEmailClearedFromData");

            }
            catch (Exception ex)
            {
                Log log = new Log("Project.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }


        public string ClientProjectName()
        {
            SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);

            switch (salesOrder.ProjectTypeID)
            {
                case Globals.FOCUSBLOG:
                    return salesOrder.SalesOrderName;

            }
            if (CMM.Functions.LowerCase(salesOrder.SalesOrderName) == CMM.Functions.LowerCase(this.ProjectName))
            {
                return salesOrder.SalesOrderName;
            }

            //otherwise
            return salesOrder.SalesOrderName + ": " + this.ProjectName;

        }
        public void LoadSalesOrder()
        {
            if (this.salesOrder == null)
            {
                this.salesOrder = new SalesOrder(this.SalesOrderID);
                this.SalesOrderInformation = this.salesOrder;
            }
            else
            {
                if (this.salesOrder.SalesOrderID == 0)
                {
                    this.salesOrder = new SalesOrder(this.SalesOrderID);
                    this.SalesOrderInformation = this.salesOrder;

                }
            }
        }
        public void ComputeValues()
        {
            if (this.ValuesComputed)
            {
                return;
            }

            if (this.salesOrder == null)
            {
                this.salesOrder = new SalesOrder(this.SalesOrderID);
            }


            this.WebRemainingConversions = this.ComputeWebRemainingConversions();
            this.TotalSample = this.TotalConversions;

            this.WebCost = this.ComputeWebCost();

            this.TotalCost = this.ComputeTotalCost();

            this.WebActualCost = this.ComputeWebActualCost();
            this.TotalActualFieldingCost = this.ComputeTotalActualFieldingCost();

            this.TotalActualCost = this.ComputeTotalActualCost();
            this.ValuesComputed = true;
            return;
        }


        public int NumSurveyRecords()
        {

            DatabaseConnect data = new DatabaseConnect();

            int numRecords = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-number-completed-records");
                data.AddParam("@ProjectID", this.ProjectID);
                numRecords = Functions.cmm_cint(data.GetField("NumRecords", true, "Project.NumSurveyRecords"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Project.NumSurveyRecords", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

            return numRecords;

        }
        public static DropDownData[] DropDownList(Project[] projectList, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[projectList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[projectList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < projectList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = projectList[counter].ProjectID.ToString();
                dropDownList[recordCounter].DropDownDescription = projectList[counter].ProjectNameFull;
                recordCounter++;
            }

            return dropDownList;

        }


        public static Project[] CalloutProjectListByStation(int stationID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = null;
            int rowCounter = 0;
            string localFunction = "Project.CalloutProjectListByStation";
            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-callout-test-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new Project();
                    theList[rowCounter].LoadRecord(row);
                    rowCounter++;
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
        public static Project[] CalloutProjectListByStationByProjectType(int stationID, int projectTypeID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] theList = null;
            int rowCounter = 0;
            string localFunction = "Project.CalloutProjectListByStationByProjectType";
            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-callout-test-list-by-project-type");
                data.AddParam("@StationID", stationID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, localFunction);
                theList = new Project[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new Project();
                    theList[rowCounter].LoadRecord(row);
                    rowCounter++;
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
        public static DropDownData[] DropDownListWithTestDate(Project[] projectList, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[projectList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[projectList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < projectList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = projectList[counter].ProjectID.ToString();
                dropDownList[recordCounter].DropDownDescription = projectList[counter].TestDate;
                dropDownList[recordCounter].DefaultValue = projectList[counter].DefaultRecord;
                recordCounter++;
            }

            return dropDownList;

        }

        public string LogoLink()
        {

            string logoLink = "";
            if (string.IsNullOrEmpty(this.ProjectLogo))
            {
                logoLink = CMM.Functions.WebsiteSurveyResearchFM() + "images/logos/rfm/research-fm300x50.png";
            }
            else
            {
                logoLink = Media.SurveyMediaFilePath(this.ProjectID, this.ProjectLogo);
            }

            return logoLink;
        }


        public string GetBrandingFolderName()
        {
            string brandFolder = "Brand_" + Functions.cmm_leadingZeros(this.SurveyBrandingID, 4) + "/";
            return brandFolder;
        }
        public static DropDownData[] DropDownByClientName(Project[] projectList, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[projectList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[projectList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < projectList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = projectList[counter].ProjectID.ToString();
                dropDownList[recordCounter].DropDownDescription = projectList[counter].ClientProjectName();
                recordCounter++;
            }

            return dropDownList;

        }

        private int ComputeWebRemainingConversions()
        {
            int numConversions = 0;

            // numConversions = this.WebProjectedConversions - this.TotalConversions;
            if (numConversions < 0)
            {
                numConversions = 0;
            }
            return numConversions;

        }

        private double ComputeWebActualCost()
        {
            SurveyPanel.Bids[] surveyPanelBids = CMM.SurveyPanel.Bids.LoadbyProject(this.ProjectID, 0, this);
            double totalCost = 0;


            for (int counter = 0; counter < surveyPanelBids.Length; counter++)
            {
                SurveyPanel.Bids bid = surveyPanelBids[counter];

                bid.ComputeActualCost(this);

                totalCost += bid.CalculatedTotal;
            }

            return totalCost;
        }
        private double ComputeTotalCost()
        {
            return this.TotalSurveyPanelCost() + this.ContractLaborCost;


        }
        private double ComputeWebCost()
        {
            return this.WebActualCost; // this.TotalConversions * this.salesOrder.WebCostPerComplete;
        }
        private double ComputeTotalActualFieldingCost()
        {
            return (this.PhoneActualCost + this.WebActualCost);

        }
        public double TotalSurveyPanelCost()
        {
            CMM.SurveyPanel.Bids[] bidList = null;
            bidList = CMM.SurveyPanel.Bids.LoadbyProject(this.ProjectID, 0, this);
            double totalCost = 0;

            for (int counter = 0; counter < bidList.Length; counter++)
            {
                CMM.SurveyPanel.Bids bid = bidList[counter];

                bid.ComputeActualCost(this);
                totalCost += bid.CalculatedTotal;
            }

            return totalCost;

        }
        public double TotalSurveyPanelCost(int surveyPanelID)
        {
            CMM.SurveyPanel.Bids[] bidList = null;
            bidList = CMM.SurveyPanel.Bids.LoadbyProject(this.ProjectID, 0, this);
            double totalCost = 0;

            for (int counter = 0; counter < bidList.Length; counter++)
            {
                CMM.SurveyPanel.Bids bid = bidList[counter];

                if (bid.SurveyPanelID == surveyPanelID)
                {
                    bid.ComputeActualCost(this);
                    totalCost = bid.CalculatedTotal;
                    break;
                }
            }

            return totalCost;

        }

        public double TotalSurveyPanelCost(int surveyPanelID, int numCompletes)
        {
            CMM.SurveyPanel.Bids[] bidList = null;
            bidList = CMM.SurveyPanel.Bids.LoadbyProject(this.ProjectID, 0, this);
            double totalCost = 0;

            for (int counter = 0; counter < bidList.Length; counter++)
            {
                CMM.SurveyPanel.Bids bid = bidList[counter];

                if (bid.SurveyPanelID == surveyPanelID)
                {
                    bid.ComputeActualCost(this, numCompletes);
                    totalCost = bid.CalculatedTotal;
                    break;
                }
            }

            return totalCost;

        }
        private double ComputeTotalActualCost()
        {
            double tempCost = 0;

            tempCost = this.TotalActualFieldingCost + this.LateHookCost;
            return tempCost;

        }


        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //get the previous value
            string previousValue = CMM.Data.GetData(Project.MasterTableID, fieldName, this.ProjectID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(Project.MasterTableID, fieldName);

            CMM.SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
            switch (fieldName)
            {
                case "EndDate":
                    if (!string.IsNullOrEmpty(Functions.cmm_date(fieldValue)))
                    {
                        fieldValue = Functions.cmm_date(fieldValue) + " 11:59pm";
                    }
                    break;
                case "ReportDueDate":
                    //only if we have a date to update
                    if (!string.IsNullOrEmpty(Functions.cmm_date(fieldValue)))
                    {
                        //get the sales order and see if it's a callout

                        string tempProjectName = CalloutProjectName(salesOrder, Functions.cmm_date(fieldValue));

                        if (!string.IsNullOrEmpty(tempProjectName))
                        {
                            this.Update("ProjectName", tempProjectName, false);
                        }
                    }
                    break;
            }

            //update the data
            CMM.Data.UpdateField(Project.MasterTableID, fieldName, this.ProjectID, fieldValue);

            //Process The Alerts
            if ((adminField.TrackChanges) && (trackChanges))
            {
                Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PROJECT, Globals.ALERT_TYPE_FIELD_CHANGE, salesOrder.ProjectTypeID, this.ProjectID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }

            //renumber reports
            SalesOrder.RenumberReports(this.SalesOrderID);

            //any post processing
            switch (fieldName)
            {
                case "ProjectName":
                    #region
                    string previousWorkFlowPath = WorkFlow.CreatePath(this, "", false);
                    Project newProject = new Project(this.ProjectID);
                    string newWorkFlowPath = WorkFlow.CreatePath(newProject, "", false);

                    if ((newWorkFlowPath != previousWorkFlowPath) & (!string.IsNullOrEmpty(previousWorkFlowPath)))
                    {
                        Functions.RenameFolder(previousWorkFlowPath, newWorkFlowPath);
                    }
                    break;
                #endregion
                case "StationReviewCompleted":
                    if (string.IsNullOrEmpty(Functions.cmm_cstr(fieldValue)))
                    {
                        this.Update("StationReviewCompletedBy", "0");
                    }
                    else
                    {
                        this.Update("StationReviewCompletedBy", Functions.IntranetUserID());
                    }
                    break;
            }


        }
        public static void Update(int projectID, string fieldName, object fieldValue)
        {
            Project project = new Project(projectID);
            project.Update(fieldName, fieldValue);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Get(string fieldName)
        {
            return Project.Get(this.ProjectID, fieldName);
        }
        public static string Get(int projectID, string fieldName)
        {
            Project temp = new Project();

            return CMM.Data.GetData(Project.MasterTableID, fieldName, projectID);

        }
        //****************************************************************************************************************
        public string GetFieldValue(string fieldName)
        {
            //dionx?
            string fieldValue = "";

            try
            {
                if (!string.IsNullOrWhiteSpace(fieldName))
                {
                    FieldInfo field = typeof(Project).GetField(fieldName);
                    if (field != null)
                    {
                        fieldValue = Functions.cmm_cstr(field.GetValue(this));
                    }
                }
            }
            finally
            { }

            return Functions.cmm_cstr(fieldValue);


        }
        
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
                fieldID = AdminField.GetFieldID(Project.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ProjectID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************



        public void Add(SalesOrder salesOrder = null)
        {
            DatabaseConnect data = new DatabaseConnect();

            Station station = null;
            Format format = null;

            if (salesOrder == null)
            {
                salesOrder = new SalesOrder(this.SalesOrderID);
            }

            station = new CMM.Station(salesOrder.StationID);
            format = new CMM.Format(station.FormatID);

            if (string.IsNullOrEmpty(this.ProjectName))
            {
                this.ProjectName = "Temp";
            }
            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-add");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                data.AddParam("@ProjectName", this.ProjectName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ProjectID = data.NewID(true);

                if (string.IsNullOrEmpty(this.ProjectName))
                {
                    this.Update("ProjectName", this.ProjectNameWithID);
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Project.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            //add to project tracker automatically
            if (this.ProjectID > 0)
            {
                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.OMT:

                        this.Update("ProjectTracker_Show", 1, false);
                        break;
                    case Globals.TALENT_GPS_STUDY:
                        this.Update("AscribeAllowUpload", false);
                        break;
                    case Globals.PERCEPTUAL:
                        this.Update("AscribeAllowUpload", false);
                        break;

                    case Globals.PERCEPTUAL_OTHER:
                        this.Update("AscribeAllowUpload", false);
                        break;
                    case Globals.MUSIC_MEETING:
                        this.Update("AscribeAllowUpload", false);
                        break;
                    case Globals.STATION_REVIEW:
                        this.Update("StationReviewProjectStatusTypeID", 1); //initiated
                        this.Update("StationReviewTypeID", 1); //initiated
                        break;

                }

                this.Update("CreatedFormat", format.FormatName);
                this.Update("CreatedStation", station.StationName);
                this.Update("CreateFormatID", format.FormatID);
            }

            Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PROJECT, Globals.ALERT_TYPE_CREATED, salesOrder.ProjectTypeID, this.ProjectID, 0);

            string workFlowPath = WorkFlow.CreatePath(this);

        }

        public static string CalloutProjectName(SalesOrder salesOrder, string dateReportDue)
        {
            string projectName = "";

            Station station = new Station(salesOrder.StationID);
            switch (salesOrder.ProjectTypeID)
            {
                case Globals.CALLOUT:
                case Globals.CONSOLIDATED_CALLOUT:
                    //if it's callout, then build the name with the call letters and the month and day (ex. kiis0405)
                    projectName = station.GetCalls() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(dateReportDue), 2) + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(dateReportDue), 2);
                    projectName = Functions.LowerCase(projectName);
                    break;

                case Globals.CONSOLIDATED_OMT:
                    projectName = "co_" + station.GetCalls() + Functions.cmm_leadingZeros(Functions.GetMonthNumber(dateReportDue), 2) + "01" + Functions.cmm_right(Functions.GetYear(dateReportDue), 2);
                    projectName = Functions.LowerCase(projectName);
                    break;


            }

            return projectName;
        }

        public static int AddCalloutReport(int salesOrderID = 0, string projectDate = null)
        {
            int currentProjectID = 0;

            if (salesOrderID == 0)
            {
                salesOrderID = Functions.cmm_cint(Functions.FormData("SalesOrderID"));
            }

            if (string.IsNullOrEmpty(projectDate))
            {
                projectDate = Functions.FormData("ProjectDate");
            }
            string[] addReports = Functions.Split(projectDate);

            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            Station station = new Station(salesOrder.StationID);

            for (int counter = 0; counter < addReports.Length; counter++)
            {
                string reportDate = addReports[counter];

                if (!string.IsNullOrEmpty(reportDate))
                {
                    Project project = new CMM.Project();

                    DateTime reportDueDate = Functions.cmm_dateNonNullable(reportDate);

                    //subtract number of days on the intranet
                    //1.2.18
                    DateTime hooksDueDate = reportDueDate.AddDays(-salesOrder.CalloutNumHookDays);

                    project.SalesOrderID = salesOrder.SalesOrderID;
                    project.Add(salesOrder);

                    if (project.ProjectID > 0)
                    {
                        project.Update("ReportDueDate", Functions.cmm_date(reportDueDate), false);
                        project.Update("HookDueDate", Functions.cmm_date(hooksDueDate), false);
                        Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_PROJECT, Globals.ALERT_TYPE_CREATED, salesOrder.ProjectTypeID, project.ProjectID, 0);
                    }

                    currentProjectID = project.ProjectID;
                }
            }//counter

            salesOrder.RenumberReports();

            return currentProjectID;
        }
        public static void Remove(int projectID)
        {
            Project project = new Project(projectID);
            project.Remove();
        }


        public void Remove()
        {

            try
            {
                string workFlowPath = CMM.WorkFlow.CreatePath(this);
                string removeWorkFlowPath = workFlowPath;
                removeWorkFlowPath = Functions.cmm_replace(removeWorkFlowPath, this.ProjectNameFull, "_removed_" + this.ProjectNameFull);

                Functions.DirectoryRename(workFlowPath, removeWorkFlowPath);


                //    Functions.RemoveDirectory(workFlowPath);
            }
            catch
            {

            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }

        public static Project[] InitializeValidRecord(Project[] projectList, bool validRecord)
        {
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                CMM.Project project = projectList[counter];
                project.FilterRecord = validRecord;
            }

            return projectList;

        }
        public static void SurveyRemove(int projectID)
        {
            string localFunction = "Project.SurveyRemove(int)";

            DatabaseConnect data = new DatabaseConnect();

            try
            {


                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-remove");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

        }

        public string JSON()
        {
            //this will write out the results of this class in a json Object
            return CMM.JSON.jsonWriteClass(this);

        }
        public string Link(string caption = "", bool newPage = false, bool buttonType = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Project(this.ProjectID, caption, true, newPage, buttonType);
            }
            else
            {
                return CMM.Links.Project(this.ProjectID, this.ProjectNameFull, true, newPage, buttonType);
            }

        }


        public static Project[] SurveySearch(string searchText, int searchOption, int currentProjectID)
        {
            Project project = new CMM.Project(currentProjectID);

            if (searchOption == 2)
            {
                SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                salesOrder.LoadProjects();
                return salesOrder.projectList;
            }

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "survey-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Project.SurveySearch");
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, "SurveySearch");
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

            switch (searchOption)
            {
                case 1://All Surveys
                    return projectList;
                case 3: //Focus Group Screenerss
                    projectList = Array.FindAll(projectList, x => x.FocusGroupScreenerProject == true);
                    return projectList;
                case 4: //Focus Group Qualifiers
                    projectList = Array.FindAll(projectList, x => x.FocusGroupQualifierProject == true);
                    return projectList;
                case 5: //Focus Group MOD Guides Only
                    projectList = Array.FindAll(projectList, x => x.FocusGroupMODGuide == true);
                    return projectList;
            }

            //shouldn't get to this
            return projectList;
        }
        public static Project[] Search(string searchText, int year = 0, bool surveyOnly = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;
            int counter = 0;
            int searchNumber = 0;
            string[] searchOptions = Functions.Split(searchText, " ");
            string searchOriginalText = "";
            bool filterRecords = true;

            try
            {
                searchOriginalText = searchOptions[0];
            }
            catch
            {
                searchOriginalText = searchText;
                filterRecords = false;
            }


            if (Functions.cmm_isNumeric(searchOriginalText))
            {
                searchNumber = Functions.cmm_cint(searchOriginalText);
                searchOriginalText = "";
                filterRecords = false;
            }

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-search-new");
                data.AddParam("@SearchText", searchOriginalText);
                data.AddParam("@SearchYear", year);
                data.AddParam("@SearchNumber", searchNumber);
                data.AddParam("@SurveyOnly", Functions.CBoolToNumber(surveyOnly));
                dt = data.GetData(true, "Project.Search");
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, "SalesOrderName");


                    if (filterRecords)
                    {
                        projectList[counter].ShowRecord = false;
                    }
                    else
                    {
                        projectList[counter].ShowRecord = true;
                    }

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

            //get the most recent record


            if (filterRecords)
            {
                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {
                    Project project = projectList[projectCounter];
                    project.LoadSalesOrder();
                }

                for (int searchCounter = 0; searchCounter < searchOptions.Length; searchCounter++)
                {
                    string searchOption = searchOptions[searchCounter];
                    searchOption = Functions.LowerCase(searchOption);

                    for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                    {
                        Project project = projectList[projectCounter];
                        project.ShowRecord = false;

                        string projectName = Functions.LowerCase(project.ProjectNameFull);
                        string salesOrderName = Functions.LowerCase(project.salesOrder.SalesOrderName);
                        CMM.Station station = new CMM.Station(project.salesOrder.StationID);
                        string stationName = Functions.LowerCase(station.StationName);
                        if (Functions.cmm_stringExists(projectName, searchOption))
                        {
                            project.ShowRecord = true;
                        }

                        if (Functions.cmm_stringExists(salesOrderName, searchOption))
                        {
                            project.ShowRecord = true;
                        }

                        if (Functions.cmm_stringExists(project.salesOrder.Year.ToString(), searchOption))
                        {
                            project.ShowRecord = true;
                        }

                        if (Functions.cmm_stringExists(stationName, searchOption))
                        {
                            project.ShowRecord = true;
                        }
                    }

                    //get the most recent record
                    projectList = Array.FindAll(projectList, x => x.ShowRecord == true);

                }




            }

            projectList = Array.FindAll(projectList, x => x.ShowRecord == true);

            return projectList;

        }
        public static DropDownData[] SearchDropDown(string searchText)
        {
            Project[] projectList = Project.Search(searchText);
            return Project.DropDownList(projectList);


        }


        public static Project[] SearchByProjectType(string searchText, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-search-by-project-type");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "Project.Search");
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, "SalesOrderName");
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

            return projectList;

        }


        #endregion


        public static int NumCalloutReportsByQuarter(Project[] projectList, int quarter)
        {
            int numReports = 0;
            for (int counter = 0; counter < projectList.Length; counter++)
            {
                int reportMonth = Functions.GetMonthNumber(projectList[counter].ReportDueDate);


                switch (quarter)
                {
                    case 1:
                        if ((reportMonth == 1) || (reportMonth == 2) || (reportMonth == 3))
                        {
                            numReports++;
                        }
                        break;
                    case 2:
                        if ((reportMonth == 4) || (reportMonth == 5) || (reportMonth == 6))
                        {
                            numReports++;
                        }
                        break;
                    case 3:
                        if ((reportMonth == 7) || (reportMonth == 8) || (reportMonth == 9))
                        {
                            numReports++;
                        }
                        break;
                    case 4:
                        if ((reportMonth == 10) || (reportMonth == 11) || (reportMonth == 12))
                        {
                            numReports++;
                        }
                        break;
                }
            }
            return numReports;
        }

        public Personnel[] DataPermissions()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] theList = null;
            int counter = 0;

            SalesOrder salesOrder = new SalesOrder(this.ProjectID);

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-data-permissions");
                data.AddParam("@StationID", salesOrder.StationID);
                data.AddParam("@ProjectTypeID", salesOrder.ProjectTypeID);
                dt = data.GetData(true, "Personnel.DataPermissions");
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
        ///TEST OPTIONS
        ///
        public void ResetTestInformation()
        {
            //this resets the test data for TestSongs, TestScores, and TestBreakouts
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ProjectTest_Process";
                data.AddParam("@Type", "test-reset-data");
                data.AddParam("@ProjectID", this.ProjectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.ResetTestInformation()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", this.ProjectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }

        public static void ResetTestInformation(string projectList)
        {
            string[] projectArray = Functions.Split(projectList);

            for (int counter = 0; counter < projectArray.Length; counter++)
            {
                int projectID = Functions.cmm_cint(projectArray[counter]);
                if (projectID > 0)
                {
                    Console.WriteLine("Project #" + counter + " of " + projectArray.Length);
                    ResetTestInformation(projectID);
                }
            }
        }
        public static void ResetTestInformation(int projectID)
        {
            //this resets the test data for TestSongs, TestScores, and TestBreakouts
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ProjectTest_Process";
                data.AddParam("@Type", "test-reset-data");
                data.AddParam("@ProjectID", projectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Project.ResetTestInformation()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }

        public int AddSong(int songID, int mediabaseSongID, int stationCount, int hookExchangeHookID, int hookExchangeSongID)
        {

            int testSongID = 0;

            DatabaseConnect data = new DatabaseConnect();
            data.StoredProcedure = "ProjectTest_Process";
            data.AddParam("@Type", "testsong-add");
            data.AddParam("@ProjectID", this.ProjectID);
            data.AddParam("@SongID", songID);
            data.AddParam("@MediabaseSongID", mediabaseSongID);
            data.AddParam("@StationCount", stationCount);
            data.AddParam("@HookExchangeSongID", hookExchangeSongID);
            data.AddParam("@HookExchangeHookID", hookExchangeHookID);
            testSongID = data.NewID();
            data.Dispose();

            return testSongID;
        }



        public static int GetSong(int projectID, int songID)
        {
            int testSongID = 0;
            DatabaseConnect data = new DatabaseConnect();
            data.StoredProcedure = "ProjectTest_Process";
            data.AddParam("@Type", "testsong-get");
            data.AddParam("@ProjectID", projectID);
            data.AddParam("@SongID", songID);
            testSongID = Functions.cmm_cint(data.GetField("TestSongID", true, "AddSong"));
            data.Dispose();
            return testSongID;
        }
        public static string BreakoutAdd(int projectID, int breakoutID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ProjectTest_Process";
                data.AddParam("@Type", "add-breakout-to-project");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@BreakoutID", breakoutID);
                data.Execute(true);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, "success");

        }
        public SurveyQuestion AddQuestion(int surveyQuestionID)
        {
            SurveyQuestion addSurveyQuestion = new SurveyQuestion();
            addSurveyQuestion.Add(this.ProjectID);

            return addSurveyQuestion;
        }
        public void LoadQuotas(int surveyPanelID = 0)
        {

            int groupCounter = -1;
            int currentGroupID = 0;
            int quotaGroupID = 0;
            int quotaCounter = 0;
            int numGroups = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-full-list");
                data.AddParam("@ProjectID", this.ProjectID);
                dt = data.GetData(true, "Function: project.LoadQuotas");

                //let's see how many different UNIQUE records we have

                foreach (DataRow row in dt.Rows)
                {
                    quotaGroupID = Functions.cmm_cint(row["QuotaGroupID"]);
                    if (quotaGroupID != currentGroupID)
                    {
                        numGroups++;
                    }
                    currentGroupID = quotaGroupID;
                }

                this.Quotas = new QuotaGroup[numGroups];

                //reset the value
                currentGroupID = 0;

                foreach (DataRow row in dt.Rows)
                {
                    quotaGroupID = Functions.cmm_cint(row["QuotaGroupID"]);
                    if (quotaGroupID != currentGroupID)
                    {
                        groupCounter++;
                        this.Quotas[groupCounter] = new QuotaGroup();
                        this.Quotas[groupCounter].LoadRecord(row);
                        quotaCounter = 0;
                    }

                    quotaCounter++;
                    Quota[] quotas = this.Quotas[groupCounter].Quotas;
                    Array.Resize(ref quotas, quotaCounter);
                    quotas[quotaCounter - 1] = new Quota();
                    quotas[quotaCounter - 1].LoadRecord(row, "Project.LoadQuotas");

                    this.Quotas[groupCounter].Quotas = quotas;
                    currentGroupID = quotaGroupID;
                }
            }
            catch // (Exception ex)
            {
                //LoadQuotas ERROR: " + ex.Message);
            }


            //djr 1.5.18
            if (surveyPanelID > 0)
            {

            }
        }
        public SurveyQuestion GetGlobalParameterQuestion()
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion();

            try
            {
                for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
                {
                    SurveyQuestion checkQuestion = this.SurveyQuestions[counter];
                    if (checkQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_GLOBAL_PARAMETERS)
                    {
                        return checkQuestion;
                    }
                }

            }
            finally
            {

            }
            return surveyQuestion;
        }


        public void LoadFilters()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int optionCounter = 0;
            CMM.Filters[] filters = new CMM.Filters[0];

            try
            {

                data.StoredProcedure = "SurveyOptions_Process";
                data.AddParam("@Type", "surveyoption-list");
                data.AddParam("@ProjectID", this.ProjectID);
                dt = data.GetData(true, "Function project.LoadOptions");
                data.Dispose();

                filters = new CMM.Filters[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    filters[optionCounter] = new Filters();
                    filters[optionCounter].LoadRecord(row);
                    optionCounter++;

                }
            }
            catch
            {
            }
            finally
            {
                dt.Dispose();
            }

            this.Filters = filters;

            return;
        }
        public static SurveyQuotaQueue[] QuotaQueueList(int surveyID, int quotaID, int surveyPanelID, string viewType)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuotaQueue[] theList = null;
            int counter = 0;
            try
            {
                data.StoredProcedure = "SurveyQuotaQueue_Process";
                data.AddParam("@Type", viewType);
                data.AddParam("@QuotaID", quotaID);
                data.AddParam("@ProjectID", surveyID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, ".QuotaQueueList");
                data.Dispose();
                theList = new SurveyQuotaQueue[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyQuotaQueue();
                    theList[counter].LoadRecord(row, "Survey.QuotaQueueList");
                    counter++;
                }
            }
            catch
            {
            }
            finally
            {
                dt.Dispose();
            }

            //now let's get the Age/Race/Sex
            CMM.Project project = new Project(surveyID, "all");
            project.LoadUserSurveyRecords();
            project.LoadSurveyData();

            for (int recordCounter = 0; recordCounter < theList.Length; recordCounter++)
            {
                SurveyQuotaQueue currentRecord = theList[recordCounter];
                CMM.UserSurvey userSurvey = new UserSurvey();

                for (int userSurveyCounter = 0; userSurveyCounter < project.UserSurvey.Length; userSurveyCounter++)
                {
                    if (project.UserSurvey[userSurveyCounter].UserSurveyID == currentRecord.UserSurveyID)
                    {
                        userSurvey = new UserSurvey(currentRecord.UserSurveyID);
                    }
                }

                userSurvey.SurveyQuestion = project.SurveyQuestions;
                userSurvey.LoadSurveyData(project.UserData);

                CMM.SurveyQuestion ageSurveyQuestion = project.GetSurveyQuestion("AGE");
                string age = userSurvey.GetData(project, ageSurveyQuestion.SurveyQuestionID);
                currentRecord.Age = age;

                CMM.SurveyQuestion sexSurveyQuestion = project.GetSurveyQuestion("SEX");
                string sex = userSurvey.GetData(project, sexSurveyQuestion.SurveyQuestionID, true);
                currentRecord.Sex = sex;

                CMM.SurveyQuestion raceSurveyQuestion = project.GetSurveyQuestion("RACE");
                if (raceSurveyQuestion.SurveyQuestionID == 0)
                {
                    raceSurveyQuestion = project.GetSurveyQuestion("RACE1");
                }
                string race = userSurvey.GetData(project, raceSurveyQuestion.SurveyQuestionID, true);
                currentRecord.Race = race;
            }

            return theList;
        }
        public static bool HasArtistDPFields(int surveyID)
        {
            bool hasFields = false;
            DatabaseConnect data = new DatabaseConnect();

            int numQuestions = 0;

            try
            {
                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-check-for-artist-dp-field");
                data.AddParam("@ProjectID", surveyID);
                numQuestions = Functions.cmm_cint(data.GetField("NumQuestions", true, "HasArtistDPFields"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Survey.HasArtistDPFields", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

            if (numQuestions > 0)
            {
                return true;
            }

            return hasFields;
        }
        public static bool HasIHeartDPFields(int surveyID)
        {
            bool hasFields = false;
            DatabaseConnect data = new DatabaseConnect();

            int numQuestions = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-check-for-iheart-dp-field");
                data.AddParam("@ProjectID", surveyID);
                numQuestions = Functions.cmm_cint(data.GetField("NumQuestions", true, "HasIHeartDPFields"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Survey.HasIHeartDPFields", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

            if (numQuestions > 0)
            {
                return true;
            }

            return hasFields;
        }
        public void LoadResponseList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;


            data.StoredProcedure = "SurveyResponseList_Process";
            data.AddParam("@Type", "responselist-survey-complete-list");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Function project.LoadResponseList");

            this.ResponseList = new ResponseList[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                this.ResponseList[counter] = new ResponseList();
                this.ResponseList[counter].LoadRecord(row);

                //this will just tag the number of records in each SQID
                for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
                {
                    if (this.SurveyQuestions[questionCounter].SurveyQuestionID == this.ResponseList[counter].SurveyQuestionID)
                    {
                        this.SurveyQuestions[questionCounter].NumResponseItems++;
                    }
                }
                counter++;
            }


            //now loop through all the survey questions and store the 
            //response list 

            try
            {
                int numOptions = 0;
                for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
                {
                    //reset counter
                    numOptions = 0;
                    SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];

                    for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                    {
                        if (this.ResponseList[responseCounter].SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                        {
                            numOptions++;
                        }
                    }

                    surveyQuestion.ResponseList = new ResponseList[numOptions];
                    if (numOptions > 0)
                    {
                        numOptions = 0;
                        for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                        {
                            //if the sqid item in the response list matches the one from the current survey question
                            if (this.ResponseList[responseCounter].SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                            {
                                surveyQuestion.ResponseList[numOptions] = this.ResponseList[responseCounter].DeepCopy();
                                surveyQuestion.ResponseList[numOptions].ShowOrder = numOptions;
                                numOptions++;
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            try
            {
                //now loop through all the options where a SQ uses another ResponseList
                for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
                {
                    SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];

                    if (surveyQuestion.Param_ResponseListSurveyQuestionID > 0)
                    {
                        ResponseList[] tempList = this.GetResponseList(surveyQuestion.Param_ResponseListSurveyQuestionID);

                        surveyQuestion.ResponseList = null;
                        surveyQuestion.ResponseList = new ResponseList[tempList.Length];

                        for (int responseCounter = 0; responseCounter < tempList.Length; responseCounter++)
                        {
                            surveyQuestion.ResponseList[responseCounter] = tempList[responseCounter].DeepCopy();
                        }
                    }

                    if ((surveyQuestion.MatrixBlockID > 0) & (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_MATRIX))
                    {

                        ResponseList[] tempList = this.GetResponseList(surveyQuestion.MatrixBlockID);

                        surveyQuestion.ResponseList = null;
                        surveyQuestion.ResponseList = new ResponseList[tempList.Length];

                        for (int responseCounter = 0; responseCounter < tempList.Length; responseCounter++)
                        {
                            surveyQuestion.ResponseList[responseCounter] = tempList[responseCounter].DeepCopy();
                        }
                    }
                }


            }
            catch
            {
            }

            return;

        }
        public static SurveyQuestion[] LoadQuestions(int surveyID)
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestion[] questionList = new SurveyQuestion[0];

            data.StoredProcedure = "SurveyQuestion_Process";
            data.AddParam("@Type", "surveyquestion-list");
            data.AddParam("@ProjectID", surveyID);
            dt = data.GetData(true, "Function: project.LoadQuestions");
            questionList = new SurveyQuestion[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                questionList[counter] = new SurveyQuestion();
                questionList[counter].LoadRecord(row);
                counter++;
            }

            return questionList;

        }
       
       
        public void LoadQuestions()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int matrixSurveyQuestionID = 0;
            bool insideMatrix = false;


            data.StoredProcedure = "SurveyQuestion_Process";
            data.AddParam("@Type", "surveyquestion-list");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Function: project.LoadQuestions");
            numRows = dt.Rows.Count;

            this.SurveyQuestions = new SurveyQuestion[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.SurveyQuestions[counter] = new SurveyQuestion();
                this.SurveyQuestions[counter].LoadRecord(row);
                counter++;
            }

            //now loop through all the options where a SQ uses another Question Header
            for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion checkHeaderQuestion = this.SurveyQuestions[questionCounter];

                if (checkHeaderQuestion.Param_HeaderSurveyQuestionID > 0)
                {
                    SurveyQuestion tempQuestion = new SurveyQuestion();
                    tempQuestion = this.GetSurveyQuestion(checkHeaderQuestion.Param_HeaderSurveyQuestionID);

                    if (tempQuestion.SurveyQuestionID > 0)
                    {
                        checkHeaderQuestion.EnglishText = Functions.cmm_replace(tempQuestion.EnglishText, "[FILL]", checkHeaderQuestion.EnglishText);
                        checkHeaderQuestion.SpanishText = Functions.cmm_replace(tempQuestion.SpanishText, "[FILL]", checkHeaderQuestion.SpanishText);
                        checkHeaderQuestion.SurveyBuilderHeaderText = tempQuestion.EnglishText;
                    }

                }
            }

            //mark matrix blocks
            SurveyQuestion matrixQuestion = null;

            //decide if we are inside a matrix
            for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];

                switch (surveyQuestion.SurveyQuestionTypeID)
                {
                    case Globals.QUESTIONTYPE_MATRIX:
                    case Globals.QUESTIONTYPE_RANKER:
                        if (insideMatrix)
                        {
                            insideMatrix = false;
                            matrixSurveyQuestionID = 0;
                            matrixQuestion = null;
                        }
                        else
                        {
                            matrixQuestion = this.SurveyQuestions[questionCounter];
                            insideMatrix = true;
                            matrixSurveyQuestionID = this.SurveyQuestions[questionCounter].SurveyQuestionID;
                        }
                        break;

                }

                this.SurveyQuestions[questionCounter].MatrixBlockID = matrixSurveyQuestionID;

                if (matrixQuestion != null)
                {
                    if (this.SurveyQuestions[questionCounter].SurveyQuestionTypeID != Globals.QUESTIONTYPE_MATRIX)
                    {
                        this.SurveyQuestions[questionCounter].Param_Required = matrixQuestion.Param_Required;
                        this.SurveyQuestions[questionCounter].Param_MinResponses = matrixQuestion.Param_MinResponses;
                        this.SurveyQuestions[questionCounter].Param_MaxResponses = matrixQuestion.Param_MaxResponses;
                        this.SurveyQuestions[questionCounter].Param_RotateList = matrixQuestion.Param_RotateList;
                    }
                }
            }

            //now let's update the offset
            int offSet = 0;
            for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
            {
                CMM.SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];
                CMM.SurveyQuestionType surveyQuestionType = surveyQuestion.SurveyQuestionType;

                if (surveyQuestion.BlockSurveyQuestionID > 0)
                {
                    if (surveyQuestionType.ShowBlockOption)
                    {
                        offSet = offSet - 1;
                    }
                }
                surveyQuestion.offSet = offSet;

                if (surveyQuestion.BlockSurveyQuestionID == 0)
                {
                    if (surveyQuestionType.ShowBlockOption)
                    {
                        offSet++;
                    }
                }
            }

            return;
        }
        public void LoadQuestionsByFocusGroupTableOrder()
        {

            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            data.StoredProcedure = "SurveyQuestion_Process";
            data.AddParam("@Type", "surveyquestion-list-by-focusgrouptableorder");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Function: project.LoadQuestionsByFocusGroupTableOrder");

            this.SurveyQuestions = new SurveyQuestion[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                this.SurveyQuestions[counter] = new SurveyQuestion();
                this.SurveyQuestions[counter].LoadRecord(row);
                counter++;
            }

            return;
        }
        public void LoadParams()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            data.StoredProcedure = "SurveyCustomParams_Process";
            data.AddParam("@Type", "surveyparams-survey-list");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Function: project.LoadParams");
            numRows = dt.Rows.Count;

            this.CustomParams = new CustomParam[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.CustomParams[counter] = new CustomParam();
                this.CustomParams[counter].LoadRecord(row);
                counter++;
            }


            return;

        }
        public static string CreateLink()
        {
            int projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            int surveyPanelID = Functions.cmm_cint(Functions.FormData("SurveyPanelID"));
            int walkThrough = Functions.cmm_cint(Functions.FormData("Walkthrough"));
            int hasSurveyVariable = Functions.cmm_cint(Functions.FormData("hasSurveyVariable"));
            string userID = Functions.FormData("UserID");
            int marketID = Functions.cmm_cint(Functions.FormData("MarketID"));
            int byPassVerisoul = Functions.cmm_cint(Functions.FormData("ByPassVerisoul"));




            CMM.Project project = new CMM.Project(projectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            CMM.SurveyPanel surveyPanel = new CMM.SurveyPanel(surveyPanelID);

            if (string.IsNullOrEmpty(userID))
            {
                userID = "XXXXXXXXXX";
            }

            string link = "";

            link = CMM.Functions.WebsiteSurveyResearchFM();
            link += "?";

            link += "oid=" + surveyPanelID + "&rfmr=" + project.SurveyRandomCode + "&sid=" + projectID;

            if (!string.IsNullOrEmpty(surveyPanel.UserTag))
            {
                link += "&" + surveyPanel.UserTag + "=" + userID;
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag1))
            {
                link += "&" + surveyPanel.UserTag1 + "=YYYYYY";
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag2))
            {
                link += "&" + surveyPanel.UserTag2 + "=ZZZZZZ";
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag3))
            {
                link += "&" + surveyPanel.UserTag3 + "=AAAAAA";
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag4))
            {
                link += "&" + surveyPanel.UserTag4 + "=BBBBBBB";
            }

            if (!string.IsNullOrEmpty(surveyPanel.UserTag5))
            {
                link += "&" + surveyPanel.UserTag5 + "=CCCCCCC";
            }
            if (walkThrough == 1)
            {
                link += "&wt=1";
            }

            if (salesOrder.MultiMarketProject)
            {
                SurveyMarket[] surveyMarketList = SurveyMarket.List(salesOrder.SalesOrderID);
                if (surveyMarketList.Length > 0)
                {
                    link += "&mid=" + marketID;
                }

            }

            if (hasSurveyVariable == 1)
            {
                link += "&rfmsv=[SURVEY_VARIABLE]";
            }

            if (byPassVerisoul == 1)
            {
                link += "&bpv=1";
            }

            return link;


        }
        public static string RemoveSurvey()
        {
            int projectID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectID"));
            string[] removeOptionslist = Functions.Split(Functions.FormData("RemoveOptions"));
            if (projectID == 0)
            {
                return "";
            }

            CMM.Project project = new Project(projectID, "all");
            if (projectID == 0)
            {
                return "";
            }

            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            SurveyMarket[] marketList = SurveyMarket.List(salesOrder.SalesOrderID);

            for (int counter = 0; counter < removeOptionslist.Length; counter++)
            {
                string removeOption = removeOptionslist[counter];
                switch (removeOption)
                {
                    case "Questions":
                        #region
                        for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                        {
                            SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                            surveyQuestion.Remove(project.ProjectID);
                        }
                        break;
                    #endregion
                    case "ResponseList":
                        #region
                        for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                        {
                            SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                            CMM.ResponseList.RemoveAll(surveyQuestion.SurveyQuestionID, 0);
                            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                            {
                                SurveyMarket surveyMarket = marketList[marketCounter];
                                CMM.ResponseList.RemoveAll(surveyQuestion.SurveyQuestionID, surveyMarket.MarketID);
                            }
                        }
                        break;
                    #endregion
                    case "Quotas":
                        #region
                        QuotaGroup.RemoveAllBySurvey(project.ProjectID);
                        break;
                    #endregion
                    case "Parameters":
                        #region
                        for (int paramCounter = 0; paramCounter < project.CustomParams.Length; paramCounter++)
                        {
                            CMM.CustomParam customParam = project.CustomParams[paramCounter];
                            customParam.Remove();
                        }
                        break;
                    #endregion
                    case "Filters":
                        #region
                        for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
                        {
                            CMM.Filters filter = project.Filters[filterCounter];
                            filter.Remove();
                        }
                        break;
                    #endregion
                    case "Markets":
                        #region

                        for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                        {
                            SurveyMarket surveyMarket = marketList[marketCounter];
                            surveyMarket.Remove();
                        }
                        break;
                    #endregion
                    case "Rooms":
                        #region
                        SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrder.SalesOrderID);
                        for (int roomCounter = 0; roomCounter < surveyRoomList.Length; roomCounter++)
                        {
                            SurveyRoom surveyRoom = surveyRoomList[roomCounter];
                            surveyRoom.Remove();
                        }
                        break;
                    #endregion
                    case "RoomMarkets":
                        #region
                        SurveyRoom[] surveyRoomList2 = SurveyRoom.List(salesOrder.SalesOrderID);
                        for (int roomCounter = 0; roomCounter < surveyRoomList2.Length; roomCounter++)
                        {
                            SurveyRoom surveyRoom = surveyRoomList2[roomCounter];
                            SurveyRoomMarket.RemoveAllBySurveyRoomID(surveyRoom.SurveyRoomID);
                        }
                        break;
                        #endregion
                }
            }
            return "";
        }

        public void LoadMessages()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            data.StoredProcedure = "SurveyMessages_Process";
            data.AddParam("@Type", "surveymessage-list");
            dt = data.GetData(true, "Function: project.LoadMessages");
            numRows = dt.Rows.Count;

            this.Messages = new Messages[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.Messages[counter] = new Messages();
                this.Messages[counter].LoadRecord(row);
                counter++;
            }

            //and now call the CustomMessags
            this.LoadCustomMessages();
            return;

        }

        public void LoadCustomMessages()
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            data.StoredProcedure = "SurveyMessages_Process";
            data.AddParam("@Type", "surveymessage-custom-list");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Function: project.LoadCustomMessages");
            numRows = dt.Rows.Count;

            this.CustomMessages = new CustomMessages[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.CustomMessages[counter] = new CustomMessages();
                this.CustomMessages[counter].LoadRecord(row);
                counter++;
            }

            return;

        }
        public static void CopyCustomMessages(int toProjectID, int fromProjectID)
        {
            DatabaseConnect data = new DatabaseConnect();


            data.StoredProcedure = "SurveyMessages_Process";
            data.AddParam("@Type", "surveymessage-custom-copy");
            data.AddParam("@ProjectID", toProjectID);
            data.AddParam("@FromProjectID", fromProjectID);
            data.AddParam("@UserName", Functions.CurrentUser());
            data.Execute(true);

        }
        public void LoadAll()
        {
            this.LoadQuestions();
            this.LoadFilters();
            this.LoadResponseList();
            this.LoadQuotas();
            this.LoadParams();
            this.LoadMessages();
            this.LoadCustomMessages();  //sometimes hangs

        }
        public void LoadUserSurveyRecords(string loadType = "survey-all-usersurvey-records")
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;


            data.StoredProcedure = "UserSurvey_Data_Process";
            data.AddParam("@Type", loadType);
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Survey.LoadUserSurveyRecords");
            numRows = dt.Rows.Count;

            this.UserSurvey = new UserSurvey[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.UserSurvey[counter] = new UserSurvey();
                if (loadType == "survey-all-usersurvey-records")
                {
                    this.UserSurvey[counter].LoadRecord(row, "CMM.Project.LoadUserSurveyRecords");
                }
                else
                {
                    this.UserSurvey[counter].LoadDataPartial(row, "CMM.Project.LoadUserSurveyRecords");
                }

                counter++;
            }

            return;

        }
        public void LoadSurveyData(string dataLoadType = "survey-all-data")
        {
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "Project.LoadSurveyData()";

            data.StoredProcedure = "UserSurvey_Data_Process";
            data.AddParam("@Type", dataLoadType);
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Survey.LoadSurveyData");
            numRows = dt.Rows.Count;

            this.UserData = new UserSurveyData[numRows];

            foreach (DataRow row in dt.Rows)
            {
                this.UserData[counter] = new UserSurveyData();
                this.UserData[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return;

        }
        public static void Close(int projectID, bool projectUploadAscribe)
        {
            Project project = new Project(projectID);
            project.Close();

            if (projectUploadAscribe)
            {
                CMM.CMMAscribe.UploadFile(projectID);
            }
        }
        public void Close()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-close");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@FocusGroupProject", CMM.Functions.CBoolToNumber(this.FocusGroupMODGuide));
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.Close()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", this.ProjectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            this.Update("AscribeAllowUpload", 0);

            CMM.SalesOrder salesOrder = new CMM.SalesOrder(this.SalesOrderID);

            switch (salesOrder.ProjectTypeID)
            {
                case Globals.OMT:
                case Globals.M_AND_M:
                    CMM.Email email = new Email(CMM.Email.INTRANET, 0);
                    email.EmailRequestID = 123;
                    email.Subject = "Project has been CLOSED: " + this.ProjectNameFull;

                    email.Message += "<strong>Project: </strong>" + this.ProjectNameFull + "</br>";
                    email.Message += "<strong>By: </strong>" + Functions.CurrentUser() + "</br>";
                    email.Message += "<strong>Date: </strong>" + DateTime.Now + "</br>";
                    email.Send();
                    break;
            }

            try
            {
                //clear out all the usid media folders
                this.ClearOutMediaFolders(); //5.24.19
            }
            catch
            {

            }

            //clear out all the usid media folders
            this.ClearWalkThroughData(); //5.24.19

            //get rid of any data that has IP Address.  10.19.24
            this.ClearIPAddresses(Globals.QUESTIONTYPE_IP_ADDRESS);




        }

        public static Project[] CleanUup_SurveyMediaFiles_ProjectList()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;


            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "project-surveymedia-files-cleanup-project-list");
            dt = data.GetData(true, "Project.CleanUup_SurveyMediaFiles_ProjectList");
            projectList = new Project[dt.Rows.Count];
            foreach (DataRow row in dt.Rows)
            {
                projectList[counter] = new Project();
                projectList[counter].LoadRecord(row, "Project.CleanUup_SurveyMediaFiles_ProjectLis");
                counter++;
            }

            return projectList;
        }
        public static void CleanUp_SurveyMediaFiles()
        {
            Project[] projectList = CleanUup_SurveyMediaFiles_ProjectList();

            for (int counter = 0; counter < projectList.Length; counter++)
            {
                CMM.Project project = projectList[counter];

                //make sure the sub folders are gone
                project.ClearOutMediaFolders(0, true);
            }
        }
        public void ClearOutMediaFolders(int numDays = 0, bool removeMainFolder = false)
        {
            string projectMediaPath = Media.SurveyMediaProjectPath(this.ProjectID);

            if ((string.IsNullOrEmpty(projectMediaPath)) || (this.ProjectID == 0))
            {
                return;
            }

            if (!Functions.DirectoryExists(projectMediaPath))
            {
                return;
            }

            string[] subDirectoryList = Functions.GetSubDirectories(projectMediaPath);

            for (int counter = 0; counter < subDirectoryList.Length; counter++)
            {
                try
                {

                    string subDirectory = subDirectoryList[counter];
                    System.IO.DirectoryInfo directoryInfo = new DirectoryInfo(subDirectory);

                    string creationDate = CMM.Functions.cmm_date(directoryInfo.CreationTime);
                    int creationDifference = CMM.Functions.cmm_dateDiff(CMM.Functions.Today(), creationDate);

                    if ((creationDifference >= numDays) || (numDays == 0))
                    {
                        directoryInfo.Delete(true);
                    }


                }
                catch
                {

                }
                finally
                {

                }


            }


            if (removeMainFolder)
            {
                Functions.RemoveDirectory(projectMediaPath, true);
            }
        }
        public static void ReOpen(int projectID)
        {
            Project project = new Project(projectID);
            project.ReOpen();

        }
        public void ReOpen()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-reopen");
                data.AddParam("@ProjectID", this.ProjectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.ReOpen()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", this.ProjectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            this.Notes = Functions.AddNote(this.Notes, "Survey Re-Opened");
            this.Update("Notes", this.Notes, true);

        }
        public UserSurvey[] WalkThroughList()
        {
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;


            data.StoredProcedure = "UserSurvey_Process";
            data.AddParam("@Type", "usersurvey-survey-walkthroughs-intranet");
            data.AddParam("@ProjectID", this.ProjectID);
            dt = data.GetData(true, "Survey.WalkThroughList");
            theList = new UserSurvey[dt.Rows.Count];
            foreach (DataRow row in dt.Rows)
            {
                theList[counter] = new UserSurvey();
                theList[counter].LoadRecord(row, "Survey.WalkThrougList");

                CMM.Personnel personnel = new CMM.Personnel(theList[counter].WalkThroughBy);
                theList[counter].WalkThroughByName = Functions.cmm_defaultValue(personnel.Name, "N/A");
                counter++;
            }

            return theList;
        }

        public void ClearWalkThroughData()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-remove-walkthrough-data");
                data.AddParam("@ProjectID", this.ProjectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.ReOpen()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", this.ProjectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            this.Notes = Functions.AddNote(this.Notes, "Survey Re-Opened");
            this.Update("Notes", this.Notes, true);

        }

        public void ClearIPAddresses(int surveyQuestionTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-remove-ipaddress-data");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyQuestionTypeID", surveyQuestionTypeID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.ClearIPAddresses()", Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", this.ProjectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }


        }
        public static int CopySurvey(int toProjectID, int fromProjectID, int startOrder, bool removeOldSurvey)
        {
            //if we want to remove all the old survey stuff
            if (removeOldSurvey)
            {
                SurveyRemove(toProjectID);
            }

            //let's copy the CustomMessage
            Project.CopyCustomMessages(toProjectID, fromProjectID);

            //load everything from the from survey
            Project fromProject = new CMM.Project(fromProjectID, "all");

            //loop through each question and add the question
            int showOrder = 0;

            for (int questionCounter = 0; questionCounter < fromProject.SurveyQuestions.Length; questionCounter++)
            {
                #region
                //get the question to work with
                SurveyQuestion fromSurveyQuestion = fromProject.SurveyQuestions[questionCounter];


                //let's copy the question and get the new survey question id
                int newSurveyQuestionID = 0;
                newSurveyQuestionID = fromSurveyQuestion.Copy(toProjectID, true);

                fromSurveyQuestion.TempCopySurveyQuestionID = newSurveyQuestionID;

                //this will update the SQID that the question was copied from so we 
                //can look back later
                showOrder++;
                CMM.SurveyQuestion.Update(newSurveyQuestionID, "TempCopySurveyQuestionID", fromSurveyQuestion.SurveyQuestionID);
                CMM.SurveyQuestion.Update(newSurveyQuestionID, "QuestionOrder", startOrder);
                CMM.SurveyQuestion.Update(newSurveyQuestionID, "TempShowOrder", showOrder);


                #endregion
            }

            CMM.SurveyQuestion.ReOrder(toProjectID);

            //load all of the ToSurvey
            Project toSurvey = new Project(toProjectID, "all");

            //this will copy all the fields
            CopySurveySubFields(toSurvey);

            toSurvey.LoadQuestions();

            //reload the Response List
            toSurvey.LoadResponseList();

            //let's copy quotas.  Do this before filters, because quota require filters         
            //this will simply copy over the quotas               
            for (int groupCounter = 0; groupCounter < fromProject.Quotas.Length; groupCounter++)
            {
                #region

                CMM.QuotaGroup quotaGroup = fromProject.Quotas[groupCounter];
                int newQuotaGroupID = CMM.QuotaGroup.Copy(toProjectID, quotaGroup.QuotaGroupID);

                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                {
                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                    int newQuotaID = CMM.Quota.Copy(quota.QuotaID, newQuotaGroupID);
                }
                #endregion
            }
            //reload the quotas for the new survey
            toSurvey.LoadQuotas();


            //we are going to loop through the fromSurvey and copy custom params
            //CustomParams don't have options and such and are pretty straight forward.
            //only have to match back two different fields 
            for (int paramCounter = 0; paramCounter < fromProject.CustomParams.Length; paramCounter++)
            {
                //working
                #region
                //get the current CustomParam, make a copy and get the new ID
                CMM.CustomParam param = fromProject.CustomParams[paramCounter];
                int newSurveyQuestionParamID = CMM.CustomParam.Copy(param.SurveyQuestionParamID);

                if (param.SurveyQuestionID > 0)
                {
                    //find the copied from SQID
                    SurveyQuestion findSurveyQuestion = toSurvey.GetSurveyQuestion(param.SurveyQuestionID, true);
                    CustomParam.Update(newSurveyQuestionParamID, "SurveyQuestionID", findSurveyQuestion.SurveyQuestionID);
                }

                if (param.ParamSurveyQuestionID > 0)
                {
                    //find the copied from SQID
                    SurveyQuestion findSurveyQuestion = toSurvey.GetSurveyQuestion(param.ParamSurveyQuestionID, true);
                    CustomParam.Update(newSurveyQuestionParamID, "ParamSurveyQuestionID", findSurveyQuestion.SurveyQuestionID);
                }
                #endregion
            }
            //We don't need the custom params reload (don't wast the server
            toSurvey.LoadParams();

            //now let's loop through all the options and add those
            for (int filterCounter = 0; filterCounter < fromProject.Filters.Length; filterCounter++)
            {
                #region
                Filters filter = fromProject.Filters[filterCounter];
                filter.GetParams();

                //copy the filter to the new survey and store the NewID
                filter.TempCopySurveyOptionID = CMM.Filters.Copy(filter.SurveyOptionID, toProjectID);

                //check to see if the SurveQuestionID needs to be replaced
                if (filter.SurveyQuestionID > 0)
                {
                    //this works
                    #region
                    CMM.SurveyQuestion tempSurveyQuestion = toSurvey.GetSurveyQuestion(filter.SurveyQuestionID, true);
                    if (tempSurveyQuestion.SurveyQuestionID > 0)
                    {
                        CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionID", tempSurveyQuestion.SurveyQuestionID);
                    }
                    #endregion
                }

                if (filter.SurveyQuotaID > 0)
                {
                    #region
                    CMM.Quota tempSurveyQuota = toSurvey.GetQuota(filter.SurveyQuotaID, true);
                    if (tempSurveyQuota.QuotaID > 0)
                    {
                        CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuotaID", tempSurveyQuota.QuotaID);
                    }
                    #endregion
                }

                if (filter.SurveyQuestionResponseID > 0)
                {
                    #region
                    CMM.ResponseList option = toSurvey.GetResponseItem(filter.SurveyQuestionResponseID, true);
                    if (option.SurveyQuestionResponseID > 0)
                    {
                        CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionResponseID", option.SurveyQuestionResponseID);
                    }
                    #endregion
                }

                if (filter.SurveyQuestionParamID > 0)
                {
                    #region
                    CMM.CustomParam param = toSurvey.GetCustomParam(filter.SurveyQuestionParamID);
                    CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionParamID", param.TempCopySurveyQuestionParamID);
                    #endregion
                }


                //loop through all the FilterOptions
                for (int optionCounter = 0; optionCounter < filter.FilterOptions.Length; optionCounter++)
                {
                    #region
                    CMM.FilterOptions option = filter.FilterOptions[optionCounter];

                    //Add the Filter Options
                    int newSurveyOptionParamID = CMM.FilterOptions.Copy(option.SurveyOptionsParamID, filter.TempCopySurveyOptionID);
                    option.TempCopySurveyOptionsParamID = newSurveyOptionParamID;

                    if (option.OptionSurveyQuestionID > 0)
                    {
                        //this works
                        #region
                        CMM.SurveyQuestion tempSurveyQuestion = toSurvey.GetSurveyQuestion(option.OptionSurveyQuestionID, true);
                        if (tempSurveyQuestion.SurveyQuestionID > 0)
                        {
                            CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuestionID", tempSurveyQuestion.SurveyQuestionID);
                        }
                        #endregion
                    }

                    if (option.OptionSurveyQuotaID > 0)
                    {
                        #region
                        CMM.Quota tempSurveyQuota = toSurvey.GetQuota(option.OptionSurveyQuotaID, true);
                        if (tempSurveyQuota.QuotaID > 0)
                        {
                            CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuotaID", tempSurveyQuota.QuotaID);
                        }
                        #endregion
                    }

                    if (option.OptionValueSurveyQuestionID2 > 0)
                    {
                        #region
                        CMM.SurveyQuestion tempSurveyQuestion = toSurvey.GetSurveyQuestion(option.OptionValueSurveyQuestionID2, true);
                        if (tempSurveyQuestion.SurveyQuestionID > 0)
                        {
                            CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionValueSurveyQuestionID2", tempSurveyQuestion.SurveyQuestionID);
                        }
                        #endregion
                    }
                    #endregion
                }

                #endregion
            }

            //copy the email jobs
            //  if (!templateSurvey)
            //{
            //  CMM.EmailJob.CopySurveyList(toProjectID, fromProjectID);
            //}

            //if we are copying a template, then tag which tempalte
            //      if ((fromSurvey.ProjectID == -4) & (firstSurvey))
            //    {
            //      Project.Update(toSurveyID, "MasterTemplateSurveyID", fromSurveyID);
            //}


            //clear out all "TempQuestionIDs"

            CMM.Project.SurveyClean.CleanFilterOptions(toProjectID);

            return toSurvey.SurveyQuestions.Length;
        }

        public static void CopyResponseListExclusions(Project fromProject, Project toProject)
        {
            //let's copy quotas.  Do this before filters, because quota require filters         
            //this will simply copy over the quotas               
            for (int groupCounter = 0; groupCounter < fromProject.Quotas.Length; groupCounter++)
            {
                #region

                CMM.QuotaGroup quotaGroup = fromProject.Quotas[groupCounter];
                int newQuotaGroupID = CMM.QuotaGroup.Copy(toProject.ProjectID, quotaGroup.QuotaGroupID);

                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                {
                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                    int newQuotaID = CMM.Quota.Copy(quota.QuotaID, newQuotaGroupID);
                }
                #endregion
            }

            //reload the quotas for the new survey
            toProject.LoadQuotas();

        }
        public static void CopySurveyQuotas(Project fromProject, Project toProject)
        {
            //let's copy quotas.  Do this before filters, because quota require filters         
            //this will simply copy over the quotas               
            for (int groupCounter = 0; groupCounter < fromProject.Quotas.Length; groupCounter++)
            {
                #region

                CMM.QuotaGroup quotaGroup = fromProject.Quotas[groupCounter];
                int newQuotaGroupID = CMM.QuotaGroup.Copy(toProject.ProjectID, quotaGroup.QuotaGroupID);

                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                {
                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                    int newQuotaID = CMM.Quota.Copy(quota.QuotaID, newQuotaGroupID);
                }
                #endregion
            }

            //reload the quotas for the new survey
            toProject.LoadQuotas();

        }
        public static void CopySurveyParams(Project fromProject, Project toProject)
        {
            //we are going to loop through the fromSurvey and copy custom params
            //CustomParams don't have options and such and are pretty straight forward.
            //only have to match back two different fields 
            for (int paramCounter = 0; paramCounter < fromProject.CustomParams.Length; paramCounter++)
            {
                //working
                #region
                //get the current CustomParam, make a copy and get the new ID
                CMM.CustomParam param = fromProject.CustomParams[paramCounter];
                int newSurveyQuestionParamID = CMM.CustomParam.Copy(param.SurveyQuestionParamID);

                if (param.SurveyQuestionID > 0)
                {
                    //find the copied from SQID
                    SurveyQuestion findSurveyQuestion = toProject.GetSurveyQuestion(param.SurveyQuestionID, true);
                    CustomParam.Update(newSurveyQuestionParamID, "SurveyQuestionID", findSurveyQuestion.SurveyQuestionID);
                }

                if (param.ParamSurveyQuestionID > 0)
                {
                    //find the copied from SQID
                    SurveyQuestion findSurveyQuestion = toProject.GetSurveyQuestion(param.ParamSurveyQuestionID, true);
                    CustomParam.Update(newSurveyQuestionParamID, "ParamSurveyQuestionID", findSurveyQuestion.SurveyQuestionID);
                }
                #endregion
            }
            //We don't need the custom params reload (don't wast the server
            toProject.LoadParams();

        }
        public static void CopySurveyFilters(Project fromProject, Project toProject, string copyType)
        {
            //now let's loop through all the options and add those
            for (int filterCounter = 0; filterCounter < fromProject.Filters.Length; filterCounter++)
            {
                #region
                Filters filter = fromProject.Filters[filterCounter];
                bool copyFilter = false;

                //tag if we want to copy the filter
                switch (copyType)
                {
                    case "All":
                        copyFilter = true;
                        break;
                    case "QuestionFilters":
                        if ((filter.SurveyQuestionID > 0) && (filter.SurveyQuestionResponseID == 0))
                        {
                            copyFilter = true;
                        }
                        break;
                    case "ResponseListFilters":
                        if (filter.SurveyQuestionResponseID > 0)
                        {
                            copyFilter = true;
                        }
                        break;
                    case "QuotaFilters":
                        if (filter.SurveyQuotaID > 0)
                        {
                            copyFilter = true;
                        }
                        break;
                    case "ParameterFilters":
                        if (filter.SurveyQuestionParamID > 0)
                        {
                            copyFilter = true;

                        }
                        break;
                }

                //if we want to copy the filter
                if (copyFilter)
                {
                    filter.GetParams();

                    //copy the filter to the new survey and store the NewID
                    filter.TempCopySurveyOptionID = CMM.Filters.Copy(filter.SurveyOptionID, toProject.ProjectID);

                    //check to see if the SurveQuestionID needs to be replaced
                    if (filter.SurveyQuestionID > 0)
                    {
                        //this works
                        #region
                        CMM.SurveyQuestion tempSurveyQuestion = toProject.GetSurveyQuestion(filter.SurveyQuestionID, true);
                        if (tempSurveyQuestion.SurveyQuestionID > 0)
                        {
                            CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionID", tempSurveyQuestion.SurveyQuestionID);
                        }
                        #endregion
                    }

                    if (filter.SurveyQuotaID > 0)
                    {
                        #region
                        CMM.Quota tempSurveyQuota = toProject.GetQuota(filter.SurveyQuotaID, true);
                        if (tempSurveyQuota.QuotaID > 0)
                        {
                            CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuotaID", tempSurveyQuota.QuotaID);
                        }
                        #endregion
                    }

                    if (filter.SurveyQuestionResponseID > 0)
                    {
                        #region
                        CMM.ResponseList option = toProject.GetResponseItem(filter.SurveyQuestionResponseID, true);
                        if (option.SurveyQuestionResponseID > 0)
                        {
                            CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionResponseID", option.SurveyQuestionResponseID);
                        }
                        #endregion
                    }

                    if (filter.SurveyQuestionParamID > 0)
                    {
                        #region
                        CMM.CustomParam param = toProject.GetCustomParam(filter.SurveyQuestionParamID);
                        CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuestionParamID", param.TempCopySurveyQuestionParamID);
                        #endregion
                    }

                    //loop through all the FilterOptions
                    for (int optionCounter = 0; optionCounter < filter.FilterOptions.Length; optionCounter++)
                    {
                        #region
                        CMM.FilterOptions option = filter.FilterOptions[optionCounter];

                        //Add the Filter Options
                        int newSurveyOptionParamID = CMM.FilterOptions.Copy(option.SurveyOptionsParamID, filter.TempCopySurveyOptionID);
                        option.TempCopySurveyOptionsParamID = newSurveyOptionParamID;

                        if (option.OptionSurveyQuestionID > 0)
                        {
                            //this works
                            #region
                            CMM.SurveyQuestion tempSurveyQuestion = toProject.GetSurveyQuestion(option.OptionSurveyQuestionID, true);
                            if (tempSurveyQuestion.SurveyQuestionID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuestionID", tempSurveyQuestion.SurveyQuestionID);
                            }
                            #endregion
                        }

                        if (option.OptionSurveyQuotaID > 0)
                        {
                            #region
                            CMM.Quota tempSurveyQuota = toProject.GetQuota(option.OptionSurveyQuotaID, true);
                            if (tempSurveyQuota.QuotaID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuotaID", tempSurveyQuota.QuotaID);
                            }
                            #endregion
                        }

                        if (option.OptionValueSurveyQuestionID2 > 0)
                        {
                            #region
                            CMM.SurveyQuestion tempSurveyQuestion = toProject.GetSurveyQuestion(option.OptionValueSurveyQuestionID2, true);
                            if (tempSurveyQuestion.SurveyQuestionID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionValueSurveyQuestionID2", tempSurveyQuestion.SurveyQuestionID);
                            }
                            #endregion
                        }
                        #endregion
                    }
                }


                #endregion
            }
        }
        public static void CopyResetValues(int projectID)
        {
            string localFunction = "Project.CopyResetValues()";
            DatabaseConnect data = new DatabaseConnect();

            if (projectID == 0)
            {
                return;
            }
            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-reset-copy-options");
                data.AddParam("@ProjectID", projectID);
                data.Execute(true);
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
        public string findParameter()
        {
            //find the 
            return "";

        }
        public SurveyQuestion GetNextQuestionHasParameters(int surveyQuestionID)
        {
            CMM.SurveyQuestion returnSurveyQuestion = new SurveyQuestion();
            bool foundNext = false;

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = this.SurveyQuestions[counter];
                CMM.SurveyQuestion tempSurveyQuestion = null;

                if ((surveyQuestionID == -1) && (!foundNext))
                {
                    foundNext = true;
                    //return the first one
                    if (surveyQuestion.HasCustomParameters(this))
                    {
                        return surveyQuestion;
                    }
                }

                if ((surveyQuestion.SurveyQuestionID == surveyQuestionID) || (foundNext))
                {
                    foundNext = true;

                    //we found the current one

                    //see if we are at the end
                    if ((counter + 1) >= this.SurveyQuestions.Length)
                    {
                        return returnSurveyQuestion;
                    }
                    else
                    {
                        tempSurveyQuestion = this.SurveyQuestions[counter + 1];
                        if (tempSurveyQuestion.HasCustomParameters(this))
                        {
                            return tempSurveyQuestion;
                        }
                    }

                }
            }

            return returnSurveyQuestion;
        }
        public SurveyQuestion GetNextQuestionFindReplace(int surveyQuestionID, string searchText)
        {
            CMM.SurveyQuestion returnSurveyQuestion = new SurveyQuestion();
            bool foundNext = false;

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                CMM.SurveyQuestion surveyQuestion = this.SurveyQuestions[counter];
                CMM.SurveyQuestion tempSurveyQuestion = null;

                if ((surveyQuestionID == -1) && (!foundNext))
                {
                    foundNext = true;
                    //return the first one
                    if (surveyQuestion.HasFindReplace(this, searchText))
                    {
                        return surveyQuestion;
                    }
                }

                if ((surveyQuestion.SurveyQuestionID == surveyQuestionID) || (foundNext))
                {
                    foundNext = true;

                    //we found the current one

                    //see if we are at the end
                    if ((counter + 1) >= this.SurveyQuestions.Length)
                    {
                        return returnSurveyQuestion;
                    }
                    else
                    {
                        tempSurveyQuestion = this.SurveyQuestions[counter + 1];
                        if (tempSurveyQuestion.HasFindReplace(this, searchText))
                        {
                            return tempSurveyQuestion;
                        }
                    }

                }
            }

            return returnSurveyQuestion;
        }
        public static string CopySurvey()
        {
            //see if we want to remove
            bool removeCurrentSurvey = Functions.cmm_cbool(Functions.FormData("RemoveCurrentSurvey"));
            int copyToLocation = Functions.cmm_cint(Functions.FormData("CopyToLocation"));
            int copyAfterSurveyQuestionID = Functions.cmm_cint(Functions.FormData("CopyAfterSurveyQuestionID"));
            int toProjectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
            int fromProjectID = Functions.cmm_cint(Functions.FormData("CopyFromProjectID"));
            string[] copySurveyQuestionList = Functions.Split(Functions.FormData("CopySurveyQuestionID"));
            bool copySpecificQuestions = Functions.cmm_cbool(Functions.FormData("CopySpecificQuestions"));
            string[] copyOptions = Functions.Split(Functions.FormData("CopyOptions"));
            bool copyResponseList = Functions.cmm_findValue("ResponseList", Functions.FormData("CopyOptions"));
            Project toProject = null;

            if (toProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "There's a Problem with the Project you are trying to copy to");
            }

            //loop through each question and add the question
            int showOrder = 0;
            int tempShowOrder = 0;

            //load everything from the from survey
            Project fromProject = new CMM.Project(fromProjectID, "all");
            if (fromProject.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a project to copy from");
            }

            //find the starting point to begin adding questions
            switch (copyToLocation)
            {
                case 1://End of Survey
                    showOrder = fromProject.SurveyQuestions.Length;
                    showOrder++;
                    break;
                case 2: //Beginning of Survey
                    showOrder = 0;
                    break;
                case 3: //After Question
                    if (copyAfterSurveyQuestionID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to select a question to copy after");
                    }
                    else
                    {
                        toProject = new CMM.Project(toProjectID, "all");
                        SurveyQuestion findSurveyQuestion = toProject.GetSurveyQuestion(copyAfterSurveyQuestionID);
                        if (findSurveyQuestion.SurveyQuestionID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, "Couldn't find the question to copy after");
                        }

                        //otherwise, set the startign poing
                        showOrder = findSurveyQuestion.QuestionOrder;
                        tempShowOrder = 1;
                    }
                    break;
            }

            //if we want to remove all the old survey stuff
            if (removeCurrentSurvey)
            {
                SurveyRemove(toProjectID);
            }

            //let's copy the CustomMessage
            Project.CopyCustomMessages(toProjectID, fromProjectID);

            for (int questionCounter = 0; questionCounter < fromProject.SurveyQuestions.Length; questionCounter++)
            {
                #region
                //get the question to work with
                SurveyQuestion fromSurveyQuestion = fromProject.SurveyQuestions[questionCounter];
                bool copyQuestion = false;

                //check to see if we want to copy the question
                if (!copySpecificQuestions)
                {
                    copyQuestion = true;
                }
                else
                {
                    //go through all the questions and see if this is a question we want to copy
                    for (int copyQuestionCounter = 0; copyQuestionCounter < copySurveyQuestionList.Length; copyQuestionCounter++)
                    {
                        int copySurveyQuestionID = Functions.cmm_cint(copySurveyQuestionList[copyQuestionCounter]);
                        if ((copySurveyQuestionID > 0) && (copySurveyQuestionID == fromSurveyQuestion.SurveyQuestionID))
                        {
                            copyQuestion = true;
                            break;
                        }

                    }
                }

                //only if we want to copy the question
                if (copyQuestion)
                {
                    //let's copy the question and get the new survey question id
                    int newSurveyQuestionID = fromSurveyQuestion.Copy(toProjectID, copyResponseList);
                    fromSurveyQuestion.TempCopySurveyQuestionID = newSurveyQuestionID;

                    //this will update the SQID that the question was copied from so we 
                    //can look back later
                    tempShowOrder++;
                    CMM.SurveyQuestion.Update(newSurveyQuestionID, "TempCopySurveyQuestionID", fromSurveyQuestion.SurveyQuestionID);
                    CMM.SurveyQuestion.Update(newSurveyQuestionID, "QuestionOrder", showOrder);
                    CMM.SurveyQuestion.Update(newSurveyQuestionID, "TempShowOrder", tempShowOrder);
                }
                #endregion
            }

            //now let's reorder everything
            CMM.SurveyQuestion.ReOrder(toProjectID);

            //load the new survey
            toProject = new Project(toProjectID, "all");

            //this will copy all the fields
            CopySurveySubFields(toProject);

            toProject.LoadQuestions();

            //reload the Response List
            toProject.LoadResponseList();

            for (int counter = 0; counter < copyOptions.Length; counter++)
            {
                string copyOption = copyOptions[counter];
                switch (copyOption)
                {
                    case "ResponseList":
                        //this is decided earlier
                        break;
                    case "Quotas":
                        CopySurveyQuotas(fromProject, toProject);
                        break;
                    case "Parameters":
                        CopySurveyParams(fromProject, toProject);
                        break;
                    case "QuestionFilters":
                        CopySurveyFilters(fromProject, toProject, copyOption);
                        break;
                    case "ResponseListFilters":
                        CopySurveyFilters(fromProject, toProject, copyOption);
                        break;
                    case "QuotaFilters":
                        CopySurveyFilters(fromProject, toProject, copyOption);
                        break;
                    case "ParameterFilters":
                        CopySurveyFilters(fromProject, toProject, copyOption);
                        break;
                    case "Markets":
                        // SurveyMarket.Copy(fromProject.SalesOrderID, toProject.SalesOrderID);
                        break;
                    case "Rooms":
                        // SurveyRoom.Copy(fromProject.SalesOrderID, toProject.SalesOrderID);
                        break;
                    case "RoomMarkets":
                        //this will only work if Markets and Rooms are copied
                        //SurveyRoomMarket.Copy(toProject.SalesOrderID);
                        break;
                }
            }

            //clear out all "TempSurveyIDs"
            CopyResetValues(toProject.ProjectID);

            return CMM.JSON.jsonWrite(true, "success");

        }


        public static string MergeSurveyData(int mergeToProjectID, int mergeToSurveyQuestionID, int mergeFromSurveyQuestionID)
        {
            //validate
            #region
            if (mergeToProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find project");
            }

            if (mergeToSurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a question to merge to");
            }

            if (mergeFromSurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a question to merge From");
            }
            #endregion

            //load some projects
            CMM.Project mergeToProject = new Project(mergeToProjectID, "all");
            CMM.SurveyQuestion mergeFromSurveyQuestion = new SurveyQuestion(mergeFromSurveyQuestionID);
            CMM.Project mergeFromProject = new Project(mergeFromSurveyQuestion.ProjectID);
            CMM.SurveyQuestion mergeToSurveyQuesiton = new SurveyQuestion(mergeToSurveyQuestionID);

            //if it's a station roster question, then we need to create the roster
            if (mergeFromSurveyQuestion.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_STATION_ROSTER)
            {
                mergeFromSurveyQuestion.GetResponseList();
                mergeToSurveyQuesiton.GetResponseList();

                for (int responseListCounter = 0; responseListCounter < mergeFromSurveyQuestion.ResponseList.Length; responseListCounter++)
                {
                    CMM.ResponseList responseOption = mergeFromSurveyQuestion.ResponseList[responseListCounter];

                    int numericResponseOption = Functions.cmm_cint(responseOption.OptionValue);
                    string newOptionValue = responseOption.OptionValue;

                    if ((numericResponseOption < 80) && (responseOption.OptionStationID > 0))
                    {
                        newOptionValue = responseOption.OptionValue + "_" + responseOption.OptionStationID.ToString();
                    }

                    //now see if new question has that response
                    bool responseFound = false;
                    for (int toResposeListCounter = 0; toResposeListCounter < mergeToSurveyQuesiton.ResponseList.Length; toResposeListCounter++)
                    {
                        CMM.ResponseList toResponseOption = mergeToSurveyQuesiton.ResponseList[toResposeListCounter];

                        if (toResponseOption.OptionValue == responseOption.OptionValue)
                        {
                            responseFound = true;
                            break;
                        }
                    }

                    //only if it's not found do we want to add it
                    if (!responseFound)
                    {
                        ResponseList addResponseOption = new ResponseList();
                        addResponseOption.OptionValue = newOptionValue;
                        addResponseOption.OptionStationID = responseOption.OptionStationID;
                        addResponseOption.EnglishOptionText = responseOption.EnglishOptionText;
                        addResponseOption.SurveyQuestionID = mergeToSurveyQuestionID;
                        addResponseOption.Add();

                    }


                }



            }

            if (mergeFromSurveyQuestion.SurveyQuestionTypeID == CMM.Globals.QUESTIONTYPE_MARKET_BY_ZIP)
            {
                ///change
                mergeToSurveyQuesiton.Update("SurveyQuestionTypeID", CMM.Globals.QUESTIONTYPE_RESPONSELIST);

                mergeToSurveyQuesiton.GetResponseList();
            }

            mergeFromProject.LoadUserSurveyRecords();
            mergeFromProject.LoadSurveyData();

            mergeToProject.LoadUserSurveyRecords();

            //filter out only Valid Records
            for (int counter = 0; counter < mergeFromProject.UserSurvey.Length; counter++)
            {
                CMM.UserSurvey userSurvey = mergeFromProject.UserSurvey[counter];
                userSurvey.ValidRecord = false;

                if (userSurvey.FinalStatus == "COM")
                {
                    userSurvey.ValidRecord = true;
                }
            }
            mergeFromProject.UserSurvey = Array.FindAll(mergeFromProject.UserSurvey, x => x.ValidRecord);
            mergeFromProject.UserSurvey = Array.FindAll(mergeFromProject.UserSurvey, x => x.WalkThrough == false);

            for (int userSurveyCounter = 0; userSurveyCounter < mergeFromProject.UserSurvey.Length; userSurveyCounter++)
            {
                CMM.UserSurvey fromUserSurvey = mergeFromProject.UserSurvey[userSurveyCounter];
                int dataID = fromUserSurvey.GetDataID(mergeFromSurveyQuestionID);

                //let's see if we have this user already in the ToProject
                int toUserSurveyID = 0;
                for (int toUserSurveyCounter = 0; toUserSurveyCounter < mergeToProject.UserSurvey.Length; toUserSurveyCounter++)
                {
                    CMM.UserSurvey toUserSurvey = mergeToProject.UserSurvey[toUserSurveyCounter];
                    if (toUserSurvey.MergeUserSurveyID == fromUserSurvey.UserSurveyID)
                    {
                        toUserSurveyID = toUserSurvey.UserSurveyID;
                        break;
                    }
                }

                //if we coudln't find it then we want to add it
                if (toUserSurveyID == 0)
                {
                    toUserSurveyID = CMM.UserSurvey.CreateUserSurveyIDV2(mergeToProject, fromUserSurvey.SurveyPanelID, fromUserSurvey.SurveyPanelUserID, "", "", "", "", "", false, 0, 0, 0, 0);
                    CMM.UserSurvey.Update(toUserSurveyID, "MergeUserSurveyID", fromUserSurvey.UserSurveyID);
                    CMM.UserSurvey.Update(toUserSurveyID, "FinalStatus", "COM");
                }


                if (toUserSurveyID > 0)
                {
                    CMM.UserSurveyData userData = null;
                    string[] userDataArray = null;
                    string newDataValue = "";
                    CMM.UserSurvey toUserSurvey = new UserSurvey();
                    switch (mergeFromSurveyQuestion.SurveyQuestionTypeID)
                    {
                        case CMM.Globals.QUESTIONTYPE_STATION_ROSTER:
                            #region
                            userData = UserSurveyData.DataByDataID(dataID);

                            userDataArray = Functions.Split(userData.Answer);
                            newDataValue = "";
                            for (int counter = 0; counter < userDataArray.Length; counter++)
                            {
                                string oldDataValue = Functions.cmm_cstr(userDataArray[counter]);
                                if (!string.IsNullOrEmpty(oldDataValue))
                                {
                                    for (int responseListCounter = 0; responseListCounter < mergeFromSurveyQuestion.ResponseList.Length; responseListCounter++)
                                    {
                                        CMM.ResponseList responseOption = mergeFromSurveyQuestion.ResponseList[responseListCounter];

                                        if (responseOption.OptionValue == oldDataValue)
                                        {
                                            int numericResponseOption = Functions.cmm_cint(responseOption.OptionValue);
                                            string newOptionValue = responseOption.OptionValue;

                                            if ((numericResponseOption < 80) && (responseOption.OptionStationID > 0))
                                            {
                                                newOptionValue = responseOption.OptionValue + "_" + responseOption.OptionStationID.ToString();
                                            }

                                            if (!string.IsNullOrEmpty(newDataValue))
                                            {
                                                newDataValue += ",";
                                            }
                                            newDataValue += newOptionValue;
                                            break;
                                        }



                                    }
                                }
                            }

                            //now write the data
                            toUserSurvey = new UserSurvey(toUserSurveyID);

                            toUserSurvey.WriteData(mergeToProject, mergeToSurveyQuestionID, 0, newDataValue, "", 0);
                            #endregion
                            break;
                        case CMM.Globals.QUESTIONTYPE_MARKET_BY_ZIP:
                            #region
                            userData = UserSurveyData.DataByDataID(dataID);

                            int marketID = fromUserSurvey.SurveyZipMarketID;
                            newDataValue = Functions.cmm_leadingZeros(marketID, 4);

                            bool responseOptionFound = false;
                            for (int responseListCounter = 0; responseListCounter < mergeToSurveyQuesiton.ResponseList.Length; responseListCounter++)
                            {
                                CMM.ResponseList responseOption = mergeToSurveyQuesiton.ResponseList[responseListCounter];

                                if (responseOption.OptionValue == newDataValue)
                                {
                                    responseOptionFound = true;
                                    break;
                                }
                            }

                            if (!responseOptionFound)
                            {
                                CMM.Market cmmMarket = new Market(marketID);
                                ResponseList addResponseOption = new ResponseList();
                                addResponseOption.OptionValue = newDataValue;
                                addResponseOption.EnglishOptionText = cmmMarket.MarketName;
                                addResponseOption.SurveyQuestionID = mergeToSurveyQuestionID;
                                addResponseOption.Add();
                                mergeToSurveyQuesiton.GetResponseList();
                            }



                            //now write the data
                            toUserSurvey = new UserSurvey(toUserSurveyID);

                            toUserSurvey.WriteData(mergeToProject, mergeToSurveyQuestionID, 0, newDataValue, "", 0);
                            #endregion
                            break;
                        default:
                            CMM.UserSurvey.CopyData(toUserSurveyID, dataID, mergeToProjectID, mergeToSurveyQuestionID);

                            //see if we have secondary data
                            dataID = fromUserSurvey.GetDataID(mergeFromSurveyQuestionID, 1);
                            if (dataID != 0)
                            {
                                CMM.UserSurvey.CopyData(toUserSurveyID, dataID, mergeToProjectID, mergeToSurveyQuestionID);
                            }

                            break;

                    }

                }
            }

            //finished
            return CMM.JSON.jsonWrite(true, "Process has been completed");
        }
        public static string MergeSurveyDataBulk(int mergeToProjectID, int mergeType, string mergeToSurveyQuestionList, string mergeFromProjectList, int mergeFromSurveyQuestionID)
        {
            string[] mergeToSurveyQuestionArray = Functions.Split(mergeToSurveyQuestionList);
            string[] mergeFromProjectArray = Functions.Split(mergeFromProjectList);

            int mergeToSurveyQuestionID = 0;

            //single option
            if (mergeType == 2)
            {
                if (mergeToSurveyQuestionArray.Length == 1)
                {
                    mergeToSurveyQuestionID = Functions.cmm_cint(mergeToSurveyQuestionArray[0]);
                }


                return MergeSurveyData(mergeToProjectID, mergeToSurveyQuestionID, mergeFromSurveyQuestionID);

            }
            //validate
            #region
            if (mergeToProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find project");
            }

            #endregion

            CMM.Project toProject = new Project(mergeToProjectID);

            for (int projectCounter = 0; projectCounter < mergeFromProjectArray.Length; projectCounter++)
            {
                int fromProjectID = Functions.cmm_cint(mergeFromProjectArray[projectCounter]);

                if (fromProjectID > 0)
                {
                    CMM.Project fromProject = new Project(fromProjectID);
                    fromProject.LoadQuestions();

                    for (int surveyQuestionCounter = 0; surveyQuestionCounter < mergeToSurveyQuestionArray.Length; surveyQuestionCounter++)
                    {
                        mergeToSurveyQuestionID = Functions.cmm_cint(mergeToSurveyQuestionArray[surveyQuestionCounter]);
                        CMM.SurveyQuestion mergeToSurveyQuestion = new SurveyQuestion(mergeToSurveyQuestionID);


                        //find the same question label
                        CMM.SurveyQuestion fromSurveyQuestion = SurveyQuestion.Find(fromProject.SurveyQuestions, mergeToSurveyQuestion.StoreQuestion);
                        MergeSurveyData(mergeToProjectID, mergeToSurveyQuestionID, fromSurveyQuestion.SurveyQuestionID);

                    }
                }
            }

            //finished
            return CMM.JSON.jsonWrite(true, "Process has been completed");
        }
        public static void CopyQuotas(int toSurveyID, int fromSurveyID)
        {
            Project toSurvey = new Project(toSurveyID, "all");
            Project fromSurvey = new Project(fromSurveyID, "all");

            //let's copy quotas.  Do this before filters, because quota require filters         
            //this will simply copy over the quotas               
            for (int groupCounter = 0; groupCounter < fromSurvey.Quotas.Length; groupCounter++)
            {
                #region

                CMM.QuotaGroup quotaGroup = fromSurvey.Quotas[groupCounter];
                int newQuotaGroupID = CMM.QuotaGroup.Copy(toSurveyID, quotaGroup.QuotaGroupID);

                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                {
                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                    int newQuotaID = CMM.Quota.Copy(quota.QuotaID, newQuotaGroupID);
                }
                #endregion
            }
            //reload the quotas for the new survey
            toSurvey.LoadQuotas();


            //now let's loop through all the options and add those
            for (int filterCounter = 0; filterCounter < fromSurvey.Filters.Length; filterCounter++)
            {
                #region
                Filters filter = fromSurvey.Filters[filterCounter];
                filter.GetParams();


                if (filter.SurveyQuotaID > 0)
                {
                    #region
                    //copy the filter to the new survey and store the NewID
                    filter.TempCopySurveyOptionID = CMM.Filters.Copy(filter.SurveyOptionID, toSurveyID);

                    CMM.Quota tempSurveyQuota = toSurvey.GetQuota(filter.SurveyQuotaID, true);
                    if (tempSurveyQuota.QuotaID > 0)
                    {
                        CMM.Filters.Update(filter.TempCopySurveyOptionID, "SurveyQuotaID", tempSurveyQuota.QuotaID);
                    }
                    #endregion

                    //loop through all the FilterOptions
                    for (int optionCounter = 0; optionCounter < filter.FilterOptions.Length; optionCounter++)
                    {
                        #region
                        CMM.FilterOptions option = filter.FilterOptions[optionCounter];

                        //Add the Filter Options
                        int newSurveyOptionParamID = CMM.FilterOptions.Copy(option.SurveyOptionsParamID, filter.TempCopySurveyOptionID);
                        option.TempCopySurveyOptionsParamID = newSurveyOptionParamID;

                        if (option.OptionSurveyQuestionID > 0)
                        {
                            //this works
                            #region
                            CMM.SurveyQuestion tempSurveyQuestion = toSurvey.GetSurveyQuestion(option.OptionSurveyQuestionID, true);
                            if (tempSurveyQuestion.SurveyQuestionID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuestionID", tempSurveyQuestion.SurveyQuestionID);
                            }
                            #endregion
                        }

                        if (option.OptionSurveyQuotaID > 0)
                        {
                            #region
                            CMM.Quota tempSurveyQuota1 = toSurvey.GetQuota(option.OptionSurveyQuotaID, true);
                            if (tempSurveyQuota1.QuotaID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionSurveyQuotaID", tempSurveyQuota1.QuotaID);
                            }
                            #endregion
                        }

                        if (option.OptionValueSurveyQuestionID2 > 0)
                        {
                            #region
                            CMM.SurveyQuestion tempSurveyQuestion = toSurvey.GetSurveyQuestion(option.OptionValueSurveyQuestionID2, true);
                            if (tempSurveyQuestion.SurveyQuestionID > 0)
                            {
                                CMM.FilterOptions.Update(option.TempCopySurveyOptionsParamID, "OptionValueSurveyQuestionID2", tempSurveyQuestion.SurveyQuestionID);
                            }
                            #endregion
                        }
                        #endregion
                    }
                }



                #endregion
            }


        }
        public static void CopySurveySubFields(Project project)
        {

            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                SurveyQuestion foundSurveyQuestion = new SurveyQuestion();
                int tempCopySurveyQuestionID = 0;

                if (surveyQuestion.BlockSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.BlockSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("BlockSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.CoinFlipSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.CoinFlipSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("CoinFlipSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.Param_ExcludeResponses_SurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.Param_ExcludeResponses_SurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("Param_ExcludeResponses_SurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.Param_ExcludeResponses_SurveyQuestionID2 > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.Param_ExcludeResponses_SurveyQuestionID2;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("Param_ExcludeResponses_SurveyQuestionID2", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.Param_IncludeOnlyResponses_SurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.Param_IncludeOnlyResponses_SurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("Param_IncludeOnlyResponses_SurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.Param_ResponseListSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.Param_ResponseListSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);

                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("Param_ResponseListSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.SkipToSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.SkipToSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("SkipToSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.UpdateSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.UpdateSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("UpdateSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }

                if (surveyQuestion.UseSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.UseSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("UseSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }


                if (surveyQuestion.Param_HeaderSurveyQuestionID > 0)
                {
                    //find the surveyquestion for this block
                    tempCopySurveyQuestionID = surveyQuestion.Param_HeaderSurveyQuestionID;
                    foundSurveyQuestion = project.GetSurveyQuestion(tempCopySurveyQuestionID, true);
                    if (foundSurveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Update("Param_HeaderSurveyQuestionID", foundSurveyQuestion.SurveyQuestionID);
                    }
                }
            }

        }
        public static DropDownData[] TemplateGroupDropDown(int projectTypeID, string sortType)
        {

            Project[] surveyList = CMM.Project.ActiveList(projectTypeID, sortType);
            DropDownData[] dropDownList = new DropDownData[surveyList.Length + 1];
            int rowCounter = 0;

            dropDownList[rowCounter] = new DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose Module --";
            rowCounter++;

            for (int counter = 0; counter < surveyList.Length; counter++)
            {
                Project project = surveyList[counter];
                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = project.ProjectID.ToString();
                dropDownList[rowCounter].DropDownDescription = project.ProjectNameFull;
                rowCounter++;
            }

            return dropDownList;


        }
        public static Project[] ActiveList(int projectTypeID, string sortType = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] surveyList = null;
            int counter = 0;


            data.StoredProcedure = "SurveyActive_List";
            data.AddParam("@Type", "online-list");
            data.AddParam("@projectType", projectTypeID);
            dt = data.GetData(true, "Survey.ActiveList");
            surveyList = new CMM.Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                surveyList[counter] = new CMM.Project();
                surveyList[counter].LoadRecord(row);
                counter++;
            }


            return surveyList;
        }

        public static Project[] OutOfFieldList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;


            data.StoredProcedure = "SurveyActive_List";
            data.AddParam("@Type", "out-of-field-list");
            dt = data.GetData(true, "Survey.OutOfFieldList");
            projectList = new CMM.Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                projectList[counter] = new CMM.Project();
                projectList[counter].LoadRecord(row);
                counter++;
            }


            return projectList;
        }
        public static Project[] ReportCompletedList(string reportCompletedDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.Project[] projectList = null;
            int counter = 0;


            data.StoredProcedure = "SurveyActive_List";
            data.AddParam("@Type", "report-completed-date");
            data.AddParam("@ReportCompletedDate", reportCompletedDate);
            dt = data.GetData(true, "Project.ReportCompletedList");
            projectList = new CMM.Project[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                projectList[counter] = new CMM.Project();
                projectList[counter].LoadRecord(row);
                counter++;
            }


            return projectList;
        }

        public void UpdateQuotaCount()
        {
            UpdateQuotaCount(this.ProjectID);
            return;
        }
        public string EmailQuotaBlock()
        {
            string quotaTable = "";

            quotaTable += "<table border=\"0\" cellspacing=\"1\" cellpadding=\"1\">";
            quotaTable += "     <tr>";
            quotaTable += "          <th width=\"150\" align=\"center\">Group</th>";
            quotaTable += "          <th width=\"150\" align=\"center\">Quota</th>";
            quotaTable += "          <th width=\"75\" align=\"center\">Target</th>";
            quotaTable += "          <th width=\"75\" align=\"center\">Adjusted</th>";
            quotaTable += "          <th width=\"75\" align=\"center\">Completes</th>";
            quotaTable += "          <th width=\"75\" align=\"center\">Remaining</th>";
            quotaTable += "     </tr>";

            for (int groupCounter = 0; groupCounter < this.Quotas.Length; groupCounter++)
            {
                QuotaGroup group = new QuotaGroup();
                group = this.Quotas[groupCounter];

                for (int quotaCounter = 0; quotaCounter < group.Quotas.Length; quotaCounter++)
                {
                    Quota quota = new Quota();
                    quota = group.Quotas[quotaCounter];

                    quotaTable += "<tr>";
                    quotaTable += "     <td width=\"150\" align=\"left\">" + quota.GroupName + "</td>";
                    quotaTable += "     <td width=\"150\" align=\"left\">" + quota.QuotaName + "</td>";
                    quotaTable += "     <td width=\"75\" align=\"right\">" + quota.WebTarget + "</td>";
                    quotaTable += "     <td width=\"75\" align=\"right\">" + quota.WebCompletes + "</td>";
                    quotaTable += "     <td width=\"75\" align=\"right\">" + quota.WebRemaining + "</td>";
                    quotaTable += "</tr>";
                }
            }

            quotaTable += "</table>";

            return quotaTable;

        }
        public string EmailScreenBlock()
        {
            //open up a LOG to track the processing
            if (this.ProjectTypeID != Globals.CALLOUT)
            {
                return "";
            }

            CalloutScreen screen = new CalloutScreen(StationID);
            string screenText = "";

            screenText += "<br><br><strong>Station Screen</strong><br><br>";
            screenText += "<strong>Demo:</strong><br>";
            screenText += Functions.cmm_text(screen.ScreenDemo) + "<br><br>";
            screenText += "<strong>Listening:</strong><br>";
            screenText += Functions.cmm_text(screen.ScreenListening) + "<br><br>";
            screenText += "<strong>Race:</strong><br>";
            screenText += Functions.cmm_text(screen.ScreenRace) + "<br><br>";

            return screenText;

        }
        public int TotalCompletes()
        {
            if (this.Quotas == null)
            {
                this.LoadQuotas();
            }

            CMM.Quota quota = new CMM.Quota();
            quota = this.GetQuota("TOTAL, -TOTAL");

            if (quota != null)
            {
                return quota.WebCompletes;
            }
            else
            {
                return 0;
            }
        }
        public int TotalTarget()
        {
            if (this.Quotas == null)
            {
                this.LoadQuotas();
            }

            CMM.Quota quota = new CMM.Quota();
            quota = this.GetQuota("TOTAL, -TOTAL");

            if (quota != null)
            {
                return quota.WebTarget;
            }
            else
            {
                return 0;
            }
        }
        public UserSurvey[] SurveyPanelWalkThroughList(int surveyPanelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@type", "surveypanel-walkthrough-records");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, "Survey.SurveyPanelWalkThroughList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "SurveyPanelWalkThroughList", "SurveyPanel");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.SurveyPanelWalkThroughList", Functions.WebsiteRootLocation());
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
        public UserSurvey[] SurveyPanelCompleteList(int surveyPanelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@type", "surveypanel-completed-records");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, "Survey.SurveyPanelCompleteList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "SurveyPanelCompleteList");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.SurveyPanelCompleteList", Functions.WebsiteRootLocation());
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
        public UserSurvey[] SurveyPanelNotQualifiedList(int surveyPanelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@type", "surveypanel-notqualified-records");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, "Survey.SurveyPanelNotQualifiedList");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "SurveyPanelNotQualifiedList");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.SurveyPanelNotQualifiedList", Functions.WebsiteRootLocation());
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
        public UserSurvey[] SurveyPanelNotQualifiedListByStatus(int surveyPanelID, string finalStatus)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurvey[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@type", "surveypanel-notqualified-records-by-status");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@NotQualified", finalStatus);
                dt = data.GetData(true, "Survey.SurveyPanelNotQualifiedListByStatus");
                theList = new UserSurvey[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new UserSurvey();
                    theList[counter].LoadRecord(row, "SurveyPanelNotQualifiedListByStatus");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.SurveyPanelNotQualifiedListByStatus", Functions.WebsiteRootLocation());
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
        public SurveyPanel.Counts[] SurveyPanelNotQualifiedCounts(int surveyPanelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyPanel.Counts[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SurveyPanel_Survey_Process";
                data.AddParam("@type", "surveypanel-notqualified-count");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                dt = data.GetData(true, "Survey.SurveyPanelNotQualifiedCounts");
                theList = new SurveyPanel.Counts[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyPanel.Counts();
                    theList[counter].NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords"));
                    theList[counter].FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus");
                    theList[counter].FinalStatusDescription = DatabaseConnect.DataRowField(row, "Description");

                    theList[counter].FinalStatusDescription = CMM.Disposition.BuildFinalStatus(theList[counter].FinalStatus, theList[counter].FinalStatusDescription);

                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.SurveyPanelNotQualifiedCounts", Functions.WebsiteRootLocation());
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
        public bool IsSurveyActive()
        {
            if ((string.IsNullOrEmpty(Functions.cmm_date(this.SurveyStartDate))) || (string.IsNullOrEmpty(Functions.cmm_date(this.SurveyEndDate))))
            {
                return false;
            }

            if (!Functions.cmm_validDate(DateTime.Now.ToString(), Functions.cmm_cstr(this.SurveyStartDate), "m"))
            {
                return false;
            }

            if (!Functions.cmm_validDate(Functions.cmm_cstr(this.SurveyEndDate), DateTime.Now.ToString(), "m"))
            {
                return false;
            }

            return true;

        }
        public string QuotaQueueLink(int quotaID, int surveyPanelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            int numRecords = 0;
            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-queue-count");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@SurveyPanelID", surveyPanelID);
                data.AddParam("@QuotaID", quotaID);
                numRecords = Functions.cmm_cint(data.GetField("NumRecords", true, "Survey.QuotaQueueLink"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Survey.QuotaQueueLink", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            string returnLink = "";

            if (numRecords > 0)
            {
                string url = Functions.WebsiteRootLocation() + "salesorder/quota-queue/survey-quota-queue.aspx?ProjectID=" + this.ProjectID + "&QuotaID=" + quotaID + "&SurveyPanelID=" + surveyPanelID;
                returnLink = CMM.Links.Link(url, numRecords.ToString());
            }
            else

            {
                returnLink = numRecords.ToString();
            }

            return returnLink;

        }
        public string QuotaFinalStatusCount(int quotaID)
        {

            DatabaseConnect data = new DatabaseConnect();
            int numRecords = 0;
            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@type", "survey-quota-finalstatus-count");
                data.AddParam("@QuotaID", quotaID);
                numRecords = Functions.cmm_cint(data.GetField("NumRecords", true, "Survey.QuotaFinalStatusCount"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Survey.QuotaFinalStatusCount", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }



            return numRecords.ToString();

        }



        private int GetNumWalkthroughs()
        {

            DatabaseConnect data = new DatabaseConnect();
            int numRecords = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@type", "survey-walkthrough-count");
                data.AddParam("@ProjectID", this.ProjectID);
                numRecords = Functions.cmm_cint(data.GetField("NumRecords", true, "Function: GetNumWalkthroughs"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.GetNumWalkthroughs", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return numRecords;
        }
        private int GetAvgDuration()
        {

            DatabaseConnect data = new DatabaseConnect();
            int numMinutes = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@type", "survey-duration-average");
                data.AddParam("@ProjectID", this.ProjectID);
                numMinutes = Functions.cmm_cint(data.GetField("avgMinutes", true, "Function: GetAvgDuration"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.GetAvgDuration", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return numMinutes;
        }
        private int GetAvgCompletionTime()
        {

            DatabaseConnect data = new DatabaseConnect();
            int numMinutes = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@type", "survey-completion-time-avg");
                data.AddParam("@ProjectID", this.ProjectID.ToString());
                numMinutes = Functions.cmm_cint(data.GetField("AvgMinutes", true, "Function: GetAvgCompletionTime"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.GetAvgCompletionTime", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return numMinutes;
        }
        private int GetModeCompletionTime()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int numTimes = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@type", "survey-completion-time-mode");
                data.AddParam("@ProjectID", this.ProjectID);
                dt = data.GetData(true, "Function: project.GetModeCompletionTime");
                foreach (DataRow row in dt.Rows)
                {
                    this.ModeCompletionTime = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyCompletionLengthMins"));
                    numTimes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTimes"));
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.GetModeCompletionTime", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
                dt.Dispose();
            }

            return numTimes;
        }
        private int GetMinCompletionTime()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int numTimes = 0;

            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@type", "survey-completion-time-min");
                data.AddParam("@ProjectID", this.ProjectID);
                dt = data.GetData(true, "Function project.GetMinCompletionTime");
                foreach (DataRow row in dt.Rows)
                {
                    this.MinCompletionTime = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyCompletionLengthMins"));
                    numTimes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTimes"));
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.GetMinCompletionTime", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
                dt.Dispose();
            }

            return numTimes;
        }
        public void Survey_ReprocessQuotas_Intialize(long surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (surveyID == 0)
            {
                return;
            }


            data.StoredProcedure = "SurveyQuotas_Process";
            data.AddParam("@type", "survey-quota-reprocess-intialize");
            data.AddParam("@ProjectID", surveyID);
            data.Execute();
            return;


        }

        public bool CheckCompleteStatus(UserSurvey usersurvey, bool returnJson = false)
        {
            //This will bring in a SurveyID and check to see if
            //thstringe survey is still open (within the date range)

            if (usersurvey.FinalStatus == "COM")
            {
                CMM.Project project = new Project(usersurvey.ProjectID);
                int websiteTypeID = Functions.GetWebsiteID();

                if (websiteTypeID == AdminWebsite.WEBSITE_SURVEY)
                {
                    usersurvey.RedirectLink = Functions.cmm_replace(usersurvey.RedirectLink, "www.research.fm", "survey.research.fm");
                }

                return true;
            }

            return false;


        }
        public string CheckStatus(UserSurvey usersurvey, bool returnJson = false)
        {
            //This will bring in a SurveyID and check to see if
            //the survey is still open (within the date range)

            if (usersurvey.FinalStatus == "COM")
            {
                CMM.Project project = new Project(usersurvey.ProjectID);

                int websiteTypeID = Functions.GetWebsiteID();

                if (websiteTypeID == AdminWebsite.WEBSITE_SURVEY)
                {
                    usersurvey.RedirectLink = Functions.cmm_replace(usersurvey.RedirectLink, "www.research.fm", "survey.research.fm");
                }
                return "";
            }

            //if the reason is Audio Check, then reset and try again
            if (usersurvey.FinalStatus == "NAC")
            {
                usersurvey.Update("FinalStatus", "");
                usersurvey.Update("FinalStatusDate", "");
                usersurvey.Update("AudioCheckTimes", "0");
            }

            //if they have started it, and the survey hasn't been marked complete then they can continue
            if (!string.IsNullOrEmpty(Functions.cmm_date(usersurvey.LastQuestionDate)) & string.IsNullOrEmpty(Functions.cmm_date(this.SurveyCompleted)))
            {
                return "";
            }

            //if the survey has been marked complete
            if (!string.IsNullOrEmpty(Functions.cmm_date(this.SurveyCompleted)))
            {
                if (string.IsNullOrEmpty(usersurvey.FinalStatus))
                {
                    usersurvey.SetFinalStatus(this, "SCD", 0, this.MinSurveyLength);
                }

                if (returnJson)
                {
                    return "{\"success\" : \"false\", \"error\" : \"The Survey is already Complete\"}";
                }
                else
                {
                    Error.ErrorPage("RFM-350.13");
                    return "";
                }
            }

            //This will check to see if there is a start setup.
            //If there isn't, then it's probably not even a valid Survey
            if (string.IsNullOrEmpty(Functions.cmm_date(this.SurveyStartDate)))
            {
                if (string.IsNullOrEmpty(usersurvey.FinalStatus))
                {
                    usersurvey.SetFinalStatus(this, "SCD", 0, this.MinSurveyLength);
                }
                if (returnJson)
                {
                    return "{\"success\" : \"false\", \"error\" : \"The Survey isn't ready\"}";
                }
                else
                {
                    Error.ErrorPage("RFM-350.10");
                    return "";
                }
            }


            if (!Functions.cmm_validDate(DateTime.Now.ToString(), Functions.cmm_cstr(this.SurveyStartDate), "m"))
            {
                if (returnJson)
                {
                    return "{\"success\" : \"false\", \"error\" : \"The Survey isn't available\"}";
                }
                else
                {
                    Error.ErrorPage("RFM-350.12");
                    return "";
                }
            }

            if (!Functions.cmm_validDate(Functions.cmm_cstr(this.SurveyEndDate), DateTime.Now.ToString(), "m"))
            {
                if (string.IsNullOrEmpty(usersurvey.FinalStatus))
                {
                    usersurvey.SetFinalStatus(this, "SCD", 0, this.MinSurveyLength);
                }

                if (returnJson)
                {
                    return "{\"success\" : \"false\", \"error\" : \"The Survey isn't available\"}";
                }
                else
                {
                    Error.ErrorPage("RFM-350.11");
                    return "";
                }
            }

            return "";

        }


        public CustomParam[] GetCustomParamList(int surveyQuestionID)
        {

            CustomParam[] theList = new CustomParam[0];
            int totalParams = 0;

            for (int paramCounter = 0; paramCounter < this.CustomParams.Length; paramCounter++)
            {
                if (this.CustomParams[paramCounter].SurveyQuestionID == surveyQuestionID)
                {
                    totalParams++;
                }
            }

            if (totalParams > 0)
            {
                theList = new CustomParam[totalParams];
                int counter = 0;

                for (int paramCounter = 0; paramCounter < this.CustomParams.Length; paramCounter++)
                {
                    if (this.CustomParams[paramCounter].SurveyQuestionID == surveyQuestionID)
                    {
                        theList[counter] = new CustomParam();
                        theList[counter] = this.CustomParams[paramCounter];
                        counter++;
                    }
                }
            }

            return theList;
        }
        public CustomParam GetCustomParam(int surveyQuestionParamID)
        {

            CustomParam tempParam = new CustomParam();

            for (int paramCounter = 0; paramCounter < this.CustomParams.Length; paramCounter++)
            {
                if (this.CustomParams[paramCounter].SurveyQuestionParamID == surveyQuestionParamID)
                {
                    return this.CustomParams[paramCounter];
                }
            }

            return tempParam;
        }
        public SurveyRoom[] GetSurveyRoomList()
        {
            return SurveyRoom.List(this.SalesOrderID);
        }
        public ResponseList[] GetResponseList(int surveyQuestionID, int surveyMarketID = 0)
        {
            ResponseList[] theList = new ResponseList[0];

            for (int questioncounter = 0; questioncounter < this.SurveyQuestions.Length; questioncounter++)
            {
                if (this.SurveyQuestions[questioncounter].SurveyQuestionID == surveyQuestionID)
                {
                    ResponseList[] currentList = this.SurveyQuestions[questioncounter].ResponseList;
                    try
                    {

                        theList = new ResponseList[currentList.Length];
                        for (int responseCounter = 0; responseCounter < currentList.Length; responseCounter++)
                        {
                            theList[responseCounter] = currentList[responseCounter].DeepCopy();
                        }
                        break;
                    }
                    catch
                    {
                    }
                }
            }

            if (surveyMarketID > 0)
            {
                theList = Array.FindAll(theList, x => x.MarketID == surveyMarketID);
            }

            return theList;

        }
        public ResponseList GetResponseItem(int surveyQuestionID, string optionValue)
        {
            ResponseList response = null;
            string findOptionValue = "";

            string[] marketOption = Functions.Split(optionValue, ":");
            findOptionValue = marketOption[0];

            int marketID = 0;

            if (marketOption.Length > 1)
            {

                marketID = Functions.cmm_cint(marketOption[1]);
            }

            for (int questioncounter = 0; questioncounter < this.SurveyQuestions.Length; questioncounter++)
            {
                if (this.SurveyQuestions[questioncounter].SurveyQuestionID == surveyQuestionID)
                {
                    ResponseList[] currentList = this.SurveyQuestions[questioncounter].ResponseList;

                    for (int responseCounter = 0; responseCounter < currentList.Length; responseCounter++)
                    {
                        ResponseList currentOption = currentList[responseCounter];

                        if ((currentOption.OptionValue == findOptionValue) && (currentOption.MarketID == marketID))
                        {
                            return currentOption;
                        }
                    }
                }
            }

            return response;

        }
        public ResponseList GetResponseItem(int surveyQuestionResponseID, bool searchCopy = false)
        {
            ResponseList response = new ResponseList();

            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                if (searchCopy)
                {
                    if (this.ResponseList[responseCounter].Copy_SurveyQuestionResponseID == surveyQuestionResponseID)
                    {
                        return this.ResponseList[responseCounter];
                    }
                }
                else
                {
                    if (this.ResponseList[responseCounter].SurveyQuestionResponseID == surveyQuestionResponseID)
                    {
                        return this.ResponseList[responseCounter];
                    }

                }
            }

            return response;

        }
        public SurveyQuestion GetSurveyQuestion(int surveyQuestionID, bool findCopySurveyQuestion = false)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion();

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion tempSurveyQuestion = this.SurveyQuestions[counter];

                if (findCopySurveyQuestion)
                {
                    if (tempSurveyQuestion.TempCopySurveyQuestionID == surveyQuestionID)
                    {
                        return tempSurveyQuestion;
                    }
                }
                else
                {
                    if (this.SurveyQuestions[counter].SurveyQuestionID == surveyQuestionID)
                    {
                        surveyQuestion = this.SurveyQuestions[counter];
                        break;
                    }

                }
            }

            return surveyQuestion;
        }
        public SurveyQuestion GetSurveyQuestion(string questionName)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion();

            questionName = Functions.LowerCase(questionName);

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                if ((Functions.LowerCase(this.SurveyQuestions[counter].StoreQuestion) == questionName) | (Functions.LowerCase(this.SurveyQuestions[counter].StoreQuestion) == questionName))
                {
                    surveyQuestion = this.SurveyQuestions[counter];
                    break;
                }
            }

            return surveyQuestion;
        }
        public SurveyQuestion GetSurveyQuestionByQuestionType(int surveyQuestionTypeID)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion();

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion tempSurveyQuestion = this.SurveyQuestions[counter];
                if (tempSurveyQuestion.SurveyQuestionTypeID == surveyQuestionTypeID)
                {
                    return tempSurveyQuestion;
                }
            }

            return surveyQuestion;
        }
        public bool SurveyQuestionExists(int surveyQuestionID)
        {

            for (int counter = 0; counter < this.SurveyQuestions.Length; counter++)
            {
                if (this.SurveyQuestions[counter].SurveyQuestionID == surveyQuestionID)
                {
                    return true;
                }
            }

            return false;
        }
        public int CompletePercent(UserSurvey usersurvey)
        {
            //based on the question order, split out to see how many questions they need to
            //answer
            string[] questionsToAsk = CMM.Functions.Split(usersurvey.QuestionOrder);

            //get number of hooks listened to
            int totalQuestionsToAsk = 0;
            int totalUserAnswers = 0;
            double percComplete = 0;
            int returnPerc = 0;

            //total questions to ask would be the number of questions that will be asked and then number of hooks for the project
            totalQuestionsToAsk = questionsToAsk.Length;

            //loop through and get the last question
            int lastSurveyQuestionID = 0;
            for (int counter = 0; counter < usersurvey.Data.Length; counter++)
            {
                //get current record
                UserSurveyData data = usersurvey.Data[counter];
                lastSurveyQuestionID = data.SurveyQuestionID;
            }


            //now loop through their question order and find the match
            int questionsAnswered = 0;
            for (int counter = 0; counter < questionsToAsk.Length; counter++)
            {
                int tempSurveyQuestionID = Functions.cmm_cint(questionsToAsk[counter]);
                if ((tempSurveyQuestionID == lastSurveyQuestionID) && (tempSurveyQuestionID > 0))
                {
                    //if we found it, then increment the counter by 1 (since we start at 0)
                    questionsAnswered = counter + 1;
                    break;
                }
            }

            //Total Questions and Hooks the USER has Answered
            totalUserAnswers = questionsAnswered;

            //Compute the Percentage Completed
            if (totalQuestionsToAsk > 0)
            {

                if (totalUserAnswers == 0)
                {
                    returnPerc = 0;
                }
                else
                {
                    percComplete = Functions.cmm_divide(totalUserAnswers, totalQuestionsToAsk);
                    returnPerc = Functions.cmm_cint(Math.Round(percComplete * 100));
                }

            }

            else
            {
                if (totalUserAnswers == 0)
                {
                    returnPerc = 0;
                }
                else
                {
                    returnPerc = 100;
                }
            }

            return returnPerc;
        }
        public Quota GetQuota(int quotaID, bool searchCopy = false)
        {
            Quota quota = new Quota();

            for (int groupCounter = 0; groupCounter < this.Quotas.Length; groupCounter++)
            {
                for (int quotaCounter = 0; quotaCounter < this.Quotas[groupCounter].Quotas.Length; quotaCounter++)
                {
                    if (searchCopy)
                    {
                        if (this.Quotas[groupCounter].Quotas[quotaCounter].Copy_QuotaID == quotaID)
                        {
                            quota = this.Quotas[groupCounter].Quotas[quotaCounter];
                            return quota;
                        }
                    }
                    else
                    {
                        if (this.Quotas[groupCounter].Quotas[quotaCounter].QuotaID == quotaID)
                        {
                            quota = this.Quotas[groupCounter].Quotas[quotaCounter];
                            return quota;
                        }
                    }
                }
            }
            return quota;
        }
        public QuotaGroup AddQuotaGroup(string quotaGroupName)
        {
            return QuotaGroup.Add(this.ProjectID, quotaGroupName);
        }
        public Quota GetQuota(string quotaNames)
        {
            Quota quota = new CMM.Quota();
            string[] arrQuota = Functions.Split(quotaNames, ",");

            try
            {
                for (int groupCounter = 0; groupCounter < this.Quotas.Length; groupCounter++)
                {
                    for (int quotaCounter = 0; quotaCounter < this.Quotas[groupCounter].Quotas.Length; quotaCounter++)
                    {
                        for (int dataCounter = 0; dataCounter < arrQuota.Length; dataCounter++)
                        {
                            if (!string.IsNullOrEmpty(arrQuota[dataCounter]))
                            {
                                if (Functions.LowerCase(this.Quotas[groupCounter].Quotas[quotaCounter].QuotaName) == Functions.LowerCase(arrQuota[dataCounter]))
                                {
                                    quota = this.Quotas[groupCounter].Quotas[quotaCounter];
                                    return quota;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return quota;
        }
        public QuotaGroup GetQuotaGroup(string quotaGroupName)
        {
            QuotaGroup quotaGroup = new CMM.QuotaGroup();
            try
            {
                for (int groupCounter = 0; groupCounter < this.Quotas.Length; groupCounter++)
                {
                    QuotaGroup group = this.Quotas[groupCounter];
                    if (Functions.LowerCase(group.GroupName) == Functions.LowerCase(quotaGroupName))
                    {
                        return group;
                    }

                }
            }
            catch
            {
            }

            return quotaGroup;
        }
        public string GetMessage(int messageID, int surveyQuestionID, int language)
        {
            if (this.CustomMessages == null)
            {
                this.LoadCustomMessages();
            }

            //first if we have SQID, we want to check that first
            if (surveyQuestionID > 0)
            {
                //first let's check to see if there are Survey Specific ones
                for (int counter = 0; counter < this.CustomMessages.Length; counter++)
                {
                    if ((this.CustomMessages[counter].MessageID == messageID) & (this.CustomMessages[counter].SurveyQuestionID == surveyQuestionID))
                    {
                        switch (language)
                        {
                            case Globals.LANGUAGE_SPANISH:
                                return this.CustomMessages[counter].SpanishText;
                            default:
                                return this.CustomMessages[counter].EnglishText;
                        }
                    }//if messageID and sqid
                }//counter
            }// if sqid > 0

            //if we get here, then we didn't find the sq specific
            //so let's check survey based.  SQID needs to be Zero, so we don't pull from a differenct question
            for (int counter = 0; counter < this.CustomMessages.Length; counter++)
            {
                if ((this.CustomMessages[counter].MessageID == messageID) & (this.CustomMessages[counter].ProjectID == this.ProjectID) & (this.CustomMessages[counter].SurveyQuestionID == 0))
                {
                    switch (language)
                    {
                        case Globals.LANGUAGE_SPANISH:
                            return this.CustomMessages[counter].SpanishText;
                        default:
                            return this.CustomMessages[counter].EnglishText;
                    }
                }//if messageID and sid
            }//counter

            if (this.Messages == null)
            {
                this.LoadMessages();
            }

            //okay, couldn't find custom, so get standard
            for (int counter = 0; counter < this.Messages.Length; counter++)
            {
                if (this.Messages[counter].MessageID == messageID)
                {
                    switch (language)
                    {
                        case Globals.LANGUAGE_SPANISH:
                            return this.Messages[counter].SpanishText;
                        default:
                            return this.Messages[counter].EnglishText;
                    }
                }
            }

            return "";
        }

        public string FocusGroupValidate()
        {

            //let's check if there are valid dates

            //make sure date time is set
            //make sure date time in Custom Params are set
            //Tag Validated By
            //make sure any changes, survey needs to re validated

            //make sure room count matches sales order
            //make sure sales order has moderator and project manager
            //maek sure room has modertaor
            //make sure if Mod Notes is not all rooms, that they have VALID rooms
            //make sure all moderator are valid
            //make sure Project manager has signature

            return "";
        }

        public string ValidateExtreme()
        {

            int totalErrors = 0;
            string validationWrite = "";

            //check for project errors first
            SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);
            switch (salesOrder.ProjectTypeID)
            {
                case Globals.FOCUSBLOG:
                    #region
                    int qualifierProjectID = salesOrder.GetQualifierProjectID();
                    int modGuideProjectID = salesOrder.GetMODGuideProjectID();
                    int screenerProjectID = salesOrder.GetScreenerSurveyProjectID();

                    if (salesOrder.ProjectManagerID == 0)
                    {
                        totalErrors++;
                        validationWrite += "There is no <strong>PROJECT MANAGER</strong> set up <br>";
                    }
                    else
                    {
                        Personnel projectManage = new Personnel(salesOrder.ProjectManagerID);
                        if (string.IsNullOrEmpty(projectManage.EmailSignature))
                        {
                            totalErrors++;
                            validationWrite += "The Project Manager doesn't have <strong>SIGNATURE</strong> set up <br>";
                        }
                    }

                    //make sure we have time zones setup
                    SurveyMarket[] surveyMarketList = SurveyMarket.List(salesOrder.SalesOrderID);
                    if (surveyMarketList.Length > 0)
                    {
                        for (int counter = 0; counter < surveyMarketList.Length; counter++)
                        {
                            SurveyMarket surveyMarket = surveyMarketList[counter];
                            Market market = new Market(surveyMarket.MarketID);
                           
                        }
                    }
                    else
                    {
                        Station station = new Station(salesOrder.StationID);
                        Market market = new Market(station.MarketID);
                        
                    }

                    //make sure that we ahve a moderator for every room
                    SurveyRoom[] surveyRoomList = SurveyRoom.List(salesOrder.SalesOrderID);
                    if (surveyRoomList.Length == 0)
                    {
                        totalErrors++;
                        validationWrite += "There are no Rooms Setup For the Project <br>";
                    }
                    else
                    {
                        for (int counter = 0; counter < surveyRoomList.Length; counter++)
                        {
                            SurveyRoom surveyRoom = surveyRoomList[counter];
                            if (surveyRoom.ModeratorID == 0)
                            {
                                totalErrors++;
                                validationWrite += "Room <strong>" + surveyRoom.RoomName + "</strong> Doesn't have a moderator setup<br>";
                            }

                            if (salesOrder.MultiMarketProject)
                            {
                                SurveyRoomMarket[] surveyRoomMarketList = SurveyRoomMarket.ListBySurveyRoom(surveyRoom.SurveyRoomID);
                                if (surveyRoomMarketList.Length == 0)
                                {
                                    totalErrors++;
                                    validationWrite += "Room <strong>" + surveyRoom.RoomName + "</strong> doesn't have any Markets Selected<br>";
                                }
                            }

                        }
                    }

                    //make sure that we have a Screen Group
                    ScreenNames.Groups screenNameGroup = new ScreenNames.Groups(salesOrder.ScreenNameGroupID);
                    if (screenNameGroup.ScreenNameGroupID == 0)
                    {
                        totalErrors++;
                        validationWrite += "There isn't a Screen Name Group setup<br>";
                    }
                    else
                    {
                        ScreenNames[] screenNameList = CMM.ScreenNames.List(screenNameGroup.ScreenNameGroupID);
                        Quota quota = this.GetQuota("TOTAL");

                        if (screenNameList.Length > quota.WebTarget)
                        {
                            totalErrors++;
                            validationWrite += "Your target of <strong>" + quota.WebTarget + "</strong> is higher than the number of records in <strong>" + screenNameGroup.ScreenNameGroupName + "</strong> (" + screenNameList.Length + ")<br>";
                        }

                    }

                    //if we have the Qualifier, make sure we have a 
                    if (this.FocusGroupQualifierProject)
                    {

                        //check for NAME Question
                        #region
                        SurveyQuestion nameSurveyQuestion = this.GetSurveyQuestionByQuestionType(Globals.QUESTIONTYPE_VERBATIM_NAME);

                        //check to see if we found it, if not try another way
                        if (nameSurveyQuestion.SurveyQuestionID == 0)
                        {
                            nameSurveyQuestion = this.GetSurveyQuestion("NAME");
                        }

                        if (nameSurveyQuestion.SurveyQuestionID == 0)
                        {
                            nameSurveyQuestion = this.GetSurveyQuestion("FIRST_NAME");
                        }

                        if (nameSurveyQuestion.SurveyQuestionID == 0)
                        {
                            totalErrors++;
                            validationWrite += "There is no NAME Question<br>";

                        }
                        #endregion


                        //make sure there is a FGR
                        #region
                        bool focusGroupRoom = false;
                        for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
                        {
                            SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];
                            if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_ROOM)
                            {
                                focusGroupRoom = true;
                                break;
                            }
                        }
                        if (!focusGroupRoom)
                        {
                            totalErrors++;
                            validationWrite += "There isn't a FG Room Question Type in the Qualifier Survey<br>";
                        }
                        #endregion


                        //now check to make sure the ModGuide has a Session
                        Project modGuideProject = new Project(modGuideProjectID);
                        modGuideProject.LoadQuestions();
                        bool validSessionQuestion = false;
                        for (int modQuestionCounter = 0; modQuestionCounter < modGuideProject.SurveyQuestions.Length; modQuestionCounter++)
                        {
                            SurveyQuestion tempSurveyQuestion = modGuideProject.SurveyQuestions[modQuestionCounter];
                            if (tempSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                            {
                                if ((!string.IsNullOrEmpty(tempSurveyQuestion.SessionStartDateTime)) && (!string.IsNullOrEmpty(tempSurveyQuestion.SessionEndDateTime)))
                                {
                                    validSessionQuestion = true;
                                    break;
                                }
                            }

                        }
                        if (!validSessionQuestion)
                        {
                            totalErrors++;
                            validationWrite += "MOD Guide doesn't have a valid Session Question type<br>";
                        }
                    }


                    //make sure there isall three project types

                    if (qualifierProjectID == 0)
                    {
                        totalErrors++;
                        validationWrite += "There is no QUALIFIER Project setup for this Sales Order<br>";

                    }
                    if (modGuideProjectID == 0)
                    {
                        totalErrors++;
                        validationWrite += "There is no MOD GUIDE Project setup for this Sales Order<br>";

                    }
                    if (screenerProjectID == 0)
                    {
                        totalErrors++;
                        validationWrite += "There is no SCREENER Project setup for this Sales Order<br>";

                    }
                    break;
                    #endregion
            }

            ///THINGs TO CHECK
            ///Make sure the Target Completes there is enough Screen Names available
            ///

            if (totalErrors > 0)
            {
                validationWrite = "The following errors are SalesOrder/Project based and not Survey Based<br>" + validationWrite + "<hr>";
            }

            for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];
                SurveyQuestionType surveyQuestionType = surveyQuestion.SurveyQuestionType;

                //   SurveyQuestionType questionType = new SurveyQuestionType(surveyQuestion.SurveyQuestionTypeID);
                if (!surveyQuestionType.ShowBlockOption)
                {
                    for (int questionCounter2 = questionCounter; questionCounter2 < this.SurveyQuestions.Length; questionCounter2++)
                    {
                        SurveyQuestion checkSurveyQuestion = this.SurveyQuestions[questionCounter2];
                        if (checkSurveyQuestion.SurveyQuestionID != surveyQuestion.SurveyQuestionID)
                        {
                            if (checkSurveyQuestion.StoreQuestion == surveyQuestion.StoreQuestion)
                            {
                                switch (checkSurveyQuestion.SurveyQuestionTypeID)
                                {
                                    case Globals.QUESTIONTYPE_JUMP_TO_LABEL:
                                    case Globals.QUESTIONTYPE_JUMP_TO_LINK:
                                    case Globals.QUESTIONTYPE_SKIP:
                                        break;
                                    default:
                                        totalErrors++;
                                        validationWrite += "The Question Label <strong>" + checkSurveyQuestion.StoreQuestion + "</strong> is used more than once<br>";
                                        break;
                                }
                            }
                        }
                    }

                }

            }


            for (int questionCounter = 0; questionCounter < this.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = this.SurveyQuestions[questionCounter];
                int questionErrors = 0;
                //this will check individual questions
                surveyQuestion.ValidateExtreme(this);

                string[] notesArray = Functions.Split(surveyQuestion.ValidationNotes, "|");
                for (int counter = 0; counter < notesArray.Length; counter++)
                {

                    string note = CMM.Functions.cmm_cstr(notesArray[counter]);
                    if (!string.IsNullOrEmpty(note))
                    {
                        questionErrors++;
                    }
                }
                totalErrors += questionErrors;

                if (questionErrors > 0)
                {
                    validationWrite += "<strong>" + surveyQuestion.StoreQuestion + " (" + questionErrors + ")</strong><br>";
                    validationWrite += surveyQuestion.ValidateExtremeWrite();
                    validationWrite += "<hr>";
                }

            }

            if (totalErrors > 0)
            {

                validationWrite = "<div class=\"alert alert-danger text-center\">Yikes....we have some problems</div><br><br>There are a total of " + totalErrors + " errors.<br><br>" + validationWrite;
            }
            else
            {
                validationWrite = "<div class=\"alert alert-success text-center\">Great Job!  Looks like Survey Is Ready To Go!</div>";
            }

            return validationWrite;
        }
        public string SurveyPanelStats()
        {
            string webPage = Functions.WebsiteRootLocation() + "widget/surveypanel-stats.aspx?Type=survey&SurveyID=" + this.ProjectID;

            return Functions.GetWebPage(webPage);
        }
        public bool IsFocusBlogType()
        {
            SalesOrder salesOrder = new SalesOrder(this.SalesOrderID);

            switch (salesOrder.ProjectTypeID)
            {
                case Globals.FOCUSBLOG:
                    return true;
            }
            return false;
        }
        public string SurveyQuestionListBox(Project project, int surveyQuestionID, string options = "")
        {

            string listBox = "";
            string disabled = "";
            string indent = "";


            if (project.SurveyQuestions.Length == 0)
            {
                project.LoadQuestions();
            }


            listBox += "<option value=\"0\">--Select Question--</option>";

            if (Functions.cmm_findValue(options, "options"))
            {

                listBox += "<option value=\"" + Globals.OPTION_QUOTAS + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_QUOTAS) + ">--Quotas--</option>";
                listBox += "<option value=\"" + Globals.OPTION_SURVEYPANELS + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_SURVEYPANELS) + ">--Survey Panels--</option>";
                listBox += "<option value=\"" + Globals.OPTION_WALKTHROUGH + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_WALKTHROUGH) + ">--Is Walkthrough--</option>";
                listBox += "<option value=\"" + Globals.OPTION_SURVEYLANGUAGE + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_SURVEYLANGUAGE) + ">--Survey Language--</option>";
                listBox += "<option value=\"" + Globals.OPTION_USER_SURVEY_MARKET + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_USER_SURVEY_MARKET) + ">--User Survey Market--</option>";
                listBox += "<option value=\"" + Globals.OPTION_VALIDATE_EMAIL + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_VALIDATE_EMAIL) + ">--Validate Email--</option>";

                if (project.IsFocusBlogType())
                {
                    listBox += "<option value=\"" + Globals.OPTION_FOCUSBLOG_MARKET + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_FOCUSBLOG_MARKET) + ">-- Focus Group Market --</option>";
                    listBox += "<option value=\"" + Globals.OPTION_FOCUSBLOG_ROOM + "\" " + Functions.cmm_dropdown(surveyQuestionID, Globals.OPTION_FOCUSBLOG_ROOM) + ">-- Focus Group Room --</option>";

                }

                listBox += "<option disabled value=\"0\">---------------------------</option>";
            }


            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyquestion = project.SurveyQuestions[counter];
                SurveyQuestionType questionType = surveyquestion.SurveyQuestionType;

                disabled = "";
                indent = "";

                if (Functions.cmm_findValue(options, "responselist"))
                {
                    disabled = "disabled";
                    switch (surveyquestion.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_RESPONSELIST:
                            disabled = "";
                            break;
                        case Globals.QUESTIONTYPE_MATRIX:
                            disabled = "";
                            break;
                    }
                }
                else
                {
                    if (Functions.cmm_findValue(options, "dataonly"))
                    {
                        if (!questionType.HasData)
                        {
                            disabled = "disabled";
                        }
                    }
                }
                if (surveyquestion.offSet > 0)
                {
                    for (int indentCounter = 0; indentCounter < surveyquestion.offSet; indentCounter++)
                    {
                        indent += "...";
                    }
                }

                listBox += "<option " + disabled + " value=\"" + surveyquestion.SurveyQuestionID + "\" " + Functions.cmm_dropdown(surveyQuestionID, surveyquestion.SurveyQuestionID) + ">" + indent + surveyquestion.StoreQuestion + "</option>";
            }

            return listBox;


        }
        public static string EmailQuotaBlock(int projectID)
        {
            Project project = new Project(projectID);

            return project.EmailQuotaBlock();
        }
        public static string EmailScreenBlock(int projectID)
        {
            Project project = new Project(projectID);

            return project.EmailScreenBlock();
        }
        public static string ImageLink(int projectID, object _fileName)
        {

            return "<img class='img-fluid' src=\"" + MediaFilePath(projectID, _fileName) + "\"></img>";
        }
        public static string MediaFilePath(int projectID, object _filename)
        {
            string mediaURL = CMM.Functions.WebsiteRootLocation();
            mediaURL += "vd-SurveyMediaFiles/";

            if (string.IsNullOrEmpty(Functions.cmm_cstr(_filename)))
            {
                return mediaURL + "sample/test_montage.mp3";
            }
            else
            {
                return mediaURL + "project" + projectID + "/" + Functions.cmm_cstr(_filename);
            }

        }
        public static void UpdateQuotaCount(int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "Survey_Process";
                data.AddParam("@Type", "survey-update-quota-counts");
                data.AddParam("@ProjectID", surveyID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.UpdateQuotaCount", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.AddNote("ProjectID", surveyID);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

        }
        public static void QuotaCheckReset(int surveyID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-reset-quotacheck");
                data.AddParam("@ProjectID", surveyID);
                data.Execute(true);

            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.QuotaCheckReset", Functions.WebsiteRootLocation());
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

        public static void QuotaCheckUpdate(int surveyQuestionID, int quotaGroupID, int isChecked)
        {
            //open up a LOG to track the processing
            Log processLog = new Log("Survey.QuotaCheckUpdate", Functions.WebsiteRootLocation());
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyQuotas_Process";
                data.AddParam("@Type", "survey-quota-update-quotacheck");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@QuotaGroupID", quotaGroupID);
                data.AddParam("@Checked", isChecked);
                data.Execute(true);

            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.QuotaCheckUpdate", Functions.WebsiteRootLocation());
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

        public static void DupeCheckUpdate(int surveyQuestionID, int isChecked)
        {
            SurveyQuestion.Update(surveyQuestionID, "IncludeInDupeCheck", isChecked);


            return;
        }
        public static void CreateSpanish()
        {
        }

        public static CMM.Project FindCustomConsolidatedProject(int salesOrderID, string testDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project project = new Project();
            string localFunction = "CMM.Project.FindCustomConsolidatedProject";

            try
            {

                data.StoredProcedure = "Project_Process";
                data.AddParam("@Type", "project-find-custom-consolidated");
                data.AddParam("@TestDate", testDate);
                data.AddParam("@SalesOrderID", salesOrderID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    project.LoadRecord(row, localFunction);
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

            return project;
        }
        public static string FindAndReplaceClear(int projectID)
        {
            Project project = new Project(projectID);
            if (project.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't find project");
            }

            project.LoadQuestions();
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                surveyQuestion.FindAndReplaceClear();
            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string FindAndReplaceFind(int projectID, string searchText, string findText)
        {
            Project project = new Project(projectID);
            if (project.ProjectID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't find project");
            }

            project.LoadQuestions();
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                ///  surveyQuestion.FindAndReplace(searchText, findText);
            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string SurveyEntryLink(int projectID, int surveyPanelID, int userID, int userSurveyID, Project project = null, SurveyPanel surveyPanel = null, UserSurvey userSurvey = null, int marketID = 0)
        {
            string entryLink = "";

            if (project == null)
            {
                project = new Project(projectID);
            }

            if (surveyPanel == null)
            {
                surveyPanel = new SurveyPanel(surveyPanelID);
            }

            if (userSurvey == null)
            {
                userSurvey = new CMM.UserSurvey(userSurveyID);
            }

            SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);

            entryLink = Functions.WebsiteSurveyResearchFM() + "/?oid=" + surveyPanelID + "&sid=" + projectID + "&rfmr=" + project.SurveyRandomCode + "&";
            if (userSurvey.UserSurveyID > 0)
            {

                if (!string.IsNullOrEmpty(surveyPanel.UserTag))
                {
                    entryLink += surveyPanel.UserTag + "=" + userSurvey.SurveyPanelUserID + "&";
                }


                if (!string.IsNullOrEmpty(surveyPanel.UserTag1))
                {
                    entryLink += surveyPanel.UserTag1 + "=" + userSurvey.SurveyPanelTag1 + "&";
                }

                if (!string.IsNullOrEmpty(surveyPanel.UserTag2))
                {
                    entryLink += surveyPanel.UserTag2 + "=" + userSurvey.SurveyPanelTag2 + "&";
                }


            }
            else
            {
                if (!string.IsNullOrEmpty(surveyPanel.UserTag))
                {
                    entryLink += surveyPanel.UserTag + "=" + userID + "&";
                }

                if (salesOrder.MultiMarketProject)
                {
                    SurveyMarket[] surveyMarketList = SurveyMarket.List(salesOrder.SalesOrderID);
                    if (surveyMarketList.Length > 0)
                    {
                        entryLink += "&mid=" + marketID;
                    }

                }
            }


            return entryLink;

        }
        public class ClientEmail
        {

            public string FileType = "";
            public string EmailFrom = "";
            public string EmailTo = "";
            public string EmailMessage = "";
            public string EmailSubject = "";
            public string EmailBCC = "";

            public ClientEmail()
            {

            }



            public static void SendEmail(string emailFrom = "", string emailTo = "", string emailBCC = "", string emailMessage = "", string emailSubject = "")
            {

                if (string.IsNullOrEmpty(emailTo))
                {
                    emailTo = Functions.FormData("EmailTo");
                }

                if (string.IsNullOrEmpty(emailBCC))
                {
                    emailBCC = Functions.FormData("EmailToBCC");
                }

                if (string.IsNullOrEmpty(emailFrom))
                {
                    emailFrom = Functions.FormData("EmailFrom");
                }

                if (string.IsNullOrEmpty(emailSubject))
                {
                    emailSubject = Functions.FormData("EmailSubject");
                }

                if (string.IsNullOrEmpty(emailMessage))
                {
                    emailMessage = Functions.FormData("EmailMessage");
                }

                int projectID = Functions.cmm_cint(Functions.FormData("projectID"));
                Project project = new Project(projectID);
                SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);

                switch (salesOrder.ProjectTypeID)
                {
                    case Globals.CALLOUT:
                    case Globals.OMT:

                    case Globals.M_AND_M:
                        break;
                }

                email.To = emailTo;
                email.From = emailFrom;
                email.Subject = emailSubject;
                email.BCC = emailBCC;
                email.Message = emailMessage;
                email.Send();

            }

        }
        public class ReportsByDate
        {

            public string Date = null;
            public int NumReports = 0;
            public bool ReportScheduled = false;
            public int ReportNumber = 0;

            public ReportsByDate()
            {

            }
            public static Project.ReportsByDate[] List(int year)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;
                Project.ReportsByDate[] theList = null;

                try
                {

                    data.StoredProcedure = "Reports_Process";
                    data.AddParam("@Type", "callout-reports-by-date");
                    data.AddParam("@Year", year);
                    dt = data.GetData(true, "Project.ReportsByDate.List");
                    theList = new Project.ReportsByDate[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        Project.ReportsByDate temp = new Project.ReportsByDate();

                        temp.Date = DatabaseConnect.DataRowField(row, "ReportDueDate", "Project.ReportsByDate.List");
                        temp.NumReports = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumReports", "Project.ReportsByDate.List"));
                        theList[counter] = temp;
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Project.ReportsByDate.List", Functions.WebsiteRootLocation());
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

            public static void TagReportScheduled(Project[] projectList, Project.ReportsByDate[] dateList)
            {

                for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
                {

                    for (int dayCounter = 0; dayCounter < dateList.Length; dayCounter++)
                    {

                        if (projectList[projectCounter].ReportDueDate == dateList[dayCounter].Date)
                        {
                            dateList[dayCounter].ReportScheduled = true;
                            break;
                        }

                    }

                }
            }
        }

        public class CalloutAddCalendar
        {

            public CalloutAddCalendar() { }

            public static ReportsByDate FindDate(ReportsByDate[] dateList, DateTime currentDate)
            {
                ReportsByDate noRecord = new ReportsByDate();

                for (int counter = 0; counter < dateList.Length; counter++)
                {
                    if (dateList[counter].Date == Functions.cmm_cstr(currentDate))
                    {
                        return dateList[counter];
                    }

                }

                return noRecord;

            }
            public static string CreateCalendar(int salesOrderID)
            {
                string calendarText = "";
                int currentMonth = 0;


                //let's get a list of reports
                SalesOrder salesOrder = new SalesOrder(salesOrderID);
                salesOrder.LoadProjects();
                int year = Functions.cmm_cint(salesOrder.Year);

                ReportsByDate[] dateList = Project.ReportsByDate.List(year);
                ReportsByDate.TagReportScheduled(salesOrder.projectList, dateList);
                DateTime startDate = new DateTime(year, 1, 1);
                DateTime processDate = new DateTime(year, 1, 1);
                bool startedWeek = false;

                for (int dayCounter = 0; dayCounter <= 366; dayCounter++)
                {
                    //add the next date
                    processDate = startDate.AddDays(dayCounter);
                    ReportsByDate dateRecord = CalloutAddCalendar.FindDate(dateList, processDate);

                    if (currentMonth != processDate.Month)
                    {
                        #region

                        if (currentMonth != 0)
                        {
                            #region
                            switch (processDate.DayOfWeek)
                            {
                                #region
                                case System.DayOfWeek.Sunday:
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Monday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Tuesday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Wednesday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Thursday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Friday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                case System.DayOfWeek.Saturday:
                                    calendarText += "<td width=\"14%\">&nbsp;</td>";
                                    calendarText += "</tr>";
                                    break;
                                    #endregion
                            }

                            //finis the current month
                            calendarText += "</tbody></table></div>";
                            calendarText += "<div class=\"text-center\"><button type=\"button\" class=\"btn btn-cmm\" onClick=\"projectAddCallout(" + salesOrder.SalesOrderID + ", 'process');\">Add Report(s)</button></div><br><br></div>";
                            #endregion
                        }

                        if (processDate.Year != year)
                        {
                            calendarText += "</div>";
                            break;
                        }

                        currentMonth = processDate.Month;
                        switch (currentMonth)
                        {
                            case 1:
                                calendarText += "<div class=\"row\">";
                                break;
                            case 3:
                            case 5:
                            case 7:
                            case 9:
                            case 11:
                                calendarText += "</div>";
                                calendarText += "<div class=\"row\">";
                                break;
                            case 2:
                            case 4:
                            case 6:
                            case 8:
                            case 10:
                            case 12:
                                break;
                        }
                        startedWeek = false;
                        calendarText += "<div class=\"col-12\"><div class=\"table-responsive\"><table class=\"table table-bordered\">";

                        System.Globalization.DateTimeFormatInfo mfi = new
                        System.Globalization.DateTimeFormatInfo();
                        string monthName = mfi.GetMonthName(processDate.Month).ToString();

                        //Create The Row With The Month and Year
                        calendarText += "<thead class=\"thead-dark\"><tr><th colspan=\"7\">";
                        calendarText += "<h3>" + monthName + "&nbsp;" + year + "</h3>";
                        calendarText += "</td></th></thead>";
                        calendarText += "<tbody>";
                        calendarText += "<tr>";
                        calendarText += "<td width=\"14%\"><strong>Sun</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Mon</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Tue</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Wed</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Thu</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Fri</strong></td>";
                        calendarText += "<td width=\"14%\"><strong>Sat</strong></td>";
                        calendarText += "</tr>";

                        switch (processDate.DayOfWeek)
                        {
                            #region
                            case System.DayOfWeek.Sunday:
                                break;
                            case System.DayOfWeek.Monday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                            case System.DayOfWeek.Tuesday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                            case System.DayOfWeek.Wednesday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                            case System.DayOfWeek.Thursday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                            case System.DayOfWeek.Friday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                            case System.DayOfWeek.Saturday:
                                startedWeek = true;
                                calendarText += "<tr>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                calendarText += "<td width=\"14%\">&nbsp;</td>";
                                break;
                                #endregion
                        }
                        #endregion
                    }

                    switch (processDate.DayOfWeek)
                    {
                        #region
                        case System.DayOfWeek.Sunday:
                            if (!startedWeek)
                            {
                                calendarText += "<tr>";
                            }
                            else
                            {
                                calendarText += "</tr>";
                                calendarText += "<tr>";
                                startedWeek = false;
                            }
                            break;
                            #endregion
                    }

                    calendarText += "<td><div class\"text-left\"><strong>" + processDate.Day + "</strong></div><hr>";

                    if (dateRecord.ReportScheduled)
                    {
                        calendarText += "<div class\"text-center\"><strong>Report Scheduled</div><br>";
                    }
                    else
                    {
                        calendarText += "<div class\"text-center\"><input type=\"checkbox\" value=\"" + Functions.cmm_date(processDate.Date.ToString()) + "\" name=\"ProjectDate\">";
                        calendarText += "<br># Reports: " + dateRecord.NumReports;
                        calendarText += "</div>";

                    }
                    calendarText += "</td>";
                }
                return calendarText;
            }
        }
        public class SurveyDownload
        {
            public class FinalStatusCount
            {
                //****************************************************************************************************************
                //                                                   VARIABLES
                //****************************************************************************************************************
                public int NumRecords = 0;
                public string FinalStatus = "";

                //****************************************************************************************************************
                //                                                   Constructor
                //****************************************************************************************************************
                public FinalStatusCount() { }


                public static FinalStatusCount[] List(long surveyID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    FinalStatusCount[] list = null;
                    int counter = 0;
                    try
                    {

                        data.StoredProcedure = "SurveyDownload_Process";
                        data.AddParam("@Type", "survey-download-finalstatus-count");
                        data.AddParam("@ProjectID", surveyID);
                        dt = data.GetData(true, "Survey.Download.FinalStatusCount.List");
                        list = new FinalStatusCount[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new FinalStatusCount();
                            list[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("Survey.Download.FinalStatusCount.List", Functions.WebsiteRootLocation());
                        log.AddNote("ProjectID", surveyID);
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
                private void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "Survey.Download.FinalStatusCount.LoadData"));
                        this.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", "Survey.Download.FinalStatusCount.LoadData");
                        this.FinalStatus = Functions.cmm_defaultValue(this.FinalStatus, "N/A");
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log("Survey.Download.FinalStatusCount.LoadData", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();

                    }
                }
            }//class: CMM.Project.Download.FinalStatusCount
            public class SurveyPanelCount
            {
                public int NumRecords = 0;
                public string SurveyPanel = "";
                public int SurveyPanelID = 0;

                public SurveyPanelCount()
                {

                }
                public static SurveyPanelCount[] List(long surveyID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    SurveyPanelCount[] list = null;
                    int counter = 0;
                    try
                    {

                        data.StoredProcedure = "SurveyDownload_Process";
                        data.AddParam("@Type", "survey-download-surveypanel-count");
                        data.AddParam("@ProjectID", surveyID);
                        dt = data.GetData(true, "Survey.Download.SurveyPanelCount.List");
                        list = new SurveyPanelCount[dt.Rows.Count];

                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new SurveyPanelCount();
                            list[counter].LoadRecord(row);
                            counter++;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log log = new Log("Survey.Download.SurveyPanelCount.List", Functions.WebsiteRootLocation());
                        log.AddNote("ProjectID", surveyID);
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
                private void LoadRecord(DataRow row)
                {
                    try
                    {
                        this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", "Survey.Download.SurveyPanelCount.LoadData"));
                        this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", "Survey.Download.SurveyPanelCount.LoadData");
                        this.SurveyPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPanelID", "Survey.Download.SurveyPanelCount.LoadData"));
                        this.SurveyPanel = Functions.cmm_defaultValue(this.SurveyPanel, "N/A");
                    }
                    catch (Exception ex)
                    {
                        //*****************************************************

                        //*****************************************************
                        Log log = new Log("Survey.Download.SurveyPanelCount.LoadData", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();

                    }
                }
            }//class: CMM.Project.Download.SurveyPanelCount
            public class SPSSData
            {

                public static string Download(int surveyID, bool simpleForm = false)
                {
                    CMM.Project project = new CMM.Project(surveyID, "questions");

                    string downloadFile = "";
                    string fullDownloadFilePath = "";
                    string writeSPSS = "";
                    bool inMatrix = false;
                    string matrixHeader = "";
                    int useSurveyQuestionID = 0;

                    //added simple form for Denis Gay 1.18.17
                    if (!simpleForm)
                    {
                        #region
                        //write the start of the file
                        writeSPSS += "DATA LIST FREE /STUDY." + System.Environment.NewLine;
                        writeSPSS += "DATASET NAME CMM WINDOW=FRONT." + System.Environment.NewLine + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LABELS study '" + project.ProjectNameFull + "'." + System.Environment.NewLine + System.Environment.NewLine;

                        writeSPSS += "compute UserSurveyID = 0." + System.Environment.NewLine;
                        writeSPSS += "FORMATS UserSurveyID(F2.0)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LEVEL UserSurveyID (NOMINAL)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LABELS UserSurveyID \"UserSurveyID\"." + System.Environment.NewLine + System.Environment.NewLine;

                        writeSPSS += "compute Weights = 0." + System.Environment.NewLine;
                        writeSPSS += "FORMATS Weights(F6.5)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LEVEL Weights(NOMINAL)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LABELS Weights \"Weights\"." + System.Environment.NewLine + System.Environment.NewLine;

                        writeSPSS += "compute AGE = 0." + System.Environment.NewLine;
                        writeSPSS += "FORMATS AGE(F2.0)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LEVEL AGE (NOMINAL)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LABELS AGE \"For statistical purposes, please enter your exact age:\"." + System.Environment.NewLine;
                        writeSPSS += "Value Labels AGE" + System.Environment.NewLine;
                        writeSPSS += "." + System.Environment.NewLine + System.Environment.NewLine;

                        writeSPSS += "compute SEX = 0." + System.Environment.NewLine;
                        writeSPSS += "FORMATS SEX(F2.0)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LEVEL SEX(NOMINAL)." + System.Environment.NewLine;
                        writeSPSS += "VARIABLE LABELS SEX \"Please select your sex\"." + System.Environment.NewLine;
                        writeSPSS += "Value Labels SEX" + System.Environment.NewLine;
                        writeSPSS += "1 \"Male\"" + System.Environment.NewLine;
                        writeSPSS += "2 \"Female\"" + System.Environment.NewLine;
                        writeSPSS += "." + System.Environment.NewLine + System.Environment.NewLine;
                        #endregion
                    }

                    //loop through all the questions
                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        #region
                        bool showQuestion = false;
                        string questionHeader = "";
                        string tableNumber = "";
                        string questionText = "";
                        string responseText = "";
                        string matrixFill = "";

                        CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                        //decide what the question header should be.  If there is an Alias, then
                        #region
                        questionHeader = Functions.cmm_cstr(surveyQuestion.StoreQuestion);

                        #endregion

                        //based on the question type, decide if we want to 
                        //show the question in the text file
                        #region
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            #region                               
                            case Globals.QUESTIONTYPE_RESPONSELIST:
                            case Globals.QUESTIONTYPE_DATA_STORE:
                            case Globals.QUESTIONTYPE_IMAGE:
                            case Globals.QUESTIONTYPE_VIDEO:
                            case Globals.QUESTIONTYPE_AUDIO:
                                showQuestion = true;
                                break;
                                #endregion
                        }

                        switch (Functions.LowerCase(questionHeader))
                        {
                            #region
                            case "age":
                            case "sex":
                            case "zip":
                            case "pick":
                                showQuestion = false;
                                break;
                                #endregion
                        }

                        //if it has a STORE in the name, don't show question
                        if ((Functions.cmm_stringExists(questionHeader, "_STORE")))
                        {
                            #region
                            showQuestion = false;
                            #endregion
                        }

                        //if it's a walkthrough question, don't show the question
                        if (Functions.LowerCase(Functions.cmm_right(questionHeader, 3)) == "_wt")
                        {
                            showQuestion = false;
                        }

                        #endregion

                        //If the Question starts with Q, then we want to get the Quesiton Number
                        if (Functions.cmm_left(questionHeader, 1) == "Q")
                        {
                            tableNumber = Functions.cmm_right(questionHeader, questionHeader.Length - 1);
                        }

                        //if the question is AGE, then we don't have a table number
                        if (Functions.LowerCase(surveyQuestion.StoreQuestion) == "age")
                        {
                            tableNumber = "";
                        }


                        #region
                        //are we in a matrix?
                        //if not, then make sure we have everything reset
                        if (!inMatrix)
                        {
                            inMatrix = false;
                            matrixHeader = "";
                            useSurveyQuestionID = 0;
                        }
                        #endregion


                        //????
                        #region
                        if (!string.IsNullOrEmpty(surveyQuestion.SPSSQuestionText))
                        {
                            matrixFill = surveyQuestion.SPSSQuestionText;
                            if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                            {
                                questionText = surveyQuestion.OriginalEnglishText;
                            }
                            else
                            {
                                questionText = surveyQuestion.SPSSQuestionText;
                            }


                        }
                        else
                        {
                            if (surveyQuestion.Param_HeaderSurveyQuestionID > 0)
                            {
                                SurveyQuestion tempHeader = project.GetSurveyQuestion(surveyQuestion.Param_HeaderSurveyQuestionID);

                                if (!string.IsNullOrEmpty(tempHeader.SPSSQuestionText))
                                {
                                    surveyQuestion.SPSSQuestionText = tempHeader.SPSSQuestionText;
                                    matrixFill = surveyQuestion.SPSSQuestionText;
                                }
                            }
                            else
                            {
                                matrixFill = matrixHeader;
                            }
                            questionText = surveyQuestion.OriginalEnglishText;
                        }
                        #endregion

                        #region
                        if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                        {
                            questionText = Functions.cmm_replace(matrixFill, "[FILL]", questionText);
                        }
                        else
                        {
                            if (matrixFill != questionText)
                            {

                                questionText = matrixFill + " " + questionText;
                            }
                        }

                        //clean up the question text 
                        questionText = Functions.cmm_replace(questionText, "\"", "'");
                        #endregion





                        if (showQuestion)
                        {
                            #region
                            if (!simpleForm)
                            {
                                writeSPSS += "compute " + questionHeader + " = 0." + System.Environment.NewLine;
                                writeSPSS += "FORMATS " + questionHeader + " (F2.0)." + System.Environment.NewLine;
                                writeSPSS += "VARIABLE LEVEL " + questionHeader + " (NOMINAL)." + System.Environment.NewLine;
                            }

                            questionText = Functions.CleanHTML(questionText);
                            questionText = Functions.cmm_cstr(questionText);   //strip trim      
                            questionText = Functions.cmm_replace(questionText, "?nt", "'nt");
                            questionText = Functions.cmm_replace(questionText, "?s", "'s");
                            questionText = Functions.cmm_replace(questionText, "?t", "'t");
                            questionText = Functions.cmm_replace(questionText, "?re", "'re");
                            questionText = Functions.cmm_replace(questionText, " ? ", " - ");

                            string showVariableLabels = "";
                            if (!simpleForm)
                            {
                                showVariableLabels = "VARIABLE LABELS ";
                            }

                            if (string.IsNullOrEmpty(tableNumber))
                            {
                                if ((questionHeader == "DEMO_DS") | (questionHeader == "DEMO"))
                                {
                                    writeSPSS += showVariableLabels + questionHeader + " \"Demo Group\"." + System.Environment.NewLine;
                                }
                                else
                                {
                                    writeSPSS += showVariableLabels + questionHeader + " \"" + questionText + "\"." + System.Environment.NewLine;
                                }
                            }
                            else
                            {
                                writeSPSS += showVariableLabels + questionHeader + " \"Table " + tableNumber + ": " + questionText + "\"." + System.Environment.NewLine;
                            }
                            writeSPSS += System.Environment.NewLine;

                            if (useSurveyQuestionID == 0)
                            {
                                if (surveyQuestion.Param_ResponseListSurveyQuestionID > 0)
                                {
                                    useSurveyQuestionID = surveyQuestion.Param_ResponseListSurveyQuestionID;
                                }
                                else
                                {
                                    useSurveyQuestionID = surveyQuestion.SurveyQuestionID;
                                }
                            }

                            if (!simpleForm)
                            {
                                writeSPSS += "Value Labels " + questionHeader + " " + System.Environment.NewLine;
                            }

                            if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_VERBATIM_TEXT)
                            {
                                #region
                                //let's loop through all of our response list items	
                                CMM.ResponseList[] responseList = project.GetResponseList(useSurveyQuestionID);

                                for (int responseCounter = 0; responseCounter < responseList.Length; responseCounter++)
                                {
                                    CMM.ResponseList response = responseList[responseCounter];

                                    if ((response.StationID > 0) & string.IsNullOrEmpty(response.StationCalls))
                                    {
                                        CMM.Station station = new CMM.Station(response.StationID);
                                        response.StationCalls = station.GetCalls();
                                    }

                                    if (!string.IsNullOrEmpty(response.StationCalls))
                                    {
                                        switch (response.OptionValue)
                                        {
                                            case "84":
                                                responseText = "Apple/Beats1";
                                                break;
                                            case "93":
                                                responseText = "None/Don't Know";
                                                break;
                                            case "92":
                                                responseText = "Other";
                                                break;
                                            case "91":
                                                responseText = "Don't Listen Then";
                                                break;
                                            case "90":
                                                responseText = "No Favorite";
                                                break;
                                            default:
                                                responseText = response.StationCalls;
                                                break;
                                        }

                                        switch (responseText)
                                        {
                                            case "IHR":
                                                responseText = "iHeartRadio";
                                                break;
                                            case "PAND":
                                                responseText = "Pandora";
                                                break;
                                            case "SSAT":
                                                responseText = "Sirius/XM Satellite";
                                                break;
                                            case "SPOTIFY":
                                                responseText = "Spotify";
                                                break;
                                        }
                                    }
                                    else
                                    {
                                        responseText = response.EnglishOptionText;
                                    }
                                    responseText = Functions.cmm_replace(responseText, "\"", "'");

                                    responseText = Functions.CleanHTML(responseText);
                                    //Now that we found the correct SQID let's find the right Response				
                                    if (!simpleForm)
                                    {
                                        writeSPSS += response.OptionValue + " \"" + responseText + "\"" + System.Environment.NewLine;
                                    }

                                }
                                #endregion
                            }

                            if (!simpleForm)
                            {
                                writeSPSS += "." + System.Environment.NewLine + System.Environment.NewLine;
                            }
                            #endregion
                        }
                        #endregion
                    }

                    writeSPSS += "BEGIN DATA" + System.Environment.NewLine;
                    writeSPSS += System.Environment.NewLine;
                    writeSPSS += "END DATA.";

                    //build the name, depeding on the type of download
                    if (!simpleForm)
                    {
                        downloadFile = project.ProjectNameFull;
                        downloadFile = Functions.cmm_replace(downloadFile, "/", "_");
                        downloadFile = Functions.cmm_replace(downloadFile, "\\", "_");
                        downloadFile = downloadFile + ".sps";
                    }
                    else
                    {
                        downloadFile = project.ProjectNameFull + "- DP Question Check";
                        downloadFile = Functions.cmm_replace(downloadFile, "/", "_");
                        downloadFile = Functions.cmm_replace(downloadFile, "\\", "_");
                        downloadFile = downloadFile + ".txt";
                    }

                    //write out the file
                    fullDownloadFilePath = Globals.SurveyDataDownloadPath() + downloadFile;
                    using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                    {
                        writeSPSS = Functions.CleanUnicode(writeSPSS);
                        writer.Write(writeSPSS);
                    }

                    return fullDownloadFilePath;
                }
            }
            public class Trackorder
            {
                public int SurveyQuestionID = 0;

                public Trackorder()
                {

                }
            }

            public class TuneOut
            {
                public static string CreateExcelFile(int projectID)
                {

                    CMM.Project project = new Project(projectID);
                    SurveyQuestion[] surveyQuestionList = SurveyQuestion.SurveyQuestionList(projectID, "dial");

                    string surveyDataPath = Globals.SurveyDataDownloadPath();
                    string excelFileName = "Tune Out Data - " + project.ProjectNameFull + "_" + Functions.DateTimeStamp() + ".xlsx";
                    string fullFileName = surveyDataPath + excelFileName;
                    CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullFileName, false);

                    //build the information rows
                    #region
                    int rowIndex = 0;

                    cmmExcel.WriteCellHeader(rowIndex, 0, "Question", "", 200);
                    cmmExcel.WriteCellHeader(rowIndex, 1, "Media\nTime", "", 150);
                    cmmExcel.WriteCellHeader(rowIndex, 2, "Comments", "", 500);
                    cmmExcel.WriteCellHeader(rowIndex, 3, "USID", "", 150);
                    #endregion

                    for (int surveyQuestionCounter = 0; surveyQuestionCounter < surveyQuestionList.Length; surveyQuestionCounter++)
                    {
                        SurveyQuestion surveyQuestion = surveyQuestionList[surveyQuestionCounter];
                        UserSurveyData[] userSurveyDataList = surveyQuestion.LoadTuneOutData();


                        for (int counter = 0; counter < userSurveyDataList.Length; counter++)
                        {
                            UserSurveyData record = userSurveyDataList[counter];

                            rowIndex++;
                            cmmExcel.WriteCellData(rowIndex, 0, surveyQuestion.StoreQuestion);
                            cmmExcel.WriteCellData(rowIndex, 1, CMM.Functions.cmm_cint(record.MediaTime));
                            cmmExcel.WriteCellData(rowIndex, 2, record.Answer2);
                            cmmExcel.WriteCellData(rowIndex, 3, record.UserSurveyID);

                        }//counter
                    }
                    //write out all the data
                    #region

                    #endregion


                    cmmExcel.Save();

                    string downloadMessage = "";
                    FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);
                    downloadMessage = "<br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + fileInfo.Name + "\">" + cmmExcel.SaveFileName + "</a>";

                    return downloadMessage;
                }
            }


            //****************************************************************************************************************
            //                                                   Constructor
            //****************************************************************************************************************
            public static string Process(int projectID = 0, int dataType = 0, string finalStatusIDs = "", string surveyPanelIDs = "", string downloadOptions = "", string fileName = "", string folder = "")
            {

                string returnValue = "";
                int numRecords = 0;
                string fullDownloadFilePath = "";
                bool emailFile = CMM.Functions.cmm_cbool(CMM.Functions.FormData("EmailFile"));
                int userID = CMM.Functions.IntranetUserID();

                //****************************************************************************************************************
                //if we don't get the variables passed in, then we will try and get them from the form post process
                //****************************************************************************************************************
                #region
                if (projectID == 0)
                {
                    projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
                }

                if (dataType == 0)
                {
                    dataType = Functions.cmm_cint(Functions.FormData("DataType"));
                }

                if (string.IsNullOrEmpty(finalStatusIDs))
                {
                    finalStatusIDs = Functions.FormData("FinalStatus");
                }

                if (string.IsNullOrEmpty(surveyPanelIDs))
                {
                    surveyPanelIDs = Functions.FormData("SurveyPanelID");
                }

                if (string.IsNullOrEmpty(downloadOptions))
                {
                    downloadOptions = Functions.FormData("DownloadOptions");
                }
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = Functions.FormData("filename");
                }
                #endregion


                //****************************************************************************************************************
                //Now we need to load the survey and all the information that it comes wth, and all the other small 
                //groups of information that we might need
                //****************************************************************************************************************                
                CMM.Project project = new CMM.Project(projectID, "questions,filters,quotas");

                CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                CMM.Market[] marketList = CMM.Market.List();
                CMM.SurveyPanel[] surveyPanelList = CMM.SurveyPanel.List();
                CMM.SurveyPanel.Bids[] surveyPanelBidList = CMM.SurveyPanel.Bids.LoadbyProject(project.ProjectID);

                //****************************************************************************************************************
                //This will load all the survey data (by survey, not by USID), and the UserSurvey Records
                //****************************************************************************************************************
                project.LoadSurveyData();
                project.LoadUserSurveyRecords();

                //****************************************************************************************************************
                //loop through each question in the survey, and mark if it has OTHER options and/or WEIGHT options, so 
                //we know how to seperate the data
                //****************************************************************************************************************
                for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                #region
                {
                    project.SurveyQuestions[counter].MarkHasOtherOption();
                    project.SurveyQuestions[counter].MarkHasWeights();
                    if (Functions.cmm_findValue(downloadOptions, "SplitOutAnswers"))
                    {
                        project.SurveyQuestions[counter].MarkNumDataColumns(project.UserData);
                    }
                    else
                    {
                        project.SurveyQuestions[counter].DownloadNumColumns = 1;
                    }
                }
                #endregion

                //****************************************************************************************************************
                //loop through each UserSurveyRecord to see what to mark as download
                //****************************************************************************************************************
                for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                #region
                {
                    //****************************************************************************************************************
                    //create a shortcut variable for the UserSurvey record, and initialize some variables
                    //****************************************************************************************************************
                    CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                    userSurvey.SurveyCounty = Functions.cmm_defaultValue(userSurvey.SurveyCounty, "N/A");

                    /******************************************************************************************/
                    //if ALL (0) surveypanels isn't an option then let's check individual survey panel
                    /******************************************************************************************/
                    if (!Functions.cmm_findValue(surveyPanelIDs, "0"))
                    #region
                    {
                        if (!Functions.cmm_findValue(surveyPanelIDs, userSurvey.SurveyPanelID))
                        {
                            userSurvey.DownloadData = false;
                        }
                    }
                    #endregion

                    /******************************************************************************************/
                    //check if they are FINAL STATUS checked
                    /******************************************************************************************/
                    if (!Functions.cmm_findValue(finalStatusIDs, "ALL"))
                    #region
                    {
                        if (!Functions.cmm_findValue(finalStatusIDs, userSurvey.FinalStatus))
                        {
                            userSurvey.DownloadData = false;
                        }
                    }
                    #endregion

                    /******************************************************************************************/
                    //if the user doesn't have a final status, it won't be found in the search above
                    /******************************************************************************************/
                    if (Functions.cmm_findValue(finalStatusIDs, "N/A"))
                    #region
                    {
                        if (string.IsNullOrEmpty(userSurvey.FinalStatus))
                        {
                            if (!userSurvey.DownloadData)
                            {
                                userSurvey.DownloadData = true;
                            }
                        }
                    }
                    #endregion

                    /******************************************************************************************/
                    //check if we want to download Walkthroughs (regardless of SurveyPanel)
                    /******************************************************************************************/
                    if (!Functions.cmm_findValue(downloadOptions, "IncludeWalkThroughs"))
                    #region
                    {
                        if (userSurvey.WalkThrough)
                        {
                            userSurvey.DownloadData = false;
                        }
                    }
                    #endregion


                    /******************************************************************************************/
                    /* if we want to download the user, let's do a little more work                           */
                    /******************************************************************************************/
                    if (userSurvey.DownloadData)
                    #region
                    {
                        numRecords++;

                        Market tempMarket = null;

                        //using the pre populated market list, get the market for this record
                        tempMarket = Market.Get(marketList, userSurvey.SurveyUserMarketID);
                        if (tempMarket != null)
                        {
                            userSurvey.SurveyUserMarketName = tempMarket.MarketName;
                        }
                        userSurvey.SurveyUserMarketName = Functions.cmm_defaultValue(userSurvey.SurveyUserMarketName, "N/A");

                        //using the same pre populate market list, update the market based on zip
                        tempMarket = Market.Get(marketList, userSurvey.SurveyZipMarketID);
                        if (tempMarket != null)
                        {
                            userSurvey.SurveyZipMarketName = tempMarket.MarketName;
                        }
                        userSurvey.SurveyZipMarketName = Functions.cmm_defaultValue(userSurvey.SurveyZipMarketName, "N/A");

                        //base on the pre populated SurveyPanel list, update the survey panel name
                        SurveyPanel surveyPanel = SurveyPanel.Get(surveyPanelList, userSurvey.SurveyPanelID);
                        if (surveyPanel != null)
                        {
                            userSurvey.SurveyPanel = surveyPanel.SurveyPanelName;

                            //if we have a survey panel, look at the bids and get the cost for that user
                            CMM.SurveyPanel.Bids surveyPanelBid = CMM.SurveyPanel.Bids.Get(surveyPanelBidList, userSurvey.SurveyPanelID);
                            if (surveyPanelBid != null)
                            {
                                userSurvey.SurveyPanelCost = surveyPanelBid.TotalRate(project);
                            }

                        }
                    }
                    #endregion
                }
                #endregion

                //****************************************************************************************************************
                //depending on the type of file, direct to the proper function to finish the job
                //****************************************************************************************************************
                switch (dataType)
                #region
                {
                    case 1: //all file
                        #region
                        bool multiMarket = false;

                        JSONMessage json = CMM.Project.SurveyDownload.AllFile(project, downloadOptions, ref fileName, ref fullDownloadFilePath, ref multiMarket, 0);
                        //****************************************************************************************************************
                        //now we are done, if we were successfull, then show the # records
                        //****************************************************************************************************************
                        if (json.success)
                        {
                            if (multiMarket)
                            {
                                returnValue = json.message;

                            }
                            else
                            {
                                returnValue = "You have downloaded " + numRecords + " record(s) to <br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + fileName + "\">" + fullDownloadFilePath + "</a>";
                                if (emailFile)
                                {
                                    Personnel personnel = new Personnel(userID);
                                    Email email = new Email(Email.INTRANET, 131);
                                    email.To = personnel.Email;
                                    email.AttachmentLocation = fullDownloadFilePath;
                                    email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", project.ProjectNameFull);
                                    email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", project.ProjectNameFull);
                                    email.Send();
                                }
                            }

                        }
                        else
                        {

                            returnValue = "There seems to be an error downloading your data<br>Error: " + fullDownloadFilePath + ".  Possible, the file is already open.  You can enter a unique filename in the box below and try again";

                        }

                        break;
                    #endregion
                    case 2: //HeatMap Verbatims
                        #region
                        returnValue = CMM.Project.SurveyDownload.HeatMapVerbatim(project);
                        break;
                    #endregion
                    case 6: //HeatMap Verbatims
                        #region
                        returnValue = CMM.Project.SurveyDownload.TuneOut.CreateExcelFile(project.ProjectID);
                        break;

                    #endregion
                    case 5: //cornerstone
                        returnValue = CMM.Project.SurveyDownload.Cornerstone(project);

                        break;
                }
                #endregion

                return returnValue;
            }
            public static JSONMessage AllFile(Project project, string downloadOptions, ref string fileName, ref string fullDownloadFilePath, ref bool isMultiMarket, int marketID = 0)
            {
                string downloadMessage = "";
                int qualifierProjectID = 0;
                Project qualifierProject = null;

                JSONMessage json = new JSONMessage();

                try
                {
                    //let's check if we want to do multiple markets and it's the first market
                    if ((Functions.cmm_findValue(downloadOptions, "DownloadSeperateFilesByMarket")) && (marketID == 0))
                    {
                        isMultiMarket = true;
                        SurveyMarket[] surveyMarketList = SurveyMarket.List(project.SalesOrderID);
                        for (int marketCounter = 0; marketCounter < surveyMarketList.Length; marketCounter++)
                        {
                            SurveyMarket surveyMarket = surveyMarketList[marketCounter];
                            string marketFileName = fileName;
                            string marketFullDownloadFilePath = "";
                            bool multiMarket = false;
                            AllFile(project, downloadOptions, ref marketFileName, ref marketFullDownloadFilePath, ref multiMarket, surveyMarket.MarketID);
                        }

                        json.success = true;
                        json.message = "Files Have Been Downloaded For Each Market in the download folder!";
                        return json;
                    }

                    //****************************************************************************************************************
                    //build the filename
                    //****************************************************************************************************************
                    if (string.IsNullOrEmpty(fileName))
                    #region
                    {


                        fileName = project.ProjectNameFull;
                        fileName = Functions.CleanFileNameForDownload(fileName);
                        if (marketID > 0)
                        {
                            Market market = new Market(marketID);
                            fileName += "_" + market.MarketName;
                        }

                        fileName = Functions.cmm_replace(fileName, "/", "_");
                        fileName = Functions.cmm_replace(fileName, "\\", "_");

                        //  fileName = "S" + project.ProjectID;
                        fileName = fileName + ".csv";
                        fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;
                    }
                    else
                    {
                        if (marketID > 0)
                        {
                            Market market = new Market(marketID);
                            fileName += "_" + market.MarketName;
                        }
                        fileName = Functions.cmm_replace(fileName, "/", "_");
                        fileName = Functions.cmm_replace(fileName, "\\", "_");
                        fileName = fileName + ".csv";
                        fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;
                    }
                    #endregion



                    using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                    #region
                    {
                        //****************************************************************************************************************
                        //write out the standard headers
                        //****************************************************************************************************************
                        writer.Write(Functions.writeData("UserSurveyID", true));
                        writer.Write(Functions.writeData("WalkThrough", true));
                        writer.Write(Functions.writeData("DateStarted", true));
                        writer.Write(Functions.writeData("Email", true));
                        writer.Write(Functions.writeData("SurveyPanelID", true));
                        writer.Write(Functions.writeData("SurveyPanel", true));
                        writer.Write(Functions.writeData("SurveyPanelCost", true));
                        writer.Write(Functions.writeData("SurveyPanelUserID", true));
                        writer.Write(Functions.writeData("SurveyPanelTag1", true));
                        writer.Write(Functions.writeData("SurveyPanelTag2", true));
                        writer.Write(Functions.writeData("SurveyPanelTag3", true));
                        writer.Write(Functions.writeData("FinalStatus", true));
                        writer.Write(Functions.writeData("FinalStatusDate", true));
                        writer.Write(Functions.writeData("Completion Minutes", true));
                        writer.Write(Functions.writeData("NumHooks", true));
                        writer.Write(Functions.writeData("SurveyUserMarketID", true));
                        writer.Write(Functions.writeData("SurveyUserMarketName", true));
                        writer.Write(Functions.writeData("SurveyZipMarketID", true));
                        writer.Write(Functions.writeData("SurveyZipMarketName", true));
                        writer.Write(Functions.writeData("SurveyZipCountyName", true));
                        writer.Write(Functions.writeData("DataSource", true));
                        writer.Write(Functions.writeData("SurveyLanguage", true));
                        writer.Write(Functions.writeData("SurveyBrowserType", true));

                        //****************************************************************************************************************
                        //if we hve Focus Block Qualifier Dat
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "QualifierData"))
                        {
                            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                            qualifierProjectID = salesOrder.GetQualifierProjectID();
                            qualifierProject = new Project(qualifierProjectID, "all");
                            qualifierProject.LoadSurveyData();
                            qualifierProject.LoadUserSurveyRecords();

                            //****************************************************************************************************************
                            //this will now write out all the rest of the QUESTION HEADERS
                            //****************************************************************************************************************
                            for (int counter = 0; counter < qualifierProject.SurveyQuestions.Length; counter++)
                            {
                                #region
                                SurveyQuestion surveyQuestion = qualifierProject.SurveyQuestions[counter];
                                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                                //only write out questions that have DATA
                                if ((questionType.HasData) | (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                {
                                    if (surveyQuestion.DownloadNumColumns <= 1)
                                    {
                                        writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                                        if (surveyQuestion.DownloadHasWeights)
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_Target", true));
                                        }
                                    }
                                    else
                                    {
                                        for (int columnCounter = 1; columnCounter <= surveyQuestion.DownloadNumColumns; columnCounter++)
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_" + columnCounter, true));
                                        }
                                    }

                                    if ((surveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                    {
                                        writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_OTHER", true));
                                    }

                                    //djr 3.28.20
                                    if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                    {
                                        if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_RL_VERBATIM", true));
                                        }
                                    }
                                }
                                #endregion
                            }
                        }

                        //****************************************************************************************************************
                        //VERISOUL
                        //****************************************************************************************************************
                        bool allowVerisoul = Functions.cmm_cbool(GlobalSettings.GetValue(481));
                        bool verisoulCompletesOnly = Functions.cmm_cbool(GlobalSettings.GetValue(482));
                        CMM.SurveyQuestion[] versisoulQuestionLIst = Array.FindAll(project.SurveyQuestions, x => x.SurveyQuestionTypeID == Globals.QUESTIONTYPE_VERISOUL);

                        for (int counter = 0; counter < versisoulQuestionLIst.Length; counter++)
                        {
                            #region
                            SurveyQuestion surveyQuestion = versisoulQuestionLIst[counter];
                            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                            writer.Write(Functions.writeData("VS_DECISION", true));
                            if (allowVerisoul)
                            {
                                writer.Write(Functions.writeData("VS_SCORE", true));
                                writer.Write(Functions.writeData("VS_LISTS", true));
                                writer.Write(Functions.writeData("VS_DUPE", true));
                                writer.Write(Functions.writeData("VS_NUM_LINKS", true));
                                writer.Write(Functions.writeData("VS_BOT_%", true));
                                writer.Write(Functions.writeData("VS_DEVICE_%", true));
                                writer.Write(Functions.writeData("VS_PROXY_%", true));
                                writer.Write(Functions.writeData("VS_VPN_%", true));
                                writer.Write(Functions.writeData("VS_DATACENTER_%", true));
                                writer.Write(Functions.writeData("VS_LOCATION_SPOOF_%", true));
                                writer.Write(Functions.writeData("VS_RECENT_FRAUD_%", true));
                            }
                            #endregion
                        }


                        //****************************************************************************************************************
                        //this will now write out all the rest of the QUESTION HEADERS
                        //****************************************************************************************************************
                        for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                        {
                            #region
                            SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                            if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_VERISOUL)
                            {
                                //only write out questions that have DATA
                                if ((questionType.HasData) | (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                {
                                    if (surveyQuestion.DownloadNumColumns <= 1)
                                    {
                                        writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                                        if (surveyQuestion.DownloadHasWeights)
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_Target", true));
                                        }
                                    }
                                    else
                                    {
                                        for (int columnCounter = 1; columnCounter <= surveyQuestion.DownloadNumColumns; columnCounter++)
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_" + columnCounter, true));
                                        }
                                    }

                                    if ((surveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                    {
                                        writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_OTHER", true));
                                    }

                                    //djr 3.28.20
                                    if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                    {
                                        if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                        {
                                            writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_RL_VERBATIM", true));
                                        }
                                    }
                                }
                            }
                            #endregion

                        }

                        #region 
                        //****************************************************************************************************************
                        //show rooms
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "ShowRooms"))
                        {
                            writer.Write(Functions.writeData("Room", true));
                        }

                        //****************************************************************************************************************
                        //now write out any questions that were tagged as ORDER they were asked
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "TrackAskOrder"))
                        {
                            #region
                            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                            {
                                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                                if (surveyQuestion.TrackAskOrder)
                                {
                                    writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_TRACKORDER", true));
                                }
                            }
                            #endregion
                        }


                        //****************************************************************************************************************
                        //now write any quotas
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "DownloadQuotas"))
                        {
                            #region
                            writer.Write(Functions.writeData("QUOTA START", true));
                            for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
                            {
                                CMM.QuotaGroup quotaGroup = project.Quotas[groupCounter];
                                writer.Write(Functions.writeData("Group: " + quotaGroup.GroupName, true));
                                for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                                {
                                    CMM.Quota quota = quotaGroup.Quotas[quotaCounter];
                                    writer.Write(Functions.writeData("Quota: " + quota.QuotaName, true));
                                }
                            }
                            #endregion
                        }

                        //****************************************************************************************************************
                        //write out the Hook Data Header
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "DownloadHooksScores"))
                        {
                            writer.Write(Functions.writeData("HOOK DATA", true));
                        }

                        //****************************************************************************************************************
                        //end the header line
                        //****************************************************************************************************************
                        writer.WriteLine(Functions.writeData("THE END"));

                        #endregion 
                        //****************************************************************************************************************
                        /* 12.14.16 per Denis Gay.  Add Question Text option */
                        //****************************************************************************************************************
                        if (Functions.cmm_findValue(downloadOptions, "ShowTextResponses"))
                        {
                            #region
                            //this is the initial setup....so can be blank
                            writer.Write(Functions.writeData("UserSurveyID", true));
                            writer.Write(Functions.writeData("WalkThrough", true));
                            writer.Write(Functions.writeData("DateStarted", true));
                            writer.Write(Functions.writeData("Email", true));
                            writer.Write(Functions.writeData("SurveyPanelID", true));
                            writer.Write(Functions.writeData("SurveyPanel", true));
                            writer.Write(Functions.writeData("SurveyPanelCost", true));
                            writer.Write(Functions.writeData("SurveyPanelUserID", true));
                            writer.Write(Functions.writeData("SurveyPanelTag1", true));
                            writer.Write(Functions.writeData("SurveyPanelTag2", true));
                            writer.Write(Functions.writeData("SurveyPanelTag3", true));
                            writer.Write(Functions.writeData("FinalStatus", true));
                            writer.Write(Functions.writeData("FinalStatusDate", true));
                            writer.Write(Functions.writeData("Completion Minutes", true));
                            writer.Write(Functions.writeData("NumHooks", true));
                            writer.Write(Functions.writeData("SurveyUserMarketID", true));
                            writer.Write(Functions.writeData("SurveyUserMarketName", true));
                            writer.Write(Functions.writeData("SurveyZipMarketID", true));
                            writer.Write(Functions.writeData("SurveyZipMarketName", true));
                            writer.Write(Functions.writeData("SurveyZipCountyName", true));
                            writer.Write(Functions.writeData("DataSource", true));
                            writer.Write(Functions.writeData("SurveyLanguage", true));
                            writer.Write(Functions.writeData("SurveyBrowserType", true));

                            //
                            bool inMatrix = false;
                            string matrixHeader = "";
                            string matrixFill = "";
                            string questionText = "";

                            //****************************************************************************************************************
                            //aualifier Data
                            //****************************************************************************************************************
                            if (Functions.cmm_findValue(downloadOptions, "QualifierData"))
                            {
                                for (int counter = 0; counter < qualifierProject.SurveyQuestions.Length; counter++)
                                {
                                    #region
                                    SurveyQuestion qualifierSurveyQuestion = qualifierProject.SurveyQuestions[counter];
                                    SurveyQuestionType questionType = qualifierSurveyQuestion.SurveyQuestionType;

                                    //only write out questions that have DATA

                                    if (qualifierSurveyQuestion.DownloadNumColumns <= 1)
                                    {
                                        #region
                                        //write out the question text

                                        #region
                                        //are we in a matrix?
                                        //if not, then make sure we have everything reset
                                        if (!inMatrix)
                                        {
                                            inMatrix = false;
                                            matrixHeader = "";
                                        }
                                        #endregion


                                        //????
                                        #region
                                        if (!string.IsNullOrEmpty(qualifierSurveyQuestion.SPSSQuestionText))
                                        {
                                            matrixFill = qualifierSurveyQuestion.SPSSQuestionText;
                                            if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                            {
                                                questionText = qualifierSurveyQuestion.OriginalEnglishText;
                                            }
                                            else
                                            {
                                                questionText = qualifierSurveyQuestion.SPSSQuestionText;
                                            }
                                        }
                                        else
                                        {
                                            if (qualifierSurveyQuestion.Param_HeaderSurveyQuestionID > 0)
                                            {
                                                SurveyQuestion tempHeader = project.GetSurveyQuestion(qualifierSurveyQuestion.Param_HeaderSurveyQuestionID);

                                                if (!string.IsNullOrEmpty(tempHeader.SPSSQuestionText))
                                                {
                                                    qualifierSurveyQuestion.SPSSQuestionText = tempHeader.SPSSQuestionText;
                                                    matrixFill = qualifierSurveyQuestion.SPSSQuestionText;
                                                    questionText = qualifierSurveyQuestion.OriginalEnglishText;
                                                }
                                            }
                                            else
                                            {
                                                if (qualifierSurveyQuestion.MatrixBlockID > 0)
                                                {
                                                    CMM.SurveyQuestion matrixQuestion = project.GetSurveyQuestion(qualifierSurveyQuestion.MatrixBlockID);

                                                    matrixFill = matrixQuestion.SPSSQuestionText;
                                                    if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                                    {
                                                        questionText = Functions.cmm_replace(matrixFill, "[FILL]", qualifierSurveyQuestion.OriginalEnglishText);
                                                    }
                                                    else
                                                    {
                                                        questionText = qualifierSurveyQuestion.SPSSQuestionText;
                                                    }
                                                }
                                                else
                                                {
                                                    questionText = qualifierSurveyQuestion.OriginalEnglishText;
                                                }
                                                matrixFill = matrixHeader;
                                            }

                                        }
                                        #endregion

                                        #region
                                        if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                        {
                                            questionText = Functions.cmm_replace(matrixFill, "[FILL]", questionText);
                                        }
                                        else
                                        {
                                            if (matrixFill != questionText)
                                            {

                                                questionText = matrixFill + " " + questionText;
                                            }
                                        }

                                        //clean up the question text and only take the left 255 characters
                                        questionText = Functions.cmm_replace(questionText, "\"", "'");
                                        #endregion

                                        if ((questionType.HasData) | (qualifierSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                        {
                                            #region
                                            if (string.IsNullOrEmpty(qualifierSurveyQuestion.SPSSQuestionText))
                                            {
                                                // if (string.IsNullOrEmpty(surveyQuestion.EnglishText))
                                                if (string.IsNullOrEmpty(questionText))
                                                {
                                                    writer.Write(Functions.writeData(qualifierSurveyQuestion.StoreQuestion, true));
                                                }
                                                else
                                                {
                                                    writer.Write(Functions.writeData(questionText, true));
                                                }
                                            }
                                            else
                                            {
                                                writer.Write(Functions.writeData(questionText, true));
                                            }

                                            if (qualifierSurveyQuestion.DownloadHasWeights)
                                            {
                                                /* for target files, just leave this field blank */
                                                writer.Write(Functions.writeData("", true));
                                            }
                                            #endregion
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        if ((questionType.HasData) | (qualifierSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                        {
                                            for (int columnCounter = 1; columnCounter <= qualifierSurveyQuestion.DownloadNumColumns; columnCounter++)
                                            {
                                                //write out blanks for the multiple columns
                                                writer.Write(Functions.writeData("", true));
                                            }
                                        }
                                    }
                                    if ((questionType.HasData) | (qualifierSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                    {
                                        if ((qualifierSurveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                        {
                                            //write out blanks for the multiple columns
                                            writer.Write("", true);
                                        }
                                    }

                                    if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                    {
                                        if ((qualifierSurveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (qualifierSurveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                        {
                                            //write out blanks for the multiple columns
                                            writer.Write("", true);
                                        }
                                    }
                                    #endregion
                                }
                            }

                            //****************************************************************************************************************
                            //Verisoul
                            //****************************************************************************************************************
                            for (int counter = 0; counter < versisoulQuestionLIst.Length; counter++)
                            {
                                #region
                                SurveyQuestion surveyQuestion = versisoulQuestionLIst[counter];
                                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                                writer.Write(Functions.writeData("VS_DECISION", true));
                                if (allowVerisoul)
                                {
                                    writer.Write(Functions.writeData("VS_SCORE", true));
                                    writer.Write(Functions.writeData("VS_LISTS", true));
                                    writer.Write(Functions.writeData("VS_DUPE", true));
                                    writer.Write(Functions.writeData("VS_NUM_LINKS", true));
                                    writer.Write(Functions.writeData("VS_BOT_%", true));
                                    writer.Write(Functions.writeData("VS_DEVICE_%", true));
                                    writer.Write(Functions.writeData("VS_PROXY_%", true));
                                    writer.Write(Functions.writeData("VS_VPN_%", true));
                                    writer.Write(Functions.writeData("VS_DATACENTER_%", true));
                                    writer.Write(Functions.writeData("VS_LOCATION_SPOOF_%%", true));
                                    writer.Write(Functions.writeData("VS_RECENT_FRAUD_%", true));
                                }
                                #endregion
                            }

                            #endregion
                            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                            {
                                #region
                                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                                if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_VERISOUL)
                                {
                                    if ((questionType.HasData) | (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                    {
                                        if (surveyQuestion.DownloadNumColumns <= 1)
                                        {
                                            //write out the question text                                       
                                            #region
                                            //are we in a matrix?
                                            //if not, then make sure we have everything reset
                                            if (!inMatrix)
                                            {
                                                inMatrix = false;
                                                matrixHeader = "";
                                            }
                                            #endregion

                                            //????
                                            #region
                                            if (!string.IsNullOrEmpty(surveyQuestion.SPSSQuestionText))
                                            {
                                                matrixFill = surveyQuestion.SPSSQuestionText;
                                                if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                                {
                                                    questionText = surveyQuestion.OriginalEnglishText;
                                                }
                                                else
                                                {
                                                    questionText = surveyQuestion.SPSSQuestionText;
                                                }
                                            }
                                            else
                                            {
                                                if (surveyQuestion.Param_HeaderSurveyQuestionID > 0)
                                                {
                                                    SurveyQuestion tempHeader = project.GetSurveyQuestion(surveyQuestion.Param_HeaderSurveyQuestionID);

                                                    if (!string.IsNullOrEmpty(tempHeader.SPSSQuestionText))
                                                    {
                                                        surveyQuestion.SPSSQuestionText = tempHeader.SPSSQuestionText;
                                                        matrixFill = surveyQuestion.SPSSQuestionText;
                                                        questionText = surveyQuestion.OriginalEnglishText;
                                                    }
                                                }
                                                else
                                                {
                                                    if (surveyQuestion.MatrixBlockID > 0)
                                                    {
                                                        CMM.SurveyQuestion matrixQuestion = project.GetSurveyQuestion(surveyQuestion.MatrixBlockID);

                                                        matrixFill = matrixQuestion.SPSSQuestionText;
                                                        if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                                        {
                                                            questionText = Functions.cmm_replace(matrixFill, "[FILL]", surveyQuestion.OriginalEnglishText);
                                                        }
                                                        else
                                                        {
                                                            questionText = surveyQuestion.SPSSQuestionText;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        questionText = surveyQuestion.OriginalEnglishText;
                                                    }
                                                    matrixFill = matrixHeader;
                                                }

                                            }
                                            #endregion

                                            //
                                            #region
                                            if (Functions.cmm_stringExists(matrixFill, "[FILL]"))
                                            {
                                                questionText = Functions.cmm_replace(matrixFill, "[FILL]", questionText);
                                            }
                                            else
                                            {
                                                if (matrixFill != questionText)
                                                {

                                                    questionText = matrixFill + " " + questionText;
                                                }
                                            }

                                            //clean up the question text and only take the left 255 characters
                                            questionText = Functions.cmm_replace(questionText, "\"", "'");
                                            #endregion

                                            //
                                            #region
                                            if (string.IsNullOrEmpty(surveyQuestion.SPSSQuestionText))
                                            {
                                                // if (string.IsNullOrEmpty(surveyQuestion.EnglishText))
                                                if (string.IsNullOrEmpty(questionText))
                                                {
                                                    writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                                                }
                                                else
                                                {
                                                    writer.Write(Functions.writeData(questionText, true));
                                                }
                                            }
                                            else
                                            {
                                                writer.Write(Functions.writeData(questionText, true));
                                            }

                                            if (surveyQuestion.DownloadHasWeights)
                                            {
                                                /* for target files, just leave this field blank */
                                                writer.Write(Functions.writeData("", true));
                                            }
                                            #endregion

                                        }
                                        else
                                        {
                                            for (int columnCounter = 1; columnCounter <= surveyQuestion.DownloadNumColumns; columnCounter++)
                                            {
                                                //write out blanks for the multiple columns
                                                writer.Write(Functions.writeData("", true));
                                            }
                                        }


                                        if ((surveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                        {
                                            //write out blanks for the multiple columns
                                            writer.Write(Functions.writeData("", true));
                                        }

                                        if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                        {
                                            if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                            {
                                                //write out blanks for the multiple columns
                                                writer.Write("", true);
                                            }
                                        }

                                        if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                        {
                                            if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                            {
                                                //write out blanks for the multiple columns
                                                writer.Write("", true);
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }



                            if (Functions.cmm_findValue(downloadOptions, "ShowRooms"))
                            {
                                writer.Write(Functions.writeData("Room", true));
                            }


                            writer.WriteLine(Functions.writeData(""));

                        }

                        //****************************************************************************************************************
                        //now let's start writing out the data
                        //****************************************************************************************************************
                        for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                        #region
                        {
                            //****************************************************************************************************************
                            //create some local variables to used with a shortcut to the usersurvey record
                            //****************************************************************************************************************
                            string coreValue = "";
                            CMM.UserSurvey userSurvey = project.UserSurvey[counter];

                            //****************************************************************************************************************
                            //if we are doing specific markets, then make sure the record is in that market
                            //****************************************************************************************************************
                            #region

                            bool downloadData = true;
                            if (marketID > 0)
                            {
                                if (userSurvey.SurveyUserMarketID != marketID)
                                {
                                    downloadData = false;
                                }

                            }
                            #endregion

                            //****************************************************************************************************************
                            //only if we want to download the data
                            //****************************************************************************************************************
                            if ((userSurvey.DownloadData) && (downloadData))
                            #region
                            {
                                //****************************************************************************************************************
                                //load the survey questions to the userSurvey Record, for easier processing (usin usersurvey methods)
                                //and load the data specifically for the user
                                //****************************************************************************************************************
                                userSurvey.SurveyQuestion = project.SurveyQuestions;
                                userSurvey.LoadSurveyData(project.UserData);

                                //****************************************************************************************************************
                                //write out the intial usersurvey data
                                //****************************************************************************************************************
                                writer.Write(Functions.writeData(userSurvey.UserSurveyID, true));
                                writer.Write(Functions.writeData(Functions.CBoolToText(userSurvey.WalkThrough), true));
                                writer.Write(Functions.writeData(userSurvey.DateStarted, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyEmail, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanelID, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanel, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanelCost, true));
                                writer.Write(Functions.writeData("'" + userSurvey.SurveyPanelUserID + "'", true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanelTag1, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanelTag2, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyPanelTag3, true));
                                writer.Write(Functions.writeData(userSurvey.FinalStatusDescription, true));
                                writer.Write(Functions.writeData(userSurvey.FinalStatusDate, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyCompletionLengthMins, true));
                                writer.Write(Functions.writeData(userSurvey.NumHooks, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyUserMarketID, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyUserMarketName, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyZipMarketID, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyZipMarketName, true));
                                writer.Write(Functions.writeData(userSurvey.SurveyCounty, true));
                                writer.Write(Functions.writeData("", true));
                                writer.Write(Functions.writeData(Functions.cmm_defaultValue(Functions.cmm_language(userSurvey.SurveyLanguage), "N/A"), true));
                                writer.Write(Functions.writeData(Functions.DeviceType(userSurvey.SurveyBrowserTypeID), true));

                                if (Functions.cmm_findValue(downloadOptions, "QualifierData"))
                                {
                                    CMM.UserSurvey qualifierUserSurvey = new CMM.UserSurvey(userSurvey.QualifierUserSurveyID);
                                    qualifierUserSurvey.SurveyQuestion = qualifierProject.SurveyQuestions;
                                    qualifierUserSurvey.LoadSurveyData(qualifierProject.UserData);

                                    //****************************************************************************************************************
                                    //now let's loop through each question
                                    //****************************************************************************************************************
                                    for (int questionCounter = 0; questionCounter < qualifierProject.SurveyQuestions.Length; questionCounter++)
                                    #region
                                    {
                                        CMM.SurveyQuestion qualifierSurveyQuestion = qualifierProject.SurveyQuestions[questionCounter];
                                        SurveyQuestionType questionType = qualifierSurveyQuestion.SurveyQuestionType;
                                        //****************************************************************************************************************
                                        //we only want to process those questions that HAVE DATA
                                        //****************************************************************************************************************
                                        if ((questionType.HasData) || (qualifierSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                        #region
                                        {
                                            string userData = "";
                                            string otherData = "";
                                            string cumeList = "";
                                            double weightValue = 0;

                                            userData = qualifierUserSurvey.GetData(qualifierSurveyQuestion.SurveyQuestionID, Functions.cmm_findValue(downloadOptions, "ShowTextResponses"), Functions.cmm_findValue(downloadOptions, "ShowTextResponses"));


                                            //****************************************************************************************************************
                                            //if its CORE, we need to store the variable, so we can use it later
                                            //****************************************************************************************************************
                                            if (qualifierSurveyQuestion.StoreQuestion == "CORE")
                                            #region
                                            {
                                                coreValue = userData;
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if its CUME, we need to get the answer, and then combine it with the CORE value.  Basically if CORE doesn't
                                            //exists in CUME, then we add it
                                            //****************************************************************************************************************
                                            if (qualifierSurveyQuestion.StoreQuestion == "CUME")
                                            #region
                                            {
                                                cumeList = userData;

                                                if (Functions.cmm_findValue(downloadOptions, "ShowTextResponses"))
                                                {
                                                    userData = CMM.Project.SurveyDownload.CombineCumCore(cumeList, coreValue, "|");
                                                }
                                                else
                                                {
                                                    userData = CMM.Project.SurveyDownload.CombineCumCore(cumeList, coreValue, ",");
                                                }
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if we want to put everything in column 1
                                            //****************************************************************************************************************
                                            if (qualifierSurveyQuestion.DownloadNumColumns <= 1)
                                            #region
                                            {
                                                userData = Functions.cmm_replace(userData, ",,", ",", true);
                                                if (userData.Length > 0)
                                                {
                                                    if (Functions.cmm_right(userData, 1) == ",")
                                                    {
                                                        userData = Functions.cmm_left(userData, userData.Length - 1);
                                                    }
                                                }

                                                writer.Write(Functions.writeData(userData, true));
                                                if (qualifierSurveyQuestion.DownloadHasWeights)
                                                {
                                                    weightValue = qualifierUserSurvey.GetWeightValue(qualifierSurveyQuestion);
                                                    writer.Write(Functions.writeData(weightValue, true));
                                                }

                                                if (Functions.LowerCase(qualifierSurveyQuestion.StoreQuestion) == "cume")
                                                {
                                                    //      writer.Write(Functions.writeData(cumeList,true));
                                                }
                                            }
                                            else
                                            {
                                                string[] splitUserData = null;
                                                //depending on if they data is split out, use diff delimiter
                                                if (Functions.cmm_findValue(downloadOptions, "ShowTextResponses"))
                                                #region
                                                {

                                                    splitUserData = Functions.Split(userData, "|");
                                                }
                                                else
                                                {
                                                    splitUserData = Functions.Split(userData, ",");
                                                }
                                                #endregion

                                                for (int columnCounter = 1; columnCounter <= qualifierSurveyQuestion.DownloadNumColumns; columnCounter++)
                                                #region
                                                {
                                                    if (!string.IsNullOrEmpty(userData))
                                                    {
                                                        if (columnCounter <= splitUserData.Length)
                                                        {
                                                            userData = splitUserData[columnCounter - 1];
                                                            userData = Functions.cmm_replace(userData, "\"", "'");
                                                            userData = Functions.cmm_replace(userData, ",,", ",", true);
                                                            writer.Write(Functions.writeData(userData, true));
                                                        }
                                                        else
                                                        {
                                                            writer.Write(Functions.writeData("", true));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        writer.Write(Functions.writeData("", true));
                                                    }
                                                } //DownloadNumColumns == 1
                                                #endregion
                                            }
                                            #endregion


                                            //****************************************************************************************************************
                                            //if there is an OTHER option, then we want to get the other value and write it out
                                            //****************************************************************************************************************
                                            if ((qualifierSurveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                            #region
                                            {
                                                otherData = qualifierUserSurvey.GetDataVerbatim(qualifierSurveyQuestion.SurveyQuestionID);
                                                writer.Write(Functions.writeData(otherData, true));
                                            }

                                            //****************************************************************************************************************
                                            //if there is an Resposne List Verbatim
                                            //****************************************************************************************************************
                                            if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                            {
                                                if ((qualifierSurveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (qualifierSurveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                                {
                                                    otherData = qualifierUserSurvey.GetResponseListVerbatimData(qualifierSurveyQuestion.SurveyQuestionID);
                                                    writer.Write(Functions.writeData(otherData, true));
                                                }
                                            }

                                            #endregion
                                        }//if HasData
                                        #endregion

                                    }//for questionCounter
                                    #endregion

                                }


                                //****************************************************************************************************************
                                //verisoul
                                //****************************************************************************************************************
                                if (versisoulQuestionLIst.Length > 0)
                                {
                                    string verisoulDecision = "NO VERISOUL";
                                    string verisoulScore = "N/A";
                                    string verisoulLists = "N/A";
                                    string verisoulDuplicate = "N/A";
                                    string verisoulBotPercentage = "N/A";
                                    string verisoulDeviceRisk = "N/A";
                                    string verisoulProxyRisk = "N/A";
                                    string verisoulVPN = "N/A";
                                    string verisoulDataCenterRisk = "N/A";
                                    string verisoulLocationSppofRisk = "N/A";
                                    string verisoulRecentFraudRisk = "N/A";
                                    string verisoulLinkedAccounts = "N/A";

                                    Console.WriteLine("Record #: " + counter);
                                    if (!string.IsNullOrEmpty(userSurvey.VerisoulSessionID))
                                    {

                                        if (allowVerisoul)
                                        {
                                            bool pullRecord = true;

                                            if ((verisoulCompletesOnly) && (userSurvey.FinalStatus != "COM"))
                                            {
                                                pullRecord = false;

                                            }

                                            if (pullRecord)
                                            {
                                                CMM.VerisoulCMM.GetDecision(userSurvey);

                                                CMM.SessionAuthenticateResponse verisoulResponse = userSurvey.sessionAuthenticateResponse;

                                                if (verisoulResponse.AccountId != null)
                                                {
                                                    verisoulDecision = verisoulResponse.Decision;
                                                    verisoulScore = Functions.cmm_percentage(verisoulResponse.AccountScore, 0);
                                                    verisoulBotPercentage = Functions.cmm_percentage(verisoulResponse.Bot);
                                                    verisoulDeviceRisk = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.DeviceRisk);
                                                    verisoulProxyRisk = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.Proxy);
                                                    verisoulVPN = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.VPN);
                                                    verisoulDataCenterRisk = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.DataCenter);
                                                    verisoulLocationSppofRisk = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.LocationSpoofing);
                                                    verisoulRecentFraudRisk = Functions.cmm_percentage(verisoulResponse.SessionData.RiskSignalScoresData.RecentFraudIP);
                                                    verisoulLinkedAccounts = verisoulResponse.AccountsLinked.ToString();

                                                    verisoulLists = "";
                                                    verisoulDuplicate = "";

                                                    for (int listCounter = 0; listCounter < verisoulResponse.Lists.Count; listCounter++)
                                                    {
                                                        string tempList = verisoulResponse.Lists[listCounter];
                                                        if (Functions.cmm_isNumeric(tempList))
                                                        {
                                                            if (!string.IsNullOrEmpty(verisoulLists))
                                                            {
                                                                verisoulLists += "; ";
                                                            }
                                                            verisoulLists += tempList;
                                                        }
                                                        else
                                                        {
                                                            if (!string.IsNullOrEmpty(verisoulDuplicate))
                                                            {
                                                                verisoulDuplicate += "; ";
                                                            }
                                                            verisoulDuplicate += tempList;
                                                        }

                                                    }
                                                }
                                                else
                                                {
                                                    verisoulDecision = userSurvey.VerisoulResult;

                                                }

                                            }
                                        }
                                        else
                                        {
                                            verisoulDecision = userSurvey.VerisoulResult;
                                        }
                                    }
                                    writer.Write(Functions.writeData(verisoulDecision, true));
                                    writer.Write(Functions.writeData(verisoulScore, true));
                                    writer.Write(Functions.writeData(verisoulLists, true));
                                    writer.Write(Functions.writeData(verisoulDuplicate, true));
                                    writer.Write(Functions.writeData(verisoulLinkedAccounts, true));
                                    
                                    writer.Write(Functions.writeData(verisoulBotPercentage, true));
                                    writer.Write(Functions.writeData(verisoulDeviceRisk, true));
                                    writer.Write(Functions.writeData(verisoulProxyRisk, true));
                                    writer.Write(Functions.writeData(verisoulVPN, true));
                                    writer.Write(Functions.writeData(verisoulDataCenterRisk, true));
                                    writer.Write(Functions.writeData(verisoulLocationSppofRisk, true));
                                    writer.Write(Functions.writeData(verisoulRecentFraudRisk, true));

                                }

                                //****************************************************************************************************************
                                //now let's loop through each question
                                //****************************************************************************************************************
                                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                                #region
                                {

                                    CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                                    SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                                    if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_VERISOUL)
                                    {

                                        //****************************************************************************************************************
                                        //we only want to process those questions that HAVE DATA
                                        //****************************************************************************************************************
                                        if ((questionType.HasData) || (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_QUOTACHECK))
                                        #region
                                        {
                                            string userData = "";
                                            string cumeList = "";
                                            double weightValue = 0;

                                            userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID, Functions.cmm_findValue(downloadOptions, "ShowTextResponses"), Functions.cmm_findValue(downloadOptions, "ShowTextResponses"));


                                            //****************************************************************************************************************
                                            //if its CORE, we need to store the variable, so we can use it later
                                            //****************************************************************************************************************
                                            if (surveyQuestion.StoreQuestion == "CORE")
                                            #region
                                            {
                                                coreValue = userData;
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if its CUME, we need to get the answer, and then combine it with the CORE value.  Basically if CORE doesn't
                                            //exists in CUME, then we add it
                                            //****************************************************************************************************************
                                            if (surveyQuestion.StoreQuestion == "CUME")
                                            #region
                                            {
                                                cumeList = userData;

                                                if (Functions.cmm_findValue(downloadOptions, "ShowTextResponses"))
                                                {
                                                    userData = CMM.Project.SurveyDownload.CombineCumCore(cumeList, coreValue, "|");
                                                }
                                                else
                                                {
                                                    userData = CMM.Project.SurveyDownload.CombineCumCore(cumeList, coreValue, ",");
                                                }
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if we want to put everything in column 1
                                            //****************************************************************************************************************
                                            if (surveyQuestion.DownloadNumColumns <= 1)
                                            #region
                                            {
                                                userData = Functions.cmm_replace(userData, ",,", ",", true);
                                                if (userData.Length > 0)
                                                {
                                                    if (Functions.cmm_right(userData, 1) == ",")
                                                    {
                                                        userData = Functions.cmm_left(userData, userData.Length - 1);
                                                    }
                                                }

                                                writer.Write(Functions.writeData(userData, true));
                                                if (surveyQuestion.DownloadHasWeights)
                                                {
                                                    weightValue = userSurvey.GetWeightValue(surveyQuestion);
                                                    writer.Write(Functions.writeData(weightValue, true));
                                                }

                                                if (Functions.LowerCase(surveyQuestion.StoreQuestion) == "cume")
                                                {
                                                    //      writer.Write(Functions.writeData(cumeList,true));
                                                }
                                            }
                                            else
                                            {
                                                string[] splitUserData = null;
                                                //depending on if they data is split out, use diff delimiter
                                                if (Functions.cmm_findValue(downloadOptions, "ShowTextResponses"))
                                                #region
                                                {

                                                    splitUserData = Functions.Split(userData, "|");
                                                }
                                                else
                                                {
                                                    splitUserData = Functions.Split(userData, ",");
                                                }
                                                #endregion

                                                for (int columnCounter = 1; columnCounter <= surveyQuestion.DownloadNumColumns; columnCounter++)
                                                #region
                                                {
                                                    if (!string.IsNullOrEmpty(userData))
                                                    {
                                                        if (columnCounter <= splitUserData.Length)
                                                        {
                                                            userData = splitUserData[columnCounter - 1];
                                                            userData = Functions.cmm_replace(userData, "\"", "'");
                                                            userData = Functions.cmm_replace(userData, ",,", ",", true);
                                                            writer.Write(Functions.writeData(userData, true));
                                                        }
                                                        else
                                                        {
                                                            writer.Write(Functions.writeData("", true));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        writer.Write(Functions.writeData("", true));
                                                    }
                                                } //DownloadNumColumns == 1
                                                #endregion
                                            }
                                            #endregion


                                            //****************************************************************************************************************
                                            //if there is an OTHER option, then we want to get the other value and write it out
                                            //****************************************************************************************************************
                                            if ((surveyQuestion.DownloadHasOtherOption) & (Functions.cmm_findValue(downloadOptions, "DownloadOtherData")))
                                            #region
                                            {
                                                string otherData = userSurvey.GetDataVerbatim(surveyQuestion.SurveyQuestionID);
                                                writer.Write(Functions.writeData(otherData, true));
                                            }


                                            //****************************************************************************************************************
                                            //if there is an Resposne List Verbatim
                                            //****************************************************************************************************************
                                            if (Functions.cmm_findValue(downloadOptions, "DownloadResponseListVerbatims"))
                                            {
                                                if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                                                {
                                                    string responseListVerbatim = userSurvey.GetResponseListVerbatimData(surveyQuestion.SurveyQuestionID);
                                                    writer.Write(Functions.writeData(responseListVerbatim, true));
                                                }
                                            }


                                            #endregion
                                        }//if HasData
                                        #endregion
                                    }

                                }//for questionCounter
                                #endregion

                                if (Functions.cmm_findValue(downloadOptions, "ShowRooms"))
                                {
                                    SurveyRoom surveyRoom = new SurveyRoom(userSurvey.RoomID);

                                    writer.Write(Functions.writeData(surveyRoom.RoomName, true));
                                }

                                //****************************************************************************************************************
                                //now write out the order in which the tracked questions were asked
                                //****************************************************************************************************************
                                if (Functions.cmm_findValue(downloadOptions, "TrackAskOrder"))
                                {
                                    #region
                                    string askOrder = "";

                                    //first we want to track all the questions that are to be tracked.
                                    //and put them in the variable "askOrder"
                                    for (int dataCounter = 0; dataCounter < userSurvey.Data.Length; dataCounter++)
                                    {
                                        //get the next record
                                        UserSurveyData userData = userSurvey.Data[dataCounter];
                                        for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                                        {
                                            SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];

                                            //this will find the order in which the questions were answersd if we are tracking this question
                                            if ((surveyQuestion.SurveyQuestionID == userData.SurveyQuestionID) && (surveyQuestion.TrackAskOrder))
                                            {
                                                if (!string.IsNullOrEmpty(askOrder))
                                                {
                                                    askOrder += ",";
                                                }
                                                askOrder += userData.SurveyQuestionID;
                                            }
                                        }
                                    }

                                    //now write out the order
                                    for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                                    {
                                        string writeOrder = "0";

                                        SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];
                                        if (surveyQuestion.TrackAskOrder)
                                        {
                                            //this will put it in an array
                                            string[] askOrderList = Functions.Split(askOrder);

                                            for (int askOrderCounter = 0; askOrderCounter < askOrderList.Length; askOrderCounter++)
                                            {
                                                int checkSurveyQuestionID = Functions.cmm_cint(askOrder[askOrderCounter]);
                                                //we found it, the
                                                if (checkSurveyQuestionID == surveyQuestion.SurveyQuestionID)
                                                {
                                                    int nWriteOrder = askOrderCounter + 1;
                                                    writeOrder = nWriteOrder.ToString();
                                                    break;
                                                }

                                            }
                                            //write the resulting avlue if found
                                            writer.Write(Functions.writeData(writeOrder, true));
                                        }
                                    }
                                    #endregion
                                }

                                //****************************************************************************************************************
                                //write out the quota values
                                //****************************************************************************************************************
                                if (Functions.cmm_findValue(downloadOptions, "DownloadQuotas"))
                                {
                                    //****************************************************************************************************************
                                    //load the users quotas
                                    //****************************************************************************************************************
                                    userSurvey.LoadQuotas();
                                    writer.Write(Functions.writeData("", true));
                                    for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
                                    {
                                        string userData = "";
                                        //****************************************************************************************************************
                                        //write out the GROUP
                                        //****************************************************************************************************************
                                        userData = CMM.UserSurvey.QuotaList.QualifiedStatusText(CMM.UserSurvey.QuotaList.QuotaGroupQualifiedStatus(userSurvey.Quotas, project.Quotas[groupCounter].QuotaGroupID));
                                        writer.Write(Functions.writeData(userData, true));

                                        for (int quotaCounter = 0; quotaCounter < project.Quotas[groupCounter].Quotas.Length; quotaCounter++)
                                        {
                                            CMM.Quota quota = project.Quotas[groupCounter].Quotas[quotaCounter];
                                            //****************************************************************************************************************
                                            //write out the quota
                                            //****************************************************************************************************************
                                            userData = CMM.UserSurvey.QuotaList.QualifiedStatusText(CMM.UserSurvey.QuotaList.QuotaQualifiedStatus(userSurvey.Quotas, quota.QuotaID));
                                            writer.Write(Functions.writeData(userData, true));
                                        }
                                    }
                                }

                                //****************************************************************************************************************
                                //write hook scores
                                //****************************************************************************************************************
                                if (Functions.cmm_findValue(downloadOptions, "DownloadHooksScores"))
                                {
                                    //         string hookData = userSurvey.WriteAllHookData();
                                    //         writer.Write(Functions.writeData(hookData, true));
                                }

                                //****************************************************************************************************************
                                //finish up the userSurveyLine
                                //****************************************************************************************************************
                                writer.WriteLine(Functions.writeData(""));

                            }//DownloadData
                            #endregion
                        }
                        #endregion
                    }
                    #endregion

                }
                catch (Exception ex)
                {
                    json.success = false;
                    json.message = ex.Message;
                    return json;
                }

                json.success = true;
                json.message = downloadMessage;
                return json;
            }
            public static string Cornerstone(Project project)
            {
                string downloadMessage = "";
                string hooklistFileName = "";
                string dataFileName = "";
                string dataMapFileName = "";
                string downloadFolder = "";
                int numRecords = 0;

                CMM.Quota targetQuota = project.GetQuota("Total");
                int quotaID = targetQuota.QuotaID;

                CMM.Project.SurveyQuotaQueue[] quotaQueueList = CMM.Project.QuotaQueueList(project.ProjectID, quotaID, 0, "quotaqueue-list");
                try
                {
                    string fileName = project.ProjectNameFull;
                    fileName = Functions.cmm_replace(fileName, "/", "_");
                    fileName = Functions.cmm_replace(fileName, "\\", "_");
                    downloadFolder = Globals.SurveyDataDownloadPath() + fileName + "\\";
                    Functions.DirectoryCreate(downloadFolder);
                    dataFileName = downloadFolder + "data.csv";
                    hooklistFileName = Globals.SurveyDataDownloadPath() + fileName + "\\hooklist.csv";
                    dataMapFileName = Globals.SurveyDataDownloadPath() + fileName + "\\datamap.txt";



                    for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                    {
                        #region
                        SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                        SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                        surveyQuestion.ExportDataQuestion = questionType.DownloadCornerstone;

                        #endregion
                    }

                    //write out the data map file
                    //****************************************************************************************************************
                    #region
                    using (StreamWriter writer = new StreamWriter(dataMapFileName))
                    {
                        for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                        {
                            #region
                            SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                            if (surveyQuestion.ExportDataQuestion)
                            {
                                writer.WriteLine("[" + surveyQuestion.StoreQuestion + "]");
                                writer.WriteLine(surveyQuestion.EnglishText);
                                for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
                                {
                                    CMM.ResponseList response = surveyQuestion.ResponseList[responseCounter];
                                    writer.WriteLine(response.OptionValue + " " + response.EnglishOptionText);
                                }
                                writer.WriteLine("");
                            }
                            #endregion
                        }
                    }
                    #endregion
                    //****************************************************************************************************************

                    //write out the hook file
                    //****************************************************************************************************************
                    #region
                    int songCounter = 0;
                    SurveyHook[] surveyHookList = SurveyHook.List(project.ProjectID);
                    using (StreamWriter writer = new StreamWriter(hooklistFileName))
                    {
                        for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
                        {
                            songCounter++;

                            SurveyHook surveyHook = surveyHookList[hookCounter];
                            writer.Write(Functions.writeData(songCounter, true));
                            writer.Write(Functions.writeData(surveyHook.MediabaseSongID.ToString(), true));
                            writer.Write(Functions.writeData(surveyHook.ArtistName, true));
                            writer.Write(Functions.writeData(surveyHook.SongTitle, true));
                            writer.Write(Functions.writeData(surveyHook.SongYear, true));
                            writer.Write(Functions.writeData(surveyHook.HXID, true));
                            writer.WriteLine(Functions.writeData(surveyHook.HookID));
                        }
                    }
                    #endregion
                    //****************************************************************************************************************

                    //write out the data file
                    #region
                    //****************************************************************************************************************
                    using (StreamWriter writer = new StreamWriter(dataFileName))
                    #region
                    {
                        //****************************************************************************************************************
                        //write out the standard headers
                        //****************************************************************************************************************
                        writer.Write(Functions.writeData("UserSurveyID", true));

                        //****************************************************************************************************************
                        //this will now write out all the rest of the QUESTION HEADERS
                        //****************************************************************************************************************

                        //write out the header
                        #region
                        for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                        {
                            #region
                            SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                            //only write out questions that have DATA
                            if (surveyQuestion.ExportDataQuestion)
                            {

                                if ((surveyQuestion.Param_MaxResponses > 1) | (surveyQuestion.Param_MaxResponses == 0))
                                {
                                    int optionCounter = 0;
                                    for (int responseListCounter = 0; responseListCounter < surveyQuestion.ResponseList.Length; responseListCounter++)
                                    {
                                        ResponseList response = surveyQuestion.ResponseList[responseListCounter];


                                        optionCounter++;
                                        writer.Write(Functions.writeData(surveyQuestion.StoreQuestion + "_" + response.OptionValue, true));
                                    }
                                }
                                else
                                {
                                    writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                                }
                            }
                            #endregion
                        }

                        //write out the song count
                        songCounter = 0;
                        for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
                        {
                            songCounter++;
                            writer.Write(Functions.writeData("Song" + songCounter, true));
                        }//hookCounter   
                        #endregion

                        //****************************************************************************************************************
                        //finish up the userSurveyLine
                        //****************************************************************************************************************
                        writer.WriteLine(Functions.writeData(""));

                        //****************************************************************************************************************
                        //now let's start writing out the data
                        //****************************************************************************************************************
                        project.LoadUserSurveyRecords();
                        project.LoadSurveyData();
                        for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                        #region
                        {
                            //****************************************************************************************************************
                            //create some local variables to used with a shortcut to the usersurvey record
                            //****************************************************************************************************************
                            string coreValue = "";
                            CMM.UserSurvey userSurvey = project.UserSurvey[counter];
                            bool inQueue = Project.SurveyQuotaQueue.RecordExists(quotaQueueList, userSurvey.UserSurveyID);

                            bool hasHookData = false;

                            for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
                            {
                                SurveyHook surveyHook = surveyHookList[hookCounter];
                                string userData = userSurvey.GetDataSurveyHook(surveyHook.SurveyHookID);
                                if (!string.IsNullOrEmpty(userData))
                                {
                                    hasHookData = true;
                                    break;
                                }
                            }
                            if (hasHookData)
                            {
                                if (((!userSurvey.WalkThrough) && (userSurvey.FinalStatus == "COM"))) //|| ((!userSurvey.WalkThrough) & (inQueue)))
                                {
                                    numRecords++;
                                    //****************************************************************************************************************
                                    //load the survey questions to the userSurvey Record, for easier processing (usin usersurvey methods)
                                    //and load the data specifically for the user
                                    //****************************************************************************************************************
                                    userSurvey.SurveyQuestion = project.SurveyQuestions;
                                    userSurvey.LoadSurveyData(project.UserData);

                                    //****************************************************************************************************************
                                    //write out the intial usersurvey data
                                    //****************************************************************************************************************
                                    writer.Write(Functions.writeData(userSurvey.UserSurveyID, true));


                                    //****************************************************************************************************************
                                    //now let's loop through each question
                                    //****************************************************************************************************************
                                    for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                                    #region
                                    {
                                        CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];

                                        //****************************************************************************************************************
                                        //we only want to process those questions that HAVE DATA
                                        //****************************************************************************************************************
                                        if (surveyQuestion.ExportDataQuestion)
                                        #region
                                        {

                                            string cumeList = "";
                                            string userData = "";
                                            userData = userSurvey.GetData(surveyQuestion.SurveyQuestionID);



                                            //****************************************************************************************************************
                                            //if its CORE, we need to store the variable, so we can use it later
                                            //****************************************************************************************************************
                                            if (surveyQuestion.StoreQuestion == "CORE")
                                            #region
                                            {
                                                coreValue = userData;
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if its CUME, we need to get the answer, and then combine it with the CORE value.  Basically if CORE doesn't
                                            //exists in CUME, then we add it
                                            //****************************************************************************************************************
                                            if (surveyQuestion.StoreQuestion == "CUME")
                                            #region
                                            {
                                                cumeList = userData;

                                                userData = CMM.Project.SurveyDownload.CombineCumCore(cumeList, coreValue, ",");
                                            }
                                            #endregion

                                            //****************************************************************************************************************
                                            //if we want to put everything in column 1
                                            //****************************************************************************************************************

                                            if ((surveyQuestion.Param_MaxResponses > 1) | (surveyQuestion.Param_MaxResponses == 0))
                                            {
                                                int optionCounter = 0;
                                                for (int responseListCounter = 0; responseListCounter < surveyQuestion.ResponseList.Length; responseListCounter++)
                                                {
                                                    ResponseList response = surveyQuestion.ResponseList[responseListCounter];

                                                    optionCounter++;
                                                    string findValue1 = Functions.cmm_leadingZeros(response.OptionValue, 2);
                                                    string findValue2 = response.OptionValue.ToString();
                                                    if ((Functions.cmm_findStringArray(findValue1, userData)) | (Functions.cmm_findStringArray(findValue2, userData)))
                                                    {
                                                        writer.Write(Functions.writeData("1", true));
                                                    }
                                                    else
                                                    {
                                                        writer.Write(Functions.writeData("0", true));
                                                    }


                                                }
                                            }
                                            else
                                            {
                                                writer.Write(Functions.writeData(userData, true));
                                            }

                                        }//if HasData
                                        #endregion

                                    }//for questionCounter
                                    #endregion

                                    for (int hookCounter = 0; hookCounter < surveyHookList.Length; hookCounter++)
                                    {
                                        SurveyHook surveyHook = surveyHookList[hookCounter];
                                        string userData = userSurvey.GetDataSurveyHook(surveyHook.SurveyHookID);
                                        if (string.IsNullOrEmpty(userData))
                                        {
                                            userData = "-1";
                                        }
                                        writer.Write(Functions.writeData(userData, true));
                                    }


                                    //****************************************************************************************************************
                                    //finish up the userSurveyLine
                                    //****************************************************************************************************************
                                    writer.WriteLine(Functions.writeData(""));
                                }
                            }


                        }//DownloadData
                        #endregion

                    }
                    #endregion

                    #endregion
                    //****************************************************************************************************************

                    downloadMessage = "You have downloaded " + numRecords + " record(s) to the folder <br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "data/" + fileName + "\">" + downloadFolder + "</a>";

                    //zip up the files
                    #region
                    string zipFileName = fileName + ".zip";
                    string zipfileCompleteFilePath = Globals.SurveyDataDownloadPath() + fileName + ".zip";
                    string fullZipPath = Functions.ZipDirectory(downloadFolder, zipfileCompleteFilePath);
                    downloadMessage += "<br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + zipFileName + "\">Complete Zip File: " + zipFileName + "</a>";
                    #endregion

                    // downloadFolder
                }
                catch (Exception ex)
                {
                    downloadMessage = ex.Message;
                }

                return downloadMessage;
            }
            public static string HeatMapVerbatim(Project project)
            {
                string downloadMessage = "";
                string downloadFolder = "";
                int numRecords = 0;

                try
                {

                    string fileName = project.ProjectNameFull;
                    fileName = Functions.cmm_replace(fileName, "/", "_");
                    fileName = Functions.cmm_replace(fileName, "\\", "_");
                    downloadFolder = Globals.SurveyDataDownloadPath() + fileName + "\\";
                    Functions.DirectoryCreate(downloadFolder);

                    //get a list of Survey Questions that has data
                    SurveyQuestion[] surveyQuestionList = HeatMap.SurveyQuestionList(project.ProjectID);

                    //get all the data for the project
                    HeatMap[] heatMapDataList = HeatMap.ListByProject(project.ProjectID);

                    //don't show hidden comments
                    heatMapDataList = Array.FindAll(heatMapDataList, x => x.HideComment == false);

                    downloadMessage = "The following file(s) have been downloaded to the folder: " + downloadFolder;

                    for (int surveyQuestionCounter = 0; surveyQuestionCounter < surveyQuestionList.Length; surveyQuestionCounter++)
                    {
                        SurveyQuestion surveyQuestion = surveyQuestionList[surveyQuestionCounter];

                        //build the file name
                        string surveyQuestionFileName = "heat_map_verbatim_" + Functions.CleanFileName(surveyQuestion.StoreQuestion) + ".csv";

                        //build the downloadFullPath
                        string downloadFullPath = downloadFolder + "\\" + surveyQuestionFileName;

                        //get the data for that surveyquestion 
                        HeatMap[] heatMapDataFilterList = Array.FindAll(heatMapDataList, x => x.SurveyQuestionID == surveyQuestion.SurveyQuestionID);

                        using (StreamWriter writer = new StreamWriter(downloadFullPath))
                        {
                            writer.Write(Functions.writeData("Survey Question", true));
                            writer.Write(Functions.writeData("Room", true));
                            writer.Write(Functions.writeData("Screen Name", true));
                            writer.Write(Functions.writeData("Like/Dislike", true));
                            writer.Write(Functions.writeData("Comment", true));
                            writer.Write(Functions.writeData("X-Point", true));
                            writer.Write(Functions.writeData("Y-Point", true));
                            writer.WriteLine(Functions.writeData("Time Location"));

                            for (int counter = 0; counter < heatMapDataFilterList.Length; counter++)
                            {
                                #region
                                numRecords++;
                                HeatMap heatMapData = heatMapDataFilterList[counter];
                                SurveyRoom surveyRoom = new SurveyRoom(heatMapData.RoomID);
                                UserSurvey userSurvey = new CMM.UserSurvey(heatMapData.UserSurveyID);
                                //  User user = new CMM.User(userSurvey.UserID);
                                ScreenNames screenName = new ScreenNames(userSurvey.ScreenNameID);

                                writer.Write(Functions.writeData(surveyQuestion.StoreQuestion, true));
                                writer.Write(Functions.writeData(surveyRoom.RoomName, true));
                                writer.Write(Functions.writeData(screenName.ScreenName, true));
                                writer.Write(Functions.writeData(heatMapData.LikeDislike, true));
                                writer.Write(Functions.writeData(heatMapData.Comment, true));
                                writer.Write(Functions.writeData(heatMapData.XPoint, true));
                                writer.Write(Functions.writeData(heatMapData.YPoint, true));
                                writer.WriteLine(Functions.writeData(heatMapData.TimeLoc));
                                #endregion
                            }

                            downloadMessage += "<br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + fileName + "/" + surveyQuestionFileName + "\">" + surveyQuestion.StoreQuestion + "</a>";
                        }


                    }
                    // downloadFolder

                    //zip up the files
                    #region
                    string zipFileName = fileName + ".zip";
                    string zipfileCompleteFilePath = Globals.SurveyDataDownloadPath() + fileName + ".zip";

                    string fullZipPath = Functions.ZipDirectory(downloadFolder, zipfileCompleteFilePath);


                    downloadMessage += "<br><br><a target=\"_blank\" href=\"" + Functions.WebsiteRootLocation() + "vd-SurveyDataDownloads/" + zipFileName + "\">Complete Zip File: " + zipFileName + "</a>";


                    #endregion
                }
                catch (Exception ex)
                {
                    downloadMessage = ex.Message;
                }


                return downloadMessage;
            }
            public static string CombineCumCore(string cumeList, string coreValue, string delimiter)
            {
                string[] splitCumeList = Functions.Split(cumeList, delimiter);
                int cumeCounter = 0;
                bool coreFound = false;
                string finalCumeList = "";

                for (int counter = 0; counter < splitCumeList.Length; counter++)
                {
                    string cume = Functions.cmm_cstr(splitCumeList[counter]);
                    if (!string.IsNullOrEmpty(cume))
                    {
                        cumeCounter++;
                        if (cume == coreValue)
                        {
                            coreFound = true;
                        }
                    }

                    if (coreFound)
                    {
                        finalCumeList = cumeList;
                    }
                    else
                    {
                        if (cumeCounter == 0)
                        {
                            finalCumeList = coreValue;
                        }
                        else
                        {
                            //we want to add spaces
                            if (delimiter == "|")
                            {
                                delimiter = " | ";
                            }
                            finalCumeList = cumeList + delimiter + coreValue;
                        }
                    }

                }

                return finalCumeList;
            }
            public static string SplitCumes(string cumeList)
            {
                string[] splitCumeList = Functions.Split(cumeList, ",");
                string returnCumeList = "";

                for (int counter = 1; counter <= 28; counter++)
                {
                    string cumeCodeList = "  ";
                    for (int cumeCounter = 0; cumeCounter < splitCumeList.Length; cumeCounter++)
                    {
                        string cumeCode = Functions.cmm_cstr(splitCumeList[cumeCounter]);
                        cumeCode = Functions.cmm_leadingZeros(cumeCode, 2);
                        string cumeCodeCheck = Functions.cmm_leadingZeros(counter, 2);
                        if (cumeCode == cumeCodeCheck)
                        {
                            cumeCodeList = cumeCode;
                            break;
                        }
                    }//for
                    returnCumeList += cumeCodeList;
                }//for counter
                return returnCumeList;
            }
        }//class: CMM.Project.Download
        public class SurveyReprocessQuotas
        {
            public string FinalStatus = "";
            public int NumRecords = 0;

            public SurveyReprocessQuotas()
            {

            }

            public static void InitializeProcess(int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "SurveyQuotas_ReProcess_Process";
                    data.AddParam("@Type", "reprocess-quotas-initialize");
                    data.AddParam("@ProjectID", surveyID);
                    data.Execute(true);

                }
                catch
                { }
                finally
                {
                    data.Dispose();
                }

            }

            public static CMM.Project.SurveyReprocessQuotas[] GetList(int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Project.SurveyReprocessQuotas[] theList = null;

                int counter = 0;

                try
                {

                    data.StoredProcedure = "SurveyQuotas_ReProcess_Process";
                    data.AddParam("@Type", "reprocess-quotas-list");
                    data.AddParam("@ProjectID", surveyID);
                    dt = data.GetData(true, "ReprocessQuotas.GetList");
                    data.Dispose();
                    theList = new CMM.Project.SurveyReprocessQuotas[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CMM.Project.SurveyReprocessQuotas();

                        theList[counter].FinalStatus = Functions.cmm_cstr(row["FinalStatus"]);
                        theList[counter].FinalStatus = Functions.cmm_defaultValue(theList[counter].FinalStatus, "N/A");
                        theList[counter].NumRecords = Functions.cmm_cint(row["NumRecords"]);
                        counter++;
                    }
                }
                catch
                { }
                finally
                {
                    dt.Dispose();
                }

                return theList;

            }

            public static CMM.UserSurvey[] ChangedRecords(int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.UserSurvey[] theList = null;

                int counter = 0;

                try
                {

                    data.StoredProcedure = "SurveyQuotas_ReProcess_Process";
                    data.AddParam("@Type", "reprocess-quotas-changedrecords");
                    data.AddParam("@ProjectID", surveyID);
                    dt = data.GetData(true, "ReprocessQuotas.GetList");
                    data.Dispose();
                    theList = new CMM.UserSurvey[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CMM.UserSurvey();
                        theList[counter].LoadRecord(row, "ReprocessQuotas.ChangedRecords");
                        counter++;
                    }
                }
                catch
                { }
                finally
                {
                    dt.Dispose();
                }

                return theList;

            }

            public static string GetUserSurveyListByStatus(int surveyID, string finalStatus, string surveyPanelIDs)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string theList = "";

                try
                {

                    data.StoredProcedure = "SurveyQuotas_ReProcess_Process";
                    data.AddParam("@Type", "reprocess-quotas-usersurveylist");
                    data.AddParam("@ProjectID", surveyID);
                    data.AddParam("@FinalStatus", finalStatus);
                    dt = data.GetData(true, "ReprocessQuotas.GetUserSurveyListByStatus");
                    data.Dispose();
                    foreach (DataRow row in dt.Rows)
                    {
                        int userSurveyID = Functions.cmm_cint(Functions.cmm_cstr(row["UserSurveyID"]));
                        int surveyPanelID = Functions.cmm_cint(Functions.cmm_cstr(row["SurveyPanelID"]));

                        if (userSurveyID > 0)
                        {
                            if (Functions.cmm_findValue(surveyPanelID, surveyPanelIDs))
                            {
                                if (!string.IsNullOrEmpty(theList))
                                {
                                    theList += ",";
                                }

                                theList += userSurveyID;
                            }
                        }

                    }
                }
                catch
                { }
                finally
                {
                    dt.Dispose();
                }

                return theList;
            }
            public static SurveyPanel[] SurveySurveyPanelList(int surveyID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SurveyPanel[] theList = null;
                int counter = 0;
                try
                {

                    data.StoredProcedure = "SurveyPanel_Survey_Process";
                    data.AddParam("@Type", "surveypanel-list");
                    data.AddParam("@ProjectID", surveyID);
                    dt = data.GetData(true, "ReprocessQuotas.GetUserSurveyListByStatus");
                    data.Dispose();
                    theList = new SurveyPanel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new SurveyPanel();
                        theList[counter].SurveyPanelName = Functions.cmm_cstr(row["SurveyPanel"]);
                        theList[counter].SurveyPanelID = Functions.cmm_cint(Functions.cmm_cstr(row["SurveyPanelID"]));
                        counter++;
                    }
                }
                catch
                { }
                finally
                {
                    dt.Dispose();
                }

                return theList;
            }
            public static string ProcessRecords(int projectID = 0, string userSurveyIDS = "", string finalStatusCodes = "", string surveyPanelIDs = "", string surveyQuestionIDs = "")
            {
                bool byPassQuotas = Functions.cmm_cbool(Functions.FormData("ByPassQuotas"));
                string[] userSurveyList = null;

                if (projectID == 0)
                {
                    projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
                }

                if (projectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to supply a Project ID");
                }

                if (string.IsNullOrEmpty(userSurveyIDS))
                {
                    userSurveyIDS = Functions.FormData("UserSurveyID");
                }
                if (!string.IsNullOrEmpty(userSurveyIDS))
                {
                    userSurveyList = Functions.Split(userSurveyIDS);
                }

                if (string.IsNullOrEmpty(finalStatusCodes))
                {
                    finalStatusCodes = Functions.FormData("FinalStatus");
                }

                if (string.IsNullOrEmpty(surveyPanelIDs))
                {
                    surveyPanelIDs = Functions.FormData("SurveyPanelID");
                }

                if (string.IsNullOrEmpty(surveyQuestionIDs))
                {
                    surveyQuestionIDs = Functions.FormData("SurveyQuestionID");
                }


                //if we have final status codes
                if (!string.IsNullOrEmpty(finalStatusCodes))
                {
                    string[] finalStatusList = Functions.Split(finalStatusCodes);
                    string tempUserSurveyList = "";

                    for (int counter = 0; counter < finalStatusList.Length; counter++)
                    {
                        string finalStatus = finalStatusList[counter];

                        if (!string.IsNullOrEmpty(tempUserSurveyList))
                        {
                            tempUserSurveyList += ",";
                        }

                        tempUserSurveyList += CMM.Project.SurveyReprocessQuotas.GetUserSurveyListByStatus(projectID, finalStatus, surveyPanelIDs);
                    }
                    userSurveyList = Functions.Split(tempUserSurveyList);
                }

                CMM.Project project = new CMM.Project(projectID, "questions,filters,quotas");

                InitializeProcess(projectID);

                if (userSurveyList != null)
                {
                    for (int counter = 0; counter < userSurveyList.Length; counter++)
                    {
                        int userSurveyID = Functions.cmm_cint(userSurveyList[counter]);
                        if (userSurveyID > 0)
                        {
                            #region
                            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);
                            string currentFinalStatus = userSurvey.FinalStatus;

                            string result = CMM.UserSurvey.ReprocessQuotas(userSurveyID, surveyQuestionIDs, byPassQuotas, project, false);
                            userSurvey = new CMM.UserSurvey(userSurveyID);

                            string newFinalStatus = userSurvey.FinalStatus;

                            //if they were a complete, but not the quota is full, them make them CMQ
                            if (currentFinalStatus == "COM")
                            {
                                if (newFinalStatus == "NQF")
                                {
                                    newFinalStatus = "COM-QF";
                                    userSurvey.Update("FinalStatus", newFinalStatus);

                                }

                                if (newFinalStatus == "NNQ")
                                {
                                    newFinalStatus = "COM-NQ";
                                    userSurvey.Update("FinalStatus", newFinalStatus);

                                }
                            }


                            if (currentFinalStatus != newFinalStatus)
                            {
                                if (string.IsNullOrEmpty(newFinalStatus))
                                {
                                    newFinalStatus = "N/A";
                                }
                                userSurvey.Update("QuotasReprocessedFinalStatus", newFinalStatus);
                            }
                            #endregion
                        }//counter
                    }
                }//userSurveyList != null

                //update quota countws
                project.UpdateQuotaCount();

                return CMM.JSON.jsonWrite(true, "success");

            }

            public static string ProcessAllUserSurveyRecords(int projectID = 0, string surveyQuestionIDs = "", bool byPassQuotas = false)
            {
                if (!byPassQuotas)
                {
                    byPassQuotas = Functions.cmm_cbool(Functions.FormData("ByPassQuotas"));
                }

                if (projectID == 0)
                {
                    projectID = Functions.cmm_cint(Functions.FormData("ProjectID"));
                }

                if (projectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to supply a Project ID");
                }

                if (string.IsNullOrEmpty(surveyQuestionIDs))
                {
                    surveyQuestionIDs = Functions.FormData("SurveyQuestionID");
                }

                CMM.Project project = new CMM.Project(projectID, "all");
                project.LoadSurveyData();
                project.LoadUserSurveyRecords();

                for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                {
                    CMM.UserSurvey userSurvey = project.UserSurvey[counter];

                    if (!userSurvey.WalkThrough)
                    {
                        if (userSurvey.FinalStatus == "COM")
                        {
                            #region
                            string result = CMM.UserSurvey.ReprocessQuotas(userSurvey.UserSurveyID, surveyQuestionIDs, byPassQuotas, project, false);
                            #endregion
                        }
                    }


                }




                //update quota countws
                project.UpdateQuotaCount();

                return CMM.JSON.jsonWrite(true, "success");

            }

        }
        public class SurveyClearQuestionData
        {

            public SurveyClearQuestionData()
            {

            }

            public static string ProcessRecords(int projectID, int surveyQuestionID)
            {
                CMM.Project project = new Project(projectID);
                CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);

                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "UserSurvey_Data_Process";
                    data.AddParam("@Type", "remove-email-data-from-survey");
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    data.AddParam("@ProjectID", projectID);
                    data.Execute(true);

                }
                catch
                { }
                finally
                {
                    data.Dispose();
                }


                /*build the notes to update the project*/
                string notes = project.Notes;
                if (!string.IsNullOrEmpty(notes))
                {
                    notes += "<hr>";
                }
                notes += "Data cleared from " + surveyQuestion.StoreQuestion + " by " + Functions.CurrentUser() + "  on " + Functions.Today();

                //update project information
                project.Update("Notes", notes);
                project.Update("DateEmailClearedFromData", "getdate()");

                return CMM.JSON.jsonWrite(true, "success");

            }



        }
        public class SurveyQuotaQueue
        {

            public int UserSurveyID = 0;
            public string SurveyEmail = "";
            public string SurveyPanel = "";
            public string SurveyPanelUserID = "";
            public int NumHooks = 0;
            public string FinalStatus = "";
            public string DateStarted = null;
            public string LastQuestionDate = null;
            public string LastQuestion = "";
            public int PercentComplete = 0;
            public string SurveyLink = "";
            public string Race = "";
            public string Sex = "";
            public string Age = "";

            public SurveyQuotaQueue() { }

            public void LoadRecord(DataRow row, string function)
            {
                try
                {
                    this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", function));
                    this.SurveyEmail = DatabaseConnect.DataRowField(row, "SurveyEmail", function);
                    this.SurveyPanel = DatabaseConnect.DataRowField(row, "SurveyPanel", function);
                    this.SurveyPanelUserID = DatabaseConnect.DataRowField(row, "SurveyPanelUserID", function);
                    this.NumHooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumHooks", function));
                    this.FinalStatus = DatabaseConnect.DataRowField(row, "FinalStatus", function);
                    this.DateStarted = DatabaseConnect.DataRowField(row, "DateStarted", function);
                    this.LastQuestionDate = DatabaseConnect.DataRowField(row, "LastQuestionDate", function);
                    this.PercentComplete = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyPercentComplete", function));

                    CMM.UserSurvey userSurvey = new UserSurvey(this.UserSurveyID);
                    CMM.Project project = new Project(userSurvey.ProjectID);
                    CMM.SurveyPanel surveyPanel = new SurveyPanel(userSurvey.SurveyPanelID);

                    userSurvey.CreateSurveyLinks(project, surveyPanel, true);
                    this.SurveyLink = userSurvey.SurveyEntryLink;

                }
                catch (Exception ex)
                {
                    Log log = new Log("", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.AddNote("From Function", function);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static bool RecordExists(SurveyQuotaQueue[] quotaQueueList, int userSurveyID)
            {
                bool recordFound = false;

                for (int counter = 0; counter < quotaQueueList.Length; counter++)
                {
                    SurveyQuotaQueue quotaQueue = quotaQueueList[counter];
                    if (quotaQueue.UserSurveyID == userSurveyID)
                    {
                        recordFound = true;
                        break;
                    }
                }

                return recordFound;
            }
        }
        public class SongCategory
        {
            //dion_delete - this doesn't seem to be used anymore
            /*************************************************************************/
            private const int MasterTableID = 347;
            /*************************************************************************/

            /*************************************************************************/
            public int ProjectSongCategoryID = 0;
            public int ProjectID = 0;
            public int SongCategoryID = 0;
            public int NumSongs = 0;
            public double MovedInPercentage = 0;
            public double MovedOutPercentage = 0;
            public double SamePercentage = 0;
            public int SongsIn = 0;
            public int SongsOut = 0;
            public int SongsSame = 0;
            public int PreviousSongCount = 0;

            /*************************************************************************/

            /*************************************************************************/
            public SongCategory()
            {
            }
            public SongCategory(int projectSongCategoryID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "SalesOrder.SongCategory()";

                try
                {

                    data.StoredProcedure = "ProjectSongCategory_Process";
                    data.AddParam("@Type", "project-song-category-information");
                    data.AddParam("@ProjectSongCategoryID", projectSongCategoryID);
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
            private void LoadRecord(DataRow row, string function)
            {
                string localFunction = "SalesOrder.SongCategory.LoadRecord(" + function + ")";
                try
                {
                    this.ProjectSongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectSongCategoryID", function));
                    this.SongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryID", function));
                    this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                    this.NumSongs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumSongs", function));
                    this.MovedInPercentage = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MovedInPercentage", function));
                    this.MovedOutPercentage = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MovedOutPercentage", function));
                    this.SamePercentage = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "SamePercentage", function));
                    this.SongsIn = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsIn", function));
                    this.SongsOut = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsOut", function));
                    this.SongsSame = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongsSame", function));
                    this.PreviousSongCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PreviousSongCount", function));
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
            /*----------------------------------------------------------------------------*/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(Project.SongCategory.MasterTableID, fieldName, this.ProjectSongCategoryID, fieldValue);
            }
            public static void Update(int projectSongCategoryID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                Project.SongCategory songCategory = new Project.SongCategory(projectSongCategoryID);
                songCategory.Update(fieldName, fieldValue, trackChanges);
            }
            public static string UpdateFromForm(int projectSongCategoryID, int numSongs, int movedInPercentage, int movedOutPercentage)
            {
                CMM.Project.SongCategory songCategory = new SongCategory(projectSongCategoryID);

                songCategory.Update("NumSongs", numSongs);
                songCategory.Update("MovedInPercentage", movedInPercentage);
                songCategory.Update("MovedOutPercentage", movedOutPercentage);
                return CMM.JSON.jsonWrite(true, "success");

            }
            /*----------------------------------------------------------------------------*/

            /*----------------------------------------------------------------------------*/
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                if (this.ProjectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a Sales Order");
                }
                if (this.SongCategoryID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a Category");
                }
                try
                {

                    data.StoredProcedure = "ProjectSongCategory_Process";
                    data.AddParam("@Type", "project-song-category-add");
                    data.AddParam("@SongCategoryID", this.SongCategoryID);
                    data.AddParam("@ProjectID", this.ProjectID);
                    this.ProjectSongCategoryID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.ProjectSongCategoryID > 0)
                {

                    return CMM.JSON.jsonWrite(true, this.ProjectSongCategoryID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem Adding Song Category");
                }

            }
            public static string AddBulk(int projectID, string songCategoryList)
            {
                string[] songCategoryArray = Functions.Split(songCategoryList);
                for (int counter = 0; counter < songCategoryArray.Length; counter++)
                {
                    int songCategoryID = Functions.cmm_cint(songCategoryArray[counter]);
                    Project.SongCategory addSongCategory = new SongCategory();
                    addSongCategory.ProjectID = projectID;
                    addSongCategory.SongCategoryID = songCategoryID;
                    addSongCategory.Add();
                }

                return CMM.JSON.jsonWrite(true, "success");

            }
            /*----------------------------------------------------------------------------*/

            /*----------------------------------------------------------------------------*/
            public static string Remove(int projectSongCategoryID)
            {
                CMM.Project.SongCategory songCategory = new CMM.Project.SongCategory(projectSongCategoryID);
                return songCategory.Remove();
            }
            public string Remove()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ProjectSongCategory_Process";
                    data.AddParam("@Type", "project-song-category-remove");
                    data.AddParam("@projectSongCategoryID", this.ProjectSongCategoryID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, "success");
            }
            public static void RemoveAll(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "ProjectSongCategory_Process";
                    data.AddParam("@Type", "project-song-category-remove-all");
                    data.AddParam("@ProjectID", projectID);
                    data.Execute();
                }
                catch
                {
                    return;
                }
                finally
                {
                    data.Dispose();
                }

            }
            /*----------------------------------------------------------------------------*/

            /*************************************************************************/

            /*************************************************************************/
            public static Project.SongCategory[] List(int projectID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Project.SongCategory[] list = null;
                int counter = 0;
                string localFunction = "Project.SongCategory.List";

                try
                {

                    data.StoredProcedure = "ProjectSongCategory_Process";
                    data.AddParam("@Type", "project-song-category-list");
                    data.AddParam("@ProjectID", projectID);
                    dt = data.GetData(true, localFunction);
                    list = new Project.SongCategory[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Project.SongCategory();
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

            public static string Upload()
            {
                int iUploadedCnt = 0;
                int projectID = CMM.Functions.FormDataNumber("ProjectID");

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                int personnelID = Functions.IntranetUserID();
                string folderName = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderName);

                folderName += "TempUpload\\";
                Functions.DirectoryCreate(folderName);

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;
                string fullPath = "";

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(hpf.FileName);
                        fullPath = folderName + fileName;

                        /* remove if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            iUploadedCnt = iUploadedCnt + 1;
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (iUploadedCnt > 0)
                {
                    string finalResult = UploadProcess(projectID, fullPath);
                    CMM.Cookies.SetCookie("msg_song_category", finalResult);
                    return iUploadedCnt + " File Uploaded Successfully";
                }
                else
                {
                    return "Upload Failed";
                }
            }
            public static string UploadProcess(int projectID, string fileName)
            {

                Test.TestSongs[] testSongs = Test.TestSongs.GetTestSongs(projectID);
                CMM.SongCategory[] songCategoryList = CMM.SongCategory.List();

                GrapeCity.Documents.Excel.Workbook workBook = new GrapeCity.Documents.Excel.Workbook(); ;
                workBook.Open(fileName: fileName);

                //Use sheet name to get worksheet.
                IWorksheet worksheet = workBook.Worksheets[0];

                //get some values of the worksheet counts
                int numColumns = worksheet.Columns.Count;
                int numRows = worksheet.Rows.Count;

                int headerRow = -1;
                int mediabaseSongColumnIndex = 0;
                int newCategoryColumnIndex = 0;
                int oldCategoryColumnIndex = 0;

                //loop through all the column headers starting at the starting target column
                //until there is nothing in the header, then we are done reading the columns
                for (int rowCounter = 0; rowCounter < numRows; rowCounter++)
                {
                    //get collumn heade
                    for (int columnCounter = 0; columnCounter <= 200; columnCounter++)
                    {
                        string columnHeader = Functions.LowerCase(Functions.cmm_cstr(CMM.CMMExcel.GetCellDataFromSheet(worksheet, rowCounter, columnCounter)));
                        if ((columnHeader == "mediabase id") || (columnHeader == "title"))
                        {
                            headerRow = rowCounter;
                            break;
                        }
                    }

                    if (headerRow > 0)
                    {
                        break;
                    }


                }

                //loop through all the column headers starting at the starting target column
                //until there is nothing in the header, then we are done reading the columns
                for (int columnCounter = 0; columnCounter < numColumns; columnCounter++)
                {
                    //get collumn header
                    string columnHeader = Functions.LowerCase(Functions.cmm_cstr(CMM.CMMExcel.GetCellDataFromSheet(worksheet, headerRow, columnCounter)));

                    if (columnHeader == "mediabase id")
                    {
                        mediabaseSongColumnIndex = columnCounter;
                    }

                    if (columnHeader == "new cat")
                    {
                        newCategoryColumnIndex = columnCounter;
                    }

                    if (columnHeader == "old cat")
                    {
                        oldCategoryColumnIndex = columnCounter;
                    }


                    if ((newCategoryColumnIndex > 0) && (mediabaseSongColumnIndex > 0) && (oldCategoryColumnIndex > 0))
                    {
                        break;
                    }
                }

                if (headerRow == -1)
                {
                    return "No Header Row";
                }

                if (mediabaseSongColumnIndex == 0)
                {
                    return "No Mediabase ID Column";
                }
                if (newCategoryColumnIndex == 0)
                {
                    return "No New Cat Column";
                }
                if (oldCategoryColumnIndex == 0)
                {
                    return "No Old Cat Column";
                }
                //reset the values
                CMM.Project.SongCategory.TempUpload.RemoveRecords(projectID);

                //now go through the rows
                for (int rowCounter = headerRow + 1; rowCounter < numRows; rowCounter++)
                {
                    int mediabaseSongID = CMM.Functions.cmm_cint(CMM.CMMExcel.GetCellDataFromSheet(worksheet, rowCounter, mediabaseSongColumnIndex));
                    string newCategoryValue = CMM.Functions.cmm_cstr(CMM.CMMExcel.GetCellDataFromSheet(worksheet, rowCounter, newCategoryColumnIndex));
                    string oldCategoryValue = CMM.Functions.cmm_cstr(CMM.CMMExcel.GetCellDataFromSheet(worksheet, rowCounter, oldCategoryColumnIndex));
                    string title = CMM.Functions.cmm_cstr(CMM.CMMExcel.GetCellDataFromSheet(worksheet, rowCounter, 1));

                    if (string.IsNullOrEmpty(title))
                    {
                        break;
                    }


                    if (string.IsNullOrEmpty(newCategoryValue))
                    {
                        newCategoryValue = "Z";
                    }

                    if (string.IsNullOrEmpty(oldCategoryValue))
                    {
                        oldCategoryValue = "Z";
                    }
                    CMM.Project.SongCategory.TempUpload addRecord = new TempUpload();
                    addRecord.ProjectID = projectID;
                    addRecord.MediabaseSongID = mediabaseSongID;
                    addRecord.SongCategoryName = newCategoryValue;
                    addRecord.OldSongCategoryName = oldCategoryValue;
                    addRecord.Add();

                }

                //when they are all clear out the test song categoies
                //and update the tmep upload with the Song Category ID for the  ones we have
                CMM.Project.SongCategory.TempUpload.TagExistingCategories(projectID);


                return "success";
            }
            /*************************************************************************/

            public class TempUpload
            {
                /*************************************************************************/
                private const int MasterTableID = 354;
                /*************************************************************************/

                /*************************************************************************/
                public int ProjectSongCategoryTempUploadID = 0;
                public int ProjectID = 0;
                public int SongCategoryID = 0;
                public int MediabaseSongID = 0;
                public string SongCategoryName = "";
                public string OldSongCategoryName = "";
                public int OldSongCategoryID = 0;

                //non-db field
                public int NumRecords = 0;
                /*************************************************************************/

                /*************************************************************************/
                public TempUpload()
                {
                }
                public TempUpload(int projectSongCategoryID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    string localFunction = "SalesOrder.SongCategory()";

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-information");
                        data.AddParam("@ProjectSongCategoryID", projectSongCategoryID);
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
                private void LoadRecord(DataRow row, string function)
                {
                    string localFunction = "SalesOrder.SongCategory.LoadRecord(" + function + ")";
                    try
                    {
                        this.ProjectSongCategoryTempUploadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectSongCategoryTempUploadID", function));
                        this.SongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SongCategoryID", function));
                        this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                        this.MediabaseSongID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseSongID", function));
                        this.SongCategoryName = DatabaseConnect.DataRowField(row, "SongCategoryName", function);
                        this.OldSongCategoryName = DatabaseConnect.DataRowField(row, "OldSongCategoryName", function);
                        this.OldSongCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OldSongCategoryID", function));
                    }
                    catch (Exception ex)
                    {
                        Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();

                    }
                }
                private void LoadRecordByGroupCount(DataRow row, string function)
                {
                    string localFunction = "SalesOrder.SongCategory.TempUpload.LoadRecordByGroupCount(" + function + ")";
                    try
                    {
                        this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", function));
                        this.SongCategoryName = DatabaseConnect.DataRowField(row, "SongCategoryName", function);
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
                /*----------------------------------------------------------------------------*/
                public void Update(string fieldName, object fieldValue, bool trackChanges = false)
                {
                    CMM.Data.UpdateField(Project.SongCategory.TempUpload.MasterTableID, fieldName, this.ProjectSongCategoryTempUploadID, fieldValue);
                }
                public static void Update(int projectSongCategoryTempUploadID, string fieldName, object fieldValue, bool trackChanges = false)
                {
                    Project.SongCategory.TempUpload songCategoryTemp = new Project.SongCategory.TempUpload(projectSongCategoryTempUploadID);
                    songCategoryTemp.Update(fieldName, fieldValue, trackChanges);
                }
                /*----------------------------------------------------------------------------*/

                /*----------------------------------------------------------------------------*/
                public string Add()
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-add");
                        data.AddParam("@ProjectID", this.ProjectID);
                        data.AddParam("@MediabaseSongID", this.MediabaseSongID);
                        data.AddParam("@SongCategoryName", this.SongCategoryName);
                        data.AddParam("@OldSongCategoryName", this.OldSongCategoryName);
                        this.ProjectSongCategoryTempUploadID = data.NewID(true);
                    }
                    catch (Exception ex)
                    {
                        return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                    }
                    finally
                    {
                        data.Dispose();
                    }

                    return CMM.JSON.jsonWrite(true, this.ProjectSongCategoryTempUploadID.ToString());
                }
                public static Project.SongCategory.TempUpload[] List(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project.SongCategory.TempUpload[] list = null;
                    int counter = 0;
                    string localFunction = "Project.SongCategory.TempUpload.List";

                    try
                    {
                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-list");
                        data.AddParam("@ProjectID", projectID);
                        dt = data.GetData(true, localFunction);
                        list = new Project.SongCategory.TempUpload[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new Project.SongCategory.TempUpload();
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

                /*----------------------------------------------------------------------------*/
                /*************************************************************************/

                /*************************************************************************/
                public static void RemoveRecords(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-remove");
                        data.AddParam("@ProjectID", projectID);
                        data.Execute();
                    }
                    catch
                    {
                        return;
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
                public static void TagExistingCategories(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-tag-category");
                        data.AddParam("@ProjectID", projectID);
                        data.Execute();
                    }
                    catch
                    {
                        return;
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
                public static void UpdateTestSongs(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-update-test-songs");
                        data.AddParam("@ProjectID", projectID);
                        data.Execute();
                    }
                    catch
                    {
                        return;
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
                public static void UpdateNewCategory(int projectID, string songCategoryName, int songCategoryID)
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-update-new-category");
                        data.AddParam("@ProjectID", projectID);
                        data.AddParam("@SongCategoryName", songCategoryName);
                        data.AddParam("@SongCategoryID", songCategoryID);
                        data.Execute();
                    }
                    catch
                    {
                        return;
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
                public static void UpdateOldCategory(int projectID, string songCategoryName, int songCategoryID)
                {
                    DatabaseConnect data = new DatabaseConnect();

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-update-old-category");
                        data.AddParam("@ProjectID", projectID);
                        data.AddParam("@SongCategoryName", songCategoryName);
                        data.AddParam("@SongCategoryID", songCategoryID);
                        data.Execute();
                    }
                    catch
                    {
                        return;
                    }
                    finally
                    {
                        data.Dispose();
                    }
                }
                public static Project.SongCategory.TempUpload[] ListNewCategory(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project.SongCategory.TempUpload[] list = null;
                    int counter = 0;
                    string localFunction = "Project.SongCategory.ListNewCategory";

                    try
                    {
                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-new-category-list");
                        data.AddParam("@ProjectID", projectID);
                        dt = data.GetData(true, localFunction);
                        list = new Project.SongCategory.TempUpload[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new Project.SongCategory.TempUpload();
                            list[counter].LoadRecordByGroupCount(row, localFunction);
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
                public static Project.SongCategory.TempUpload[] ListOldCategory(int projectID)
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project.SongCategory.TempUpload[] list = null;
                    int counter = 0;
                    string localFunction = "Project.SongCategory.ListOldCategory";

                    try
                    {

                        data.StoredProcedure = "ProjectSongCategory_Process";
                        data.AddParam("@Type", "project-song-category-temp-old-category-list");
                        data.AddParam("@ProjectID", projectID);
                        dt = data.GetData(true, localFunction);
                        list = new Project.SongCategory.TempUpload[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            list[counter] = new Project.SongCategory.TempUpload();
                            list[counter].LoadRecordByGroupCount(row, localFunction);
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
                public static string Process()
                {
                    int projectID = Functions.FormDataNumber("ProjectID");
                    string[] newSongCategoryArray = Functions.Split(Functions.FormData("NewSongCategoryName"));
                    string[] oldSongCategoryArray = Functions.Split(Functions.FormData("OldSongCategoryName"));

                    //do the new cateogry
                    for (int counter = 0; counter < newSongCategoryArray.Length; counter++)
                    {
                        string newSongCategoryName = newSongCategoryArray[counter];
                        int newSongCategoryID = Functions.FormDataNumber("NewSongCategoryID_" + newSongCategoryName);
                        UpdateNewCategory(projectID, newSongCategoryName, newSongCategoryID);
                    }

                    //do the new old category
                    for (int counter = 0; counter < oldSongCategoryArray.Length; counter++)
                    {
                        string oldSongCategoryName = oldSongCategoryArray[counter];
                        int oldsongCategoryID = Functions.FormDataNumber("OldSongCategoryID_" + oldSongCategoryName);
                        UpdateOldCategory(projectID, oldSongCategoryName, oldsongCategoryID);
                    }

                    //now update the Test Songs
                    Project.SongCategory.RemoveAll(projectID);
                    Test.TestSongs.SongCategoryReset(projectID);

                    UpdateTestSongs(projectID);
                    ComputePercentages(projectID);
                    RemoveRecords(projectID);

                    Project project = new Project(projectID);
                    CMM.SalesOrder.Update(project.SalesOrderID, "OMTSortUploadDate", "getdate()");
                    return "";
                }
                public static void ComputePercentages(int projectID)
                {
                    Project.SongCategory[] projectSongCategoryList = Project.SongCategory.List(projectID);
                    Project.SongCategory.TempUpload[] tempUploadList = Project.SongCategory.TempUpload.List(projectID);

                    //loop through all the project categories and see what kind of changes were made
                    for (int categoryCounter = 0; categoryCounter < projectSongCategoryList.Length; categoryCounter++)
                    {
                        Project.SongCategory songCategory = projectSongCategoryList[categoryCounter];
                        songCategory.NumSongs = 0;

                        for (int tempCounter = 0; tempCounter < tempUploadList.Length; tempCounter++)
                        {
                            Project.SongCategory.TempUpload tempRecord = tempUploadList[tempCounter];

                            //let's
                            bool sameCategory = false;
                            if (songCategory.SongCategoryID == tempRecord.SongCategoryID)
                            {
                                songCategory.NumSongs++;

                                //see if old and new are the same
                                if (tempRecord.OldSongCategoryID == tempRecord.SongCategoryID)
                                {
                                    sameCategory = true;
                                    songCategory.SongsSame++;
                                }
                            }

                            //if it's not the same categories
                            if (!sameCategory)
                            {
                                //let's find the old category - that's an OUT
                                if (songCategory.SongCategoryID == tempRecord.OldSongCategoryID)
                                {
                                    songCategory.SongsOut++;
                                }

                                if (songCategory.SongCategoryID == tempRecord.SongCategoryID)
                                {
                                    songCategory.SongsIn++;
                                }
                            }

                            if (songCategory.SongCategoryID == tempRecord.OldSongCategoryID)
                            {
                                songCategory.PreviousSongCount++;
                            }
                        }


                        //now update the category numbers
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "SongsIn", songCategory.SongsIn);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "SongsOut", songCategory.SongsOut);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "SongsSame", songCategory.SongsSame);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "PreviousSongCount", songCategory.PreviousSongCount);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "NumSongs", songCategory.NumSongs);

                        //compute the percentages
                        double percentOut = Functions.cmm_divide(Functions.cmm_csng(songCategory.SongsOut), Functions.cmm_csng(songCategory.PreviousSongCount));
                        double percentIn = Functions.cmm_divide(Functions.cmm_csng(songCategory.SongsIn), Functions.cmm_csng(songCategory.NumSongs));
                        double percentSame = Functions.cmm_divide(Functions.cmm_csng(songCategory.SongsSame), Functions.cmm_csng(songCategory.PreviousSongCount));

                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "MovedOutPercentage", percentOut);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "MovedInPercentage", percentIn);
                        Project.SongCategory.Update(songCategory.ProjectSongCategoryID, "SamePercentage", percentSame);

                    }



                }
                /*************************************************************************/
            }
        }
        public class SurveyClean
        {



            public SurveyClean() { }



            public static int[] GetProjectIDList()
            {
                string localFunction = "CMM.ProjectSurveyClean.GetProjectIDList";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int[] projectIDList = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "SurveyClean_Process";
                    data.AddParam("@Type", "survey-clean-list-of-projects");
                    dt = data.GetData(true, "Personnel.GetEmailRequestList");
                    projectIDList = new int[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        projectIDList[counter] = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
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

                return projectIDList;
            }

            public static void RunProcess()
            {
                int[] projectIDList = GetProjectIDList();

                for (int counter = 0; counter < projectIDList.Length; counter++)
                {

                    int projectID = projectIDList[counter];
                    CleanFilterOptions(projectID);
                }
            }

            public static void CleanFilterOptions(int projectID)
            {
                CMM.Project project = new Project(projectID, "all");

                if (project.ProjectID > 0)
                {


                    //let's do the survey questions
                    #region
                    project.Filters = Array.FindAll(project.Filters, x => x.SurveyQuestionID > 0);
                    if (project.SurveyQuestions.Length > 0)
                    {
                        for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
                        {
                            CMM.Filters filter = project.Filters[filterCounter];
                            filter.ValidRecord = false;

                            int filterSurveyQuestionID = filter.SurveyQuestionID;
                            if (filterSurveyQuestionID > 0)
                            {
                                for (int surveyQuestionCounter = 0; surveyQuestionCounter < project.SurveyQuestions.Length; surveyQuestionCounter++)
                                {
                                    CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[surveyQuestionCounter];

                                    if (surveyQuestion.SurveyQuestionID == filterSurveyQuestionID)
                                    {
                                        filter.ValidRecord = true;
                                        break;
                                    }
                                }
                            }

                        }
                    }
                    //filter out
                    project.Filters = Array.FindAll(project.Filters, x => x.ValidRecord == false);

                    for (int counter = 0; counter < project.Filters.Length; counter++)
                    {

                        CMM.Filters filter = project.Filters[counter];

                        filter.Remove();
                    }
                    #endregion


                    //let's do the survey response
                    #region
                    //reload
                    project.LoadFilters();
                    project.Filters = Array.FindAll(project.Filters, x => x.SurveyQuestionResponseID > 0);

                    if (project.ResponseList.Length > 0)
                    {
                        for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
                        {
                            CMM.Filters responseFilter = project.Filters[filterCounter];
                            responseFilter.ValidRecord = false;

                            int filterSurveyQuestionResponseID = responseFilter.SurveyQuestionResponseID;
                            if (filterSurveyQuestionResponseID > 0)
                            {
                                for (int responseListCounter = 0; responseListCounter < project.ResponseList.Length; responseListCounter++)
                                {
                                    CMM.ResponseList responseList = project.ResponseList[responseListCounter];

                                    if (responseList.SurveyQuestionResponseID == filterSurveyQuestionResponseID)
                                    {
                                        responseFilter.ValidRecord = true;
                                        break;
                                    }
                                }
                            }

                        }
                    }
                    //filter out
                    project.Filters = Array.FindAll(project.Filters, x => x.ValidRecord == false);

                    for (int counter = 0; counter < project.Filters.Length; counter++)
                    {
                        CMM.Filters responseFilter = project.Filters[counter];

                        responseFilter.Remove();
                    }
                    #endregion

                    //let's do the quotas
                    #region
                    //reload
                    project.LoadFilters();
                    project.Filters = Array.FindAll(project.Filters, x => x.SurveyQuotaID > 0);

                    if (project.Quotas.Length > 0)
                    {
                        for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
                        {
                            CMM.Filters quotaFilter = project.Filters[filterCounter];
                            quotaFilter.ValidRecord = false;

                            int filterSurveyQuotaID = quotaFilter.SurveyQuotaID;
                            if (filterSurveyQuotaID > 0)
                            {
                                for (int quotaGroupCounter = 0; quotaGroupCounter < project.Quotas.Length; quotaGroupCounter++)
                                {
                                    CMM.QuotaGroup quotaGroup = project.Quotas[quotaGroupCounter];

                                    for (int quotaCounter = 0; quotaCounter < quotaGroup.Quotas.Length; quotaCounter++)
                                    {
                                        CMM.Quota quota = quotaGroup.Quotas[quotaCounter];

                                        if (quota.QuotaID == filterSurveyQuotaID)
                                        {
                                            quotaFilter.ValidRecord = true;
                                            break;
                                        }
                                    }
                                }
                            }

                        }
                    }
                    //filter out
                    project.Filters = Array.FindAll(project.Filters, x => x.ValidRecord == false);

                    for (int counter = 0; counter < project.Filters.Length; counter++)
                    {
                        CMM.Filters quotaFilter = project.Filters[counter];

                        quotaFilter.Remove();
                    }
                    #endregion




                }
            }
        }

        public class SurveyPrint
        {
            public static void Print(int projectID, int language = 1, bool fillParameters = false, bool autoGeneratePDFText = false)
            {
                /************************************************************************/
                /* VARIABLES
                /************************************************************************/
                #region
                int personnelID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(personnelID);
                string projectFullName = "";
                CMM.Project project = null;
                string fileName = "";
                string folderName = "";
                string fullPath = "";
                string attachedFileList = "";
                #endregion

                /************************************************************************/
                /* Get all the project information
                /************************************************************************/
                project = new Project(projectID, "all");
                projectFullName = project.ProjectNameFull;

                /************************************************************************/
                /* setup and clean the file name
                /************************************************************************/
                fileName = projectFullName + ".docx";
                fileName = Functions.CleanFileName(fileName);

                /************************************************************************/
                /* Build the folder structure and the fullpath
                /************************************************************************/
                #region
                folderName = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderName);

                folderName += "SurveyPrint\\";
                Functions.DirectoryCreate(folderName);

                fullPath = folderName + fileName;
                #endregion

                /************************************************************************/
                /* Create Reference to Word Document
                /************************************************************************/
                CMMWord cmmWord = new CMMWord(fullPath);

                /************************************************************************/
                /* Add the title as the project name
                /************************************************************************/
                cmmWord.AddTitle(projectFullName);

                /************************************************************************/
                /* Loop through all the questions and build the document
                /************************************************************************/
                CMM.SurveyQuestion.Print.BuildCompleteSurvey(cmmWord, project, language, fillParameters, autoGeneratePDFText);

                /************************************************************************/
                /* Save it and convert it to PDF
                /************************************************************************/
                cmmWord.Save(true);

                /************************************************************************/
                /* Send out Email
                /************************************************************************/
                #region
                Email email = new CMM.Email(Email.INTRANET, 356);
                email.To = personnel.Email;
                email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", projectFullName);
                email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", projectFullName);
                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.CriticalMassMediaAppID = 0;

                //attach the files
                attachedFileList = cmmWord.SaveFileName + ";" + cmmWord.PDFSaveFileName;
                email.AttachmentLocation = attachedFileList;

                //send the email
                email.Send();

                #endregion

            }
        }




    } //class Project
}	//namespcae CMM