using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{
    public class FileProcessing
    {
        /* This runs all the routines that are needed to process files out of the DROP folder */
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 67;
        /*************************************************************************/

        public static void ProcessFiles()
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


            CMM.NielsenCPR.ReadFiles.ProcessFiles();
            CMM.QHChartBuilder.ReadFiles.ProcessFiles();
            CMM.DemoDaypartReport.ReadFiles.ProcessFiles();
            CMM.CumeDensityReport.ReadFiles.ProcessFiles();
            CMM.KicksAndKissesReport.ReadFiles.ProcessFiles();
            CMM.RatingsBuilderReports.ReadFiles.ProcessFiles(); //7.21.21
            CMM.PanelTurnoverReport.ReadFiles.ProcessFiles(); //
            CMM.AQHGrowthChart.ReadFiles.ProcessFiles();//5.11.25
            CMM.PPMOccasionsReport.ReadFiles.ProcessFiles(); //9.20.24
                                                             //5.16.25
            CMM.AtAGlanceReport.ReadFiles.ProcessFiles();
            CMM.EarlyWarningReport.ReadFiles.ProcessFiles();
            CMM.MonthlyCARReport.ReadFiles.ProcessFiles();

            CMM.MarketTrendsReport.ReadFiles.ProcessFiles(); //4.19.26
            CMM.DemoBreakoutReport.ReadFiles.ProcessFiles(); //4.19.26

            CMM.InsightReport.ReadFiles.ProcessFiles();
            CMM.MarketHighlightReport.ReadFiles.ProcessFiles(); //8.23.23

            //do the ratings dashboards/these include PPM and Diary
            CMM.RatingsDashboard.ReadFiles.ProcessFiles(); //2.4.24
            CMM.Ratings_Dashboard_Summary.ReadFiles.ProcessFiles(false); //11.27.24

            CMM.Worksheet3m.ReadFiles.ProcessFiles(); //9.20.24
            CMM.TritonDigitaTalentMonthlyComplete.ReadFile.Process(); //4.10.25

            //not really part of nielsen, but threw it in here for now 1.11.25
            CMM.LatestStationUpdate.SendLatestStationUpdateEmail();

            //2.16.24
            CMM.Nielsen_PPMAT_Station_List.ReadFiles();

            //11.17.25
            CMM.ToFromReport.ReadFiles.ProcessFiles();

            //5.9.26
            CMM.NielsenEBook.ReadFiles.ProcessFiles();
            CMM.DaypartContributionDiaryReport.ReadFiles.ProcessFiles();
            CMM.QuarterHourByQuarterHourDiaryReport.ReadFiles.ProcessFiles();

            //Close the processing log
            #region
            cmmProcessingApp.TagFinishedProcess();
            cmmProcessingApp.CurrentProcessingMessage = "Completed";
            cmmProcessingApp.UpdateProcessingLog(true, true);
            #endregion
        }
    }

}
