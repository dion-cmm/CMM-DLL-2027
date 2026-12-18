using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.TallyBookData.Schema;


namespace CMM
{
    public class TallyReportGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 476;
        /*************************************************************************/

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        public int TallyReportGroupID = 0;
        public int TallyReportID = 0;
        public string TabName = "";
        public string ExcelFileName = "";
        public int ShowOrder = 0;

        public int MarketOption = 1;    //1 - All; 2 Custom
        public bool MarketSeperateFile = false;

        public int FormatOption = 1; //1 - All; 2 Custom
        public bool FormatSeperateFile = false;

        public int OwnerOption = 1; //1 - All; 2 Custom

        public int StationOption = 0; //1 - All; 2 Custom

        public NielsenMarket[] NielsenMarketList = null;


        public int DayPartOption = 0;   //1-Standard, 2/custom

        public int SeperateTabBy = 0;
        public int NielsenPPMDiaryTypeID = 0;
        public bool AddDataFilterInExcel = false;
        public bool IncludeTabSelectorList = false;
        public bool IncludePUMM = false;
        public bool IncludePUMMPercentage = false;

        public int GroupByOption = 0;
        public int SummaryByOption = 0;
        public bool SummaryShowStations = false;
        public bool SummaryShowTotalValue = false;
        public bool SummaryShowTotalRank = false;
        public bool SummaryShowTotalDifference = false;
        public bool SummaryShowAverageValue = false;
        public bool SummaryShowAverageRank = false;
        public bool SummaryShowAverageDifference = false;
        public bool SummaryShowStationCount = false;
        public bool SummaryShowStationsBottomOfReport = false;

        public bool HasSpecialOptions = false; //3.5.25 - so create same report for multiople markets, but with different ptions
        public int ZoomPercent = 0;
        public int FontStyleID = 0;
        public int CalculationType = 0;
        public int ColorDifference = 0;
        public int DisplayType = 0;


        //sort options
        public int SortByOption1 = 0;
        public int SortByOption2 = 0;
        public string SortByOptionValue = "";
        public int SortNielsenCalendarID = 0;
        

        public int SortByTallyReportGroupBookID = 0;
        public int SortByTallyReportGroupDemoID = 0;
        public int SortByTallyReportGroupEstimateID = 0;
        public int SortByTallyReportGroupDayPartID = 0;
        public bool SortByIHeartMediaFirst = false;
        public int SortByScoreType = 0;



           public bool MetroSegmentOfAudience = false;
        public bool HomeToMarketOnly = false;
        public bool HideRemoveFromAnalysisStations = false;
        public bool EmphasizeIHeartStation = false;
        public bool HighlightTies = false;
        public bool ShowBorders = false;



        public bool IsTemplate = false;
        public bool IsTemplateGlobal = false;
        public int TemplatePersonnelID = 0;


        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //
        public TallyReportGroupColumn[] ColumnList = null;
        public TallyReportGroupDayPart[] DayPartList = null;
        public TallyReportGroupEstimate[] EstimateList = null;
        public TallyReportGroupDemo[] DemoList = null;
        public TallyReportGroupStation[] StationList = null;
        public TallyReportGroupBook[] BookDataList = null;
        public TallyReportGroupChart[] ChartList = null;

        public NielsenStation[] FinalStationList = null;
        public CMM.Market[] FinalMarketList = null;
        public CMM.Format[] FinalFormatList = null;
        public CMM.Owner[] FinalOwnerList = null;

        public CMM.Market[] CurrentMarketList = null;
        public CMM.Format[] CurrentFormatList = null;

        public CMM.TallyReportData ReportData = null;


        public TallyBook[] TallyBookList = null;


        //this is used during the excel building and trying to get display type
        public TallyEstimateDefinition[] EstimateDefinitionList = null;

        //see if we want to do ranks
        //dion_delete public bool RunMarketRankFunctions = false;
        //dion_delete public bool RunVisibleRankFunctions = false;

        //validation
        public bool ValidRecord = false;

        /// <summary>
        /// DELETE
        /// </summary>
        ///         public bool GroupReportValidated = false;

        //dion public string DION_DELETE_SortByBookName = "";
        //dion_delete public int SortByBookOption = 0;
        //dion_delete public bool MarketSummary = false;
        //dion_Delete  public int TallyReportTypeID = 0; //1.25.23
        ///dion_delete public bool UseFormatAnalysis = false;
        //dion_delete  public bool StationSummary = false;
        //dion_delete public bool ReplaceESTWithActual = false;

        //dion_delete public bool MarketSeperateTab = false;
        //dion_delete   public bool FormatSeperateTab = false;
        //dion_delete    public bool OwnerSeperateTab = false;
        //dion_delete   public bool StationSeperateTab = false;
        //dion_delete    public bool DemoSeperateTab = false;
        //dion_delete    public bool DayPartSeperateTab = false;
        //dion_delete    public bool EstimateSeperateTab = false;
        //dion_delete public bool OwnerSummary = false;
        //dion_delete public bool FormatSummary = false;

        /*************************************************************************/

        /*************************************************************************/
        /* LOADERS */
        /*************************************************************************/
        #region
        public TallyReportGroup() { }
        public TallyReportGroup(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroup(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-information");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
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
            string localFunction = "TallyReportGroup.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportID", localFunction));
                this.TabName = DatabaseConnect.DataRowField(row, "TabName", localFunction);
                this.ExcelFileName = DatabaseConnect.DataRowField(row, "ExcelFileName", localFunction);

                
                //      this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));
                //   this.TallyMonthYearIDList = DatabaseConnect.DataRowField(row, "TallyMonthYearIDList", localFunction);
                //      this.BookOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BookOption", localFunction));
                //      this.NumBooks = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumBooks", localFunction));

                this.CalculationType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CalculationType", localFunction));
                this.ColorDifference = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColorDifference", localFunction));
                this.DisplayType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DisplayType", localFunction));
                this.MetroSegmentOfAudience = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MetroSegmentOfAudience", localFunction));
                this.HomeToMarketOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HomeToMarketOnly", localFunction));
                this.HideRemoveFromAnalysisStations = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRemoveFromAnalysisStations", localFunction));

                this.EmphasizeIHeartStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EmphasizeIHeartStation", localFunction));
                this.HighlightTies = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HighlightTies", localFunction));
                this.ShowBorders = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowBorders", localFunction));


                this.IsTemplate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsTemplate", localFunction));
                this.IsTemplateGlobal = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsTemplateGlobal", localFunction));
                this.TemplatePersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TemplatePersonnelID", localFunction));


                this.ZoomPercent = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ZoomPercent", localFunction));
                this.FontStyleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontStyleID", localFunction));

                this.MarketOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketOption", localFunction));
                this.MarketSeperateFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketSeperateFile", localFunction));

                this.FormatOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatOption", localFunction));
                this.FormatSeperateFile = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FormatSeperateFile", localFunction));
                this.AddDataFilterInExcel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AddDataFilterInExcel", localFunction));
                this.IncludeTabSelectorList = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IncludeTabSelectorList", localFunction));

                this.OwnerOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerOption", localFunction));

                this.StationOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationOption", localFunction));

                this.GroupByOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GroupByOption", localFunction));
                this.SummaryByOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SummaryByOption", localFunction));
                this.SummaryShowStations = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowStations", localFunction));
                this.SummaryShowStationsBottomOfReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowStationsBottomOfReport", localFunction));
                this.SummaryShowTotalValue = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowTotalValue", localFunction));
                this.SummaryShowTotalRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowTotalRank", localFunction));
                this.SummaryShowTotalDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowTotalDifference", localFunction));
                this.SummaryShowAverageValue = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowAverageValue", localFunction));
                this.SummaryShowAverageRank = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowAverageRank", localFunction));
                this.SummaryShowAverageDifference = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowAverageDifference", localFunction));
                this.SummaryShowStationCount = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SummaryShowStationCount", localFunction));
                this.HasSpecialOptions = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasSpecialOptions", localFunction));

                this.DayPartOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPartOption", localFunction));

                this.SortByOption1 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByOption1", localFunction));
                this.SortByOption2 = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByOption2", localFunction));
                this.SortByOptionValue = DatabaseConnect.DataRowField(row, "SortByOptionValue", localFunction);
                this.SeperateTabBy = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SeperateTabBy", localFunction));
                this.NielsenPPMDiaryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenPPMDiaryTypeID", localFunction));

               



                this.SortByTallyReportGroupBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByTallyReportGroupBookID", localFunction));
                this.SortByTallyReportGroupDemoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByTallyReportGroupDemoID", localFunction));
                this.SortByTallyReportGroupEstimateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByTallyReportGroupEstimateID", localFunction));
                this.SortByTallyReportGroupDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByTallyReportGroupDayPartID", localFunction));
                this.SortByIHeartMediaFirst = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SortByIHeartMediaFirst", localFunction));
                this.SortByScoreType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortByScoreType", localFunction));


                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                //
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
        /* Add/Update/REmove/Copy */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroup.MasterTableID, fieldName, this.TallyReportGroupID, fieldValue);
        }
        public static void Update(int tallyReportGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            reportGroup.Update(fieldName, fieldValue, trackChanges);
        }
        public string UpdateName()
        {
            /*************************************************************************/
            /* This is called from Connect Website */
            /*************************************************************************/

            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.TabName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1742));
            }
            this.Update("TabName", this.TabName);
            this.Update("HasSpecialOptions", this.HasSpecialOptions);
            return CMM.JSON.jsonWrite(true, this.TallyReportGroupID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Copy(string newTabName, bool isTemplate,bool isGlobalTemplate)
        {

            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //validation
            #region
            if (this.TallyReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1741));
            }

            if (string.IsNullOrEmpty(newTabName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2052));
            }
            #endregion

            int userID = Functions.ConnectUserID();

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-copy");
                data.AddParam("@TallyReportID", this.TallyReportID);
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TabName", newTabName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupID = data.NewID(true);


                if (isTemplate)
                {
                    CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(this.TallyReportGroupID);
                    tallyReportGroup.Update("IsTemplate", isTemplate);
                    tallyReportGroup.Update("TallyReportID", 1);
                    tallyReportGroup.Update("TemplatePersonnelID", userID);

                }
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupID.ToString());

        }
        public static int CopyFromOtherReport(int tallyReportID, int oldTallyReportGroupID)
        {
            int newTallyReportGroupID = 0;

            TallyReportGroup oldTallyReportGroup = new TallyReportGroup(oldTallyReportGroupID);

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-copy");
                data.AddParam("@TallyReportID", tallyReportID);
                data.AddParam("@TallyReportGroupID", oldTallyReportGroupID);
                data.AddParam("@TabName", oldTallyReportGroup.TabName);
                data.AddParam("@UserName", Functions.CurrentUser());
                newTallyReportGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                data.Dispose();
            }

            //let's update the report id
            if (newTallyReportGroupID > 0)
            {
                TallyReportGroup.Update(newTallyReportGroupID, "TallyReportID", tallyReportID);
            }


            return newTallyReportGroupID;
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Add()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //validation
            #region
            if (this.TallyReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1741));
            }

            if (string.IsNullOrEmpty(this.TabName))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1742));
            }
            #endregion

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-add");
                data.AddParam("@TallyReportID", this.TallyReportID);
                data.AddParam("@TabName", this.TabName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupID = data.NewID(true);
                this.Update("SummaryByOption", this.SummaryByOption);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, this.TallyReportGroupID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-remove");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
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

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string ReOrder(string tallyReportGroupList)
        {
            string[] tallyReportGroupArray = Functions.Split(tallyReportGroupList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupArray.Length; counter++)
            {
                int tallyReportGroupID = Functions.cmm_cint(tallyReportGroupArray[counter]);
                if (tallyReportGroupID > 0)
                {
                    showOrder++;
                    TallyReportGroup.Update(tallyReportGroupID, "ShowOrder", showOrder);
                }
            }
            return CMM.JSON.jsonWrite(true, "done");

        }
        /*************************************************************************/
        #endregion


        /*************************************************************************/
        public static string MarketSingleAdd(int tallyReportGroupID, int nielsenMarketID)
        {

            bool marketFound = false;
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);

            if (nielsenMarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Market");
            }

            //get a list of all the markets in the group list (should only be one)
            CMM.TallyReportGroupStation[] groupStationList = CMM.TallyReportGroupStation.MarketListByTab(tallyReportGroupID);


            for (int counter = 0; counter < groupStationList.Length; counter++)
            {
                TallyReportGroupStation tallyReportGroupStation = groupStationList[counter];
                if (tallyReportGroupStation.NielsenMarketID != nielsenMarketID)
                {
                    TallyReportGroupStation.Remove(tallyReportGroupStation.TallyReportGroupStationID);
                }
                else
                {
                    marketFound = true;
                }
            }

            //if the market wasn't found, then let's add it
            if (!marketFound)
            {
                TallyReportGroupStation addTallyReportGroupStation = new TallyReportGroupStation();
                addTallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
                addTallyReportGroupStation.NielsenMarketID = nielsenMarketID;
                addTallyReportGroupStation.Add();

                //Validate Report
                CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

                //if the market changed, then we want to remove any stations
                for (int counter = 0; counter < groupStationList.Length; counter++)
                {
                    TallyReportGroupStation tallyReportGroupStation = groupStationList[counter];
                    if (tallyReportGroupStation.NielsenStationID > 0)
                    {
                        TallyReportGroupStation.Remove(tallyReportGroupStation.TallyReportGroupStationID);
                    }                    
                }

                TallyReportGroup.Update(tallyReportGroupID, "StationOption", 1);
            }

            return CMM.JSON.jsonWrite(true, "Success");

        }

        public int GetNielsenMarketID()
        {
            
            return GetNielsenMarketID(this.TallyReportGroupID);
        }
        public static int GetNielsenMarketID(int tallyReportGroupID)
        {
            int nielsenMarketID = 0;

            
            //get a list of all the markets in the group list (should only be one)
            CMM.TallyReportGroupStation[] groupStationList = CMM.TallyReportGroupStation.MarketListByTab(tallyReportGroupID);

            if (groupStationList.Length == 1)
            {
                nielsenMarketID = groupStationList[0].NielsenMarketID;
            }
            else
            {
                nielsenMarketID = 0;
            }

            //if it's Rollup, then we want to override, and we just pick NEW YOTK
            if ((nielsenMarketID == 0) && (tallyReportGroupID == IHeartTrendReports.TALLY_FORMAT_ROLLUP_REPORT_GROUP_ID))
            {
                nielsenMarketID = 3;

            }
            return nielsenMarketID;

        }


        /****************************************************************************************/
        //  FORMAT OPTIONS
        /****************************************************************************************/
        #region
        public string FormatWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //see if we have a Market
            int nielsenMarketID = this.GetNielsenMarketID();
            if (nielsenMarketID == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4602) + "</div>";
                return writeOptions;
            }

            //get a list of just the formats
            CMM.TallyReportGroupStation[] selectedFormatList = CMM.TallyReportGroupStation.FormatListByTab(this.TallyReportGroupID);

            //based on the forma option type, write out the message
            switch (this.FormatOption)
            {
                case 1:     //all formats
                    writeOptions = cmmApp.GetHelpText(4597);
                    break;
                case 2:     //speicfic formats                    
                    //depending on the # of Options
                    if (selectedFormatList.Length == 0)
                    {
                        //if they haven't selected any Formats, then show the message
                        writeOptions = "<div class=\"alert alert-cmm\">" + cmmApp.GetHelpText(1884) + "</div>";
                    }
                    else
                    {
                        //loop through all the formats and add them to the write options
                        CMM.Format[] formatList = CMM.Format.List();

                        for (int counter = 0; counter < selectedFormatList.Length; counter++)
                        {
                            CMM.TallyReportGroupStation record = selectedFormatList[counter];
                            CMM.Format format = CMM.Format.Find(formatList, record.FormatID);

                            if (!string.IsNullOrEmpty(writeOptions))
                            {
                                writeOptions += "<br>";
                            }
                            writeOptions += "<strong>" + format.FormatName + "</strong>";
                        }
                        break;


                    }

                    //if seperate file, but only if there is more than 1 format
                    if ((this.FormatSeperateFile) && (selectedFormatList.Length > 1))
                    {
                        writeOptions += "<hr>" + cmmApp.GetHelpText(4598);

                    }

                    break;
            }

            
            return writeOptions;

        }
        public static void FormatSettingsUpdate(int tallyReportGroupID, int formatOption, bool formatSeperateFile)
        {
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            reportGroup.Update("FormatOption", formatOption);

            //Validate Report
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);
        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  OWNER OPTIONS
        /****************************************************************************************/
        #region
        public string OwnerWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //see if we have a Market
            int nielsenMarketID = this.GetNielsenMarketID();
            if (nielsenMarketID == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4602) + "</div>";
                return writeOptions;
            }

            //get a list of just the formats
            CMM.TallyReportGroupStation[] selectedOwnerList = CMM.TallyReportGroupStation.OwnerListByTab(this.TallyReportGroupID);

            //based on the forma option type, write out the message
            switch (this.OwnerOption)
            {
                case 1:     //all formats
                    writeOptions = cmmApp.GetHelpText(1887);
                    break;
                case 2:     //speicfic formats

                    if (selectedOwnerList.Length == 0)
                    {
                        //if they haven't selected any Owners, then show the message
                        writeOptions = "<div class=\"alert alert-cmm\">" + cmmApp.GetHelpText(4599) + "</div>";
                    }
                    else
                    {
                        //loop through all the formats and add them to the write options
                        CMM.Owner[] ownerList = CMM.Owner.List();

                        for (int counter = 0; counter < selectedOwnerList.Length; counter++)
                        {
                            CMM.TallyReportGroupStation record = selectedOwnerList[counter];
                            CMM.Owner owner = CMM.Owner.Find(ownerList, record.OwnerID);

                            if (!string.IsNullOrEmpty(writeOptions))
                            {
                                writeOptions += "<br>";
                            }
                            writeOptions += "<strong>" + owner.OwnerName + "</strong>";
                        }
                        break;


                    }
                    break;
            }

            return writeOptions;

        }
        public static void OwnerSettingsUpdate(int tallyReportGroupID, int ownerOption)
        {
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            reportGroup.Update("OwnerOption", ownerOption);

            //Validate Report
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);
        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  STATION OPTIONS
        /****************************************************************************************/
        #region
        public string StationWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //see if we have a Market
            int nielsenMarketID = this.GetNielsenMarketID();
            if (nielsenMarketID == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4602) + "</div>";
                return writeOptions;
            }

            //get a list of just the stations
            CMM.TallyReportGroupStation[] selectedStationList = CMM.TallyReportGroupStation.StationListByTab(this.TallyReportGroupID);

            //based on the forma option type, write out the message
            switch (this.StationOption)
            {
                case 1:     //all stations
                    writeOptions = cmmApp.GetHelpText(4601);
                    break;
                case 2:     //speicfic stations

                    if (selectedStationList.Length == 0)
                    {
                        //if they haven't selected any stations, then show the message
                        writeOptions = "<div class=\"alert alert-cmm\">" + cmmApp.GetHelpText(4600) + "</div>";
                    }
                    else
                    {
                        //loop through all the stations and add them to the write options
                        CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                        for (int counter = 0; counter < selectedStationList.Length; counter++)
                        {
                            CMM.TallyReportGroupStation record = selectedStationList[counter];
                            CMM.NielsenStation nielsenStation = CMM.NielsenStation.Find(nielsenStationList, record.NielsenStationID);
                            CMM.Station cmmStation = new Station(nielsenStation.CMMStationID);

                            if (!string.IsNullOrEmpty(writeOptions))
                            {
                                writeOptions += "<br>";
                            }

                            if (cmmStation.StationID == 0)
                            {
                                writeOptions += "<strong>" + nielsenStation.NielsenStationName + "</strong>";
                            }
                            else
                            {
                                writeOptions += "<strong>" + cmmStation.StationName + "</strong>";
                            }
                        }
                        break;


                    }
                    break;
            }

            return writeOptions;

        }
        public static void StationSettingsUpdate(int tallyReportGroupID, int stationOption)
        {
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            reportGroup.Update("StationOption", stationOption);

            //Validate Report
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

        }
        #endregion
        /****************************************************************************************/


        /****************************************************************************************/
        //  DEMO OPTIONS
        /****************************************************************************************/
        #region
        public string DemoWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupDemo[] selectedDemoList = CMM.TallyReportGroupDemo.ListByTab(this.TallyReportGroupID);

            //if we have demo records, then show message
            if (selectedDemoList.Length == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4603) + "</div>";
                return writeOptions;
            }

            //loop through all the options and display them
            for (int counter = 0; counter < selectedDemoList.Length; counter++)
            {
                CMM.TallyReportGroupDemo record = selectedDemoList[counter];
                string writeDemoName = record.GetSetupName();

                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + writeDemoName + "</strong>";
            }


            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  DAYPART OPTIONS
        /****************************************************************************************/
        #region
        public string DaypartWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupDayPart[] dayPartList = CMM.TallyReportGroupDayPart.ListByTab(this.TallyReportGroupID);

            //if we have demo records, then show message
            if (dayPartList.Length == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4604) + "</div>";
                return writeOptions;
            }

            //loop through all the options and display them
            for (int counter = 0; counter < dayPartList.Length; counter++)
            {
                CMM.TallyReportGroupDayPart record = dayPartList[counter];
                string writeDayPartName = record.GetReportDisplayName();

                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + writeDayPartName + "</strong>";
            }


            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  ESTIMATE OPTIONS
        /****************************************************************************************/
        #region
        public string EstimateWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupEstimate[] estimateList = CMM.TallyReportGroupEstimate.ListByTab(this.TallyReportGroupID);

            //if we have demo records, then show message
            if (estimateList.Length == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4605) + "</div>";
                return writeOptions;
            }

            //loop through all the options and display them
            for (int counter = 0; counter < estimateList.Length; counter++)
            {
                CMM.TallyReportGroupEstimate record = estimateList[counter];
                CMM.TallyEstimateDefinition estimate = new CMM.TallyEstimateDefinition(record.TallyEstimateDefinitionID);
                string writeEstimateName = estimate.GetDisplayName();
                               
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + writeEstimateName + "</strong>";

                if (!estimate.AllowAverages)
                {
                 //   writeOptions += " <i>( - " + writeEstimateName;
                }
            }


            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  BOOK OPTIONS
        /****************************************************************************************/
        #region
        public string BookWriteOutSelectedOptions()
        {
            string writeOptions = "";
            int nielsenMarketID = this.GetNielsenMarketID();

            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get a list of the books
            CMM.TallyReportGroupBook[] groupBookList = CMM.TallyReportGroupBook.ListByTab(this.TallyReportGroupID);

            //if we don't have any books setup
            if (groupBookList.Length == 0)
            {
                writeOptions = "<div class=\"alert alert-cmm text-center\">" + cmmApp.GetHelpText(4609) + "</div>";
                return writeOptions;
            }

            //loop through all the groub books and build out the list
            for (int counter = 0; counter < groupBookList.Length; counter++)
            {
                CMM.TallyReportGroupBook record = groupBookList[counter];
                CMM.TallyReportGroupBook groupBook = groupBookList[counter];
                string writeBookName = groupBook.GetBookName(nielsenMarketID);
                
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + writeBookName + "</strong>";
            }


            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  CHART OPTIONS
        /****************************************************************************************/
        #region
        public bool AllowCharts()
        {
            CMM.TallyReportGroupBook[] groupBookList = CMM.TallyReportGroupBook.ListByTab(this.TallyReportGroupID);
            bool allowCharts = false;

            for (int counter = 0; counter < groupBookList.Length; counter++)
            {
                CMM.TallyReportGroupBook reportGroupBook = groupBookList[counter];
                if (reportGroupBook.GroupTypeID == TallyReportGroupBook.GROUP_TYPE_LAST_NUMBER_BOOKS)
                {
                    if (reportGroupBook.NumBooks > 1)
                    {
                        allowCharts = true;

                    }
                }
            }

            return allowCharts;
        }
        public string ChartWriteOutSelectedOptions()
        {
            string writeOptions = "";
            int nielsenMarketID = this.GetNielsenMarketID();

            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupChart[] chartList = CMM.TallyReportGroupChart.ListByGroup(this.TallyReportGroupID);

            //if we don't have any books setup
            if (chartList.Length == 0)
            {
                writeOptions = "<div class=\"text-center\">" + cmmApp.GetHelpText(4610) + "</div>";
                return writeOptions;
            }

            //loop through all the options and display them
            int chartCounter = 0;
            for (int counter = 0; counter < chartList.Length; counter++)
            {
                CMM.TallyReportGroupChart record = chartList[counter];
                string writeChartInformation = record.WriteChartInformation(nielsenMarketID);
                chartCounter++;

                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<hr>";
                }

                string writeChartNumber = "Chart #" + chartCounter;
                writeOptions += "<div class=\"card card-cmm\">";
                writeOptions += "     <div class=\"card-header text-center\">" + writeChartNumber + "</div>";
                writeOptions += "     <div class=\"card-body\">";
                writeOptions += writeChartInformation;
                writeOptions += "     </div>";
                writeOptions += "</div>";
            }

            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  GROUP BY OPTIONS
        /****************************************************************************************/
        #region
        public string GroupByWriteOutSelectedOptions()
        {
            string writeOptions = "";
            //CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            //cmmApp.LoadHelpList();

            writeOptions = "<strong>" + CMM.TallyReport.GroupByName(this.GroupByOption) + "</strong>";

            return writeOptions;

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  SUMMARY OPTIONS
        /****************************************************************************************/
        #region
        public string SummaryWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            bool hasOptions = false;

            if (this.SummaryShowStationCount)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3063) + "</strong>";
            }

            if (this.SummaryShowStations)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3056) + "</strong>";
            }

            if (this.SummaryShowStationsBottomOfReport)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3143) + "</strong>";
            }

            if (this.SummaryShowTotalValue)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3057) + "</strong>";
            }

            if (this.SummaryShowTotalRank)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3058) + "</strong>";
            }

            if (this.SummaryShowTotalDifference)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3059) + "</strong>";
            }

            if (this.SummaryShowAverageValue)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3060) + "</strong>";
            }

            if (this.SummaryShowAverageRank)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3061) + "</strong>";
            }

            if (this.SummaryShowAverageDifference)
            {
                hasOptions = true;
                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + cmmApp.GetHelpText(3062) + "</strong>";
            }

            if (!hasOptions)
            {
                writeOptions += "<strong>" + cmmApp.GetHelpText(4620) + "</strong>";
            }
            return writeOptions;

        }
        public static void SummaryUpdate()
        {
            int tallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");
            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(tallyReportGroupID);

            bool summaryShowStationCount = CMM.Functions.FormDataBool("SummaryShowStationCount");
            bool summaryShowStations = CMM.Functions.FormDataBool("SummaryShowStations");
            bool summaryShowStationsBottomOfReport = CMM.Functions.FormDataBool("SummaryShowStationsBottomOfReport");
            bool summaryShowTotalValue = CMM.Functions.FormDataBool("SummaryShowTotalValue");
            bool summaryShowTotalRank = CMM.Functions.FormDataBool("SummaryShowTotalRank");
            bool summaryShowTotalDifference = CMM.Functions.FormDataBool("SummaryShowTotalDifference");
            bool summaryShowAverageValue = CMM.Functions.FormDataBool("SummaryShowAverageValue");
            bool summaryShowAverageRank = CMM.Functions.FormDataBool("SummaryShowAverageRank");
            bool summaryShowAverageDifference = CMM.Functions.FormDataBool("SummaryShowAverageDifference");

            tallyReportGroup.Update("SummaryShowStationCount", summaryShowStationCount);
            tallyReportGroup.Update("SummaryShowStations", summaryShowStations);
            tallyReportGroup.Update("SummaryShowStationsBottomOfReport", summaryShowStationsBottomOfReport);
            tallyReportGroup.Update("SummaryShowTotalValue", summaryShowTotalValue);
            tallyReportGroup.Update("SummaryShowTotalRank", summaryShowTotalRank);
            tallyReportGroup.Update("SummaryShowTotalDifference", summaryShowTotalDifference);
            tallyReportGroup.Update("SummaryShowAverageValue", summaryShowAverageValue);
            tallyReportGroup.Update("SummaryShowAverageRank", summaryShowAverageRank);
            tallyReportGroup.Update("SummaryShowAverageDifference", summaryShowAverageDifference);
        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  SORT OPTIONS
        /****************************************************************************************/
        #region
        public string SortWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReport.TallySortBy sortByOption1 = new TallyReport.TallySortBy(this.SortByOption1);

            //if we aren't doing any sorts, then just show NONE
            if (this.SortByOption1 == CMM.TallyReport.TallySortBy.SORT_BY_NONE)
            {
                writeOptions = "<strong>" + sortByOption1.SortByName + "</strong>";
                return writeOptions;
            }

            writeOptions = "<strong>Sort By: " + sortByOption1.SortByName + "</strong>";

            if (this.SortByOption2 != CMM.TallyReport.TallySortBy.SORT_BY_NONE)
            {
                CMM.TallyReport.TallySortBy sortByOption2 = new TallyReport.TallySortBy(this.SortByOption2);
                writeOptions += "<br><strong>Then By: " + sortByOption2.SortByName + "</strong>";

            }

            return writeOptions;

        }
        public static void SortUpdate()
        {
            int tallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");
            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(tallyReportGroupID);

            int sortByOption1 = CMM.Functions.FormDataNumber("SortByOption1");
            int sortByOption2 = CMM.Functions.FormDataNumber("SortByOption2");
            int sortByTallyReportGroupBookID = CMM.Functions.FormDataNumber("SortByTallyReportGroupBookID");
            bool sortByIHeartMediaFirst = CMM.Functions.FormDataBool("SortByIHeartMediaFirst");
            int sortByTallyReportGroupDemoID = CMM.Functions.FormDataNumber("SortByTallyReportGroupDemoID");
            int sortByTallyReportGroupDayPartID = CMM.Functions.FormDataNumber("SortByTallyReportGroupDayPartID");
            int sortByTallyReportGroupEstimateID = CMM.Functions.FormDataNumber("SortByTallyReportGroupEstimateID");
            int sortByScoreType = CMM.Functions.FormDataNumber("SortByScoreType");

            tallyReportGroup.Update("SortByOption1", sortByOption1);

            if (sortByOption1 == CMM.TallyReport.TallySortBy.SORT_BY_NONE)
            {
                sortByOption2 = CMM.TallyReport.TallySortBy.SORT_BY_NONE;
            }

            if (sortByOption1 == sortByOption2)
            {
                sortByOption2 = CMM.TallyReport.TallySortBy.SORT_BY_NONE;
            }
            tallyReportGroup.Update("SortByOption2", sortByOption2);


            //book estimate options
            tallyReportGroup.Update("SortByTallyReportGroupBookID", sortByTallyReportGroupBookID);
            tallyReportGroup.Update("SortByIHeartMediaFirst", sortByIHeartMediaFirst);
            tallyReportGroup.Update("SortByOption2", sortByOption2);
            tallyReportGroup.Update("SortByTallyReportGroupDemoID", sortByTallyReportGroupDemoID);
            tallyReportGroup.Update("SortByTallyReportGroupDayPartID", sortByTallyReportGroupDayPartID);
            tallyReportGroup.Update("SortByTallyReportGroupEstimateID", sortByTallyReportGroupEstimateID);
            tallyReportGroup.Update("SortByScoreType", sortByScoreType);


            //Validate
            CMM.TallyReport.ValidateReportProcess(tallyReportGroup.TallyReportID);

        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  FIELD OPTIONS
        /****************************************************************************************/
        #region
        public string FieldWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupColumn[] columnList = CMM.TallyReportGroupColumn.ListByGroup(this.TallyReportGroupID);

            //if we don't have any books setup
            if (columnList.Length == 0)
            {
                writeOptions = "<div class=\"text-center\">" + cmmApp.GetHelpText(4610) + "</div>";
                return writeOptions;
            }

            //loop through all the options and display them
            int showOrder = 0;
            for (int counter = 0; counter < columnList.Length; counter++)
            {
                CMM.TallyReportGroupColumn column = columnList[counter];
                CMM.TallyColumnStandard standardColumn = column.StandardColumn;
                showOrder++;
                
                string freezeColumn = "";
                if (column.FreezeColumn)
                {
                    freezeColumn = " (F)";
                }

                if (!string.IsNullOrEmpty(writeOptions))
                {
                    writeOptions += "<br>";
                }

                writeOptions += "<strong>" + showOrder + ". " + standardColumn.ColumnName + " " + freezeColumn + "</strong>";
            }

            return writeOptions;

        }
        #endregion
        /****************************************************************************************/


        /****************************************************************************************/
        //  ADDIONAL OPTIONS
        /****************************************************************************************/
        #region
        public string AdditionalWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.AdminFont adminFont = new AdminFont(this.FontStyleID);
            writeOptions += "<strong>Font: " + adminFont.AdminFontName + "</strong>";
            writeOptions += "<br><strong>Zoom: " + this.ZoomPercent+ "%</strong>";
            writeOptions += "<hr>";

            if (this.EmphasizeIHeartStation)
            {
                writeOptions += cmmApp.GetHelpText(2867) + "<hr>";
            }
            if (this.HighlightTies)
            {
                writeOptions += cmmApp.GetHelpText(2872) + "<hr>";
            }

            if (this.HideRemoveFromAnalysisStations)
            {
                writeOptions += cmmApp.GetHelpText(2865) + "<hr>";
            }

            if (this.AddDataFilterInExcel)
            {
                writeOptions += cmmApp.GetHelpText(4670) + "<hr>";
            }

            if (this.IncludeTabSelectorList)
            {
                writeOptions += cmmApp.GetHelpText(4685);
            }

            

            

            return writeOptions;

        }
        public static void AdditionalOptionsUpdate()
        {
            int tallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");
            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(tallyReportGroupID);

            bool emphasizeIHeartStation = CMM.Functions.FormDataBool("EmphasizeIHeartStation");
            bool highlightTies = CMM.Functions.FormDataBool("HighlightTies");
            bool hideRemoveFromAnalysisStations = CMM.Functions.FormDataBool("HideRemoveFromAnalysisStations");
            int fontStyleID = CMM.Functions.FormDataNumber("FontStyleID");
            int zoomPercent = CMM.Functions.FormDataNumber("ZoomPercent");
            bool addDataFilterInExcel = CMM.Functions.FormDataBool("AddDataFilterInExcel");
            bool includeTabSelectorList = CMM.Functions.FormDataBool("IncludeTabSelectorList");

            //additional options
            tallyReportGroup.Update("EmphasizeIHeartStation", emphasizeIHeartStation);
            tallyReportGroup.Update("HighlightTies", highlightTies);
            tallyReportGroup.Update("HideRemoveFromAnalysisStations", hideRemoveFromAnalysisStations);
            tallyReportGroup.Update("FontStyleID", fontStyleID);
            tallyReportGroup.Update("ZoomPercent", zoomPercent);
            tallyReportGroup.Update("AddDataFilterInExcel", addDataFilterInExcel);
            tallyReportGroup.Update("IncludeTabSelectorList", includeTabSelectorList);


            //Validate
            CMM.TallyReport.ValidateReportProcess(tallyReportGroup.TallyReportID);
            
        }
        #endregion
        /****************************************************************************************/

        /****************************************************************************************/
        //  SEPARATE TAB/FILE OPTIONS
        /****************************************************************************************/
        #region
        public string SeparateTabFileWriteOutSelectedOptions()
        {
            string writeOptions = "";
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //Seperate Tab
            writeOptions = "<strong>Separate Tab: </strong>";
            switch (this.SeperateTabBy)
            {
                case TallyReport.SEPERATE_TAB_BY_NONE:
                    writeOptions += "<strong>None</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_OWNER:
                    writeOptions += "<strong>Owner</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_STATION:
                    writeOptions += "<strong>Station</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_MARKET:
                    writeOptions += "<strong>Market</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_DAYPART:
                    writeOptions += "<strong>Daypart</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_DEMO:
                    writeOptions += "<strong>Demo</strong>";
                    break;
                case TallyReport.SEPERATE_TAB_BY_ESTIMATE:
                    writeOptions += "<strong>Estimate</strong>";
                    break;              
            }

            if (this.FormatSeperateFile)
            {
                writeOptions += "<hr>";
                writeOptions += "<strong>Separate File For Each Format</strong>";
            }
            if (this.MarketSeperateFile)
            {
                writeOptions += "<hr>";
                writeOptions += "<strong>Separate File For Each Market</strong>";
            }

            return writeOptions;

        }
        public static void SeparateTabFileUpdate()
        {
            int tallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");
            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(tallyReportGroupID);

            int seperateTabBy = CMM.Functions.FormDataNumber("SeperateTabBy");
            bool formatSeperateFile = CMM.Functions.FormDataBool("FormatSeperateFile");
            bool marketSeperateFile = CMM.Functions.FormDataBool("MarketSeperateFile");

            //additional options
            tallyReportGroup.Update("SeperateTabBy", seperateTabBy);
            tallyReportGroup.Update("FormatSeperateFile", formatSeperateFile);
            tallyReportGroup.Update("MarketSeperateFile", marketSeperateFile);

            //Validate
            CMM.TallyReport.ValidateReportProcess(tallyReportGroup.TallyReportID);

        }
        #endregion
        /****************************************************************************************/




        /*************************************************************************/
        public bool AllowSeparateTabOptions(ref bool allowSeperateTabByFormat, ref bool allowSeperateTabByOwner, ref bool allowSeperateTabByStation, ref bool allowSeperateTabByDemo, ref bool allowSeperateTabByDaypart, ref bool allowSeperateTabByEstimate)
        {
            bool allowSeparateTabOptions = false;

            CMM.TallyReportGroupStation[] reportGroupStationList = CMM.TallyReportGroupStation.ListByTab(this.TallyReportGroupID);

            if (this.FormatOption != 1)
            {
                CMM.TallyReportGroupStation[] formatFilterList = Array.FindAll(reportGroupStationList, x => x.FormatID > 0);
                if (formatFilterList.Length > 1)
                {
                    allowSeperateTabByFormat = true;
                    allowSeparateTabOptions = true;
                }
            }
            else
            {
                allowSeperateTabByFormat = true;
                allowSeparateTabOptions = true;

            }

            if (this.OwnerOption != 1)
            {
                CMM.TallyReportGroupStation[] ownerFilterList = Array.FindAll(reportGroupStationList, x => x.OwnerID > 0);
                if (ownerFilterList.Length > 1)
                {
                    allowSeperateTabByOwner = true;
                    allowSeparateTabOptions = true;
                }
            }
            else
            {
                allowSeperateTabByOwner = true;
                allowSeparateTabOptions = true;
            }

            if (this.StationOption != 1)
            {
                CMM.TallyReportGroupStation[] stationFilterList = Array.FindAll(reportGroupStationList, x => x.NielsenStationID > 0);
                if (stationFilterList.Length > 1)
                {
                    allowSeperateTabByStation = true;
                    allowSeparateTabOptions = true;
                }
            }
            else
            {
                allowSeperateTabByStation = true;
                allowSeparateTabOptions = true;
            }

            CMM.TallyReportGroupDemo[] reportGroupDemoList = CMM.TallyReportGroupDemo.ListByTab(this.TallyReportGroupID);
            if (reportGroupDemoList.Length > 1)
            {
                allowSeperateTabByDemo = true;
                allowSeparateTabOptions = true;
            }

            CMM.TallyReportGroupDayPart[] reportGroupDaypartList = CMM.TallyReportGroupDayPart.ListByTab(this.TallyReportGroupID);
            if (reportGroupDaypartList.Length > 1)
            {
                allowSeperateTabByDaypart = true;
                allowSeparateTabOptions = true;
            }

            CMM.TallyReportGroupEstimate[] reportGroupEstimateList = CMM.TallyReportGroupEstimate.ListByTab(this.TallyReportGroupID);
            if (reportGroupEstimateList.Length > 1)
            {
                allowSeperateTabByEstimate = true;
                allowSeparateTabOptions = true;
            }
            return allowSeparateTabOptions;
        }
        public bool IsPPMReportGroup()
        {
            int nielsenMarketID = this.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
            if (nielsenMarket.NielsenPPMDiaryTypeID==CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                return true;
            }

            return false;
        }






        public static bool ValidateReportGroup(int tallyReportGroupID)
        {
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            return tallyReportGroup.ValidateReportGroup();
        }
        public bool ValidateReportGroup()
        {
            string returnMessage = "";

            TallyReport tallyReport = new TallyReport(this.TallyReportID);

            //load the sub items
            this.ColumnList = TallyReportGroupColumn.ListByGroup(this.TallyReportGroupID);
            this.DayPartList = TallyReportGroupDayPart.ListByTab(this.TallyReportGroupID);
            this.EstimateList = TallyReportGroupEstimate.ListByTab(this.TallyReportGroupID);
            this.DemoList = TallyReportGroupDemo.ListByTab(this.TallyReportGroupID);
            this.StationList = TallyReportGroupStation.ListByTab(this.TallyReportGroupID);
            this.BookDataList = TallyReportGroupBook.ListByTab(this.TallyReportGroupID);

            /*********************************************************************/
            // VALIDATE MARKET
            /*********************************************************************/
            #region
            int nielsenMarketID = this.GetNielsenMarketID();
            if (nielsenMarketID == 0)
            {
                returnMessage += "- You need to select A Market<br>";
            }
            #endregion

            /*********************************************************************/
            // VALIDATE FORMAT
            /*********************************************************************/
            #region
            if (this.FormatOption != 1)
            {
                CMM.TallyReportGroupStation[] filterFormatGroup = Array.FindAll(this.StationList, x => x.FormatID > 0);
                if (filterFormatGroup.Length == 0)
                {
                    returnMessage += "- You need to select one or more <strong>FORMATS</strong><br>";
                }

            }
            #endregion

            /*********************************************************************/
            // VALIDATE OWNER
            /*********************************************************************/
            #region
            if (this.OwnerOption != 1)
            {
                CMM.TallyReportGroupStation[] filterOwnerGroup = Array.FindAll(this.StationList, x => x.OwnerID > 0);
                if (filterOwnerGroup.Length == 0)
                {
                    returnMessage += "- You need to select one or more <strong>OWNERS</strong><br>";
                }

            }
            #endregion

            /*********************************************************************/
            // VALIDATE Station
            /*********************************************************************/
            #region
            if (this.StationOption != 1)
            {
                CMM.TallyReportGroupStation[] filterStationGroup = Array.FindAll(this.StationList, x => x.NielsenStationID > 0);
                if (filterStationGroup.Length == 0)
                {
                    returnMessage += "- You need to select one or more <strong>STATIONS</strong><br>";
                }

            }
            #endregion

            /*********************************************************************/
            //VALIDATE Demo
            /*********************************************************************/
            #region
            if (this.DemoList.Length == 0)
            {
                returnMessage += "- You need to select an <strong>DEMO OPTION</strong><br>";
            }
            #endregion

            /*********************************************************************/
            // VALIDATE Daypart
            /*********************************************************************/
            #region
            if (this.DayPartList.Length == 0)
            {
                returnMessage += "- You need to select a <strong>DAYPART OPTION</strong><br>";
            }
            #endregion

            /*********************************************************************/
            // VALIDATE Estimate
            /*********************************************************************/
            #region
            if (this.EstimateList.Length == 0)
            {
                returnMessage += "- You need to select at least one <strong>ESTIMATE OPTION</strong>";
            }
            #endregion

            /*********************************************************************/
            // VALIDATE Book
            /*********************************************************************/
            #region
            if (this.BookDataList.Length == 0)
            {
                returnMessage += "- You need to select at least one <strong>BOOK GROUP OPTION</strong><br>";
            }
            else
            {
                //Additional Book Options
            }

            #endregion

            /*********************************************************************/
            // VALIDATE Grouping
            /*********************************************************************/
            #region

            #endregion

            /*********************************************************************/
            // VALIDATE Sorting
            /*********************************************************************/
            #region

            #endregion

            /*********************************************************************/
            // VALIDATE Seperate Tabs
            /*********************************************************************/
            #region

            #endregion

            /*********************************************************************/
            // VALIDATE Fields
            /*********************************************************************/
            #region
           
            //figure out which fields they have in report
            #region
            bool hasDaypartField = false;
            bool hasDemoField = false;
            bool hasEstimateField = false;
            bool hasStationField = false;

            for (int fieldCounter = 0;  fieldCounter < this.ColumnList.Length; fieldCounter++)
            {
                CMM.TallyReportGroupColumn groupColumn = this.ColumnList[fieldCounter];

                switch (groupColumn.TallyColumnStandardID)
                {
                    case 10:  //Daypart
                        hasDaypartField = true;
                        break;
                    case 19:  //Estimate
                        hasEstimateField = true;
                        break;
                    case 22:  //Demo
                        hasDemoField = true;
                        break;
                    case 7:  //Station
                        hasStationField = true;
                        break;
                }
            }
            #endregion

            //make sure you can see Demo
            if (this.DemoList.Length > 1)
            {
                if (this.SeperateTabBy != TallyReport.SEPERATE_TAB_BY_DEMO)
                {
                    if (!hasDemoField)
                    {
                        returnMessage += "- You have selected more than one DEMO and the demo column/field isn't selected in your report (Under the FIELDS/COLUMNS)<br>";
                    }
                }
            }

            //make sure you can see Daypart
            if (this.DayPartList.Length > 1)
            {
                if (this.SeperateTabBy != TallyReport.SEPERATE_TAB_BY_DAYPART)
                {
                    if (!hasDaypartField)
                    {
                        returnMessage += "- You have selected more than one DAYPART and the daypart column/field isn't selected in your report (Under the FIELDS/COLUMNS)<br>";
                    }
                }
            }

            //make sure you can see Daypart
            if (this.EstimateList.Length > 1)
            {
                if (this.SeperateTabBy != TallyReport.SEPERATE_TAB_BY_ESTIMATE)
                {
                    if (!hasEstimateField)
                    {
                        returnMessage += "- You have selected more than one ESTIMATE and the estimate column/field isn't selected in your report (Under the FIELDS/COLUMNS)<br>";
                    }
                }
            }

            #endregion


            /*********************************************************************/
            // VALIDATE Charts
            /*********************************************************************/
            #region

            #endregion

            /*********************************************************************/
            // VALIDATE Additional Options
            /*********************************************************************/
            #region

            #endregion


            
            /*********************************************************************/
            //Finalize
            /*********************************************************************/
            if (!string.IsNullOrEmpty(returnMessage))
            {

                string updateMessage = tallyReport.ReportValidatedMessage;

                if (!string.IsNullOrEmpty(returnMessage))
                {
                    updateMessage += "<div class=\"text-center\">Group: <strong><u>" + this.TabName + "</u></strong> Issues</div>";
                    updateMessage += returnMessage;
                    updateMessage += "<hr>";
                }

                tallyReport.Update("ReportValidatedMessage", updateMessage);

                return false;
            }


            //if all good, then return true
            return true;
        }
        /*************************************************************************/

        public static string SetSortOptions()
        {
            //used on Connect

            int tallyReportGroupID = Functions.FormDataNumber("TallyReportGroupID");
            int tallyReportSortByID = Functions.FormDataNumber("tallyReportSortByID");

            int sortByTallyReportGroupBookID = Functions.FormDataNumber("SortByTallyReportGroupBookID");
            int sortByScoreType = Functions.FormDataNumber("SortByScoreType");
            int sortByTallyReportGroupDemoID = Functions.FormDataNumber("SortByTallyReportGroupDemoID");
            int sortByTallyReportGroupEstimateID = Functions.FormDataNumber("SortByTallyReportGroupEstimateID");
            int sortByTallyReportGroupDayPartID = Functions.FormDataNumber("SortByTallyReportGroupDayPartID");
            bool sortByIHeartMediaFirst = Functions.FormDataBool("SortByIHeartMediaFirst");

            CMM.TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);

            if (sortByTallyReportGroupBookID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Book");
            }
            if (sortByScoreType == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Score Type");
            }
            if ((sortByTallyReportGroupDemoID == 0) && (tallyReportGroup.SeperateTabBy != TallyReport.SEPERATE_TAB_BY_DEMO))
            {
                return CMM.JSON.jsonWrite(false, "Select a Demo");
            }
            if (sortByTallyReportGroupEstimateID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select an Estimate");
            }
            if (sortByTallyReportGroupDayPartID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Daypart");
            }
            tallyReportGroup.Update("SortByTallyReportGroupBookID", sortByTallyReportGroupBookID);
            tallyReportGroup.Update("SortByScoreType", sortByScoreType);
            tallyReportGroup.Update("SortByTallyReportGroupDemoID", sortByTallyReportGroupDemoID);
            tallyReportGroup.Update("SortByTallyReportGroupEstimateID", sortByTallyReportGroupEstimateID);
            tallyReportGroup.Update("SortByTallyReportGroupDayPartID", sortByTallyReportGroupDayPartID);
            tallyReportGroup.Update("SortByIHeartMediaFirst", sortByIHeartMediaFirst);

            return CMM.JSON.jsonWrite(true, tallyReportGroupID.ToString());

        }
        public string BuildSortByBookOptions()
        {
            string finalBookOptions = "";
            int nielsenMarketID = this.GetNielsenMarketID();
            //book
            #region
            finalBookOptions = "<strong>Book: </strong>";
            if (this.SortByTallyReportGroupBookID > 0)
            {
                CMM.TallyReportGroupBook tallyReportGroupBook = new TallyReportGroupBook(this.SortByTallyReportGroupBookID);

                finalBookOptions += tallyReportGroupBook.GetBookName(nielsenMarketID);
            }
            else
            {
                finalBookOptions += "N/A";
            }
            finalBookOptions += "<br>";
            #endregion

            //value type
            #region
            finalBookOptions += "<strong>Value Type: </strong>";
            switch (this.SortByScoreType)
            {
                case TallyReport.TallySortBy.SORT_BY_BOOK_VALUE: //
                    finalBookOptions += "Book Estimate";
                    break;
                case TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_PERC: //
                    finalBookOptions += "Difference %";
                    break;
                case TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_VALUE: //
                    finalBookOptions += "Difference Score";
                    break;
                case TallyReport.TallySortBy.SORT_BY_BOOK_AVG: //
                    finalBookOptions += "Average";
                    break;
                case TallyReport.TallySortBy.SORT_BY_SUMMARY_VALUE: //
                    finalBookOptions += "Summary";
                    break;
                default:
                    finalBookOptions += "N/A";
                    break;
            }           
            finalBookOptions += "<br>";
            #endregion

            //demo
            #region
            finalBookOptions += "<strong>Demo: </strong>";
            if (this.SortByTallyReportGroupDemoID > 0)
            {
                CMM.TallyReportGroupDemo tallyReportGroupDemo  = new TallyReportGroupDemo(this.SortByTallyReportGroupDemoID);

                finalBookOptions += tallyReportGroupDemo.GetFullName();                
            }
            else
            {
                finalBookOptions += "N/A";
            }
            finalBookOptions += "<br>";
            #endregion
      
            //estimate
            #region
            finalBookOptions += "<strong>Estimate: </strong>";
            if (this.SortByTallyReportGroupEstimateID > 0)
            {
                CMM.TallyReportGroupEstimate tallyReportGroupEstimate  = new TallyReportGroupEstimate(this.SortByTallyReportGroupEstimateID);
                CMM.TallyEstimateDefinition estimate = new CMM.TallyEstimateDefinition(tallyReportGroupEstimate.TallyEstimateDefinitionID);

                finalBookOptions += estimate.GetDisplayName();
            }
            else
            {
                finalBookOptions += "N/A";
            }
            finalBookOptions += "<br>";
            #endregion

            //daypart
            #region
            finalBookOptions +=  "<strong>Daypart: </strong>";
            if (this.SortByTallyReportGroupDayPartID > 0)
            {
                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = new TallyReportGroupDayPart(this.SortByTallyReportGroupDayPartID);
                finalBookOptions += tallyReportGroupDayPart.GetReportDisplayName();
            }
            else
            {
                finalBookOptions += "N/A";
            }
            finalBookOptions += "<br>";
            #endregion

            //iheart first
            #region
            finalBookOptions += "<strong>iHeartMedia First: </strong>";
            finalBookOptions += Functions.CBoolToText(this.SortByIHeartMediaFirst);
            #endregion


            return finalBookOptions;
        }
        public CMM.TallyReportGroupStation[] SetupSpecialStationOptions(int nielsenMarketID)
        {
            CMM.TallyReportGroupStation[] tallyReportGroupStationList = null;
            int counterIndex = -1;

            //dion
            this.MarketOption = 2;
            this.Update("MarketOption", 2); //specific markets

            //get te station list
            CMM.TallyReportSpecialOption[] specialOptionList = CMM.TallyReportSpecialOption.ListByType(this.TallyReportGroupID, nielsenMarketID, 1, false);
            if (specialOptionList.Length == 0) //no stations
            {
                this.FormatOption = 2;
                this.Update("FormatOption", 2); //specific formats

                CMM.TallyReportGroupStation[] formatList = CMM.TallyReportGroupStation.FormatListByTab(this.TallyReportGroupID);
                formatList = Array.FindAll(formatList, x => x.FormatID > 0);

                tallyReportGroupStationList = new TallyReportGroupStation[formatList.Length + 1];

                counterIndex++;
                tallyReportGroupStationList[counterIndex] = new TallyReportGroupStation();
                tallyReportGroupStationList[counterIndex].NielsenMarketID = nielsenMarketID;

                for (int counter = 0; counter < formatList.Length; counter++)
                {
                    CMM.TallyReportGroupStation groupFormat = formatList[counter];

                    counterIndex++;
                    tallyReportGroupStationList[counterIndex] = new TallyReportGroupStation();
                    tallyReportGroupStationList[counterIndex].FormatID = groupFormat.FormatID;
                }

            }
            else
            {
                this.FormatOption = 1;
                this.Update("FormatOption", 1); //all formats
                counterIndex++;
                tallyReportGroupStationList[counterIndex] = new TallyReportGroupStation();
                tallyReportGroupStationList[counterIndex].NielsenMarketID = nielsenMarketID;

                for (int counter = 0; counter < specialOptionList.Length; counter++)
                {
                    CMM.TallyReportSpecialOption specialOption = specialOptionList[counter];

                    counterIndex++;
                    tallyReportGroupStationList[counterIndex] = new TallyReportGroupStation();
                    tallyReportGroupStationList[counterIndex].NielsenStationID = specialOption.NielsenStationID;
                }
            }

            return tallyReportGroupStationList;
        }
        
  
        /*************************************************************************/
        public static TallyReportGroup[] ListByReport(int tallyReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.ListByReport()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-list-by-report");
                data.AddParam("@TallyReportID", tallyReportID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroup();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static TallyReportGroup[] TemplateList(int userID = 0)
        {
            if (userID == 0)
            {
                userID = Functions.ConnectUserID();
            }

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.TemplateList()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-template-list");
                data.AddParam("@PersonnelID", userID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroup();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static DropDownData[] TemplateDropDownList(int userID = 0)
        {
            if (userID == 0)
            {
                userID = Functions.ConnectUserID();
            }

            TallyReportGroup[] reportList = TemplateList(userID);

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[reportList.Length];

            for (int counter = 0; counter < reportList.Length; counter++)
            {
                TallyReportGroup tallyReportGroup = reportList[counter];

                string writeReportName = tallyReportGroup.TabName;

                if (tallyReportGroup.TemplatePersonnelID != userID)
                {
                    CMM.Personnel personnel = new Personnel(tallyReportGroup.TemplatePersonnelID);
                    writeReportName += "(" + personnel.Name + ")";
                }

                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = tallyReportGroup.TallyReportGroupID.ToString();
                dropDownList[counter].DropDownDescription = writeReportName;
            }

            return dropDownList;

        }
        public static TallyReportGroup[] UserTemplateList(int userID)
        {

            TallyReportGroup[] templateList = TemplateList(userID);

            //keep only the user ones
            templateList = Array.FindAll(templateList, x => x.TemplatePersonnelID == userID);

            return templateList;
        }
        public string ViewSettingsByType(string viewType)
        {
            string returnResults = "";
            viewType = Functions.LowerCase(viewType);
            TallyReportGroupStation[] tabStationList = TallyReportGroupStation.ListByTab(this.TallyReportGroupID);

            switch (viewType)
            {
                case "market":
                    #region
                    if (this.MarketOption == 1)
                    {
                        returnResults = "All Markets";
                    }
                    else
                    {
                        for (int counter = 0; counter < tabStationList.Length; counter++)
                        {
                            TallyReportGroupStation tabStation = tabStationList[counter];

                            if (tabStation.NielsenMarketID > 0)
                            {
                                NielsenMarket nielsenMarket = new NielsenMarket(tabStation.NielsenMarketID);
                                returnResults += nielsenMarket.NielsenMarketName + "<br>";
                            }

                            if (tabStation.TallyMarketGroupID > 0)
                            {
                                TallyMarketGroup marketGroup = new TallyMarketGroup(tabStation.TallyMarketGroupID);
                                returnResults += "<strong>" + marketGroup.GroupName + " (Group)</strong><br>";
                                TallyMarketGroupOption[] optionList = TallyMarketGroupOption.List(marketGroup.TallyMarketGroupID);
                                for (int optionCounter = 0; optionCounter < optionList.Length; optionCounter++)
                                {
                                    TallyMarketGroupOption groupOption = optionList[optionCounter];
                                    NielsenMarket nielsenMarket = new NielsenMarket(groupOption.NielsenMarketID);
                                    returnResults += "&nbsp;&nbsp;" + nielsenMarket.NielsenMarketName + "<br>";
                                }
                            }
                        }
                    }
                    #endregion
                    break;
                case "format":
                    #region
                    if (this.FormatOption == 1)
                    {
                        returnResults = "All Formats";
                    }
                    else
                    {
                        CMM.TallyReportGroupStation[] formatList = CMM.TallyReportGroupStation.FormatListByTab(this.TallyReportGroupID);
                        for (int counter = 0; counter < formatList.Length; counter++)
                        {
                            TallyReportGroupStation tabFormat = formatList[counter];
                            Format format = new Format(tabFormat.FormatID);
                            returnResults += format.FormatName + "<br>";
                        }
                    }
                    #endregion
                    break;
                case "owner":
                    #region
                    if (this.OwnerOption == 1)
                    {
                        returnResults = "All Owners";
                    }
                    else
                    {
                        for (int counter = 0; counter < tabStationList.Length; counter++)
                        {
                            TallyReportGroupStation tabStation = tabStationList[counter];

                            if (tabStation.OwnerID > 0)
                            {
                                Owner owner = new Owner(tabStation.OwnerID);
                                returnResults += owner.OwnerName + "<br>";
                            }

                            if (tabStation.TallyOwnerGroupID > 0)
                            {
                                TallyOwnerGroup ownerGroup = new TallyOwnerGroup(tabStation.TallyOwnerGroupID);
                                returnResults += "<strong>" + ownerGroup.GroupName + " (Group)</strong><br>";
                                TallyOwnerGroupOption[] optionList = TallyOwnerGroupOption.List(ownerGroup.TallyOwnerGroupID);
                                for (int optionCounter = 0; optionCounter < optionList.Length; optionCounter++)
                                {
                                    TallyOwnerGroupOption groupOption = optionList[optionCounter];
                                    Owner owner = new Owner(groupOption.OwnerID);
                                    returnResults += "&nbsp;&nbsp;" + owner.OwnerName + "<br>";
                                }
                            }
                        }
                    }
                    #endregion
                    break;
                case "station":
                    #region
                    if (this.StationOption == 1)
                    {
                        returnResults = "All Available Stations";
                    }
                    else
                    {
                        for (int counter = 0; counter < tabStationList.Length; counter++)
                        {
                            TallyReportGroupStation tabStation = tabStationList[counter];

                            if (tabStation.NielsenStationID > 0)
                            {
                                NielsenStation nielsenStation = new NielsenStation(tabStation.NielsenStationID);
                                returnResults += nielsenStation.NielsenStationName + "<br>";
                            }

                            if (tabStation.TallyStationGroupID > 0)
                            {
                                TallyStationGroup stationGroup = new TallyStationGroup(tabStation.TallyStationGroupID);
                                returnResults += "<strong>" + stationGroup.GroupName + " (Group)</strong><br>";
                                TallyStationGroupOption[] optionList = TallyStationGroupOption.List(stationGroup.TallyStationGroupID);
                                for (int optionCounter = 0; optionCounter < optionList.Length; optionCounter++)
                                {
                                    TallyStationGroupOption groupOption = optionList[optionCounter];
                                    NielsenStation nielsenStation = new NielsenStation(groupOption.NielsenStationID);
                                    returnResults += "&nbsp;&nbsp;" + nielsenStation.NielsenStationName + "<br>";
                                }
                            }
                        }
                    }
                    #endregion
                    break;
                case "datapoint":
                    #region                    
                    CMM.TallyReportGroupDemo[] selectedFilterList = CMM.TallyReportGroupDemo.ListByTab(this.TallyReportGroupID);
                    for (int counter = 0; counter < selectedFilterList.Length; counter++)
                    {
                        TallyReportGroupDemo tabFilter = selectedFilterList[counter];
                        string writeFilterName = tabFilter.GetFullName();
                        returnResults += writeFilterName + "<br>";
                    }
                    #endregion
                    break;
                case "daypart":
                case "dayparts":
                    #region                    
                    CMM.TallyReportGroupDayPart[] dayPartList = CMM.TallyReportGroupDayPart.ListByTab(this.TallyReportGroupID);
                    for (int counter = 0; counter < dayPartList.Length; counter++)
                    {
                        TallyReportGroupDayPart dayPart = dayPartList[counter];
                        string dayPartName = dayPart.GenerateFullName(true);
                        if (dayPart.TallyDayPartStandardID == 0)
                        {
                            dayPartName += " (C)";
                        }

                        returnResults += dayPartName + "<br>";
                    }
                    #endregion
                    break;
                case "estimate":
                    #region                    
                    CMM.TallyReportGroupEstimate[] estimateList = CMM.TallyReportGroupEstimate.ListByTab(this.TallyReportGroupID);
                    for (int counter = 0; counter < estimateList.Length; counter++)
                    {
                        TallyReportGroupEstimate tabEstimate = estimateList[counter];
                        CMM.TallyEstimateDefinition estimate = new CMM.TallyEstimateDefinition(tabEstimate.TallyEstimateDefinitionID);


                        returnResults += estimate.EstimateDefinitionDescription + "<br>";
                    }
                    #endregion
                    break;
                case "columns":
                case "column":
                    #region                    
                    CMM.TallyReportGroupColumn[] columnList = CMM.TallyReportGroupColumn.ListByGroup(this.TallyReportGroupID);
          
                    #endregion
                    break;
                case "sendto":
                    #region                    
                    CMM.TallyReportSendTo[] personnelList = CMM.TallyReportSendTo.List(this.TallyReportID);
                    for (int counter = 0; counter < personnelList.Length; counter++)
                    {
                        CMM.TallyReportSendTo sendToRecord = personnelList[counter];
                        CMM.Personnel personnel = new CMM.Personnel(sendToRecord.PersonnelID);


                        returnResults += personnel.Name + " (" + personnel.Email + ")" + "<br>";
                    }
                    #endregion
                    break;

            }

            return returnResults;
        }
        /*************************************************************************/

    }
   
    public class TallyReportGroupStation
    {
        /*************************************************************************/
        public const int MasterTableID = 477;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyReportGroupStationID = 0;
        public int TallyReportGroupID = 0;
        public int NielsenMarketID = 0;
        public int FormatID = 0;
        public int OwnerID = 0;
        public int NielsenStationID = 0;
        public int ShowOrder = 0;

        public int TallyMarketGroupID = 0;
        public int TallyOwnerGroupID = 0;
        public int TallyStationGroupID = 0;


        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupStation() { }
        public TallyReportGroupStation(int tallyReportGroupStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportStation(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-station-information");
                data.AddParam("@TallyReportGroupStationID", tallyReportGroupStationID);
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
            string localFunction = "TallyReportStation.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyReportGroupStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupStationID", localFunction));
                this.NielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.OwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID", localFunction));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.TallyMarketGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyMarketGroupID", localFunction));
                this.TallyOwnerGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyOwnerGroupID", localFunction));
                this.TallyStationGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyStationGroupID", localFunction));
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroupStation.MasterTableID, fieldName, this.TallyReportGroupStationID, fieldValue);
        }
        public static void Update(int tallyReportGroupStationID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation(tallyReportGroupStationID);
            tallyReportGroupStation.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-station-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@NielsenStationID", this.NielsenStationID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@OwnerID", this.OwnerID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupStationID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupID.ToString());
        }

        public static string AddCustomList(int tallyReportGroupID, string customStationList, string splitType = "line")
        {
            if (tallyReportGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't find group information");
            }

            string[] arrayCustomStationList = Functions.Split(customStationList, splitType);
            CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();

            int numStations = 0;
            for (int counter = 0; counter < arrayCustomStationList.Length; counter++)
            {
                string customStation = Functions.cmm_cstr(arrayCustomStationList[counter]);
                if (!string.IsNullOrEmpty(customStation))
                {
                    numStations++;
                }
            }

            if (numStations == 0)
            {
                return CMM.JSON.jsonWrite(false, "You didn't put any stations in the list");
            }


            for (int counter = 0; counter < arrayCustomStationList.Length; counter++)
            {
                //set up some variables
                bool stationRecordFound = false;
                bool marketRecordFound = false;
                int nielsenStationID = 0;
                CMM.NielsenStation nielsenStation = new NielsenStation();
                int cmmStationID = 0;
                CMM.Station cmmStation = null;
                CMM.Market cmmMarket = null;

                //pull in value 
                string customStation = Functions.cmm_cstr(arrayCustomStationList[counter]);
                int internalNielsenStationID = Functions.cmm_cint(customStation);

                //make sure it doesn't already exists
                CMM.TallyReportGroupStation[] tallyReportGroupStationList = CMM.TallyReportGroupStation.ListByTab(tallyReportGroupID);

                //if the value isn't numeric, let's find the station
                if (internalNielsenStationID == 0)
                {
                    cmmStationID = CMM.Station.FindStation(customStation, false);
                    nielsenStation = CMM.NielsenStation.FindByCMMStationID(nielsenStationList,cmmStationID);
                }
                else
                {
                    //otherwise, let's find Nielsen Station using the intenral ID
                    nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, internalNielsenStationID);

                    //now we want to get the CMM Station from nielsen
                    cmmStation = new CMM.Station(nielsenStation.CMMStationID);
                }

                //if we don't have a valid Internal Nielsen Station ID
                //return message
                if (nielsenStation.InternalNielsenStationID == 0 )
                {
                    return CMM.JSON.jsonWrite(false, "Couldn't find Station: " + customStation);
                }


                //let's get the CMM Market from the CMM Station
                cmmMarket = new Market(cmmStation.MarketID);

                //for each station in the list, let's see if it's already in the list
                for (int stationCounter = 0; stationCounter < tallyReportGroupStationList.Length; stationCounter++)
                {
                    //quick reference
                    CMM.TallyReportGroupStation checkTallyReportGroupStation = tallyReportGroupStationList[stationCounter];

                    //we use CMMs NielsenStationID, so check against that
                    //if found, mark it
                    if (checkTallyReportGroupStation.NielsenStationID == nielsenStation.NielsenStationID)
                    {
                        stationRecordFound = true;
                    }

                    //while we are here, let's check to see if the nielsen marketID already exists
                    if (checkTallyReportGroupStation.NielsenMarketID == cmmMarket.NielsenMarketID)
                    {
                        marketRecordFound = true;
                    }
                }

                //if the station hasn't been added, then add
                if (!stationRecordFound)
                {
                    CMM.TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
                    tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
                    tallyReportGroupStation.NielsenStationID = nielsenStation.NielsenStationID;
                    tallyReportGroupStation.Add();
                }

                //if the market hasn't been added, then add the Market
                if (!marketRecordFound)
                {
                    CMM.TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
                    tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
                    tallyReportGroupStation.NielsenMarketID = cmmMarket.NielsenMarketID;
                    tallyReportGroupStation.Add();
                }
            }


            CMM.TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            tallyReportGroup.Update("MarketOption", 2); //custom markets

            tallyReportGroup.Update("FormatOption", 1); //All Formats

            tallyReportGroup.Update("OwnerOption", 1); //All Owners

            tallyReportGroup.Update("StationOption", 2); //update to custom

            return CMM.JSON.jsonWrite(true, "success");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static string AddMarket(int tallyReportGroupID, int nielsenMarketID)
        {
            if (nielsenMarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Market");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.NielsenMarketID = nielsenMarketID;
            tallyReportGroupStation.Add();
            return CMM.JSON.jsonWrite(true, "Success");

        }

        

        public static string AddMarketGroup(int tallyReportGroupID, int tallyMarketGroupID)
        {
            if (tallyMarketGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Market Group");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.Add();
            tallyReportGroupStation.Update("TallyMarketGroupID", tallyMarketGroupID);

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddFormat(int tallyReportGroupID, int formatID)
        {
            if (formatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Format");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.FormatID = formatID;
            tallyReportGroupStation.Add();

            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddOwner(int tallyReportGroupID, int ownerID)
        {
            if (ownerID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Owner");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.OwnerID = ownerID;
            tallyReportGroupStation.Add();

            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddOwnerGroup(int tallyReportGroupID, int tallyOwnerGroupID)
        {
            if (tallyOwnerGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select an Owner Group");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.Add();
            tallyReportGroupStation.Update("TallyOwnerGroupID", tallyOwnerGroupID);

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddStation(int tallyReportGroupID, int nielsenStationID)
        {
            if (nielsenStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Station");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.NielsenStationID = nielsenStationID;
            tallyReportGroupStation.Add();

            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddStationAll(int tallyReportGroupID, string nielsenStationIDList)
        {
            string[] nielsenSTationIDArray = Functions.Split(nielsenStationIDList);

            for (int counter = 0; counter < nielsenSTationIDArray.Length; counter++)
            {
                int nielsenStationID = Functions.cmm_cint(nielsenSTationIDArray[counter]);
                if (nielsenStationID > 0)
                {
                    TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
                    tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
                    tallyReportGroupStation.NielsenStationID = nielsenStationID;
                    tallyReportGroupStation.Add();
                }
            }

            return CMM.JSON.jsonWrite(true, "Success");

        }
        public static string AddStationGroup(int tallyReportGroupID, int tallyStationGroupID)
        {
            if (tallyStationGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Station Group");
            }

            TallyReportGroupStation tallyReportGroupStation = new TallyReportGroupStation();
            tallyReportGroupStation.TallyReportGroupID = tallyReportGroupID;
            tallyReportGroupStation.Add();
            tallyReportGroupStation.Update("TallyStationGroupID", tallyStationGroupID);


            return CMM.JSON.jsonWrite(true, "Success");

        }
        /*************************************************************************/
        /*************************************************************************/
        public static string Remove(int tallyReportGroupStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-station-removed");
                data.AddParam("@TallyReportGroupStationID", tallyReportGroupStationID);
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

            //validate
            CMM.TallyReportGroupStation reportGroupStation = new TallyReportGroupStation(tallyReportGroupStationID);
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(reportGroupStation.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "");

        }

        public static void RemoveAllByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TallyReportGroup.RemoveAllByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-station-remove-all-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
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
        public static void RemoveAllOptions(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TallyReportGroup.RemoveAllOptions()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-group-remove-all-station-group-options");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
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
        /*************************************************************************/



        public static string ReOrder(string tallyReportGroupStationIDList)
        {
            string[] tallyReportGroupStationArray = Functions.Split(tallyReportGroupStationIDList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupStationArray.Length; counter++)
            {
                int tallyReportGroupStationID = Functions.cmm_cint(tallyReportGroupStationArray[counter]);
                if (tallyReportGroupStationID > 0)
                {
                    showOrder++;
                    TallyReportGroupStation.Update(tallyReportGroupStationID, "ShowOrder", showOrder);
                }
            }
            return CMM.JSON.jsonWrite(true, "done");

        }
        /*************************************************************************/

        public static bool Find(TallyReportGroupStation[] tallyReportGroupStationList, int nielsenStationID)
        {
            for (int counter = 0; counter < tallyReportGroupStationList.Length; counter++)
            {
                TallyReportGroupStation tallyReportGroupStation = tallyReportGroupStationList[counter];
                if (tallyReportGroupStation.NielsenStationID == nielsenStationID)
                {
                    return true;
                }
            }

            return false;
        }

        public static TallyReportGroupStation[] ListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.ListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-all-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupStation();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static TallyReportGroupStation[] MarketListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.MarketListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-market-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupStation();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static int TotalMarkets(TallyReportGroupStation[] marketList)
        {
            int totalMarkets = 0;

            for (int counter = 0; counter < marketList.Length; counter++)
            {
                TallyReportGroupStation marketRecord = marketList[counter];

                if (marketRecord.TallyMarketGroupID > 0)
                {
                    TallyMarketGroup marketGroup = new TallyMarketGroup(marketRecord.TallyMarketGroupID);
                    marketGroup.GetOptionList();
                    totalMarkets += marketGroup.OptionList.Length;
                }
                else
                {
                    totalMarkets++;
                }
            }


            return totalMarkets;
        }
        public static TallyReportGroupStation[] FormatListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.FormatListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-format-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupStation();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static TallyReportGroupStation[] OwnerListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.OwnerListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-owner-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupStation();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static TallyReportGroupStation[] StationListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.StationListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-station-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupStation();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

    }
    public class TallyReportGroupDayPart
    {
        /*************************************************************************/
        public const int MasterTableID = 478;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyReportGroupDayPartID = 0;
        public int TallyReportGroupID = 0;
        public int TallyDayPartStandardID = 0;
        public int StartTallyDayPartDefinitionDayOfWeekID = 0;
        public int EndTallyDayPartDefinitionDayOfWeekID = 0;
        public int StartTallyDayPartQuarterHourID = 0;
        public int EndTallyDayPartQuarterHourID = 0;
        public int ShowOrder = 0;
        public string OverideDisplayName = "";

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        //for form processing
        public int DayPartOption = 0;

        //so it's not computed every time
        public string FullDayPartName = "";


        public TallyService.dayPartDefinition[] DayPartDefinitions = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupDayPart() { }
        public TallyReportGroupDayPart(int tallyReportGroupDayPartID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupDayPart(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-daypart-information");
                data.AddParam("@TallyReportGroupDayPartID", tallyReportGroupDayPartID);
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
            string localFunction = "TallyReportGroupDayPart.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupDayPartID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.StartTallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StartTallyDayPartDefinitionDayOfWeekID", localFunction));
                this.EndTallyDayPartDefinitionDayOfWeekID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EndTallyDayPartDefinitionDayOfWeekID", localFunction));
                this.StartTallyDayPartQuarterHourID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StartTallyDayPartQuarterHourID", localFunction));
                this.EndTallyDayPartQuarterHourID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EndTallyDayPartQuarterHourID", localFunction));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.OverideDisplayName = DatabaseConnect.DataRowField(row, "OverideDisplayName", localFunction);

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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroupDayPart.MasterTableID, fieldName, this.TallyReportGroupDayPartID, fieldValue);
        }
        public static void Update(int tallyReportGroupDayPartID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroupDayPart tallyReportGroupDayPart = new TallyReportGroupDayPart(tallyReportGroupDayPartID);
            tallyReportGroupDayPart.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-daypart-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupDayPartID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            //Validate Report
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(1805));
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-daypart-remove");
                data.AddParam("@TallyReportGroupDayPartID", this.TallyReportGroupDayPartID);
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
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

            //Validate Report           
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "success");

        }
        /*************************************************************************/
        /*************************************************************************/
        public static void ReOrder(string tallyReportGroupDayPartList)
        {
            string[] tallyReportGroupDayPartArry = Functions.Split(tallyReportGroupDayPartList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupDayPartArry.Length; counter++)
            {
                int tallyReportGroupDayPartID = Functions.cmm_cint(tallyReportGroupDayPartArry[counter]);
                if (tallyReportGroupDayPartID > 0)
                {
                    showOrder++;
                    TallyReportGroupDayPart.Update(tallyReportGroupDayPartID, "ShowOrder", showOrder);
                }
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyReportGroupDayPart[] ListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupDayPart[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroupDayPart.ListByReport()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-tab-daypart-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupDayPart[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupDayPart();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static TallyDayPartStandard[] AvailableStandardList(int tallyReportGroupID)
        {
            TallyReportGroupDayPart[] reportList = ListByTab(tallyReportGroupID);
            TallyDayPartStandard[] standardList = CMM.TallyDayPartStandard.List();
            standardList = Array.FindAll(standardList, x => x.MediaMonitor == false);
            CMM.TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            int nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);


            for (int standardCounter = 0; standardCounter < standardList.Length; standardCounter++)
            {
                TallyDayPartStandard standardDayPart = standardList[standardCounter];
                standardDayPart.ValidRecord = true;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    TallyReportGroupDayPart reportDayPart = reportList[reportCounter];
                    if (reportDayPart.TallyDayPartStandardID > 0)
                    {
                        if (standardDayPart.TallyDayPartStandardID == reportDayPart.TallyDayPartStandardID)
                        {
                            standardDayPart.ValidRecord = false;
                        }
                    }
                }
            }

            standardList = Array.FindAll(standardList, x => x.ValidRecord == true);
            
            return standardList;
        }
        public string GenerateFullName(bool excelVersion = false)
        {

            if (!string.IsNullOrEmpty(this.FullDayPartName))
            {
                return this.FullDayPartName;
            }
            string writeFulLName = "";

            if (this.TallyDayPartStandardID == 0)
            {
                CMM.TallyDayPartDayOfWeek startTallyDayPartDayOfWeek = new TallyDayPartDayOfWeek(this.StartTallyDayPartDefinitionDayOfWeekID);
                CMM.TallyDayPartDayOfWeek endTallyDayPartDayOfWeek = new TallyDayPartDayOfWeek(this.EndTallyDayPartDefinitionDayOfWeekID);
                CMM.TallyDayPartQuarterHour startTallyDayPartQuarterHour = new TallyDayPartQuarterHour(this.StartTallyDayPartQuarterHourID);
                CMM.TallyDayPartQuarterHour endTallyDayPartQuarterHour = new TallyDayPartQuarterHour(this.EndTallyDayPartQuarterHourID);
                writeFulLName = startTallyDayPartQuarterHour.QuarterHourStartTime + "-" + endTallyDayPartQuarterHour.QuarterHourStartTime;

                string writeDayOfWeek = "";
                if (startTallyDayPartDayOfWeek != endTallyDayPartDayOfWeek)
                {
                    writeDayOfWeek = startTallyDayPartDayOfWeek.DayOfWeek;
                }
                else
                {
                    writeDayOfWeek = startTallyDayPartDayOfWeek.DayOfWeek + "-" + endTallyDayPartDayOfWeek.DayOfWeek;
                }


                writeFulLName += " " + writeDayOfWeek;

            }
            else
            {
                CMM.TallyDayPartStandard tallyDataPullDayPartStandard = new TallyDayPartStandard(this.TallyDayPartStandardID);

                if ((excelVersion) && (!string.IsNullOrEmpty(tallyDataPullDayPartStandard.DisplayName)))
                {
                    writeFulLName = tallyDataPullDayPartStandard.DisplayName;
                }
                else
                {
                    writeFulLName = tallyDataPullDayPartStandard.DayPartStandardName;

                }
            }

            this.FullDayPartName = writeFulLName;
            return writeFulLName;
        }


        public string GetReportDisplayName()
        {

            string writeFullName = "";

           
            CMM.TallyDayPartStandard tallyDataPullDayPartStandard = new TallyDayPartStandard(this.TallyDayPartStandardID);

            writeFullName = tallyDataPullDayPartStandard.DisplayName;

            return writeFullName;
        }
        public static void BuildDefinitions(TallyReportGroupDayPart[] tabDayPartList)
        {
            for (int dayPartCounter = 0; dayPartCounter < tabDayPartList.Length; dayPartCounter++)
            {
                TallyReportGroupDayPart tabDayPart = tabDayPartList[dayPartCounter];
                tabDayPart.BuildDefinition();
                tabDayPart.FullDayPartName = tabDayPart.GenerateFullName();
            }
        }
        public void BuildDefinition()
        {
            TallyService.dayPartDefinition[] dayPartDefinitions = new TallyService.dayPartDefinition[1];
            dayPartDefinitions[0] = new TallyService.dayPartDefinition();

            if (this.TallyDayPartStandardID > 0)
            {
                CMM.TallyDayPartStandard dayPartStandard = new TallyDayPartStandard(this.TallyDayPartStandardID);
                TallyDayPartDayOfWeek startDayOfWeek = new TallyDayPartDayOfWeek(dayPartStandard.StartTallyDayPartDefinitionDayOfWeekID);
                TallyDayPartDayOfWeek endDayOfWeek = new TallyDayPartDayOfWeek(dayPartStandard.EndTallyDayPartDefinitionDayOfWeekID);
                TallyDayPartQuarterHour startQuarter = new TallyDayPartQuarterHour(dayPartStandard.StartTallyDayPartQuarterHourID);
                TallyDayPartQuarterHour endQuarter = new TallyDayPartQuarterHour(dayPartStandard.EndTallyDayPartQuarterHourID);

                dayPartDefinitions[0] = new TallyService.dayPartDefinition();
                dayPartDefinitions[0].startDayOfWeek = startDayOfWeek.DayOfWeek;
                dayPartDefinitions[0].endDayOfWeek = endDayOfWeek.DayOfWeek;
                dayPartDefinitions[0].startQuarterHourOfDay = startQuarter.QuarterHour;
                dayPartDefinitions[0].endQuarterHourOfDay = endQuarter.QuarterHour;


            }
            else
            {
                TallyDayPartDayOfWeek startDayOfWeek = new TallyDayPartDayOfWeek(this.StartTallyDayPartDefinitionDayOfWeekID);
                TallyDayPartDayOfWeek endDayOfWeek = new TallyDayPartDayOfWeek(this.EndTallyDayPartDefinitionDayOfWeekID);
                TallyDayPartQuarterHour startQuarter = new TallyDayPartQuarterHour(this.StartTallyDayPartQuarterHourID);
                TallyDayPartQuarterHour endQuarter = new TallyDayPartQuarterHour(this.EndTallyDayPartQuarterHourID);

                dayPartDefinitions[0] = new TallyService.dayPartDefinition();
                dayPartDefinitions[0].startDayOfWeek = startDayOfWeek.DayOfWeek;
                dayPartDefinitions[0].endDayOfWeek = endDayOfWeek.DayOfWeek;
                dayPartDefinitions[0].startQuarterHourOfDay = startQuarter.QuarterHour;
                dayPartDefinitions[0].endQuarterHourOfDay = endQuarter.QuarterHour;
            }

            this.DayPartDefinitions = dayPartDefinitions;
        }
    }
    public class TallyReportGroupEstimate
    {
        /*************************************************************************/
        public const int MasterTableID = 479;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyReportGroupEstimateID = 0;
        public int TallyReportGroupID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int ShowOrder = 0;

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        //for easier processing
        public TallyEstimateDefinition TallyEstimateDefinition = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupEstimate() { }
        public TallyReportGroupEstimate(int tallyReportGroupEstimateID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupEstimate(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-estimate-information");
                data.AddParam("@TallyReportGroupEstimateID", tallyReportGroupEstimateID);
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
            string localFunction = "TallyReportGroupEstimate.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupEstimateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupEstimateID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID", localFunction));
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroupEstimate.MasterTableID, fieldName, this.TallyReportGroupEstimateID, fieldValue);
        }
        public static void Update(int tallyReportGroupEstimateID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroupEstimate tallyReportGroupEstimate = new TallyReportGroupEstimate(tallyReportGroupEstimateID);
            tallyReportGroupEstimate.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(TallyReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-estimate-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TallyEstimateDefinitionID", this.TallyEstimateDefinitionID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupEstimateID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            //Validate Report           
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, cmmApp.GetHelpText(1805));
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-estimate-remove");
                data.AddParam("@TallyReportGroupEstimateID", this.TallyReportGroupEstimateID);
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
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

            //Validate Report           
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "success");

        }
        /*************************************************************************/
        /*************************************************************************/
        public static void ReOrder(string tallyReportGroupEstimateList)
        {
            string[] tallyReportGroupEstimateArry = Functions.Split(tallyReportGroupEstimateList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupEstimateArry.Length; counter++)
            {
                int tallyReportGroupEstimateID = Functions.cmm_cint(tallyReportGroupEstimateArry[counter]);
                if (tallyReportGroupEstimateID > 0)
                {
                    showOrder++;
                    TallyReportGroupEstimate.Update(tallyReportGroupEstimateID, "ShowOrder", showOrder);
                }
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyReportGroupEstimate[] ListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupEstimate[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroupEstimate.ListByReport()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-estimate-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupEstimate[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupEstimate();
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

        public static TallyEstimateDefinition[] AvailableEstimateList(int tallyReportGroupID, bool standardList)
        {
            TallyEstimateDefinition[] estimateDefinitionList = null;
            CMM.TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            int nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);

            if (standardList)
            {
                estimateDefinitionList = CMM.TallyEstimateDefinition.ListStandard();
            }
            else
            {
                estimateDefinitionList = CMM.TallyEstimateDefinition.ListNonStandard();
            }

            //remove any hidden
            estimateDefinitionList = Array.FindAll(estimateDefinitionList, x => x.HideRecord == false);


            CMM.TallyReportGroupEstimate[] reportList = ListByTab(tallyReportGroupID);

            for (int definitionCounter = 0; definitionCounter < estimateDefinitionList.Length; definitionCounter++)
            {
                CMM.TallyEstimateDefinition estimateDefinition = estimateDefinitionList[definitionCounter];
                estimateDefinition.ValidRecord = true;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.TallyReportGroupEstimate reportDefinition = reportList[reportCounter];

                    if (reportDefinition.TallyEstimateDefinitionID == estimateDefinition.TallyEstimateDefinitionID)
                    {
                        estimateDefinition.ValidRecord = false;
                    }
                }
            }

            estimateDefinitionList = Array.FindAll(estimateDefinitionList, x => x.ValidRecord == true);

            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                estimateDefinitionList = Array.FindAll(estimateDefinitionList, x => x.Diary == true);
            }
            return estimateDefinitionList;
        }
    }
    public class TallyReportGroupDemo
    {
        /*************************************************************************/
        public const int MasterTableID = 486;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyReportGroupDemoID = 0;
        public int TallyReportGroupID = 0;
        public string FilterDescription = "";
        public int TallyDemoStandardID = 0;
        public string DisplayName = "";
        public int ShowOrder = 0;
        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupDemo() { }
        public TallyReportGroupDemo(int tallyReportGroupDemoID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupDemo(int)";
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-demo-information");
                data.AddParam("@TallyReportGroupDemoID", tallyReportGroupDemoID);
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
            string localFunction = "TallyReportStation.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyReportGroupDemoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupDemoID", localFunction));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID", localFunction));
                this.FilterDescription = DatabaseConnect.DataRowField(row, "FilterDescription", localFunction);
                this.DisplayName = DatabaseConnect.DataRowField(row, "DisplayName", localFunction);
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportGroupDemo.MasterTableID, fieldName, this.TallyReportGroupDemoID, fieldValue, trackChanges);
        }
        public static void Update(int tallyReportGroupDemoID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroupDemo tallyReportGroupDemo = new TallyReportGroupDemo(tallyReportGroupDemoID);
            tallyReportGroupDemo.Update(fieldName, fieldValue, trackChanges);
        }

        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-demo-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TallyDemoStandardID", this.TallyDemoStandardID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupDemoID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            //Validate Report
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupDemoID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string Remove(int tallyReportGroupDemoID)
        {
            TallyReportGroupDemo tallyReportGroupDemo = new TallyReportGroupDemo(tallyReportGroupDemoID);

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-demo-remove");
                data.AddParam("@TallyReportGroupDemoID", tallyReportGroupDemoID);
                data.AddParam("@TallyReportGroupID", tallyReportGroupDemo.TallyReportGroupID);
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

            //Validate Report
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(tallyReportGroupDemo.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "");

        }

        /*************************************************************************/

        public static void ReOrder(string tallyReportGroupDemoList)
        {
            string[] tallyReportGroupDemoArry = Functions.Split(tallyReportGroupDemoList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupDemoArry.Length; counter++)
            {
                int tallyReportGroupDemoID = Functions.cmm_cint(tallyReportGroupDemoArry[counter]);
                if (tallyReportGroupDemoID > 0)
                {
                    showOrder++;
                    TallyReportGroupDemo.Update(tallyReportGroupDemoID, "ShowOrder", showOrder);
                }
            }
        }
        /*************************************************************************/
        /*************************************************************************/

        public static TallyDemoStandard[] ListOfAvailableStandard(int tallyReportGroupID)
        {
            TallyReportGroup tallyReportGroup = new TallyReportGroup(tallyReportGroupID);
            TallyReportGroupDemo[] tabFilterList = ListByTab(tallyReportGroupID);
            TallyDemoStandard[] standardList = TallyDemoStandard.TallyDemoList();
            int nielsenMarketID = tallyReportGroup.GetNielsenMarketID();
            CMM.NielsenMarket nielsenMarket = new CMM.NielsenMarket(nielsenMarketID);

            for (int standardCounter = 0; standardCounter < standardList.Length; standardCounter++)
            {
                TallyDemoStandard tallyDemoStandard = standardList[standardCounter];
                tallyDemoStandard.ValidRecord = true;

                for (int tabCounter = 0; tabCounter < tabFilterList.Length; tabCounter++)
                {
                    TallyReportGroupDemo tallyReportGroupDemo = tabFilterList[tabCounter];

                    if (tallyDemoStandard.TallyDemoStandardID == tallyReportGroupDemo.TallyDemoStandardID)
                    {
                        tallyDemoStandard.ValidRecord = false;
                    }                                              
                }

                //check to see if we need to hide Hispanic
                if (!nielsenMarket.HasHispanicInTally)
                {
                    if (tallyDemoStandard.HasHispanic)
                    {
                        tallyDemoStandard.ValidRecord = false;
                    }
                }
            }

            standardList = Array.FindAll(standardList, x => x.ValidRecord == true);

            //if it's not PPM, then filter out DIARY only 
            if (nielsenMarket.NielsenPPMDiaryTypeID != CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM)
            {
                standardList = Array.FindAll(standardList, x => x.AllowDiary == true);
            }
            return standardList;
        }
        public static TallyReportGroupDemo[] ListByTab(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupDemo[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroup.MarketListByTab()";

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-report-group-demo-list-by-tab");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupDemo[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupDemo();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public string GetFullName(bool excelOption = false)
        {

            if (this.TallyDemoStandardID > 0)
            {
                CMM.TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(TallyDemoStandardID);

                if (excelOption)
                {
                    if (string.IsNullOrEmpty(tallyDemoStandard.ExcelName))
                    {
                        return tallyDemoStandard.DemoStandardName;
                    }
                    else
                    {
                        return tallyDemoStandard.ExcelName;
                    }
                }

                return tallyDemoStandard.DemoStandardName;
            }

            return this.FilterDescription;
        }

        public string GetSetupName()
        {
            string demoName = "";

            if (this.TallyDemoStandardID > 0)
            {
                CMM.TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(TallyDemoStandardID);

                demoName = tallyDemoStandard.DemoStandardName;

                if (!string.IsNullOrEmpty(tallyDemoStandard.ExcelName))
                {
                   // demoName += " [" + tallyDemoStandard.ExcelName + "]";
                }
            }

            return demoName;
        }

    }
    public class TallyReportGroupColumnData
    {
        //the filter to use
        public TallyDemoStandardGroup[] FilterGroupList = null; //ex f18-24

        public string EstimateType = ""; //aqh_share, cume
        public bool MetroSegmentOfAudience = false;

        public TallyReportGroupDayPart TabDayPart = null;
        public TallyBook[] TallyBookList = null;


       //dion_delete public TallyEstimate.SummaryEstimate[] SummaryData = null; //used for Averages
        public TallyEstimate.TotalEstimate TotalData = null;

        public TallyEstimate EstimateData = null;



        public TallyReportGroupColumnData() { }
    }
    public class TallyReportGroupColumn
    {
        /*************************************************************************/
        public const int MasterTableID = 490;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyReportGroupColumnID = 0;
        public int TallyReportGroupID = 0;
        public int TallyColumnStandardID = 0;
        public int ShowOrder = 0;
        public bool FreezeColumn = false;
        public bool ShowInGroupByLine = false;

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        //
       public CMM.TallyColumnStandard StandardColumn = new TallyColumnStandard();

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupColumn() { }
        public TallyReportGroupColumn(int tallyReportGroupColumnID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupColumn(int)";
            try
            {
                data.StoredProcedure = "TallyReportGroupColumn_Process";
                data.AddParam("@Type", "tally-report-group-column-information");
                data.AddParam("@TallyReportGroupColumnID", tallyReportGroupColumnID);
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
            string localFunction = "TallyReportGroupColumn.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupColumnID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupColumnID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyColumnStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyColumnStandardID", localFunction));
                this.FreezeColumn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FreezeColumn", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.ShowInGroupByLine = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowInGroupByLine", localFunction));

                
                //
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);

                this.StandardColumn = new TallyColumnStandard(this.TallyColumnStandardID);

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
            CMM.Data.UpdateField(TallyReportGroupColumn.MasterTableID, fieldName, this.TallyReportGroupColumnID, fieldValue);
        }
        public static void Update(int tallyReportGroupColumnID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.TallyReportGroupColumn tallyReportGroupColumn = new TallyReportGroupColumn(tallyReportGroupColumnID);
            tallyReportGroupColumn.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupColumn_Process";
                data.AddParam("@Type", "tally-report-group-column-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TallyColumnStandardID", this.TallyColumnStandardID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportGroupColumnID = data.NewID(true);

                //validate the report group
                CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(this.TallyReportGroupID);
                CMM.TallyReport tallyReport = new TallyReport(tallyReportGroup.TallyReportID);
                tallyReport.ValidateReportProcess();

            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupColumnID.ToString());
        }
        public static string Remove(int tallyReportGroupColumnID)
        {
            //get the Columand and Group so we can validate later
            CMM.TallyReportGroupColumn tallyReportGroupColumn = new TallyReportGroupColumn(tallyReportGroupColumnID);
            CMM.TallyReportGroup tallyReportGroup = new CMM.TallyReportGroup(tallyReportGroupColumn.TallyReportGroupID);


            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupColumn_Process";
                data.AddParam("@Type", "tally-report-group-column-remove");
                data.AddParam("@TallyReportGroupColumnID", tallyReportGroupColumnID);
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


            //validate the report group
            CMM.TallyReport tallyReport = new TallyReport(tallyReportGroup.TallyReportID);
            tallyReport.ValidateReportProcess();

            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/


        /*************************************************************************/
        /*************************************************************************/

        public static string ReOrder(string tallyReportGroupColumnList)
        {
            string[] tallyReportGroupColumnArray = Functions.Split(tallyReportGroupColumnList);
            int showOrder = 0;

            for (int counter = 0; counter < tallyReportGroupColumnArray.Length; counter++)
            {
                int tallyReportGroupColumnID = Functions.cmm_cint(tallyReportGroupColumnArray[counter]);

                if (tallyReportGroupColumnID > 0)
                {
                    showOrder++;
                    TallyReportGroupColumn.Update(tallyReportGroupColumnID, "ShowOrder", showOrder);
                }
            }
            return CMM.JSON.jsonWrite(true, "done");

        }

        /*************************************************************************/

        /*************************************************************************/
        public static CMM.TallyColumnStandard[] AvailableList(int tallyReportGroupID)
        {
            TallyReportGroupColumn[] selectedList = ListByGroup(tallyReportGroupID);
            CMM.TallyColumnStandard[] standardList = CMM.TallyColumnStandard.List();

            for (int standardCounter = 0; standardCounter < standardList.Length; standardCounter++)
            {
                CMM.TallyColumnStandard standardColumn = standardList[standardCounter];
                standardColumn.ValidRecord = true;

                for (int selectedCounter = 0; selectedCounter < selectedList.Length; selectedCounter++)
                {
                    TallyReportGroupColumn selectedColumn = selectedList[selectedCounter];
                    if (selectedColumn.TallyColumnStandardID == standardColumn.TallyColumnStandardID)
                    {
                        standardColumn.ValidRecord = false;
                    }
                }
            }

            standardList = Array.FindAll(standardList, x => x.ValidRecord);
            return standardList;
        }
        public static TallyReportGroupColumn[] ListByGroup(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupColumn[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroupColumn.ListByGroup()";

            try
            {
                data.StoredProcedure = "TallyReportGroupColumn_Process";
                data.AddParam("@Type", "tally-report-group-column-list");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupColumn[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupColumn();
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
        public static TallyReportGroupColumn[] ListBySortableColumnsByTab(int tallyReportGroupID)
        {
            //get the full list
            TallyReportGroupColumn[] columnList = ListByGroup(tallyReportGroupID);

            //remove data columns
            // columnList = Array.FindAll(columnList, x => x.TallyColumnStandardID > 0);

            //get the standard column detials
            for (int columnCounter = 0; columnCounter < columnList.Length; columnCounter++)
            {
                TallyReportGroupColumn column = columnList[columnCounter];
                column.ValidRecord = false;

                if (column.TallyColumnStandardID > 0)
                {
                    //column.LoadStandardColumn();
                    /*
                    if (column.TallyColumnStandard.AllowSorting)
                    {
                        column.ValidRecord = true;
                    }*/
                }
                else
                {
                    column.ValidRecord = true;
                }
            }

            //keep the ones that allow sort
            columnList = Array.FindAll(columnList, x => x.ValidRecord);

            return columnList;
        }
        public static TallyReportGroupColumn[] ListOfAvailableSorted(int tallyReportGroupID)
        {
            //this will return a list of all the columns that don't have a sort value
            TallyReportGroupColumn[] columnList = ListBySortableColumnsByTab(tallyReportGroupID);

            //remove data columns
            //     columnList = Array.FindAll(columnList, x => x.SortOrder == 0);

            return columnList;
        }
        public static TallyReportGroupColumn[] ListOfSelectedSorted(int tallyReportGroupID)
        {
            //get list of all 
            TallyReportGroupColumn[] columnList = ListByGroup(tallyReportGroupID);

            //filter out only the sorted ones
            //  columnList = Array.FindAll(columnList, x => x.SortOrder > 0);

            //now get the proper order
            //   columnList = columnList.OrderBy(t => t.SortOrder).ToArray();

            //make sure the order is proper
            int sortOrder = 0;

            for (int columnCounter = 0; columnCounter < columnList.Length; columnCounter++)
            {
                sortOrder++;
                TallyReportGroupColumn column = columnList[columnCounter];

            }


            return columnList;
        }
        /*************************************************************************/

       

        /*************************************************************************/

        /*************************************************************************/
        /*************************************************************************/
        public static void ReSetFreezeColumn(int tallyReportGroupID)
        {
            TallyReportGroupColumn[] tabColumnList = TallyReportGroupColumn.ListByGroup(tallyReportGroupID);
            for (int counter = 0; counter < tabColumnList.Length; counter++)
            {
                TallyReportGroupColumn tabColumn = tabColumnList[counter];
                if (tabColumn.FreezeColumn)
                {
                    tabColumn.Update("FreezeColumn", 0);
                }
            }

        }
        public static void Freeze(int tallyReportGroupID, int tallyReportGroupColumnID)
        {
            //reset them all
            ReSetFreezeColumn(tallyReportGroupID);

            if (tallyReportGroupColumnID > 0)
            {
                TallyReportGroupColumn tabColumn = new TallyReportGroupColumn(tallyReportGroupColumnID);
                tabColumn.Update("FreezeColumn", 1);
            }
            
        }
        public static int GetFreezeColumn(CMM.TallyReportGroupColumn[] tabColumnList)
        {
            int columnIndex = -1;

            for (int counter = 0; counter < tabColumnList.Length; counter++)
            {
                TallyReportGroupColumn tabColumn = tabColumnList[counter];
                if (tabColumn.FreezeColumn)
                {
                    return counter;
                }
            }

            return columnIndex;
        }
        /*************************************************************************/


    }

}
