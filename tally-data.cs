using CMM.TallyService;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static CMM.TallyEstimate;

namespace CMM
{
   
    public class TallyData
    {
        //this class is used to setup the parameters to pull the data from tally
        //the below values need to be set and the call the GetResults function to return the data to the EstimateData variables
        #region
        public bool MetroSegmentOfAudience = false;
                                         
        public TallyBook[] BookList = null;
        public NielsenCalendar[] NielsenCalendarAverageList = null;

        public TallyDemoStandardGroup[] DemoList = null;
        public int TallyDemoStandardID = 0;

        public TallyReportGroupDayPart DayPart = null;
        public int TallyDayPartStandardID = 0;

        public int TallyEstimateDefinitionID = 0;
        public string EstimateType = ""; //aqh, cume

        public int TallyReportGroupEthnicID = 0;
        public string EthnicName = "All";

        public int WeekNum = 0;
        public int MonthNum = 0;
        public int Year = 0;
        public bool IsFullBook = false;
        public int NielsenMarketID = 0;
        public bool ComputedAverageData = false;
        public bool HasQuarterData = false;

        public NielsenCalendar NielsenCalendar = new NielsenCalendar();

        /**********************************************/
        //store the results after gettting the results
        /**********************************************/
        public TallyEstimate EstimateData = null;

        /**********************************************/
        //Station List
        /**********************************************/
        public TallyService.station[] StationList = new TallyService.station[0];
        #endregion


        /**********************************************/
        // initialze the class
        /**********************************************/
        #region
        public TallyData()
        { }
        #endregion

        /**********************************************************************************************************************/
        // this function will use the data in the TallyData class to pull the results from the server
        // this is the MOST IMPORTANT part of getting the results
        /**********************************************************************************************************************/
        #region        
        public TallyEstimate GetResults(CMM.Tally.WebService webService = null)
        {
            /******************************************************/
            // make sure we have a webservice call
            /******************************************************/
            if (webService == null)
            {
                webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);
            }

            /******************************************************/
            //variable to show the XML Result as string if we want
            /******************************************************/
            TallyEstimate tallyEstimate = new TallyEstimate();
            string finalXMLResult = "";
            int nielsenMarketID = 0;

            /******************************************************/
            //setup the filter set, used to pull the filter data
            /******************************************************/
            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
            TallyService.requestFilter[] subFilterList = null;
            requestFilterSet.joinType = "OR";

            /******************************************************/
            //for the request filter, how many filter sets
            /******************************************************/
            if (this.TallyDemoStandardID > 0)
            {
                this.DemoList = TallyDemoStandardGroup.ListByStandard(this.TallyDemoStandardID);
            }

            requestFilterSet.filterSets = new TallyService.requestFilterSet[this.DemoList.Length];
            for (int filterCounter = 0; filterCounter < this.DemoList.Length; filterCounter++)
            {
                int subFilterListCounter = -1;

                requestFilterSet.filterSets[filterCounter] = new TallyService.requestFilterSet();

                TallyDemoStandardGroup demoGroup = this.DemoList[filterCounter];

                demoGroup.GetOptionList();


                subFilterList = new TallyService.requestFilter[demoGroup.OptionList.Length];

                bool useBuiltInEthnic = false;
                MetroSegmentOfAudience = true;

                for (int optionCounter = 0; optionCounter < demoGroup.OptionList.Length; optionCounter++)
                {
                    TallyDemoStandardGroupOption groupOption = demoGroup.OptionList[optionCounter];
                    TallyAttributeDescriptor descriptor = new TallyAttributeDescriptor(groupOption.TallyAttributeDescriptorID);

                    string[] optionValueArray = Functions.Split(groupOption.OptionValues);

                    TallyAttributeDescriptorOption descriptorOption = new TallyAttributeDescriptorOption(Functions.cmm_cint(groupOption.OptionValues));
                    subFilterListCounter++;

                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = groupOption.Operand;
                    subFilterList[subFilterListCounter].attribute = descriptor.Name;
                    subFilterList[subFilterListCounter].value = descriptorOption.Code;

                    if (descriptor.Name == "ethnic")
                    {
                        useBuiltInEthnic = true;
                    }

                }


                if ((MetroSegmentOfAudience) || (useBuiltInEthnic))
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = "=";
                    subFilterList[subFilterListCounter].attribute = "metro_segment_of_audience";
                    subFilterList[subFilterListCounter].value = "true";

                }

                if (this.EthnicName != "All")
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].attribute = "ethnic";
                    subFilterList[subFilterListCounter].operand = "in";
                    subFilterList[subFilterListCounter].value = this.EthnicName;
                }


                requestFilterSet.filterSets[filterCounter].requestFilters = subFilterList;
                requestFilterSet.filterSets[filterCounter].joinType = "AND";
            }

            /******************************************************/
            //based on the books needed, at them to the DataSet
            /******************************************************/
            if (this.BookList == null)
            {

                if (this.NielsenCalendarAverageList != null)
                {
                    this.BookList = new TallyBook[this.NielsenCalendarAverageList.Length];

                    for (int bookCounter = 0; bookCounter < this.NielsenCalendarAverageList.Length; bookCounter++)
                    {
                        CMM.NielsenCalendar averageNielsenCalendar = this.NielsenCalendarAverageList[bookCounter];

                        CMM.TallyBook findTallyBook = new TallyBook(this.NielsenMarketID, averageNielsenCalendar.BookMonth, averageNielsenCalendar.BookYear);

                        this.BookList[bookCounter] = findTallyBook;

                    }

                }
                else
                {
                    Console.WriteLine("-- Getting Data From Tally Server: Mkt #: " + this.NielsenMarketID + " " + this.MonthNum + "-" + this.Year);
                    CMM.TallyBook findTallyBook = new TallyBook(this.NielsenMarketID, this.MonthNum, this.Year);

                    this.BookList = new TallyBook[1];
                    this.BookList[0] = findTallyBook;

                }

            }


            /******************************************************/
            //now that we have all the books set to the dataSetIDs
            /******************************************************/
            #region
            TallyBook tallyBook = this.BookList[0];
            nielsenMarketID = tallyBook.NielsenMarketID;

            string[] dateSetIDs = new string[this.BookList.Length];
            CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[this.BookList.Length];

            for (int bookCounter = 0; bookCounter < this.BookList.Length; bookCounter++)
            {
                CMM.TallyBook tBook = this.BookList[bookCounter];
                dateSetIDs[bookCounter] = tBook.ReportingDataSetID;

                reportingDataSetList[bookCounter] = new CMM.TallyService.reportingDataSet();
                reportingDataSetList[bookCounter].id = tBook.ReportingDataSetID;

            }
            estimateRequest.reportingDataSetIds = dateSetIDs;



            #endregion


            /******************************************************/
            //if there are week numbers
            /******************************************************/
            if (this.WeekNum != 99)
            {
                if (this.WeekNum > 0)
                {
                    int?[] weekNumList = new int?[1];
                    weekNumList[0] = new int();
                    weekNumList[0] = this.WeekNum;

                    estimateRequest.subSurveyWeeks = weekNumList;
                }
            }
            /******************************************************/

            /******************************************************/
            //set the EstimateType (aqh_share, etC)
            /******************************************************/
            string[] estimateTypeList = null; // new string[3];
            if (!string.IsNullOrEmpty(this.EstimateType))
            {
                estimateTypeList = Functions.Split(this.EstimateType);
            }
            else
            {
                switch (this.TallyEstimateDefinitionID)
                {
                    case 5: //aqh_share
                    case 0:
                        estimateTypeList = new string[1];
                        estimateTypeList[0] = "aqh_share";
                        
                        break;
                    case 67:
                        estimateTypeList = new string[1];
                        
                        estimateTypeList[0] = "market_total_aqh";
                        break;
                    case 68:
                        estimateTypeList = new string[2];
                        estimateTypeList[0] = "avg_daily_pop";
                        estimateTypeList[1] = "market_total_aqh";
                        break;
                    default:
                        CMM.TallyEstimateDefinition estimateDefinition = new TallyEstimateDefinition(this.TallyEstimateDefinitionID);
                        estimateTypeList = new string[1];
                        estimateTypeList[0] = estimateDefinition.EstimateDefinitionCode;
                        break;
                }
            }
            estimateRequest.estimateTypeCodes = estimateTypeList;
            /******************************************************/

            /******************************************************/
            //setup the dayparts
            /******************************************************/
            if (this.TallyDayPartStandardID > 0)
            {
                CMM.TallyReportGroupDayPart dayPart = new TallyReportGroupDayPart();
                dayPart.TallyDayPartStandardID = this.TallyDayPartStandardID;
                dayPart.BuildDefinition();
                estimateRequest.dayparts = dayPart.DayPartDefinitions;
            }
            else
            {
                estimateRequest.dayparts = this.DayPart.DayPartDefinitions;
            }
            /******************************************************/

            /******************************************************/
            //set the filter (ex M18-24, white)
            /******************************************************/
            estimateRequest.filterSet = requestFilterSet;

            /******************************************************/
            //now that we have everything built, send in the estimateRequest and get the result
            /******************************************************/
            TallyService.estimateResult estimateResult = null;

            /**********************************************************************************************/
            //now set the variables for the TallyEstimate so we can refer back to it later
            /**********************************************************************************************/
            tallyEstimate.EstimateType = this.EstimateType;
            tallyEstimate.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
            tallyEstimate.DayPart = this.DayPart;

            tallyEstimate.EthnicName = this.EthnicName;
            tallyEstimate.NielsenMarketID = nielsenMarketID;

            //initialize, in case we don't have data
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();
            if ((this.BookList.Length == 1) && (!this.HasQuarterData))
            {
               
                CMM.TallyBook tempTallyBook = this.BookList[0];
                tallyEstimate.BookMonth = tempTallyBook.Month;
                tallyEstimate.BookYear = tempTallyBook.Year;
                tallyEstimate.BookWeek = this.WeekNum;

                int bookWeek = this.WeekNum;
                if (bookWeek == 0)
                {
                    bookWeek = 4;
                }

                if (this.WeekNum == 99)
                {
                    nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
                    tallyEstimate.BookWeek = 0;
                }
                else
                {
                    nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
                }
            }
            else
            {
                this.IsFullBook = true;
                nielsenCalendar = new CMM.NielsenCalendar(53);
            }

            try
            {

                if (this.IsFullBook)
                {

                    /******************************************************/
                    //Load the Dataset, get the data and the unload the data set
                    /******************************************************/
                    for (int bookCounter = 0; bookCounter < reportingDataSetList.Length; bookCounter++)
                    {
                        webService.TallyServer.loadDataSet(reportingDataSetList[bookCounter]);

                    }
                    estimateResult = webService.TallyServer.getEstimate(estimateRequest);

                    for (int bookCounter = 0; bookCounter < reportingDataSetList.Length; bookCounter++)
                    {
                        webService.TallyServer.unloadDataSet(reportingDataSetList[bookCounter]);

                    }

                    /******************************************************/
                    //serialize this so we can get the XML Text.
                    //this is not needed to run, this is for debugging purposes only
                    /******************************************************/
                    #region
                    System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                    using (var sww = new StringWriter())
                    {
                        using (XmlWriter writer = XmlWriter.Create(sww))
                        {
                            serializer.Serialize(writer, estimateResult);
                            finalXMLResult = sww.ToString(); //Get XML
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there is an error in the estimate, set the variable and return the estimate
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.errors != null)
                    {
                        tallyEstimate.ErrorEstimateList = new TallyEstimate.ErrorEstimate[estimateResult.errors.Length];
                        for (int errorCounter = 0; errorCounter < estimateResult.errors.Length; errorCounter++)
                        {
                            TallyService.requestError requestError = estimateResult.errors[errorCounter];

                            tallyEstimate.ErrorEstimateList[errorCounter] = new TallyEstimate.ErrorEstimate();
                            tallyEstimate.ErrorEstimateList[errorCounter].ErrorCode = requestError.errorCode;
                            tallyEstimate.ErrorEstimateList[errorCounter].Message = requestError.message;
                            tallyEstimate.HasError = true;
                        }
                        return tallyEstimate;
                    }
                    #endregion

                    /**************************************************************************************************/
                    //get a list of the definitions so we can find it later
                    /**************************************************************************************************/
                    CMM.TallyEstimateDefinition[] definitionList = CMM.TallyEstimateDefinition.List();

                    /**************************************************************************************************/
                    //let's check to see if we have station estimates
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.stationEstimates != null)
                    {
                        //loop through all the station estimates and store them
                        int stationEstimateCounter = -1;

                        //initialize the array to hold the estimates
                        tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[50000];
                        for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                        {
                            tallyEstimate.StationEstimateList[counter] = new CMM.TallyEstimate.StationEstimate();
                            tallyEstimate.StationEstimateList[counter].ValidRecord = false;
                        }

                        for (int stationCounter = 0; stationCounter < estimateResult.stationEstimates.Length; stationCounter++)
                        {
                            //get reference to the station estimate record
                            TallyService.stationEstimates tallyEstimateResult = estimateResult.stationEstimates[stationCounter];

                            //the scores are stored in an array, so loop through them to get the value
                            //the way this cmm system is built we onlly get one estimate at a time

                            for (int estimateCounter = 0; estimateCounter < tallyEstimateResult.estimates.Length; estimateCounter++)
                            {
                                //access a new record
                                stationEstimateCounter++;
                                TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[stationEstimateCounter];

                                TallyService.estimate reportEstimate = tallyEstimateResult.estimates[estimateCounter];

                                CMM.TallyEstimateDefinition findDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportEstimate.estimateTypeCode);

                                stationEstimate.TallyEstimateDefinitionID = findDefinition.TallyEstimateDefinitionID;
                                stationEstimate.TallyDayPartStandardID = this.TallyDayPartStandardID;
                                stationEstimate.TallyDemoStandardID = this.TallyDemoStandardID;


                                stationEstimate.Value = reportEstimate.value;
                                stationEstimate.TextValue = Functions.cmm_cstr(reportEstimate.value);

                                //round up by 1000 to get a whole number
                                double roundedValue = stationEstimate.Value * 1000;
                                roundedValue = Functions.cmm_round(roundedValue);
                                stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                                //populate new estimate with the results
                                stationEstimate.ValidRecord = true;
                                stationEstimate.InternalNielsenStationID = tallyEstimateResult.stationId;
                                stationEstimate.StationCallLetters = tallyEstimateResult.station.callLetters;
                                stationEstimate.StationBand = tallyEstimateResult.station.band;
                                stationEstimate.NielsenFormat = tallyEstimateResult.station.format;
                                stationEstimate.NielsenMarketID = tallyEstimate.NielsenMarketID;
                                stationEstimate.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                stationEstimate.BookWeek = this.WeekNum;
                                stationEstimate.HomeToMetro = tallyEstimateResult.station.homeToMetro;
                            }
                        }

                        //6.21.26 - 
                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.ValidRecord);
                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.InternalNielsenStationID > 0);


                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there are total estimates then get those values
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.totalEstimates != null)
                    {
                        //now store into an estimate
                        double marketAQH = -1;
                        double dailyPop = -1;
                        double pummPercentage = -1;

                        //initialize the array to hold the estimates
                        tallyEstimate.IsTotal = true;

                        tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[estimateResult.totalEstimates.estimates.Length];

                        for (int totalCounter = 0; totalCounter < estimateResult.totalEstimates.estimates.Length; totalCounter++)
                        {
                            TallyService.estimate reportTotalEstiamte = estimateResult.totalEstimates.estimates[totalCounter];


                            //initialize a record to store the data and get quick reference "stationEstimate"
                            tallyEstimate.TotalEstimateList[totalCounter] = new TallyEstimate.TotalEstimate();
                            tallyEstimate.TotalEstimateList[totalCounter].Value = reportTotalEstiamte.value;
                            tallyEstimate.TotalEstimateList[totalCounter].TextValue = Functions.cmm_cstr(tallyEstimate.TotalEstimateList[totalCounter].Value);


                            //round up by 1000 to get a whole number
                            double roundedValue = reportTotalEstiamte.value * 1000;
                            roundedValue = Functions.cmm_round(roundedValue);
                            tallyEstimate.TotalEstimateList[totalCounter].RoundedValue = Functions.cmm_cint(roundedValue);
                            tallyEstimate.TotalEstimateList[totalCounter].MarketID = nielsenMarketID;

                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportTotalEstiamte.estimateTypeCode);
                            tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;

                            tallyEstimate.TotalEstimateList[totalCounter].TallyDayPartStandardID = this.TallyDayPartStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDemoStandardID = this.TallyDemoStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            tallyEstimate.TotalEstimateList[totalCounter].BookWeek = this.WeekNum;

                            switch (estimateDefinition.TallyEstimateDefinitionID)
                            {
                                case 67: //PUMM = Market AQH
                                    marketAQH = reportTotalEstiamte.value;
                                    break;
                                case 13: //daily pop
                                    dailyPop = reportTotalEstiamte.value;
                                    break;
                            }
                        }

                        if (this.TallyEstimateDefinitionID == 68)
                        {

                            //initialize
                            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[1];
                            tallyEstimate.TotalEstimateList[0] = new TotalEstimate();

                            //compute pumm percentage
                            if ((marketAQH != -1) && (dailyPop != -1))
                            {
                                pummPercentage = Functions.cmm_divide(marketAQH, dailyPop);
                                pummPercentage = pummPercentage * 1000;
                                pummPercentage = Functions.RoundToInt(pummPercentage, 0);
                                pummPercentage = Functions.cmm_divide(pummPercentage, 10);
                            }

                            CMM.TallyEstimate.TotalEstimate newTotalEstimate = tallyEstimate.TotalEstimateList[0];
                            newTotalEstimate.Value = pummPercentage;
                            newTotalEstimate.TextValue = Functions.cmm_cstr(pummPercentage);


                            //round up by 1000 to get a whole number
                            double roundedValue = pummPercentage * 1000;
                            roundedValue = Functions.cmm_round(roundedValue);
                            newTotalEstimate.RoundedValue = Functions.cmm_cint(roundedValue);
                            newTotalEstimate.MarketID = nielsenMarketID;
                            newTotalEstimate.TallyEstimateDefinitionID = 68; //PUMM %

                            newTotalEstimate.TallyDayPartStandardID = this.TallyDayPartStandardID;
                            newTotalEstimate.TallyDemoStandardID = this.TallyDemoStandardID;
                            newTotalEstimate.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            newTotalEstimate.BookWeek = this.WeekNum;
                        }
                    }
                    #endregion

                }
                tallyEstimate.ValidRecord = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;

            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }
        public TallyEstimate GetResultsDiary(CMM.Tally.WebService webService = null)
        {
            /******************************************************/
            // make sure we have a webservice call
            /******************************************************/
            if (webService == null)
            {
                webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);
            }

            /******************************************************/
            //variable to show the XML Result as string if we want
            /******************************************************/
            TallyEstimate tallyEstimate = new TallyEstimate();
            string finalXMLResult = "";
            int nielsenMarketID = 0;

            /******************************************************/
            //setup the filter set, used to pull the filter data
            /******************************************************/
            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
            TallyService.requestFilter[] subFilterList = null;
            requestFilterSet.joinType = "OR";

            /******************************************************/
            //for the request filter, how many filter sets
            /******************************************************/
            if (this.TallyDemoStandardID > 0)
            {
                this.DemoList = TallyDemoStandardGroup.ListByStandard(this.TallyDemoStandardID);
            }

            requestFilterSet.filterSets = new TallyService.requestFilterSet[this.DemoList.Length];
            for (int filterCounter = 0; filterCounter < this.DemoList.Length; filterCounter++)
            {
                int subFilterListCounter = -1;

                requestFilterSet.filterSets[filterCounter] = new TallyService.requestFilterSet();

                TallyDemoStandardGroup demoGroup = this.DemoList[filterCounter];

                demoGroup.GetOptionList();


                subFilterList = new TallyService.requestFilter[demoGroup.OptionList.Length];

                bool useBuiltInEthnic = false;

                for (int optionCounter = 0; optionCounter < demoGroup.OptionList.Length; optionCounter++)
                {
                    TallyDemoStandardGroupOption groupOption = demoGroup.OptionList[optionCounter];
                    TallyAttributeDescriptor descriptor = new TallyAttributeDescriptor(groupOption.TallyAttributeDescriptorID);

                    string[] optionValueArray = Functions.Split(groupOption.OptionValues);

                    TallyAttributeDescriptorOption descriptorOption = new TallyAttributeDescriptorOption(Functions.cmm_cint(groupOption.OptionValues));
                    subFilterListCounter++;

                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = groupOption.Operand;
                    subFilterList[subFilterListCounter].attribute = descriptor.Name;
                    subFilterList[subFilterListCounter].value = descriptorOption.Code;

                    if (descriptor.Name == "ethnic")
                    {
                        useBuiltInEthnic = true;
                    }

                }


                MetroSegmentOfAudience = true;
                if ((MetroSegmentOfAudience) || (useBuiltInEthnic))
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = "=";
                    subFilterList[subFilterListCounter].attribute = "metro_segment_of_audience";
                    subFilterList[subFilterListCounter].value = "true";


                    
                }

                if (this.EthnicName != "All")
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].attribute = "ethnic";
                    subFilterList[subFilterListCounter].operand = "in";
                    subFilterList[subFilterListCounter].value = this.EthnicName;
                }

                requestFilterSet.filterSets[filterCounter].requestFilters = subFilterList;
                requestFilterSet.filterSets[filterCounter].joinType = "AND";
            }

            /******************************************************/
            //based on the books needed, at them to the DataSet
            /******************************************************/
            CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[this.BookList.Length];
            string[] dateSetIDs = new string[this.BookList.Length];
            for (int bookCounter = 0; bookCounter < this.BookList.Length; bookCounter++)
            {
                //get the book information
                TallyBook tallyBook = this.BookList[bookCounter];

                //add the book datsetID to the array
                dateSetIDs[bookCounter] = tallyBook.ReportingDataSetID;

                //make sure the book needed is loaded
                reportingDataSetList[bookCounter] = new CMM.TallyService.reportingDataSet();
                reportingDataSetList[bookCounter].id = tallyBook.ReportingDataSetID;
                webService.TallyServer.loadDataSet(reportingDataSetList[bookCounter]);

                //whatever the market is of the book
                nielsenMarketID = tallyBook.NielsenMarketID;
            }

            /******************************************************/
            //now that we have all the books set to the dataSetIDs
            /******************************************************/
            estimateRequest.reportingDataSetIds = dateSetIDs;

            /******************************************************/
            //if there are week numbers
            /******************************************************/
            if (this.WeekNum != 99)
            {
                if (this.WeekNum > 0)
                {
                    int?[] weekNumList = new int?[1];
                    weekNumList[0] = new int();
                    weekNumList[0] = this.WeekNum; ;

                    estimateRequest.subSurveyWeeks = weekNumList;
                }
            }

            /******************************************************/


            /******************************************************/
            //set the EstimateType (aqh_share, etC)
            /******************************************************/
            string[] estimateTypeList = null; // new string[3];
            if (!string.IsNullOrEmpty(this.EstimateType))
            {
                estimateTypeList = Functions.Split(this.EstimateType);
            }
            else
            {
                estimateTypeList = new string[3];
                estimateTypeList[0] = "aqh_share";
                estimateTypeList[1] = "aqh";
                estimateTypeList[2] = "market_total_aqh";
            }
            estimateRequest.estimateTypeCodes = estimateTypeList;
            /******************************************************/


            /******************************************************/
            //setup the dayparts
            /******************************************************/
            if (this.TallyDayPartStandardID > 0)
            {
                CMM.TallyReportGroupDayPart dayPart = new TallyReportGroupDayPart();
                dayPart.TallyDayPartStandardID = this.TallyDayPartStandardID;
                dayPart.BuildDefinition();
                estimateRequest.dayparts = dayPart.DayPartDefinitions;
            }
            else
            {
                estimateRequest.dayparts = this.DayPart.DayPartDefinitions;
            }
            /******************************************************/

            /******************************************************/
            //set the filter (ex M18-24, white)
            /******************************************************/
            estimateRequest.filterSet = requestFilterSet;

            /******************************************************/
            //now that we have everything built, send in the estimateRequest and get the result
            /******************************************************/
            TallyService.estimateResult estimateResult = null;

            /**********************************************************************************************/
            //now set the variables for the TallyEstimate so we can refer back to it later
            /**********************************************************************************************/
            tallyEstimate.EstimateType = this.EstimateType;
            tallyEstimate.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
            tallyEstimate.DayPart = this.DayPart;

            tallyEstimate.EthnicName = this.EthnicName;
            tallyEstimate.NielsenMarketID = nielsenMarketID;

            //initialize, in case we don't have data
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();
            if (this.BookList.Length == 1)
            {
                CMM.TallyBook tempTallyBook = this.BookList[0];
                tallyEstimate.BookMonth = tempTallyBook.Month;
                tallyEstimate.BookYear = tempTallyBook.Year;
                tallyEstimate.BookWeek = this.WeekNum;

                int bookWeek = this.WeekNum;
                if (bookWeek == 0)
                {
                    bookWeek = 4;
                }

                if (this.WeekNum == 99)
                {
                    nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
                    tallyEstimate.BookWeek = 0;
                }
                else
                {
                    nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
                }
            }


            try
            {

                if (this.IsFullBook)
                {
                    /******************************************************/
                    //Load Dataset, get the data, then remove dataset
                    /******************************************************/
                    webService.TallyServer.unloadDataSet(reportingDataSetList[0]);
                    webService.TallyServer.loadDataSet(reportingDataSetList[0]);
                    estimateResult = webService.TallyServer.getEstimate(estimateRequest);
                    webService.TallyServer.unloadDataSet(reportingDataSetList[0]);

                    /******************************************************/
                    //serialize this so we can get the XML Text.
                    //this is not needed to run, this is for debugging purposes only
                    /******************************************************/
                    #region
                    System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                    using (var sww = new StringWriter())
                    {
                        using (XmlWriter writer = XmlWriter.Create(sww))
                        {
                            serializer.Serialize(writer, estimateResult);
                            finalXMLResult = sww.ToString(); //Get XML
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there is an error in the estimate, set the variable and return the estimate
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.errors != null)
                    {
                        tallyEstimate.ErrorEstimateList = new TallyEstimate.ErrorEstimate[estimateResult.errors.Length];
                        for (int errorCounter = 0; errorCounter < estimateResult.errors.Length; errorCounter++)
                        {
                            TallyService.requestError requestError = estimateResult.errors[errorCounter];

                            tallyEstimate.ErrorEstimateList[errorCounter] = new TallyEstimate.ErrorEstimate();
                            tallyEstimate.ErrorEstimateList[errorCounter].ErrorCode = requestError.errorCode;
                            tallyEstimate.ErrorEstimateList[errorCounter].Message = requestError.message;
                            tallyEstimate.HasError = true;
                        }
                        return tallyEstimate;
                    }
                    #endregion

                    /**************************************************************************************************/
                    //looks like there were NO ERRORS, so that's good, so let's get the data
                    /**************************************************************************************************/

                    //get a list of the definitions so we can find it later
                    CMM.TallyEstimateDefinition[] definitionList = CMM.TallyEstimateDefinition.List();

                    /**************************************************************************************************/
                    //let's check to see if we have station estimates
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.stationEstimates != null)
                    {
                        //loop through all the station estimates and store them
                        int stationEstimateCounter = -1;

                        //initialize the array to hold the estimates
                        tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[50000];
                        for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                        {
                            tallyEstimate.StationEstimateList[counter] = new CMM.TallyEstimate.StationEstimate();
                            tallyEstimate.StationEstimateList[counter].ValidRecord = false;
                        }


                        for (int stationCounter = 0; stationCounter < estimateResult.stationEstimates.Length; stationCounter++)
                        {
                            //get reference to the station estimate record
                            TallyService.stationEstimates tallyEstimateResult = estimateResult.stationEstimates[stationCounter];

                            //the scores are stored in an array, so loop through them to get the value
                            //the way this cmm system is built we onlly get one estimate at a time

                            for (int estimateCounter = 0; estimateCounter < tallyEstimateResult.estimates.Length; estimateCounter++)
                            {
                                //access a new record
                                stationEstimateCounter++;
                                TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[stationEstimateCounter];

                                TallyService.estimate reportEstimate = tallyEstimateResult.estimates[estimateCounter];

                                CMM.TallyEstimateDefinition findDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportEstimate.estimateTypeCode);

                                stationEstimate.TallyEstimateDefinitionID = findDefinition.TallyEstimateDefinitionID;
                                stationEstimate.TallyDayPartStandardID = this.TallyDayPartStandardID;
                                stationEstimate.TallyDemoStandardID = this.TallyDemoStandardID;


                                stationEstimate.Value = reportEstimate.value;
                                stationEstimate.TextValue = Functions.cmm_cstr(reportEstimate.value);

                                //round up by 1000 to get a whole number
                                double roundedValue = stationEstimate.Value * 1000;
                                roundedValue = Functions.cmm_round(roundedValue);
                                stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                                //populate new estimate with the results
                                stationEstimate.ValidRecord = true;
                                stationEstimate.InternalNielsenStationID = tallyEstimateResult.stationId;
                                stationEstimate.StationCallLetters = tallyEstimateResult.station.callLetters;
                                stationEstimate.StationBand = tallyEstimateResult.station.band;
                                stationEstimate.NielsenFormat = tallyEstimateResult.station.format;
                                stationEstimate.NielsenMarketID = tallyEstimate.NielsenMarketID;
                                stationEstimate.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                stationEstimate.BookWeek = this.WeekNum;
                                stationEstimate.HomeToMetro = tallyEstimateResult.station.homeToMetro;

                            }
                        }


                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.ValidRecord);
                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.InternalNielsenStationID > 0);


                        //if we have Station estimate, then set the rank
                        if (tallyEstimate.StationEstimateList.Length > 0)
                        {
                            TallyEstimate.SetMarketRank(tallyEstimate);
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there are total estimates then get those values
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.totalEstimates != null)
                    {
                        //now store into an estimate
                        //initialize the array to hold the estimates
                        tallyEstimate.IsTotal = true;

                        tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[estimateResult.totalEstimates.estimates.Length];

                        for (int totalCounter = 0; totalCounter < estimateResult.totalEstimates.estimates.Length; totalCounter++)
                        {
                            TallyService.estimate reportTotalEstiamte = estimateResult.totalEstimates.estimates[totalCounter];

                            //initialize a record to store the data and get quick reference "stationEstimate"
                            tallyEstimate.TotalEstimateList[totalCounter] = new TallyEstimate.TotalEstimate();
                            tallyEstimate.TotalEstimateList[totalCounter].Value = reportTotalEstiamte.value;
                            tallyEstimate.TotalEstimateList[totalCounter].MarketID = nielsenMarketID;

                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportTotalEstiamte.estimateTypeCode);
                            tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;

                            if (tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID == 34)
                            {
                                tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = 67;
                            }
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDayPartStandardID = this.TallyDayPartStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDemoStandardID = this.TallyDemoStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            tallyEstimate.TotalEstimateList[totalCounter].BookWeek = this.WeekNum;
                        }
                    }
                    #endregion

                }
                tallyEstimate.ValidRecord = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;

            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }
        public TallyEstimate GetResultsFromTable(CMM.TallyBookData[] filteredTallyBookDataList, CMM.NielsenStation[] nielsenStationList)
        {
            /******************************************************/
            //variable to show the XML Result as string if we want
            /******************************************************/
            TallyEstimate tallyEstimate = new TallyEstimate();
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            try
            {
                /**************************************************************************************************/
                //let's load weekly data
                /**************************************************************************************************/
                #region

                //initialize the array to hold the estimates
                tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[filteredTallyBookDataList.Length];

                //loop through all the station estimates and store them
                for (int stationCounter = 0; stationCounter < filteredTallyBookDataList.Length; stationCounter++)
                {
                    //get reference to the station estimate record
                    CMM.TallyBookData record = filteredTallyBookDataList[stationCounter];

                    //initialize a record to store the data and get quick reference "stationEstimate"
                    tallyEstimate.StationEstimateList[stationCounter] = new TallyEstimate.StationEstimate();
                    TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[stationCounter];

                    CMM.NielsenStation nielsenStation = NielsenStation.FindByInternalNielsenStationID(nielsenStationList, record.InternalNielsenStationID);

                    //populate new estimate with the results
                    stationEstimate.ValidRecord = true;
                    stationEstimate.InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                    stationEstimate.NielsenMarketID = record.NielsenMarketID;
                    stationEstimate.StationCallLetters = nielsenStation.NielsenStationName;
                    stationEstimate.Value = record.EstimateValue;

                    //round up by 1000 to get a whole number
                    double roundedValue = stationEstimate.Value * 1000;
                    roundedValue = Functions.cmm_round(roundedValue);
                    stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                }

                //if we have Station estimate, then set the rank
                if (tallyEstimate.StationEstimateList.Length > 0)
                {
                    TallyEstimate.SetMarketRank(tallyEstimate);
                }

                #endregion



                tallyEstimate.ValidRecord = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;

            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }
        #endregion




        /*************************************************************************/
        // SUMMARY DATA FROM TALLY
        /*************************************************************************/
        public TallyEstimate GetResultsSummary(CMM.Tally.WebService webService = null)
        {
            /******************************************************/
            // make sure we have a webservice call
            /******************************************************/
            if (webService == null)
            {
                webService = new Tally.WebService();
            }

            /******************************************************/
            //variable to show the XML Result as string if we want
            /******************************************************/
            TallyEstimate tallyEstimate = new TallyEstimate();
            string finalXMLResult = "";
            int nielsenMarketID = 0;

            /******************************************************/
            //setup the filter set, used to pull the filter data
            /******************************************************/
            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
            TallyService.requestFilter[] subFilterList = null;
            requestFilterSet.joinType = "OR";

            /******************************************************/
            //for the request filter, how many filter sets
            /******************************************************/
            if (this.TallyDemoStandardID > 0)
            {
                this.DemoList = TallyDemoStandardGroup.ListByStandard(this.TallyDemoStandardID);
            }

            requestFilterSet.filterSets = new TallyService.requestFilterSet[this.DemoList.Length];
            for (int filterCounter = 0; filterCounter < this.DemoList.Length; filterCounter++)
            {
                int subFilterListCounter = -1;

                requestFilterSet.filterSets[filterCounter] = new TallyService.requestFilterSet();

                TallyDemoStandardGroup demoGroup = this.DemoList[filterCounter];

                demoGroup.GetOptionList();


                subFilterList = new TallyService.requestFilter[demoGroup.OptionList.Length];

                bool useBuiltInEthnic = false;

                for (int optionCounter = 0; optionCounter < demoGroup.OptionList.Length; optionCounter++)
                {
                    TallyDemoStandardGroupOption groupOption = demoGroup.OptionList[optionCounter];
                    TallyAttributeDescriptor descriptor = new TallyAttributeDescriptor(groupOption.TallyAttributeDescriptorID);

                    string[] optionValueArray = Functions.Split(groupOption.OptionValues);

                    TallyAttributeDescriptorOption descriptorOption = new TallyAttributeDescriptorOption(Functions.cmm_cint(groupOption.OptionValues));
                    subFilterListCounter++;

                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = groupOption.Operand;
                    subFilterList[subFilterListCounter].attribute = descriptor.Name;
                    subFilterList[subFilterListCounter].value = descriptorOption.Code;

                    if (descriptor.Name == "ethnic")
                    {
                        useBuiltInEthnic = true;
                    }

                }

                MetroSegmentOfAudience = true;
                if ((MetroSegmentOfAudience) || (useBuiltInEthnic))
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = "=";
                    subFilterList[subFilterListCounter].attribute = "metro_segment_of_audience";
                    subFilterList[subFilterListCounter].value = "true";
                }

                if (this.EthnicName != "All")
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].attribute = "ethnic";
                    subFilterList[subFilterListCounter].operand = "in";
                    subFilterList[subFilterListCounter].value = this.EthnicName;
                }

                requestFilterSet.filterSets[filterCounter].requestFilters = subFilterList;
                requestFilterSet.filterSets[filterCounter].joinType = "AND";
            }


            /******************************************************/
            //There shoudl only by one book
            /******************************************************/
            if (this.BookList.Length !=1)
            {
                tallyEstimate.ValidRecord = false;
                return tallyEstimate;
            }

            /******************************************************/
            //now that we have all the books set to the dataSetIDs
            /******************************************************/
            #region
            TallyBook tallyBook = this.BookList[0];
            nielsenMarketID = tallyBook.NielsenMarketID;

            string[] dateSetIDs = new string[1];
            dateSetIDs[0] = tallyBook.ReportingDataSetID;

            CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[1];
            reportingDataSetList[0] = new CMM.TallyService.reportingDataSet();
            reportingDataSetList[0].id = tallyBook.ReportingDataSetID;
            
            estimateRequest.reportingDataSetIds = dateSetIDs;
            #endregion


            /******************************************************/
            //if there are week numbers
            /******************************************************/
            if (this.WeekNum > 0)
            {
                int?[] weekNumList = new int?[1];
                weekNumList[0] = new int();
                weekNumList[0] = this.WeekNum; ;

                estimateRequest.subSurveyWeeks = weekNumList;
            }
            /******************************************************/


            /******************************************************/
            //set the EstimateType (aqh_share, etC)
            /******************************************************/
            string[] estimateTypeList = null; // new string[3];
            if (!string.IsNullOrEmpty(this.EstimateType))
            {
                estimateTypeList = Functions.Split(this.EstimateType);
            }
            else
            {
                estimateTypeList = new string[3];
                estimateTypeList[0] = "aqh_share";
                estimateTypeList[1] = "aqh";
                estimateTypeList[2] = "market_total_aqh";
            }
            estimateRequest.estimateTypeCodes = estimateTypeList;
            /******************************************************/


            /******************************************************/
            //setup the dayparts
            /******************************************************/
            if (this.TallyDayPartStandardID > 0)
            {
                CMM.TallyReportGroupDayPart dayPart = new TallyReportGroupDayPart();
                dayPart.TallyDayPartStandardID = this.TallyDayPartStandardID;
                dayPart.BuildDefinition();
                estimateRequest.dayparts = dayPart.DayPartDefinitions;
            }
            else
            {
                estimateRequest.dayparts = this.DayPart.DayPartDefinitions;
            }
            /******************************************************/

            /******************************************************/
            //set the filter (ex M18-24, white)
            /******************************************************/
            estimateRequest.filterSet = requestFilterSet;


            if (this.StationList.Length > 0)
            {
                TallyService.stationGroup[] stationGroupList = new TallyService.stationGroup[1];
                stationGroupList[0] = new TallyService.stationGroup();
                stationGroupList[0].groupName = "Cluster List";
                stationGroupList[0].stationsInGroup = this.StationList;
                estimateRequest.stationGroups = stationGroupList;

            }

            /******************************************************/
            //now that we have everything built, send in the estimateRequest and get the result
            /******************************************************/
            TallyService.estimateResult estimateResult = null;

            /**********************************************************************************************/
            //now set the variables for the TallyEstimate so we can refer back to it later
            /**********************************************************************************************/
            tallyEstimate.EstimateType = this.EstimateType;
            tallyEstimate.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
            tallyEstimate.DayPart = this.DayPart;

            tallyEstimate.EthnicName = this.EthnicName;
            tallyEstimate.NielsenMarketID = nielsenMarketID;

            //initialize, in case we don't have data
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();
            if (this.BookList.Length == 1)
            {
                CMM.TallyBook tempTallyBook = this.BookList[0];
                tallyEstimate.BookMonth = tempTallyBook.Month;
                tallyEstimate.BookYear = tempTallyBook.Year;
                tallyEstimate.BookWeek = this.WeekNum;

                int bookWeek = this.WeekNum;
                if (bookWeek == 0)
                {
                    bookWeek = 99;
                }
                nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
            }


            try
            {

                if (this.IsFullBook)
                {
                    /******************************************************/
                    //Load The Data Set, get the data, unload the dataset
                    /******************************************************/
                    webService.TallyServer.loadDataSet(reportingDataSetList[0]);
                    estimateResult = webService.TallyServer.getEstimate(estimateRequest);
                    webService.TallyServer.unloadDataSet(reportingDataSetList[0]);

                    /******************************************************/
                    //serialize this so we can get the XML Text.
                    //this is not needed to run, this is for debugging purposes only
                    /******************************************************/
                    #region
                    System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                    using (var sww = new StringWriter())
                    {
                        using (XmlWriter writer = XmlWriter.Create(sww))
                        {
                            serializer.Serialize(writer, estimateResult);
                            finalXMLResult = sww.ToString(); //Get XML
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there is an error in the estimate, set the variable and return the estimate
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.errors != null)
                    {
                        tallyEstimate.ErrorEstimateList = new TallyEstimate.ErrorEstimate[estimateResult.errors.Length];
                        for (int errorCounter = 0; errorCounter < estimateResult.errors.Length; errorCounter++)
                        {
                            TallyService.requestError requestError = estimateResult.errors[errorCounter];

                            tallyEstimate.ErrorEstimateList[errorCounter] = new TallyEstimate.ErrorEstimate();
                            tallyEstimate.ErrorEstimateList[errorCounter].ErrorCode = requestError.errorCode;
                            tallyEstimate.ErrorEstimateList[errorCounter].Message = requestError.message;
                            tallyEstimate.HasError = true;
                        }
                        return tallyEstimate;
                    }
                    #endregion

                    /**************************************************************************************************/
                    //looks like there were NO ERRORS, so that's good, so let's get the data
                    /**************************************************************************************************/

                    //get a list of the definitions so we can find it later
                    CMM.TallyEstimateDefinition[] definitionList = CMM.TallyEstimateDefinition.List();

                    /**************************************************************************************************/
                    //let's check to see if we have station estimates
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.stationEstimates != null)
                    {
                        //loop through all the station estimates and store them
                        int stationEstimateCounter = -1;

                        //initialize the array to hold the estimates
                        tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[50000];
                        for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                        {
                            tallyEstimate.StationEstimateList[counter] = new CMM.TallyEstimate.StationEstimate();
                            tallyEstimate.StationEstimateList[counter].ValidRecord = false;
                        }


                        for (int stationCounter = 0; stationCounter < estimateResult.stationEstimates.Length; stationCounter++)
                        {
                            //get reference to the station estimate record
                            TallyService.stationEstimates tallyEstimateResult = estimateResult.stationEstimates[stationCounter];

                            //the scores are stored in an array, so loop through them to get the value
                            //the way this cmm system is built we onlly get one estimate at a time
                            for (int estimateCounter = 0; estimateCounter < tallyEstimateResult.estimates.Length; estimateCounter++)
                            {
                                //access a new record
                                stationEstimateCounter++;
                                TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[stationEstimateCounter];

                                TallyService.estimate reportEstimate = tallyEstimateResult.estimates[estimateCounter];

                                CMM.TallyEstimateDefinition findDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportEstimate.estimateTypeCode);

                                stationEstimate.TallyEstimateDefinitionID = findDefinition.TallyEstimateDefinitionID;
                                stationEstimate.TallyDayPartStandardID = this.TallyDayPartStandardID;
                                stationEstimate.TallyDemoStandardID = this.TallyDemoStandardID;


                                stationEstimate.Value = reportEstimate.value;
                                stationEstimate.TextValue = Functions.cmm_cstr(reportEstimate.value);

                                //round up by 1000 to get a whole number
                                double roundedValue = stationEstimate.Value * 1000;
                                roundedValue = Functions.cmm_round(roundedValue);
                                stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                                //populate new estimate with the results
                                stationEstimate.ValidRecord = true;
                                stationEstimate.InternalNielsenStationID = tallyEstimateResult.stationId;
                                stationEstimate.StationCallLetters = tallyEstimateResult.station.callLetters;
                                stationEstimate.StationBand = tallyEstimateResult.station.band;
                                stationEstimate.NielsenFormat = tallyEstimateResult.station.format;
                                stationEstimate.NielsenMarketID = tallyEstimate.NielsenMarketID;
                                stationEstimate.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                stationEstimate.BookWeek = this.WeekNum;

                            }
                        }


                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.ValidRecord);


                        //if we have Station estimate, then set the rank
                        if (tallyEstimate.StationEstimateList.Length > 0)
                        {
                            TallyEstimate.SetMarketRank(tallyEstimate);
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there are total estimates then get those values
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.totalEstimates != null)
                    {
                        //now store into an estimate
                        //initialize the array to hold the estimates
                        tallyEstimate.IsTotal = true;

                        tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[estimateResult.totalEstimates.estimates.Length];

                        for (int totalCounter = 0; totalCounter < estimateResult.totalEstimates.estimates.Length; totalCounter++)
                        {
                            TallyService.estimate reportTotalEstiamte = estimateResult.totalEstimates.estimates[totalCounter];

                            //initialize a record to store the data and get quick reference "stationEstimate"
                            tallyEstimate.TotalEstimateList[totalCounter] = new TallyEstimate.TotalEstimate();
                            tallyEstimate.TotalEstimateList[totalCounter].Value = reportTotalEstiamte.value;
                            tallyEstimate.TotalEstimateList[totalCounter].MarketID = nielsenMarketID;

                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportTotalEstiamte.estimateTypeCode);
                            tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;

                            if (tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID == 34)
                            {
                                tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = 67;
                            }
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDayPartStandardID = this.TallyDayPartStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDemoStandardID = this.TallyDemoStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            tallyEstimate.TotalEstimateList[totalCounter].BookWeek = this.WeekNum;
                        }
                    }
                    #endregion

                }

                tallyEstimate.ValidRecord = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;

            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }
        public TallyEstimate GetResultsSummaryFromTable(CMM.TallyBookSummaryData[] tallyBookSummaryDataList, int nielsenMarketID)
        {

            TallyEstimate tallyEstimate = new TallyEstimate();

            /**********************************************************************************************/
            //now set the variables for the TallyEstimate so we can refer back to it later
            /**********************************************************************************************/
            tallyEstimate.EstimateType = this.EstimateType;
            tallyEstimate.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
            tallyEstimate.DayPart = this.DayPart;

            tallyEstimate.EthnicName = this.EthnicName;
            tallyEstimate.NielsenMarketID = nielsenMarketID;

            //initialize, in case we don't have data
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            try
            {
                /**************************************************************************************************/
                //let's check to see if we have station estimates
                /**************************************************************************************************/
                #region
                if (tallyBookSummaryDataList.Length > 0)
                {
                    tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[tallyBookSummaryDataList.Length];

                    for (int recordCounter = 0; recordCounter < tallyBookSummaryDataList.Length; recordCounter++)
                    {
                        CMM.TallyBookSummaryData tallyBookSummaryData = tallyBookSummaryDataList[recordCounter];
                        tallyEstimate.StationEstimateList[recordCounter] = new StationEstimate();
                        TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[recordCounter];

                        stationEstimate.ValidRecord = true;
                        stationEstimate.NielsenMarketID = tallyBookSummaryData.NielsenMarketID;
                        stationEstimate.NielsenCalendarID = tallyBookSummaryData.NielsenCalendarID;
                        stationEstimate.TallyEstimateDefinitionID = tallyBookSummaryData.TallyEstimateDefinitionID;
                        stationEstimate.TallyDayPartStandardID = tallyBookSummaryData.TallyDayPartStandardID;
                        stationEstimate.TallyDemoStandardID = tallyBookSummaryData.TallyDemoStandardID;
                        stationEstimate.Value = tallyBookSummaryData.EstimateValue;
                        stationEstimate.TextValue = Functions.cmm_cstr(tallyBookSummaryData.EstimateValue);

                        //round up by 1000 to get a whole number
                        double roundedValue = stationEstimate.Value * 1000;
                        roundedValue = Functions.cmm_round(roundedValue);
                        stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                    }



                    //if we have Station estimate, then set the rank
                    if (tallyEstimate.StationEstimateList.Length > 0)
                    {
                        TallyEstimate.SetMarketRank(tallyEstimate);
                    }
                    tallyEstimate.ValidRecord = true;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;
            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }


        public TallyEstimate GetResultsSummaryAverage(CMM.Tally.WebService webService = null)
        {
            /******************************************************/
            // make sure we have a webservice call
            /******************************************************/
            if (webService == null)
            {
                webService = new Tally.WebService(Tally.WEBSERVICE_NETWORK);
            }

            /******************************************************/
            //variable to show the XML Result as string if we want
            /******************************************************/
            TallyEstimate tallyEstimate = new TallyEstimate();
            string finalXMLResult = "";
            int nielsenMarketID = 0;

            /******************************************************/
            //setup the filter set, used to pull the filter data
            /******************************************************/
            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
            TallyService.requestFilter[] subFilterList = null;
            requestFilterSet.joinType = "OR";

            /******************************************************/
            //for the request filter, how many filter sets
            /******************************************************/
            if (this.TallyDemoStandardID > 0)
            {
                this.DemoList = TallyDemoStandardGroup.ListByStandard(this.TallyDemoStandardID);
            }

            requestFilterSet.filterSets = new TallyService.requestFilterSet[this.DemoList.Length];
            for (int filterCounter = 0; filterCounter < this.DemoList.Length; filterCounter++)
            {
                int subFilterListCounter = -1;

                requestFilterSet.filterSets[filterCounter] = new TallyService.requestFilterSet();

                TallyDemoStandardGroup demoGroup = this.DemoList[filterCounter];

                demoGroup.GetOptionList();


                subFilterList = new TallyService.requestFilter[demoGroup.OptionList.Length];

                bool useBuiltInEthnic = false;

                for (int optionCounter = 0; optionCounter < demoGroup.OptionList.Length; optionCounter++)
                {
                    TallyDemoStandardGroupOption groupOption = demoGroup.OptionList[optionCounter];
                    TallyAttributeDescriptor descriptor = new TallyAttributeDescriptor(groupOption.TallyAttributeDescriptorID);

                    string[] optionValueArray = Functions.Split(groupOption.OptionValues);

                    TallyAttributeDescriptorOption descriptorOption = new TallyAttributeDescriptorOption(Functions.cmm_cint(groupOption.OptionValues));
                    subFilterListCounter++;

                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = groupOption.Operand;
                    subFilterList[subFilterListCounter].attribute = descriptor.Name;
                    subFilterList[subFilterListCounter].value = descriptorOption.Code;

                    if (descriptor.Name == "ethnic")
                    {
                        useBuiltInEthnic = true;
                    }

                }

                MetroSegmentOfAudience = true;
                if ((MetroSegmentOfAudience) || (useBuiltInEthnic))
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].operand = "=";
                    subFilterList[subFilterListCounter].attribute = "metro_segment_of_audience";
                    subFilterList[subFilterListCounter].value = "true";
                }

                if (this.EthnicName != "All")
                {
                    Array.Resize(ref subFilterList, subFilterList.Length + 1);

                    subFilterListCounter++;
                    subFilterList[subFilterListCounter] = new TallyService.requestFilter();
                    subFilterList[subFilterListCounter].attribute = "ethnic";
                    subFilterList[subFilterListCounter].operand = "in";
                    subFilterList[subFilterListCounter].value = this.EthnicName;
                }

                requestFilterSet.filterSets[filterCounter].requestFilters = subFilterList;
                requestFilterSet.filterSets[filterCounter].joinType = "AND";
            }


            /******************************************************/
            //There shoudl only by one book
            /******************************************************/
            if (this.BookList.Length != 1)
            {
                tallyEstimate.ValidRecord = false;
                return tallyEstimate;
            }

            /******************************************************/
            //now that we have all the books set to the dataSetIDs
            /******************************************************/
            #region
            TallyBook tallyBook = this.BookList[0];
            nielsenMarketID = tallyBook.NielsenMarketID;

            string[] dateSetIDs = new string[3];
            //CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[3];

            tallyBook = new CMM.TallyBook(nielsenMarketID, 4, 2026);
            dateSetIDs[0] = tallyBook.ReportingDataSetID;

            tallyBook = new CMM.TallyBook(nielsenMarketID, 3, 2026);
            dateSetIDs[1] = tallyBook.ReportingDataSetID;

            tallyBook = new CMM.TallyBook(nielsenMarketID, 2, 2026);
            dateSetIDs[2] = tallyBook.ReportingDataSetID;

            estimateRequest.reportingDataSetIds = dateSetIDs;
            #endregion


            /******************************************************/
            //if there are week numbers
            /******************************************************/
            if ((this.WeekNum > 0) && (this.WeekNum != 99))
            {
                int?[] weekNumList = new int?[1];
                weekNumList[0] = new int();
                weekNumList[0] = this.WeekNum; ;

                estimateRequest.subSurveyWeeks = weekNumList;
            }
            /******************************************************/


            /******************************************************/
            //set the EstimateType (aqh_share, etC)
            /******************************************************/
            string[] estimateTypeList = null; // new string[3];
            if (!string.IsNullOrEmpty(this.EstimateType))
            {
                estimateTypeList = Functions.Split(this.EstimateType);
            }
            else
            {
                estimateTypeList = new string[3];
                estimateTypeList[0] = "aqh_share";
                estimateTypeList[1] = "aqh";
                estimateTypeList[2] = "market_total_aqh";
            }
            estimateRequest.estimateTypeCodes = estimateTypeList;
            /******************************************************/


            /******************************************************/
            //setup the dayparts
            /******************************************************/
            if (this.TallyDayPartStandardID > 0)
            {
                CMM.TallyReportGroupDayPart dayPart = new TallyReportGroupDayPart();
                dayPart.TallyDayPartStandardID = this.TallyDayPartStandardID;
                dayPart.BuildDefinition();
                estimateRequest.dayparts = dayPart.DayPartDefinitions;
            }
            else
            {
                estimateRequest.dayparts = this.DayPart.DayPartDefinitions;
            }
            /******************************************************/

            /******************************************************/
            //set the filter (ex M18-24, white)
            /******************************************************/
            estimateRequest.filterSet = requestFilterSet;


            if (this.StationList.Length > 0)
            {
                TallyService.stationGroup[] stationGroupList = new TallyService.stationGroup[1];
                stationGroupList[0] = new TallyService.stationGroup();
                stationGroupList[0].groupName = "Cluster List";
                stationGroupList[0].stationsInGroup = this.StationList;
                estimateRequest.stationGroups = stationGroupList;

            }

            /******************************************************/
            //now that we have everything built, send in the estimateRequest and get the result
            /******************************************************/
            TallyService.estimateResult estimateResult = null;

            /**********************************************************************************************/
            //now set the variables for the TallyEstimate so we can refer back to it later
            /**********************************************************************************************/
            tallyEstimate.EstimateType = this.EstimateType;
            tallyEstimate.TallyEstimateDefinitionID = this.TallyEstimateDefinitionID;
            tallyEstimate.DayPart = this.DayPart;

            tallyEstimate.EthnicName = this.EthnicName;
            tallyEstimate.NielsenMarketID = nielsenMarketID;

            //initialize, in case we don't have data
            tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[0];
            tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[0];

            CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar();
            if (this.BookList.Length == 1)
            {
                CMM.TallyBook tempTallyBook = this.BookList[0];
                tallyEstimate.BookMonth = tempTallyBook.Month;
                tallyEstimate.BookYear = tempTallyBook.Year;
                tallyEstimate.BookWeek = this.WeekNum;

                int bookWeek = this.WeekNum;
                if (bookWeek == 0)
                {
                    bookWeek = 99;
                    tallyEstimate.BookWeek = 0;
                }
                nielsenCalendar = new CMM.NielsenCalendar(tempTallyBook.Year, tempTallyBook.Month, bookWeek);
            }


            try
            {

                if (this.IsFullBook)
                {
                    /******************************************************/
                    //Load The Data Set, get the data, unload the dataset
                    /******************************************************/
                    for (int counter = 0; counter < dateSetIDs.Length; counter++)
                    {
                        CMM.TallyService.reportingDataSet dataSet = new reportingDataSet();
                        dataSet.id = estimateRequest.reportingDataSetIds[counter];

                        webService.TallyServer.loadDataSet(dataSet);
                    }
                    estimateResult = webService.TallyServer.getEstimate(estimateRequest);
//                    webService.TallyServer.unloadDataSet(reportingDataSetList[0]);

                    /******************************************************/
                    //serialize this so we can get the XML Text.
                    //this is not needed to run, this is for debugging purposes only
                    /******************************************************/
                    #region
                    System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                    using (var sww = new StringWriter())
                    {
                        using (XmlWriter writer = XmlWriter.Create(sww))
                        {
                            serializer.Serialize(writer, estimateResult);
                            finalXMLResult = sww.ToString(); //Get XML
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there is an error in the estimate, set the variable and return the estimate
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.errors != null)
                    {
                        tallyEstimate.ErrorEstimateList = new TallyEstimate.ErrorEstimate[estimateResult.errors.Length];
                        for (int errorCounter = 0; errorCounter < estimateResult.errors.Length; errorCounter++)
                        {
                            TallyService.requestError requestError = estimateResult.errors[errorCounter];

                            tallyEstimate.ErrorEstimateList[errorCounter] = new TallyEstimate.ErrorEstimate();
                            tallyEstimate.ErrorEstimateList[errorCounter].ErrorCode = requestError.errorCode;
                            tallyEstimate.ErrorEstimateList[errorCounter].Message = requestError.message;
                            tallyEstimate.HasError = true;
                        }
                        return tallyEstimate;
                    }
                    #endregion

                    /**************************************************************************************************/
                    //looks like there were NO ERRORS, so that's good, so let's get the data
                    /**************************************************************************************************/

                    //get a list of the definitions so we can find it later
                    CMM.TallyEstimateDefinition[] definitionList = CMM.TallyEstimateDefinition.List();

                    /**************************************************************************************************/
                    //let's check to see if we have station estimates
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.stationEstimates != null)
                    {
                        //loop through all the station estimates and store them
                        int stationEstimateCounter = -1;

                        //initialize the array to hold the estimates
                        tallyEstimate.StationEstimateList = new TallyEstimate.StationEstimate[50000];
                        for (int counter = 0; counter < tallyEstimate.StationEstimateList.Length; counter++)
                        {
                            tallyEstimate.StationEstimateList[counter] = new CMM.TallyEstimate.StationEstimate();
                            tallyEstimate.StationEstimateList[counter].ValidRecord = false;
                        }


                        for (int stationCounter = 0; stationCounter < estimateResult.stationEstimates.Length; stationCounter++)
                        {
                            //get reference to the station estimate record
                            TallyService.stationEstimates tallyEstimateResult = estimateResult.stationEstimates[stationCounter];

                            //the scores are stored in an array, so loop through them to get the value
                            //the way this cmm system is built we onlly get one estimate at a time
                            for (int estimateCounter = 0; estimateCounter < tallyEstimateResult.estimates.Length; estimateCounter++)
                            {
                                //access a new record
                                stationEstimateCounter++;
                                TallyEstimate.StationEstimate stationEstimate = tallyEstimate.StationEstimateList[stationEstimateCounter];

                                TallyService.estimate reportEstimate = tallyEstimateResult.estimates[estimateCounter];

                                CMM.TallyEstimateDefinition findDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportEstimate.estimateTypeCode);

                                stationEstimate.TallyEstimateDefinitionID = findDefinition.TallyEstimateDefinitionID;
                                stationEstimate.TallyDayPartStandardID = this.TallyDayPartStandardID;
                                stationEstimate.TallyDemoStandardID = this.TallyDemoStandardID;


                                stationEstimate.Value = reportEstimate.value;
                                stationEstimate.TextValue = Functions.cmm_cstr(reportEstimate.value);

                                //round up by 1000 to get a whole number
                                double roundedValue = stationEstimate.Value * 1000;
                                roundedValue = Functions.cmm_round(roundedValue);
                                stationEstimate.RoundedValue = Functions.cmm_cint(roundedValue);

                                //populate new estimate with the results
                                stationEstimate.ValidRecord = true;
                                stationEstimate.InternalNielsenStationID = tallyEstimateResult.stationId;
                                stationEstimate.StationCallLetters = tallyEstimateResult.station.callLetters;
                                stationEstimate.StationBand = tallyEstimateResult.station.band;
                                stationEstimate.NielsenFormat = tallyEstimateResult.station.format;
                                stationEstimate.NielsenMarketID = tallyEstimate.NielsenMarketID;
                                stationEstimate.NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                stationEstimate.BookWeek = this.WeekNum;

                            }
                        }


                        tallyEstimate.StationEstimateList = Array.FindAll(tallyEstimate.StationEstimateList, x => x.ValidRecord);


                        //if we have Station estimate, then set the rank
                        if (tallyEstimate.StationEstimateList.Length > 0)
                        {
                            TallyEstimate.SetMarketRank(tallyEstimate);
                        }
                    }
                    #endregion

                    /**************************************************************************************************/
                    //if there are total estimates then get those values
                    /**************************************************************************************************/
                    #region
                    if (estimateResult.totalEstimates != null)
                    {
                        //now store into an estimate
                        //initialize the array to hold the estimates
                        tallyEstimate.IsTotal = true;

                        tallyEstimate.TotalEstimateList = new TallyEstimate.TotalEstimate[estimateResult.totalEstimates.estimates.Length];

                        for (int totalCounter = 0; totalCounter < estimateResult.totalEstimates.estimates.Length; totalCounter++)
                        {
                            TallyService.estimate reportTotalEstiamte = estimateResult.totalEstimates.estimates[totalCounter];

                            //initialize a record to store the data and get quick reference "stationEstimate"
                            tallyEstimate.TotalEstimateList[totalCounter] = new TallyEstimate.TotalEstimate();
                            tallyEstimate.TotalEstimateList[totalCounter].Value = reportTotalEstiamte.value;
                            tallyEstimate.TotalEstimateList[totalCounter].MarketID = nielsenMarketID;

                            CMM.TallyEstimateDefinition estimateDefinition = CMM.TallyEstimateDefinition.FindByCode(definitionList, reportTotalEstiamte.estimateTypeCode);
                            tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = estimateDefinition.TallyEstimateDefinitionID;

                            if (tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID == 34)
                            {
                                tallyEstimate.TotalEstimateList[totalCounter].TallyEstimateDefinitionID = 67;
                            }
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDayPartStandardID = this.TallyDayPartStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].TallyDemoStandardID = this.TallyDemoStandardID;
                            tallyEstimate.TotalEstimateList[totalCounter].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            tallyEstimate.TotalEstimateList[totalCounter].BookWeek = this.WeekNum;
                        }
                    }
                    #endregion

                }

                tallyEstimate.ValidRecord = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                tallyEstimate.ValidRecord = false;

            }


            /**************************************************************************************************/
            //we are done, return the results and let the other program do what it wants with them
            /**************************************************************************************************/
            return tallyEstimate;

        }

        /*************************************************************************/



    }
}
