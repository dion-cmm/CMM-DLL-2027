using CMM.TallyService;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using System;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using static CMM.Station;

namespace CMM
{
    [DataContract]

    public class Station
    {

        //****************************************************************************************************************
        public const int MasterTableID = 9;
        //****************************************************************************************************************

        //db fields
        public int StationID = 0;
        public int MarketID = 0;
        public string StationName = "";


        public string MarketName = "";
        public int OwnerID = 0;
        public int FormatID = 0;
        public string Frequency = "";
        public string Station_Frequency = "";
        public string Website = "";
        public string Email = "";
        public string Slogan = "";
        public string Station_Slogan = "";
        public string TimeZone = "";
        public string Phone = "";
        public string Address = "";
        public string City = "";
        public string State = "";
        public string Zip = "";
        public string DateAdded = null;
        public string AddedBy = "";
        public string Keywords = "";
        public string FormerStationInfo = "";
        public string FormerFormat = "";
        public string OwnerName = "";
        public int ConsolidatedStationID = 0;
        public string LastExposureReportDate = "";
        public string LastExposureReporTAADate = "";
        public string ExposureReportJSON = "";
        public string LastStationMonitorDate = ""; //8716 1.23.23
        public bool XRayArchitectureAllowOverride = false; //8059 - 3.18.22

        public bool HasAvailableTranscripts = false; //10868 - 8.19.26

        //gselector stuff
        //dion_Delete   public string GSelectorSettingsLastUpdated = "";
        //dion_Delete  public string GSelectorServerDatabaseLastChecked = "";
        //dion_Delete public int GSelectorScheduleLogDatabaseID = 0; //753 - only KAJA (probably not needed)

        public int GSelectorServerDatabaseID = 0;
        //dion_delete 8.89.25 public bool GSelectorCustomStation = false; //10.1.21 - FID: 7570


        //Media Monitors
        public int MediaMonitorStationID = 0;
        //dion_delete        public bool MediaMonitorTrackLogs = false;
        //dion_delete public string MediaMonitorLastLogDate = "";
        public string MediaMonitorLastRequested = "";
        public int MediaMonitorRequestedCount = 0;  //fld 7860
        //dion_delete public bool MediaMonitorProcessing = false; //7862
        //dion_delete public bool MediaMonitorProcessedToday = false; //6.7.25



        public string StationLogo = "";

        public string StationNotes = ""; //5.24.22 - fld8251
        public string Format = "";
        public bool HideOnActionPlan = false;
        public bool DontShowSongAveraging = false;
        public bool DontShowActionPlan = false;
        public bool DontShowCalloutCalendar = false;
        public bool DontShowLabelSongHistory = false;
        public bool DontShowConsolidatedReport = false;
        public bool DontShowConsolidatedPushReport = false;
        public bool DontShowSongHistoryReport = false;
        public bool DontShowGSelector = false; //FID: 1081
        public bool DontShowSpinsScores = false;
        public bool DontShowSocialMediaHandle = false;
        public bool DontShowExposureReportWeb = false;  //7287

        public string SurveyStationBranding = "";
        public bool HasMontage = false;
        public int SpinsScoresimplementation = 0;
        public int ShowOrder = 0;
        public bool HideInWorkFlow = false;
        public bool TemplateWizardDontShow = false;
        public string TemplateWizardOptionValue = "";
        public string StationBranding = "";
        public string MediabaseLastDaySpins = "";
        public int QuintileYearSetupID = 0; //fid: 6305
        public bool BINAffiliate = false; //fid: 6875
        public bool PullForTalentShowReport = false; //fid: 8656
        public bool FormatSummaryAligned = false; //fid: 9546
        public bool AllowForMixerPowerSheet = false; //fid 9822 - 3.15.25
        public bool HideInTrendsReportAudit = false; //10032 - 6.10.25
        public int SimulcastPrimaryStationID = 0; //10033 -  6.13.25
        //from Zap-Reports
        public string TargetDemo = "";//FID: 5309
        public int TargetRank = 0;//FID: 5310
        public int P1834Rank = 0;//FID: 5311
        public int P2534Rank = 0; //FID: 5312
        public double AverageAge = 0; //FID: 5313
        public double MarketBlackPercent = 0; //FID:  5314
        public double MarketHispanicPercent = 0; //FID:  5315
        public double AverageEraYear = 0; ////FID:  5316
        public double AverageGoldYear = 0;//FID:  5317
        public string MusicMonitorLastUpdated = "";//FID:  5318
        public string MusicMonitorFilename = ""; //FIUD : 6692
        public string MusicMonitorDateRange = "";//FID:   6693
        public string GRCAnalysisDateRange = ""; //6696
        public string GRCAnalysisFilename = "";// 6696
        public string GRCAnalysisLastUpdated = ""; //6697

        //from dave reports
        public double MarketBlackComp12Plus = 0;
        public double MarketHispanicComp12Plus = 0;
        public double StationBlackAQHPercent1849 = 0;
        public double StationHispanicAQHPercent1849 = 0;
        public double StationOtherAQHPercent1849 = 0;

        //for Tally
        public bool NewTallyStation = false; //djr - 2.14.22

        public int AnalysisFormatID = 0; //FID = 7967


        //for the Market/Format RollUp
        #region
        //dion_delete   public int NielsenStationID = 0; 


        public int ActOneFormatID = 0;  //8157 - 3.29.22
        public int ActOneMarketID = 0;  //8158 - 3.29.22

        public int BIAFormatID = 0; //8159 - 3.29.22
        public int BIAMarketID = 0; //8160 - 3.29.22

        public int TapScanFormatID = 0; //8156 - 3.29.22
        public int TapScanMarketID = 0; //8155 - 3.29.22

        public int IHeartMediaMarketID = 0; //8161 - 3.29.22
        public int IHeartMediaFormatID = 0; //8162 - 3.29.22

        public int TritonMarketID = 0; //
        public int TritonFormatID = 0; //

        //Mediabase Information
        public int MediabaseStationID = 0;

        public string FormatCenterCurator = ""; //4.9.22 8199
        public string ShowTalentTracker = ""; //8201 - 4/9/22


        public int NielsenStationID = 0; //dionx - need to figure this out on the intranet station page
        #endregion





        public int ResearchImplementationDOW = 0;  //FID = 5957 (Used for Exposure)
        public bool HasTAAScore = false; //fid = 5967
        public bool TAAQuintileComputed = false;
        public string TAAQuintileComputedDate = ""; //10.18.21 - fid: 7688
        public string TAAMaxDate = ""; //2.28.22 - fid: 7984
        public bool HasSpokeClusterValues = false;  //7.16.23 9259

        public bool LatestIHeartMediaUploadCheck = false;
        public bool LatestIHeartMediaUploadCheckIgnore = false;

        public int IHeartProgrammingTypeID = 0;
        public int iHeartMediaStationID = 0; //3.26.22 - FID 8097

        //non-db
        public bool ValidRecord = true;
        public bool RecordProcessed = false;

        //these are used to decide if they access is decided because of their market, format, or station setttings
        public bool AccessByStation = false;
        public bool AccessByMarket = false;
        public bool AccessByFormat = false;

        //permissions
        public bool DontShowCustomConsolidatedCallout = false; //fid: 6446 - 12.11.19
        public bool DontShowCustomConsolidatedOMT = false; //fid: 6447 - 12/11/19


        //Custom Consolidasted
        public string CustomConsolidatedLastRunDate = "";
        public bool CustomConsolidatedRunNow = false;
        public int CustomConsolidatedStatus = 0;
        public string CustomConsolidatedReportDate = "";
        public string CustomConsolidatedOMTLastRunDate = "";
        public bool CustomConsolidatedOMTRunNow = false;
        public int CustomConsolidatedOMTStatus = 0;
        public string CustomConsoldiatedOMTReportDate = "";
        public bool ConsolidatedCalloutAllowProcessing = false;
        public bool ConsolidatedOMTAllowProcessing = false;


        public CMM.Project[] CustomConsolidatedProjectList = null;

        //
        public string IHeartMasterListNotes = ""; ///  6.4.23 - 9092



        //iheartMedia Custom
        public string IHeartMediaCustomDescription = ""; //fid 7843

        //genre analysis
        public bool AllowForGenreAnalysisFormatReport = false; //9.29.25 - 10212


        //used for other processing
        public CMM.Market MarketInformation = new Market();
        public CMM.Format FormatInformation = new Format();
        public CMM.Mediabase.MediabaseFormat MediabaseFormatInformation = new CMM.Mediabase.MediabaseFormat();
        public CMM.Owner OwnerInformation = new Owner();
        public CMM.NielsenMarket NielsenMarketInformation = new NielsenMarket();



        //Exposure Report Web (For Competitors)
        public NPG.Song[] SongList = null;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //****************************************************************************************************************

        //****************************************************************************************************************
        public Station()
        {

        }
        public Station(int stationID, bool showRemoved = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-information");
                data.AddParam("@StationID", stationID);
                data.AddParam("@ShowRemoved", Functions.CBoolToNumber(showRemoved));
                dt = data.GetData(true, "Station()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station()", Functions.WebsiteRootLocation());
                log.AddNote("StationID", stationID);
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

        public static Station DION_DELETE_GetFullStationInformation(int stationID)
        {
            CMM.Station cmmStation = new Station(stationID);
            cmmStation.MarketInformation = new Market(cmmStation.MarketID);
            cmmStation.OwnerInformation = new Owner(cmmStation.OwnerID);
            cmmStation.FormatInformation = new Format(cmmStation.FormatID);

            return cmmStation;
        }
        public static Station GetFullStationInformation(int stationID, CMM.Station[] cmmStationList, CMM.Owner[] ownerList, CMM.Format[] formatList, CMM.Market[] cmmMarketList)
        {
            CMM.Station cmmStation = new Station();

            cmmStation = CMM.Station.FindStation(cmmStationList, stationID);

            CMM.Owner cmmOwner = CMM.Owner.Find(ownerList, cmmStation.OwnerID);
            cmmStation.OwnerInformation = cmmOwner;

            CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);
            cmmStation.FormatInformation = cmmFormat;

            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, cmmStation.MarketID);
            cmmStation.MarketInformation = cmmMarket;


            return cmmStation;
        }
        public void LoadRecord(DataRow row, bool basicData = false, string additionalFields = "")
        {

            try
            {

                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                this.StationName = DatabaseConnect.DataRowField(row, "StationName");

                if (!basicData)
                {
                    this.OwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID"));
                    this.Frequency = DatabaseConnect.DataRowField(row, "Station_Frequency");
                    this.Station_Frequency = DatabaseConnect.DataRowField(row, "Station_Frequency");
                    this.Website = DatabaseConnect.DataRowField(row, "Station_Website");
                    this.Email = DatabaseConnect.DataRowField(row, "Station_Email");
                    this.Slogan = DatabaseConnect.DataRowField(row, "Station_Slogan");
                    this.Station_Slogan = DatabaseConnect.DataRowField(row, "Station_Slogan");
                    this.TimeZone = DatabaseConnect.DataRowField(row, "Station_Time_Zone");

                    this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                    this.Address = DatabaseConnect.DataRowField(row, "Station_Address");
                    this.City = DatabaseConnect.DataRowField(row, "Station_City");
                    this.State = DatabaseConnect.DataRowField(row, "Station_State");
                    this.Zip = DatabaseConnect.DataRowField(row, "Station_Zip");
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                    // this.Phone = DatabaseConnect.DataRowField(row, "StationPhone");
                    this.Keywords = DatabaseConnect.DataRowField(row, "Keywords");
                    this.FormerStationInfo = DatabaseConnect.DataRowField(row, "FormerStationInfo");
                    this.FormerFormat = DatabaseConnect.DataRowField(row, "FormerFormat");
                    this.StationBranding = DatabaseConnect.DataRowField(row, "StationBranding");
                    this.DontShowSongAveraging = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowSongAveraging"));
                    this.DontShowActionPlan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowActionPlan"));
                    this.DontShowCalloutCalendar = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowCalloutCalendar"));
                    this.DontShowLabelSongHistory = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowLabelSongHistory"));
                    this.DontShowConsolidatedReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowConsolidatedReport"));
                    this.DontShowConsolidatedPushReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowConsolidatedPushReport"));
                    this.DontShowSongHistoryReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowSongHistoryReport"));
                    this.DontShowGSelector = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowGSelector"));
                    this.DontShowSpinsScores = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowSpinsScores"));
                    this.DontShowSocialMediaHandle = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowSocialMediaHandle"));
                    this.DontShowExposureReportWeb = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowExposureReportWeb"));
                    this.TemplateWizardDontShow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TemplateWizardDontShow"));
                    this.TemplateWizardOptionValue = DatabaseConnect.DataRowField(row, "TemplateWizardOptionValue");
                    this.SpinsScoresimplementation = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinsScoresimplementation"));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                    this.ConsolidatedStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ConsolidatedStationID"));
                    this.LastExposureReportDate = DatabaseConnect.DataRowField(row, "LastExposureReportDate");
                    this.LastExposureReporTAADate = DatabaseConnect.DataRowField(row, "LastExposureReporTAADate");
                    this.ExposureReportJSON = DatabaseConnect.DataRowField(row, "ExposureReportJSON");
                    //dion_delete this.GSelectorSettingsLastUpdated = DatabaseConnect.DataRowField(row, "GSelectorSettingsLastUpdated");
                    this.GSelectorServerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseID"));
                    //dion_delete this.GSelectorScheduleLogDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorScheduleLogDatabaseID"));
                    //dion_delete this.GSelectorServerDatabaseLastChecked = DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseLastChecked");
                    this.XRayArchitectureAllowOverride = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "XRayArchitectureAllowOverride"));
                    this.HasAvailableTranscripts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasAvailableTranscripts"));
                    this.LastStationMonitorDate = DatabaseConnect.DataRowField(row, "LastStationMonitorDate");




                    this.HideOnActionPlan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideOnActionPlan"));
                    this.HasMontage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasMontage"));
                    this.MediabaseLastDaySpins = DatabaseConnect.DataRowField(row, "MediabaseLastDaySpins");
                    this.HideInWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkFlow"));

                    this.SimulcastPrimaryStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SimulcastPrimaryStationID"));

                    this.QuintileYearSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "QuintileYearSetupID"));
                    this.BINAffiliate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BINAffiliate"));
                    this.PullForTalentShowReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PullForTalentShowReport"));
                    this.FormatSummaryAligned = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FormatSummaryAligned"));
                    this.AllowForMixerPowerSheet = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForMixerPowerSheet"));
                    this.HideInTrendsReportAudit = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInTrendsReportAudit"));
                    this.LatestIHeartMediaUploadCheck = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LatestIHeartMediaUploadCheck"));
                    this.LatestIHeartMediaUploadCheckIgnore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "LatestIHeartMediaUploadCheckIgnore"));
                    this.HasSpokeClusterValues = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasSpokeClusterValues"));
                    this.HasTAAScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasTAAScore"));
                    this.TAAQuintileComputed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TAAQuintileComputed"));
                    this.TAAQuintileComputedDate = DatabaseConnect.DataRowField(row, "TAAQuintileComputedDate");
                    this.TAAMaxDate = DatabaseConnect.DataRowField(row, "TAAMaxDate");
                    this.StationNotes = DatabaseConnect.DataRowField(row, "StationNotes");

                    this.DontShowCustomConsolidatedCallout = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowCustomConsolidatedCallout"));
                    this.DontShowCustomConsolidatedOMT = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontShowCustomConsolidatedOMT"));

                    this.AnalysisFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AnalysisFormatID"));
                    this.TargetDemo = DatabaseConnect.DataRowField(row, "TargetDemo");
                    this.TargetRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TargetRank"));
                    this.P1834Rank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "P1834Rank"));
                    this.P2534Rank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "P2534Rank"));
                    this.AverageAge = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AverageAge"));
                    this.MarketBlackPercent = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketBlackPercent"));
                    this.MarketHispanicPercent = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketHispanicPercent"));
                    this.AverageEraYear = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AverageEraYear"));
                    this.AverageGoldYear = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "AverageGoldYear"));
                    this.MusicMonitorLastUpdated = DatabaseConnect.DataRowField(row, "MusicMonitorLastUpdated");
                    this.MusicMonitorFilename = DatabaseConnect.DataRowField(row, "MusicMonitorFilename");
                    this.MusicMonitorDateRange = DatabaseConnect.DataRowField(row, "MusicMonitorDateRange");
                    this.GRCAnalysisDateRange = DatabaseConnect.DataRowField(row, "GRCAnalysisDateRange");
                    this.GRCAnalysisFilename = DatabaseConnect.DataRowField(row, "GRCAnalysisFilename");
                    this.GRCAnalysisLastUpdated = DatabaseConnect.DataRowField(row, "GRCAnalysisLastUpdated");

                    //dave sheet
                    //  this.MarketBlackComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketBlackComp12Plus"));
                    //this.MarketHispanicComp12Plus = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "MarketHispanicComp12Plus"));
                    // this.StationBlackAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationBlackAQHPercent1849"));
                    //  this.StationHispanicAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationHispanicAQHPercent1849"));
                    //this.StationOtherAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationOtherAQHPercent1849"));

                    this.ResearchImplementationDOW = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchImplementationDOW"));
                    this.IHeartProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartProgrammingTypeID"));
                    this.iHeartMediaStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "iHeartMediaStationID"));


                    //custom consolidated
                    this.CustomConsolidatedLastRunDate = DatabaseConnect.DataRowField(row, "CustomConsolidatedLastRunDate");
                    this.CustomConsolidatedRunNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomConsolidatedRunNow"));
                    this.CustomConsolidatedStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedStatus"));
                    this.CustomConsolidatedReportDate = DatabaseConnect.DataRowField(row, "CustomConsolidatedReportDate");
                    this.CustomConsolidatedOMTLastRunDate = DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTLastRunDate");
                    this.CustomConsolidatedOMTRunNow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTRunNow"));
                    this.CustomConsolidatedOMTStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomConsolidatedOMTStatus"));
                    this.CustomConsoldiatedOMTReportDate = DatabaseConnect.DataRowField(row, "CustomConsoldiatedOMTReportDate");
                    this.ConsolidatedCalloutAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomConsolidatedRunNow"));
                    this.ConsolidatedOMTAllowProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ConsolidatedOMTAllowProcessing"));


                    this.MediaMonitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorStationID"));
                    //dion_delete this.MediaMonitorProcessedToday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorProcessedToday"));
                    //dion_delegt this.MediaMonitorTrackLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorTrackLogs"));
                    //dion_delete  this.MediaMonitorLastLogDate = DatabaseConnect.DataRowField(row, "MediaMonitorLastLogDate");
                    this.MediaMonitorLastRequested = DatabaseConnect.DataRowField(row, "MediaMonitorLastRequested");
                    this.MediaMonitorRequestedCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorRequestedCount"));
                    //dion_delete this.MediaMonitorProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorProcessing"));


                    this.IHeartMediaCustomDescription = DatabaseConnect.DataRowField(row, "IHeartMediaCustomDescription");
                    this.StationLogo = DatabaseConnect.DataRowField(row, "StationLogo");
                    this.IHeartMasterListNotes = DatabaseConnect.DataRowField(row, "IHeartMasterListNotes");


                    this.AllowForGenreAnalysisFormatReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForGenreAnalysisFormatReport"));

                    this.NewTallyStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewTallyStation"));

                    /* The Market/Format rollUp */
                    #region
                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID"));

                    //dion_delete      this.NielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationID"));

                    this.ActOneFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActOneFormatID"));
                    this.ActOneMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActOneMarketID"));

                    this.BIAFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BIAFormatID"));
                    this.BIAMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BIAMarketID"));

                    this.TapScanFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TapScanFormatID"));
                    this.TapScanMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TapScanMarketID"));

                    this.IHeartMediaFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaFormatID"));
                    this.IHeartMediaMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaMarketID"));

                    this.TritonMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TritonMarketID"));
                    this.TritonFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TritonFormatID"));

                    this.FormatCenterCurator = DatabaseConnect.DataRowField(row, "FormatCenterCurator");
                    this.ShowTalentTracker = DatabaseConnect.DataRowField(row, "ShowTalentTracker");

                    #endregion
                    //additional fileds
                    #region
                    if (!string.IsNullOrEmpty(additionalFields))
                    {
                        if (Functions.cmm_findValue(additionalFields, "MarketName"))
                        {
                            this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                        }

                        if (Functions.cmm_findValue(additionalFields, "Format"))
                        {
                            this.Format = DatabaseConnect.DataRowField(row, "Format");
                        }

                        if (Functions.cmm_findValue(additionalFields, "OwnerName"))
                        {
                            this.OwnerName = DatabaseConnect.DataRowField(row, "OwnerName");
                        }

                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public string GetFieldValue(string fieldName)
        {
            string fieldValue = "";


            FieldInfo field = typeof(Station).GetField(fieldName);
            fieldValue = Functions.cmm_cstr(field.GetValue(this));

            return Functions.cmm_cstr(fieldValue);


        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //get the previous value
            string previousValue = CMM.Data.GetData(Station.MasterTableID, fieldName, this.StationID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(Station.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(Station.MasterTableID, fieldName, this.StationID, fieldValue);

            if ((adminField.TrackChanges) && (trackChanges))
            {
                Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_STATION, Globals.ALERT_TYPE_FIELD_CHANGE, 0, this.StationID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }
        }
        public static string Update(int stationID, string fieldName, object fieldValue)
        {
            Station station = new Station(stationID);
            station.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add(bool sendEmail = true)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.GetCalls()))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter call letters");
            }

            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-add");
                data.AddParam("@StationName", this.StationName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.StationID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.StationID > 0)
            {

                this.Update("MarketID", this.MarketID, false);
                this.Update("Station_Frequency", this.Frequency, false);
                this.Update("OwnerID", this.OwnerID, false);
                this.Update("FormatID", this.FormatID, false);

                if (sendEmail)
                {
                    Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_STATION, Globals.ALERT_TYPE_CREATED, 0, this.StationID);
                }

                return CMM.JSON.jsonWrite(true, this.StationID.ToString());

            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Station");
            }

        }
        public static string Remove(int stationID)
        {
            CMM.Station station = new CMM.Station(stationID);
            return station.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this station");
            }

            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-remove");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_STATION, Globals.ALERT_TYPE_REMOVED, 0, this.StationID);

            return CMM.JSON.jsonWrite(true, this.MarketID.ToString());
        }

        public static string UpdateBulk(int adminFieldID, string fieldValue, string stationList)
        {
            if (adminFieldID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You didn't select a field");
            }
            AdminField adminField = new AdminField(adminFieldID);
            if (adminField.FieldID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You didn't select a field");

            }

            string[] stationArray = Functions.Split(stationList, "line");
            if (stationArray.Length == 0)
            {
                return CMM.JSON.jsonWrite(false, "You didn't enter any stations");

            }

            for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
            {
                string stationName = Functions.cmm_cstr(stationArray[stationCounter]);
                int stationID = Functions.cmm_cint(stationName);
                CMM.Station stationUpdate = new Station();

                if (stationID > 0)
                {
                    stationUpdate = new Station(stationID);
                }
                else
                {
                    stationUpdate = CMM.Station.FindStationExact_V2(stationName);
                }

                if (stationUpdate.StationID > 0)
                {
                    stationUpdate.Update(adminField.FieldName, fieldValue);
                }
            }

            return CMM.JSON.jsonWrite(true, "Finished");

        }
        //****************************************************************************************************************

        public void GetFormat()
        {
            CMM.Format format = new CMM.Format(this.FormatID);
            this.Format = format.FormatName;

        }
        public void GetOwner()
        {
            CMM.Owner owner = new CMM.Owner(this.OwnerID);
            this.OwnerName = owner.OwnerName;

        }
        public string LogoLink()
        {
            string logoName = Functions.LowerCase(this.GetCalls()) + ".png";
            string logoPath = Globals.StationLogos() + logoName;

            bool fileExist = Functions.FileExists(logoPath);

            if (string.IsNullOrEmpty(this.StationLogo))

            {
                return this.StationName;
            }
            else
            {
                return "<img height=\"100px\" src=\"" + this.StationLogo + "\">";
            }

        }
        public string GetCalls()
        {
            string[] stationNameArray = Functions.Split(this.StationName, "-");
            try
            {
                return stationNameArray[0];
            }
            catch
            {

            }
            return this.StationName;
        }


        public int GetImplementationDayOfWeek(CMM.Format format = null)
        {

            int implementationDayOfWeek = this.ResearchImplementationDOW;

            if (implementationDayOfWeek == 0)
            {
                if (format == null)
                {
                    format = new Format(this.FormatID);
                }
                switch (this.IHeartProgrammingTypeID)
                {
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_MUSIC:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_SPOKEN_WORD:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekLocal;
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER:
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekFormatCenter;
                        break;
                    case CMM.IHeartMediaProgrammingType.IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM:
                        implementationDayOfWeek = format.ExposureImplementationDayOfWeekIHeartCustom;
                        break;
                }
            }

            return implementationDayOfWeek;
        }

        public static string DION_DELETE_GetNextGSelectorPullDate(int stationID)
        {
            CMM.Station station = new CMM.Station(stationID);
            return station.DION_DELETE_GetNextGSelectorPullDate();

        }
        public string DION_DELETE_GetNextGSelectorPullDate()
        {
            //next pull date
            string nextPullDate = "";

            //get the last date
            string lastPullDate = ""; // this.GSelectorSettingsLastUpdated;
            string startDate = "";
            int implementationDayOfWeek = this.GetImplementationDayOfWeek();

            if (string.IsNullOrEmpty(lastPullDate))
            {
                startDate = Functions.Today();
            }
            else
            {
                //make the start date tomorrw
                startDate = Functions.DateAdd(lastPullDate, "d", 1);
            }

            for (int dayOfWeek = 1; dayOfWeek <= 7; dayOfWeek++)
            {
                int startDayOfWeek = Functions.GetDayOfWeekNumber(startDate);

                if (startDayOfWeek == implementationDayOfWeek)
                {
                    nextPullDate = startDate;

                    //it's always the day after implementation
                    nextPullDate = Functions.DateAdd(nextPullDate, "d", 1);
                    break;
                }
                startDate = Functions.DateAdd(startDate, "d", 1);
            }

            if (string.IsNullOrEmpty(nextPullDate))
            {
                return "N/A";
            }
            else
            {
                string fullWrite = Functions.GetDayOfWeekName(nextPullDate) + " " + nextPullDate;
                return fullWrite;
            }

        }
        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Station(this.StationID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.Station(this.StationID, this.StationName, true, newPage);
            }
        }

        public static Station[] RemoveNonMediabaseFormat(Station[] stationList, int mediabaseFormatID)
        {
            if (mediabaseFormatID > 0)
            {
                stationList = Array.FindAll(stationList, x => x.MediabaseFormatInformation.MediabaseFormatID == mediabaseFormatID);
            }


            return stationList;
        }
        public static Station[] RemoveConsolidatedMarketStations(Station[] stationList)
        {
            stationList = Array.FindAll(stationList, x => x.MarketID != Globals.CONSOLIDATED_MARKET);
            return stationList;
        }
        public static Station[] RemoveNationalStations(Station[] stationList)
        {
            stationList = Array.FindAll(stationList, x => x.MarketID != Globals.NATTIONAL_MARKET);
            return stationList;
        }
        public static Station[] RemoveStationsWithNoResearch(Station[] stationList)
        {
            CMM.Station[] researchStationList = ListWithResearch();

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station station = stationList[stationCounter];
                station.ValidRecord = false;

                for (int researchCounter = 0; researchCounter < researchStationList.Length; researchCounter++)
                {
                    CMM.Station researchStation = researchStationList[researchCounter];
                    if (station.StationID == researchStation.StationID)
                    {
                        station.ValidRecord = true;
                        break;
                    }

                }
            }

            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);
            return stationList;
        }


        /*******************************************************************************************/
        public static Station DION_DELETE_FindStationExact(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-search-exact");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Station.Search");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row, false, "MarketName, Format");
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


            if (stationList.Length >= 1)
            {
                return stationList[0];
            }
            else
            {
                CMM.Station noStation = new Station();
                return noStation;
            }

        }
        public static Station FindStationExact_V2(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-search-exact-v2");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Station.FindStationExact_V2");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row, false);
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


            if (stationList.Length >= 1)
            {
                return stationList[0];
            }
            else
            {
                CMM.Station noStation = new Station();
                return noStation;
            }

        }
        public static Station FindStation(Station[] stationList, int stationID)
        {
            CMM.Station findStation = new Station();

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];

                if (station.StationID == stationID)
                {
                    return station;
                }
            }

            return findStation;
        }
        public static Station FindStation(Station[] stationList, string stationName)
        {
            CMM.Station findStation = new Station();

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];

                if (station.StationName == stationName)
                {
                    return station;
                }               
            }
            findStation = CMM.Station.FindStationExact_V2(stationName);

            

            return findStation;
        }
        public static Station[] Search(string searchText, bool searchFormer = true)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", Functions.cmm_cint(searchText));
                data.AddParam("@SearchFormer", Functions.CBoolToNumber(searchFormer));
                dt = data.GetData(true, "Station.Search");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row, false, "MarketName, Format");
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

            return stationList;

        }
        public static Station[] DION_DELETE_Search(Station[] stationList, string stationSearch)
        {
            stationSearch = Functions.UpperCase(stationSearch);

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];
                station.ValidRecord = false;

                if (string.IsNullOrEmpty(stationSearch))
                {
                    station.ValidRecord = true;
                }
                else
                {
                    station.ValidRecord = Functions.cmm_stringExists(station.StationName, stationSearch);
                }
            }

            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);
            return stationList;
        }
        public static int FindStation(string searchText, bool searchFormer = true)
        {
            int stationID = 0;

            if (searchText.Length >= 5)
            {
                if (Functions.cmm_left(searchText, 5) == "Other")
                {
                    stationID = 20137;
                    return stationID;
                }
            }
            string findString = searchText;

            Station[] stationList = Search(findString, searchFormer);
            for (int counter = 0; counter < stationList.Length; counter++)
            {
                //Station
                Station station = stationList[counter];
                if (Functions.LowerCase(station.StationName) == Functions.LowerCase(findString))
                {
                    stationID = stationList[counter].StationID;
                }

                if (stationID > 0)
                {
                    return stationID;
                }

                //less try to find exact
                //CMM.Station station = CMM.Station.FindStationExact_V2()
            }





            return stationID;
        }
        /*******************************************************************************************/




        public static DropDownData[] SearchDropDown(string searchText)
        {
            Station[] stationList = Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[stationList.Length];

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = stationList[counter].StationID.ToString();
                dropDownList[counter].DropDownDescription = stationList[counter].StationName;

            }

            return dropDownList;

        }

        public static Station[] DuplicateStationList()
        {
            //DJR 9.16.18
            //this will get a list of all the duplicate stations in the intranet

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "Station.DuplicateStationList";
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-duplicate-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }
        public static Station[] GetUniqueList(Station[] stationList)
        {
            Station[] newStationList = new Station[stationList.Length];

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                stationList[counter].ValidRecord = true;
            }

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.Station station = stationList[counter];

                if (station.ValidRecord)
                {
                    for (int counter2 = (counter + 1); counter2 < stationList.Length; counter2++)
                    {
                        CMM.Station station2 = stationList[counter2];
                        if (station2.StationID == station.StationID)
                        {
                            station2.ValidRecord = false;
                        }
                    }
                }
            }

            stationList = Array.FindAll(stationList, x => x.ValidRecord);


            return stationList;
        }

        public static Station[] ConsolidatedSimilarStations(int stationID)
        {

            //this will get a list of all the stations that are marked
            //similar to the staitonID (which should be a consolidated station)

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-consolidated-similar-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "Station.ConsolidatedSimilarStations");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }

        public static Station[] ConsolidatedList()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-consolidated-list");
                dt = data.GetData(true, "Station.ConsolidatedList");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;


        }

        public static Station[] CompleteList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-list-all");
                dt = data.GetData(true, "Station.CompleteList");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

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
                fieldID = AdminField.GetFieldID(CMM.Station.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.StationID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static Station[] ListWithProjects()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-list-with-projects");
                dt = data.GetData(true, "Station.ListWithProjects");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }


        public static CMM.Station[] ListAMFMOnly(CMM.Station[] stationList = null)
        {
            if (stationList == null)
            {
                stationList = CMM.Station.CompleteList();
            }

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.Station station = stationList[counter];
                station.ValidRecord = false;

                string rightThree = Functions.cmm_right(station.StationName, 3);

                switch (rightThree)
                {
                    case "-AM":
                    case "-FM":
                        station.ValidRecord = true;
                        break;
                }
            }

            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            return stationList;
        }
        public static Station[] ListByProgrammingType(int iHeartProgrammingTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-list-by-iheart-programming-type");
                data.AddParam("@IHeartProgrammingTypeID", iHeartProgrammingTypeID);
                dt = data.GetData(true, "Station.ListWithProjects");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }
        public static Station[] ListWithResearch()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-with-research-list");
                dt = data.GetData(true, "Station.ListWithProjects");
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }

        public static Station[] MediabaseStationlist()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "Station.MediabaseStationlist";
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-list-mediabase");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }
        public static Station[] PPM_IHeartMedia_list()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "Station.MediabaseStationlist";
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-ppm-iheart-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }
        public static Station[] NonPPM_IHeartMedia_list()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "Station.NonPPM_IHeartMedia_list";
            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-non-ppm-iheart-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }


        public static Station[] IHeartMediaCustomList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stationList = new Station[0];
            int counter = 0;
            string localFunction = "Station.IHeartMediaCustomList";
            try
            {

                data.StoredProcedure = "IHeartMediaCustom_Process";
                data.AddParam("@Type", "iheartmedia-custom-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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

            return stationList;

        }

        public static DropDownData[] DropDownListSearch(string searchText, string headerText = "", int findStationID = 0)
        {
            Station[] stationList = Station.Search(searchText, false);
            DropDownData[] dropDownlist = DropDownList(stationList, headerText);

            if (findStationID == 0)
            {
                return dropDownlist;
            }

            bool foundStationID = false;
            for (int counter = 0; counter < dropDownlist.Length; counter++)
            {
                DropDownData option = dropDownlist[counter];
                if (option.DropDownValue == findStationID.ToString())
                {
                    foundStationID = true;
                    break;
                }
            }

            //if the option is in the list return the list
            if (foundStationID)
            {
                return dropDownlist;
            }

            int listCounter = 0;

            DropDownData[] dropDownlistNew = new DropDownData[dropDownlist.Length + 1];
            Station station = new Station(findStationID);

            dropDownlistNew[listCounter] = new DropDownData();
            dropDownlistNew[listCounter].DropDownValue = station.StationID.ToString();
            dropDownlistNew[listCounter].DropDownDescription = station.StationName;
            listCounter++;

            for (int counter = 0; counter < dropDownlist.Length; counter++)
            {
                DropDownData dropDownData = dropDownlist[counter];

                dropDownlistNew[listCounter] = new DropDownData();
                dropDownlistNew[listCounter].DropDownValue = dropDownData.DropDownValue;
                dropDownlistNew[listCounter].DropDownDescription = dropDownData.DropDownDescription;
                listCounter++;
            }

            return dropDownlistNew;

        }
        public static DropDownData[] DropDownList(Station[] stationList, string headerText = "", string optionID = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[stationList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;

                if (!string.IsNullOrEmpty(optionID))
                {
                    dropDownList[recordCounter].DropDownIDName = "StationOption0_" + optionID;
                }
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[stationList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = stationList[counter].StationID.ToString();
                dropDownList[recordCounter].DropDownDescription = stationList[counter].StationName;
                if (!string.IsNullOrEmpty(optionID))
                {
                    dropDownList[recordCounter].DropDownIDName = "StationOption" + stationList[counter].StationID + "_" + optionID;
                }
                recordCounter++;
            }

            return dropDownList;

        }
        public static Station[] FilterIHeartMediaOnly(Station[] stationList)
        {
            stationList = Array.FindAll(stationList, x => x.OwnerID == CMM.Globals.OWNER_IHEARTMEDIA);
            return stationList;
        }
        public static Station[] FilterNonNational(Station[] stationList)
        {
            stationList = Array.FindAll(stationList, x => x.MarketID != CMM.Globals.NATTIONAL_MARKET);
            return stationList;
        }
        public static Station[] FilterByFormat(Station[] stationList, int formatID)
        {
            if (formatID != 0) //0 == ALL
            {
                stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            }
            return stationList;
        }
        public static StationProjectList[] ProjectList(int stationID, bool includeStealth = true)
        {
            StationProjectList[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Station_Process";
                if (includeStealth)
                {
                    data.AddParam("@Type", "station-project-list");
                }
                else
                {
                    data.AddParam("@Type", "station-project-list-no-stealth");
                }
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "Station.ProjectList");
                theList = new StationProjectList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new StationProjectList();
                    theList[counter].LoadChildRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station.ProjectList", Functions.WebsiteRootLocation());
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

        public static bool IsConsolidatedStation(int stationID)
        {
            Station station = new CMM.Station(stationID);
            return station.IsConsoldiated();

        }
        public bool IsConsoldiated()
        {
            if (this.MarketID == Globals.MARKET_CONSOLIDATED)
            {
                return true;
            }

            return false;
        }
        public Station[] SisterList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Station_Process";
                data.AddParam("@Type", "station-sister-station-list");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@OwnerID", this.OwnerID);
                dt = data.GetData(true, "Station.SisterList");
                theList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row, false, "Format");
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
        public class StationProjectList : SalesOrder
        {
            public StationProjectList() { }

            public void LoadChildRecord(DataRow row)
            {
                try
                {
                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                    this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName");
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName");
                    this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderYear"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("StationProjectList.LoadChildRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }



        public class StationAlternateName
        {

            #region
            /*************************************************************************/
            public const int MasterTableID = 518;
            /*************************************************************************/

            public int StationAlternateNameID = 0;
            public int StationID = 0;
            public string AlternateName = "";
            public string DateAdded = "";
            public string AddedBy = "";

            /*************************************************************************/
            public bool ValidRecord = false;

            #endregion

            #region
            public StationAlternateName(int stationAlternateNameID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "StationAlternateName(int)";

                try
                {
                    data.StoredProcedure = "StationAlternateName_Process";
                    data.AddParam("@Type", "station-alternate-name-information");
                    data.AddParam("@StationAlternateNameID", stationAlternateNameID);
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
                    log.AddNote("stationAlternateNameID", stationAlternateNameID);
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
            public StationAlternateName()
            {

            }
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "StationAlternateName.LoadRecord(" + function + ")";

                try
                {
                    this.StationAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationAlternateNameID", localFunction));
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                    this.AlternateName = DatabaseConnect.DataRowField(row, "AlternateName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(StationAlternateName.MasterTableID, fieldName, this.StationAlternateNameID, fieldValue, trackChanges);
            }
            public static string Update(int stationAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                StationAlternateName record = new StationAlternateName(stationAlternateNameID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static void Remove(int stationAlternateNameID)
            {
                StationAlternateName record = new StationAlternateName(stationAlternateNameID);
                record.Remove();
            }
            public void Remove()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "StationAlternateName.Remove()";

                try
                {
                    data.StoredProcedure = "StationAlternateName_Process";
                    data.AddParam("@Type", "Station-alternate-name-remove");
                    data.AddParam("@StationAlternateNameID", this.StationAlternateNameID);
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
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public string Add()
            {
                string localFunction = "StationCompetitor.Add()";

                if (this.StationID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a station");
                }

                if (String.IsNullOrEmpty(this.AlternateName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter an altername name");
                }

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "StationAlternateName_Process";
                    data.AddParam("@Type", "station-alternate-name-add");
                    data.AddParam("@StationID", this.StationID);
                    data.AddParam("@AlternateName", this.AlternateName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.StationAlternateNameID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.StationAlternateNameID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.StationAlternateNameID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There is already another station with that Alternate Name");
                }


            }

            #endregion

            #region
            public static StationAlternateName[] List(int stationID)
            {
                string localFunction = "StationAlternateName.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                StationAlternateName[] list = null;

                try
                {

                    data.StoredProcedure = "StationAlternateName_Process";
                    data.AddParam("@Type", "station-alternate-name-list");
                    data.AddParam("@StationID", stationID);
                    dt = data.GetData(true, localFunction);
                    list = new StationAlternateName[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new StationAlternateName();
                        list[rowCounter].LoadRecord(row, localFunction);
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

                return list;
            }
            public static StationAlternateName[] List()
            {
                string localFunction = "StationAlternateName.List(all)";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                StationAlternateName[] list = null;

                try
                {

                    data.StoredProcedure = "StationAlternateName_Process";
                    data.AddParam("@Type", "station-alternate-name-list");
                    dt = data.GetData(true, localFunction);
                    list = new StationAlternateName[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new StationAlternateName();
                        list[rowCounter].LoadRecord(row, localFunction);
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

                return list;
            }

            public static string WriteAlternateNameList(StationAlternateName[] stationList, int stationID)
            {
                string writeAlternateList = "N/A";

                StationAlternateName[] filteredList = Array.FindAll(stationList, x => x.StationID == stationID);

                if (filteredList.Length > 0)
                {
                    writeAlternateList = "";

                    for (int stationCounter = 0; stationCounter < filteredList.Length; stationCounter++)
                    {
                        StationAlternateName stationAlternateName = filteredList[stationCounter];

                        if (!string.IsNullOrEmpty(writeAlternateList))
                        {
                            writeAlternateList += " | ";

                        }
                        writeAlternateList += stationAlternateName.AlternateName;
                    }
                }

                return writeAlternateList;
            }
            #endregion
        }


    }//Station


}
