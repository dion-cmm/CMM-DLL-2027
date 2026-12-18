using DocumentFormat.OpenXml.Office2010.CustomUI;
using GrapeCity.Documents.DX.Direct3D11;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using static CMM.TallyReport;

namespace CMM
{
    public class TallyReportGroupBook
    {
        /*************************************************************************/
        public const int MasterTableID = 559;
        /*************************************************************************/

        /*************************************************************************/
        //GLOBAL CONSTANTS
        /*************************************************************************/
        #region
        public const int GROUP_TYPE_LAST_NUMBER_BOOKS = 1;
        public const int GROUP_TYPE_LAST_YEAR_BOOK = 2;
        public const int GROUP_TYPE_SPECIFIC_BOOK = 3;
        public const int GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B = 4;
        public const int GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR = 5;
        public const int GROUP_TYPE_COMPARE_SPECIFIC_BOOKS = 6;
        public const int GROUP_TYPE_AVG_LAST_NUMBER_BOOKS = 7;
        public const int GROUP_TYPE_LAST_NUMBER_QUARTERS = 8;
        public const int GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B = 9;
        public const int GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY = 10;
        /*************************************************************************/
        public const int WEEKLY_DATA_OPTION_NONE = 0;
        public const int WEEKLY_DATA_OPTION_CURRENT_MONTH_ONLY = 1;
        //dion_delete public const int WEEKLY_DATA_OPTION_ALL_MONTH = 2;
        //dion_delete public const int WEEKLY_DATA_OPTION_CURRENT_MONTH_ONLY_WITH_LAST_YEAR = 3;
        #endregion

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        #region
        public int TallyReportGroupBookID = 0;
        public int TallyReportGroupID = 0;
        public int GroupTypeID = 0;

        public int NielsenCalendarID1 = 0;
        public int NielsenCalendarID2 = 0;
      
        public int ScoreOnlyOption = 0;
        public int NumBooks = 0;
        public int ScoreOnlyMostRecentOption = 0;
        public int ScoreOnlySpecificOption = 0;
        public int ScoreOnlySpecificOptionValue = 0;
        public int MostRecentBookOption = 0;
       
        public bool DisplayScoreDifference = false;
        public bool DisplayScoreColor = false;
        public bool DisplayPercentDifference = false;
        
        //used for Last # Books Option
        public bool IncludeHolidayBook = false;
        public int WeeklyDataOption = 0;

        //used for PDF
        public int LastColumnOfBookGroup = 0;

        //dion_delete public bool Compare1IncludeHolidayBook = false;
        //dion_delete public bool Compare2IncludeHolidayBook = false;
        public bool ShowBooksInReverseOrder = false;
        public bool BlankColumnAfter = false;
        public int ShowOrder = 0;    
        public int SortByBookOption = 0;
        public string GroupExcelHeader = "";

        public NielsenCalendar[] NielsenCalenderList = null;
        public CMM.TallyReport.Quarters[] QuartersList = null;

        public bool ShowBookAverage = false;
        public bool HideBookValues = false;

        public bool ShowMarketRank = false;//new
        public bool ShowReportRank = false; //new

        public bool ShowGroupMarketRank = false;
        public bool ShowGroupReportRank = false;

        public bool ShowAverageMarketRank = false;
        public bool ShowAverageReportRank = false;

        public bool ShowAverageGroupByMarketRank = false; //ShowGroupByAverageAllStationsRank
        public bool ShowAverageGroupByReportRank = false; //ShowGroupByAverageVisibleStationsRank

        public bool ShowCompareDifferenceMarketRank = false; //ShowMarketDifferenceAllStationsValueRank
        public bool ShowCompareDifferenceReportRank = false; //ShowMarketDifferenceVisibleStationsValueRank

        public bool ShowCompareDifferenceChangeMarketRank = false; //ShowMarketDifferenceAllStationsValueRankChange
        public bool ShowCompareDifferenceChangeReportRank = false; //ShowMarketDifferenceVisibleStationsValueRankChange

        public bool ShowCompareDifferenceGroupByMarketRank = false; //ShowGroupByDifferenceAllStationsRank
        public bool ShowCompareDifferenceGroupByReportRank = false; //ShowGroupByDifferenceVisibleStationsRank

        public bool ShowCompareDifferenceChangeGroupByMarketRank = false; //ShowGroupByDifferenceAllStationsRankChange 
        public bool ShowCompareDifferenceChangeGroupByReportRank = false; //ShowGroupByDifferenceVisibleStationsRankChange

        public bool ShowCompareDifferencePercentageMarketRank = false; //ShowMarketDifferencePercentageAllStationsValueRank
        public bool ShowCompareDifferencePercentageReportRank = false; //ShowMarketDifferencePercentageVisibleStationsValueRank

        public bool ShowCompareDifferencePercentageGroupByMarketRank = false; //ShowGroupByDifferenceAllPercentageStationsRank
        public bool ShowCompareDifferencePercentageGroupByReportRank = false; //ShowGroupByDifferenceVisibleStationsRank



        //old versions
        public bool ShowGroupByAllStationsRank = false; //ShowGroupMarketRank
        public bool ShowGroupByVisibleStationsRank = false; //ShowGroupReportRank
        public bool ShowMarketAverageAllStationsRank = false;  //ShowAverageMarketRank
        public bool ShowMarketAverageVisibleStationsRank = false; //ShowAverageReportRank




        public TallyReport.ShowInExcel ShowInExcel = new TallyReport.ShowInExcel();


        //for averages
        public string AverageBookHeaderName = "";
        public TallyReportData.FinalData[] AverageFinalDataList = new TallyReportData.FinalData[0];

        //for compare data
        public bool CompareHasData = false;
        public TallyReportData.FinalData[] CompareFinalDataList = new TallyReportData.FinalData[0];

        //dionx public NielsenCalendar CompareNielsenCalendar3 = new NielsenCalendar();
        public int CompareNielsenCalendarID1 = 0;

        //dionx public NielsenCalendar CompareNielsenCalendar2 = new NielsenCalendar();
        public int CompareNielsenCalendarID2 = 0;
        public NielsenCalendar[] AverageNielsenCalendarList = new NielsenCalendar[0];

        //for summary data
        public bool SummaryHasData = false;
        public TallyReportData.FinalData[] SummaryDataList = null;

        //for book average data
        public bool HasBookAverageData = false;

        //for book quarter data
        public bool HasQuarterData = false;

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        //Valid Record
        public bool ValidRecord = false;
        #endregion

        #region

        /// <summary>
        /// DELETE STUF
        /// </summary>
        /// 
        //        public bool ShowCompleteReportAllStationsRank = false;
        //public bool ShowCompleteReportVisibleStationsRank = false;
        //        public bool ShowCompleteReportDifferenceAllStationsRank = false;
        // public bool ShowCompleteReportDifferenceAllStationsRankChange = false;

        // public bool ShowCompleteReportDifferencceAllVisibleStationsRank = false;
        //  public bool ShowCompleteReportDifferencelVisibleStationsRankChange = false;

        //public bool ShowCompleteReportDifferencePercentageAllStationsRank = false;
       // public bool ShowCompleteReportDifferenccePercentageAllVisibleStationsRank = false;

     //   public bool ShowCompleteReportAverageAllStationsRank = false;
       // public bool ShowCompleteReportAverageVisibleStationsRank = false;

        //  public CMM.TallyBook[] DION_DELETE_BookList = null;
        //public int DION_DELETE_ScoreOption = 0;
        //public bool DION_DELETE_ComputedAverageData = false;

        //dion_Delete    public string DisplayColumnName = "";
        // public bool CompareData = false; //non-db  //dion
        //   public bool SortByBookValue = false;
        // public bool SortByDiffPercentage = false;
        //public bool SortByDiffValue = false;
        //        public bool SortByAvgValue = false;
        // public bool CompareData = false; //non-db  //dion
        //dion_delete public string CompareBook1Name = ""; //dionx - old version
        //dion_delete public string CompareBook2Name = ""; //dionx - old version
        //dion_delete public int AverageGroupIndex = -1;
        //dion_delete public bool AverageHasData = false;
        //for chartes
        //   public bool ShowTrendingChart = false;
        //dion_delete public bool ShowTrendingChartSingleChart = false;
        //
        //public int DION_DELTE_TotalFinalGroupBooks = 0;
        //dion_delete public bool ShowBookAverageTally = false;

        //  public string[] BookHeaderNames = null;
        //  public TallyReportGroupBook.BookOrder[] BookOrderList = null;
        // dion_delete   public bool IncludeCurentMonthWeeks = false;
        // dion_delete public bool IncludeAllMonthWeeks = false;
        // public int CompareBook1Option = 0;
        //public int CompareBook1MostRecentOption = 0;
        //        public int CompareBook1SpecificOption = 0;
        //      public int Compare1SpecificOptionValue = 0;

        //    public int CompareBook2Option = 0;
        //  public int CompareBook2MostRecentOption = 0;
        //  public int CompareBook2SpecificOption = 0;
        //public int Compare2SpecificOptionValue = 0;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public TallyReportGroupBook() { }
        public TallyReportGroupBook(int tallyReportGroupBookID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupBook(int)";
            try
            {
                data.StoredProcedure = "TallyReportGroupBook_Process";
                data.AddParam("@Type", "tally-report-group-book-information");
                data.AddParam("@TallyReportGroupBookID", tallyReportGroupBookID);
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
            string localFunction = "TallyReportGroupBook.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupBookID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.GroupTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GroupTypeID", localFunction));
                this.NielsenCalendarID1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID1", localFunction));
                this.NielsenCalendarID2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID2", localFunction));
                this.ScoreOnlyOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreOnlyOption", localFunction));
                this.NumBooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumBooks", localFunction));
                this.ScoreOnlyMostRecentOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreOnlyMostRecentOption", localFunction));
                this.ScoreOnlySpecificOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreOnlySpecificOption", localFunction));
                this.ScoreOnlySpecificOptionValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScoreOnlySpecificOptionValue", localFunction));
                this.MostRecentBookOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MostRecentBookOption", localFunction));
                this.DisplayScoreDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DisplayScoreDifference", localFunction));
                this.DisplayScoreColor = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DisplayScoreColor", localFunction));
                this.DisplayPercentDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DisplayPercentDifference", localFunction));
                this.IncludeHolidayBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeHolidayBook", localFunction));


                this.WeeklyDataOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WeeklyDataOption", localFunction));

                this.ShowBooksInReverseOrder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowBooksInReverseOrder", localFunction));
                this.HideBookValues = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideBookValues", localFunction));
                this.ShowBookAverage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowBookAverage", localFunction));
                // dion_delete  this.Compare1IncludeHolidayBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Compare1IncludeHolidayBook", localFunction));
                //dion_delete this.Compare2IncludeHolidayBook = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Compare2IncludeHolidayBook", localFunction));
                this.BlankColumnAfter = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BlankColumnAfter", localFunction));



                this.ShowMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketRank", localFunction));
                this.ShowReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowReportRank", localFunction));

               
                this.ShowGroupMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByAllStationsRank", localFunction));
                this.ShowGroupReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByVisibleStationsRank", localFunction));



                this.ShowCompareDifferenceMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferenceAllStationsValueRank", localFunction));
                this.ShowCompareDifferenceChangeMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferenceAllStationsValueRankChange", localFunction));

                this.ShowCompareDifferenceReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferenceVisibleStationsValueRank", localFunction));
                this.ShowCompareDifferenceChangeReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferenceVisibleStationsValueRankChange", localFunction));



                this.ShowCompareDifferenceGroupByMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceAllStationsRank", localFunction));
                this.ShowCompareDifferenceChangeGroupByMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceAllStationsRankChange", localFunction));

                this.ShowCompareDifferenceGroupByReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceVisibleStationsRank", localFunction));
                this.ShowCompareDifferenceChangeGroupByReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceVisibleStationsRankChange", localFunction));


                this.ShowCompareDifferencePercentageMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferencePercentageAllStationsValueRank", localFunction));
                this.ShowCompareDifferencePercentageReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketDifferencePercentageVisibleStationsValueRank", localFunction));

                this.ShowCompareDifferencePercentageGroupByMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceAllPercentageStationsRank", localFunction));
                this.ShowCompareDifferencePercentageGroupByReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByDifferenceVisibleStationsRank", localFunction));


                this.ShowAverageMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketAverageAllStationsRank", localFunction));
                this.ShowAverageReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowMarketAverageVisibleStationsRank", localFunction));

                this.ShowAverageGroupByMarketRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByAverageAllStationsRank", localFunction));
                this.ShowAverageGroupByReportRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowGroupByAverageVisibleStationsRank", localFunction));

                this.GroupExcelHeader = DatabaseConnect.DataRowField(row, "GroupExcelHeader", localFunction);

                //dion          this.SortByBookValue = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortByBookValue", localFunction));
                //dion            this.SortByDiffPercentage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortByDiffPercentage", localFunction));
                //dion    //dion              this.SortByDiffValue = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortByDiffValue", localFunction));
                //dion         this.SortByAvgValue = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortByAvgValue", localFunction));

                this.SortByBookOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByBookOption", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                //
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
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* UPDATE/ADD/REMOVE/ETC */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroupBook.MasterTableID, fieldName, this.TallyReportGroupBookID, fieldValue);
        }
        public static void Update(int tallyReportGroupBookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.TallyReportGroupBook tallyReportGroupColumn = new TallyReportGroupBook(tallyReportGroupBookID);
            tallyReportGroupColumn.Update(fieldName, fieldValue, trackChanges);
        }
        public static void UpdateFormOptions(int tallyReportGroupBookID)
        {
            /*************************************************************************/
            /* Get The Report Group Book*/
            /*************************************************************************/
            TallyReportGroupBook tallyReportGroupBook = new TallyReportGroupBook(tallyReportGroupBookID);

            /*************************************************************************/
            /* general options */
            /*************************************************************************/
            #region
            bool showBooksInReverseOrder = Functions.FormDataBool("ShowBooksInReverseOrder");
            if (tallyReportGroupBook.ShowBooksInReverseOrder != showBooksInReverseOrder)
            {
                tallyReportGroupBook.Update("ShowBooksInReverseOrder", showBooksInReverseOrder);
            }
            bool blankColumnAfter = Functions.FormDataBool("BlankColumnAfter");
            if (tallyReportGroupBook.BlankColumnAfter != blankColumnAfter)
            {
                tallyReportGroupBook.Update("BlankColumnAfter", blankColumnAfter);
            }
            string groupExcelHeader = Functions.FormData("GroupExcelHeader");
            if (tallyReportGroupBook.GroupExcelHeader != groupExcelHeader)
            {
                tallyReportGroupBook.Update("GroupExcelHeader", groupExcelHeader);
            }
            #endregion



            /*************************************************************************/
            /* standare rank options */
            /*************************************************************************/
            #region
            bool showMarketRank = Functions.FormDataBool("ShowMarketRank");
            if (tallyReportGroupBook.ShowMarketRank != showMarketRank)
            {
                tallyReportGroupBook.Update("ShowMarketRank", showMarketRank);
            }

            bool showReportRank = Functions.FormDataBool("ShowReportRank");
            if (tallyReportGroupBook.ShowReportRank != showReportRank)
            {
                tallyReportGroupBook.Update("ShowReportRank", showReportRank);
            }
            #endregion


            /*************************************************************************/
            /* comparison options */
            /*************************************************************************/
            #region
            bool displayScoreDifference = Functions.FormDataBool("DisplayScoreDifference");
            if (tallyReportGroupBook.DisplayScoreDifference != displayScoreDifference)
            {
                tallyReportGroupBook.Update("DisplayScoreDifference", displayScoreDifference);
            }

            bool displayScoreColor = Functions.FormDataBool("DisplayScoreColor");
            if (tallyReportGroupBook.DisplayScoreColor != displayScoreColor)
            {
                tallyReportGroupBook.Update("DisplayScoreColor", displayScoreColor);
            }

            bool displayPercentDifference = Functions.FormDataBool("DisplayPercentDifference");
            if (tallyReportGroupBook.DisplayPercentDifference != displayPercentDifference)
            {
                tallyReportGroupBook.Update("DisplayPercentDifference", displayPercentDifference);
            }

            bool ShowCompareDifferenceMarketRank = Functions.FormDataBool("ShowCompareDifferenceMarketRank");
            if (tallyReportGroupBook.ShowCompareDifferenceMarketRank != ShowCompareDifferenceMarketRank)
            {
                tallyReportGroupBook.Update("ShowMarketDifferenceAllStationsValueRank", ShowCompareDifferenceMarketRank);
            }
            bool ShowCompareDifferenceReportRank = Functions.FormDataBool("ShowCompareDifferenceReportRank");
            if (tallyReportGroupBook.ShowCompareDifferenceReportRank != ShowCompareDifferenceReportRank)
            {
                tallyReportGroupBook.Update("ShowMarketDifferenceVisibleStationsValueRank", ShowCompareDifferenceReportRank);
            }

            bool ShowCompareDifferencePercentageMarketRank = Functions.FormDataBool("ShowCompareDifferencePercentageMarketRank");
            if (tallyReportGroupBook.ShowCompareDifferencePercentageMarketRank != ShowCompareDifferencePercentageMarketRank)
            {
                tallyReportGroupBook.Update("ShowMarketDifferencePercentageAllStationsValueRank", ShowCompareDifferencePercentageMarketRank);
            }

            bool ShowCompareDifferencePercentageReportRank = Functions.FormDataBool("ShowCompareDifferencePercentageReportRank");
            if (tallyReportGroupBook.ShowCompareDifferencePercentageReportRank != ShowCompareDifferencePercentageReportRank)
            {
                tallyReportGroupBook.Update("ShowMarketDifferencePercentageVisibleStationsValueRank", ShowCompareDifferencePercentageReportRank);
            }

            #endregion

            /*************************************************************************/
            /* Group By options */
            /*************************************************************************/
            #region

            #endregion



            bool ShowCompareDifferenceGroupByMarketRank = Functions.FormDataBool("ShowCompareDifferenceGroupByMarketRank");
            if (tallyReportGroupBook.ShowCompareDifferenceGroupByMarketRank != ShowCompareDifferenceGroupByMarketRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceAllStationsRank", ShowCompareDifferenceGroupByMarketRank);
            }

            bool ShowCompareDifferenceGroupByReportRank = Functions.FormDataBool("ShowCompareDifferenceGroupByReportRank");
            if (tallyReportGroupBook.ShowCompareDifferenceGroupByReportRank != ShowCompareDifferenceGroupByReportRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceVisibleStationsRank", ShowCompareDifferenceGroupByReportRank);
            }



            bool ShowCompareDifferenceChangeGroupByMarketRank = Functions.FormDataBool("ShowCompareDifferenceChangeGroupByMarketRank");
            if (tallyReportGroupBook.ShowCompareDifferenceChangeGroupByMarketRank != ShowCompareDifferenceChangeGroupByMarketRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceAllStationsRankChange", ShowCompareDifferenceChangeGroupByMarketRank);
            }


            bool ShowCompareDifferenceChangeGroupByReportRank = Functions.FormDataBool("ShowCompareDifferenceChangeGroupByReportRank");
            if (tallyReportGroupBook.ShowCompareDifferenceChangeGroupByReportRank != ShowCompareDifferenceChangeGroupByReportRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceVisibleStationsRankChange", ShowCompareDifferenceChangeGroupByReportRank);
            }


            bool ShowCompareDifferencePercentageGroupByMarketRank = Functions.FormDataBool("ShowCompareDifferencePercentageGroupByMarketRank");
            if (tallyReportGroupBook.ShowCompareDifferencePercentageGroupByMarketRank != ShowCompareDifferencePercentageGroupByMarketRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceAllPercentageStationsRank", ShowCompareDifferencePercentageGroupByMarketRank);
            }


            bool ShowCompareDifferencePercentageGroupByReportRank = Functions.FormDataBool("ShowCompareDifferencePercentageGroupByReportRank");
            if (tallyReportGroupBook.ShowCompareDifferencePercentageGroupByReportRank != ShowCompareDifferencePercentageGroupByReportRank)
            {
                tallyReportGroupBook.Update("ShowGroupByDifferenceVisibleStationsRank", ShowCompareDifferencePercentageGroupByReportRank);
            }

            bool showGroupMarketRank = Functions.FormDataBool("ShowGroupMarketRank");
            if (tallyReportGroupBook.ShowGroupMarketRank != showGroupMarketRank)
            {
                tallyReportGroupBook.Update("ShowGroupMarketRank", showGroupMarketRank);
            }

            bool showGroupReportRank = Functions.FormDataBool("ShowGroupReportRank");
            if (tallyReportGroupBook.ShowGroupReportRank != showGroupReportRank)
            {
                tallyReportGroupBook.Update("ShowGroupReportRank", showGroupReportRank);
            }

           

           

            

            bool ShowAverageGroupByMarketRank = Functions.FormDataBool("ShowAverageGroupByMarketRank");
            if (tallyReportGroupBook.ShowAverageGroupByMarketRank != ShowAverageGroupByMarketRank)
            {
                tallyReportGroupBook.Update("ShowGroupByAverageAllStationsRank", ShowAverageGroupByMarketRank);
            }

            bool ShowAverageGroupByReportRank = Functions.FormDataBool("ShowAverageGroupByReportRank");
            if (tallyReportGroupBook.ShowAverageGroupByReportRank != ShowAverageGroupByReportRank)
            {
                tallyReportGroupBook.Update("ShowGroupByAverageVisibleStationsRank", ShowAverageGroupByReportRank);
            }


           



            /*************************************************************************/
            // Average Options
            // Do this last so we can clear out things if they are wrong
            /*************************************************************************/
            #region
            bool hideBookValues = Functions.FormDataBool("HideBookValues");
            if (tallyReportGroupBook.HideBookValues != hideBookValues)
            {
                tallyReportGroupBook.Update("HideBookValues", hideBookValues);
            }
            bool showAverageMarketRank = Functions.FormDataBool("ShowAverageMarketRank");
            if (tallyReportGroupBook.ShowAverageMarketRank != showAverageMarketRank)
            {
                tallyReportGroupBook.Update("ShowMarketAverageAllStationsRank", showAverageMarketRank);
            }

            bool showAverageReportRank = Functions.FormDataBool("ShowAverageReportRank");
            if (tallyReportGroupBook.ShowAverageReportRank != showAverageReportRank)
            {
                tallyReportGroupBook.Update("ShowMarketAverageVisibleStationsRank", showAverageReportRank);
            }

            if (tallyReportGroupBook.HideBookValues)
            {
                if (tallyReportGroupBook.ShowMarketRank)
                {
                    tallyReportGroupBook.Update("ShowMarketRank", false);
                }
                if (tallyReportGroupBook.ShowReportRank)
                {
                    tallyReportGroupBook.Update("ShowReportRank", false);
                }
            }
            bool showBookAverage = Functions.FormDataBool("ShowBookAverage");
            if (tallyReportGroupBook.ShowBookAverage != showBookAverage)
            {
                tallyReportGroupBook.Update("ShowBookAverage", showBookAverage);
            }



            #endregion


        }
        /*************************************************************************/

        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupBook_Process";
                data.AddParam("@Type", "tally-report-group-book-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupBookID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupBookID.ToString());
        }
        public string AddBook()
        {
            int criticalMassMediaAppID = 164;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            /******************************************************************************/
            //make sure they chose something
            /******************************************************************************/
            if (this.GroupTypeID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2096));
            }

            /******************************************************************************/
            //validated
            /******************************************************************************/
            switch (this.GroupTypeID)
            {
                case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                    #region
                    if (this.NumBooks <= 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2143));
                    }
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    #endregion
                    break;
                case TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS:
                    #region
                    if (this.NumBooks <= 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2143));
                    }

                    //check to see if there is more than one Group With AVG
                    CMM.TallyReportGroupBook[] groupBookList = CMM.TallyReportGroupBook.ListByTab(this.TallyReportGroupID);
                    bool hasAverageBook = false;
                    for (int counter = 0; counter < groupBookList.Length; counter++)
                    {
                        CMM.TallyReportGroupBook tempReportGroupBook = groupBookList[counter];
                        if (tempReportGroupBook.GroupTypeID == TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS)
                        {
                            hasAverageBook = true;
                        }
                    }

                    if (hasAverageBook)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4921));
                    }
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    #endregion
                    break;
                case TallyReportGroupBook.GROUP_TYPE_LAST_YEAR_BOOK:
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;

                    break;
                case TallyReportGroupBook.GROUP_TYPE_SPECIFIC_BOOK:
                    #region
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID2 = 0;
                    if (this.NielsenCalendarID1 == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4577));
                    }
                    #endregion
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B:
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_SPECIFIC_BOOKS: //Compare Most Recnet
                    #region
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    if (this.NielsenCalendarID1 == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4578));
                    }
                    if (this.NielsenCalendarID2 == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4579));
                    }

                    if (this.NielsenCalendarID1 == this.NielsenCalendarID2)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4629));
                    }
                    #endregion
                    break;
                case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS:
                    #region
                    if (this.NumBooks <= 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(4932));
                    }                   
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    #endregion
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B:
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY:
                    this.NumBooks = 0;
                    this.IncludeHolidayBook = false;
                    this.WeeklyDataOption = 0;
                    this.NielsenCalendarID1 = 0;
                    this.NielsenCalendarID2 = 0;
                    break;
            }


            /******************************************************************************/
            //if we got to here then we have all the settings validated
            /******************************************************************************/
            CMM.TallyReportGroupBook reportGroupBook = new CMM.TallyReportGroupBook();
            reportGroupBook.TallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");

            //GROUP_TYPE_LAST_NUMBER_BOOKS - OPTIONS
            reportGroupBook.NumBooks = this.NumBooks;
            reportGroupBook.IncludeHolidayBook = this.IncludeHolidayBook;
            reportGroupBook.WeeklyDataOption = this.WeeklyDataOption;

            //GROUP_TYPE_SPECIFIC_BOOK - OPTIONS
            //GROUP_TYPE_COMPARE_SPECIFIC_BOOKS - OPTIONS
            reportGroupBook.NielsenCalendarID1 = this.NielsenCalendarID1;
            reportGroupBook.NielsenCalendarID2 = this.NielsenCalendarID2;

            /******************************************************************************/
            //Add The Group Book
            /******************************************************************************/
            reportGroupBook.Add();
            reportGroupBook.Update("GroupTypeID", this.GroupTypeID);
            reportGroupBook.Update("NumBooks", this.NumBooks);
            reportGroupBook.Update("IncludeHolidayBook", reportGroupBook.IncludeHolidayBook);
            reportGroupBook.Update("WeeklyDataOption", reportGroupBook.WeeklyDataOption);            
            reportGroupBook.Update("NielsenCalendarID1", this.NielsenCalendarID1);
            reportGroupBook.Update("NielsenCalendarID2", this.NielsenCalendarID2);

            if (this.GroupTypeID == CMM.TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS)
            {
                string headerName = "Average Last " + this.NumBooks + " Books";
                reportGroupBook.Update("GroupExcelHeader", headerName);

            }
            /******************************************************************************/
            //ReOrder
            /******************************************************************************/
            ReOrder(reportGroupBook.TallyReportGroupID);


            return CMM.JSON.jsonWrite(true, reportGroupBook.TallyReportGroupBookID.ToString());

        }
        /*************************************************************************/

            /*************************************************************************/
        public static string Remove(int tallyReportGroupBookID)
        {
            TallyReportGroupBook tallyReportGroupBook = new TallyReportGroupBook(tallyReportGroupBookID);

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupBook_Process";
                data.AddParam("@Type", "tally-report-group-book-remove");
                data.AddParam("@TallyReportGroupBookID", tallyReportGroupBook.TallyReportGroupBookID);
                data.AddParam("@TallyReportGroupID", tallyReportGroupBook.TallyReportGroupID);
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
            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static string ReOrder(string tallyReportGroupBookLlist)
        {
            string[] tallyReportGroupBookArray = Functions.Split(tallyReportGroupBookLlist);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupBookArray.Length; counter++)
            {
                int tallyReportGroupBookID = Functions.cmm_cint(tallyReportGroupBookArray[counter]);

                if (tallyReportGroupBookID > 0)
                {
                    showOrder++;
                    TallyReportGroupBook.Update(tallyReportGroupBookID, "ShowOrder", showOrder);
                }
            }
            return CMM.JSON.jsonWrite(true, "done");

        }
        public static void ReOrder(int tallyReportGroupID)
        {
            CMM.TallyReportGroupBook[] bookList = CMM.TallyReportGroupBook.ListByTab(tallyReportGroupID);

            int showOrder = 0;
            for (int counter = 0; counter < bookList.Length; counter++)
            {
                CMM.TallyReportGroupBook reportGroupBook = bookList[counter];

                    showOrder++;
                reportGroupBook.Update("ShowOrder", showOrder);
                
            }

        }
        /*************************************************************************/
        #endregion

        /*************************************************************************/
        /* FIND */
        /*************************************************************************/
        #region
        public static TallyReportGroupBook Find(TallyReportGroupBook[] bookList, int tallyReportGroupBookID)
        {
            CMM.TallyReportGroupBook tallyReportGroupBook = new TallyReportGroupBook();

            for (int bookCounter = 0; bookCounter < bookList.Length; bookCounter++)
            {
                CMM.TallyReportGroupBook checkGroupBook = bookList[bookCounter];
                if (checkGroupBook.TallyReportGroupBookID== tallyReportGroupBookID)
                {
                    return checkGroupBook;
                }
            }


            return tallyReportGroupBook;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* LIST */
        /*************************************************************************/
        #region
        public static TallyReportGroupBook[] ListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupBook[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroupBook.ListByTab()";

            try
            {
                data.StoredProcedure = "TallyReportGroupBook_Process";
                data.AddParam("@Type", "tally-report-group-book-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupBook[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupBook();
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
        #endregion

        /*************************************************************************/
        /* ?? */
        /*************************************************************************/
        public static string GetSeriesInformation(int tallyReportGroupID, int numBooks, int groupTypeID, bool includeHolidayBook, int weeklyDataOption)
        {
            /*************************************************************************/
            /* This is called from Connect to show the books that will be used */
            /*************************************************************************/

            /*************************************************************************/
            /* The reprot Group to Work with, then the nielsen Market ID and record
            /*************************************************************************/
            CMM.TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            int nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);

            /*************************************************************************/
            /* get the calendar list for that market
            /*************************************************************************/
            CMM.NielsenCalendar[] nielsenCalendarList = CMM.TallyBookData.ListOfCalendarsByMarket(nielsenMarketID);

            string seriesInformation = "";
            string firstSeries = "";
            string lastSeries = "";
            string calendarName = "";

            CMM.NielsenCalendar nielsenCalendar = null;


            switch (groupTypeID)
            {
                case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                case CMM.TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS:
                    #region
                    nielsenCalendarList = CMM.NielsenCalendar.LastNumberOfCalendars(nielsenCalendarList, numBooks, includeHolidayBook, weeklyDataOption);
                    Array.Reverse(nielsenCalendarList);
                    if (nielsenCalendarList.Length > 0)
                    {
                        if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
                        {
                            nielsenCalendar = nielsenCalendarList[0];
                            firstSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            nielsenCalendar = nielsenCalendarList[nielsenCalendarList.Length-1];
                            lastSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            if (firstSeries == lastSeries)
                            {
                                seriesInformation = firstSeries;
                            }
                            else
                            {
                                seriesInformation = firstSeries + " thru " + lastSeries;
                            }
                        }
                        else
                        {
                            //for non-ppm - write them all out
                            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                            {
                                nielsenCalendar = nielsenCalendarList[counter];
                                calendarName = nielsenCalendar.WriteCalendarFullDate();
                                if (!string.IsNullOrEmpty(seriesInformation))
                                {
                                    seriesInformation += "; ";
                                }
                                seriesInformation += calendarName;
                            }

                        }
                    }
                    else
                    {
                        seriesInformation = "N/A";
                    }
                    
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_YEAR_BOOK:
                    #region
                    nielsenCalendarList = CMM.NielsenCalendar.GetLastYearCurrentBook(nielsenMarket, nielsenCalendarList);
                    if (nielsenCalendarList.Length > 0)
                    {
                        nielsenCalendar = nielsenCalendarList[0];
                        calendarName = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                        seriesInformation = calendarName;
                    }
                    else
                    {
                        lastSeries = "N/A";
                    }
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_SPECIFIC_BOOK:
                    #region
                    seriesInformation = "";
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B:
                    #region
                    nielsenCalendarList = CMM.NielsenCalendar.GetBackToBackBooks(nielsenMarket, nielsenCalendarList);
                    Array.Reverse(nielsenCalendarList);
                    if ((nielsenCalendarList.Length == 1) || (nielsenCalendarList.Length ==2 ))
                    {
                        if (nielsenCalendarList.Length == 2)
                        {
                            nielsenCalendar = nielsenCalendarList[0];
                            firstSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            nielsenCalendar = nielsenCalendarList[1];
                            lastSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            seriesInformation = firstSeries + " vs " + lastSeries;
                        }

                        if (nielsenCalendarList.Length == 1)
                        {
                            firstSeries = "N/A";

                            nielsenCalendar = nielsenCalendarList[0];
                            lastSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            seriesInformation = firstSeries + " vs " + lastSeries;
                        }
                    }
                    else
                    {
                        lastSeries = "N/A";
                    }
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                    #region
                    nielsenCalendarList = CMM.NielsenCalendar.GetYearOverYearBooks(nielsenMarket, nielsenCalendarList);
                    Array.Reverse(nielsenCalendarList);
                    if ((nielsenCalendarList.Length == 1) || (nielsenCalendarList.Length == 2))
                    {
                        if (nielsenCalendarList.Length == 2)
                        {
                            nielsenCalendar = nielsenCalendarList[0];
                            firstSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            nielsenCalendar = nielsenCalendarList[1];
                            lastSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            seriesInformation = firstSeries + " vs " + lastSeries;
                        }

                        if (nielsenCalendarList.Length == 1)
                        {
                            firstSeries = "N/A";

                            nielsenCalendar = nielsenCalendarList[0];
                            lastSeries = nielsenCalendar.WriteCalendarFullDate(nielsenMarketID);

                            seriesInformation = firstSeries + " vs " + lastSeries;
                        }
                    }
                    else
                    {
                        lastSeries = "N/A";
                    }
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_SPECIFIC_BOOKS:
                    #region
                    seriesInformation = "";
                    #endregion
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS:
                    //keep only full book and get rid of holiday
                    nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek == 99);
                    nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.BookWeek != 13);

                    string startQuarter = "";
                    string finishQuarter = "";

                    if (nielsenCalendarList.Length > 0)
                    {
                        nielsenCalendar = nielsenCalendarList[0];
                        int finishQuarterNumber = nielsenCalendar.GetQuarter();
                        finishQuarter = nielsenCalendar.WriteCalendarQuarterDate(nielsenMarketID);

                        int numQuarters = 1;
                        int currentQuarter = finishQuarterNumber;
                        for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
                        {
                            nielsenCalendar = nielsenCalendarList[counter];
                            int tempQuarter = nielsenCalendar.GetQuarter();

                            if (tempQuarter != currentQuarter)
                            {
                                numQuarters++;
                            }
                            currentQuarter = tempQuarter;

                            if (numQuarters == numBooks)
                            {
                                startQuarter = nielsenCalendar.WriteCalendarQuarterDate(nielsenMarketID);
                            }
                        }

                        //if we didn't reach the max, then get the last quarter we have available
                        if (string.IsNullOrEmpty(startQuarter))
                        {
                            nielsenCalendar = nielsenCalendarList[nielsenCalendarList.Length -1 ];
                            startQuarter = nielsenCalendar.WriteCalendarQuarterDate(nielsenMarketID);
                        }
                        seriesInformation = startQuarter + " - " + finishQuarter;
                    }
                    else
                    {
                        lastSeries = "N/A";
                    }
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B:
                    break;
                case CMM.TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY:
                    break;

            }
           


            return seriesInformation;
        }
        /*************************************************************************/


        public string GetBookName(int nielsenMarketID)
        {
            string groupBookName = "N/A";
            CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar();

            switch (this.GroupTypeID)
            {
                case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS:
                    groupBookName = " Last (" + this.NumBooks + ") Books";

                    if (this.IncludeHolidayBook)
                    {
                        groupBookName += " +Hol";
                    }

                    if (this.WeeklyDataOption == WEEKLY_DATA_OPTION_CURRENT_MONTH_ONLY)
                    {
                        groupBookName += " +Wks";
                    }                                       
                    break;
                case TallyReportGroupBook.GROUP_TYPE_AVG_LAST_NUMBER_BOOKS:
                    groupBookName = " Avg. Last (" + this.NumBooks + ") Books";

                    if (this.IncludeHolidayBook)
                    {
                        groupBookName += " +Hol";
                    }
                    break;
                case TallyReportGroupBook.GROUP_TYPE_LAST_YEAR_BOOK:
                    groupBookName = " Last Years Previous Book";
                    break;
                case TallyReportGroupBook.GROUP_TYPE_SPECIFIC_BOOK:
                    nielsenCalendar = new NielsenCalendar(this.NielsenCalendarID1);
                    groupBookName = " Specific Book: " + nielsenCalendar.WriteCalendarDate();
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B:
                    groupBookName = " Compare - Book over Book - B2B";
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                    groupBookName = " Compare - Book over Book - YoY";
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_SPECIFIC_BOOKS:
                    nielsenCalendar = new NielsenCalendar(this.NielsenCalendarID1);
                    groupBookName = " Compare: " + nielsenCalendar.WriteCalendarDate();

                    nielsenCalendar = new NielsenCalendar(this.NielsenCalendarID2);
                    groupBookName += " vs. " + nielsenCalendar.WriteCalendarDate();
                    break;
                case TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_QUARTERS:
                    groupBookName = " Last (" + this.NumBooks + ") Quarters";
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B:
                    groupBookName = " Compare - Quarter over Quarter - B2B";
                    break;
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY:
                    groupBookName = " Compare - Quarter over Quarter - YoY";
                    break;


            }

            return groupBookName;
        }
        
        public bool ShowBookAverageOptions()
        {
            bool showOption = false;

            if (this.GroupTypeID == CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS)
            {
                if  (this.WeeklyDataOption == WEEKLY_DATA_OPTION_CURRENT_MONTH_ONLY)
                {
                
                    showOption = true;
                }
            }


            return showOption;
        }
        public bool ShowBookRecentToLastOptions()
        {
            bool showOption = false;

            if (this.GroupTypeID == CMM.TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS)
            {
                if (this.NumBooks > 1)
                {
                    showOption = true;
                }
            }


            return showOption;
        }
        public bool ShowBookComparisonOptions()
        {
            bool showOption = false;

            switch (this.GroupTypeID)
            {
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_B2B:
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_BOOK_OVER_BOOK_YEAR:
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_SPECIFIC_BOOKS:
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_B2B:
                case TallyReportGroupBook.GROUP_TYPE_COMPARE_QUARTER_OVER_QUARTER_YoY:
                    showOption = true;
                    break;
            }
            


            return showOption;
        }
        public bool ShowBookGroupByOptions()
        {
            bool showOption = false;

            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(this.TallyReportGroupID);

            if (tallyReportGroup.GroupByOption != TallyReport.GROUP_BY_NONE)
            {
                showOption = true;
            }
          
            return showOption;
        }
        public bool ShowBookAllStationRankOptions()
        {
            bool showOption = false;

            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(this.TallyReportGroupID);

            //if anay of the Format/Owner/Station options are SPECIFIC options
            //then we want to show the options
            if (tallyReportGroup.FormatOption != 1)
            {
                showOption = true;
            }
            if (tallyReportGroup.OwnerOption != 1)
            {
                showOption = true;
            }

            if (tallyReportGroup.StationOption != 1)
            {
                showOption = true;
            }


            return showOption;
        }



        public class BookOrder
        {
            //dion
            public string BookHeader = "";
            public bool HasComparisonData = false;

            public BookOrder() { }
        }
    }
}
