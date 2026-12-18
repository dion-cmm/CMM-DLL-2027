using Amazon.S3.Util;
using CMM.TallyService;
using GrapeCity.Documents.Excel;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.IO.Packaging;
using System.Linq;
namespace CMM
{
    public class IACReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 12;
        public const int MasterTableID = 109;
        /*************************************************************************/

        /*************************************************************************/
        /* GLOBAL CONST */
        /*************************************************************************/
        #region
        public const int IAC_REPORT_TYPE_STANDARD = 1;
        public const int IAC_REPORT_TYPE_MASHUP = 2;

        public const int IAC_BOOK_OPTION_TYPE_MOST_RECENT = 1;
        public const int IAC_BOOK_OPTION_TYPE_SPECIFIC = 2;

        public const int IAC_STATION_OPTION_ALL = 1;
        public const int IAC_STATION_OPTION_SPECIFIC_STATIONS = 2;
        public const int IAC_STATION_OPTION_BY_BAND = 3;
        public const int IAC_STATION_OPTION_BY_FORMAT = 4;
        public const int IAC_STATION_OPTION_BY_OWNER = 5;
        public const int IAC_STATION_OPTION_IHM_AND_COMPETITORS = 5;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* VARIABLES */
        /*************************************************************************/
        #region

        public int IACReportID = 0;
        public string IACReportName = "IAC Report 6A-12A AQH Persons";   //New Default - 10.6.25
        public int IACReportType = 1; //1 - Standard, 2-Flat File, 3-Mashup
        public int ReportVersion = 2; //2 - 11.24.25
        public int PersonnelID = 0;
        public int NielsenMarketID = 0; //10.6.25
        public int TallyDayPartStandardID = 56; //10.6.25 - MS 6a-Mid
        public int TallyEstimateDefinitionID = 2; //AQH Persons
        public bool EthnicAll = true; //10.8.25
        public bool EthnicBlack = true; //10.8.25
        public bool EthnicHispanic = true; //10.8.25
        public bool EthnicOther = true; //10.8.25
        public int GenderOptionType = 2; //default to female 10.13.25
        public bool ShowFemale = true; //10.8.25
        public bool ShowMale = true; //10.8.25

        //Book Options - Like # Weeks, Weeklyies,
        public int BookOptionType = 1;
        public int BookOptionNumMonths = 4;
        public bool BookOptionIncludeWeekly = true;

        //station options
        public int StationOptionType = 0;

        //Other Options
        public int ThresholdValue = 66;  //9.18.25
        public int LowAge = 12;  //10.6.25
        public int HighAge = 64;  //10.6.25

        //display options
        public bool FreezeHeaderRow = false;
        public bool FreezeStationColumn = false;
        public bool MakeFilterable = false;
        public bool ShowChangeLog = false;
        public bool ColorIHeartStations = true;

        //suymmary options
        public bool IncludeAgeRangeSummary = false; //10.13.25
        public bool IncludePercentOfP6Summary = false; //10.13.25
        public bool IncludeOverallSummary = false; //10.13.25
        public bool IncludeMaleFemaleSplitSummary = false; //10.13.25
        public bool IncludeCoreAgeRangeSummary = false; //10.13.25
        public bool Color5yrRange = true;
        public bool Color10yrRange = true;
        public bool ShowAgeBreakouts = true;



        //delivery options
        public int DeliveryOptionTypeID = 0;
        public string ProcessingMessage = "";
        public bool ProcessReport = false;
        public bool Priority = false;
        public string ReportProcessedDate = "";
        public string ReleaseTime = "";

        //control/monitor download usage
        public int PersonnelFileDownloadID = 0;
        public string LastDownloaded = "";
        public int TimesDownloaded = 0;

        public string ReportProcessingStarted = "";
        public string LastUpdatedDate = "";
        public string LastActivityDate = "";

        public int ProcessingTime = 0;
        public int CurrentProcessingTime = 0;

        //new fields - 9.18.25
        public bool ReportValidated = false; //10.10.25
        public bool ReportConverted = false;
        public bool IHeartTrendTemplateReport = false;

        //date added
        public string DateAdded = "";



        // for processing` - dionx
        //dion_delete public PPM.Book[] Books = null;
        //dion_delete public PPM.Station[] PPMStations = null;
        //dion_delete public PPM.Demo[] Demo = null;
        public bool ProcessSuccessful = false;


        //for processing of NEW VERSION 2
        public CMM.TallyDayPartStandard TallyDayPartStandard = null;
        public CMM.NielsenMarket NielsenMarket = null;
        public CMM.TallyEstimateDefinition[] TallyEstimateDefintionList = null;
        public CMM.NielsenCalendar[] NielsenCalenderList = null;
        public CMM.NielsenStation[] NielsenStationList = null;
        public CMM.Station[] CMMStationList = null;
        public CMM.IACData[] IACFileDataList = null;
        public CMM.IACData.Ethnic[] EthnicList = null;
        public CMM.IACData.Gender[] GenderList = null;
        public CMM.TallyDemoStandard[] TallyDemoList = null;
        public CMM.Format[] CMMFormatList = null;
        public CMM.Owner[] CMMOwnerList = null;






        /////??
        ///        public string LastReportName = ""; //djr 11.22.18

        public bool NielsenMarketReport = false;
        public int MashupNielsenCalendarID = 0;


        /// OLD VESION
        ///        
        /// 
        //dion_delete public bool EmailSent = false;
        //dion_delete public int PPMMarketID = 0;
        //dion_delete public int SexShowFirst = 1;
        //dion_delete public int EstimateTypeID = 1; //10.6.25 - AQH Persons
        //dion_delete public bool ShowXValue = false;
        //dion_delete public bool ShowZeroValue = false;
        //dion_delete public bool ShowStationOwner = false;
        //dion_delete public bool ShowStationFormat = false;
        //dion_delete public int ColorCodingID = 0;
        //public int SexShowFirst = 2;
        //dion_delete  public string StationOptionValues = "";
        //possibly for mashup
        //dion_delete public int DemoOptionType = 0;
        //dion_delete public int DemoLowAge = 0;
        //dion_delete public int DemoHighAge = 0;
        //dion_delete  public string DemoSex = "";
        //dion_delete public string ReportProcessingError = ""; ///check for all references
        //dion_delete  public int BookProcessTypeID = 2;
        //dion_delet 2.22.25 public int GlobalIACReportID = 0;
        //dion_delete  public int DaySpanID = 1;
        //dion_delete  public int DayPartID = 1;
        //dion_delete public string PPMBookIDs = "";
        //dion_delete   public string PPMEstimates = "1";
        //dion_delete   public int MarketID = 0;
        //dion_delete   public string PPMRaceIDs = "All,Black,Hispanic,Other";
        //dion_delete   public bool IncludeHolidayBooks = true;


        public IACReport() { }
        public IACReport(int iacReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-information");
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, "PPM.IACReport()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "IACReport()");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("PPM.IACReport", Functions.WebsiteRootLocation());
                log.AddNote("IACReportID", iacReportID);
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
        public IACReport(int iacReportID, int personnelID, string reportName)
        {

            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;

            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-information-by-name");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@ReportName", reportName);
                data.AddParam("@IACReportID", iacReportID);
                dt = data.GetData(true, "PPM.IACReport()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, "IACReport()");
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("PPM.IACReport", Functions.WebsiteRootLocation());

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
                this.IACReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACReportID"));
                this.IACReportName = DatabaseConnect.DataRowField(row, "IACReportName");
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.BookOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookOptionType"));
                this.BookOptionNumMonths = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookOptionNumMonths"));
                this.BookOptionIncludeWeekly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BookOptionIncludeWeekly"));
                this.StationOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationOptionType"));
                this.Priority = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Priority"));  //djr - 4.19.18
                this.ReportProcessedDate = DatabaseConnect.DataRowField(row, "ReportProcessedDate");
                this.ProcessingMessage = DatabaseConnect.DataRowField(row, "ProcessingMessage");
                
                this.ProcessReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessReport"));
                this.ReportProcessingStarted = DatabaseConnect.DataRowField(row, "ReportProcessingStarted");

                this.LastUpdatedDate = DatabaseConnect.DataRowField(row, "LastUpdatedDate");
                this.LastActivityDate = DatabaseConnect.DataRowField(row, "LastActivityDate");
                this.ProcessingTime = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProcessingTime"));
                this.CurrentProcessingTime = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CurrentProcessingTime"));


                this.NielsenMarketReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenMarketReport"));

                //new
                this.ThresholdValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ThresholdValue"));
                this.HighAge = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HighAge"));
                this.LowAge = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "LowAge"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID"));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID"));
                this.MashupNielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MashupNielsenCalendarID"));
                this.EthnicAll = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EthnicAll"));
                this.EthnicBlack = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EthnicBlack"));
                this.EthnicHispanic = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EthnicHispanic"));
                this.EthnicOther = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EthnicOther"));
                this.ReportValidated = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReportValidated"));
                this.ReportVersion = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportVersion"));
                this.GenderOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenderOptionType"));
                this.IncludeAgeRangeSummary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeAgeRangeSummary"));
                this.IncludePercentOfP6Summary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludePercentOfP6Summary"));
                this.IncludeOverallSummary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeOverallSummary"));
                this.IncludeMaleFemaleSplitSummary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeMaleFemaleSplitSummary"));
                this.IncludeCoreAgeRangeSummary = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeCoreAgeRangeSummary"));
                this.IACReportType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACReportType"));
                this.ShowMale = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMale"));
                this.ShowFemale = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFemale"));
                this.FreezeHeaderRow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FreezeHeaderRow"));
                this.FreezeStationColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FreezeStationColumn"));
                this.MakeFilterable = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MakeFilterable"));
                this.ShowChangeLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowChangeLog"));
                this.ColorIHeartStations = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorIHeartStations"));
                this.Color10yrRange = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Color10yrRange"));
                this.Color5yrRange = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Color5yrRange"));
                this.ShowAgeBreakouts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowAgeBreakouts"));
                this.ReportConverted = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReportConverted"));
                this.IHeartTrendTemplateReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IHeartTrendTemplateReport"));
                this.DeliveryOptionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DeliveryOptionTypeID"));




                this.LastDownloaded = DatabaseConnect.DataRowField(row, "LastDownloaded");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded"));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.ReleaseTime = DatabaseConnect.DataRowField(row, "ReleaseTime");
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReport.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* ADDS */
        /*************************************************************************/
        #region       

        public static string Add(int personnelID = 0, string reportName = "")
        {
            if (personnelID == 0)
            {
                personnelID = CMM.Functions.ConnectUserID();
            }

            CMM.IACReport iacReportAdd = new IACReport();
            iacReportAdd.PersonnelID = personnelID;

            if (!string.IsNullOrEmpty(reportName))
            {
                iacReportAdd.IACReportName = reportName;
            }

            iacReportAdd.Add();

            return JSON.jsonWrite(true, iacReportAdd.IACReportID.ToString());

        }
        public void Add()
        {

            try
            {
                DatabaseConnect data = new DatabaseConnect();
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@ReportName", this.IACReportName);
                this.IACReportID = Functions.cmm_cint(data.NewID(true));
                this.Update("ReportVersion", 2);
                this.Update("NielsenMarketID", 9);
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReport.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
            }
        }
        #endregion

        /*************************************************************************/
        /* UPDATE/REMOVE */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACReport.MasterTableID, fieldName, this.IACReportID, fieldValue, trackChanges);
        }
        public static string RemoveReport(int personnelID, int iacReportID)
        {
            IACReport report = new IACReport(iacReportID);
            Personnel personnel = new Personnel(personnelID);

            if (personnel.PersonnelID == 0)
            {
                return JSON.jsonWrite(false, "Sorry can't find the user");
            }

            if (report.IACReportID == 0)
            {
                return JSON.jsonWrite(false, "This report is no longer available");
            }

            if (report.PersonnelID != personnelID)
            {
                return JSON.jsonWrite(false, "You don't have permission to remove this report");
            }

            report.Update("DateRemoved", "getdate()");
            report.Update("RemovedBy", personnel.Name);



            return JSON.jsonWrite(true, "success");
        }
        #endregion

        /*************************************************************************/
        /* UPDATE FORM SETTINGS */
        /*************************************************************************/
        #region
        public static string UpdateSettings()
        {
            //get the app information
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(IACReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int personnelID = CMM.Functions.ConnectUserID(true); //get user id
            CMM.Personnel personnel = new Personnel(personnelID);

            bool dataChanges = false; ///this will track if there were changes for validation purposes
            /***********************************************/
            /* Get Report Settings */
            /***********************************************/
            #region
            int iacReportID = CMM.Functions.FormDataNumber("IACReportID"); //if we havae one
            CMM.IACReport iacReport = new IACReport();
            #endregion


            /***********************************************/
            /* Load the Report and validate that it's valid*/
            /***********************************************/
            #region
            iacReport = new IACReport(iacReportID);

            if (iacReport.IACReportID == 0)
            {
                string returnMessage = cmmApp.GetHelpText(3767);
                return JSON.jsonWrite(false, returnMessage);
            }
            #endregion

            /***********************************************/
            /* Update Data */
            /***********************************************/
            #region
            

            int tallyDayPartStandardID = CMM.Functions.FormDataNumber("TallyDayPartStandardID");
            if (tallyDayPartStandardID != iacReport.TallyDayPartStandardID)
            {
                iacReport.Update("TallyDayPartStandardID", tallyDayPartStandardID);
                dataChanges = true;
            }

            int tallyEstimateDefinitionID = CMM.Functions.FormDataNumber("TallyEstimateDefinitionID");
            if (tallyEstimateDefinitionID != iacReport.TallyEstimateDefinitionID)
            {
                iacReport.Update("TallyEstimateDefinitionID", tallyEstimateDefinitionID);
                dataChanges = true;
            }

            bool ethnicAll = CMM.Functions.FormDataBool("EthnicAll");
            if (ethnicAll != iacReport.EthnicAll)
            {
                iacReport.Update("EthnicAll", ethnicAll);
                dataChanges = true;
            }

            bool ethnicBlack = CMM.Functions.FormDataBool("EthnicBlack");
            if (ethnicBlack != iacReport.EthnicBlack)
            {
                iacReport.Update("EthnicBlack", ethnicBlack);
                dataChanges = true;
            }

            bool ethnicOther = CMM.Functions.FormDataBool("EthnicOther");
            if (ethnicOther != iacReport.EthnicOther)
            {
                iacReport.Update("EthnicOther", ethnicOther);
                dataChanges = true;
            }

            bool ethnicHispanice = CMM.Functions.FormDataBool("EthnicHispanic");
            if (ethnicHispanice != iacReport.EthnicHispanic)
            {
                iacReport.Update("EthnicHispanic", ethnicHispanice);
                dataChanges = true;
            }

            int genderOptionType = Functions.FormDataNumber("GenderOptionType");
            if (genderOptionType != iacReport.GenderOptionType)
            {
                iacReport.Update("GenderOptionType", genderOptionType);
                dataChanges = true;
            }

            bool showMale = Functions.FormDataBool("ShowMale");
            if (showMale != iacReport.ShowMale)
            {
                iacReport.Update("ShowMale", showMale);
                dataChanges = true;
            }

            bool showChangeLog = Functions.FormDataBool("ShowChangeLog");
            if (showChangeLog != iacReport.ShowChangeLog)
            {
                iacReport.Update("ShowChangeLog", showChangeLog);
                dataChanges = true;
            }

            bool showFemale = Functions.FormDataBool("ShowFemale");
            if (showFemale != iacReport.ShowFemale)
            {
                iacReport.Update("ShowFemale", showFemale);
                dataChanges = true;
            }

            

            bool makeFilterable = Functions.FormDataBool("MakeFilterable");
            if (makeFilterable != iacReport.MakeFilterable)
            {
                iacReport.Update("MakeFilterable", makeFilterable);
                dataChanges = true;
            }


            bool freezeHeaderRow = Functions.FormDataBool("FreezeHeaderRow");
            if (freezeHeaderRow != iacReport.FreezeHeaderRow)
            {
                iacReport.Update("FreezeHeaderRow", freezeHeaderRow);
                dataChanges = true;
            }

            bool freezeStationColumn = Functions.FormDataBool("FreezeStationColumn");
            if (freezeStationColumn != iacReport.FreezeStationColumn)
            {
                iacReport.Update("FreezeStationColumn", freezeStationColumn);
                dataChanges = true;
            }

            bool colorIHeartStations = Functions.FormDataBool("ColorIHeartStations");
            if (colorIHeartStations != iacReport.ColorIHeartStations)
            {
                iacReport.Update("ColorIHeartStations", colorIHeartStations);
                dataChanges = true;
            }

            bool color5yrRange = Functions.FormDataBool("Color5yrRange");
            if (color5yrRange != iacReport.Color5yrRange)
            {
                iacReport.Update("Color5yrRange", color5yrRange);
                dataChanges = true;
            }

            bool color10yrRange = Functions.FormDataBool("Color10yrRange");
            if (color10yrRange != iacReport.Color10yrRange)
            {
                iacReport.Update("Color10yrRange", color10yrRange);
                dataChanges = true;
            }

            bool showAgeBreakouts = Functions.FormDataBool("ShowAgeBreakouts");
            if (showAgeBreakouts != iacReport.ShowAgeBreakouts)
            {
                iacReport.Update("ShowAgeBreakouts", showAgeBreakouts);
                dataChanges = true;
            }

            bool iHeartTrendTemplateReport = Functions.FormDataBool("IHeartTrendTemplateReport");
            if (iHeartTrendTemplateReport != iacReport.IHeartTrendTemplateReport)
            {
                iacReport.Update("IHeartTrendTemplateReport", iHeartTrendTemplateReport);
                dataChanges = true;
            }

            int reportType = Functions.FormDataNumber("IACReportType");
            if (reportType != iacReport.IACReportType)
            {
                iacReport.Update("IACReportType", reportType);
                dataChanges = true;
            }

            bool includeAgeRangeSummary = Functions.FormDataBool("IncludeAgeRangeSummary");
            if (includeAgeRangeSummary != iacReport.IncludeAgeRangeSummary)
            {
                iacReport.Update("IncludeAgeRangeSummary", includeAgeRangeSummary);
                dataChanges = true;
            }

            bool includePercentOfP6Summary = Functions.FormDataBool("IncludePercentOfP6Summary");
            if (includePercentOfP6Summary != iacReport.IncludePercentOfP6Summary)
            {
                iacReport.Update("IncludePercentOfP6Summary", includePercentOfP6Summary);
                dataChanges = true;
            }

            bool includeOverallSummary = Functions.FormDataBool("IncludeOverallSummary");
            if (includeOverallSummary != iacReport.IncludeOverallSummary)
            {
                iacReport.Update("IncludeOverallSummary", includeOverallSummary);
                dataChanges = true;
            }

            bool includeMaleFemaleSplitSummary = Functions.FormDataBool("IncludeMaleFemaleSplitSummary");
            if (includeMaleFemaleSplitSummary != iacReport.IncludeMaleFemaleSplitSummary)
            {
                iacReport.Update("IncludeMaleFemaleSplitSummary", includeMaleFemaleSplitSummary);
                dataChanges = true;
            }

            bool includeCoreAgeRangeSummary = Functions.FormDataBool("IncludeCoreAgeRangeSummary");
            if (includeCoreAgeRangeSummary != iacReport.IncludeCoreAgeRangeSummary)
            {
                iacReport.Update("IncludeCoreAgeRangeSummary", includeCoreAgeRangeSummary);
                dataChanges = true;
            }

            int deliveryOptionTypeID = CMM.Functions.FormDataNumber("DeliveryOptionTypeID");
            if (deliveryOptionTypeID != iacReport.DeliveryOptionTypeID)
            {
                iacReport.Update("DeliveryOptionTypeID", deliveryOptionTypeID);
                dataChanges = true;
            }

            int lowAge = Functions.FormDataNumber("LowAge");
            if (lowAge != iacReport.LowAge)
            {
                iacReport.Update("LowAge", lowAge);
                dataChanges = true;
            }

            int highAge = Functions.FormDataNumber("HighAge");
            if (highAge != iacReport.HighAge)
            {
                iacReport.Update("HighAge", highAge);
                dataChanges = true;
            }

            int thresholdValue = Functions.FormDataNumber("ThresholdValue");
            if (thresholdValue != iacReport.ThresholdValue)
            {
                iacReport.Update("ThresholdValue", thresholdValue);
                dataChanges = true;
            }

            int nielsenMarketID = iacReport.NielsenMarketID;
            if (nielsenMarketID > 0)
            {
                int bookOptionType = CMM.Functions.FormDataNumber("BookOptionType");
                if (bookOptionType != iacReport.BookOptionType)
                {
                    iacReport.Update("BookOptionType", bookOptionType);
                    dataChanges = true;
                }

                switch (bookOptionType)
                {
                    case 1:
                        #region
                        int bookOptionNumMonths = CMM.Functions.FormDataNumber("BookOptionNumMonths");
                        if (bookOptionNumMonths != iacReport.BookOptionNumMonths)
                        {
                            iacReport.Update("BookOptionNumMonths", bookOptionNumMonths);
                            dataChanges = true;
                        }

                        bool bookOptionIncludeWeekly = CMM.Functions.FormDataBool("BookOptionIncludeWeekly");
                        if (bookOptionIncludeWeekly != iacReport.BookOptionIncludeWeekly)
                        {
                            iacReport.Update("BookOptionIncludeWeekly", bookOptionIncludeWeekly);
                            dataChanges = true;
                        }

                        #endregion
                        break;
                    case 2:
                        #region                        
                        string nielsenCalendarList = Functions.FormData("NielsenCalendarID");
                        CMM.IACReportOption.UpdateCalendarList(iacReport.IACReportID, nielsenCalendarList);
                        #endregion
                        break;
                }

            }

            int stationOptionType = CMM.Functions.FormDataNumber("StationOptionType");
            if (stationOptionType != iacReport.StationOptionType)
            {
                iacReport.Update("StationOptionType", stationOptionType);
                dataChanges = true;
            }
            #endregion

            if (dataChanges)
            {
                iacReport.Update("ReportValidated", false);
            }
            return JSON.jsonWrite(true, iacReport.IACReportID.ToString());
        }
        public string UpdateReportName()
        {
            string reportName = this.IACReportName;
            int iacReportID = this.IACReportID;
            if (string.IsNullOrEmpty(this.IACReportName))
            {
                return JSON.jsonWrite(false, "Please enter a report name");
            }

            if (this.IACReportID == 0)
            {
                return JSON.jsonWrite(false, "Couldn't Find Report");
            }

            this.Update("IACReportName", reportName);
            return JSON.jsonWrite(true, iacReportID.ToString());

        }
        public static void SaveMarketSettings(int iacReportID = 0, int nielsenMarketID = 0)
        {
            if (iacReportID == 0)
            {
                iacReportID = CMM.Functions.FormDataNumber("IACReportID");
            }

            if (nielsenMarketID == 0)
            {
                nielsenMarketID = CMM.Functions.FormDataNumber("NielsenMarketID");

            }

            CMM.IACReport iacReport = new IACReport(iacReportID);
            iacReport.Update("NielsenMarketID", nielsenMarketID);
        }
        #endregion

        /*************************************************************************/
        /* COPY */
        /*************************************************************************/
        #region
        public static string CopyReport(int personnelID, int iacReportID, string reportName)
        {
            IACReport report = new IACReport(iacReportID);
            Personnel personnel = new Personnel(personnelID);
            int newIACReportID = 0;

            DatabaseConnect data = new DatabaseConnect();


            if (personnel.PersonnelID == 0)
            {
                return JSON.jsonWrite(false, "Sorry can't find the user");
            }

            if (report.IACReportID == 0)
            {
                return JSON.jsonWrite(false, "This report is no longer available");
            }

            if (report.PersonnelID != personnelID)
            {
                return JSON.jsonWrite(false, "You don't have permission to copy this report");
            }

            try
            {


                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-copy");
                data.AddParam("@IACReportID", iacReportID);
                data.AddParam("@PersonnelID", personnel.PersonnelID);
                newIACReportID = Functions.cmm_cint(data.NewID());
            }
            catch (Exception ex)
            {

                Log log = new Log("IACReport.Copy", Functions.WebsiteRootLocation());
                log.AddNote("IACReportID", iacReportID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {

                data.Dispose();
            }

            if (newIACReportID == 0)
            {
                return JSON.jsonWrite(false, "There was a problem creating the report");
            }

            IACReport newReport = new IACReport(newIACReportID);
            reportName = report.IACReportName + " (COPY)";
            newReport.Update("IACReportName", reportName);

            return JSON.jsonWrite(true, newIACReportID.ToString());
        }
        #endregion

        /*************************************************************************/
        /* PURGE */
        /*************************************************************************/
        #region
        public static void PurgeReports()
        {
            int purgeNumWeeks = Functions.cmm_cint(CMM.GlobalSettings.GetValue(130));


            try
            {
                DatabaseConnect data = new DatabaseConnect();


                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-purge-reports");
                data.AddParam("@PurgeWeeks", purgeNumWeeks);
                data.Execute();
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReport.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion


        /*************************************************************************/
        /* LOADERS/LISTS */
        /*************************************************************************/
        #region
        public static IACReport[] UserReportList(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            IACReport[] list = new IACReport[0];


            int counter = 0;
            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-user-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, "IACReport.UserReportList");
                list = new IACReport[dt.Rows.Count];


                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IACReport();
                    list[counter].LoadRecord(row, "UserReportList()");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("IACReport.UserReportList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }

            return list;
        }
        public static TallyDayPartStandard[] IACDayPartList()
        {
            CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
            dayPartList = Array.FindAll(dayPartList, x => x.IAC);
            return dayPartList;
        }
        public static CMM.NielsenCalendar[] GetNielsenCalendarList(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            string localFunction = "IACReport.NielsenCalendarList";
            NielsenCalendar[] list = new NielsenCalendar[0];

            int counter = 0;
            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-calendar-list");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenCalendar();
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
                data.Dispose();
            }

            return list;
        }
        public static NielsenStation[] LoadNielsenStationList(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            NielsenStation[] list = new NielsenStation[0];
            string localFunction = "IACREport.StationListV2";

            int counter = 0;
            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-nielsen-station-list");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenStation();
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
                data.Dispose();
            }

            return list;
        }
        public static CMM.Format[] LoadFormatList(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            CMM.Format[] list = new CMM.Format[0];
            string localFunction = "IACREport.FormatListV2";

            int counter = 0;
            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-cmm-format-list");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Format[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Format();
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
                data.Dispose();
            }

            return list;
        }
        public static CMM.Owner[] LoadOwnerList(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            CMM.Owner[] list = new CMM.Owner[0];
            string localFunction = "IACREport.CMMOwnerListV2";

            int counter = 0;
            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-cmm-owner-list");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new CMM.Owner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Owner();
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
                data.Dispose();
            }

            return list;
        }
        public static NielsenStation[] LoadNielsenStationList(IACReport iacReport)
        {
            //get the master station list for the market
            CMM.NielsenStation[] masterNielsenStationList = IACReport.LoadNielsenStationList(iacReport.NielsenMarketID);
            for (int nielsenStationCounter = 0; nielsenStationCounter < masterNielsenStationList.Length; nielsenStationCounter++)
            {
                CMM.NielsenStation nielsenStation = masterNielsenStationList[nielsenStationCounter];
                nielsenStation.ValidRecord = false;
            }

            switch (iacReport.StationOptionType)
            {
                case 1: //all Stations
                    return masterNielsenStationList;
                case 2: //Specific Stations
                    CMM.NielsenStation[] customNielsenStationList = IACReportOption.StationSelectedList(iacReport.IACReportID);
                    for (int masterCounter = 0; masterCounter < masterNielsenStationList.Length; masterCounter++)
                    {
                        CMM.NielsenStation masterNielsenStation = masterNielsenStationList[masterCounter];

                        for (int customCounter = 0; customCounter < customNielsenStationList.Length; customCounter++)
                        {
                            CMM.NielsenStation customNielsenStation = customNielsenStationList[customCounter];
                            if (customNielsenStation.InternalNielsenStationID == masterNielsenStation.InternalNielsenStationID)
                            {
                                masterNielsenStation.ValidRecord = true;
                            }
                        }
                    }
                    break;
                case 4: //Format
                    CMM.Format[] formatList = IACReportOption.FormatSelectedList(iacReport.IACReportID);

                    for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                    {
                        CMM.Format cmmFormat = formatList[formatCounter];
                        for (int nielsenStationCounter = 0; nielsenStationCounter < masterNielsenStationList.Length; nielsenStationCounter++)
                        {
                            CMM.NielsenStation nielsenStation = masterNielsenStationList[nielsenStationCounter];

                            CMM.Station cmmStation = CMM.Station.FindStation(iacReport.CMMStationList, nielsenStation.CMMStationID);
                            if (cmmStation.FormatID == cmmFormat.FormatID)
                            {
                                nielsenStation.ValidRecord = true;
                            }
                        }
                    }
                    break;
                case 5: //Owner
                    CMM.Owner[] ownerList = IACReportOption.OwnerSelectedList(iacReport.IACReportID);

                    for (int ownerCounter = 0; ownerCounter < ownerList.Length; ownerCounter++)
                    {
                        CMM.Owner cmmOwner = ownerList[ownerCounter];

                        for (int nielsenStationCounter = 0; nielsenStationCounter < masterNielsenStationList.Length; nielsenStationCounter++)
                        {
                            CMM.NielsenStation nielsenStation = masterNielsenStationList[nielsenStationCounter];

                            CMM.Station cmmStation = CMM.Station.FindStation(iacReport.CMMStationList, nielsenStation.CMMStationID);
                            if (cmmStation.OwnerID == cmmOwner.OwnerID)
                            {
                                nielsenStation.ValidRecord = true;
                            }
                        }
                    }
                    break;
                case 6: //ihm + competitors
                    CMM.NielsenStation[] ihmNielsenStationList = Array.FindAll(masterNielsenStationList, x => x.CMMStationID > 0);

                    for (int masterCounter = 0; masterCounter < ihmNielsenStationList.Length; masterCounter++)
                    {
                        CMM.NielsenStation masterNielsenStation = masterNielsenStationList[masterCounter];
                        masterNielsenStation.ValidRecord = false;
                    }

                    CMM.StationCompetitor[] completeCompetitorList = CMM.StationCompetitor.CompleteList();

                    for (int counter = 0; counter < ihmNielsenStationList.Length; counter++)
                    {
                        CMM.NielsenStation nielsenStation = ihmNielsenStationList[counter];
                        CMM.Station cmmStation = new CMM.Station(nielsenStation.CMMStationID);

                        if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                        {
                            for (int masterCounter = 0; masterCounter < masterNielsenStationList.Length; masterCounter++)
                            {
                                CMM.NielsenStation masterNielsenStation = masterNielsenStationList[masterCounter];
                                if (masterNielsenStation.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                                {
                                    masterNielsenStation.ValidRecord = true;
                                }
                            }


                            CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.GetCompetitorStationListByStation(completeCompetitorList, cmmStation.StationID);
                            for (int competitorCounter = 0; competitorCounter < stationCompetitorList.Length; competitorCounter++)
                            {
                                CMM.StationCompetitor stationCompetitor = stationCompetitorList[competitorCounter];

                                for (int masterCounter = 0; masterCounter < masterNielsenStationList.Length; masterCounter++)
                                {
                                    CMM.NielsenStation masterNielsenStation = masterNielsenStationList[masterCounter];
                                    if (masterNielsenStation.CMMStationID == stationCompetitor.CompetitorStationID)
                                    {
                                        masterNielsenStation.ValidRecord = true;
                                    }
                                }
                            }

                        }
                    }
                    break;
            }

            masterNielsenStationList = Array.FindAll(masterNielsenStationList, x => x.ValidRecord);
            return masterNielsenStationList;
        }
        public static NielsenCalendar[] LoadNielsenCalendarList(IACReport iacReport)
        {
            //load all the avaialable calendars and initialize them
            #region
            CMM.NielsenCalendar[] masterNielsenCalendarList = CMM.IACReport.GetNielsenCalendarList(iacReport.NielsenMarketID);
            for (int counter = 0; counter < masterNielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = masterNielsenCalendarList[counter];
                nielsenCalendar.ValidRecord = false;
            }
            #endregion

            //figure out which calendars we want
            switch (iacReport.BookOptionType)
            {
                case 1: //Most Recent Books
                    int numBooks = iacReport.BookOptionNumMonths;
                    bool includeWeeklies = iacReport.BookOptionIncludeWeekly;

                    int firstMonth = 0;
                    int currentMonth = 0;
                    int monthCounter = 0;
                    for (int counter = 0; counter < masterNielsenCalendarList.Length; counter++)
                    {
                        CMM.NielsenCalendar nielsenCalendar = masterNielsenCalendarList[counter];

                        //this will track the first/current month
                        if (counter == 0)
                        {
                            firstMonth = nielsenCalendar.BookMonth;
                        }

                        //if we are in the first month and want to track weeklies
                        if (firstMonth == nielsenCalendar.BookMonth)
                        {
                            if (includeWeeklies)
                            {
                                nielsenCalendar.ValidRecord = true;
                            }
                        }

                        if ((currentMonth == 0) || (currentMonth != nielsenCalendar.BookMonth))
                        {
                            if (nielsenCalendar.BookWeek == 99)
                            {
                                monthCounter++;
                                if (monthCounter <= numBooks)
                                {
                                    nielsenCalendar.ValidRecord = true;
                                }
                            }
                        }


                        //track the current monmth
                        currentMonth = nielsenCalendar.BookMonth;

                        if (monthCounter >= numBooks)
                        {
                            break;
                        }
                    }
                    break;
                case 2: //Specific Books
                    CMM.NielsenCalendar[] customNielsenCalendarList = CMM.IACReportOption.GetCalendarList(iacReport.IACReportID);
                    for (int counter = 0; counter < masterNielsenCalendarList.Length; counter++)
                    {
                        CMM.NielsenCalendar masterNielsenCalendar = masterNielsenCalendarList[counter];

                        for (int customCounter = 0; customCounter < customNielsenCalendarList.Length; customCounter++)
                        {
                            CMM.NielsenCalendar customNielsenCalendar = customNielsenCalendarList[customCounter];

                            if (customNielsenCalendar.NielsenCalendarID == masterNielsenCalendar.NielsenCalendarID)
                            {
                                masterNielsenCalendar.ValidRecord = true;
                            }
                        }

                    }
                    break;
            }

            //filter out the good ones
            masterNielsenCalendarList = Array.FindAll(masterNielsenCalendarList, x => x.ValidRecord);

            //because the calendar comes in newest to oldest, for display purposes
            //we need oldest to newest, so reverse
            Array.Reverse(masterNielsenCalendarList);

            //return the list
            //return the list
            return masterNielsenCalendarList;
        }
        public static CMM.IACData[] LoadIACFileData(IACReport iacReport)
        {
            //let's get all the data for 
            CMM.IACData[] fileDataList = IACData.ListByMarket(iacReport.NielsenMarketID);

            //filter out the daypart
            fileDataList = Array.FindAll(fileDataList, x => x.TallyDayPartStandardID == iacReport.TallyDayPartStandardID);

            for (int dataCounter = 0; dataCounter < fileDataList.Length; dataCounter++)
            {
                CMM.IACData fileData = fileDataList[dataCounter];
                fileData.ValidRecord = false;

                for (int calendarCounter = 0; calendarCounter < iacReport.NielsenCalenderList.Length; calendarCounter++)
                {
                    CMM.NielsenCalendar nielsenCalendar = iacReport.NielsenCalenderList[calendarCounter];

                    if (nielsenCalendar.NielsenCalendarID == fileData.NielsenCalendarID)
                    {
                        fileData.ValidRecord = true;
                        break;
                    }
                }
            }
            //filter out the good data
            fileDataList = Array.FindAll(fileDataList, x => x.ValidRecord);

            return fileDataList;
        }
        public static CMM.IACData.Ethnic[] LoadEthnicList(IACReport iacReport)
        {
            CMM.IACData.Ethnic[] ethnicList = CMM.IACData.Ethnic.GetEthnicList();
            for (int counter = 0; counter < ethnicList.Length; counter++)
            {
                CMM.IACData.Ethnic ethnicRecord = ethnicList[counter];
                ethnicRecord.ValidRecord = false;

                if ((ethnicRecord.EthnicValue == "A") && (iacReport.EthnicAll))
                {
                    ethnicRecord.ValidRecord = true;
                }
                if ((ethnicRecord.EthnicValue == "B") && (iacReport.EthnicBlack))
                {
                    ethnicRecord.ValidRecord = true;
                }
                if ((ethnicRecord.EthnicValue == "H") && (iacReport.EthnicHispanic))
                {
                    ethnicRecord.ValidRecord = true;
                }
                if ((ethnicRecord.EthnicValue == "O") && (iacReport.EthnicOther))
                {
                    ethnicRecord.ValidRecord = true;
                }
            }

            ethnicList = Array.FindAll(ethnicList, x => x.ValidRecord == true);
            return ethnicList;
        }
        public static CMM.IACData.Gender[] LoadGenderList(IACReport iacReport)
        {
            CMM.IACData.Gender[] genderList = null;

            if ((iacReport.ShowFemale) && (!iacReport.ShowMale))
            {
                iacReport.GenderOptionType = 4;
            }
            if ((!iacReport.ShowFemale) && (iacReport.ShowMale))
            {
                iacReport.GenderOptionType = 3;
            }

            //if both are blank
            if ((!iacReport.ShowFemale) && (!iacReport.ShowMale))
            {
                iacReport.ShowMale = true;
                iacReport.Update("ShowMale", iacReport.ShowMale);

                iacReport.ShowFemale = true;
                iacReport.Update("ShowFemale", iacReport.ShowFemale);

                iacReport.GenderOptionType = 2;
                iacReport.Update("GenderOptionType", iacReport.GenderOptionType);
            }

            //if both are true, then we are good to go
            if ((iacReport.ShowFemale) && (iacReport.ShowMale))
            {
                //nothign to do
            }
            switch (iacReport.GenderOptionType)
            {
                case 1: ///male first
                    genderList = CMM.IACData.Gender.GetGenderListMF();
                    break;
                case 2: //female first
                    genderList = CMM.IACData.Gender.GetGenderListFM();
                    break;
                case 3: //male only
                    genderList = CMM.IACData.Gender.GetGenderListMaleOnly();
                    break;
                case 4: //femalye only
                    genderList = CMM.IACData.Gender.GetGenderListFemaleOnly();
                    break;
                default:
                    genderList = CMM.IACData.Gender.GetGenderListFM();
                    break;

            }

            return genderList;
        }
        #endregion
        /***************************************************************************/

        /***************************************************************************/
        /* VALIDATE/STATUS */
        /***************************************************************************/
        #region
        public string DownloadLink()
        {
            string link = "";

            if ((this.PersonnelFileDownloadID > 0))
            {
                bool showLink = false;

                if (string.IsNullOrEmpty(this.ReleaseTime))
                {
                    showLink = true;
                }
                else
                {
                    DateTime dateTime = DateTime.Now;

                    int diffSeconds = Functions.cmm_dateDiff(this.ReleaseTime, dateTime.ToString(), "s");
                    if (diffSeconds <= 0)
                    {
                        showLink = true;
                    }
                }

                if (showLink)
                {
                    CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                    link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);

                }
            }

            return link;
        }
        public static string ValidateReport(int iacReportID)
        {
            CMM.IACReport iacReport = new IACReport(iacReportID);
            string validateReport = iacReport.ValidateReport();
            return validateReport;
        }
        public string ValidateReport()
        {
            string validateOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.LoadHelpList();
            string errorMessage = "";

            //make sure we have a market
            if (this.NielsenMarketID == 0)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4397);
                validateOptions += errorMessage;
            }

            //dayspan
            if (this.TallyDayPartStandardID == 0)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4398);
                validateOptions += errorMessage;

            }


            //ethnic
            if ((!this.EthnicAll) && (!this.EthnicBlack) && (!this.EthnicHispanic) && (!this.EthnicOther))
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4400);
                validateOptions += errorMessage;

            }

            //sexshow first
            if (this.GenderOptionType == 0)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4401);
                validateOptions += errorMessage;
            }

            //book options
            switch (this.BookOptionType)
            {
                case 1:
                    if (this.BookOptionNumMonths <= 0)
                    {
                        validateOptions += "<br>";
                        errorMessage = cmmApp.GetHelpText(4403);
                        validateOptions += errorMessage;
                        break;
                    }
                    break;
                case 2:
                    CMM.NielsenCalendar[] optionCalendarList = CMM.IACReportOption.GetCalendarList(this.IACReportID);
                    if (optionCalendarList.Length == 0)
                    {
                        validateOptions += "<br>";
                        errorMessage = cmmApp.GetHelpText(4404);
                        validateOptions += errorMessage;
                    }
                    break;
                default:
                    validateOptions += "<br>";
                    errorMessage = cmmApp.GetHelpText(4402);
                    validateOptions += errorMessage;
                    break;
            }
           
            //station options
            switch (this.StationOptionType)
            {
                case 1:
                    break;
                case 2:
                    CMM.NielsenStation[] nielsenStationList = CMM.IACReportOption.StationSelectedList(this.IACReportID);
                    if (nielsenStationList.Length == 0)
                    {
                        validateOptions += "<br>";
                        errorMessage = cmmApp.GetHelpText(4405);
                        validateOptions += errorMessage;
                    }
                    break;
                case 4: //format
                    CMM.Format[] formatList = CMM.IACReportOption.FormatSelectedList(this.IACReportID);
                    if (formatList.Length == 0)
                    {
                        validateOptions += "<br>";
                        errorMessage = cmmApp.GetHelpText(4406);
                        validateOptions += errorMessage;
                    }
                    break;
                case 5: //owner
                    CMM.Owner[] ownerList = CMM.IACReportOption.OwnerSelectedList(this.IACReportID);
                    if (ownerList.Length == 0)
                    {
                        validateOptions += "<br>";
                        errorMessage = cmmApp.GetHelpText(4407);
                        validateOptions += errorMessage;
                    }
                    break;
                case 6: //ihm+competitors                    
                    break;
                default:
                    validateOptions += "<br>";
                    errorMessage = cmmApp.GetHelpText(4408);
                    validateOptions += errorMessage;
                    break;
            }

            //low age
            if (this.LowAge < 12)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4409);
                validateOptions += errorMessage;
            }

            //high age
            if (this.HighAge > 75)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4410);
                validateOptions += errorMessage;
            }

            //high age vs Llow age
            if (this.HighAge < this.LowAge)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4411);
                validateOptions += errorMessage;
            }

            //thresholde
            if (this.ThresholdValue <= 0)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4412);
                validateOptions += errorMessage;
            }

            //thresholde
            if (this.DeliveryOptionTypeID == 0)
            {
                validateOptions += "<br>";
                errorMessage = cmmApp.GetHelpText(4413);
                validateOptions += errorMessage;
            }


            if (string.IsNullOrEmpty(validateOptions))
            {
                this.Update("ReportValidated", true);
            }
            else               
            {
                this.Update("ReportValidated", false);
                this.Update("ProcessReport", false);
            }
            return validateOptions;

        }
        public bool ReportValid()
        {
            string validationCheck = this.ValidateReport();
            if (!string.IsNullOrEmpty(validationCheck))
            {
                return false;
            }

            return true;
        }
        public bool AllowDownload()
        {
            string downloadLink = this.DownloadLink();

            if ((string.IsNullOrEmpty(downloadLink)) && (this.PersonnelFileDownloadID > 0))
            {
                return false;
            }

            if (this.PersonnelFileDownloadID == 0)
            {
                return false;
            }

            return true;
        }
        public string DownloadMessage()
        {
            string downloadMessage = "";

            bool allowDownload = this.AllowDownload();

            if (allowDownload)
            {
                downloadMessage = "Available for Download";
            }
            else
            {
                if (this.PersonnelFileDownloadID > 0)
                {
                    downloadMessage = "Available @ " + CMM.Functions.cmm_datetime(this.ReleaseTime);
                }
                else
                {
                    downloadMessage = "N/A";
                }
            }

            return downloadMessage;
        }
        public string GetReportStatus()
        {
            string reportStatus = "";

            if (!this.ReportValid())
            {
                string validationCheck = this.ValidateReport();
                if (!string.IsNullOrEmpty(validationCheck))
                {
                    reportStatus = "Validation Error: " + validationCheck;
                    return reportStatus;
                }
            }

            if (this.ProcessReport)
            {
                reportStatus = "Waiting To Be Built";
                return reportStatus;
            }

            if (!string.IsNullOrEmpty(this.ReportProcessingStarted))
            {
                reportStatus = "Report Creation Started @ " + this.ReportProcessingStarted;
                return reportStatus;
            }

            reportStatus = this.DownloadMessage();
            return reportStatus;

        }
        #endregion

        /***************************************************************************/
        /* TRIGGER */
        /***************************************************************************/
        #region
        public static void TriggerReportCreation(int iacReportID)
        {
            CMM.IACReport iacReport = new IACReport(iacReportID);
            iacReport.TriggerReportCreation();
        }
        public  void TriggerReportCreation()
        {
            this.Update("PersonnelFileDownloadID", 0);
            this.Update("ReportValidated", true);
            this.Update("ProcessReport", true);
        }
        #endregion

        /*************************************************************************/
        /* EMAILS */
        /*************************************************************************/
        #region

        public static void SendReportEmail(IACReport report)
        {
            
            //get some variables 
            CMM.Personnel personnel = new Personnel(report.PersonnelID);
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(report.NielsenMarketID);
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(report.PersonnelFileDownloadID);

            //build the email
            CMM.Email email = new CMM.Email(CMM.Email.CONNECT, 350);
            email.To = personnel.Email;
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", report.IACReportName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", report.IACReportName);
            email.Message = Functions.cmm_replace(email.Message, "[GET REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download IAC Report"));
            email.CriticalMassMediaAppID = CMM.IACReport.CriticalMassMediaAppID;
            
            //if they have override, this means that it won't align with Release times.
            //this is for like Dae Denver
            if (personnel.IACReportOverride)
            {
                //set it so it will send now
                CMM.EmailScheduleLog.BuildFromEmail(email, "");
                report.Update("ReleaseTime", DateTime.Now.ToString());
            }
            else
            {
                //set it as a scheduled report
                CMM.EmailScheduleLog.BuildFromEmail(email, nielsenMarket.iHeartTrendReportSendTime);
                report.Update("ReleaseTime", nielsenMarket.iHeartTrendReportSendTime);
            }
        }


        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* BUILD REPORT */
        /*************************************************************************/
        #region
        public static void CreateMarketReport(int nielsenMarketID, NielsenCalendar nielsenCalendar = null)
        {
            //variable
            CMM.IACReport iacReport = new IACReport();
            bool processSucess = false;

            //Get The Application
            int criticalMassMediaAppID = 257;

            //get the TEMPLATE ID
            int iacReportID = CMM.Functions.cmm_cint(GlobalSettings.GetValue(449));

            //Get Nielsen Market and turn off, IAC Build
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            NielsenMarket.Update(nielsenMarketID, "IACBuildReport", false);
            
            //get the CMM Market from the Nielsen Market
            CMM.Market[] cmmMarketList = CMM.Market.List();
            CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarketID);

            //get the calendar, if we don't have it
            if (nielsenCalendar == null)
            {
                nielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();
            }

            //get the folder path, with the Nielsen market ID
            string folderMarketPath = GlobalSettings.GetValue(411);
            folderMarketPath += nielsenMarketID + "\\";
            Functions.DirectoryCreate(folderMarketPath);

            //create a folder within with the datestamp            
            string tempReportPath = folderMarketPath + Functions.DateTimeStamp() + "\\";
            Functions.DirectoryCreate(tempReportPath);


            iacReport = CreateMarketReport(iacReportID, nielsenMarket, cmmMarket, nielsenCalendar, 2, tempReportPath); //AQH
            if (iacReport.PersonnelFileDownloadID > 0)
            {
                processSucess = true;
            }
            else
            {
                processSucess = false;
            }

            //if we still want to continue, build the CUME
            if (processSucess)
            {

                iacReport = CreateMarketReport(iacReportID, nielsenMarket, cmmMarket, nielsenCalendar, 8, tempReportPath); //CUME
                if (iacReport.PersonnelFileDownloadID > 0)
                {
                    processSucess = true;
                }
                else
                {
                    processSucess = false;
                }
            }

            //if both files have been created, then let's create a zip file
            if (processSucess)
            {
                string zipFileName = GlobalSettings.GetValue(451);
                zipFileName = Functions.cmm_replace(zipFileName, "[MARKET]", cmmMarket.MarketName);

                string bookName = nielsenCalendar.WriteCalendarFullDate();
                zipFileName = Functions.cmm_replace(zipFileName, "[BOOK]", bookName);

                zipFileName += ".zip";


                string zipCompletePathFileName = folderMarketPath + zipFileName;
                Functions.FileRemove(zipCompletePathFileName);

                //zip up the files
                ZipFile.CreateFromDirectory(tempReportPath, zipCompletePathFileName);

                //remove the temp file
                Functions.RemoveDirectory(tempReportPath, true);

                //get some file information so we can get the size of the file
                FileInfo zipFileInfo = new FileInfo(zipCompletePathFileName);

                //let's build the file download
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(0);
                downloadLog.CriticalMassMediaAppID = criticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                downloadLog.FileName = nielsenMarket.NielsenMarketID + "\\" + zipFileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                //reload the fileDownload
                downloadLog = new FileDownloadLog(downloadLog.PersonnelFileDownloadID);



                //let's build the reference to the file
                CMM.IACTrendReport addTrendReport = new IACTrendReport();
                addTrendReport.Year = nielsenCalendar.BookYear;
                addTrendReport.Month = nielsenCalendar.BookMonth;

                string addReportName = cmmMarket.MarketName + " " + nielsenCalendar.WriteCalendarFullDate();
                if (nielsenCalendar.BookWeek == 4)
                {
                    addTrendReport.Week = 0;
                }
                else
                {
                    addTrendReport.Week = nielsenCalendar.BookWeek;
                }
                addTrendReport.MarketID = cmmMarket.MarketID;
                addTrendReport.ReportName = addReportName;
                addTrendReport.Add();
                addTrendReport.Update("PersonnelFileDownloadID", downloadLog.PersonnelFileDownloadID);
            }

            //regardless, remove the temp folder
            Functions.RemoveDirectory(tempReportPath, true);
        }
        public static IACReport CreateMarketReport(int iacReportID, CMM.NielsenMarket nielsenMarket, CMM.Market cmmMarket, NielsenCalendar nielsenCalendar, int tallyEstimateDefinitionID, string reportTempPath)
        {
            CMM.IACReport iacReport = new IACReport(iacReportID);
            string reportName = GlobalSettings.GetValue(450);

            CMM.TallyDayPartStandard dayPart = new TallyDayPartStandard(iacReport.TallyDayPartStandardID);
            CMM.TallyEstimateDefinition estimateDefinition = new CMM.TallyEstimateDefinition(tallyEstimateDefinitionID);

            string finalReportName = Functions.cmm_replace(reportName, "[MARKET]", cmmMarket.MarketName);
            string bookName = nielsenCalendar.WriteCalendarFullDate();
            finalReportName = Functions.cmm_replace(finalReportName, "[BOOK]", bookName);
            finalReportName = Functions.cmm_replace(finalReportName, "[DAYPART]", dayPart.PPMNameFromFile);
            finalReportName = Functions.cmm_replace(finalReportName, "[ESTIMATE]", estimateDefinition.PPMNameFromFile);

            iacReport.NielsenMarketID = nielsenMarket.NielsenMarketID;
            iacReport.IACReportName = finalReportName;
            iacReport.PersonnelID = 0;
            iacReport.TallyEstimateDefinitionID = tallyEstimateDefinitionID;
            iacReport.StationOptionType = 1; //all stations

            CMM.IACReport.CreateReport(iacReport);

            if (iacReport.PersonnelFileDownloadID > 0)
            {
                //get reference to file and the full path
                CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(iacReport.PersonnelFileDownloadID);
                string finishedFilePath = fileDownloadLog.FilePath();

                FileInfo fileInfo = new FileInfo(finishedFilePath);
                string fileName = fileInfo.Name;

                //build the file name 
                string copyFullFileName = reportTempPath + fileName;

                //now copy it to the temp folder and remove the original
                Functions.FileCopy(finishedFilePath, copyFullFileName, true);
            }
            return iacReport;


        }
        /*************************************************************************/
        public static void CreateReport(int iacReportID)
        {
            CMM.IACReport iacReport = new IACReport(iacReportID);
            CreateReport(iacReport);
        }
        public static void CreateReport(IACReport iacReport)
        {
            /*************************************************************************/
            /*  Initialize Settings */
            /*************************************************************************/
            #region
            //let's reset some values
            //track when it last started
            iacReport.Update("ReportProcessingStarted", "getdate()");
            iacReport.ReportProcessingStarted = DateTime.Now.ToString();

            //turn off the Process Report
            iacReport.Update("ProcessReport", false);
            
            iacReport.PersonnelFileDownloadID = 0;
            iacReport.Update("PersonnelFileDownloadID", iacReport.PersonnelFileDownloadID);
            iacReport.Update("ReleaseTime", "");
            iacReport.Update("Priority", 0);
            iacReport.Update("ProcessingMessage", "Process Started: " + DateTime.Now.ToString());
            #endregion

            /*************************************************************************/
            /*  Run The Process */
            /*************************************************************************/
            #region
            //load the settings
            iacReport.CMMStationList = CMM.Station.CompleteList();
            iacReport.CMMFormatList = CMM.Format.List();
            iacReport.CMMOwnerList = CMM.Owner.List();

            iacReport.NielsenMarket = new NielsenMarket(iacReport.NielsenMarketID);
            iacReport.TallyDayPartStandard = new TallyDayPartStandard(iacReport.TallyDayPartStandardID);
            switch (iacReport.TallyEstimateDefinitionID)
            {
                case 0: //Both
                    iacReport.TallyEstimateDefintionList = new TallyEstimateDefinition[2];
                    iacReport.TallyEstimateDefintionList[0] = new TallyEstimateDefinition(2);
                    iacReport.TallyEstimateDefintionList[1] = new TallyEstimateDefinition(8);
                    break;
                case 2: ///AQH Pesons
                    iacReport.TallyEstimateDefintionList = new TallyEstimateDefinition[1];
                    iacReport.TallyEstimateDefintionList[0] = new TallyEstimateDefinition(2);
                    break;
                case 8: //AVG Daily Cumes
                    iacReport.TallyEstimateDefintionList = new TallyEstimateDefinition[1];
                    iacReport.TallyEstimateDefintionList[0] = new TallyEstimateDefinition(8);
                    break;
            }

            //load the books
            iacReport.NielsenCalenderList = LoadNielsenCalendarList(iacReport);
            iacReport.NielsenStationList = LoadNielsenStationList(iacReport);
            iacReport.IACFileDataList = LoadIACFileData(iacReport);
            iacReport.EthnicList = LoadEthnicList(iacReport);
            iacReport.GenderList = LoadGenderList(iacReport);
            iacReport.TallyDemoList = CMM.TallyDemoStandard.IACDemoList();

            //builde the excel file
            switch (iacReport.IACReportType)
            {
                case 1: //stadnard
                    CMM.IACReport.Excel.CreateExcel(iacReport);
                    break;
                case 2: //flatefile
                    CMM.IACReport.Excel.CreateFlatFileExcel(iacReport);
                    break;
                case 3: //Mashup
                    //look at mashup build
                    break;
            }
            #endregion
            /*************************************************************************/


            /*************************************************************************/
            /*  When Completed */
            /*************************************************************************/
            #region
            if (iacReport.ProcessSuccessful)
            {
                int processingTime = Functions.cmm_dateDiff(DateTime.Now.ToString(), iacReport.ReportProcessingStarted, "m");

                //at the very end, update
                iacReport.Update("ProcessReport", "0");
                iacReport.Update("ReportProcessingStarted", "");
                iacReport.Update("ReportProcessedDate", "getdate()"); //last created date
                iacReport.Update("LastActivityDate", "");
                iacReport.Update("ProcessingTime", processingTime);
                iacReport.Update("CurrentProcessingTime", 0);

                //send out the email, if it's not a TEMPLATE REPORT
                if (!iacReport.IHeartTrendTemplateReport)
                {
                    SendReportEmail(iacReport);
                }
            }
            else
            {
                //return the result
                iacReport.Update("ReportProcessingStarted", "");
                iacReport.Update("LastActivityDate", "");
                iacReport.Update("CurrentProcessingTime", 0);
                iacReport.Update("ProcessReport", 0);
            }
            #endregion

        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* MISC OPTIONS */
        /*************************************************************************/
        #region
        public static void TagReports(int nielsenMarketID, int tallyDaypartStandardID, int tallyEstimateDefinitionID)
        {
            //11.25.25
            //Mark Reports To Re-build
            DatabaseConnect data = new DatabaseConnect();

            data.StoredProcedure = "IACReport_Process";
            data.AddParam("@Type", "iac-report-tag-report-to-process");
            data.AddParam("@NielsenMarketID", nielsenMarketID);
            data.AddParam("@TallyDayPartStandardID", tallyDaypartStandardID);
            data.AddParam("@TallyEstimateDefinitionID", tallyEstimateDefinitionID);
            data.Execute();
        }
            
        public static void GetScheduledReports()
        {
            /***************************************************************************************/
            //this is called from the API page
            /***************************************************************************************/

            /***************************************************************************************/
            /* Variables */
            /***************************************************************************************/
            int numReportsProcessing = 0;

            /***************************************************************************************/
            /* Setup the App Settings */
            /***************************************************************************************/
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(56);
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
            #endregion

            /***************************************************************************************/
            /* Purge Records */
            /***************************************************************************************/
            #region
            cmmApp.CurrentProcessingMessage = "Purging Records....";
            cmmApp.UpdateProcessingLog();
            IACReport.PurgeReports();
            #endregion

            /***************************************************************************************/
            /* Begin */
            /***************************************************************************************/
            cmmApp.CurrentProcessingMessage = "Gettting Records....";
            cmmApp.UpdateProcessingLog();

            /***************************************************************************************/
            /*  Build the Trend MARKET Reports */
            /***************************************************************************************/
            #region

            //dionx
            //let's build the market files
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.IACBuildReport == true);

            CMM.NielsenCalendar nielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();
            for (int nielsenCounter = 0; nielsenCounter < nielsenMarketList.Length; nielsenCounter++)
            {
                //going to load a fresh record, just in case it's already in process
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketList[nielsenCounter].NielsenMarketID);

                if (nielsenMarket.IACBuildReport)
                {
                    cmmApp.CurrentProcessingMessage = "Building " + nielsenMarket.NielsenMarketName + " | " + (nielsenCounter + 1) + " of " + nielsenMarketList.Length;
                    cmmApp.UpdateProcessingLog();

                    //turn it off, so it won't try and build again
                    nielsenMarket.Update("IACBuildReport", false);

                    //now build the report
                    CMM.IACReport.CreateMarketReport(nielsenMarket.NielsenMarketID, nielsenCalendar);
                }
            }
            #endregion

            /***************************************************************************************/
            /*  Now build custom user reports */
            /***************************************************************************************/
            #region

            cmmApp.CurrentProcessingMessage = "Building Customs..";
            cmmApp.UpdateProcessingLog();

            //get the number of reports to process at a time
            int maxNumReportsToProcess = Functions.cmm_cint(GlobalSettings.GetValue(420));

            //get list of reports to process
            IACReport[] list = CompleteListToProcess();

            //loop through each report
            for (int newCounter = 0; newCounter < list.Length; newCounter++)
            {
                //get reference to report, and re-load incase the report was already built
                IACReport iacReport = list[newCounter];
                iacReport = new IACReport(iacReport.IACReportID);

                //verify that we still want to process report
                if (iacReport.ProcessReport)
                {
                    //increment the counter
                    numReportsProcessing++;

                    //if we hit the maximum number to process at a time
                    if (numReportsProcessing >= maxNumReportsToProcess)
                    {
                        break;
                    }

                    //update the processing log
                    cmmApp.CurrentProcessingMessage = "Creating Report #" + numReportsProcessing + " of " + list.Length;
                    cmmApp.UpdateProcessingLog();

                    //create the report custom report
                    CreateReport(iacReport);
                }
            }

            #endregion
            /***************************************************************************************/

            /***************************************************************************************/
            /*  FINISH */
            /***************************************************************************************/
            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed - Successfully with " + numReportsProcessing + " record(s) processed";
            cmmApp.UpdateProcessingLog(true, true);

        }
        public static IACReport[] CompleteListToProcess()
        {
            string localFunction = "IAC.CompleteListToProcess";

            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            IACReport[] list = new IACReport[0];

            int counter = 0;
            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-list-to-process");
                dt = data.GetData(true, localFunction);
                list = new IACReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IACReport();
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
                data.Dispose();
            }

            return list;


        }
        public static IACReport[] CompleteListCreated()
        {
            string localFunction = "IAC.CompleteListCreated";

            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            IACReport[] list = new IACReport[0];

            int counter = 0;
            try
            {

                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@Type", "iac-report-list-all-created");
                dt = data.GetData(true, localFunction);
                list = new IACReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IACReport();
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
                data.Dispose();
            }


            return list;

        }
        public static IACReport[] AffectedByPersonnel(int personnelID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            IACReport[] theList = null;
            int counter = 0;
            string localFunction = "IACReport.AffectedByPersonnel";
            try
            {
                data.StoredProcedure = "IACReport_Process";
                data.AddParam("@type", "iac-report-affected-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new IACReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new IACReport();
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
        #endregion


        /*************************************************************************************/
        /*************************************************************************************/
        /*************************************************************************************/
        public class Excel
        {
            /*************************************************************************************/
            /* STYLES */
            /*************************************************************************************/
            public static void AddStyles(CMM.CMMExcel cmmExcelFile)
            {
                //add the style sheets
                #region
                cmmExcelFile.CreateStyle("IAC_STYLE_HEADER_BLACK_BOLD_CENTER"); //USED?

                //age range header
                cmmExcelFile.CreateStyle("IAC_STYLE_WHITE_DARKGRAY_TEXT_CENTER_BOLD");

                //M/F Top Header Row
                cmmExcelFile.CreateStyle("IAC_STYLE_WHITE_DARKGREEN_TEXT_CENTER_BOLD");

                //CORE AGE RANGE HEADER
                cmmExcelFile.CreateStyle("IAC_STYLE_WHITE_DARKBROWN_TEXT_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");

                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_WHITE_DARKBLUE_TEXT_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");

                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_GREEN_TEXT_CENTER_BOLD");

                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_TEXT_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_TEXT_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_YELLOW_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_YELLOW_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_YELLOW_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_YELLOW_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_NONE_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_NONE_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_BLUE_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_BLUE_CENTER_BOLD");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER_BOLD");

                //new
                cmmExcelFile.CreateStyle("IAC_STYLE_BLANK_BLACK_LINE");
                cmmExcelFile.CreateStyle("IAC_STYLE_WHITE_WHITE_CENTER");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_NONE_CENTER_BOLD_LAST_BOOK");
                cmmExcelFile.CreateStyle("IAC_STYLE_RED_NONE_CENTER_LAST_BOOK");

                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_CENTER_BOLD_LAST_BOOK");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLACK_NONE_CENTER_LAST_BOOK");


                //BLANK COLUMNS
                cmmExcelFile.CreateStyle("IAC_STYLE_BLANK_COLUMN_BLACK");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLANK_COLUMN_WHITE");
                cmmExcelFile.CreateStyle("IAC_STYLE_BLANK_COLUMN_RED");


                //
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_BLANK");


                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_BLANK");

                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_BLANK");


                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE");


                //10yr 5yr ranges
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_5YR_NO_CHANGE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_5YR_POSITIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_5YR_NEGATIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_5YR_BLANK");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_NO_CHANGE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_POSITIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_NEGATIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_10YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_10YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_10YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_10YR_BLANK");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_5YR_NO_CHANGE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_5YR_NO_CHANGE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_5YR_POSITIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_5YR_POSITIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_5YR_NEGATIVE");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_5YR_NEGATIVE");

                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_LAST_BOOK_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_IHEART_NORMAL_BOOK_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_LAST_BOOK_5YR_BLANK");
                cmmExcelFile.CreateStyle("IAC_STYLE_NON_IHEART_NORMAL_BOOK_5YR_BLANK");


                

                #endregion

            }
            /*************************************************************************************/
            /* BUILD STANDARD EXCELE */
            /*************************************************************************************/
            #region

            public static void CreateExcel(IACReport iacReport)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IACReport.CriticalMassMediaAppID);
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(iacReport.NielsenMarketID);
                bool showSummaryTab = false;

                //let's get easier to use variables based on the report variables already fillder 
                CMM.IACData[] fileDataList = iacReport.IACFileDataList;
                CMM.NielsenCalendar[] masterNielsenCalendarList = NielsenCalendar.List(0); //get all calendars

                CMM.NielsenStation[] nielseStationList = iacReport.NielsenStationList;
                CMM.Station[] cmmStationList = iacReport.CMMStationList;
                CMM.TallyEstimateDefinition[] tallyEstimateList = iacReport.TallyEstimateDefintionList;
                CMM.TallyDayPartStandard tallyDayPart = iacReport.TallyDayPartStandard;

                //create folder path and make sure it exists, based on if it's a template file or not
                #region
                string folderPath = "";
                string reportName = "";
                if (iacReport.IHeartTrendTemplateReport)
                {
                    folderPath = GlobalSettings.GetValue(411);
                    reportName = iacReport.IACReportName;
                    reportName = Functions.CleanFileName(reportName) + ".xlsx";
                }
                else
                {
                    folderPath = Globals.ClientSaveAsPath() + iacReport.PersonnelID + "\\";
                    Functions.DirectoryCreate(folderPath);

                    //get the report folder
                    folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                    Functions.DirectoryCreate(folderPath);

                    //get the report folder id
                    //get full file name
                    reportName = iacReport.IACReportName;
                    reportName += "_" + Functions.DateTimeStamp();
                    reportName = Functions.CleanFileName(reportName) + ".xlsx";

                }



                string fullPath = folderPath + reportName;

                //remove the file if already exists
                CMM.Functions.FileRemove(fullPath);
                #endregion

                //create reference to excel file
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false, 1);

                //add styles
                AddStyles(cmmExcelFile);

                //figure out if we want to do summary
                #region
                if (iacReport.IncludeAgeRangeSummary)
                {
                    showSummaryTab = true;
                }
                if (iacReport.IncludeCoreAgeRangeSummary)
                {
                    showSummaryTab = true;
                }
                if (iacReport.IncludeMaleFemaleSplitSummary)
                {
                    showSummaryTab = true;
                }
                if (iacReport.IncludeOverallSummary)
                {
                    showSummaryTab = true;
                }
                if (iacReport.IncludePercentOfP6Summary)
                {
                    showSummaryTab = true;
                }
                #endregion

                int worksheetCounter = -1;
                for (int estimateCounter = 0; estimateCounter < tallyEstimateList.Length; estimateCounter++)
                {
                    CMM.TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateList[estimateCounter];
                    worksheetCounter++;
                    CreateSheet(cmmExcelFile, worksheetCounter, iacReport, tallyEstimateDefinition, masterNielsenCalendarList);
                }

                if (showSummaryTab)
                {
                    for (int estimateCounter = 0; estimateCounter < tallyEstimateList.Length; estimateCounter++)
                    {
                        CMM.TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateList[estimateCounter];

                        worksheetCounter++;
                        CreateSummaryTab(cmmExcelFile, worksheetCounter, iacReport, tallyEstimateDefinition, masterNielsenCalendarList);
                    }
                }




                if (iacReport.ShowChangeLog)
                {
                    worksheetCounter++;
                    CreateSheetChangeLogSheet(cmmExcelFile, worksheetCounter, iacReport);
                }

                worksheetCounter++;
                CreateLegendTab(cmmExcelFile, worksheetCounter);

                worksheetCounter++;
                CreateNotesTab(cmmExcelFile, worksheetCounter);

                cmmExcelFile.Save();


                //let's build the download
                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(iacReport.PersonnelID);

                FileInfo fileInfo = new FileInfo(cmmExcelFile.SaveFileName);
                downloadLog.FileName = fileInfo.Name;
                downloadLog.Update("FileName", downloadLog.FileName);
                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;

                if (iacReport.IHeartTrendTemplateReport)
                {
                    downloadLog.CriticalMassMediaAppID = 257;

                }
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                downloadLog.ReportID = iacReport.IACReportID;
                downloadLog.Update("ReportID", downloadLog.ReportID);
                #endregion

                iacReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                iacReport.Update("PersonnelFileDownloadID", iacReport.PersonnelFileDownloadID);



                iacReport.ProcessSuccessful = true;
            }

            public static void CreateSheet(CMM.CMMExcel cmmExcel, int workSheetCounter, CMM.IACReport iacReport, CMM.TallyEstimateDefinition tallyEstimateDefinition, CMM.NielsenCalendar[] masterNielsenCalendarList)
            {
                int rowIndex = -1;
                int columnIndex = -1;
                int headerRow = -1;
                string tabName = "";
                int maxColumns = 0;

                CMM.IACData.Ethnic[] ethnicList = iacReport.EthnicList;
                CMM.IACData.Gender[] genderList = iacReport.GenderList;
                CMM.TallyDemoStandard[] tallyDemoList = iacReport.TallyDemoList;
                CMM.TallyDayPartStandard tallyDayPartStandard = iacReport.TallyDayPartStandard;
                CMM.Owner[] cmmOwnerList = iacReport.CMMOwnerList;
                CMM.Format[] cmmFormatList = iacReport.CMMFormatList;
                CMM.Station[] cmmStationList = iacReport.CMMStationList;

                //let's filter out the data for the Estimate Definition
                CMM.IACData[] fileDataList = iacReport.IACFileDataList;

                //create the tab name
                tabName = tallyDayPartStandard.PPMNameFromFile + " " + tallyEstimateDefinition.PPMNameFromFile;
                tabName = Functions.cmm_left(tabName, 30);

                //depending if it's the first worksheet or not
                if (workSheetCounter == 0)
                {
                    cmmExcel.UpdateTabName(tabName);
                }
                else
                {
                    cmmExcel.NewWorkSheet(workSheetCounter, tabName);
                }

                //let's se the header row
                headerRow = 0;


                //header row
                #region
                columnIndex = -1;

                /*************************************************************************/
                /*  Write out the Basic Columns (Station, Ownwer, etc *
                /*************************************************************************/
                #region
                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Book", "", 200);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Station", "", 140);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Ethnicity", "", 100);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Format", "", 225);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Owner", "", 250);
                #endregion

                /*************************************************************************/
                //write out the F6, F7, F8, etc
                /*************************************************************************/
                columnIndex = WriteIndividualAgeHeaders(iacReport, cmmExcel, headerRow, columnIndex, genderList);

                /*************************************************************************/
                //write out age headers like M6+, F18-24
                /*************************************************************************/
                if (iacReport.ShowAgeBreakouts)
                {
                    columnIndex = WriteAgeGroupHeaders(iacReport, cmmExcel, headerRow, columnIndex, genderList);
                }



                #endregion
                //end of header

                //get back to even
                rowIndex = headerRow;

                //now write the data
                #region               
                //write the station first
                for (int stationCounter = 0; stationCounter < iacReport.NielsenStationList.Length; stationCounter++)
                {
                    #region
                    CMM.NielsenStation nielsenStation = iacReport.NielsenStationList[stationCounter];
                    CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, nielsenStation.CMMStationID);
                    CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, cmmStation.FormatID);
                    CMM.Owner cmmOwner = CMM.Owner.Find(cmmOwnerList, cmmStation.OwnerID);

                    bool isIHeartMediaStation = false;
                    if (cmmOwner.OwnerID == Globals.OWNER_IHEARTMEDIA)
                    {
                        isIHeartMediaStation = true;
                    }

                    //get a filtered Station Data List (this should now be filtered by Station/Daypart
                    IACData[] filterStationDataList = Array.FindAll(fileDataList, x => x.InternalNielsenStationID == nielsenStation.InternalNielsenStationID);

                    Console.WriteLine("Station: " + nielsenStation.NielsenStationName + " | " + stationCounter + " of " + iacReport.NielsenStationList.Length);
                    int maxColumnIndex = 0;

                    if (!string.IsNullOrEmpty(nielsenStation.NielsenStationName))
                    {
                        //then race
                        for (int raceCounter = 0; raceCounter < ethnicList.Length; raceCounter++)
                        {
                            CMM.IACData.Ethnic ethnicRecord = ethnicList[raceCounter];

                            #region
                            //then books
                            maxColumnIndex = 0;
                            for (int bookCounter = 0; bookCounter < iacReport.NielsenCalenderList.Length; bookCounter++)
                            {
                                #region
                                //variable to track if it's the last book
                                bool isLastBook = false;

                                rowIndex++; //new row
                                columnIndex = -1;
                                NielsenCalendar nielsenCalendar = iacReport.NielsenCalenderList[bookCounter];
                                NielsenCalendar previousNielsenCalendar = CMM.NielsenCalendar.GetPreviousCalendar(nielsenCalendar, masterNielsenCalendarList);

                                IACData[] filterStationCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                IACData[] filterStationPreviousCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == previousNielsenCalendar.NielsenCalendarID);


                                CMM.IACData.ReportData reportData = ComputeAgeBlocksV2(filterStationCalendarDataList, filterStationPreviousCalendarDataList, nielsenCalendar, nielsenStation, ethnicRecord, genderList, tallyEstimateDefinition.TallyEstimateDefinitionID, iacReport.TallyDayPartStandardID, nielsenStation.InternalNielsenStationID, isIHeartMediaStation);

                                ComputePeaks(iacReport, reportData);

                                //see if it's the last book
                                if (bookCounter == (iacReport.NielsenCalenderList.Length - 1))
                                {
                                    isLastBook = true;

                                }

                                //check to see if we want to bold the row 
                                string styleWrite = "";
                                if ((isIHeartMediaStation) && (iacReport.ColorIHeartStations))
                                {
                                    if (isLastBook)
                                    {
                                        styleWrite = "IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE";
                                    }
                                    else
                                    {

                                        styleWrite = "IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE";
                                    }
                                }
                                else
                                {
                                    if (isLastBook)
                                    {
                                        styleWrite = "IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE";
                                    }
                                    else
                                    {
                                        styleWrite = "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE";
                                    }
                                }

                                //write the station/book information
                                #region                            
                                columnIndex++;
                                string bookName = nielsenCalendar.WriteCalendarFullDate();
                                cmmExcel.WriteCellData(rowIndex, columnIndex, bookName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                columnIndex++;
                                string stationName = cmmStation.StationName;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, stationName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, ethnicRecord.EthnicName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmOwner.OwnerName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                #endregion

                                /*************************************************************************/
                                //write all the Age Data
                                //blank columns are shown after each gener
                                /*************************************************************************/
                                #region   
                                for (int sexCounter = 0; sexCounter < genderList.Length; sexCounter++)
                                {
                                    CMM.IACData.Gender genderRecord = genderList[sexCounter];
                                    bool showData = false;

                                    if ((iacReport.ShowMale) && (genderRecord.GenderValue == 1))
                                    {
                                        showData = true;
                                    }

                                    if ((iacReport.ShowFemale) && (genderRecord.GenderValue == 2))
                                    {
                                        showData = true;
                                    }
                                    if (showData)
                                    {
                                        columnIndex = WriteIndividualAgeData(iacReport, cmmExcel, reportData, filterStationCalendarDataList, rowIndex, columnIndex, nielsenCalendar, nielsenStation, ethnicRecord, genderRecord, tallyEstimateDefinition.TallyEstimateDefinitionID, iacReport.TallyDayPartStandardID, isLastBook);

                                        /*************************************************************************/
                                        //write out BLANK column
                                        /*************************************************************************/
                                        columnIndex++;
                                    }
                                }
                                #endregion

                                /*************************************************************************/
                                //write all the Age BREAKOUTS
                                //blank columns are shown after each gener
                                /*************************************************************************/
                                if (iacReport.ShowAgeBreakouts)
                                {
                                    for (int sexCounter = 0; sexCounter < genderList.Length; sexCounter++)
                                    {
                                        CMM.IACData.Gender genderRecord = genderList[sexCounter];

                                        bool showData = false;

                                        if ((iacReport.ShowMale) && (genderRecord.GenderValue == 1))
                                        {
                                            showData = true;
                                        }

                                        if ((iacReport.ShowFemale) && (genderRecord.GenderValue == 2))
                                        {
                                            showData = true;
                                        }

                                        if (showData)
                                        {

                                            columnIndex = WriteAgeBreakoutData(iacReport, cmmExcel, rowIndex, columnIndex, reportData, genderRecord, isLastBook, isIHeartMediaStation);

                                        }
                                    }
                                }
                                #endregion

                                //get the last column index
                                maxColumnIndex = columnIndex;
                            }

                            #endregion

                            rowIndex++;

                        }

                        //black blank line
                        #region

                        for (int blankCounter = 0; blankCounter <= maxColumnIndex; blankCounter++)
                        {
                            cmmExcel.WriteCellData(rowIndex, blankCounter, "", "", "IAC_STYLE_BLANK_BLACK_LINE");
                        }

                        #endregion

                        //blank line
                        rowIndex++;
                    }



                    #endregion
                }
                #endregion

                maxColumns = columnIndex;
                maxColumns++;

                if (iacReport.MakeFilterable)
                {
                    cmmExcel.SetFilter(0, rowIndex + 1, 0, maxColumns);
                }

                if ((iacReport.FreezeHeaderRow) && (iacReport.FreezeStationColumn))
                {
                    cmmExcel.FreezePane(1, 2);
                }

                if ((iacReport.FreezeHeaderRow) && (!iacReport.FreezeStationColumn))
                {
                    cmmExcel.FreezePane(1, 0);
                }

                if ((!iacReport.FreezeHeaderRow) && (iacReport.FreezeStationColumn))
                {
                    cmmExcel.FreezePane(0, 2);
                }

            }
            public static void CreateSummaryTab(CMM.CMMExcel cmmExcel, int workSheetCounter, CMM.IACReport iacReport, CMM.TallyEstimateDefinition tallyEstimateDefinition, CMM.NielsenCalendar[] masterNielsenCalendarList)
            {
                int rowIndex = -1;
                int columnIndex = -1;
                string tabName = "";
                int maxColumns = 0;
                int headerRow = -1;

                //get the market id
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(iacReport.NielsenMarketID);

                //create the tab name
                tabName = "Summary - " + tallyEstimateDefinition.PPMNameFromFile;
                cmmExcel.NewWorkSheet(workSheetCounter, tabName);



                CMM.IACData.Ethnic[] ethnicList = iacReport.EthnicList;
                CMM.IACData.Gender[] genderList = iacReport.GenderList;
                CMM.TallyDemoStandard[] tallyDemoList = iacReport.TallyDemoList;
                CMM.TallyDayPartStandard tallyDayPartStandard = iacReport.TallyDayPartStandard;
                CMM.Owner[] cmmOwnerList = iacReport.CMMOwnerList;
                CMM.Format[] cmmFormatList = iacReport.CMMFormatList;
                CMM.Station[] cmmStationList = iacReport.CMMStationList;

                //let's filter out the data for the Estimate Definition
                CMM.IACData[] fileDataList = iacReport.IACFileDataList;

                //let's se the header row
                headerRow = 3;

                //freez
                cmmExcel.FreezePane((headerRow + 1), 3);

                //header row
                #region
                columnIndex = -1;

                /*************************************************************************/
                /*  Write out the Basic Columns (Station, Ownwer, etc *
                /*************************************************************************/
                #region
                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Book", "", 200);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Station", "", 140);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Ethnicity", "", 85);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Format", "", 225);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(headerRow, columnIndex, "Owner", "", 250);
                #endregion


                /*************************************************************************/
                //Write Age Range Header (like F 10y, M 5y)                               
                /*************************************************************************/
                if (iacReport.IncludeAgeRangeSummary)
                {
                    columnIndex = WritePeakAgeRangeSummaryHeader(iacReport, cmmExcel, headerRow, columnIndex, genderList);

                    /*************************************************************************/
                    //write out BLANK column
                    /*************************************************************************/
                    columnIndex = WriteBlankColumn(cmmExcel, headerRow, columnIndex);
                }
                /*************************************************************************/

                /*************************************************************************/
                //write out % of Threshold Header
                /*************************************************************************/
                if (iacReport.IncludePercentOfP6Summary)
                {
                    columnIndex = WritePercentOfThresholdHeader(iacReport, cmmExcel, headerRow, columnIndex, genderList);

                    /*************************************************************************/
                    //write out BLANK column
                    /*************************************************************************/
                    columnIndex = WriteBlankColumn(cmmExcel, headerRow, columnIndex);
                }
                /*************************************************************************/

                /*************************************************************************/
                //write out SUMMARY HEADER
                /*************************************************************************/
                if (iacReport.IncludeOverallSummary)
                {
                    columnIndex = WriteSummaryHeader(iacReport, cmmExcel, headerRow, columnIndex, genderList);

                    /*************************************************************************/
                    //write out BLANK column
                    /*************************************************************************/
                    columnIndex = WriteBlankColumn(cmmExcel, headerRow, columnIndex);
                }
                /*************************************************************************/

                /*************************************************************************/
                //write out SPLIT HEADER
                /*************************************************************************/
                if (iacReport.IncludeMaleFemaleSplitSummary)
                {
                    columnIndex = WriteSplitHeader(iacReport, cmmExcel, headerRow, columnIndex);

                    /*************************************************************************/
                    //write out BLANK column
                    /*************************************************************************/
                    columnIndex = WriteBlankColumn(cmmExcel, headerRow, columnIndex);
                }
                /*************************************************************************/

                /*************************************************************************/
                //Only if we want the CORE ANGE SUMMARY
                /*************************************************************************/
                if (iacReport.IncludeCoreAgeRangeSummary)
                {


                    /*************************************************************************/
                    //write out SPLIT HEADER
                    /*************************************************************************/
                    columnIndex = WriteCoreAgeHeaders(cmmExcel, headerRow, columnIndex);
                }
                /*************************************************************************/


                #endregion
                //end of header

                //get back to even
                rowIndex = headerRow;

                //now write the data
                #region               
                //write the station first
                for (int stationCounter = 0; stationCounter < iacReport.NielsenStationList.Length; stationCounter++)
                {
                    #region
                    CMM.NielsenStation nielsenStation = iacReport.NielsenStationList[stationCounter];
                    CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, nielsenStation.CMMStationID);
                    CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, cmmStation.FormatID);
                    CMM.Owner cmmOwner = CMM.Owner.Find(cmmOwnerList, cmmStation.OwnerID);

                    bool isIHeartMediaStation = false;
                    if (cmmOwner.OwnerID == Globals.OWNER_IHEARTMEDIA)
                    {
                        isIHeartMediaStation = true;
                    }

                    //get a filtered Station Data List (this should now be filtered by Station/Daypart
                    IACData[] filterStationDataList = Array.FindAll(fileDataList, x => x.InternalNielsenStationID == nielsenStation.InternalNielsenStationID);

                    Console.WriteLine("Summary Station: " + nielsenStation.NielsenStationName + " | " + stationCounter + " of " + iacReport.NielsenStationList.Length);
                    int maxColumnIndex = 0;

                    if (!string.IsNullOrEmpty(nielsenStation.NielsenStationName))
                    {
                        //then race
                        for (int raceCounter = 0; raceCounter < ethnicList.Length; raceCounter++)
                        {
                            CMM.IACData.Ethnic ethnicRecord = ethnicList[raceCounter];

                            #region
                            //then books
                            maxColumnIndex = 0;
                            for (int bookCounter = 0; bookCounter < iacReport.NielsenCalenderList.Length; bookCounter++)
                            {
                                #region
                                //variable to track if it's the last book
                                bool isLastBook = false;

                                rowIndex++; //new row
                                columnIndex = -1;
                                NielsenCalendar nielsenCalendar = iacReport.NielsenCalenderList[bookCounter];
                                NielsenCalendar previousNielsenCalendar = CMM.NielsenCalendar.GetPreviousCalendar(nielsenCalendar, masterNielsenCalendarList);

                                IACData[] filterStationCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                IACData[] filterStationPreviousCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == previousNielsenCalendar.NielsenCalendarID);

                                CMM.IACData.ReportData reportData = ComputeAgeBlocksV2(filterStationCalendarDataList, filterStationPreviousCalendarDataList, nielsenCalendar, nielsenStation, ethnicRecord, genderList, tallyEstimateDefinition.TallyEstimateDefinitionID, iacReport.TallyDayPartStandardID, nielsenStation.InternalNielsenStationID, isIHeartMediaStation);

                                ComputePeaks(iacReport, reportData);

                                //see if it's the last book
                                if (bookCounter == (iacReport.NielsenCalenderList.Length - 1))
                                {
                                    isLastBook = true;

                                }

                                //check to see if we want to bold the row 
                                string styleWrite = "";
                                if (isIHeartMediaStation)
                                {
                                    if (isLastBook)
                                    {
                                        styleWrite = "IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE";
                                    }
                                    else
                                    {

                                        styleWrite = "IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE";
                                    }
                                }
                                else
                                {
                                    if (isLastBook)
                                    {
                                        styleWrite = "IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE";
                                    }
                                    else
                                    {
                                        styleWrite = "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE";
                                    }
                                }

                                //write the station/book information
                                #region                            
                                columnIndex++;
                                string bookName = nielsenCalendar.WriteCalendarFullDate();
                                cmmExcel.WriteCellData(rowIndex, columnIndex, bookName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                columnIndex++;
                                string stationName = cmmStation.StationName;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, stationName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, ethnicRecord.EthnicName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmOwner.OwnerName, "", styleWrite);
                                cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                #endregion

                                /*************************************************************************/
                                /* Percent of P6 Summary Data */
                                /*************************************************************************/
                                if (iacReport.IncludeAgeRangeSummary)
                                {
                                    columnIndex = CMM.IACReport.Excel.WriteAgeRangeData(iacReport, cmmExcel, rowIndex, columnIndex, reportData, 2);
                                    columnIndex = CMM.IACReport.Excel.WriteAgeRangeData(iacReport, cmmExcel, rowIndex, columnIndex, reportData, 1);
                                    columnIndex = CMM.IACReport.Excel.WriteAgeRangeData(iacReport, cmmExcel, rowIndex, columnIndex, reportData, 3);

                                    /*************************************************************************/
                                    //write out BLANK column
                                    /*************************************************************************/
                                    columnIndex = WriteBlankColumn(cmmExcel, rowIndex, columnIndex);
                                }
                                /*************************************************************************/

                                /*************************************************************************/
                                /* Percent of P6 Summary Data */
                                /*************************************************************************/
                                if (iacReport.IncludePercentOfP6Summary)
                                {
                                    for (int genderCounter = 0; genderCounter < iacReport.GenderList.Length; genderCounter++)
                                    {
                                        CMM.IACData.Gender genderOption = iacReport.GenderList[genderCounter];
                                        columnIndex = WritePercentOfP6Data(iacReport, cmmExcel, rowIndex, columnIndex, reportData, genderOption.GenderValue);
                                    }
                                    if (iacReport.GenderList.Length == 2)
                                    {
                                        columnIndex = WritePercentOfP6Data(iacReport, cmmExcel, rowIndex, columnIndex, reportData, 3);
                                    }

                                    /*************************************************************************/
                                    //write out BLANK column
                                    /*************************************************************************/
                                    columnIndex = WriteBlankColumn(cmmExcel, rowIndex, columnIndex);
                                }
                                /*************************************************************************/

                                /*************************************************************************/
                                /* Overall Summaryry Data */
                                /*************************************************************************/
                                if (iacReport.IncludeOverallSummary)
                                {
                                    for (int genderCounter = 0; genderCounter < iacReport.GenderList.Length; genderCounter++)
                                    {
                                        CMM.IACData.Gender genderOption = iacReport.GenderList[genderCounter];

                                        columnIndex = CMM.IACReport.Excel.IACSummaryDataV2(cmmExcel, rowIndex, columnIndex, reportData, genderOption.GenderValue);
                                    }

                                    if (iacReport.GenderList.Length == 2)
                                    {
                                        columnIndex = CMM.IACReport.Excel.IACSummaryDataV2(cmmExcel, rowIndex, columnIndex, reportData, 3);
                                    }
                                    /*************************************************************************/
                                    //write out BLANK column
                                    /*************************************************************************/
                                    columnIndex = WriteBlankColumn(cmmExcel, rowIndex, columnIndex);
                                }

                                /*************************************************************************/
                                //write out SPLIT SUMMARY DATA
                                /*************************************************************************/
                                if (iacReport.IncludeMaleFemaleSplitSummary)
                                {
                                    columnIndex = CMM.IACReport.Excel.IACMFSplitsDataV2(cmmExcel, rowIndex, columnIndex, reportData);

                                    /*************************************************************************/
                                    //write out BLANK column
                                    /*************************************************************************/
                                    columnIndex = WriteBlankColumn(cmmExcel, rowIndex, columnIndex);
                                }
                                /*************************************************************************/

                                /*************************************************************************/
                                //Only if we want the CORE ANGE SUMMARY
                                /*************************************************************************/
                                if (iacReport.IncludeCoreAgeRangeSummary)
                                {
                                    /*************************************************************************/
                                    /*************************************************************************/
                                    columnIndex = CMM.IACReport.Excel.IACCoreAgeDataV2(cmmExcel, rowIndex, columnIndex, reportData);
                                }
                                /*************************************************************************/


                                //get the last column index
                                maxColumnIndex = columnIndex;
                                #endregion

                            }

                            #endregion

                            rowIndex++;

                        }

                        //black blank line
                        #region

                        for (int blankCounter = 0; blankCounter <= maxColumnIndex; blankCounter++)
                        {
                            cmmExcel.WriteCellData(rowIndex, blankCounter, "", "", "IAC_STYLE_BLANK_BLACK_LINE");

                        }

                        #endregion

                        //blank line
                        rowIndex++;
                    }



                    #endregion
                }
                #endregion

                //now write the legend
                rowIndex++;
                rowIndex++;
                columnIndex = 0;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "LEGEND", "", "");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - No Change", "", "IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Positive", "", "IAC_STYLE_IHEART_NORMAL_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Negative", "", "IAC_STYLE_IHEART_NORMAL_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Blank", "", "IAC_STYLE_IHEART_NORMAL_BOOK_BLANK");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - No Change", "", "IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Positve", "", "IAC_STYLE_IHEART_LAST_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Negative", "", "IAC_STYLE_IHEART_LAST_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Blank", "", "IAC_STYLE_IHEART_LAST_BOOK_BLANK");


                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - No Change", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Positve", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Negative", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Blank", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_BLANK");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - No Change", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Positve", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Negative", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Blank", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_BLANK");

            }

            public static void CreateSheetChangeLogSheet(CMM.CMMExcel cmmExcel, int workSheetCounter, CMM.IACReport iacReport)
            {
                int rowIndex = -1;
                int columnIndex = -1;
                string tabName = "";
                int maxColumns = 0;

                //get the market id
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(iacReport.NielsenMarketID);

                //create the tab name
                tabName = "Change Log";
                cmmExcel.NewWorkSheet(workSheetCounter, tabName);

                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();

                //let's split out the number of chance records
                CMM.IACDataChangeLog[] changeLogList = CMM.IACDataChangeLog.ListByMarket(iacReport.NielsenMarketID);

                /*************************************************************************/
                //let's filter out the data that we don't want
                /*************************************************************************/
                #region
                /*************************************************************************/
                //get rid of differences == 0
                /*************************************************************************/
                changeLogList = Array.FindAll(changeLogList, x => x.DifferenceValue != 0);

                /*************************************************************************/
                //day part
                /*************************************************************************/
                changeLogList = Array.FindAll(changeLogList, x => x.TallyDayPartStandardID == iacReport.TallyDayPartStandardID);

                /*************************************************************************/
                //Estimate
                /*************************************************************************/
                if (iacReport.TallyEstimateDefinitionID != 0)
                {
                    changeLogList = Array.FindAll(changeLogList, x => x.TallyEstimateDefinitionID == iacReport.TallyEstimateDefinitionID);
                }

                /*************************************************************************/
                //get rid of females
                /*************************************************************************/
                if (!iacReport.ShowFemale)
                {
                    changeLogList = Array.FindAll(changeLogList, x => x.Gender != 2);
                }

                /*************************************************************************/
                //get rid of MALES
                /*************************************************************************/
                if (!iacReport.ShowMale)
                {
                    changeLogList = Array.FindAll(changeLogList, x => x.Gender != 1);
                }


                /*************************************************************************/
                //Ethnic
                /*************************************************************************/
                for (int counter = 0; counter < changeLogList.Length; counter++)
                {
                    CMM.IACDataChangeLog iacDataChange = changeLogList[counter];
                    iacDataChange.ValidRecord = false;

                    if ((iacReport.EthnicAll) && (iacDataChange.Ethnicity == "A"))
                    {
                        iacDataChange.ValidRecord = true;
                    }

                    if ((iacReport.EthnicBlack) && (iacDataChange.Ethnicity == "B"))
                    {
                        iacDataChange.ValidRecord = true;
                    }

                    if ((iacReport.EthnicHispanic) && (iacDataChange.Ethnicity == "H"))
                    {
                        iacDataChange.ValidRecord = true;
                    }

                    if ((iacReport.EthnicOther) && (iacDataChange.Ethnicity == "O"))
                    {
                        iacDataChange.ValidRecord = true;
                    }
                }
                changeLogList = Array.FindAll(changeLogList, x => x.ValidRecord);


                /*************************************************************************/
                //Station
                /*************************************************************************/
                if (iacReport.StationOptionType != 1)
                {
                    for (int counter = 0; counter < changeLogList.Length; counter++)
                    {
                        CMM.IACDataChangeLog iacDataChange = changeLogList[counter];
                        iacDataChange.ValidRecord = false;

                        for (int stationCounter = 0; stationCounter < iacReport.NielsenStationList.Length; stationCounter++)
                        {
                            CMM.NielsenStation nielsenStation = iacReport.NielsenStationList[stationCounter];

                            if (iacDataChange.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                            {
                                iacDataChange.ValidRecord = true;
                            }
                        }
                    }
                    changeLogList = Array.FindAll(changeLogList, x => x.ValidRecord);
                }


                #endregion


                //first let's add the header rows
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Daypart", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Estimate", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Station", "", 150);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Gender", "", 80);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Ethnic", "", 70);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Age", "", 70);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Original\nValue", "", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "New\nValue", "", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Difference", "", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Data Type", "", 125);

                maxColumns = columnIndex;
                //freez
                cmmExcel.FreezeHeader();


                for (int changeRowCounter = 0; changeRowCounter < changeLogList.Length; changeRowCounter++)
                {
                    CMM.IACDataChangeLog changeLog = changeLogList[changeRowCounter];
                    columnIndex = -1;

                    CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, changeLog.InternalNielsenStationID);
                    CMM.TallyDayPartStandard dayPart = CMM.TallyDayPartStandard.Find(dayPartList, changeLog.TallyDayPartStandardID);
                    CMM.TallyEstimateDefinition estimate = CMM.TallyEstimateDefinition.Find(estimateList, changeLog.TallyEstimateDefinitionID);
                    //CMM.IACData.Gender gender = CMM.IACData.Gender.get
                    string dataType = "";
                    string genderName = "";

                    switch (changeLog.DataType)
                    {
                        case IACData.IAC_DATA_TYPE_ORIGINAL:
                            dataType = "Original";
                            break;
                        case IACData.IAC_DATA_TYPE_RECONCILED:
                            dataType = "Reconciled";
                            break;
                        case IACData.IAC_DATA_TYPE_NEW_DEMO:
                            dataType = "New Demo";
                            break;
                    }
                    switch (changeLog.Gender)
                    {
                        case 1:
                            genderName = "Male";
                            break;
                        case 2:
                            genderName = "Female";
                            break;
                    }
                    rowIndex++;
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dayPart.PPMNameFromFile);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, estimate.PPMNameFromFile);
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, nielsenStation.NielsenStationName);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, genderName);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, changeLog.Ethnicity);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, changeLog.Age);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, changeLog.PreviousValue);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, changeLog.NewValue);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, changeLog.DifferenceValue);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, dataType);

                }



                cmmExcel.SetFilter(0, changeLogList.Length, 0, (maxColumns + 1));

            }

            public static void CreateLegendTab(CMM.CMMExcel cmmExcel, int workSheetCounter)
            {
                //create the tab name
                string tabName = "Legend";
                cmmExcel.NewWorkSheet(workSheetCounter, tabName);

                int rowIndex = -1;
                int columnIndex = 0;

                //now write the legend
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "LEGEND", "", "");
                cmmExcel.CellWidth(300);

                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - No Change", "", "IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Positive", "", "IAC_STYLE_IHEART_NORMAL_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Negative", "", "IAC_STYLE_IHEART_NORMAL_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM - Blank", "", "IAC_STYLE_IHEART_NORMAL_BOOK_BLANK");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - No Change", "", "IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Positve", "", "IAC_STYLE_IHEART_LAST_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Negative", "", "IAC_STYLE_IHEART_LAST_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "iHM Last Book - Blank", "", "IAC_STYLE_IHEART_LAST_BOOK_BLANK");


                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - No Change", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Positve", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Negative", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Book - Blank", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_BLANK");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - No Change", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Positve", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_POSITIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Negative", "", "IAC_STYLE_NON_IHEART_LAST_BOOK_NEGATIVE");
                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Non-iHM Last Book - Blank", "", "IAC_STYLE_NON_IHEART_NORMAL_BOOK_BLANK");

            }
            public static void CreateNotesTab(CMM.CMMExcel cmmExcel, int workSheetCounter)
            {
                //create the tab name
                string tabName = "Notes";
                cmmExcel.NewWorkSheet(workSheetCounter, tabName);

                int rowIndex = -1;
                int columnIndex = 0;

                //now write the legend
                rowIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "NOTES", "", 1300);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                rowIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "Owner and Format information is from CMM Internal Systems");


            }


            #endregion
            /*************************************************************************************/

            /*************************************************************************************/
            /* BUILD STANDARD EXCELE */
            /*************************************************************************************/
            #region

            public static void CreateFlatFileExcel(IACReport iacReport)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IACReport.CriticalMassMediaAppID);
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(iacReport.NielsenMarketID);

                //let's get easier to use variables based on the report variables already fillder 
                CMM.IACData[] fileDataList = iacReport.IACFileDataList;
                CMM.NielsenCalendar[] masterNielsenCalendarList = NielsenCalendar.List(0); //get all calendars

                CMM.NielsenStation[] nielseStationList = iacReport.NielsenStationList;
                CMM.Station[] cmmStationList = iacReport.CMMStationList;
                CMM.TallyEstimateDefinition[] tallyEstimateList = iacReport.TallyEstimateDefintionList;
                CMM.TallyDayPartStandard tallyDayPart = iacReport.TallyDayPartStandard;

                //create folder path and make sure it exists
                #region
                string folderPath = Globals.ClientSaveAsPath() + iacReport.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                //get the report folder
                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                //get the report folder id
                //get full file name
                string reportName = "Dions New IAC Report Version 2 - FlAT FILE";
                reportName += "_" + Functions.DateTimeStamp();
                reportName = Functions.CleanFileName(reportName) + ".xlsx";

                string fullPath = folderPath + reportName;

                //remove the file if already exists
                CMM.Functions.FileRemove(fullPath);
                #endregion

                //create reference to excel file
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullPath, false, 1);

                int worksheetCounter = -1;
                worksheetCounter++;
                CreateFlatFileSheet(cmmExcelFile, worksheetCounter, iacReport, tallyEstimateList, masterNielsenCalendarList);


                cmmExcelFile.Save();


                //let's build the download
                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(iacReport.PersonnelID);

                FileInfo fileInfo = new FileInfo(cmmExcelFile.SaveFileName);
                downloadLog.FileName = fileInfo.Name;
                downloadLog.Update("FileName", downloadLog.FileName);

                downloadLog.CriticalMassMediaAppID = cmmApp.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);
                downloadLog.ReportID = iacReport.IACReportID;
                downloadLog.Update("ReportID", downloadLog.ReportID);
                #endregion

                iacReport.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                iacReport.Update("PersonnelFileDownloadID", iacReport.PersonnelFileDownloadID);



                iacReport.ProcessSuccessful = true;
            }

            public static void CreateFlatFileSheet(CMM.CMMExcel cmmExcel, int workSheetCounter, CMM.IACReport iacReport, CMM.TallyEstimateDefinition[] tallyEstimateDefinitionList, CMM.NielsenCalendar[] masterNielsenCalendarList)
            {
                int rowIndex = -1;
                int columnIndex = -1;
                string tabName = "";

                CMM.IACData.Ethnic[] ethnicList = iacReport.EthnicList;
                CMM.IACData.Gender[] genderList = iacReport.GenderList;
                CMM.TallyDemoStandard[] tallyDemoList = iacReport.TallyDemoList;
                CMM.TallyDayPartStandard tallyDayPartStandard = iacReport.TallyDayPartStandard;
                CMM.Owner[] cmmOwnerList = iacReport.CMMOwnerList;
                CMM.Format[] cmmFormatList = iacReport.CMMFormatList;
                CMM.Station[] cmmStationList = iacReport.CMMStationList;

                //let's filter out the data for the Estimate Definition
                CMM.IACData[] fileDataList = iacReport.IACFileDataList;

                //for flat file--only full book
                iacReport.NielsenCalenderList = Array.FindAll(iacReport.NielsenCalenderList, x => x.BookWeek == 99);

                //create the tab name
                tabName = tallyDayPartStandard.PPMNameFromFile;
                tabName = Functions.cmm_left(tabName, 30);
                cmmExcel.UpdateTabName(tabName);

                //let's se the header row
                rowIndex = -1;
                columnIndex = -1;

                /*************************************************************************/
                /*  Write out the Basic Columns (Station, Ownwer, etc *
                /*************************************************************************/
                #region
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Book", "", 200);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Estimate", "", 125);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Station", "", 125);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Format", "", 175);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Owner", "", 300);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Gender", "", 65);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Age", "", 50);

                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Ethnic", "", 75);


                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "Value", "", 75);
                #endregion

                /*************************************************************************/
                //now write the data
                /*************************************************************************/
                #region               
                //write the station first

                string styleWrite = "";
                bool isIHeartMediaStation = false;

                for (int stationCounter = 0; stationCounter < iacReport.NielsenStationList.Length; stationCounter++)
                {

                    CMM.NielsenStation nielsenStation = iacReport.NielsenStationList[stationCounter];
                    CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, nielsenStation.CMMStationID);
                    CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, cmmStation.FormatID);
                    CMM.Owner cmmOwner = CMM.Owner.Find(cmmOwnerList, cmmStation.OwnerID);

                    if (!string.IsNullOrEmpty(nielsenStation.NielsenStationName))
                    {
                        Console.WriteLine("Station: " + nielsenStation.NielsenStationName + " | " + stationCounter + " of " + iacReport.NielsenStationList.Length);

                        //get a filtered Station Data List (this should now be filtered by Station/Daypart
                        IACData[] filterStationDataList = Array.FindAll(fileDataList, x => x.InternalNielsenStationID == nielsenStation.InternalNielsenStationID);

                        //check to see if we want to bold the row 
                        for (int estimateCounter = 0; estimateCounter < tallyEstimateDefinitionList.Length; estimateCounter++)
                        {
                            CMM.TallyEstimateDefinition tallyEstimateDefinition = tallyEstimateDefinitionList[estimateCounter];
                            string estimateName = tallyEstimateDefinition.PPMNameFromFile;

                            for (int genderCounter = 0; genderCounter < iacReport.GenderList.Length; genderCounter++)
                            {
                                CMM.IACData.Gender genderRecord = iacReport.GenderList[genderCounter];

                                for (int ageCounter = iacReport.LowAge; ageCounter <= iacReport.HighAge; ageCounter++)
                                {

                                    for (int raceCounter = 0; raceCounter < ethnicList.Length; raceCounter++)
                                    {
                                        CMM.IACData.Ethnic ethnicRecord = ethnicList[raceCounter];


                                        //then books
                                        for (int bookCounter = 0; bookCounter < iacReport.NielsenCalenderList.Length; bookCounter++)
                                        {

                                            rowIndex++; //new row
                                            columnIndex = -1;
                                            NielsenCalendar nielsenCalendar = iacReport.NielsenCalenderList[bookCounter];
                                            NielsenCalendar previousNielsenCalendar = CMM.NielsenCalendar.GetPreviousCalendar(nielsenCalendar, masterNielsenCalendarList);

                                            IACData[] filterStationCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                            IACData[] filterStationPreviousCalendarDataList = Array.FindAll(filterStationDataList, x => x.NielsenCalendarID == previousNielsenCalendar.NielsenCalendarID);

                                            CMM.IACData.ReportData reportData = ComputeAgeBlocksV2(filterStationCalendarDataList, filterStationPreviousCalendarDataList, nielsenCalendar, nielsenStation, ethnicRecord, genderList, tallyEstimateDefinition.TallyEstimateDefinitionID, iacReport.TallyDayPartStandardID, nielsenStation.InternalNielsenStationID, isIHeartMediaStation);

                                            //write the station/book information
                                            #region                            
                                            columnIndex++;
                                            string bookName = nielsenCalendar.WriteCalendarFullDate();
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, bookName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, estimateName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            string stationName = cmmStation.StationName;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, stationName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, cmmFormat.FormatName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, cmmOwner.OwnerName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, genderRecord.GenderName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, ageCounter, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "left");

                                            columnIndex++;
                                            cmmExcel.WriteCellData(rowIndex, columnIndex, ethnicRecord.EthnicName, "", styleWrite);
                                            cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                                            #endregion

                                            CMM.IACData.ReportData.ReportAgeData[] reportDataList = reportData.AgeCellData;
                                            CMM.IACData.ReportData.ReportAgeData reportAgeData = CMM.IACData.ReportData.ReportAgeData.FindRecord(reportDataList, ageCounter, genderRecord.GenderValue);

                                            columnIndex++;
                                            if (reportAgeData.CurrentEstimateValue >= 0)
                                            {
                                                cmmExcel.WriteCellData(rowIndex, columnIndex, reportAgeData.CurrentEstimateValue, "", "");
                                            }
                                            else

                                            {
                                                cmmExcel.WriteCellData(rowIndex, columnIndex, "", "", "");
                                            }

                                        }
                                    }
                                }




                            }
                        }
                    }
                }

                #endregion
                #endregion
            }


            /*************************************************************************************/
            /* Write HEADERS */
            /*************************************************************************************/
            #region
            public static int WriteIndividualAgeHeaders(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnStart, CMM.IACData.Gender[] genderList)
            {
                int columnIndex = columnStart;
                int demoLowAge = iacReport.LowAge;
                int demoHighAge = iacReport.HighAge;

                for (int genderCounter = 0; genderCounter < genderList.Length; genderCounter++)
                {
                    CMM.IACData.Gender genderRecord = genderList[genderCounter];

                    bool showData = false;

                    if ((iacReport.ShowMale) && (genderRecord.GenderValue == 1))
                    {
                        showData = true;
                    }

                    if ((iacReport.ShowFemale) && (genderRecord.GenderValue == 2))
                    {
                        showData = true;
                    }

                    if (showData)
                    {
                        string sexValue = genderRecord.GenderAbbreviation;
                        for (int ageCounter = demoLowAge; ageCounter <= demoHighAge; ageCounter++)
                        {
                            #region                    
                            //build the column name.  For 75 or over add the "+"
                            string columnName = genderRecord.GenderAbbreviation + ageCounter;
                            if (ageCounter == 75)
                            {
                                columnName = columnName + "+";
                            }

                            //write out the column
                            columnIndex++;
                            cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, columnName, "", 75);
                            cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                            cmmExcel.SetCellWidth(rowIndex, columnIndex, 85);
                            #endregion
                        }

                        //write out blank column
                        columnIndex++;
                    }


                }

                return columnIndex;
            }
            public static int WriteAgeGroupHeaders(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnIndex, CMM.IACData.Gender[] genderList)
            {

                for (int genderCounter = 0; genderCounter < genderList.Length; genderCounter++)
                {
                    CMM.IACData.Gender genderRecord = genderList[genderCounter];
                    string sexValue = genderRecord.GenderAbbreviation;

                    int cellWidth = 100;


                    bool showData = false;

                    if ((iacReport.ShowMale) && (genderRecord.GenderValue == 1))
                    {
                        showData = true;
                    }

                    if ((iacReport.ShowFemale) && (genderRecord.GenderValue == 2))
                    {
                        showData = true;
                    }

                    if (showData)
                    {

                        string writeValue = sexValue + "6+";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "12+";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "12-17";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "18-24";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "25-34";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "35-34";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "45-54";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "18-34";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "18-49";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "25-54";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        writeValue = sexValue + "35-64";
                        columnIndex++;
                        cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, writeValue, "", cellWidth);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    }
                }


                return columnIndex;
            }
            public static int WritePeakAgeRangeSummaryHeader(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnStart, CMM.IACData.Gender[] genderList)
            {
                int columnIndex = columnStart;
                int numMergeColumns = 0;
                rowIndex = rowIndex - 2;
                string thresholdHeader = iacReport.ThresholdValue + "%";

                switch (iacReport.GenderOptionType)
                {
                    case 1:
                    case 2:
                        numMergeColumns = 9;
                        break;
                    case 3:
                    case 4:
                        numMergeColumns = genderList.Length * 3;
                        break;
                }
                //WRITE OUT THE MERGE COLUMN
                #region   
                columnIndex++;
                cmmExcel.MergeColumnData(rowIndex, columnIndex, numMergeColumns, "Age Ranges", "", "IAC_STYLE_WHITE_DARKGRAY_TEXT_CENTER_BOLD");
                #endregion

                //write out the GENDER COLUMN
                #region
                rowIndex++; //move to next row
                columnIndex = columnStart; //start back at the first column
                string sexValue = "";
                for (int counter = 0; counter < genderList.Length; counter++)
                {
                    CMM.IACData.Gender genderRecord = genderList[counter];
                    sexValue = genderRecord.GenderAbbreviation;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");


                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                }

                if ((iacReport.GenderOptionType != 3) && (iacReport.GenderOptionType != 4))
                {

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");


                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    #endregion
                }

                rowIndex++; //increment again and this shoudl be the header row

                //return 
                return columnIndex;
            }
            public static int WritePercentOfThresholdHeader(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnStart, CMM.IACData.Gender[] genderList)
            {
                int columnIndex = columnStart;
                rowIndex = rowIndex - 2; //move up to rows from the header row
                int numMergeColumns = 9;
                string sexValue = "";
                string thresholdHeader = iacReport.ThresholdValue + "%";

                switch (iacReport.GenderOptionType)
                {
                    case 1:
                    case 2:
                        numMergeColumns = 9;
                        break;
                    case 3:
                    case 4:
                        numMergeColumns = iacReport.GenderList.Length * 3;
                        break;

                }
                //Write out the MERGE COLUMN
                #region
                columnIndex++;
                cmmExcel.MergeColumnData(rowIndex, columnIndex, numMergeColumns, "% of P6+", "", "IAC_STYLE_WHITE_DARKGRAY_TEXT_CENTER_BOLD");
                #endregion

                //write out the GENDER COLUMNS
                #region
                rowIndex++;
                columnIndex = columnStart;
                for (int counter = 0; counter < genderList.Length; counter++)
                {
                    CMM.IACData.Gender genderRecord = genderList[counter];
                    sexValue = genderRecord.GenderAbbreviation;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);

                }

                if (genderList.Length == 2)
                {
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);


                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER");
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 75);
                }
                #endregion

                return columnIndex;
            }
            public static int WriteSummaryHeader(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnStart, CMM.IACData.Gender[] genderList)
            {
                int columnIndex = columnStart;
                rowIndex = rowIndex - 2; //minus two from the master header row
                int mergeColumns = 9;
                string sexValue = "";
                string thresholdHeader = iacReport.ThresholdValue + "%";

                switch (iacReport.GenderOptionType)
                {
                    case 1:
                    case 2:
                        mergeColumns = 9;
                        break;
                    case 3:
                    case 4:
                        mergeColumns = 3;
                        break;
                }
                //Write MERGE COLUMN
                #region
                columnIndex++;
                cmmExcel.MergeColumnData(rowIndex, columnIndex, mergeColumns, "Summary", "", "IAC_STYLE_WHITE_DARKBLUE_TEXT_CENTER_BOLD");
                #endregion

                //write out the GENDER COLUMN
                #region
                rowIndex++;
                columnIndex = columnStart;
                for (int counter = 0; counter < genderList.Length; counter++)
                {
                    IACData.Gender genderRecord = genderList[counter];
                    sexValue = genderRecord.GenderAbbreviation;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, sexValue, "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                }

                if (mergeColumns == 9)
                {
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, "P", "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    cmmExcel.WriteCellData(rowIndex + 1, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER");
                    cmmExcel.SetCellWidth(rowIndex + 1, columnIndex, 120);
                    cmmExcel.CellAlignment(rowIndex + 1, columnIndex, "center");
                }
                #endregion

                //return the last column
                return columnIndex;
            }
            public static int WriteSplitHeader(CMM.IACReport iacReport, CMM.CMMExcel cmmExcel, int rowIndex, int columnStart)
            {
                int columnIndex = columnStart;
                rowIndex = rowIndex - 2; //minus 2 from the header row
                int mergeColumns = 4;
                string thresholdHeader = iacReport.ThresholdValue + "%";

                //write the merge
                #region
                columnIndex++;
                cmmExcel.MergeColumnData(rowIndex, columnIndex, mergeColumns, "M/F Splits", "", "IAC_STYLE_WHITE_DARKGREEN_TEXT_CENTER_BOLD");
                #endregion

                //write out the blank row
                #region
                rowIndex++;

                columnIndex = columnStart;
                columnIndex++;

                cmmExcel.MergeColumnData(rowIndex, columnIndex, mergeColumns, "", "", "IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                #endregion

                //write option ROW
                #region
                columnIndex = columnStart;
                rowIndex++; //should be header row

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "10y", "", "IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "5y", "", "IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, thresholdHeader, "", "IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "6+", "", "IAC_STYLE_BLACK_GREEN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 150);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //return the last column
                return columnIndex;
            }
            public static int WriteCoreAgeHeaders(CMM.CMMExcel cmmExcel, int rowIndex, int columnStart)
            {
                int columnIndex = columnStart;
                rowIndex = rowIndex - 2;
                int mergeColumns = 8;

                //WRITE MERGE COLUMN
                #region
                columnIndex++;
                cmmExcel.MergeColumnData(rowIndex, columnIndex, mergeColumns, "Core Age Range as % of Std Demo Bracket", "", "IAC_STYLE_WHITE_DARKBROWN_TEXT_CENTER_BOLD");
                #endregion

                //WRITE AGE RANGE COLUMNS
                #region
                rowIndex++;
                columnIndex = columnStart;
                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "18-34", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "18-49", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "25-54", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "35-64", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "18-34", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "18-49", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "25-54", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "35-64", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //WRITE Options 10y
                #region
                columnIndex = columnStart;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "10y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, "5y", "", "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER");
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 100);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //return the last column
                return columnIndex;
            }
            #endregion
            /*************************************************************************************/

            /*************************************************************************************/
            /* BLANK COLUMN */
            /*************************************************************************************/
            #region
            public static int WriteBlankColumn(CMM.CMMExcel cmmExcel, int rowIndex, int columnIndex)
            {
                //write out the column
                columnIndex++;
                cmmExcel.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10);
                cmmExcel.SetCellWidth(rowIndex, columnIndex, 10);

                return columnIndex;
            }
            #endregion
            /*************************************************************************************/

            /*************************************************************************************/
            /* Write Data */
            /*************************************************************************************/
            #region
            public static CMM.IACData.ReportData ComputeAgeBlocksV2(CMM.IACData[] dataList, CMM.IACData[] previousDataList, NielsenCalendar nielsenCalendar, NielsenStation nielsenStation, CMM.IACData.Ethnic ethnicRecord, CMM.IACData.Gender[] genderList, int tallyDefinitionEstimateID, int tallyDayPartID, int internalNielsenStationID, bool isIHeartMediaStation)
            {
                CMM.IACData.ReportData reportData = new IACData.ReportData();
                reportData.isIHeartMediaStation = isIHeartMediaStation;
                reportData.InternalNielsenStationID = internalNielsenStationID;

                reportData.AgeCellData = CMM.IACData.ReportData.ReportAgeData.InitializeReportData(12, 75, genderList);

                for (int counter = 0; counter < reportData.AgeCellData.Length; counter++)
                {
                    CMM.IACData.ReportData.ReportAgeData ageData = reportData.AgeCellData[counter];

                    #region
                    IACData findData = IACData.Find(dataList, nielsenStation.InternalNielsenStationID, ageData.Gender, ethnicRecord.EthnicValue, ageData.Age, tallyDefinitionEstimateID, tallyDayPartID);
                    int dataType = 0;
                    int estimateValue = findData.GetValue(ageData.Gender, ethnicRecord.EthnicValue, tallyDefinitionEstimateID, ref dataType);

                    //get the previous data
                    IACData findPreviousData = IACData.Find(previousDataList, nielsenStation.InternalNielsenStationID, ageData.Gender, ethnicRecord.EthnicValue, ageData.Age, tallyDefinitionEstimateID, tallyDayPartID);
                    int previousDataType = 0;
                    int previousEstimateValue = findPreviousData.GetValue(ageData.Gender, ethnicRecord.EthnicValue, tallyDefinitionEstimateID, ref previousDataType);

                    ageData.CurrentEstimateValue = estimateValue;
                    ageData.PreviousEstimateValue = previousEstimateValue;
                    ageData.DataType = dataType;

                    #endregion
                }


                //now let's do the groups
                reportData.Female6Plus = ComputeAgeBlocks(reportData.AgeCellData, 2, 6, 99);
                reportData.Male6Plus = ComputeAgeBlocks(reportData.AgeCellData, 1, 6, 99);
                reportData.Persons6Plus = reportData.Female6Plus + reportData.Male6Plus;

                reportData.Female12Plus = ComputeAgeBlocks(reportData.AgeCellData, 2, 12, 99);
                reportData.Male12Plus = ComputeAgeBlocks(reportData.AgeCellData, 1, 12, 99);
                reportData.Persons12Plus = reportData.Female12Plus + reportData.Male12Plus;

                reportData.Female1217 = ComputeAgeBlocks(reportData.AgeCellData, 2, 12, 17);
                reportData.Male1217 = ComputeAgeBlocks(reportData.AgeCellData, 1, 12, 17);
                reportData.Persons1217 = reportData.Female1217 + reportData.Male1217;

                reportData.Female1824 = ComputeAgeBlocks(reportData.AgeCellData, 2, 18, 24);
                reportData.Male1824 = ComputeAgeBlocks(reportData.AgeCellData, 1, 18, 24);
                reportData.Persons1824 = reportData.Female1824 + reportData.Male1824;

                reportData.Female3544 = ComputeAgeBlocks(reportData.AgeCellData, 2, 35, 44);
                reportData.Male3544 = ComputeAgeBlocks(reportData.AgeCellData, 1, 35, 44);
                reportData.Persons3544 = reportData.Female3544 + reportData.Male3544;

                reportData.Female2534 = ComputeAgeBlocks(reportData.AgeCellData, 2, 25, 34);
                reportData.Male2534 = ComputeAgeBlocks(reportData.AgeCellData, 1, 25, 34);
                reportData.Persons2534 = reportData.Female2534 + reportData.Male2534;

                reportData.Female1834 = ComputeAgeBlocks(reportData.AgeCellData, 2, 18, 34);
                reportData.Male1834 = ComputeAgeBlocks(reportData.AgeCellData, 1, 18, 34);
                reportData.Persons1834 = reportData.Female1834 + reportData.Male1834;

                reportData.Female1849 = ComputeAgeBlocks(reportData.AgeCellData, 2, 18, 49);
                reportData.Male1849 = ComputeAgeBlocks(reportData.AgeCellData, 1, 18, 49);
                reportData.Persons1849 = reportData.Female1849 + reportData.Male1849;

                reportData.Female2554 = ComputeAgeBlocks(reportData.AgeCellData, 2, 25, 54);
                reportData.Male2554 = ComputeAgeBlocks(reportData.AgeCellData, 1, 25, 54);
                reportData.Persons2554 = reportData.Female2554 + reportData.Male2554;

                reportData.Female3564 = ComputeAgeBlocks(reportData.AgeCellData, 2, 35, 64);
                reportData.Male3564 = ComputeAgeBlocks(reportData.AgeCellData, 1, 35, 64);
                reportData.Persons3564 = reportData.Female3564 + reportData.Male3564;

                reportData.Female4554 = ComputeAgeBlocks(reportData.AgeCellData, 2, 45, 54);
                reportData.Male4554 = ComputeAgeBlocks(reportData.AgeCellData, 1, 45, 54);
                reportData.Persons4554 = reportData.Female4554 + reportData.Male4554;

                //compute 10 year peaks









                return reportData;
            }
            public static int ComputeAgeBlocks(CMM.IACData.ReportData.ReportAgeData[] reportAgeDataList, int gender, int lowAge, int highAge)
            {
                int estimateValue = 0;

                CMM.IACData.ReportData.ReportAgeData[] filteredData = Array.FindAll(reportAgeDataList, x => x.Gender == gender);
                estimateValue = ComputeAgeBlocks(filteredData, lowAge, highAge);
                return estimateValue;
            }
            public static int ComputeAgeBlocks(CMM.IACData.ReportData.ReportAgeData[] reportAgeDataList, int lowAge, int highAge)
            {
                int estimateValue = 0;

                for (int ageCounter = lowAge; ageCounter <= highAge; ageCounter++)
                {
                    for (int dataCounter = 0; dataCounter < reportAgeDataList.Length; dataCounter++)
                    {
                        CMM.IACData.ReportData.ReportAgeData ageData = reportAgeDataList[dataCounter];
                        if (ageData.Age == ageCounter)
                        {
                            if (ageData.CurrentEstimateValue >= 0)
                            {
                                estimateValue += ageData.CurrentEstimateValue;
                            }
                        }
                    }
                }

                return estimateValue;
            }

            public static void ComputePeaks(CMM.IACReport iacReport, CMM.IACData.ReportData reportData)
            {
                CMM.IACData.ReportData.ReportAgeData[] filteredAgeDataList = null;

                //int totalP6 = reportData.Persons6Plus;
                // int totalM6 = reportData.Male6Plus;
                // int totalF6 = reportData.Female6Plus;

                int lowAgeRange = iacReport.LowAge;
                int highRange = iacReport.HighAge;
                double thresholdPercent = Functions.cmm_divide(iacReport.ThresholdValue, 100);

                double percentValue = 0;
                double thresholdValue = 0;
                bool continueThresholdCheck = true;
                int rangeEstimateValue = 0;
                int maleRangeEstimateValue = 0;
                int femaleRangeEstimateValue = 0;
                int peakLowAge = 0;
                int peakHighAge = 0;
                int peakHighValue = 0;

                double male6PlusThresholdValue = 0;
                double female6PlusThresholdValue = 0;
                double person6PlusThresholdValue = 0;
                int startAge = 0;
                int ageRange = 0;
                int lowAgeThresholdPercent = 0;
                int highAgeThresholdPercent = 0;
                int totalEstimateValueThresholdPercent = 0;

                try
                {

                    /*******************************************************************************************/
                    //Build Age Rang %
                    /*******************************************************************************************/
                    #region
                    for (int sexCounter = 1; sexCounter <= 3; sexCounter++)
                    {
                        #region
                        //initialize files
                        peakLowAge = 0;
                        peakHighAge = 0;
                        peakHighValue = 0;
                        rangeEstimateValue = 0;
                        filteredAgeDataList = Array.FindAll(reportData.AgeCellData, x => x.Age > 0);

                        switch (sexCounter)
                        {
                            #region
                            case 1:
                                filteredAgeDataList = Array.FindAll(filteredAgeDataList, x => x.Gender == sexCounter);
                                thresholdValue = thresholdPercent * reportData.Male6Plus;
                                male6PlusThresholdValue = thresholdValue;
                                break;
                            case 2:
                                filteredAgeDataList = Array.FindAll(filteredAgeDataList, x => x.Gender == sexCounter);
                                thresholdValue = thresholdPercent * reportData.Female6Plus;
                                female6PlusThresholdValue = thresholdValue;
                                break;
                            case 3:
                                thresholdValue = thresholdPercent * reportData.Persons6Plus;
                                person6PlusThresholdValue = thresholdValue;
                                break;
                                #endregion
                        }

                        //Do the 10YearPeak
                        #region
                        for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                        {
                            int maxAge = ageCounter + 9; //this gets the 10 year range
                            rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, ageCounter, maxAge);

                            //if this range estimate is > then the current peack value
                            //then reset everything
                            if ((rangeEstimateValue > peakHighValue) && (rangeEstimateValue != 0))
                            {
                                peakLowAge = ageCounter;
                                peakHighAge = maxAge;
                                peakHighValue = rangeEstimateValue;
                            }
                        }

                        //only if we have a peak age
                        if (peakHighAge > 0)
                        {
                            switch (sexCounter)
                            {
                                case 1: //male
                                    reportData.Male10yrPeakLowAge = peakLowAge;
                                    reportData.Male10yrPeakHighAge = peakHighAge;
                                    reportData.Male10yrPeakValue = peakHighValue;
                                    reportData.Male10yrPeakRange = "M" + reportData.Male10yrPeakLowAge + "-" + reportData.Male10yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Male10yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Male10yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 2: //Female
                                    reportData.Female10yrPeakLowAge = peakLowAge;
                                    reportData.Female10yrPeakHighAge = peakHighAge;
                                    reportData.Female10yrPeakValue = peakHighValue;
                                    reportData.Female10yrPeakRange = "F" + reportData.Female10yrPeakLowAge + "-" + reportData.Female10yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Female10yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Female10yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 3: //Persons
                                    reportData.Persons10yrPeakLowAge = peakLowAge;
                                    reportData.Persons10yrPeakHighAge = peakHighAge;
                                    reportData.Persons10yrPeakValue = peakHighValue;
                                    reportData.Persons10yrPeakRange = "P" + reportData.Persons10yrPeakLowAge + "-" + reportData.Persons10yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Persons10yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Persons10yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;

                            }


                        }
                        #endregion

                        //Do the 5YearPeak
                        #region
                        peakLowAge = 0;
                        peakHighAge = 0;
                        peakHighValue = 0;
                        rangeEstimateValue = 0;

                        for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                        {
                            int maxAge = ageCounter + 4; //this gets the 5 year range
                            rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, ageCounter, maxAge);

                            //if this range estimate is > then the current peack value
                            //then reset everything
                            if (rangeEstimateValue > peakHighValue)
                            {
                                peakLowAge = ageCounter;
                                peakHighAge = maxAge;
                                peakHighValue = rangeEstimateValue;
                            }
                        }
                        //only if we have a peak age
                        if (peakHighAge > 0)
                        {
                            switch (sexCounter)
                            {
                                case 1: //male
                                    reportData.Male5yrPeakLowAge = peakLowAge;
                                    reportData.Male5yrPeakHighAge = peakHighAge;
                                    reportData.Male5yrPeakValue = peakHighValue;
                                    reportData.Male5yrPeakRange = "M" + reportData.Male5yrPeakLowAge + "-" + reportData.Male5yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Male5yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Male5yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 2: //Female
                                    reportData.Female5yrPeakLowAge = peakLowAge;
                                    reportData.Female5yrPeakHighAge = peakHighAge;
                                    reportData.Female5yrPeakValue = peakHighValue;
                                    reportData.Female5yrPeakRange = "F" + reportData.Female5yrPeakLowAge + "-" + reportData.Female5yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Female5yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Female5yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 3: //Persons
                                    reportData.Persons5yrPeakLowAge = peakLowAge;
                                    reportData.Persons5yrPeakHighAge = peakHighAge;
                                    reportData.Persons5yrPeakValue = peakHighValue;
                                    reportData.Persons5yrPeakRange = "P" + reportData.Persons5yrPeakLowAge + "-" + reportData.Persons5yrPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.Persons5yrPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.Persons5yrPercentOf6Plus = percentValue.ToString() + "%";
                                    break;

                            }


                        }
                        #endregion

                        //do theThreshold
                        #region
                        startAge = 0;
                        ageRange = 0;
                        lowAgeThresholdPercent = 0;
                        highAgeThresholdPercent = 0;
                        totalEstimateValueThresholdPercent = 0;
                        continueThresholdCheck = true;
                        rangeEstimateValue = 0;

                        //we want to get the first age that has some data (not X data)
                        for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                        {
                            #region
                            //find the range for each age
                            rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, ageCounter, ageCounter);

                            //find the starting age
                            if (rangeEstimateValue >= 0)
                            {
                                startAge = ageCounter;
                                break;
                            }
                            #endregion
                        }

                        //get a total value from START AGE to 75
                        rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, startAge, 75);
                        if (rangeEstimateValue < thresholdValue)
                        {
                            //if the total estimate value < than the threshold, then we can't find the Threshold %
                            continueThresholdCheck = false;
                        }

                        //if we still want to continue the threshold check
                        if (continueThresholdCheck)
                        {
                            for (int mainAgeCounter = startAge; mainAgeCounter <= 75; mainAgeCounter++)
                            {
                                for (int ageCounter = mainAgeCounter; ageCounter <= 75; ageCounter++)
                                {
                                    //now we will get the full range of until we find the the FIRST threshhold
                                    //exampel M18, M18-19, M18-20

                                    int checkStartAge = mainAgeCounter;
                                    int checkEndAge = ageCounter;
                                    rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, checkStartAge, checkEndAge);
                                    if (rangeEstimateValue > thresholdValue)
                                    {
                                        int tempAgeRange = checkEndAge - checkStartAge;

                                        if ((tempAgeRange < ageRange) || (ageRange == 0))
                                        {

                                            lowAgeThresholdPercent = checkStartAge;
                                            highAgeThresholdPercent = checkEndAge;
                                            ageRange = checkEndAge - checkStartAge;
                                            totalEstimateValueThresholdPercent = rangeEstimateValue;
                                        }
                                    }
                                }
                            }

                        }
                        #endregion

                        if (totalEstimateValueThresholdPercent > 0)
                        {
                            switch (sexCounter)
                            {
                                case 1: //male
                                    reportData.MaleThresholdPercentPeakLowAge = lowAgeThresholdPercent;
                                    reportData.MaleThresholdPercentPeakHighAge = highAgeThresholdPercent;
                                    reportData.MaleThresholdPercentPeakValue = totalEstimateValueThresholdPercent;
                                    reportData.MaleThresholdPercentPeakRange = "M" + reportData.MaleThresholdPercentPeakLowAge + "-" + reportData.MaleThresholdPercentPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.MaleThresholdPercentPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.MaleThresholdPercentPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 2: //Female
                                    reportData.FemaleThresholdPercentPeakLowAge = lowAgeThresholdPercent;
                                    reportData.FemaleThresholdPercentPeakHighAge = highAgeThresholdPercent;
                                    reportData.FemaleThresholdPercentPeakValue = totalEstimateValueThresholdPercent;
                                    reportData.FemaleThresholdPercentPeakRange = "F" + reportData.FemaleThresholdPercentPeakLowAge + "-" + reportData.FemaleThresholdPercentPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.FemaleThresholdPercentPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.FemaleThresholdPercentPercentOf6Plus = percentValue.ToString() + "%";
                                    break;
                                case 3: //Persons
                                    reportData.PersonsThresholdPercentPeakLowAge = lowAgeThresholdPercent;
                                    reportData.PersonsThresholdPercentPeakHighAge = highAgeThresholdPercent;
                                    reportData.PersonsThresholdPercentPeakValue = totalEstimateValueThresholdPercent;
                                    reportData.PersonsThresholdPercentPeakRange = "P" + reportData.PersonsThresholdPercentPeakLowAge + "-" + reportData.PersonsThresholdPercentPeakHighAge;

                                    //compute the percent
                                    percentValue = Functions.cmm_divide(reportData.PersonsThresholdPercentPeakValue, reportData.Persons6Plus);
                                    percentValue = percentValue * 100;
                                    percentValue = Functions.cmm_round(percentValue);
                                    reportData.PersonThresholdPercentPercentOf6Plus = percentValue.ToString() + "%";
                                    break;

                            }


                        }


                        #endregion
                    }
                    #endregion
                    /*******************************************************************************************/
                    /*******************************************************************************************/

                    /*******************************************************************************************/
                    //now build the summary
                    /*******************************************************************************************/
                    #region
                    if (!string.IsNullOrEmpty(reportData.Male10yrPercentOf6Plus))
                    {
                        reportData.Male10yrSummary = reportData.Male10yrPeakRange + " (" + reportData.Male10yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.Male5yrPercentOf6Plus))
                    {
                        reportData.Male5yrSummary = reportData.Male5yrPeakRange + " (" + reportData.Male5yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.MaleThresholdPercentPercentOf6Plus))
                    {
                        reportData.MaleThresholdPercentSummary = reportData.MaleThresholdPercentPeakRange + " (" + reportData.MaleThresholdPercentPercentOf6Plus + ")";
                    }

                    if (!string.IsNullOrEmpty(reportData.Female10yrPercentOf6Plus))
                    {
                        reportData.Female10yrSummary = reportData.Female10yrPeakRange + " (" + reportData.Female10yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.Female5yrPercentOf6Plus))
                    {
                        reportData.Female5yrSummary = reportData.Female5yrPeakRange + " (" + reportData.Female5yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.FemaleThresholdPercentPercentOf6Plus))
                    {
                        reportData.FemaleThresholdPercentSummary = reportData.FemaleThresholdPercentPeakRange + " (" + reportData.FemaleThresholdPercentPercentOf6Plus + ")";
                    }

                    if (!string.IsNullOrEmpty(reportData.Persons10yrPercentOf6Plus))
                    {
                        reportData.Persons10yrSummary = reportData.Persons10yrPeakRange + " (" + reportData.Persons10yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.Persons5yrPercentOf6Plus))
                    {
                        reportData.Persons5yrSummary = reportData.Persons5yrPeakRange + " (" + reportData.Persons5yrPercentOf6Plus + ")";
                    }
                    if (!string.IsNullOrEmpty(reportData.PersonThresholdPercentPercentOf6Plus))
                    {
                        reportData.PersonsThresholdPercentSummary = reportData.PersonsThresholdPercentPeakRange + " (" + reportData.PersonThresholdPercentPercentOf6Plus + ")";
                    }
                    #endregion
                    /*******************************************************************************************/
                    /*******************************************************************************************/

                    /*******************************************************************************************/
                    //now build the M/F Splits
                    /*******************************************************************************************/
                    #region
                    //Do the 10YearPeak
                    #region
                    filteredAgeDataList = Array.FindAll(reportData.AgeCellData, x => x.Age > 0);
                    peakHighValue = 0;
                    double malePercentage = 0;
                    double femalePercentage = 0;

                    for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                    {
                        int maxAge = ageCounter + 9; //this gets the 10 year range
                        maleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, ageCounter, maxAge);
                        femaleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, ageCounter, maxAge);

                        //combine
                        rangeEstimateValue = maleRangeEstimateValue + femaleRangeEstimateValue;


                        //if this range estimate is > then the current peack value
                        //then reset everything
                        if ((rangeEstimateValue > peakHighValue) && (rangeEstimateValue != 0))
                        {
                            peakLowAge = ageCounter;
                            peakHighAge = maxAge;
                            peakHighValue = rangeEstimateValue;

                            malePercentage = Functions.cmm_divide(maleRangeEstimateValue, rangeEstimateValue);
                            femalePercentage = Functions.cmm_divide(femaleRangeEstimateValue, rangeEstimateValue);

                        }
                    }

                    //only if we have a peak age
                    if (peakHighAge > 0)
                    {
                        int malePercent = Functions.cmm_cint(malePercentage * 100);
                        int femalePercent = Functions.cmm_cint(femalePercentage * 100);
                        reportData.MaleFemale10yrSplit = "M " + malePercent + "% / F " + femalePercent + "%";


                    }
                    #endregion

                    //Do the 5YearPeak
                    #region
                    filteredAgeDataList = Array.FindAll(reportData.AgeCellData, x => x.Age > 0);
                    peakHighValue = 0;
                    malePercentage = 0;
                    femalePercentage = 0;

                    for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                    {
                        int maxAge = ageCounter + 5; //this gets the 5 year range
                        maleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, ageCounter, maxAge);
                        femaleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, ageCounter, maxAge);

                        //combine
                        rangeEstimateValue = maleRangeEstimateValue + femaleRangeEstimateValue;

                        //if this range estimate is > then the current peack value
                        //then reset everything
                        if ((rangeEstimateValue > peakHighValue) && (rangeEstimateValue != 0))
                        {
                            peakLowAge = ageCounter;
                            peakHighAge = maxAge;
                            peakHighValue = rangeEstimateValue;

                            malePercentage = Functions.cmm_divide(maleRangeEstimateValue, rangeEstimateValue);
                            femalePercentage = Functions.cmm_divide(femaleRangeEstimateValue, rangeEstimateValue);

                        }
                    }

                    //only if we have a peak age
                    if (peakHighAge > 0)
                    {
                        int malePercent = Functions.cmm_cint(malePercentage * 100);
                        int femalePercent = Functions.cmm_cint(femalePercentage * 100);
                        reportData.MaleFemale5yrSplit = "M " + malePercent + "% / F " + femalePercent + "%";


                    }
                    #endregion

                    //Do the 6+
                    #region
                    filteredAgeDataList = Array.FindAll(reportData.AgeCellData, x => x.Age > 0);
                    peakHighValue = 0;
                    malePercentage = 0;
                    femalePercentage = 0;

                    maleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, 6, 75);
                    femaleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, 6, 75);

                    //combine
                    rangeEstimateValue = maleRangeEstimateValue + femaleRangeEstimateValue;

                    //if this range estimate is > then the current peack value
                    //then reset everything
                    if (rangeEstimateValue != 0)
                    {

                        malePercentage = Functions.cmm_divide(maleRangeEstimateValue, rangeEstimateValue);
                        femalePercentage = Functions.cmm_divide(femaleRangeEstimateValue, rangeEstimateValue);

                        int malePercent = Functions.cmm_cint(malePercentage * 100);
                        int femalePercent = Functions.cmm_cint(femalePercentage * 100);
                        reportData.Persons6PlusSplit = "M " + malePercent + "% / F " + femalePercent + "%";


                    }
                    #endregion

                    //Do the Threshold % - dionx
                    #region
                    filteredAgeDataList = Array.FindAll(reportData.AgeCellData, x => x.Age > 0);

                    peakHighValue = 0;
                    malePercentage = 0;
                    femalePercentage = 0;
                    startAge = 0;
                    totalEstimateValueThresholdPercent = 0;
                    ageRange = 0;
                    int maleEstimateValue = 0;
                    int femaleEstimateValue = 0;

                    //Get Plus 6 Values and create ThreshouldValue
                    double personsP6PlusRangeThresholdValue = reportData.Persons6Plus * thresholdPercent;


                    //we want to get the first age that has some data (not X data for both Male/Female)
                    for (int ageCounter = lowAgeRange; ageCounter <= highRange; ageCounter++)
                    {
                        #region
                        //find the range for each age
                        maleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, ageCounter, ageCounter);
                        femaleRangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, ageCounter, ageCounter);

                        //find the starting age
                        if ((maleRangeEstimateValue >= 0) || (femaleRangeEstimateValue > 0))
                        {
                            startAge = ageCounter;
                            break;
                        }

                        #endregion
                    }


                    //get a total value from START AGE to 75
                    continueThresholdCheck = true;
                    rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, startAge, 75);
                    if (rangeEstimateValue < personsP6PlusRangeThresholdValue)
                    {
                        //if the total estimate value < than the threshold, then we can't find the 
                        //Threshold %
                        continueThresholdCheck = false;
                    }

                    //if we still want to continue the threshold check
                    if ((continueThresholdCheck) && (startAge > 0))
                    {

                        for (int mainAgeCounter = startAge; mainAgeCounter <= 75; mainAgeCounter++)
                        {
                            for (int ageCounter = mainAgeCounter; ageCounter <= 75; ageCounter++)
                            {
                                //now we will get the full range of until we find the the FIRST threshhold
                                //exampel M18, M18-19, M18-20

                                int checkStartAge = mainAgeCounter;
                                int checkEndAge = ageCounter;
                                rangeEstimateValue = ComputeAgeBlocks(filteredAgeDataList, checkStartAge, checkEndAge);
                                if (rangeEstimateValue > thresholdValue)
                                {
                                    int tempAgeRange = checkEndAge - checkStartAge;

                                    if ((tempAgeRange < ageRange) || (ageRange == 0))
                                    {

                                        lowAgeThresholdPercent = checkStartAge;
                                        highAgeThresholdPercent = checkEndAge;
                                        ageRange = checkEndAge - checkStartAge;
                                        totalEstimateValueThresholdPercent = rangeEstimateValue;

                                        maleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, checkStartAge, checkEndAge);
                                        femaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, checkStartAge, checkEndAge);


                                    }
                                }
                            }
                        }

                    }

                    if (totalEstimateValueThresholdPercent > 0)
                    {
                        double maleValue = Functions.cmm_divide(maleEstimateValue, totalEstimateValueThresholdPercent);
                        maleValue = maleValue * 100;
                        maleValue = Functions.cmm_round(maleValue);

                        double femaleValue = Functions.cmm_divide(femaleEstimateValue, totalEstimateValueThresholdPercent);
                        femaleValue = femaleValue * 100;
                        femaleValue = Functions.cmm_round(femaleValue);

                        reportData.MaleFemaleThresholdPercentSplit = "M " + maleValue + "% / F " + femaleValue + "%";



                    }

                    #endregion
                    #endregion
                    /*******************************************************************************************/
                    /*******************************************************************************************/

                    /*******************************************************************************************/
                    //Build AGE CORE
                    /*******************************************************************************************/
                    #region
                    //get the age values
                    #region
                    double range1834MaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, 18, 34);
                    double range1834FemaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, 18, 34);
                    double range1834PersonsEstimateValue = range1834MaleEstimateValue + range1834FemaleEstimateValue;

                    double range1849MaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, 18, 49);
                    double range1849FemaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, 18, 49);
                    double range1849PersonsEstimateValue = range1849MaleEstimateValue + range1849FemaleEstimateValue;

                    double range2554MaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, 25, 54);
                    double range2554FemaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, 25, 54);
                    double range2554PersonsEstimateValue = range2554MaleEstimateValue + range2554FemaleEstimateValue;

                    double range3564MaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 1, 35, 64);
                    double range3564FemaleEstimateValue = ComputeAgeBlocks(filteredAgeDataList, 2, 35, 64);
                    double range3564PersonsEstimateValue = range3564MaleEstimateValue + range3564FemaleEstimateValue;
                    #endregion

                    //10yr Peaks
                    /*******************************************************************************************/
                    #region
                    double ageCore1834_10yrPercentage = Functions.cmm_divide(reportData.Persons10yrPeakValue, range1834PersonsEstimateValue);
                    double ageCore1849_10yrPercentage = Functions.cmm_divide(reportData.Persons10yrPeakValue, range1849PersonsEstimateValue);
                    double ageCore2554_10yrPercentage = Functions.cmm_divide(reportData.Persons10yrPeakValue, range2554PersonsEstimateValue);
                    double ageCore3564_10yrPercentage = Functions.cmm_divide(reportData.Persons10yrPeakValue, range3564PersonsEstimateValue);


                    //only update the field if they values are above ZERO
                    if (ageCore1834_10yrPercentage != 0)
                    {
                        reportData.Persons10yr1834CoreRange = Functions.cmm_cint(ageCore1834_10yrPercentage * 100) + "%";
                    }

                    if (ageCore1849_10yrPercentage != 0)
                    {
                        reportData.Persons10yr1849CoreRange = Functions.cmm_cint(ageCore1849_10yrPercentage * 100) + "%";
                    }

                    if (ageCore2554_10yrPercentage != 0)
                    {
                        reportData.Persons10yr2554CoreRange = Functions.cmm_cint(ageCore2554_10yrPercentage * 100) + "%";
                    }

                    if (ageCore3564_10yrPercentage != 0)
                    {
                        reportData.Persons10yr3564CoreRange = Functions.cmm_cint(ageCore3564_10yrPercentage * 100) + "%";
                    }

                    #endregion
                    /*******************************************************************************************/

                    //5yr Peaks
                    /*******************************************************************************************/
                    #region
                    double ageCore1834_5yrPercentage = Functions.cmm_divide(reportData.Persons5yrPeakValue, range1834PersonsEstimateValue);
                    double ageCore1849_5yrPercentage = Functions.cmm_divide(reportData.Persons5yrPeakValue, range1849PersonsEstimateValue);
                    double ageCore2554_5yrPercentage = Functions.cmm_divide(reportData.Persons5yrPeakValue, range2554PersonsEstimateValue);
                    double ageCore3564_5yrPercentage = Functions.cmm_divide(reportData.Persons5yrPeakValue, range3564PersonsEstimateValue);

                    if (ageCore1834_5yrPercentage != 0)
                    {
                        reportData.Persons5yr1834CoreRange = Functions.cmm_cint(ageCore1834_5yrPercentage * 100) + "%";
                    }

                    if (ageCore1849_5yrPercentage != 0)
                    {
                        reportData.Persons5yr1849CoreRange = Functions.cmm_cint(ageCore1849_5yrPercentage * 100) + "%";
                    }

                    if (ageCore2554_5yrPercentage != 0)
                    {
                        reportData.Persons5yr2554CoreRange = Functions.cmm_cint(ageCore2554_5yrPercentage * 100) + "%";
                    }

                    if (ageCore3564_5yrPercentage != 0)
                    {
                        reportData.Persons5yr3564CoreRange = Functions.cmm_cint(ageCore3564_5yrPercentage * 100) + "%";
                    }
                    #endregion
                    /*******************************************************************************************/

                    #endregion
                    /*******************************************************************************************/
                    /*******************************************************************************************/




                }
                catch (Exception)
                {

                }
            }

            public static int WriteIndividualAgeData(CMM.IACReport iacReport, CMM.CMMExcel cmmExcelFile, CMM.IACData.ReportData reportData, CMM.IACData[] dataList, int rowIndex, int columnStart, NielsenCalendar nielsenCalendar, NielsenStation nielsenStation, CMM.IACData.Ethnic ethnicRecord, CMM.IACData.Gender genderRecord, int tallyDefinitionEstimateID, int tallyDayPartID, bool isLastBook)
            {
                int lowAge = iacReport.LowAge;
                int highAge = iacReport.HighAge;
                int columnCounter = columnStart;
                CMM.IACData.ReportData.ReportAgeData[] reportDataList = reportData.AgeCellData;
                string styleName = "";

                for (int ageCounter = lowAge; ageCounter <= highAge; ageCounter++)
                {

                    //get a reference to the record
                    CMM.IACData.ReportData.ReportAgeData reportAgeData = CMM.IACData.ReportData.ReportAgeData.FindRecord(reportDataList, ageCounter, genderRecord.GenderValue);


                    //get the style for this data
                    bool writeData = false;
                    styleName = GetStyleNameIndividualAge(iacReport, reportData, reportAgeData, isLastBook, ref writeData);

                    columnCounter++;
                    if (reportAgeData.CurrentEstimateValue > 0)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnCounter, reportAgeData.CurrentEstimateValue, "", styleName);
                        cmmExcelFile.CellAlignment(rowIndex, columnCounter, "center");
                    }

                    if (reportAgeData.CurrentEstimateValue == 0)
                    {
                        if (isLastBook)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnCounter, "", "", styleName);
                        }
                    }

                    if (reportAgeData.CurrentEstimateValue < 0)
                    {
                        if (isLastBook)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnCounter, "", "", styleName);
                        }
                    }

                }

                return columnCounter;
            }
            public static int WriteAgeBreakoutData(CMM.IACReport iacReport, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData, CMM.IACData.Gender genderRecord, bool isLastBook, bool isIHeartMediaStation)
            {
                int columnCounter = columnStart;
                string styleName = "";
                string writeValue = "";


                //6+
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male6Plus.ToString();
                        break;
                    case 2:
                        writeValue = reportData.Female6Plus.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons6Plus.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //12+
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male12Plus.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female12Plus.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons12Plus.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //12-17
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male1217.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female1217.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons1217.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //18-24
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male1824.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female1824.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons1824.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //25-34
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male2534.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female2534.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons2534.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //35-44
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male3544.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female3544.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons3544.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //45-54
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male4554.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female4554.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons4554.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //18-34
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male1834.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female1834.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons1834.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //18-49
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male1849.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female1849.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons1849.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //25-54
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male2554.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female2554.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons2554.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                //35-64
                #region
                switch (genderRecord.GenderValue)
                {
                    case 1:
                        writeValue = reportData.Male3564.ToString();
                        break; ;
                    case 2:
                        writeValue = reportData.Female3564.ToString();
                        break;
                    case 3:
                        writeValue = reportData.Persons3564.ToString();
                        break;
                }
                columnCounter++;
                WriteIACBreakData(iacReport, cmmExcelFile, rowIndex, columnCounter, writeValue, styleName, isLastBook, isIHeartMediaStation);

                #endregion

                return columnCounter;
            }
            public static void WriteIACBreakData(CMM.IACReport iacReport, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, string writeValue, string styleName, bool isLastBook, bool isHeartMedia)
            {
                if ((isHeartMedia) && (iacReport.ColorIHeartStations))
                {
                    if (isLastBook)
                    {
                        styleName = "IAC_STYLE_IHEART_LAST_BOOK_NO_CHANGE";
                    }
                    else
                    {
                        styleName = "IAC_STYLE_IHEART_NORMAL_BOOK_NO_CHANGE";
                    }
                }
                else
                {
                    if (isLastBook)
                    {
                        styleName = "IAC_STYLE_NON_IHEART_LAST_BOOK_NO_CHANGE";
                    }
                    else
                    {
                        styleName = "IAC_STYLE_NON_IHEART_NORMAL_BOOK_NO_CHANGE";
                    }
                }


                if ((writeValue == "X") || (writeValue == "0"))
                {
                    if (isLastBook)
                    {
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", styleName);
                    }
                }
                else
                {
                    int numberValue = Functions.cmm_cint(writeValue);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, numberValue, "", styleName);
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                }


            }
            public static int WriteAgeRangeData(CMM.IACReport iacReport, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData, int genderValue)
            {
                int columnCounter = columnStart;
                string writeValue = "";
                string styleName = "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER";
                int columnIndex = columnStart;

                //figure out if we don't want to show certain columns
                #region
                // male and only show female only don't do anything
                if ((genderValue == 1) && (iacReport.GenderOptionType == 4))
                {
                    return columnCounter;
                }

                // female and only show male only - don't do anything
                if ((genderValue == 2) && (iacReport.GenderOptionType == 3))
                {
                    return columnCounter;
                }

                // persons
                if (genderValue == 3)
                {
                    if ((iacReport.GenderOptionType == 3) || (iacReport.GenderOptionType == 4))
                    {
                        return columnCounter;
                    }
                }
                #endregion

                //10 Year Peak Range
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.Male10yrPeakRange;
                        break;
                    case 2:
                        writeValue = reportData.Female10yrPeakRange;
                        break;
                    case 3:
                        writeValue = reportData.Persons10yrPeakRange;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //5 Year Peak Range
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.Male5yrPeakRange;
                        break;
                    case 2:
                        writeValue = reportData.Female5yrPeakRange;
                        break;
                    case 3:
                        writeValue = reportData.Persons5yrPeakRange;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Threshold % Peak Range
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.MaleThresholdPercentPeakRange;
                        break;
                    case 2:
                        writeValue = reportData.FemaleThresholdPercentPeakRange;
                        break;
                    case 3:
                        writeValue = reportData.PersonsThresholdPercentPeakRange;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion


                return columnIndex;

            }
            public static int WritePercentOfP6Data(CMM.IACReport iacReport, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData, int genderValue)
            {
                int columnCounter = columnStart;
                string styleName = "IAC_STYLE_BLACK_LIGHTGRAY_TEXT_CENTER";
                string writeValue = "";


                int columnIndex = columnStart;

                //% of P6+ - 10yr
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.Male10yrPercentOf6Plus;
                        break;
                    case 2:
                        writeValue = reportData.Female10yrPercentOf6Plus;
                        break;
                    case 3:
                        writeValue = reportData.Persons10yrPercentOf6Plus;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //% of P6+ - 5yr
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.Male5yrPercentOf6Plus;
                        break;
                    case 2:
                        writeValue = reportData.Female5yrPercentOf6Plus;
                        break;
                    case 3:
                        writeValue = reportData.Persons5yrPercentOf6Plus;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //% of P6+ - Threshold %
                #region
                switch (genderValue)
                {
                    case 1:
                        writeValue = reportData.MaleThresholdPercentPercentOf6Plus;
                        break;
                    case 2:
                        writeValue = reportData.FemaleThresholdPercentPercentOf6Plus;
                        break;
                    case 3:
                        writeValue = reportData.PersonThresholdPercentPercentOf6Plus;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion




                return columnIndex;
            }
            public static int IACSummaryDataV2(CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData, int genderValue)
            {
                int columnCounter = columnStart;
                string styleName = "IAC_STYLE_BLACK_LIGHTBLUE_TEXT_CENTER";
                string writeCellValue = "";
                int columnIndex = columnStart;

                //10 Year Summary
                #region
                switch (genderValue)
                {
                    case 1:
                        writeCellValue = reportData.Male10yrSummary;
                        break;
                    case 2:
                        writeCellValue = reportData.Female10yrSummary;
                        break;
                    case 3:
                        writeCellValue = reportData.Persons10yrSummary;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeCellValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion


                //5 Year Summary
                #region
                switch (genderValue)
                {
                    case 1:
                        writeCellValue = reportData.Male5yrSummary;
                        break;
                    case 2:
                        writeCellValue = reportData.Female5yrSummary;
                        break;
                    case 3:
                        writeCellValue = reportData.Persons5yrSummary;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeCellValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Threshold %  Summary
                #region
                switch (genderValue)
                {
                    case 1:
                        writeCellValue = reportData.MaleThresholdPercentSummary;
                        break;
                    case 2:
                        writeCellValue = reportData.FemaleThresholdPercentSummary;
                        break;
                    case 3:
                        writeCellValue = reportData.PersonsThresholdPercentSummary;
                        break;
                }
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeCellValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //return the last column
                return columnIndex;
            }
            public static int IACMFSplitsDataV2(CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData)
            {
                int columnCounter = columnStart;
                string styleName = "IAC_STYLE_BLACK_GREEN_TEXT_CENTER";

                string writeValue = "";


                //this is the age range section

                int columnIndex = columnStart;

                //10 Year Split
                #region
                writeValue = reportData.MaleFemale10yrSplit;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //5 Year Split
                #region
                writeValue = reportData.MaleFemale5yrSplit;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Threshold Year Split
                #region
                writeValue = reportData.MaleFemaleThresholdPercentSplit;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //6+ Split
                #region
                writeValue = reportData.Persons6PlusSplit;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //return the last column
                return columnIndex;
            }
            public static int IACCoreAgeDataV2(CMM.CMMExcel cmmExcelFile, int rowIndex, int columnStart, CMM.IACData.ReportData reportData)
            {
                int columnCounter = columnStart;
                string styleName = "IAC_STYLE_BLACK_LIGHTBROWN_TEXT_CENTER";
                string writeValue = "";
                int columnIndex = columnStart;

                //Core Age 18-34 10yr
                #region
                writeValue = reportData.Persons10yr1834CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 18-49 10yr
                #region
                writeValue = reportData.Persons10yr1849CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 25-54 10yr
                #region
                writeValue = reportData.Persons10yr2554CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 35-64 10yr
                #region
                writeValue = reportData.Persons10yr3564CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion


                //Core Age 18-34 5yr
                #region
                writeValue = reportData.Persons5yr1834CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 18-49 5yr
                #region
                writeValue = reportData.Persons5yr1849CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 25-54 5yr
                #region
                writeValue = reportData.Persons5yr2554CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion

                //Core Age 35-64 5yr
                #region
                writeValue = reportData.Persons5yr3564CoreRange;
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeValue, "", styleName);
                cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");
                #endregion








                //return the last column
                return columnIndex;
            }
            #endregion
            /*************************************************************************************/

            /*************************************************************************************/
            /* Style Name */
            /*************************************************************************************/
            public static string GetStyleNameIndividualAge(CMM.IACReport iacReport, CMM.IACData.ReportData reportData, CMM.IACData.ReportData.ReportAgeData reportAgeData, bool isLastBook, ref bool writeData)
            {
                reportData.SetMasterData(reportAgeData.Gender);
                int currentEstimateValue = reportAgeData.CurrentEstimateValue;
                int previousEstimateValue = reportAgeData.PreviousEstimateValue;
                bool isIHeartMedia = reportData.isIHeartMediaStation;
                int ageValue = reportAgeData.Age;
                string styleName = "IAC_STYLE_RED_NONE_CENTER_BOLD";

                const int NO_CHANGE = 1;
                const int POSITIVE_CHANGE = 2;
                const int NEGATIVE_CHANGE = 3;

                int changeStatus = NO_CHANGE;

                writeData = true;

                /*************************************************************************************/
                //we want to check if this age is between the 10yr/5yr age ranges
                /*************************************************************************************/
                #region
                bool within10Year = false;
                bool within5Year = false;
                bool foundStyle = false;

                if ((ageValue >= reportData.Master10yrPeakLowAge) & (ageValue <= reportData.Master10yrPeakHighAge))
                {
                    within10Year = true;
                }

                if ((ageValue >= reportData.Master5yrPeakLowAge) & (ageValue <= reportData.Master5yrPeakHighAge))
                {
                    within5Year = true;
                }
                #endregion
                /*************************************************************************************/

                /*************************************************************************************/
                //so we are going to build the IAC STYLE NAME
                /*************************************************************************************/
                #region
                styleName = "IAC_STYLE";

                if ((isIHeartMedia) && (iacReport.ColorIHeartStations))
                {
                    styleName += "_IHEART";
                }
                else
                {
                    styleName += "_NON_IHEART";
                }

                if (isLastBook)
                {
                    styleName += "_LAST_BOOK";
                }
                else
                {
                    styleName += "_NORMAL_BOOK";
                }
                #endregion

                /*************************************************************************************/
                //if we have a value <=, then we don't want to really print it unless
                //it's the last book
                /*************************************************************************************/
                #region            
                if (currentEstimateValue <= 0)
                {
                    //DEFAULT STYLE (font and background same color)
                    //styleName = "IAC_STYLE_WHITE_WHITE_CENTER";


                    //if it's with 5 and 10 we still want to color it, just don't show anything
                    if ((within10Year) || (within5Year))
                    {
                        writeData = true;
                        if ((within10Year) && (within5Year))
                        {
                            if ((iacReport.Color10yrRange) || (iacReport.Color5yrRange))
                            {
                                styleName += "_10YR_5YR_BLANK";
                                foundStyle = true;
                            }
                            else
                            {
                                styleName += "_NO_CHANGE";
                                foundStyle = true;
                            }
                        }

                        //only 10 year
                        if ((within10Year) && (!within5Year))
                        {
                            if (iacReport.Color10yrRange)
                            {
                                styleName += "_10YR_BLANK";
                                foundStyle = true;
                            }
                            else
                            {
                                styleName += "_NO_CHANGE";
                                foundStyle = true;
                            }
                        }
                        //only 5 year
                        if ((!within10Year) && (within5Year))
                        {
                            if (iacReport.Color5yrRange)
                            {
                                styleName += "_5YR_BLANK";
                                foundStyle = true;
                            }
                            else
                            {
                                styleName += "_NO_CHANGE";
                                foundStyle = true;
                            }
                        }
                    }
                    else
                    {
                        styleName += "_BLANK";
                        foundStyle = true;
                    }

                    return styleName;


                }
                #endregion
                /*************************************************************************************/

                /*************************************************************************************/
                //If make it here we have some legit value.
                //figure out if the same or differnet from last time
                /*************************************************************************************/
                //we only need to check if the previous value existed
                //otherwise there will be no change
                //if current value <0, that was taken care of above
                if (previousEstimateValue >= 0)
                {
                    int estimateDifference = currentEstimateValue - previousEstimateValue;

                    if (estimateDifference > 0)
                    {
                        changeStatus = POSITIVE_CHANGE;
                    }

                    if (estimateDifference < 0)
                    {
                        changeStatus = NEGATIVE_CHANGE;
                    }

                    if (estimateDifference == 0)
                    {
                        changeStatus = NO_CHANGE;
                    }
                }

                //if both are false, then write normal
                #region
                if ((!within10Year) && (!within5Year))
                {
                    switch (changeStatus)
                    {
                        case NO_CHANGE:
                            styleName += "_NO_CHANGE";
                            foundStyle = true;
                            break;
                        case POSITIVE_CHANGE:
                            styleName += "_POSITIVE";
                            foundStyle = true;
                            break;
                        case NEGATIVE_CHANGE:
                            styleName += "_NEGATIVE";
                            foundStyle = true;
                            break;
                    }
                    return styleName;
                }
                #endregion

                //if both ar true
                if ((within10Year) && (within5Year))
                {
                    writeData = true;
                    if ((iacReport.Color10yrRange) || (iacReport.Color5yrRange))
                    {
                        switch (changeStatus)
                        {
                            case NO_CHANGE:
                                styleName += "_10YR_5YR_NO_CHANGE";
                                foundStyle = true;
                                break;
                            case POSITIVE_CHANGE:
                                styleName += "_10YR_5YR_POSITIVE";
                                foundStyle = true;
                                break;
                            case NEGATIVE_CHANGE:
                                styleName += "_10YR_5YR_NEGATIVE";
                                foundStyle = true;
                                break;
                        }
                    }
                    else
                    {
                        styleName += "_NO_CHANGE";
                        foundStyle = true;
                    }

                    //if both are true, then fill and color
                    return styleName;
                }

                //if only 10 year
                if ((within10Year) && (!within5Year))
                {
                    writeData = true;
                    if (iacReport.Color10yrRange)
                    {
                        switch (changeStatus)
                        {
                            case NO_CHANGE:
                                styleName += "_10YR_NO_CHANGE";
                                foundStyle = true;
                                break;
                            case POSITIVE_CHANGE:
                                styleName += "_10YR_POSITIVE";
                                foundStyle = true;
                                break;
                            case NEGATIVE_CHANGE:
                                styleName += "_10YR_NEGATIVE";
                                foundStyle = true;
                                break;
                        }
                    }
                    else
                    {
                        styleName += "_NO_CHANGE";
                        foundStyle = true;
                    }

                    //if both are true, then fill and color
                    return styleName;
                }

                //only 5 year
                if ((!within10Year) & (within5Year))
                {
                    writeData = true;

                    if (iacReport.Color5yrRange)
                    {
                        switch (changeStatus)
                        {
                            case NO_CHANGE:
                                styleName += "_5YR_NO_CHANGE";
                                foundStyle = true;
                                break;
                            case POSITIVE_CHANGE:
                                styleName += "_5YR_POSITIVE";
                                foundStyle = true;
                                break;
                            case NEGATIVE_CHANGE:
                                styleName += "_5YR_NEGATIVE";
                                foundStyle = true;
                                break;
                        }
                    }
                    else
                    {
                        styleName += "_NO_CHANGE";
                        foundStyle = true;
                    }

                    //if both are true, then fill and color
                    return styleName;
                }

                return styleName;
            }




        }

        /*************************************************************************/
        /*************************************************************************************/
        /*************************************************************************/
        public class Connect
        {
            //permissions
            #region
            public static bool Access(Personnel personnel)
            {

                //if they have global access the have access to everything
                if ((personnel.GlobalAccess) || (personnel.IACReportAllAccess))
                {
                    return true;
                }



                //otherwise they have don't have aaccess
                return false;
            }

            public static Station[] FullStationList()
            {
                //this gets all the available stations that have a report
                string localFunction = "GSelector.FullStationList";

                Station[] stationList = null;
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "IACReport_Process";
                    data.AddParam("@Type", "iac-full-station-list");
                    dt = data.GetData(true, localFunction);
                    stationList = new Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        stationList[counter] = new Station();
                        stationList[counter].LoadRecord(row);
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
                return stationList;
            }
          
            public static NielsenMarket[] NielsenMarketList()
            {                
                //this gets all the available stations that have a report
                string localFunction = "IACReport.NielsenMarketList";

                NielsenMarket[] marketList = null;
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "IACReport_Process";
                    data.AddParam("@Type", "iac-report-nielsen-market-list");
                    dt = data.GetData(true, localFunction);
                    marketList = new NielsenMarket[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        marketList[counter] = new NielsenMarket();
                        marketList[counter].LoadRecord(row, localFunction);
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
                return marketList;


            }
            public static IACReport[] DION_DELETE_GlobalReportList()
            {
                //this gets all the available stations that have a report
                string localFunction = "IACReport..GlobalReportList";

                IACReport[] reportList = null;
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "IACReport_Process";
                    data.AddParam("@Type", "iac-report-global-list");
                    dt = data.GetData(true, localFunction);
                    reportList = new IACReport[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        reportList[counter] = new IACReport();
                        reportList[counter].LoadRecord(row, localFunction);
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
                return reportList;
            }
            public static DropDownData[] DropDownList(IACReport[] reportList = null, string headerText = "")
            {
                int recordCounter = 0;

                CMM.DropDownData[] dropDownList = null;

                if (string.IsNullOrEmpty(headerText))
                {
                    headerText = "-- Select Report --";
                }

                if (!string.IsNullOrEmpty(headerText))
                {
                    dropDownList = new CMM.DropDownData[reportList.Length + 1];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerText;
                    recordCounter++;
                }
                else
                {
                    dropDownList = new CMM.DropDownData[reportList.Length];
                }


                for (int counter = 0; counter < reportList.Length; counter++)
                {
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = reportList[counter].IACReportID.ToString();
                    dropDownList[recordCounter].DropDownDescription = reportList[counter].IACReportName;
                    recordCounter++;
                }

                return dropDownList;

            }
            public static Station[] StationPermissionList(Personnel personnel)
            {
                //first get a list of available stations for that product line
                Station[] productStationList = FullStationList();

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.IACReportAllAccess);

                //return the list
                return filteredStationList;
            }
            #endregion

        }

    }
}