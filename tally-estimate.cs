
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml;
using GrapeCity.Documents.DX.Direct3D11;
using static CMM.TallyEstimate;
using System;


namespace CMM
{
    public class TallyEstimate
    {
        public bool MetroSegmentOfAudience = false;

        public TallyReportGroupDayPart DayPart = null; //eg MF 9am-12pm
        public int TallyDayPartStandardID = 0;
        public string DayPartName = "";

        public string EstimateType = ""; //eg aqh_share
        public int TallyEstimateDefinitionID = 0;

        public string EthnicName = ""; //eg All, White, Hispanic, Other
       
        public int TallyDemoStandardID = 0;

        public int UniqueDataColumnIdentifier = 0;

        public bool IsTotal = false;
        public int NielsenMarketID = 0;

        //data details
        public int BookMonth = 0;
        public int BookWeek = 0;
        public int BookYear = 0;
        public int BookQuarter = 0;
       
        //track errors
        public bool HasError = false;
        public ErrorEstimate[] ErrorEstimateList = null;

        //track the station/total estimate
        public StationEstimate[] StationEstimateList = null;
        public TotalEstimate[] TotalEstimateList = null;

        public bool ValidRecord = false;

        public TallyEstimate()
        {

        }

        public class ErrorEstimate
        {
            public string ErrorCode = "";
            public string Message = "";

            public ErrorEstimate() { }
        }
        public class StationEstimate
        {
            public int InternalNielsenStationID = 0;
            public string StationCallLetters = "";
            public string StationBand = "";
            public string NielsenFormat = "";
            public int NielsenMarketID = 0;

            public double Value= 0;
            public int RoundedValue = 0;
            public string TextValue = "";

            public int MarketRank = 0;
            public bool MarketRankTie = false;

            public int ReportRank = 0;
            public bool ReportRankTie = false;

            public double SummaryTotal = 0;
            public double SummaryCount = 0;

            public double Compare1Value = 0;
            public int Compare1Rank = 0;

            public double Compare2Value = 0;
            public int Compare2Rank = 0;

            public double DifferenceValue = 0;
            public double DifferencePercentage = 0;

            public bool HomeToMetro = false;

            //these are all used for bulk processing
            public int TallyEstimateDefinitionID = 0;
            public int TallyDemoStandardID = 0;
            public int TallyDayPartStandardID = 0;
            public int NielsenCalendarID = 0;
            public int BookWeek = 0;

            //for AQH
            public double AQHPUMMValue = 0;
            public double AQHPersonValue = 0;
            public bool AQHRecord = false;

            public bool ValidRecord = false;


        }
   
        public class TotalEstimate
        {
            public int MarketID = 0;
            public double Value = 0;
            public int RoundedValue = 0;
            public string TextValue = "";

            public int Rank = 0;

            public int TallyEstimateDefinitionID = 0;
            public int TallyDemoStandardID = 0;
            public int TallyDayPartStandardID = 0;
            public int NielsenCalendarID = 0;
            public int BookWeek = 0;

            public TotalEstimate() { }
        }


        public static void SetMarketRank(TallyEstimate tallyEstimate)
        {

            //initialize some variables
            int currentRank = 0;
            int currentValue = -1;
            int overallRank = 0;

            //dion_delete
            return;

            //sort the estimate list by rounded value (higher to low)
            tallyEstimate.StationEstimateList = tallyEstimate.StationEstimateList.OrderByDescending(t => t.RoundedValue).ToArray();

            //loop through each estimate and mark the current overallRank
            for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
            {
                //quick reference to estimate and RoundedValue
                StationEstimate stationEstimate = tallyEstimate.StationEstimateList[counter];
                int stationValue = stationEstimate.RoundedValue;
                
                //increment overall rank
                overallRank++;

                //if current value and rounded value don't match, then we have a new
                //rank
                if (stationValue != currentValue)
                {                    
                    stationEstimate.MarketRank = overallRank;
                    currentRank = overallRank;
                }
                else
                {
                    //otherwise, the rank is the same as the previous
                    stationEstimate.MarketRank = currentRank;
                }

                //if they are the same, then it's a tie with the previous record and rank
                if (stationValue == currentValue)
                {
                    //mark it as tie
                    stationEstimate.MarketRankTie = true;

                    //we want to take one record back and make sure it's marked as a tie
                    StationEstimate previousStationEstimate = tallyEstimate.StationEstimateList[counter -1];
                    previousStationEstimate.MarketRankTie = true;
                }

                //set the current value to the station value
                currentValue = stationValue;
            }
            
        }
        public static TallyService.reportingDataSet GetDataSet(Tally.WebService webservice, string reportingDataSetID)
        {
            TallyService.reportingDataSetList dataSetList = webservice.TallyServer.getLoadableDataSets();
            TallyService.reportingDataSet findReportingDataSet = null;

            for (int counter = 0; counter < dataSetList.reportingDataSets.Length; counter++)
            {
                TallyService.reportingDataSet reportingDataSet = dataSetList.reportingDataSets[counter];

                if (reportingDataSet.id == reportingDataSetID)
                {
                    return reportingDataSet;
                }
            }

            return findReportingDataSet;
        }
        public static void DionTest(int tallyBookID)
        {
            TallyBook tallyBook = new TallyBook(tallyBookID);
            Tally.WebService webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);

            CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[1];
            reportingDataSetList[0] = new CMM.TallyService.reportingDataSet();
            reportingDataSetList[0].id = tallyBook.ReportingDataSetID;

            //webService.TallyServer.loadDataSet(reportingDataSetList[0]);


            //initialize the tally data record
            TallyData tallyData = new TallyData();
            tallyData.MetroSegmentOfAudience = true;


            //set the ethnic values
            //1=All
            tallyData.TallyReportGroupEthnicID = 1;
            tallyData.EthnicName = "All";

            //set the demo values
            //11 = P1834
            tallyData.TallyDemoStandardID = 11;

            //set the estimate values
            tallyData.EstimateType = "aqh_share";
            tallyData.TallyEstimateDefinitionID = 2;

            //set the day part values
            tallyData.TallyDayPartStandardID = 56; //MS 6a0Miad

            TallyBook[] tallyBookList = new TallyBook[1];
            tallyBookList[0] = new TallyBook(tallyBookID);


            //set the book information (for quarters)
                tallyData.BookList = tallyBookList;
           
            //testing week
            tallyData.WeekNum = 1;

            //for weeklies
            tallyData.MonthNum = 4;
            tallyData.Year = 2024;
            tallyData.IsFullBook = true;
            tallyData.NielsenMarketID = 23;
            tallyData.ComputedAverageData = true;
            //get the restuls


           //CMM.TallyEstimate tallyEstimate = GetEstimate(webService, reportingDataSet);
        }

    }
}
