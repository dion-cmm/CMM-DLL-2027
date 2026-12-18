using DocumentFormat.OpenXml.Office2013.Excel;
using GrapeCity.Documents.Pdf.Graphics.Images;
using System;
using System.Data;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using static CMM.ResearchAnalystReport;
using static CMM.TallyBookData.XML;

namespace CMM
{
    [DataContract]
    public class SurveyQuestion
    {
        #region
        //****************************************************************************************************************
        public const int MasterTableID = 44;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int ProjectID = 0;
        public int SurveyQuestionID = 0;
        public string OriginalEnglishText = "";
        public string EnglishText = "";
        public string SpanishText = "";
        public string Description = "";
        public string StoreQuestion = "";
        public int SurveyQuestionTypeID = 0;
        public int BlockSurveyQuestionID = 0;
        public bool Param_RotateList = false;
        public int Param_GroupHooks = 0;
        public string Param_Filename = "";
        public int Param_NumColumns = 0;
        public int Param_NumRows = 0;
        public int Param_PlayLength = 0;
        public bool Param_Required = false;
        public int Param_MaxResponses = 0;
        public int Param_MinResponses = 0;
        public int UpdateSurveyQuestionID = 0;
        public string UpdateValue = "";
        public int SkipToSurveyQuestionID = 0;
        public int CoinFlipSurveyQuestionID = 0;
        public bool DataChecked = false;
        public int Param_ExcludeResponses_SurveyQuestionID = 0;
        public int Param_ExcludeResponses_SurveyQuestionID2 = 0;
        public int Param_IncludeOnlyResponses_SurveyQuestionID = 0;
        public string WalkThroughNotes = "";
        public int Param_HeaderSurveyQuestionID = 0;
        public int Param_ResponseListSurveyQuestionID = 0;
        public bool AllowQuickAnswer = false;
        public bool AllowInQuickView = true; //10.3.25 - 10220
        public int Param_VerbatimOptions = 0;
        public bool VerbatimSpellCheck = false; //8.19.22 - 8514
        public bool Param_RedirectFinalStatus = false;
        public int QuestionOrder = 0;
        public bool Param_AppendRecords = false;
        public bool RDG_IgnoreQuestion = false;
        //These variables will be assigned when figuring out what
        //questions to show on the screen
        public bool ShowQuestion = false;
        public int HookID = 0;
        public int MatrixBlockID = 0;
        public string RotateOrder = "";  //used for rotate, group blocks
        public int NumResponseItems = 0;
        public string EntryLinkParameter = ""; //5.19.25 ID:9966

        public ResponseList[] ResponseList = null;
        public string MediaFile = ""; ///this is not a DB file, but a reference
        public bool MediaFullScreen = false;
        public int MediaWidthSize = 0;



        public string SPSSQuestionText = "";
        public int UserLanguage = 0;
        public string WriteText = "";
        public string WriteTextSingle = "";
        public string WriteTextChildQuestions = "";

        public string MatrixHeaderText = "";
        public string MatrixHeaderTextSingle = "";
        public int AudioRandom = 0;
        public string ProfileQuestion = "";
        public bool HasExcludeIncludeOptions = false;
        public bool Param_ResetData = false;
        public bool HasWeights = false;
        public bool HasFilters = false;
        public int offSet = 0;
        public int Param_EmailTemplateID = 0;
        public bool Param_FilterOption { get; set; }
        public int Param_MinValue = 0;
        public int Param_MaxValue = 0;
        public int UseSurveyQuestionID = 0;
        public string DataProcessingField = "";
        public bool Param_OpenSeperateWindow = false;
        public bool EmbedSurveyLoaded = false;
        public int EmbedSurveyID = 0;
        public string ResponseListDropDownOptionText = "";
        public string OptionClick = "";
        public string OptionClickMatrix = "";
        public string MatrixSingleQuestionEnglishText = "";
        public string MatrixSingleQuestionSpanishText = "";
        public bool RankerStackable = false;

        //used for validating the question
        public int ValidationErrors = 0;
        public string ValidationNotes = "";
        public bool TemplateWizardStepProcessed = false;
        public int TemplateParentSurveyID = 0;
        public int TempCopySurveyQuestionID = 0;
        public string PDFText = "";
        public int HorizontalVertical = 1;      //1-horiz; 2-vertical
        public int SurveySessionID = 0;   ///used for FGP
        public string QuestionLabelUsers = "";
        public string SessionStartDateTime = "";
        public string SessionEndDateTime = "";
        public string SessionTimeZone = "";
        //dion_delete public bool PDFBoxAroundText = false;
        public bool PDFHideLabel = false;
        public bool PDFHideOnDocument = false;
        //dion_delete public bool PDFPageBreakBefore = false;
        //dion_delete public bool PDFPageBreakAfter = false;
        public bool TrackAskOrder = false;

        public bool FocusGroupAllRooms = false;
        public bool AscribeExport = false;
        public int SessionNumber = 0;
        public bool SeperateResponseListByMarket = false;
        public bool RTFFormat = false;
        public int DataTableTypeID = 0;
        public int EmailTemplateVerbiageID = 0;
        public bool SendEmail = false;
        public int FocusGroupTableOrder = 0;
        public string FocusGroupDiscussionHeader = "";
        public bool FocusGroupRequiredPost = false;
        public bool FocusGroupDirectPost = false;
    
        public bool FocusGroupCompletedSession = false;
        public int FocusGroupOpenSessionSurveyQuestionID = 0;//djr 4.9.18
        public bool FocusGroupSessionByRecruitDate = false; //djr 4.10.18
        public string MediaCodeThirdParty = "";
        public string MediaCodeVariableQuestions = "";
        public bool ForceColumnNumber = false;
        public bool QuotaCheckByPassIHeart = false;
        public int ResponseListSearchType = 0;
        public bool AllowMediaUpload = false;//7.27.20; fid 6983

        public bool IncludeInDupeCheck = false; //10.17.24
        //non-db field
        public bool HideNextButton = false;

        //
        //Tuen Out
        public bool IncludeTuneOutOption = false; //djr 5.23.19 fid: 
        public string TuneOutButtonEnglishText = "";
        public string TuneOutButtonSpanishText = "";
        public int TuneOutMaxEntries = 0;

        //Dial specific fields
        public int DialMinimumValue = 0;
        public int DialMaximumValue = 0;
        public int DialStartValue = 0;
        public int DialSmallStepInterval = 0;
        public int DialLargeStepInterval = 0;
        public string DialLeftText = "";
        public string DialMiddleText = "";
        public string DialRightText = "";
        public bool DialDynamic = true;
        public int DialDisplayMax = 0;
        public int DialDisplayMin = 0;
        public bool DialDisplayVAxisTicks = false;

        public string DialLeftColor = "";
        public string DialMiddleColor = "";
        public string DialRightColor = "";
        public string DialAlertMessage = "";
        public int DialAlertTime = 0;
        public int DialFormatID = 0;


        public bool SearchMarketRoster = false;


        public string SurveyBuilderHeaderText = "";
        public string MediaStopIntervals = "";

        //chart options = 6.5.16
        public string ChartTitleText = "";
        public int ChartTitleOption = 0;
        public string ChartLengendOption = "";
        public int ChartTypeID = 0;
        public string ChartFinalizedBy = "";
        public string ChartFinalizedDate = "";
        public int ChartOrderBy = 0;
        public bool ChartHideZeroOption = false;
        public int ChartAnnotationOption = 0;
        public int ChartDisplayNumberOption = 0;
        public int ChartCombineDataOption = 0;
        public int ChartCombineDataOptionValue = 0;

        public int SurveyQuestionGroupID = 0;
        public int SurveyQuestionGroupOptionID = 0;

        //for survey taking
        public string UserSurveyAnswer = "";
        public string UserSurveyVerbatimAnswer = "";



        public bool DownloadHasOtherOption = false;
        public bool DownloadHasWeights = false;
        public bool DownloadHasFilters = false;
        public int DownloadNumColumns = 0;

        public bool RefreshOnProcessQuestion = false;

        //for template
        //dion_delete...probably delete all of these
        public bool TemplateFollowUpQuestions = false;
        public int TemplateResponseListTypeID = 0;
        public int TemplateQuestionTypeID = 0;
        public string TemplateClusterName = "";
        public int TemplateClusterNumberType = 0;
        public string TemplateFollowUpQuestionOptions = "";
        public int TemplateSurveyID = 0;
        public bool TemplateHasTermOptions = false;
        public bool TemplateCreateGroups = false;
        public int TemplateWizardStepTypeID = 0;
        public bool TemplateCreateRotates = false;

        public int BreakoutID = 0; //10.17.22 fkd 8571

        //these are used for WalkThrough Data Purposes
        public string UserSurveyAnswerData = "";


        public bool ExportDataQuestion = true;

        //used for dropdowns
        public bool ShowInDropDown = false;

        //for tracking group questions
        public int RankerSurveyQuestionID = 0;

        //no DB put used for FG Counts
        public int NumPosts = 0;
        public bool ValidToEnter = false;
        public bool FocusGroupHasData = false;


        //this isn't DB
        public SurveyQuestionType SurveyQuestionType = null;
        public bool ValidRecord = false;
        public int SessionActiveStatus = 0;

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;


        /**************************************************************************/
        //_dion_delet - Remove these
        /**************************************************************************/
        //dion_delete public int Param_PodID = 0;
        //public bool SessionActive = false; //for Focus Group
        //dion_delete public int ParentSurveyQuestionID = 0;
        //dion_delete  public int SamePageSurveyQuestionID = 0;
        //dion_delete public string None_ErrorText = "";
        //dion_delete        public int Param_MediaPlayerType = 0;

        #endregion

        //****************************************************************************************************************
        #region
        public SurveyQuestion()
        {
        }
        public SurveyQuestion(int surveyQuestionID)
        {
            if (surveyQuestionID > 0)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "SurveyQuestion_Process";
                    data.AddParam("@Type", "surveyquestion-information");
                    data.AddParam("@SurveyQuestionID", surveyQuestionID);
                    dt = data.GetData(true, "Function SurveyQuestion.LoadData");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("SurveyQuestion.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("SQID", surveyQuestionID);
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
        #endregion
        //****************************************************************************************************************

        //****************************************************************************************************************
        #region
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.OriginalEnglishText = Functions.cmm_text(DatabaseConnect.DataRowField(row, "EnglishText"));
                this.EnglishText = Functions.cmm_text(DatabaseConnect.DataRowField(row, "EnglishText"));
                this.SpanishText = Functions.cmm_text(DatabaseConnect.DataRowField(row, "SpanishText"));
                this.MatrixSingleQuestionEnglishText = Functions.cmm_text(DatabaseConnect.DataRowField(row, "MatrixSingleQuestionEnglishText"));
                this.MatrixSingleQuestionSpanishText = Functions.cmm_text(DatabaseConnect.DataRowField(row, "MatrixSingleQuestionSpanishText"));
                this.StoreQuestion = DatabaseConnect.DataRowField(row, "StoreQuestion");
                this.StoreQuestion = Functions.UpperCase(this.StoreQuestion); //make sure they are always capitialized
                this.QuestionOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuestionOrder"));
                this.BlockSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BlockSurveyQuestionID"));
                this.Param_RotateList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_RotateList"));
                this.Param_Filename = DatabaseConnect.DataRowField(row, "Param_Filename");

                this.MediaFullScreen = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaFullScreen"));
                this.MediaWidthSize = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaWidthSize"));


                this.Param_NumColumns = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_NumColumns"));
                this.Param_NumRows = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_NumRows"));
                this.Param_PlayLength = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_PlayLength"));
                this.Param_Required = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_Required"));
                this.Param_MaxResponses = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_MaxResponses"));
                this.Param_MinResponses = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_MinResponses"));
                this.UpdateSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UpdateSurveyQuestionID"));
                this.UpdateValue = DatabaseConnect.DataRowField(row, "UpdateValue");
                this.SkipToSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SkipToSurveyQuestionID"));
                this.CoinFlipSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CoinFlipSurveyQuestionID"));
                this.Param_ExcludeResponses_SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_ExcludeResponses_SurveyQuestionID"));
                this.Param_ExcludeResponses_SurveyQuestionID2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_ExcludeResponses_SurveyQuestionID2"));
                this.Param_IncludeOnlyResponses_SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_IncludeOnlyResponses_SurveyQuestionID"));
                this.WalkThroughNotes = DatabaseConnect.DataRowField(row, "WalkThroughNotes");
                this.EntryLinkParameter = DatabaseConnect.DataRowField(row, "EntryLinkParameter");
                
                this.Param_HeaderSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_HeaderSurveyQuestionID"));
                this.Param_ResponseListSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_ResponseListSurveyQuestionID"));
                this.AllowQuickAnswer = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowQuickAnswer"));
                this.AllowInQuickView = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowInQuickView"));

                
                this.Param_VerbatimOptions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_VerbatimOptions"));

                this.VerbatimSpellCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "VerbatimSpellCheck"));

                this.RankerStackable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RankerStackable"));

                this.Param_RedirectFinalStatus = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_RedirectFinalStatus"));
                this.Param_AppendRecords = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_AppendRecords"));
                this.Param_GroupHooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_GroupHooks"));
                this.SPSSQuestionText = DatabaseConnect.DataRowField(row, "SPSSQuestionText");
                this.Param_FilterOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_FilterOption"));
                this.Param_MinValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_MinValue"));
                this.Param_MaxValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Param_MaxValue"));
                this.UseSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UseSurveyQuestionID"));
                this.ProfileQuestion = DatabaseConnect.DataRowField(row, "ProfileQuestion");
                this.DataProcessingField = DatabaseConnect.DataRowField(row, "DataProcessingField"); //used for ARTIST
                this.AscribeExport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AscribeExport"));
                this.Param_OpenSeperateWindow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_OpenSeperateWindow"));
                this.HasExcludeIncludeOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasExcludeIncludeOptions"));
                this.SessionNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SessionNumber", "SurveyQuestion.LoadRecord"));
                this.Description = DatabaseConnect.DataRowField(row, "Description", "SurveyQuestion.LoadRecord");
                this.FocusGroupTableOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FocusGroupTableOrder", "SurveyQuestion.LoadRecord"));
                this.FocusGroupRequiredPost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupRequiredPost", "SurveyQuestion.LoadRecord"));

                this.FocusGroupDirectPost = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupDirectPost", "SurveyQuestion.LoadRecord"));

                //dion_Delete this.ParentSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ParentSurveyQuestionID", "SurveyQuestion.LoadRecord"));
                this.FocusGroupCompletedSession = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupCompletedSession", "SurveyQuestion.LoadRecord"));
                this.FocusGroupOpenSessionSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FocusGroupOpenSessionSurveyQuestionID", "SurveyQuestion.LoadRecord"));
                this.FocusGroupSessionByRecruitDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupSessionByRecruitDate", "SurveyQuestion.LoadRecord"));
                this.SeperateResponseListByMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SeperateResponseListByMarket", "SurveyQuestion.LoadRecord"));

                this.MediaCodeThirdParty = DatabaseConnect.DataRowField(row, "MediaCodeThirdParty");
                this.MediaCodeVariableQuestions = DatabaseConnect.DataRowField(row, "MediaCodeVariableQuestions");
                this.ForceColumnNumber = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ForceColumnNumber", "SurveyQuestion.LoadRecord"));
                this.QuotaCheckByPassIHeart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QuotaCheckByPassIHeart", "SurveyQuestion.LoadRecord"));

                //template variabvles
                this.TemplateFollowUpQuestions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateFollowUpQuestions"));
                this.TemplateResponseListTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateResponseListTypeID", "SurveyQuestion.LoadRecord"));
                this.TemplateQuestionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateQuestionTypeID", "SurveyQuestion.LoadRecord"));
                this.TemplateClusterNumberType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateClusterNumberType", "SurveyQuestion.LoadRecord"));
                this.TemplateClusterName = DatabaseConnect.DataRowField(row, "TemplateClusterName", "SurveyQuestion.LoadRecord");
                this.TemplateFollowUpQuestionOptions = DatabaseConnect.DataRowField(row, "TemplateFollowUpQuestionOptions", "SurveyQuestion.LoadRecord");
                this.TemplateSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateSurveyID", "SurveyQuestion.LoadRecord"));
                this.TemplateHasTermOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateHasTermOptions"));
                this.TemplateCreateGroups = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateCreateGroups"));
                this.TemplateWizardStepTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateWizardStepTypeID", "SurveyQuestion.LoadRecord"));
                this.TemplateCreateRotates = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateCreateRotates", "SurveyQuestion.LoadRecord"));

                this.TemplateWizardStepProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateWizardStepProcessed", "SurveyQuestion.LoadRecord"));
                this.TemplateParentSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplateParentSurveyID", "SurveyQuestion.LoadRecord"));

                this.ResponseListSearchType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResponseListSearchType"));
                this.AllowMediaUpload = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowMediaUpload"));
                this.IncludeInDupeCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeInDupeCheck"));

                this.TempCopySurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TempCopySurveyQuestionID", "SurveyQuestion.LoadRecord"));
                this.HorizontalVertical = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HorizontalVertical", "SurveyQuestion.LoadRecord"));
                // this.SurveySessionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveySessionID", "SurveyQuestion.LoadRecord"));
                this.QuestionLabelUsers = DatabaseConnect.DataRowField(row, "QuestionLabelUsers", "SurveyQuestion.LoadRecord");
                this.PDFText = DatabaseConnect.DataRowField(row, "PDFText", "SurveyQuestion.LoadRecord");
                this.SessionStartDateTime = DatabaseConnect.DataRowField(row, "SessionStartDateTime", "SurveyQuestion.LoadRecord");
                this.SessionEndDateTime = DatabaseConnect.DataRowField(row, "SessionEndDateTime", "SurveyQuestion.LoadRecord");
                this.SessionTimeZone = DatabaseConnect.DataRowField(row, "SessionTimeZone", "SurveyQuestion.LoadRecord");
                //dion_delete this.PDFBoxAroundText = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFBoxAroundText", "SurveyQuestion.LoadRecord"));
                this.PDFHideLabel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFHideLabel", "SurveyQuestion.LoadRecord"));
                this.PDFHideOnDocument = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFHideOnDocument", "SurveyQuestion.LoadRecord"));
                //dion_delete this.PDFPageBreakBefore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFPageBreakBefore", "SurveyQuestion.LoadRecord"));
                //dion_delete this.PDFPageBreakAfter = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PDFPageBreakAfter", "SurveyQuestion.LoadRecord"));
                this.FocusGroupAllRooms = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusGroupAllRooms", "SurveyQuestion.LoadRecord"));
                this.TrackAskOrder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackAskOrder", "SurveyQuestion.LoadRecord"));
                this.MediaStopIntervals = DatabaseConnect.DataRowField(row, "MediaStopIntervals", "SurveyQuestion.LoadRecord");
                //6.5.16
                this.ChartTitleText = DatabaseConnect.DataRowField(row, "ChartTitleText", "SurveyQuestion.LoadRecord");
                this.ChartTitleOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartTitleOption", "SurveyQuestion.LoadRecord"));
                this.SurveyQuestionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionTypeID", "SurveyQuestion.LoadRecord"));
                this.RTFFormat = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RTFFormat", "SurveyQuestion.LoadRecord"));


                /* Dial Options */
                this.DialMinimumValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialMinimumValue", "SurveyQuestion.LoadRecord"));
                this.DialMaximumValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialMaximumValue", "SurveyQuestion.LoadRecord"));
                this.DialStartValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialStartValue", "SurveyQuestion.LoadRecord"));
                this.DialSmallStepInterval = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialSmallStepInterval", "SurveyQuestion.LoadRecord"));
                this.DialLargeStepInterval = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialLargeStepInterval", "SurveyQuestion.LoadRecord"));
                this.DialLeftColor = DatabaseConnect.DataRowField(row, "DialLeftColor", "SurveyQuestion.LoadRecord");
                this.DialMiddleColor = DatabaseConnect.DataRowField(row, "DialMiddleColor", "SurveyQuestion.LoadRecord");
                this.DialRightColor = DatabaseConnect.DataRowField(row, "DialRightColor", "SurveyQuestion.LoadRecord");

                this.DialLeftText = DatabaseConnect.DataRowField(row, "DialLeftText", "SurveyQuestion.LoadRecord");
                this.DialMiddleText = DatabaseConnect.DataRowField(row, "DialMiddleText", "SurveyQuestion.LoadRecord");
                this.DialRightText = DatabaseConnect.DataRowField(row, "DialRightText", "SurveyQuestion.LoadRecord");
                this.DialDynamic = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DialDynamic", "SurveyQuestion.LoadRecord"));
                this.DialAlertMessage = DatabaseConnect.DataRowField(row, "DialAlertMessage", "SurveyQuestion.LoadRecord");
                this.DialAlertTime = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialAlertTime", "SurveyQuestion.LoadRecord"));
                this.DialFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialFormatID", "SurveyQuestion.LoadRecord"));
                this.DialDisplayMax = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialDisplayMax", "SurveyQuestion.LoadRecord"));
                this.DialDisplayMin = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DialDisplayMin", "SurveyQuestion.LoadRecord"));
                this.DialDisplayVAxisTicks = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DialDisplayVAxisTicks", "SurveyQuestion.LoadRecord"));
                this.SearchMarketRoster = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SearchMarketRoster", "SurveyQuestion.LoadRecord"));



                this.Param_ResetData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_ResetData", "SurveyQuestion.LoadRecord"));
                this.DataTableTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DataTableTypeID", "SurveyQuestion.LoadRecord"));
                this.EmailTemplateVerbiageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EmailTemplateVerbiageID", "SurveyQuestion.LoadRecord"));
                this.SendEmail = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SendEmail", "SurveyQuestion.LoadRecord"));


                if (this.ChartTitleOption == 1)
                {
                    if (string.IsNullOrEmpty(this.ChartTitleText))
                    {
                        this.ChartTitleText = this.EnglishText;
                    }
                }
                this.ChartLengendOption = DatabaseConnect.DataRowField(row, "ChartLengendOption", "SurveyQuestion.LoadRecord");
                this.ChartFinalizedBy = DatabaseConnect.DataRowField(row, "ChartFinalizedBy", "SurveyQuestion.LoadRecord");
                this.ChartFinalizedDate = DatabaseConnect.DataRowField(row, "ChartFinalizedDate", "SurveyQuestion.LoadRecord");
                this.ChartTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartTypeID", "SurveyQuestion.LoadRecord"));
                this.ChartOrderBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartOrderBy", "SurveyQuestion.LoadRecord"));
                this.ChartHideZeroOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ChartHideZeroOption", "SurveyQuestion.LoadRecord"));
                this.ChartAnnotationOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartAnnotationOption", "SurveyQuestion.LoadRecord"));
                this.ChartDisplayNumberOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartDisplayNumberOption", "SurveyQuestion.LoadRecord"));
                this.ChartCombineDataOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartCombineDataOption", "SurveyQuestion.LoadRecord"));
                this.ChartCombineDataOptionValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartCombineDataOptionValue", "SurveyQuestion.LoadRecord"));

                this.IncludeTuneOutOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeTuneOutOption", "SurveyQuestion.LoadRecord"));
                this.TuneOutButtonEnglishText = DatabaseConnect.DataRowField(row, "TuneOutButtonEnglishText", "SurveyQuestion.LoadRecord");
                this.TuneOutButtonSpanishText = DatabaseConnect.DataRowField(row, "TuneOutButtonSpanishText", "SurveyQuestion.LoadRecord");
                this.TuneOutMaxEntries = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TuneOutMaxEntries", "SurveyQuestion.LoadRecord"));
                this.SurveyQuestionGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionGroupID", "SurveyQuestion.LoadRecord"));
                this.SurveyQuestionGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionGroupOptionID", "SurveyQuestion.LoadRecord"));


                this.BreakoutID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BreakoutID", "SurveyQuestion.LoadRecord"));

                if (Functions.cmm_stringExists(this.EnglishText, "font-size:"))
                {
                    this.EnglishText = Functions.cmm_replace(this.EnglishText, "font-size:", "", true);
                    this.Update("EnglishText", this.EnglishText);
                }
                if (Functions.cmm_stringExists(this.SpanishText, "font-size:"))
                {
                    this.SpanishText = Functions.cmm_replace(this.SpanishText, "font-size:", "", true);
                    this.Update("EnglishText", this.SpanishText);
                }


                //load the survey question type
                this.SurveyQuestionType = new SurveyQuestionType();
                this.SurveyQuestionType.LoadRecord(row);
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyQuestion.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //*****************************************************
        //basic update/get/remove/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Update(string fieldName, object fieldValue, bool trackChanges = false, bool validate = false)
        {
            string returnResponse = "";


            switch (fieldName)
            {
                case "StoreQuestion":
                    //1.17.17...denis requested that there is no spaces in the Question Name
                    string tempFieldValue = Functions.cmm_cstr(fieldValue);
                    tempFieldValue = Functions.cmm_replace(tempFieldValue, " ", "_", true);
                    tempFieldValue = Functions.cmm_replace(tempFieldValue, "__", "_", true);
                    tempFieldValue = Functions.UpperCase(tempFieldValue);
                    fieldValue = tempFieldValue;
                    this.StoreQuestion = fieldValue.ToString();

                    SurveyQuestion blockSurveyQuestion = new SurveyQuestion();

                    switch (this.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_MATRIX:
                            //then it's the start
                            if (this.BlockSurveyQuestionID == 0)
                            {
                                blockSurveyQuestion = SurveyQuestion.FindBlockQuestion(this.SurveyQuestionID);
                            }
                            if (blockSurveyQuestion.SurveyQuestionID > 0)
                            {
                                if (Functions.cmm_stringExists(this.StoreQuestion, "MS_"))
                                {
                                    string newReplace = this.StoreQuestion;
                                    newReplace = Functions.cmm_replace(newReplace, "MS_", "ME_");
                                    blockSurveyQuestion.Update("StoreQuestion", newReplace);
                                }

                            }
                            break;
                        case Globals.QUESTIONTYPE_RANKER:
                            //then it's the start
                            if (this.BlockSurveyQuestionID == 0)
                            {
                                blockSurveyQuestion = SurveyQuestion.FindBlockQuestion(this.SurveyQuestionID);
                            }
                            if (blockSurveyQuestion.SurveyQuestionID > 0)
                            {
                                if (Functions.cmm_stringExists(this.StoreQuestion, "RKS_"))
                                {
                                    string newReplace = this.StoreQuestion;
                                    newReplace = Functions.cmm_replace(newReplace, "RKS_", "RKE_");
                                    blockSurveyQuestion.Update("StoreQuestion", newReplace);
                                }

                            }
                            break;
                        case Globals.QUESTIONTYPE_ROTATE:
                            //then it's the start
                            if (this.BlockSurveyQuestionID == 0)
                            {
                                blockSurveyQuestion = SurveyQuestion.FindBlockQuestion(this.SurveyQuestionID);
                            }
                            if (blockSurveyQuestion.SurveyQuestionID > 0)
                            {
                                if (Functions.cmm_stringExists(this.StoreQuestion, "RS_"))
                                {
                                    string newReplace = this.StoreQuestion;
                                    newReplace = Functions.cmm_replace(newReplace, "RS_", "RE_");
                                    blockSurveyQuestion.Update("StoreQuestion", newReplace);
                                }

                            }
                            break;
                        case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                            //then it's the start
                            if (this.BlockSurveyQuestionID == 0)
                            {
                                blockSurveyQuestion = SurveyQuestion.FindBlockQuestion(this.SurveyQuestionID);
                            }
                            if (blockSurveyQuestion.SurveyQuestionID > 0)
                            {
                                if (Functions.cmm_stringExists(this.StoreQuestion, "CFGS_"))
                                {
                                    string newReplace = this.StoreQuestion;
                                    newReplace = Functions.cmm_replace(newReplace, "CFGS_", "CFGE_");
                                    blockSurveyQuestion.Update("StoreQuestion", newReplace);
                                }

                            }
                            break;
                        case Globals.QUESTIONTYPE_GROUP:
                            //then it's the start
                            if (this.BlockSurveyQuestionID == 0)
                            {
                                blockSurveyQuestion = SurveyQuestion.FindBlockQuestion(this.SurveyQuestionID);
                            }
                            if (blockSurveyQuestion.SurveyQuestionID > 0)
                            {
                                if (Functions.cmm_stringExists(this.StoreQuestion, "GS_"))
                                {
                                    string newReplace = this.StoreQuestion;
                                    newReplace = Functions.cmm_replace(newReplace, "GS_", "GE_");
                                    blockSurveyQuestion.Update("StoreQuestion", newReplace);
                                }

                            }
                            break;
                    }

                    break;
                case "SurveyQuestionTypeID":
                    CMM.SurveyQuestionType questionType = new SurveyQuestionType(CMM.Functions.cmm_cint(fieldValue));

                    CMM.Data.UpdateField(SurveyQuestion.MasterTableID, "AscribeExport", this.SurveyQuestionID, questionType.AscribeVerbatim);
                    break;
            }

            CMM.Data.UpdateField(SurveyQuestion.MasterTableID, fieldName, this.SurveyQuestionID, fieldValue);
            switch (fieldName)
            {


                case "SurveyQuestionTypeID":
                    this.SurveyQuestionTypeID = Functions.cmm_cint(fieldValue);
                    switch (this.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_VERBATIM_AGE:
                            this.Param_MaxValue = 99;
                            this.Param_MinValue = 1;
                            this.Param_NumColumns = 2;
                            this.Param_Required = true;
                            this.ProfileQuestion = "Age";
                            this.Param_NumRows = 1;
                            this.Update("ProfileQuestion", this.ProfileQuestion);
                            this.Update("Param_NumRows", this.Param_NumRows);
                            this.Update("Param_MaxValue", this.Param_MaxValue);
                            this.Update("Param_MinValue", this.Param_MinValue);
                            this.Update("Param_NumColumns", this.Param_NumColumns);
                            this.Update("Param_Required", this.Param_Required);
                            break;
                        case Globals.QUESTIONTYPE_VERBATIM_NAME:
                            this.ProfileQuestion = "FirstName";
                            this.Update("ProfileQuestion", this.ProfileQuestion);
                            break;
                    }


                    break;
                case "Param_ResponseListSurveyQuestionID":
                    int useSurveyQuestionID = Functions.cmm_cint(fieldValue);
                    if (useSurveyQuestionID > 0)
                    {
                        SurveyQuestion useSurveyQuestion = new SurveyQuestion(useSurveyQuestionID);
                        this.Update("SeperateResponseListByMarket", useSurveyQuestion.SeperateResponseListByMarket);
                    }
                    break;


            }


            return returnResponse;

        }
        public static SurveyQuestion FindBlockQuestion(int surveyQuestionID)
        {
            SurveyQuestion findQuestion = new SurveyQuestion();
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            Project project = new Project(surveyQuestion.ProjectID);
            project.LoadQuestions();
            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion checkSurveyQuestion = project.SurveyQuestions[counter];
                if (checkSurveyQuestion.BlockSurveyQuestionID == surveyQuestionID)
                {
                    return checkSurveyQuestion;
                }
            }

            return findQuestion;
        }
        public static string Update(int surveyQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            string returnResponse = "";

            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            returnResponse = surveyQuestion.Update(fieldName, fieldValue, trackChanges);
            return returnResponse;


        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public static string UpdateValidate(int surveyQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            string returnResponse = "";

            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            returnResponse = surveyQuestion.Update(fieldName, fieldValue, trackChanges, true);
            return returnResponse;


        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public string Get(string fieldName)
        {
            return SurveyQuestion.Get(this.SurveyQuestionID, fieldName);
        }
        public static string Get(int surveyQuestionID, string fieldName)
        {
            SurveyQuestion temp = new SurveyQuestion();

            return CMM.Data.GetData(SurveyQuestion.MasterTableID, fieldName, surveyQuestionID);
        }
        public void Add()
        {
            Project project = new Project(this.ProjectID);
            SurveyQuestion newSurveyQuestion = null;

            //copying a template
            if (this.SurveyQuestionID > 0)
            {

                SurveyQuestion templateSurveyQuestion = new SurveyQuestion(this.SurveyQuestionID);
                int newSurveyQuestionID = templateSurveyQuestion.Copy(this.ProjectID, true);
                newSurveyQuestion = new CMM.SurveyQuestion(newSurveyQuestionID);
                newSurveyQuestion.Update("QuestionOrder", this.QuestionOrder);
                newSurveyQuestion.Update("TempShowOrder", 999);
                this.SurveyQuestionID = newSurveyQuestionID;
            }
            else
            {

                this.Add(this.ProjectID);
                this.Update("SurveyQuestionTypeID", this.SurveyQuestionTypeID);
                this.Update("QuestionOrder", this.QuestionOrder);
                this.Update("TempShowOrder", 999);
                string questionLabel = "";

                CMM.SurveyQuestionType questionType = new SurveyQuestionType(this.SurveyQuestionTypeID);

                questionLabel = questionType.DefaultQuestionLabel;
                questionLabel = Functions.UpperCase(questionLabel);
                if (string.IsNullOrEmpty(questionLabel))
                {
                    questionLabel = "Q_";
                }

                //if we don't want to show PDF options, then update the question
                if (!questionType.ShowPDFOptions)
                {
                    this.Update("PDFHideLabel", "1");
                }

                //update other defauls
                switch (this.SurveyQuestionTypeID)
                {
                    #region                                      
                    case Globals.QUESTIONTYPE_FG_DAY_SESSION: //67
                        SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                        Market market = new Market(salesOrder.MarketID);
                        CMM.TimeZone timeZone = new TimeZone(market.TimeZoneID);
                        this.Update("SessionTimeZone", timeZone.TimeZoneAbbreviation);
                        break;
                    case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                   
                    case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                    case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                        this.Update("Param_NumRows", 1);
                        break;
                    case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                        this.Update("Param_NumRows", 10);
                        break;
                        #endregion
                }
                this.Update("StoreQuestion", questionLabel);

                //see if there is a secondaryBlock
                if (questionType.ShowBlockOption)
                {
                    int blockSurveyQuestionID = this.SurveyQuestionID;
                    CMM.SurveyQuestion endBlockSurveyQuestion = new CMM.SurveyQuestion();
                    endBlockSurveyQuestion.ProjectID = this.ProjectID;
                    questionLabel = questionType.DefaultQuestionLabelEnd;
                    questionLabel = Functions.UpperCase(questionLabel);
                    if (string.IsNullOrEmpty(questionLabel))
                    {
                        questionLabel = "END_";
                    }
                    endBlockSurveyQuestion.Add(this.ProjectID);
                    endBlockSurveyQuestion.Update("SurveyQuestionTypeID", this.SurveyQuestionTypeID);
                    endBlockSurveyQuestion.Update("QuestionOrder", this.QuestionOrder);
                    endBlockSurveyQuestion.Update("TempShowOrder", 1000);
                    endBlockSurveyQuestion.Update("BlockSurveyQuestionID", blockSurveyQuestionID);
                    endBlockSurveyQuestion.Update("StoreQuestion", questionLabel);
                }

                if (!string.IsNullOrEmpty(project.SurveyBuiltBy))
                {
                    project.Update("SurveyBuiltBy", Functions.CurrentUser());
                }

               
            }

            SurveyQuestion.ReOrder(this.ProjectID);
        }
        public void Add(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyquestion-add");
                data.AddParam("@ProjectID", projectID);
                this.SurveyQuestionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyQuestion.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }
        public bool IsFocusGroupType(Project project = null)
        {
            if (project == null)
            {
                project = new Project(this.ProjectID);
            }
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            switch (salesOrder.ProjectTypeID)
            {
                case Globals.FOCUSBLOG:
                    return true;
            }
            return false;

        }
        public static string ExtremeMoveQuestions()
        {
            string returnMessage = "";

            int surveyID = CMM.Functions.cmm_cint(Functions.FormData("ProjectID"));
            string[] surveyQuestionList = Functions.Split(Functions.FormData("SQID"));
            int questionOrder = 0;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionList[counter]);
                if (surveyQuestionID > 0)
                {
                    questionOrder++;
                    SurveyQuestion.Update(surveyQuestionID, "QuestionOrder", questionOrder);
                }
            }

            SurveyQuestion.ReOrder(surveyID);
            return returnMessage;
        }

        public string TuneOutButtonText(UserSurvey userSurvey)
        {
            switch (userSurvey.SurveyLanguage)
            {
                case CMM.Globals.LANGUAGE_SPANISH:
                    if (string.IsNullOrEmpty(this.TuneOutButtonSpanishText))
                    {
                        return this.TuneOutButtonEnglishText;
                    }
                    else
                    {
                        return this.TuneOutButtonSpanishText;
                    }

                default:
                    return this.TuneOutButtonEnglishText;
            }
        }
        public static string MoveQuestionBlock(int projectID = 0, int fromSurveyQuestionID = 0, int toSurveyQuestionID = 0)
        {
            if (projectID == 0)
            {
                projectID = CMM.Functions.cmm_cint(Functions.FormData("ProjectID"));
            }

            if (projectID == 0)
            {
                return JSON.jsonWrite(false, "Can't find Project ID");
            }

            if (fromSurveyQuestionID == 0)
            {
                fromSurveyQuestionID = CMM.Functions.cmm_cint(Functions.FormData("MoveFromSurveyQuestionID"));
            }

            if (fromSurveyQuestionID == 0)
            {
                return JSON.jsonWrite(false, "Select question block to move");
            }

            if (toSurveyQuestionID == 0)
            {
                toSurveyQuestionID = CMM.Functions.cmm_cint(Functions.FormData("MoveToSurveyQuestionID"));
            }

            if (toSurveyQuestionID == 0)
            {
                return JSON.jsonWrite(false, "Select question to move to");
            }

            //re-order to make sure all the questions are in order
            SurveyQuestion.ReOrder(projectID);

            //load the project, and the questions
            Project project = new Project(projectID);
            project.LoadQuestions();

            //get the question to move to             
            SurveyQuestion toSurveyQuestion = new SurveyQuestion(toSurveyQuestionID);
            int moveToLocation = toSurveyQuestion.QuestionOrder;

            //now go through all the questions and find the one to start
            bool foundBlockQuestion = false;
            int tempShowOrder = 0;
            for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[questionCounter];

                //when we found it
                if (surveyQuestion.SurveyQuestionID == fromSurveyQuestionID)
                {
                    foundBlockQuestion = true;
                }



                if (foundBlockQuestion)
                {
                    tempShowOrder++;
                    surveyQuestion.Update("QuestionOrder", moveToLocation);
                    surveyQuestion.Update("TempShowOrder", tempShowOrder);
                }

                //when the end of the block is found
                if (surveyQuestion.BlockSurveyQuestionID == fromSurveyQuestionID)
                {
                    break;
                }


            }

            SurveyQuestion.ReOrder(projectID);

            return JSON.jsonWrite(true, "Question Block Moved");


        }
        public static bool AllowFocusGroupPosts(int surveyQuestionID)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            return surveyQuestion.AllowFocusGroupPosts();
        }
        public bool AllowFocusGroupPosts()
        {
            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
             
                case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                    return false;
            }

            return true;
        }
        public static SurveyQuestion[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            SurveyQuestion[] theList = null;
            int counter = 0;
            string localFunction = "SurveyQuestion.AffectedByStation";
            try
            {
                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@type", "surveyquestion-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new SurveyQuestion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyQuestion();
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
        public static SurveyQuestion[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            SurveyQuestion[] theList = null;
            int counter = 0;
            string localFunction = "SurveyQuestion.Search";
            try
            {
                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@type", "surveyquestion-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                theList = new SurveyQuestion[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyQuestion();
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
        
        public static string ExtremeRemoveQuestions()
        {
            string returnMessage = "";

            int surveyID = CMM.Functions.cmm_cint(Functions.FormData("ProjectID"));
            string[] surveyQuestionList = Functions.Split(Functions.FormData("sqid_remove"));

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(surveyQuestionList[counter]);
                if (surveyQuestionID > 0)
                {
                    SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
                    surveyQuestion.Remove(surveyID, false);
                }
            }

            SurveyQuestion.ReOrder(surveyID);
            return returnMessage;
        }
        public void Remove(int surveyID, bool reOrder = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyquestion-remove");
                data.AddParam("@ProjectID", surveyID);
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestion.Remove", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            //and then remove the response list if there is one
            CMM.ResponseList.RemoveAll(this.SurveyQuestionID);

            if (reOrder)
            {
                SurveyQuestion.ReOrder(surveyID);
            }
        }

        public void RemoveData()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "UserSurvey_Data_Process";
                data.AddParam("@Type", "surveyquestion-data-remove-specific-by-surveyquestionid");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestion.Remove", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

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
                fieldID = AdminField.GetFieldID(CMM.SurveyQuestion.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyQuestionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public string Link(string caption = "")
        {
            if (string.IsNullOrEmpty(caption))
            {
                return CMM.Links.SurveyQuestion(this.SurveyQuestionID, caption);
            }
            else
            {
                return CMM.Links.SurveyQuestion(this.SurveyQuestionID, this.StoreQuestion);
            }
        }

        #endregion



       

        /****************************************************************************/
        public UserSurveyData[] LoadTuneOutData()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt;
            UserSurveyData[] userSurveyDataList = null;
            string localFunction = "CMM.SurveyQuestion.LoadTuneOutData()";

            int rowCounter = 0;
            data.StoredProcedure = "UserSurvey_Data_Process";
            data.AddParam("@type", "surveyquestion-data-tune-out-data");
            data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
            dt = data.GetData(true, localFunction);
            userSurveyDataList = new UserSurveyData[dt.Rows.Count];
            foreach (DataRow row in dt.Rows)
            {
                userSurveyDataList[rowCounter] = new UserSurveyData();
                userSurveyDataList[rowCounter].LoadRecord(row, localFunction);
                rowCounter++;

            }
            return userSurveyDataList;


        }
        public static string UpdateRooms(int surveyQuestionID = 0, string roomList = "")
        {
            //if we don't have default values, get from FORM Data
            #region
            if (surveyQuestionID == 0)
            {
                surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SurveyQuestionID"));
            }

            if (string.IsNullOrEmpty(roomList))
            {
                roomList = CMM.Functions.FormData("SurveyRoomID");
            }
            #endregion



            return JSON.jsonWrite(true, "success");
        }

        

        public SurveyQuestion DeepCopy()
        {
            SurveyQuestion other = (SurveyQuestion)this.MemberwiseClone();
            return other;
        }

       

        /***************************************************************************/
        /*****    RESPONSE LSIT OPTIONS */
        /***************************************************************************/
        public void GetResponseListBySurveyMarket(int surveyMarketID)
        {
            Project project = new Project(this.ProjectID);
            SurveyMarket surveyMarket = new SurveyMarket(surveyMarketID);
            this.GetResponseList(surveyMarket.MarketID);
        }
        public void GetResponseList(int marketID = 0, CMM.UserSurvey userSurvey = null)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt;
            int rowCounter = 0;
            int useSurveyQuestionID = 0;
            ResponseList[] tempResponseList = null;

            if (this.Param_ResponseListSurveyQuestionID > 0)
            {
                useSurveyQuestionID = this.Param_ResponseListSurveyQuestionID;
            }
            else
            {
                useSurveyQuestionID = this.SurveyQuestionID;
            }


            if (!this.SearchMarketRoster)
            {
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@type", "responselist-question-list");
                data.AddParam("@MarketID", marketID);
                data.AddParam("@SurveyQuestionID", useSurveyQuestionID);
                dt = data.GetData(true, "Function SurveyQuestion.GetResponseList");

                tempResponseList = new ResponseList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ResponseList responseList = new ResponseList();
                    responseList.LoadRecord(row);
                    tempResponseList[rowCounter] = responseList;
                    rowCounter++;

                }
            }
            else
            {

                marketID = Functions.cmm_cint(userSurvey.SurveyUserMarketID);
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@type", "responselist-station-by-marketid");
                data.AddParam("@MarketID", marketID);
                data.AddParam("@SurveyQuestionID", useSurveyQuestionID);
                dt = data.GetData(true, "Function SurveyQuestion.GetResponseList");

                Station[] stationList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    Station station = new Station();
                    station.LoadRecord(row);
                    stationList[rowCounter] = station;
                    rowCounter++;

                }

                tempResponseList = CMM.ResponseList.ConvertFromStationRoster(stationList);
            }

            this.ResponseList = tempResponseList;
            return;
        }
        public void GetResponseListByOptionValueOrder(int marketID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt;
            int rowCounter = 0;
            int useSurveyQuestionID = 0;

            if (this.Param_ResponseListSurveyQuestionID > 0)
            {
                useSurveyQuestionID = this.Param_ResponseListSurveyQuestionID;
            }
            else
            {
                useSurveyQuestionID = this.SurveyQuestionID;
            }


            data.StoredProcedure = "SurveyResponseList_Process";
            data.AddParam("@type", "responselist-question-list-by-option-value");
            data.AddParam("@MarketID", marketID);
            data.AddParam("@SurveyQuestionID", useSurveyQuestionID);
            dt = data.GetData(true, "Function SurveyQuestion.GetResponseList");

            ResponseList[] tempResponseList = new ResponseList[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                ResponseList responseList = new ResponseList();
                responseList.LoadRecord(row);
                tempResponseList[rowCounter] = responseList;
                rowCounter++;

            }

            this.ResponseList = tempResponseList;
            return;
        }
        public void FilterResponseListByMarket(int marketID)
        {
            ResponseList[] newList = Array.FindAll(this.ResponseList, x => x.MarketID == marketID);
            this.ResponseList = newList;

        }
        public void CreateVerbatimResponseList(UserSurveyData[] userData)
        {
            int numAnswers = 0;
            string[] answerList = null;
            this.ResponseList = new ResponseList[0];
            for (int counter = 0; counter < userData.Length; counter++)
            {
                if (userData[counter].SurveyQuestionID == this.SurveyQuestionID)
                {
                    numAnswers++;
                }
            }

            if (numAnswers == 0)
            {
                return;
            }
            answerList = new string[numAnswers];

            //load them all into the list
            numAnswers = 0;
            for (int counter = 0; counter < userData.Length; counter++)
            {
                if (userData[counter].SurveyQuestionID == this.SurveyQuestionID)
                {
                    string tempAnswer = userData[counter].Answer;
                    if (string.IsNullOrEmpty(tempAnswer))
                    {
                        tempAnswer = userData[counter].Answer2;
                    }

                    if (string.IsNullOrEmpty(tempAnswer))
                    {
                        tempAnswer = "N/A";
                    }

                    answerList[numAnswers] = tempAnswer;
                    numAnswers++;
                }
            }


            //sort the array
            Array.Sort(answerList);

            string previousAnswer = "";
            int uniqueAnswers = 0;
            for (int counter = 0; counter < answerList.Length; counter++)
            {
                if (answerList[counter] != previousAnswer)
                {
                    uniqueAnswers++;
                }

                previousAnswer = answerList[counter];
            }

            this.ResponseList = new ResponseList[uniqueAnswers];


            previousAnswer = "";
            uniqueAnswers = 0;
            for (int counter = 0; counter < answerList.Length; counter++)
            {
                if (answerList[counter] != previousAnswer)
                {
                    this.ResponseList[uniqueAnswers] = new ResponseList();
                    this.ResponseList[uniqueAnswers].OptionValue = answerList[counter];
                    this.ResponseList[uniqueAnswers].EnglishOptionText = answerList[counter];
                    uniqueAnswers++;
                }
                previousAnswer = answerList[counter];
            }



        }
        public string ValidResponseOption(Project project, int surveyQuestionID, UserSurvey usersurvey, string sAnswer, string sOtherVerbatim)
        {


            String[] arrAnswer = Functions.Split(sAnswer, ",");
            int numAnswers = Functions.cmm_arraycount(sAnswer, ","); //get number of answers
            bool noneSelected = false;
            ResponseList responseList = new ResponseList();
            string messsage = "";
            bool answerFound = false;


            //*********************************************************************************
            //now we want to check to see if it's required.
            //if it's required and they don't have an answer then return message
            //*********************************************************************************
            if ((this.Param_Required) & (string.IsNullOrEmpty(sAnswer)))
            {
                return project.GetMessage(3, surveyQuestionID, usersurvey.SurveyLanguage); //msg: Please select an option
            }

            //*********************************************************************************
            //if Max Responses = 0 then we have no limite
            //otherwise, make sure they didn't answer more than the MAX
            //*********************************************************************************
            if ((numAnswers > this.Param_MaxResponses) & (this.Param_MaxResponses != 0))
            {
                messsage = project.GetMessage(4, surveyQuestionID, usersurvey.SurveyLanguage); //msg: You selected [XXX] option(s), please select up to [YYY]
                messsage = Functions.cmm_replace(messsage, "[XXX]", numAnswers);
                messsage = Functions.cmm_replace(messsage, "[YYY]", this.Param_MaxResponses);
                return messsage;
            }

            //*********************************************************************************
            //Station Search
            //*********************************************************************************
            if (this.SearchMarketRoster)
            {
                this.GetResponseList(0, usersurvey);

            }
            //*********************************************************************************
            //we want to loop through the response list and see if there is a NONE option
            //and then loop through the users answers to see if they selected NONE
            //*********************************************************************************
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                responseList = new ResponseList();
                responseList = this.ResponseList[responseCounter];

                //*********************************************************************************
                //check if the current option is a NONE
                //*********************************************************************************
                if (responseList.NoneOption)
                {
                    //*********************************************************************************
                    //loop through the users answers
                    //*********************************************************************************
                    for (int counter = 0; counter < arrAnswer.Length; counter++)
                    {
                        //*********************************************************************************
                        //see if they match, if so, then take as NONE SELECTED
                        //*********************************************************************************
                        if (arrAnswer[counter] == responseList.OptionValue)
                        {
                            noneSelected = true;
                            break;
                        }
                    }
                }
            }

            //*********************************************************************************
            //if the user selected a none option and they have more than once answer
            //then show error
            //*********************************************************************************
            if ((noneSelected) & (numAnswers > 1))
            {
                //*********************************************************************************
                //Check to see if we have a question ErrorText
                //if we don't, then use stock messsage
                //*********************************************************************************
                string errorText = project.GetMessage(14, surveyQuestionID, usersurvey.SurveyLanguage); //msg: You have selected \"None/Don't Know/Prefer Not To Say\" AND other choices. Please change your selections
                return errorText;
            }

            //*********************************************************************************
            //If the MIN Response value is greater than 0 then we want to make sure they
            //answered the min # of answers, but if they selected NONE, then that's overwrites
            //*********************************************************************************
            if ((numAnswers < this.Param_MinResponses) & (this.Param_MinResponses > 0) & (noneSelected == false))
            {

                messsage = project.GetMessage(5, surveyQuestionID, usersurvey.SurveyLanguage); //msg = You selected [XXX] option(s), you need to select at least [YYY]
                messsage = Functions.cmm_replace(messsage, "[XXX]", numAnswers);
                messsage = Functions.cmm_replace(messsage, "[YYY]", this.Param_MinResponses);

                return messsage;
            }

            //*********************************************************************************
            //now we want to check to see if they selected an option that is tagged as
            //OTHER OPTION.  If so, we want to make sure they entered something in the 
            //verbatim box
            //*********************************************************************************
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                responseList = new ResponseList();
                responseList = this.ResponseList[responseCounter];

                //*********************************************************************************
                //check if the response list item is an OTHER OPTION
                //*********************************************************************************
                if (responseList.OtherOption)
                {
                    //*********************************************************************************
                    //loop through the users answers to see if one of their answers matches the
                    //OTHER OPTION
                    //*********************************************************************************
                    for (int counter = 0; counter < arrAnswer.Length; counter++)
                    {
                        //*********************************************************************************
                        //if they match
                        //*********************************************************************************
                        if (arrAnswer[counter] == responseList.OptionValue)
                        {
                            //*********************************************************************************
                            //check to see if we have the Other Verbatim answer, if not return
                            //*********************************************************************************
                            if (string.IsNullOrEmpty(sOtherVerbatim))
                            {
                                return project.GetMessage(7, surveyQuestionID, usersurvey.SurveyLanguage); //msg: You selected OTHER. Please enter something in the box provided
                            }
                        } //if (arrAnswer[counter] 
                    }//for (int counter = 0; count
                }//if (responseList.OtherOption)
            }//for (int responseCounter = 0; responseCounter <

            //*********************************************************************************
            //finally, let's make sure that an answer that selected is actually one in the 
            //the response list.
            //*********************************************************************************
            for (int counter = 0; counter < arrAnswer.Length; counter++)
            {
                answerFound = false;
                for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                {
                    responseList = new ResponseList();
                    responseList = this.ResponseList[responseCounter];

                    //*********************************************************************************
                    //if we found the answer in the list than tag the variable
                    //*********************************************************************************\
                    if (arrAnswer[counter] == responseList.OptionValue)
                    {
                        answerFound = true;
                    }
                }

                //*********************************************************************************
                //if after looping through all the options, and the answer wasn't found
                //then return error
                //*********************************************************************************
                if (!answerFound)
                {
                    return project.GetMessage(19, surveyQuestionID, usersurvey.SurveyLanguage); //msg: The answer(s) you've selected isn't in the list
                }
            }

            return "";

        }
        public void RotateResponseList(Project project)
        {
            //setup some variables to do the rotating
            string optionList = "";
            string randomList = "";


            //if we aren't a MATRIX question, but have a matrix blockID then we want to copy the list over
            if ((this.SurveyQuestionTypeID != Globals.QUESTIONTYPE_MATRIX) & (this.MatrixBlockID > 0))
            {
                ResponseList[] matrixList = project.GetResponseList(this.MatrixBlockID);
                this.ResponseList = matrixList;
                return;
            }

            //if we don't want to rotate the list then we don't need to do anything else
            //7.9.21 - Added if length = 0
            if ((!this.Param_RotateList) || (this.ResponseList.Length == 0))
            {
                return;
            }

            //other wise, we want to rotate the list
            //set up an array with the same amount of the current array list
            ResponseList[] newList = new ResponseList[this.ResponseList.Length];

            //first thing we want to do is to initialize,
            //if we don't want to rotate then
            //assign the show order to the current order
            for (int counter = 0; counter < this.ResponseList.Length; counter++)
            {
                newList[counter] = new ResponseList();

                ResponseList responseOption = this.ResponseList[counter];
                if ((responseOption.DoNotRotate))
                {
                    newList[counter] = ResponseList[counter];
                }
                else
                {
                    if (optionList != "")
                    {
                        optionList += ",";
                    }

                    optionList += counter.ToString();
                }
            }

            //now call the function that rotates a list of 
            randomList = Functions.cmm_rotate(optionList, ",");

            //now create an array of the new order
            string[] newOrder = Functions.Split(randomList, ",");

            //loop through the array
            for (int counter = 0; counter < newOrder.Length; counter++)
            {

                //get the option in the count slow
                ResponseList newOption = new ResponseList();
                newOption = this.ResponseList[Functions.cmm_cint(newOrder[counter])];

                //move into first available spot
                for (int findOption = 0; findOption < newList.Length; findOption++)
                {
                    if (newList[findOption].SurveyQuestionResponseID == 0)
                    {
                        newList[findOption] = newOption;
                        findOption = newList.Length;
                    }
                }

            }

            this.ResponseList = newList;
        }
        public void ValidateResponseList(UserSurvey usersurvey, Project project)
        {
            //******************************************************************************
            //This will bring in a survye question and loop through all the responses for that 
            //question and mark the valid ones (to show)
            //******************************************************************************
            CMM.ResponseExcludeInclude[] currentOptionList = CMM.ResponseExcludeInclude.List(this.SurveyQuestionID, "all");
            bool bValid = false;

            //Check to see if we only want to show so many options	
            //if we don't have a value, then we don't want to process these records
            if (this.Param_IncludeOnlyResponses_SurveyQuestionID > 0)
            {
                #region
                try
                {
                    //get the data for the question in mind
                    string userData = usersurvey.GetData(this.Param_IncludeOnlyResponses_SurveyQuestionID);
                    string[] arrUserData = Functions.Split(userData, ",");

                    //loop through all the response list options
                    for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                    {
                        //initialize it to don't show
                        this.ResponseList[responseCounter].ShowResponse = false;

                        for (int counter = 0; counter < arrUserData.Length; counter++)
                        {
                            if (arrUserData[counter] != "")
                            {
                                if (arrUserData[counter] == this.ResponseList[responseCounter].OptionValue)
                                {
                                    this.ResponseList[responseCounter].ShowResponse = true;
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
                #endregion
            }

            //now check the new system for includes
            try
            {
                for (int optionCounter = 0; optionCounter < currentOptionList.Length; optionCounter++)
                {
                    //get the current option
                    CMM.ResponseExcludeInclude currentOption = currentOptionList[optionCounter];

                    //see if it has an IncludeSurveyQuestionID
                    if (currentOption.IncludeSurveyQuestionID > 0)
                    {
                        //get the data for the question in mind
                        string userData = usersurvey.GetData(currentOption.IncludeSurveyQuestionID);
                        string[] arrUserData = Functions.Split(userData, ",");

                        //loop through all the response list options
                        for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                        {
                            //initialize it to don't show
                            this.ResponseList[responseCounter].ShowResponse = false;

                            for (int counter = 0; counter < arrUserData.Length; counter++)
                            {
                                if (arrUserData[counter] != "")
                                {
                                    if (arrUserData[counter] == this.ResponseList[responseCounter].OptionValue)
                                    {
                                        this.ResponseList[responseCounter].ShowResponse = true;
                                    }
                                }
                            }
                        }

                    }
                }
            }
            catch { }

            //Check to see if we want exclude any
            //f we don't have a value, then we don't want to process these records
            if (this.Param_ExcludeResponses_SurveyQuestionID > 0)
            {
                #region
                try
                {
                    //get the data for the question in mind
                    string userData = usersurvey.GetData(this.Param_ExcludeResponses_SurveyQuestionID);
                    string[] arrUserData = Functions.Split(userData, ",");

                    //loop through all the response list options
                    for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                    {
                        for (int counter = 0; counter < arrUserData.Length; counter++)
                        {
                            if (arrUserData[counter] != "")
                            {
                                if (arrUserData[counter] == this.ResponseList[responseCounter].OptionValue)
                                {
                                    if (this.ResponseList[responseCounter].ShowResponse == true)
                                    {
                                        this.ResponseList[responseCounter].ShowResponse = false;
                                    }
                                }
                            }
                        }

                    }
                }
                catch
                { }
                #endregion
            }

            //Check to see if we want exclude any
            //f we don't have a value, then we don't want to process these records
            if (this.Param_ExcludeResponses_SurveyQuestionID2 > 0)
            {
                #region
                try
                {
                    //get the data for the question in mind
                    string userData = usersurvey.GetData(this.Param_ExcludeResponses_SurveyQuestionID2);
                    string[] arrUserData = Functions.Split(userData, ",");

                    //loop through all the response list options
                    for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                    {
                        for (int counter = 0; counter < arrUserData.Length; counter++)
                        {
                            if (arrUserData[counter] != "")
                            {
                                if (arrUserData[counter] == this.ResponseList[responseCounter].OptionValue)
                                {
                                    if (this.ResponseList[responseCounter].ShowResponse == true)
                                    {
                                        this.ResponseList[responseCounter].ShowResponse = false;
                                    }
                                }
                            }
                        }

                    }
                }
                catch
                { }
                #endregion
            }

            //now check the new system for excludes
            try
            {
                for (int optionCounter = 0; optionCounter < currentOptionList.Length; optionCounter++)
                {
                    //get the current option
                    CMM.ResponseExcludeInclude currentOption = currentOptionList[optionCounter];

                    //see if it has an ExlcludeSurveyQuestionID
                    if (currentOption.ExcludeSurveyQuestionID > 0)
                    {
                        #region

                        //get the data for the question in mind
                        string userData = usersurvey.GetData(currentOption.ExcludeSurveyQuestionID);
                        string[] arrUserData = Functions.Split(userData, ",");

                        //loop through all the response list options
                        for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
                        {
                            for (int counter = 0; counter < arrUserData.Length; counter++)
                            {
                                if (arrUserData[counter] != "")
                                {
                                    if (arrUserData[counter] == this.ResponseList[responseCounter].OptionValue)
                                    {
                                        if (this.ResponseList[responseCounter].ShowResponse == true)
                                        {
                                            this.ResponseList[responseCounter].ShowResponse = false;
                                        }
                                    }
                                }
                            }

                        }
                        #endregion          
                    }
                }
            }
            catch { }

            //the Exclude Include will always take precedent over everything else
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                #region
                if (this.ResponseList[responseCounter].ExcludeIncludeShow)
                {
                    this.ResponseList[responseCounter].ShowResponse = true;
                }
                #endregion
            }

            for (int counter = 0; counter < this.ResponseList.Length; counter++)
            {
                #region
                //Now we are going to process the options and see if it passes
                bValid = ResearchFM.ValidateOptions(usersurvey, project, this.SurveyQuestionID, 0, this.ResponseList[counter].SurveyQuestionResponseID, 0);

                //if the validation is true and the the FilterOption = No (this means SHOW)
                if ((bValid) & (!this.ResponseList[counter].Param_FilterOption))
                {
                    this.ResponseList[counter].ShowResponse = true;
                    this.ResponseList[counter].FilterShow = true;
                }


                if ((bValid) & (this.ResponseList[counter].Param_FilterOption))
                {
                    this.ResponseList[counter].ShowResponse = false;
                    this.ResponseList[counter].FilterShow = false;
                }
                #endregion
            }

        }
        public void BuildResponseText(UserSurvey usersurvey, Project project)
        {

            string responseText = "";
            string responseInput = "";
            string inputBoxType = "";
            string sResponseID = "";
            string sResponseName = "";
            string sResponseNameOther = "";
            int numOptions = this.ResponseList.Length;
            string onImage = "";
            string offImage = "";
            string brandFolder = project.GetBrandingFolderName();

            //*************************************************************************//
            // Let's figure out what type of button (radio/checkbox) to build
            // and if we need to do QuickAnswer
            //*************************************************************************//
            #region
            if (this.Param_MaxResponses == 1)
            {
                inputBoxType = "radio";
                onImage = "survey-radio-on.png";
                offImage = "survey-radio-off.png";
            }
            else
            {
                inputBoxType = "checkbox";
                onImage = "survey-checkbox-on.png";
                offImage = "survey-checkbox-off.png";
            }

            brandFolder = "brand_" + Functions.cmm_leadingZeros(project.SurveyBrandingID, 4) + "/";


            #endregion                      

            //*************************************************************************//
            //now loop through every response and build the text for each response
            //*************************************************************************//
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                ResponseList responseOption = this.ResponseList[responseCounter];

                //reinitialize variables
                responseText = "";

                //*************************************************************************//
                //If we actually want to show the response
                //*************************************************************************//
                if (responseOption.ShowResponse)
                {
                    #region                    
                    responseInput = "";
                    string noneOtherOption = "";
                    string noneOtherOptionClass = "";
                    string otherOptionVerbatim = "";
                    string searchValues = "";
                    string responseDisplay = "";
                    bool searchableResponse = false;

                    //*************************************************************************//
                    //tag if they are Other/None options
                    //*************************************************************************//
                    #region
                    if (responseOption.OtherOption)
                    {
                        noneOtherOption = "other";
                        noneOtherOptionClass = " other-option";
                    }
                    if (responseOption.NoneOption)
                    {
                        noneOtherOption = "none";
                        noneOtherOptionClass = " none-option";
                    }
                    #endregion

                    //*************************************************************************//
                    //get the language text
                    //*************************************************************************//
                    switch (usersurvey.SurveyLanguage)
                    {
                        case Globals.LANGUAGE_SPANISH:
                            if (string.IsNullOrEmpty(responseOption.SpanishOptionText))
                            {
                                responseText = responseOption.EnglishOptionText;
                            }
                            else
                            {
                                responseText = responseOption.SpanishOptionText;
                            }
                            break;
                        default:
                            responseText = responseOption.EnglishOptionText;
                            break;
                    }

                    //*************************************************************************//
                    //If it's a WALKTHROUGH, then we want to add the OPTION VALUE to it
                    //*************************************************************************//
                    #region
                    if ((usersurvey.WalkThrough) && (usersurvey.WalkThroughShowOptionValues))
                    {
                        responseText = "[" + responseOption.OptionValue + "]  " + responseText;
                    }
                    #endregion

                    //*************************************************************************//
                    // Set the names and id's as var for readability
                    //*************************************************************************//
                    #region
                    if (this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_CHECK_AUDIO)
                    {
                        sResponseID = "sqid_" + this.SurveyQuestionID + "_sqrid_" + (responseCounter + 1);
                    }
                    else
                    {
                        sResponseID = "sqid_" + this.SurveyQuestionID + "_sqrid_" + responseOption.SurveyQuestionResponseID;
                    }
                    sResponseName = "sqid_" + this.SurveyQuestionID + "_answer";
                    sResponseNameOther = "sqid_" + this.SurveyQuestionID + "_verbatim";
                    #endregion

                    //*************************************************************************//
                    //this will do any UserDefineFields that we assign
                    //*************************************************************************//
                    #region
                    responseText = ResearchFM.UserDefinedFields(responseText, ref usersurvey);
                    responseText = CMM.Email.ShortCodes(responseText, this.ProjectID);
                    responseText = ResearchFM.UpdateCustomParams(responseText, this, usersurvey, project);

                    if (responseOption.OtherOption)
                    {
                        //see if has other
                        if (Functions.cmm_stringExists(responseText, "Other"))
                        {
                            //if it had other, ltet's replace ith with [OTHER] and see if we can
                            //update parameters
                            responseText = Functions.cmm_replace(responseText, "Other", "[OTHER]");
                            responseText = ResearchFM.UpdateCustomParams(responseText, this, usersurvey, project);

                            //after re run throguht hte Update Params, "[OTHER]" doesn't exist, then
                            //turn off the OTHER option
                            if (!Functions.cmm_stringExists(responseText, "[OTHER]"))
                            {
                                noneOtherOption = "";
                                noneOtherOptionClass = "";
                                otherOptionVerbatim = responseText;
                            }
                            else
                            {
                                //didn't find it so let's put it back
                                responseText = Functions.cmm_replace(responseText, "[OTHER]", "Other");

                            }
                        }
                    }

                    #endregion

                    //*************************************************************************//
                    //if we are doing a search type
                    //*************************************************************************//
                    #region
                    if ((this.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD) || (this.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD))
                    {

                        //Add options
                        if (!string.IsNullOrEmpty(responseOption.EnglishOptionText))
                        {
                            if (!string.IsNullOrEmpty(searchValues))
                            {
                                searchValues += ";";
                            }

                            searchValues += responseOption.EnglishOptionText;
                        }
                        if (!string.IsNullOrEmpty(responseOption.SpanishOptionText))
                        {
                            if (!string.IsNullOrEmpty(searchValues))
                            {
                                searchValues += ";";
                            }

                            searchValues += responseOption.SpanishOptionText;
                        }

                        //add keyword response list
                        string[] keywordList = Functions.Split(responseOption.Keywords, ";");
                        for (int keywordCounter = 0; keywordCounter < keywordList.Length; keywordCounter++)
                        {
                            string keyWord = Functions.cmm_cstr(keywordList[keywordCounter]);
                            if (!string.IsNullOrEmpty(keyWord))
                            {
                                if (!string.IsNullOrEmpty(searchValues))
                                {
                                    searchValues += ";";
                                }

                                searchValues += keyWord;
                            }
                        }

                        //add station keywords
                        if (responseOption.OptionStationID > 0)
                        {
                            CMM.Station station = new Station(responseOption.OptionStationID);
                            keywordList = Functions.Split(station.Keywords, ";");
                            for (int keywordCounter = 0; keywordCounter < keywordList.Length; keywordCounter++)
                            {
                                string keyWord = Functions.cmm_cstr(keywordList[keywordCounter]);
                                if (!string.IsNullOrEmpty(keyWord))
                                {
                                    if (!string.IsNullOrEmpty(searchValues))
                                    {
                                        searchValues += ";";
                                    }

                                    searchValues += keyWord;
                                }
                            }

                            if (station.OwnerID == CMM.Globals.OWNER_IHEARTMEDIA)
                            {
                                if (!string.IsNullOrEmpty(searchValues))
                                {
                                    searchValues += ";";
                                }

                                searchValues += "iHeart";
                            }

                        }

                        //set to default to hide
                        responseDisplay = " style=\"display: none;\"";

                        searchableResponse = true;
                    }

                    #endregion

                    //*************************************************************************//
                    //let's build a standard response list
                    //*************************************************************************//
                    #region         

                    responseInput += "<li class=\"response-option pointer\" id=\"" + sResponseID + "_li\" onClick=\"toggleInputBoxes('" + inputBoxType + "', " + this.SurveyQuestionID + ",'" + sResponseID + "',0,'" + noneOtherOption + "'," + CMM.Functions.CBoolToNumber(searchableResponse) + ");\"" + responseDisplay + " data-keywords=\"" + searchValues + "\"> ";
                    responseInput += "<label class=\"response-option-label\" for=id=\"" + sResponseID + "\">";
                    responseInput += "<input class=\"option_" + this.SurveyQuestionID + noneOtherOptionClass + "\" type=\"" + inputBoxType + "\" name=\"" + sResponseName + "\" id=\"" + sResponseID + "\" value=\"" + responseOption.OptionValue + "\" style=\"display: none;\">";
                    responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + offImage + "\" id=\"" + sResponseID + "_off\">";
                    responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + onImage + "\" id=\"" + sResponseID + "_on\" style=\"display: none;\">";
                    responseInput += "&nbsp;&nbsp;" + responseText + "</label>";
                    responseInput += "</li>";

                    if (responseOption.OtherOption)
                    {
                        //let's check if the is a paramter
                        //if we replaced it, then this is to keep it from erroing out
                        if (!string.IsNullOrEmpty(otherOptionVerbatim))
                        {
                            responseInput += "<input type=\"hidden\" name=\"" + sResponseNameOther + "\" value=\"" + otherOptionVerbatim + "\">";
                        }
                        else
                        {
                            string enterOtherText = project.GetMessage(72, this.SurveyQuestionID, usersurvey.SurveyLanguage);
                            responseInput += "<li class=\"response-option pointer\" id=\"" + sResponseID + "_verbatim_li\" style=\"display: none;\">";
                            responseInput += "         <input class='form-control' name=\"" + sResponseNameOther + "\" type=\"text\" id=\"" + sResponseID + "_verbatim\" maxlength=\"250\" placeholder=\"" + enterOtherText + "\"/>";
                            responseInput += "</li>";
                        }
                    }
                    this.ResponseList[responseCounter].WriteText = responseInput;
                    #endregion

                    //*************************************************************************//
                    // now let's build the entry for matrix responseInput
                    //*************************************************************************//
                    #region
                    if ((this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_MATRIX) || (this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_RANKER))
                    {
                        this.ResponseList[responseCounter].MatrixWriteText = responseText;
                    }
                    else
                    {
                        string matrixResponseID = sResponseID + "_matrix";
                        string matrixResponseName = sResponseName + "_matrix";
                        string matrixResponseNameOther = sResponseNameOther + "_matrix";

                        //reset the responseInput value for the matrix
                        responseInput = "";
                        responseInput += "<ul class=\"ChoiceStructure\">";
                        responseInput += "<li class=\"response-option-matrix pointer\" onClick=\"toggleInputBoxes('" + inputBoxType + "', " + this.SurveyQuestionID + ",'" + sResponseID + "',0,'" + noneOtherOption + "');\">";
                        responseInput += "<label class=\"response-option-matrix-label\" for=id=\"" + matrixResponseID + "\">";
                        responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + offImage + "\" id=\"" + matrixResponseID + "_off\">";
                        responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + onImage + "\" id=\"" + matrixResponseID + "_on\" style=\"display: none;\">";
                        responseInput += "</label>";
                        responseInput += "</li>";
                        responseInput += "</ul>";
                        if (responseOption.OtherOption)
                        {
                            //if we replaced it, then this is to keep it from erroing out
                            if (!string.IsNullOrEmpty(otherOptionVerbatim))
                            {
                                responseInput += "<input type=\"hidden\" name=\"" + matrixResponseNameOther + "\" value=\"" + otherOptionVerbatim + "\">";
                            }
                            else
                            {
                                responseInput += "<li class=\"response-option-matrix pointer\" id=\"" + matrixResponseID + "_verbatim_li\" style=\"display: none;\">";
                                responseInput += "         <input class='form-control' name=\"" + matrixResponseNameOther + "\" type=\"text\" id=\"" + matrixResponseID + "_verbatim\" maxlength=\"250\" placeholder=\"Enter Other\"/>";
                                responseInput += "</li>";
                            }

                        }
                        this.ResponseList[responseCounter].MatrixWriteText = responseInput;
                    }

                    #endregion

                    #endregion
                }//showresponse 


            }
        }
        public void BuildResponseListCheckAudio()
        {

            this.ResponseList = new CMM.ResponseList[9];

            for (int counter = 0; counter < this.ResponseList.Length; counter++)
            {
                CMM.ResponseList tempItem = new ResponseList();
                int tempValue = counter + 1;

                tempItem.SurveyQuestionID = this.SurveyQuestionID;
                tempItem.SurveyQuestionResponseID = 0;
                tempItem.OptionValue = tempValue.ToString();
                tempItem.EnglishOptionText = tempValue.ToString();
                tempItem.SpanishOptionText = tempValue.ToString();
                tempItem.WriteText = tempValue.ToString();
                tempItem.ShowResponse = true;

                this.ResponseList[counter] = tempItem;
            }

        }
        public string BuildResponseSectionFocusGroup_2025(UserSurvey userSurvey, Project project, int nWritingQuestionNumber, ref bool questionAnswered, bool mediaIntervalQuestion = false, string tempViewStatus = "", int userTypeID = 0)
        {
            if (userTypeID == 0)
            {
                userTypeID = FocusGroupPlatform.GetUserType_2024();
            }

            switch (userTypeID)
            {
                case FocusGroupPlatform.USER_TYPE_BLOGGER:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH:
                case FocusGroupPlatform.USER_TYPE_WALKTHROUGH_AUDIT:

                    break;
                default:
                    questionAnswered = true;

                    if (!string.IsNullOrEmpty(this.MediaStopIntervals))
                    {
                        return "";
                    }
                    string buildChart = "";  //BuildResponseSectionChart_2025(this);
                    return buildChart;           
            }

            //otherwise they are a particaipant
            //get the ussurvey data if we don't already have it
            if (userSurvey.Data == null)
            {
                userSurvey.LoadSurveyData();
            }
            else
            {
                if (userSurvey.Data.Length == 0)
                {
                    userSurvey.LoadSurveyData();
                }
            }

            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_PROMPT_PAGE:
                    questionAnswered = true;
                    return BuildResponseSection(userSurvey, project, nWritingQuestionNumber, mediaIntervalQuestion);
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                    #region
                    //get heatMapDAta
                    HeatMap[] heatMapDataList = HeatMap.ListByUserSurvey(this.SurveyQuestionID, userSurvey.UserSurveyID);

                    for (int heatMapCounter = 0; heatMapCounter < heatMapDataList.Length; heatMapCounter++)
                    {
                        HeatMap heatMapData = heatMapDataList[heatMapCounter];
                        int validTimeLoc = this.Param_PlayLength - 5;
                        if (heatMapData.TimeLoc > validTimeLoc)
                        {
                            questionAnswered = true;
                            break;
                        }
                    }
                    //make sure they played te whole video  
                    return "";
                    #endregion
            }
            int dataID = userSurvey.GetDataID(this.SurveyQuestionID);

            //if we don't have data, then get the normal
            if ((dataID == 0))
            {
                questionAnswered = false;
                if (!this.FocusGroupDirectPost)
                {
                    if ((string.IsNullOrEmpty(this.MediaStopIntervals)) || (mediaIntervalQuestion))
                    {
                        string responseSection = BuildResponseSection(userSurvey, project, nWritingQuestionNumber, mediaIntervalQuestion);
                        return responseSection;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    if (this.FocusGroupRequiredPost)
                    {
                        questionAnswered = false;
                        return "";
                    }
                    else
                    {
                        questionAnswered = true;
                        return "";
                    }

                }

            }
            userSurvey.SurveyQuestion = project.SurveyQuestions;

            //otherwise get the answer            
            string userData = userSurvey.GetData(project, this.SurveyQuestionID);

            if (string.IsNullOrEmpty(userData))
            {
                questionAnswered = false;
                return "";
            }
            else
            {
                questionAnswered = true;
                if (!string.IsNullOrEmpty(this.MediaStopIntervals))
                {
                    return "";
                }

                string buildChart = ""; // BuildResponseSectionChart_2025(this);
                return buildChart;
            }



        }


        public static string MatrixQuickBuild(int surveyQuestionID, string questionLabel, string startWithValue, string englishOptions, string spanishOptions)
        {
            string[] englishArray = Functions.Split(englishOptions, "line");
            string[] spanishArray = Functions.Split(spanishOptions, "line");
            int englishCount = 0;
            int spanishCount = 0;
            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            string incrementType = "";
            int tempOrderCounter = 0;

            //ERROR CHECK
            #region
            if (incrementType != "PIPE")
            {
                if (string.IsNullOrEmpty(questionLabel))
                {
                    return CMM.JSON.jsonWrite(false, "You Need to Enter A Question Label");
                }

                if (string.IsNullOrEmpty(startWithValue))
                {
                    return CMM.JSON.jsonWrite(false, "You Need to Enter A Start With Value");
                }
            }

            //let's see how many actual english options we have
            for (int counter = 0; counter < englishArray.Length; counter++)
            {
                string englishValue = Functions.cmm_cstr(englishArray[counter]);
                if (!string.IsNullOrEmpty(englishValue))
                {
                    englishCount++;
                }                    
            }
            for (int counter = 0; counter < spanishArray.Length; counter++)
            {
                string spanishValue = Functions.cmm_cstr(spanishArray[counter]);
                if (!string.IsNullOrEmpty(spanishValue))
                {
                    spanishCount++;
                }
            }

            if ((englishCount == 0) && (spanishCount == 0))
            {
                return CMM.JSON.jsonWrite(false, "You've include no English/Spanish Options");
            }

            if ((englishCount > 0) && (spanishCount > 0))
            {
                if (englishCount != spanishCount)
                {
                    return CMM.JSON.jsonWrite(false, "You don't have the same number of options for English and Spanish");
                }
            }
            #endregion

            //if we don't have any english, then we are going to use spanish for both English and Spanis
            if (englishCount == 0)
            {
                englishArray = spanishArray;
                englishCount = spanishCount;
            }

            if (incrementType != "PIPE")
            {

                //let's get teh increment type
                if (!Functions.cmm_isNumeric(startWithValue))
                {
                    incrementType = "Alpha";
                }
                else
                {
                    if (startWithValue.Length >= 2)
                    {
                        incrementType = "Numeric2"; //thi is like _01
                    }
                    else
                    {
                        incrementType = "Numeric1"; //thi is like _1
                    }
                }

                //looks like we are good so let's loop through
                string nextInterval = startWithValue;
                for (int counter = 0; counter < englishArray.Length; counter++)
                {
                    string englishTest = englishArray[counter];
                    string spanishText = "";

                    if (spanishCount > 0)
                    {
                        spanishText = spanishArray[counter];
                    }

                    if (!string.IsNullOrEmpty(englishTest))
                    {
                        tempOrderCounter++;
                        CMM.SurveyQuestion newSurveyQuestion = new SurveyQuestion();
                        newSurveyQuestion.ProjectID = surveyQuestion.ProjectID;
                        newSurveyQuestion.Add(newSurveyQuestion.ProjectID);
                        newSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_RESPONSELIST);
                        newSurveyQuestion.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                        newSurveyQuestion.Update("TempShowOrder", tempOrderCounter);

                        string storeQuestion = questionLabel + "_" + nextInterval;
                        newSurveyQuestion.Update("StoreQuestion", storeQuestion);

                        //let's build the next interval
                        nextInterval = GetIncrementValue(incrementType, nextInterval, "");


                        newSurveyQuestion.Update("EnglishText", englishTest);
                        newSurveyQuestion.Update("SpanishText", spanishText);
                    }
                }
            }
            else
            {
                for (int counter = 0; counter < englishArray.Length; counter++)
                {
                    string englishText = englishArray[counter];
                    string spanishText = "";
                    string[] arrayEnglishText = Functions.Split(englishText, "|");
                    string[] arraySpanishText = null;

                    if (spanishCount > 0)
                    {
                        spanishText = spanishArray[counter];
                        arraySpanishText = Functions.Split(spanishText, "|");
                    }

                    if (arrayEnglishText.Length == 2)
                    {
                        if (!string.IsNullOrEmpty(arrayEnglishText[1]))
                        {
                            string writeEnglishText = Functions.cmm_cstr(arrayEnglishText[1]);
                            string writeSpanishText = "";
                            string storeQuestion = Functions.cmm_cstr(arrayEnglishText[1]);

                            if (arraySpanishText != null)
                            {
                                writeSpanishText = Functions.cmm_cstr(arraySpanishText[1]);
                            }

                            tempOrderCounter++;
                            CMM.SurveyQuestion newSurveyQuestion = new SurveyQuestion();
                            newSurveyQuestion.ProjectID = surveyQuestion.ProjectID;
                            newSurveyQuestion.Add(newSurveyQuestion.ProjectID);
                            newSurveyQuestion.Update("SurveyQuestionTypeID", Globals.QUESTIONTYPE_RESPONSELIST);
                            newSurveyQuestion.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                            newSurveyQuestion.Update("TempShowOrder", tempOrderCounter);
                            newSurveyQuestion.Update("StoreQuestion", storeQuestion);
                            newSurveyQuestion.Update("EnglishText", writeEnglishText);
                            newSurveyQuestion.Update("SpanishText", writeSpanishText);
                        }
                    }
                }
            }


            //all done, reorder
            SurveyQuestion.ReOrder(surveyQuestion.ProjectID);

            return CMM.JSON.jsonWrite(true, surveyQuestionID.ToString());

        }

        public static string MatrixQuickBuildTempFolder(int surveyQuestionID = 0, bool cleanFolder = false)
        {
            //get the folder struictyure
            string folder = Globals.TemporaryProcessingPath();
            folder += "survey-question-temp\\";
            Functions.DirectoryCreate(folder);

            if (cleanFolder)
            {
                Functions.RemoveDirectory(folder, true);
                Functions.DirectoryCreate(folder);
            }

            folder += surveyQuestionID + "\\";
            Functions.DirectoryCreate(folder);


            return folder;

        }
        public static string MatrixQuickBuildUploadFile(int surveyQuestionID = 0)
        {
            if (surveyQuestionID == 0)
            {
                surveyQuestionID = CMM.Functions.FormDataNumber("SurveyQuestionID");
            }

            if (surveyQuestionID == 0)
            {
                return "";
            }

            string folder = MatrixQuickBuildTempFolder(surveyQuestionID, true);



            int iUploadedCnt = 0;

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = folder;
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                  
                    string fullPath = sPath + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        iUploadedCnt++;

                       FileInfo fileInfo = new FileInfo(fullPath);
                        if (fileInfo.Extension == ".xlsx")
                        {
                            CMM.CMMExcel.ConvertXLSXtoCSV(fullPath);

                            //remove the new path
                            Functions.FileRemove(fullPath);
                        }
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return "success";
            }
            else
            {
                return "failed";
            }

        }

        public static string MatrixQuickBuildGetFileText(int surveyQuestionID)
        {
            string folder = MatrixQuickBuildTempFolder(surveyQuestionID, false);
            string fileName = Functions.GetFileNameFromDirectory(folder);
            string optionList = "";

            if (string.IsNullOrEmpty(fileName))
            {
                return "NO FILE";
            }

            try
            {
                using (StreamReader parser = new StreamReader(fileName))
                {
                    for (int lineCounter = 0; lineCounter < 5000; lineCounter++)
                    {
                        string lineData = parser.ReadLine();

                        if (!string.IsNullOrEmpty(lineData))
                        {
                            optionList += lineData + "\r";
                        }
                    }
                }
            }
            catch
            {
                return "File Error";

            }

            return optionList;

        }
        public string BuildResponseList(UserSurvey usersurvey, Project project)
        {

            string writeResponseList = "";
            string[] arrResponseList = new string[5];
            int nResponsesPerColumn = 0;
            int nNumShowOptions = 0;
            int nCurrentColumn = 1;
            int nNumItemsInColumn = 0;

            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);



            //load the response list if it's not loaded
            if (this.ResponseList == null)
            {
                switch (this.SurveyQuestionTypeID)
                {
                    case Globals.QUESTIONTYPE_EVPP_LIST:
                        CMM.Personnel[] evppList = CMM.Personnel.ListByJobTitle("EVPP");
                        this.ResponseList = new ResponseList[evppList.Length];
                        for (int counter = 0; counter < evppList.Length; counter++)
                        {
                            CMM.Personnel personnel = evppList[counter];
                            this.ResponseList[counter] = new ResponseList();
                            this.ResponseList[counter].OptionValue = personnel.PersonnelID.ToString();
                            this.ResponseList[counter].EnglishOptionText = personnel.Name;
                            this.ResponseList[counter].ShowResponse = true;
                            this.ResponseList[counter].WriteText = this.ResponseList[counter].EnglishOptionText;
                            this.ResponseListSearchType = CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST;
                        }
                        break;
                    case Globals.QUESTIONTYPE_SVPP_LIST:
                        CMM.Personnel[] svppList = CMM.Personnel.ListByJobTitle("SVPP");
                        this.ResponseList = new ResponseList[svppList.Length];
                        for (int counter = 0; counter < svppList.Length; counter++)
                        {
                            CMM.Personnel personnel = svppList[counter];
                            this.ResponseList[counter] = new ResponseList();
                            this.ResponseList[counter].OptionValue = personnel.PersonnelID.ToString();
                            this.ResponseList[counter].EnglishOptionText = personnel.Name;
                            this.ResponseList[counter].ShowResponse = true;
                            this.ResponseList[counter].WriteText = this.ResponseList[counter].EnglishOptionText;
                            this.ResponseListSearchType = CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST;
                        }
                        break;
                    default:
                        if (this.SearchMarketRoster)
                        {
                            this.GetResponseList(0, usersurvey);
                        }
                        else
                        {
                            this.ResponseList = project.GetResponseList(this.SurveyQuestionID);
                        }
                        break;
                }
            }
            int numOptions = this.ResponseList.Length;

            //if for some reason the number of columns = 0 then we want it to be 1
            if (this.Param_NumColumns == 0)
            {
                this.Param_NumColumns = 1;
            }

            //Need to compute how many OPTIONS are actually going to be shown
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                if (this.ResponseList[responseCounter].ShowResponse)
                {
                    nNumShowOptions++;
                }
            }

            //if we ahve more than 15 we automatically go to 3
            if ((nNumShowOptions > 15) && (this.Param_NumColumns == 1))
            {
                this.Param_NumColumns = 3;
            }

            //if it's search then set columns
            switch (this.ResponseListSearchType)
            {
                case CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST:
                    break;
                case CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD:
                case CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD:
                    this.Param_NumColumns = 1;
                    break;
            }

            //This will get how many responses we have for each column
            nResponsesPerColumn = Functions.cmm_cint(Math.Round(Functions.cmm_divide(nNumShowOptions, this.Param_NumColumns)));

            //if the NumColumns and NumPerColumn don't equal the amount of options to show then add one more item to the column
            //first column will have the most, then the second, etc
            if ((nResponsesPerColumn * this.Param_NumColumns) != nNumShowOptions)
            {
                nResponsesPerColumn++;
            }

            //now loop through each response
            for (int responseCounter = 0; responseCounter < this.ResponseList.Length; responseCounter++)
            {
                ResponseList responseOption = new ResponseList();
                responseOption = this.ResponseList[responseCounter];

                //If we actually want to show the response
                if (responseOption.ShowResponse | responseOption.Answered)
                {
                    //track how many records are in the current column
                    nNumItemsInColumn++;

                    //if we have hit the max items in the column, then 
                    //goto next column (reset values)
                    if (nNumItemsInColumn > nResponsesPerColumn)
                    {
                        nCurrentColumn++;
                        nNumItemsInColumn = 1;
                    }

                    // Return the custom markup for foundation so we have no callback crap to sort thtough.
                    arrResponseList[nCurrentColumn] += responseOption.WriteText;
                }
            }

            writeResponseList += "<div class=\"container-fluid\">";
            writeResponseList += "  <div class=\"row\">";

            switch (this.Param_NumColumns)
            {
                case 1:
                    #region
                    if (this.ResponseListSearchType != CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST)
                    {
                        writeResponseList += "<div class=\"col-12\">";
                        writeResponseList += "     <ul class=\"ChoiceStructure\" id=\"SelectedResponseList\">";
                        writeResponseList += "     </ul>";
                        writeResponseList += "</div>";
                    }

                    writeResponseList += "<div class=\"col-12\">";
                    writeResponseList += "     <ul class=\"ChoiceStructure\" id=\"AvailableResponseList\">";
                    writeResponseList += "          <li class=\"response-option\"></li>";
                    writeResponseList += arrResponseList[1];
                    writeResponseList += "     </ul>";
                    writeResponseList += "</div>";
                    break;
                #endregion
                case 2:
                    #region
                    if (this.ForceColumnNumber)
                    {
                        for (int counter = 1; counter <= 2; counter++)
                        {
                            writeResponseList += "<div class=\"col-6\">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }
                    else
                    {
                        for (int counter = 1; counter <= 2; counter++)
                        {
                            writeResponseList += "<div class=\"col-12 col-lg-6 \">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }

                    break;
                #endregion
                case 3:
                    #region
                    if (this.ForceColumnNumber)
                    {
                        for (int counter = 1; counter <= 3; counter++)
                        {
                            writeResponseList += "<div class=\"col-4\">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }
                    else
                    {
                        for (int counter = 1; counter <= 3; counter++)
                        {
                            writeResponseList += "<div class=\"col-12 col-lg-4 \">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }

                    break;
                #endregion
                case 4:
                    #region
                    if (this.ForceColumnNumber)
                    {
                        for (int counter = 1; counter <= 4; counter++)
                        {
                            writeResponseList += "<div class=\"col--3 \">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }
                    else
                    {
                        for (int counter = 1; counter <= 4; counter++)
                        {
                            writeResponseList += "<div class=\"col-12 col-lg-3 \">";
                            writeResponseList += "     <ul class=\"ChoiceStructure\">";
                            writeResponseList += "          <li class=\"response-option\"></li>";
                            writeResponseList += arrResponseList[counter];
                            writeResponseList += "     </ul>";
                            writeResponseList += "</div>";
                        }
                    }

                    break;
                    #endregion                  
            }

            writeResponseList += "  </div>"; //row
            writeResponseList += "</div>"; //conatiner fuler

            return writeResponseList;
        }
        public string BuildResponseSection(UserSurvey usersurvey, Project project, int nWritingQuestionNumber, bool heatMapIntervals = false)
        {
            //this is called from teh project.aspx page
            bool verbatimOptions = false;
            string responseSection = "";
            string sInputBoxType = "";
            string sAutoFocus = "";
            string boxSize = "";
            string additionalClass = "";
            string inputPattern = "";


            //ge the quesiton list
            if (usersurvey.SurveyQuestion == null)
            {
                usersurvey.SurveyQuestion = project.SurveyQuestions;
            }

            //get the survey question tgype
            CMM.SurveyQuestionType surveyQuestionType = this.SurveyQuestionType;

            if (surveyQuestionType.QuestionTypeID == CMM.Globals.QUESTIONTYPE_CHECK_AUDIO)
            {
                this.ForceColumnNumber = true;
                this.Param_NumColumns = 3;
                responseSection = this.BuildResponseList(usersurvey, project);
            }

            //if there is a response list, load it
            if (surveyQuestionType.HasResponseList)
            {
                responseSection = this.BuildResponseList(usersurvey, project);
            }

            //if there are media options, load it
            if ((surveyQuestionType.ShowMediaOptions) || (surveyQuestionType.ShowMediaImageOptions))
            {
                this.MediaFile = Media.SurveyMediaFilePath(project.ProjectID, usersurvey.UserSurveyID, this.Param_Filename);
            }

            //for those that don't have a Response List or special Response List Optionsd
            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_CHECK_AUDIO: //13
                    #region
                    this.Param_NumColumns = 3;
                    this.ForceColumnNumber = true;
                    break;
                #endregion
                case Globals.QUESTIONTYPE_FG_SCREEN_NAME:
                    #region
                    CMM.ScreenNames[] screenNames = null;

                    //get the mod user survey guide
                    UserSurvey modUserSurvey = new UserSurvey(usersurvey.MODGuideUserSurveyID);

                    Project projectScreenName = new Project(modUserSurvey.ProjectID);
                    SalesOrder salesOrderScreenName = new SalesOrder(projectScreenName.SalesOrderID);
                    screenNames = CMM.ScreenNames.List(salesOrderScreenName.ScreenNameGroupID, modUserSurvey.ProjectID);
                    int userSex = CMM.Functions.cmm_cint(usersurvey.GetData(project, "SEX"));

                    for (int counter = 0; counter < screenNames.Length; counter++)
                    {
                        CMM.ScreenNames screenName = screenNames[counter];
                        screenName.ValidRecord = false;

                        if (screenName.ScreenNameAvailable)
                        {
                            if ((screenName.ScreenGender == 3) || (screenName.ScreenGender == userSex))
                            {
                                screenName.ValidRecord = true;
                            }
                        }
                    }

                    //get valid screen names
                    screenNames = Array.FindAll(screenNames, x => x.ValidRecord == true);

                    responseSection = "<br>";
                    responseSection += "<div class=\"row\">";
                    responseSection += "     <div class=\"col-12 col-xl-4 offset-xl-4 text-center\">";
                    responseSection += "          <input type=\"text\" class=\"form-control\" id=\"ResponseListSearchValue\" placeholder=\"Search For Screen Name\" onKeyUp=\"searchResponseList('partial', 'yes');\">";
                 //   responseSection += "<br>";
                   // responseSection += "          <button type=\"button\" class=\"btn btn-rfm\" onClick=\"screenNameSearch('reset');\">Search Screen Names</button>";
                    responseSection += "     </div>";
                    responseSection += "</div>";
                    responseSection += "<br>";
                    responseSection += "     <div class=\"row\">";
                    responseSection += "          <div class=\"col-12\">";
                    responseSection += "               <ul class=\"ChoiceStructure\" id=\"SelectedResponseList\">";
                    responseSection += "               </ul>";
                    responseSection += "          </div>";
                    responseSection += "     </div>";
                    responseSection += "     <div class=\"row\">";
                    responseSection += "          <div class=\"col-12\">";
                    responseSection += "               <ul class=\"ChoiceStructure\" id=\"AvailableResponseList\">";


                    //*************************************************************************//
                    //now loop through every response and build the text for each response
                    //*************************************************************************//
                    for (int screenNameCounter = 0; screenNameCounter <screenNames.Length; screenNameCounter++)
                    {
                        //get the screen name
                        ScreenNames screenName = screenNames[screenNameCounter];


                        //*************************************************************************//
                        //If we actually want to show the response
                        //*************************************************************************//
                        #region                    
                        string responseInput = "";
                        string noneOtherOption = "";
                        string noneOtherOptionClass = "";
                        string otherOptionVerbatim = "";
                        string searchValues = "";
                        string responseDisplay = "";
                        bool searchableResponse = false;
                        string responseText = "";

                        //*************************************************************************//
                        //get the language text
                        //*************************************************************************//
                        responseText = screenName.ScreenName;

                        //*************************************************************************//
                        // Set the names and id's as var for readability
                        //*************************************************************************//
                        #region
                        string sResponseID = "sqid_" + this.SurveyQuestionID + "_sqrid_" + screenName.ScreenNameID;
                        string sResponseName = "sqid_" + this.SurveyQuestionID + "_answer";
                        #endregion

                        //*************************************************************************//
                        //if we are doing a search type
                        //*************************************************************************//
                        #region
                        //Add options
                        searchValues = screenName.ScreenName;

                        //set to default to hide
                        responseDisplay = " style=\"display: ;\"";

                        searchableResponse = true;


                        #endregion

                        //*************************************************************************//
                        //let's build a standard response list
                        //*************************************************************************//
                        #region         
                        string inputBoxType = "radio";
                        string onImage1 = "survey-radio-on.png";
                        string offImage1 = "survey-radio-off.png";
                        string brandFolder1 = project.GetBrandingFolderName();

                        responseInput += "<li class=\"response-option pointer \" id=\"" + sResponseID + "_li\" onClick=\"toggleInputBoxes('" + inputBoxType + "', " + this.SurveyQuestionID + ",'" + sResponseID + "',0,'" + noneOtherOption + "'," + CMM.Functions.CBoolToNumber(searchableResponse) + ");\"" + responseDisplay + " data-keywords=\"" + searchValues + "\"> ";
                        responseInput += "<label class=\"response-option-label\" for=id=\"" + sResponseID + "\">";
                        responseInput += "<input class=\"option_" + this.SurveyQuestionID + noneOtherOptionClass + "\" type=\"" + inputBoxType + "\" name=\"" + sResponseName + "\" id=\"" + sResponseID + "\" value=\"" + screenName.ScreenNameID + "\" style=\"display: none;\">";
                        responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder1 + offImage1 + "\" id=\"" + sResponseID + "_off\">";
                        responseInput += "<img src=\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder1 + onImage1 + "\" id=\"" + sResponseID + "_on\" style=\"display: none;\">";
                        responseInput += "&nbsp;&nbsp;" + responseText + "</label>";
                        responseInput += "</li>";

                        #endregion

                        responseSection += responseInput;
                        //*************************************************************************//
                        #endregion
                    }


                    responseSection += "               </ul>";
                    responseSection += "          </div>";
                    responseSection += "     </div>";
                    break;
                #endregion
                case Globals.QUESTIONTYPE_FINISHED: //7
                    #region
                    usersurvey.FinishedProcess(project);

                    //find out if we want to redirect based on this question
                    switch (this.Param_RedirectFinalStatus)
                    {
                        case true:
                            usersurvey.Update("FinalStatusRedirect", 1);
                            SurveyPanel.Redirect(project, usersurvey, this.SurveyQuestionID);
                            break;
                        case false:
                            usersurvey.Update("FinalStatusRedirect", 0);
                            usersurvey.Update("ShowDoneButton", 1);
                            break;
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_PROCESS_FINALSTATUS: //29
                    #region
                    usersurvey.Update("FinalStatusRedirect", 1);
                    SurveyPanel.Redirect(project, usersurvey, this.SurveyQuestionID);
                    break;
                #endregion
                case Globals.QUESTIONTYPE_STAR_RATING:
                    #region
                    int numOptions = this.Param_MaxValue;
                    string onImage = "star_on.png";
                    string offImage = "star_off.png";
                    string brandFolder = project.GetBrandingFolderName();

                    for (int counter = 1; counter <= numOptions; counter++)
                    {
                        string sResponseID = "sqid_" + this.SurveyQuestionID + "_sqrid_" + counter;
                        string sResponseName = "sqid_" + this.SurveyQuestionID + "_answer";

                        string onClick = " onClick=\"toggleInputBoxes('star', " + this.SurveyQuestionID + ",'" + sResponseID + "', " + counter + ")\"";
                        responseSection += "<input class=\"option_" + this.SurveyQuestionID + "\" type=\"checkbox\" name=\"" + sResponseName + "\" id=\"" + sResponseID + "\" value=\"" + counter + "\" style=\"display: none;\">";
                        responseSection += "<img class=\"star-image\" " + onClick + " src =\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + offImage + "\" id=\"" + sResponseID + "_off\">";
                        responseSection += "<img class=\"star-image\" " + onClick + " src =\"" + CMM.Functions.WebsiteRootLocation() + "images/" + brandFolder + onImage + "\" id=\"" + sResponseID + "_on\" style=\"display: none;\">";
                    }
                    #endregion
                    break;
               
                /*******************************/
                /* Verbatim options*/
                /*******************************/
                case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                    #region
                    //these are text are boxes
                    //default
                    this.Param_NumColumns = 250;
                    verbatimOptions = true;
                    sInputBoxType = "text";
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_VERBATIM_NAME:
                    #region
                    //default
                    this.Param_NumColumns = 250;
                    verbatimOptions = true;
                    sInputBoxType = "text";
                    boxSize = "medium";
                    break;
                #endregion
                case Globals.QUESTIONTYPE_VERBATIM_AGE:
                case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                    #region                                     
                    verbatimOptions = true;
                    this.Param_NumColumns = 5;
                    this.Param_NumRows = 1;

                    sInputBoxType = "number";
                    inputPattern = " pattern=\"[0-9]*\"";
                    boxSize = "small";
                    additionalClass = "text-center";
                    break;
                #endregion
                case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                    #region
                    verbatimOptions = true;
                    sInputBoxType = "email";
                    boxSize = "medium";
                    this.Param_NumColumns = 100;
                    break;
                #endregion
               
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
              
                    #region
                    //intervals don't have a response section
                    responseSection = "";
                    break;
                    #endregion


            }

            //if we have verbatim options then we want to right them out
            if (verbatimOptions)
            {
                //make sure the response section blanked out
                responseSection = "";

                //make sure have at least one row
                if (this.Param_NumRows == 0)
                {
                    this.Param_NumRows = 1;
                    this.Update("Param_NumRows", this.Param_NumRows);
                }

                if (this.Param_NumRows > 1)
                {

                    switch (boxSize)
                    {
                        case "small":
                            responseSection += "<div class=\"col-12 col-xl-3\">";
                            break;
                        case "medium":
                            responseSection += "<div class=\"col-12 col-xl-6\">";
                            break;
                    }

                    for (int optionCounter = 0; optionCounter < this.Param_VerbatimOptions; optionCounter++)
                    {
                        responseSection += "<div class=\"form-group\">";
                        responseSection += "<textarea onKeyUp=\"disableNextButtonVerbatim('sqid_" + this.SurveyQuestionID + "_sqrid_verbatim" + optionCounter + "');\" class=\"form-control\" name=\"sqid_" + this.SurveyQuestionID + "_answer\" rows=\"" + this.Param_NumRows + "\" ";
                        responseSection += "id=\"sqid_" + this.SurveyQuestionID + "_sqrid_verbatim" + optionCounter + "\"" + sAutoFocus + "> ";
                        responseSection += "</textarea>";
                        responseSection += "</div><br>";
                        //this will turn off the autofocus on the other options						
                        sAutoFocus = "";
                    }
                    responseSection += "</div>";
                }
                else
                {
                    for (int optionCounter = 0; optionCounter < this.Param_VerbatimOptions; optionCounter++)
                    {

                        responseSection += "<div class=\"form-group\">";

                        switch (boxSize)
                        {
                            case "small":
                                responseSection += "<div class=\"col-12 col-xl-3\">";
                                break;
                            case "medium":
                                responseSection += "<div class=\"col-12 col-xl-6\">";
                                break;
                            default:
                                responseSection += "<div class=\"col-12\">";

                                break;
                        }

                        string responseID = "sqid_" + this.SurveyQuestionID + "_sqrid_verbatim" + optionCounter;
                        responseSection += "<input onKeyUp=\"disableNextButtonVerbatim('" + responseID + "');\"" + inputPattern + " class='form-control " + additionalClass + "' name=\"sqid_" + this.SurveyQuestionID + "_answer\" type=\"" + sInputBoxType + "\" id=\"" + responseID + "\" size=\"";
                        responseSection += (this.Param_NumColumns + 2) + "\" maxlength=\"" + this.Param_NumColumns + "\"/>";
                        responseSection += "</div></div>";
                        responseSection += "<script>setFocus('" + responseID + "');</script>";
                    }
                }
            }

            return responseSection;
        }
        public static string DION_DELETE_BuildResponseSectionChart_2025(SurveyQuestion surveyQuestion)
        {
            /* no longer need */
            SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
            bool doPieChart = false;
            bool doBarChart = false;
            bool showChartOption = true;
            int optionCounter = 0;
            string chartText = "";
            CMM.UserSurvey userSurvey = new UserSurvey();
            string viewRoomStatus = "";
            int completeTotalSample = 0;
            CMM.UserSurvey[] userSurveyList = null;
            CMM.Project project = null;


            //if it doesn't have a response list, then we don't want to show anything
            if (!questionType.HasResponseList)
            {
                return "";
            }

            //load the project
            project = new CMM.Project(surveyQuestion.ProjectID);

            //get the response list and initialize
            #region
            //get the response list, if we don't already have it
            if (surveyQuestion.ResponseList == null)
            {
                surveyQuestion.GetResponseList();
            }
            
            //reset all the sample size for each response item
            for (int counter = 0; counter < surveyQuestion.ResponseList.Length; counter++)
            {
                ResponseList responseItem = surveyQuestion.ResponseList[counter];
                responseItem.ActualSample = 0;
            }
            #endregion
           
            //get a list of all the data for the question
            UserSurveyData[] userSurveyDataList = surveyQuestion.GetFGPData();

            //load all the user survey records for the project and then assign to an easier to use variables
            project.LoadUserSurveyRecords();
            userSurveyList = project.UserSurvey;

            //get the view room status
           // viewRoomStatus = FocusGroupPlatform.GetSurveyRoomViewID_2024();   
            //dion FocusGroupPlatform.GetRoomViewStatus(surveyQuestion.ProjectID);

            //if it's a blogger, then do some specific stuff
            if (FocusGroupPlatform.IsBlogger_2024())
            {
                //get the ID, and load the user survey record
                int userSurveyID = FocusGroupPlatform.GetUserSurveyID_2024();
                userSurvey = new UserSurvey(userSurveyID);


                showChartOption = false;
                if ((surveyQuestion.Param_MaxResponses > 1) || (surveyQuestion.Param_MaxResponses == 0))
                {
                    doBarChart = true;
                }

                if ((surveyQuestion.Param_MaxResponses == 1))
                {
                    doPieChart = true;
                }

            }
            
            //loop throug all the data, find out if it's the proper room, and computer
            //numer of record
            for (int counter = 0; counter < userSurveyDataList.Length; counter++)
            {
                bool showRoom = false;
                UserSurveyData dataRecord = userSurveyDataList[counter];

                //find the record from the master user survey list
                UserSurvey tempUserSurvey = UserSurvey.Find(userSurveyList, dataRecord.UserSurveyID);

                //only if we found the record do we progress
                if (tempUserSurvey.UserSurveyID > 0)
                {
                    //check if that user survey is in the proper room
                    showRoom = CMM.FocusGroupPlatform.ShowRoom(tempUserSurvey.RoomID, viewRoomStatus);
                   
                    //if it's the right room, then loop through the response list
                    //and increment the counter
                    if (showRoom)
                    {
                        for (int responseCounter = 0; responseCounter < surveyQuestion.ResponseList.Length; responseCounter++)
                        {
                            ResponseList responseItem = surveyQuestion.ResponseList[responseCounter];
                            if (Functions.cmm_findValue(responseItem.OptionValue, dataRecord.Answer))
                            {
                                responseItem.ActualSample++;
                                completeTotalSample++;
                            }
                        }
                    }
                }
            }

           
            if (showChartOption)
            {
                chartText += "<div id=\"table-chart-" + surveyQuestion.SurveyQuestionID + "\" class=\"table-responsive\">";
                chartText += "  <table class=\"table table-bordered table-fgp\">";
                chartText += "      <thead class=\"thead-fgp\">"; 
                chartText += "           <tr>";
                chartText += "                <th>Response</th>";
                chartText += "                <th class=\"text-center\">#</th>";
                chartText += "                <th class=\"text-center\">%</th>";
                chartText += "           </tr>";
                chartText += "      </thead>";
                chartText += "      <tbody>";

                //reset all the values
                for (int counter = 0; counter < surveyQuestion.ResponseList.Length; counter++)
                {
                    ResponseList responseItem = surveyQuestion.ResponseList[counter];
                    string responseText = "";
                    switch (userSurvey.SurveyLanguage)
                    {
                        case CMM.Globals.LANGUAGE_SPANISH:
                            if (!string.IsNullOrEmpty(responseItem.SpanishOptionText))
                            {
                                responseText = responseItem.SpanishOptionText;
                            }
                            break;
                    }
                    if (string.IsNullOrEmpty(responseText))
                    {
                        responseText = responseItem.EnglishOptionText;
                    }
                    chartText += "      <tr>";
                    chartText += "          <td>" + responseItem.OptionValue + ": " + responseText + "</td>";
                    chartText += "          <td class=\"text-center\">" + responseItem.ActualSample + "</td>";
                    chartText += "          <td class=\"text-center\">" + CMM.Functions.cmm_percentage(CMM.Functions.cmm_divide(responseItem.ActualSample, completeTotalSample), 2) + "</td>";
                    chartText += "      </tr>";
                }

                //ccreate the footer
                chartText += "      </tbody>";
                chartText += "      <tfoot>";
                chartText += "          <tr>";
                chartText += "              <td>Totals</td>";
                chartText += "              <td class=\"text-center\">" + completeTotalSample + "</td>";
                chartText += "              <td class=\"text-center\"></td>";
                chartText += "          </tr>";
                chartText += "       </tfoot>";
                chartText += "  </table>";
                chartText += "</div>"; //table-chart

            }


            return chartText;
        }
        public string BuildResponseSectionMediaInterval(UserSurvey usersurvey, Project project)
        {
            SurveyQuestionType surveyQuestionType = this.SurveyQuestionType;

            if (surveyQuestionType.HasResponseList)
            {
                return this.BuildResponseList(usersurvey, project);
            }
            else
            {
                string responseSection = "";
                string responseID = "sqid_" + this.SurveyQuestionID + "_sqrid_verbatim1";
                responseSection += "<div class=\"form-group\">";
                responseSection += "<textarea class=\"form-control\" name=\"sqid_" + this.SurveyQuestionID + "_answer\" rows=\"5\" ";
                responseSection += "id=\"sqid_" + this.SurveyQuestionID + "_sqrid_verbatim1\"> ";
                responseSection += "</textarea>";
                responseSection += "</div><br>";
                return responseSection;

            }


        }
        public ResponseList GetResponseOption(int surveyQuestionResponseID)
        {
            ResponseList tempList = new ResponseList();

            for (int counter = 0; counter < this.ResponseList.Length; counter++)
            {
                if (this.ResponseList[counter].SurveyQuestionResponseID == surveyQuestionResponseID)
                {
                    tempList = this.ResponseList[counter];
                    counter = this.ResponseList.Length;
                }
            }
            return tempList;
        }
        public ResponseList GetResponseOption(string optionValue)
        {
            ResponseList response = new ResponseList();
            if (this.ResponseList == null)
            {
                this.GetResponseList();
            }
            for (int counter = 0; counter < this.ResponseList.Length; counter++)
            {
                if (this.ResponseList[counter].OptionValue == optionValue)
                {
                    response = this.ResponseList[counter];
                    break;
                }
            }
            return response;
        }

        public static string ResponseListImport(int surveyQuestionID = 0, string importData = "")
        {
            int leadingZeros = 0;

            //make sure we have a survey quesiton id
            #region
            if (surveyQuestionID == 0)
            {
                surveyQuestionID = Functions.FormDataNumber("SurveyQuestionID");
            }
            if (surveyQuestionID == 0)
            {
                return "";
            }
            #endregion

            //make sure we have some data
            #region
            if (string.IsNullOrEmpty(importData))
            {
                importData = Functions.FormData("ImportList");
            }
            if (string.IsNullOrEmpty(importData))
            {
                return "";
            }
            #endregion

           

            //split by line
            string[] importArray = Functions.Split(importData, "line");

            //get how many records
            int numRecords = importArray.Length;
            string sRecordCount = numRecords.ToString();

            if (numRecords == 0)
            {
                return "";
            }

            leadingZeros = sRecordCount.Length;

            int optionCounter = 0;
            for (int dataCounter = 0; dataCounter < importArray.Length; dataCounter++)
            {
                string dataRecord = Functions.cmm_cstr(importArray[dataCounter]);
                if (!string.IsNullOrEmpty(dataRecord))
                {
                    optionCounter++;
                    string optionValue = Functions.cmm_leadingZeros(optionCounter.ToString(), leadingZeros);
                    ResponseList responseList = new ResponseList();
                    responseList.SurveyQuestionID = surveyQuestionID;
                    responseList.OptionValue = optionValue;
                    responseList.EnglishOptionText = dataRecord;
                    responseList.Add();
                }
            }

            return "";

        }
        /***************************************************************************/
        /***************************************************************************/


        /***************************************************************************/
        public static SurveyQuestion Find(SurveyQuestion[] surveyQuestionList, int surveyQuestionID)
        {
            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion checkSurveyQuestion = surveyQuestionList[counter];
                if (checkSurveyQuestion.SurveyQuestionID == surveyQuestionID)
                {
                    return checkSurveyQuestion;
                }
            }

            return surveyQuestion;
        }

        public static SurveyQuestion Find(SurveyQuestion[] surveyQuestionList, string storeQuestion)
        {
            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                CMM.SurveyQuestion checkSurveyQuestion = surveyQuestionList[counter];
                if (Functions.UpperCase(checkSurveyQuestion.StoreQuestion) == Functions.UpperCase(storeQuestion))
                {
                    return checkSurveyQuestion;
                }
            }

            return surveyQuestion;
        }

        /***************************************************************************/
        /*  Find an Replace */
        /***************************************************************************/
        #region
        public static string FindAndReplaceUpdate()
        {
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SurveyQuestionID"));
            int recordNumber = CMM.Functions.cmm_cint(CMM.Functions.FormData("RecordNumber"));
            string processType = CMM.Functions.FormData("ProcessType");
            string replaceText = CMM.Functions.FormData("ReplaceText");
            string searchText = CMM.Functions.FormData("SearchText");

            SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);

            string frontFind = "{fr-" + recordNumber + "}";
            string backFind = "{/fr-" + recordNumber + "}";

            if ((Functions.FindStringLocation(surveyQuestion.EnglishText, frontFind) > 0))
            {
                switch (Functions.LowerCase(processType))
                {
                    case "keep":
                        surveyQuestion.EnglishText = Functions.cmm_replace(surveyQuestion.EnglishText, frontFind, "");
                        surveyQuestion.EnglishText = Functions.cmm_replace(surveyQuestion.EnglishText, backFind, "");
                        surveyQuestion.Update("EnglishText", surveyQuestion.EnglishText);
                        break;
                    default:
                        string completeFind = frontFind + searchText + backFind;
                        string completeReplace = replaceText;
                        surveyQuestion.EnglishText = Functions.cmm_replace(surveyQuestion.EnglishText, completeFind, completeReplace);
                        surveyQuestion.Update("EnglishText", surveyQuestion.EnglishText);

                        break;
                }

            }


            return "";
        }
        public string FindAndReplaceAddClass(string textToChange, string newText)
        {
            for (int counter = 1; counter <= 300; counter++)
            {
                string frontFind = "{fr-" + counter + "}";
                string backFind = "{/fr-" + counter + "}";
                if ((Functions.FindStringLocation(textToChange, frontFind) > 0) || (Functions.FindStringLocation(textToChange, backFind) > 0))
                {
                    //so build this
                    string replaceNewFrontTag = "{fr-replace-" + counter + "}";
                    string replaceNewBackTag = "{/fr-replace-" + counter + "}";

                    string tempReplace = backFind + replaceNewFrontTag + replaceNewBackTag;
                    textToChange = Functions.cmm_replace(textToChange, backFind, tempReplace);

                    string buildOriginalDiv = "<span id=\"find-original-" + counter + "\" onClick=\"findAndReplace('keep', " + this.SurveyQuestionID + ", " + counter + ");\" class=\"find-replace-original pointer\">";
                    textToChange = Functions.cmm_replace(textToChange, frontFind, buildOriginalDiv);
                    textToChange = Functions.cmm_replace(textToChange, backFind, "</span>");

                    string buildReplaceDiv = "&nbsp;<span id=\"find-replace-" + counter + "\" onClick=\"findAndReplace('replace', " + this.SurveyQuestionID + ", " + counter + ");\" class=\"find-replace-replace pointer\">" + newText;
                    textToChange = Functions.cmm_replace(textToChange, replaceNewFrontTag, buildReplaceDiv);
                    textToChange = Functions.cmm_replace(textToChange, replaceNewBackTag, "</span>");
                }
            }

            return textToChange;
        }
        public static bool FindAndReplaceExist(string searchText)
        {
            bool exists = false;

            if ((Functions.FindStringLocation(searchText, "{fr}") > 0))
            {
                exists = true;
            }

            return exists;
        }
        public bool FindAndReplaceExist()
        {
            bool exists = false;

            if (FindAndReplaceExist(this.EnglishText))
            {
                return true;
            }

            if (FindAndReplaceExist(this.PDFText))
            {
                return true;
            }

            if (FindAndReplaceExist(this.SpanishText))
            {
                return true;
            }

            if (FindAndReplaceExist(this.SPSSQuestionText))
            {
                return true;
            }

            return exists;
        }
        public void FindAndReplace(string searchText)
        {
            //clear out any current tags
            this.FindAndReplaceClear();

            int numLocations = 0;


            string replaceText = "";
            //check english text  
            int startLocation = 0;
            if ((Functions.FindStringLocation(this.EnglishText, searchText) > 0))
            {
                while ((startLocation >= 0) && (startLocation < this.EnglishText.Length))
                {
                    //find the location
                    startLocation = this.EnglishText.IndexOf(searchText, startLocation);
                    if (startLocation > 0)
                    {
                        numLocations++;

                        string frontReplace = "{fr-" + numLocations + "}";
                        string backReplace = "{/fr-" + numLocations + "}";

                        replaceText = frontReplace + searchText + backReplace;
                        this.EnglishText = this.EnglishText.Remove(startLocation, searchText.Length);
                        this.EnglishText = this.EnglishText.Insert(startLocation, replaceText);
                        //now need to change the start location
                        startLocation = startLocation + frontReplace.Length + backReplace.Length;

                    }
                }


                this.Update("EnglishText", this.EnglishText);
            }

            //check SpanishText
            if ((Functions.FindStringLocation(this.SpanishText, searchText) > 0))
            {
                this.EnglishText = Functions.cmm_replace(this.SpanishText, searchText, replaceText);
                this.Update("SpanishText", this.SpanishText);
            }

            //check SPSSQuestionText
            if ((Functions.FindStringLocation(this.SPSSQuestionText, searchText) > 0))
            {
                this.EnglishText = Functions.cmm_replace(this.SPSSQuestionText, searchText, replaceText);
                this.Update("SPSSQuestionText", this.SPSSQuestionText);
            }

            //check PDFText
            if ((Functions.FindStringLocation(this.PDFText, searchText) > 0))
            {
                this.EnglishText = Functions.cmm_replace(this.PDFText, searchText, replaceText);
                this.Update("PDFText", this.PDFText);
            }


        }
        public static bool FindAndReplaceClear(ref string mainText)
        {
            bool changeMade = false;

            if ((Functions.FindStringLocation(mainText, "{fr}") > 0) || (Functions.FindStringLocation(mainText, "{/fr}") > 0))
            {
                mainText = Functions.cmm_replace(mainText, "{fr}", "");
                mainText = Functions.cmm_replace(mainText, "{/fr}", "");
                changeMade = true;
            }

            for (int counter = 1; counter <= 300; counter++)
            {
                string frontFind = "{fr-" + counter + "}";
                string backFind = "{/fr-" + counter + "}";
                if ((Functions.FindStringLocation(mainText, frontFind) > 0) || (Functions.FindStringLocation(mainText, backFind) > 0))
                {
                    mainText = Functions.cmm_replace(mainText, frontFind, "");
                    mainText = Functions.cmm_replace(mainText, backFind, "");
                    changeMade = true;
                }
            }

            return changeMade;


        }
        public void FindAndReplaceClear()
        {
            if (FindAndReplaceClear(ref this.EnglishText))
            {
                this.Update("EnglishText", this.EnglishText);
            }

            if (FindAndReplaceClear(ref this.SpanishText))
            {
                this.Update("SpanishText", this.SpanishText);
            }

            if (FindAndReplaceClear(ref this.PDFText))
            {
                this.Update("PDFText", this.PDFText);
            }

        }
        #endregion
        /***************************************************************************/
        /***************************************************************************/

        

        public UserSurveyData[] GetFGPData()
        {
            string localFunction = "SurveyQuestion.GetGFPData()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            UserSurveyData[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyquestion-data-by-question-fgp");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                dt = data.GetData(true, "GetFGPData.List");
                list = new UserSurveyData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new UserSurveyData();
                    list[counter].LoadRecord(row, localFunction);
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

            return list;
        }
        public string QuestionAnswered(UserSurvey userSurvey, Project project, int nWritingQuestionNumber, ref bool questionAnswered, bool mediaIntervalQuestion = false, string tempViewStatus = "")
        {
            //this is the same "BuildResponseSectionFGPV2" except doesn't return text

            //if they aren't a participant
            if (string.IsNullOrEmpty(tempViewStatus))
            {
                if ((!FocusGroupPlatform.IsBlogger_2024()) && (!FocusGroupPlatform.IsWalkThroughUser()))
                {
                    questionAnswered = true;

                    if (!string.IsNullOrEmpty(this.MediaStopIntervals))
                    {
                        return "";
                    }
                    // string buildChart = BuildResponseSectionChart(this);
                    return "";
                }
            }

            //otherwise they are a particaipant
            //get the ussurvey data if we don't already have it
            if (userSurvey.Data == null)
            {
                userSurvey.LoadSurveyData();
            }
            else
            {
                if (userSurvey.Data.Length == 0)
                {
                    userSurvey.LoadSurveyData();
                }
            }

            int dataID = userSurvey.GetDataID(this.SurveyQuestionID);

            //if we don't have data, then get the normal
            if ((dataID == 0))
            {

                questionAnswered = false;
                if (!this.FocusGroupDirectPost)
                {


                    if ((string.IsNullOrEmpty(this.MediaStopIntervals)) || (mediaIntervalQuestion))
                    {
                        //             return BuildResponseSectionV2(userSurvey, project, nWritingQuestionNumber);
                        return "";
                    }

                    else
                    {


                        return "";
                    }
                }
                else
                {
                    if (this.FocusGroupRequiredPost)
                    {
                        questionAnswered = false;
                        return "";
                    }
                    else
                    {
                        questionAnswered = true;
                        return "";
                    }

                }

            }
            userSurvey.SurveyQuestion = project.SurveyQuestions;

            //otherwise get the answer

            string userData = userSurvey.GetData(project, this.SurveyQuestionID);

            if (string.IsNullOrEmpty(userData))
            {
                questionAnswered = false;
                return "";

            }
            else
            {
                questionAnswered = true;


                if (!string.IsNullOrEmpty(this.MediaStopIntervals))
                {
                    return "";
                }

                //  string buildChart = BuildResponseSectionChart(this);
                return "";
            }

        }
        public void SurveyQuestionFinalText(UserSurvey usersurvey = null, Project project = null, bool finalQuestion = false, bool autoPlay = true, bool dialProject = false)
        {
            string mediaText = "";
            int maxTimeInput = 0; //used for HeatMap
            string surveyRoomAudioID = "0";
            string surveyRoomVideoID = "0";
            string tuneOutString = "";
            bool disableSeeking = false;
            bool updateSliderValue = false;
            string audioMediaControl = "";
            string videoMediaControl = "";
            string dialControlSetup = "";
            string dialControlCSSSetup = "";
            string heatMapImageInputBox = "";
            string heatMapAudioVideoInputbox = "";
            string heatMapScript = "";
            string heatMapPauseButton = "";
            int dataID = 0;
            string mediaIntervalOnEnded = "";
            string autoPlayOption = "";

            string mediaIntervalInputBox = "";
            string mediaIntervalScript = "";

            //load userSurvyeData abnd the dataid if it isn't
            #region
            if (usersurvey.Data == null)
            {
                usersurvey.LoadSurveyData();
            }
            dataID = usersurvey.GetDataID(this.SurveyQuestionID);
            #endregion

            //if it's a MOD Guide and they aren't participant/walkthrough
            //set some options for Internvals
            #region            
            if (dataID > 0)
            {
                autoPlayOption = "";
                mediaIntervalOnEnded = "";
            }

            #endregion

            //get the survey roomid
            #region
            string surveyRoomID = "0"; //dion FocusGroupPlatform.GetRoomViewStatus(project.ProjectID);
            if (string.IsNullOrEmpty(surveyRoomID))
            {
                surveyRoomID = "0";
            }
            #endregion

            //If we are in a MATRIX Block then we want to use the header for the MATRIX BLOCK
            if (this.MatrixBlockID > 0)
            {
                SurveyQuestion matrixQuestion = project.GetSurveyQuestion(this.MatrixBlockID);
                this.MatrixHeaderText = matrixQuestion.WriteText + "<br>";

                //if the SINGLE line text is NOT blank, then use that
                if (!string.IsNullOrEmpty(matrixQuestion.WriteTextSingle))
                {
                    this.MatrixHeaderTextSingle = matrixQuestion.WriteTextSingle + "<br>";
                }
                else
                {
                    this.MatrixHeaderTextSingle = this.MatrixHeaderText;
                }
            }

            //based on the language of the user
            //get the text
            if (this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_LANGUAGE)
            {
                this.WriteText = this.EnglishText;

                if (!string.IsNullOrEmpty(this.SpanishText))
                {
                    this.WriteText += "<hr>";
                    this.WriteText += this.SpanishText;
                }

            }
            else
            {
                switch (usersurvey.SurveyLanguage)
                {
                    case Globals.LANGUAGE_SPANISH:
                        if (this.SpanishText != "")
                        {
                            this.WriteText += this.SpanishText;
                        }
                        else
                        {
                            this.WriteText += this.EnglishText;
                        }
                        break;
                    default:
                        this.WriteText += this.EnglishText;
                        break;
                }
            }

            //only do these params if we are showing the question
            if ((this.ShowQuestion) | (finalQuestion))
            {
                this.WriteText = CMM.Email.ShortCodes(this.WriteText, this.ProjectID);
                this.WriteText = ResearchFM.UserDefinedFields(this.WriteText, ref usersurvey);
                this.WriteText = ResearchFM.UpdateCustomParams(this.WriteText, this, usersurvey, project);

                if (!string.IsNullOrEmpty(this.WriteTextSingle))
                {
                    this.WriteTextSingle = CMM.Email.ShortCodes(this.WriteTextSingle, this.ProjectID);
                    this.WriteTextSingle = ResearchFM.UserDefinedFields(this.WriteTextSingle, ref usersurvey);
                    this.WriteTextSingle = ResearchFM.UpdateCustomParams(this.WriteTextSingle, this, usersurvey, project);

                }
            }

            //we are going to add the media tag to the top (just in case)
            if (Functions.cmm_stringExists(this.WriteText, "[MEDIA]") == false)
            {
                this.WriteText = "[MEDIA]" + this.WriteText;
            }

            //if there is a tune out
            if (Functions.cmm_stringExists(this.WriteText, "[TUNEOUT]") == false)
            {
                this.WriteText = Functions.cmm_replace(this.WriteText, "[MEDIA]", "[MEDIA][TUNEOUT]");
            }

            //let's build the heatMapImageInputBox
            #region
            heatMapImageInputBox = "<div id=\"heat-map-input\" class=\"heat-map-input-box\" style=\"display: none;\">" +
                                    "   <div class=\"card card-fgp\">" +
                                    "       <div class=\"card-header\">" + FocusGroupPlatform.WriteMessage_2024(52, usersurvey) + "</div>" +
                                    "           <div class=\"card-body text-center\">" +
                                    "               <textarea rows=\"5\" type=\"text\" class=\"form-control\" name=\"HeatMapPost\" id=\"HeatMapPost\"/></textarea>" +
                                    "               <input type=\"hidden\" name=\"HeatMapLeft\" id=\"HeatMapLeft\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"HeatMapTop\" id=\"HeatMapTop\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"HeatMapLikeDislike\" id=\"HeatMapLikeDislike\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"HeatMapTimeLoc\" id=\"HeatMapTimeLoc\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"MaxTimeInput\" id=\"MaxTimeInput\" value=\"" + maxTimeInput + "\">" +
                                    "               <input type=\"hidden\" name=\"RequiredLength\" id=\"RequiredLength\" value=\"" + this.Param_PlayLength + "\">" +
                                    "               <input type=\"hidden\" name=\"MediaLength\" id=\"MediaLength\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"TimeLoc\" id=\"TimeLoc\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"IntervalLength\" id=\"IntervalLength\" value=\"" + this.MediaStopIntervals + "\">" +
                                    "               <input type=\"hidden\" name=\"MediaEnded\" id=\"MediaEnded\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"CurrentInterval\" id=\"CurrentInterval\" value=\"0\">" +
                                    "               <input type=\"hidden\" name=\"sqid_" + this.SurveyQuestionID + "_answer\" id=\"sqid_" + this.SurveyQuestionID + "_answer\" value=\"\">" +
                                    //                 "               <input type=\"hidden\" name=\"SurveyRoomID\" id=\"SurveyRoomID\" value=\"" + surveyRoomIntervalID + "\">" +
                                    "               <div class=\"row\">" +
                                    "                    <div class=\"col-12 col-xl-6 text-center\">" +
                                    "                         <button class=\"btn btn-sm btn-block btn-fgp-alt pointer\" type=\"button\" onclick=\"heatMapProcessImage(0, " + this.SurveyQuestionID + ", " + surveyRoomID + ", 1, " + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");\">" + FocusGroupPlatform.WriteMessage_2024(53, usersurvey) + "</button>" +
                                    "                    </div>" +
                                    "                    <div class=\"col-12 col-xl-6 text-center\">" +
                                    "                         <button class=\"btn btn-sm btn-block btn-fgp-alt pointer\" type=\"button\" onclick=\"heatMapProcessImage(0, " + this.SurveyQuestionID + ", " + surveyRoomID + ", 0, " + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");\">" + FocusGroupPlatform.WriteMessage_2024(54, usersurvey) + "</button>" +
                                    "                    </div>" +
                                    "               </div>" +
                                    "          </div>" +
                                    "     </div>" +
                                    "</div>";
            #endregion

            //let's build the heatMap Media InputBox (audio vidoe
            #region
            heatMapAudioVideoInputbox = "<hr>" +
                                        "<div class=\"row\">" +
                                        "   <div class=\"col-12 col-xl-6 offset-xl-3 text-center\">" +
                                        "       <div id=\"heat-map-input\" class=\"heat-map-input-box\" style=\"display: none;\">" +
                                        "           <div class=\"card card-fgp\">" +
                                        "               <div class=\"card-header\">" + FocusGroupPlatform.WriteMessage_2024(52, usersurvey) + "</div>" +
                                        "               <div class=\"card-body text-center\">" +
                                        "                   <textarea rows=\"5\" type=\"text\" class=\"form-control\" name=\"HeatMapPost\" id=\"HeatMapPost\"/></textarea>" +
                                        "                   <input type=\"hidden\" name=\"HeatMapTimeLoc\" id=\"HeatMapTimeLoc\" value=\"0\">" +
                                        "                   <input type=\"hidden\" name=\"HeatMapLikeDislike\" id=\"HeatMapLikeDislike\" value=\"0\">" +
                                        "                   <input type=\"hidden\" name=\"MaxTimeInput\" id=\"MaxTimeInput\" value=\"" + maxTimeInput + "\">" +
                                        "                   <input type=\"hidden\" name=\"RequiredLength\" id=\"RequiredLength\" value=\"" + this.Param_PlayLength + "\">" +
                                        "                   <div class=\"row\">" +
                                        "                       <div class=\"col-12 col-xl-6 text-center\">" +
                                        "                           <button class=\"btn btn-sm btn-block btn-fgp-alt pointer\" type=\"button\" onclick=\"heatMapProcessMedia(0, " + this.SurveyQuestionID + ", " + surveyRoomVideoID + ", 1, " + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");\">" + FocusGroupPlatform.WriteMessage_2024(53, usersurvey) + "</button>" +
                                        "                       </div>" +
                                        "                       <div class=\"col-12 col-xl-6 text-center\">" +
                                        "                           <button class=\"btn btn-sm btn-block btn-fgp-alt pointer\" type=\"button\" onclick=\"heatMapProcessMedia(0, " + this.SurveyQuestionID + ", " + surveyRoomVideoID + ", 0, " + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");\">" + FocusGroupPlatform.WriteMessage_2024(54, usersurvey) + "</button>" +
                                        "                       </div>" +
                                        "                   </div>" +
                                        "               </div>" +
                                        "           </div>" +
                                        "       </div>" +
                                        "   </div>" +
                                        "</div>";
            #endregion

            //let's pre-build the heatMap script
            #region
            heatMapScript = "<script>" + System.Environment.NewLine +
                            "     SetMediaTime(\"rfm-media-player\"); " + System.Environment.NewLine +
                            "</script>" + System.Environment.NewLine;
            #endregion

            //let's pre-build the heatMap Pause Button
            #region
            heatMapPauseButton = "<div class=\"row\">" +
                                    "   <div class=\"col-12 col-xl-6 offset-xl-3\">" +
                                    "   <button type=\"button\" class=\"btn btn-fgp-alt btn-block\" onClick=\"heatMapPauseMedia();\">" + FocusGroupPlatform.WriteMessage_2024(65, usersurvey) + "</button>" +
                                    "   </div>" +
                                    "</div>";
            #endregion


            //let's pre-build the MediaInterval Input Box
            #region
            string surveyQuestionResponseText = this.BuildResponseSectionMediaInterval(usersurvey, project);
            mediaIntervalInputBox = "<div class=\"row\">" +
                                    "   <div class=\"col-12 col-xl-8 offset-xl-2\">" +
                                    "       <div id=\"heat-map-input\" style=\"display: none;\">" +
                                    "           <div class=\"card card-fgp\">" +
                                    "               <div class=\"card-header\">" + FocusGroupPlatform.WriteMessage_2024(52, usersurvey) + "</div>" +
                                    "                         <div class=\"card-body\">" +
                                    "                              <input type=\"hidden\" name=\"MediaLength\" id=\"MediaLength\" value=\"0\">" +
                                    "                              <input type=\"hidden\" name=\"TimeLoc\" id=\"TimeLoc\" value=\"0\">" +
                                    "                              <input type=\"hidden\" name=\"IntervalLength\" id=\"IntervalLength\" value=\"" + this.MediaStopIntervals + "\">" +
                                    "                              <input type=\"hidden\" name=\"MediaEnded\" id=\"MediaEnded\" value=\"0\">" +
                                    "                              <input type=\"hidden\" name=\"CurrentInterval\" id=\"CurrentInterval\" value=\"0\">" +
                                    "                              <input type=\"hidden\" name=\"sqid_" + this.SurveyQuestionID + "_answer\" id=\"sqid_" + this.SurveyQuestionID + "_answer\" value=\"\">" +
                                    "                              <input type=\"hidden\" name=\"SurveyRoomID\" id=\"SurveyRoomID\" value=\"" + surveyRoomID + "\">" +
                                    "                              <div class=\"row\">" +
                                    "                                   <div class=\"col-12\">" +
                                                                        surveyQuestionResponseText +
                                    "                                   </div>" +
                                    "                              </div>" +
                                    "                              <div class=\"row\">" +
                                    "                                   <div class=\"col-12 col-xl-6 offset-xl-3 text-center\">" +
                                    "                                        <button class=\"btn btn-sm btn-block btn-fgp-alt pointer\" type=\"button\" onclick=\"mediaIntervalProcess('process', " + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");\">" + FocusGroupPlatform.WriteMessage_2024(67, usersurvey) + "</button>" +
                                    "                                   </div>" +
                                    "                              </div>" +
                                    "                              <div class=\"row\">" +
                                    "                                   <div class=\"col-12 col-xl-6 offset-xl-3 text-center\" id=\"media-interval-message\" style=\"display: none;\">" +
                                    "                                   </div>" +
                                    "                              </div>" +
                                    "                         </div>" +
                                    "                    </div>" +
                                    "               </div>" +
                                    "          </div>" +
                                    "     </div>" +
                                    "</div>";

            mediaIntervalScript = "<script>" + System.Environment.NewLine +
                                    "   mediaIntervalInitialize(" + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");" +
                                    "</script>" + System.Environment.NewLine;
            #endregion

            //let's build the slider range controol 8.24.26
            #region
            if (this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_RANGE_SLIDER)
            {
                this.WriteText += "<hr><div class=\"row\">";
                this.WriteText += "     <div class=\"col-12 col-xl-8 offset-xl-2 text-center\">";
                this.WriteText += "          <span class=\"float-start\"><strong>" + this.Param_MinValue + "</strong></span>";
                this.WriteText += "          <span id=\"cmm-slider-value-range\" style=\"display:none;\"></span>";
                this.WriteText += "          <span class=\"float-end\"><strong>" + this.Param_MaxValue + "</strong></span>";
                this.WriteText += "     </div>";
                this.WriteText += "</div>";

                this.WriteText += "<br><div class=\"row\">" +
                                        "   <div class=\"col-12 col-xl-8 offset-xl-2\">" +
                                        "   <div id=\"cmm-slider-range\"></div>" +
                                        "     </div>" +
                                        "</div>";

                this.WriteText += "<br><br><br>";

                this.WriteText+= "<script>" + System.Environment.NewLine +
                                        "   rangeSliderInitialize(" + this.Param_MinValue + "," + this.Param_MaxValue + ");" +
                                        "</script>" + System.Environment.NewLine;
            }
            #endregion


                if (autoPlay)
            {
                autoPlayOption = " autoplay";
            }

            CMM.SurveyQuestionType surveyQuestionType = this.SurveyQuestionType;
            if ((surveyQuestionType.ShowMediaOptions) || (surveyQuestionType.QuestionTypeID == CMM.Globals.QUESTIONTYPE_CHECK_AUDIO) || (surveyQuestionType.QuestionTypeID == CMM.Globals.QUESTIONTYPE_HOOKLIST))
            {
                if (string.IsNullOrEmpty(this.MediaFile))
                {
                    this.MediaFile = Media.SurveyMediaFilePath(project.ProjectID, this.Param_Filename);
                }

                //if there is a tuneOutOption
                #region
                if ((this.IncludeTuneOutOption) && (surveyQuestionType.QuestionTypeID != CMM.Globals.QUESTIONTYPE_CHECK_AUDIO))
                {
                    tuneOutString = "<br><div class=\"d-block d-xl-none\"><br></div>" +
                                    "<div class=\"row\">" +
                                    "   <div class=\"col-12 col-xl-6 offset-xl-3 text-center\">" +
                                    "       <div class=\"rfm-tune-out\">" +
                                    "           <button type=\"button\" id=\"bTuneOut\" class=\"btn btn-rfm btn-fgp-alt btn-block\" onClick=\"tuneOut('prompt'," + usersurvey.UserSurveyID + "," + this.SurveyQuestionID + ");\">" + this.TuneOutButtonText(usersurvey) + "</button><br>" +
                                    "           <div id=\"rfm-tune-out-message\" style=\"display-none\">" +
                                    "           </div>" +
                                    "       </div>" +
                                    "   </div>" +
                                    "</div>" +
                                    "<input type=\"hidden\" id=\"TuneOutMaxEntries\" value=\"" + this.TuneOutMaxEntries + "\">" + System.Environment.NewLine +
                                    "<input type=\"hidden\" id=\"TuneOutNumEntries\" value=\"0\">" + System.Environment.NewLine;
                }
                #endregion

                //setup the audio control (if we decide to use this
                #region
                audioMediaControl = "<audio autoplay controls " + autoPlayOption + " id=\"rfm-media-player\" preload=\"auto\" webkit-playsinline=\"true\" playsinline=\"true\">" +
                                          "<source id=\"mp3_src\" src=\"" + this.MediaFile + "\" type=\"audio/mpeg\">" +
                                          "<source id=\"ogg_src\" src=\"" + Functions.cmm_replace(this.MediaFile, "mp3", "ogg") + "\" type=\"audio/ogg\">" +
                                     "</audio>";
                #endregion

                //setup the video control (if we decide to use this
                #region
                string writeMediaWidth = "";

                if (this.MediaFullScreen)
                {
                    writeMediaWidth = "class=\"rfm-media-file\"";
                }
                else
                {
                    if (this.MediaWidthSize > 0)
                    {
                        writeMediaWidth = "width='" + this.MediaWidthSize + "'";
                    }
                }

                videoMediaControl = "<video " + autoPlayOption + " controls=\"true\" id=\"rfm-media-player\" " + writeMediaWidth + "  webkit-playsinline=\"true\" playsinline=\"true\">" +
                                 "   <source src=\"" + this.MediaFile + "\" type=\"video/mp4\" >Sorry Your Browser Doesn't Support The Video Tag </source>" +
                                 "</video>";



                #endregion

                //setup the dialControl (if needed)
                #region
                dialControlSetup = "   <div id=\"rfm-dial-controls\">" +
                                    "       <input type=\"hidden\" id=\"rfm-dial-alert-message\" value=\"" + this.DialAlertMessage + "\">" +
                                    "       <input type=\"hidden\" id=\"rfm-dial-alert-time\" value=\"" + this.DialAlertTime + "\">" +
                                    "       <input type=\"hidden\" id=\"rfm-dial-last-update-time\" value=\"0\">" +
                                    "       <div id=\"rfm-dial-labels\">" +
                                    "           <span id=\"rfm-dial-left-label\">" + this.DialLeftText + "</span>" +
                                    "           <span id=\"rfm-dial-center-label\">" + this.DialMiddleText + "</span>" +
                                    "           <span id=\"rfm-dial-right-label\">" + this.DialRightText + "</span>" +
                                    "       </div>" +
                                    "       <div id=\"rfm-dial\">" +
                                    "           <div id=\"rfm-dial-thumb\">" +
                                    "               <div id=\"rfm-dial-rating\">50</div>" +
                                    "           </div>" +
                                    "       </div>" +
                                    "   <div id=\"rfm-dial-reminder\">" +
                                    "   </div>" +
                                    "</div>";

                dialControlCSSSetup = "<style>" +
                                        "  #rfm-dial" + System.Environment.NewLine +
                                        "   {" + System.Environment.NewLine +
                                        "       background-image: -webkit-linear-gradient(left, " + this.DialLeftColor + ", " + this.DialMiddleColor + " 50%, " + this.DialRightColor + ");" + System.Environment.NewLine +
                                        "       background-image: -o-linear-gradient(left, " + this.DialLeftColor + ", " + this.DialMiddleColor + " 50%, " + this.DialRightColor + ");" + System.Environment.NewLine +
                                        "       background-image: linear-gradient(to right, " + this.DialLeftColor + ", " + this.DialMiddleColor + " 50%, " + this.DialRightColor + ");" + System.Environment.NewLine +
                                        "       background-repeat: no-repeat;" + System.Environment.NewLine +
                                        "    }" + System.Environment.NewLine +
                                        "</style>";
                #endregion
            }

            //basd on the question type, create some media text
            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_CHECK_AUDIO:
                    #region                    
                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                    audioMediaControl +
                                "</div>";
                    break;
                #endregion
                /**************************************************************/
                /***                   IMAGE TYPES                           **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_IMAGE:
                case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                    #region                  
                    mediaText = "<div class=\"rfm-media-container\"><img class='img-fluid' src='" + this.MediaFile + "'/><br><br></div>";
                    break;
                #endregion              
                /**************************************************************/
                /***                   AUDIO TYPES                           **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_AUDIO:
                case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                    #region                  
                    disableSeeking = true;
                    updateSliderValue = false;
                    this.HideNextButton = true;

                    if (usersurvey.WalkThrough)
                    {
                        disableSeeking = false;
                    }

                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                    audioMediaControl +
                                "</div>";

                    mediaText += "<script>initializeMediaPlayer(\"rfm-media-player\", " + Functions.CBoolToNumber(disableSeeking) + ", " + Functions.CBoolToNumber(updateSliderValue) + "," + this.Param_PlayLength + "," + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");</script>" + System.Environment.NewLine;
                    break;
                #endregion
                /**************************************************************/
                /***                   VIDEO TYPES                           **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_VIDEO:
                case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                    #region                   
                    this.HideNextButton = true;

                    if (usersurvey.WalkThrough)
                    {
                        disableSeeking = false;
                    }

                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                      videoMediaControl +
                               "</div>";
                    mediaText += "<script>initializeMediaPlayer(\"rfm-media-player\", " + Functions.CBoolToNumber(disableSeeking) + ", " + Functions.CBoolToNumber(updateSliderValue) + "," + this.Param_PlayLength + ");</script>" + System.Environment.NewLine;
                    break;
                #endregion
                /**************************************************************/
                /***                   DIAL TYPES                           **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                    #region 
                    if (dataID == 0)
                    {
                        updateSliderValue = true;
                        disableSeeking = true;
                        if (usersurvey.WalkThrough)
                        {
                            disableSeeking = false;
                        }

                        mediaText = "<div id=\"rfm-dial-container\">" +
                                        videoMediaControl +
                                        dialControlSetup +
                                    "</div>";
                        mediaText += dialControlCSSSetup;

                        mediaText += "<script>" +
                                         "   initializeMediaPlayer(\"rfm-media-player\", " + Functions.CBoolToNumber(disableSeeking) + ", " + Functions.CBoolToNumber(updateSliderValue) + ",0," + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");" + System.Environment.NewLine +
                                        "   dialInitialize(" + this.DialMinimumValue + "," + this.DialMaximumValue + "," + this.DialStartValue + "," + Functions.CBoolToNumber(project.FocusGroupMODGuide) + "," + this.SurveyQuestionID + "," + usersurvey.RoomID + "); " + System.Environment.NewLine +
                                     "</script>";
                    }

                    break;
                #endregion
                case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                    #region 
                    if (dataID == 0)
                    {
                        updateSliderValue = true;
                        disableSeeking = true;
                        if (usersurvey.WalkThrough)
                        {
                            disableSeeking = false;
                        }

                        mediaText = "<div id=\"rfm-dial-container\">" +
                                        audioMediaControl +
                                        dialControlSetup +
                                    "</div>";
                        mediaText += dialControlCSSSetup;
                        mediaText += "<script>" +
                                         "   initializeMediaPlayer(\"rfm-media-player\", " + Functions.CBoolToNumber(disableSeeking) + ", " + Functions.CBoolToNumber(updateSliderValue) + ",0," + Functions.CBoolToNumber(project.FocusGroupMODGuide) + ");" + System.Environment.NewLine +
                                        "   dialInitialize(" + this.DialMinimumValue + "," + this.DialMaximumValue + "," + this.DialStartValue + "," + Functions.CBoolToNumber(project.FocusGroupMODGuide) + "," + this.SurveyQuestionID + "," + usersurvey.RoomID + "); " + System.Environment.NewLine +
                                      "</script>";

                    }

                    break;
                #endregion
                /**************************************************************/
                /***                   HEATMAP  TYPES                        **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                    #region                
                    string heatMapFile = "";

                    if (usersurvey.UserSurveyID > 0)
                    {
                        heatMapFile = HeatMap.BuildHeatMapByUserSurvey(this.SurveyQuestionID, usersurvey.UserSurveyID);
                    }
                    else
                    {
                        heatMapFile = HeatMap.BuildHeatMap(this.SurveyQuestionID);
                    }

                    this.MediaFile = Media.SurveyMediaFilePath(project.ProjectID, heatMapFile);
                    mediaText = "<div class=\"rfm-media-container text-center\" id=\"heat-map-image-box\"><img src='" + this.MediaFile + "'/ onclick=\"heatMapClick(event)\" id=\"heat-map-image\"><br><br>";
                    mediaText += "     <div class=\"row\">";
                    mediaText += "          <div class=\"col-12 col-xl-6 offset-xl-3 text-center\">";
                    mediaText += heatMapImageInputBox;
                    mediaText += "          </div>";
                    mediaText += "     </div>";
                    mediaText += "</div>"; //rfm-media-container
                    break;
                #endregion
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                    #region
                    if (usersurvey != null)
                    {
                        if (usersurvey.UserSurveyID > 0)
                        {
                            maxTimeInput = HeatMap.LastTime(this.SurveyQuestionID, usersurvey.UserSurveyID);
                        }
                    }
                    if (project.FocusGroupMODGuide)
                    {
                       //dion  surveyRoomAudioID = FocusGroupPlatform.GetRoomViewStatus(project.ProjectID);
                    }

                    int validTimeLoc = this.Param_PlayLength - 5;
                    if (maxTimeInput < validTimeLoc)
                    {

                        mediaText = "<div class=\"rfm-media-container text-center\">" +
                                    "   <audio autoplay controls id=\"rfm-media-player\" preload=\"auto\" onended=\"heatMapEndMedia()\" onPause=\"heatMapPauseMedia();\">" +
                                    "       <source id=\"mp3_src\" src=\"" + this.MediaFile + "\" type=\"audio/mpeg\">" +
                                    "   </audio>" +
                                    "   <br><br>" +
                                    "</div>" +
                                    heatMapPauseButton +
                                    heatMapAudioVideoInputbox +
                                    heatMapScript;
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                    #region
                    if (usersurvey != null)
                    {
                        if (usersurvey.UserSurveyID > 0)
                        {
                            maxTimeInput = HeatMap.LastTime(this.SurveyQuestionID, usersurvey.UserSurveyID);
                        }
                    }
                    if (project.FocusGroupMODGuide)
                    {
                        surveyRoomVideoID = "0"; // FocusGroupPlatform.GetRoomViewStatus(project.ProjectID);
                    }
                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                "   <video controls id=\"rfm-media-player\" onended=\"heatMapEndMedia()\" onPause=\"heatMapPauseMedia();\" class=\"rfm-media-file\">" +
                                "       <source src=\"" + this.MediaFile + "\" type=\"video/mp4\" >Sorry Your Browser Doesn't Support The Video Tag " +
                                "   </video>" +
                                "   <br><br>" +
                                "</div>" +
                                heatMapPauseButton +
                                heatMapAudioVideoInputbox +
                                heatMapScript;
                    break;
                #endregion
                /**************************************************************/
                /***                   Media INTERVAL  TYPES                        **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                    #region
                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                "     <audio controls " + autoPlayOption + " preload=\"auto\" id=\"rfm-media-player\"" + mediaIntervalOnEnded + ");\">" +
                                "          <source id=\"mp3_src\" src=\"" + this.MediaFile + "\" type=\"audio/mpeg\">" +
                                "          <source id=\"ogg_src\" src=\"" + Functions.cmm_replace(this.MediaFile, "mp3", "ogg") + "\" type=\"audio/ogg\">" +
                                "     </audio>" +
                                "</div>" +
                                 mediaIntervalInputBox +
                                 mediaIntervalScript;
                    break;
                #endregion                                             
                /**************************************************************/
                /***                  HookList                                **/
                /**************************************************************/
                case Globals.QUESTIONTYPE_HOOKLIST:
                    #region                  
                    disableSeeking = true;
                    updateSliderValue = false;
                    this.HideNextButton = true;

                    if (usersurvey.WalkThrough)
                    {
                        disableSeeking = false;
                    }
                    mediaText = "<div class=\"rfm-media-container text-center\">" +
                                    audioMediaControl +
                                "</div>";

                    mediaText += "<script>initializeMediaPlayer(\"rfm-media-player\", " + Functions.CBoolToNumber(disableSeeking) + ", " + Functions.CBoolToNumber(updateSliderValue) + "," + this.Param_PlayLength + ");</script>" + System.Environment.NewLine;
                    break;
                    #endregion /**************************************************************/                          
            }

            //if we have a media txt, replace it (if there is none, it just eliminates [MEDIA] tag
            if (!string.IsNullOrEmpty(mediaText))
            {
                if (!dialProject)
                {
                    mediaText += "<hr>";
                }
            }
            this.WriteText = Functions.cmm_replace(this.WriteText, "[MEDIA]", mediaText);

            //if we have a TUNEOUT
            if (dataID == 0)
            {
                this.WriteText = Functions.cmm_replace(this.WriteText, "[TUNEOUT]", tuneOutString);
            }
            else
            {
                this.WriteText = Functions.cmm_replace(this.WriteText, "[TUNEOUT]", "");
            }

            //if we have the [MARKET] tag
            if (Functions.cmm_stringExists(this.WriteText, "[MARKET]"))
            {
                CMM.Market market = new Market(usersurvey.SurveyUserMarketID);
                this.WriteText = Functions.cmm_replace(this.WriteText, "[MARKET]", market.FocusGroupMarketName);
            }

            //update Global Tags
            this.WriteText = FocusGroupPlatform.UpdateGlobalTags(null, project, this.WriteText);

            //'lets check if the parent question tag exists
            

            //make sure we have a validation code
            UserSurvey modUserSurvey = new UserSurvey(usersurvey.MODGuideUserSurveyID);
            if (modUserSurvey.UserSurveyID > 0)
            {
                modUserSurvey.UpdateValidationCode();
                string validationLink = FocusGroupPlatform.ValidationLink_2024(modUserSurvey.UserSurveyID);
                this.WriteText = FocusGroupPlatform.UpdateValidationLinkTags(validationLink, this.WriteText);
            }

            if (Functions.cmm_stringExists(this.WriteText, "[MOBILE]"))
            {
                string writeMobile = "<span class=\"d-block d-xl-none\">";
                this.WriteText = Functions.cmm_replace(this.WriteText, "[MOBILE]", writeMobile);
                this.WriteText = Functions.cmm_replace(this.WriteText, "[/MOBILE]", "</span>");
            }

            if (Functions.cmm_stringExists(this.WriteText, "[DESKTOP]"))
            {
                string writeDesktop = "<span class=\"d-none d-xl-block\">";
                this.WriteText = Functions.cmm_replace(this.WriteText, "[DESKTOP]", writeDesktop);
                this.WriteText = Functions.cmm_replace(this.WriteText, "[/DESKTOP]", "</span>");
            }

            if (this.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD)
            {
                this.WriteText += "<hr>";
                this.WriteText += "<div class='row'>";
                this.WriteText += "     <div class='col-12 col-xl-4'>";
                this.WriteText += "     <input type=\"text\" class=\"form-control\" id=\"ResponseListSearchValue\" placeholder=\"Search\" onKeyUp=\"searchResponseList('whole');\">";
                this.WriteText += "     </div>";

                this.WriteText += "</div>";


            }
            if (this.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD)
            {
                this.WriteText += "<hr>";
                this.WriteText += "<div class='row'>";
                this.WriteText += "     <div class='col-12 col-xl-4'>";
                this.WriteText += "     <input type=\"text\" class=\"form-control\" id=\"ResponseListSearchValue\" name=\"ResponseListSearchValue\" placeholder =\"Search\" onKeyUp=\"searchResponseList('partial');\">";
                this.WriteText += "     </div>";

                this.WriteText += "</div>";


            }
        }
        
        public void SurveySetupResponseList(UserSurvey usersurvey, Project project)
        {
            if (this.ResponseList == null)
            {
                this.ResponseList = project.GetResponseList(this.SurveyQuestionID);
            }

            if (this.SearchMarketRoster)
            {
                this.GetResponseList(0, usersurvey);
            }
            //if it's a multi market questions            
            if (this.MultiMarketQuestion())
            {
                int userMarketID = usersurvey.SurveyUserMarketID;
                this.FilterResponseListByMarket(userMarketID);
            }
            else
            {
                this.FilterResponseListByMarket(0);
            }

            //******************************************************************************
            //now we want to rotate the list (for the ones to show)
            //******************************************************************************
            this.RotateResponseList(project);

            //******************************************************************************
            //we want to validate the options (get the ones to show)					
            //******************************************************************************
            this.ValidateResponseList(usersurvey, project);

            this.BuildResponseText(usersurvey, project);
        }
        public void MarkHasOtherOption()
        {
            ResponseList[] list = this.ResponseList;

            if (list != null)
            {
                for (int counter = 0; counter < list.Length; counter++)
                {
                    if (list[counter].OtherOption)
                    {
                        this.DownloadHasOtherOption = true;
                        break;
                    }
                }
            }

            if (this.SurveyQuestionTypeID == Globals.QUESTIONTYPE_STATION_ROSTER)
            {
                if (this.SearchMarketRoster)
                {
                    this.DownloadHasOtherOption = true;

                }
            }    
        }
        public void MarkHasWeights()
        {
            ResponseList[] list = this.ResponseList;

            if (list != null)
            {
                for (int counter = 0; counter < list.Length; counter++)
                {
                    if (list[counter].WeightValue != 0)
                    {
                        this.DownloadHasWeights = true;
                        break;
                    }
                }
            }
        }
        public void MarkNumDataColumns(UserSurveyData[] surveyData)
        {
            //used in survey data download
            this.DownloadNumColumns = 1;

        }


        public bool MultiMarketQuestion()
        {
            Project project = new CMM.Project(this.ProjectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

            //only if is a multip market project and we want to break out by market
            if ((salesOrder.MultiMarketProject) && (this.SeperateResponseListByMarket))
            {
                return true;
            }

            return false;
        }

        public SurveyMarket[] GetSurveyMarketList()
        {
            Project project = new CMM.Project(this.ProjectID);
            return SurveyMarket.List(project.SalesOrderID);
        }

        public int GetSalesOrder()
        {
            Project project = new CMM.Project(this.ProjectID);
            return project.SalesOrderID;
        }

        #region


        public SurveyQuestion CopyQuestion(bool copyResponseList = true)
        {
            int surveyQuestionID = SurveyQuestion.Copy(this.ProjectID, this.SurveyQuestionID, copyResponseList);
            SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);
            return surveyQuestion;
        }
        public static void CopyFilters(SurveyQuestion fromSurveyQuestion, SurveyQuestion toSurveyQuestion)
        {
            Project fromSurvey = new Project(fromSurveyQuestion.ProjectID, "all");

            for (int optionCounter = 0; optionCounter < fromSurvey.Filters.Length; optionCounter++)
            {
                #region
                Filters filter = fromSurvey.Filters[optionCounter];
                filter.GetParams();

                if (filter.SurveyQuestionID == fromSurveyQuestion.SurveyQuestionID)
                {
                    Filters newFilter = new Filters();

                    newFilter.ProjectID = fromSurvey.ProjectID;
                    newFilter.SurveyQuestionID = toSurveyQuestion.SurveyQuestionID;
                    newFilter.Add();

                    for (int paramCounter = 0; paramCounter < filter.FilterOptions.Length; paramCounter++)
                    {
                        #region
                        FilterOptions option = filter.FilterOptions[paramCounter];
                        //add it and get the id
                        FilterOptions newOption = new FilterOptions();
                        newOption.SurveyOptionID = newFilter.SurveyOptionID;
                        newOption.OptionSurveyQuestionID = option.OptionSurveyQuestionID;
                        newOption.OptionSurveyQuotaID = option.OptionSurveyQuotaID;
                        newOption.OptionValues = option.OptionValues;
                        newOption.OptionOperator = option.OptionOperator;
                        newOption.OptionValueSurveyQuestionID2 = option.OptionValueSurveyQuestionID2;
                        newOption.OptionSurveyID = option.OptionSurveyID;
                        newOption.OtherOptionValue = option.OtherOptionValue;
                        newOption.Add();
                        #endregion
                    }



                }

                #endregion
            }



        }
        public static SurveyQuestion[] TemplateList()
        {

            SurveyQuestion[] surveyQuestionList = Project.LoadQuestions(0);
            return surveyQuestionList;
        }
        public static string MakeTemplate()
        {
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SurveyQuestionID"));
            string description = CMM.Functions.FormData("Description");

            if (string.IsNullOrEmpty(description))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a description");

            }

            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            int newSurveyQuestionID = surveyQuestion.Copy(0, true);
            SurveyQuestion newSurveyQuestion = new SurveyQuestion(newSurveyQuestionID);
            newSurveyQuestion.Update("Description", description);



            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string RemoveTemplate()
        {
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SurveyQuestionID"));
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            surveyQuestion.Remove(surveyQuestion.ProjectID);



            return CMM.JSON.jsonWrite(true, "success");

        }
        public int Copy(int toProjectID, bool copyResponseList = true)
        {
            return SurveyQuestion.Copy(toProjectID, this.SurveyQuestionID, copyResponseList);

        }
        public static int Copy(int toSurveyID, int fromSurveyQuestionID, bool copyResponseList = true)
        {
            DatabaseConnect data = new DatabaseConnect();
            int surveyQuestionID = 0;

            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyquestion-copy");
                data.AddParam("@ProjectID", toSurveyID);
                data.AddParam("@CopySurveyQuestionID", fromSurveyQuestionID);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                surveyQuestionID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestion.Copy", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            //now copy the ResponseList
            if (copyResponseList)
            {
                CMM.ResponseList.Copy(surveyQuestionID, fromSurveyQuestionID);
            }

            return surveyQuestionID;

        }
        public static string RotateSurveyQuestions(Project project, int userSurveyID)
        {
            string questionOrder = "";
            string _questionIDOrder = "";
            int _location = 0;
            int lastLocation = 0;

            SurveyQuestion[] temp = new SurveyQuestion[project.SurveyQuestions.Length];

            //copy all the data
            Array.Copy(project.SurveyQuestions, temp, project.SurveyQuestions.Length);


            //Now Rotate	
            questionOrder = RotateSurveyQuestionsProcess(ref temp, 0, ref lastLocation, userSurveyID);
            questionOrder = Functions.cmm_cleanList(questionOrder);


            //put the new question order into an array	
            string[] _questions;
            _questions = Functions.Split(questionOrder, ",");


            //loop through the new question order
            for (int counter = 0; counter < _questions.Length; counter++)
            {
                _location = Functions.cmm_cint(_questions[counter]);

                _questionIDOrder += temp[_location].SurveyQuestionID + ",";
            }

            return _questionIDOrder;
        }

        public static SurveyQuestion[] SurveyQuestionList(int projectID, string listType = "")
        {
            //get the list
            SurveyQuestion[] surveyQuestionList = Project.LoadQuestions(projectID);
            SurveyQuestion[] returnQuestionList = new SurveyQuestion[0];

            int totalQuestions = 0;
            int questionCounter = 0;
            //find how many questions
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;

                switch (listType)
                {
                    case "blocks":
                        #region
                        if (questionType.ShowBlockOption)
                        {
                            surveyQuestion.ShowInDropDown = true;
                            break;
                        }
                        #endregion
                        break;
                    case "header":
                        #region                       
                        //turn of block questions
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_HEADER:
                                surveyQuestion.ShowInDropDown = true;
                                break;
                        }
                        #endregion
                        break;
                    case "valid-landing":
                        #region
                        //by default they are all good
                        surveyQuestion.ShowInDropDown = true;

                        //turn of block questions
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_ROTATE:
                            case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                            case Globals.QUESTIONTYPE_GROUP:
                                surveyQuestion.ShowInDropDown = false;
                                break;
                        }
                        #endregion
                        break;
                    case "responselist":
                        surveyQuestion.ShowInDropDown = questionType.HasResponseList;
                        break;
                    case "filterlist":

                        SurveyQuestionType questionType2 = surveyQuestion.SurveyQuestionType;
                        surveyQuestion.ShowInDropDown = questionType2.HasData;
                        if ((surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_MATRIX) & (surveyQuestion.BlockSurveyQuestionID == 0))
                        {
                            surveyQuestion.ShowInDropDown = true;
                        }
                        break;
                    case "sessions":
                        #region
                        //by default they are all good
                        surveyQuestion.ShowInDropDown = false;

                        //turn of block questions
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_FG_DAY_SESSION:

                                surveyQuestion.ShowInDropDown = true;
                                break;
                        }
                        #endregion
                        break;
                    case "dial":
                        surveyQuestion.ShowInDropDown = false;
                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                            case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                                surveyQuestion.ShowInDropDown = true;
                                break;
                        }
                        break;
                    default: //all
                        surveyQuestion.ShowInDropDown = true;
                        break;
                }

                if (surveyQuestion.ShowInDropDown)
                {
                    totalQuestions++;
                }
                #endregion           
            }

            returnQuestionList = new SurveyQuestion[totalQuestions];

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                if (surveyQuestion.ShowInDropDown)
                {
                    returnQuestionList[questionCounter] = surveyQuestion;
                    questionCounter++;
                }
                #endregion
            }

            return returnQuestionList;

        }

        public static SurveyQuestion[] SurveyQuestionListResponseList(int projectID)
        {
            //get the list
            SurveyQuestion[] surveyQuestionList = Project.LoadQuestions(projectID);
            SurveyQuestion[] returnQuestionList = new SurveyQuestion[0];

            int questionCounter = 0;
            //find how many questions
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                if (questionType.HasResponseList)
                {
                    questionCounter++;
                }
                #endregion           
            }

            returnQuestionList = new SurveyQuestion[questionCounter];

            questionCounter = 0;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                if (questionType.HasResponseList)
                {
                    returnQuestionList[questionCounter] = surveyQuestion;
                    questionCounter++;
                }

                #endregion
            }

            return returnQuestionList;

        }
        public static SurveyQuestion[] SurveyQuestionListDataQuestions(int projectID)
        {
            //get the list
            SurveyQuestion[] surveyQuestionList = Project.LoadQuestions(projectID);
            SurveyQuestion[] returnQuestionList = new SurveyQuestion[0];

            int questionCounter = 0;
            //find how many questions
            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                if (questionType.HasData)
                {
                    questionCounter++;
                }
                #endregion           
            }

            returnQuestionList = new SurveyQuestion[questionCounter];

            questionCounter = 0;

            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                #region
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];

                
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;
                if (questionType.HasData)
                {
                    returnQuestionList[questionCounter] = surveyQuestion;
                    questionCounter++;
                }

                #endregion
            }

            return returnQuestionList;

        }
        public static DropDownData[] DropDownList(SurveyQuestion[] surveyQuestionList, bool showChooseQuestion = true, string headerCaption = "")
        {
            int rowCounter = 0;
            DropDownData[] dropDownList = null;

            if ((showChooseQuestion) || (!string.IsNullOrEmpty(headerCaption)))
            {
                dropDownList = new DropDownData[surveyQuestionList.Length + 1];
                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = "0";
                if (!string.IsNullOrEmpty(headerCaption))
                {
                    dropDownList[rowCounter].DropDownDescription = "-- " + headerCaption + " --";
                }
                else
                {
                    dropDownList[rowCounter].DropDownDescription = "-- Choose Question --";
                }

                rowCounter++;
            }
            else
            {
                dropDownList = new DropDownData[surveyQuestionList.Length];
            }





            for (int counter = 0; counter < surveyQuestionList.Length; counter++)
            {
                SurveyQuestion surveyQuestion = surveyQuestionList[counter];
                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = surveyQuestion.SurveyQuestionID.ToString();
                dropDownList[rowCounter].DropDownDescription = surveyQuestion.StoreQuestion;
                rowCounter++;
            }

            return dropDownList;


        }

        public static string RotateSurveyQuestionsProcess(ref SurveyQuestion[] temp, int startLocation, ref int lastLocation, int userSurveyID)
        {
            int groupNum = 0;
            string sGroupQuestions = "";
            string[] arrGroup = new string[0];
            string sQuestionLocations = "";
            int totalGroups = 0;
            long[] arrRotate = new long[1];
            long nRand = 0;
            long nLocation = 0;

            //this will start looking at the location send in	

            for (int questionCounter = startLocation; questionCounter < temp.Length; questionCounter++)
            {
                lastLocation = questionCounter;

                //get the question type of the question               
                switch (temp[questionCounter].SurveyQuestionTypeID)
                {
                    #region

                    case Globals.QUESTIONTYPE_GROUP: //2 - Group
                        if (temp[questionCounter].BlockSurveyQuestionID > 0)
                        {
                            goto Finished;
                        }
                        else
                        {
                            //This will track the number of rotate groups we have
                            //groupNum = arrGroup.Length;
                            groupNum++;
                            Array.Resize(ref arrGroup, groupNum + 1);
                            sGroupQuestions = RotateSurveyQuestionsProcess(ref temp, questionCounter + 1, ref lastLocation, userSurveyID);
                            arrGroup[groupNum] = sGroupQuestions;
                            questionCounter = lastLocation;
                        }
                        break;
                    case Globals.QUESTIONTYPE_ROTATE:   //3 - Rotate
                        if (temp[questionCounter].BlockSurveyQuestionID > 0)
                        {
                            sQuestionLocations = Functions.cmm_rotate(sQuestionLocations, ",", temp[questionCounter].SurveyQuestionID + userSurveyID);
                            goto Finished;
                        }
                        else
                        {
                            //This will track the number of rotate groups we have
                            // groupNum = arrGroup.Length;
                            groupNum++;
                            Array.Resize(ref arrGroup, groupNum + 1);
                            sGroupQuestions = RotateSurveyQuestionsProcess(ref temp, questionCounter + 1, ref lastLocation, userSurveyID);
                            arrGroup[groupNum] = sGroupQuestions;
                            questionCounter = lastLocation;
                        }
                        break;
                    case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                        if (temp[questionCounter].BlockSurveyQuestionID > 0)
                        {
                            //for coin flip gorups, rotate, and then grab the first one
                            sQuestionLocations = Functions.cmm_rotate(sQuestionLocations, ",", temp[questionCounter].SurveyQuestionID + userSurveyID);
                            string[] splitQuestionLocations = Functions.Split(sQuestionLocations);
                            if (splitQuestionLocations.Length >= 1)
                            {//grab the first on
                                sQuestionLocations = splitQuestionLocations[0];
                            }
                            goto Finished;
                        }
                        else
                        {
                            //This will track the number of rotate groups we have
                            // groupNum = arrGroup.Length;
                            groupNum++;
                            Array.Resize(ref arrGroup, groupNum + 1);
                            sGroupQuestions = RotateSurveyQuestionsProcess(ref temp, questionCounter + 1, ref lastLocation, userSurveyID);
                            arrGroup[groupNum] = sGroupQuestions;
                            questionCounter = lastLocation;
                        }
                        break;
                    default:
                        totalGroups = arrGroup.Length;
                        arrRotate = new long[totalGroups];

                        if (startLocation == 0)
                        {
                            for (int rotateCounter = 0; rotateCounter < arrRotate.Length; rotateCounter++)
                            {
                                arrRotate[rotateCounter] = rotateCounter;
                            }
                        }
                        else
                        {
                            for (int rotateCounter = 0; rotateCounter < arrRotate.Length; rotateCounter++)
                            {
                                nRand = Functions.RandomNumber(arrRotate.Length - 1, rotateCounter + 1);
                                while (Functions.cmm_clng(arrRotate[nRand]) > 0)
                                {
                                    nRand = Functions.RandomNumber(arrRotate.Length - 1, rotateCounter);
                                }
                                arrRotate[nRand] = rotateCounter;
                            }
                        }

                        for (int counter2 = 0; counter2 < arrRotate.Length; counter2++)
                        {
                            nLocation = arrRotate[counter2];
                            sQuestionLocations = sQuestionLocations + "," + arrGroup[nLocation] + ",";
                        }

                        sQuestionLocations = sQuestionLocations + "," + questionCounter + ",";
                        sQuestionLocations = Functions.cmm_cleanList(sQuestionLocations);

                        arrGroup = null;
                        arrGroup = new string[0];
                        break;
                        #endregion
                }
            }
        Finished:

            totalGroups = arrGroup.Length;
            arrRotate = new long[arrGroup.Length];

            if (startLocation == 0)
            {
                for (int nRotateCounter = 0; nRotateCounter < arrRotate.Length; nRotateCounter++)
                {
                    arrRotate[nRotateCounter] = nRotateCounter;
                }
            }
            else
            {
                for (int rotateCounter = 0; rotateCounter < arrRotate.Length; rotateCounter++)
                {
                    try
                    {
                        int internalCounter = 2;

                        nRand = Functions.RandomNumber(arrRotate.Length - 1, rotateCounter + 1);

                        while (Functions.cmm_clng(arrRotate[nRand]) > 0)
                        {
                            internalCounter++;
                            nRand = Functions.RandomNumber(arrRotate.Length - 1, internalCounter);
                        }
                        arrRotate[nRand] = rotateCounter;
                    }
                    catch
                    {
                    }
                }

            }


            for (int counter = 0; counter < arrRotate.Length; counter++)
            {
                nLocation = arrRotate[counter];
                sQuestionLocations = sQuestionLocations + "," + arrGroup[nLocation] + ",";
            }

            sQuestionLocations = Functions.cmm_cleanList(sQuestionLocations);
            return sQuestionLocations;
        }
       
        public static void RemoveMultipleQuestions(int surveyID, string sqList)
        {
            //this will bring in a string of IDs and we will split them into 
            //and array and then we will update the ORDER based on the order 
            //they come in
            string[] splitOrder = Functions.Split(sqList, ",");
            int surveyQuestionID = 0;
            CMM.Project project = new CMM.Project(surveyID);
            project.LoadQuestions();

            for (int counter = 0; counter < splitOrder.Length; counter++)
            {
                surveyQuestionID = Functions.cmm_cint(splitOrder[counter]);
                if (surveyQuestionID > 0)
                {
                    SurveyQuestion surveyQuestion = project.GetSurveyQuestion(surveyQuestionID);

                    if (surveyQuestion.SurveyQuestionID > 0)
                    {
                        surveyQuestion.Remove(surveyID);
                    }
                }
            }

            SurveyQuestion.ReOrder(surveyID);


        }
        public static string FindReplaceUpdateParams()
        {
            string[] surveyQuestionParamList = CMM.Functions.Split(Functions.FormData("SurveyQuestionParamID"));

            for (int counter = 0; counter < surveyQuestionParamList.Length; counter++)
            {
                int surveyQuestionParamID = Functions.cmm_cint(surveyQuestionParamList[counter]);
                if (surveyQuestionParamID > 0)
                {
                    CustomParam param = new CustomParam(surveyQuestionParamID);
                    string newEnglishValue = Functions.FormData("ParamValue" + surveyQuestionParamID);
                    string newSpanishValue = Functions.FormData("SpanishParamValue" + surveyQuestionParamID);
                    param.Update("ParamValue", newEnglishValue);
                    param.Update("SpanishParamValue", newSpanishValue);

                }

            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static void MoveQuestion(int surveyID, string moveFromSurveyQuestionIDList, int moveToSurveyQuestionID)
        {
            int tempShowOrder = 1;
            string[] moveFromSurveyQuestionArray = Functions.Split(moveFromSurveyQuestionIDList);

            //first let's load the move to SurveyQuestion and get it's current order

            //first things first, let's reorder
            SurveyQuestion.ReOrder(surveyID);

            CMM.SurveyQuestion moveToSurveyQuestion = new CMM.SurveyQuestion(moveToSurveyQuestionID);
            moveToSurveyQuestion.Update("TempShowOrder", tempShowOrder);

            for (int counter = 0; counter < moveFromSurveyQuestionArray.Length; counter++)
            {
                int moveFromSurveyQuestionID = Functions.cmm_cint(moveFromSurveyQuestionArray[counter]);
                if (moveFromSurveyQuestionID > 0)
                {
                    CMM.SurveyQuestion moveFromSurveyQuestion = new CMM.SurveyQuestion(moveFromSurveyQuestionID);
                    if (moveFromSurveyQuestion.SurveyQuestionID > 0)
                    {
                        moveFromSurveyQuestion.Update("TempShowOrder", tempShowOrder);
                        moveFromSurveyQuestion.Update("QuestionOrder", moveToSurveyQuestion.QuestionOrder);

                    }
                }

            }
            SurveyQuestion.ReOrder(surveyID);


        }
        public static void ReOrder(int projectID)
        {
            if (projectID == 0)
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyQuestion_Process";
                data.AddParam("@Type", "surveyquestion-reorder");
                data.AddParam("@ProjectID", projectID);
                data.Execute(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestion.ReOrder", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }
        public static string JumpToAnchor(int surveyQuestionID)
        {
            string anchorLink = "";

            if (surveyQuestionID == 0)
            {
                return "";
            }

            anchorLink = "&nbsp;&nbsp;<a href=\"#sqid_anchor_" + surveyQuestionID + "\"><img src=\"" + Functions.WebsiteRootLocation() + "images/jump_new.png\"></a>";

            return anchorLink;
        }
        public static void QuickUpdateDataProcessing()
        {
            //get list of sqrid
            string sqidList = Functions.FormData("sqid");
            string[] arrList = Functions.Split(sqidList);

            //loop through all of them
            for (int counter = 0; counter < arrList.Length; counter++)
            {
                int surveyQuestionID = Functions.cmm_cint(arrList[counter]);

                if (surveyQuestionID > 0)
                {
                    //first let's get a copy of the record so we can compare answers and see what we
                    //really need to update
                    SurveyQuestion updateSurveyQuestion = new SurveyQuestion(surveyQuestionID);
                    string spssQuestionText = Functions.FormData("sqid_" + surveyQuestionID + "_SPSSQuestionText");
                    string dpProcessingField = Functions.FormData("sqid_" + surveyQuestionID + "_DataProcessingField");


                    //see if OptionValue is diff
                    if (updateSurveyQuestion.SPSSQuestionText != spssQuestionText)
                    {
                        SurveyQuestion.Update(surveyQuestionID, "SPSSQuestionText", spssQuestionText, true);
                    }


                }
            }
            #endregion
        }

        public static string CopyResponseList()
        {
            //this comes from the intranet and does a copy process

            //do we want to remove the current list or keep it
            string copyOverrideOption = CMM.Functions.FormData("CopyOverrideOption"); //options: keep, remove
            int copyFromType = CMM.Functions.cmm_cint(CMM.Functions.FormData("CopyFromType"));//options 1-current survye, 2-other survey, 3-station, 4-county
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("SurveyQuestionID")); //question to get NEW list
            CMM.SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);
            int copySurveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("CopySurveyQuestionID")); //the question to copy from...if we want this process
            int copyMarketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("CopyMarketID"));
            int responseListMarketID = CMM.Functions.cmm_cint(CMM.Functions.FormData("MarketID"));

            string optionValue = "1";
            bool addCountyOther = CMM.Functions.cmm_cbool(CMM.Functions.FormData("AddCountyOther"));

            //decide if we want to keep the list or not
            switch (Functions.LowerCase(copyOverrideOption))
            {
                case "keep":
                    optionValue = CMM.ResponseList.GetNextOptionValue(surveyQuestionID, null, responseListMarketID);
                    break;
                case "remove":
                    CMM.ResponseList.RemoveAll(surveyQuestionID, responseListMarketID);
                    break;
            }

            switch (copyFromType)
            {
                case 1: //same survey
                case 2: //different survey
                    #region
                    if (copySurveyQuestionID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to select a question to copy from");
                    }
                    CMM.ResponseList.Copy(surveyQuestionID, copySurveyQuestionID, responseListMarketID);
                    break;
                #endregion
                case 3: //station
                    #region
                    string[] stationList = CMM.Functions.Split(CMM.Functions.FormData("AddStationID"));

                    if (copyMarketID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to select a market to copy from");
                    }

                    int stationOrder = 50;

                    for (int counter = 0; counter < stationList.Length; counter++)
                    {
                        #region
                        int stationID = CMM.Functions.cmm_cint(stationList[counter]);
                        if (stationID > 0)
                        {
                            Station station = new Station(stationID);
                            CMM.ResponseList newResponseOption = new CMM.ResponseList();
                            newResponseOption.SurveyQuestionID = surveyQuestionID;

                            //get the user input
                            newResponseOption.OptionValue = Functions.FormData("OptionValue" + stationID);
                            if (!string.IsNullOrEmpty(newResponseOption.OptionValue))
                            {
                                //make sure it's two digits and update the station
                                newResponseOption.OptionValue = Functions.cmm_leadingZeros(newResponseOption.OptionValue, 2);
                                station.Update("TemplateWizardOptionValue", newResponseOption.OptionValue);
                            }
                            else
                            {
                                newResponseOption.OptionValue = stationOrder.ToString();
                                newResponseOption.OptionValue = Functions.cmm_leadingZeros(newResponseOption.OptionValue, 2);
                                stationOrder++;
                            }


                            newResponseOption.EnglishOptionText = Functions.FormData("StationBranding" + stationID);

                            if (string.IsNullOrEmpty(newResponseOption.EnglishOptionText))
                            {
                                newResponseOption.EnglishOptionText = station.StationName + " " + station.Frequency;
                            }
                            else
                            {
                                station.Update("SurveyStationBranding", newResponseOption.EnglishOptionText);
                            }

                            newResponseOption.SpanishOptionText = newResponseOption.EnglishOptionText;
                            newResponseOption.OptionStationID = stationID;
                            newResponseOption.MarketID = responseListMarketID;
                            newResponseOption.Add();
                        }
                        #endregion
                    }

                    //now get the resposne list and make sure everythign has an option value
                    surveyQuestion.GetResponseListByOptionValueOrder(responseListMarketID);
                    int optionShowCounter = 0;
                    for (int counter = 0; counter < surveyQuestion.ResponseList.Length; counter++)
                    {
                        ResponseList responseOption = surveyQuestion.ResponseList[counter];
                        int checkOptionValue = Functions.cmm_cint(responseOption.OptionValue);
                        if (checkOptionValue < 80)
                        {
                            optionShowCounter++;
                            responseOption.Update("ShowOrder", 0);
                            responseOption.Update("TempShowOrder", optionShowCounter);

                        }
                    }
                    CMM.ResponseList.ReOrder(surveyQuestionID, responseListMarketID);

                    #endregion
                    break;
                case 4: //county
                    #region
                    string[] countyList = CMM.Functions.Split(CMM.Functions.FormData("AddCountyID"));
                    if (copyMarketID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, "You need to select a market to copy from");
                    }

                    int countyOptionCounter = 0;
                    for (int counter = 0; counter < countyList.Length; counter++)
                    {
                        #region
                        int countyID = CMM.Functions.cmm_cint(countyList[counter]);

                        if (countyID > 0)
                        {
                            County county = new County(countyID);
                            CMM.ResponseList newResponseOption = new CMM.ResponseList();
                            newResponseOption.SurveyQuestionID = surveyQuestionID;

                            countyOptionCounter++;
                            optionValue = Functions.cmm_leadingZeros(countyOptionCounter, 2);
                            newResponseOption.OptionValue = optionValue;
                            newResponseOption.EnglishOptionText = county.CountyName;
                            newResponseOption.SpanishOptionText = county.CountyName;
                            newResponseOption.MarketID = responseListMarketID;
                            newResponseOption.OptionCountyID = county.CountyID;
                            newResponseOption.Add();
                        }
                        #endregion
                    }

                    if (addCountyOther)
                    {
                        CMM.ResponseList newResponseOption = new CMM.ResponseList();
                        newResponseOption.SurveyQuestionID = surveyQuestionID;
                        newResponseOption.OptionValue = "99";
                        newResponseOption.EnglishOptionText = "Other";
                        newResponseOption.SpanishOptionText = "Other";
                        newResponseOption.MarketID = responseListMarketID;
                        newResponseOption.Add();
                    }

                    #endregion
                    break;
                case 5:  //EVPP
                case 6: //EVPP
                    #region
                    string[] personnelList = CMM.Functions.Split(CMM.Functions.FormData("AddPersonnelID"));


                    int personnelOptionCounter = 0;
                    for (int counter = 0; counter < personnelList.Length; counter++)
                    {
                        #region
                        int personnelID = CMM.Functions.cmm_cint(personnelList[counter]);

                        if (personnelID > 0)
                        {
                            Personnel personnel = new Personnel(personnelID);
                            CMM.ResponseList newResponseOption = new CMM.ResponseList();
                            newResponseOption.SurveyQuestionID = surveyQuestionID;

                            personnelOptionCounter++;
                            optionValue = Functions.cmm_leadingZeros(personnelOptionCounter, 2);
                            newResponseOption.OptionValue = optionValue;
                            newResponseOption.EnglishOptionText = personnel.Name;
                            newResponseOption.SpanishOptionText = personnel.Name;
                            newResponseOption.OptionCountyID = personnel.PersonnelID;
                            newResponseOption.Add();
                        }
                        #endregion
                    }

                    if (addCountyOther)
                    {
                        CMM.ResponseList newResponseOption = new CMM.ResponseList();
                        newResponseOption.SurveyQuestionID = surveyQuestionID;
                        newResponseOption.OptionValue = "99";
                        newResponseOption.EnglishOptionText = "Other";
                        newResponseOption.SpanishOptionText = "Other";
                        newResponseOption.MarketID = responseListMarketID;
                        newResponseOption.Add();
                    }

                    #endregion
                    break;
            }

            //Reorder
            CMM.ResponseList.ReOrder(surveyQuestionID, responseListMarketID);

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static string GetIncrementValue(string incrementType, string lastValue, string questionText)
        {
            string returnValue = "";

            switch (incrementType)
            {
                case "Alpha":
                    if (string.IsNullOrEmpty(lastValue))
                    {
                        returnValue = "A";
                    }
                    else
                    {
                        int asciiNumber = (int)lastValue[0];
                        asciiNumber++;
                        returnValue = Char.ConvertFromUtf32(asciiNumber);
                    }

                    break;
                case "Numeric1":
                    int tempValue1 = CMM.Functions.cmm_cint(lastValue);
                    tempValue1++;
                    returnValue = tempValue1.ToString();
                    break;
                case "Numeric2":
                    int tempValue2 = CMM.Functions.cmm_cint(lastValue);
                    tempValue2++;
                    returnValue = tempValue2.ToString();
                    returnValue = Functions.cmm_leadingZeros(returnValue, 2);
                    break;
                case "QuestionText":
                    //for this one we will bring in the current value and format it
                    returnValue = Functions.cmm_replace(questionText, " ", "_", true);
                    break;

            }




            return returnValue;
        }
        public static string CreateDuplicates(int surveyQuestionID, string optionText)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
            string[] optionList = Functions.Split(optionText, "line");
            string labelTemplate = Functions.FormData("LabelTemplate");
            string incrementType = Functions.FormData("IncrementType");

            int tempOrder = 0;
            int recordCounter = 0;
            string questionLabeValue = "";
            string storeQuestion = "";

            //make sure we have a survey question
            if (surveyQuestion.SurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem.  Process stopped");
            }

            //make sure we have some options
            if (optionList.Length == 0)
            {
                return CMM.JSON.jsonWrite(false, "You don't have any text in the box");
            }


            //make sure they select an incrment type
            if (string.IsNullOrEmpty(incrementType))
            {
                return CMM.JSON.jsonWrite(false, "Make sure you select an increment type");
            }

            //make sure there is a question label
            if (incrementType != "PIPE")
            {
                if (labelTemplate.Length == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Please enter something in the Label Template (include {X})");
                }

                //make sure they have the label tag
                if (!Functions.cmm_stringExists(labelTemplate, "{X}"))
                {
                    return CMM.JSON.jsonWrite(false, "You didn't enter the {X} value");
                }
            }


            if (incrementType == "PIPE")
            {
                //if there is not text originally, then add the first one here
                if (string.IsNullOrEmpty(surveyQuestion.EnglishText))
                {
                    recordCounter = 0;
                    string text = Functions.cmm_cstr(optionList[recordCounter]);
                    string[] arrayText = Functions.Split(text, "|");
                    string writeQuestionText = "";

                    if (arrayText.Length == 2)
                    {
                        storeQuestion = Functions.cmm_cstr(arrayText[0]);
                        writeQuestionText = Functions.cmm_cstr(arrayText[1]);

                        if (!string.IsNullOrEmpty(writeQuestionText))
                        {
                            surveyQuestion.Update("EnglishText", writeQuestionText);
                            surveyQuestion.Update("StoreQuestion", storeQuestion);
                            recordCounter++;
                        }
                    }
                }

                for (int counter = recordCounter; counter < optionList.Length; counter++)
                {
                    string text = Functions.cmm_cstr(optionList[recordCounter]);
                    string[] arrayText = Functions.Split(text, "|");
                    string writeQuestionText = "";

                    if (arrayText.Length == 2)
                    {
                        storeQuestion = Functions.cmm_cstr(arrayText[0]);
                        writeQuestionText = Functions.cmm_cstr(arrayText[1]);

                        if (!string.IsNullOrEmpty(writeQuestionText))
                        {
                            tempOrder++;
                            SurveyQuestion copySurveyQuestion = surveyQuestion.CopyQuestion(true);
                            copySurveyQuestion.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                            copySurveyQuestion.Update("TempShowOrder", tempOrder);
                            copySurveyQuestion.Update("EnglishText", writeQuestionText);
                            copySurveyQuestion.Update("StoreQuestion", storeQuestion);
                        }
                    }
                }

            }
            else
            {
                //if there is not text originally, then add the first one here
                if (string.IsNullOrEmpty(surveyQuestion.EnglishText))
                {
                    recordCounter = 0;
                    string text = Functions.cmm_cstr(optionList[recordCounter]);

                    if (!string.IsNullOrEmpty(text))
                    {
                        surveyQuestion.Update("EnglishText", text);

                        //get the next question label, and then update
                        questionLabeValue = GetIncrementValue(incrementType, questionLabeValue, text);
                        storeQuestion = Functions.cmm_replace(labelTemplate, "{X}", questionLabeValue);
                        surveyQuestion.Update("StoreQuestion", storeQuestion);

                        recordCounter++;
                    }
                }

                for (int counter = recordCounter; counter < optionList.Length; counter++)
                {
                    string text = Functions.cmm_cstr(optionList[counter]);

                    if (!string.IsNullOrEmpty(text))
                    {
                        tempOrder++;
                        SurveyQuestion copySurveyQuestion = surveyQuestion.CopyQuestion(true);
                        copySurveyQuestion.Update("QuestionOrder", surveyQuestion.QuestionOrder);
                        copySurveyQuestion.Update("TempShowOrder", tempOrder);
                        copySurveyQuestion.Update("EnglishText", text);

                        //get the next question label, and then update
                        questionLabeValue = GetIncrementValue(incrementType, questionLabeValue, text);
                        storeQuestion = Functions.cmm_replace(labelTemplate, "{X}", questionLabeValue);
                        copySurveyQuestion.Update("StoreQuestion", storeQuestion);

                    }
                }

            }




            SurveyQuestion.ReOrder(surveyQuestion.ProjectID);
            return CMM.JSON.jsonWrite(true, "success");
        }


        public static bool HasScreenNameQuestion(Project project)
        {//djr 4.9.18

            if (project.SurveyQuestions.Length == 0)
            {
                project.LoadQuestions();
            }

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];
                if (surveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_SCREEN_NAME)
                {
                    return true;
                }
            }

            return false;
        }

        public static string SessionRenumberQuestions(int surveyQuestionID = 0)
        {
            SurveyQuestion surveyQuestion = new SurveyQuestion();
            if (surveyQuestionID == 0)
            {
                surveyQuestionID = CMM.Functions.cmm_cint(Functions.FormData("sqid"));
            }

            surveyQuestion = new SurveyQuestion(surveyQuestionID);
            if (surveyQuestion.SurveyQuestionID == 0)
            {
                return JSON.jsonWrite(false, "Invalid SQID");
            }

            if (surveyQuestion.SurveyQuestionTypeID != Globals.QUESTIONTYPE_FG_DAY_SESSION)
            {
                return JSON.jsonWrite(false, "Can only ReNumber Session Questions");
            }

            if (surveyQuestion.SessionNumber == 0)
            {
                return JSON.jsonWrite(false, "Need to enter a session number first");
            }

            //get the project
            Project project = new CMM.Project(surveyQuestion.ProjectID);

            //get the questions
            project.LoadQuestions();

            //loop thorugh questions
            int sessionNumber = 0;
            bool foundQuestion = false;
            int questionNumber = 0;

            for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
            {
                SurveyQuestion tempSurveyQuestion = project.SurveyQuestions[counter];

                //find the start (the survey question passed in)
                if (tempSurveyQuestion.SurveyQuestionID == surveyQuestionID)
                {
                    foundQuestion = true;
                    sessionNumber = surveyQuestion.SessionNumber;
                }

                //if we have found the question to start on its not the original one
                if ((foundQuestion) && (tempSurveyQuestion.SurveyQuestionID != surveyQuestionID))
                {
                    //if we are at the next session, we are done
                    if (tempSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                    {
                        return JSON.jsonWrite(true, "success");
                    }

                    //otherwise, let's renumber
                    questionNumber++;

                    //get the first char of the name and see if it's a number
                    string firstCharacter = Functions.cmm_left(tempSurveyQuestion.StoreQuestion, 1);
                    string useQuestionName = "";

                    //if the first character is a letter, then we will use the whole thing as the question name
                    if (!Functions.cmm_isNumeric(firstCharacter))
                    {
                        useQuestionName = tempSurveyQuestion.StoreQuestion;
                    }
                    else
                    {
                        //we will assume it's already numbered and find the first "_"
                        int underscoreLocation = Functions.FindStringLocation(tempSurveyQuestion.StoreQuestion, "_", false);

                        //if we can't find the underscore, can't continue
                        if (underscoreLocation == 0)
                        {
                            return JSON.jsonWrite(false, "Renumber couldn't be completed.  Problem with question name " + tempSurveyQuestion.StoreQuestion);
                        }

                        useQuestionName = Functions.cmm_right(tempSurveyQuestion.StoreQuestion, tempSurveyQuestion.StoreQuestion.Length - underscoreLocation);
                    }

                    //Get Rid of Underscores and trim
                    useQuestionName = Functions.cmm_cstr(Functions.cmm_replace(useQuestionName, "_", " "));

                    //build the name and replace spaces with underscores
                    string newQuestionName = sessionNumber + "." + questionNumber + "_" + useQuestionName;
                    newQuestionName = Functions.cmm_replace(newQuestionName, " ", "_");

                    tempSurveyQuestion.Update("StoreQuestion", newQuestionName);
                }

            }

            return JSON.jsonWrite(true, "success");



        }

        public CustomParam[] GetParams(Project project)
        {
            return project.GetCustomParamList(this.SurveyQuestionID);
        }

        public string ValidateExtremeWrite(string processType = "")
        {
            string[] notesArray = Functions.Split(this.ValidationNotes, "|");
            string validateWrite = "";
            int questionErrors = 0;

            //if we have some errors
            if (notesArray.Length > 0)
            {
                validateWrite += "<ul>" + System.Environment.NewLine;
                for (int noteCounter = 0; noteCounter < notesArray.Length; noteCounter++)
                {
                    string note = notesArray[noteCounter];
                    if (!string.IsNullOrEmpty(note))
                    {
                        validateWrite += "<ol>" + System.Environment.NewLine;
                        validateWrite += note + System.Environment.NewLine;
                        validateWrite += "</ol>" + System.Environment.NewLine;
                        questionErrors++;
                    }

                }
                validateWrite += "</ul>" + System.Environment.NewLine;
            }

            if (processType == "sq")
            {
                if (questionErrors > 0)
                {
                    validateWrite = "<div class=\"alert alert-danger text-center\">There is/are " + questionErrors + " error(s)</div><br>" + validateWrite;
                }
                else
                {
                    validateWrite = "<div class=\"alert alert-success text-center\">Good Job! No Errors</div>";
                }

            }

            return validateWrite;
        }
        public void ValidateExtremeGlobalParameters(Project project)
        {
            CustomParam[] paramList = this.GetParams(project);

            if (paramList.Length == 0)
            {
                this.ValidationErrors++;
                this.ValidationNotes += "There are no parameters setup for this question|";

            }
        }
        public void ValidateExtremeQuotacheck(Project project)
        {
            if ((project.Quotas == null) || (project.Quotas.Length == 0))
            {
                project.LoadQuotas();
            }

            int numQuotas = 0;

            //This will just make sure they have valid quotas checked
            for (int groupCounter = 0; groupCounter < project.Quotas.Length; groupCounter++)
            {
                #region
                QuotaGroup quotaGroup = project.Quotas[groupCounter];


                //check to see if the quota is used for this question
                if (quotaGroup.CheckSurveyQuestionID == this.SurveyQuestionID)
                {
                    //be default, the group isn't valid
                    numQuotas++;
                }
            }

            if (numQuotas == 0)
            {
                this.ValidationErrors++;
                this.ValidationNotes += "This Quota Check has no Quotas Selected|";

            }

        }
        public void ValidateExtremeResponseList(Project project)
        {
            if (this.Param_ResponseListSurveyQuestionID > 0)
            {
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.Param_ResponseListSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The RESPONSE LIST you want to use doesn't exist in this survey|";
                }
            }

            if (this.ResponseList != null)
            {
                for (int counter = 0; counter < this.ResponseList.Length; counter++)
                {
                    ResponseList response = this.ResponseList[counter];

                    if (string.IsNullOrEmpty(response.OptionValue))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "One or more RESPONSE LIST options don't have an Option Value|";
                        break;
                    }

                }
            }




        }
        public void ValidateExtremeLanguage(Project project)
        {
            int validateLocation = 0;

            switch (project.Language)
            {
                #region
                case Globals.LANGUAGE_ENGLISH:
                    #region
                    if (string.IsNullOrEmpty(this.EnglishText))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "No English Text|";
                    }
                    else
                    {
                        validateLocation = Functions.CheckUnicode(this.EnglishText);
                        if (validateLocation > 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The English Question Text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
                        }
                    }
                    break;
                #endregion
                case Globals.LANGUAGE_SPANISH:
                    #region
                    if (string.IsNullOrEmpty(this.SpanishText))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "No Spanish Text|";
                    }
                    else
                    {
                        validateLocation = Functions.CheckUnicode(this.SpanishText);
                        if (validateLocation > 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The Spanish Question Text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
                        }
                    }
                    break;
                #endregion
                case Globals.LANGUAGE_BOTH:
                    #region
                    if (string.IsNullOrEmpty(this.EnglishText))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "No English Text|";
                    }
                    else
                    {
                        validateLocation = Functions.CheckUnicode(this.EnglishText);
                        if (validateLocation > 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The English Question Text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
                        }
                    }
                    if (string.IsNullOrEmpty(this.SpanishText))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "No Spanish Text|";
                    }
                    else
                    {
                        validateLocation = Functions.CheckUnicode(this.SpanishText);
                        if (validateLocation > 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The Spanish Question Text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
                        }
                    }
                    break;
                    #endregion
                    #endregion
            }

            validateLocation = Functions.CheckUnicode(this.SPSSQuestionText);
            if (validateLocation > 0)
            {
                this.ValidationErrors++;
                this.ValidationNotes += "The Data Table Question text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
            }

        }
        public void ValidateExtremeGroupBlocks(Project project)
        {
            //this will make sure that the group questions have valid beginnin and ends
            /* loop through all questions until we find this group, and then check to make sure there is an END and it's after */

            //if we are at an END of  a gropu
            if (this.BlockSurveyQuestionID > 0)
            {
                SurveyQuestion findStartSurveyQuestion = project.GetSurveyQuestion(this.BlockSurveyQuestionID);

                if (findStartSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "There is no START BLOCK";
                    return;
                }

                if (findStartSurveyQuestion.QuestionOrder > this.QuestionOrder)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The END Block is before the START block|";
                    return;
                }
                return;
            }
            else //start block
            {
                //if we are at the start
                for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                {
                    SurveyQuestion findEndSurveyQuestion = project.SurveyQuestions[counter];

                    //found it
                    if (this.SurveyQuestionID == findEndSurveyQuestion.BlockSurveyQuestionID)
                    {
                        if (findEndSurveyQuestion.QuestionOrder < this.QuestionOrder)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The END Block is before the START block|";
                            return;
                        }
                        return; //we are good
                    }


                }
                this.ValidationErrors++;
                this.ValidationNotes += "There is no END Block|";
                return;
            }

        }
        public void ValidateExtreme(Project project)
        {
            this.ValidationErrors = 0;
            this.ValidationNotes = "";

            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_CHECK_AUDIO:
                case Globals.QUESTIONTYPE_PDF_NOTES:
                case Globals.QUESTIONTYPE_JUMP_TO_LABEL:
                //these don't have anything to check
                #region
                // nothign to check
                #endregion
                case Globals.QUESTIONTYPE_GLOBAL_PARAMETERS:
                    #region

                    #endregion
                    //make sure 
                    return;
                case Globals.QUESTIONTYPE_AUDIO:
                case Globals.QUESTIONTYPE_VIDEO:
                case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                case Globals.QUESTIONTYPE_IMAGE:
                case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                    #region
                    this.ValidateExtremeLanguage(project);
                    this.ValidateExtremeResponseList(project);

                    if (string.IsNullOrEmpty(this.Param_Filename))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "No Media File exists<br>";
                    }
                    else
                    {
                        //make sure it exists
                        if (!CMM.Media.SurveyMediaFileExits(this.ProjectID, this.Param_Filename))
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The media file doesn't exist in the proper folder<br>";
                        }

                    }

                    if ((this.Param_PlayLength == 99) && (this.SurveyQuestionTypeID != Globals.QUESTIONTYPE_AUDIO))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "You need to enter the exact length of the Montage/Hook|";
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_HEADER:
                    #region
                    this.ValidateExtremeLanguage(project);

                    /* see if the [FILL] variable is in the Header */
                    bool fillFound;
                    switch (project.Language)
                    {
                        case Globals.LANGUAGE_ENGLISH:
                            fillFound = Functions.cmm_stringExists(this.EnglishText, "[FILL]");
                            if (!fillFound)
                            {
                                this.ValidationErrors++;
                                this.ValidationNotes += "There is no [FILL] value in the Header|";
                            }
                            break;
                        case Globals.LANGUAGE_SPANISH:
                            fillFound = Functions.cmm_stringExists(this.SpanishText, "[FILL]");
                            if (!fillFound)
                            {
                                this.ValidationErrors++;
                                this.ValidationNotes += "There is no [FILL] value in the Header|";
                            }
                            break;
                        case Globals.LANGUAGE_BOTH:
                            fillFound = Functions.cmm_stringExists(this.EnglishText, "[FILL]");
                            if (!fillFound)
                            {
                                this.ValidationErrors++;
                                this.ValidationNotes += "There is no [FILL] value in the English Text|";
                            }

                            fillFound = Functions.cmm_stringExists(this.SpanishText, "[FILL]");
                            if (!fillFound)
                            {
                                this.ValidationErrors++;
                                this.ValidationNotes += "There is no [FILL] value in the Spanish Text|";
                            }
                            break;


                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                    #region

                    if (string.IsNullOrEmpty(this.SessionStartDateTime))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Need to Enter a Session Start Time|";
                    }

                    if (string.IsNullOrEmpty(this.SessionEndDateTime))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Need to Enter a Session End Time|";
                    }

                    if (string.IsNullOrEmpty(this.SessionTimeZone))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Need to Enter a Session Time Zone|";
                    }

                    //check if there is a bad session number or duplicates
                    if (this.SessionNumber == 0)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Need to Enter a Session #|";
                    }
                    else
                    {
                        for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                        {
                            SurveyQuestion tempSurveyQuestion = project.SurveyQuestions[questionCounter];
                            if (tempSurveyQuestion.SurveyQuestionID != this.SurveyQuestionID)
                            {
                                if (tempSurveyQuestion.SurveyQuestionTypeID == Globals.QUESTIONTYPE_FG_DAY_SESSION)
                                {
                                    if (tempSurveyQuestion.SessionNumber == this.SessionNumber)
                                    {
                                        this.ValidationErrors++;
                                        this.ValidationNotes += "<strong>" + tempSurveyQuestion.StoreQuestion + "</strong> Has the same Session Number|";
                                    }
                                }
                            }
                        }
                    }
                    return;
                #endregion
                case Globals.QUESTIONTYPE_GROUP:
                    #region
                    this.ValidateExtremeGroupBlocks(project);
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_MATRIX:
                    #region
                    this.ValidateExtremeGroupBlocks(project);

                    //only do the  START
                    if (this.BlockSurveyQuestionID == 0)
                    {
                        this.ValidateExtremeResponseList(project);

                        this.ValidateExtremeLanguage(project);
                        bool foundStartBlock = false;
                        //inside matrix, we can only have standard Response List Questions
                        for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                        {
                            SurveyQuestion tempSurveyQuestion = project.SurveyQuestions[counter];

                            //if we found the backend,then kick out
                            if ((tempSurveyQuestion.BlockSurveyQuestionID == this.SurveyQuestionID))
                            {
                                break;
                            }

                            if (foundStartBlock)
                            {
                                switch (tempSurveyQuestion.SurveyQuestionTypeID)
                                {
                                    //only rotate and response list are valid inside a matrix
                                    case Globals.QUESTIONTYPE_ROTATE:
                                    case Globals.QUESTIONTYPE_RESPONSELIST:
                                        break;
                                    default:
                                        this.ValidationErrors++;
                                        this.ValidationNotes += "Question: <strong>" + tempSurveyQuestion.StoreQuestion + "</strong> is NOT allowed inside a MATRIX BLOCK|";
                                        break;
                                }
                            }

                            //need to find this question in the loop
                            if (tempSurveyQuestion.SurveyQuestionID == this.SurveyQuestionID)
                            {
                                foundStartBlock = true;
                            }
                        }
                    }

                    #endregion
                    break;
                case Globals.QUESTIONTYPE_ROTATE:
                    #region
                    this.ValidateExtremeGroupBlocks(project);
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                    #region
                    this.ValidateExtremeGroupBlocks(project);
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_LANGUAGE:
                case Globals.QUESTIONTYPE_PROMPT_PAGE:
                case Globals.QUESTIONTYPE_FG_DISCUSSION:
                    #region
                    this.ValidateExtremeLanguage(project);
                    #endregion
                    break;
               
                case Globals.QUESTIONTYPE_STATION_ROSTER:
              
                case Globals.QUESTIONTYPE_RESPONSELIST:
                    #region
                    this.ValidateExtremeLanguage(project);
                    this.ValidateExtremeResponseList(project);
                    #endregion
                    break;
               
                case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
               
                case Globals.QUESTIONTYPE_STAR_RATING:
                    #region
                    this.ValidateExtremeLanguage(project);
                    this.ValidateExtremeResponseList(project);

                    if (this.Param_MinValue == this.Param_MaxValue)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Both MIN and MAX values are the same|";

                    }
                    if (this.Param_MaxValue == 0)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "MAX Value can't be ZERO|";

                    }
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_COIN_FLIP:
                    #region
                    if (this.CoinFlipSurveyQuestionID == 0)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "You need to select a question to do the coin flip on|";
                    }
                    else
                    {
                        SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.CoinFlipSurveyQuestionID);
                        if (tempSurveyQuestion.SurveyQuestionID == 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The COIN FLIP QUESTION selected doesn't exist in this survey|";
                        }
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_SKIP:
                    #region
                    if (this.SkipToSurveyQuestionID == 0)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "You need to select a question to skip to|";
                    }
                    else
                    {
                        SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.SkipToSurveyQuestionID);
                        if (tempSurveyQuestion.SurveyQuestionID == 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The SKIPTO QUESTION selected doesn't exist in this survey|";
                        }
                    }
                    break;

                #endregion
                case Globals.QUESTIONTYPE_DATAUPDATE:
                    #region
                    if (this.UpdateSurveyQuestionID == 0)
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "You need to select a QUESTION to Update the data|";
                    }
                    else
                    {
                        SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.UpdateSurveyQuestionID);
                        if (tempSurveyQuestion.SurveyQuestionID == 0)
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "The Update question selected doesn't exist in this survey|";
                        }
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_DATA_STORE:
                case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                    #region
                    this.ValidateExtremeResponseList(project);
                    break;
                #endregion
                case Globals.QUESTIONTYPE_VERBATIM_AGE:
                    #region
                    if ((this.Param_MinValue == 0) & (this.Param_MaxValue == 0))
                    {
                        this.ValidationErrors++;
                        this.ValidationNotes += "Min and Max values are both ZERO for AGE Questions|";
                    }
                    break;
                #endregion
                case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
               
                case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                    #region
                    this.ValidateExtremeLanguage(project);
                    break;
                #endregion
                case Globals.QUESTIONTYPE_QUOTACHECK:
                    #region
                    this.ValidateExtremeQuotacheck(project);
                    #endregion
                    break;
                /* NEED TO CHECK THIS */
                case Globals.OPTION_FOCUSBLOG_ROOM:
                    #region
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_FG_CLOSING:
                    #region
                    #endregion
                    break;

                case Globals.QUESTIONTYPE_FG_SCREEN_NAME:
                    #region
                    #endregion
                    break;

                case Globals.QUESTIONTYPE_FINISHED:
                    #region
                    //   this.ValidateExtremeLanguage(project);
                    #endregion
                    break;
                case Globals.QUESTIONTYPE_JUMP_TO_LINK:
                    #region
                    #endregion
                    break;

                case Globals.QUESTIONTYPE_MARKET_BY_ZIP:
               
                    break;

            }

            //make sure all quotas are checked in a quotacheck

            int validateLocation = Functions.CheckUnicode(this.EnglishText);
            if (validateLocation > 0)
            {
                this.ValidationErrors++;
                this.ValidationNotes += "The Question text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
            }

            validateLocation = Functions.CheckUnicode(this.SPSSQuestionText);
            if (validateLocation > 0)
            {
                this.ValidationErrors++;
                this.ValidationNotes += "The SPSS Question text appears to have some bad characters at location (" + validateLocation + ") (mostly likely the apostrophe). Please make sure it's standard keyboard apostrophe and not copy and paste|";
            }

            //check to see if there is proper BlockQuestion matches
            if (this.BlockSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.BlockSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "<br>This END block has a rogue SQID that isn't in the survey|";
                }
                #endregion
            }

            if (this.CoinFlipSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.CoinFlipSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The CoinFlip SQID doesn't exists in this survey|";
                }
                #endregion
            }



            if (this.Param_HeaderSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.Param_HeaderSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The HEADER QUESTION doesn't exist in this survey|";
                }
                #endregion
            }

            if (this.Param_ResponseListSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.Param_ResponseListSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The ResponseList for SQID doesn't exists in this survey|";
                }
                #endregion
            }

            if (this.SkipToSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.SkipToSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The SkipTo SQID doesn't exists in this survey|";
                }
                #endregion
            }

            if (this.UpdateSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.UpdateSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The Update SQID doesn't exists in this survey|";
                }
                #endregion
            }

            if (this.UseSurveyQuestionID > 0)
            {
                #region
                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(this.UseSurveyQuestionID);
                if (tempSurveyQuestion.SurveyQuestionID == 0)
                {
                    this.ValidationErrors++;
                    this.ValidationNotes += "The Use SQID doesn't exists in this survey|";
                }
                #endregion
            }

            //now get the sq response list
            ResponseList[] responseList = project.GetResponseList(this.SurveyQuestionID);
            if (responseList != null)
            {
                for (int responseCount = 0; responseCount < responseList.Length; responseCount++)
                {
                    ResponseList option = responseList[responseCount];
                    option.Validate(project);
                    if (option.ValidationErrors > 0)
                    {
                        this.ValidationErrors += option.ValidationErrors;
                        this.ValidationNotes = "Response List: " + option.ValidationNotes + "|";

                    }
                }
            }

            //now go through all the options
            for (int filterCounter = 0; filterCounter < project.Filters.Length; filterCounter++)
            {
                Filters filter = project.Filters[filterCounter];

                if (filter != null)
                {
                    if (filter.SurveyQuestionID == this.SurveyQuestionID)
                    {
                        filter.GetParams();

                        for (int optionCounter = 0; optionCounter < filter.FilterOptions.Length; optionCounter++)
                        {
                            CMM.FilterOptions option = filter.FilterOptions[optionCounter];

                            if (option.OptionSurveyQuestionID > 0)
                            {
                                SurveyQuestion tempSurveyQuestion = project.GetSurveyQuestion(option.OptionSurveyQuestionID);
                                if (tempSurveyQuestion.SurveyQuestionID == 0)
                                {
                                    this.ValidationErrors++;
                                    this.ValidationNotes += "One of the filters references a question that doesn't exist|";
                                }

                            }

                        }
                    }

                }
            }

        }
        public string MediaView()
        {
            string returnMedia = "";

            if (string.IsNullOrEmpty(this.MediaFile))
            {
                this.MediaFile = Media.SurveyMediaFilePath(this.ProjectID, this.Param_Filename);
            }

            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                case Globals.QUESTIONTYPE_IMAGE:
                case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                    returnMedia = "<div class=\"rfm-media-container text-center\"><img class='img-fluid' src='" + this.MediaFile + "'  class=\"rfm-media-file\"/><br><br></div>";
                    break;
                case Globals.QUESTIONTYPE_AUDIO:
                case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
              
                    returnMedia = "<div class=\"rfm-media-container text-center\">";
                    returnMedia += "    <audio controls id=\"dial-player\">";
                    returnMedia += "         <source src=\"" + this.MediaFile + "\" type=\"audio/mpeg\" >Sorry Your Browser Doesn't Support The Video Tag ";
                    returnMedia += "    </audio>";
                    returnMedia += "</div>";
                    break;
                case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                case Globals.QUESTIONTYPE_VIDEO:
                case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                    returnMedia = "<div class=\"rfm-media-container text-center\">" +
                                   "<video  controls id=\"dial-player\" class=\"rfm-media-file\"><source src=\"" + this.MediaFile + "\" type=\"video/mp4\" >Sorry Your Browser Doesn't Support The Video Tag " +
                                   "</video>" +
                               "</div>";
                    break;
                default:
                    returnMedia = "<div class=\"alert alert-cmm text-center\">This isn't a valid Media Type Question</div>";
                    break;
            }


            return returnMedia;
        }
        public bool HasFindReplaceTags(string option)
        {
            bool found = false;
            switch (option)
            {
                case "english":
                    if (this.EnglishText.Contains("{fr-"))
                    {

                        return true;
                    }
                    break;
                case "spanish":
                    if (this.SpanishText.Contains("{fr-"))
                    {

                        return true;
                    }
                    break;
                case "datatable":
                    if (this.SPSSQuestionText.Contains("{fr-"))
                    {

                        return true;
                    }
                    break;
                case "pdf":
                    if (this.PDFText.Contains("{fr-"))
                    {

                        return true;
                    }
                    break;
                case "responselist":
                    break;
                case "params":
                    break;
            }
            return found;

        }
        public bool HasFindReplace(Project project, string searchText)
        {
            this.FindAndReplace(searchText);

            if (this.EnglishText.Contains("{fr-"))
            {

                return true;
            }

            return false;

        }
        public bool HasData()
        {
            SurveyQuestionType questionType = this.SurveyQuestionType;
            return questionType.HasData;

        }
        public bool HasCustomParameters(Project project)
        {

            CMM.CustomParam[] customParamList = project.GetCustomParamList(this.SurveyQuestionID);
            if (customParamList.Length > 0)
            {
                return true;
            }

            return false;

        }
        public bool HasCustomParametersInResponseList(Project project)
        {
            CMM.CustomParam[] customParamList = project.GetCustomParamList(this.SurveyQuestionID);

            if (this.ResponseList == null)
            {
                this.GetResponseList();
            }

            if (this.ResponseList != null)
            {
                for (int counter = 0; counter < this.ResponseList.Length; counter++)
                {
                    ResponseList response = this.ResponseList[counter];

                    //loop through each param and see if it's in the response list
                    for (int paramCounter = 0; paramCounter < customParamList.Length; paramCounter++)
                    {
                        CustomParam param = customParamList[paramCounter];

                        if (Functions.cmm_findValue(response.EnglishOptionText, param.ParamValue) || Functions.cmm_findValue(response.SpanishOptionText, param.ParamValue))
                        {
                            return true;
                        }

                        if (Functions.cmm_findValue(response.EnglishOptionText, param.SpanishParamValue) || Functions.cmm_findValue(response.SpanishOptionText, param.SpanishParamValue))
                        {
                            return true;
                        }


                    }

                }

            }


            return false;
        }
        public bool HasErrors()
        {
            if (this.ValidationErrors > 0)
            {
                return true;
            }

            return false;
        }
        public static string ReProcessQuestion(int surveyID, int surveyQuestionID)
        {

            if ((surveyID == 0) | (surveyQuestionID == 0))
            {
                return JSON.jsonWrite(false, "Survey or Survey Question IDs are missing");
            }

            try
            {
                CMM.Project project = new CMM.Project(surveyID, "all");
                CMM.SurveyQuestion surveyQuestion = project.GetSurveyQuestion(surveyQuestionID);
                project.LoadAll();
                project.LoadSurveyData();
                project.LoadUserSurveyRecords();


                bool validatedOptions = false;

                for (int counter = 0; counter < project.UserSurvey.Length; counter++)
                {
                    CMM.UserSurvey userSurvey = project.UserSurvey[counter];

                    if (userSurvey.FinalStatus == "COM")
                    {

                        switch (surveyQuestion.SurveyQuestionTypeID)
                        {
                            #region
                            case Globals.QUESTIONTYPE_DATA_STORE:
                                #region
                                //lets see if the options are valid
                                validatedOptions = ResearchFM.ValidateOptions(userSurvey, project, surveyQuestion.SurveyQuestionID, 0, 0, 0);

                                //if it's validated and Param_FilterOption = YES (means we want to show this question)
                                if ((validatedOptions) & (surveyQuestion.Param_FilterOption))
                                {

                                    //******************************************************************************
                                    //if we don't have data....let's see if we have UPDATES that we can do
                                    //******************************************************************************
                                    if (!userSurvey.HasData(surveyQuestion.SurveyQuestionID))
                                    {
                                        //******************************************************************************
                                        //if we don't have data....let's see if we have UPDATES that we can do
                                        //******************************************************************************
                                        userSurvey.CheckResponseUpdate(surveyQuestion, project);

                                        //since the CHECKRESPONSE UPDATE will reload data we can continue on
                                    }
                                }
                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                            case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                           
                            case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                            case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                                #region
                                //lets see if the options are valid
                                validatedOptions = ResearchFM.ValidateOptions(userSurvey, project, surveyQuestion.SurveyQuestionID, 0, 0, 0);

                                //if it's validated and Param_FilterOption = YES (means we want to show this question)
                                if ((validatedOptions) & (surveyQuestion.Param_FilterOption))
                                {

                                    #region

                                    //******************************************************************************
                                    //we want to see if they have data for this question
                                    //******************************************************************************
                                    if (userSurvey.HasData(surveyQuestion.SurveyQuestionID))
                                    {
                                        //******************************************************************************
                                        //we have data so we want to make sure that we don't have a skip pattern
                                        //based on a users answers
                                        //******************************************************************************
                                        int skipToSurveyQuestionID = userSurvey.CheckSkipQuestion(surveyQuestion);

                                    }
                                    else //no data
                                    {
                                        //******************************************************************************
                                        //mark the question as beening needed to show 
                                        //******************************************************************************
                                        surveyQuestion.ShowQuestion = true;

                                    } //(this.HasData(currentSurveyQuestion.SurveyQuestionID))
                                    break;
                                    #endregion
                                }
                                break;
                            #endregion
                            case Globals.QUESTIONTYPE_DATAUPDATE: //9
                                #region
                                string sUpdateValue = surveyQuestion.UpdateValue;
                                string sNewDataAnswer = "";
                                string sExtraQuestionData = "";


                                validatedOptions = ResearchFM.ValidateOptions(userSurvey, project, surveyQuestion.SurveyQuestionID, 0, 0, 0);



                                //if it's validated and Param_FilterOption = YES (means we want to show this question)
                                if ((validatedOptions) & (surveyQuestion.Param_FilterOption))
                                {
                                    //Check to see if there is data for this already
                                    if (!userSurvey.HasData(surveyQuestion.SurveyQuestionID))
                                    {
                                        #region
                                        switch (sUpdateValue)
                                        {
                                            case "Blank Out Data":
                                                sNewDataAnswer = "";
                                                break;
                                            case "Answer Count":
                                                //This will get the data for the Question we want to see how many 
                                                //were answered
                                                sExtraQuestionData = userSurvey.GetData(surveyQuestion.CoinFlipSurveyQuestionID);
                                                sNewDataAnswer = Functions.cmm_cstr(Functions.cmm_arraycount(sExtraQuestionData));
                                                break;
                                            default:
                                                //     if (survey.SurveyQuestions[sqCounter].Param_AppendRecords)
                                                //   {
                                                //     //if they do, then we want to take the value and merge it with previous data (if it exists)
                                                //   sNewDataAnswer = userSurvey.CombineData(surveyQuestion.UpdateSurveyQuestionID, sUpdateValue);
                                                //     }
                                                //    else
                                                //      {
                                                //          sNewDataAnswer = sUpdateValue;
                                                //      }
                                                break;
                                        }

                                        //Now write the data to the database, with the new merged data					
                                        //     userSurvey.WriteData(survey, surveyQuestion.SurveyQuestionID, 0, "EXECUTED", "[VERBATIM]", 1);
                                        //      userSurvey.WriteData(survey, surveyQuestion.UpdateSurveyQuestionID, 0, sNewDataAnswer, "[VERBATIM]", 1, "", true);

                                        //let's get the question we want to update
                                        SurveyQuestion tempSurveyQuestion = new SurveyQuestion(surveyQuestion.UpdateSurveyQuestionID);
                                        //        userSurvey.UpdateProfileData(tempSurveyQuestion, sNewDataAnswer);
                                        //userSurvey.LoadSurveyData();
                                        #endregion
                                    }
                                }

                                break;
                                #endregion

                                #endregion
                        }//switch
                    }

                }


            }
            catch
            {
                return JSON.jsonWrite(false, "There was a problme");

            }

            return JSON.jsonWrite(true, "all Good");
        }
        private void ValidateLanguage(Project project)
        {
            bool checkLanguage = true;

            switch (this.SurveyQuestionTypeID)
            {
                case Globals.QUESTIONTYPE_DATA_STORE:
                case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                    checkLanguage = false;
                    break;
                case Globals.QUESTIONTYPE_HEADER:
                    break;

                case Globals.QUESTIONTYPE_ROTATE:
                case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                case Globals.QUESTIONTYPE_GROUP:
                case Globals.QUESTIONTYPE_JUMP_TO_LABEL:
                case Globals.QUESTIONTYPE_JUMP_TO_LINK:
                case Globals.QUESTIONTYPE_SKIP:
                case Globals.QUESTIONTYPE_CHECK_AUDIO:
                case Globals.QUESTIONTYPE_COIN_FLIP:
                case Globals.QUESTIONTYPE_QUOTACHECK:
                case Globals.QUESTIONTYPE_FINISHED:
                case Globals.QUESTIONTYPE_DATAUPDATE:
                case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                case Globals.QUESTIONTYPE_FG_ROOM:
                case Globals.QUESTIONTYPE_PDF_NOTES:
                    checkLanguage = false;
                    break;
                case Globals.QUESTIONTYPE_MATRIX:

                    if (this.BlockSurveyQuestionID > 0)
                    {
                        checkLanguage = false;
                    }
                    break;

                default:
                    break;
            }

            if (checkLanguage)
            {
                switch (project.Language)
                {
                    #region
                    case Globals.LANGUAGE_ENGLISH:
                        if (string.IsNullOrEmpty(this.EnglishText))
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "No English Text<br>";
                        }
                        break;
                    case Globals.LANGUAGE_SPANISH:
                        if (string.IsNullOrEmpty(this.SpanishText))
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "No Spanish Text<br>";
                        }
                        break;
                    case Globals.LANGUAGE_BOTH:
                        if (string.IsNullOrEmpty(this.EnglishText))
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "No English Text<br>";
                        }
                        if (string.IsNullOrEmpty(this.SpanishText))
                        {
                            this.ValidationErrors++;
                            this.ValidationNotes += "No Spanish Text<br>";
                        }
                        break;
                        #endregion
                }
            }
        }



        public class Print
        {
            /****************************************************************************/
            public static void BuildCompleteSurvey(CMM.CMMWord wordDoc, CMM.Project project, int language, bool fillParameters, bool autoGeneratePDFText)
            {
                for (int counter = 0; counter < project.SurveyQuestions.Length; counter++)
                {
                    CMM.SurveyQuestion surveyQuestion = project.SurveyQuestions[counter];

                    /****************************************************************************/
                    //if we don't want to show this question
                    //then we are done
                    /****************************************************************************/
                    #region
                    counter = BuildStandardQuestion(wordDoc, surveyQuestion, project, language, fillParameters, autoGeneratePDFText, counter);
                }
            }


            public static int BuildStandardQuestion(CMM.CMMWord wordDoc, SurveyQuestion surveyQuestion, Project project, int language, bool fillInParameters, bool autoGeneratePDFText, int questionIndex)
            {
                /****************************************************************************/
                // VARIABLES
                /****************************************************************************/
                string pdfText = "";
                bool isMultiMarket = surveyQuestion.MultiMarketQuestion();
                SurveyMarket[] surveyMarketList = null;
                string questionLabel = "";
                SurveyQuestionType questionType = surveyQuestion.SurveyQuestionType;


                #endregion

                /****************************************************************************/
                //make sure all the FindAndReplace is gone
                /****************************************************************************/
                #region
                surveyQuestion.FindAndReplaceClear();
                surveyQuestion.EnglishText = ResearchFM.UpdateCustomParams(surveyQuestion.EnglishText, surveyQuestion, null, project);
                surveyQuestion.SpanishText = ResearchFM.UpdateCustomParams(surveyQuestion.SpanishText, surveyQuestion, null, project);
                #endregion

                /****************************************************************************/
                //get the Question Label, but remove underscores
                /****************************************************************************/
                questionLabel = Functions.cmm_replace(surveyQuestion.StoreQuestion, "_", " ");

                /****************************************************************************/
                //If there is special PDF Settings
                /****************************************************************************/
                #region
                if (!string.IsNullOrEmpty(surveyQuestion.PDFText))
                {
                    #region
                    string pdfStyle = "";
                    pdfStyle = "<div class=\"survey-question-pdf-text\">" + System.Web.HttpUtility.HtmlDecode(surveyQuestion.PDFText) + "</div>";

                    surveyQuestion.PDFText = pdfStyle;
                    #endregion
                }
                #endregion

                /****************************************************************************/
                //Based on Question Type, only show for those with options
                //example:  Hide Data Stores
                /****************************************************************************/
                #region
                if (questionType.ShowPDFOptions)
                {
                   
                    /****************************************************************************/
                    //print the header label
                    /****************************************************************************/
                    #region
                    if (!surveyQuestion.PDFHideLabel)
                    {
                        string writeHeaderLabel = questionLabel;
                        if (!string.IsNullOrEmpty(surveyQuestion.QuestionLabelUsers))
                        {
                            //dionx writeHeaderLabel= questionLabel + " (" + this.QuestionLabelUsers + ")";
                        }
                        wordDoc.NewParagraph();
                        wordDoc.WriteText(writeHeaderLabel, "CMM_SURVEY_QUESTION_LABEL");
                    }
                    #endregion

                    /****************************************************************************/
                    //if the question isn't required
                    /****************************************************************************/
                    #region
                    if ((autoGeneratePDFText) && (!surveyQuestion.Param_Required))
                    {
                        wordDoc.NewParagraph(); 
                        wordDoc.WriteText("NOT REQUIRED", "CMM_SURVEY_QUESTION_NOT_REQUIRED");
                    }
                    #endregion

                    /****************************************************************************/
                    //based on the question type, write certain things
                    /****************************************************************************/
                    switch (surveyQuestion.SurveyQuestionTypeID)
                    {
                        case Globals.QUESTIONTYPE_VERBATIM_EMAIL:
                        case Globals.QUESTIONTYPE_VERBATIM_TEXT:
                        case Globals.QUESTIONTYPE_VERBATIM_ZIP:
                            #region  
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_VERBATIM_NUMERIC:
                        case Globals.QUESTIONTYPE_VERBATIM_AGE:
                            #region
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);

                            //dionx
                            //if (autoGeneratePDFText)
                            {
                                if ((surveyQuestion.Param_MinValue > 0) || (surveyQuestion.Param_MaxValue > 0))
                                {
                                    string tempText = "Enter value between " + surveyQuestion.Param_MinValue + " and " + surveyQuestion.Param_MaxValue;

                                    pdfText += "<span class=\"survey-question-pdf-text\">" + tempText + "</span><br>";
                                }
                            }

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DATA_STORE:
                        case Globals.QUESTIONTYPE_SURVEY_LINK_VARIABLE:
                            #region
                            pdfText += "<div class=\"survey-question-pdf-text-box\">DataStore: Question Not Asked</div>";
                            SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_COIN_FLIP:
                            #region
                            pdfText += "<div class=\"survey-question-pdf-text-box\">CoinFlip: Question Not Asked</div>";
                            SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_CHECK_AUDIO:
                            #region
                            if (!surveyQuestion.PDFHideLabel)
                            {
                                pdfText = "<strong>AUDIO CHECK</strong><br>";
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_RESPONSELIST:
                        case Globals.QUESTIONTYPE_STATION_ROSTER:
                            #region                        
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);

                            //if it's a multi market question
                            if (isMultiMarket)
                            {
                                //start the row

                                surveyMarketList = surveyQuestion.GetSurveyMarketList();
                                int columnNumber = 0;

                                for (int marketCounter = 0; marketCounter < surveyMarketList.Length; marketCounter++)
                                {
                                    SurveyMarket surveyMarket = surveyMarketList[marketCounter];
                                    Market market = new Market(surveyMarket.MarketID);
                                    surveyQuestion.GetResponseList(surveyMarket.MarketID);

                                    columnNumber++;
                                    if (columnNumber == 4)
                                    {
                                        pdfText += "<br>";
                                        columnNumber++;

                                    }
                                    //  pdfText += "<div class=\"pdf-col-" + columnNumber + "\">";
                                    //    pdfText += "     <div class=\"survey-question-pdf-responselist-box\">";
                                    pdfText += "          <div class=\"text-center\"><strong>" + market.MarketName + "</strong></div>";
                                    SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                                    //    pdfText += "     </div>"; //close box
                                    //        pdfText += "</div>"; //close column

                                }
                                //  pdfText += "<div class=\"pdf-line\"></div>";
                                //   pdfText += "</div>"; //close row
                            }
                            else
                            {
                                if (surveyQuestion.ResponseList == null)
                                {
                                    surveyQuestion.GetResponseList(0);  //need to send in survey market id
                                }
                                SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                            }

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_IMAGE:
                        case Globals.QUESTIONTYPE_IMAGE_VERBATIM:
                        case Globals.QUESTIONTYPE_HEATMAP_IMAGE:
                        case Globals.QUESTIONTYPE_AUDIO:
                        case Globals.QUESTIONTYPE_AUDIO_VERBATIM:
                        case Globals.QUESTIONTYPE_HEATMAP_AUDIO:
                        case Globals.QUESTIONTYPE_VIDEO:
                        case Globals.QUESTIONTYPE_VIDEO_VERBATIM:
                        case Globals.QUESTIONTYPE_HEATMAP_VIDEO:
                        case Globals.QUESTIONTYPE_MEDIA_INTERVAL_AUDIO_RESPONSE_LIST:
                            #region                        
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);

                            pdfText += "<div class=\"survey-question-pdf-text\">Media File: " + surveyQuestion.MediaFile + "</div>";

                            //if it's a multi market question
                            if (isMultiMarket)
                            {
                                //start the row
                                //   pdfText += "<div class=\"row\">";




                                surveyMarketList = surveyQuestion.GetSurveyMarketList();
                                int columnNumber = 0;

                                for (int marketCounter = 0; marketCounter < surveyMarketList.Length; marketCounter++)
                                {
                                    SurveyMarket surveyMarket = surveyMarketList[marketCounter];
                                    surveyQuestion.GetResponseListBySurveyMarket(surveyMarket.SurveyMarketID);

                                    columnNumber++;
                                    if (columnNumber == 4)
                                    {
                                        pdfText += "<br>";
                                        columnNumber++;

                                    }
                                    //  pdfText += "<div class=\"pdf-col-" + columnNumber + "\">";
                                    //    pdfText += "     <div class=\"survey-question-pdf-responselist-box\">";
                                    //  pdfText += "          <div class=\"text-center\"><strong>" + market.MarketName + "</strong></div>";
                                    SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                                    //    pdfText += "     </div>"; //close box
                                    //        pdfText += "</div>"; //close column

                                }
                                //  pdfText += "<div class=\"pdf-line\"></div>";
                                //   pdfText += "</div>"; //close row
                            }
                            else
                            {
                                if (surveyQuestion.ResponseList == null)
                                {
                                    surveyQuestion.GetResponseList(0);  //need to send in survey market id
                                }
                                SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                            }

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_STAR_RATING:
                            #region                        
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            string starNotes = surveyQuestion.Param_MaxValue + " stars";
                            wordDoc.NewParagraph(); 
                            wordDoc.WriteText(starNotes, "CMM_WORD_SURVEY_QUESTION_NOTE");
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_DIAL_CMM_VIDEO:
                        case Globals.QUESTIONTYPE_DIAL_CMM_AUDIO:
                            #region                        
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            if (autoGeneratePDFText)
                            {
                                string dialNotes = "";

                                /****************************************************************************/
                                //write out the scale
                                /****************************************************************************/
                                #region
                                dialNotes = "Scale: " + surveyQuestion.Param_MinValue + ": " + surveyQuestion.DialLeftText;

                                if (!string.IsNullOrEmpty(surveyQuestion.DialMiddleText))
                                {
                                    dialNotes += " - " + surveyQuestion.DialMiddleText + " - ";
                                }

                                pdfText += surveyQuestion.Param_MaxValue + ": " + surveyQuestion.DialRightText + System.Environment.NewLine;
                                #endregion

                                /****************************************************************************/
                                /* start value
                                /****************************************************************************/
                                if (surveyQuestion.DialStartValue > 0)
                                {
                                    dialNotes += "Start At: " + surveyQuestion.Param_MinValue + " - " + surveyQuestion.Param_MaxValue + System.Environment.NewLine;
                                }

                                /****************************************************************************/
                                /* Dial Dynamic
                                /****************************************************************************/
                                if (surveyQuestion.DialDynamic)
                                {
                                    dialNotes += "Dynamic: Track rating as media is played" + System.Environment.NewLine;

                                }
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_PROMPT_PAGE:
                        case Globals.QUESTIONTYPE_LANGUAGE:
                        case Globals.QUESTIONTYPE_FG_DISCUSSION:
                            #region
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FG_DAY_SESSION:
                            #region                      
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_HEADER:
                        case Globals.QUESTIONTYPE_GLOBAL_PARAMETERS:
                        case Globals.QUESTIONTYPE_DATAUPDATE:
                        case Globals.QUESTIONTYPE_JUMP_TO_LABEL:
                            #region
                            //do nothing
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_GROUP:
                            #region
                            if (surveyQuestion.BlockSurveyQuestionID > 0)
                            {
                                pdfText += "[GROUP: " + surveyQuestion.StoreQuestion + "]";
                            }
                            else
                            {
                                pdfText += "[END GROUP: " + surveyQuestion.StoreQuestion + "]";
                            }
                            break;
                        #endregion
                        case Globals.QUESTIONTYPE_QUOTACHECK:
                            #region           
                            string checkQuotas = "";
                            checkQuotas = "CHECK QUOTAS";
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(checkQuotas);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_ROTATE:
                            #region
                            string rotateGroupOption = "";

                            if (surveyQuestion.BlockSurveyQuestionID > 0)
                            {
                                rotateGroupOption = "[ROTATE]";
                            }
                            else
                            {
                                rotateGroupOption = "[END ROTATE]";
                            }
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(rotateGroupOption);

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_COIN_FLIP_GROUP:
                            #region
                            string coinFlipGroupOption = "";

                            if (surveyQuestion.BlockSurveyQuestionID > 0)
                            {
                                coinFlipGroupOption = "[COIN FLIP GROUP]";
                            }
                            else
                            {
                                coinFlipGroupOption = "[END COIN FLIP GROUP]";
                            }
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(coinFlipGroupOption);

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_MATRIX:
                            #region
                            string matrixOption = "";

                            if (surveyQuestion.BlockSurveyQuestionID > 0)
                            {
                                matrixOption = "[MATRIX]";
                            }
                            else
                            {
                                matrixOption = "[END MATRIX]";
                            }
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(matrixOption, "CMM_SURVEY_QUESTION_LABEL");

                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);

                            questionIndex = SurveyQuestion.Print.RankerQuestions(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_RANKER:
                            #region
                            string rankerOption = "";

                            if (surveyQuestion.BlockSurveyQuestionID > 0)
                            {
                                rankerOption = "[END_RANKER] + " + questionLabel;
                            }
                            else
                            {
                                rankerOption = "[RANKER] + " + questionLabel;
                            }
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(rankerOption, "CMM_SURVEY_QUESTION_LABEL");

                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            SurveyQuestion.Print.ResponseList(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);

                            questionIndex = SurveyQuestion.Print.RankerQuestions(wordDoc, surveyQuestion, project, language, autoGeneratePDFText);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_SKIP:
                            #region
                            string skipToOption = "";

                            if (autoGeneratePDFText)
                            {
                                SurveyQuestion skiptoSurveyQuestion = new SurveyQuestion(surveyQuestion.SkipToSurveyQuestionID);

                                skipToOption = "Skip to: " + skiptoSurveyQuestion.StoreQuestion;
                                wordDoc.NewParagraph();
                                wordDoc.WriteText(skipToOption);

                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_PDF_NOTES:
                            #region                        
                            ///pdfText += CreatePDFHeaderText(language);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FG_ROOM:
                            #region
                            Project focusGroupRoomProject = new Project(surveyQuestion.ProjectID);
                            SurveyRoom[] surveyRoomList = SurveyRoom.List(focusGroupRoomProject.SalesOrderID);

                            for (int counter = 0; counter < surveyRoomList.Length; counter++)
                            {
                                SurveyRoom surveyRoom = surveyRoomList[counter];
                                pdfText += "<div class=\"survey-question-pdf-text-box\">";

                                pdfText += "<strong>" + surveyRoom.RoomName + "</strong><br>";
                                if (!surveyRoom.AllMarkets)
                                {
                                    SurveyRoomMarket[] roomMarketList = SurveyRoomMarket.ListBySurveyRoom(surveyRoom.SurveyRoomID);
                                    for (int marketCounter = 0; marketCounter < roomMarketList.Length; marketCounter++)
                                    {
                                        SurveyRoomMarket roomMarket = roomMarketList[marketCounter];
                                        SurveyMarket surveyMarket = new SurveyMarket(roomMarket.SurveyMarketID);
                                        Market market = new Market(surveyMarket.MarketID);
                                        pdfText += "<em>" + market.MarketName + "</em><br>";
                                    }


                                }
                                pdfText += Functions.cmm_text(surveyRoom.RoomDescription);
                                pdfText += "</div>";
                            }
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FG_CLOSING:
                            #region
                            string focusGroupClosing = "Send Focus Group Closing";
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(focusGroupClosing);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FG_SCREEN_NAME:
                            #region
                            string focusGroupScreenName = "Focus Group Screen Name";
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(focusGroupScreenName);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_JUMP_TO_LINK:
                            #region
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);

                            string jumpToLink = "Jump To Link"; //dionx
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(jumpToLink);

                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_MARKET_BY_ZIP:
                            #region
                            string marketByZip = "Update their Market Based on the Zip Question";
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(marketByZip);
                            #endregion
                            break;
                        case Globals.QUESTIONTYPE_FINISHED:
                            #region
                            CMM.SurveyQuestion.Print.QuestionText(wordDoc, surveyQuestion, language);
                            #endregion
                            break;
                        default:
                            string pdfNotSetup = "ERROR: PDF NOT SETUP";
                            wordDoc.NewParagraph();
                            wordDoc.WriteText(pdfNotSetup, "CMM_WORD_SURVEY_QUESTION_NOTE");
                            break;
                    }

                    /****************************************************************************/
                    //if there is any additional pdf stuff to write
                    /****************************************************************************/
                    if (!string.IsNullOrEmpty(surveyQuestion.PDFText))
                    {
                        string writePDFText = "NOTES: " + surveyQuestion.PDFText;
                        wordDoc.NewParagraph();
                        wordDoc.WriteText(writePDFText, "CMM_SURVEY_QUESTION_NOT_REQUIRED");
                    }
                }
                #endregion


                return questionIndex;

            }
            

            /****************************************************************************/


            /****************************************************************************/
            public static void ResponseFilters(CMM.CMMWord wordDoc, Project project, SurveyQuestion surveyQuestion, ResponseList response)
            {
            }
            public static void QuestionFilters(CMM.CMMWord wordDoc, Project project)
            {
            }
            public static void ResponseList(CMM.CMMWord wordDoc, SurveyQuestion surveyQuestion, Project project, int language, bool autoGeneratePDFText)
            {
                /****************************************************************************/
                /* VARIABLES */
                /****************************************************************************/
                string writeOption = "";

                /****************************************************************************/
                /* MAKE SURE WE HAVE THE RESPONSE LIST */
                /****************************************************************************/
                #region
                if (surveyQuestion.ResponseList == null)
                {
                    surveyQuestion.GetResponseList(0); 
                }
                #endregion


                if ((surveyQuestion.Param_ResponseListSurveyQuestionID > 0) && (autoGeneratePDFText))
                {
                    SurveyQuestion surveyQuestion1 = new SurveyQuestion(surveyQuestion.Param_ResponseListSurveyQuestionID);
                    writeOption = "Use Same List As:" + surveyQuestion1.StoreQuestion + System.Environment.NewLine;
                    wordDoc.NewParagraph();
                    wordDoc.WriteText(writeOption);
                }
                else
                {
                    /****************************************************************************/
                    /* IF We want to rotate the list */
                    /****************************************************************************/
                    #region
                    if ((surveyQuestion.Param_RotateList) && (autoGeneratePDFText))
                    {
                        writeOption = "[Rotate List]" + System.Environment.NewLine;
                        wordDoc.NewParagraph();
                        wordDoc.WriteText(writeOption, "CMM_WORD_SURVEY_QUESTION_BOLD");
                    }
                    #endregion

                    /****************************************************************************/
                    /* Write out response list */
                    /****************************************************************************/
                    #region
                    for (int counter = 0; counter < surveyQuestion.ResponseList.Length; counter++)
                    {
                        ResponseList response = surveyQuestion.ResponseList[counter];
                        string doNotRotate = "";
                        string responseOptionText = "";
                        string writeOptionText = "";

                        /****************************************************************************/
                        /* if we don't want to rotate that response */
                        /****************************************************************************/
                        #region
                        if ((response.DoNotRotate) && (autoGeneratePDFText))
                        {
                            doNotRotate = "&nbsp;<strong>[DO NOT ROTATE]</strong>";
                        }
                        #endregion

                        /****************************************************************************/
                        /* Get The Initial text */
                        /****************************************************************************/
                        #region
                        switch (language)
                        {
                            case Globals.LANGUAGE_ENGLISH:
                                writeOptionText = response.EnglishOptionText;
                                break;
                            case Globals.LANGUAGE_SPANISH:
                                writeOptionText = response.SpanishOptionText;
                                break;
                            case Globals.LANGUAGE_BOTH:
                                writeOptionText = response.EnglishOptionText + " | " + response.SpanishOptionText;
                                break;
                        }
                        #endregion

                        /****************************************************************************/
                        /*  Build the response option text */
                        /****************************************************************************/
                        responseOptionText = response.OptionValue + " | " + writeOptionText + doNotRotate;

                        if (surveyQuestion.Param_MaxResponses > 1)
                        {
                            wordDoc.NewParagraph();
                            wordDoc.WriteTextCheckBox(responseOptionText, "CMM_WORD_SURVEY_CHECKBOX");
                        }
                        else
                        {
                            wordDoc.NewParagraph(); 
                            wordDoc.WriteTextRadioButton(responseOptionText, "CMM_WORD_SURVEY_CHECKBOX");
                        }
                        if (!string.IsNullOrEmpty(response.PDFText))
                        {
                            //dionx pdfText += "&nbsp;&nbsp;<span class=\"survey-question-pdf-text\">" + response.PDFText + "</span>";
                        }

                        if (autoGeneratePDFText)
                        {
                            string responseFilters = ""; // CreatePDFResponseFilters(project, surveyQuestion, response);
                            if (!string.IsNullOrEmpty(responseFilters))
                            {
                               // pdfText += "&nbsp;&nbsp;<span class=\"survey-question-pdf-text\">Only Show this response if<BR>";
                               // pdfText += responseFilters;
                               // pdfText += "</span>";

                            }
                        }
                    }
                    #endregion
                }


                if (autoGeneratePDFText)
                {
                    ResponseExcludeInclude[] excludeList = ResponseExcludeInclude.List(surveyQuestion.SurveyQuestionID, "exclude");
                    ResponseExcludeInclude[] includeList = ResponseExcludeInclude.List(surveyQuestion.SurveyQuestionID, "include");

                    if (excludeList.Length > 0)
                    {
                       // pdfText += "<span class=\"survey-question-pdf-text\">DO NOT INCLUDE ANSWERS FROM</span>";
                        for (int counter = 0; counter < excludeList.Length; counter++)
                        {
                            ResponseExcludeInclude option = excludeList[counter];
                            SurveyQuestion excludeQuestion = new SurveyQuestion(option.SurveyQuestionID);
                           // pdfText += "&nbsp;&nbsp;<span class=\"survey-question-pdf-text\">" + excludeQuestion.StoreQuestion + "</span>";
                        }
                    }

                    if (includeList.Length > 0)
                    {
                        //pdfText += "<span class=\"survey-question-pdf-text\">INCLUDE ANSWERS FROM</span>";
                        for (int counter = 0; counter < includeList.Length; counter++)
                        {
                            ResponseExcludeInclude option = includeList[counter];
                            SurveyQuestion includeQuestion = new SurveyQuestion(option.SurveyQuestionID);
                           // pdfText += "&nbsp;&nbsp;<span class=\"survey-question-pdf-text\">" + includeQuestion.StoreQuestion + "</span>";
                        }
                    }
                }                
            }
            public static void QuestionText(CMM.CMMWord wordDoc, SurveyQuestion surveyQuestion, int language, int indentValue = 0)
            {
                string writeText = "";

                switch (language)
                {
                    case CMM.Globals.LANGUAGE_ENGLISH:
                        writeText = CMM.Functions.cmm_text(surveyQuestion.EnglishText);
                        break;
                    case CMM.Globals.LANGUAGE_SPANISH:
                        writeText = CMM.Functions.cmm_text(surveyQuestion.SpanishText);
                        break;
                    case CMM.Globals.LANGUAGE_BOTH:
                        writeText = CMM.Functions.cmm_text(surveyQuestion.EnglishText) + "\n";
                        writeText += "(Spanish)\n";
                        writeText += CMM.Functions.cmm_text(surveyQuestion.SpanishText);
                        break;

                }

                wordDoc.NewParagraph(indentValue);
                wordDoc.WriteText(writeText, "CMM_WORD_SURVEY_QUESTION");
            }

            public static int RankerQuestions(CMM.CMMWord wordDoc, SurveyQuestion surveyQuestion, Project project, int language, bool autoGeneratePD)
            {
                int currentIndex = 0;

                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    CMM.SurveyQuestion checkSurveyQuestion = project.SurveyQuestions[questionCounter];
                    if (checkSurveyQuestion.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                    {
                        currentIndex = questionCounter;
                        break;
                    }
                }


                if (currentIndex > 0)
                {
                    currentIndex++;
                    for (int questionCounter = currentIndex; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                    {
                        CMM.SurveyQuestion childRankerQuestion = project.SurveyQuestions[questionCounter];
                        if (childRankerQuestion.BlockSurveyQuestionID == surveyQuestion.SurveyQuestionID)
                        {
                            currentIndex = questionCounter;
                            break;
                        }
                        else
                        {
                            //write out the question test for the sub questions
                            if (!childRankerQuestion.PDFHideOnDocument)
                            {
                                string questionLabel = Functions.cmm_replace(childRankerQuestion.StoreQuestion, "_", " ");
                                wordDoc.NewParagraph();

                                wordDoc.WriteText(questionLabel, "CMM_SURVEY_QUESTION_LABEL");
                                QuestionText(wordDoc, childRankerQuestion, language, 1);
                            }
                        }
                    }
                }

                return currentIndex;

            }
            public static int MatrixQuestions(CMM.CMMWord wordDoc, SurveyQuestion surveyQuestion, Project project, int language, bool autoGeneratePD)
            {
                int currentIndex = 0;

                for (int questionCounter = 0; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                {
                    CMM.SurveyQuestion checkSurveyQuestion = project.SurveyQuestions[questionCounter];
                    if (checkSurveyQuestion.SurveyQuestionID == surveyQuestion.SurveyQuestionID)
                    {
                        currentIndex = questionCounter;
                        break;
                    }
                }


                if (currentIndex > 0)
                {
                    currentIndex++;
                    for (int questionCounter = currentIndex; questionCounter < project.SurveyQuestions.Length; questionCounter++)
                    {
                        CMM.SurveyQuestion childRankerQuestion = project.SurveyQuestions[questionCounter];
                        if (childRankerQuestion.BlockSurveyQuestionID == surveyQuestion.SurveyQuestionID)
                        {
                            currentIndex = questionCounter;
                            break;
                        }
                        else
                        {
                            //write out the question test for the sub questions
                            if (!childRankerQuestion.PDFHideOnDocument)
                            {
                                string questionLabel = Functions.cmm_replace(childRankerQuestion.StoreQuestion, "_", " ");
                                wordDoc.NewParagraph();

                                wordDoc.WriteText(questionLabel, "CMM_SURVEY_QUESTION_LABEL");
                                QuestionText(wordDoc, childRankerQuestion, language, 1);
                            }
                        }
                    }
                }

                return currentIndex;

            }
            /****************************************************************************/

        }
    } //class SurveyQuestion








    #endregion


}	//namespcae CMM