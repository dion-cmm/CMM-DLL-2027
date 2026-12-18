using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Diagnostics.Contracts;

namespace CMM
{
    public class TallyReportGroupChart
    {
        /*************************************************************************/
        public const int MasterTableID = 583;
        /*************************************************************************/


        //fields setup
        /*************************************************************************/
        public int TallyReportGroupChartID = 0;
        public int TallyReportGroupID = 0;
        public int TallyReportGroupBookID = 0;
        public int TallyReportGroupDemoID = 0;
        public int TallyReportGroupDayPartID = 0;
        public int TallyReportGroupEstimateID = 0;
        public bool CombinedChart = false;
        public bool StationChart= false;
        public bool SeperateTabForEachChart = false;
        //dion_delete public bool ShowDemoLabelInChartHeader = false;
        //dion_delete public bool ShowEstimateLabelInChartHeader = false;
        //dion_delete public bool ShowDaypartLabelInChartHeader = false;
        public bool ShowIHeartCompetitors = false;
        public bool ShowIHeartFirst = false;

        public int ChartType = 1; 
        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyReportGroupChart() { }
        public TallyReportGroupChart(int tallyReportGroupChartID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportGroupChart(int)";
            try
            {
                data.StoredProcedure = "TallyReportGroupChart_Process";
                data.AddParam("@Type", "tally-report-group-chart-information");
                data.AddParam("@TallyReportGroupChartID", tallyReportGroupChartID);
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
            string localFunction = "TallyReportGroupChart.LoadRecord(" + function + ")";
            try
            {
                this.TallyReportGroupChartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupChartID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyReportGroupBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupBookID", localFunction));
                this.TallyReportGroupDemoID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupDemoID", localFunction));
                this.TallyReportGroupEstimateID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupEstimateID", localFunction));
                this.TallyReportGroupDayPartID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupDayPartID", localFunction));
                this.CombinedChart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CombinedChart", localFunction));
                this.StationChart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StationChart", localFunction));
                this.SeperateTabForEachChart = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SeperateTabForEachChart", localFunction));
                this.ShowIHeartFirst = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowIHeartFirst", localFunction));
                this.ShowIHeartCompetitors = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowIHeartCompetitors", localFunction));
                this.ChartType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartType", localFunction));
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
            CMM.Data.UpdateField(TallyReportGroupChart.MasterTableID, fieldName, this.TallyReportGroupChartID, fieldValue, trackChanges);
        }
        public static void Update(int tallyReportGroupChartID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportGroupChart tallyReportGroupChart = new TallyReportGroupChart(tallyReportGroupChartID);
            tallyReportGroupChart.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupChart_Process";
                data.AddParam("@Type", "tally-report-group-chart-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@TallyReportGroupBookID", this.TallyReportGroupBookID);
                data.AddParam("@TallyReportGroupDemoID", this.TallyReportGroupDemoID);
                data.AddParam("@TallyReportGroupEstimateID", this.TallyReportGroupEstimateID);
                data.AddParam("@TallyReportGroupDayPartID", this.TallyReportGroupDayPartID);
                this.TallyReportGroupChartID = data.NewID(true);

                if (this.TallyReportGroupChartID > 0)
                {
                    this.Update("ChartType", this.ChartType);


                    if (this.ShowIHeartCompetitors)
                    {
                        this.Update("ShowIHeartCompetitors", this.ShowIHeartCompetitors);
                    }

                    if (this.ShowIHeartFirst)
                    {
                        this.Update("ShowIHeartFirst", this.ShowIHeartFirst);
                    }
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

            //Validate
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(this.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, this.TallyReportGroupChartID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string Remove(int tallyReportGroupChartID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyReportGroupChart_Process";
                data.AddParam("@Type", "tally-report-group-chart-remove");
                data.AddParam("@TallyReportGroupChartID", tallyReportGroupChartID);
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

            //Validate
            CMM.TallyReportGroupChart reportGroupChart = new TallyReportGroupChart(tallyReportGroupChartID);
            CMM.TallyReportGroup reportGroup = new TallyReportGroup(reportGroupChart.TallyReportGroupID);
            CMM.TallyReport.ValidateReportProcess(reportGroup.TallyReportID);

            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/
   
        public static TallyReportGroupChart[] ListByGroup(int tallyReportGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyReportGroupChart[] list = null;
            int counter = 0;
            string localFunction = "TallyReportGroupChart.ListByGroup()";

            try
            {
                data.StoredProcedure = "TallyReportGroupChart_Process";
                data.AddParam("@Type", "tally-report-group-chart-list");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportGroupChart[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyReportGroupChart();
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

        public string WriteChartInformation(int nielsenMarketID)
        {
            string mainChartInformation = "";

            int criticalMassMediaAppID = 164;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            CMM.TallyReportGroupBook groupBook = new TallyReportGroupBook(this.TallyReportGroupBookID);
            
            CMM.TallyReportGroupDemo groupDemo = new TallyReportGroupDemo(this.TallyReportGroupDemoID);
            CMM.TallyDemoStandard demoStandard = new TallyDemoStandard(groupDemo.TallyDemoStandardID);

            CMM.TallyReportGroupEstimate groupEstimate = new TallyReportGroupEstimate(this.TallyReportGroupEstimateID);
            CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(groupEstimate.TallyEstimateDefinitionID);

            CMM.TallyReportGroupDayPart groupDayPart = new TallyReportGroupDayPart(this.TallyReportGroupDayPartID);
            CMM.TallyDayPartStandard daypartStandard = new TallyDayPartStandard(groupDayPart.TallyDayPartStandardID);


            switch (this.ChartType)
            {
                case TallyReport.CHART_TYPE_SEPERATE_IHEART_WITH_COMPETITORS:
                    mainChartInformation += "<div class=\"text-center\">" + cmmApp.GetHelpText(3394) + "</div><hr>";
                    break;
                case TallyReport.CHART_TYPE_COMBINED_IHEART_ONLY:
                    mainChartInformation += "<div class=\"text-center\">" + cmmApp.GetHelpText(3395) + "</div><hr>";
                    break;
                case TallyReport.CHART_TYPE_COMBINED_ALL_STATIONS:
                    mainChartInformation += "<div class=\"text-center\">" + cmmApp.GetHelpText(3427) + "</div><hr>";
                    break;
            }

            mainChartInformation += "<strong>Book:</strong>&nbsp;" + groupBook.GetBookName(nielsenMarketID) + "<br>";
            
            mainChartInformation += "<strong>Demo:</strong>&nbsp;" + demoStandard.DemoStandardName + "<br>";
           
            mainChartInformation += "<strong>Daypart:</strong>&nbsp;" + daypartStandard.DayPartStandardName + "<br>";
           
            mainChartInformation += "<strong>Estimate:</strong>&nbsp;" + estimateDefinition.EstimateDefinitionDescription;
                        
            return mainChartInformation;
        }
        public string WriteChartTitle(CMM.TallyReportGroup reportGroup)        
        {
            string chartTitle = "";

            CMM.TallyReportGroupDemo groupDemo = new TallyReportGroupDemo(this.TallyReportGroupDemoID);
            CMM.TallyDemoStandard demoStandard = new TallyDemoStandard(groupDemo.TallyDemoStandardID);

            CMM.TallyReportGroupEstimate groupEstimate = new TallyReportGroupEstimate(this.TallyReportGroupEstimateID);
            CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(groupEstimate.TallyEstimateDefinitionID);

            CMM.TallyReportGroupDayPart groupDayPart = new TallyReportGroupDayPart(this.TallyReportGroupDayPartID);
            CMM.TallyDayPartStandard daypartStandard = new TallyDayPartStandard(groupDayPart.TallyDayPartStandardID);


            if (!string.IsNullOrEmpty(chartTitle))
            {
                chartTitle += "|";
            }
            chartTitle += estimateDefinition.EstimateDefinitionDescription;

            if (!string.IsNullOrEmpty(chartTitle))
            {
                chartTitle += "|";
            }
            chartTitle += demoStandard.DemoStandardName;


            if (!string.IsNullOrEmpty(chartTitle))
            {
                chartTitle += "|";
            }
            chartTitle += daypartStandard.DayPartStandardName;


            return chartTitle;
        }
    }
}
