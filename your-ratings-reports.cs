using CMM.TallyService;

using DocumentFormat.OpenXml.Drawing;


using Microsoft.Graph.Models;
using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security;
using static CMM.TallyBookData.Schema;

namespace CMM
{
    public class YourRatingsReport
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 256;
        /* This doesn't have a table, it's just an application on Connect */
        /*************************************************************************/

        /*************************************************************************/
        public YourRatingsReport() { }
        /*************************************************************************/

        public static string SystemStatusMessage()
        {
            //8.10.25
            string systemMessage = GlobalSettings.GetValue(436);
            systemMessage = Functions.HTMLDecode(systemMessage);
            return systemMessage;
        }

        /*************************************************************************/
        /* REPORT MISSING ALERT */
        /*************************************************************************/
        #region
        public static string GetAtAGlanceAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.AtAGlanceReport[] atAGlanceReportList = CMM.AtAGlanceReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < atAGlanceReportList.Length; reportCounter++)
                {
                    CMM.AtAGlanceReport atAGlanceReport = atAGlanceReportList[reportCounter];

                    if (atAGlanceReport.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>At A Glance Reports</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetCumeDensityAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.CumeDensityReport[] reportList = CMM.CumeDensityReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.CumeDensityReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Cume Density Reports - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetDemoDaypartsAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.DemoDaypartReport[] reportList = CMM.DemoDaypartReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.DemoDaypartReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Demo Daypart (DPI) Reports - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetMarketHighlightAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.MarketHighlightReport[] reportList = CMM.MarketHighlightReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.MarketHighlightReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Market Highlight Reports - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetMonthlyCARAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.MonthlyCARReport[] reportList = CMM.MonthlyCARReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.MonthlyCARReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Monthly CAR Reports</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetPPMOccasionsAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.PPMOccasionsReport[] reportList = CMM.PPMOccasionsReport.CurrentReportList();
            string alertMessage = "";

           
            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.PPMOccasionsReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>PPM Occasions Report - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetQHChartBuilderAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.QHChartBuilder[] reportList = CMM.QHChartBuilder.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.QHChartBuilder report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>QH Chart Builder Report(s)</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetRatingsDashboardAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.RatingsDashboard[] reportList = CMM.RatingsDashboard.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.RatingsDashboard report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Ratings Dashboard Report(s) - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetPanelTurnoverAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.PanelTurnoverReport[] reportList = CMM.PanelTurnoverReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.PanelTurnoverReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Panel Turnover Report(s) - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetKicksAndKissesAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.KicksAndKissesReport[] reportList = CMM.KicksAndKissesReport.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.KicksAndKissesReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Kicks And Kisses Report(s) - FULL BOOK ONLY</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetTrendsReportsAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.IHeartTrendMarketReport[] reportList = CMM.IHeartTrendMarketReport.CurrentFullBookReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.IHeartTrendMarketReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>IHeart Trends Report(s)</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetSingleFileTrendsReportsAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.IHeartTrendSingleFileReport[] reportList = CMM.IHeartTrendSingleFileReport.AllReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.IHeartTrendSingleFileReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Single File Trends Report(s)</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetIACReportsAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool fullBook)
        {
            CMM.IACTrendReport[] reportList = null;

            if (fullBook)
            {
                reportList = CMM.IACTrendReport.CurrentFullBookReportList();
            }
            else
            {
                reportList = CMM.IACTrendReport.CurrentWeeklyReportList();
            }

            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.IACTrendReport report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>IAC Report(s)</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetRatingsBuilderAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.RatingsBuilderReports[] reportList = CMM.RatingsBuilderReports.CurrentReportList();
            string alertMessage = "";

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                nielsenMarket.ValidRecord = false;

                for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                {
                    CMM.RatingsBuilderReports report = reportList[reportCounter];

                    if (report.MarketID == cmmMarket.MarketID)
                    {
                        nielsenMarket.ValidRecord = true;
                    }
                }
            }
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                alertMessage += cmmMarket.MarketName + "<br>";
            }

            if (!string.IsNullOrEmpty(alertMessage))
            {
                alertMessage = "<strong>Ratings Builder Report(s)</strong><br>" + alertMessage;
            }

            return alertMessage;
        }
        public static string GetNielsenCPRAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.NielsenCPR[] reportList = CMM.NielsenCPR.CurrentReportList();
            string stationAlertMessage = "";
            string mainAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);


                CMM.Station[] stationList = GetAuditStationList(cmmMarket.MarketID);

                
                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;


                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.NielsenCPR report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.NielsenCPR report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }
                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>Nielsen CPR Report(s)</strong><br><i>NOTE: Competitor stations will be marked with -- (if Primary Not Found) or the Primary Station will be in parenthesis<br>If a station shouldn't be getting a report, we can turn that Station off on the intranet from showing up in Audit Reports</i><br>" + mainAlertMessage;
            }

            return mainAlertMessage;
        }
        public static string GetNielsenInsightAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.InsightReport[] reportList = CMM.InsightReport.CurrentReportList();
            string stationAlertMessage = "";
            string mainAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                CMM.Station[] stationList = GetAuditStationList(cmmMarket.MarketID);

                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;

                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.InsightReport report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.InsightReport report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }
                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>Nielsen CPR Report(s)</strong><br><i>NOTE: Competitor stations will be marked with -- (if Primary Not Found) or the Primary Station will be in parenthesis<br>If a station shouldn't be getting a report, we can turn that Station off on the intranet from showing up in Audit Reports</i><br>" + mainAlertMessage;
            }

            return mainAlertMessage;
        }
        public static string GetEarlyWarningAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.EarlyWarningReport[] reportList = CMM.EarlyWarningReport.CurrentReportList();
            string mainAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            string stationAlertMessage = "";
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                CMM.Station[] stationList = CMM.Market.StationList(cmmMarket.MarketID, false);

                //filter out iHeartMedia stations lonly
                stationList = Array.FindAll(stationList, x => x.OwnerID == Globals.OWNER_IHEARTMEDIA);
                stationList = Array.FindAll(stationList, x => x.MarketID == cmmMarket.MarketID);

                //get rid of the ones that we want to hide on reports
                stationList = Array.FindAll(stationList, x => x.HideInTrendsReportAudit == false);

                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;

                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.EarlyWarningReport report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.EarlyWarningReport report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }

                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }                    
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>Early Warning Report(s)</strong><br>" + mainAlertMessage;
            }

            return mainAlertMessage;
        }
        public static string GetAQHGrowthAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.AQHGrowthChart[] reportList = CMM.AQHGrowthChart.CurrentReportList();
            string mainAlertMessage = "";
            string stationAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                CMM.Station[] stationList = GetAuditStationList(cmmMarket.MarketID);

                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;

                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.AQHGrowthChart report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.AQHGrowthChart report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }
                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>AQH Growth Report(s) - FULL BOOK ONLY</strong><br><i>NOTE: Competitor stations will be marked with -- (if Primary Not Found) or the Primary Station will be in parenthesis<br>If a station shouldn't be getting a report, we can turn that Station off on the intranet from showing up in Audit Reports</i><br>" + mainAlertMessage;
            }

            return mainAlertMessage;
        }
        public static string GetWorksheet3MAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.Worksheet3m[] reportList = CMM.Worksheet3m.CurrentReportList();
            string mainAlertMessage = "";
            string stationAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                CMM.Station[] stationList = GetAuditStationList(cmmMarket.MarketID);

                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;

                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.Worksheet3m report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.Worksheet3m report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }
                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>3M Worksheet Report(s)</strong><br><i>NOTE: Competitor stations will be marked with -- (if Primary Not Found) or the Primary Station will be in parenthesis<br>If a station shouldn't be getting a report, we can turn that Station off on the intranet from showing up in Audit Reports</i><br>" + mainAlertMessage;
            }

            return mainAlertMessage;
        }
        public static string GetToFromAlerts(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList)
        {
            CMM.ToFromReport[] reportList = CMM.ToFromReport.CurrentReportList();
            string mainAlertMessage = "";
            string stationAlertMessage = "";
            CMM.StationCompetitor[] competitorList = CMM.StationCompetitor.CompleteList();
            bool foundReport = false;
            CMM.StationCompetitor[] filteredCompetitorList = null;
            CMM.Station cmmStation = null;

            for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);
                CMM.Station[] stationList = GetAuditStationList(cmmMarket.MarketID);

                //initialize the station alert
                stationAlertMessage = "";

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    cmmStation = stationList[stationCounter];
                    bool masterStationFound = false;

                    //get the competitor station list
                    filteredCompetitorList = Array.FindAll(competitorList, x => x.StationID == cmmStation.StationID);

                    //look for master station
                    #region
                    for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                    {
                        CMM.ToFromReport report = reportList[reportCounter];

                        if (cmmStation.StationID == report.StationID)
                        {
                            masterStationFound = true;
                            break;
                        }
                    }

                    //if we didn't find the report
                    if (!masterStationFound)
                    {
                        stationAlertMessage += cmmStation.StationName + "<br>";
                    }
                    #endregion

                    //now let's look for competitors
                    for (int competitorCounter = 0; competitorCounter < filteredCompetitorList.Length; competitorCounter++)
                    {
                        CMM.StationCompetitor stationCompetitor = filteredCompetitorList[competitorCounter];

                        for (int reportCounter = 0; reportCounter < reportList.Length; reportCounter++)
                        {
                            CMM.ToFromReport report = reportList[reportCounter];
                            if (stationCompetitor.CompetitorStationID == report.StationID)
                            {
                                foundReport = true;
                                break;
                            }
                        }

                        if (!foundReport)
                        {
                            //get the competitor Stations
                            CMM.Station competitorStation = CMM.Station.FindStation(stationList, stationCompetitor.CompetitorStationID);

                            //if we can find it in the list, then get it from the database
                            if (competitorStation.StationID == 0)
                            {
                                competitorStation = new Station(stationCompetitor.CompetitorStationID);
                            }
                            if (!competitorStation.HideInTrendsReportAudit)
                            {

                                if (!masterStationFound)
                                {
                                    stationAlertMessage += "-- " + competitorStation.StationName + "<br>";
                                }
                                else
                                {
                                    stationAlertMessage += competitorStation.StationName + " (" + cmmStation.StationName + ")<br>";
                                }
                            }

                        }

                    }
                }

                //if we found some alerts in this market then we want to build the market message
                if (!string.IsNullOrEmpty(stationAlertMessage))
                {
                    mainAlertMessage += "<strong>" + cmmMarket.MarketName + "</strong><br>" + stationAlertMessage + "<hr>";
                }
            }

            if (!string.IsNullOrEmpty(mainAlertMessage))
            {
                mainAlertMessage = "<strong>2-From Worksheet Report(s)</strong><br><i>NOTE: Competitor stations will be marked with -- (if Primary Not Found) or the Primary Station will be in parenthesis<br>If a station shouldn't be getting a report, we can turn that Station off on the intranet from showing up in Audit Reports</i><br>" + mainAlertMessage;
            }

            //dionx
            return "";

            return mainAlertMessage;
        }
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        #region

        public static Station[] GetAuditStationList(int MarketID)
        {
            CMM.Station[] stationList = CMM.Market.StationList(MarketID, false);

            //filter out iHeartMedia stations lonly
            stationList = Array.FindAll(stationList, x => x.OwnerID == Globals.OWNER_IHEARTMEDIA);
            stationList = Array.FindAll(stationList, x => x.MarketID == MarketID);

            //get rid of the ones that we want to hide on reports
            stationList = Array.FindAll(stationList, x => x.HideInTrendsReportAudit == false);
            
            //get rid of the ones that we want to hide on reports
            stationList = Array.FindAll(stationList, x => x.SimulcastPrimaryStationID == 0);

            return stationList;

        }


        public static string GetYourRatingsAvailableClass(NielsenMarket nielsenMarket, int reportID, bool fullBook, bool allowPreRelease, bool ihmTrendsReport= false)
        {
            /* this will be called from Your ratings individual pages, to decide which CLASS to show based on the file access */
            string availableClass = "";

            //we want to find out if we can release it for all
            //if so we are good to go
            bool allowRelease = nielsenMarket.AllowMarketRelease(fullBook, true, true, false);
            if (allowRelease)
            {
                return availableClass;
            }

            //now let's see if it's allowed for pre-release,
            allowRelease = nielsenMarket.AllowMarketRelease(fullBook, true, true, allowPreRelease);
            
            if (reportID > 0)
            {
                if (allowRelease)
                {
                    availableClass = "your-ratings-report-pre-release-data";
                    return availableClass;
                }

                availableClass = "your-ratings-report-coming";
            }
            else
            {
                //only for ihmTrendsReports to we show this
                if (ihmTrendsReport)
                {
                    if ((nielsenMarket.IHeartTrendReportDownloadID == 0) && (!string.IsNullOrEmpty(nielsenMarket.TrendReportStatus)))
                    {

                        availableClass = "your-ratings-report-building";
                    }
                }
            }

            return availableClass;
        }
        #endregion
        /*************************************************************************/

        public static  bool AllowPreRelease()
        {
            bool allowPreRelease = false;

            int userID = Functions.ConnectUserID();
            CMM.Personnel personnel = new CMM.Personnel(userID);
            if (personnel.AllowPreReleaseDataAccess)
            {
                allowPreRelease = true;
            }

            return allowPreRelease;
        }

        public static void ResetCurrentReportsForDiary(int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "YourRatingsReport.ResetCurrentReportsForDiary()";

            try
            {

                data.StoredProcedure = "YourRatingsReport_Process";
                data.AddParam("@Type", "your-ratings-report-reset-diary-reports");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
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
        /* SEND EMAIL */
        /*************************************************************************/
        #region
        public static void SendReportEmail_V2(CMM.Personnel personnel, string emailMessage)
        {

            string entryLink = CMM.CriticalMassMediaApp.BuildConnectEntryLink(CriticalMassMediaAppID, personnel.PersonnelID);

            string emailLink = "<a href=\"" + entryLink + "\">See Your Reports</a>";

            CMM.Email email = new Email(Email.CONNECT, 334);
            email.To = personnel.Email;
            email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_LINK]", emailLink);
            email.Message = Functions.cmm_replace(email.Message, "[REPORT_LIST]", emailMessage);
            CMM.EmailScheduleLog.BuildFromEmail(email, "");

        }
        #endregion


        public class AuditEmail
        {

            /*************************************************************************/
            public AuditEmail()
            {

            }
            /*************************************************************************/

            public static void SendOutAuditEmail()
            {
                //get todays date
                string todaysDate = Functions.cmm_date(CMM.Functions.Today());
                bool isFullBook = CMM.NielsenCalendar.IsFullBook();

                int groupReleaseNumber = 0;

                //get the current nielsen Calendar
                CMM.NielsenCalendar nielsenCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();

                //if it's week 4, then we will look at full book information
                if (nielsenCalendar.BookWeek == 4)
                {
                    nielsenCalendar = new NielsenCalendar(nielsenCalendar.BookYear, nielsenCalendar.BookMonth, 99);
                }
                string group1Date = Functions.cmm_date(nielsenCalendar.Group1ReleaseDate);
                string group2Date = Functions.cmm_date(nielsenCalendar.Group2ReleaseDate);
                string group3Date = Functions.cmm_date(nielsenCalendar.Group3ReleaseDate);
                string group4Date = Functions.cmm_date(nielsenCalendar.Group4ReleaseDate);

                //make sure we want to send out an email
                #region
                bool sendEmail = false;

                if (todaysDate == group1Date)
                {
                    sendEmail = true;
                    groupReleaseNumber = 1;
                }
                if (todaysDate == group2Date)
                {
                    sendEmail = true;
                    groupReleaseNumber = 2;
                }
                if (todaysDate == group3Date)
                {
                    sendEmail = true;
                    groupReleaseNumber = 3;
                }
                if (todaysDate == group4Date)
                {
                    sendEmail = true;
                    groupReleaseNumber = 4;
                }
                #endregion

                //if we don't want to send the email, then we are done
                if (!sendEmail)
                {
                    return;
                }


                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
                CMM.Market[] cmmMarketList = CMM.Market.List();

                //only get the markets that are released
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber <= groupReleaseNumber);

                //let's do DAVE reports
                SendAuditEmailDave(nielsenCalendar, todaysDate, groupReleaseNumber, nielsenMarketList, cmmMarketList, isFullBook);
                SendAuditEmailGary(nielsenCalendar, todaysDate, groupReleaseNumber, nielsenMarketList, cmmMarketList, isFullBook);
                SendAuditEmailDion(nielsenCalendar, todaysDate, groupReleaseNumber, nielsenMarketList, cmmMarketList, isFullBook);
                SendAuditEmailDenis(nielsenCalendar, todaysDate, groupReleaseNumber, nielsenMarketList, cmmMarketList, isFullBook);
                SendAuditEmailCaroline(nielsenCalendar, todaysDate, groupReleaseNumber, nielsenMarketList, cmmMarketList, isFullBook);

            }

            public static void SendAuditEmailDave(CMM.NielsenCalendar nielsenCalendar, string todaysDate, int groupReleaseNumber, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool isFullBook)
            {
                //create variable for reportLog
                string daveCompleteAlerts = "";


                /******************************************************/
                //for reports that are availble at release time
                /******************************************************/
                if (groupReleaseNumber > 0)
                {
                    //PPM OCCASIONS
                    #region
                    string ppmOccassionsAlert = GetPPMOccasionsAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(ppmOccassionsAlert))
                    {
                        daveCompleteAlerts += ppmOccassionsAlert + "<hr>";
                    }

                    #endregion

                    //MARKET HIGHLIGHT
                    #region
                    string marketHighlightAlert = GetMarketHighlightAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(marketHighlightAlert))
                    {
                        daveCompleteAlerts += marketHighlightAlert + "<hr>";
                    }
                    #endregion

                    //PANEL TURNOVER
                    #region
                    string panelTurnoverReports = GetPanelTurnoverAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(panelTurnoverReports))
                    {
                        daveCompleteAlerts += panelTurnoverReports + "<hr>";
                    }
                    #endregion

                }

                /******************************************************/
                //for reports that are only available on day 4 for Full Books
                //or if it's not a full book, then find missing files
                /******************************************************/
                if (((groupReleaseNumber == 4) && (isFullBook)) || (!isFullBook))
                {

                    //if it's not the full book, then we want to get all markets
                    if (!isFullBook)
                    {
                        nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
                    }

                    //MONTHLY CAR
                    #region
                    string monthlyCARAlert = GetMonthlyCARAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(monthlyCARAlert))
                    {
                        daveCompleteAlerts += monthlyCARAlert + "<hr>";
                    }
                    #endregion

                    //QH CHART BUILDER
                    #region
                    string qhChartBuilderAlert = GetQHChartBuilderAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(qhChartBuilderAlert))
                    {
                        daveCompleteAlerts += qhChartBuilderAlert + "<hr>";
                    }
                    #endregion

                    //AT A GLANCE
                    #region
                    string atAGlanceAlert = GetAtAGlanceAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(atAGlanceAlert))
                    {
                        daveCompleteAlerts += atAGlanceAlert + "<hr>";
                    }
                    #endregion

                    //EARLY WARNING
                    #region
                    string earlyWarningAlert = GetEarlyWarningAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(earlyWarningAlert))
                    {
                        daveCompleteAlerts += earlyWarningAlert + "<hr>";
                    }
                    #endregion
                }


                /******************************************************/
                //if we ahve alerts, let's send them
                /******************************************************/
                #region
                if (!string.IsNullOrEmpty(daveCompleteAlerts))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 335);
                    cmmEmail.EmailRequestID = 216;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MISSING_REPORTS]", daveCompleteAlerts);
                    cmmEmail.Send();
                }
                #endregion
            }
            public static void SendAuditEmailGary(CMM.NielsenCalendar nielsenCalendar, string todaysDate, int groupReleaseNumber, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool isFullBook)
            {
                //create variable for reportLog
                string garyCompleteAlerts = "";


                /******************************************************/
                //for each group release
                /******************************************************/
                if (groupReleaseNumber > 0)
                {
                    //if it's not the full book, then we want to get all markets
                    if (!isFullBook)
                    {
                        nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
                    }

                    //AQH GROWTH
                    #region
                    string aqhGrowthAlert = GetAQHGrowthAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(aqhGrowthAlert))
                    {
                        garyCompleteAlerts += aqhGrowthAlert + "<hr>";
                    }
                    #endregion

                    //CUME DENSITY
                    #region
                    string cumeDensityAlert = GetCumeDensityAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(cumeDensityAlert))
                    {
                        garyCompleteAlerts += cumeDensityAlert + "<hr>";
                    }

                    #endregion

                    //DEMO DAYPART
                    #region
                    string demoDaypartAlert = GetDemoDaypartsAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(demoDaypartAlert))
                    {
                        garyCompleteAlerts += demoDaypartAlert + "<hr>";
                    }

                    #endregion

                    //KICKS AND KISSES
                    #region
                    string kicksAndKissesAlert = GetKicksAndKissesAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(kicksAndKissesAlert))
                    {
                        garyCompleteAlerts += kicksAndKissesAlert + "<hr>";
                    }

                    #endregion

                    //RATINGS BUILDER
                    #region
                    string ratingsBuilderReports = GetRatingsDashboardAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(ratingsBuilderReports))
                    {
                        garyCompleteAlerts += ratingsBuilderReports + "<hr>";
                    }
                    #endregion
                }

                /******************************************************/
                //if we ahve alerts, let's send them
                /******************************************************/
                #region
                if (!string.IsNullOrEmpty(garyCompleteAlerts))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 335);
                    cmmEmail.EmailRequestID = 217;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MISSING_REPORTS]", garyCompleteAlerts);
                    cmmEmail.Send();
                }
                #endregion
            }
            public static void SendAuditEmailDion(CMM.NielsenCalendar nielsenCalendar, string todaysDate, int groupReleaseNumber, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool isFullBook)
            {
                //create variable for reportLog
                string dionCompleteAlerts = "";


                /******************************************************/
                //for each group release
                /******************************************************/
                if (groupReleaseNumber > 0)
                {
                    //TRENDS
                    #region
                    string iHeartTrendsAlert = GetTrendsReportsAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(iHeartTrendsAlert))
                    {
                        dionCompleteAlerts += iHeartTrendsAlert + "<hr>";
                    }
                    #endregion


                    //SINGLE FILE
                    #region
                    if (isFullBook)
                    {
                        string singleFileAlerts = GetSingleFileTrendsReportsAlerts(nielsenMarketList, cmmMarketList);
                        if (!string.IsNullOrEmpty(singleFileAlerts))
                        {
                            dionCompleteAlerts += singleFileAlerts + "<hr>";
                        }
                    }
                    #endregion

                    //IAC
                    #region
                    if (isFullBook)
                    {
                        string iacAlerts = GetIACReportsAlerts(nielsenMarketList, cmmMarketList, isFullBook);
                        if (!string.IsNullOrEmpty(iacAlerts))
                        {
                            dionCompleteAlerts += iacAlerts + "<hr>";
                        }
                    }
                    #endregion

                }

                /******************************************************/
                //if we ahve alerts, let's send them
                /******************************************************/
                #region
                if (!string.IsNullOrEmpty(dionCompleteAlerts))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 335);
                    //cmmEmail.EmailRequestID = 218;
                    cmmEmail.To = Globals.MASTER_EMAIL;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MISSING_REPORTS]", dionCompleteAlerts);
                    cmmEmail.Send();
                }
                #endregion
            }
            public static void SendAuditEmailDenis(CMM.NielsenCalendar nielsenCalendar, string todaysDate, int groupReleaseNumber, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool isFullBook)
            {
                //create variable for reportLog
                string denisCompleteAlerts = "";


                /******************************************************/
                //for each group release
                /******************************************************/
                if (groupReleaseNumber > 0)
                {
                    //RATINGS DASHBOARD                    
                    #region
                    if (isFullBook)
                    {
                        string ratingsDashboardAlert = GetRatingsDashboardAlerts(nielsenMarketList, cmmMarketList);

                        if (!string.IsNullOrEmpty(ratingsDashboardAlert))
                        {
                            denisCompleteAlerts += ratingsDashboardAlert + "<hr>";
                        }
                    }
                    #endregion

                    //3M Worksheet                  
                    #region
                    if (1 == 2) //12.12.25
                    {
                        string worksheet3MAlert = GetWorksheet3MAlerts(nielsenMarketList, cmmMarketList);
                        if (!string.IsNullOrEmpty(worksheet3MAlert))
                        {
                            //denisCompleteAlerts += worksheet3MAlert + "<hr>";
                        }
                    }
                    #endregion

                    //2 FROM              
                    #region
                    string tooFromWorksheet = GetToFromAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(tooFromWorksheet))
                    {
                        denisCompleteAlerts += tooFromWorksheet + "<hr>";
                    }
                    #endregion
                }

                /******************************************************/
                //if we ahve alerts, let's send them
                /******************************************************/
                #region
                if (!string.IsNullOrEmpty(denisCompleteAlerts))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 335);
                    cmmEmail.EmailRequestID = 219;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MISSING_REPORTS]", denisCompleteAlerts);
                    cmmEmail.Send();
                }
                #endregion
            }
            public static void SendAuditEmailCaroline(CMM.NielsenCalendar nielsenCalendar, string todaysDate, int groupReleaseNumber, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, bool isFullBook)
            {
                //create variable for reportLog
                string carolineCompleteAlerts = "";

                /******************************************************/
                //for each group release
                /******************************************************/
                if (groupReleaseNumber > 0)
                {
                    //CPR
                    #region
                    if (isFullBook)
                    {
                        string nielsenCPRAlert = GetNielsenCPRAlerts(nielsenMarketList, cmmMarketList);
                        if (!string.IsNullOrEmpty(nielsenCPRAlert))
                        {
                            carolineCompleteAlerts += nielsenCPRAlert + "<hr>";
                        }
                    }
                    #endregion

                    //INSIGHT
                    #region
                    string nielsenInsightAlert = GetNielsenInsightAlerts(nielsenMarketList, cmmMarketList);
                    if (!string.IsNullOrEmpty(nielsenInsightAlert))
                    {
                     //   carolineCompleteAlerts += nielsenInsightAlert + "<hr>";
                    }
                    #endregion

                }

                /******************************************************/
                //if we ahve alerts, let's send them
                /******************************************************/
                #region
                if (!string.IsNullOrEmpty(carolineCompleteAlerts))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 335);
                    cmmEmail.EmailRequestID = 220;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MISSING_REPORTS]", carolineCompleteAlerts);
                    cmmEmail.Send();
                }
                #endregion
            }
        }

        public class GroupScheduleEmail
        {
            /*************************************************************************/
            /* list of users */
            /*************************************************************************/
            #region
            public static Personnel[] GetPersonnelList(bool demoTest = false)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                Personnel[] list = null;
                int counter = 0;
                string localFunction = "CMM.IHeartTrendReports.GetPersonnelList()";

                if (demoTest)
                {
                    list = new Personnel[1];
                    list[0] = new Personnel(36353);
                    return list;
                }

                try
                {
                    data.StoredProcedure = "IHeartTrendReport_Process";
                    data.AddParam("@Type", "iheart-trend-report-personnel-list-for-schedule-release");
                    dt = data.GetData(true, localFunction);
                    list = new Personnel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new Personnel();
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
            public static void SendOutFullScheduleReminder(bool demoTest= false)
            {
                //this email will be sent out @ 7a (group 1 day)
                //this is called directly from the API server

                //get todays date
                string todaysDate = Functions.cmm_date(CMM.Functions.Today());

                //some other variables
                CMM.Personnel[] personnelList = new Personnel[0];
                CMM.TimeZone[] timeZoneList = CMM.TimeZone.List();

                /*********************************************************************/
                //get the calendar to work with.  If it's week 4, we want to get the
                //full book calendar
                /*********************************************************************/
                CMM.NielsenCalendar weeklyNielsenCalendar = CMM.NielsenCalendar.GetWeeklyCalendarByDate(todaysDate);
                CMM.NielsenCalendar fullBookNielsenCalendar = CMM.NielsenCalendar.GetFullBookCalendarByDate(todaysDate);

                /*********************************************************************/
                //Get Diary Calendar for Todays Date
                /*********************************************************************/
                CMM.NielsenCalendarDiary[] nielsenDiaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(todaysDate);

                /*********************************************************************/
                //get the group 1 release date and check to see if that matches today
                //we will send out all emails at once with a DATE associated with it
                //so this only runs the morning of group 1
                /*********************************************************************/
                #region
                string weeklylGroup1Date = Functions.cmm_date(weeklyNielsenCalendar.Group1ReleaseDate);
                string fullBookGroup1Date = Functions.cmm_date(fullBookNielsenCalendar.Group1ReleaseDate);
                #endregion

                /*********************************************************************/
                //Get a list of all the nielsen markets, and filter out only the iHM
                //and get CMM Market List
                /*********************************************************************/
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();
                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.IHeartMarket);
                CMM.Market[] cmmMarketList = CMM.Market.List();

                /*********************************************************************/
                //get list of personnel who should get emails
                /*********************************************************************/
                #region
                personnelList = GetPersonnelList(demoTest);
                #endregion
               
                /*********************************************************************/
                //for each user send out the emails
                /*********************************************************************/
                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    CMM.Personnel personnel = personnelList[counter];
                    
                    //if group 1 is today, then send out full schedule
                    if ((todaysDate == weeklylGroup1Date) || (demoTest))
                    {
                        if (weeklyNielsenCalendar.NielsenCalendarID > 0)
                        {
                            SendOutFullScheduleReminderIndividual(weeklyNielsenCalendar, nielsenMarketList, cmmMarketList, timeZoneList, personnel, demoTest);
                        }
                    }

                    if ((todaysDate == fullBookGroup1Date) || (demoTest))
                    {
                        if (fullBookNielsenCalendar.NielsenCalendarID > 0)
                        {
                            SendOutFullScheduleReminderIndividual(fullBookNielsenCalendar, nielsenMarketList, cmmMarketList, timeZoneList, personnel, demoTest);
                        }
                    }

                    //otherwise send out email for today
                    SendOutScheduleReminderIndividualByDate(weeklyNielsenCalendar, fullBookNielsenCalendar, nielsenMarketList, cmmMarketList, timeZoneList, personnel, todaysDate, demoTest);
                }
            }
            public static void SendOutFullScheduleReminderIndividual(NielsenCalendar nielseCalendar, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, CMM.TimeZone[] timeZoneList, Personnel personnel, bool demoTest)
            {
                /*********************************************************************/
                //Variables
                /*********************************************************************/
                string writeScheduleMessage = "";
                string statusMessage = CMM.YourRatingsReport.SystemStatusMessage();
                bool hasDiary = false;
                bool hasPPM = false;
                CMM.NielsenCalendarDiary[] diaryCalendarList = new NielsenCalendarDiary[0];

                /*********************************************************************/
                //reset the market list
                /*********************************************************************/
                cmmMarketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

                /*********************************************************************/
                //get the user Market Permission List
                /*********************************************************************/
                CMM.Market[] userMarketPermissionList = CMM.IHeartTrendReports.MarketPermissionList(cmmMarketList, personnel);
               
                /*********************************************************************/
                //get the group release dates
                /*********************************************************************/
                #region
                string group1ReleaseDate = Functions.cmm_date(nielseCalendar.Group1ReleaseDate);
                string group2ReleaseDate = Functions.cmm_date(nielseCalendar.Group2ReleaseDate);
                string group3ReleaseDate = Functions.cmm_date(nielseCalendar.Group3ReleaseDate);                
                string group4ReleaseDate = Functions.cmm_date(nielseCalendar.Group4ReleaseDate);
                string group5ReleaseDate = Functions.DateAdd(group4ReleaseDate, "d", 1);
                #endregion

                /*********************************************************************/
                //get a list of the Users Valid Markets
                /*********************************************************************/
                #region
                for (int nielsenCounter = 0; nielsenCounter < nielsenMarketList.Length; nielsenCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenCounter];
                    nielsenMarket.ValidRecord = false;

                    //we want to find the CMM Market
                    for (int marketCounter = 0; marketCounter < userMarketPermissionList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = userMarketPermissionList[marketCounter];
                        if (cmmMarket.NielsenMarketID == nielsenMarket.NielsenMarketID)
                        {
                            nielsenMarket.ValidRecord = true;
                            break;
                        }
                    }


                }
                NielsenMarket[] filteredNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);
                #endregion

                bool groupHasDiary = false;
                bool groupHasPPM = false;
                string group1ReleaseMarketList = GetMarketListByReleaseDate(filteredNielsenMarketList, userMarketPermissionList, timeZoneList, group1ReleaseDate, nielseCalendar, ref groupHasDiary, ref groupHasPPM);
                if (groupHasDiary)
                {
                    hasDiary = true;
                    diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(group1ReleaseDate);
                }
                if (groupHasPPM)
                {
                    hasPPM = true;
                }


                string group2ReleaseMarketList = GetMarketListByReleaseDate(filteredNielsenMarketList, userMarketPermissionList, timeZoneList, group2ReleaseDate, nielseCalendar, ref groupHasDiary, ref groupHasPPM);
                if (groupHasDiary)
                {
                    hasDiary = true;
                    if (diaryCalendarList.Length == 0)
                    {
                        diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(group2ReleaseDate);
                    }
                }
                if (groupHasPPM)
                {
                    hasPPM = true;
                }
                
                string group3ReleaseMarketList = GetMarketListByReleaseDate(filteredNielsenMarketList, userMarketPermissionList, timeZoneList, group3ReleaseDate, nielseCalendar,ref groupHasDiary, ref groupHasPPM);

                if (groupHasDiary)
                {
                    hasDiary = true;
                    if (diaryCalendarList.Length == 0)
                    {
                        diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(group3ReleaseDate);
                    }
                }
                if (groupHasPPM)
                {
                    hasPPM = true;
                }
                
                string group4ReleaseMarketList = GetMarketListByReleaseDate(filteredNielsenMarketList, userMarketPermissionList, timeZoneList, group4ReleaseDate, nielseCalendar, ref groupHasDiary, ref groupHasPPM);
                if (groupHasDiary)
                {
                    hasDiary = true;
                    if (diaryCalendarList.Length == 0)
                    {
                        diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(group4ReleaseDate);
                    }
                }
                if (groupHasPPM)
                {
                    hasPPM = true;
                }
                
                string group5ReleaseMarketList = GetMarketListByReleaseDate(filteredNielsenMarketList, userMarketPermissionList, timeZoneList, group5ReleaseDate, nielseCalendar,ref groupHasDiary, ref groupHasPPM);
                if (groupHasDiary)
                {
                    hasDiary = true;
                    if (diaryCalendarList.Length == 0)
                    {
                        diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(group5ReleaseDate);
                    }
                }
                if (groupHasPPM)
                {
                    hasPPM = true;
                }

                if (!string.IsNullOrEmpty(group1ReleaseMarketList))
                {
                    writeScheduleMessage += group1ReleaseMarketList;
                }
                if (!string.IsNullOrEmpty(group2ReleaseMarketList))
                {
                    writeScheduleMessage += group2ReleaseMarketList;
                }
                if (!string.IsNullOrEmpty(group3ReleaseMarketList))
                {
                    writeScheduleMessage += group3ReleaseMarketList;
                }
                if (!string.IsNullOrEmpty(group4ReleaseMarketList))
                {
                    writeScheduleMessage += group4ReleaseMarketList;
                }
                if (!string.IsNullOrEmpty(group5ReleaseMarketList))
                {
                    writeScheduleMessage += group5ReleaseMarketList;
                }





                /*********************************************************************/
                //if they have access to Format Rollup, and PPM Markets
                /*********************************************************************/
                if ((personnel.IHeartFormatRollupReport) || (personnel.IHeartFormatRollupReportAllAccess))
                {
                    if (hasPPM)
                    {
                        writeScheduleMessage += "<hr>";
                        writeScheduleMessage += "You have access to <strong>iHeartTrends Format Rollup Reports</strong><br>";
                        writeScheduleMessage += "These reports will be available at <strongGroup 4</strong> release time @ " + group4ReleaseDate;
                        writeScheduleMessage += "<br>";
                    }
                }
                
                /*********************************************************************/
                // if we have somethign to write/send, then build the email
                // for the FULL SCHEDULE
                /*********************************************************************/
                #region
                if (!string.IsNullOrEmpty(writeScheduleMessage))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 370);

                    if (nielseCalendar.BookWeek == 99)
                    {
                        cmmEmail = new Email(CMM.Email.CONNECT, 340);
                    }
                    else
                    {
                        cmmEmail = new Email(CMM.Email.CONNECT, 370);
                    }
                    cmmEmail.To = personnel.Email;

                    string entryLink = CMM.CriticalMassMediaApp.BuildConnectEntryLink(CriticalMassMediaAppID, personnel.PersonnelID);
                    string emailLink = "<a href=\"" + entryLink + "\">See Your Reports</a>";

                    string bookName = "";
                    string ppmBookName = "";
                    string diaryBookName = "";
                    if (hasPPM)
                    {
                        ppmBookName = nielseCalendar.WriteCalendarFullDate();
                    }

                    if (hasDiary)
                    {
                        if (diaryCalendarList.Length > 0)
                        {
                            CMM.NielsenCalendarDiary diaryCalendar = diaryCalendarList[0];
                            CMM.NielsenCalendar diaryNielsenCalendar = new NielsenCalendar(diaryCalendar.NielsenCalendarID);
                            diaryBookName = diaryNielsenCalendar.WriteCalendarFullDate(diaryCalendar.NielsenMarketID);
                        }
                    }

                    if (!string.IsNullOrEmpty(ppmBookName) && (!string.IsNullOrEmpty(diaryBookName)))
                    {
                        bookName = ppmBookName + "/" + diaryBookName;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ppmBookName))
                        {
                            bookName = ppmBookName;
                        }
                        else
                        {
                            bookName = diaryBookName;
                        }
                    }


                    if (hasDiary) //dionx
                    {
                        cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[BOOK_NAME]", bookName);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[STATUS_MESSAGE]", statusMessage);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[BOOK_NAME]", bookName);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[GROUP_SCHEDULE]", writeScheduleMessage);
                        cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINK]", emailLink);
                        cmmEmail.CriticalMassMediaAppID = YourRatingsReport.CriticalMassMediaAppID;
                        cmmEmail.Send();
                    }
                }
                #endregion

            }
            public static void SendOutScheduleReminderIndividualByDate(NielsenCalendar weeklyNielseCalendar, NielsenCalendar fullBookNielseCalendar, CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, CMM.TimeZone[] timeZoneList, Personnel personnel, string groupReleaseDate, bool demoTest)
            {
                /*********************************************************************/
                //Variables
                /*********************************************************************/
                bool hasDiary = false;
                bool hasPPM = false;
                string statusMessage = CMM.YourRatingsReport.SystemStatusMessage();

                /*********************************************************************/
                //reset the market list
                /*********************************************************************/
                cmmMarketList = CMM.Market.ListFromNielsenMarketList(nielsenMarketList);

                /*********************************************************************/
                //get the user Market Permission List
                /*********************************************************************/
                CMM.Market[] userMarketPermissionList = CMM.IHeartTrendReports.MarketPermissionList(cmmMarketList, personnel);

                /*********************************************************************/
                //get the market list
                /*********************************************************************/
                string groupReleaseMarketList = GetMarketListByReleaseDateWeeklyAndFull(nielsenMarketList, userMarketPermissionList, timeZoneList, groupReleaseDate, weeklyNielseCalendar, fullBookNielseCalendar, ref hasDiary, ref hasPPM);

                /*********************************************************************/
                //if we have a message, then lets build and send the email
                /*********************************************************************/
                if (!string.IsNullOrEmpty(groupReleaseMarketList))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 341);
                    cmmEmail.To = personnel.Email;

                    string entryLink = CMM.CriticalMassMediaApp.BuildConnectEntryLink(CriticalMassMediaAppID, personnel.PersonnelID);
                    string emailLink = "<a href=\"" + entryLink + "\">See Your Reports</a>";

                    string bookName = "";
                    string ppmBookName = "";
                    string diaryBookName = "";
                    if (hasPPM)
                    {
                        if (weeklyNielseCalendar.NielsenCalendarID > 0)
                        {
                            ppmBookName = weeklyNielseCalendar.WriteCalendarFullDate();
                        }
                        if (fullBookNielseCalendar.NielsenCalendarID > 0)
                        {
                            if (!string.IsNullOrEmpty(ppmBookName))
                            {
                                ppmBookName += " and " + fullBookNielseCalendar.WriteCalendarFullDate();
                            }
                            else
                            {
                                ppmBookName = fullBookNielseCalendar.WriteCalendarFullDate();
                            }
                        }
                    }

                    if (hasDiary)
                    {
                        CMM.NielsenCalendarDiary[] diaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(groupReleaseDate);
                        if (diaryCalendarList.Length > 0)
                        {
                            CMM.NielsenCalendarDiary diaryCalendar = diaryCalendarList[0];
                            CMM.NielsenCalendar diaryNielsenCalendar = new NielsenCalendar(diaryCalendar.NielsenCalendarID);
                            diaryBookName = diaryNielsenCalendar.WriteCalendarFullDate(diaryCalendar.NielsenMarketID);
                        }
                    }

                    if (!string.IsNullOrEmpty(ppmBookName) && (!string.IsNullOrEmpty(diaryBookName)))
                    {
                        bookName = ppmBookName + "/" + diaryBookName;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(ppmBookName))
                        {
                            bookName = ppmBookName;
                        }
                        else
                        {
                            bookName = diaryBookName;
                        }
                    }

                    cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[RELEASE_DATE]", groupReleaseDate);
                    cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[BOOK_NAME]", bookName);

                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[STATUS_MESSAGE]", statusMessage);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[BOOK_NAME]", bookName);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[GROUP_SCHEDULE]", groupReleaseMarketList);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINK]", emailLink);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[RELEASE_DATE]", groupReleaseDate);
                    cmmEmail.CriticalMassMediaAppID = YourRatingsReport.CriticalMassMediaAppID;


                    if (demoTest)
                    {
                        cmmEmail.Send();
                    }
                    else
                    {
                        int dayOfMonth = Functions.GetDayOfMonth(groupReleaseDate);
                        int monthNum = Functions.GetMonthNumber(groupReleaseDate);
                        int year = Functions.GetYear(groupReleaseDate);
                        
                        DateTime dateTime = new DateTime(year, monthNum, dayOfMonth, 10, 0, 0);                        
                        //build schedule log
                        CMM.EmailScheduleLog.BuildFromEmail(cmmEmail, dateTime.ToString());
                    }
                }               
            }

            public static string GetMarketListByReleaseDate(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, CMM.TimeZone[] timeZoneList, string releaseDate, CMM.NielsenCalendar nielsenCalendar, ref bool hasDiary, ref bool hasPPM)
            {
                string writeScheduleMessage = "";
                releaseDate = Functions.cmm_date(releaseDate); //make sure it's in proper formate
                hasDiary = false;
                hasPPM = false;

                /*********************************************************************/
                //Get Diary Calendar for Todays Date, but onlly if we are doing
                //full book 
                /*********************************************************************/
                CMM.NielsenCalendarDiary[] nielsenDiaryCalendarList = new NielsenCalendarDiary[0];
                nielsenDiaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(releaseDate);
                
                
                /*********************************************************************/
                //loop through all the Time Zones and find any markets with that time zone
                /*********************************************************************/
                #region
                for (int timeZoneCounter = 0; timeZoneCounter < timeZoneList.Length; timeZoneCounter++)
                {
                    CMM.TimeZone timeZone = timeZoneList[timeZoneCounter];
                    int numMarketsInTimeZone = 0;
                    string timeZoneMarketList = "";

                    for (int nielsenCounter = 0; nielsenCounter < nielsenMarketList.Length; nielsenCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenCounter];
                        CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                        if (cmmMarket.MarketID > 0)
                        {                            
                            bool validCalendar = false;
                            if (nielsenMarket.GroupNumber > 0)
                            {
                                string actualReleaseDate = IHeartTrendReports.MasterReports.ComputeNextRunDate(nielsenCalendar, nielsenMarket);
                                string marketReleaseDate = CMM.Functions.cmm_date(actualReleaseDate);
                                if (marketReleaseDate == releaseDate)
                                {
                                    validCalendar = true;
                                }
                            }
                            else
                            {
                                for (int diaryCalendarCounter = 0; diaryCalendarCounter < nielsenDiaryCalendarList.Length; diaryCalendarCounter++)
                                {
                                    CMM.NielsenCalendarDiary nielsenCalendarDiary = nielsenDiaryCalendarList[diaryCalendarCounter];
                                    if (nielsenCalendarDiary.NielsenMarketID == nielsenMarket.NielsenMarketID)
                                    {
                                        validCalendar = true;
                                        break;
                                    }
                                }
                            }

                            if (validCalendar)
                            {

                                //if we foudn the market and the market matches the time zone
                                if (cmmMarket.MarketID > 0)
                                {
                                    int hoursDiff = TimeZone.GetHoursBehindBasedOnEastern(cmmMarket);
                                    if (hoursDiff == timeZone.TimeZoneDifferenceEastern)
                                    {
                                        if (nielsenMarket.GroupNumber > 0)
                                        {
                                            if (nielsenCalendar.BookWeek== 99)
                                            {
                                                timeZoneMarketList += "- " + cmmMarket.MarketName + " (PPM) <br>";
                                            }
                                            else
                                            {
                                                timeZoneMarketList += "- " + cmmMarket.MarketName + " (PPM - Weekly)<br>";
                                            }
                                            hasPPM = true;
                                        }
                                        else
                                        {
                                            timeZoneMarketList += "- " + cmmMarket.MarketName + " (Diary) <br>";
                                            hasDiary = true;
                                        }

                                        numMarketsInTimeZone++;
                                    }
                                }
                            }
                        }
                    }

                    if (numMarketsInTimeZone > 0)
                    {
                        int month = Functions.GetMonthNumber(releaseDate);
                        int year = Functions.GetYear(releaseDate);
                        int dayOfMonth = Functions.GetDayOfMonth(releaseDate);

                        int hourDifferenceFromEastern = 12 + timeZone.TimeZoneDifferenceEastern;
                        DateTime dateTime = new DateTime(year, month, dayOfMonth, hourDifferenceFromEastern, 0, 0);

                        string timeWrite = Functions.cmm_time(dateTime.ToString());
                        writeScheduleMessage += "<b><i>" + timeWrite + " (EST) </b></i><br>";
                        writeScheduleMessage += timeZoneMarketList + "<br>";
                    }
                }


                #endregion

                if (!string.IsNullOrEmpty(writeScheduleMessage))
                {
                    string groupReleaseDateDayOfWeek = Functions.GetDayOfWeekName(releaseDate) + " " + releaseDate;
                    writeScheduleMessage = "<b><u>" + groupReleaseDateDayOfWeek + "</u></b><br>" + writeScheduleMessage;
                }

                return writeScheduleMessage;

            }

            public static string GetMarketListByReleaseDateWeeklyAndFull(CMM.NielsenMarket[] nielsenMarketList, CMM.Market[] cmmMarketList, CMM.TimeZone[] timeZoneList, string releaseDate, CMM.NielsenCalendar weeklyNielsenCalendar, CMM.NielsenCalendar fullBookNielsenCalendar, ref bool hasDiary, ref bool hasPPM)
            {
                string writeScheduleMessage = "";
                releaseDate = Functions.cmm_date(releaseDate); //make sure it's in proper formate
                hasDiary = false;
                hasPPM = false;

                /*********************************************************************/
                //Get Diary Calendar for Todays Date, but onlly if we are doing
                //full book 
                /*********************************************************************/
                CMM.NielsenCalendarDiary[] nielsenDiaryCalendarList = new NielsenCalendarDiary[0];
                nielsenDiaryCalendarList = CMM.NielsenCalendarDiary.ListByDate(releaseDate);
            

                /*********************************************************************/
                //loop through all the Time Zones and find any markets with that time zone
                /*********************************************************************/
                #region
                for (int timeZoneCounter = 0; timeZoneCounter < timeZoneList.Length; timeZoneCounter++)
                {
                    CMM.TimeZone timeZone = timeZoneList[timeZoneCounter];
                    int numMarketsInTimeZone = 0;
                    string timeZoneMarketList = "";

                    for (int nielsenCounter = 0; nielsenCounter < nielsenMarketList.Length; nielsenCounter++)
                    {
                        CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenCounter];
                        CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(cmmMarketList, nielsenMarket.NielsenMarketID);

                        if (cmmMarket.MarketID > 0)
                        {
                            bool validWeeklyCalendar = false;
                            bool validFullBookCalendar = false;

                            string actualReleaseDate = "";
                            string marketReleaseDate = "";

                            if (nielsenMarket.GroupNumber > 0)
                            {
                                if (weeklyNielsenCalendar.NielsenCalendarID > 0)
                                {
                                    actualReleaseDate = IHeartTrendReports.MasterReports.ComputeNextRunDate(weeklyNielsenCalendar, nielsenMarket);
                                    marketReleaseDate = CMM.Functions.cmm_date(actualReleaseDate);
                                    if (marketReleaseDate == releaseDate)
                                    {
                                        validWeeklyCalendar = true;
                                    }
                                }

                                if (fullBookNielsenCalendar.NielsenCalendarID > 0)
                                {
                                    actualReleaseDate = IHeartTrendReports.MasterReports.ComputeNextRunDate(fullBookNielsenCalendar, nielsenMarket);
                                    marketReleaseDate = CMM.Functions.cmm_date(actualReleaseDate);
                                    if (marketReleaseDate == releaseDate)
                                    {
                                        validFullBookCalendar = true;
                                    }
                                }
                            }
                            else
                            {
                                for (int diaryCalendarCounter = 0; diaryCalendarCounter < nielsenDiaryCalendarList.Length; diaryCalendarCounter++)
                                {
                                    CMM.NielsenCalendarDiary nielsenCalendarDiary = nielsenDiaryCalendarList[diaryCalendarCounter];
                                    if (nielsenCalendarDiary.NielsenMarketID == nielsenMarket.NielsenMarketID)
                                    {
                                        validFullBookCalendar = true;
                                        break;
                                    }
                                }
                            }

                            if ((validWeeklyCalendar) || (validFullBookCalendar))
                            {

                                //if we foudn the market and the market matches the time zone
                                if (cmmMarket.MarketID > 0)
                                {
                                    int hoursDiff = TimeZone.GetHoursBehindBasedOnEastern(cmmMarket);
                                    if (hoursDiff == timeZone.TimeZoneDifferenceEastern)
                                    {
                                        if (nielsenMarket.GroupNumber > 0)
                                        {
                                            if ((validWeeklyCalendar) && (weeklyNielsenCalendar.NielsenCalendarID > 0))
                                            {
                                                timeZoneMarketList += "- " + cmmMarket.MarketName + " (PPM - Week " + weeklyNielsenCalendar.BookWeek + ")<br>";
                                                hasPPM = true;
                                            }

                                            if ((validFullBookCalendar) && (fullBookNielsenCalendar.NielsenCalendarID > 0))
                                            {
                                                timeZoneMarketList += "- " + cmmMarket.MarketName + " (PPM - Full Book)<br>";
                                                hasPPM = true;
                                            }

                                        }
                                        else
                                        {
                                            timeZoneMarketList += "- " + cmmMarket.MarketName + " (Diary) <br>";
                                            hasDiary = true;
                                        }

                                        numMarketsInTimeZone++;
                                    }
                                }
                            }
                        }
                    }

                    if (numMarketsInTimeZone > 0)
                    {
                        int month = Functions.GetMonthNumber(releaseDate);
                        int year = Functions.GetYear(releaseDate);
                        int dayOfMonth = Functions.GetDayOfMonth(releaseDate);

                        int hourDifferenceFromEastern = 12 + timeZone.TimeZoneDifferenceEastern;
                        DateTime dateTime = new DateTime(year, month, dayOfMonth, hourDifferenceFromEastern, 0, 0);

                        string timeWrite = Functions.cmm_time(dateTime.ToString());
                        writeScheduleMessage += "<b><i>" + timeWrite + " (EST) </b></i><br>";
                        writeScheduleMessage += timeZoneMarketList + "<br>";
                    }
                }


                #endregion

                if (!string.IsNullOrEmpty(writeScheduleMessage))
                {
                    string groupReleaseDateDayOfWeek = Functions.GetDayOfWeekName(releaseDate) + " " + releaseDate;
                    writeScheduleMessage = "<b><u>" + groupReleaseDateDayOfWeek + "</u></b><br>" + writeScheduleMessage;
                }

                return writeScheduleMessage;

            }

        }

        /*************************************************************************/
        /*************************************************************************/
        public class Connect
        {
            /*************************************************************************/
            public static bool Access(Personnel personnel)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(YourRatingsReport.CriticalMassMediaAppID);

                /*************************************************************************/
                //based on iHeartTrendReport Access, see if they have access
                /*************************************************************************/
                bool hasAccess = cmmApp.ConnectAppAccess(personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess);

                /*************************************************************************/
                //return if they have access
                /*************************************************************************/
                return hasAccess;
            }




            public static NielsenMarket[] GetAvailableNielsenMarketListByIDs(string nielsenMarketListString)
            {
                string[] nielsenMarketListArray = Functions.Split(nielsenMarketListString);
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                for (int marketCounter = 0; marketCounter < nielsenMarketList.Length; marketCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[marketCounter];
                    nielsenMarket.ValidRecord = false;

                    for (int stringCounter = 0; stringCounter < nielsenMarketListArray.Length; stringCounter++)
                    {
                        int tempNielsenMarketID = CMM.Functions.cmm_cint(nielsenMarketListArray[stringCounter]);
                        if (tempNielsenMarketID == nielsenMarket.NielsenMarketID)
                        {
                            nielsenMarket.ValidRecord = true;
                            break;
                        }
                    }
                }

                nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord);

                return nielsenMarketList;
            }
            public static NielsenMarket[] GetAvailableNielsenMarketList(Personnel personnel)
            {
                CMM.Market[] marketList = GetAvailableMarketList(personnel);
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListFromCMMMarketList(marketList, false);
            
                return nielsenMarketList;
            }

            public static CMM.Market[] GetAvailableMarketList(Personnel personnel)
            {
                CMM.Market[] cmmMarketList = CMM.Market.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                //figure out which Markets are CMM Markets
                #region
                for (int counter = 0; counter < cmmMarketList.Length; counter++)
                {
                    CMM.Market cmmMarket = cmmMarketList[counter];
                    cmmMarket.ValidRecord = false;

                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                    if (nielsenMarket.IHeartMarket)
                    {
                        switch (nielsenMarket.NielsenPPMDiaryTypeID)
                        {
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                            case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                                cmmMarket.ValidRecord = true;
                                break;
                        }

                    }
                }
                cmmMarketList = Array.FindAll(cmmMarketList, x => x.ValidRecord);
                #endregion

                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(YourRatingsReport.CriticalMassMediaAppID);
                Market[] filteredMarketList = ConnectPermissions.FilterListBasedOnPermissionV2_WithApp(cmmMarketList, personnel, personnel.IHeartTrendReportAccess, personnel.IHeartTrendReportAllAccess, cmmApp);



                return filteredMarketList;
            }
            /*************************************************************************/


        }
    }
}
