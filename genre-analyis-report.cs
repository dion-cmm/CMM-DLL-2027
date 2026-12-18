using CMM.TallyService;


using GrapeCity.Documents.DX.Direct2D;
using GrapeCity.Documents.Excel;
using GrapeCity.Documents.Excel.Drawing;
using System;
using System.Data;

using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using static CMM.GenreAnalysisReport;
using static CMM.Mediabase;
using static CMM.ResearchAnalystReport;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;

namespace CMM
{
    public class GenreAnalysisReport
    {
        //dion_delete public bool BreakoutWeekly = false;
        //dion-delete public bool ShowMostRecentStationConsolidatedCalloutPopScore = false;
        //dion-delete public bool ShowMostRecentStationConsolidatedCalloutPopDate = false;
        //dion-delete  public bool ShowMostRecentStationConsolidatedOMTPopScore = false;
        //dion-delete  public bool ShowMostRecentStationConsolidatedOMTPopDate = false;
        //dion_delete public bool ColorScoreDifferences = false; //7.26.25
        //dion_delete public bool ColorPercentageDifferences = false; //7.26.25

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 194;
        public const int MasterTableID = 592;
        /**************************************************************************/

        /**************************************************************************/
        public const int ERA_BY_NONE = 1;
        public const int ERA_BY_5_YEAR = 2;
        public const int ERA_BY_10_YEAR = 3;
        //dion_delte 8.9.25 public const int ERA_BY_CUSTOM = 4;

        public const int STATION_GROUP_TYPE_INDIVIDUAL = 2;
        public const int STATION_GROUP_TYPE_COMBINED = 3;

        public const int SORT_BY_TAA = 1;
        public const int SORT_BY_DAYPART_SPINS = 2;
        public const int SORT_BY_SPINS_TO_DATE = 3;

        /**************************************************************************/
        public const int GENRE_ANALYSIS_DATE_OPTION_CUSTOM = 1;
        public const int GENRE_ANALYSIS_DATE_OPTION_30DAYS = 2;
        public const int GENRE_ANALYSIS_DATE_OPTION_60DAYS = 3;
        public const int GENRE_ANALYSIS_DATE_OPTION_90DAYS = 4;
        public const int GENRE_ANALYSIS_DATE_OPTION_6_MONTHS = 5;
        public const int GENRE_ANALYSIS_DATE_OPTION_12_MONTHS = 6;
        /**************************************************************************/

        /**************************************************************************/
        public const int GENRE_ANALYSIS_REPORT_TYPE_OTHER = 0;
        public const int GENRE_ANALYSIS_REPORT_TYPE_ERA_ANALYIS = 1;
        public const int GENRE_ANALYSIS_REPORT_TYPE_GENRE_ANALYIS = 2;
        public const int GENRE_ANALYSIS_REPORT_TYPE_BROAD_GENRE_ANALYIS = 3;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int GenreAnalysisReportID = 0;
        public int PersonnelID = 0;
        public string ReportName = "";
        public string StartDate = "";
        public string EndDate = "";
        public string AddedBy = "";
        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int ReportStatus = 0;
        public int PersonnelFileDownloadID = 0;
        public string LastCreated = "";
        public int TimesDownloaded = 0;
        public string ReportLastCreated = "";
        public string ReportStatusMessage = "";
        public int MinSpinsToDate = 0;
        public int MinSpinsSelectedRange = 0;
        public int ShowTopNumberPerGenre = 0;
        public int ShowTopNumberPerGenreBroad = 0;
        public bool ShowGenreBroadRecords = false;
        public bool ShowGenreRecords = false;
        public int SpinCountDayPartID = 0;
        public int SortByType = 2;
        public int EraAnalysisType = 0;

        public bool DoGenreAnalysis = true;
        public bool DoBroadGenreAnalysis = false;
        public bool DoEraAnalysis = false;
        public bool IsFormatTemplate = false;

        public bool ShowMostRecentCalloutPopScore = false;
        public bool ShowMostRecentCalloutPopDate = false;
        public bool ShowMostRecentOMTPopScore = false;
        public bool ShowMostRecentOMTPopDate = false;
        public bool ShowMostRecentFormatConsolidatedCalloutPopScore = false;
        public bool ShowMostRecentFormatConsolidatedCalloutPopDate = false;
        public bool ShowMostRecentFormatConsolidatedOMTPopScore = false;
        public bool ShowMostRecentFormatConsolidatedOMTPopDate = false;
        public bool ShowFirstMonitoredDate = false;
        public bool GroupDateThenStationOption = true; ///7.25.25
        public bool GroupIncludeColumnSpace = true; //7.25.25
        public bool IgnoreNAGenres = true; //7.26.25
        public bool IncludeSperateNAGenreTab = true; //7.26.25 - By Defaul tmake true
        public string EraCustomName = "Contemporary"; //Deafult Nae
        public bool EraCustomByMonth = true; //make default TRUE
        public bool EraCustom = true; //make default TRUE


        public bool ShowSpinDifference = false; //7.26.25
        public bool ColorSpinDifference = false; //7.26.25
        public bool ShowPercentageDifference = false; //7.26.25
        public bool ColorPercentageDifference = false; //7.26.25
        public bool ShowSongDifference = false; //7.26.25
        public bool ColorSongDifference = false; //7.26.25

        public bool IncludeGenreSongListReport = false; //7.26.25
        public bool IncludeBroadGenreSongListReport = false; //7.26.25
        public bool IncludeEraSongListReport = false; //7.26.25

        public bool ShowCurrent = true;
        public bool ShowGold = true;
        public bool ShowRecurrent = true;
        public bool ShowNoGRC = true;


        public bool IncludeGenreSummaryReport = true;
        public bool IncludeBroadGenreSummaryReport = true;
        public bool IncludeEraSummaryReport = true;

        public string EraStartDate = "";//7.26.25
        public string EraEndDate = "";//7.26.25
        public int EraLastNumMonths = 0;//7.26.25

        /**************************************************************************/

        /**************************************************************************/
        /* For Processing */
        /**************************************************************************/
        public GenreAnalysisReport.Data[] DataList = null;
        public CMM.GenreAnalysisReportGroup[] GroupList = null;
        public NPG.Song[] MasterSongList = null;
        public GenreAnalysisReportDate[] DateOptionList = null;
        public UniqueStation[] UniqueStationList = null;
        public NPG.Song[] BadGenreList = null;

        /**************************************************************************/
        /* For Automated Format Report */
        /**************************************************************************/
        public bool SpinRangeGenreAnalysisAlertTriggered = false;
        public bool SpinRangeBroadGenreAnalysisAlertTriggered = false;
        public bool SpinRangeEraAnalysisAlertTriggered = false;
        public GenreAnalysisAutomationReport AutomationReport = null;

        public bool RecordAlertTriggered = false;
        public int TemplateStationID = 0;
        public CMM.Format CMMFormat = null;
        public int TemplatePersonnelFileDownloadID = 0;
        public string CurrentWeek = "";
        public string CompareWeek = "";


        public EraType[] MasterEraTypeList = null;

        //this will be the final result after the data has been expanded
        //for example if group is individual but has 5 stations 
        public CMM.GenreAnalysisReportGroup[] ExpandedGroupList = null;


        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        public bool ProcessSuccess = false;
        public string ProcessErrorMessage = "";
        public string FileName = "";
        public string FullFilePath = "";

        #endregion
        /**************************************************************************/
        /**************************************************************************/
        
        /**************************************************************************/
        /* LOAD OPTIONS */
        /**************************************************************************/
        #region
        public GenreAnalysisReport()
        {

        }
        public GenreAnalysisReport(int genreAnalysisReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysisReport()";
            try
            {
                data.StoredProcedure = "GenreAnalysisReport_Process";
                data.AddParam("@Type", "genre-analysis-report-information");
                data.AddParam("@GenreAnalysisReportID", genreAnalysisReportID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("GenreAnalysisReport.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "GenreAnalysisReport.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisReportID"));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.StartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "StartDate"));
                this.EndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EndDate"));

                this.MinSpinsToDate = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinSpinsToDate"));
                this.MinSpinsSelectedRange = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinSpinsSelectedRange"));
                this.ShowTopNumberPerGenre = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowTopNumberPerGenre"));
                this.ShowTopNumberPerGenreBroad = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowTopNumberPerGenreBroad"));

                this.ShowGenreRecords = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGenreRecords"));
                this.ShowGenreBroadRecords = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGenreBroadRecords"));

                this.SpinCountDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SpinCountDayPartID"));
                this.SortByType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByType"));
                this.EraAnalysisType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraAnalysisType"));

                this.DoGenreAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DoGenreAnalysis"));
                this.DoBroadGenreAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DoBroadGenreAnalysis"));
                this.DoEraAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DoEraAnalysis"));
                this.IsFormatTemplate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsFormatTemplate"));

                this.ShowMostRecentCalloutPopScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentCalloutPopScore"));
                this.ShowMostRecentCalloutPopDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentCalloutPopDate"));
                this.ShowMostRecentOMTPopScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentOMTPopScore"));
                this.ShowMostRecentOMTPopDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentOMTPopDate"));
                this.ShowMostRecentFormatConsolidatedCalloutPopScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentFormatConsolidatedCalloutPopScore"));
                this.ShowMostRecentFormatConsolidatedCalloutPopDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentFormatConsolidatedCalloutPopDate"));
              
                this.ShowMostRecentFormatConsolidatedOMTPopScore = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentFormatConsolidatedOMTPopScore"));
                this.ShowMostRecentFormatConsolidatedOMTPopDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMostRecentFormatConsolidatedOMTPopDate"));
                this.ShowFirstMonitoredDate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowFirstMonitoredDate"));

                this.GroupDateThenStationOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GroupDateThenStationOption"));
                this.GroupIncludeColumnSpace = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GroupIncludeColumnSpace"));
                this.IgnoreNAGenres = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IgnoreNAGenres"));
                this.IncludeSperateNAGenreTab = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeSperateNAGenreTab"));
                this.EraCustomName = DatabaseConnect.DataRowField(row, "EraCustomName");
                this.EraCustomByMonth = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EraCustomByMonth"));
                this.EraCustom = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EraCustom"));


                this.ShowSpinDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSpinDifference"));
                this.ColorSpinDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorSpinDifference"));
                this.ShowPercentageDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowPercentageDifference"));
                this.ColorPercentageDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorPercentageDifference"));
                this.ShowSongDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowSongDifference"));
                this.ColorSongDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ColorSongDifference"));

                this.IncludeGenreSongListReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeGenreSongListReport"));
                this.IncludeBroadGenreSongListReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeBroadGenreSongListReport"));
                this.IncludeEraSongListReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeEraSongListReport"));

                this.ShowCurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowCurrent"));
                this.ShowGold = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGold"));
                this.ShowRecurrent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowRecurrent"));
                this.ShowNoGRC = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowNoGRC"));

                this.IncludeGenreSummaryReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeGenreSummaryReport"));
                this.IncludeBroadGenreSummaryReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeBroadGenreSummaryReport"));
                this.IncludeEraSummaryReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeEraSummaryReport"));

                this.EraStartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EraStartDate"));
                this.EraEndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EraEndDate"));
                this.EraLastNumMonths = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraLastNumMonths"));


                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.ReportStatus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReportStatus"));
                this.LastCreated = DatabaseConnect.DataRowField(row, "LastCreated");

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");

                this.ReportLastCreated = DatabaseConnect.DataRowField(row, "ReportLastCreated");
                this.ReportStatusMessage = DatabaseConnect.DataRowField(row, "ReportStatusMessage");

                this.TimesDownloaded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesDownloaded"));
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
        /**************************************************************************/
        /**************************************************************************/

        /**************************************************************************/
        /* UPDATE/ADD/REMVE */
        /**************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            
            CMM.Data.UpdateField(GenreAnalysisReport.MasterTableID, fieldName, this.GenreAnalysisReportID, fieldValue, trackChanges);
        }
        public static string Update(int genreAnalysisReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisReport report = new GenreAnalysisReport(genreAnalysisReportID);
            report.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static string Add(int personnelID, string reportName)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //check for errors
            #region

            if (personnelID == 0)
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(3266));            
            }

            if (string.IsNullOrEmpty(reportName))
            {
                return JSON.jsonWrite(false, cmmApp.GetHelpText(3265));
            }

            #endregion

            DatabaseConnect data = new DatabaseConnect();
            int genreAnalysisReportID = 0;
            try
            {

                data.StoredProcedure = "GenreAnalysisReport_Process";
                data.AddParam("@Type", "genre-analysis-report-add");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@reportName", reportName);
                data.AddParam("@UserName", Functions.CurrentUser());
                genreAnalysisReportID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (genreAnalysisReportID > 0)
            {
                return CMM.JSON.jsonWrite(true, genreAnalysisReportID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem");
            }
        }
        public static string Remove(int genreAnalysisReportID)
        {
            CMM.GenreAnalysisReport report = new GenreAnalysisReport(genreAnalysisReportID);
            return report.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());


            return CMM.JSON.jsonWrite(true, "Success");

        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /*  Process Report Setting */
        /*************************************************************************/
        #region
        public static string SaveChanges()
        {
            int genreAnalysisReportID = Functions.FormDataNumber("GenreAnalysisReportID");
            string reportName = Functions.FormData("ReportName");
            bool isFormatTemplate = Functions.FormDataBool("IsFormatTemplate");

            int spinCountDayPartID = Functions.FormDataNumber("SpinCountDayPartID");

            int minSpinsToDate = Functions.FormDataNumber("MinSpinsToDate");
            int minSpinsSelectedRange = Functions.FormDataNumber("MinSpinsSelectedRange");
            
            int showTopNumberPerGenre = Functions.FormDataNumber("ShowTopNumberPerGenre");
            int showTopNumberPerGenreBroad = Functions.FormDataNumber("ShowTopNumberPerGenreBroad");

            bool showGenreRecords = Functions.FormDataBool("ShowGenreRecords");
            bool showGenreBroadRecords = Functions.FormDataBool("ShowGenreBroadRecords");
            bool showFirstMonitoredDate = Functions.FormDataBool("ShowFirstMonitoredDate");

            bool ignoreNAGenres = Functions.FormDataBool("IgnoreNAGenres");
            bool groupIncludeColumnSpace = Functions.FormDataBool("GroupIncludeColumnSpace");
            bool groupDateThenStationOption = Functions.FormDataBool("GroupDateThenStationOption");

            bool includeSperateNAGenreTab = Functions.FormDataBool("IncludeSperateNAGenreTab");

            string eraStartDate = Functions.FormData("EraStartDate");
            string eraEndDate = Functions.FormData("EraEndDate");
            int eraLastNumMonths = Functions.FormDataNumber("EraLastNumMonths");
            bool eraCustomByMonth = Functions.FormDataBool("EraCustomByMonth");
            bool eraCustom = Functions.FormDataBool("EraCustom");

            bool showCurrent = Functions.FormDataBool("ShowCurrent");
            bool showGold = Functions.FormDataBool("ShowGold");
            bool showRecurrent = Functions.FormDataBool("ShowRecurrent");
            bool showNoGRC = Functions.FormDataBool("ShowNoGRC");

            bool includeGenreSummaryReport = Functions.FormDataBool("IncludeGenreSummaryReport");
            bool includeBroadGenreSummaryReport = Functions.FormDataBool("IncludeBroadGenreSummaryReport");
            bool includeEraSummaryReport = Functions.FormDataBool("IncludeEraSummaryReport");

            bool showSpinDifference = Functions.FormDataBool("ShowSpinDifference");
            bool colorSpinDifference = Functions.FormDataBool("ColorSpinDifference");
            bool showPercentageDifference = Functions.FormDataBool("ShowPercentageDifference");
            bool colorPercentageDifference = Functions.FormDataBool("ColorPercentageDifference");
            bool showSongDifference = Functions.FormDataBool("ShowSongDifference");
            bool colorSongDifference = Functions.FormDataBool("ColorSongDifference");

            bool includeGenreSongListReport = Functions.FormDataBool("IncludeGenreSongListReport");
            bool includeBroadGenreSongListReport = Functions.FormDataBool("IncludeBroadGenreSongListReport");
            bool includeEraSongListReport = Functions.FormDataBool("IncludeEraSongListReport");

            string eraCustomName = Functions.FormData("EraCustomName");

            GenreAnalysisReport report = new GenreAnalysisReport(genreAnalysisReportID);

            if (reportName != report.ReportName)
            {
                report.Update("ReportName", reportName);
            }

            if (isFormatTemplate != report.IsFormatTemplate)
            {
                report.Update("IsFormatTemplate", isFormatTemplate);
            }
            if (minSpinsToDate != report.MinSpinsToDate)
            {
                report.Update("MinSpinsToDate", minSpinsToDate);
            }
            if (minSpinsSelectedRange != report.MinSpinsSelectedRange)
            {
                report.Update("MinSpinsSelectedRange", minSpinsSelectedRange);
            }

            if (showTopNumberPerGenre != report.ShowTopNumberPerGenre)
            {
                report.Update("ShowTopNumberPerGenre", showTopNumberPerGenre);
            }
            if (showTopNumberPerGenreBroad != report.ShowTopNumberPerGenreBroad)
            {
                report.Update("ShowTopNumberPerGenreBroad", showTopNumberPerGenreBroad);
            }

            if (showFirstMonitoredDate != report.ShowFirstMonitoredDate)
            {
                report.Update("ShowFirstMonitoredDate", showFirstMonitoredDate);
            }

            if (ignoreNAGenres != report.IgnoreNAGenres)
            {
                report.Update("IgnoreNAGenres", ignoreNAGenres);
            }


            if (includeSperateNAGenreTab != report.IncludeSperateNAGenreTab)
            {
                report.Update("IncludeSperateNAGenreTab", includeSperateNAGenreTab);
            }

            if (showSpinDifference != report.ShowSpinDifference)
            {
                report.Update("ShowSpinDifference", showSpinDifference);
            }

            if (colorSpinDifference != report.ColorSpinDifference)
            {
                report.Update("ColorSpinDifference", colorSpinDifference);
            }
            if (showPercentageDifference != report.ShowPercentageDifference)
            {
                report.Update("ShowPercentageDifference", showPercentageDifference);
            }

            if (colorPercentageDifference != report.ColorPercentageDifference)
            {
                report.Update("ColorPercentageDifference", colorPercentageDifference);
            }
            if (showSongDifference != report.ShowSongDifference)
            {
                report.Update("ShowSongDifference", showSongDifference);
            }

            if (colorSongDifference != report.ColorSongDifference)
            {
                report.Update("ColorSongDifference", colorSongDifference);
            }


            if (includeGenreSongListReport != report.IncludeGenreSongListReport)
            {
                report.Update("IncludeGenreSongListReport", includeGenreSongListReport);
            }
            if (includeBroadGenreSongListReport != report.IncludeBroadGenreSongListReport)
            {
                report.Update("IncludeBroadGenreSongListReport", includeBroadGenreSongListReport);
            }
            if (includeEraSongListReport != report.IncludeEraSongListReport)
            {
                report.Update("IncludeEraSongListReport", includeEraSongListReport);
            }

            if (eraStartDate != report.EraStartDate)
            {
                report.Update("EraStartDate", eraStartDate);
            }

            if (eraEndDate != report.EraEndDate)
            {
                report.Update("EraEndDate", eraEndDate);
            }

            if (eraCustomName != report.EraCustomName)
            {
                report.Update("EraCustomName", eraCustomName);
            }
            if (eraCustomByMonth != report.EraCustomByMonth)
            {
                report.Update("EraCustomByMonth", eraCustomByMonth);
            }
            if (eraCustom != report.EraCustom)
            {
                report.Update("EraCustom", eraCustom);
            }


            if (eraLastNumMonths != report.EraLastNumMonths)
            {
                report.Update("EraLastNumMonths", eraLastNumMonths);
            }



            if (groupDateThenStationOption != report.GroupDateThenStationOption)
            {
                report.Update("GroupDateThenStationOption", groupDateThenStationOption);
            }


            if (groupIncludeColumnSpace != report.GroupIncludeColumnSpace)
            {
                report.Update("GroupIncludeColumnSpace", groupIncludeColumnSpace);
            }

            if (showGenreRecords != report.ShowGenreRecords)
            {
                report.Update("ShowGenreRecords", showGenreRecords);
            }
            if (showGenreBroadRecords != report.ShowGenreBroadRecords)
            {
                report.Update("ShowGenreBroadRecords", showGenreBroadRecords);
            }

            if (spinCountDayPartID != report.SpinCountDayPartID)
            {
                report.Update("SpinCountDayPartID", spinCountDayPartID);
            }

            

            bool doGenreAnalysis = Functions.FormDataBool("DoGenreAnalysis");
            if (doGenreAnalysis != report.DoGenreAnalysis)
            {
                report.Update("DoGenreAnalysis", doGenreAnalysis);
            }

            bool doBroadGenreAnalysis = Functions.FormDataBool("DoBroadGenreAnalysis");
            if (doBroadGenreAnalysis != report.DoBroadGenreAnalysis)
            {
                report.Update("DoBroadGenreAnalysis", doBroadGenreAnalysis);
            }


            bool doEraAnalysis = Functions.FormDataBool("DoEraAnalysis");
            if (doEraAnalysis != report.DoEraAnalysis)
            {
                report.Update("DoEraAnalysis", doEraAnalysis);
            }

            int sortByType = Functions.FormDataNumber("SortByType");
            if (sortByType != report.SortByType)
            {
                report.Update("SortByType", sortByType);
            }

            int eraAnalysisType = Functions.FormDataNumber("EraAnalysisType");
            if (eraAnalysisType != report.EraAnalysisType)
            {
                report.Update("EraAnalysisType", eraAnalysisType);
            }



            bool showMostRecentCalloutPopScore = Functions.FormDataBool("ShowMostRecentCalloutPopScore");
            if (showMostRecentCalloutPopScore != report.ShowMostRecentCalloutPopScore)
            {
                report.Update("ShowMostRecentCalloutPopScore", showMostRecentCalloutPopScore);
            }

            bool showMostRecentCalloutPopDate = Functions.FormDataBool("ShowMostRecentCalloutPopDate");
            if (showMostRecentCalloutPopDate != report.ShowMostRecentCalloutPopDate)
            {
                report.Update("ShowMostRecentCalloutPopDate", showMostRecentCalloutPopDate);
            }

            bool showMostRecentOMTPopScore = Functions.FormDataBool("ShowMostRecentOMTPopScore");
            if (showMostRecentOMTPopScore != report.ShowMostRecentOMTPopScore)
            {
                report.Update("ShowMostRecentOMTPopScore", showMostRecentOMTPopScore);
            }

            bool showMostRecentOMTPopDate = Functions.FormDataBool("ShowMostRecentOMTPopDate");
            if (showMostRecentOMTPopDate != report.ShowMostRecentOMTPopDate)
            {
                report.Update("ShowMostRecentOMTPopDate", showMostRecentOMTPopDate);
            }

            

            bool showMostRecentFormatConsolidatedCalloutPopScore = Functions.FormDataBool("ShowMostRecentFormatConsolidatedCalloutPopScore");
            if (showMostRecentFormatConsolidatedCalloutPopScore != report.ShowMostRecentFormatConsolidatedCalloutPopScore)
            {
                report.Update("ShowMostRecentFormatConsolidatedCalloutPopScore", showMostRecentFormatConsolidatedCalloutPopScore);
            }

            bool showMostRecentFormatConsolidatedCalloutPopDate = Functions.FormDataBool("ShowMostRecentFormatConsolidatedCalloutPopDate");
            if (showMostRecentFormatConsolidatedCalloutPopDate != report.ShowMostRecentFormatConsolidatedCalloutPopDate)
            {
                report.Update("ShowMostRecentFormatConsolidatedCalloutPopDate", showMostRecentFormatConsolidatedCalloutPopDate);
            }

          

            bool showMostRecentFormatConsolidatedOMTPopScore = Functions.FormDataBool("ShowMostRecentFormatConsolidatedOMTPopScore");
            if (showMostRecentFormatConsolidatedOMTPopScore != report.ShowMostRecentFormatConsolidatedOMTPopScore)
            {
                report.Update("ShowMostRecentFormatConsolidatedOMTPopScore", showMostRecentFormatConsolidatedOMTPopScore);
            }

            bool showMostRecentFormatConsolidatedOMTPopDate = Functions.FormDataBool("ShowMostRecentFormatConsolidatedOMTPopDate");
            if (showMostRecentFormatConsolidatedOMTPopDate != report.ShowMostRecentFormatConsolidatedOMTPopDate)
            {
                report.Update("ShowMostRecentFormatConsolidatedOMTPopDate", showMostRecentFormatConsolidatedOMTPopDate);
            }



            if (showCurrent != report.ShowCurrent)
            {
                report.Update("ShowCurrent", showCurrent);
            }
            if (showGold != report.ShowGold)
            {
                report.Update("ShowGold", showGold);
            }
            if (showRecurrent != report.ShowRecurrent)
            {
                report.Update("ShowRecurrent", showRecurrent);
            }
            if (showNoGRC != report.ShowNoGRC)
            {
                report.Update("ShowNoGRC", showNoGRC);
            }


            if (includeGenreSummaryReport != report.IncludeGenreSummaryReport)
            {
                report.Update("IncludeGenreSummaryReport", includeGenreSummaryReport);
            }
            if (includeBroadGenreSummaryReport != report.IncludeBroadGenreSummaryReport)
            {
                report.Update("IncludeBroadGenreSummaryReport", includeBroadGenreSummaryReport);
            }
            if (includeEraSummaryReport != report.IncludeEraSummaryReport)
            {
                report.Update("IncludeEraSummaryReport", includeEraSummaryReport);
            }

            return CMM.JSON.jsonWrite(true, "Changes Made");
           
        }
        public static string ValidateReport(int genereAnalysisReportID = 0)
        {

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.GenreAnalysisReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (genereAnalysisReportID == 0)
            {
                genereAnalysisReportID = Functions.FormDataNumber("GenreAnalysisReportID");
            }

            //make sure we havea valid report
            if (genereAnalysisReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(3441, false));
            }

            //get reference to the report
            CMM.GenreAnalysisReport report = new GenreAnalysisReport(genereAnalysisReportID);

            //make sure we have a name for the report
            if (string.IsNullOrEmpty(report.ReportName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4341, false));
            }

            //make sure one of the Analyis is selected
            if ((!report.DoGenreAnalysis) && (!report.DoBroadGenreAnalysis) && (!report.DoEraAnalysis))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4342, false));
            }

            //make sure we have date options
            report.DateOptionList = CMM.GenreAnalysisReportDate.List(report.GenreAnalysisReportID); //7.25.25
            if (report.DateOptionList.Length == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4343, false));
            }

            //make sure we have some station groups
            #region
            int totalNumStations = 0;
            int totalExpandedGroups = 0;

            report.GetTotalStations(ref totalNumStations, ref totalExpandedGroups);
            if (totalNumStations == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4344, false));
            }
            #endregion

            //make sure GRC is checked
            if ((!report.ShowGold) && (!report.ShowCurrent) && (!report.ShowRecurrent) && (!report.ShowNoGRC))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4340, false));
            }

            
            //we are good
            return CMM.JSON.jsonWrite(true, "Validated");

        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* List */
        /*************************************************************************/
        #region
        public static GenreAnalysisReport[] ListByUser(int personnelID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReport[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReport.List()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReport_Process";
                data.AddParam("@Type", "genre-analysis-report-list-by-user");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReport();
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
        public static GenreAnalysisReport[] FullTemplateList()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisReport[] theList = null;
            int counter = 0;
            string localFunction = "GenreAnalysisReport.FullTemplateList()";

            try
            {
                data.StoredProcedure = "GenreAnalysisReport_Process";
                data.AddParam("@Type", "genre-analysis-report-full-template-list");
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisReport();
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

        public static DropDownData[] DropDownList(GenreAnalysisReport[] reportList = null)
        {

            if (reportList == null)
            {
                reportList = FullTemplateList();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[reportList.Length];

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                CMM.GenreAnalysisReport report = reportList[counter];
                CMM.Personnel personnel = new Personnel(report.PersonnelID);
                string writeName = report.GenreAnalysisReportID + ": " + report.ReportName + " (" + personnel.Name + ")";

                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = report.GenreAnalysisReportID.ToString();
                dropDownList[counter].DropDownDescription = writeName;
            }

            return dropDownList;

        }
        public static bool HasTemplates(GenreAnalysisReport[] reportList)
        {
            bool hasTemplates = false;

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                GenreAnalysisReport report = reportList[counter];
                if (report.IsFormatTemplate)
                {
                    hasTemplates = true;
                }
            }


            return hasTemplates;
        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/


        /*************************************************************************/
        public static string GetDifferenceWriteStyle(int differenceValue)
        {
            string writeStyle = "";

            if (differenceValue < 0)
            {
                writeStyle = "GENRE_REPORT_GENRE_RED";
            }

            if (differenceValue > 0)
            {
                writeStyle = "GENRE_REPORT_GENRE_GREEN";
            }

            if (string.IsNullOrEmpty(writeStyle))
            {
                writeStyle = "GENRE_REPORT_GENRE_BLUE";
            }

            return writeStyle;

        }
        public static string GetDifferenceWriteStyle(double differenceValue)
        {
            string writeStyle = "";

            if (differenceValue < 0)
            {
                writeStyle = "GENRE_REPORT_GENRE_RED";
            }

            if (differenceValue > 0)
            {
                writeStyle = "GENRE_REPORT_GENRE_GREEN";
            }

            if (string.IsNullOrEmpty(writeStyle))
            {
                writeStyle = "GENRE_REPORT_GENRE_BLUE";
            }
            return writeStyle;

        }

        public string GetDayPartType()
        {
            CMM.SpinCountDayPart dayPart = new SpinCountDayPart(this.SpinCountDayPartID);

            return dayPart.SpinCountDayPartName;
        }

        public string GetDateRange()
        {
            string dateRange = "";

            //if we have more than one option
            if (this.DateOptionList.Length > 1)
            {
                dateRange = "Multiple Dates";
            }
            else
            {
                CMM.GenreAnalysisReportDate reportDate = this.DateOptionList[0];
                switch (reportDate.GenreAnalysisReportDateOptionID)
                {
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_CUSTOM:
                        dateRange = reportDate.StartDate + "-" + reportDate.EndDate;
                        break;
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_12_MONTHS:
                        dateRange = "Last 12 Months";
                        break;
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_30DAYS:
                        dateRange = "Last 30 Days";
                        break;
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_60DAYS:
                        dateRange = "Last 60 Days";
                        break;
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_90DAYS:
                        dateRange = "Last 90 Days";
                        break;
                    case CMM.GenreAnalysisReport.GENRE_ANALYSIS_DATE_OPTION_6_MONTHS:
                        dateRange = "Last 6 Months";
                        break;

                }
            }

            return dateRange;
        }

        
        /*************************************************************************/

        /*************************************************************************/
        /* GENEREATE
        /*************************************************************************/
        #region
        public void GetFullPath()
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(GenreAnalysisReport.CriticalMassMediaAppID);

            try
            {
                /*create teh folder/file structure for the report*/

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + this.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                folderPath += this.GenreAnalysisReportID + "\\";
                Functions.DirectoryCreate(folderPath);

                string fileName = "";

                if (this.IsFormatTemplate)
                {
                    CMM.Station cmmStation = new Station(this.TemplateStationID);

                    fileName = Functions.CleanFileName(this.ReportName + "_" + cmmStation.StationName);
                }
                else
                {
                    fileName = Functions.CleanFileName(this.ReportName);
                }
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

        public static string GenerateReport(int genereAnalysisReportID = 0)
        {
            if (genereAnalysisReportID > 0)
            {
                CMM.GenreAnalysisReport report = new GenreAnalysisReport(genereAnalysisReportID);
                return GenerateReport(report);                
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Can't find Report");
            }
        }


       
        public static string GenerateReport(GenreAnalysisReport report)
        {
            /*-------------------------------------------------------------------------------------------*/
            //initialize some settings
            /*-------------------------------------------------------------------------------------------*/
            report.ProcessSuccess = false;

            /*---------------------------------------------------------------------------------------------*/
            //Make Sure The statuss are updated (possibly did this above, but this is to make sure again)  */
            /*---------------------------------------------------------------------------------------------*/
            report.Update("ReportStatus", CMM.ReportStatus.REPORT_STATUS_BEING_CREATED);
            report.Update("ReportStatusMessage", "");
            report.Update("PersonnelFileDownloadID", 0);

            /*-------------------------------------------------------------------------------------------*/
            //let's go build and see what happends
            /*-------------------------------------------------------------------------------------------*/
            report.BuildReport();

            /*-------------------------------------------------------------------------------------------*/
            //if succesfull
            /*-------------------------------------------------------------------------------------------*/
            if (report.ProcessSuccess)
            {
                //let's build the file download
                #region

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(report.PersonnelID);

                downloadLog.CriticalMassMediaAppID = GenreAnalysisReport.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = report.FileName;
                downloadLog.Update("FileName", downloadLog.FileName);

                downloadLog.ReportID = report.GenreAnalysisReportID;
                downloadLog.Update("ReportID", downloadLog.ReportID);


                if (report.IsFormatTemplate)
                {
                    report.TemplatePersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                }
                else
                {
                    report.PersonnelFileDownloadID = downloadLog.PersonnelFileDownloadID;
                    report.Update("PersonnelFileDownloadID", report.PersonnelFileDownloadID);
                    report.Update("ReportLastCreated", "getdate()");
                    report.ReportStatus = CMM.ReportStatus.REPORT_STATUS_DOWNLOAD;
                    report.Update("ReportStatus", report.ReportStatus);

                    //send out the email that it's finished
                    report.SendReportEmail();
                }
                downloadLog.Update("ReportID", downloadLog.ReportID);


                #endregion

                return CMM.JSON.jsonWrite(true,"Success");

            }
            else
            {
                report.ReportStatusMessage = report.ProcessErrorMessage;
                report.Update("ReportStatusMessage", report.ProcessErrorMessage);
                report.SendBadReportEmail();
                return CMM.JSON.jsonWrite(false, "There was an issue with the report");
            }
        }


        public static NPG.Song[] AssignEra(CMM.GenreAnalysisReport report, NPG.Song[] songList)
        {
            CMM.EraType[] eraTypeList = report.MasterEraTypeList;

            //filter out the eras we want
            switch (report.EraAnalysisType)
            {
                case GenreAnalysisReport.ERA_BY_5_YEAR:
                    eraTypeList = Array.FindAll(eraTypeList, x => x.Is5YearScale);
                    break;
                case GenreAnalysisReport.ERA_BY_10_YEAR:
                    eraTypeList = Array.FindAll(eraTypeList, x => x.Is10YearScale);
                    break;                
            }

            //assign master songs to the each era
            for (int songCounter = 0; songCounter < songList.Length; songCounter++)
            {
                NPG.Song npgSong = songList[songCounter];
                npgSong.Year = Functions.cmm_cint(npgSong.SongInformation.SongYear);

                //by default, they all will start with 1 = None
                for (int eraCounter = 0; eraCounter < eraTypeList.Length; eraCounter++)
                {
                    CMM.EraType eraType = eraTypeList[eraCounter];


                    if ((npgSong.Year >= eraType.StartYear) && (npgSong.Year <= eraType.EndYear))
                    {
                        npgSong.EraTypeID = eraType.EraTypeID;
                        npgSong.EraTypeName = eraType.EraTypeName;
                        eraType.HasSongs = true;
                    }
                }
            }

            //now if we havea a custom group we want to add, this will overwrite some of the other ERAs
            if (report.EraCustom)
            {
                //get the date range for the custom
                #region
                string startDate = "";
                string endDate = "";

                //reload the list
                eraTypeList = report.MasterEraTypeList;
                if (report.EraCustomByMonth)
                {
                    int numMonths = report.EraLastNumMonths;
                    endDate = Functions.Today();
                    endDate = Functions.DateAdd(endDate, "d", -1);

                    startDate = Functions.DateAdd(endDate, "month", -numMonths);
                }
                else
                {
                    startDate = report.EraStartDate;
                    endDate = report.EraEndDate;
                }
                #endregion

                EraType eraType = EraType.Find(eraTypeList, 27); //get the custom one
                if (string.IsNullOrEmpty(report.EraCustomName))
                {
                    report.EraCustomName = "Custom";
                }
                eraType.EraTypeName = report.EraCustomName
;
                for (int songCounter = 0; songCounter <songList.Length; songCounter++)
                {
                    NPG.Song npgSong = songList[songCounter];

                    string earliestFirstMonitoredDate = Functions.cmm_date(npgSong.EarliestFistMonitoredDate);

                    //make sure we are within the date 
                    bool validDate = Functions.DateBetweenDates(startDate, endDate, earliestFirstMonitoredDate);

                    if (validDate)
                    {
                        npgSong.EraTypeID = eraType.EraTypeID;
                        npgSong.EraTypeName = eraType.EraTypeName;
                        eraType.HasSongs = true;
                    }
                }
            }

            return songList;
        }

        public void ComputeGenreInformation()
        {

            //loop through each group and then the station group and assign that information
            for (int groupCounter = 0; groupCounter < this.ExpandedGroupList.Length; groupCounter++ )
            {
                CMM.GenreAnalysisReportGroup reportGroup = this.ExpandedGroupList[groupCounter];
                this.ComputeGenreInformation(reportGroup);
            }
        }

        public void ComputeGenreInformation(GenreAnalysisReportGroup reportGroup)
        {
            int totalSpins = 0;
            int totalSongs = 0;

            CMM.GenreBroad[] genreBroadList = CMM.GenreBroad.List();
            CMM.Genre[] genreList = CMM.Genre.List();

            // now get list of unique genrers
            genreList = NPG.Song.UniqueGenreListFromSongList(reportGroup.GroupSongList);

            //setup each unique genre
            reportGroup.GenreDataList = new GenreData[genreList.Length];
            for (int genreCounter = 0; genreCounter < genreList.Length; genreCounter++)
            {
                CMM.Genre cmmGenre = genreList[genreCounter];

                reportGroup.GenreDataList[genreCounter] = new GenreData();
                reportGroup.GenreDataList[genreCounter].Genre = cmmGenre;

                reportGroup.GenreDataList[genreCounter].ComputeGenreSpins(reportGroup.GroupSongList);

                totalSpins += reportGroup.GenreDataList[genreCounter].GenreSpins;
                totalSongs += reportGroup.GenreDataList[genreCounter].NumSongs;
            }
        

            reportGroup.GenreDataList = GenreAnalysisReport.GenreData.ComputeGenreSpinsPercentage(reportGroup.GenreDataList);
            reportGroup.GenreDataList = reportGroup.GenreDataList.OrderByDescending(a => a.GenreSpins).ToList().ToArray();


            //now let's do broad genre
            for (int counter = 0; counter < genreBroadList.Length; counter++)
            {
                CMM.GenreBroad genreBroad = genreBroadList[counter];
                genreBroad.ValidRecord = false;

                for (int songCounter = 0; songCounter < reportGroup.GroupSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = reportGroup.GroupSongList[songCounter];
                    
                    if (genreBroad.GenreBroadID == npgSong.BroadGenreID)
                    {
                        genreBroad.ValidRecord = true;
                        break;
                    }
                }
            }

            genreBroadList = Array.FindAll(genreBroadList, x => x.ValidRecord == true);

            reportGroup.GenreBroadDataList = new BroadGenreData[genreBroadList.Length];
            for (int counter = 0; counter < genreBroadList.Length; counter++)
            {
                CMM.GenreBroad genreBroad = genreBroadList[counter];

                reportGroup.GenreBroadDataList[counter] = new BroadGenreData();
                reportGroup.GenreBroadDataList[counter].BroadGenre = genreBroad;

                for (int stationGroupCounter = 0; stationGroupCounter < reportGroup.GroupStationList.Length; stationGroupCounter++)
                {
                    CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationGroupCounter];

                    reportGroup.GenreBroadDataList[counter].ComputeBroadGenreSpins(reportGroup.GroupSongList);
                }


            }

            reportGroup.GenreBroadDataList = GenreAnalysisReport.BroadGenreData.ComputeBroadGenreSpinsPercentage(reportGroup.GenreBroadDataList);
            reportGroup.GenreBroadDataList = reportGroup.GenreBroadDataList.OrderByDescending(a => a.BroadGenreSpins).ToList().ToArray();

                   
        }



        public void ComputeEraInformation()
        {

            //loop through each group and then the station group and assign that information
            for (int groupCounter = 0; groupCounter < this.ExpandedGroupList.Length; groupCounter++)
            {
                CMM.GenreAnalysisReportGroup reportGroup = this.ExpandedGroupList[groupCounter];
                this.ComputeEraInformation(reportGroup);
            }
        }

        public void ComputeEraInformation(GenreAnalysisReportGroup reportGroup)
        {
            int totalSpins = 0;
            int totalSongs = 0;

            //setup each unique genre
            reportGroup.EraDataList = new EraData[this.MasterEraTypeList.Length];
            for (int counter = 0; counter < this.MasterEraTypeList.Length; counter++)
            {
                CMM.EraType eraType = this.MasterEraTypeList[counter];

                reportGroup.EraDataList[counter] = new EraData();
                reportGroup.EraDataList[counter].EraType = eraType;

                reportGroup.EraDataList[counter].ComputeEraSpins(reportGroup.GroupSongList);

                totalSpins += reportGroup.EraDataList[counter].EraSpins;
                totalSongs += reportGroup.EraDataList[counter].NumSongs;
            }


            reportGroup.EraDataList = GenreAnalysisReport.EraData.ComputeEraSpinsPercentage(reportGroup.EraDataList);
            reportGroup.EraDataList = reportGroup.EraDataList.OrderByDescending(a => a.EraSpins).ToList().ToArray();


        }


        
       
        public void AssignSpinCounts(GenreAnalysisReportGroup reportGroup)
        {
            for (int songCounter = 0; songCounter < reportGroup.GroupSongList.Length; songCounter++)
            {
                CMM.NPG.Song groupSong = reportGroup.GroupSongList[songCounter];

                for (int stationGroupCounter = 0; stationGroupCounter < reportGroup.GroupStationList.Length; stationGroupCounter++)
                {
                    CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationGroupCounter];
                    CMM.NPG.Song findSong = CMM.NPG.Song.FindByMediabaseSongID(groupStation.SongList, groupSong.MediabaseSongID);

                    if (findSong.MediabaseSongID > 0)
                    {
                        groupSong.TotalSpins += findSong.TotalSpins;
                        groupSong.SpinsToDate += findSong.SpinsToDate;
                        groupSong.FirstMonitoredDate = findSong.FirstMonitoredDate;

                        groupSong.TAAScore = findSong.TAAScore;
                        groupSong.TAAStyleName = findSong.TAAStyleName;
                        groupSong.TAAQuintile = findSong.TAAQuintile;
                        groupSong.GRC = findSong.GRC;

                        groupSong.MostRecentCalloutDate = findSong.MostRecentCalloutDate;
                        groupSong.MostRecentCalloutScore = findSong.MostRecentCalloutScore;
                        groupSong.MostRecentCalloutQuintile = findSong.MostRecentCalloutQuintile;
                        groupSong.MostRecentCalloutStyleName = findSong.MostRecentCalloutStyleName;

                        groupSong.MostRecentCustomConsolidatedCalloutDate = findSong.MostRecentCustomConsolidatedCalloutDate;
                        groupSong.MostRecentCustomConsolidatedCalloutScore = findSong.MostRecentCustomConsolidatedCalloutScore;
                        groupSong.MostRecentCustomConsolidatedCalloutQuintile = findSong.MostRecentCustomConsolidatedCalloutQuintile;
                        groupSong.MostRecentCustomConsolidatedCalloutStyleName = findSong.MostRecentCustomConsolidatedCalloutStyleName;

                        groupSong.MostRecentFormatConsolidatedCalloutDate = findSong.MostRecentFormatConsolidatedCalloutDate;
                        groupSong.MostRecentFormatConsolidatedCalloutScore = findSong.MostRecentFormatConsolidatedCalloutScore;
                        groupSong.MostRecentFormatConsolidatedCalloutStyleName = findSong.MostRecentFormatConsolidatedCalloutStyleName;

                        groupSong.MostRecentOMTScore = findSong.MostRecentOMTScore;
                        groupSong.MostRecentOMTDate = findSong.MostRecentOMTDate;
                        groupSong.MostRecentOMTQuintile = findSong.MostRecentOMTQuintile;
                        groupSong.MostRecentOMTStyleName = findSong.MostRecentOMTStyleName;

                        groupSong.MostRecentCustomConsolidatedOMTScore = findSong.MostRecentCustomConsolidatedOMTScore;
                        groupSong.MostRecentCustomConsolidatedOMTDate = findSong.MostRecentCustomConsolidatedOMTDate;
                        groupSong.MostRecentCustomConsolidatedOMTStyleName = findSong.MostRecentCustomConsolidatedOMTStyleName;

                        groupSong.MostRecentFormatConsolidatedOMTScore = findSong.MostRecentFormatConsolidatedOMTScore;
                        groupSong.MostRecentFormatConsolidatedOMTDate = findSong.MostRecentFormatConsolidatedOMTDate;
                        groupSong.MostRecentFormatConsolidatedOMTStyleName = findSong.MostRecentFormatConsolidatedOMTStyleName;




                    }
                }

            }            
        }

        private void LoadMasterEraList()
        {
            EraType[] eraTypeList = EraType.List();

            for (int counter = 0; counter < eraTypeList.Length; counter++)
            {
                EraType eraType = eraTypeList[counter];
                if (eraType.EraTypeID == 27) //Genre Aalysis Custom
                {
                    eraType.EraTypeName = this.EraCustomName;

                    if (string.IsNullOrEmpty(eraType.EraTypeName))
                    {
                        eraType.EraTypeName = "Custom";
                    }
                }
            }

            this.MasterEraTypeList = eraTypeList;
        }
        public void BuildReport()
        {
            try
            {
                /*---------------------------------------------------------------------------------------------*/
                // get a count of stations and group
                /*---------------------------------------------------------------------------------------------*/
                int totalNumStations = 0;
                int totalExpandedGroups = 0;
                this.GetTotalStations(ref totalNumStations, ref totalExpandedGroups);

                /*---------------------------------------------------------------------------------------------*/
                //make sure we have some stations
                /*---------------------------------------------------------------------------------------------*/
                if (totalNumStations == 0)
                {
                    this.ProcessSuccess = false;
                    this.ProcessErrorMessage = "No Stations Are Provided";
                    return;
                }

                /*---------------------------------------------------------------------------------------------*/
                //get a list of all the date range options, and expand them
                /*---------------------------------------------------------------------------------------------*/
                if (!this.IsFormatTemplate)
                {
                    this.DateOptionList = CMM.GenreAnalysisReportDate.List(this.GenreAnalysisReportID); //7.25.25
                }
                else
                {
                    this.DateOptionList = CMM.GenreAnalysisReportDate.AutomatedTemplateList(this); //10.6.25
                }

                /*---------------------------------------------------------------------------------------------*/
                //make sure we have some date rnages
                /*---------------------------------------------------------------------------------------------*/
                if (this.DateOptionList.Length == 0)
                {
                    this.ProcessSuccess = false;
                    this.ProcessErrorMessage = "No Date Ranges Are Provided";
                    return;
                }

                /*---------------------------------------------------------------------------------------------*/
                //Load the Era List
                /*---------------------------------------------------------------------------------------------*/
                this.LoadMasterEraList();

                /*---------------------------------------------------------------------------------------------*/
                //Expand the date ranges to make sure we have valid dates for Start/End
                /*---------------------------------------------------------------------------------------------*/
                this.DateOptionList = CMM.GenreAnalysisReportDate.ExpandDateRange(this.DateOptionList); //expand and get start/end dates

                /*---------------------------------------------------------------------------------------------*/
                //expand the date range list in case there is Weekly Breakouts
                /*---------------------------------------------------------------------------------------------*/
                DateRange[] finalDateRangeList = CMM.GenreAnalysisReport.DateRange.Initialize(this.DateOptionList);

                /*---------------------------------------------------------------------------------------------*/
                //Get the total number of Expanded Groups (toal groups + final date range)
                /*---------------------------------------------------------------------------------------------*/
                totalExpandedGroups = totalExpandedGroups * finalDateRangeList.Length;

                /*---------------------------------------------------------------------------------------------*/
                //let's expand the groups
                /*---------------------------------------------------------------------------------------------*/
                #region
                int totalExpandedGroupIndex = -1;
                this.ExpandedGroupList = new GenreAnalysisReportGroup[totalExpandedGroups];

                int masterGroupCounter = 0;
                int subGroupCounter = 0;

                if (this.GroupDateThenStationOption)
                {
                    for (int dateCounter = 0; dateCounter < finalDateRangeList.Length; dateCounter++)
                    {
                        DateRange dateRange = finalDateRangeList[dateCounter];

                        masterGroupCounter++;
                        subGroupCounter = 0;



                        for (int groupCounter = 0; groupCounter < this.GroupList.Length; groupCounter++)
                        {
                            CMM.GenreAnalysisReportGroup reportGroup = this.GroupList[groupCounter].DeepCopy();

                            switch (reportGroup.GroupTypeID)
                            {
                                case GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                                    for (int stationCounter = 0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                                    {
                                        CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];

                                        totalExpandedGroupIndex++;
                                        this.ExpandedGroupList[totalExpandedGroupIndex] = new GenreAnalysisReportGroup();
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupTypeID = GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL;
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupName = reportGroup.GroupName;

                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList = new GenreAnalysisReportGroupStation[1];
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList[0] = new GenreAnalysisReportGroupStation();
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList[0].CMMStationID = groupStation.CMMStationID;

                                        this.ExpandedGroupList[totalExpandedGroupIndex].DateRange = dateRange;

                                        subGroupCounter++;
                                        this.ExpandedGroupList[totalExpandedGroupIndex].MasterGroup = masterGroupCounter;
                                        this.ExpandedGroupList[totalExpandedGroupIndex].SubGroup = subGroupCounter;

                                    }
                                    break;
                                default:
                                    totalExpandedGroupIndex++;
                                    this.ExpandedGroupList[totalExpandedGroupIndex] = new GenreAnalysisReportGroup();

                                    this.ExpandedGroupList[totalExpandedGroupIndex] = reportGroup;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].DateRange = dateRange;

                                    subGroupCounter++;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].MasterGroup = masterGroupCounter;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].SubGroup = subGroupCounter;

                                    break;

                            }
                        }
                    }
                }
                else
                {
                    for (int groupCounter = 0; groupCounter < this.GroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup reportGroup = this.GroupList[groupCounter].DeepCopy();

                        switch (reportGroup.GroupTypeID)
                        {
                            case GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                                for (int stationCounter = 0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                                {
                                    CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];
                                    masterGroupCounter++;
                                    subGroupCounter = 0;

                                    for (int dateCounter = 0; dateCounter < finalDateRangeList.Length; dateCounter++)
                                    {
                                        DateRange dateRange = finalDateRangeList[dateCounter];
                                        totalExpandedGroupIndex++;
                                        this.ExpandedGroupList[totalExpandedGroupIndex] = new GenreAnalysisReportGroup();
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupTypeID = GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL;
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupName = reportGroup.GroupName;

                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList = new GenreAnalysisReportGroupStation[1];
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList[0] = new GenreAnalysisReportGroupStation();
                                        this.ExpandedGroupList[totalExpandedGroupIndex].GroupStationList[0].CMMStationID = groupStation.CMMStationID;

                                        this.ExpandedGroupList[totalExpandedGroupIndex].DateRange = dateRange;

                                        this.ExpandedGroupList[totalExpandedGroupIndex].MasterGroup = masterGroupCounter;
                                        this.ExpandedGroupList[totalExpandedGroupIndex].SubGroup = subGroupCounter;
                                    }

                                }
                                break;
                            default:
                                masterGroupCounter++;
                                subGroupCounter = 0;

                                for (int dateCounter = 0; dateCounter < finalDateRangeList.Length; dateCounter++)
                                {

                                    DateRange dateRange = finalDateRangeList[dateCounter];
                                    totalExpandedGroupIndex++;
                                    this.ExpandedGroupList[totalExpandedGroupIndex] = new GenreAnalysisReportGroup();

                                    this.ExpandedGroupList[totalExpandedGroupIndex] = reportGroup;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].DateRange = dateRange;

                                    subGroupCounter++;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].MasterGroup = masterGroupCounter;
                                    this.ExpandedGroupList[totalExpandedGroupIndex].SubGroup = subGroupCounter;
                                }
                                break;

                        }
                    }
                }
                #endregion

                /*---------------------------------------------------------------------------------------------*/
                //expand the date range list in case there is 
                /*---------------------------------------------------------------------------------------------*/
                this.UniqueStationList = CMM.GenreAnalysisReport.UniqueStation.BuildUniqueStationList(this);

                /*---------------------------------------------------------------------------------------------*/
                //now get all the airplay logs for each group
                /*---------------------------------------------------------------------------------------------*/
                #region
                for (int groupCounter = 0; groupCounter < this.ExpandedGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = this.ExpandedGroupList[groupCounter];

                    /*--------------------------------------------------------------------------------------*/
                    //The MASTER GTROUP STATION will either be the first station in the list, or the onlly
                    //station in the list.  Get the station, Mediabase Station
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    CMM.GenreAnalysisReportGroupStation masterGroupStation = reportGroup.GroupStationList[0];
                    masterGroupStation.CMMStation = new Station(masterGroupStation.CMMStationID);
                    CMM.Station masterCMMStation = masterGroupStation.CMMStation;
                    CMM.Mediabase.MediabaseStation masterMediabaseStation = new Mediabase.MediabaseStation(masterCMMStation.MediabaseStationID);
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Get Airplay Logs for each station, spins to date, and create unique lists
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    for (int stationCounter = 0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                    {
                        /*--------------------------------------------------------------------------------------*/
                        //get the variables to work with
                        /*--------------------------------------------------------------------------------------*/
                        #region
                        CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];
                        groupStation.CMMStation = new Station(groupStation.CMMStationID);
                        groupStation.CMMStation.FormatInformation = new Format(groupStation.CMMStation.FormatID);
                        CMM.Mediabase.MediabaseStation mediabaseStation = new MediabaseStation(groupStation.CMMStation.MediabaseStationID);
                        #endregion

                        /*--------------------------------------------------------------------------------------*/
                        //get the airplay logs, and filter out based on settings
                        /*--------------------------------------------------------------------------------------*/
                        #region
                        //get by date range
                        groupStation.AirplayLogs = CMM.MediabaseAirPlayLogs.GetStationDailySpinsMediabase(mediabaseStation.MediabaseStationID, reportGroup.DateRange.StartDate, reportGroup.DateRange.EndDate);

                        //filter out the airlogs based on the day part
                        groupStation.AirplayLogs = MediabaseAirPlayLogs.FilterOutAirplayLogsByDayPart(groupStation.AirplayLogs, this.SpinCountDayPartID);
                        #endregion

                        /*--------------------------------------------------------------------------------------*/
                        //Create Unique Song List
                        /*--------------------------------------------------------------------------------------*/
                        groupStation.SongList = NPG.Song.UniqueSongListFromMediabaseAirplayLogs(groupStation.AirplayLogs);

                        /*--------------------------------------------------------------------------------------*/
                        //Get the Spins To Date
                        /*--------------------------------------------------------------------------------------*/
                        groupStation.SongList = NPG.Song.SetSpinsToDate(groupStation.SongList, groupStation.CMMStation.StationID);

                        /*--------------------------------------------------------------------------------------*/
                        //Set the Earliest First Monitored
                        /*--------------------------------------------------------------------------------------*/
                        groupStation.SongList = NPG.Song.SetEarliestFirstMonitoredDate(groupStation.SongList);


                        /*--------------------------------------------------------------------------------------*/
                        //Combine with any other stations in the group to create a UNIQUE GROUP SONG LIST
                        /*--------------------------------------------------------------------------------------*/
                        reportGroup.GroupSongList = NPG.CombineTwoNPGSongList(reportGroup.GroupSongList, groupStation.SongList, true);
                    }
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Let's set the total spins for the group, and filter out any records
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    for (int songCounter = 0; songCounter < reportGroup.GroupSongList.Length; songCounter++)
                    {
                        NPG.Song npgSong = reportGroup.GroupSongList[songCounter];

                        for (int stationCounter = 0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                        {
                            CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];

                            for (int airplayCounter = 0; airplayCounter < groupStation.AirplayLogs.Length; airplayCounter++)
                            {
                                MediabaseAirPlayLogs airplayLog = groupStation.AirplayLogs[airplayCounter];
                                if (airplayLog.MediabaseSongID == npgSong.MediabaseSongID)
                                {
                                    npgSong.TotalSpins++;
                                }
                            }

                        }                                                          
                    }
                    //filter out Totals 
                    reportGroup.GroupSongList = Array.FindAll(reportGroup.GroupSongList, x => x.TotalSpins >= this.MinSpinsSelectedRange);
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Let's set the TOTAL spins to date for the group
                    //and then filter out any songs that don't meet the critierea
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    for (int songCounter = 0; songCounter < reportGroup.GroupSongList.Length; songCounter ++)
                    {
                        NPG.Song npgSong = reportGroup.GroupSongList[songCounter];

                        for (int stationCounter = 0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                        {
                            CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];

                            for (int stationSongCounter = 0; stationSongCounter< groupStation.SongList.Length; stationSongCounter++)
                            {
                                CMM.NPG.Song stationSong = groupStation.SongList[stationSongCounter];

                                if (npgSong.MediabaseSongID == stationSong.MediabaseSongID)
                                {
                                    npgSong.SpinsToDate += stationSong.SpinsToDate;
                                    npgSong.EarliestFistMonitoredDate = stationSong.EarliestFistMonitoredDate;
                                    break; //we dont' need any more
                                }
                            }
                        }
                    }
                    reportGroup.GroupSongList = Array.FindAll(reportGroup.GroupSongList, x => x.SpinsToDate >= this.MinSpinsToDate);
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Load all the Song Information for the Group List
                    //do it here, because we need to set the GRC valuse
                    /*--------------------------------------------------------------------------------------*/
                    reportGroup.GroupSongList = NPG.Song.LoadAllSongInformation(reportGroup.GroupSongList);

                    /*--------------------------------------------------------------------------------------*/
                    //Set The Genre/Broad Genre Information
                    /*--------------------------------------------------------------------------------------*/
                    reportGroup.GroupSongList = NPG.Song.SetGenreInformation(reportGroup.GroupSongList);
                    reportGroup.GroupSongList = NPG.Song.SetGenreInformationGenreAnalysisOnly(reportGroup.GroupSongList);

                    
                    /*--------------------------------------------------------------------------------------*/
                    //Get GRC Values and filter out any records
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    reportGroup.GroupSongList = NPG.Song.SetGRC(reportGroup.GroupSongList, masterMediabaseStation.MediabaseFormatID);
                    reportGroup.GroupSongList = FilterOutGRC(reportGroup.GroupSongList, this.ShowGold, this.ShowRecurrent, this.ShowCurrent, this.ShowNoGRC);
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Assign the ERAS
                    /*--------------------------------------------------------------------------------------*/
                    #region
                    reportGroup.GroupSongList = AssignEra(this, reportGroup.GroupSongList);
                    #endregion

                    /*--------------------------------------------------------------------------------------*/
                    //Track the Master Bad Genre Songs
                    /*--------------------------------------------------------------------------------------*/
                    this.BadGenreList = CMM.NPG.CombineTwoNPGSongList(this.BadGenreList, reportGroup.GroupSongList, true);

                    /*--------------------------------------------------------------------------------------*/
                    //If we don't want to track the Bad Genres, then remove them from the list
                    /*--------------------------------------------------------------------------------------*/
                    if (this.IgnoreNAGenres)
                    {
                        reportGroup.GroupSongList = Array.FindAll(reportGroup.GroupSongList, x => x.GenreID != Globals.GENRE_NA);
                    }

                    /*--------------------------------------------------------------------------------------*/
                    //If we are doing reports for individual stations, check if we want to load Pop Scores
                    /*--------------------------------------------------------------------------------------*/
                    if (reportGroup.GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL)
                    {
                        //TAA
                        string mostRecentTAADAte = CMM.TAAScore.MostRecentDateByStation(masterCMMStation.StationID);
                        TAAScore[] taaScoreList = CMM.TAAScore.ListByStationByDate(masterCMMStation.StationID, mostRecentTAADAte);
                        reportGroup.GroupSongList = NPG.Song.TagSongsTAAByStationScoreDate(reportGroup.GroupSongList, taaScoreList, masterCMMStation.StationID);

                        /*---------------------------------------------------------------------*/
                        //le'ts see what score data we need to get
                        /*---------------------------------------------------------------------*/
                        if (this.ShowMostRecentCalloutPopScore)
                        {
                            //dionx takes a little bit
                            reportGroup.GroupSongList = NPG.Song.GetMostRecentPopScoreByProjectType(reportGroup.GroupSongList, masterCMMStation.StationID, Globals.CALLOUT);
                        }

                        if (this.ShowMostRecentOMTPopScore)
                        {
                            reportGroup.GroupSongList = NPG.Song.GetMostRecentPopScoreByProjectType(reportGroup.GroupSongList, masterCMMStation.StationID, Globals.OMT);
                        }

                        //initialize a consolidated station record
                        CMM.Station consolidatedStation = new Station();

                        if (this.ShowMostRecentFormatConsolidatedCalloutPopScore)
                        {
                            consolidatedStation = FindConsolidatedStation(Globals.CONSOLIDATED_CALLOUT, masterCMMStation.FormatID);
                            if (consolidatedStation.StationID > 0)
                            {
                                reportGroup.GroupSongList = NPG.Song.GetMostRecentPopScoreByProjectType(reportGroup.GroupSongList, consolidatedStation.StationID, Globals.CONSOLIDATED_CALLOUT);
                            }
                        }

                        if (this.ShowMostRecentFormatConsolidatedOMTPopScore)
                        {
                            consolidatedStation = FindConsolidatedStation(Globals.CONSOLIDATED_OMT, masterCMMStation.FormatID);
                            if (consolidatedStation.StationID > 0)
                            {
                                reportGroup.GroupSongList = NPG.Song.GetMostRecentPopScoreByProjectType(reportGroup.GroupSongList, consolidatedStation.StationID, Globals.CONSOLIDATED_OMT);
                            }
                        }
                    }

                }
                #endregion

                /*---------------------------------------------------------------------------------------------*/
                //build a unique song list for each UNIQUE STATION
                /*---------------------------------------------------------------------------------------------*/
                for (int groupCounter = 0; groupCounter < this.ExpandedGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = this.ExpandedGroupList[groupCounter];

                    for (int counter = 0; reportGroup.GroupStationList.Length > counter; counter++)
                    {
                        GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[counter];
                        for (int uniqueStationCounter = 0; uniqueStationCounter < this.UniqueStationList.Length; uniqueStationCounter++)
                        {
                            UniqueStation uniqueStation = this.UniqueStationList[uniqueStationCounter];

                            if (uniqueStation.CMMStationID == groupStation.CMMStationID)
                            {
                                uniqueStation.SongList = NPG.CombineTwoNPGSongList(uniqueStation.SongList, groupStation.SongList, true);
                            }
                        }
                    }
                }

                /*---------------------------------------------------------------------------------------------*/
                // compute GENRE/BROAD genre counts
                /*---------------------------------------------------------------------------------------------*/
                this.ComputeGenreInformation();

                /*---------------------------------------------------------------------------------------------*/
                // compute ERA counts
                /*---------------------------------------------------------------------------------------------*/
                this.ComputeEraInformation();

                
                /*---------------------------------------------------------------------------------------------*/
                //have the data, let's build the report
                /*---------------------------------------------------------------------------------------------*/
                Excel.GenerateExcelFile(this);
            }
            catch (Exception ex)
            {
                this.ProcessSuccess = false;
                this.ProcessErrorMessage = ex.InnerException.Message;
            }
         
        }


        public static NPG.Song[] FilterOutGRC(NPG.Song[] npgSongList, bool showGold, bool showRecurrent, bool showCurrent, bool showNone)
        {
            for (int songCounter = 0; songCounter < npgSongList.Length; songCounter++)
            {
                NPG.Song npgSong = npgSongList[songCounter];
                npgSong.ValidRecord = false;

                if ((npgSong.GRC == "G") && (showGold))
                {
                    npgSong.ValidRecord = true;
                }

                if ((npgSong.GRC == "R") && (showRecurrent))
                {
                    npgSong.ValidRecord = true;
                }

                if ((npgSong.GRC == "C") && (showCurrent))
                {
                    npgSong.ValidRecord = true;
                }

                if ((npgSong.GRC != "C") && (npgSong.GRC != "R") && (npgSong.GRC != "G"))
                {
                    if (showNone)
                    {
                        npgSong.ValidRecord = true;
                    }
                }

            }
            npgSongList = Array.FindAll(npgSongList, x => x.ValidRecord == true);

            return npgSongList;
        }
        public void GetTotalStations(ref int totalNumStations, ref int totalExpandedGroups)
        {
            if (!this.IsFormatTemplate)
            {
                this.GroupList = CMM.GenreAnalysisReportGroup.List(this.GenreAnalysisReportID);
            }
            else
            {
                //load
                CMM.Station cmmStation = new Station(this.TemplateStationID);
                this.GroupList = new GenreAnalysisReportGroup[1];
                this.GroupList[0] = new GenreAnalysisReportGroup();
                this.GroupList[0].GenreAnalysisReportID = this.GenreAnalysisReportID;
                this.GroupList[0].GroupName = cmmStation.StationName;
                this.GroupList[0].GroupTypeID = GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL;

                this.GroupList[0].GroupStationList = new GenreAnalysisReportGroupStation[1];
                this.GroupList[0].GroupStationList[0] = new GenreAnalysisReportGroupStation();
                this.GroupList[0].GroupStationList[0].CMMStationID = cmmStation.StationID;
            }
            for (int groupCounter = 0; groupCounter < this.GroupList.Length; groupCounter++)
            {
                CMM.GenreAnalysisReportGroup reportGroup = this.GroupList[groupCounter];

                //if it's not a template, we want to load from the initial setup
                if (!this.IsFormatTemplate)
                {
                    reportGroup.GroupStationList = CMM.GenreAnalysisReportGroupStation.List(reportGroup.GenreAnalysisReportGroupID);
                }
                totalNumStations += reportGroup.GroupStationList.Length;

                switch (reportGroup.GroupTypeID)
                {
                    case GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                        totalExpandedGroups += reportGroup.GroupStationList.Length;
                        break;
                    default:
                        totalExpandedGroups++;
                        break;

                }
            }

        }

        public string BuildDayPartHeader()
        {
            CMM.SpinCountDayPart spinCountDayPart = new SpinCountDayPart(this.SpinCountDayPartID);
            string dayPartHeader = "";

            dayPartHeader = Functions.cmm_date(this.StartDate) + "-\n";
            dayPartHeader += Functions.cmm_date(this.EndDate) + "\n";
            dayPartHeader += spinCountDayPart.SpinCountDayPartName;

            if (this.MinSpinsSelectedRange > 0)
            {
                dayPartHeader += "\n(Min " + this.MinSpinsSelectedRange + ")";
            }
            return dayPartHeader;
        }
        public string BuildSpinsToDateHeader()
        {
            string headerName = "";

            headerName = "Spins To\nDate";

            if (this.MinSpinsToDate > 0)
            {
                headerName += "\n(Min " + this.MinSpinsToDate + ")";
            }
            return headerName;
        }

        public int NumberHeaderColumnsToShow()
        {
            int numColumns = 0;

            if (this.ShowMostRecentCalloutPopScore)
            {
                numColumns++;

                if (this.ShowMostRecentCalloutPopDate)
                {
                    numColumns++;

                }
            }
            if (this.ShowMostRecentFormatConsolidatedCalloutPopScore)
            {
                numColumns++;
                if (this.ShowMostRecentFormatConsolidatedCalloutPopDate)
                {
                    numColumns++;
                }
            }

            if (this.ShowMostRecentOMTPopScore)
            {
                numColumns++;

                if (this.ShowMostRecentOMTPopDate)
                {
                    numColumns++;

                }
            }
            if (this.ShowMostRecentFormatConsolidatedOMTPopScore)
            {
                numColumns++;
                if (this.ShowMostRecentFormatConsolidatedOMTPopDate)
                {
                    numColumns++;
                }
            }

            return numColumns;
        }
        public static CMM.Station FindConsolidatedStation(int projectTypeID, int formatID)
        {
            //get list of consolidated stations
            CMM.Station[] stationList = CMM.ConsolidatedProcessing.ListOfAvailableStations(projectTypeID);

            CMM.Station checkStation = new Station();
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];

                if (cmmStation.FormatID == formatID)
                {
                    return cmmStation;
                }
            }

            return checkStation;
        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* Email
        /*************************************************************************/
        #region     
        public void SendReportEmail()
        {
            //build the new email
            Email email = new Email(Email.CONNECT, 271);

            //and who to send it to
            Personnel personnel = new Personnel(this.PersonnelID);

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.To = personnel.Email;

            //get the download log
            CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
            email.Message = Functions.cmm_replace(email.Message, "[DOWNLOAD_LINK]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Genre Analysis Report"));
            email.CriticalMassMediaAppID = GenreAnalysisReport.CriticalMassMediaAppID;
            email.Send();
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
        public void SendBadReportEmail()
        {
            //build the new email
            Email email = new Email(Email.CONNECT, 275);

            //and who to send it to
            Personnel personnel = new Personnel(this.PersonnelID);

            //make updates to subject and message
            email.Subject = Functions.cmm_replace(email.Subject, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_NAME]", this.ReportName);
            email.Message = Functions.cmm_replace(email.Message, "[ERROR_MESSAGE]", this.ProcessErrorMessage);
            email.To = personnel.Email;
            email.CriticalMassMediaAppID = GenreAnalysisReport.CriticalMassMediaAppID;
            email.Send();
        }
        #endregion
        /*************************************************************************/


        public class Data
        {
            public int StationID = 0;
            public CMM.Station CMMStation = null;
            public CMM.MediabaseAirPlayLogs[] AirplayLogs = null;

            public Data() { }

        }


        public class DateRange
        {
            public string StartDate = "";
            public string EndDate = "";
            public int GenreAnalysisReportDateID = 0;
            public int GenreAnalysisReportDateOptionID = 0;

            public string WriteDateRange = "";
            public string WriteDateRangeType = "";

            public bool ValidRecord = false;
            public bool MostRecentDateFirst = false;

            public DateRange()
            {
            }

            public static DateRange[] Initialize(CMM.GenreAnalysisReportDate[] reportDateList)
            {
                DateRange[] dateRangeList = new DateRange[500];
                for (int counter = 0; counter < dateRangeList.Length; counter++)
                {
                    dateRangeList[counter] = new DateRange();
                }

                int recordCounter = -1;
                for (int dateRangeCounter = 0; dateRangeCounter < reportDateList.Length; dateRangeCounter++)
                {
                    CMM.GenreAnalysisReportDate reportDate = reportDateList[dateRangeCounter];

                    //dionx
                    if (reportDate.BreakoutWeekly)
                    {
                        if (reportDate.MostRecentDateFirst)
                        {
                            //otherwise breakout weekly monday to sunday
                            string processEndDate = reportDate.EndDate;
                            bool continueProcess = true;
                            do
                            {
                                //let's get the sunday date
                                string tempDate = Functions.DateAdd(processEndDate, "d", -6);
                                string mondaysDate = Functions.cmm_mondaysDate(tempDate);

                                recordCounter++;
                                dateRangeList[recordCounter].StartDate = mondaysDate;
                                dateRangeList[recordCounter].EndDate = processEndDate;
                                dateRangeList[recordCounter].ValidRecord = true;
                                dateRangeList[recordCounter].GenreAnalysisReportDateOptionID = reportDate.GenreAnalysisReportDateOptionID;
                                dateRangeList[recordCounter].GenreAnalysisReportDateID = reportDate.GenreAnalysisReportDateID;

                                dateRangeList[recordCounter].WriteDateRangeType = "Weekly Breakout";
                                dateRangeList[recordCounter].WriteDateRange = dateRangeList[recordCounter].StartDate + "-" + dateRangeList[recordCounter].EndDate;
                                dateRangeList[recordCounter].MostRecentDateFirst = reportDate.MostRecentDateFirst;


                                int dateDiff = Functions.cmm_dateDiff(reportDate.StartDate, mondaysDate);
                                if (dateDiff >= 0)
                                {
                                    continueProcess = false;
                                    dateRangeList[recordCounter].StartDate = reportDate.StartDate;
                                }
                                else
                                {
                                    processEndDate = Functions.DateAdd(mondaysDate, "d", -1);
                                }


                            }
                            while (continueProcess);
                        }
                        else
                        {
                            //latest to most recent
                            //otherwise breakout weekly monday to sunday
                            string processStartDate = reportDate.StartDate;
                            bool continueProcess = true;
                            do
                            {



                                //let's get the sunday date
                                string tempDate = Functions.DateAdd(processStartDate, "d", 7);
                                string sundaysDate = Functions.cmm_sundaysDate(tempDate);

                                recordCounter++;
                                dateRangeList[recordCounter].StartDate = processStartDate;
                                dateRangeList[recordCounter].EndDate = sundaysDate;
                                dateRangeList[recordCounter].ValidRecord = true;
                                dateRangeList[recordCounter].GenreAnalysisReportDateOptionID = reportDate.GenreAnalysisReportDateOptionID;
                                dateRangeList[recordCounter].GenreAnalysisReportDateID = reportDate.GenreAnalysisReportDateID;

                                CMM.GenreAnalysisReportDateOption dateOption = new GenreAnalysisReportDateOption(reportDate.GenreAnalysisReportDateOptionID);
                                dateRangeList[recordCounter].WriteDateRangeType = dateOption.GenreAnalysisReportDateOptionName;
                                dateRangeList[recordCounter].WriteDateRange = dateRangeList[recordCounter].StartDate + "-" + dateRangeList[recordCounter].EndDate;
                                dateRangeList[recordCounter].MostRecentDateFirst = reportDate.MostRecentDateFirst;

                                int dateDiff = Functions.cmm_dateDiff(reportDate.EndDate, sundaysDate);
                                if (dateDiff <= 0)
                                {
                                    continueProcess = false;
                                    dateRangeList[recordCounter].EndDate = reportDate.EndDate;
                                }
                                else
                                {
                                    processStartDate = Functions.DateAdd(sundaysDate, "d", 1);
                                }


                            }
                            while (continueProcess);
                        }
                    }
                    else
                    {
                        recordCounter++;
                        dateRangeList[recordCounter] = new DateRange();
                        dateRangeList[recordCounter].StartDate = reportDate.StartDate;
                        dateRangeList[recordCounter].EndDate = reportDate.EndDate;
                        dateRangeList[recordCounter].GenreAnalysisReportDateOptionID = reportDate.GenreAnalysisReportDateOptionID;
                        dateRangeList[recordCounter].GenreAnalysisReportDateID = reportDate.GenreAnalysisReportDateID;
                        dateRangeList[recordCounter].ValidRecord = true;


                        CMM.GenreAnalysisReportDateOption dateOption = new GenreAnalysisReportDateOption(reportDate.GenreAnalysisReportDateOptionID);
                        dateRangeList[recordCounter].WriteDateRangeType = dateOption.GenreAnalysisReportDateOptionName;
                        dateRangeList[recordCounter].WriteDateRange = reportDate.StartDate + "-" + reportDate.EndDate;
                    }
                }
               
                dateRangeList = FilterOutBadRecords(dateRangeList);
                return dateRangeList;

            }

            public static DateRange[] FilterOutBadRecords(DateRange[] dateRangeList)
            {
                dateRangeList = Array.FindAll(dateRangeList, x => x.ValidRecord);
                return dateRangeList;
            }

        }




        public class EraData
        {
            public CMM.EraType EraType = null;
            public int EraSpins = 0;
            public double EraSpinPercentage = 0;
            public int NumSongs = 0;

            public EraData() { }


            public void ComputeEraSpins(NPG.Song[] songList)
            {
                //filter out all songs by genre
                NPG.Song[] filterSongList = Array.FindAll(songList, x => x.EraTypeID == this.EraType.EraTypeID);

                for (int songCounter = 0; songCounter < filterSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = filterSongList[songCounter];

                    this.EraSpins += npgSong.TotalSpins;

                }

                this.NumSongs = filterSongList.Length;

            }
            public static EraData[] ComputeEraSpinsPercentage(EraData[] eraDataList)
            {
                int totalSpins = 0;

                for (int counter = 0; counter < eraDataList.Length; counter++)
                {
                    EraData eraData = eraDataList[counter];
                    totalSpins += eraData.EraSpins;
                }

                for (int counter = 0; counter < eraDataList.Length; counter++)
                {
                    EraData eraData = eraDataList[counter];

                    double eraSpinPercentage = Functions.cmm_divide(eraData.EraSpins, totalSpins);
                    eraData.EraSpinPercentage = eraSpinPercentage;

                }

                return eraDataList;
            }

            public static EraData FindEraData(EraData[] eraDataList, int eraTypeID)
            {
                for (int counter = 0; counter < eraDataList.Length; counter++)
                {
                    EraData checkEraData = eraDataList[counter];
                    if (checkEraData.EraType.EraTypeID == eraTypeID)
                    {
                        return checkEraData;
                    }
                }

                //if we didn't find anything
                EraData findEraData = new EraData();
                findEraData.EraType = new EraType();
                    
                return findEraData;
            }
            public static EraType[] BuildMasterEraTypeList(CMM.GenreAnalysisReport report)
            {
                CMM.EraType[] eraTypeList = Array.FindAll(report.MasterEraTypeList, x => x.EraTypeID > 0);

                for (int counter = 0; counter < eraTypeList.Length; counter++)
                {
                    CMM.EraType eraType = eraTypeList[counter];
                    eraType.ValidRecord = false;

                    for (int groupCounter = 0; groupCounter < report.ExpandedGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[groupCounter];

                        for (int eraCounter = 0; eraCounter < reportGroup.EraDataList.Length; eraCounter++)
                        {
                            CMM.GenreAnalysisReport.EraData eraData = reportGroup.EraDataList[eraCounter];

                            if (eraData.EraSpins > 0)
                            {

                                CMM.EraType checkEraType = eraData.EraType;

                                if (eraType.EraTypeID == checkEraType.EraTypeID)
                                {
                                    eraType.ValidRecord = true;
                                }
                            }
                        }
                    }
                }

                eraTypeList = Array.FindAll(eraTypeList, x => x.ValidRecord == true);

                //now sort it based on first group only
                if (report.ExpandedGroupList.Length > 0)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[0];

                    int showOrder = 0;
                    for (int counter = 0; counter < reportGroup.EraDataList.Length; counter++)
                    {
                        CMM.GenreAnalysisReport.EraData eraData = reportGroup.EraDataList[counter];

                        for (int eraCounter = 0; eraCounter < eraTypeList.Length; eraCounter++)
                        {
                            CMM.EraType eraType = eraTypeList[eraCounter];

                            if (eraData.EraType.EraTypeID == eraType.EraTypeID)
                            {
                                showOrder++;
                                eraType.ShowOrder = showOrder;
                                break;

                            }
                        }
                    }

                }

                eraTypeList = eraTypeList.OrderBy(a => a.ShowOrder).ToList().ToArray();

                return eraTypeList;
            }
        }
        public class GenreData
        {
            public CMM.Genre Genre = null;
            public int GenreSpins = 0;
            public double GenreSpinPercentage = 0;
            public int NumSongs = 0;

            public GenreData() { }


            public void ComputeGenreSpins(NPG.Song[] songList)
            {
                //filter out all songs by genre
                NPG.Song[] filterSongList = Array.FindAll(songList, x => x.GenreID == this.Genre.GenreID);

                for (int songCounter = 0; songCounter < filterSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = filterSongList[songCounter];
                    this.GenreSpins += npgSong.TotalSpins;
                }
                this.NumSongs = filterSongList.Length;

            }
            public static GenreData[] ComputeGenreSpinsPercentage(GenreData[] genreDataList)
            {
                int totalSpins = 0;

                for (int counter = 0; counter < genreDataList.Length; counter++)
                {
                    GenreData genreData = genreDataList[counter];
                    totalSpins += genreData.GenreSpins;
                }

                for (int counter = 0; counter < genreDataList.Length; counter++)
                {
                    GenreData genreData = genreDataList[counter];

                    double genreSpinPercentage = Functions.cmm_divide(genreData.GenreSpins, totalSpins);
                    genreData.GenreSpinPercentage = genreSpinPercentage;

                }

                return genreDataList;
            }
            public static Genre[] GetMasterGenreList(CMM.GenreAnalysisReport report)
            {
                CMM.Genre[] genreList = CMM.Genre.List();

                for (int counter = 0; counter < genreList.Length; counter++)
                {
                    CMM.Genre genre = genreList[counter];
                    genre.ValidRecord = false;

                    for (int groupCounter = 0;  groupCounter <report.ExpandedGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[groupCounter];

                        for (int genreCounter = 0; genreCounter < reportGroup.GenreDataList.Length; genreCounter++)
                        {
                            CMM.GenreAnalysisReport.GenreData genreData = reportGroup.GenreDataList[genreCounter];

                            CMM.Genre checkGenre = genreData.Genre;

                            if (genre.GenreID == checkGenre.GenreID)
                            {
                                genre.ValidRecord = true;
                            }
                        }
                    }
                }

                genreList = Array.FindAll(genreList, x => x.ValidRecord == true);

                //now sort it based on first group only
                if (report.ExpandedGroupList.Length > 0)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[0];

                    int showOrder = 0;
                    for (int counter = 0; counter < reportGroup.GenreDataList.Length; counter++)
                    {
                        CMM.GenreAnalysisReport.GenreData genreData = reportGroup.GenreDataList[counter];

                        for (int genreCounter = 0; genreCounter < genreList.Length; genreCounter++)
                        {
                            CMM.Genre genre = genreList[genreCounter];

                            if (genre.GenreID == genreData.Genre.GenreID)
                            {
                                showOrder++;
                                genre.ShowOrder = showOrder;
                                break;

                            }
                        }
                    }

                }

                genreList = genreList.OrderBy(a => a.ShowOrder).ToList().ToArray();

                return genreList;
            }
            public static GenreData FindGenreData(GenreData[] genreDataList, int genreID)
            {
                for (int counter = 0; counter < genreDataList.Length; counter++)
                {
                   GenreData checkGenreData = genreDataList[counter];
                    if (checkGenreData.Genre.GenreID == genreID)
                    {
                        return checkGenreData;
                    }
                }

                //if we didn't find anything
                GenreData findGenreData = new GenreData();
                findGenreData.Genre = new Genre();
                return findGenreData;
            }
        }
        public class BroadGenreData
        {
            public CMM.GenreBroad BroadGenre = null;
            public int BroadGenreSpins = 0;
            public double BroadGenreSpinPercentage = 0;
            public int BroadGenreTotalSongs = 0;

            public BroadGenreData() { }


            public void ComputeBroadGenreSpins(NPG.Song[] songList)
            {
                //filter out all songs by genre
                NPG.Song[] filterSongList = Array.FindAll(songList, x => x.BroadGenreID == this.BroadGenre.GenreBroadID);

                for (int songCounter = 0; songCounter < filterSongList.Length; songCounter++)
                {
                    NPG.Song npgSong = filterSongList[songCounter];

                    this.BroadGenreSpins += npgSong.TotalSpins;                    
                }

                this.BroadGenreTotalSongs = filterSongList.Length; 
            }


            public static BroadGenreData Find(BroadGenreData[] broadGenreList, int broadGenreID)
            {
                for (int counter = 0; counter < broadGenreList.Length; counter++)
                {
                    BroadGenreData checkBroadGenreData = broadGenreList[counter];
                    if (checkBroadGenreData.BroadGenre.GenreBroadID == broadGenreID)
                    {
                        return checkBroadGenreData;
                    }
                }

                //if we didn't find anything
                BroadGenreData findBroadGenreData = new BroadGenreData();
                findBroadGenreData.BroadGenre = new GenreBroad();
                return findBroadGenreData;
            }

            public static BroadGenreData[] ComputeBroadGenreSpinsPercentage(BroadGenreData[] broadGenreDataList)
            {
                int totalSpins = 0;

                for (int counter = 0; counter < broadGenreDataList.Length; counter++)
                {
                    BroadGenreData broadGenreData = broadGenreDataList[counter];
                    totalSpins += broadGenreData.BroadGenreSpins;
                }

                for (int counter = 0; counter < broadGenreDataList.Length; counter++)
                {
                    BroadGenreData broadGenreData = broadGenreDataList[counter];

                    double genreSpinPercentage = Functions.cmm_divide(broadGenreData.BroadGenreSpins, totalSpins);
                    broadGenreData.BroadGenreSpinPercentage = genreSpinPercentage;

                }

                return broadGenreDataList;
            }

            public static GenreBroad[] GetMasterBroadGenreList(CMM.GenreAnalysisReport report)
            {
                CMM.GenreBroad[] broadGenreList = CMM.GenreBroad.List();

                for (int counter = 0; counter < broadGenreList.Length; counter++)
                {
                    CMM.GenreBroad broadGenre = broadGenreList[counter];
                    broadGenre.ValidRecord = false;

                    for (int groupCounter = 0; groupCounter < report.ExpandedGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[groupCounter];

                        for (int broadGenreCounter = 0; broadGenreCounter < reportGroup.GenreBroadDataList.Length; broadGenreCounter++)
                        {
                            CMM.GenreAnalysisReport.BroadGenreData broadGenreData = reportGroup.GenreBroadDataList[broadGenreCounter];

                            CMM.GenreBroad checkBroadGenre = broadGenreData.BroadGenre;

                            if (broadGenre.GenreBroadID == checkBroadGenre.GenreBroadID)
                            {
                                broadGenre.ValidRecord = true;
                            }
                        }
                    }
                }

                broadGenreList = Array.FindAll(broadGenreList, x => x.ValidRecord == true);

                //now sort it based on first group only
                if (report.ExpandedGroupList.Length > 0)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[0];

                    int showOrder = 0;
                    for (int counter = 0; counter < reportGroup.GenreBroadDataList.Length; counter++)
                    {
                        CMM.GenreAnalysisReport.BroadGenreData broadGenreData = reportGroup.GenreBroadDataList[counter];

                        for (int genreCounter = 0; genreCounter < broadGenreList.Length; genreCounter++)
                        {
                            CMM.GenreBroad genreBroad = broadGenreList[genreCounter];

                            if (broadGenreData.BroadGenre.GenreBroadID == genreBroad.GenreBroadID)
                            {
                                showOrder++;
                                genreBroad.ShowOrder = showOrder;
                                break;

                            }
                        }
                    }

                }

                broadGenreList = broadGenreList.OrderBy(a => a.ShowOrder).ToList().ToArray();

                return broadGenreList;
            }

            public static GenreBroad[] CheckBroadGenreComboName(GenreBroad[] filteredGenreBroadList)
            {
                CMM.GenreBroad[] masterGenreBroadList = CMM.GenreBroad.List();

                for (int counter = 0; counter  < filteredGenreBroadList.Length; counter++)
                {
                    GenreBroad filterGenreBroad = filteredGenreBroadList[counter];

                    //let's see if there is any others that map to it
                    for (int subCounter = 0; subCounter < masterGenreBroadList.Length; subCounter++)
                    {
                        CMM.GenreBroad masterGenreBraod = masterGenreBroadList[subCounter];
                        if (masterGenreBraod.GenreAnalysisMapToBroadGenreID == filterGenreBroad.GenreBroadID)
                        {
                            filterGenreBroad.GenreBroadName += " + " + masterGenreBraod.GenreBroadName;
                        }
                    }
                }

                return filteredGenreBroadList;
            }
        }

        public class UniqueStation
        {

            public int CMMStationID = 0;
            public NPG.Song[] SongList = null;

            public bool ValidRecord = false;
            public UniqueStation()
            {

            }

            public static UniqueStation[] Initialize(int numRecords)
            {
                UniqueStation[] uniqueStationList = new UniqueStation[numRecords];

                for (int counter = 0; counter < uniqueStationList.Length; counter++)
                {
                    uniqueStationList[counter] = new UniqueStation();
                    uniqueStationList[counter].ValidRecord = false;
                }

                return uniqueStationList;
            }

            public static UniqueStation[] SetValidStatus(UniqueStation[] uniqueStationList, bool validStatus)
            {
                for (int counter = 0; counter < uniqueStationList.Length; counter++)
                {
                    uniqueStationList[counter].ValidRecord = validStatus;
                }

                return uniqueStationList;
            }

            public static UniqueStation[] GetValidRecords(UniqueStation[] uniqueStationList)
            {
                uniqueStationList = Array.FindAll(uniqueStationList, x => x.ValidRecord == true);


                return uniqueStationList;
            }
            

            public static UniqueStation[] BuildUniqueStationList(CMM.GenreAnalysisReport report)
            {
                UniqueStation[] uniqueStationList = Initialize(200);

                int arrayIndex = -1;

                for (int counter = 0; counter < report.ExpandedGroupList.Length; counter++)
                {
                    CMM.GenreAnalysisReportGroup reportGroup = report.ExpandedGroupList[counter];

                    for (int stationCounter=  0; stationCounter < reportGroup.GroupStationList.Length; stationCounter++)
                    {
                        CMM.GenreAnalysisReportGroupStation groupStation = reportGroup.GroupStationList[stationCounter];

                        int stationID = groupStation.CMMStationID;

                        bool recordFound = false;
                        for (int uniqueCounter = 0; uniqueCounter < uniqueStationList.Length; uniqueCounter++)
                        {
                            UniqueStation uniqueStation = uniqueStationList[uniqueCounter];
                            if (uniqueStation.CMMStationID == stationID)
                            {
                                recordFound = true;
                            }
                        }

                        if (!recordFound)
                        {
                            arrayIndex++;
                            uniqueStationList[arrayIndex].ValidRecord = true;
                            uniqueStationList[arrayIndex].CMMStationID = stationID;

                        }


                    }
                }

                uniqueStationList = GetValidRecords(uniqueStationList);

                return uniqueStationList;
            }

        }

        /************************************************************************************************/
        /************************************************************************************************/
        public class Connect
        {

            public static bool Access(Personnel personnel)
            {
                bool hasAccess = false;

                if ((personnel.CMMEmployee) || (personnel.GenreAnalysisToolAllAccess))
                {
                    hasAccess = true;
                }

                return hasAccess;
            }
        }
        /************************************************************************************************/
        /************************************************************************************************/
        public class Excel
        {

            /************************************************************************************************/
            public static Genre[] BuildMasterGenreList(CMM.GenreAnalysisReportGroup[] reportGroupList)
            {
                Genre[] finalGenreList = CMM.Genre.List();
                finalGenreList = CMM.Genre.SetValidRecord(finalGenreList, false);

                int showCounter = 0;
                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];

                    for (int dataCounter = 0; dataCounter < showReportGroup.GenreDataList.Length; dataCounter++)
                    {
                        showCounter++;
                        GenreData genreData = showReportGroup.GenreDataList[dataCounter];
                        finalGenreList = CombineGenreList(finalGenreList, genreData.Genre, showCounter);

                    }
                }
                finalGenreList = Array.FindAll(finalGenreList, x => x.ValidRecord == true);
                finalGenreList = finalGenreList.OrderBy(a => a.ShowOrder).ToList().ToArray();
                return finalGenreList;
            }
            public static Genre[] CombineGenreList(Genre[] masterGenreList, Genre addGenre, int showOrder)
            {
                for (int counter = 0; counter < masterGenreList.Length; counter++)
                {
                    CMM.Genre completeGenre = masterGenreList[counter];

                    if (completeGenre.GenreID == addGenre.GenreID)
                    {
                        completeGenre.ValidRecord = true;

                        if (completeGenre.ShowOrder < 0)
                        {
                            completeGenre.ShowOrder = showOrder;
                        }
                    }
                }



                return masterGenreList;
            }
            /************************************************************************************************/


            /************************************************************************************************/
            public static CMM.GenreBroad[] BuildMasterBroadGenreList(CMM.GenreAnalysisReportGroup[] reportGroupList)
            {
                GenreBroad[] finalBroadGenreList = CMM.GenreBroad.List();
                finalBroadGenreList = CMM.GenreBroad.SetValidRecord(finalBroadGenreList, false);

                int showCounter = 0;
                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];

                    for (int dataCounter = 0; dataCounter < showReportGroup.GenreBroadDataList.Length; dataCounter++)
                    {
                        showCounter++;
                        BroadGenreData broadGenreData = showReportGroup.GenreBroadDataList[dataCounter];
                        finalBroadGenreList = CombineBroadGenreList(finalBroadGenreList, broadGenreData.BroadGenre, showCounter);

                    }
                }
                finalBroadGenreList = Array.FindAll(finalBroadGenreList, x => x.ValidRecord == true);
                finalBroadGenreList = finalBroadGenreList.OrderBy(a => a.ShowOrder).ToList().ToArray();
                return finalBroadGenreList;
            }
            public static GenreBroad[] CombineBroadGenreList(CMM.GenreBroad[] masterBroadGenreList, GenreBroad addBroadGenre, int showOrder)
            {
                for (int counter = 0; counter < masterBroadGenreList.Length; counter++)
                {
                    CMM.GenreBroad completeBroadGenre = masterBroadGenreList[counter];

                    if (completeBroadGenre.GenreBroadID == addBroadGenre.GenreBroadID)
                    {
                        completeBroadGenre.ValidRecord = true;
                        completeBroadGenre.ShowOrder = showOrder;

                    }
                }



                return masterBroadGenreList;
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static CMM.EraType[] GetGroupMasterEraTypeList(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList)
            {
                //use the mastser era type list as the starting point
                EraType[] finalEraTypeList = Array.FindAll(report.MasterEraTypeList, x => x.EraTypeID > 0);

                //set all the Valid Record to False
                finalEraTypeList = CMM.EraType.SetValidRecord(finalEraTypeList, false);

                int showCounter = 0;
                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];

                    for (int dataCounter = 0; dataCounter < showReportGroup.EraDataList.Length; dataCounter++)
                    {
                        showCounter++;
                        EraData eraData = showReportGroup.EraDataList[dataCounter];
                        if (eraData.EraSpins > 0)
                        {
                            finalEraTypeList = CombineEraTypeList(finalEraTypeList, eraData.EraType, showCounter);
                        }

                    }
                }
                finalEraTypeList = Array.FindAll(finalEraTypeList, x => x.ValidRecord == true);
                finalEraTypeList = finalEraTypeList.OrderBy(a => a.ShowOrder).ToList().ToArray();
                return finalEraTypeList;
            }
            public static EraType[] CombineEraTypeList(CMM.EraType[] masterEraTypeList, EraType addEraType, int showOrder)
            {
                for (int counter = 0; counter < masterEraTypeList.Length; counter++)
                {
                    CMM.EraType compleEraType = masterEraTypeList[counter];

                    if (compleEraType.EraTypeID == addEraType.EraTypeID)
                    {
                        
                        compleEraType.ValidRecord = true;

                        if (compleEraType.ShowOrder < 0)
                        {
                            compleEraType.ShowOrder = showOrder;
                        }
                    }
                }



                return masterEraTypeList;
            }
            /************************************************************************************************/





            /************************************************************************************************/
            public static NPG.Song[] BuildMasterSongList(CMM.GenreAnalysisReportGroup[] reportGroupList)
            {
                //initialize 20k songs
                NPG.Song[] finalSongList = CMM.NPG.Song.InitializeList(20000);

                int songIndex = -1;
                int showCounter = 0;
                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];

                    for (int dataCounter = 0; dataCounter < showReportGroup.GroupSongList.Length; dataCounter++)
                    {
                        showCounter++;
                        NPG.Song npgSong = showReportGroup.GroupSongList[dataCounter];

                        CMM.NPG.Song findSong = CMM.NPG.Song.FindByMediabaseSongID(finalSongList, npgSong.MediabaseSongID);

                        //if we didn't find song then let's add it to the list
                        if (findSong.MediabaseSongID == 0)
                        {
                            songIndex++;
                            finalSongList[songIndex] = npgSong;
                            finalSongList[songIndex].ValidRecord = true;
                        }
                    }
                }
                finalSongList = Array.FindAll(finalSongList, x => x.ValidRecord == true);
                return finalSongList;
            }

            /************************************************************************************************/

            /************************************************************************************************/
            public static int NumDifferenceColumns(CMM.GenreAnalysisReport report)
            {
                int numDifferenceColumns = 0;

                if (report.ShowSongDifference)
                {
                    numDifferenceColumns++;
                }

                if (report.ShowSpinDifference)
                {
                    numDifferenceColumns++;
                }

                if (report.ShowPercentageDifference)
                {
                    numDifferenceColumns++;
                }
                return numDifferenceColumns;
            }
            public static bool ShowDifferenceColumns(CMM.GenreAnalysisReport report)
            {
                int numDifferenceColumns = NumDifferenceColumns(report);
                bool showDiffernceFields = false;

                if (numDifferenceColumns > 0)
                {
                    showDiffernceFields = true;
                }

                return showDiffernceFields;
            }
            public static double GetPercentage(Genre genre, CMM.GenreAnalysisReportGroup reportGroup)
            {
                int totalSpins = 0;
                int genreSpins = 0;
                double percentageSpins = 0;
                for (int counter = 0; counter < reportGroup.GenreDataList.Length; counter++)
                {
                    CMM.GenreAnalysisReport.GenreData genreData = reportGroup.GenreDataList[counter];

                    totalSpins += genreData.GenreSpins;

                    if (genreData.Genre.GenreID == genre.GenreID)
                    {
                        genreSpins += genreData.GenreSpins;
                    }
                }


                percentageSpins = Functions.cmm_divide(genreSpins, totalSpins);

                return percentageSpins;
            }
            public static double GetPercentage(GenreBroad genreBroad, CMM.GenreAnalysisReportGroup reportGroup)
            {
                double percentageSpins = 0;
                for (int counter = 0; counter < reportGroup.GenreBroadDataList.Length; counter++)
                {
                    CMM.GenreAnalysisReport.BroadGenreData broadGenreData = reportGroup.GenreBroadDataList[counter];

                    if (broadGenreData.BroadGenre.GenreBroadID == genreBroad.GenreBroadID)
                    {
                        percentageSpins = broadGenreData.BroadGenreSpinPercentage;
                        break;
                    }               
                }


               
                return percentageSpins;
            }
            public static double GetPercentage(EraType eraType, CMM.GenreAnalysisReportGroup reportGroup)
            {
                int totalSpins = 0;
                int eraSpins = 0;
                double percentageSpins = 0;

                for (int counter = 0; counter < reportGroup.EraDataList.Length; counter++)
                {
                    CMM.GenreAnalysisReport.EraData eraData = reportGroup.EraDataList[counter];

                    totalSpins += eraData.EraSpins;

                    if (eraData.EraType.EraTypeID == eraType.EraTypeID)
                    {
                        eraSpins += eraData.EraSpins;
                    }
                }


                percentageSpins = Functions.cmm_divide(eraSpins, totalSpins);

                return percentageSpins;
            }
            /************************************************************************************************/

            public static CMMExcel AddStyles(CMM.CMMExcel cmmExcelFile)
            {
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_FOOTER");
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_GREEN");
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_RED");
                cmmExcelFile.CreateStyle("GENRE_REPORT_GENRE_BLUE");

                return cmmExcelFile;
            }

            public static int TotalMergeColumns(bool processDifferenceColumns, int numDifferenceColumns, bool showPreviousDifferencColumn)
            {
                int totalMergeColumns = 3;


                if (processDifferenceColumns)
                {
                    if (showPreviousDifferencColumn)
                    {
                        totalMergeColumns = 3 + (numDifferenceColumns * 2);
                    }
                    else
                    {
                        totalMergeColumns = 3 + (numDifferenceColumns * 2) - 3;
                    }
                }

                return totalMergeColumns;
            }
            public static string GetTabName(CMM.GenreAnalysisReportGroup reportGroup)
            {
                string tabName = "";

                switch (reportGroup.GroupTypeID)
                {
                    case CMM.GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                        if (reportGroup.GroupStationList.Length == 1)
                        {
                            CMM.Station cmmStation = new CMM.Station(reportGroup.GroupStationList[0].CMMStationID);
                            tabName = cmmStation.StationName;
                        }
                        else
                        {
                            tabName = reportGroup.GroupName;
                        }
                        break;
                    default:
                        tabName = reportGroup.GroupName;
                        break;
                }

                tabName = Functions.cmm_left(tabName, 11);

                return tabName;
            }

            public static CMM.GenreAnalysisReportGroup[] GetExcelGroupList(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReportGroup reportGroup)
            {
                CMM.GenreAnalysisReportGroup[] reportGroupList = null;

                switch (reportGroup.GroupTypeID)
                {
                    case GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL:
                        for (int counter = 0; counter < report.ExpandedGroupList.Length; counter++)
                        {
                            CMM.GenreAnalysisReportGroup tempReportGroup = report.ExpandedGroupList[counter];
                            tempReportGroup.ValidRecord = false;

                            if ((tempReportGroup.GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL))
                            {
                                if (tempReportGroup.GroupStationList[0].CMMStationID == reportGroup.GroupStationList[0].CMMStationID)
                                {
                                    tempReportGroup.ValidRecord = true;
                                }
                            }
                        }
                        reportGroupList = Array.FindAll(report.ExpandedGroupList, x => x.ValidRecord == true);
                        break;
                    default:
                        reportGroupList = new GenreAnalysisReportGroup[1];
                        reportGroupList[0] = new GenreAnalysisReportGroup();
                        reportGroupList[0] = reportGroup;
                        break;
                }

                return reportGroupList;
            }



            public static void GenerateExcelFile(CMM.GenreAnalysisReport report)
            {

                int tabCounter = -1;

                //get the full path of the excel
                report.GetFullPath();

                //initialize
                CMM.CMMExcel cmmExcelFile = new CMMExcel(report.FullFilePath, false);
                try
                {
                    cmmExcelFile.SetUser(report.PersonnelID);
                    cmmExcelFile = AddStyles(cmmExcelFile);


                    //Do Genre Summary If Requested
                    if ((report.DoGenreAnalysis) && (report.IncludeGenreSummaryReport))
                    {
                        tabCounter++;
                        Excel.GenerateExcelWorksheet_GenreSummaryReport(cmmExcelFile, report, tabCounter);
                    }

                    //Do Broad Genre Summary If Requested
                    if ((report.DoBroadGenreAnalysis) && (report.IncludeBroadGenreSummaryReport))
                    {
                        tabCounter++;
                        Excel.GenerateExcelWorksheet_BroadGenreSummaryReport(cmmExcelFile, report, tabCounter);
                    }

                    if (report.DoEraAnalysis)
                    {
                        if (report.IncludeEraSummaryReport)
                        {
                            tabCounter++;
                            Excel.GenerateExcelWorksheet_EraSummaryReport(cmmExcelFile, report, tabCounter);
                        }
                    }

                    //now loop through each station
                    for (int stationCounter = 0; stationCounter < report.UniqueStationList.Length; stationCounter++)
                    {
                        //get reference to the unique station
                        UniqueStation uniqueStation = report.UniqueStationList[stationCounter];

                        //filter out the groups with only that station
                        CMM.GenreAnalysisReportGroup[] stationGroupsList = CMM.GenreAnalysisReportGroup.GetGroupsByStationID(report.ExpandedGroupList, uniqueStation.CMMStationID);

                        if (stationGroupsList.Length > 0)
                        {

                            if (report.DoGenreAnalysis)
                            {
                                tabCounter++;
                                Excel.GenerateExcelWorksheet_GenreAnalysisReport(cmmExcelFile, report, stationGroupsList, tabCounter);
                            }

                            if (report.DoBroadGenreAnalysis)
                            {
                                tabCounter++;
                                Excel.GenerateExcelWorksheet_BroadGenreAnalysisReport(cmmExcelFile, report, stationGroupsList, tabCounter);
                            }

                            if (report.DoEraAnalysis)
                            {
                                tabCounter++;
                                Excel.GenerateExcelWorksheet_EraAnalysisReport(cmmExcelFile, report, stationGroupsList, tabCounter);

                            }

                            tabCounter++;
                            Excel.GenerateExcelWorksheet_SongList(cmmExcelFile, report, stationGroupsList, tabCounter);

                        }


                    }

                    for (int groupCounter = 0; groupCounter < report.GroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup reportGroup = report.GroupList[groupCounter];

                        if (reportGroup.GroupTypeID == CMM.GenreAnalysisReport.STATION_GROUP_TYPE_COMBINED)
                        {
                            CMM.GenreAnalysisReportGroup[] processReportGroup = CMM.GenreAnalysisReportGroup.GetGroupsByReportGroupID(report.ExpandedGroupList, reportGroup.GenreAnalysisReportGroupID);



                            if (processReportGroup.Length > 0)
                            {

                                if (report.DoGenreAnalysis)
                                {
                                    tabCounter++;
                                    Excel.GenerateExcelWorksheet_GenreAnalysisReport(cmmExcelFile, report, processReportGroup, tabCounter);

                                }

                                if (report.DoBroadGenreAnalysis)
                                {
                                    tabCounter++;
                                    Excel.GenerateExcelWorksheet_BroadGenreAnalysisReport(cmmExcelFile, report, processReportGroup, tabCounter);

                                }

                                if (report.DoEraAnalysis)
                                {

                                    tabCounter++;
                                    Excel.GenerateExcelWorksheet_EraAnalysisReport(cmmExcelFile, report, processReportGroup, tabCounter);

                                }
                                tabCounter++;
                                Excel.GenerateExcelWorksheet_SongList(cmmExcelFile, report, processReportGroup, tabCounter);


                            }
                        }

                    }


                    if (report.IncludeSperateNAGenreTab)
                    {
                        tabCounter++;
                       Excel.GenerateExcelWorksheet_NoGenreReport(cmmExcelFile, report, tabCounter);
                    }



                    cmmExcelFile.Save();
                    report.ProcessSuccess = true;
                }




                catch (Exception ex)
                {
                    cmmExcelFile.Save();

                    report.ProcessSuccess = false;
                    report.ProcessErrorMessage = "There was a problem creating the excel file: " + ex.Message;
                }
            }



            /******************************************************************************************/
            public static int GetGroupSpins(CMM.GenreAnalysisReportGroup[] groupList, int genreID, int getGroupNumber)
            {
                int groupSpins = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                GenreData findGenreData = GenreData.FindGenreData(filterGroup.GenreDataList, genreID);

                groupSpins = findGenreData.GenreSpins;



                return groupSpins;
            }
            public static int GetGroupSongs(CMM.GenreAnalysisReportGroup[] groupList, int genreID, int getGroupNumber)
            {
                int groupSongs = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                GenreData findGenreData = GenreData.FindGenreData(filterGroup.GenreDataList, genreID);

                groupSongs = findGenreData.NumSongs;



                return groupSongs;
            }
            public static double GetGroupPercentage(CMM.GenreAnalysisReportGroup[] groupList, int genreID, int getGroupNumber)
            {
                double groupPercentage = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                GenreData findGenreData = GenreData.FindGenreData(filterGroup.GenreDataList, genreID);

                groupPercentage = findGenreData.GenreSpinPercentage;



                return groupPercentage;
            }
            /******************************************************************************************/

            /******************************************************************************************/
            public static int GetGroupBroadSpins(CMM.GenreAnalysisReportGroup[] groupList, int broadGenreID, int getGroupNumber)
            {
                int groupSpins = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                BroadGenreData findGenreBroadData = BroadGenreData.Find(filterGroup.GenreBroadDataList, broadGenreID);

                groupSpins = findGenreBroadData.BroadGenreSpins;



                return groupSpins;
            }
            public static int GetGroupBroadSongs(CMM.GenreAnalysisReportGroup[] groupList, int broadGenreID, int getGroupNumber)
            {
                int groupSongs = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                BroadGenreData findGenreBroadData = BroadGenreData.Find(filterGroup.GenreBroadDataList, broadGenreID);

                groupSongs = findGenreBroadData.BroadGenreTotalSongs;



                return groupSongs;
            }
            public static double GetGroupBroadPercentage(CMM.GenreAnalysisReportGroup[] groupList, int broadGenreID, int getGroupNumber)
            {
                double groupPercentage = 0;


                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                //find the genre data for the current genre
                BroadGenreData findGenreBroadData = BroadGenreData.Find(filterGroup.GenreBroadDataList, broadGenreID);

                groupPercentage = findGenreBroadData.BroadGenreSpinPercentage;



                return groupPercentage;
            }
            /******************************************************************************************/

            /******************************************************************************************/
            public static int GetGroupEraTypeSpins(CMM.GenreAnalysisReportGroup[] groupList, int eraTypeID, int getGroupNumber)
            {
                int groupSpins = 0;

                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                EraData findEraData = EraData.FindEraData(filterGroup.EraDataList, eraTypeID);
                groupSpins = findEraData.EraSpins;
                return groupSpins;
            }
            public static int GetGroupEraTypeSongs(CMM.GenreAnalysisReportGroup[] groupList, int eraTypeID, int getGroupNumber)
            {
                int groupSongs = 0;

                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                EraData findEraData = EraData.FindEraData(filterGroup.EraDataList, eraTypeID);
                groupSongs = findEraData.NumSongs;

                return groupSongs;
            }
            public static double GetGroupEraTypePercentage(CMM.GenreAnalysisReportGroup[] groupList, int eraTypeID, int getGroupNumber)
            {
                double groupPercentage = 0;

                CMM.GenreAnalysisReportGroup filterGroup = groupList[getGroupNumber];
                EraData findEraData = EraData.FindEraData(filterGroup.EraDataList, eraTypeID);
                groupPercentage = findEraData.EraSpinPercentage;

                return groupPercentage;
            }
            /******************************************************************************************/


            public static bool ProcessDifferenceColumns(bool showDifferenceColumns, CMM.GenreAnalysisReport.DateRange reportDate, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter)
            {
                //based on where we are, this will determine if it's time to show the differnece fiedls
                bool processDifferenceColumns = false;

                //if we want to show the difference columns
                if (showDifferenceColumns)
                {
                    //need to figure out if it's the reight time to show them
                    //or ignore them
                    #region
                    if (reportDate.MostRecentDateFirst)
                    {
                        if (groupCounter != (reportGroupList.Length - 1))
                        {
                            processDifferenceColumns = true;
                        }
                    }
                    else
                    {
                        if (groupCounter != 0)
                        {
                            processDifferenceColumns = true;
                        }
                    }
                    #endregion
                }

                return processDifferenceColumns;
            }

            public static bool ShowPreviousDifferencColumn(bool showDifferenceColumns, CMM.GenreAnalysisReport.DateRange reportDate, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter)
            {
                //this will decide if we want to show the "Previous Difference Column" which is a duplicate of Original

                //based on where we are, this will determine if it's time to show the differnece fiedls
                bool showPreviousDifferencColum = false;

                //if we want to show the difference columns
                if (showDifferenceColumns)
                {
                    //need to figure out if it's the reight time to show them
                    //or ignore them
                    #region
                    if (reportDate.MostRecentDateFirst)
                    {
                        if (groupCounter != (reportGroupList.Length - 2))
                        {
                            showPreviousDifferencColum = true;
                        }
                    }
                    else
                    {
                        if (groupCounter > 1)
                        {
                            showPreviousDifferencColum = true;
                        }
                    }
                    #endregion
                }

                return showPreviousDifferencColum;
            }

            public static int WriteSpinSongPercentageHeader(CMM.GenreAnalysisReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool processDifferenceColumns, bool showPreviousDifferencColumn)
            {
                //spins section
                #region
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Spins", "", 80);

                if ((processDifferenceColumns) && (report.ShowSpinDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Spins\nDiff\nOrig", "", 80);

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Spins\nDiff\nPrev", "", 80);
                    }
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "% Spins", "", 80);

                if ((processDifferenceColumns) && (report.ShowPercentageDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "% Spins\nDiff\nOrig", "", 80);

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "% Spins\nDiff\nPrev", "", 80);
                    }
                }

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "# Songs*", "", 80);

                if ((processDifferenceColumns) && (report.ShowSongDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "# Songs\nDiff\nOrig", "", 80);

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "# Songs\nDiff\nPrev", "", 80);
                    }
                }
                #endregion


                return columnIndex;
            }
            /******************************************************************************************/
            public static int WriteSpinSongPercentageData(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter, CMM.GenreAnalysisReport.DateRange dateRange, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool processDifferenceColumns, GenreData findGenreData, bool showPreviousDifferencColumn, int reportType)
            {
                int numSpins = findGenreData.GenreSpins;
                int originalSpins = 0;
                int previousSpins = 0;

                double percentageValue = findGenreData.GenreSpinPercentage;
                double originalPercentage = 0;
                double previousPercentage = 0;

                int numSongs = findGenreData.NumSongs;
                int originalSongs = 0;
                int previousSongs = 0;



                if (processDifferenceColumns)
                {
                    if (dateRange.MostRecentDateFirst)
                    {
                        //if we aren't the last group
                        if (groupCounter != (reportGroupList.Length - 1))
                        {
                            previousSpins = GetGroupSpins(reportGroupList, findGenreData.Genre.GenreID, (groupCounter + 1));
                            previousSongs = GetGroupSongs(reportGroupList, findGenreData.Genre.GenreID, (groupCounter + 1));
                            previousPercentage = GetGroupPercentage(reportGroupList, findGenreData.Genre.GenreID, (groupCounter + 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupSpins(reportGroupList, findGenreData.Genre.GenreID, (reportGroupList.Length - 1));
                        originalSongs = GetGroupSongs(reportGroupList, findGenreData.Genre.GenreID, (reportGroupList.Length - 1));
                        originalPercentage = GetGroupPercentage(reportGroupList, findGenreData.Genre.GenreID, (reportGroupList.Length - 1));

                    }
                    else
                    {
                        if (groupCounter != 0)
                        {
                            previousSpins = GetGroupSpins(reportGroupList, findGenreData.Genre.GenreID, (groupCounter - 1));
                            previousSongs = GetGroupSongs(reportGroupList, findGenreData.Genre.GenreID, (groupCounter - 1));
                            previousPercentage = GetGroupPercentage(reportGroupList, findGenreData.Genre.GenreID, (groupCounter - 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupSpins(reportGroupList, findGenreData.Genre.GenreID, 0);
                        originalSongs = GetGroupSongs(reportGroupList, findGenreData.Genre.GenreID, 0);
                        originalPercentage = GetGroupPercentage(reportGroupList, findGenreData.Genre.GenreID, 0);

                    }
                }


                columnIndex = WriteSpinSongPercentageData(report, dateRange, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, numSpins, originalSpins, previousSpins, percentageValue, originalPercentage, previousPercentage, numSongs, originalSongs, previousSongs, showPreviousDifferencColumn, reportType);

                if ((report.IsFormatTemplate) && (report.AutomationReport != null) && (processDifferenceColumns))
                {
                    double percentageDifferece = percentageValue - originalPercentage;

                    CMM.GenreAnalysisAutomationReportTracker automationReportTracker = new GenreAnalysisAutomationReportTracker();
                    automationReportTracker.CMMStationID = report.TemplateStationID;
                    automationReportTracker.CMMFormatID = report.CMMFormat.FormatID;
                    automationReportTracker.AnalysisDate = report.CurrentWeek;
                    automationReportTracker.CompareDate = report.CompareWeek;
                    automationReportTracker.GenreID = findGenreData.Genre.GenreID;
                    automationReportTracker.ChangeAmount = percentageDifferece;
                    automationReportTracker.GenreAnalysisAutomationReportID = report.AutomationReport.GenreAnalysisAutomationReportID;
                    automationReportTracker.Add();
                }

                return columnIndex;
            }

            public static int WriteSpinSongPercentageData(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter, CMM.GenreAnalysisReport.DateRange dateRange, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool processDifferenceColumns, BroadGenreData broadGenreData, bool showPreviousDifferencColumn, int reportType)
            {
                int numSpins = broadGenreData.BroadGenreSpins;
                int originalSpins = 0;
                int previousSpins = 0;

                double percentageValue = broadGenreData.BroadGenreSpinPercentage;
                double originalPercentage = 0;
                double previousPercentage = 0;

                int numSongs = broadGenreData.BroadGenreTotalSongs;
                int originalSongs = 0;
                int previousSongs = 0;



                if (processDifferenceColumns)
                {
                    if (dateRange.MostRecentDateFirst)
                    {
                        //if we aren't the last group
                        if (groupCounter != (reportGroupList.Length - 1))
                        {
                            previousSpins = GetGroupBroadSpins(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter + 1));
                            previousSongs = GetGroupBroadSongs(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter + 1));
                            previousPercentage = GetGroupBroadPercentage(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter + 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupBroadSpins(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (reportGroupList.Length - 1));
                        originalSongs = GetGroupBroadSongs(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (reportGroupList.Length - 1));
                        originalPercentage = GetGroupBroadPercentage(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (reportGroupList.Length - 1));

                    }
                    else
                    {
                        if (groupCounter != 0)
                        {
                            previousSpins = GetGroupBroadSpins(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter - 1));
                            previousSongs = GetGroupBroadSongs(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter - 1));
                            previousPercentage = GetGroupBroadPercentage(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, (groupCounter - 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupBroadSpins(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, 0);
                        originalSongs = GetGroupBroadSongs(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, 0);
                        originalPercentage = GetGroupBroadPercentage(reportGroupList, broadGenreData.BroadGenre.GenreBroadID, 0);

                    }
                }


                columnIndex = WriteSpinSongPercentageData(report, dateRange, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, numSpins, originalSpins, previousSpins, percentageValue, originalPercentage, previousPercentage, numSongs, originalSongs, previousSongs, showPreviousDifferencColumn, reportType);


                if ((report.IsFormatTemplate) && (report.AutomationReport != null) && (processDifferenceColumns))
                {
                    double percentageDifferece = percentageValue - originalPercentage;

                    CMM.GenreAnalysisAutomationReportTracker automationReportTracker = new GenreAnalysisAutomationReportTracker();
                    automationReportTracker.CMMStationID = report.TemplateStationID;
                    automationReportTracker.CMMFormatID = report.CMMFormat.FormatID;
                    automationReportTracker.AnalysisDate = report.CurrentWeek;
                    automationReportTracker.CompareDate = report.CompareWeek;
                    automationReportTracker.BroadGenreID = broadGenreData.BroadGenre.GenreBroadID;
                    automationReportTracker.ChangeAmount = percentageDifferece;
                    automationReportTracker.GenreAnalysisAutomationReportID = report.AutomationReport.GenreAnalysisAutomationReportID;
                    automationReportTracker.Add();

                }
                return columnIndex;
            }


            public static int WriteSpinSongPercentageData(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter, CMM.GenreAnalysisReport.DateRange dateRange, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool processDifferenceColumns, EraData eraData, bool showPreviousDifferencColumn, int reportType)
            {
                int numSpins = eraData.EraSpins;
                int originalSpins = 0;
                int previousSpins = 0;

                double percentageValue = eraData.EraSpinPercentage;
                double originalPercentage = 0;
                double previousPercentage = 0;

                int numSongs = eraData.NumSongs;
                int originalSongs = 0;
                int previousSongs = 0;



                if (processDifferenceColumns)
                {
                    if (dateRange.MostRecentDateFirst)
                    {
                        //if we aren't the last group
                        if (groupCounter != (reportGroupList.Length - 1))
                        {
                            previousSpins = GetGroupEraTypeSpins(reportGroupList, eraData.EraType.EraTypeID, (groupCounter + 1));
                            previousSongs = GetGroupEraTypeSongs(reportGroupList, eraData.EraType.EraTypeID, (groupCounter + 1));
                            previousPercentage = GetGroupEraTypePercentage(reportGroupList, eraData.EraType.EraTypeID, (groupCounter + 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupEraTypeSpins(reportGroupList, eraData.EraType.EraTypeID, (reportGroupList.Length - 1));
                        originalSongs = GetGroupEraTypeSongs(reportGroupList, eraData.EraType.EraTypeID, (reportGroupList.Length - 1));
                        originalPercentage = GetGroupEraTypePercentage(reportGroupList, eraData.EraType.EraTypeID, (reportGroupList.Length - 1));

                    }
                    else
                    {
                        if (groupCounter != 0)
                        {
                            previousSpins = GetGroupEraTypeSpins(reportGroupList, eraData.EraType.EraTypeID, (groupCounter - 1));
                            previousSongs = GetGroupEraTypeSongs(reportGroupList, eraData.EraType.EraTypeID, (groupCounter - 1));
                            previousPercentage = GetGroupEraTypePercentage(reportGroupList, eraData.EraType.EraTypeID, (groupCounter - 1));
                        }

                        //if it's the most recent first, the original is the first group
                        originalSpins = GetGroupEraTypeSpins(reportGroupList, eraData.EraType.EraTypeID, 0);
                        originalSongs = GetGroupEraTypeSongs(reportGroupList, eraData.EraType.EraTypeID, 0);
                        originalPercentage = GetGroupEraTypePercentage(reportGroupList, eraData.EraType.EraTypeID, 0);

                    }
                }


                columnIndex = WriteSpinSongPercentageData(report, dateRange, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, numSpins, originalSpins, previousSpins, percentageValue, originalPercentage, previousPercentage, numSongs, originalSongs, previousSongs, showPreviousDifferencColumn, reportType);


                if ((report.IsFormatTemplate) && (report.AutomationReport != null) && (processDifferenceColumns))
                {
                    double percentageDifferece = percentageValue - originalPercentage;

                    CMM.GenreAnalysisAutomationReportTracker automationReportTracker = new GenreAnalysisAutomationReportTracker();
                    automationReportTracker.CMMStationID = report.TemplateStationID;
                    automationReportTracker.CMMFormatID = report.CMMFormat.FormatID;
                    automationReportTracker.AnalysisDate = report.CurrentWeek;
                    automationReportTracker.CompareDate = report.CompareWeek;
                    automationReportTracker.EraTypeID = eraData.EraType.EraTypeID;
                    automationReportTracker.ChangeAmount = percentageDifferece;
                    automationReportTracker.GenreAnalysisAutomationReportID = report.AutomationReport.GenreAnalysisAutomationReportID;
                    automationReportTracker.Add();
                
                }
                return columnIndex;
            }

            public static int WriteSpinSongPercentageData(CMM.GenreAnalysisReport report, CMM.GenreAnalysisReport.DateRange dateRange, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool showDifference, int spinsValue, int originalSpinsValue, int previousSpinsValue, double percentageValue, double originalPercentageValue, double previousPercentageValue, int numSongsValue, int originalNumSongsValue, int previousNumSongsValue, bool showPreviousDifferencColumn, int reportType)
            {
                string writeStyle = "";

                //write out all the data for that genre
                #region
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, spinsValue);

                if ((showDifference) && (report.ShowSpinDifference))
                {
                    int spinDifference = spinsValue - originalSpinsValue;
                    writeStyle = "";
                    if (report.ColorSpinDifference)
                    {
                        writeStyle = GetDifferenceWriteStyle(spinDifference);
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, spinDifference, "number", writeStyle);

                    if (showPreviousDifferencColumn)
                    {

                        spinDifference = spinsValue - previousSpinsValue;
                        writeStyle = "";
                        if (report.ColorSpinDifference)
                        {
                            writeStyle = GetDifferenceWriteStyle(spinDifference);
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, spinDifference, "number", writeStyle);
                    }
                }

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageValue, "percentage-two-decimal");

                double percentageDifferece = percentageValue - originalPercentageValue;
                double absolutePercentageDifference = Functions.AbsoluteNumber(percentageDifferece);

                if ((showDifference) && (report.ShowPercentageDifference))
                {
                    absolutePercentageDifference = absolutePercentageDifference * 100;

                    writeStyle = "";
                    if (report.ColorPercentageDifference)
                    {
                        writeStyle = GetDifferenceWriteStyle(percentageDifferece);
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageDifferece, "percentage-two-decimal", writeStyle);

                    
                    //dionx
                    double alertPercentage = 0;
                    if (report.IsFormatTemplate)
                    {
                        switch (reportType)
                        {
                            case CMM.GenreAnalysisReport.GENRE_ANALYSIS_REPORT_TYPE_GENRE_ANALYIS:
                                if (report.CMMFormat.GenreAnalysisGenrePlusMinusAlertRange != 0)
                                {
                                    alertPercentage = report.CMMFormat.GenreAnalysisGenrePlusMinusAlertRange;

                                    if (absolutePercentageDifference >= alertPercentage)
                                    {
                                        report.SpinRangeGenreAnalysisAlertTriggered = true;
                                        report.RecordAlertTriggered = true;
                                    }
                                }
                                break;
                            case CMM.GenreAnalysisReport.GENRE_ANALYSIS_REPORT_TYPE_BROAD_GENRE_ANALYIS:
                                if (report.CMMFormat.GenreAnalysisBroadGenrePlusMinusAlertRange != 0)
                                {
                                    alertPercentage = report.CMMFormat.GenreAnalysisBroadGenrePlusMinusAlertRange;

                                    if (absolutePercentageDifference >= alertPercentage)
                                    {
                                        report.SpinRangeBroadGenreAnalysisAlertTriggered = true;
                                        report.RecordAlertTriggered = true;
                                    }
                                }
                                break;
                            case CMM.GenreAnalysisReport.GENRE_ANALYSIS_REPORT_TYPE_ERA_ANALYIS:
                                if (report.CMMFormat.GenreAnalysisEraPlusMinusAlertRange != 0)
                                {
                                    alertPercentage = report.CMMFormat.GenreAnalysisEraPlusMinusAlertRange;

                                    if (absolutePercentageDifference >= alertPercentage)
                                    {
                                        report.SpinRangeEraAnalysisAlertTriggered = true;
                                        report.RecordAlertTriggered = true;
                                    }
                                }
                                break;
                        }
                    
                    }
                    
                    
                    if (showPreviousDifferencColumn)
                    {
                        percentageDifferece = percentageValue - previousPercentageValue;

                        //dionx
                        double absoluteDifference = Functions.AbsoluteNumber(percentageDifferece);
                        
                        writeStyle = "";
                        if (report.ColorPercentageDifference)
                        {
                            writeStyle = GetDifferenceWriteStyle(percentageDifferece);
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageDifferece, "percentage-two-decimal", writeStyle);
                    }
                }

                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, numSongsValue);

                if ((showDifference) && (report.ShowSongDifference))
                {
                    int songDifference = numSongsValue - originalNumSongsValue;
                    writeStyle = "";
                    if (report.ColorSongDifference)
                    {
                        writeStyle = GetDifferenceWriteStyle(songDifference);
                    }
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, songDifference, "number", writeStyle);

                    if (showPreviousDifferencColumn)
                    {
                        songDifference = numSongsValue - previousNumSongsValue;
                        writeStyle = "";
                        if (report.ColorSongDifference)
                        {
                            writeStyle = GetDifferenceWriteStyle(songDifference);
                        }
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, songDifference, "number", writeStyle);
                    }
                }
                #endregion

                return columnIndex;
            }
            /******************************************************************************************/

            public static int WriteSpinSongPercentageSummary(CMM.GenreAnalysisReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, bool processDifferenceColumns, int totalSpins, double totalPercentage, int totalSongs, int totalGroups, bool showPreviousDifferencColumn)
            {
                //write out the summary rowss
                #region

                //spins
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSpins, "number", "GENRE_REPORT_GENRE_FOOTER");
                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, totalGroups, "number", "GENRE_REPORT_GENRE_FOOTER");
                if ((processDifferenceColumns) && (report.ShowSpinDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    }
                }

                //percentage
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalPercentage, "percentage-two-decimal", "GENRE_REPORT_GENRE_FOOTER");
                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                if ((processDifferenceColumns) && (report.ShowPercentageDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    }
                }

                //total songs
                columnIndex++;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, totalSongs, "number", "GENRE_REPORT_GENRE_FOOTER");
                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                if ((processDifferenceColumns) && (report.ShowSongDifference))
                {
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");

                    if (showPreviousDifferencColumn)
                    {
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                        cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    }
                }
                #endregion


                return columnIndex;
            }

            public static int WriteBlankColumn(CMM.GenreAnalysisReport report, CMM.CMMExcel cmmExcelFile, int rowIndex, int columnIndex, CMM.GenreAnalysisReportGroup[] reportGroupList, int groupCounter, bool showHeaderStyle)
            {
                if (report.GroupIncludeColumnSpace)
                {

                    if (groupCounter != (reportGroupList.Length - 1))
                    {
                        columnIndex++;
                        if (showHeaderStyle)
                        {
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                        }
                        else
                        {
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "", "", 10);
                        }


                    }
                }

                return columnIndex;

            }




            /******************************************************************************************/
            /******************************************************************************************/
            public static void GenerateExcelWorksheet_GenreAnalysisReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int workSheetCounter)
            {
                /******************************/
                //Initialize Tab
                /******************************/
                string tabName = GetTabName(reportGroupList[0]);
                tabName += " Genre Analysis";
                tabName = Functions.cmm_left(tabName, 28);
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name

                /******************************/
                //Initialize Variables
                /******************************/
                int columnIndex = -1;
                int rowIndex = -1;
                int headerRow = 2;
                int totalSpins = 0;
                double totalPercentage = 0;
                int totalSongs = 0;
                int totalGroupGenres = 0;
                cmmExcelFile.FreezePane(headerRow + 1, 2);
                bool showDifferenceColumns = ShowDifferenceColumns(report);
                int numDifferenceColumns = NumDifferenceColumns(report);


                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1;

                rowIndex = headerRow;
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Broad Genre", "", 170);

                //show on the first record
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Genre", "Genre", 250);

                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                    DateRange reportDate = localReportGroup.DateRange;

                    localReportGroup.ChartColumnStart = columnIndex;



                    //figure out if we are the point to show difference columns
                    bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    int totalMergeDifferenceColumns = TotalMergeColumns(processDifferenceColumns, numDifferenceColumns, showPreviousDifferencColum);

                    cmmExcelFile.MergeHeaderColumns(rowIndex - 2, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRangeType);
                    cmmExcelFile.MergeHeaderColumns(rowIndex - 1, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRange);

                    //write out the header columns
                    columnIndex = WriteSpinSongPercentageHeader(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, showPreviousDifferencColum);

                    //see if we want to write out the blank column
                    columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, false);
                }
                #endregion

                /******************************/
                //DATA
                /******************************/
                #region
                //Write Out The Genre Data
                Genre[] finalGenreList = BuildMasterGenreList(reportGroupList);

                //loop through all the genre data
                int numReportTriggers = 0;
                for (int genreCounter = 0; genreCounter < finalGenreList.Length; genreCounter++)
                {
                    Genre genre = finalGenreList[genreCounter];
                    GenreBroad genreBroad = new GenreBroad(genre.GenreBroadID);

                    //reset the column/row index
                    columnIndex = -1;
                    rowIndex++;

                    //write out the broad/genre
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreBroad.GenreBroadName);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genre.GenreName);

                    //write out the individual values
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange reportDate = showReportGroup.DateRange;

                        //find the genre data for the current genre
                        GenreData findGenreData = GenreData.FindGenreData(showReportGroup.GenreDataList, genre.GenreID);

                        if (findGenreData.Genre != null)
                        {

                            bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                            bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);

                            //turn off the trigger tracker
                            report.RecordAlertTriggered = false;
                            columnIndex = WriteSpinSongPercentageData(report, reportGroupList, groupCounter, reportDate, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, findGenreData, showPreviousDifferencColum, GENRE_ANALYSIS_REPORT_TYPE_GENRE_ANALYIS);
                            
                            //write out the blank column
                            columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, true);

                        } //null
                    }
                }


                #endregion

                /******************************/
                //SUMMARY Row
                /******************************/
                #region
                if (1 == 1)
                {

                    //initialize the starting locations
                    rowIndex++;
                    columnIndex = -1;

                    //broad genre column
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Num Genres Used", "", "GENRE_REPORT_GENRE_FOOTER");

                    //genre column
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "GENRE_REPORT_GENRE_FOOTER");


                    //again loop through all the report groups
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = showReportGroup.DateRange;

                        //initililze the counters
                        totalSpins = 0;
                        totalPercentage = 0;
                        totalSongs = 0;
                        totalGroupGenres = 0;


                        //loop through all the genre data for that group and get final countes
                        GenreData[] localGenreDataList = showReportGroup.GenreDataList;
                        for (int localCounter = 0; localCounter < localGenreDataList.Length; localCounter++)
                        {
                            GenreData localGenreData = localGenreDataList[localCounter];
                            totalSpins += localGenreData.GenreSpins;
                            totalPercentage += localGenreData.GenreSpinPercentage;
                            totalSongs += localGenreData.NumSongs;

                            if (localGenreData.GenreSpins > 0)
                            {
                                totalGroupGenres++;
                            }

                        }

                        //let's see if we want to prpocess columns
                        bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, dateRange, reportGroupList, groupCounter);
                        bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, dateRange, reportGroupList, groupCounter);

                        //write out the summary
                        columnIndex = WriteSpinSongPercentageSummary(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, totalSpins, totalPercentage, totalSongs, totalGroupGenres, showPreviousDifferencColum);


                        //if we need a blank line
                        if (report.GroupIncludeColumnSpace)
                        {
                            if (groupCounter != (reportGroupList.Length - 1))
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "CMM_HEADER");
                            }
                        }
                    }
                }
                #endregion

                /******************************/
                //NOTES Row
                /******************************/
                rowIndex++;
                rowIndex++;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "* # Songs - Is the number of songs that had spins in that genre (not the number of songs overall in the genre)", "", "");

                /******************************/
                //CREATE CHARTS
                /******************************/
                if (1 == 2)
                {
                    int startChartRow = rowIndex + 2;
                    int topLocation = (startChartRow * 17);
                    int numGenres = finalGenreList.Length;

                    #region

                    //get access to worksheet
                    IWorksheet worksheet = cmmExcelFile.CMMWorkbook.Worksheets[workSheetCounter];

                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = localReportGroup.DateRange;

                        int graphLeftStart = 360 + (550 * groupCounter);

                        // Add Chart at a specified position
                        int chartStartRow = headerRow; //because we want the header column
                        int chartNumRows = numGenres + 1; //becase we need to include the headeR?
                        IShape shape = worksheet.Shapes.AddChart(GrapeCity.Documents.Excel.Drawing.ChartType.Pie, graphLeftStart, topLocation, 500, 500);
                        //   shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart, numGenres+1, 2], RowCol.Columns, true, true);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, 1, numGenres + 1, 1]);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart + 1, numGenres + 1, 1]);
                        shape.Chart.ChartTitle.Text = dateRange.WriteDateRange;
                        ISeries series1 = shape.Chart.SeriesCollection[0];
                        ISeries series2 = shape.Chart.SeriesCollection[1];

                    }
                    #endregion
                }

            }

            public static void GenerateExcelWorksheet_BroadGenreAnalysisReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int workSheetCounter)
            {
                /******************************/
                //Initialize Tab
                /******************************/
                string tabName = GetTabName(reportGroupList[0]);
                tabName += " Broad Analysis";
                tabName = Functions.cmm_left(tabName, 28);
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name

                /******************************/
                //Initialize Variables
                /******************************/
                int columnIndex = -1;
                int rowIndex = -1;
                int headerRow = 2;
                int totalSpins = 0;
                double totalPercentage = 0;
                int totalSongs = 0;
                int totalGroupGenres = 0;
                cmmExcelFile.FreezePane(headerRow + 1, 1);
                bool showDifferenceColumns = ShowDifferenceColumns(report);
                int numDifferenceColumns = NumDifferenceColumns(report);

                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1;

                rowIndex = headerRow;
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Broad Genre", "", 170);

                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                    DateRange reportDate = localReportGroup.DateRange;

                    //set the chart index
                    localReportGroup.ChartColumnStart = columnIndex;

                    //figure out if we are the point to show difference columns
                    bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    int totalMergeDifferenceColumns = TotalMergeColumns(processDifferenceColumns, numDifferenceColumns, showPreviousDifferencColum);

                    cmmExcelFile.MergeHeaderColumns(rowIndex - 2, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRangeType);
                    cmmExcelFile.MergeHeaderColumns(rowIndex - 1, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRange);

                    //write out the header columns
                    columnIndex = WriteSpinSongPercentageHeader(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, showPreviousDifferencColum);

                    //see if we want to write out the blank column
                    columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, false);
                }
                #endregion

                /******************************/
                //DATA
                /******************************/
                #region

                CMM.GenreBroad[] finalBroadGenreList = BuildMasterBroadGenreList(reportGroupList);
                finalBroadGenreList = BroadGenreData.CheckBroadGenreComboName(finalBroadGenreList);

                int numReportTriggers = 0;
                //loop through all the genre data
                for (int broadGenreCounter = 0; broadGenreCounter < finalBroadGenreList.Length; broadGenreCounter++)
                {
                    GenreBroad genreBroad = finalBroadGenreList[broadGenreCounter];

                    //reset the column/row index
                    columnIndex = -1;
                    rowIndex++;

                    //write out the broad/genre
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreBroad.GenreBroadName);

                    //write out the individual values
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange reportDate = showReportGroup.DateRange;

                        //find the genre data for the current genre
                        BroadGenreData findBroadGenreData = BroadGenreData.Find(showReportGroup.GenreBroadDataList, genreBroad.GenreBroadID);

                        bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                        bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);

                        //
                        report.RecordAlertTriggered = false;
                        columnIndex = WriteSpinSongPercentageData(report, reportGroupList, groupCounter, reportDate, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, findBroadGenreData, showPreviousDifferencColum, GENRE_ANALYSIS_REPORT_TYPE_BROAD_GENRE_ANALYIS);
                        
                        //write out the blank column
                        columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, true);

                    }
                }

                #endregion

                /******************************/
                //SUMMARY Row
                /******************************/
                #region
                if (1 == 1)
                {

                    //initialize the starting locations
                    rowIndex++;
                    columnIndex = -1;

                    //broad genre column
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Num Broad Genres Used", "", "GENRE_REPORT_GENRE_FOOTER");

                    //again loop through all the report groups
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = showReportGroup.DateRange;

                        //initililze the counters
                        totalSpins = 0;
                        totalPercentage = 0;
                        totalSongs = 0;
                        totalGroupGenres = 0;


                        //loop through all the genre data for that group and get final countes
                        BroadGenreData[] localBroadGenreDataList = showReportGroup.GenreBroadDataList;
                        for (int localCounter = 0; localCounter < localBroadGenreDataList.Length; localCounter++)
                        {
                            BroadGenreData localBroadGenreData = localBroadGenreDataList[localCounter];
                            totalSpins += localBroadGenreData.BroadGenreSpins;
                            totalPercentage += localBroadGenreData.BroadGenreSpinPercentage;
                            totalSongs += localBroadGenreData.BroadGenreTotalSongs;

                            if (localBroadGenreData.BroadGenreSpins > 0)
                            {
                                totalGroupGenres++;
                            }

                        }

                        //let's see if we want to prpocess columns
                        bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, dateRange, reportGroupList, groupCounter);
                        bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, dateRange, reportGroupList, groupCounter);

                        //write out the summary
                        columnIndex = WriteSpinSongPercentageSummary(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, totalSpins, totalPercentage, totalSongs, totalGroupGenres, showPreviousDifferencColum);


                        //if we need a blank line
                        if (report.GroupIncludeColumnSpace)
                        {
                            if (groupCounter != (reportGroupList.Length - 1))
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "CMM_HEADER");
                            }
                        }
                    }
                }
                #endregion

                /******************************/
                //NOTES Row
                /******************************/
                rowIndex++;
                rowIndex++;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "* # Songs - Is the number of songs that had spins in that genre (not the number of songs overall in the genre)", "", "");


                /******************************/
                //CREATE CHARTS
                /******************************/
                if (1 == 2)
                {

                    /******************************/
                    //CREATE CHARTS
                    /******************************/
                    int startChartRow = rowIndex + 2;
                    int topLocation = (startChartRow * 17);
                    int numBroadGenres = finalBroadGenreList.Length;

                    #region

                    //get access to worksheet
                    IWorksheet worksheet = cmmExcelFile.CMMWorkbook.Worksheets[workSheetCounter];

                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = localReportGroup.DateRange;

                        int graphLeftStart = 360 + (550 * groupCounter);

                        // Add Chart at a specified position
                        int chartStartRow = headerRow; //because we want the header column
                        int chartNumRows = numBroadGenres + 1; //becase we need to include the headeR?
                        IShape shape = worksheet.Shapes.AddChart(GrapeCity.Documents.Excel.Drawing.ChartType.Pie, graphLeftStart, topLocation, 500, 500);
                        //   shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart, numGenres+1, 2], RowCol.Columns, true, true);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, 1, numBroadGenres + 1, 1]);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart + 1, numBroadGenres + 1, 1]);
                        shape.Chart.ChartTitle.Text = dateRange.WriteDateRange;
                        ISeries series1 = shape.Chart.SeriesCollection[0];
                        ISeries series2 = shape.Chart.SeriesCollection[1];

                    }
                    #endregion


                }
            }
            public static void GenerateExcelWorksheet_EraAnalysisReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int workSheetCounter)
            {

                /******************************/
                //Initialize Tab
                /******************************/
                string leadingZero = "_" + Functions.cmm_leadingZeros(workSheetCounter + 1, 2);
                string tabName = GetTabName(reportGroupList[0]);
                tabName += " Era Analysis";
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name

                /******************************/
                //Initialize Variables
                /******************************/
                int columnIndex = -1;
                int rowIndex = -1;
                int headerRow = 2;
                int totalSpins = 0;
                double totalPercentage = 0;
                int totalSongs = 0;
                int totalGroupGenres = 0;
                cmmExcelFile.FreezePane(headerRow + 1, 1);
                bool showDifferenceColumns = ShowDifferenceColumns(report);
                int numDifferenceColumns = NumDifferenceColumns(report);


                /******************************/
                //Header Row
                /******************************/
                #region
                columnIndex = -1;

                rowIndex = headerRow;
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Era", "", 170);

                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                    DateRange reportDate = localReportGroup.DateRange;

                    //set the chart index
                    localReportGroup.ChartColumnStart = columnIndex;

                    //figure out if we are the point to show difference columns
                    bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                    int totalMergeDifferenceColumns = TotalMergeColumns(processDifferenceColumns, numDifferenceColumns, showPreviousDifferencColum);

                    cmmExcelFile.MergeHeaderColumns(rowIndex - 2, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRangeType);
                    cmmExcelFile.MergeHeaderColumns(rowIndex - 1, columnIndex + 1, totalMergeDifferenceColumns, reportDate.WriteDateRange);

                    //write out the header columns
                    columnIndex = WriteSpinSongPercentageHeader(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, showPreviousDifferencColum);

                    //see if we want to write out the blank column
                    columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, false);
                }
                #endregion

                /******************************/
                //DATA
                /******************************/
                #region
                CMM.EraType[] finalEraTypeList = GetGroupMasterEraTypeList(report, reportGroupList);

                //loop through all the genre data
                int numReportTriggers = 0;
                for (int eraTypeCounter = 0; eraTypeCounter < finalEraTypeList.Length; eraTypeCounter++)
                {
                    EraType eraType = finalEraTypeList[eraTypeCounter];

                    //reset the column/row index
                    columnIndex = -1;
                    rowIndex++;

                    //write out the broad/genre
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, eraType.EraTypeName);

                    //write out the individual values
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange reportDate = showReportGroup.DateRange;

                        //find the genre data for the current genre
                        EraData findEraData = EraData.FindEraData(showReportGroup.EraDataList, eraType.EraTypeID);

                        bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, reportDate, reportGroupList, groupCounter);
                        bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, reportDate, reportGroupList, groupCounter);

                        report.RecordAlertTriggered = false;
                        columnIndex = WriteSpinSongPercentageData(report, reportGroupList, groupCounter, reportDate, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, findEraData, showPreviousDifferencColum, GENRE_ANALYSIS_REPORT_TYPE_ERA_ANALYIS);

                        
                        //write out the blank column
                        columnIndex = WriteBlankColumn(report, cmmExcelFile, rowIndex, columnIndex, reportGroupList, groupCounter, true);
                    }
                }

                #endregion

                /******************************/
                //SUMMARY Row
                /******************************/
                #region
                if (1 == 1)
                {

                    //initialize the starting locations
                    rowIndex++;
                    columnIndex = -1;

                    //broad genre column
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Totals", "", "GENRE_REPORT_GENRE_FOOTER");
                    cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "Num Eras Used", "", "GENRE_REPORT_GENRE_FOOTER");

                    //again loop through all the report groups
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        //get reference to the report group
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = showReportGroup.DateRange;

                        //initililze the counters
                        totalSpins = 0;
                        totalPercentage = 0;
                        totalSongs = 0;
                        totalGroupGenres = 0;


                        //loop through all the genre data for that group and get final countes
                        EraData[] eraTypeDataList = showReportGroup.EraDataList;
                        for (int localCounter = 0; localCounter < eraTypeDataList.Length; localCounter++)
                        {
                            EraData eraData = eraTypeDataList[localCounter];
                            totalSpins += eraData.EraSpins;
                            totalPercentage += eraData.EraSpinPercentage;
                            totalSongs += eraData.NumSongs;

                            if (eraData.EraSpins > 0)
                            {
                                totalGroupGenres++;
                            }

                        }

                        //let's see if we want to prpocess columns
                        bool processDifferenceColumns = ProcessDifferenceColumns(showDifferenceColumns, dateRange, reportGroupList, groupCounter);
                        bool showPreviousDifferencColum = ShowPreviousDifferencColumn(showDifferenceColumns, dateRange, reportGroupList, groupCounter);

                        //write out the summary
                        columnIndex = WriteSpinSongPercentageSummary(report, cmmExcelFile, rowIndex, columnIndex, processDifferenceColumns, totalSpins, totalPercentage, totalSongs, totalGroupGenres, showPreviousDifferencColum);


                        //if we need a blank line
                        if (report.GroupIncludeColumnSpace)
                        {
                            if (groupCounter != (reportGroupList.Length - 1))
                            {
                                columnIndex++;
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                                cmmExcelFile.WriteCellData(rowIndex + 1, columnIndex, "", "", "CMM_HEADER");
                            }
                        }
                    }
                }
                #endregion

                /******************************/
                //NOTES Row
                /******************************/
                rowIndex++;
                rowIndex++;
                columnIndex = 0;
                cmmExcelFile.WriteCellData(rowIndex, columnIndex, "* # Songs - Is the number of songs that had spins in that genre (not the number of songs overall in the genre)", "", "");


                /******************************/
                //CREATE CHARTS
                /******************************/
                if (1 == 2)
                {

                    /******************************/
                    //CREATE CHARTS
                    /******************************/
                    int startChartRow = rowIndex + 2;
                    int topLocation = (startChartRow * 17);
                    int numBroadGenres = finalEraTypeList.Length;

                    #region

                    //get access to worksheet
                    IWorksheet worksheet = cmmExcelFile.CMMWorkbook.Worksheets[workSheetCounter];

                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup localReportGroup = reportGroupList[groupCounter];
                        DateRange dateRange = localReportGroup.DateRange;

                        int graphLeftStart = 360 + (550 * groupCounter);

                        // Add Chart at a specified position
                        int chartStartRow = headerRow; //because we want the header column
                        int chartNumRows = numBroadGenres + 1; //becase we need to include the headeR?
                        IShape shape = worksheet.Shapes.AddChart(GrapeCity.Documents.Excel.Drawing.ChartType.Pie, graphLeftStart, topLocation, 500, 500);
                        //   shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart, numGenres+1, 2], RowCol.Columns, true, true);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, 1, numBroadGenres + 1, 1]);
                        shape.Chart.SeriesCollection.Add(worksheet.Range[headerRow, localReportGroup.ChartColumnStart + 1, numBroadGenres + 1, 1]);
                        shape.Chart.ChartTitle.Text = dateRange.WriteDateRange;
                        ISeries series1 = shape.Chart.SeriesCollection[0];
                        ISeries series2 = shape.Chart.SeriesCollection[1];

                    }
                    #endregion


                }

            }



            public static void GenerateExcelWorksheet_SongList(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, CMM.GenreAnalysisReportGroup[] reportGroupList, int workSheetCounter)
            {
                //get the sheet to work with
                string tabName = GetTabName(reportGroupList[0]);
                tabName += " Song List";
                tabName = Functions.cmm_left(tabName, 28);

                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name

                int columnIndex = -1;
                int numHeaderColumns = 0;
                int rowIndex = -1;
                int headerRow = 0;

                int totalColumns = 0;
                int totalSongs = 0;
                cmmExcelFile.FreezePane(headerRow, 3);


                /******************************/
                //Header Row
                /******************************/
                #region
                rowIndex = headerRow;
                columnIndex = -1;

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "MBSID", 100);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "Title", 80);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Year", "year");

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Broad Genre", "Genre", 80);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Genre", "Genre", 80);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Era", "Era", 80);

                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "GRC", "grc");


                if (reportGroupList[0].GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL)
                {
                    columnIndex++;
                    numHeaderColumns++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "TAA", "taa");

                    if (report.ShowMostRecentCalloutPopScore)
                    {
                        columnIndex++;
                        numHeaderColumns++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Callout\nMost Recent\nPop", "", 80);

                        if (report.ShowMostRecentCalloutPopDate)
                        {
                            columnIndex++;
                            numHeaderColumns++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Callout\nMost Recent\nDate", "", 80);
                        }
                    }

                    if (report.ShowMostRecentFormatConsolidatedCalloutPopScore)
                    {
                        columnIndex++;
                        numHeaderColumns++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Format\nConsolidated\nCallout\nPop", "", 80);

                        if (report.ShowMostRecentFormatConsolidatedCalloutPopDate)
                        {
                            columnIndex++;
                            numHeaderColumns++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Format\nConsolidated\nCallout\nDate", "", 80);
                        }
                    }

                    if (report.ShowMostRecentOMTPopScore)
                    {
                        columnIndex++;
                        numHeaderColumns++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "OMT\nMost Recent\nPop", "", 80);

                        if (report.ShowMostRecentOMTPopDate)
                        {
                            columnIndex++;
                            numHeaderColumns++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "OMT\nMost Recent\nDate", "", 80);
                        }
                    }

                    if (report.ShowMostRecentFormatConsolidatedOMTPopScore)
                    {
                        columnIndex++;
                        numHeaderColumns++;
                        cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Format\nConsolidated\nOMT\nPop", "", 80);

                        if (report.ShowMostRecentFormatConsolidatedOMTPopDate)
                        {
                            columnIndex++;
                            numHeaderColumns++;
                            cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Format\nConsolidated\nOMT\nDate", "", 80);
                        }
                    }
                }

                for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                    DateRange dateRange = showReportGroup.DateRange;

                    columnIndex++;
                    numHeaderColumns++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, dateRange.WriteDateRange, "", 115);
                }

                string spinsToDateHader = report.BuildSpinsToDateHeader();
                columnIndex++;
                numHeaderColumns++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, spinsToDateHader, "", 80);
                cmmExcelFile.RowHeight(rowIndex, 85);

                if (report.ShowFirstMonitoredDate)
                {

                    string showFirstMonitoredHeader = "First Monitored\nAll Stations";
                    columnIndex++;
                    numHeaderColumns++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, showFirstMonitoredHeader, "", 80);
                    cmmExcelFile.RowHeight(rowIndex, 85);

                }

                totalColumns = columnIndex;
                #endregion


                /******************************/
                //Data Section
                /******************************/
                #region

                /**********************************************************/
                //get the master Genre and Song List
                /**********************************************************/
                NPG.Song[] finalSongList = BuildMasterSongList(reportGroupList);
                CMM.GenreBroad[] fullGenreBroadList = CMM.GenreBroad.List();
                fullGenreBroadList = BroadGenreData.CheckBroadGenreComboName(fullGenreBroadList);

                /**********************************************************/
                //let's loop all the songs
                /**********************************************************/
                for (int songCounter = 0; songCounter < finalSongList.Length; songCounter++)
                {
                    //get reference to song
                    NPG.Song finalSong = finalSongList[songCounter];
                    NPG.Song groupStationSong = null;

                    CMM.Song cmmSong = finalSong.SongInformation;
                    CMM.Artist cmmArtist = cmmSong.ArtistInformation;

                    //try to find the song
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        groupStationSong = NPG.Song.FindByMediabaseSongID(showReportGroup.GroupSongList, finalSong.MediabaseSongID);

                        if (groupStationSong.MediabaseSongID > 0)
                        {
                            break;
                        }
                    }

                    string writeStyle = "";

                    columnIndex = -1;
                    rowIndex++;
                    totalSongs++;

                    //mbsid
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.MediabaseSongID, "mbsid");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                    //artist
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName, "artist");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //song title
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //year
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongYear, "year", "");

                    //Broad Genre
                    columnIndex++;
                    CMM.GenreBroad findGenreBroad = CMM.GenreBroad.Find(fullGenreBroadList, finalSong.BroadGenreID);
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, findGenreBroad.GenreBroadName, "genre");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    // Genre
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.GenreName, "genre");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //Era
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.EraTypeName, "era");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //grc
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, groupStationSong.GRC, "grc", "");


                    //if we want to show individual stuff
                    if (reportGroupList[0].GroupTypeID == GenreAnalysisReport.STATION_GROUP_TYPE_INDIVIDUAL)
                    {
                        //taaa
                        columnIndex++;
                        writeStyle = finalSong.TAAStyleName;
                        cmmExcelFile.WriteCellDataTAAScore(rowIndex, columnIndex, finalSong.TAAScore, writeStyle);

                        if (report.ShowMostRecentCalloutPopScore)
                        {
                            //callout most recent
                            columnIndex++;
                            writeStyle = finalSong.MostRecentCalloutStyleName;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, finalSong.MostRecentCalloutScore, writeStyle, false);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);

                            if (report.ShowMostRecentCalloutPopDate)
                            {
                                //callout most recent date
                                columnIndex++;
                                writeStyle = "";
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.MostRecentCalloutDate, "date", writeStyle);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);
                            }
                        }

                        if (report.ShowMostRecentFormatConsolidatedCalloutPopScore)
                        {
                            //callout format consolidated 
                            columnIndex++;
                            writeStyle = finalSong.MostRecentFormatConsolidatedCalloutStyleName;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, finalSong.MostRecentFormatConsolidatedCalloutScore, writeStyle, false);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 120);

                            if (report.ShowMostRecentFormatConsolidatedCalloutPopDate)
                            {
                                //callout most recent date
                                columnIndex++;
                                writeStyle = "";
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.MostRecentFormatConsolidatedCalloutDate, "date", writeStyle);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);
                            }
                        }

                        if (report.ShowMostRecentOMTPopScore)
                        {
                            //omt most recent
                            columnIndex++;
                            writeStyle = finalSong.MostRecentOMTStyleName;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, finalSong.MostRecentOMTScore, writeStyle, false);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);

                            if (report.ShowMostRecentOMTPopDate)
                            {
                                //omt most recent date
                                columnIndex++;
                                writeStyle = "";
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.MostRecentOMTDate, "date", writeStyle);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);
                            }
                        }

                        if (report.ShowMostRecentFormatConsolidatedOMTPopScore)
                        {

                            //omt format consolidated 
                            columnIndex++;
                            writeStyle = finalSong.MostRecentFormatConsolidatedOMTStyleName;
                            cmmExcelFile.WriteCellDataSongScore(rowIndex, columnIndex, finalSong.MostRecentFormatConsolidatedOMTScore, writeStyle, false);
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);

                            if (report.ShowMostRecentFormatConsolidatedOMTPopDate)
                            {
                                columnIndex++;
                                writeStyle = "";
                                cmmExcelFile.WriteCellData(rowIndex, columnIndex, finalSong.MostRecentFormatConsolidatedOMTDate, "date", writeStyle);
                                cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 80);
                            }
                        }
                    }


                    //now write out the date range spins
                    for (int groupCounter = 0; groupCounter < reportGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup showReportGroup = reportGroupList[groupCounter];
                        NPG.Song localSong = NPG.Song.FindByMediabaseSongID(showReportGroup.GroupSongList, finalSong.MediabaseSongID);

                        //spins
                        columnIndex++;
                        writeStyle = "";
                        cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, localSong.TotalSpins, writeStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);
                    }


                    //spins to date
                    columnIndex++;
                    writeStyle = "";
                    cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, groupStationSong.SpinsToDate, writeStyle);
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);


                    if (report.ShowFirstMonitoredDate)
                    {
                        columnIndex++;
                        writeStyle = "";
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(groupStationSong.EarliestFistMonitoredDate), "date", writeStyle);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 85);

                    }
                }

                #endregion


                //set the filter mode
                cmmExcelFile.SetFilter(headerRow, (totalSongs + 1), 0, (totalColumns + 1));
            }


            public static void GenerateExcelWorksheet_GenreSummaryReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, int workSheetCounter)
            {
                /******************************/
                //Build the tab
                /******************************/
                string leadingZero = "_" + Functions.cmm_leadingZeros(workSheetCounter + 1, 2);
                string tabName = "Genre Summary";
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name

                /******************************/
                //Initialzie variablses
                /******************************/
                int rowIndex = -1;
                int columnIndex = -1;
                int headerRow = 2;
                CMM.Genre[] genreList = CMM.GenreAnalysisReport.GenreData.GetMasterGenreList(report);
                CMM.GenreBroad[] genreBroadList = CMM.GenreBroad.List();
                bool blankColumnBetweenGroups = report.GroupIncludeColumnSpace;
                bool groupDateThenStationOption = report.GroupDateThenStationOption;
                int numGroups = CMM.GenreAnalysisReportGroup.GetMaxGroups(report.ExpandedGroupList);

                //freeze the panes
                cmmExcelFile.FreezePane((headerRow + 1), 2);


                /******************************/
                //Build Header Row
                /******************************/
                #region
                rowIndex = headerRow; //botoom header row
                columnIndex = -1;

                //write out the genre/broad genre header
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Genre", "genre");
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Broad Genre", "genre");
                #endregion

                /******************************/
                //Now write out the data
                /******************************/
                #region
                for (int genreCounter = 0; genreCounter < genreList.Length; genreCounter++)
                {
                    CMM.Genre genre = genreList[genreCounter];
                    CMM.GenreBroad genreBroad = CMM.GenreBroad.Find(genreBroadList, genre.GenreBroadID);

                    /******************************/
                    //RESET ROW COLUMN COUNTERs
                    /******************************/
                    rowIndex++;
                    columnIndex = -1;

                    /******************************/
                    //Write Genre and Broad Genre
                    /******************************/
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genre.GenreName, "");

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreBroad.GenreBroadName, "");

                    /******************************/
                    //Write Out Data
                    /******************************/
                    for (int groupCounter = 1; groupCounter <= numGroups; groupCounter++)
                    {
                        //filter out the groups
                        CMM.GenreAnalysisReportGroup[] filteredGroupList = CMM.GenreAnalysisReportGroup.GetGroupsByMasterGroupNumber(report.ExpandedGroupList, groupCounter);

                        int numGroups1 = filteredGroupList.Length;
                        for (int counter = 0; counter < filteredGroupList.Length; counter++)
                        {
                            CMM.GenreAnalysisReportGroup reportGroup = filteredGroupList[counter];
                            DateRange dateRange = reportGroup.DateRange;

                            columnIndex++;
                            double percentageSpins = Excel.GetPercentage(genre, reportGroup);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageSpins, "percentage-two-decimal");

                            //if it's the first genre, then we want to do
                            //the header
                            string writeHeader = "";
                            if (report.GroupDateThenStationOption)
                            {
                                if (genreCounter == 0)
                                {
                                    if (counter == 0)
                                    {

                                        writeHeader = dateRange.WriteDateRangeType;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);

                                        writeHeader = dateRange.WriteDateRange;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 1, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = reportGroup.WriteGroupHeader();
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 80);
                                }
                            }
                            else
                            {
                                if (genreCounter == 0)
                                {
                                    if (counter == 0)
                                    {
                                        writeHeader = reportGroup.WriteGroupHeader();
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = dateRange.WriteDateRangeType;
                                    cmmExcelFile.WriteCellDataHeader(headerRow - 1, columnIndex, writeHeader);

                                    writeHeader = dateRange.WriteDateRange;
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 115);
                                }
                            }
                        }

                        if ((blankColumnBetweenGroups) && (groupCounter != numGroups))
                        {
                            //blank column
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                        }
                    }
                }
                #endregion
            }

            public static void GenerateExcelWorksheet_BroadGenreSummaryReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, int workSheetCounter)
            {
                /******************************/
                //Setup Tab
                /******************************/
                string leadingZero = "_" + Functions.cmm_leadingZeros(workSheetCounter + 1, 2);
                string tabName = "Broad Genre Summary";
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name
                cmmExcelFile.UnfreezePanes();

                /******************************/
                //Initialize Variables
                /******************************/
                CMM.GenreBroad[] broadGenreList = CMM.GenreAnalysisReport.BroadGenreData.GetMasterBroadGenreList(report);
                broadGenreList = BroadGenreData.CheckBroadGenreComboName(broadGenreList);
                int rowIndex = -1;
                int columnIndex = -1;
                bool blankColumnBetweenGroups = report.GroupIncludeColumnSpace;
                bool groupDateThenStationOption = report.GroupIncludeColumnSpace;
                int numGroups = CMM.GenreAnalysisReportGroup.GetMaxGroups(report.ExpandedGroupList);
                int headerRow = 2;
                cmmExcelFile.FreezePane((headerRow + 1), 1);


                /******************************/
                //Build Header Row
                /******************************/
                #region
                rowIndex = headerRow; //botoom header row
                columnIndex = -1;

                //write out the broad genre header
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Broad Genre", "genre");
                #endregion

                /******************************/
                //Now write out the data
                /******************************/
                #region
                for (int broadGenreCounter = 0; broadGenreCounter < broadGenreList.Length; broadGenreCounter++)
                {
                    //get the broad genre
                    CMM.GenreBroad genreBroad = broadGenreList[broadGenreCounter];

                    /******************************/
                    //RESET ROW COLUMN COUNTERs
                    /******************************/
                    rowIndex++;
                    columnIndex = -1;

                    /******************************/
                    //Write Broad Genre
                    /******************************/
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genreBroad.GenreBroadName, "");

                    /******************************/
                    //Write Out Data
                    /******************************/
                    for (int groupCounter = 1; groupCounter <= numGroups; groupCounter++)
                    {
                        //filter out the groups
                        CMM.GenreAnalysisReportGroup[] filteredGroupList = CMM.GenreAnalysisReportGroup.GetGroupsByMasterGroupNumber(report.ExpandedGroupList, groupCounter);

                        int numGroups1 = filteredGroupList.Length;
                        for (int counter = 0; counter < filteredGroupList.Length; counter++)
                        {
                            CMM.GenreAnalysisReportGroup reportGroup = filteredGroupList[counter];
                            DateRange dateRange = reportGroup.DateRange;

                            columnIndex++;
                            double percentageSpins = Excel.GetPercentage(genreBroad, reportGroup);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageSpins, "percentage-two-decimal");

                            //if it's the first genre, then we want to do
                            //the header
                            string writeHeader = "";
                            if (report.GroupDateThenStationOption)
                            {
                                if (broadGenreCounter == 0)
                                {
                                    if (counter == 0)
                                    {

                                        writeHeader = dateRange.WriteDateRangeType;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);

                                        writeHeader = dateRange.WriteDateRange;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 1, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = reportGroup.WriteGroupHeader();
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 80);
                                }
                            }
                            else
                            {
                                if (broadGenreCounter == 0)
                                {
                                    if (counter == 0)
                                    {
                                        writeHeader = reportGroup.WriteGroupHeader();
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = dateRange.WriteDateRangeType;
                                    cmmExcelFile.WriteCellDataHeader(headerRow - 1, columnIndex, writeHeader);

                                    writeHeader = dateRange.WriteDateRange;
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 115);
                                }
                            }
                        }

                        if ((blankColumnBetweenGroups) && (groupCounter != numGroups))
                        {
                            //blank column
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                        }
                    }
                }
                #endregion
            }



            public static void GenerateExcelWorksheet_EraSummaryReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, int workSheetCounter)
            {
                /******************************/
                //Initialzie variablses
                /******************************/
                #region
                int rowIndex = -1;
                int columnIndex = -1;
                int headerRow = 2;
                CMM.EraType[] eraTypeList = CMM.GenreAnalysisReport.EraData.BuildMasterEraTypeList(report);
                bool blankColumnBetweenGroups = report.GroupIncludeColumnSpace;
                bool groupDateThenStationOption = report.GroupDateThenStationOption;
                int numGroups = CMM.GenreAnalysisReportGroup.GetMaxGroups(report.ExpandedGroupList);
                #endregion

                /******************************/
                //Setup Excel Sheet
                /******************************/
                #region
                string tabName = "Era Summary";
                tabName = Functions.cmm_left(tabName, 28);
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name
                cmmExcelFile.UnfreezePanes();
                cmmExcelFile.FreezePane((headerRow + 1), 1);
                #endregion

                /******************************/
                //Build Header Row
                /******************************/
                #region
                rowIndex = headerRow; //botoom header row
                columnIndex = -1;

                //write out the era header
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Era", "era");
                #endregion

                /******************************/
                //Now write out the data
                /******************************/
                #region
                for (int eraTypeCounter = 0; eraTypeCounter < eraTypeList.Length; eraTypeCounter++)
                {
                    CMM.EraType eraType = eraTypeList[eraTypeCounter];

                    /******************************/
                    //RESET ROW COLUMN COUNTERs
                    /******************************/
                    rowIndex++;
                    columnIndex = -1;

                    /******************************/
                    //Write Genre and Broad Genre
                    /******************************/
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, eraType.EraTypeName, "");

                    /******************************/
                    //Write Out Data
                    /******************************/
                    for (int groupCounter = 1; groupCounter <= numGroups; groupCounter++)
                    {
                        //filter out the groups
                        CMM.GenreAnalysisReportGroup[] filteredGroupList = CMM.GenreAnalysisReportGroup.GetGroupsByMasterGroupNumber(report.ExpandedGroupList, groupCounter);

                        int numGroups1 = filteredGroupList.Length;
                        for (int counter = 0; counter < filteredGroupList.Length; counter++)
                        {
                            CMM.GenreAnalysisReportGroup reportGroup = filteredGroupList[counter];
                            DateRange dateRange = reportGroup.DateRange;

                            columnIndex++;
                            double percentageSpins = Excel.GetPercentage(eraType, reportGroup);
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, percentageSpins, "percentage-two-decimal");

                            //if it's the first genre, then we want to do
                            //the header
                            string writeHeader = "";
                            if (report.GroupDateThenStationOption)
                            {
                                if (eraTypeCounter == 0)
                                {
                                    if (counter == 0)
                                    {

                                        writeHeader = dateRange.WriteDateRangeType;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);

                                        writeHeader = dateRange.WriteDateRange;
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 1, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = reportGroup.WriteGroupHeader();
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 80);
                                }
                            }
                            else
                            {
                                if (eraTypeCounter == 0)
                                {
                                    if (counter == 0)
                                    {
                                        writeHeader = reportGroup.WriteGroupHeader();
                                        cmmExcelFile.MergeHeaderColumns(headerRow - 2, columnIndex, numGroups1, writeHeader);
                                    }

                                    writeHeader = dateRange.WriteDateRangeType;
                                    cmmExcelFile.WriteCellDataHeader(headerRow - 1, columnIndex, writeHeader);

                                    writeHeader = dateRange.WriteDateRange;
                                    cmmExcelFile.WriteCellDataHeader(headerRow, columnIndex, writeHeader, "", 115);
                                }
                            }
                        }

                        if ((blankColumnBetweenGroups) && (groupCounter != numGroups))
                        {
                            //blank column
                            columnIndex++;
                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "", "CMM_HEADER");
                            cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 10);
                        }
                    }
                }
                #endregion









            }



            public static void GenerateExcelWorksheet_NoGenreReport(CMM.CMMExcel cmmExcelFile, GenreAnalysisReport report, int workSheetCounter)
            {
                /******************************/
                //Initialize Tab
                /******************************/
                string leadingZero = "_" + Functions.cmm_leadingZeros(workSheetCounter + 1, 2);
                string tabName = "";
                tabName += "No Genres";
                tabName = Functions.cmm_left(tabName, 28);
                cmmExcelFile.NewWorkSheet(workSheetCounter, tabName); //tab name
                cmmExcelFile.UnfreezePanes();

                /******************************/
                //Initialize variables
                /******************************/
                int columnIndex = -1;
                int rowIndex = -1;
                int headerRow = 1;
                cmmExcelFile.FreezePane(2, 2);

                /******************************/
                //Header Row
                /******************************/
                #region
                rowIndex = headerRow;
                columnIndex = -1;

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "MBSID", "mbsid", 100);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Artist", "Artist", 250);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Title", "Title", 80);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Genre", "Genre", 150);

                for (int groupCounter = 0; groupCounter < report.ExpandedGroupList.Length; groupCounter++)
                {
                    CMM.GenreAnalysisReportGroup showReportGroup = report.ExpandedGroupList[groupCounter];
                    DateRange dateRange = showReportGroup.DateRange;

                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, dateRange.WriteDateRange, "", 125);

                    string groupHeader = showReportGroup.WriteGroupHeader();
                    cmmExcelFile.WriteCellDataHeader(rowIndex -1, columnIndex, groupHeader, "", 125);
                }

                #endregion

                /**********************************************************/
                //get the master Genre and Song List
                /**********************************************************/
                NPG.Song[] finalSongList = report.BadGenreList;
                CMM.Song cmmSong = null;
                CMM.Artist cmmArtist = null;

                //Write Out The songs
                for (int songCount = 0; songCount < finalSongList.Length; songCount++)
                {

                    //get reference to song
                    NPG.Song npSong = finalSongList[songCount];
                    
                    cmmSong = CMM.Song.SongByMediabaseSongID(npSong.MediabaseSongID);
                    cmmArtist = new Artist(cmmSong.ArtistID);


                    //reset the counters
                    columnIndex = -1;
                    rowIndex++;

                    //mbsid
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, npSong.MediabaseSongID, "mbsid");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                    //artist
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmArtist.ArtistName, "artist");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //song title
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, cmmSong.SongTitle, "title");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //genre
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "", "title");
                    cmmExcelFile.CellAlignment(rowIndex, columnIndex, "left");

                    //now write out the date range spins
                    for (int groupCounter = 0; groupCounter < report.ExpandedGroupList.Length; groupCounter++)
                    {
                        CMM.GenreAnalysisReportGroup showReportGroup = report.ExpandedGroupList[groupCounter];
                        NPG.Song localSong = NPG.Song.FindByMediabaseSongID(showReportGroup.GroupSongList, npSong.MediabaseSongID);

                        //spins
                        columnIndex++;
                        cmmExcelFile.WriteCellDataSpins(rowIndex, columnIndex, localSong.TotalSpins);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 110);


                    }

                }


                cmmExcelFile.SetFilter(headerRow, finalSongList.Length + 1, 0, columnIndex + 1);
            }
        }

        /************************************************************************************************/
        /************************************************************************************************/
        
    }
}
