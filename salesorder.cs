
using System;
using System.Data;
using System.Reflection;
using System.IO;

namespace CMM
{
    public class SalesOrder
    {
        #region
        //****************************************************************************************************************
        public const int MasterTableID = 16;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int SalesOrderID = 0;
        public string SalesOrderName = "";
        public string DateAdded = null;
        public string AddedBy = "";
        public int Year = 0;
        public int SalesOrderYear = 0; ///because of create report

        public int ProjectTypeID = 0;
        public string InFieldDate = "";
        public string OutOfFieldDate = "";
        public Double ContractAmount = 0;
        public int StationID = 0;
        public int ProjectedConversions = 0;
        public int CurrentConversions = 0;
        public int CalloutDayOfWeekReportDue = 0;
        public int CreateFormatID = 0;    //format at time of creation: 
        public int BudgetedMonth = 0;

        public string ScreenOrigin = "";
        public string ScreenRace = "";
        public string ScreenDemo = "";
        public string ScreenListening = "";
        public string ScreenGeography = "";
        public string MusicReportSentDate = null;
        //dion_delete public string PerceptualReportSentDate = null;
        //dion_delete public string MusicReportDueDate = null;
        public string ProjectManager = "";
        public string EstimatedOnlineDate = "";
        public string EstimatedOfflineDate = "";
        public int ResearchSections = 0;
        public int NumStudies = 0;
        public string PostProjectNotes = "";
        public string PresentationDate = null;

        public Boolean ShowOnProjectTracker = false;
        public Double EstimatedIncidence = 0;
        public string SalesOrderQuarter = "";
        public string StatsLastUpdatedDate = null;
        public string Moderator = "";
        public Boolean SafeListSalesOrder = false;
        public bool ShowOnDeliverablesReport = false;
        public string CreatedStation = "";
        public string CreatedFormat = "";
        public string Days30OnAir = "";

        public string PreProjectAnalysisStationVitals = "";
        public string PreProjectAnalysisMarketRanker = "";
        public string PreProjectAnalysisMediabaseAnalysis = "";
        public string PreProjectAnalysisScopeStation = "";
        public string PreProjectAnalysisScopePercentage = "";
        public string PreProjectAnalysisBestPracticesMusicAnalysis = "";
        public string DateApproved = null;
        public string LeadAnalyst = "";
        public int VendorID = 0;
        public int StudiesToField = 0;
        public string PresentationToTalentDate = "";
        public bool LocallyFunded = false;
        public string MusicSortDate = "";
        //dion_delete public string PreTestAnalysisSentDate = "";
        public bool ShowOnOMTChecklist = false;
        public string ScreenApprovedDate = "";
        //dion_delete public string OMTWorksheetSentDate = "";
        //dion_delete public string PerceptualPortionApprovedDate = "";
        //dion_delete public bool PerceptualPortionYesNo = false;
        public string PostTestAnalysisSentDate = "";
        public string MusicSortedBy = "";
        public int ParentSalesOrderID = 0;
        public bool HideActionPlan = false;
        public string OnAirDate = "";  //for omt checklist
                                       //dion_delete 1.18.26         public string PresentationDateEmailSent = "";
                                       //dion_Delete        public string PresentationDateSecondEmailSent = "";
                                       //dion_delete        public string ActionPlanFollowUpEmailSent = "";
        public bool MultiMarketProject = false;
        public string PDFPageTitle = "";
        public int ProjectManagerID = 0;
        public bool ShowOnFocusGroupControlPanel = false;
        public int DaysToVerifyEmail = 0;
        public int ScreenNameGroupID = 0;
        //*DELETE_ public bool ScreenNameGroupShowImages = false;
        public string FocusGroupDiscussionHeader = "";
        public int CalloutNumHookDays = 0;  //Added 1.1.18 - Carline Request
        public int MarketID = 0;
        public int FormatID = 0;
        public string StationSlogan = "";
        public string StationBranding = "";
        public string PostAnalysisNotes = "";
        public int FocusGroupSessions = 0;
        public int FocusGroupSessionsForComplete = 0;
        public string ConnectPresentationCode = "";
        public string SortNotes = ""; //Added 6.14.18 - Jim Calder (Field ID 4040)
        public bool HideInWorkflow = false;
        //dion_delete public string PowerSecondaryRatio = ""; //6.26.19 - FID: 5789
        //email alerts
        public string InFieldDateAlertSent = "";
        public int InFieldDateAlertSentThreshold = 0;
        public string PercentCompletedEmailSent = "";
        public int PercentCompletedEmailThreshold = 0;
        public string PercentCompletedBannerCheckEmailSent = "";
        public int PercentCompletedBannerCheckEmailSentThreshold = 0;

        public int TalentGPSPurposeTypeID = 0;

        //OMT Summbission - DJR 1.7.19
        public string OMTSubmissionDueDate = "";
        public string OMTSubmissionEntered = "";
        public int OMTSubmissionNumProjectedHooks = 0;
        public string OMTSubmissionInviteSent = "";
        public bool OMTSubmissionReleaseForSubmission = false;
        public string OMTSortUploadDate = "";

        public string ActionPlanTriggerDate = ""; //1.18.26
        public string Montage = "";

        //av submission = 6.6.19
        //dion_delet public bool AVSubmissionAllow = false; //FID: 5673
        //dion_delete public string AVSubmissionSubmittedDate = "";  //FI: 5674

        //Research Planner - 10.7.19
        public bool ResearchPlannerRenewForNextYear = false;

        //alerts
        public string OMTAlertActualOfFieldSent = ""; //10.30.22
        public string OMTAlertMusicReportSent = ""; //10.30.22
        public string OMTAlertMusicSortedSent = ""; //10.30.22
        public string OMTAlertChangeOnAirSent = ""; //10.30.22


        //Non DB Field
        //dion_delete public bool PreTestAnalysisSentYesNo = false;
        public bool ScreenExistsYesNo = false;
        //dion_delete        public bool OMTWorksheetSentYesNo = false;

        //projects
        public Project[] projectList = null;

        public int NumReportsScheduled = 0;
        public int NumReportsPosted = 0;
        public int NumReportsNotPosted = 0;

        //for filtering
        public bool FilterRecord = false;
        public bool CurrentFilter = false;


        public CMM.ProjectType ProjectTypeInformation = new ProjectType();
        public CMM.Station StationInformation = new Station();

        //for custom reports
        CMM.Station Station = null;
        CMM.Format Format = null;
        // CMM.ProjectType ProjectType = null;
        CMM.Market Market = null;

        //Computed Fields */        
        public double TotalFinalCost
        {
            get
            {
                double totalCost = 0;

                totalCost = this.TotalActualFieldingCost;

                return totalCost;
            }
            set
            {

            }
        }
        public double TotalActualFieldingCost
        {
            get
            {
                return GetTotalActualFieldingCost();
            }
            set
            {

            }
        }

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;


        public double ProfitMargin
        {
            get
            {

                return (this.ContractAmount - this.TotalFinalCost);
            }
            set
            { }
        }


        public double RevenueRemaining
        {
            get
            {
                double revenueRemaining = 0;

                revenueRemaining = this.ContractAmount - this.TotalFinalCost;

                return revenueRemaining;
            }
            set { }
        }

        public int TotalWebCompletes
        {
            get
            {
                return this.GetTotalWebCompletes();
            }
            set { }
        }


        //used for other functions to pull in data
        public string ProjectType = "";
        public string MarketName = "";
        public string MarketLink = "";


        public string StationName = "";
        public string StationLink = "";


        //use for Rendering Values
        #region
        CMM.AdminField[] adminFieldList = null;
        CMM.AdminTable AdminTable = null;
        #endregion

        #endregion

        /*************************************************************************/
        // INITIALIZERS/LOADERS
        /*************************************************************************/
        #region
        public SalesOrder() { }
        public SalesOrder(int salesOrderID, bool loadProjects = false)
        {
            Load(salesOrderID);

            if (loadProjects)
            {
                this.LoadProjects();
            }
        }
        private void Load(int salesOrderID)
        {
            string localFunction = "CMM.SalesOrder.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-information");
                data.AddParam("@SalesOrderID", salesOrderID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", salesOrderID);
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
            try
            {
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", function));
                this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", function);
                this.DateAdded = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAdded", function));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderYear", function));
                this.SalesOrderYear = this.Year;
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", function));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", function));
                this.StationBranding = DatabaseConnect.DataRowField(row, "StationBranding", function);

                this.StationSlogan = DatabaseConnect.DataRowField(row, "StationSlogan", function);

                this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                this.InFieldDate = DatabaseConnect.DataRowField(row, "InFieldDate", function);
                this.OutOfFieldDate = DatabaseConnect.DataRowField(row, "OutOfFieldDate", function);
                this.ContractAmount = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ContractAmount", function));
                this.ProjectedConversions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectedConversions", function));
                this.CurrentConversions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CurrentConversions", function));
                this.ScreenOrigin = DatabaseConnect.DataRowField(row, "ScreenOrigin", function);
                this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                this.ScreenGeography = DatabaseConnect.DataRowField(row, "ScreenGeography", function);
                this.MusicReportSentDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "MusicReportSentDate", function));
                this.ProjectManager = DatabaseConnect.DataRowField(row, "ProjectManager", function);
                this.EstimatedOnlineDate = DatabaseConnect.DataRowField(row, "EstimatedOnlineDate", function);
                this.EstimatedOfflineDate = DatabaseConnect.DataRowField(row, "EstimatedOfflineDate", function);
                this.ResearchSections = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchSections", function));
                this.NumStudies = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStudies", function));
                this.PostProjectNotes = DatabaseConnect.DataRowField(row, "PostProjectNotes", function);
                this.PresentationDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "PresentationDate", function));
                this.ShowOnProjectTracker = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnProjectTracker", function));
                this.EstimatedIncidence = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EstimatedIncidence", function));
                this.SalesOrderQuarter = DatabaseConnect.DataRowField(row, "SalesOrderQuarter", function);
                this.StatsLastUpdatedDate = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "StatsLastUpdatedDate", function));
                this.Moderator = DatabaseConnect.DataRowField(row, "Moderator", function);
                this.SafeListSalesOrder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SafeListSalesOrder", function));
                this.ShowOnDeliverablesReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnDeliverablesReport", function));
                this.CreatedStation = DatabaseConnect.DataRowField(row, "CreatedStation", function);
                this.CreatedFormat = DatabaseConnect.DataRowField(row, "CreatedFormat", function);
                this.BudgetedMonth = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BudgetedMonth", function));
                this.PreProjectAnalysisStationVitals = DatabaseConnect.DataRowField(row, "PreProjectAnalysisStationVitals", function);
                this.PreProjectAnalysisMarketRanker = DatabaseConnect.DataRowField(row, "PreProjectAnalysisMarketRanker", function);
                this.PreProjectAnalysisMediabaseAnalysis = DatabaseConnect.DataRowField(row, "PreProjectAnalysisMediabaseAnalysis", function);
                this.PreProjectAnalysisScopeStation = DatabaseConnect.DataRowField(row, "PreProjectAnalysisScopeStation", function);
                this.PreProjectAnalysisScopePercentage = DatabaseConnect.DataRowField(row, "PreProjectAnalysisScopePercentage", function);
                this.PreProjectAnalysisBestPracticesMusicAnalysis = DatabaseConnect.DataRowField(row, "PreProjectAnalysisBestPracticesMusicAnalysis", function);
                this.DateApproved = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateApproved", function));
                this.LeadAnalyst = DatabaseConnect.DataRowField(row, "LeadAnalyst", function);

                this.VendorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VendorID", function));
                this.CreateFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CreateFormatID", function));
                this.StudiesToField = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StudiesToField", function));
                this.PresentationToTalentDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "PresentationToTalentDate", function));
                this.CalloutDayOfWeekReportDue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CalloutDayOfWeekReportDue", function));
                this.Days30OnAir = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Days30OnAir", function));
                this.LocallyFunded = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LocallyFunded", function));
                this.MusicSortDate = DatabaseConnect.DataRowField(row, "MusicSortDate", function);
                this.ShowOnOMTChecklist = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnOMTChecklist", function));
                this.ScreenApprovedDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ScreenApprovedDate", function));
                this.PostTestAnalysisSentDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "PostTestAnalysisSentDate", function));
                this.MusicSortedBy = DatabaseConnect.DataRowField(row, "MusicSortedBy", function);
                this.ParentSalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ParentSalesOrderID", function));
                this.HideActionPlan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideActionPlan", function));
                this.OnAirDate = DatabaseConnect.DataRowField(row, "OnAirDate", function);
                this.MultiMarketProject = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MultiMarketProject", function));
                this.PDFPageTitle = DatabaseConnect.DataRowField(row, "PDFPageTitle", function);
                this.ProjectManagerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectManagerID", function));
                this.ShowOnFocusGroupControlPanel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnFocusGroupControlPanel", function));
                this.ScreenNameGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameGroupID", function));
                this.CalloutNumHookDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CalloutNumHookDays", function));

                this.DaysToVerifyEmail = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOnFocusGroupControlPanel", function));
                this.FocusGroupDiscussionHeader = DatabaseConnect.DataRowField(row, "FocusGroupDiscussionHeader", function);
                this.PostAnalysisNotes = DatabaseConnect.DataRowField(row, "PostAnalysisNotes", function);
                this.FocusGroupSessions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FocusGroupSessions", function));
                this.FocusGroupSessionsForComplete = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FocusGroupSessionsForComplete", function));
                this.ConnectPresentationCode = DatabaseConnect.DataRowField(row, "ConnectPresentationCode", function);
                this.SortNotes = DatabaseConnect.DataRowField(row, "SortNotes", function);
                this.HideInWorkflow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkflow", function));

                //omt submissions
                this.OMTSubmissionDueDate = DatabaseConnect.DataRowField(row, "OMTSubmissionDueDate", function);
                this.OMTSubmissionEntered = DatabaseConnect.DataRowField(row, "OMTSubmissionEntered", function);
                this.OMTSubmissionNumProjectedHooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTSubmissionNumProjectedHooks", function));
                this.OMTSubmissionInviteSent = DatabaseConnect.DataRowField(row, "OMTSubmissionInviteSent", function);
                this.OMTSubmissionReleaseForSubmission = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OMTSubmissionReleaseForSubmission", function));
                this.OMTSortUploadDate = DatabaseConnect.DataRowField(row, "OMTSortUploadDate", function);

                this.TalentGPSPurposeTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentGPSPurposeTypeID", function));
                //email alerts
                this.InFieldDateAlertSent = DatabaseConnect.DataRowField(row, "InFieldDateAlertSent", function);
                this.InFieldDateAlertSentThreshold = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InFieldDateAlertSentThreshold", function));
                this.PercentCompletedEmailSent = DatabaseConnect.DataRowField(row, "PercentCompletedEmailSent", function);
                this.PercentCompletedEmailThreshold = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PercentCompletedEmailThreshold", function));
                this.PercentCompletedBannerCheckEmailSent = DatabaseConnect.DataRowField(row, "PercentCompletedBannerCheckEmailSent", function);
                this.PercentCompletedBannerCheckEmailSentThreshold = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PercentCompletedBannerCheckEmailSentThreshold", function));

                this.ActionPlanTriggerDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ActionPlanTriggerDate", function));
                this.Montage = Functions.cmm_date(DatabaseConnect.DataRowField(row, "Montage", function));
                //av submission
                //dion_dlete this.AVSubmissionSubmittedDate = DatabaseConnect.DataRowField(row, "AVSubmissionSubmittedDate", function);
                //dion_delete this.AVSubmissionAllow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AVSubmissionAllow", function));

                this.OMTAlertActualOfFieldSent = DatabaseConnect.DataRowField(row, "OMTAlertActualOfFieldSent");
                this.OMTAlertMusicReportSent = DatabaseConnect.DataRowField(row, "OMTAlertMusicReportSent");
                this.OMTAlertMusicSortedSent = DatabaseConnect.DataRowField(row, "OMTAlertMusicSortedSent");
                this.OMTAlertChangeOnAirSent = DatabaseConnect.DataRowField(row, "OMTAlertChangeOnAirSent");


                //research planner
                this.ResearchPlannerRenewForNextYear = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ResearchPlannerRenewForNextYear", function));

                if (!string.IsNullOrEmpty(this.ScreenDemo))
                {
                    this.ScreenExistsYesNo = true;
                }
                if (!string.IsNullOrEmpty(this.ScreenGeography))
                {
                    this.ScreenExistsYesNo = true;
                }
                if (!string.IsNullOrEmpty(this.ScreenListening))
                {
                    this.ScreenExistsYesNo = true;
                }
                if (!string.IsNullOrEmpty(this.ScreenOrigin))
                {
                    this.ScreenExistsYesNo = true;
                }
                if (!string.IsNullOrEmpty(this.ScreenRace))
                {
                    this.ScreenExistsYesNo = true;
                }


            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/
        #endregion



        #region


        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {

            //get the previous value
            string previousValue = CMM.Data.GetData(SalesOrder.MasterTableID, fieldName, this.SalesOrderID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(SalesOrder.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(SalesOrder.MasterTableID, fieldName, this.SalesOrderID, fieldValue);

            //Process The Alerts
            if ((adminField.TrackChanges) && (trackChanges))
            {
                CMM.Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_SALESORDER, Globals.ALERT_TYPE_FIELD_CHANGE, this.ProjectTypeID, this.SalesOrderID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }

            //post processes
            switch (fieldName)
            {
                case "OnAirDate":

                    //if it's blanked out then blank out the Offline Follow Up date
                    if (this.ProjectTypeID == CMM.Globals.OMT)
                    {
                        this.OnAirDate = Functions.cmm_date(fieldValue);
                        string followUpDate = Functions.DateAdd(this.OnAirDate, "d", 30);
                        this.Update("Days30OnAir", followUpDate);
                        this.Days30OnAir = followUpDate;
                    }
                    break;
            }
        }
        public static void Update(int salesOrderID, string fieldName, object fieldValue)
        {
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            salesOrder.Update(fieldName, fieldValue);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        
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
                fieldID = AdminField.GetFieldID(SalesOrder.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data and return
            //***************************************************************
            string renderedValue = RenderField(fieldID);

            return renderedValue;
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SalesOrderID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }

       
        #endregion
        //***************************************************************
        //***************************************************************
        public void Add(string projectNickName)
        {
            this.Add(0, 0, 0, 0, "", 0, projectNickName);
        }
        public void Add(int marketID = 0, int stationID = 0, int projectTypeID = 0, int year = 0, string salesOrderName = "", int uniqueID = 0, string projectNickName = "")
        {
            Station station = new Station(stationID);
            string salesOrderQuarter = Functions.FormData("SalesOrderQuarter");
            bool locallyFunded = Functions.cmm_cbool(Functions.FormData("LocallyFunded"));
            int budgetedMonth = Functions.cmm_cint(Functions.FormData("BudgetedMonth"));
            int projectNumHooks = Functions.cmm_cint(Functions.FormData("OMTSubmissionNumProjectedHooks"));
            if (marketID == 0)
            {
                marketID = Functions.cmm_cint(Functions.FormData("MarketID"));
            }

            if (stationID == 0)
            {
                stationID = Functions.cmm_cint(Functions.FormData("StationID"));
            }

            if (projectTypeID == 0)
            {
                projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
            }

            if (uniqueID == 0)
            {
                uniqueID = Functions.cmm_cint(Functions.FormData("UniqueID"));
            }

            if (year == 0)
            {
                year = Functions.cmm_cint(Functions.FormData("Year"));
            }

            if (string.IsNullOrEmpty(salesOrderName))
            {
                salesOrderName = Functions.FormData("SalesOrderName");

            }

            if (string.IsNullOrEmpty(salesOrderName))
            {
                #region
                switch (projectTypeID)
                {
                    case Globals.CALLOUT:
                        salesOrderName = station.StationName + " " + year + " Callout";
                        break;
                    case Globals.PERCEPTUAL:
                        salesOrderName = station.StationName + " " + year + " Perceptual";
                        break;
                    case Globals.SCREENER:
                        salesOrderName = station.StationName + " " + year + " Screener";
                        break;
                    case Globals.OTHERRESEARCH:
                        salesOrderName = station.StationName + " " + year + " Other-Research";
                        break;
                    case Globals.DEEP_DIVES:
                        salesOrderName = station.StationName + " " + year + " Deep Dive";
                        break;

                    case Globals.FOCUSBLOG:
                        salesOrderName = station.StationName + " " + year + " Focus Blog";
                        break;
                    case Globals.OMT:
                        salesOrderName = station.StationName + " " + year + " OMT";
                        break;

                    case Globals.M_AND_M:
                        salesOrderName = station.StationName + " " + year + " M&M";
                        break;

                    case Globals.CREATIVE_TESTING:
                        salesOrderName = station.StationName + " " + year + " Creative Testing";
                        break;
                    case Globals.TALENT_GPS_STUDY:
                        salesOrderName = station.StationName + " " + year + " Talent GPS Study";
                        break;
                    case Globals.MUSIC_MEETING:
                        salesOrderName = station.StationName + " " + year + " Music Summit";
                        break;
                    default:
                        salesOrderName = station.StationName + " " + year + " Misc";
                        break;
                }
                #endregion
            }

            DatabaseConnect data = new DatabaseConnect();


            //make sure we don't have # in the Name
            salesOrderName = Functions.cmm_replace(salesOrderName, "#", " ");

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-add");
                data.AddParam("@SalesOrderName", salesOrderName);
                data.AddParam("@StationID", stationID);
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@Year", year);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SalesOrderID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            if (this.SalesOrderID > 0)
            {
                this.Load(this.SalesOrderID);
                station = new Station(this.StationID);
                Format format = new Format(station.FormatID);

                if (locallyFunded)
                {
                    this.Update("LocallyFunded", 1);
                }

                this.Update("BudgetedMonth", budgetedMonth);
                this.Update("SalesOrderQuarter", salesOrderQuarter);

                this.Update("SalesOrderName", salesOrderName, false);
                this.Update("CreatedFormat", format.FormatName);
                this.Update("CreatedStation", station.StationName);
                this.Update("CreateFormatID", format.FormatID);

                this.Update("MarketID", marketID);
                this.Update("FormatID", format.FormatID);

                //add the Station Branding and Station Slogan
                this.Update("StationSlogan", station.Slogan);
                this.Update("StationBranding", station.StationBranding);

                CMM.Project addProject = new CMM.Project();
                bool addNewProject = true;

                //decide if we want to auto add projects
                switch (projectTypeID)
                {
                    case Globals.DEEP_DIVES:
                    case Globals.CONSOLIDATED_CALLOUT:
                    case Globals.CONSOLIDATED_OMT:
                    case Globals.CALLOUT:
                        addNewProject = false;
                        break;
                }

                if (addNewProject)
                {
                    addProject.SalesOrderID = this.SalesOrderID;
                    addProject.Add(this);
                    if (!string.IsNullOrEmpty(projectNickName))
                    {
                        projectNickName = CMM.Functions.cmm_replace(projectNickName, "#", " ");
                        addProject.Update("ProjectName", projectNickName);
                    }
                    else
                    {
                        addProject.Update("ProjectName", salesOrderName);

                    }
                }

                switch (projectTypeID)
                {
                    case Globals.CONSOLIDATED_OMT:
                        this.Update("ShowOnDeliverablesReport", 0, false);
                        this.Update("OMTSubmissionReleaseForSubmission", true);
                        break;
                    case Globals.CALLOUT:

                    case Globals.CONSOLIDATED_CALLOUT:
                        this.Update("ShowOnDeliverablesReport", 0, false);
                        break;
                    case Globals.DEEP_DIVES:
                        string[] projectMonths = CMM.Functions.Split(CMM.Functions.FormData("ProjectMonth"));
                        for (int projectMonthCounter = 0; projectMonthCounter < projectMonths.Length; projectMonthCounter++)
                        {
                            int projectMonth = CMM.Functions.cmm_cint(projectMonths[projectMonthCounter]);
                            projectNickName = Functions.cmm_leadingZeros(projectMonth, 2);
                            projectNickName += "-" + CMM.Functions.GetMonthName(projectMonth);

                            addProject = new CMM.Project();
                            addProject.SalesOrderID = this.SalesOrderID;
                            addProject.Add(this);
                            addProject.Update("ProjectName", projectNickName);
                        }
                        break;
                    case Globals.OMT:

                        this.Update("ShowOnOMTChecklist", 1);
                        this.Update("OMTSubmissionNumProjectedHooks", projectNumHooks);
                        break;
                    case Globals.CREATIVE_TESTING:
                        #region
                        this.Update("ShowOnDeliverablesReport", 0, true);
                        if (uniqueID > 0)
                        {
                            CreativeTesting creativeTesting = new CreativeTesting(uniqueID);
                            creativeTesting.Update("ProjectID", addProject.ProjectID);
                        }
                        break;
                    #endregion
                    case Globals.FOCUSBLOG:
                        #region
                        //for focus Blogs add the three baby projects associated with it
                        //Update The Project

                        this.Update("ShowOnFocusGroupControlPanel", 1);

                        //first add the screener project
                        //   addProject = new CMM.Project();                       
                        addProject.Update("FocusGroupScreenerProject", true);
                        projectNickName = "Main Project";
                        addProject.Update("ProjectName", projectNickName);

                        //first add the discussion board
                        addProject = new CMM.Project();
                        addProject.SalesOrderID = this.SalesOrderID;
                        addProject.Add(this);
                        addProject.Update("FocusGroupQualifierProject", true);
                        projectNickName = "Qualifier Project";
                        addProject.Update("ProjectName", projectNickName);

                        //first add the MOD Guide
                        addProject = new CMM.Project();
                        addProject.SalesOrderID = this.SalesOrderID;
                        addProject.Add(this);
                        addProject.Update("FocusGroupMODGuide", true);
                        projectNickName = "MOD Guide";
                        addProject.Update("ProjectName", projectNickName);

                        //add observer
                        CMM.Observer addObserver = new CMM.Observer();
                        addObserver.SalesOrderID = this.SalesOrderID;
                        addObserver.PersonnelID = 39967; //observer@research.fm
                        addObserver.Add();

                        addObserver = new CMM.Observer();
                        addObserver.SalesOrderID = this.SalesOrderID;
                        addObserver.PersonnelID = 40044; //elizabeth fazio
                        addObserver.Add();

                        break;
                    #endregion
                    case Globals.STATION_REVIEW:
                        #region
                        CMM.StationReview.AddDefaults(addProject);
                        #endregion
                        break;
                    default:
                        break;

                }

                this.Add_EmailAlert();
            }
        }

        //****************************************************************************************************************

        
       
        //****************************************************************************************************************

        public static string CreateSalesOrderName(int stationID = 0, int projectTypeID = 0, string salesOrderQuarter = "", string salesOrderYear = "")
        {
            string salesOrderName = "";

            if (stationID == 0)
            {
                stationID = CMM.Functions.cmm_cint(CMM.Functions.FormData("StationID"));
            }

            if (projectTypeID == 0)
            {
                projectTypeID = CMM.Functions.cmm_cint(CMM.Functions.FormData("ProjectTypeID"));
            }

            if (string.IsNullOrEmpty(salesOrderQuarter))
            {
                salesOrderQuarter = CMM.Functions.FormData("SalesOrderQuarter");
            }

            if (string.IsNullOrEmpty(salesOrderYear))
            {
                salesOrderYear = CMM.Functions.FormData("Year");
            }

            Station station = new Station(stationID);
            ProjectType projectType = new CMM.ProjectType(projectTypeID);

            switch (projectTypeID)
            {
                case CMM.Globals.OMT:
                    salesOrderName = station.GetCalls() + " " + projectType.ProjectTypeName + "###";
                    break;
                default:
                    salesOrderName = station.GetCalls() + " " + projectType.ProjectTypeName;
                    break;
            }

            if (!string.IsNullOrEmpty(salesOrderQuarter))
            {
                salesOrderName += " " + salesOrderQuarter;
            }

            salesOrderName += " " + salesOrderYear;
            return salesOrderName;

        }
        public static SalesOrder[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            SalesOrder[] theList = null;
            int counter = 0;
            string localFunction = "SalesOrder.AffectedByStation";
            try
            {
                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@type", "salesorder-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new SalesOrder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SalesOrder();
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

            return theList;
        }


        public string ShowActionPlanAlert()
        {
            //1.23.26

            string actionPlanAlert = "";

            //get the project type
            CMM.ProjectType projectType = new ProjectType(this.ProjectTypeID);

            //Only for the project types that have action plans
            if (projectType.AllowActionPlans)
            {
                string actionPlanTriggerDate = Functions.cmm_date(this.ActionPlanTriggerDate);
                string presentationDate = Functions.cmm_date(this.PresentationDate);
                string presentationToTalentDate = Functions.cmm_date(this.PresentationToTalentDate);

                if (string.IsNullOrEmpty(this.ActionPlanTriggerDate))
                {
                    //but only show if we have other dates entered
                    if ((!string.IsNullOrEmpty(presentationDate)) || (!string.IsNullOrEmpty(presentationToTalentDate)))
                    {
                        actionPlanAlert = "<div class=\"alert_red text-center\"><h4><strong>No Action Plan Trigger Date Has Been Entered<br>Please Enter Date In Appropriate Field</strong></h4></div>";
                    }
                }
            }
            //return the value
            return actionPlanAlert;
        }
        public void HomePage()
        {
            string page = "salesorder/salesorder-home.aspx?SalesOrderID=" + this.SalesOrderID;
            Functions.Redirect(page, true);
        }

        public int GetOMTHookCountProjectType()
        {
            int numHooks = 0;
            if (this.ProjectTypeID == Globals.OMT)
            {
                int omtLocation = Functions.FindStringLocation(0, this.SalesOrderName, " OMT");

                if (omtLocation > 0)
                {
                    try
                    {
                        string newSalesOrderName = Functions.cmm_right(this.SalesOrderName, this.SalesOrderName.Length - omtLocation);
                        newSalesOrderName = Functions.cmm_replace(newSalesOrderName, "OMT", "");
                        newSalesOrderName = Functions.cmm_cstr(Functions.cmm_left(newSalesOrderName, 4));
                        numHooks = Functions.cmm_cint(newSalesOrderName);
                    }
                    catch
                    {

                    }
                }
            }


            return numHooks;

        }
        public static string ValidateFocusBlog(int salesOrderID)
        {
            //things to check

            //Date

            //if they have multi markets, thatthey are setup
            //make sure every market is assigned to a room



            return CMM.JSON.jsonWrite(true, "success");
        }
        public string EstimatedPresentationDate(bool showEstimatedCaption = false)
        {
            if (!string.IsNullOrEmpty(Functions.cmm_date(this.PresentationDate)))
            {
                return Functions.cmm_date(this.PresentationDate);
            }
            else
            {
                switch (this.ProjectTypeID)
                {
                    case Globals.CALLOUT:
                        return "";
                    default:
                        if (string.IsNullOrEmpty(Functions.cmm_date(this.OutOfFieldDate)))
                        {
                            if (showEstimatedCaption)
                            {
                                return "TBD";
                            }
                            else
                            {
                                return "";
                            }
                        }
                        else
                        {
                            string tempDate = "";
                            tempDate = Functions.DateAdd(Functions.cmm_date(this.OutOfFieldDate), "week", 3);

                            if (showEstimatedCaption)
                            {
                                return tempDate + " est";
                            }
                            else
                            {
                                return tempDate;
                            }
                        }


                }
            }
        }

        public void RenumberReports()
        {

            SalesOrder.RenumberReports(this.SalesOrderID);

            this.LoadProjects();

        }

        public static void RenewCalloutSalesOrders(string salesOrderIDs = "", int year = 0)
        {

            if (string.IsNullOrEmpty(salesOrderIDs))
            {
                salesOrderIDs = Functions.FormData("SalesOrderID");
            }

            if (year == 0)
            {
                year = Functions.cmm_cint(Functions.FormData("Year"));
            }
            string[] theList = Functions.Split(salesOrderIDs, ",");

            for (int counter = 0; counter < theList.Length; counter++)
            {
                int salesOrderID = Functions.cmm_cint(theList[counter]);
                if (salesOrderID > 0)
                {
                    SalesOrder salesOrder = new SalesOrder(salesOrderID);
                    Station station = new Station(salesOrder.StationID);
                    SalesOrder newSalesOrder = new SalesOrder();
                    int revenueAmount = Functions.cmm_cint(Functions.FormData("Revenue_" + salesOrderID));

                    newSalesOrder.Add(station.MarketID, salesOrder.StationID, salesOrder.ProjectTypeID, year);
                    newSalesOrder.Update("CalloutNumHookDays", salesOrder.CalloutNumHookDays);
                    if (revenueAmount > 0)
                    {
                        newSalesOrder.Update("Q1_Revenue", revenueAmount);
                    }
                }
            }
        }
        public static void RenewDeepDiveSalesOrders(string salesOrderIDs = "", int year = 0)
        {


            if (string.IsNullOrEmpty(salesOrderIDs))
            {
                salesOrderIDs = Functions.FormData("SalesOrderID");
            }

            if (year == 0)
            {
                year = Functions.cmm_cint(Functions.FormData("Year"));
            }
            string[] theList = Functions.Split(salesOrderIDs, ",");

            for (int counter = 0; counter < theList.Length; counter++)
            {
                int salesOrderID = Functions.cmm_cint(theList[counter]);
                if (salesOrderID > 0)
                {
                    SalesOrder salesOrder = new SalesOrder(salesOrderID);
                    Station station = new Station(salesOrder.StationID);
                    SalesOrder newSalesOrder = new SalesOrder();

                    //projectMonths will be processed during the add
                    newSalesOrder.Add(station.MarketID, salesOrder.StationID, salesOrder.ProjectTypeID, year);

                }
            }
        }
        public static void RenumberReports(int salesOrderID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-renumber-report-number");
                data.AddParam("@SalesOrderID", salesOrderID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.RenumberReports", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", salesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }


        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {



                CMM.Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_SALESORDER, Globals.ALERT_TYPE_REMOVED, this.ProjectTypeID, this.SalesOrderID);


                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-delete");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                data.AddParam("@USerName", Functions.CurrentUser());
                data.Execute(true);

                CMM.Email email = new Email(CMM.Email.INTRANET, 0);
                CMM.Station station = new CMM.Station(this.StationID);
                CMM.Market market = new CMM.Market(station.MarketID);
                CMM.Owner owner = new CMM.Owner(station.OwnerID);

                CMM.ProjectType projectType = new CMM.ProjectType(this.ProjectTypeID);

                email.EmailRequestID = projectType.EmailRequestID;
                if (email.EmailRequestID == 0)
                {
                    email.EmailRequestID = 100;
                }

                email.Subject = "Intranet Report - Sales Order Removed: " + this.SalesOrderName;
                email.Message += "<strong>Sales Order: </strong>" + this.SalesOrderName + "<br/>";
                email.Message += "<strong>Owner: </strong>" + owner.OwnerName + "<br/>";
                email.Message += "<strong>Station: </strong>" + station.StationName + "<br/>";
                email.Message += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                email.Message += "<strong>Remove By: </strong>" + Functions.CurrentUser() + "<br/>";
                email.Message += "<strong>Remove Date: </strong>" + Functions.Today() + "<br/><br/>";
                email.Send();
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.Delete()", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }


        }


        public static SalesOrder[] ListByYear(int year)
        {
            DatabaseConnect data = new DatabaseConnect();
            SalesOrder[] theList = null;
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-by-year");
                data.AddParam("@Year", year);
                dt = data.GetData(true, "SalesOrder.ListByYear");
                theList = new SalesOrder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SalesOrder();

                    theList[counter].SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", "SalesOrder.ListByYear"));
                    theList[counter].SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "SalesOrder.ListByYear");
                    theList[counter].ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName", "SalesOrder.ListByYear");

                    theList[counter].StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "SalesOrder.ListByYear"));
                    theList[counter].StationName = DatabaseConnect.DataRowField(row, "StationName", "SalesOrder.ListByYear");
                    theList[counter].StationLink = CMM.Links.Station(theList[counter].StationID, theList[counter].StationName);

                    theList[counter].Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderYear", "SalesOrder.ListByYear"));
                    theList[counter].SalesOrderQuarter = DatabaseConnect.DataRowField(row, "SalesOrderQuarter", "SalesOrder.ListByYear");
                    theList[counter].FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", "SalesOrder.ListByYear"));

                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.ListByYear", Functions.WebsiteRootLocation());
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

        public string Link(string caption = "", bool newPage = false, bool showHref = true)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.SalesOrder(this.SalesOrderID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.SalesOrder(this.SalesOrderID, this.SalesOrderName, showHref, newPage);
            }
        }

        public void Add_EmailAlert()
        {
            Station station = new Station(this.StationID);
            Owner owner = new Owner(station.OwnerID);
            Market market = new Market(station.MarketID);
            ProjectType projectType = new ProjectType(this.ProjectTypeID);

            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
            email.Subject = "Intranet Report - New Sales Order: " + this.SalesOrderName;
            email.Message += "<strong>Sales Order: </strong>" + this.SalesOrderName + "<br/>";
            email.Message += "<strong>Owner: </strong>" + owner.OwnerName + "<br/>";
            email.Message += "<strong>Station: </strong>" + station.StationName + "<br/>";
            email.Message += "<strong>Market: </strong>" + market.MarketName + "<br/>";
            email.Message += "<strong>Added By: </strong>" + Functions.CurrentUser() + "<br/>";
            email.Message += "<strong>Date Added: </strong>" + DateTime.Now.ToString() + "<br/><br/>";
            email.EmailRequestID = projectType.EmailRequestID;
            email.Send();

            CMM.Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_SALESORDER, Globals.ALERT_TYPE_CREATED, this.ProjectTypeID, this.SalesOrderID);
        }

        public string FocusGroupProjectStatus(Project project = null)
        {
            string status = "";
            string timeNow = DateTime.Now.ToString();

            if (project == null)
            {
                int projectID = this.GetMODGuideProjectID();
                project = new Project(projectID);
                project.LoadQuestions();
            }

            string startDate = CMM.FocusGroupPlatform.SessionStartDate(project);
            string endDate = CMM.FocusGroupPlatform.SessionEndDate(project);

            try
            {
                //if there isn't an actual online date, then hasn't started
                if (string.IsNullOrEmpty(startDate))
                {
                    status = "No Start Date";
                    return status;
                }

                if (string.IsNullOrEmpty(endDate))
                {
                    status = "Not End Date";
                    return status;
                }



                int numMinutesSinceStart = Functions.cmm_dateDiff(timeNow, startDate, "m");
                int numMinutesFromEnd = Functions.cmm_dateDiff(timeNow, endDate, "m");

                if (numMinutesSinceStart < 0)
                {
                    status = "Upcoming";
                    return status;
                }

                if ((numMinutesSinceStart >= 0) && (numMinutesFromEnd < 0))
                {
                    status = "In Progress";
                    return status;
                }

                if (numMinutesFromEnd > 0)
                {
                    status = "Completed";
                    return status;
                }
            }
            catch
            { }



            status = "Unknown";
            return status;


        }
        public int GetProjectID()
        {
            int projectID = 0;
            if (this.projectList == null)
            {
                this.LoadProjects();
            }

            if (this.projectList.Length > 0)
            {
                projectID = this.projectList[0].ProjectID;

            }

            return projectID;

        }

        public static string CleanUpWorkFlow(int salesOrderID)
        {
            SalesOrder salesOrder = new SalesOrder(salesOrderID);
            salesOrder.LoadProjects();

            //sales order path
            string salesOrderWorkFlowPath = CMM.WorkFlow.GetSalesOrderPath(salesOrderID);

            //get list of all projecty folders in the workflow
            // Make a reference to a directory.
            DirectoryInfo di = new DirectoryInfo(salesOrderWorkFlowPath);

            // Get a reference to each directory in that directory.
            DirectoryInfo[] diArr = di.GetDirectories();

            string deleteWorkFlowPath = Globals.WorkFlowPath() + "_removed\\";


            // Display the names of the directories.
            foreach (DirectoryInfo dri in diArr)
            {
                string directoryName = dri.Name;
                bool directoryFound = false;

                for (int projectCounter = 0; projectCounter < salesOrder.projectList.Length; projectCounter++)
                {
                    int projectID = salesOrder.projectList[projectCounter].ProjectID;
                    if (Functions.cmm_stringExists(directoryName, projectID.ToString()))
                    {
                        directoryFound = true;
                        break;
                    }
                }

                if (!directoryFound)
                {
                    string destinationFolder = deleteWorkFlowPath + directoryName;
                    //    bool moveSuccess = Functions.MoveFolder(dri.FullName, destinationFolder);
                    bool moveSuccess = false;
                    if (moveSuccess)
                    {
                        try
                        {
                            //       Directory.Delete(dri.FullName, true);
                        }
                        catch
                        {

                        }
                    }


                }

            }
            return "";



        }
        public static SalesOrder FindSalesOrder(int stationID, int year, int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder salesOrder = new SalesOrder();
            string localFunction = "CMM.SalesOrder.FindSalesOrder";

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-find-sales-order");
                data.AddParam("@StationID", stationID);
                data.AddParam("@Year", year);
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "SalesOrder.FindSalesOrder");

                foreach (DataRow row in dt.Rows)
                {
                    salesOrder.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.FindSalesOrder", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return salesOrder;

        }
        public static SalesOrder CurrentCalloutSalesOrder(int stationID)
        {
            string localFunction = "CMM.SalesORder.CurrentCalloutSalesOrder";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder salesOrder = new SalesOrder();

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-current-callout");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "CurrentCalloutSalesOrder.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    salesOrder.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return salesOrder;

        }
        public static SalesOrder[] Search(string searchText)
        {
            string localFunction = "CMM.SalesOrder.Search";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] salesOrderList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "SalesOrder.Search");
                salesOrderList = new SalesOrder[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    salesOrderList[counter] = new SalesOrder();
                    salesOrderList[counter].LoadRecord(row, localFunction);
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

            return salesOrderList;

        }
        public string JSON()
        {
            //this will write out the results of this class in a json Object
            return CMM.JSON.jsonWriteClass(this);

        }

        //****************************************************************************************************************
        //                                                    Computed Fields
        //****************************************************************************************************************

        private int GetTotalWebCompletes()
        {

            //open up a LOG to track the processing
            Log processLog = new Log("SalesOrder.GetTotalWebCompletes", Functions.WebsiteRootLocation());
            processLog.AddNote("Params", "SalesOrderID:  " + this.SalesOrderID);

            DatabaseConnect data = new DatabaseConnect();
            int numRecords = 0;

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-researchfm-webcompletes");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                numRecords = Functions.cmm_cint(data.GetField("NumRecords", true, "GetTotalWebCompletes"));
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.GetTotalWebCompletes", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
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
        public string ContactList(string listType = "")
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string contactList = "";


            try
            {

                data.StoredProcedure = "PersonnelJob_Process";
                data.AddParam("@Type", "stationpersonnel-jobtitle");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@JobTitle", "Callout Contact");
                dt = data.GetData(true, "SalesOrder.ContactList");
                foreach (DataRow row in dt.Rows)
                {
                    int personnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "SalesOrder.ContactList"));
                    string personnelName = DatabaseConnect.DataRowField(row, "Name", "SalesOrder.ContactList");
                    string personnelEmail = DatabaseConnect.DataRowField(row, "Email", "SalesOrder.ContactList");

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
                        default:
                            contactList += personnelName;
                            break;

                    }
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrder.ContactList", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return contactList;
        }

        public DropDownData[] ProjectDropDownList(string headerText = "")
        {
            DropDownData[] dropDownList = null;

            //if the projects aren't loaded yet, then load them
            if (this.projectList == null)
            {
                this.LoadProjects();
            }

            dropDownList = Project.DropDownList(this.projectList, headerText);

            return dropDownList;

        }
        public void GetNumReports()
        {
            //if the projects aren't loaded yet, then load them
            if (this.projectList == null)
            {
                this.LoadProjects();
            }

            int numScheduled = 0;
            int numNotPosted = 0;
            int numPosted = 0;

            for (int counter = 0; counter < this.projectList.Length; counter++)
            {
                Project project = this.projectList[counter];
                numScheduled++;

                if (string.IsNullOrEmpty(project.ReportPostedDate.ToString()))
                {
                    numNotPosted++;
                }
                else
                {
                    numPosted++;
                }
            }

            this.NumReportsScheduled = numScheduled;
            this.NumReportsPosted = numPosted;
            this.NumReportsNotPosted = numNotPosted;

            return;
        }

        public static DropDownData[] DropDownList(SalesOrder[] salesOrderList, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[salesOrderList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[salesOrderList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < salesOrderList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = salesOrderList[counter].SalesOrderID.ToString();
                dropDownList[recordCounter].DropDownDescription = salesOrderList[counter].SalesOrderName;
                recordCounter++;
            }

            return dropDownList;

        }


        public void LoadProjects()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-projectlist");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                dt = data.GetData(true, "SalesOrder.LoadProjects");
                this.projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    this.projectList[counter] = new Project();

                    this.projectList[counter].LoadRecord(row);
                    this.projectList[counter].salesOrder = this;
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.LoadProjects", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            for (int projectCounter = 0; projectCounter < this.projectList.Length; projectCounter++)
            {

            }


        }
        private double GetTotalActualCost()
        {

            double totalCost = 0;

            if (this.projectList == null)
            {
                this.LoadProjects();
            }

            for (int counter = 0; counter < this.projectList.Length; counter++)
            {
                Project project = this.projectList[counter];

                totalCost += project.TotalActualCost;
            }
            return totalCost;
        }

        private double GetTotalActualFieldingCost()
        {

            double totalCost = 0;

            if (this.projectList == null)
            {
                this.LoadProjects();
            }

            for (int counter = 0; counter < this.projectList.Length; counter++)
            {
                Project project = this.projectList[counter];

                totalCost += project.TotalActualFieldingCost;
            }
            return totalCost;
        }

        public int GetFirstProjectID()
        {
            int projectID = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SalesOrder_Process";
                data.AddParam("@Type", "salesorder-get-first-projectid");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                projectID = CMM.Functions.cmm_cint(data.GetField("ProjectID", true, "GetQualifierSurveyID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.GetFirstProjectID", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return projectID;
        }
        public void GetCurrentScreen()
        {

            if (this.ProjectTypeID == Globals.CALLOUT)
            {
                CalloutScreen screen = new CalloutScreen(this.StationID);

                this.ScreenRace = screen.ScreenRace;
                this.ScreenDemo = screen.ScreenDemo;
                this.ScreenListening = screen.ScreenListening;
                this.ScreenGeography = "N/A";
            }
        }


        public int GetScreenerDocumentProjectID()
        {
            int projectID = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-get-screener-document-projectid");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                projectID = CMM.Functions.cmm_cint(data.GetField("ProjectID", true, "GetScreenerProjectID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.GetScreenerProjectID", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return projectID;
        }
        public int GetScreenerSurveyProjectID()
        {
            int projectID = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-get-screener-survey-projectid");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                projectID = CMM.Functions.cmm_cint(data.GetField("ProjectID", true, "GetScreenerProjectID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.GetScreenerProjectID", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return projectID;
        }
        public int GetMODGuideProjectID()
        {
            int projectID = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-get-modguide-projectid");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                projectID = CMM.Functions.cmm_cint(data.GetField("ProjectID", true, "GetMODGuideProjectID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.GetMODGuideProjectID", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return projectID;
        }
        public int GetQualifierProjectID()
        {
            int projectID = 0;
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "FocusGroupPlatform_Process";
                data.AddParam("@Type", "fgp-get-qualifier-projectid");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                projectID = CMM.Functions.cmm_cint(data.GetField("ProjectID", true, "GetDiscussionBoardSurveyID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SalesOrder.GetDiscussionBoardSurveyID", Functions.WebsiteRootLocation());
                log.AddNote("SalesOrderID", this.SalesOrderID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return projectID;
        }

        public static SalesOrder[] OMTCheckList()
        {
            string localFunction = "CMM.SalesOrder.OMTChecklist";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] list = null;


            data.StoredProcedure = "OMT_Checklist_Process";
            data.AddParam("@Type", "omt-checklist-list"); //pulls in all sales order information
            dt = data.GetData(true, "OMTCheckList.Load");
            list = new SalesOrder[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new SalesOrder();
                list[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return list;
        }
        public static SalesOrder[] List(int projectTypeID, int year = 0)
        {
            string localFunction = "CMM.SalesOrder.List";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] list = null;


            data.StoredProcedure = "SalesOrder_Process";
            data.AddParam("@Type", "salesorder-by-projecttype");
            data.AddParam("@Year", year);
            data.AddParam("@ShowIncrementalYears", 1); //show's from that year on
            data.AddParam("@ProjectTypeID", projectTypeID);
            dt = data.GetData(true, "SalesOrder.List");
            list = new SalesOrder[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new SalesOrder();
                list[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return list;


        }

        public static SalesOrder[] PresentationList()
        {
            string localFunction = "CMM.SalesOrder.PresentationList";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] list = null;
            string startDate = Functions.cmm_mondaysDate(Functions.Today());
            string endDate = Functions.DateAdd(startDate, "d", 6);

            data.StoredProcedure = "SalesOrder_Process";
            data.AddParam("@Type", "salesorder-presentation-date-list");
            data.AddParam("@StartDate", startDate);
            data.AddParam("@EndDate", endDate);
            dt = data.GetData(true, localFunction);
            list = new SalesOrder[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new SalesOrder();
                list[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return list;


        }

        public static SalesOrder[] SortDateList()
        {
            string localFunction = "CMM.SalesOrder.SortDateList";
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SalesOrder[] list = null;
            string startDate = Functions.cmm_mondaysDate(Functions.Today());
            string endDate = Functions.DateAdd(startDate, "d", 6);

            data.StoredProcedure = "SalesOrder_Process";
            data.AddParam("@Type", "salesorder-sort-date-list");
            data.AddParam("@StartDate", startDate);
            data.AddParam("@EndDate", endDate);
            dt = data.GetData(true, localFunction);
            list = new SalesOrder[dt.Rows.Count];

            foreach (DataRow row in dt.Rows)
            {
                list[counter] = new SalesOrder();
                list[counter].LoadRecord(row, localFunction);
                counter++;
            }

            return list;


        }


        public void TagFormat(Format[] formatList)
        {
            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.Format format = formatList[counter];
                if (format.FormatID == this.FormatID)
                {
                    this.Format = format;
                    break;
                }
            }
        }
        public void TagMarket(Market[] marketList)
        {
            for (int counter = 0; counter < marketList.Length; counter++)
            {
                CMM.Market market = marketList[counter];
                if (market.MarketID == this.MarketID)
                {
                    this.Market = market;
                    break;
                }
            }
        }
        public void TagProjecType(ProjectType[] projectTypeList)
        {
            for (int counter = 0; counter < projectTypeList.Length; counter++)
            {
                CMM.ProjectType projectType = projectTypeList[counter];
                if (projectType.ProjectTypeID == this.ProjectTypeID)
                {
                    // this.ProjectType = projectType;
                    break;
                }
            }
        }
        public void TagStation(Station[] stationList)
        {
            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.Station station = stationList[counter];
                if (station.StationID == this.StationID)
                {
                    this.Station = station;
                    break;
                }
            }
        }
        #endregion


        public class OMTChecklist
        {

            public OMTChecklist() { }


            public static DataTable GetData()
            {

                SalesOrder[] salesOrderList = SalesOrder.OMTCheckList();

                DataTable table = new DataTable();
                table.Columns.Add("SalesOrderID", typeof(int));
                table.Columns.Add("SalesOrder", typeof(string));
                table.Columns.Add("ProjectName", typeof(string));
                table.Columns.Add("Station", typeof(string));
                table.Columns.Add("Market", typeof(string));
                table.Columns.Add("Format", typeof(string));
                table.Columns.Add("BudgetedMonth", typeof(string));
                table.Columns.Add("ShowOnCheckList", typeof(string));
                //table.Columns.Add("PreTestAnalysisSent", typeof(string));
                table.Columns.Add("OMTWorksheetSent", typeof(string));
                table.Columns.Add("ScreenExists", typeof(string));
                //dion table.Columns.Add("PerceptualPortion", typeof(string));
                //dion_delete table.Columns.Add("PerceptualPortionApprovedDate", typeof(string));
                table.Columns.Add("HooksSubmittedDate", typeof(string));
                table.Columns.Add("NumHooksSubmitted", typeof(int));
                table.Columns.Add("InFieldDate", typeof(string));
                table.Columns.Add("OutOfFieldDate", typeof(string));
                table.Columns.Add("MusicSortDate", typeof(string));
                table.Columns.Add("MusicSortBy", typeof(string));
                table.Columns.Add("ChangesOnAirDate", typeof(string));
                table.Columns.Add("PostDateAnalysisDate", typeof(string));
                table.Columns.Add("PostDateAnalysisSentDate", typeof(string));


                for (int counter = 0; counter < salesOrderList.Length; counter++)
                {
                    SalesOrder salesOrder = salesOrderList[counter];
                    int projectID = salesOrder.GetProjectID();
                    CMM.Project project = new CMM.Project(projectID);
                    CMM.Station station = new CMM.Station(salesOrder.StationID);
                    CMM.Market market = new CMM.Market(station.MarketID);
                    CMM.Format format = new CMM.Format(station.FormatID);
                    int numHooks = 0;

                    DataRow row = table.Rows.Add();
                    row["SalesOrderID"] = salesOrder.SalesOrderID;
                    row["SalesOrder"] = salesOrder.SalesOrderName;
                    row["ProjectName"] = project.ProjectNameFull;
                    row["Station"] = station.StationName;
                    row["Market"] = market.MarketName;
                    row["Format"] = format.FormatName;
                    row["BudgetedMonth"] = CMM.Functions.GetMonthName(salesOrder.BudgetedMonth);

                    row["ShowOnCheckList"] = CMM.Functions.CBoolToText(salesOrder.ShowOnOMTChecklist);
                    //dion_delete row["PreTestAnalysisSent"] = CMM.Functions.CBoolToText(salesOrder.PreTestAnalysisSentYesNo);
                    //dion_delete row["OMTWorksheetSent"] = CMM.Functions.CBoolToText(salesOrder.OMTWorksheetSentYesNo);
                    row["ScreenExists"] = CMM.Functions.CBoolToText(salesOrder.ScreenExistsYesNo);
                    //dion_delete row["PerceptualPortion"] = CMM.Functions.CBoolToText(salesOrder.PerceptualPortionYesNo);
                    //dion_delete row["PerceptualPortionApprovedDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.PerceptualPortionApprovedDate), "N/A");
                    row["HookEnteredDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(project.HookEnteredDate), "N/A");
                    row["NumHooksSubmitted"] = numHooks;
                    row["InFieldDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.InFieldDate), "N/A");
                    row["OutOfFieldDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.OutOfFieldDate), "N/A");
                    row["MusicSortDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.MusicSortDate), "N/A");
                    row["MusicSortBy"] = CMM.Functions.cmm_defaultValue(salesOrder.MusicSortedBy, "N/A");
                    row["ChangesOnAirDate"] = "N/A"; // CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(station.ChangesOnAirDate), "N/A");
                    row["PostDateAnalysisDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.Days30OnAir), "N/A");
                    row["PostDateAnalysisSentDate"] = CMM.Functions.cmm_defaultValue(CMM.Functions.cmm_date(salesOrder.PostTestAnalysisSentDate), "N/A");

                }

                return table;



            }


        }


        //****************************************************************************************************************
        //****************************************************************************************************************
        //****************************************************************************************************************
        public class Alerts
        {
            //****************************************************************************************************************
            private const int CriticalMassMediaAppID = 96;
            //****************************************************************************************************************

            public static void ProcessSalesOrderAlerts()
            {
                //setup the app settings
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.TagStartingProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }

                //tag the starting process
                cmmProcessingApp.TagStartingProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Process has started";
                cmmProcessingApp.UpdateProcessingLog();
                #endregion

                SalesOrder.Alerts.InFieldAlert.SendAlerts();
                SalesOrder.Alerts.PercentCompleteAlert.SendAlerts();
                SalesOrder.Alerts.PercentCompleteBannerAlert.SendAlerts();
                SalesOrder.Alerts.OMTAlerts.ProcessOMTAlerts(); //added 10.30.22

                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);

            }
            //****************************************************************************************************************
            //****************************************************************************************************************
            //****************************************************************************************************************
            public class InFieldAlert
            {
                //****************************************************************************************************************
                public static Project[] List()
                {
                    string localFunction = "CMM.SalesOrder.Alerts.InFieldAlert.List";
                    int counter = 0;
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project[] list = null;


                    data.StoredProcedure = "SalesOrderAlert_Process";
                    data.AddParam("@Type", "salesorder-alert-infielddate");
                    dt = data.GetData(true, "SalesOrder.List");
                    list = new Project[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Project();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }

                    return list;


                }
                public static void SendAlerts()
                {

                    Project[] projectList = List();

                    for (int counter = 0; counter < projectList.Length; counter++)
                    {
                        CMM.Project project = projectList[counter];
                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                        project.LoadAll();

                        CMM.Quota quota = project.GetQuota("Total");
                        double numCompletes = quota.WebCompletes;
                        double targetCompletes = quota.WebTarget;
                        double percentComplete = Functions.cmm_divide(numCompletes, targetCompletes);
                        percentComplete = percentComplete * 100;

                        CMM.Email email = new Email(CMM.Email.INTRANET, 142);
                        email.EmailRequestID = 154;
                        email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", salesOrder.SalesOrderName);
                        email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", salesOrder.SalesOrderName);

                        email.Subject = Functions.cmm_replace(email.Subject, "[NUMDAYS]", salesOrder.InFieldDateAlertSentThreshold);
                        email.Message = Functions.cmm_replace(email.Message, "[NUMDAYS]", salesOrder.InFieldDateAlertSentThreshold);

                        email.Subject = Functions.cmm_replace(email.Subject, "[INFIELDDATE]", CMM.Functions.cmm_date(salesOrder.InFieldDate));
                        email.Message = Functions.cmm_replace(email.Message, "[INFIELDDATE]", CMM.Functions.cmm_date(salesOrder.InFieldDate));

                        email.Subject = Functions.cmm_replace(email.Subject, "[NUMCOMPLETES]", numCompletes);
                        email.Message = Functions.cmm_replace(email.Message, "[NUMCOMPLETES]", numCompletes);

                        email.Subject = Functions.cmm_replace(email.Subject, "[PERCENTCOMPLETE]", Functions.RoundDownAt5(percentComplete, 1));
                        email.Message = Functions.cmm_replace(email.Message, "[PERCENTCOMPLETE]", Functions.RoundDownAt5(percentComplete, 1));

                        email.Send();
                        salesOrder.Update("InFieldDateAlertSent", "getdate()");
                    }

                }
                //****************************************************************************************************************
            }

            //****************************************************************************************************************
            //****************************************************************************************************************
            //****************************************************************************************************************
            public class PercentCompleteAlert
            {
                //****************************************************************************************************************
                public static Project[] List()
                {
                    string localFunction = "CMM.SalesOrder.Alerts.PercentCompleteAlert.List";
                    int counter = 0;
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project[] list = null;


                    data.StoredProcedure = "SalesOrderAlert_Process";
                    data.AddParam("@Type", "salesorder-alert-percent-complete");
                    dt = data.GetData(true, localFunction);
                    list = new Project[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Project();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }

                    return list;


                }
                public static void SendAlerts()
                {
                    //[PROJECT]
                    //[PERCENT]
                    ///[NUMCOMPLETES]
                    /////ID 143
                    ///Email ID 155
                    //get the list
                    Project[] projectList = List();

                    for (int counter = 0; counter < projectList.Length; counter++)
                    {
                        CMM.Project project = projectList[counter];
                        project.LoadAll();

                        CMM.Quota quota = project.GetQuota("Total");
                        double numCompletes = quota.WebCompletes;
                        double targetCompletes = quota.WebTarget;
                        double percentComplete = Functions.cmm_divide(numCompletes, targetCompletes);
                        percentComplete = percentComplete * 100;

                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                        CMM.Email email = new Email(CMM.Email.INTRANET, 143);
                        email.EmailRequestID = 155;
                        email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", salesOrder.SalesOrderName);
                        email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", salesOrder.SalesOrderName);

                        email.Subject = Functions.cmm_replace(email.Subject, "[THRESHOLD]", salesOrder.PercentCompletedEmailThreshold);
                        email.Message = Functions.cmm_replace(email.Message, "[THRESHOLD]", salesOrder.PercentCompletedEmailThreshold);

                        email.Subject = Functions.cmm_replace(email.Subject, "[NUMCOMPLETES]", CMM.Functions.cmm_cint(numCompletes));
                        email.Message = Functions.cmm_replace(email.Message, "[NUMCOMPLETES]", CMM.Functions.cmm_cint(numCompletes));

                        email.Subject = Functions.cmm_replace(email.Subject, "[PERCENTCOMPLETE]", CMM.Functions.cmm_cint(percentComplete));
                        email.Message = Functions.cmm_replace(email.Message, "[PERCENTCOMPLETE]", CMM.Functions.cmm_cint(percentComplete));

                        email.Send();
                        salesOrder.Update("PercentCompletedEmailSent", "getdate()");
                    }

                }
                //****************************************************************************************************************
            }

            public class PercentCompleteBannerAlert
            {
                public static Project[] List()
                {
                    string localFunction = "CMM.SalesOrder.Alerts.PercentCompleteBannerAlert.List";
                    int counter = 0;
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Project[] list = null;


                    data.StoredProcedure = "SalesOrderAlert_Process";
                    data.AddParam("@Type", "salesorder-alert-percent-complete-banner");
                    dt = data.GetData(true, localFunction);
                    list = new Project[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Project();
                        list[counter].LoadRecord(row, localFunction);
                        counter++;
                    }

                    return list;


                }
                public static void SendAlerts()
                {
                    //[PROJECT]
                    //[PERCENT]
                    ///[NUMCOMPLETES]
                    /////ID 144
                    ///Email ID 156
                    /// //get the list
                    Project[] projectList = List();

                    for (int counter = 0; counter < projectList.Length; counter++)
                    {
                        CMM.Project project = projectList[counter];
                        project.LoadAll();

                        CMM.Quota quota = project.GetQuota("Total");
                        double numCompletes = quota.WebCompletes;
                        double targetCompletes = quota.WebTarget;
                        double percentComplete = Functions.cmm_divide(numCompletes, targetCompletes);
                        percentComplete = percentComplete * 100;

                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                        CMM.Email email = new Email(CMM.Email.INTRANET, 144);
                        email.EmailRequestID = 156;
                        email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT]", salesOrder.SalesOrderName);
                        email.Message = Functions.cmm_replace(email.Message, "[PROJECT]", salesOrder.SalesOrderName);

                        email.Subject = Functions.cmm_replace(email.Subject, "[THRESHOLD]", salesOrder.PercentCompletedBannerCheckEmailSentThreshold);
                        email.Message = Functions.cmm_replace(email.Message, "[THRESHOLD]", salesOrder.PercentCompletedBannerCheckEmailSentThreshold);

                        email.Subject = Functions.cmm_replace(email.Subject, "[NUMCOMPLETES]", CMM.Functions.cmm_cint(numCompletes));
                        email.Message = Functions.cmm_replace(email.Message, "[NUMCOMPLETES]", CMM.Functions.cmm_cint(numCompletes));

                        email.Subject = Functions.cmm_replace(email.Subject, "[PERCENTCOMPLETE]", CMM.Functions.cmm_cint(percentComplete));
                        email.Message = Functions.cmm_replace(email.Message, "[PERCENTCOMPLETE]", CMM.Functions.cmm_cint(percentComplete));

                        email.Send();
                        salesOrder.Update("PercentCompletedBannerCheckEmailSent", "getdate()");
                    }
                }
            }


            public class OMTAlerts
            {


                public static SalesOrder[] GetSalesOrderList()
                {

                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    SalesOrder[] theList = null;
                    int rowCounter = 0;
                    string localFunction = "SalesOrder.Alerts.OMTAlerts.GetProjectList";
                    try
                    {

                        data.StoredProcedure = "ProjectAlerts_Process";
                        data.AddParam("@Type", "omt-salesorder-alert-list");
                        dt = data.GetData(true, localFunction);
                        theList = new SalesOrder[dt.Rows.Count];
                        foreach (DataRow row in dt.Rows)
                        {
                            theList[rowCounter] = new SalesOrder();
                            theList[rowCounter].LoadRecord(row, localFunction);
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
                public static void ProcessOMTAlerts()
                {
                    //get list of projects
                    CMM.SalesOrder[] salesOrderList = Alerts.OMTAlerts.GetSalesOrderList();
                    int dateDiff = 0;
                    string todaysDate = Functions.Today();

                    for (int counter = 0; counter < salesOrderList.Length; counter++)
                    {
                        CMM.SalesOrder salesOrder = salesOrderList[counter];

                        if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(salesOrder.OutOfFieldDate)))
                        {
                            if (string.IsNullOrEmpty(salesOrder.OMTAlertActualOfFieldSent))
                            {
                                dateDiff = Functions.cmm_dateDiff(todaysDate, salesOrder.OutOfFieldDate);
                                if (dateDiff >= 14)
                                {
                                    if (string.IsNullOrEmpty(salesOrder.MusicReportSentDate))
                                    {
                                        SendActualOfOfFieldDateEmail(salesOrder);
                                    }
                                    else
                                    {
                                        salesOrder.Update("OMTAlertActualOfFieldSent", "1/1/2000");
                                    }
                                }
                            }

                        }

                        if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(salesOrder.MusicReportSentDate)))
                        {
                            if (string.IsNullOrEmpty(salesOrder.OMTAlertMusicReportSent))
                            {
                                dateDiff = Functions.cmm_dateDiff(todaysDate, salesOrder.MusicReportSentDate);
                                if (dateDiff >= 21)
                                {
                                    if (string.IsNullOrEmpty(salesOrder.MusicSortDate))
                                    {
                                        SendMusicReportSentDateEmail(salesOrder);
                                    }
                                    else
                                    {
                                        salesOrder.Update("OMTAlertMusicReportSent", "1/1/2000");
                                    }
                                }
                            }

                        }


                        if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(salesOrder.MusicSortDate)))
                        {
                            if (string.IsNullOrEmpty(salesOrder.OMTAlertMusicSortedSent))
                            {
                                dateDiff = Functions.cmm_dateDiff(todaysDate, salesOrder.MusicSortDate);
                                if (dateDiff >= 21)
                                {
                                    if (string.IsNullOrEmpty(salesOrder.OnAirDate))
                                    {
                                        SendMusicSortedDateEmail(salesOrder);
                                    }
                                    else
                                    {
                                        salesOrder.Update("OMTAlertMusicSortedSent", "1/1/2000");
                                    }
                                }
                            }

                        }

                        if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(salesOrder.OnAirDate)))
                        {
                            if (string.IsNullOrEmpty(salesOrder.OMTAlertChangeOnAirSent))
                            {
                                dateDiff = Functions.cmm_dateDiff(todaysDate, salesOrder.OnAirDate);
                                if (dateDiff >= 60)
                                {
                                    if (string.IsNullOrEmpty(salesOrder.PostTestAnalysisSentDate))
                                    {
                                        SendChangeOnAirDateEmail(salesOrder);
                                    }
                                    else
                                    {
                                        salesOrder.Update("OMTAlertChangeOnAirSent", "1/1/2000");
                                    }
                                }
                            }

                        }
                    }
                }

                public static void SendActualOfOfFieldDateEmail(CMM.SalesOrder salesOrder)
                {
                    CMM.Email email = new Email(Email.INTRANET, 223);
                    email.EmailRequestID = 184;

                    email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[OUT_OF_FIELD_DATE]", Functions.cmm_date(salesOrder.OutOfFieldDate));
                    email.Send();

                    salesOrder.Update("OMTAlertActualOfFieldSent", "getdate()");
                }

                public static void SendMusicReportSentDateEmail(CMM.SalesOrder salesOrder)
                {
                    CMM.Email email = new Email(Email.INTRANET, 224);
                    email.EmailRequestID = 185;

                    email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[MUSIC_REPORT_SENT_DATE]", Functions.cmm_date(salesOrder.MusicReportSentDate));
                    email.Send();

                    salesOrder.Update("OMTAlertMusicReportSent", "getdate()");
                }

                public static void SendMusicSortedDateEmail(CMM.SalesOrder salesOrder)
                {
                    CMM.Email email = new Email(Email.INTRANET, 225);
                    email.EmailRequestID = 186;

                    email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[MUSIC_SORTED_DATE]", Functions.cmm_date(salesOrder.MusicSortDate));
                    email.Send();

                    salesOrder.Update("OMTAlertMusicSortedSent", "getdate()");
                }

                public static void SendChangeOnAirDateEmail(CMM.SalesOrder salesOrder)
                {
                    CMM.Email email = new Email(Email.INTRANET, 226);
                    email.EmailRequestID = 187;

                    email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", salesOrder.SalesOrderName);
                    email.Message = Functions.cmm_replace(email.Message, "[CHANGE_ON_AIR_DATE]", Functions.cmm_date(salesOrder.OnAirDate));
                    email.Send();

                    salesOrder.Update("OMTAlertChangeOnAirSent", "getdate()");
                }
            }
        }

    }


}