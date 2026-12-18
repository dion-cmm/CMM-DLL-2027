using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using GrapeCity.Documents.Pdf.Text;
using GrapeCity.DataVisualization.Chart;
using DocumentFormat.OpenXml.Vml;
using System.EnterpriseServices.CompensatingResourceManager;

namespace CMM
{
    /****************************************************************************************************/
    public class NielsenMarketReportList
    {

        public static void BuildReport(int personnelID)
        {
            //get a list of all people
            CMM.Personnel[] personnelList = Personnel.CompleteList();

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];
                personnel.ValidRecord = false;

                //now check the permissions and see if they get in
                #region

                //check iHeartTrends
                if ((personnel.IHeartTrendReportAccess) || (personnel.IHeartTrendReportAllAccess))
                {
                    personnel.ValidRecord = true;
                }

                //At A Glance
                if (CMM.AtAGlanceReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //Cume Density
                if (CMM.CumeDensityReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //DPI
                if (CMM.DemoDaypartReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //market highlight
                if (CMM.MarketHighlightReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //monthly car
                if (CMM.MonthlyCARReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //ppm occassions
                if (CMM.PPMOccasionsReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //qh chart 
                if (CMM.QHChartBuilder.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //ratings dashboard
                if (CMM.RatingsDashboard.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //early warning
                if (CMM.EarlyWarningReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //cpr
                if (CMM.NielsenCPR.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //insight
                if (CMM.InsightReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //aqh growth
                if (CMM.AQHGrowthChart.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //kicks and kisses
                if (CMM.KicksAndKissesReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //ratings builder
                if (CMM.RatingsBuilderReports.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //panel turnover
                if (CMM.PanelTurnoverReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //IAC 
                if (CMM.IACReport.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //3m workshett
                if (CMM.Worksheet3m.Connect.Access(personnel))
                {
                    personnel.ValidRecord = true;
                }

                //BMack 
                if (personnel.BMackReportPermissions)
                {
                    personnel.ValidRecord = true;
                }


                #endregion

            }
            //filter out
            personnelList = Array.FindAll(personnelList, x => x.ValidRecord);

            BuildExcel(personnelList, personnelID);
        }

        public static string GetWriteStyle(bool fieldValue)
        {
            switch (fieldValue)
            {
                case true:
                    return "YES_GREEN_BLACK";
                default:
                    return "NO_RED_WHITE";

            }
        }
        public static void BuildExcel(Personnel[] personnelList, int personnelID = 36353)
        {
            string excelFileName = "Nielsen_Monthly_Market_Report_Permissions_" + Functions.DateTimeStamp() + ".xlsx";
            int worksheetCounter = 0;
            string writeStyle = "";
            bool writeValue = false;

            int iacColumn = -1;
            int worksheet3MColumn = -1;
            int trendsColumn = -1;
            int trendsSingleFileColumn = -1;
            int atAGlanceColumn = -1;
            int cumeDensityColumn = -1;
            int demoDaypartColumn = -1;
            int marketHighlightColumn = -1;
            int monthlyCARColumn = -1;
            int ppmOccasionsColumn = -1;
            int qhChartColumn = -1;
            int ratingsDashboardColumn = -1;
            int earlyWarningColumn = -1;
            int cprColumn = -1;
            int insightColumn = -1;
            int aqhGrowthColumn = -1;
            int kicksAndKissesColumn = -1;
            int ratingsBuilderColumn = -1;
            int panelTurnoverColumn = -1;
            int yourRatingsReportColumn = -1;
            int trendPDFColumn = -1;
            int bMackColumn = -1;

            string tabName = "Report Permissions";
            CMM.CMMExcel cmmExcel = new CMM.CMMExcel(excelFileName, tabName, CMM.AdminWebsite.WEBSITE_CONNECT, 36353);
            cmmExcel.CreateStyle("YES_GREEN_BLACK", 0, false);
            cmmExcel.CreateStyle("NO_RED_WHITE", 0, false);
            cmmExcel.UnfreezePanes();
            cmmExcel.FreezePane(2, 3);

            //Permissions Tab
            #region
            int columnIndex = -1;

            #region
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 70);
            cmmExcel.WriteCellHeader(1, columnIndex, "Intranet\nLink", "", 70);

            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 70);
            cmmExcel.WriteCellHeader(1, columnIndex, "Name", "", 210);

            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 70);
            cmmExcel.WriteCellHeader(1, columnIndex, "Email", "",250);

            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 70);
            cmmExcel.WriteCellHeader(1,columnIndex, "Title", "", 250);
            #endregion

            //Your Ratings Report
            #region
            columnIndex++;
            yourRatingsReportColumn = columnIndex;

            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Your Ratings Report");

            cmmExcel.WriteCellHeader(1,columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Visits", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Last Visisted", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //iheart trends
            #region
            columnIndex++;
            trendsColumn = columnIndex;

            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "iHM Trends Report");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //iheart trends - single file
            #region
            columnIndex++;
            trendsSingleFileColumn = columnIndex;

            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "iHM Trends Single File");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //IAC
            #region
            columnIndex++;
            iacColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "IAC Reports");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //At A Glance
            #region
            columnIndex++;
            atAGlanceColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "At A Glance");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Cume Density
            #region
            columnIndex++;
            cumeDensityColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Cume Density");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Demo Demopart
            #region
            columnIndex++;
            demoDaypartColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Demo Daypart");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);
      
            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Market Highlight
            #region
            columnIndex++;
            marketHighlightColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Market Highlight");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Monthly CAR
            #region
            columnIndex++;
            monthlyCARColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Monthly CAR");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //PPM Occasoins
            #region
            columnIndex++;
            ppmOccasionsColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "PPM Occasions");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //QH Chart Builder
            #region
            columnIndex++;
            qhChartColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "QH Chart Builder");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Ratings Dashboard
            #region
            columnIndex++;
            ratingsDashboardColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Ratings Dashboard");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Early Warning
            #region
            columnIndex++;
            earlyWarningColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Early Warning");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //CPR
            #region
            columnIndex++;
            cprColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "CPR Reports");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Insight
            #region
            columnIndex++;
            insightColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Insight Reports");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //AQH Growth
            #region
            columnIndex++;
            aqhGrowthColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "AQH Growth");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //KicksNKisses
            #region
            columnIndex++;
            kicksAndKissesColumn = columnIndex;

            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Kicks And Kicksses");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "L# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Last Dated\nDownloaded", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Ratinghs Builder
            #region
            columnIndex++;
            ratingsBuilderColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Ratings Builder");
            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecent", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //Panel Turnover
            #region
            columnIndex++;
            panelTurnoverColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "Panel Turnover");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //worksehet 3m
            #region
            columnIndex++;
            worksheet3MColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 3, "3M Worksheet");

            cmmExcel.WriteCellHeader(1, columnIndex, "Access", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "# Times", "", 100);

            columnIndex++;
            cmmExcel.WriteCellHeader(1, columnIndex, "Most\nRecented", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);

            #endregion

            //bMack
            #region
            columnIndex++;
            bMackColumn = columnIndex;
            cmmExcel.MergeHeaderColumns(0, columnIndex, 1, "BMack Report");
            cmmExcel.WriteCellHeader(1,columnIndex, "Access", "", 100);

            //blank
            columnIndex++;
            cmmExcel.WriteCellHeader(0, columnIndex, "", "", 10);
            cmmExcel.WriteCellHeader(1, columnIndex, "", "", 10);
            #endregion


            //Triton
            #region
            columnIndex++;
     //       cmmExcel.WriteCellHeader(columnIndex, "Triton\nDigital", "", 100);

            columnIndex++;
       //     cmmExcel.WriteCellHeader(columnIndex, "Triton\nDigital\nAll Access", "", 100);

            columnIndex++;
         //   cmmExcel.WriteCellHeader(columnIndex, "Triton\nDigital\nYoY", "", 100);

            columnIndex++;
           // cmmExcel.WriteCellHeader(columnIndex, "Triton\nComplete\nReport", "", 100);

            columnIndex++;
        //    cmmExcel.WriteCellHeader(columnIndex, "Triton\nWeekly Email\nFull File", "", 100);

            columnIndex++;
            //   cmmExcel.WriteCellHeader(columnIndex, "Triton\nWeekly Email\nPermission File", "", 100);

            #endregion


            //load logs
            #region
            int numDays = 60;

            //your ratings 
            CMM.AdminPages.VisitLog[] yourRatingsVisitLog = CMM.AdminPages.VisitLog.PageVisitLog(2894);
            yourRatingsVisitLog = CMM.AdminPages.VisitLog.FilterNumberOfDays(yourRatingsVisitLog, numDays);

            //iheart trends            
            CMM.FileDownloadLog.HistoryLog[] iheartTrendsDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.IHeartTrendMarketReport.CriticalMassMediaAppID);
            iheartTrendsDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(iheartTrendsDownloadList, numDays);

            CMM.FileDownloadLog.HistoryLog[] iheartTrendsSingleFileDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.IHeartTrendSingleFileReport.CriticalMassMediaAppID);
            iheartTrendsSingleFileDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(iheartTrendsSingleFileDownloadList, numDays);

            //IAC Dashboard  
            CMM.FileDownloadLog.HistoryLog[] iacDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.IACTrendReport.CriticalMassMediaAppID);
            iacDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(iacDownloadList, numDays);

            //at a glance         
            CMM.FileDownloadLog.HistoryLog[] atAGlanceDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.AtAGlanceReport.CriticalMassMediaAppID);
            atAGlanceDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(atAGlanceDownloadList, numDays);

            //cume density           
            CMM.FileDownloadLog.HistoryLog[] cumeDensityDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.CumeDensityReport.CriticalMassMediaAppID);
            cumeDensityDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(cumeDensityDownloadList, numDays);

            //DPI      
            CMM.FileDownloadLog.HistoryLog[] dpiDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.DemoDaypartReport.CriticalMassMediaAppID);
            dpiDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(dpiDownloadList, numDays);

            //Mkt Highlights   
            CMM.FileDownloadLog.HistoryLog[] marketHighlightsDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.MarketHighlightReport.CriticalMassMediaAppID);
            marketHighlightsDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(marketHighlightsDownloadList, numDays);

            //Montly CAR
            CMM.FileDownloadLog.HistoryLog[] monthlyCARDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.MonthlyCARReport.CriticalMassMediaAppID);
            monthlyCARDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(monthlyCARDownloadList, numDays);

            //PPM Occasions
            CMM.FileDownloadLog.HistoryLog[] ppmOcassionDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.PPMOccasionsReport.CriticalMassMediaAppID);
            ppmOcassionDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(ppmOcassionDownloadList, numDays);

            //qh chart builder  
            CMM.FileDownloadLog.HistoryLog[] qhChartBuilderDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.QHChartBuilder.CriticalMassMediaAppID);
            qhChartBuilderDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(qhChartBuilderDownloadList, numDays);

            //Ratings Dashboard  
            CMM.FileDownloadLog.HistoryLog[] ratingsDashboardDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.RatingsDashboard.CriticalMassMediaAppID);
            ratingsDashboardDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(ratingsDashboardDownloadList, numDays);

            //Early Warning 
            CMM.FileDownloadLog.HistoryLog[] earlyWarningDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.EarlyWarningReport.CriticalMassMediaAppID);
            earlyWarningDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(earlyWarningDownloadList, numDays);

            //CPR
            CMM.FileDownloadLog.HistoryLog[] cprDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.NielsenCPR.CriticalMassMediaAppID);
            cprDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(cprDownloadList, numDays);

            //Insight
            CMM.FileDownloadLog.HistoryLog[] insightDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.InsightReport.CriticalMassMediaAppID);
            insightDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(insightDownloadList, numDays);

            //AQH Growth
            CMM.FileDownloadLog.HistoryLog[] aqhGrowthDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.AQHGrowthChart.CriticalMassMediaAppID);
            aqhGrowthDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(aqhGrowthDownloadList, numDays);

            //Kicks and Kisses    
            CMM.FileDownloadLog.HistoryLog[] kicksAndKissesDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.KicksAndKissesReport.CriticalMassMediaAppID);
            kicksAndKissesDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(kicksAndKissesDownloadList, numDays);

            //Ratings Builder  
            CMM.FileDownloadLog.HistoryLog[] ratingsBuilderDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.RatingsBuilderReports.CriticalMassMediaAppID);
            ratingsBuilderDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(ratingsBuilderDownloadList, numDays);

            //Panel Turnover  
            CMM.FileDownloadLog.HistoryLog[] panelTurnoverDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.PanelTurnoverReport.CriticalMassMediaAppID);
            panelTurnoverDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(panelTurnoverDownloadList, numDays);


            //3M Worksheet
            CMM.FileDownloadLog.HistoryLog[] worksheet3mDownloadList = CMM.FileDownloadLog.HistoryLog.ListByApp(CMM.Worksheet3m.CriticalMassMediaAppID);
            worksheet3mDownloadList = CMM.FileDownloadLog.HistoryLog.FilterNumberOfDays(worksheet3mDownloadList, numDays);


            #endregion


            int rowIndex = 1;
            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];
                CMM.FileDownloadLog.HistoryLog[] personnelHistoryLog = null;
                CMM.AdminPages.VisitLog[] personnelPageVisitLog = null;

                string mostRecentDate = "";
                int numberOfTimes = 0;

                rowIndex++;
                columnIndex = -1;

                //the inital data (name, link, etc)
                #region
                columnIndex++;
                string link = "https://intranet.criticalmassmedia.com/personnel/personnel-home.aspx?PersonnelID=" + personnel.PersonnelID;

                cmmExcel.WriteCellDataHyperLink(rowIndex, columnIndex, link, "Link");


                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Email);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Title);
                #endregion

                //Your Ratings
                #region
                columnIndex = yourRatingsReportColumn;               
                personnelPageVisitLog = CMM.AdminPages.VisitLog.FilterByUserID(yourRatingsVisitLog, personnel.PersonnelID);


                writeValue = CMM.YourRatingsReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelPageVisitLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnelPageVisitLog.Length, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.AdminPages.VisitLog.MostRecentDate(personnelPageVisitLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");


                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //iheart trends
                #region
                columnIndex = trendsColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(iheartTrendsDownloadList, personnel.PersonnelID);

                writeValue = CMM.IHeartTrendReports.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //iheart single file trends
                #region
                columnIndex = trendsSingleFileColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(iheartTrendsSingleFileDownloadList, personnel.PersonnelID);

                writeValue = CMM.IHeartTrendSingleFileReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //IAC
                #region
                columnIndex = iacColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(iacDownloadList, personnel.PersonnelID);

                writeValue = CMM.IACReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //AT A Glance
                #region
                columnIndex = atAGlanceColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(atAGlanceDownloadList, personnel.PersonnelID);

                writeValue = CMM.AtAGlanceReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Cume Density
                #region
                columnIndex = cumeDensityColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(cumeDensityDownloadList, personnel.PersonnelID);

                writeValue = CMM.CumeDensityReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");


                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Demo Daypart
                #region
                columnIndex = demoDaypartColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(dpiDownloadList, personnel.PersonnelID);

                writeValue = CMM.DemoDaypartReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");


                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Market Highlight
                #region
                columnIndex = marketHighlightColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(marketHighlightsDownloadList, personnel.PersonnelID);

                writeValue = CMM.MarketHighlightReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Monthly CAR
                #region
                columnIndex =  monthlyCARColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(monthlyCARDownloadList, personnel.PersonnelID);

                writeValue = CMM.MonthlyCARReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //PPM Occassions
                #region
                columnIndex = ppmOccasionsColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(ppmOcassionDownloadList, personnel.PersonnelID);

                writeValue = CMM.PPMOccasionsReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //QH Chart
                #region
                columnIndex = qhChartColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(qhChartBuilderDownloadList, personnel.PersonnelID);

                writeValue = CMM.QHChartBuilder.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Ratings Dashboard
                #region
                columnIndex = ratingsDashboardColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(ratingsDashboardDownloadList, personnel.PersonnelID);

                writeValue = CMM.RatingsDashboard.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Early Warning
                #region
                columnIndex = earlyWarningColumn;
   
                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(earlyWarningDownloadList, personnel.PersonnelID);

                writeValue = CMM.EarlyWarningReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //CPR 
                #region
                columnIndex = cprColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(cprDownloadList, personnel.PersonnelID);

                writeValue = CMM.NielsenCPR.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Insight
                #region
                columnIndex = insightColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(insightDownloadList, personnel.PersonnelID);

                writeValue = CMM.InsightReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //AQH Growth
                #region
                columnIndex = aqhGrowthColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(aqhGrowthDownloadList, personnel.PersonnelID);

                writeValue = CMM.AQHGrowthChart.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Kicks n Kisses
                #region
                columnIndex = kicksAndKissesColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(kicksAndKissesDownloadList, personnel.PersonnelID);

                writeValue = CMM.KicksAndKissesReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Ratings Builder
                #region
                columnIndex = ratingsBuilderColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(ratingsBuilderDownloadList, personnel.PersonnelID);

                writeValue = CMM.RatingsBuilderReports.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //Panel Turnover
                #region
                columnIndex = panelTurnoverColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(panelTurnoverDownloadList, personnel.PersonnelID);

                writeValue = CMM.PanelTurnoverReport.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //3M Worksheet
                #region
                columnIndex = worksheet3MColumn;

                //get the log for this report type
                personnelHistoryLog = CMM.FileDownloadLog.HistoryLog.FilterByUserID(worksheet3mDownloadList, personnel.PersonnelID);

                writeValue = CMM.Worksheet3m.Connect.Access(personnel);
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                columnIndex++;
                numberOfTimes = personnelHistoryLog.Length;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numberOfTimes, "number");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                columnIndex++;
                mostRecentDate = CMM.FileDownloadLog.MostRecentDate(personnelHistoryLog, personnel.PersonnelID);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(mostRecentDate), "date");
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion

                //B Mack
                #region
                columnIndex = bMackColumn;

                writeValue = personnel.BMackReportPermissions;
                writeStyle = GetWriteStyle(writeValue);
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(writeValue), "", writeStyle);
                cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                //blank
                columnIndex++;
                cmmExcel.WriteCellHeader(rowIndex, columnIndex, "", "", 10);

                #endregion
            }
            #endregion


            if (1 == 2)
            {
                //now create the next tab with markets
                //creat new sheet - Market Permissions
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Market Permissions");

                rowIndex = -1;
                columnIndex = -1;

                rowIndex++;
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Name", "", 210);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Email", "", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Market", "", 250);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "PPM Market", "", 100);


                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    CMM.Personnel personnel = personnelList[counter];

                    //now filter out the stations that the user has access to from the list of available stations
                    Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermission(cmmMarketList, personnel, false);

                    if (!personnel.AllAccess)
                    {
                        if (filteredMarketList.Length > 0)
                        {
                            for (int marketCounter = 0; marketCounter < filteredMarketList.Length; marketCounter++)
                            {
                                CMM.Market cmmMarket = filteredMarketList[marketCounter];

                                CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                                columnIndex = -1;

                                rowIndex++;

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Email);

                                columnIndex++;
                                cmmExcel.WriteCellData(rowIndex, columnIndex, cmmMarket.MarketName);

                                if (nielsenMarket.GroupNumber > 0)
                                {
                                    columnIndex++;
                                    cmmExcel.WriteCellData(rowIndex, columnIndex, "Yes");
                                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                                }
                                else
                                {
                                    columnIndex++;
                                    cmmExcel.WriteCellData(rowIndex, columnIndex, "No");
                                    cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                                }
                            }
                        }
                        else
                        {
                            columnIndex = -1;
                            rowIndex++;

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Email);

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, "None - Error");

                            columnIndex++;
                            cmmExcel.WriteCellData(rowIndex, columnIndex, "N/A");
                            cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        }
                    }
                    else
                    {
                        columnIndex = -1;
                        rowIndex++;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Email);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "All Access");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, "N/A");
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                    }
                }
                #endregion

                //now create the download tab
                #region
                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 224, personnelList); //iheart trends
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 224, personnelList); //iheart trends

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 160, personnelList); //cume density
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 160, personnelList); //cume density

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 190, personnelList); //DPI
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 190, personnelList);  //DPI

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 161, personnelList); //Kicks and Kisses
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 161, personnelList);//Kicks and Kisses

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 222, personnelList); //Mkt Highlights
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 222, personnelList); //Mkt Highlights

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 21, personnelList); //QH Chart Builder
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 21, personnelList); //QH Chart Builder

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 162, personnelList); //Ratings Builders
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 162, personnelList); //Ratings Builders

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, 225, personnelList); //Ratings Dashbaords
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, 225, personnelList);  //Ratings Dashbaords

                worksheetCounter++;
                CreateDownloadLogTab(cmmExcel, worksheetCounter, CMM.IACReport.CriticalMassMediaAppID, personnelList); //Ratings Dashbaords
                worksheetCounter++;
                CreateEmailLogTab(cmmExcel, worksheetCounter, CMM.IACReport.CriticalMassMediaAppID, personnelList);  //Ratings Dashbaords

                #endregion
            }

            cmmExcel.Save();

            CMM.Personnel personnel1 = new Personnel(personnelID);
            CMM.Email email = new Email(Email.INTRANET, 290);
            email.To = personnel1.Email;
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel1.Name);

            email.AttachmentLocation = cmmExcel.SaveFileName;
            email.Send();
        }


        public static void CreateDownloadLogTab(CMM.CMMExcel cmmExcel, int worksheetCounter, int cmmAppID, CMM.Personnel[] personnelList)
        {
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(cmmAppID);
            int rowIndex = -1;
            int columnIndex = -1;
            string todaysDate = Functions.Today();

            //get the log 
            CMM.FileDownloadLog[] logList = CMM.FileDownloadLog.ListByApp(cmmAppID);
          //  CMM.FileDownloadLog.HistoryLog[] historyLog = CMM.FileDownloadLog.HistoryLog.ListByApp(cmmAppID);

            for (int counter = 0; counter < logList.Length; counter++)
            {
                CMM.FileDownloadLog logRecord = logList[counter];
                logRecord.ValidRecord = false;

                CMM.Personnel findPersonnel = CMM.Personnel.Find(personnelList, logRecord.PersonnelID);
                if (findPersonnel.PersonnelID == 0)
                {
                    findPersonnel = new Personnel(logRecord.PersonnelID);
                }

                if (findPersonnel.PersonnelID > 0)
                {
                    logRecord.PersonnelInfo = findPersonnel;
                    logRecord.ValidRecord = true; ;
                }

                if (!string.IsNullOrEmpty(logRecord.LastDownloadDate))
                {
                    int dateDiff = Functions.cmm_dateDiff(todaysDate, logRecord.LastDownloadDate, "d");
                    if (dateDiff > 60)
                    {
                        logRecord.ValidRecord = false;
                    }
                }
                else
                {
                    logRecord.ValidRecord = false;
                }

            }

            logList = Array.FindAll(logList, x => x.ValidRecord == true);


            #region
            string tabName = "Downloads - " + cmmApp.AppName;
            tabName = Functions.cmm_left(tabName, 25);

            cmmExcel.NewWorkSheet(worksheetCounter, tabName);


            rowIndex++;
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Name", "", 210);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Email", "", 250);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Filename", "", 250);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Download Date", "", 250);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "# Downloads", "", 100);


            for (int counter = 0; counter < logList.Length; counter++)
            {
                CMM.FileDownloadLog downloadLog = logList[counter];
                CMM.Personnel personnel = downloadLog.PersonnelInfo;

                string downloadDate = Functions.cmm_date(downloadLog.LastDownloadDate);

                int numDownloads = downloadLog.TimesDownloaded;

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Name);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, personnel.Email);


                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, downloadLog.FileName);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, downloadDate, "date");

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, numDownloads, "number");

            }
            #endregion
        }
        public static void CreateEmailLogTab(CMM.CMMExcel cmmExcel, int worksheetCounter, int cmmAppID, CMM.Personnel[] personnelList)
        {
            CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(cmmAppID);
            int rowIndex = -1;
            int columnIndex = -1;
            string todaysDate = Functions.Today();

            //get the log 
            CMM.EmailLog[] emailLogList = CMM.EmailLog.ListByAppID(cmmAppID);

            for (int counter = 0; counter < emailLogList.Length; counter++)
            {
                CMM.EmailLog emailLog = emailLogList[counter];
                emailLog.ValidRecord = false;

                int dateDiff = Functions.cmm_dateDiff(todaysDate, emailLog.DateAdded, "d");
                if (dateDiff < 60)
                {
                    emailLog.ValidRecord = true;
                }

            }

            emailLogList = Array.FindAll(emailLogList, x => x.ValidRecord == true);


            #region
            string tabName = "Emails - " + cmmApp.AppName;
            tabName = Functions.cmm_left(tabName, 25);

            cmmExcel.NewWorkSheet(worksheetCounter, tabName);


            rowIndex++;
            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Send To", "", 210);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Subject", "", 250);

            columnIndex++;
            cmmExcel.WriteCellHeader(columnIndex, "Download Date", "", 250);


            for (int counter = 0; counter < emailLogList.Length; counter++)
            {
                CMM.EmailLog emailLog = emailLogList[counter];
              //  CMM.Personnel personnel = downloadLog.PersonnelInfo;

                columnIndex = -1;
                rowIndex++;

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, emailLog.EmailTo);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, emailLog.EmailSubject);

                columnIndex++;
                cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_date(emailLog.DateAdded), "date");

            }
            #endregion
        }
   
    public class Connect
        {
            public static bool Access(CMM.Personnel personnel)
            {
                return personnel.NielsenMarketPermissionsReport; 
            }
        }
    }





}
