using CMM.TallyService;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using GrapeCity.DataVisualization.Chart;
using Microsoft.Graph.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using static CMM.IACData;
using static CMM.TallyPPMWeeklyReports.Schema;
using static CMM.TallyReportData;

namespace CMM
{
    public class TallyReportData
    {
        public const int TALLLY_DATA_TYPE_MARKET = 1;
        public const int TALLLY_DATA_TYPE_OWNER = 2;
        public const int TALLLY_DATA_TYPE_FORMAT = 3;
        public const int TALLLY_DATA_TYPE_STATION = 4;


        //set the data sets
        public TallyReportData.DataSet[] DataSetList = null;

        //the variable to store the expanded data
        public TallyReportData.FinalData[] FinalDataList = null;

        public TallyReportData()
        {

        }

        public static FinalData GetDifferenceValues1(CMM.TallyReportData.FinalData currentData, CMM.TallyReportData.FinalData previousData)
        {

            //compute the difference
            double compare1Value = previousData.Value;
            double compare2Value = currentData.Value;



            double compareDiff = compare2Value - compare1Value;

            double comparePerc = Functions.cmm_divide(compareDiff, compare1Value);

            if (compare1Value == 0)
            {
                comparePerc = 0;
            }

            if (double.IsNaN(compare1Value) || (double.IsNaN(compare2Value)))
            {
                comparePerc = 0;
                compareDiff = 0;
            }

            if ((compare1Value != -1) && (compare2Value != -1))
            {
                currentData.DifferencePercentage = comparePerc;
                currentData.DifferenceValue = compareDiff;
                currentData.CalculatedDifferenceValue = true;

                int rankChange = GetDifferenceRankValue(previousData.MarketRank, currentData.MarketRank);
                currentData.CompareDifferenceValueMarketRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.ReportRank, currentData.ReportRank);
                currentData.CompareDifferenceValueReportRankChange = rankChange;

                //dion_delete                rankChange = GetDifferenceRankValue(previousData.CompleteReportAllStationsRank, currentData.CompleteReportAllStationsRank);
                //dion_delete                currentData.CompleteReportDifferenceAllStationsValueRankChange = rankChange;

                //dion_delete                rankChange = GetDifferenceRankValue(previousData.CompleteReportVisibleStationsRank, currentData.CompleteReportVisibleStationsRank);
                //dion_delete                currentData.CompleteReportDifferenceVisibleStationsValueRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.GroupByAllStationsRank, currentData.GroupByAllStationsRank);
                currentData.GroupByDifferenceAllStationsValueRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.GroupByVisibleStationsRank, currentData.GroupByVisibleStationsRank);
                currentData.GroupByDifferenceVisibleStationsValueRankChange = rankChange;


            }

            if ((compare1Value == -1) || (compare2Value == -1))
            {
                currentData.DifferencePercentage = -999999;
                currentData.DifferenceValue = -999999;
                currentData.CalculatedDifferenceValue = false;
                currentData.CompareDifferenceValueMarketRankChange = 999999;
                currentData.CompareDifferenceValueReportRankChange = 999999;

                currentData.GroupByDifferenceAllStationsValueRankChange = 999999;
                currentData.GroupByDifferenceVisibleStationsValueRankChange = 999999;

            }
            return currentData;
        }

        public static FinalData GetSummaryDifferenceValues(CMM.TallyReportData.FinalData currentData, CMM.TallyReportData.FinalData previousData)
        {

            //compute the difference
            double compare1Value = previousData.SummaryTotalValue;
            double compare2Value = currentData.SummaryTotalValue;

            double compareDiff = compare2Value - compare1Value;

            double comparePerc = Functions.cmm_divide(compareDiff, compare1Value);

            if (compare1Value == 0)
            {
                comparePerc = 0;
            }

            if (double.IsNaN(compare1Value) || (double.IsNaN(compare2Value)))
            {
                comparePerc = 0;
                compareDiff = 0;
            }

            if ((compare1Value != -1) && (compare2Value != -1))
            {
                currentData.DifferencePercentage = comparePerc;
                currentData.DifferenceValue = compareDiff;
                currentData.CalculatedDifferenceValue = true;

                int rankChange = GetDifferenceRankValue(previousData.MarketRank, currentData.MarketRank);
                currentData.CompareDifferenceValueMarketRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.MarketRank, currentData.MarketRank);
                currentData.CompareDifferenceValueReportRankChange = rankChange;

                //dion_delete                rankChange = GetDifferenceRankValue(previousData.CompleteReportAllStationsRank, currentData.CompleteReportAllStationsRank);
                //dion_delete                currentData.CompleteReportDifferenceAllStationsValueRankChange = rankChange;

                //dion_delete                rankChange = GetDifferenceRankValue(previousData.CompleteReportVisibleStationsRank, currentData.CompleteReportVisibleStationsRank);
                //dion_delete                currentData.CompleteReportDifferenceVisibleStationsValueRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.GroupByAllStationsRank, currentData.GroupByAllStationsRank);
                currentData.GroupByDifferenceAllStationsValueRankChange = rankChange;

                rankChange = GetDifferenceRankValue(previousData.GroupByVisibleStationsRank, currentData.GroupByVisibleStationsRank);
                currentData.GroupByDifferenceVisibleStationsValueRankChange = rankChange;


            }

            return currentData;
        }

        public static int GetDifferenceRankValue(int rank1, int rank2)
        {
            int rankChange = 0;
            rankChange = rank1 - rank2;
            return rankChange;
        }
        public static void GetDifferenceValuesAvgSummary(CMM.TallyReportData.FinalData currentData, CMM.TallyReportData.FinalData previousData)
        {

            //compute the difference
            double compare1Value = previousData.SummaryAvgValue;
            double compare2Value = currentData.SummaryAvgValue;

            int compare1Rank = previousData.SummaryAvgRank;
            int compare2Rank = currentData.SummaryAvgRank;

            double compareDiff = compare2Value - compare1Value;
            int compareDiffRank = compare1Rank - compare2Rank;

            double comparePerc = Functions.cmm_divide(compareDiff, compare1Value);

            if (compare1Value == 0)
            {
                comparePerc = 0;
            }

            if (double.IsNaN(compare1Value) || (double.IsNaN(compare2Value)))
            {
                comparePerc = 0;
                compareDiff = 0;
            }

            if ((compare1Value != -1) && (compare2Value != -1))
            {

                currentData.DifferenceAvgPercentage = comparePerc;

                currentData.DifferenceAvgValue = compareDiff;

                currentData.DifferenceAvgRank = compareDiffRank;
            }
        }

        public static void GetDifferenceValuesTotalSummary(CMM.TallyReportData.FinalData currentData, CMM.TallyReportData.FinalData previousData)
        {

            //compute the difference
            double compare1Value = previousData.SummaryTotalValue;
            double compare2Value = currentData.SummaryTotalValue;

            int compare1Rank = previousData.SummaryTotalRank;
            int compare2Rank = currentData.SummaryTotalRank;

            double compareDiff = compare2Value - compare1Value;
            int compareDiffRank = compare1Rank - compare2Rank;

            double comparePerc = Functions.cmm_divide(compareDiff, compare1Value);

            if (compare1Value == 0)
            {
                comparePerc = 0;
            }

            if (double.IsNaN(compare1Value) || (double.IsNaN(compare2Value)))
            {
                comparePerc = 0;
                compareDiff = 0;
            }

            if ((compare1Value != -1) && (compare2Value != -1))
            {

                currentData.DifferenceTotalPercentage = comparePerc;

                currentData.DifferenceTotalValue = compareDiff;

                currentData.DifferenceTotalRank = compareDiffRank;
            }
        }


        public static void ExpandData(TallyReport tallyReport, TallyReportGroup tallyReportGroup)
        {
            //iniitalize final data counter (so we have unique value for each record)
            int finalDataCounter = -1;
            CMM.NielsenStation[] dataTallyStationList = null;
            int totalFinalDataRecords = 0;
            string writeProcessingMessage = "";

            //get the complete list of all tally regardless of markets
            writeProcessingMessage = "------ Loading Full Nielsen Station List";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            CMM.NielsenStation[] fullTallyStationList = CMM.NielsenStation.List();
            fullTallyStationList = CMM.NielsenStation.ResetValidRecord(fullTallyStationList, false);

            //for easier reference set variabvle to the FinalTallyStationList
            //make sure everything is set to ValidRecord = False
            dataTallyStationList = tallyReportGroup.FinalStationList;
            dataTallyStationList = CMM.NielsenStation.ResetValidRecord(dataTallyStationList, false);

            //first we want to get rid of the bad data
            //so loop through each data set and it's estimate results
            //we only want stations that we actually have data for
            writeProcessingMessage = "------ Getting Rid of Bad Data";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            for (int dataSetCounter = 0; dataSetCounter < tallyReport.UniqueBookDataSets.Length; dataSetCounter++)
            {
                CMM.TallyBookDataUniqueSet uniqueDataSet = tallyReport.UniqueBookDataSets[dataSetCounter];

                TallyEstimate tallyEstimate = uniqueDataSet.TallyEstimateResults;

                //loop through each station estimate record
                for (int estimateCounter = 0; estimateCounter < tallyEstimate.StationEstimateList.Length; estimateCounter++)
                {
                    //quick reference to the estimate
                    CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[estimateCounter];
                    stationEstimate.ValidRecord = false;

                   
                    //now loop through the Tally Station list and see if we find that station
                    for (int counter = 0; counter < dataTallyStationList.Length; counter++)
                    {
                        //quick reference to Tally Station
                        CMM.NielsenStation nielsenStation = dataTallyStationList[counter];

                        
                        //match up NielsendStationID and if so, mark the station Valid
                        if (nielsenStation.InternalNielsenStationID == stationEstimate.InternalNielsenStationID)
                        {
                            nielsenStation.ValidRecord = true;
                            stationEstimate.ValidRecord = true;

                            //6.26.26
                            //if the station is Home To Metro, then make sure it's THAT MARKETs METRO
                            #region
                            if (nielsenStation.HomeToMetro)
                            {
                                //if not, then it's not a valid record
                                if (nielsenStation.NielsenMarketID != stationEstimate.NielsenMarketID)
                                {
                                    nielsenStation.ValidRecord = false;
                                    stationEstimate.ValidRecord = false;
                                }
                            }
                            else
                            { 
                                //if it's not HOME TO METRO and the markets' don't match
                                //it's not a valid station
                                if (nielsenStation.NielsenMarketID != stationEstimate.NielsenMarketID)
                                {
                                    nielsenStation.ValidRecord = false;
                                    stationEstimate.ValidRecord = false;
                                }
                            }
                            #endregion

                            break;
                        }

                    }

                    for (int counter = 0; counter < fullTallyStationList.Length; counter++)
                    {
                        //quick reference to Tally Station
                        CMM.NielsenStation nielsenStation = fullTallyStationList[counter];

                        //match up NielsendStationID and if so, mark the station Valid
                        if (nielsenStation.InternalNielsenStationID == stationEstimate.InternalNielsenStationID)
                        {
                            nielsenStation.ValidRecord = true;
                            stationEstimate.ValidRecord = true;

                            //6.26.26
                            //6.26.26
                            //if the station is Home To Metro, then make sure it's THAT MARKETs METRO
                            #region
                            if (nielsenStation.HomeToMetro)
                            {
                                //if not, then it's not a valid record
                                if (nielsenStation.NielsenMarketID != stationEstimate.NielsenMarketID)
                                {
                                    nielsenStation.ValidRecord = false;
                                    stationEstimate.ValidRecord = false;
                                }
                            }
                            else
                            {
                                //if it's not HOME TO METRO and the markets' don't match
                                //it's not a valid station
                                if (nielsenStation.NielsenMarketID != stationEstimate.NielsenMarketID)
                                {
                                    nielsenStation.ValidRecord = false;
                                    stationEstimate.ValidRecord = false;
                                }
                            }
                            #endregion
                            break;
                        }
                    }
                }
            }

            //get only the Valid Stations
            writeProcessingMessage = "------ Filter out invalid stations";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);

            dataTallyStationList = Array.FindAll(dataTallyStationList, x => x.ValidRecord == true);
            fullTallyStationList = Array.FindAll(fullTallyStationList, x => x.ValidRecord == true);

            if (tallyReportGroup.HideRemoveFromAnalysisStations)
            {
                dataTallyStationList = Array.FindAll(dataTallyStationList, x => x.RemoveFromAnalysis == false);
            }

            //reapply the FinalStation List with the filterd out list
            tallyReportGroup.FinalStationList = dataTallyStationList;

            //loop through all the data set/estimates and get the total number of final records we need
            writeProcessingMessage = "------ Compute total number of data records needed";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            for (int dataSetCounter = 0; dataSetCounter < tallyReport.UniqueBookDataSets.Length; dataSetCounter++)
            {
                TallyBookDataUniqueSet tallyBookDataUniqueSet = tallyReport.UniqueBookDataSets[dataSetCounter];
                tallyBookDataUniqueSet.ValidRecord = false;
            }

            for (int dataSetCounter = 0; dataSetCounter < tallyReportGroup.ReportData.DataSetList.Length; dataSetCounter++)
            {

                DataSet reportDataSet = tallyReportGroup.ReportData.DataSetList[dataSetCounter];


                TallyBookDataUniqueSet findUniqueSet = new TallyBookDataUniqueSet();
                findUniqueSet.NielsenMarketID = reportDataSet.NielsenMarketID;
                if (reportDataSet.NielsenCalendar.NielsenCalendarID != 0)
                {
                    findUniqueSet.NielsenCalendarID = reportDataSet.NielsenCalendar.NielsenCalendarID;
                }
                else
                {
                    if (reportDataSet.BookQuarter > 0)
                    {
                        int tempNielsenCalendarID = (reportDataSet.BookYear * 10) + reportDataSet.BookQuarter;
                        findUniqueSet.NielsenCalendarID = tempNielsenCalendarID;
                    }
                }
                findUniqueSet.TallyDayPartStandardID = reportDataSet.TallyDayPartStandardID;
                findUniqueSet.TallyDemoStandardID = reportDataSet.TallyDemoStandardID;
                findUniqueSet.TallyEstimateDefinitionID = reportDataSet.TallyEstimateDefinitionID;
                findUniqueSet.BookQuarter = reportDataSet.BookQuarter;
                findUniqueSet.BookYear = reportDataSet.BookYear;

                TallyBookDataUniqueSet tallyBookDataUniqueSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.UniqueBookDataSets, findUniqueSet);
                if (tallyBookDataUniqueSet.NielsenCalendarID > 0)
                {
                    tallyBookDataUniqueSet.ValidRecord = true;
                    totalFinalDataRecords += tallyBookDataUniqueSet.TallyEstimateResults.StationEstimateList.Length;
                }
            }

            TallyBookDataUniqueSet[] filteredBookDataSet = Array.FindAll(tallyReport.UniqueBookDataSets, x => x.ValidRecord == true);

            //initialize a final data list with total number of records needed
            writeProcessingMessage = "------ Total Number of data records " + totalFinalDataRecords;
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            tallyReportGroup.ReportData.FinalDataList = new FinalData[500000];

            //for each of the those records, initilailze a counter and ValidRecord= false
            writeProcessingMessage = "------ Initialize those records";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            FinalData.InitializeArray(tallyReportGroup.ReportData.FinalDataList, false);

            writeProcessingMessage = "------ Set Unmique ID (used for ranking)";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            FinalData.SetUniqueID(tallyReportGroup.ReportData.FinalDataList);

            //again, loop through all the dataset/estimates
            writeProcessingMessage = "------ Loop through datasets and expand the data";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);

            CMM.Market[] tempCMMMarketList = CMM.Market.List();

            for (int dataSetCounter = 0; dataSetCounter < filteredBookDataSet.Length; dataSetCounter++)
            {
                //quick references
                TallyBookDataUniqueSet uniqueDataSet = filteredBookDataSet[dataSetCounter];
                TallyEstimate tallyEstimate = uniqueDataSet.TallyEstimateResults;

                //loop through each station estimate for the data set
                for (int stationCounter = 0; stationCounter < uniqueDataSet.TallyEstimateResults.StationEstimateList.Length; stationCounter++)
                {
                    //quick reference
                    CMM.TallyEstimate.StationEstimate stationEstimate = uniqueDataSet.TallyEstimateResults.StationEstimateList[stationCounter];

                    //increment the counter (starts with  -1)
                    finalDataCounter++;

                    //get reference to the final data record (that was initilaized above)
                    if (finalDataCounter >= tallyReportGroup.ReportData.FinalDataList.Length)
                    {
                        Array.Resize(ref tallyReportGroup.ReportData.FinalDataList, tallyReportGroup.ReportData.FinalDataList.Length + 1);
                    }
                    TallyReportData.FinalData finalData = tallyReportGroup.ReportData.FinalDataList[finalDataCounter];

                    finalData.DataType = TALLLY_DATA_TYPE_STATION;


                    //set all the values of finalData based on 
                    CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(tempCMMMarketList, uniqueDataSet.NielsenMarketID);
                    finalData.CMMMarketID = cmmMarket.MarketID;
                    finalData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID;
                    finalData.Value = stationEstimate.Value;
                    finalData.TextValue = stationEstimate.TextValue;
                    finalData.TallyDemoStandardID = uniqueDataSet.TallyDemoStandardID;
                    finalData.TallyDayPartStandardID = uniqueDataSet.TallyDayPartStandardID;
                    finalData.TallyEstimateDefinitionID = uniqueDataSet.TallyEstimateDefinitionID;
                    finalData.BookWeek = tallyEstimate.BookWeek;
                    if (uniqueDataSet.NielsenCalendar.NielsenCalendarID > 0)
                    {
                        finalData.BookName = uniqueDataSet.NielsenCalendar.WriteCalendarDate();
                        finalData.NielsenCalendarID = uniqueDataSet.NielsenCalendar.NielsenCalendarID;
                    }
                    else
                    {
                        finalData.BookName = "Q" + uniqueDataSet.BookQuarter + "." + uniqueDataSet.BookYear;
                        finalData.NielsenCalendarID = uniqueDataSet.NielsenCalendarID;
                    }
                    finalData.ValidRecord = true;
                    finalData.ValidStation = true;

                    if (finalData.InternalNielsenStationID == 16644)
                    {
                        Console.WriteLine("dionx -");
                    }
                    //If we want to hide the station from analysis, and it's one of those...remove from analysi
                    CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(fullTallyStationList, finalData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID);
                    if ((nielsenStation.RemoveFromAnalysis) && (tallyReportGroup.HideRemoveFromAnalysisStations) || (nielsenStation.NielsenStationID == 0))
                    {
                        finalData.ValidRecord = false;
                    }



                    //then let's see if it's a ReportValidStation, but being a station in the Data Tally STation List
                    nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(dataTallyStationList, finalData.InternalNielsenStationID = stationEstimate.InternalNielsenStationID);
                    if (nielsenStation.InternalNielsenStationID == 0)
                    {
                        finalData.ValidStation = false;
                    }
                }
            }

            for (int dataSetCounter = 0; dataSetCounter < filteredBookDataSet.Length; dataSetCounter++)
            {
                //quick references
                TallyBookDataUniqueSet uniqueDataSet = filteredBookDataSet[dataSetCounter];
                TallyEstimate tallyEstimate = uniqueDataSet.TallyEstimateResults;

                if (tallyEstimate.TotalEstimateList.Length > 0)
                {

                    //loop through each station estimate for the data set
                    for (int stationCounter = 0; stationCounter < uniqueDataSet.TallyEstimateResults.TotalEstimateList.Length; stationCounter++)
                    {
                        //quick reference
                        CMM.TallyEstimate.TotalEstimate totalEstimate = uniqueDataSet.TallyEstimateResults.TotalEstimateList[stationCounter];

                        //increment the counter (starts with  -1)
                        finalDataCounter++;

                        //get reference to the final data record (that was initilaized above)
                        TallyReportData.FinalData finalData = tallyReportGroup.ReportData.FinalDataList[finalDataCounter];



                        //set all the values of finalData based on 
                        CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(tempCMMMarketList, uniqueDataSet.NielsenMarketID);
                        finalData.CMMMarketID = cmmMarket.MarketID;
                        finalData.Value = totalEstimate.Value;
                        finalData.TextValue = totalEstimate.TextValue;
                        finalData.TallyDemoStandardID = uniqueDataSet.TallyDemoStandardID;
                        finalData.TallyDayPartStandardID = uniqueDataSet.TallyDayPartStandardID;
                        finalData.TallyEstimateDefinitionID = uniqueDataSet.TallyEstimateDefinitionID;
                        finalData.BookWeek = tallyEstimate.BookWeek;
                        if (uniqueDataSet.NielsenCalendar.NielsenCalendarID > 0)
                        {
                            finalData.BookName = uniqueDataSet.NielsenCalendar.WriteCalendarDate();
                            finalData.NielsenCalendarID = uniqueDataSet.NielsenCalendar.NielsenCalendarID;
                        }
                        else
                        {
                            finalData.BookName = "Q" + uniqueDataSet.BookQuarter + "." + uniqueDataSet.BookYear;
                            finalData.NielsenCalendarID = uniqueDataSet.NielsenCalendarID;
                        }
                        finalData.ValidRecord = true;
                        finalData.ValidStation = true;

                    }
                }
            }



            //keep only the good records.  In thoery they all should be good, but just in case
            writeProcessingMessage = "------ Remove invalid records";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            tallyReportGroup.ReportData.FinalDataList = Array.FindAll(tallyReportGroup.ReportData.FinalDataList, x => x.ValidRecord == true);

            //Load the Owner, Format, Market list, and then tag the final information for tally stations
            //this will also return only the markets, formats we want
            writeProcessingMessage = "------ Load CMM Format, Owner, and Market data";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            CMM.Format[] cmmFormatList = CMM.Format.List();
            CMM.Market[] cmmMarketList = tallyReportGroup.FinalMarketList;
            CMM.Owner[] cmmOwnerList = CMM.Owner.List();

            writeProcessingMessage = "------ Update Station Information For Station Group 1";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            CMM.NielsenStation.LoadCMMStationInformationFinal(tallyReportGroup, tallyReportGroup.FinalStationList, ref cmmMarketList, ref cmmOwnerList, ref cmmFormatList);

            writeProcessingMessage = "------ Update Station Information For Station Group 2";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            CMM.NielsenStation.LoadCMMStationInformationFinal(tallyReportGroup, fullTallyStationList, ref cmmMarketList, ref cmmOwnerList, ref cmmFormatList);

            //with the remaining Market/Owner/Format, set them to the report group
            tallyReportGroup.FinalMarketList = cmmMarketList;
            tallyReportGroup.FinalOwnerList = cmmOwnerList;
            tallyReportGroup.FinalFormatList = cmmFormatList;

            //and make sure Market/Owner/Format are sorted
            writeProcessingMessage = "------ Sort Market, Owner, and Format List";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            Array.Sort(tallyReportGroup.FinalMarketList, delegate (CMM.Market x, CMM.Market y) { return x.MarketName.CompareTo(y.MarketName); });
            Array.Sort(tallyReportGroup.FinalOwnerList, delegate (CMM.Owner x, CMM.Owner y) { return x.OwnerName.CompareTo(y.OwnerName); });
            Array.Sort(tallyReportGroup.FinalFormatList, delegate (CMM.Format x, CMM.Format y) { return x.FormatName.CompareTo(y.FormatName); });

            //loop through all the final data and set the remaining variables
            writeProcessingMessage = "------ Set the remaining variables for all the data";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            for (int dataCounter = 0; dataCounter < tallyReportGroup.ReportData.FinalDataList.Length; dataCounter++)
            {
                CMM.TallyReportData.FinalData finalData = tallyReportGroup.ReportData.FinalDataList[dataCounter];

                if (finalData.InternalNielsenStationID > 0)
                {
                    CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, finalData.InternalNielsenStationID);

                    if (nielsenStation.CMMStation != null)
                    {
                        CMM.Station cmmStation = nielsenStation.CMMStation;

                        if (cmmStation.StationID > 0)
                        {
                            CMM.Owner cmmOwner = cmmStation.OwnerInformation;
                            finalData.CMMOwnerID = cmmOwner.OwnerID;

                            CMM.Format cmmFormat = cmmStation.FormatInformation;
                            finalData.CMMFormatID = cmmFormat.FormatID;

                            CMM.Market cmmMarket = cmmStation.MarketInformation;
                            finalData.CMMMarketID = cmmMarket.MarketID;
                            finalData.NielsenMarketID = cmmMarket.NielsenMarketID;

                            if (cmmStation.OwnerID == Globals.OWNER_IHEARTMEDIA)
                            {
                                finalData.IsIHeartMedia = true;
                            }
                        }
                        else
                        {
                            finalData.CMMOwnerID = 0;
                            finalData.CMMFormatID = 0;
                            CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, finalData.CMMMarketID);
                            nielsenStation.CMMMarket = cmmMarket;
                        }
                    }
                }

                if (finalData.IsTotal)
                {

                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, finalData.CMMMarketID);
                    finalData.CMMMarketID = cmmMarket.MarketID;

                }
            }

            CMM.NielsenCalendar[] filterNielsenCalendarList = CMM.NielsenCalendar.ListDescendingWeekDescending();

            writeProcessingMessage = "------ Get unique list of book names";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);
            for (int calendarCounter = 0; calendarCounter < filterNielsenCalendarList.Length; calendarCounter++)
            {
                CMM.NielsenCalendar nielsenCalendar = filterNielsenCalendarList[calendarCounter];
                nielsenCalendar.ValidRecord = false;

                for (int dataCounter = 0; dataCounter < tallyReportGroup.ReportData.DataSetList.Length; dataCounter++)
                {
                    CMM.TallyReportData.DataSet dataSet = tallyReportGroup.ReportData.DataSetList[dataCounter];

                    if (nielsenCalendar.NielsenCalendarID == dataSet.NielsenCalendar.NielsenCalendarID)
                    {
                        nielsenCalendar.ValidRecord = true;
                    }
                }
            }
            filterNielsenCalendarList = Array.FindAll(filterNielsenCalendarList, x => x.ValidRecord == true);

            writeProcessingMessage = "------ Finalize unique book names";
            tallyReport.UpdateProcessingLog(writeProcessingMessage);

            int totalOptions = filterNielsenCalendarList.Length * tallyReportGroup.DemoList.Length * tallyReportGroup.DayPartList.Length * tallyReportGroup.EstimateList.Length;
            int currentOption = 0;
            CMM.TallyEstimateDefinition[] estimateDefinitionList = CMM.TallyEstimateDefinition.List();

            for (int bookCounter = 0; bookCounter < filterNielsenCalendarList.Length; bookCounter++)
            {
                CMM.NielsenCalendar nielsenCalendar = filterNielsenCalendarList[bookCounter];

                
                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                {
                    CMM.TallyReportGroupDemo groupDemo = tallyReportGroup.DemoList[demoCounter];

                    for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                    {
                        CMM.TallyReportGroupDayPart groupDaypart = tallyReportGroup.DayPartList[dayPartCounter];

                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            currentOption++;
                            bool modValue = false;

                            CMM.TallyReportGroupEstimate groupEstimate = tallyReportGroup.EstimateList[estimateCounter];


                            //now filter out the data
                            TallyReportData.FinalData[] filteredFinalData = tallyReportGroup.ReportData.FinalDataList;
                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDemoStandardID == groupDemo.TallyDemoStandardID);
                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDayPartStandardID == groupDaypart.TallyDayPartStandardID);
                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyEstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID);

                            CMM.TallyEstimateDefinition tallyEstimateDefinition = CMM.TallyEstimateDefinition.Find(estimateDefinitionList, groupEstimate.TallyEstimateDefinitionID);
                            if (!tallyEstimateDefinition.TotalRecord)
                            {
                                filteredFinalData = Array.FindAll(filteredFinalData, x => x.InternalNielsenStationID > 0);
                            }
                            

                            //let's do a dupecheck
                            #region
                            for (int mainCounter = 0; mainCounter < filteredFinalData.Length; mainCounter++)
                            {
                                TallyReportData.FinalData finalData = filteredFinalData[mainCounter];

                                if (finalData.DupeCheckValue == 0)
                                {

                                    int dupeCounter = 0;
                                    for (int childCounter = 0; childCounter < filteredFinalData.Length; childCounter++)
                                    {
                                        TallyReportData.FinalData childFinalData = filteredFinalData[childCounter];

                                        if (childFinalData.InternalNielsenStationID == finalData.InternalNielsenStationID)
                                        {

                                            dupeCounter++;

                                            childFinalData.DupeCheckValue = dupeCounter;
                                        }

                                    }
                                }
                            }
                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.DupeCheckValue == 1);
                            #endregion

                            //if we have a group by
                            if (tallyReportGroup.GroupByOption != TallyReport.GROUP_BY_NONE)
                            {
                                if (modValue)
                                {
                                    writeProcessingMessage = "------ Processing Group By Options";
                                    tallyReport.UpdateProcessingLog(writeProcessingMessage);
                                }

                                switch (tallyReportGroup.GroupByOption)
                                {
                                    case TallyReport.GROUP_BY_MARKET:
                                        for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                        {
                                            CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];


                                            filteredFinalData = tallyReportGroup.ReportData.FinalDataList;
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDemoStandardID == groupDemo.TallyDemoStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDayPartStandardID == groupDaypart.TallyDayPartStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyEstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.CMMMarketID == cmmMarket.MarketID);

                                            //now set rank
                                            FinalData.SetRankGroupByAllStations(tallyReportGroup, filteredFinalData);
                                            FinalData.SetRankGroupByVisibleStations(tallyReportGroup, filteredFinalData);
                                        }
                                        break;
                                    case TallyReport.GROUP_BY_OWNER:
                                        for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                        {
                                            CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];


                                            filteredFinalData = tallyReportGroup.ReportData.FinalDataList;
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDemoStandardID == groupDemo.TallyDemoStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDayPartStandardID == groupDaypart.TallyDayPartStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyEstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.CMMOwnerID == cmmOwner.OwnerID);

                                            //now set rank
                                            FinalData.SetRankGroupByAllStations(tallyReportGroup, filteredFinalData);
                                            FinalData.SetRankGroupByVisibleStations(tallyReportGroup, filteredFinalData);

                                        }
                                        break;
                                    case TallyReport.GROUP_BY_OWNER_IHEART:
                                        for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                        {
                                            CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];


                                            filteredFinalData = tallyReportGroup.ReportData.FinalDataList;
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDemoStandardID == groupDemo.TallyDemoStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDayPartStandardID == groupDaypart.TallyDayPartStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyEstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.CMMOwnerID == cmmOwner.OwnerID);

                                            //now set rank
                                            FinalData.SetRankGroupByAllStations(tallyReportGroup, filteredFinalData);
                                            FinalData.SetRankGroupByVisibleStations(tallyReportGroup, filteredFinalData);

                                        }
                                        break;
                                    case TallyReport.GROUP_BY_FORMAT:
                                        for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                        {
                                            CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[formatCounter];


                                            filteredFinalData = tallyReportGroup.ReportData.FinalDataList;
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDemoStandardID == groupDemo.TallyDemoStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyDayPartStandardID == groupDaypart.TallyDayPartStandardID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.TallyEstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID);
                                            filteredFinalData = Array.FindAll(filteredFinalData, x => x.CMMFormatID == cmmFormat.FormatID);

                                            //now set rank
                                            FinalData.SetRankGroupByAllStations(tallyReportGroup, filteredFinalData);
                                            FinalData.SetRankGroupByVisibleStations(tallyReportGroup, filteredFinalData);

                                        }
                                        break;
                                }
                            }

                        }
                    }

                }
            }

            /*************************************************************/
            //Average Data Data
            /*************************************************************/
            ExpandAverageData(tallyReport, tallyReportGroup, fullTallyStationList);

            /*************************************************************/
            //Summary Data
            /*************************************************************/
            ExpandSummaryData(tallyReport, tallyReportGroup);

            /*************************************************************/
            //Expand Compare DAta
            /*************************************************************/
            ExpandCompareData(tallyReport, tallyReportGroup, fullTallyStationList);

        }

        public static void ExpandSummaryData(TallyReport tallyReport, TallyReportGroup tallyReportGroup)
        {
            string writeProcessingMessage = "";
            CMM.Market[] cmmMarketList = tallyReportGroup.FinalMarketList;
            CMM.Owner[] cmmOwnerList = tallyReportGroup.FinalOwnerList;
            CMM.Format[] cmmFormatList = tallyReportGroup.FinalFormatList;

            if (tallyReportGroup.SummaryByOption == TallyReport.SUMMARY_BY_NONE)
            {
                return;
            }

            Console.WriteLine("--------SUMMARY DATA");
               
            try
            {
                writeProcessingMessage = "Processing Summary Data";
                tallyReport.UpdateProcessingLog(writeProcessingMessage);

                /*************************************************************/
                //creat reference to Tally Server
                /*************************************************************/
                Tally.WebService webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);

                /*************************************************************/
                //get master market list
                /*************************************************************/
                CMM.Market[] marketList = CMM.Market.List();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

                for (int bookGroupCounter = 0; bookGroupCounter < tallyReportGroup.BookDataList.Length; bookGroupCounter++)
                {
                    TallyReportGroupBook reportGroupBook = tallyReportGroup.BookDataList[bookGroupCounter];
                    Console.WriteLine("Report Book Group: " + (bookGroupCounter + 1) + " of " + tallyReportGroup.BookDataList.Length);
                    
                    /*************************************************************/
                    //for each book, get a new sset a temporary array and initialize it so that ValidRecord = false
                    /*************************************************************/
                    FinalData[] finalSummaryDataList = new FinalData[500000];
                    finalSummaryDataList = FinalData.InitializeArray(finalSummaryDataList, false);
                    int finalSummaryDataIndex = -1; //used for the array

                    /*************************************************************/
                    //Based on summary type create a UNIQUE RECORD for each
                    /*************************************************************/
                    for (int marketCounter = 0; marketCounter < cmmMarketList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = cmmMarketList[marketCounter];
                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);
                       
                        for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                        {                            
                            TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                            for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                            {
                                TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];

                                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                {
                                    TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];

                                    for (int tempBookCounter = 0; tempBookCounter < reportGroupBook.NielsenCalenderList.Length; tempBookCounter++)
                                    {
                                        CMM.NielsenCalendar nielsenCalendar = reportGroupBook.NielsenCalenderList[tempBookCounter];

                                        switch (tallyReportGroup.SummaryByOption)
                                        {
                                            case TallyReport.SUMMARY_BY_FORMAT:
                                                #region
                                                for (int formatCounter = 0; formatCounter < cmmFormatList.Length; formatCounter++)
                                                {
                                                    int cmmFormatID = cmmFormatList[formatCounter].FormatID;

                                                    CMM.TallyBookDataUniqueSet addUniqueSet = new TallyBookDataUniqueSet();
                                                    addUniqueSet.SummaryData = true;
                                                    addUniqueSet.SummaryFormatID = cmmFormatID;
                                                    addUniqueSet.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                    addUniqueSet.TallyEstimateDefinitionID = estimate.TallyEstimateDefinitionID;
                                                    addUniqueSet.TallyDemoStandardID = demo.TallyDemoStandardID;


                                                    addUniqueSet.NielsenMarketID = nielsenMarket.NielsenMarketID;
                                                    addUniqueSet.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                                    addUniqueSet.BookWeek = 99;

                                                    CMM.TallyBookDataUniqueSet findDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.SummaryUniqueBookDataSets, addUniqueSet);
                                                    if (findDataSet.NielsenMarketID == 0)
                                                    {
                                                        tallyReport.SummaryUniqueBookDataSets = CMM.TallyBookDataUniqueSet.Add(tallyReport.SummaryUniqueBookDataSets, addUniqueSet);
                                                    }

                                                    finalSummaryDataIndex++;
                                                    finalSummaryDataList[finalSummaryDataIndex] = new FinalData();
                                                    finalSummaryDataList[finalSummaryDataIndex].CMMFormatID = cmmFormatID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyEstimateDefinitionID = estimate.TallyEstimateDefinitionID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyDemoStandardID = demo.TallyDemoStandardID;
                                                    finalSummaryDataList[finalSummaryDataIndex].CMMMarketID = cmmMarket.MarketID;
                                                    finalSummaryDataList[finalSummaryDataIndex].ValidRecord = true;
                                                    finalSummaryDataList[finalSummaryDataIndex].NielsenMarketID = nielsenMarket.NielsenMarketID;
                                                    finalSummaryDataList[finalSummaryDataIndex].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                                }
                                                break;
                                            #endregion
                                            case TallyReport.SUMMARY_BY_OWNER:
                                                #region
                                                for (int ownerCounter = 0; ownerCounter < cmmOwnerList.Length; ownerCounter++)
                                                {
                                                    int cmmOwnerID = cmmOwnerList[ownerCounter].OwnerID;

                                                    CMM.TallyBookDataUniqueSet addUniqueSet = new TallyBookDataUniqueSet();
                                                    addUniqueSet.SummaryData = true;
                                                    addUniqueSet.SummaryOwnerID = cmmOwnerID;
                                                    addUniqueSet.TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                    addUniqueSet.TallyEstimateDefinitionID = estimate.TallyEstimateDefinitionID;
                                                    addUniqueSet.TallyDemoStandardID = demo.TallyDemoStandardID;
                                                    addUniqueSet.NielsenMarketID = nielsenMarket.NielsenMarketID;
                                                    addUniqueSet.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                                    addUniqueSet.BookWeek = 99;

                                                    CMM.TallyBookDataUniqueSet findDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.SummaryUniqueBookDataSets, addUniqueSet);
                                                    if (findDataSet.NielsenMarketID == 0)
                                                    {
                                                        tallyReport.SummaryUniqueBookDataSets = CMM.TallyBookDataUniqueSet.Add(tallyReport.SummaryUniqueBookDataSets, addUniqueSet);
                                                    }

                                                    finalSummaryDataIndex++;
                                                    finalSummaryDataList[finalSummaryDataIndex] = new FinalData();
                                                    finalSummaryDataList[finalSummaryDataIndex].CMMOwnerID = cmmOwnerID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyEstimateDefinitionID = estimate.TallyEstimateDefinitionID;
                                                    finalSummaryDataList[finalSummaryDataIndex].TallyDemoStandardID = demo.TallyDemoStandardID;
                                                    finalSummaryDataList[finalSummaryDataIndex].CMMMarketID = cmmMarket.MarketID;
                                                    finalSummaryDataList[finalSummaryDataIndex].ValidRecord = true;
                                                    finalSummaryDataList[finalSummaryDataIndex].NielsenMarketID = nielsenMarket.NielsenMarketID;
                                                    finalSummaryDataList[finalSummaryDataIndex].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                                }

                                                break;
                                                #endregion
                                        }
                                    }


                                }
                            }
                        }
                    }

                    /*************************************************************/
                    //filter out the good records
                    /*************************************************************/
                    finalSummaryDataList = Array.FindAll(finalSummaryDataList, x => x.ValidRecord == true);

                    /*************************************************************/
                    //Now that we have all the unique datasets, load the data
                    //directly from TALLY not the tables
                    /*************************************************************/
                    for (int counter = 0; counter < tallyReport.SummaryUniqueBookDataSets.Length; counter++)
                    {
                        /*************************************************************/
                        //get reference to the unique set
                        /*************************************************************/
                        CMM.TallyBookDataUniqueSet uniqueDataSet = tallyReport.SummaryUniqueBookDataSets[counter];

                        /*************************************************************/
                        //get the CMM Market
                        /*************************************************************/
                        CMM.Market cmmMarket = CMM.Market.FindByNielsenMarketID(marketList, uniqueDataSet.NielsenMarketID);

                        CMM.TallyBookSummaryData[] marketBookSummaryData = CMM.TallyBookSummaryData.GetDataByMarket(uniqueDataSet.NielsenMarketID);

                        /*************************************************************/
                        //if the data hasn't been loaded, then let's load it
                        /*************************************************************/
                        if (!uniqueDataSet.SuccessFullData)
                        {
                            Console.WriteLine("Loading Summary Data: " + (counter + 1) + " of " + tallyReport.SummaryUniqueBookDataSets.Length);

                            /*************************************************************/
                            //filter out the final data to get the stations that are 
                            /*************************************************************/
                            #region
                            FinalData[] filteredFinalDataList = Array.FindAll(tallyReportGroup.ReportData.FinalDataList, x => x.ValidRecord == true);
                            CMM.TallyBookSummaryData[] filterSummayBookData = Array.FindAll(marketBookSummaryData, x => x.NielsenCalendarID == uniqueDataSet.NielsenCalendarID);
                            filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.NielsenCalendarID == uniqueDataSet.NielsenCalendarID);

                            filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == uniqueDataSet.TallyDayPartStandardID);
                            filterSummayBookData = Array.FindAll(filterSummayBookData, x => x.TallyDayPartStandardID == uniqueDataSet.TallyDayPartStandardID);

                            filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == uniqueDataSet.TallyEstimateDefinitionID);
                            filterSummayBookData = Array.FindAll(filterSummayBookData, x => x.TallyEstimateDefinitionID == uniqueDataSet.TallyEstimateDefinitionID);

                            filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDemoStandardID == uniqueDataSet.TallyDemoStandardID);
                            filterSummayBookData = Array.FindAll(filterSummayBookData, x => x.TallyDemoStandardID == uniqueDataSet.TallyDemoStandardID);

                            filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMMarketID == cmmMarket.MarketID);

                            switch (tallyReportGroup.SummaryByOption)
                            {
                                case TallyReport.SUMMARY_BY_FORMAT:
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMFormatID == uniqueDataSet.SummaryFormatID);
                                    break;
                                case TallyReport.SUMMARY_BY_OWNER:
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMOwnerID == uniqueDataSet.SummaryOwnerID);
                                    filterSummayBookData = Array.FindAll(filterSummayBookData, x => x.CMMOwnerID == uniqueDataSet.SummaryOwnerID);
                                    break;
                            }
                            #endregion


                            /*************************************************************/
                            //initialize a new TallyData Setup
                            /*************************************************************/
                            #region
                            TallyData tallyData = new TallyData();

                            //alwasy Metror
                            tallyData.MetroSegmentOfAudience = true;

                            //set the ethnic values
                            //1=All
                            tallyData.TallyReportGroupEthnicID = 1;
                            tallyData.EthnicName = "All";

                            //set the demo values
                            tallyData.TallyDemoStandardID = uniqueDataSet.TallyDemoStandardID;

                            //set the estimate values
                            CMM.TallyEstimateDefinition tallyEstimateDefinition = new TallyEstimateDefinition(uniqueDataSet.TallyEstimateDefinitionID);
                            tallyData.EstimateType = tallyEstimateDefinition.EstimateDefinitionCode; // "aqh_share";

                            //set the day part values
                            tallyData.TallyDayPartStandardID = uniqueDataSet.TallyDayPartStandardID;

                            //get the Nielsen Calendar and the Tally Book that corresponds with it
                            CMM.NielsenCalendar nielsenCalender = new NielsenCalendar(uniqueDataSet.NielsenCalendarID);
                            CMM.TallyBook reportTallyBook = new CMM.TallyBook(uniqueDataSet.NielsenMarketID, nielsenCalender.BookMonth, nielsenCalender.BookYear); //dionx
                            tallyData.BookList = new TallyBook[1];
                            tallyData.BookList[0] = reportTallyBook;


                            //for summaries, it's always a full book
                            tallyData.MonthNum = reportTallyBook.Month;
                            tallyData.Year = reportTallyBook.Year;
                            tallyData.IsFullBook = true;
                            tallyData.NielsenMarketID = uniqueDataSet.NielsenMarketID;
                            tallyData.WeekNum = 0;

                            //let's add stations
                            tallyData.StationList = new station[filteredFinalDataList.Length];
                            for (int filterCounter = 0; filterCounter < filteredFinalDataList.Length; filterCounter++)
                            {
                                FinalData filteredFinalData = filteredFinalDataList[filterCounter];
                                tallyData.StationList[filterCounter] = new station();
                                tallyData.StationList[filterCounter].stationId = filteredFinalData.InternalNielsenStationID;
                            }

                            /*************************************************************/
                            //let's see if we have data
                            /*************************************************************/
                            bool validStationList = false;
                            if (filterSummayBookData.Length > 0)
                            {
                                validStationList = true;

                                string[] dataStationArray = Functions.Split(filterSummayBookData[0].NielsenStationIDList);

                                #region
                                for (int dataCounter = 0; dataCounter < dataStationArray.Length; dataCounter++)
                                {
                                    int tempNielsenStationID = Functions.cmm_cint(dataStationArray[dataCounter]);

                                    if (tempNielsenStationID > 0)
                                    {
                                        bool validStation = false;
                                        for (int filterStationCounter = 0; filterStationCounter < tallyData.StationList.Length; filterStationCounter++)
                                        {
                                            int filterNielsenStationID = Functions.cmm_cint(tallyData.StationList[filterStationCounter].stationId);

                                            if (filterNielsenStationID == tempNielsenStationID)
                                            {
                                                validStation = true;
                                                break;
                                            }
                                        }
                                        if (!validStation)
                                        {
                                            validStationList = false;
                                            break;
                                        }
                                    }
                                }
                                #endregion


                                #region

                                if (validStationList)
                                {
                                    for (int filterStationCounter = 0; filterStationCounter < tallyData.StationList.Length; filterStationCounter++)
                                    {
                                        int filterNielsenStationID = Functions.cmm_cint(tallyData.StationList[filterStationCounter].stationId);

                                        bool validStation = false;
                                        for (int dataCounter = 0; dataCounter < dataStationArray.Length; dataCounter++)
                                        {
                                            int tempNielsenStationID = Functions.cmm_cint(dataStationArray[dataCounter]);

                                            if (filterNielsenStationID == tempNielsenStationID)
                                            {
                                                validStation = true;
                                                break;
                                            }
                                        }

                                        if (!validStation)
                                        {
                                            validStationList = false;
                                            break;
                                        }

                                    }
                                }


                                #endregion

                            }
                            #endregion


                            /*************************************************************/
                            //get the results
                            /*************************************************************/
                            CMM.TallyEstimate tallyEstimate = new TallyEstimate();

                            if (validStationList)
                            {
                                tallyEstimate = tallyData.GetResultsSummaryFromTable(filterSummayBookData, uniqueDataSet.NielsenMarketID);
                                uniqueDataSet.TallyEstimateResults = tallyEstimate;
                                uniqueDataSet.SuccessFullData = true;
                            }
                            else
                            {
                                tallyEstimate = tallyData.GetResultsSummary(webService);


                                if (tallyEstimate.StationEstimateList.Length > 0)
                                {
                                    CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[0];
                                    uniqueDataSet.TallyEstimateResults = tallyEstimate;
                                    uniqueDataSet.SuccessFullData = true;


                                    string nielsenFieldList = "";

                                    for (int filterStationCounter = 0; filterStationCounter < tallyData.StationList.Length; filterStationCounter++)
                                    {
                                        int filterNielsenStationID = Functions.cmm_cint(tallyData.StationList[filterStationCounter].stationId);

                                        if (!string.IsNullOrEmpty(nielsenFieldList))
                                        {
                                            nielsenFieldList += ",";
                                        }
                                        nielsenFieldList += filterNielsenStationID;
                                    }

                                    CMM.TallyBookSummaryData addSummaryData = new TallyBookSummaryData();
                                    addSummaryData.NielsenMarketID = uniqueDataSet.NielsenMarketID;
                                    addSummaryData.NielsenCalendarID = uniqueDataSet.NielsenCalendarID;
                                    addSummaryData.CMMOwnerID = uniqueDataSet.SummaryOwnerID;
                                    addSummaryData.TallyEstimateDefinitionID = uniqueDataSet.TallyEstimateDefinitionID;
                                    addSummaryData.TallyDayPartStandardID = uniqueDataSet.TallyDayPartStandardID;
                                    addSummaryData.TallyDemoStandardID = uniqueDataSet.TallyDemoStandardID;
                                    addSummaryData.EstimateValue = stationEstimate.Value;
                                    addSummaryData.NielsenStationIDList = nielsenFieldList;
                                    addSummaryData.Add();

                                }
                                else
                                {
                                    Console.WriteLine("Error");
                                }
                            }
                        }                        
                    }

                    /*************************************************************/
                    //now load all the data back
                    /*************************************************************/
                    for (int dataSummaryCounter =0; dataSummaryCounter < finalSummaryDataList.Length; dataSummaryCounter++)
                    {
                        FinalData finalSummary = finalSummaryDataList[dataSummaryCounter];

                        CMM.TallyBookDataUniqueSet checkUniqueDataSet = new TallyBookDataUniqueSet();
                        checkUniqueDataSet.SummaryFormatID = finalSummary.CMMFormatID;
                        checkUniqueDataSet.SummaryOwnerID = finalSummary.CMMOwnerID;
                        checkUniqueDataSet.TallyDayPartStandardID = finalSummary.TallyDayPartStandardID;
                        checkUniqueDataSet.TallyDemoStandardID = finalSummary.TallyDemoStandardID;
                        checkUniqueDataSet.TallyEstimateDefinitionID = finalSummary.TallyEstimateDefinitionID;
                        checkUniqueDataSet.NielsenCalendarID = finalSummary.NielsenCalendarID;
                        checkUniqueDataSet.NielsenMarketID = finalSummary.NielsenMarketID;

                        CMM.TallyBookDataUniqueSet findUniqueDataSet = CMM.TallyBookDataUniqueSet.Find(tallyReport.SummaryUniqueBookDataSets, checkUniqueDataSet);
                        if (findUniqueDataSet.NielsenMarketID > 0)
                        {
                            if (findUniqueDataSet.TallyEstimateResults.StationEstimateList.Length == 1)
                            {
                                finalSummary.SummaryTotalValue = findUniqueDataSet.TallyEstimateResults.StationEstimateList[0].Value;

                            }
                        }


                    }


                    //set the unique ID
                    finalSummaryDataList = FinalData.SetUniqueID(finalSummaryDataList);

                    //now set the rank value for each book
                    reportGroupBook.SummaryDataList = finalSummaryDataList;
                    FinalData.SetSummaryRanks(tallyReportGroup, reportGroupBook);
                }
            }

            catch (Exception ex)
            {
                Console.WriteLine("Exapand Summary Data ERROR: " + ex.Message);
            }
            
        }
        public static void ExpandAverageData(TallyReport tallyReport, TallyReportGroup tallyReportGroup, CMM.NielsenStation[] dataTallyStationList)
        {
            string writeProcessingMessage = "";
            Console.WriteLine("--------AVERAGE DATA");

            /*************************************************************/
            //CALCULATIONS FOR TSL AVERAGES
            /*************************************************************/
            #region
            //TSL AVERAGES
            //1.15 = 1.25
            //1.30 = 1.50
            //1.45 == 1.75
            //2.00 == 0
            //----
            //computed (0 - .124 = :00); (.125-.374 = :15); (.375-.624 = :30); (.625-.874 = .45); (.875-0 = 1)
            #endregion

            /*************************************************************/
            //loop through all the Book Groups and see which ones we need to do averages for
            /*************************************************************/
            for (int bookGroupCounter = 0; bookGroupCounter < tallyReportGroup.BookDataList.Length; bookGroupCounter++)
            {
                TallyReportGroupBook reportGroupBook = tallyReportGroup.BookDataList[bookGroupCounter];

                /*************************************************************/
                //If that book is tagged for averages
                /*************************************************************/
                if (reportGroupBook.ShowBookAverage)
                {

                    writeProcessingMessage = "Processing Average Data";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);

                    /*************************************************************/
                    //for each book, get a new sset a temporary array and initialize
                    //it so that ValidRecord = false
                    /*************************************************************/
                    writeProcessingMessage = "-- Initializing";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);
                    FinalData[] finalAverageData = new FinalData[500000];
                    finalAverageData = FinalData.InitializeArray(finalAverageData, false);
                    int finalAverageDataIndex = -1; //used for the array

                    /*************************************************************/
                    //filter out only that book data
                    /*************************************************************/
                    writeProcessingMessage = "-- Filter Out Book Data";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);
                    FinalData[] averageFinalDataList = tallyReportGroup.ReportData.FinalDataList;
                    averageFinalDataList = Array.FindAll(averageFinalDataList, x => x.NielsenCalendarID > 0);
                    
                    writeProcessingMessage = "-- Build Initial Average Station Records";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);

                    switch (tallyReportGroup.SummaryByOption)
                    {
                        case TallyReport.SUMMARY_BY_FORMAT:
                            for (int marketcounter = 0; marketcounter < tallyReportGroup.FinalMarketList.Length; marketcounter++)
                            {
                                CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketcounter];

                                for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                {
                                    CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[formatCounter];

                                    for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                    {
                                        CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                        {
                                            CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                            for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                            {
                                                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];

                                                /*************************************************************/
                                                //setup an array item
                                                /*************************************************************/
                                                finalAverageDataIndex++;
                                                finalAverageData[finalAverageDataIndex].ValidRecord = true;
                                                finalAverageData[finalAverageDataIndex].InternalNielsenStationID = 0;
                                                finalAverageData[finalAverageDataIndex].TallyDemoStandardID = tallyReportGroupDemo.TallyDemoStandardID;
                                                finalAverageData[finalAverageDataIndex].TallyDayPartStandardID = tallyReportGroupDayPart.TallyDayPartStandardID; ;
                                                finalAverageData[finalAverageDataIndex].TallyEstimateDefinitionID = tallyReportGroupEstimate.TallyEstimateDefinitionID;
                                                finalAverageData[finalAverageDataIndex].CMMFormatID = cmmFormat.FormatID;
                                                finalAverageData[finalAverageDataIndex].CMMOwnerID = 0;
                                                finalAverageData[finalAverageDataIndex].CMMMarketID = cmmMarket.MarketID;
                                                finalAverageData[finalAverageDataIndex].BookName = reportGroupBook.AverageBookHeaderName;
                                            }
                                        }
                                    }
                                }

                            }
                            break;
                        case TallyReport.SUMMARY_BY_OWNER:
                            for (int marketcounter = 0; marketcounter < tallyReportGroup.FinalMarketList.Length; marketcounter++)
                            {
                                CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketcounter];

                                for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                {
                                    CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];

                                    for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                    {
                                        CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                        {
                                            CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                            for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                            {
                                                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];

                                                /*************************************************************/
                                                //setup an array item
                                                /*************************************************************/
                                                finalAverageDataIndex++;
                                                finalAverageData[finalAverageDataIndex].ValidRecord = true;
                                                finalAverageData[finalAverageDataIndex].InternalNielsenStationID = 0;
                                                finalAverageData[finalAverageDataIndex].TallyDemoStandardID = tallyReportGroupDemo.TallyDemoStandardID;
                                                finalAverageData[finalAverageDataIndex].TallyDayPartStandardID = tallyReportGroupDayPart.TallyDayPartStandardID; ;
                                                finalAverageData[finalAverageDataIndex].TallyEstimateDefinitionID = tallyReportGroupEstimate.TallyEstimateDefinitionID;
                                                finalAverageData[finalAverageDataIndex].CMMFormatID = 0;
                                                finalAverageData[finalAverageDataIndex].CMMOwnerID = cmmOwner.OwnerID;
                                                finalAverageData[finalAverageDataIndex].CMMMarketID = cmmMarket.MarketID;
                                                finalAverageData[finalAverageDataIndex].BookName = reportGroupBook.AverageBookHeaderName;
                                            }
                                        }

                                    }
                                }

                            }
                            break;
                        case TallyReport.SUMMARY_BY_NONE:
                            for (int stationCounter = 0; stationCounter < dataTallyStationList.Length; stationCounter++)
                            {
                                NielsenStation nielsenStation = dataTallyStationList[stationCounter];

                                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                {
                                    CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                                    for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                    {
                                        CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                        for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                        {
                                            CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];

                                            /*************************************************************/
                                            //setup an array item
                                            /*************************************************************/
                                            finalAverageDataIndex++;
                                            finalAverageData[finalAverageDataIndex].ValidRecord = true;
                                            finalAverageData[finalAverageDataIndex].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                            finalAverageData[finalAverageDataIndex].TallyDemoStandardID = tallyReportGroupDemo.TallyDemoStandardID;
                                            finalAverageData[finalAverageDataIndex].TallyDayPartStandardID = tallyReportGroupDayPart.TallyDayPartStandardID; ;
                                            finalAverageData[finalAverageDataIndex].TallyEstimateDefinitionID = tallyReportGroupEstimate.TallyEstimateDefinitionID;
                                            finalAverageData[finalAverageDataIndex].CMMFormatID = nielsenStation.CMMFormat.FormatID;
                                            finalAverageData[finalAverageDataIndex].CMMOwnerID = nielsenStation.CMMOwner.OwnerID;
                                            finalAverageData[finalAverageDataIndex].CMMMarketID = nielsenStation.CMMMarket.MarketID;
                                            finalAverageData[finalAverageDataIndex].BookName = reportGroupBook.AverageBookHeaderName;
                                        }
                                    }

                                }
                            }
                            break;
                    }

                    /*************************************************************/
                    //filter out the good records
                    /*************************************************************/
                    writeProcessingMessage = "-- Get only valid records";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);
                    finalAverageData = Array.FindAll(finalAverageData, x => x.ValidRecord == true);

                    /*************************************************************/
                    //loop again through all the stations, items, and then books
                    //to find the records
                    /*************************************************************/
                    for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                    {
                        CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];
                            tallyReportGroupEstimate.TallyEstimateDefinition = new TallyEstimateDefinition(tallyReportGroupEstimate.TallyEstimateDefinitionID);

                            for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                            {
                                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];


                                switch (tallyReportGroup.SummaryByOption)
                                {
                                    case TallyReport.SUMMARY_BY_FORMAT:
                                        break;
                                    case TallyReport.SUMMARY_BY_OWNER:
                                        for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                        {
                                            CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                            {
                                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];


                                                /*************************************************************/
                                                //some variables to do the averaging
                                                /*************************************************************/
                                                int totalAverageRecords = 0;
                                                double totalAverageValue = 0;

                                                /*************************************************************/
                                                //loop through the final average data to find the record that
                                                //matches station/daypart, et
                                                /*************************************************************/
                                                for (int averageCounter = 0; averageCounter < finalAverageData.Length; averageCounter++)
                                                {
                                                    /*************************************************************/
                                                    //quick reference
                                                    /*************************************************************/
                                                    FinalData finalDataRecord = finalAverageData[averageCounter];

                                                    /*************************************************************/
                                                    //see if this record matches requirements
                                                    /*************************************************************/
                                                    bool dataFound = FinalData.FoundRecordByOwner(finalDataRecord, cmmMarket.MarketID, cmmOwner.OwnerID, tallyReportGroupDemo.TallyDemoStandardID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupEstimate.TallyEstimateDefinitionID);

                                                    /*************************************************************/
                                                    //if it matches, then lets loop through the book data and
                                                    //add things up
                                                    /*************************************************************/
                                                    if (dataFound)
                                                    {
                                                        for (int calendarCounter = 0; calendarCounter < reportGroupBook.AverageNielsenCalendarList.Length; calendarCounter++)
                                                        {
                                                            /*************************************************************/
                                                            //quick reference
                                                            /*************************************************************/
                                                            CMM.NielsenCalendar nielsenCalendar = reportGroupBook.AverageNielsenCalendarList[calendarCounter];

                                                            /*************************************************************/
                                                            //let's find the data in the master data list
                                                            /*************************************************************/
                                                            FinalData[] filteredBookData = FinalData.FilterOutBookData(reportGroupBook.SummaryDataList, nielsenCalendar.NielsenCalendarID);
                                                            FinalData getFinalData = FinalData.GetFinalDataByOwner(filteredBookData, cmmMarket.MarketID, cmmOwner.OwnerID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID);

                                                            if (getFinalData.SummaryTotalValue >= 0)
                                                            {
                                                                totalAverageRecords++;
                                                                totalAverageValue += getFinalData.SummaryTotalValue;
                                                            }

                                                        }


                                                        /*************************************************************/
                                                        //after we have looped through the book, let's assign the values
                                                        /*************************************************************/
                                                        double finalAverageValue = Functions.cmm_divide(totalAverageValue, totalAverageRecords);
                                                        finalDataRecord.AverageNumRecords = totalAverageRecords;
                                                        finalDataRecord.AverageTotalValue = totalAverageValue;


                                                        if (tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage < 0)
                                                        {
                                                            int numDecimals = tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage * -1;


                                                            finalAverageValue = CMM.Functions.cmm_round(finalAverageValue);
                                                        }

                                                        if (tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage > 0)
                                                        {


                                                            finalAverageValue = CMM.Functions.RoundToInt(finalAverageValue, tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage);

                                                        }
                                                        finalDataRecord.AverageFinalValue = finalAverageValue;
                                                        finalDataRecord.ValidStation = true;
                                                    }
                                                }
                                            }

                                        }

                                        break;
                                    case TallyReport.SUMMARY_BY_NONE:
                                        for (int stationCounter = 0; stationCounter < dataTallyStationList.Length; stationCounter++)
                                        {
                                            NielsenStation nielsenStation = dataTallyStationList[stationCounter];

                                            /*************************************************************/
                                            //some variables to do the averaging
                                            /*************************************************************/
                                            int totalAverageRecords = 0;
                                            double totalAverageValue = 0;

                                            /*************************************************************/
                                            //loop through the final average data to find the record that
                                            //matches station/daypart, et
                                            /*************************************************************/
                                            for (int averageCounter = 0; averageCounter < finalAverageData.Length; averageCounter++)
                                            {
                                                /*************************************************************/
                                                //quick reference
                                                /*************************************************************/
                                                FinalData finalDataRecord = finalAverageData[averageCounter];

                                                /*************************************************************/
                                                //see if this record matches requirements
                                                /*************************************************************/
                                                bool dataFound = FinalData.FoundRecord(finalDataRecord, nielsenStation.CMMMarket.MarketID, nielsenStation.InternalNielsenStationID, tallyReportGroupDemo.TallyDemoStandardID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupEstimate.TallyEstimateDefinitionID);


                                                /*************************************************************/
                                                //if it matches, then lets loop through the book data and
                                                //add things up
                                                /*************************************************************/
                                                if (dataFound)
                                                {
                                                    for (int calendarCounter = 0; calendarCounter < reportGroupBook.AverageNielsenCalendarList.Length; calendarCounter++)
                                                    {
                                                        /*************************************************************/
                                                        //quick reference
                                                        /*************************************************************/
                                                        CMM.NielsenCalendar nielsenCalendar = reportGroupBook.AverageNielsenCalendarList[calendarCounter];

                                                        /*************************************************************/
                                                        //let's find the data in the master data list
                                                        /*************************************************************/
                                                        FinalData[] filteredBookData = FinalData.FilterOutBookData(tallyReportGroup.ReportData.FinalDataList, nielsenCalendar.NielsenCalendarID);
                                                        FinalData getFinalData = FinalData.GetFinalData(filteredBookData, 0, nielsenStation.InternalNielsenStationID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID, 0, false);

                                                        if (getFinalData.Value >= 0)
                                                        {
                                                            totalAverageRecords++;
                                                            totalAverageValue += getFinalData.Value;
                                                        }

                                                    }


                                                    /*************************************************************/
                                                    //after we have looped through the book, let's assign the values
                                                    /*************************************************************/
                                                    finalDataRecord.AverageNumRecords = -999999;
                                                    finalDataRecord.AverageTotalValue = -999999;
                                                    finalDataRecord.AverageFinalValue = -999999;

                                                    if (totalAverageRecords > 0)
                                                    {
                                                        double finalAverageValue = Functions.cmm_divide(totalAverageValue, totalAverageRecords);

                                                        finalAverageValue = finalAverageValue * 10;
                                                        finalAverageValue = Functions.cmm_round(finalAverageValue);
                                                        finalAverageValue = Functions.cmm_divide(finalAverageValue, 10);



                                                        finalDataRecord.AverageNumRecords = totalAverageRecords;
                                                        finalDataRecord.AverageTotalValue = totalAverageValue;

                                                        if (tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage < 0)
                                                        {
                                                            int numDecimals = tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage * -1;


                                                            finalAverageValue = CMM.Functions.cmm_round(finalAverageValue);
                                                        }

                                                        if (tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage > 0)
                                                        {


                                                            finalAverageValue = CMM.Functions.RoundToInt(finalAverageValue, tallyReportGroupEstimate.TallyEstimateDefinition.RoundToforAverage);

                                                        }
                                                        finalDataRecord.AverageFinalValue = finalAverageValue;

                                                    }

                                                    //if we found a station in our data, then it's valid station
                                                    if (nielsenStation.InternalNielsenStationID > 0)
                                                    {
                                                        if ((nielsenStation.RemoveFromAnalysis) && (tallyReportGroup.HideRemoveFromAnalysisStations))
                                                        {
                                                            finalDataRecord.ValidStation = false;
                                                        }
                                                        else
                                                        {
                                                            finalDataRecord.ValidStation = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        finalDataRecord.ValidStation = false;
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }


                    }

                    writeProcessingMessage = "-- Finalizing and Setting Ranks";
                    tallyReport.UpdateProcessingLog(writeProcessingMessage);
                    
                    finalAverageData = Array.FindAll(finalAverageData, x => x.ValidStation);
                    finalAverageData = Array.FindAll(finalAverageData, x => x.InternalNielsenStationID > 0);
                    reportGroupBook.AverageFinalDataList = finalAverageData;

                    FinalData.SetUniqueID(reportGroupBook.AverageFinalDataList);
                    FinalData.SetAverageMarketRanks(tallyReportGroup, reportGroupBook);

                }

            }


        }

        public static void ExpandCompareData(TallyReport tallyReport, TallyReportGroup tallyReportGroup,  CMM.NielsenStation[] fullTallyStationList)
        {

            /*************************************************************/
            //loop through all the Book Groups and see which ones we need to do averages for
            /*************************************************************/
            for (int bookGroupCounter = 0; bookGroupCounter < tallyReportGroup.BookDataList.Length; bookGroupCounter++)
            {
                TallyReportGroupBook reportGroupBook = tallyReportGroup.BookDataList[bookGroupCounter];

                /*************************************************************/
                //If that book is tagged for averages
                /*************************************************************/
                if (reportGroupBook.CompareHasData)
                {
                    /*************************************************************/
                    //Write out Console Log, and Update Processing Log
                    /*************************************************************/
                    Console.WriteLine("--------COMPARE DATA #" + (bookGroupCounter + 1) + " of " + tallyReportGroup.BookDataList.Length);                    
                    tallyReport.UpdateProcessingLog("Processing Compare Data");

                    /*************************************************************/
                    //for each book, get a new sset a temporary array and initialize it so that ValidRecord = false
                    /*************************************************************/
                    FinalData[] finalCompareData = new FinalData[500000];
                    finalCompareData = FinalData.InitializeArray(finalCompareData, false);
                    int finalCompareDataIndex = -1; //used for the array

                    /*************************************************************/
                    //loop through all the stations, and settings to create a holding
                    //array location for each
                    /*************************************************************/
                    for (int stationCounter = 0; stationCounter < fullTallyStationList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = fullTallyStationList[stationCounter];

                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                            for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                            {
                                CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                {
                                    CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];

                                    /*************************************************************/
                                    //setup an array item
                                    /*************************************************************/
                                    finalCompareDataIndex++;
                                    finalCompareData[finalCompareDataIndex].ValidRecord = true;
                                    finalCompareData[finalCompareDataIndex].ValidStation = true;
                                    finalCompareData[finalCompareDataIndex].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                    finalCompareData[finalCompareDataIndex].TallyDemoStandardID = tallyReportGroupDemo.TallyDemoStandardID;
                                    finalCompareData[finalCompareDataIndex].TallyDayPartStandardID = tallyReportGroupDayPart.TallyDayPartStandardID;
                                    finalCompareData[finalCompareDataIndex].TallyEstimateDefinitionID = tallyReportGroupEstimate.TallyEstimateDefinitionID;

                                    finalCompareData[finalCompareDataIndex].CMMMarketID = nielsenStation.CMMStation.MarketID;
                                    finalCompareData[finalCompareDataIndex].CMMFormatID = nielsenStation.CMMFormat.FormatID;
                                    finalCompareData[finalCompareDataIndex].CMMOwnerID = nielsenStation.CMMOwner.OwnerID;

                                    if ((tallyReportGroup.HideRemoveFromAnalysisStations) && (nielsenStation.RemoveFromAnalysis))
                                    {
                                        finalCompareData[finalCompareDataIndex].ValidStation = false;
                                    }

                                    CMM.NielsenStation findNielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, nielsenStation.InternalNielsenStationID);
                                    if (findNielsenStation.NielsenStationID == 0)
                                    {
                                        finalCompareData[finalCompareDataIndex].ValidStation = false;
                                    }
                                }
                            }

                        }
                    }


                    if (tallyReportGroup.SummaryByOption == TallyReport.SUMMARY_BY_OWNER)
                    {
                        for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                        {
                            CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                            {
                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];

                                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                {
                                    CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                                    for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                    {
                                        CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                        for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                        {
                                            CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];

                                            /*************************************************************/
                                            //setup an array item
                                            /*************************************************************/
                                            finalCompareDataIndex++;
                                            finalCompareData[finalCompareDataIndex].ValidRecord = true;
                                            finalCompareData[finalCompareDataIndex].InternalNielsenStationID = 0;
                                            finalCompareData[finalCompareDataIndex].TallyDemoStandardID = tallyReportGroupDemo.TallyDemoStandardID;
                                            finalCompareData[finalCompareDataIndex].TallyDayPartStandardID = tallyReportGroupDayPart.TallyDayPartStandardID;
                                            finalCompareData[finalCompareDataIndex].TallyEstimateDefinitionID = tallyReportGroupEstimate.TallyEstimateDefinitionID;
                                            finalCompareData[finalCompareDataIndex].CMMOwnerID = cmmOwner.OwnerID;
                                            finalCompareData[finalCompareDataIndex].CMMMarketID = cmmMarket.MarketID;
                                            finalCompareData[finalCompareDataIndex].ValidStation = true;

                                        }
                                    }

                                }
                            }
                        }
                    }

                    /*************************************************************/
                    //filter out the good records
                    /*************************************************************/
                    finalCompareData = Array.FindAll(finalCompareData, x => x.ValidRecord == true);

                    /*************************************************************/
                    //loop again through all the stations, items, and then books
                    //to find the records
                    /*************************************************************/
                    for (int stationCounter = 0; stationCounter < fullTallyStationList.Length; stationCounter++)
                    {
                        NielsenStation tallyStation = fullTallyStationList[stationCounter];

                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                            for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                            {
                                CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                {
                                    CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];


                                    /*************************************************************/
                                    //loop through the final average data to find the record that
                                    //matches station/daypart, et
                                    /*************************************************************/
                                    for (int compareCounter = 0; compareCounter < finalCompareData.Length; compareCounter++)
                                    {
                                        /*************************************************************/
                                        //quick reference
                                        /*************************************************************/
                                        FinalData finalDataRecord = finalCompareData[compareCounter];

                                        /*************************************************************/
                                        //see if this record matches requirements
                                        /*************************************************************/
                                        bool dataFound = FinalData.FoundRecord(finalDataRecord, tallyStation.CMMMarket.MarketID, tallyStation.InternalNielsenStationID, tallyReportGroupDemo.TallyDemoStandardID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupEstimate.TallyEstimateDefinitionID);

                                        /*************************************************************/
                                        //if it matches, then lets loop through the book data and
                                        //add things up
                                        /*************************************************************/
                                        if (dataFound)
                                        {

                                            FinalData[] filteredBookData1 = CMM.TallyReportData.FinalData.FilterOutBookData(tallyReportGroup.ReportData.FinalDataList, reportGroupBook.CompareNielsenCalendarID1);
                                            CMM.TallyReportData.FinalData comparisonData1 = CMM.TallyReportData.FinalData.GetFinalData(filteredBookData1, tallyStation.CMMMarket.MarketID, tallyStation.InternalNielsenStationID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID, 0, false);


                                            FinalData[] filteredBookData2 = CMM.TallyReportData.FinalData.FilterOutBookData(tallyReportGroup.ReportData.FinalDataList, reportGroupBook.CompareNielsenCalendarID2);
                                            CMM.TallyReportData.FinalData comparisonData2 = CMM.TallyReportData.FinalData.GetFinalData(filteredBookData2, tallyStation.CMMMarket.MarketID, tallyStation.InternalNielsenStationID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID, 0, false);


                                            //get comparision
                                            FinalData compareFinalData = CMM.TallyReportData.GetDifferenceValues1(comparisonData2, comparisonData1);

                                            finalDataRecord.DifferencePercentage = compareFinalData.DifferencePercentage;
                                            finalDataRecord.DifferenceValue = compareFinalData.DifferenceValue;
                                            finalDataRecord.CalculatedDifferenceValue = compareFinalData.CalculatedDifferenceValue;
                                            finalDataRecord.CompareDifferenceValueMarketRankChange = compareFinalData.CompareDifferenceValueMarketRankChange;
                                            finalDataRecord.CompareDifferenceValueReportRankChange = compareFinalData.CompareDifferenceValueReportRankChange;

                                            finalDataRecord.GroupByDifferenceAllStationsValueRankChange = compareFinalData.GroupByDifferenceAllStationsValueRankChange;
                                            finalDataRecord.GroupByDifferenceVisibleStationsValueRankChange = compareFinalData.GroupByDifferenceVisibleStationsValueRankChange;
                                            finalDataRecord.ValidStation = true;

                                            //if we found a station in our data, then it's valid station
                                            NielsenStation dataTallyStation = NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, tallyStation.InternalNielsenStationID);
                                            if (dataTallyStation.InternalNielsenStationID == 0)
                                            {
                                                finalDataRecord.ValidStation = false;
                                            }                                            
                                        }
                                    }
                                }
                            }

                        }

                    }


                    if (tallyReportGroup.SummaryByOption == TallyReport.SUMMARY_BY_OWNER)
                    {
                        FinalData[] filteredCompareData = Array.FindAll(finalCompareData, x => x.InternalNielsenStationID == 0);
                        for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                        {
                            CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                            {
                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];

                                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                                {
                                    CMM.TallyReportGroupDemo tallyReportGroupDemo = tallyReportGroup.DemoList[demoCounter];

                                    for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                    {
                                        CMM.TallyReportGroupEstimate tallyReportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                                        for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                                        {
                                            CMM.TallyReportGroupDayPart tallyReportGroupDayPart = tallyReportGroup.DayPartList[daypartCounter];


                                            /*************************************************************/
                                            //loop through the final average data to find the record that
                                            //matches station/daypart, et
                                            /*************************************************************/
                                            for (int compareCounter = 0; compareCounter < filteredCompareData.Length; compareCounter++)
                                            {
                                                /*************************************************************/
                                                //quick reference
                                                /*************************************************************/
                                                FinalData finalDataRecord = filteredCompareData[compareCounter];

                                                /*************************************************************/
                                                //see if this record matches requirements
                                                /*************************************************************/
                                                bool dataFound = FinalData.FoundRecordByOwner(finalDataRecord, cmmMarket.MarketID, cmmOwner.OwnerID, tallyReportGroupDemo.TallyDemoStandardID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupEstimate.TallyEstimateDefinitionID);

                                                /*************************************************************/
                                                //if it matches, then lets loop through the book data and
                                                //add things up
                                                /*************************************************************/
                                                if (dataFound)
                                                {
                                                    FinalData[] filteredBookData1 = CMM.TallyReportData.FinalData.FilterOutBookData(reportGroupBook.SummaryDataList, reportGroupBook.CompareNielsenCalendarID1);
                                                    CMM.TallyReportData.FinalData comparisonData1 = CMM.TallyReportData.FinalData.GetFinalDataByOwner(filteredBookData1, cmmMarket.MarketID, cmmOwner.OwnerID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID);


                                                    FinalData[] filteredBookData2 = CMM.TallyReportData.FinalData.FilterOutBookData(reportGroupBook.SummaryDataList, reportGroupBook.CompareNielsenCalendarID2);
                                                    CMM.TallyReportData.FinalData comparisonData2 = CMM.TallyReportData.FinalData.GetFinalDataByOwner(filteredBookData2, cmmMarket.MarketID, cmmOwner.OwnerID, tallyReportGroupEstimate.TallyEstimateDefinitionID, tallyReportGroupDayPart.TallyDayPartStandardID, tallyReportGroupDemo.TallyDemoStandardID);

                                                    //get comparision
                                                    FinalData compareFinalData = CMM.TallyReportData.GetSummaryDifferenceValues(comparisonData2, comparisonData1);

                                                    finalDataRecord.DifferencePercentage = compareFinalData.DifferencePercentage;
                                                    finalDataRecord.DifferenceValue = compareFinalData.DifferenceValue;
                                                    finalDataRecord.CalculatedDifferenceValue = compareFinalData.CalculatedDifferenceValue;
                                                    finalDataRecord.CompareDifferenceValueMarketRankChange = compareFinalData.CompareDifferenceValueMarketRankChange;
                                                    finalDataRecord.CompareDifferenceValueReportRankChange = compareFinalData.CompareDifferenceValueReportRankChange;

                                                    finalDataRecord.GroupByDifferenceAllStationsValueRankChange = compareFinalData.GroupByDifferenceAllStationsValueRankChange;
                                                    finalDataRecord.GroupByDifferenceVisibleStationsValueRankChange = compareFinalData.GroupByDifferenceVisibleStationsValueRankChange;
                                                    finalDataRecord.ValidStation = true;
                                                }
                                            }
                                        }
                                    }

                                }

                            }
                        }
                    }


                    /*************************************************************/
                    //Set Unique IDs and Difference Ranks
                    /*************************************************************/
                    finalCompareData = Array.FindAll(finalCompareData, x => x.ValidStation);
                    //finalCompareData = Array.FindAll(finalCompareData, x => x.InternalNielsenStationID > 0);
                    reportGroupBook.CompareFinalDataList = finalCompareData;

                    FinalData.SetUniqueID(reportGroupBook.CompareFinalDataList);
                }
            }
        }
        public static TallyEstimate FilterOutStations(TallyReportGroup tallyReportGroup, TallyEstimate tallyEstimate)
        {
            /**************************************************************/
            /* This will filter out stations in the dataset based on user settings */
            /**************************************************************/
            //if we have no data, just return back
            if (tallyEstimate.StationEstimateList == null)
            {
                return tallyEstimate;
            }

            //otherwise, we have data, so let's loop through the counters
            for (int estimateCounter = 0; estimateCounter < tallyEstimate.StationEstimateList.Length; estimateCounter++)
            {
                //quick reference to the estimate and mark the ValidRecord false, turn on if we want it
                CMM.TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[estimateCounter];
                stationEstimate.ValidRecord = false;

                //Find the tally station using the Final List and the NieslenStationID
                CMM.NielsenStation nielsenStation = NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, stationEstimate.InternalNielsenStationID);

                //if we found a station, then let's look further
                if (nielsenStation.NielsenStationID > 0)
                {
                    //if we found it, then by default we will include it
                    stationEstimate.ValidRecord = true;

                    //if we want to hide stations and that station is marked Hide From Analysis, mark Not Valid
                    if ((tallyReportGroup.HideRemoveFromAnalysisStations) && (nielsenStation.RemoveFromAnalysis))
                    {
                        stationEstimate.ValidRecord = false;
                    }
                }


            }

            //now set the rank for just the displayed ranks
            tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.ValidRecord);

            return tallyEstimate;
        }



        public class ShowData
        {
            public int CMMMarketID = 0;
            public int CMMFormatID = 0;
            public int CMMOwnerID = 0;

            public int InternalNielsenStationID = 0;
            public int StandardDemoID = 0;
            public int StandardDayPartID = 0;
            public int EstimateDefinitionID = 0;
            public bool TotalRecord = false;


            //DION DELETE public int NielsenCalendarID = 0;
            //DION DELETE public string BookName1 = "";


            public int SortGroupBy = 0;

            public int SortGroup1IHeartFirst = 1;
            public int SortGroup1 = 0;
            public int SortGroup1IHeart = 1; //0 will be iheart

            public int SortGroup2IHeartFirst = 1;
            public int SortGroup2 = 0;
            public int SortGroup2IHeart = 1; //0 will be iheart

            public int SortGroup3 = 0;
            public int SortGroup4 = 0;
            public int SortGroup5 = 0;
            public int SortGroup6 = 0;
            


            public bool ValidRecord = false;

            public bool SummaryRecord = false;
            public ShowData()
            {

            }
            public static ShowData[] BuildShowOrder(TallyReportGroup tallyReportGroup, TallyReport.Excel.TabBuilder tabGroup, bool stationType)
            {
                ShowData[] showDataList = null;


                int numStations = 0;
                int numDemos = 0;
                int numDayParts = 0;
                int numEstimates = 0;
                int numMarkets = 0;

                string stationIDList = "";
                string demoIDList = "";
                string dayPartIDList = "";
                string estimatesIDList = "";
                int totalOptions = 0;

                //for summary
                string formatIDList = "";
                int numFormats = 0;
                string ownerIDList = "";
                int numOwners = 0;

                
                NielsenStation[] tempStationList = tallyReportGroup.FinalStationList;


                tempStationList = NielsenStation.ResetValidRecord(tempStationList, true);
                if (tabGroup.CMMMarketID > 0)
                {
                    for (int stationCounter = 0; stationCounter < tempStationList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = tempStationList[stationCounter];
                        nielsenStation.ValidRecord = false;

                        if ((nielsenStation.CMMMarket.MarketID == tabGroup.CMMMarketID) || (nielsenStation.CMMMarket.MarketID == 0))
                        {
                            nielsenStation.ValidRecord = true;
                        }                      
                    }
                    numMarkets = 1;
                }
               
                tempStationList = Array.FindAll(tempStationList, x => x.ValidRecord == true);

                if (tabGroup.CMMFormatID > 0)
                //for summaries
                {
                    for (int stationCounter = 0; stationCounter < tempStationList.Length; stationCounter++)
                    {
                        NielsenStation nielsenStation = tempStationList[stationCounter];
                        nielsenStation.ValidRecord = false;

                        if ((nielsenStation.CMMFormat.FormatID == tabGroup.CMMFormatID))
                        {
                            nielsenStation.ValidRecord = true;
                        }
                    }
                    numFormats = 1;
                }
                tempStationList = Array.FindAll(tempStationList, x => x.ValidRecord == true);

                for (int counter = 0; counter < tempStationList.Length; counter++)
                {
                    NielsenStation nielsenStation = tempStationList[counter];
                    
                    if (!string.IsNullOrEmpty(formatIDList))
                    {
                        formatIDList += ",";
                    }
                    formatIDList += nielsenStation.CMMStation.FormatID;

                    if (!string.IsNullOrEmpty(ownerIDList))
                    {
                        ownerIDList += ",";
                    }
                    ownerIDList += nielsenStation.CMMStation.OwnerID;
                }
                formatIDList = Functions.RemoveDuplicates(formatIDList);
                string[] tempFormatArray = Functions.Split(formatIDList);
                for (int counter = 0; counter < tempFormatArray.Length; counter++)
                {
                    int cmmFormatID = Functions.cmm_cint(tempFormatArray[counter]);
                    if (cmmFormatID > 0)
                    {
                        numFormats++;
                    }
                }

                ownerIDList = Functions.RemoveDuplicates(ownerIDList);
                string[] tempOwnerArray = Functions.Split(ownerIDList);
                for (int counter = 0; counter < tempOwnerArray.Length; counter++)
                {
                    int cmmOwnerID = Functions.cmm_cint(tempOwnerArray[counter]);
                    if (cmmOwnerID > 0)
                    {
                        numOwners++;
                    }
                }


                if (stationType)
                {
                    for (int stationCounter = 0; stationCounter < tempStationList.Length; stationCounter++)
                    {
                        CMM.NielsenStation nielsenStation = tempStationList[stationCounter];


                        if (nielsenStation.InternalNielsenStationID > 0)
                        {

                            if (!string.IsNullOrEmpty(stationIDList))
                            {
                                stationIDList += ",";
                            }
                            stationIDList += nielsenStation.InternalNielsenStationID;
                            numStations++;
                        }
                    }
                }

                else
                {
                    stationIDList = "0";
                    numStations = 1;
                }

                if (tabGroup.CMMDemoID == 0)
                {
                    for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                    {
                        TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];

                        if (!string.IsNullOrEmpty(demoIDList))
                        {
                            demoIDList += ",";
                        }
                        demoIDList += demo.TallyDemoStandardID;
                        numDemos++;
                    }
                }
                else
                {
                    demoIDList = tabGroup.CMMDemoID.ToString();
                    numDemos = 1;
                }

                if (tabGroup.CMMDayPartID == 0)
                {
                    for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                    {
                        TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                        if (!string.IsNullOrEmpty(dayPartIDList))
                        {
                            dayPartIDList += ",";
                        }
                        dayPartIDList += dayPart.TallyDayPartStandardID;
                        numDayParts++;
                    }
                }
                else
                {
                    dayPartIDList = tabGroup.CMMDayPartID.ToString();
                    numDayParts = 1;
                }

                if (tabGroup.CMMEstimateID == 0)
                {
                    for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                    {
                        TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];

                        if (!string.IsNullOrEmpty(estimatesIDList))
                        {
                            estimatesIDList += ",";
                        }
                        estimatesIDList += estimate.TallyEstimateDefinitionID;
                        numEstimates++;
                    }
                }
                else
                {
                    estimatesIDList = tabGroup.CMMEstimateID.ToString();
                    numEstimates = 1;
                }




                if (stationType)
                {
                    totalOptions = numStations * numDemos * numDayParts * numEstimates;
                }
                else
                {
                    if (tabGroup.CMMMarketID == 0)
                    {
                        numMarkets = tallyReportGroup.FinalMarketList.Length;
                    }
                    else
                    {
                        numMarkets = 1;
                    }
                    switch (tallyReportGroup.SummaryByOption)
                    {
                        case TallyReport.SUMMARY_BY_FORMAT:
                            totalOptions = numMarkets * numFormats * numDemos * numDayParts * numEstimates;
                            break;
                        case TallyReport.SUMMARY_BY_OWNER:
                            totalOptions = numMarkets * numOwners * numDemos * numDayParts * numEstimates;
                            break;
                    }
                }


                showDataList = new ShowData[totalOptions];
                int showCounter = -1;

                //if we have no options;
                if (totalOptions == 0)
                {
                    return showDataList;
                }


                string[] stationArray = Functions.Split(stationIDList);
                string[] demoArray = Functions.Split(demoIDList);
                string[] dayPartArray = Functions.Split(dayPartIDList);
                string[] estimateArray = Functions.Split(estimatesIDList);
                string[] formatArray = Functions.Split(formatIDList);
                string[] ownerArray = Functions.Split(ownerIDList);
             

                if (stationType)
                {
                    CMM.TallyEstimateDefinition[] estimateDefinitionList = CMM.TallyEstimateDefinition.List();

                    for (int stationCounter = 0; stationCounter < stationArray.Length; stationCounter++)
                    {
                        int nielsenStationID = Functions.cmm_cint(stationArray[stationCounter]);
                        CMM.NielsenStation nielsenStation = NielsenStation.FindByInternalNielsenStationID(tallyReportGroup.FinalStationList, nielsenStationID);

                        for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                        {
                            int demoID = Functions.cmm_cint(demoArray[demoCounter]);

                            for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                            {
                                int dayPartID = CMM.Functions.cmm_cint(dayPartArray[dayPartCounter]);

                                for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                                {
                                    int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);

                                    showCounter++;
                                    showDataList[showCounter] = new ShowData();
                                    showDataList[showCounter].CMMMarketID = nielsenStation.CMMMarket.MarketID;

                                    //if we don't ahve a market it because
                                    if (showDataList[showCounter].CMMMarketID == 0)
                                    {
                                        showDataList[showCounter].CMMMarketID = nielsenStation.CMMMarket.MarketID;
                                    }
                                    showDataList[showCounter].CMMFormatID = nielsenStation.CMMStation.FormatID;
                                    showDataList[showCounter].CMMOwnerID = nielsenStation.CMMStation.OwnerID;
                                    showDataList[showCounter].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                    showDataList[showCounter].StandardDemoID = demoID;
                                    showDataList[showCounter].StandardDayPartID = dayPartID;
                                    showDataList[showCounter].EstimateDefinitionID = estimateID;

                                    CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.Find(estimateDefinitionList, estimateID);
                                    showDataList[showCounter].TotalRecord = estimateDefinition.TotalRecord;


                                }
                            }
                        }
                    }
                }
                else
                {
                    Market[] summaryMarketList = null;

                    if (tabGroup.CMMMarketID == 0)
                    {
                        summaryMarketList = new Market[tallyReportGroup.FinalMarketList.Length];
                        summaryMarketList = tallyReportGroup.FinalMarketList;
                    }
                    else
                    {
                        summaryMarketList = new Market[1];
                        summaryMarketList[0] = Market.Find(tallyReportGroup.FinalMarketList, tabGroup.CMMMarketID);
                    }
                    switch (tallyReportGroup.SummaryByOption)
                    {
                        case TallyReport.SUMMARY_BY_FORMAT:
                            for (int marketCounter = 0; marketCounter < summaryMarketList.Length; marketCounter++)
                            {
                                CMM.Market cmmMarket = summaryMarketList[marketCounter];
                                int cmmMarketID = cmmMarket.MarketID;
                                for (int formatCounter = 0; formatCounter < formatArray.Length; formatCounter++)
                                {
                                    int cmmFormatID = Functions.cmm_cint(formatArray[formatCounter]);
                                    if (cmmFormatID > 0)
                                    {
                                        CMM.Format cmmFormat = new Format(cmmFormatID);

                                        for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                                        {
                                            int demoID = Functions.cmm_cint(demoArray[demoCounter]);

                                            for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                                            {
                                                int dayPartID = CMM.Functions.cmm_cint(dayPartArray[dayPartCounter]);

                                                for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                                                {
                                                    int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);

                                                    showCounter++;
                                                    showDataList[showCounter] = new ShowData();
                                                    showDataList[showCounter].CMMFormatID = cmmFormatID;
                                                    showDataList[showCounter].StandardDemoID = demoID;
                                                    showDataList[showCounter].StandardDayPartID = dayPartID;
                                                    showDataList[showCounter].EstimateDefinitionID = estimateID;
                                                    showDataList[showCounter].CMMMarketID = cmmMarketID;
                                                    showDataList[showCounter].SummaryRecord = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            break;
                        case TallyReport.SUMMARY_BY_OWNER:
                            for (int marketCounter = 0; marketCounter < summaryMarketList.Length; marketCounter++)
                            {
                                CMM.Market cmmMarket = summaryMarketList[marketCounter];
                                int cmmMarketID = cmmMarket.MarketID;
                                for (int ownerCounter = 0; ownerCounter < ownerArray.Length; ownerCounter++)
                                {
                                    int cmmOwnerID = Functions.cmm_cint(ownerArray[ownerCounter]);
                                    if (cmmOwnerID > 0)
                                    {
                                        for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                                        {
                                            int demoID = Functions.cmm_cint(demoArray[demoCounter]);

                                            for (int dayPartCounter = 0; dayPartCounter < dayPartArray.Length; dayPartCounter++)
                                            {
                                                int dayPartID = CMM.Functions.cmm_cint(dayPartArray[dayPartCounter]);

                                                for (int estimateCounter = 0; estimateCounter < estimateArray.Length; estimateCounter++)
                                                {
                                                    int estimateID = Functions.cmm_cint(estimateArray[estimateCounter]);

                                                    showCounter++;
                                                    showDataList[showCounter] = new ShowData();
                                                    showDataList[showCounter].CMMOwnerID = cmmOwnerID;
                                                    showDataList[showCounter].StandardDemoID = demoID;
                                                    showDataList[showCounter].StandardDayPartID = dayPartID;
                                                    showDataList[showCounter].EstimateDefinitionID = estimateID;
                                                    showDataList[showCounter].CMMMarketID = cmmMarketID;
                                                    showDataList[showCounter].SummaryRecord = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            break;
                    }
                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT)
                {
                    for (int dataCounter = 0; dataCounter < showDataList.Length; dataCounter++)
                    {
                        ShowData showData = showDataList[dataCounter];
                        showData.ValidRecord = false;

                        if (showData.CMMFormatID == tabGroup.CMMFormatID)
                        {
                            showData.ValidRecord = true;
                        }
                    }

                    showDataList = Array.FindAll(showDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_OWNER)
                {
                    for (int dataCounter = 0; dataCounter < showDataList.Length; dataCounter++)
                    {
                        ShowData showData = showDataList[dataCounter];
                        showData.ValidRecord = false;

                        if (showData.CMMOwnerID == tabGroup.CMMOwnerID)
                        {
                            showData.ValidRecord = true;
                        }
                    }

                    showDataList = Array.FindAll(showDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_STATION)
                {
                    for (int dataCounter = 0; dataCounter < showDataList.Length; dataCounter++)
                    {
                        ShowData showData = showDataList[dataCounter];
                        showData.ValidRecord = false;

                        if (showData.InternalNielsenStationID == tabGroup.InternalNielsenStationID)
                        {
                            showData.ValidRecord = true;
                        }
                    }

                    showDataList = Array.FindAll(showDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_DEMO)
                {
                    for (int dataCounter = 0; dataCounter < showDataList.Length; dataCounter++)
                    {
                        ShowData showData = showDataList[dataCounter];
                        showData.ValidRecord = false;

                        if (showData.StandardDemoID == tabGroup.CMMDemoID)
                        {
                            showData.ValidRecord = true;
                        }
                    }

                    showDataList = Array.FindAll(showDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_ESTIMATE)
                {
                    for (int dataCounter = 0; dataCounter < showDataList.Length; dataCounter++)
                    {
                        ShowData showData = showDataList[dataCounter];
                        showData.ValidRecord = false;

                        if (showData.EstimateDefinitionID == tabGroup.CMMEstimateID)
                        {
                            showData.ValidRecord = true;
                        }
                    }

                    showDataList = Array.FindAll(showDataList, x => x.ValidRecord == true);

                }


                //sort options
                bool hasSorting = false;

                showDataList = SortRankInitializeOrder(showDataList, 1);
                showDataList = SortRankInitializeOrder(showDataList, 2);
                showDataList = SortRankInitializeOrder(showDataList, 3);
                showDataList = SortRankInitializeOrder(showDataList, 4);
                showDataList = SortRankInitializeOrder(showDataList, 5);
                showDataList = SortRankFinalizeOrder(showDataList, 6); //this will do 1, 2, 3, 4, 5

                if (tallyReportGroup.SortByOption1 == TallyReport.TallySortBy.SORT_BY_NONE)
                {
                    if (tallyReportGroup.SortByOption2 != TallyReport.TallySortBy.SORT_BY_NONE)
                    {
                        tallyReportGroup.SortByOption2 = TallyReport.TallySortBy.SORT_BY_NONE;
                        tallyReportGroup.Update("SortByOption2", tallyReportGroup.SortByOption2);
                    }
                }

                if (tallyReportGroup.SortByOption1 != TallyReport.TallySortBy.SORT_BY_NONE)
                {
                    hasSorting = true;
                }

                showDataList = ShowData.SortByType(tallyReportGroup, showDataList, tallyReportGroup.SortByOption1, tabGroup, 1);
                showDataList = ShowData.SortByType(tallyReportGroup, showDataList, tallyReportGroup.SortByOption2, tabGroup, 2);
                showDataList = ShowData.SortByType(tallyReportGroup, showDataList, TallyReport.TallySortBy.SORT_BY_STATION, tabGroup, 3);

                //sort by the values before we sort by group
                showDataList = showDataList.OrderBy(t => t.SortGroup1IHeartFirst).ThenBy(t => t.SortGroup1).ThenBy(t => t.SortGroup1IHeart).ThenBy(t => t.SortGroup2IHeartFirst).ThenBy(t => t.SortGroup2).ThenBy(t => t.SortGroup2IHeart).ThenBy(t => t.SortGroup3).ThenBy(t => t.SortGroup4).ThenBy(t => t.SortGroup5).ThenBy(t => t.SortGroup6).ToArray();


                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                {
                    ShowData showData = showDataList[showDataCounter];
                    showData.SortGroupBy = -1;
                }
                int showOrder = 0;
                int currentOwnerID = -1;
                switch (tallyReportGroup.GroupByOption)
                {
                    case TallyReport.GROUP_BY_MARKET:
                        #region
                        int currentMarketID = -1;
                         showOrder = 0;

                        if (hasSorting)
                        {
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if ((showData.CMMMarketID != currentMarketID) && (showData.SortGroupBy == -1))
                                {
                                    showOrder++;

                                    //now loop through them all again and assign the group order
                                    for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                    {
                                        ShowData childShowData = showDataList[childShowDataCounter];

                                        if (showData.CMMMarketID == childShowData.CMMMarketID)
                                        {
                                            childShowData.SortGroupBy = showOrder;
                                        }
                                    }
                                }
                                currentMarketID = showData.CMMMarketID;
                            }

                        }
                        else
                        {
                            //sort by Market Name
                            for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                            {
                                CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];
                                showOrder++;

                                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                {
                                    ShowData showData = showDataList[showDataCounter];

                                    if ((showData.CMMMarketID == cmmMarket.MarketID) && (showData.SortGroupBy == -1))
                                    {
                                        showData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                        }
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_STATION:
                        #region
                        int currentInternalNielsenStationID = -1;
                        showOrder = 0;

                        if (hasSorting)
                        {
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if ((showData.InternalNielsenStationID != currentInternalNielsenStationID) && (showData.SortGroupBy == -1))
                                {
                                    showOrder++;

                                    //now loop through them all again and assign the group order
                                    for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                    {
                                        ShowData childShowData = showDataList[childShowDataCounter];

                                        if (showData.InternalNielsenStationID == childShowData.InternalNielsenStationID)
                                        {
                                            childShowData.SortGroupBy = showOrder;
                                        }
                                    }
                                }
                                currentInternalNielsenStationID = showData.InternalNielsenStationID;
                            }
                        }
                        else
                        {
                            for (int stationCounter = 0; stationCounter < tallyReportGroup.FinalStationList.Length; stationCounter++)
                            {
                                CMM.NielsenStation nielsenStation = tallyReportGroup.FinalStationList[stationCounter];
                                showOrder++;

                                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                {
                                    ShowData showData = showDataList[showDataCounter];
                                    if ((showData.InternalNielsenStationID == nielsenStation.InternalNielsenStationID) && (showData.SortGroupBy == -1))
                                    {
                                        showData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                        }
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_OWNER:
                        #region
                        if (hasSorting)
                        {
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if ((showData.CMMOwnerID != currentOwnerID) && (showData.SortGroupBy == -1))
                                {
                                    showOrder++;

                                    //now loop through them all again and assign the group order
                                    for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                    {
                                        ShowData childShowData = showDataList[childShowDataCounter];

                                        if (showData.CMMOwnerID == childShowData.CMMOwnerID)
                                        {
                                            childShowData.SortGroupBy = showOrder;
                                        }
                                    }
                                }
                                currentOwnerID = showData.CMMOwnerID;
                            }

                        }
                        else
                        {
                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                            {
                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];
                                showOrder++;

                                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                {
                                    ShowData showData = showDataList[showDataCounter];

                                    if ((showData.CMMOwnerID == cmmOwner.OwnerID) && (showData.SortGroupBy == -1))
                                    {
                                        showData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                        }
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_OWNER_IHEART:
                        #region
                        //first do iheartmedia
                        showOrder = 0;

                        if (hasSorting)
                        {
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if (showData.CMMOwnerID == Globals.OWNER_IHEARTMEDIA)
                                {
                                    if ((showData.CMMOwnerID != currentOwnerID) && (showData.SortGroupBy == -1))
                                    {
                                        showOrder++;

                                        //now loop through them all again and assign the group order
                                        for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                        {
                                            ShowData childShowData = showDataList[childShowDataCounter];

                                            if (showData.CMMOwnerID == childShowData.CMMOwnerID)
                                            {
                                                childShowData.SortGroupBy = showOrder;
                                            }
                                        }
                                    }
                                    currentOwnerID = showData.CMMOwnerID;
                                }

                            }

                            //now do all that aren't iHM
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if (showData.CMMOwnerID != Globals.OWNER_IHEARTMEDIA)
                                {
                                    if ((showData.CMMOwnerID != currentOwnerID) && (showData.SortGroupBy == -1))
                                    {
                                        showOrder++;

                                        //now loop through them all again and assign the group order
                                        for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                        {
                                            ShowData childShowData = showDataList[childShowDataCounter];

                                            if (showData.CMMOwnerID == childShowData.CMMOwnerID)
                                            {
                                                childShowData.SortGroupBy = showOrder;
                                            }
                                        }
                                    }
                                    currentOwnerID = showData.CMMOwnerID;
                                }

                            }

                        }
                        else
                        {
                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                            {
                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];
                                if (cmmOwner.OwnerID == Globals.OWNER_IHEARTMEDIA)
                                {
                                    showOrder++;
                                    for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                    {
                                        ShowData showData = showDataList[showDataCounter];

                                        if ((showData.CMMOwnerID == cmmOwner.OwnerID) && (showData.SortGroupBy == -1))
                                        {
                                            showData.SortGroupBy = showOrder;
                                        }
                                    }

                                }

                            }

                            for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                            {
                                CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];
                                if (cmmOwner.OwnerID != Globals.OWNER_IHEARTMEDIA)
                                {
                                    showOrder++;

                                    for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                    {
                                        ShowData showData = showDataList[showDataCounter];

                                        if ((showData.CMMOwnerID == cmmOwner.OwnerID) && (showData.SortGroupBy == -1))
                                        {
                                            showData.SortGroupBy = showOrder;
                                        }
                                    }
                                }
                            }
                        }
                       
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_FORMAT:
                        #region
                        if (hasSorting)
                        {
                            int currentFormatID = -1;
                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];

                                if ((showData.CMMFormatID != currentFormatID) && (showData.SortGroupBy == -1))
                                {
                                    showOrder++;

                                    //now loop through them all again and assign the group order
                                    for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                    {
                                        ShowData childShowData = showDataList[childShowDataCounter];

                                        if (showData.CMMFormatID == childShowData.CMMFormatID)
                                        {
                                            childShowData.SortGroupBy = showOrder;
                                        }
                                    }
                                }
                                currentFormatID = showData.CMMFormatID;
                            }
                        }
                        else
                        {
                            showOrder = 0;
                            for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                            {
                                CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[formatCounter];
                                showOrder++;

                                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                {
                                    ShowData showData = showDataList[showDataCounter];

                                    if ((showData.CMMFormatID == cmmFormat.FormatID) && (showData.SortGroupBy == -1))
                                    {
                                        showData.SortGroupBy = showOrder;
                                    }
                                }
                            }                            
                        }
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_DEMO:
                        #region
                        int currentDemoID = -1;
                        for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                        {
                            ShowData showData = showDataList[showDataCounter];

                            if ((showData.StandardDemoID != currentDemoID) && (showData.SortGroupBy == -1))
                            {
                                showOrder++;

                                //now loop through them all again and assign the group order
                                for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                {
                                    ShowData childShowData = showDataList[childShowDataCounter];

                                    if (showData.StandardDemoID == childShowData.StandardDemoID)
                                    {
                                        childShowData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                            currentDemoID = showData.StandardDemoID;
                        }
                      //  Array.Sort(showDataList, delegate (ShowData x, ShowData y) { return x.StandardDemoID.CompareTo(y.StandardDemoID); });
                        #endregion
                        break;
                    case TallyReport.GROUP_BY_DAYPART:
                        #region
                        int currentDayPartID = -1;
                        for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                        {
                            ShowData showData = showDataList[showDataCounter];

                            if ((showData.StandardDayPartID != currentDayPartID) && (showData.SortGroupBy == -1))
                            {
                                showOrder++;

                                //now loop through them all again and assign the group order
                                for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                {
                                    ShowData childShowData = showDataList[childShowDataCounter];

                                    if (showData.StandardDayPartID == childShowData.StandardDayPartID)
                                    {
                                        childShowData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                            currentDayPartID = showData.StandardDayPartID;
                        }
                       // Array.Sort(showDataList, delegate (ShowData x, ShowData y) { return x.StandardDayPartID.CompareTo(y.StandardDayPartID); });
                        #endregion                        
                        break;
                    case TallyReport.GROUP_BY_ESTIMATE:
                        #region
                        int currentEstimateID = -1;
                        for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                        {
                            ShowData showData = showDataList[showDataCounter];

                            if ((showData.EstimateDefinitionID != currentEstimateID) && (showData.SortGroupBy == -1))
                            {
                                showOrder++;

                                //now loop through them all again and assign the group order
                                for (int childShowDataCounter = 0; childShowDataCounter < showDataList.Length; childShowDataCounter++)
                                {
                                    ShowData childShowData = showDataList[childShowDataCounter];

                                    if (showData.EstimateDefinitionID == childShowData.EstimateDefinitionID)
                                    {
                                        childShowData.SortGroupBy = showOrder;
                                    }
                                }
                            }
                            currentEstimateID = showData.EstimateDefinitionID;
                        }
                       // Array.Sort(showDataList, delegate (ShowData x, ShowData y) { return x.EstimateDefinitionID.CompareTo(y.EstimateDefinitionID); });
                        #endregion
                        break;


                }
                

                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                {
                    ShowData showData = showDataList[showDataCounter];
                    if (showData.SortGroupBy == -1)
                    {
                        showData.SortGroupBy = 999999;
                    }
                }

                //sort by all 6 options
                showDataList = showDataList.OrderBy(t => t.SortGroupBy).ThenBy(t => t.SortGroup1IHeartFirst).ThenBy(t => t.SortGroup1).ThenBy(t => t.SortGroup1IHeart).ThenBy(t => t.SortGroup2IHeartFirst).ThenBy(t => t.SortGroup2).ThenBy(t => t.SortGroup2IHeart).ThenBy(t => t.SortGroup3).ThenBy(t => t.SortGroup4).ThenBy(t => t.SortGroup5).ThenBy(t => t.SortGroup6).ToArray();

                return showDataList;
            }
            public static bool NewGroupData(ShowData currentRecord, ShowData previousRecord, CMM.TallyReportGroup reportGroup)
            {
                bool newRecord = false;

                switch (reportGroup.GroupByOption)
                {
                    case TallyReport.GROUP_BY_MARKET:
                        if (currentRecord.CMMMarketID != previousRecord.CMMMarketID)
                        {
                            newRecord = true;
                        }
                        break;
                    case TallyReport.GROUP_BY_STATION:
                        if (currentRecord.InternalNielsenStationID != previousRecord.InternalNielsenStationID)
                        {
                            newRecord = true;
                        }
                        break;
                    case TallyReport.GROUP_BY_OWNER:
                    case TallyReport.GROUP_BY_OWNER_IHEART:
                        if (currentRecord.CMMOwnerID != previousRecord.CMMOwnerID)
                        {
                            newRecord = true;
                        }
                        break;
                    case TallyReport.GROUP_BY_FORMAT:
                        if (currentRecord.CMMFormatID != previousRecord.CMMFormatID)
                        {
                            newRecord = true;
                        }
                        break;
                    case TallyReport.GROUP_BY_DEMO:
                        if (currentRecord.StandardDemoID != previousRecord.StandardDemoID)
                        {
                            newRecord = true;
                        }
                        break;
                    case TallyReport.GROUP_BY_DAYPART:
                        if (currentRecord.StandardDayPartID != previousRecord.StandardDayPartID)
                        {
                            newRecord = true;
                        }
                        break;                   
                    case TallyReport.GROUP_BY_ESTIMATE:
                        if (currentRecord.EstimateDefinitionID != previousRecord.EstimateDefinitionID)
                        {
                            newRecord = true;
                        }
                        break;
                }

                return newRecord;
            }

            /***************************************************************************************************************/
            public static ShowData[] SortByType(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int sortByTypeID, TallyReport.Excel.TabBuilder tabGroup, int showOrderLocation)
            {
                switch (sortByTypeID)
                {
                    case TallyReport.TallySortBy.SORT_BY_FORMAT:
                        showDataList = ShowData.SortByFormat(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_STATION:
                        showDataList = ShowData.SortByStation(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_OWNER:
                        showDataList = ShowData.SortByOwner(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_OWNER_IHEART_FIRST:
                        showDataList = ShowData.SortByOwnerIHeartMedia(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_MARKET:
                        showDataList = ShowData.SortByMarket(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_DEMO:
                        showDataList = ShowData.SortByDemo(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_DAYPART:
                        showDataList = ShowData.SortByDaypart(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_ESTIMATE:
                        showDataList = ShowData.SortByEstimate(tallyReportGroup, showDataList, showOrderLocation);
                        break;
                    case TallyReport.TallySortBy.SORT_BY_BOOK:
                        switch (tallyReportGroup.SortByScoreType)
                        {
                            case TallyReport.TallySortBy.SORT_BY_BOOK_AVG:
                                showDataList = ShowData.SortByBookAverage(tallyReportGroup, showDataList, showOrderLocation);
                                break;
                            case TallyReport.TallySortBy.SORT_BY_BOOK_VALUE:
                                showDataList = ShowData.SortByBook(tallyReportGroup, showDataList, showOrderLocation);
                                break;
                            case TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_VALUE:
                                showDataList = ShowData.SortByDifferenceValue(tallyReportGroup, showDataList, showOrderLocation);
                                break;
                            case TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_PERC:
                                showDataList = ShowData.SortByDifferencePercentage(tallyReportGroup, showDataList, showOrderLocation);
                                break;
                            case TallyReport.TallySortBy.SORT_BY_SUMMARY_VALUE:
                                showDataList = ShowData.SortBySummaryValue(tallyReportGroup, showDataList, showOrderLocation, tabGroup.CMMEstimateID);
                                break;

                        }

                        break;
                }

                return showDataList;
            }
            public static ShowData[] SortByFormat(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                CMM.Format[] cmmFormatList = CMM.Format.List();
                cmmFormatList = cmmFormatList.OrderBy(t => t.FormatName).ToArray();

                int showOrder = 0;

                for (int formatCounter = 0; formatCounter < cmmFormatList.Length; formatCounter++)
                {
                    CMM.Format cmmFormat = cmmFormatList[formatCounter];
                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.CMMFormatID == cmmFormat.FormatID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);
                            
                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByStation(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                NielsenStation[] tempStationList = tallyReportGroup.FinalStationList;

                tempStationList = tempStationList.OrderBy(t => t.NielsenStationName).ToArray();

                int showOrder = 0;

                for (int stationCounter = 0; stationCounter < tempStationList.Length; stationCounter++)
                {
                    CMM.NielsenStation nielsenStation = tempStationList[stationCounter];
                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);
                        }
                    }
                }
                return showDataList;

            }
            public static ShowData[] SortByOwner(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                CMM.Owner[] cmmOwnerList = CMM.Owner.List();
                cmmOwnerList = cmmOwnerList.OrderBy(t => t.OwnerName).ToArray();

                int showOrder = 0;

                for (int ownerCounter = 0; ownerCounter < cmmOwnerList.Length; ownerCounter++)
                {
                    CMM.Owner cmmOwner = cmmOwnerList[ownerCounter];
                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.CMMOwnerID == cmmOwner.OwnerID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);

                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByOwnerIHeartMedia(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                CMM.Owner[] cmmOwnerList = CMM.Owner.List();
                cmmOwnerList = cmmOwnerList.OrderBy(t => t.OwnerName).ToArray();

                int showOrder = 0;


                //let's do iHeart
                showOrder++;
                for (int counter = 0; counter < showDataList.Length; counter++)
                {
                    ShowData showData = showDataList[counter];
                    if (showData.CMMOwnerID == Globals.OWNER_IHEARTMEDIA)
                    {
                        showData.SetSortOrderValue( showOrderLocation, showOrder);

                    }
                }
          
                for (int ownerCounter = 0; ownerCounter < cmmOwnerList.Length; ownerCounter++)
                {
                    CMM.Owner cmmOwner = cmmOwnerList[ownerCounter];
                    if (cmmOwner.OwnerID != Globals.OWNER_IHEARTMEDIA)
                    {
                        showOrder++;

                        for (int counter = 0; counter < showDataList.Length; counter++)
                        {
                            ShowData showData = showDataList[counter];
                            if (showData.CMMOwnerID == cmmOwner.OwnerID)
                            {
                                showData.SetSortOrderValue(showOrderLocation, showOrder);

                            }
                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByMarket(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                CMM.Market[] cmmMarketList = CMM.Market.List();
                cmmMarketList = cmmMarketList.OrderBy(t => t.MarketName).ToArray();

                int showOrder = 0;

                for (int marketCounter = 0; marketCounter < cmmMarketList.Length; marketCounter++)
                {
                    CMM.Market cmmMarket = cmmMarketList[marketCounter];
                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.CMMMarketID == cmmMarket.MarketID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);

                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByDemo(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;

                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                {
                    TallyReportGroupDemo groupDemo = tallyReportGroup.DemoList[demoCounter];

                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.StandardDemoID == groupDemo.TallyDemoStandardID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);
                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByDaypart(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;

                for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                {
                    TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.StandardDayPartID == dayPart.TallyDayPartStandardID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);
                        }
                    }
                }

                return showDataList;

            }
            public static ShowData[] SortByEstimate(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;

                for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                {
                    TallyReportGroupEstimate groupEstimate = tallyReportGroup.EstimateList[estimateCounter];

                    showOrder++;

                    for (int counter = 0; counter < showDataList.Length; counter++)
                    {
                        ShowData showData = showDataList[counter];
                        if (showData.EstimateDefinitionID == groupEstimate.TallyEstimateDefinitionID)
                        {
                            showData.SetSortOrderValue(showOrderLocation, showOrder);
                        }
                    }
                }

                return showDataList;

            }

  
            public static ShowData[] SortByBook(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {


                //if for some reason a book isn't sleected
                if (tallyReportGroup.SortNielsenCalendarID == 0)
                {
                    return showDataList;
                }


                CMM.TallyReportGroupDemo tallyReportGroupDemo = new TallyReportGroupDemo(tallyReportGroup.SortByTallyReportGroupDemoID);
                CMM.TallyReportGroupEstimate tallyReportGroupEstimate = new TallyReportGroupEstimate(tallyReportGroup.SortByTallyReportGroupEstimateID);
                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = new TallyReportGroupDayPart(tallyReportGroup.SortByTallyReportGroupDayPartID);

                //now that we ahve the data, we need to find the match in the show data list
                FinalData[] filterFinalDataList = tallyReportGroup.ReportData.FinalDataList;
                filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.NielsenCalendarID == tallyReportGroup.SortNielsenCalendarID);

                if (tallyReportGroup.SortByTallyReportGroupDemoID != 0)
                {
                    filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDemoStandardID == tallyReportGroupDemo.TallyDemoStandardID);
                }

                filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyEstimateDefinitionID == tallyReportGroupEstimate.TallyEstimateDefinitionID);
                filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDayPartStandardID == tallyReportGroupDayPart.TallyDayPartStandardID);

                filterFinalDataList = FinalData.SortSetOrderBasedOnEstimateValue(filterFinalDataList);

                for (int finalDataCounter = 0; finalDataCounter < filterFinalDataList.Length; finalDataCounter++)
                {
                    FinalData finalData = filterFinalDataList[finalDataCounter];

                    for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                    {
                        ShowData showData = showDataList[showDataCounter];
                        bool foundRecord = showData.FoundRecord(finalData.InternalNielsenStationID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);

                        if (foundRecord)
                        {
                            
                            showData.SetSortOrderValue(showOrderLocation, finalData.RankTempOrder, finalData.IsIHeartMedia);
                        }
                    }

                }

                return showDataList;
            }
            public static ShowData[] SortByBookAverage(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;


                CMM.TallyReportGroupDemo tallyReportGroupDemo = new TallyReportGroupDemo(tallyReportGroup.SortByTallyReportGroupDemoID);
                CMM.TallyReportGroupEstimate tallyReportGroupEstimate = new TallyReportGroupEstimate(tallyReportGroup.SortByTallyReportGroupEstimateID);
                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = new TallyReportGroupDayPart(tallyReportGroup.SortByTallyReportGroupDayPartID);

               
                for (int counter = 0; counter < tallyReportGroup.BookDataList.Length; counter++)
                {
                    CMM.TallyReportGroupBook tallyReportGroupBook = tallyReportGroup.BookDataList[counter];


                    if (tallyReportGroupBook.AverageFinalDataList != null)
                    {

                        if ((tallyReportGroup.SortByScoreType == CMM.TallyReport.TallySortBy.SORT_BY_BOOK_AVG) && (tallyReportGroupBook.ShowBookAverage))
                        {

                            //get data to work with
                            FinalData[] filterFinalDataList = tallyReportGroupBook.AverageFinalDataList;
                            filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.BookName == tallyReportGroupBook.AverageBookHeaderName);

                            if (tallyReportGroup.SortByTallyReportGroupDemoID != 0)
                            {
                                filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDemoStandardID == tallyReportGroupDemo.TallyDemoStandardID);
                            }
                            filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyEstimateDefinitionID == tallyReportGroupEstimate.TallyEstimateDefinitionID);
                            filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDayPartStandardID == tallyReportGroupDayPart.TallyDayPartStandardID);


                            //initialize/reset values
                            filterFinalDataList = TallyReportData.Ordering.RankSortInitializeValues(filterFinalDataList);

                            //set the sort
                            filterFinalDataList = FinalData.SortSetOrderBasedOnAverageValue(filterFinalDataList);

                            //now that we ahve the data, we need to find the match in the show data list
                            showOrder = 0;
                            for (int finalDataCounter = 0; finalDataCounter < filterFinalDataList.Length; finalDataCounter++)
                            {
                                FinalData finalData = filterFinalDataList[finalDataCounter];
                                showOrder++;

                                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                {
                                    ShowData showData = showDataList[showDataCounter];
                                    bool foundRecord = false;

                                    switch (tallyReportGroup.SummaryByOption)
                                    {
                                        case TallyReport.SUMMARY_BY_NONE:
                                            foundRecord = showData.FoundRecord(finalData.InternalNielsenStationID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);
                                            break;
                                        case TallyReport.SUMMARY_BY_OWNER:
                                            foundRecord = showData.FoundRecordByOnwer(finalData.CMMOwnerID, finalData.CMMMarketID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);
                                            break;
                                    }

                                    if (foundRecord)
                                    {
                                        showData.SetSortOrderValue(showOrderLocation, finalData.RankTempOrder, finalData.IsIHeartMedia);
                                    }
                                }

                            }
                        }
                    }

                }

                return showDataList;

            }
            public static ShowData[] SortByDifferenceValue(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;

                for (int bookCounter = 0; bookCounter < tallyReportGroup.BookDataList.Length; bookCounter++)
                {
                    TallyReportGroupBook tallyReportGroupBook = tallyReportGroup.BookDataList[bookCounter];

                    if ((tallyReportGroup.SortByScoreType == CMM.TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_VALUE) && (tallyReportGroupBook.CompareHasData))
                    {
                        //get data to work with
                        FinalData[] filterFinalDataList = tallyReportGroupBook.CompareFinalDataList;

                        //initialize/reset values
                        filterFinalDataList = TallyReportData.Ordering.RankSortInitializeValues(filterFinalDataList);

                        //set the sort
                        filterFinalDataList = FinalData.SortSetOrderBasedOnDifferenceValue(filterFinalDataList);

                        //for the book we have to get each set of values (day parts, demos, etc) and then sort by the book
                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            TallyReportGroupDemo groupDemo = tallyReportGroup.DemoList[demoCounter];

                            //now get dayparts
                            for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                            {
                                TallyReportGroupDayPart groupDaypart = tallyReportGroup.DayPartList[dayPartCounter];

                                //now get estimates
                                for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                {
                                    TallyReportGroupEstimate groupEstimate = tallyReportGroup.EstimateList[estimateCounter];


                                    //now that we ahve the data, we need to find the match in the show data list
                                    showOrder = 0;
                                    for (int finalDataCounter = 0; finalDataCounter < filterFinalDataList.Length; finalDataCounter++)
                                    {
                                        FinalData finalData = filterFinalDataList[finalDataCounter];
                                        showOrder++;

                                        for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                        {
                                            ShowData showData = showDataList[showDataCounter];
                                            bool foundRecord = showData.FoundRecord(finalData.InternalNielsenStationID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);

                                            if (foundRecord)
                                            {
                                                showData.SetSortOrderValue(showOrderLocation, finalData.RankTempOrder, finalData.IsIHeartMedia);
                                            }
                                        }

                                    }

                                }
                            }

                        }
                        break;
                    }
                }



                return showDataList;

            }
            public static ShowData[] SortByDifferencePercentage(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;

                for (int bookCounter = 0; bookCounter < tallyReportGroup.BookDataList.Length; bookCounter++)
                {
                    TallyReportGroupBook tallyReportGroupBook = tallyReportGroup.BookDataList[bookCounter];

                    if ((tallyReportGroup.SortByScoreType == CMM.TallyReport.TallySortBy.SORT_BY_BOOK_DIFF_PERC) && (tallyReportGroupBook.CompareHasData))
                    {
                        //get data to work with
                        FinalData[] filterFinalDataList = tallyReportGroupBook.CompareFinalDataList;

                        //initialize/reset values
                        filterFinalDataList = TallyReportData.Ordering.RankSortInitializeValues(filterFinalDataList);

                        //set the sort
                        filterFinalDataList = FinalData.SortSetOrderBasedOnDifferencePercent(filterFinalDataList);

                        //for the book we have to get each set of values (day parts, demos, etc) and then sort by the book
                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            TallyReportGroupDemo groupDemo = tallyReportGroup.DemoList[demoCounter];

                            //now get dayparts
                            for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                            {
                                TallyReportGroupDayPart groupDaypart = tallyReportGroup.DayPartList[dayPartCounter];

                                //now get estimates
                                for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                                {
                                    TallyReportGroupEstimate groupEstimate = tallyReportGroup.EstimateList[estimateCounter];


                                    //now that we ahve the data, we need to find the match in the show data list
                                    showOrder = 0;
                                    for (int finalDataCounter = 0; finalDataCounter < filterFinalDataList.Length; finalDataCounter++)
                                    {
                                        FinalData finalData = filterFinalDataList[finalDataCounter];
                                        showOrder++;

                                        for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                                        {
                                            ShowData showData = showDataList[showDataCounter];
                                            bool foundRecord = showData.FoundRecord(finalData.InternalNielsenStationID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);

                                            if (foundRecord)
                                            {
                                                showData.SetSortOrderValue(showOrderLocation, finalData.RankTempOrder, finalData.IsIHeartMedia);
                                            }
                                        }

                                    }

                                }
                            }

                        }
                        break;
                    }
                }



                return showDataList;

            }
            public static ShowData[] SortBySummaryValue(CMM.TallyReportGroup tallyReportGroup, ShowData[] showDataList, int showOrderLocation, int estimateID)
            {
                int showOrder = 0;


                CMM.TallyReportGroupDemo tallyReportGroupDemo = new TallyReportGroupDemo(tallyReportGroup.SortByTallyReportGroupDemoID);
                CMM.TallyReportGroupEstimate tallyReportGroupEstimate1 = new TallyReportGroupEstimate(tallyReportGroup.SortByTallyReportGroupEstimateID);
                CMM.TallyReportGroupDayPart tallyReportGroupDayPart = new TallyReportGroupDayPart(tallyReportGroup.SortByTallyReportGroupDayPartID);

                int tallyEstimateDefinitionID = tallyReportGroupEstimate1.TallyEstimateDefinitionID;
                tallyEstimateDefinitionID = estimateID;

                for (int counter = 0; counter < tallyReportGroup.BookDataList.Length; counter++)
                {
                    CMM.TallyReportGroupBook tallyReportGroupBook = tallyReportGroup.BookDataList[counter];


                    if (tallyReportGroupBook.SummaryDataList != null)
                    {


                        //get data to work with
                        FinalData[] filterFinalDataList = tallyReportGroupBook.SummaryDataList;
                        filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.NielsenCalendarID == tallyReportGroup.SortNielsenCalendarID);

                        if (tallyReportGroup.SortByTallyReportGroupDemoID != 0)
                        {
                            filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDemoStandardID == tallyReportGroupDemo.TallyDemoStandardID);
                        }
                        filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                        filterFinalDataList = Array.FindAll(filterFinalDataList, x => x.TallyDayPartStandardID == tallyReportGroupDayPart.TallyDayPartStandardID);


                        //initialize/reset values
                        filterFinalDataList = TallyReportData.Ordering.RankSortInitializeValues(filterFinalDataList);

                        //set the sort
                        filterFinalDataList = FinalData.SortSetOrderBasedOnSummaryTotalValue(filterFinalDataList);

                        //now that we ahve the data, we need to find the match in the show data list
                        showOrder = 0;
                        for (int finalDataCounter = 0; finalDataCounter < filterFinalDataList.Length; finalDataCounter++)
                        {
                            FinalData finalData = filterFinalDataList[finalDataCounter];
                            showOrder++;

                            for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                            {
                                ShowData showData = showDataList[showDataCounter];
                                bool foundRecord = showData.FoundRecordByOnwer(finalData.CMMOwnerID, finalData.CMMMarketID, finalData.TallyDemoStandardID, finalData.TallyDayPartStandardID, finalData.TallyEstimateDefinitionID);

                                if (foundRecord)
                                {
                                    showData.SetSortOrderValue(showOrderLocation, finalData.RankTempOrder, finalData.IsIHeartMedia);
                                }
                            }

                        }

                    }

                }

                return showDataList;

            }

            /***************************************************************************************************************/

            /***************************************************************************************************************/
            public static bool FoundRecord(ShowData showData, int internalNielsenStationID, int standardDemoID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool recordFound = true;

                if (showData.StandardDemoID != standardDemoID)
                {
                    recordFound = false;
                }
               
                if (showData.StandardDayPartID != tallyDayPartStandardID)
                {
                    recordFound = false;
                }
                if (showData.EstimateDefinitionID != tallyEstimateDefinitionID)
                {
                    recordFound = false;
                }

                if (showData.InternalNielsenStationID != internalNielsenStationID)
                {
                    recordFound = false;
                }

                return recordFound;
            }
            public bool FoundRecord(int internalNielsenStationID, int standardDemoID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool recordFound = FoundRecord(this, internalNielsenStationID, standardDemoID, tallyDayPartStandardID, tallyEstimateDefinitionID);

                return recordFound;
            }
            /***************************************************************************************************************/

            public static bool FoundRecordByOwner(ShowData showData, int cmmOwnerID, int cmmMarketID, int standardDemoID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool recordFound = true;

                if (showData.CMMMarketID != cmmMarketID)
                {
                    recordFound = false;
                }

                if (showData.StandardDemoID != standardDemoID)
                {
                    recordFound = false;
                }
                
                if (showData.StandardDayPartID != tallyDayPartStandardID)
                {
                    recordFound = false;
                }
                if (showData.EstimateDefinitionID != tallyEstimateDefinitionID)
                {
                    recordFound = false;
                }

                if (showData.CMMOwnerID != cmmOwnerID)
                {
                    recordFound = false;
                }

                return recordFound;
            }

            public bool FoundRecordByOnwer(int ownerID, int marketID, int standardDemoID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool recordFound = FoundRecordByOwner(this, ownerID, marketID, standardDemoID, tallyDayPartStandardID, tallyEstimateDefinitionID);

                return recordFound;
            }
            /***************************************************************************************************************/

            public void SetSortOrderValue(int showOrderLocation, int showOrderValue, bool isHeartMedia = false)
            {
                switch (showOrderLocation)
                {
                    case 1:
                        this.SortGroup1 = showOrderValue;

                        if (isHeartMedia)
                        {
                            this.SortGroup1IHeart = 0;
                        }
                        break;
                    case 2:
                        this.SortGroup2 = showOrderValue;
                        if (isHeartMedia)
                        {
                            this.SortGroup2IHeart = 0;
                        }
                        break;
                    case 3:
                        this.SortGroup3 = showOrderValue;
                        break;
                    case 4:
                        this.SortGroup4 = showOrderValue;
                        break;
                    case 5:
                        this.SortGroup5 = showOrderValue;
                        break;
                    case 6:
                        this.SortGroup6 = showOrderValue;
                        break;
                }
            }

            public static ShowData[] SetSortOrderValueIHeartFirst(ShowData[] showDataList, int showOrderLocation)
            {
                for (int counter = 0; counter < showDataList.Length; counter++)
                {
                    ShowData showData = showDataList[counter];

                    switch (showOrderLocation)
                    {
                        case 1:
                            if (showData.CMMOwnerID == Globals.OWNER_IHEARTMEDIA)
                            {
                                showData.SortGroup1IHeartFirst = 0;
                                
                            }
                            break;
                        case 2:
                            if (showData.CMMOwnerID == Globals.OWNER_IHEARTMEDIA)
                            {
                                showData.SortGroup2IHeartFirst = 0;

                            }
                            break;                       
                    }
                }

                return showDataList;


            }
            public static ShowData[] SortRankInitializeOrder(ShowData[] showDataList, int showOrderLocation)
            {

                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                {
                    ShowData showData = showDataList[showDataCounter]; ;
                    showData.SetSortOrderValue(showOrderLocation, 9999999);
                }

                return showDataList;
            }
            public static ShowData[] SortRankFinalizeOrder(ShowData[] showDataList, int showOrderLocation)
            {
                int showOrder = 0;
                for (int showDataCounter = 0; showDataCounter < showDataList.Length; showDataCounter++)
                {
                    showOrder++;
                    ShowData showData = showDataList[showDataCounter]; ;
                    showData.SetSortOrderValue(showOrderLocation, showOrder);
                }

                return showDataList;
            }

        }
        public class DataSet
        {

            //the variable to store the tally data
            public TallyEstimate DION_DELETE_TallyEstimateResults = null;

            public string BookName = "";
            //dion_delete public string DionDateRange = ""; //dionx

            public bool HasSummaryData = false;
            public bool HasBookAverageData = false;
            public NielsenCalendar[] BookAverageNielseCalendarList = null;

            public bool MetroSegmentOfAudience = false;

            public TallyReportGroupDayPart DayPart = null; //eg MF 9am-12pm
            public int TallyDayPartStandardID = 0;
            public string DayPartName = "";

            public string EstimateType = ""; //eg aqh_share
            public int TallyEstimateDefinitionID = 0;

            public string EthnicName = ""; //eg All, White, Hispanic, Other
            public int TallyDemoStandardID = 0;
            public CMM.NielsenCalendar NielsenCalendar = new NielsenCalendar();

            public int TallyReportGroupBookID = 0;
            public bool IsTotal = false;
            public int CMMMarketID = 0;
            public int NielsenMarketID = 0;

            public TallyBook[] TallyBookList = null;

            //data details
            public int BookMonth = 0;
            public int BookWeek = 0;
            public int BookYear = 0;
            public int BookQuarter = 0;
            public bool IsFullBook = false;

            //dion_delete public bool HasDifferenceData = false;
            //dion_delete public string CompareBook1NameDION = ""; //dionx - old vers
            //dion_delete public string CompareBook2Name = "";//dionx - old vers

            //dion_delete  public NielsenCalendar CompareNielsenCalendar1 = new NielsenCalendar();
            //dion_delete public NielsenCalendar CompareNielsenCalendar2 = new NielsenCalendar();


            public bool ComputedAverageData = false;

            ///dion_delete       public int AverageTracker = 0;

            //for filtering
            public bool ValidRecord = false;
            public bool SuccessFullData = false;


            public DataSet()
            {

            }

            public static DataSet[] InitializeList(DataSet[] dataSetList)
            {
                for (int counter = 0; counter < dataSetList.Length; counter++)
                {
                    dataSetList[counter] = new DataSet();
                }
                return dataSetList;
            }
        }

        public class FinalData
        {
            //this will store all the data after it has been fully expanded

            public int UniqueID = 0; //thi is a unique value so we can quickly match back matches.

            //variables for sortable/filtering options
            public int CMMMarketID = 0;
            public int CMMFormatID = 0;
            public int CMMOwnerID = 0;
            public int NielsenMarketID = 0;
            public int InternalNielsenStationID = 0;
            public int TallyDemoStandardID = 0;
            public int TallyDayPartStandardID = 0;
            public int TallyEstimateDefinitionID = 0;
            public bool IsIHeartMedia = false;

            //needed for comparisons/filters
            public int TallyBookID = 0;
            public string BookName = "";
            public int BookWeek = 0;
            public int NielsenCalendarID = 0;

            public bool TallyAverageData = false;
            public int TallyReportGroupBookID = 0;



            public int DataType = 0;    //eg  TALLLY_DATA_TYPE_STATION
            public bool IsTotal = false;

            public double Value = -1; //the actual value //dion temp move back to 0
            public string TextValue = "";


            //Values for Ranking
            public long RankTempValue = 0; //this is a standard rank value
            public int RankTempOrder = 0;
            public bool RankTempOrderTie = false;
            public bool RankIgnore = false;


            public double AQHPummValue = 0;
            public double AQHPummPersons = 0;
            public bool AQHData = false;

            //for ranking and differences (standard scores)
            #region
            /* values */
            public int MarketRank = 0;
            public bool MarketRankTie = false;

            public int ReportRank = 0;
            public bool ReportRankTie = false;

            /* avgs */
            public int AverageMarketRank = -1;
            public bool AverageMarketRankTie = false;

            public int AverageReportRank = -1;
            public bool AverageReportRankTie = false;








            public int GroupByAllStationsRank = 0;
            public bool GroupByAllStationsRankTie = false;

            public int GroupByVisibleStationsRank = 0;
            public bool GroupByVisibleStationsRankTie = false;

            /* differences */
            public int  CompareDifferenceValueMarketRank = -1;
            public bool CompareDifferenceValueMarketRankTie = false;
            public int CompareDifferenceValueMarketRankChange = 0;

            public int CompareDifferenceValueReportRank = -1;
            public bool CompareDifferenceValueReportRankTie = false;
            public int CompareDifferenceValueReportRankChange = 0;


            public int CompareDifferencePercentageMarketRank = -1;
            public bool CompareDifferencePercentageMarketRankTie = false;

            public int CompareDifferencePercentageReportRank = -1;
            public bool CompareDifferencePercentageReportRankTie = false;









            public int  GroupByDifferenceAllStationsValueRank = -1;
            public bool GroupByDifferenceAllStationsValueRankTie = false;
            public int  GroupByDifferenceAllStationsValueRankChange = 0;

            public int  GroupByDifferenceVisibleStationsValueRank = -1;
            public bool GroupByDifferenceVisibleStationsValueRankTie = false;
            public int  GroupByDifferenceVisibleStationsValueRankChange = 0;







            public int  GroupByDifferenceAllStationsPerecentRank = -1;
            public bool GroupByDifferenceAllStationsPerecentRankTie = false;

            public int  GroupByDifferenceVisibleStationsPerecentRank = -1;
            public bool GroupByDifferenceVisibleStationsPerecentRankTie = false;




            public int GroupByAverageAllStationsRank = -1;
            public bool GroupByAverageAllStationsRankTie = false;

            public int GroupByAverageVisibleStationsRank = -1;
            public bool GroupByAverageVisibleStationsRankTie = false;
            #endregion



            //dion_delete_
           // public int CompleteReportAllStationsRank = 0;
            //public bool CompleteReportAllStationsRankTie = false;

//            public int CompleteReportVisibleStationsRank = 0;
  //          public bool CompleteReportVisibleStationsRankTie = false;

    //        public int CompleteReportAverageAllStationsRank = -1;
      //      public bool CompleteReportAverageAllStationsRankTie = false;

        //    public int CompleteReportAverageVisibleStationsRank = -1;
          //  public bool CompleteReportAverageVisibleStationsRankTie = false;


            //for Summary
            #region
            public int SummaryNumRecords = 0;
            public double SummaryAQHPumm = 0;

            public double SummaryAvgValue = 0;
            public double SummaryTotalValue = 0;

            public int SummaryTotalRank = 0;
            public bool SummaryTotalRankTie = false;

            public int SummaryAvgRank = 0;
            public bool SummaryAvgRankTie = false;
            #endregion

            //for Book Averages
            #region
            public int AverageNumRecords = 0;
            public double AverageTotalValue = 0;
            public double AverageFinalValue = -999999;


            public int AverageGroupIndex = 0; //used to keep track of the index groups
            #endregion


            //for DIFFERENCE values
            #region
            public double DifferenceAvgPercentage = 0; //keep
               public double DifferenceAvgValue = 0;
            public bool CalculatedDifferenceAvgValue = false; //dion keep?
            public int DifferenceAvgRank = 0;
            public double DifferenceTotalPercentage = 0;
            public double DifferenceTotalValue = 0;
            public int DifferenceTotalRank = 0;
            public double DifferencePercentage = 0;
            public double DifferenceValue = 0;
            public bool CalculatedDifferenceValue = false;


     //dion_delete       public bool HasDifferenceData = false;
     //dion_delete       public string DifferenceBookName = "";
            #endregion



            //filtering options
            public bool ValidRecord = false;
            public bool ValidStation = false;   //this is so we can do complete stats
            public int DupeCheckValue = 0;

            public FinalData()
            {

            }


            public static FinalData[] InitializeArray(FinalData[] finalDataList, bool validRecord)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    finalDataList[counter] = new FinalData();
                    finalDataList[counter].ValidRecord = validRecord;
                }
                return finalDataList;
            }
            

       
            public static bool FoundRecord(FinalData finalData, int cmmMarketID, int internalNielsenStationID, int tallyDemoStandardID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool foundRecord = true;

                if (finalData.CMMMarketID != cmmMarketID)
                {
                    foundRecord = false;
                }

                if (finalData.InternalNielsenStationID != internalNielsenStationID)
                {
                    foundRecord = false;
                }

                if (finalData.TallyDemoStandardID != tallyDemoStandardID)
                {
                    foundRecord = false;
                }
               
                if (finalData.TallyDayPartStandardID != tallyDayPartStandardID)
                {
                    foundRecord = false;
                }

                if (finalData.TallyEstimateDefinitionID != tallyEstimateDefinitionID)
                {
                    foundRecord = false;
                }

                return foundRecord;
            }
            public static bool FoundRecordByOwner(FinalData finalData, int cmmMarketID, int cmmOwnerID, int tallyDemoStandardID, int tallyDayPartStandardID, int tallyEstimateDefinitionID)
            {
                bool foundRecord = true;

                if (finalData.CMMMarketID != cmmMarketID)
                {
                    foundRecord = false;
                }

                if (finalData.CMMOwnerID != cmmOwnerID)
                {
                    foundRecord = false;
                }

                if (finalData.TallyDemoStandardID != tallyDemoStandardID)
                {
                    foundRecord = false;
                }
                
                if (finalData.TallyDayPartStandardID != tallyDayPartStandardID)
                {
                    foundRecord = false;
                }

                if (finalData.TallyEstimateDefinitionID != tallyEstimateDefinitionID)
                {
                    foundRecord = false;
                }

                return foundRecord;
            }
   

            public static FinalData[] FilterOutBookData(FinalData[] finalDataList, int nielseCalendarID)
            {
                if (finalDataList ==null)
                {
                    return finalDataList;
                }
                FinalData[] filteredList = Array.FindAll(finalDataList, x => x.NielsenCalendarID == nielseCalendarID);
                return filteredList;
            }
         
            public static FinalData GetFinalData(FinalData[] finalDataList, int cmmMarketID, int internalNieslenStationID, int tallyEstimateDefinitionID, int tallyDataPullDayPartStandardID, int tallyDemoStandardID, int ownerID, bool totalRecord)
            {
                FinalData noFinalData = new FinalData();
                noFinalData.TallyEstimateDefinitionID = tallyEstimateDefinitionID;
                noFinalData.Value = -1;//DION was 0

                if (finalDataList == null)
                {
                    return noFinalData;

                }
                FinalData[] filteredList = finalDataList;

                if (tallyEstimateDefinitionID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                }

                if (tallyDataPullDayPartStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDayPartStandardID == tallyDataPullDayPartStandardID);
                }

                if (tallyDemoStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                }


                if (ownerID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMOwnerID == ownerID);
                }


                if (!totalRecord)
                {
                    if (internalNieslenStationID > 0)
                    {
                        filteredList = Array.FindAll(filteredList, x => x.InternalNielsenStationID == internalNieslenStationID);
                    }
                }




                if (filteredList.Length > 0)
                {
                    return filteredList[0];
                }
                else
                {

                    return noFinalData;
                }


            }



            public static FinalData GetFinalDataByOwner(FinalData[] finalDataList, int cmmMarketID, int cmmOwnerID, int tallyEstimateDefinitionID, int tallyDataPullDayPartStandardID, int tallyDemoStandardID)
            {
                FinalData noFinalData = new FinalData();
                noFinalData.Value = 0; //dion -1;

                if (finalDataList == null)
                {
                    return noFinalData;

                }
                FinalData[] filteredList = finalDataList;

                //get rid of nnielsen staitno data
                filteredList = Array.FindAll(filteredList, x => x.InternalNielsenStationID == 0);

                if (cmmMarketID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMMarketID == cmmMarketID);
                }

                if (cmmOwnerID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMOwnerID == cmmOwnerID);
                }

                if (tallyEstimateDefinitionID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                }

                if (tallyDataPullDayPartStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDayPartStandardID == tallyDataPullDayPartStandardID);
                }

                if (tallyDemoStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                }

               
                if (filteredList.Length > 0)
                {
                    return filteredList[0];
                }
                else
                {

                    return noFinalData;
                }


            }
            public static FinalData[] SetUniqueID(FinalData[] finalDataList)
            {
                int uniqueID = 0;
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    uniqueID++;
                    finalData.UniqueID = uniqueID;
                }

                return finalDataList;
            }



            /*********************************************************************************************************/
            /*********************************************************************************************************/
            /*   VALUE RANK OPTIONS */
            /*********************************************************************************************************/
            /*********************************************************************************************************/
            #region
            public static void SetRanks(TallyReportGroup tallyReportGroup, CMM.Format[] formatList)
            {
                FinalData[] rankDataList = null;
                FinalData[] marketDataList = null;
                FinalData[] averageRankDataList = null;
                FinalData[] compareReportRankDataList = null;
                FinalData[] compareMarketRankDataList = null;

                int tallyDemoStandardID = 0;
                int tallyDayPartStandardID = 0;
                int tallyEstimateDefinitionID = 0;
                int nielsenCalendarID = 0;
                bool splitFormat = false;
                CMM.TallyEstimateDefinition[] estimateDefinitionList = CMM.TallyEstimateDefinition.List();


                if (tallyReportGroup.FormatSeperateFile)
                {
                    splitFormat = true;
                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT)
                {
                    splitFormat = true;
                }

                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                {
                    CMM.TallyReportGroupDemo reportGroupDemo = tallyReportGroup.DemoList[demoCounter];
                    tallyDemoStandardID = reportGroupDemo.TallyDemoStandardID;

                    Console.WriteLine("RANKING -- DEMO #" + (demoCounter + 1) + " of " + tallyReportGroup.DemoList.Length);

                    for (int daypartCounter = 0; daypartCounter <  tallyReportGroup.DayPartList.Length; daypartCounter++)
                    {
                        CMM.TallyReportGroupDayPart reportGroupDaypart = tallyReportGroup.DayPartList[daypartCounter];
                        tallyDayPartStandardID = reportGroupDaypart.TallyDayPartStandardID;

                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            CMM.TallyReportGroupEstimate reportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];
                            tallyEstimateDefinitionID = reportGroupEstimate.TallyEstimateDefinitionID;
                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.Find(estimateDefinitionList, tallyEstimateDefinitionID);
                            
                            for (int groupBookCounter = 0; groupBookCounter < tallyReportGroup.BookDataList.Length; groupBookCounter++)
                            {
                                CMM.TallyReportGroupBook reportGroupBook = tallyReportGroup.BookDataList[groupBookCounter];

                                if (reportGroupBook.HasQuarterData)
                                {
                                    for (int quarterCounter = 0; quarterCounter < reportGroupBook.QuartersList.Length; quarterCounter++)
                                    {
                                        CMM.TallyReport.Quarters tallyQuarter = reportGroupBook.QuartersList[quarterCounter];

                                        //Initiialize the list
                                        rankDataList = tallyReportGroup.ReportData.FinalDataList;
                                        marketDataList = tallyReportGroup.ReportData.FinalDataList;
                                        averageRankDataList = reportGroupBook.AverageFinalDataList;
                                        compareReportRankDataList = reportGroupBook.CompareFinalDataList;
                                        compareMarketRankDataList = reportGroupBook.CompareFinalDataList;

                                        //filter out the options
                                        rankDataList = Array.FindAll(rankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);

                                        rankDataList = Array.FindAll(rankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                                        rankDataList = Array.FindAll(rankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                                        //for AVERAGE/COMPARE we don't sort out BOOK
                                        rankDataList = Array.FindAll(rankDataList, x => x.NielsenCalendarID == tallyQuarter.ComputedNielsenCalendarID);
                                        marketDataList = Array.FindAll(marketDataList, x => x.NielsenCalendarID == tallyQuarter.ComputedNielsenCalendarID);

                                        //for MARKET data, we don't sort out the station
                                        rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.ValidStation == true);
                                        compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.ValidStation == true);


                                        FinalData[] checkFinalData = Array.FindAll(marketDataList, x => x.MarketRank == 1);

                                        if (reportGroupBook.ShowReportRank)
                                        {
                                            SetReportRank(tallyReportGroup, rankDataList);
                                        }

                                        if ((1 == 0) && (reportGroupBook.CompareHasData))
                                        {
                                            SetCompareDifferenceValueReportRank(reportGroupBook, compareReportRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                            SetCompareDifferencePercentageReportRank(reportGroupBook, compareReportRankDataList, rankDataList);
                                        }

                                        if ((1 == 0) && (reportGroupBook.ShowAverageReportRank))
                                        {
                                            SetAverageReportRank(reportGroupBook, averageRankDataList, rankDataList);
                                        }

                                    }
                                }
                                else
                                {
                                    for (int calendarCounter = 0; calendarCounter < reportGroupBook.NielsenCalenderList.Length; calendarCounter++)
                                    {
                                        CMM.NielsenCalendar nielsenCalendar = reportGroupBook.NielsenCalenderList[calendarCounter];
                                        nielsenCalendarID = nielsenCalendar.NielsenCalendarID;

                                        if (splitFormat)
                                        {
                                            for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                                            {
                                                CMM.Format cmmFormat = formatList[formatCounter];

                                                //Initiialize the list
                                                rankDataList = tallyReportGroup.ReportData.FinalDataList;
                                                averageRankDataList = reportGroupBook.AverageFinalDataList;
                                                compareReportRankDataList = reportGroupBook.CompareFinalDataList;

                                                rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);
                                                averageRankDataList = Array.FindAll(averageRankDataList, x => x.ValidStation == true);
                                                compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.ValidStation == true);

                                                //filter out the options
                                                rankDataList = Array.FindAll(rankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                                averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                                compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);

                                                rankDataList = Array.FindAll(rankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                                averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                                compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                                                rankDataList = Array.FindAll(rankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                                averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                                compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                                                rankDataList = Array.FindAll(rankDataList, x => x.NielsenCalendarID == nielsenCalendarID);

                                                averageRankDataList = Array.FindAll(averageRankDataList, x => x.CMMFormatID == cmmFormat.FormatID);

                                                if (reportGroupBook.ShowReportRank)
                                                {
                                                    CMM.TallyReportData.FinalData[] formatRankDataList = Array.FindAll(rankDataList, x => x.CMMFormatID == cmmFormat.FormatID);

                                                    SetReportRank(tallyReportGroup, formatRankDataList);
                                                }

                                                if ((calendarCounter == 0) && (reportGroupBook.CompareHasData))
                                                {
                                                    if (compareMarketRankDataList != null)
                                                    {

                                                        SetCompareDifferenceValueMarketRank(reportGroupBook, compareMarketRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                                        SetCompareDifferenceValueReportRank(reportGroupBook, compareReportRankDataList, tallyReportGroup.ReportData.FinalDataList);

                                                        SetCompareDifferencePercentageMarketRank(reportGroupBook, compareMarketRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                                        SetCompareDifferencePercentageReportRank(reportGroupBook, compareReportRankDataList, rankDataList);
                                                    }
                                                }

                                                //we only need to do the average once
                                                if ((calendarCounter == 0) && (reportGroupBook.ShowAverageReportRank))
                                                {
                                                    if (averageRankDataList != null)
                                                    {
                                                        SetAverageReportRank(reportGroupBook, averageRankDataList, rankDataList);
                                                    }
                                                }


                                                if (reportGroupBook.ShowMarketRank)
                                                {

                                                    for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                                    {
                                                        /*Console.WriteLine("MARKET -------- MARKET #" + (marketCounter + 1) + " of " + tallyReportGroup.FinalMarketList.Length);*/

                                                        CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                                                        TallyReportData.FinalData[] filteredMarketData = Array.FindAll(rankDataList, x => x.CMMMarketID == cmmMarket.MarketID);
                                                        SetMarketRank(tallyReportGroup, filteredMarketData, estimateDefinition.TotalRecord);
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            //Initiialize the list
                                            rankDataList = tallyReportGroup.ReportData.FinalDataList;
                                            marketDataList = tallyReportGroup.ReportData.FinalDataList;
                                            averageRankDataList = reportGroupBook.AverageFinalDataList;
                                            compareReportRankDataList = reportGroupBook.CompareFinalDataList;
                                            compareMarketRankDataList = reportGroupBook.CompareFinalDataList;

                                            //filter out the options
                                            rankDataList = Array.FindAll(rankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                            marketDataList = Array.FindAll(marketDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                            averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                            compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                            compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);

                                            rankDataList = Array.FindAll(rankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                            marketDataList = Array.FindAll(marketDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                            averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                            compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                            compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                                            rankDataList = Array.FindAll(rankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                            marketDataList = Array.FindAll(marketDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                            averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                            compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                            compareMarketRankDataList = Array.FindAll(compareMarketRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                                            //for AVERAGE/COMPARE we don't sort out BOOK
                                            rankDataList = Array.FindAll(rankDataList, x => x.NielsenCalendarID == nielsenCalendarID);
                                            marketDataList = Array.FindAll(marketDataList, x => x.NielsenCalendarID == nielsenCalendarID);

                                            //for MARKET data, we don't sort out the station
                                            rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);
                                            averageRankDataList = Array.FindAll(averageRankDataList, x => x.ValidStation == true);
                                            compareReportRankDataList = Array.FindAll(compareReportRankDataList, x => x.ValidStation == true);


                                            FinalData[] checkFinalData = Array.FindAll(marketDataList, x => x.MarketRank == 1);

                                            if (reportGroupBook.ShowReportRank)
                                            {
                                                SetReportRank(tallyReportGroup, rankDataList);
                                            }

                                            if ((calendarCounter == 0) && (reportGroupBook.CompareHasData))
                                            {
                                                SetCompareDifferenceValueReportRank(reportGroupBook, compareReportRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                                SetCompareDifferencePercentageReportRank(reportGroupBook, compareReportRankDataList, rankDataList);
                                            }

                                            if ((calendarCounter == 0) && (reportGroupBook.ShowAverageReportRank))
                                            {
                                                SetAverageReportRank(reportGroupBook, averageRankDataList, rankDataList);
                                            }

                                        }
                                    }
                                }
                            }
                        }

                    }
                }

            }
            public static void SetMarketRanks(TallyReportGroup tallyReportGroup)
            {
                FinalData[] marketDataList = null;
                FinalData[] averageRankDataList = null;
                FinalData[] compareRankDataList = null;

                int tallyDemoStandardID = 0;
                int tallyDayPartStandardID = 0;
                int tallyEstimateDefinitionID = 0;
                int nielsenCalendarID = 0;
                bool splitFormat = false;
                CMM.TallyEstimateDefinition[] tallyEstimateDefinitionList = CMM.TallyEstimateDefinition.List();

                if (tallyReportGroup.FormatSeperateFile)
                {
                    splitFormat = true;
                }

                if (tallyReportGroup.SeperateTabBy == TallyReport.SEPERATE_TAB_BY_FORMAT)
                {
                    splitFormat = true;
                }

                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                {
                    CMM.TallyReportGroupDemo reportGroupDemo = tallyReportGroup.DemoList[demoCounter];
                    tallyDemoStandardID = reportGroupDemo.TallyDemoStandardID;

                    Console.WriteLine("RANKING -- DEMO #" + (demoCounter + 1) + " of " + tallyReportGroup.DemoList.Length);

                    for (int daypartCounter = 0; daypartCounter < tallyReportGroup.DayPartList.Length; daypartCounter++)
                    {
                        CMM.TallyReportGroupDayPart reportGroupDaypart = tallyReportGroup.DayPartList[daypartCounter];
                        tallyDayPartStandardID = reportGroupDaypart.TallyDayPartStandardID;

                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            CMM.TallyReportGroupEstimate reportGroupEstimate = tallyReportGroup.EstimateList[estimateCounter];
                            tallyEstimateDefinitionID = reportGroupEstimate.TallyEstimateDefinitionID;
                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.Find(tallyEstimateDefinitionList, tallyEstimateDefinitionID);

                            for (int groupBookCounter = 0; groupBookCounter < tallyReportGroup.BookDataList.Length; groupBookCounter++)
                            {
                                CMM.TallyReportGroupBook reportGroupBook = tallyReportGroup.BookDataList[groupBookCounter];

                                if (reportGroupBook.HasQuarterData)
                                {
                                    for (int quarterCounter = 0; quarterCounter < reportGroupBook.QuartersList.Length; quarterCounter++)
                                    {
                                        CMM.TallyReport.Quarters tallyQuarter = reportGroupBook.QuartersList[quarterCounter];

                                        //intialize the list
                                        marketDataList = tallyReportGroup.ReportData.FinalDataList;
                                        averageRankDataList = reportGroupBook.AverageFinalDataList;
                                        compareRankDataList = reportGroupBook.CompareFinalDataList;

                                        //filter out demo
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);

                                        //filter out daypart
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                                        //filter out estimate
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                                        //for AVERAGE/COMPARE we don't sort out BOOK
                                        marketDataList = Array.FindAll(marketDataList, x => x.NielsenCalendarID == tallyQuarter.ComputedNielsenCalendarID);

                                        //do traditional
                                        FinalData[] checkFinalData = Array.FindAll(marketDataList, x => x.MarketRank == 1);

                                        if (checkFinalData.Length == 0)
                                        {
                                            SetMarketRank(tallyReportGroup, marketDataList, estimateDefinition.TotalRecord);
                                        }

                                    }
                                }
                                else
                                {

                                    for (int calendarCounter = 0; calendarCounter < reportGroupBook.NielsenCalenderList.Length; calendarCounter++)
                                    {
                                        CMM.NielsenCalendar nielsenCalendar = null;


                                        if (reportGroupBook.HasBookAverageData)
                                        {
                                            nielsenCalendar = new NielsenCalendar(53);
                                            nielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                            calendarCounter = reportGroupBook.NielsenCalenderList.Length;
                                        }
                                        else
                                        {
                                            nielsenCalendar = reportGroupBook.NielsenCalenderList[calendarCounter];
                                            nielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                        }


                                        //intialize the list
                                        marketDataList = tallyReportGroup.ReportData.FinalDataList;
                                        averageRankDataList = reportGroupBook.AverageFinalDataList;
                                        compareRankDataList = reportGroupBook.CompareFinalDataList;

                                        //filter out demo
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyDemoStandardID == tallyDemoStandardID);

                                        //filter out daypart
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                                        //filter out estimate
                                        marketDataList = Array.FindAll(marketDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        averageRankDataList = Array.FindAll(averageRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                                        compareRankDataList = Array.FindAll(compareRankDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                                        //for AVERAGE/COMPARE we don't sort out BOOK
                                        marketDataList = Array.FindAll(marketDataList, x => x.NielsenCalendarID == nielsenCalendarID);

                                        //for MARKET data, we don't sort out the station
                                        //do nothing

                                        if (!splitFormat)
                                        {
                                            //do traditional
                                            FinalData[] checkFinalData = Array.FindAll(marketDataList, x => x.MarketRank == 1);

                                            if (checkFinalData.Length == 0)
                                            {
                                                SetMarketRank(tallyReportGroup, marketDataList, estimateDefinition.TotalRecord);
                                            }

                                            if ((calendarCounter == 0) && (reportGroupBook.CompareHasData))
                                            {

                                                SetCompareDifferenceValueMarketRank(reportGroupBook, compareRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                                SetCompareDifferencePercentageMarketRank(reportGroupBook, compareRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                            }
                                        }
                                        if (splitFormat)
                                        {
                                            for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                            {
                                                CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[formatCounter];

                                                if (formatCounter == 0)
                                                {
                                                    marketDataList = Array.FindAll(marketDataList, x => x.ValidStation == true);
                                                    averageRankDataList = Array.FindAll(averageRankDataList, x => x.ValidStation == true);



                                                    averageRankDataList = Array.FindAll(averageRankDataList, x => x.CMMFormatID == cmmFormat.FormatID);


                                                    if ((calendarCounter == 0) && (reportGroupBook.CompareHasData))
                                                    {
                                                        if (compareRankDataList != null)
                                                        {

                                                            SetCompareDifferenceValueMarketRank(reportGroupBook, compareRankDataList, tallyReportGroup.ReportData.FinalDataList);

                                                            SetCompareDifferencePercentageMarketRank(reportGroupBook, compareRankDataList, tallyReportGroup.ReportData.FinalDataList);
                                                        }
                                                    }

                                                    if (reportGroupBook.ShowMarketRank)
                                                    {

                                                        for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                                        {
                                                            /*Console.WriteLine("MARKET -------- MARKET #" + (marketCounter + 1) + " of " + tallyReportGroup.FinalMarketList.Length);*/

                                                            CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                                                            TallyReportData.FinalData[] filteredMarketData = Array.FindAll(marketDataList, x => x.CMMMarketID == cmmMarket.MarketID);
                                                            SetMarketRank(tallyReportGroup, filteredMarketData, estimateDefinition.TotalRecord);
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                            }

                        }
                    }
                }
            }

            public static void FilterReportData(TallyReportGroup tallyReportGroup)
            {
                CMM.TallyReportData.FinalData[] reportFinalDataList = tallyReportGroup.ReportData.FinalDataList;
                bool doFilter = false;
                CMM.TallyReportGroupStation[] tallyReportGroupOwnerList = new TallyReportGroupStation[0];
                CMM.TallyReportGroupStation[] tallyReportGroupFormatList = new TallyReportGroupStation[0];
                CMM.TallyReportGroupStation[] tallyReportGroupStationList = new TallyReportGroupStation[0];
                CMM.NielsenStation[] nielsenStationList = tallyReportGroup.FinalStationList;

                if (tallyReportGroup.OwnerOption == 2)
                {
                   tallyReportGroupOwnerList = CMM.TallyReportGroupStation.OwnerListByTab(tallyReportGroup.TallyReportGroupID);
                    doFilter = true;
                }

                if (tallyReportGroup.FormatOption == 2)
                {
                    tallyReportGroupFormatList = CMM.TallyReportGroupStation.FormatListByTab(tallyReportGroup.TallyReportGroupID);
                    doFilter = true;
                }

                if (tallyReportGroup.StationOption==2)
                {
                    tallyReportGroupStationList = CMM.TallyReportGroupStation.StationListByTab(tallyReportGroup.TallyReportGroupID);
                    doFilter = true;
                }

                //if we don't have any filters, then return without doing anything
                if (!doFilter)
                {
                    return;
                }

                //initialize
                for (int counter = 0; counter < reportFinalDataList.Length; counter++)
                {
                    CMM.TallyReportData.FinalData reportData = reportFinalDataList[counter];
                    reportData.ValidRecord = false;

                }

                if (tallyReportGroupOwnerList.Length > 0)
                {
                    for (int counter = 0; counter < reportFinalDataList.Length; counter++)
                    {
                        CMM.TallyReportData.FinalData reportData = reportFinalDataList[counter];

                        int internalNielsenStationID = reportData.InternalNielsenStationID;
                        CMM.NielsenStation findStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, internalNielsenStationID);

                        for (int groupCounter = 0; groupCounter < tallyReportGroupOwnerList.Length; groupCounter++)
                        {
                            CMM.TallyReportGroupStation reportGroupStation = tallyReportGroupOwnerList[groupCounter];
                            if (reportGroupStation.OwnerID == findStation.CMMOwner.OwnerID)
                            {
                                reportData.ValidRecord = true;
                            }
                        }
                    }

                    reportFinalDataList = Array.FindAll(reportFinalDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroupFormatList.Length > 0)
                {
                    for (int counter = 0; counter < reportFinalDataList.Length; counter++)
                    {
                        CMM.TallyReportData.FinalData reportData = reportFinalDataList[counter];

                        int internalNielsenStationID = reportData.InternalNielsenStationID;
                        CMM.NielsenStation findStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, internalNielsenStationID);

                        for (int groupCounter= 0; groupCounter < tallyReportGroupFormatList.Length; groupCounter++)
                        {
                            CMM.TallyReportGroupStation reportGroupStation = tallyReportGroupFormatList[groupCounter];
                            if (findStation.InternalNielsenStationID > 0)
                            {

                                if (reportGroupStation.FormatID == findStation.CMMFormat.FormatID)
                                {
                                    reportData.ValidRecord = true;
                                }
                            }
                        }
                    }
                    reportFinalDataList = Array.FindAll(reportFinalDataList, x => x.ValidRecord == true);

                }

                if (tallyReportGroupStationList.Length > 0)
                {
                    for (int counter = 0; counter < reportFinalDataList.Length; counter++)
                    {
                        CMM.TallyReportData.FinalData reportData = reportFinalDataList[counter];

                        int internalNielsenStationID = reportData.InternalNielsenStationID;
                        CMM.NielsenStation findStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, internalNielsenStationID);

                        for (int groupCounter = 0; groupCounter < tallyReportGroupStationList.Length; groupCounter++)
                        {
                            CMM.TallyReportGroupStation reportGroupStation = tallyReportGroupStationList[groupCounter];
                            if (reportGroupStation.NielsenStationID == findStation.NielsenStationID)
                            {
                                reportData.ValidRecord = true;
                            }
                        }
                    }
                    reportFinalDataList = Array.FindAll(reportFinalDataList, x => x.ValidRecord == true);
                }

                tallyReportGroup.ReportData.FinalDataList = reportFinalDataList;
            }

            public static FinalData[] FilterRankDataForReportRank(FinalData[] filteredList, FinalData[] masterDataList)
            {

                if (filteredList == null)
                {
                    return filteredList;
                }
                for (int filterCounter = 0; filterCounter < filteredList.Length; filterCounter++)
                {
                    FinalData finalData = filteredList[filterCounter];
                    finalData.ValidStation = false;

                    for (int masterCounter = 0; masterCounter < masterDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = masterDataList[masterCounter];

                        if (finalData.TallyDemoStandardID == masterFinalData.TallyDemoStandardID)
                        {
                            if (finalData.TallyDayPartStandardID == masterFinalData.TallyDayPartStandardID)
                            {
                                if (finalData.TallyEstimateDefinitionID == masterFinalData.TallyEstimateDefinitionID)
                                {
                                    if (finalData.InternalNielsenStationID == masterFinalData.InternalNielsenStationID)
                                    {
                                        finalData.ValidStation = true;
                                    }
                                }
                            }
                        }
                    }
                }

                filteredList = Array.FindAll(filteredList, x => x.ValidStation == true);

                return filteredList;
            }
            public static void SetMarketRank(TallyReportGroup tallyReportGroup, FinalData[] rankDataList, bool totalRecord)
            {
                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnEstimateValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroup.ReportData.FinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroup.ReportData.FinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            if(!totalRecord)
                            {
                                masterFinalData.MarketRank = rankData.RankTempOrder;
                                masterFinalData.MarketRankTie = rankData.RankTempOrderTie;
                            }
                            else
                            {
                                masterFinalData.MarketRank = -1;
                                masterFinalData.MarketRankTie = false ;
                            }
                        }
                    }
                }

                rankDataList = rankDataList.OrderByDescending(t => t.MarketRank).ToArray();

            }

            public static void SetReportRank(TallyReportGroup tallyReportGroup, FinalData[] rankDataList)
            {

                if (rankDataList == null)
                {
                    return;
                }
                rankDataList = FilterRankDataForReportRank(rankDataList, tallyReportGroup.ReportData.FinalDataList);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnEstimateValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroup.ReportData.FinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroup.ReportData.FinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.ReportRank = rankData.RankTempOrder;
                            masterFinalData.ReportRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }
            public static void SetRankGroupByAllStations(TallyReportGroup tallyReportGroup, FinalData[] filteredList)
            {

                //get only Valid Stations
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnEstimateValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroup.ReportData.FinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroup.ReportData.FinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByAllStationsRank = rankData.RankTempOrder;
                            masterFinalData.GroupByAllStationsRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }
            public static void SetRankGroupByVisibleStations(TallyReportGroup tallyReportGroup, FinalData[] filteredList)
            {
                //get only Valid Stations
                FinalData[] rankDataList = filteredList;
                rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnEstimateValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroup.ReportData.FinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroup.ReportData.FinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByVisibleStationsRank = rankData.RankTempOrder;
                            masterFinalData.GroupByVisibleStationsRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }
            #endregion

            /*********************************************************************************************************/
            /*********************************************************************************************************/
            /*   SUMMARY OPTIONS */
            /*********************************************************************************************************/
            /*********************************************************************************************************/
            #region
            public static void SetSummaryRanks(TallyReportGroup tallyReportGroup, TallyReportGroupBook tallyReportGroupBook)
            {

                for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                {
                    TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                    for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                    {
                        TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];

                        for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                        {
                            TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];

                            //by books
                            for (int bookCounter = 0; bookCounter < tallyReportGroupBook.NielsenCalenderList.Length; bookCounter++)
                            {
                                CMM.NielsenCalendar nielsenCalendar = tallyReportGroupBook.NielsenCalenderList[bookCounter];

                                for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                {
                                    CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                                    FinalData[] summaryFinalDataList = tallyReportGroupBook.SummaryDataList;

                                    FinalData[] filteredFinalDataList = Array.FindAll(summaryFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                                    filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMMarketID == cmmMarket.MarketID);

                                    //do the full report rankings
                                    SetMarketSummaryTotalValueAllStationsRank(tallyReportGroupBook, filteredFinalDataList);
                                    SetMarketSummaryAverageValueAllStationsRank(tallyReportGroupBook, filteredFinalDataList);
                                }
                            }

                        }
                    }

                }
            }
            public static FinalData GetSummaryDataByFormat(FinalData[] finalDataList, int cmmMarketID, int cmmFormatID, int tallyEstimateDefinitionID, int tallyDataPullDayPartStandardID, int tallyDemoStandardID, int nielsenCalendarID)
            {
                FinalData[] filteredList = finalDataList;



                if (cmmMarketID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMMarketID == cmmMarketID);
                }
                if (cmmFormatID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMFormatID == cmmFormatID);
                }

                if (tallyEstimateDefinitionID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                }

                if (tallyDataPullDayPartStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDayPartStandardID == tallyDataPullDayPartStandardID);
                }

                if (tallyDemoStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                }

                filteredList = Array.FindAll(filteredList, x => x.NielsenCalendarID == nielsenCalendarID);


                if (filteredList.Length > 0)
                {
                    return filteredList[0];
                }
                else
                {
                    FinalData noFinalData = new FinalData();
                    noFinalData.SummaryTotalValue = -1;
                    noFinalData.SummaryAvgValue = -1;
                    return noFinalData;
                }


            }
            public static FinalData GetSummaryDataByOwner(FinalData[] finalDataList, int cmmMarketID, int cmmOwnerID, int tallyEstimateDefinitionID, int tallyDataPullDayPartStandardID, int tallyDemoStandardID, int nielsenCalendarID)
            {
                if (finalDataList == null)
                {
                    FinalData noFinalData = new FinalData();
                    return noFinalData;
                }
                FinalData[] filteredList = finalDataList;


                if (cmmMarketID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMMarketID == cmmMarketID);
                }
                if (cmmOwnerID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.CMMOwnerID == cmmOwnerID);
                }

                if (tallyEstimateDefinitionID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);
                }

                if (tallyDataPullDayPartStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDayPartStandardID == tallyDataPullDayPartStandardID);
                }

                if (tallyDemoStandardID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.TallyDemoStandardID == tallyDemoStandardID);
                }


                if (nielsenCalendarID > 0)
                {
                    filteredList = Array.FindAll(filteredList, x => x.NielsenCalendarID == nielsenCalendarID);
                }
               
                if (filteredList.Length > 0)
                {
                    return filteredList[0];
                }
                else
                {
                    FinalData noFinalData = new FinalData();
                    noFinalData.SummaryTotalValue = -1;
                    noFinalData.SummaryAvgValue = -1;
                    return noFinalData;
                }

            }

            #endregion


            /*********************************************************************************************************/
            /*********************************************************************************************************/
            /*   RANK FUNCTIONS */
            /*********************************************************************************************************/
            /*********************************************************************************************************/
           


            /*********************************************************************************************************/
            /*   AVERAGE RANK OPTIONS */
            /*********************************************************************************************************/
            #region
            public static void SetAverageMarketRanks(TallyReportGroup tallyReportGroup, TallyReportGroupBook tallyReportGroupBook)
            {
                FinalData[] averageDataList = Array.FindAll(tallyReportGroupBook.AverageFinalDataList, x => x.TallyDayPartStandardID > 0);


                for (int demoCounter = 0; demoCounter < tallyReportGroup.DemoList.Length; demoCounter++)
                {
                    TallyReportGroupDemo demo = tallyReportGroup.DemoList[demoCounter];
                    
                    for (int dayPartCounter = 0; dayPartCounter < tallyReportGroup.DayPartList.Length; dayPartCounter++)
                    {
                        TallyReportGroupDayPart dayPart = tallyReportGroup.DayPartList[dayPartCounter];

                        for (int estimateCounter = 0; estimateCounter < tallyReportGroup.EstimateList.Length; estimateCounter++)
                        {
                            TallyReportGroupEstimate estimate = tallyReportGroup.EstimateList[estimateCounter];


                            //now for each market, 
                            for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                            {
                                CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];
                                FinalData[] filteredFinalDataList = Array.FindAll(averageDataList, x => x.CMMMarketID == cmmMarket.MarketID);
                                filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);
                                filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);


                                //do the full report rankings
                                SetAverageMarketRank(tallyReportGroupBook, filteredFinalDataList);
                            }

                            //for gorup by
                            switch (tallyReportGroup.GroupByOption)
                            {
                                case TallyReport.GROUP_BY_MARKET:
                                    for (int marketCounter = 0; marketCounter < tallyReportGroup.FinalMarketList.Length; marketCounter++)
                                    {
                                        CMM.Market cmmMarket = tallyReportGroup.FinalMarketList[marketCounter];

                                        FinalData[] filteredFinalDataList = Array.FindAll(averageDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMMarketID == cmmMarket.MarketID);

                                        //now set rank
                                        FinalData.SetGroupByAverageValueAllStations(tallyReportGroupBook, filteredFinalDataList);
                                        FinalData.SetGroupByAverageValueVisibleStations(tallyReportGroupBook, filteredFinalDataList);
                                    }
                                    break;
                                case TallyReport.GROUP_BY_OWNER:
                                    for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                    {
                                        CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];

                                        FinalData[] filteredFinalDataList = Array.FindAll(averageDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);

                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMOwnerID == cmmOwner.OwnerID);

                                        FinalData.SetGroupByAverageValueAllStations(tallyReportGroupBook, filteredFinalDataList);
                                        FinalData.SetGroupByAverageValueVisibleStations(tallyReportGroupBook, filteredFinalDataList);

                                    }
                                    break;
                                case TallyReport.GROUP_BY_OWNER_IHEART:
                                    for (int ownerCounter = 0; ownerCounter < tallyReportGroup.FinalOwnerList.Length; ownerCounter++)
                                    {
                                        CMM.Owner cmmOwner = tallyReportGroup.FinalOwnerList[ownerCounter];


                                        FinalData[] filteredFinalDataList = Array.FindAll(averageDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);

                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMOwnerID == cmmOwner.OwnerID);
                                        FinalData.SetGroupByAverageValueAllStations(tallyReportGroupBook, filteredFinalDataList);
                                        FinalData.SetGroupByAverageValueVisibleStations(tallyReportGroupBook, filteredFinalDataList);

                                    }
                                    break;
                                case TallyReport.GROUP_BY_FORMAT:
                                    for (int formatCounter = 0; formatCounter < tallyReportGroup.FinalFormatList.Length; formatCounter++)
                                    {
                                        CMM.Format cmmFormat = tallyReportGroup.FinalFormatList[formatCounter];


                                        FinalData[] filteredFinalDataList = Array.FindAll(averageDataList, x => x.TallyDemoStandardID == demo.TallyDemoStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyDayPartStandardID == dayPart.TallyDayPartStandardID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.TallyEstimateDefinitionID == estimate.TallyEstimateDefinitionID);
                                        filteredFinalDataList = Array.FindAll(filteredFinalDataList, x => x.CMMFormatID == cmmFormat.FormatID);

                                        FinalData.SetGroupByAverageValueAllStations(tallyReportGroupBook, filteredFinalDataList);
                                        FinalData.SetGroupByAverageValueVisibleStations(tallyReportGroupBook, filteredFinalDataList);
                                    }
                                    break;
                            }

                        }
                    }
                }
            }
            public static void SetAverageMarketRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnAverageValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.AverageFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.AverageFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.AverageMarketRank = -999999;
                            masterFinalData.AverageMarketRankTie = false;

                            if (masterFinalData.AverageFinalValue >= 0)
                            {                           
                                masterFinalData.AverageMarketRank = rankData.RankTempOrder;
                                masterFinalData.AverageMarketRankTie = rankData.RankTempOrderTie;
                            }
                        }
                    }
                }
            }
            public static void SetAverageReportRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] averageFilteredList, FinalData[] masterFinalDataList)
            {

                if ((averageFilteredList == null) || (masterFinalDataList == null))
                {
                    return;
                }
                averageFilteredList = FilterRankDataForReportRank(averageFilteredList, masterFinalDataList);


                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(averageFilteredList);

                //set the final data value
                SortSetOrderBasedOnAverageValue(averageFilteredList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(averageFilteredList);

                //now match back 
                for (int filterCounter = 0; filterCounter < averageFilteredList.Length; filterCounter++)
                {
                    FinalData rankData = averageFilteredList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.AverageFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.AverageFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.AverageReportRank = rankData.RankTempOrder;
                            masterFinalData.AverageReportRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/


            /*********************************************************************************************************/
            public static void SetGroupByAverageValueAllStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnAverageValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.AverageFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.AverageFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByAverageAllStationsRank = rankData.RankTempOrder;
                            masterFinalData.GroupByAverageAllStationsRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            public static void SetGroupByAverageValueVisibleStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;
                rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnAverageValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.AverageFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.AverageFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByAverageVisibleStationsRank = rankData.RankTempOrder;
                            masterFinalData.GroupByAverageVisibleStationsRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/
            #endregion
            /*********************************************************************************************************/
            /*********************************************************************************************************/



            /*********************************************************************************************************/
            /*   DIFFERENCE VALUE RANK OPTIONS */
            /*********************************************************************************************************/
            #region   
            public static FinalData[] SortSetOrderBasedOnDifferenceValue(FinalData[] finalDataList)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    double tempValue = finalData.DifferenceValue * 1000;

                    finalData.RankTempValue = Functions.cmm_cint(tempValue);

                    if (finalData.DifferenceValue <= -999999)
                    {
                        finalData.RankIgnore = true;
                    }
                }
                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;
            }

            // MARKET RANK
            public static void SetCompareDifferenceValueMarketRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] compareDataList, FinalData[] masterFinalDataList)
            {
                if (compareDataList == null)
                {
                    return;
                }
                compareDataList = FilterRankDataForReportRank(compareDataList, masterFinalDataList);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(compareDataList);

                //set the final data value
                SortSetOrderBasedOnDifferenceValue(compareDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(compareDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < compareDataList.Length; filterCounter++)
                {
                    FinalData rankData = compareDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.CompareDifferenceValueMarketRank = rankData.RankTempOrder;
                            masterFinalData.CompareDifferenceValueMarketRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }
            // REPORT RANK
            public static void SetCompareDifferenceValueReportRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] compareDataList, FinalData[] masterFinalDataList)
            {
                //filter out the data to get only the stations we want to rank
                compareDataList = FilterRankDataForReportRank(compareDataList, masterFinalDataList);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(compareDataList);

                //set the final data value
                SortSetOrderBasedOnDifferenceValue(compareDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(compareDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < compareDataList.Length; filterCounter++)
                {
                    FinalData rankData = compareDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.CompareDifferenceValueReportRank = rankData.RankTempOrder;
                            masterFinalData.CompareDifferenceValueReportRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/
            #endregion


            /*********************************************************************************************************/
            /*   DIFFERENCE %% RANK OPTIONS */
            /*********************************************************************************************************/
            #region

            public static FinalData[] SortSetOrderBasedOnDifferencePercent(FinalData[] finalDataList)
            {
                if (finalDataList == null)
                {
                    return finalDataList;
                }
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    double tempValue = finalData.DifferencePercentage * 1000;

                    finalData.RankTempValue = Functions.cmm_cint(tempValue);

                    if (finalData.DifferenceValue <= -999999)
                    {
                        finalData.RankIgnore = true;
                    }
                }
                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;
            }

            /*********************************************************************************************************/
            // MARKET RANK
            public static void SetCompareDifferencePercentageMarketRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] compareDataList, FinalData[] masterFinalDataList)
            {
                compareDataList = FilterRankDataForReportRank(compareDataList, masterFinalDataList);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(compareDataList);

                //set the final data value
                SortSetOrderBasedOnDifferencePercent(compareDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(compareDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < compareDataList.Length; filterCounter++)
                {
                    FinalData rankData = compareDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.CompareDifferencePercentageMarketRank = rankData.RankTempOrder;
                            masterFinalData.CompareDifferencePercentageMarketRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }
            // REPORT RANK
            public static void SetCompareDifferencePercentageReportRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] compareDataList, FinalData[] masterFinalDataList)
            {
                //filter out the data to get only the stations we want to rank
                compareDataList = FilterRankDataForReportRank(compareDataList, masterFinalDataList);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(compareDataList);

                //set the final data value
                SortSetOrderBasedOnDifferencePercent(compareDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(compareDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < compareDataList.Length; filterCounter++)
                {
                    FinalData rankData = compareDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.CompareDifferencePercentageReportRank = rankData.RankTempOrder;
                            masterFinalData.CompareDifferencePercentageReportRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/
            #endregion



            /*********************************************************************************************************/
            /*  GROUP BY  RANK OPTIONS */
            /*********************************************************************************************************/
            #region





            /*********************************************************************************************************/
            public static void SetGroupByDifferenceValueAllStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnDifferenceValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByDifferenceAllStationsValueRank = rankData.RankTempOrder;
                            masterFinalData.GroupByDifferenceAllStationsValueRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            public static void SetGroupByDifferenceValueVisibleStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;
                rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnDifferenceValue(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByDifferenceVisibleStationsValueRank = rankData.RankTempOrder;
                            masterFinalData.GroupByDifferenceVisibleStationsValueRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/

            /*********************************************************************************************************/
            public static void SetGroupByDifferencePercentageAllStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnDifferencePercent(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByDifferenceAllStationsPerecentRank = rankData.RankTempOrder;
                            masterFinalData.GroupByDifferenceAllStationsPerecentRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            public static void SetGroupByDifferencePercentageVisibleStations(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;
                rankDataList = Array.FindAll(rankDataList, x => x.ValidStation == true);

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnDifferencePercent(rankDataList);

                //set the rank
                TallyReportData.Ordering.RankSortSetTempOrder(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.CompareFinalDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.CompareFinalDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.GroupByDifferenceVisibleStationsPerecentRank = rankData.RankTempOrder;
                            masterFinalData.GroupByDifferenceVisibleStationsPerecentRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            /*********************************************************************************************************/

            #endregion





            /*********************************************************************************************************/
            /*********************************************************************************************************/
            /*   SUMMAR SORT OPTIONS */
            /*********************************************************************************************************/
            /*********************************************************************************************************/
            public static void SetMarketSummaryTotalValueAllStationsRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {

                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnSummaryTotalValue(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.SummaryDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.SummaryDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.SummaryTotalRank = rankData.RankTempOrder;
                            masterFinalData.SummaryTotalRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }

            }
            public static void SetMarketSummaryAverageValueAllStationsRank(TallyReportGroupBook tallyReportGroupBook, FinalData[] filteredList)
            {
                FinalData[] rankDataList = filteredList;

                //initialzie the values
                TallyReportData.Ordering.RankSortInitializeValues(rankDataList);

                //set the final data value
                SortSetOrderBasedOnSummaryAveragelValue(rankDataList);

                //now match back 
                for (int filterCounter = 0; filterCounter < rankDataList.Length; filterCounter++)
                {
                    FinalData rankData = rankDataList[filterCounter];

                    for (int masterCounter = 0; masterCounter < tallyReportGroupBook.SummaryDataList.Length; masterCounter++)
                    {
                        FinalData masterFinalData = tallyReportGroupBook.SummaryDataList[masterCounter];

                        if (masterFinalData.UniqueID == rankData.UniqueID)
                        {
                            masterFinalData.SummaryAvgRank = rankData.RankTempOrder;
                            masterFinalData.SummaryAvgRankTie = rankData.RankTempOrderTie;
                        }
                    }
                }
            }



            /*********************************************************************************************************/
            /* Set The TempValues
            /*********************************************************************************************************/
            public static FinalData[] SortSetOrderBasedOnEstimateValue(FinalData[] finalDataList)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    finalData.RankTempValue = Functions.cmm_cint(finalData.Value * 1000);

                    if (finalData.RankTempValue <= -999999)
                    {
                        finalData.RankIgnore = true;
                    }
                }

                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;

            }
           
           public static FinalData[] SortRankSetOrderBasedonOnValue(FinalData[] finalDataList)
            {
                //first lets sort
                finalDataList = finalDataList.OrderByDescending(t => t.RankTempValue).ToArray();

                //initalize
                long currentSortValue = -100;
                int currentSortRank = 0;
                int actualSortRank = 0;

                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    //always increase the actual sort rank
                    actualSortRank++;

                    if (finalData.RankTempValue != currentSortValue)
                    {
                        currentSortRank = actualSortRank;
                        finalData.RankTempOrder = currentSortRank;
                    }
                    else
                    {
                        finalData.RankTempOrder = currentSortRank;
                        finalData.RankTempOrderTie = true;   //this is a tie with the previous record

                        if (counter > 0)
                        {
                            //the previous record is a tie as well
                            finalDataList[counter - 1].RankTempOrderTie = true;
                        }
                    }

                    //set the current sort value
                      currentSortValue = finalData.RankTempValue;

                }


                return finalDataList;

            }


            public static FinalData[] SortSetOrderBasedOnAverageValue(FinalData[] finalDataList)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    double tempValue = finalData.AverageFinalValue * 1000;

                    finalData.RankTempValue = Functions.cmm_cint(tempValue);
                    if (finalData.RankTempValue < 0)
                    {
                        finalData.RankIgnore = true;
                    }
                }
                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;
            }
            public static FinalData[] SortSetOrderBasedOnSummaryAveragelValue(FinalData[] finalDataList)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    double tempValue = finalData.SummaryAvgValue * 1000;

                    finalData.RankTempValue = Functions.cmm_cint(tempValue);
                }
                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;
            }
            public static FinalData[] SortSetOrderBasedOnSummaryTotalValue(FinalData[] finalDataList)
            {
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];

                    double tempValue = finalData.SummaryTotalValue * 1000;

                    finalData.RankTempValue = Functions.cmm_cint(tempValue);
                }
                finalDataList = SortRankSetOrderBasedonOnValue(finalDataList);

                return finalDataList;
            }


        }



        public class Ordering
        {
            public static FinalData[] RankSortInitializeValues(FinalData[] finalDataList, int defaultValue = -1)
            {
                if (finalDataList == null)
                {
                    return finalDataList;
                }
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    FinalData finalData = finalDataList[counter];
                    finalData.RankTempValue = -999;
                    finalData.RankTempOrder = -1;
                    finalData.RankTempOrderTie = false;
                    finalData.RankIgnore = false;
                }

                return finalDataList;
            }


            public static FinalData[] RankSortSetTempOrder(FinalData[] finalDataList)
            {
                int currentRank = 0;
                double currentValue = -1;
                int overallRank = 0;
                int previousCounter = -1;

                if (finalDataList == null)
                {
                    return finalDataList;
                }
                finalDataList = finalDataList.OrderByDescending(t => t.RankTempValue).ToArray();

                try
                {
                    for (int counter = 0; counter < finalDataList.Length; counter++)
                    {
                        FinalData finalData = finalDataList[counter];

                            if (!finalData.RankIgnore)
                            {

                                overallRank++;

                                long totalValue = finalData.RankTempValue;

                                if (totalValue != currentValue)
                                {
                                    finalData.RankTempOrder = overallRank;
                                    currentRank = overallRank;
                                }
                                else
                                {
                                    finalData.RankTempOrder = currentRank;
                                }

                                if (totalValue == currentValue)
                                {
                                    finalData.RankTempOrderTie = true;

                                    FinalData previousFinalData = finalDataList[previousCounter];
                                    previousFinalData.RankTempOrderTie = true;
                                }

                                currentValue = finalData.RankTempValue;
                                previousCounter = counter;
                            }
                            else
                            {
                                finalData.RankTempOrder = -99999;
                                finalData.RankTempOrderTie = false;
                            }
                        
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                return finalDataList;
            }         
     
        }
    }
}
