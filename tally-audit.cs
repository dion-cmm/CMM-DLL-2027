using System;
using System.IO;
using System.Xml;
using System.Threading.Tasks;

using System.Linq;
namespace CMM
{
    public class TallyAudit
    {
   

        public static string GetAuditDefaultFileNameFormat()
        {
            string defaultNameFormat = "Audit-[BOOK_ID].xlsx";
            return defaultNameFormat;
        }
        /****************************************************************************************************/
        public static void ProcessBooks(CMM.Tally.WebService webService, Tally.BookData[] tallyBookDataList)
        {
            //start the time
            DateTime startDateTime = DateTime.Now;

            string consoleMessage = "";
            //now that we have a list of books we can begin to build the Parallels process

            //setup the number of actions that there are books
            Action[] actionsArray = new Action[tallyBookDataList.Length];

            //display a list of the books that will processing
            consoleMessage = "The following book(s) will be processed";
            for (int dataSetCounter = 0; dataSetCounter < tallyBookDataList.Length; dataSetCounter++)
            {
                CMM.Tally.BookData tallyBookData = tallyBookDataList[dataSetCounter];

                consoleMessage = dataSetCounter + 1 + ": " + tallyBookData.FullBookName();
            }

       
            if (webService.SingleMarketProcessing)
            {
                consoleMessage = "--------- BEGIN SINGLE BOOKS --------";
       
                for (int dataSetCounter = 0; dataSetCounter < tallyBookDataList.Length; dataSetCounter++)
                {
                    CMM.Tally.BookData tallyBookData = tallyBookDataList[dataSetCounter];

                    consoleMessage = "BEGIN: " + dataSetCounter + 1 + ": " + tallyBookData.FullBookName();
                   
                    CMM.TallyAudit.ProcessBook(tallyBookData, webService);
                }
            }
            else
            {
                for (int dataSetCounter = 0; dataSetCounter < tallyBookDataList.Length; dataSetCounter++)
                {
                    CMM.Tally.BookData tallyBookData = tallyBookDataList[dataSetCounter];

                    actionsArray[dataSetCounter] = () => CMM.TallyAudit.ProcessBook(tallyBookData, webService);
                }

            
                //execute it
                try
                {
                    Parallel.Invoke(actionsArray);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }



          

            for (int dataSetCounter = 0; dataSetCounter < tallyBookDataList.Length; dataSetCounter++)
            {
                CMM.Tally.BookData tallyBookData = tallyBookDataList[dataSetCounter];

                consoleMessage = "Saving Excel File: " + tallyBookData.FullBookName();
              
                if (tallyBookData.ProcessSuccessful)
                {
                    CMM.TallyAudit.WriteExcelFile(tallyBookData, webService.ExportLocation);

                    //if the export was successful, then we don't need to process the book anymore
                    if (tallyBookData.ExportSuccessful)
                    {
                        //write the book to the processed folder
                        consoleMessage = "Export Successfull";
                    }
                    else
                    {
                        consoleMessage = "Export Failed: " + tallyBookData.ExportMessage;
                    }
                }
                else
                {
                    consoleMessage = "Extraction Failed: " + tallyBookData.FullBookName();

                }

             
            }

            //turn cursor off

            DateTime endDateTime = DateTime.Now;
            TimeSpan duration = endDateTime - startDateTime;
            consoleMessage = "---------------------------------------" + System.Environment.NewLine;
            consoleMessage += "---------- PROCESS COMPLETED ----------" + System.Environment.NewLine;
            consoleMessage += "---------- " + duration + " min(s) ----" + System.Environment.NewLine;
          
        }
        public static void ProcessBook(Tally.BookData tallyBookData, CMM.Tally.WebService webService)
        {
            DateTime startTime = DateTime.Now;
    //let's load the data set and initialize it into an array for other calls
            #region
            webService.TallyServer.loadDataSet(tallyBookData.TallyDataSet);
            TallyService.reportingDataSet[] reportingDataSetList = new TallyService.reportingDataSet[1];
            reportingDataSetList[0] = tallyBookData.TallyDataSet;
            tallyBookData.reportingDataSetList = reportingDataSetList;
            #endregion

            //load the gender list
            #region
            tallyBookData.GenderList = TallyGender.SetupGenderGroups();
            #endregion

            //get a list of zips in the market
            #region
            tallyBookData.ZipList = GetZipList(tallyBookData.reportingDataSetList, webService);
            #endregion

            //get a list of stations
            #region
            //tallyBookData.StationList = GetStationList(tallyBookData.reportingDataSetList, webService);
            #endregion

            //get a list of ethnics
            #region
            tallyBookData.AttributeDescriptorList = GetEthnicOptions(tallyBookData.reportingDataSetList, webService);
            TallyEthnic.SetupEthnicGroups(tallyBookData);
            #endregion

            //setup the age groups, ethnic, and gender groups
            #region
            tallyBookData.AgeGroupList = TallyAgeGroup.CreateAgeGroups(tallyBookData.StationList);
            #endregion

            //load up all the cells
            #region
            tallyBookData.SetupZipCellData();
            #endregion

            //Compute Grand Total Zip Totals?
            #region
            tallyBookData.ComputeZipGrandTotals();
            #endregion

            //Compute Age Group Totlals
            #region
            tallyBookData.ComputeCellDataAgeGroups();
            #endregion

            //Compute Zip  Totlals
            #region
            tallyBookData.ComputeCellDataIndividualZips();
            #endregion

            //* update the final values
            #region
            tallyBookData.UpdateCellDataFinal();
            #endregion

            //compute cell data
            #region
            for (int counter = 0; counter < tallyBookData.ZipList.Length; counter++)
            {
                TallyZip tallyZip = tallyBookData.ZipList[counter];

                tallyZip.CellData = Array.FindAll(tallyZip.CellData, x => x.AQH > 0);
                tallyZip.CellData = Array.FindAll(tallyZip.CellData, x => x.AQH != Double.NaN);

            }
            #endregion

            tallyBookData.ProcessSuccessful = true;

            DateTime endTime = DateTime.Now;
            TimeSpan duration = endTime - startTime;
            tallyBookData.ProcessDuration = duration;

            //unload the datasert and the webservive
            webService.TallyServer.unloadDataSet(tallyBookData.TallyDataSet);
            webService.TallyServer.Dispose();


        }
        /****************************************************************************************************/
        public static void WriteExcelFile(Tally.BookData tallyBookData, string exportPath = "", string fileNameFormat = "")
        {

            int rowIndex = 0;
            int columnIndex = 0;
            int worksheetCounter = -1;
            int summaryCounter = 0;

            try
            {

                string fileName = "";

                if (string.IsNullOrEmpty(exportPath))
                {
                    exportPath = Globals.TemporaryProcessingPath();
                }


                if (string.IsNullOrEmpty(fileNameFormat))
                {
                    fileNameFormat = GetAuditDefaultFileNameFormat();
                }

                fileNameFormat = Functions.cmm_replace(fileNameFormat, "[BOOK_ID]", tallyBookData.id);
                fileName = exportPath + fileNameFormat;

                //remove the file if already exists
                CMM.Functions.FileRemove(fileName);

                //initializer the file
                #region
                CMM.CMMExcel cmmExcelFile = new CMMExcel(fileName, false);
                cmmExcelFile.FreezeHeader();
                #endregion;

                //let's see if we have any summary tabs


                //create tab name and initialize tab
                #region
                worksheetCounter++;
                summaryCounter++;
                string tabName = "Summary Tab " + summaryCounter;
                cmmExcelFile.NewWorkSheet(worksheetCounter, tabName);
                #endregion

                /******************************/
                //Header Row
                /******************************/
                #region

                rowIndex = 0;
                columnIndex = 0;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Zip", "", 65);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Age", "", 65);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Gender", "", 65);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Ethnicity", "", 90);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Value", "", 90);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Zip", "", 90);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Age", "", 90);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Gender", "", 90);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Ethnicity", "", 90);

                int stationStartColumn = columnIndex;
                for (int stationCounter = 0; stationCounter < tallyBookData.StationList.Length; stationCounter++)
                {
                    TallyStationData stationData = tallyBookData.StationList[stationCounter];
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, stationData.StationCalls, "", 125);

                }

                #endregion
                /******************************/
                //End Header Row
                /******************************/

                #region
                //now find the options that match this one
                for (int zipCounter = 0; zipCounter < tallyBookData.ZipList.Length; zipCounter++)
                {
                    TallyZip tallyZip = tallyBookData.ZipList[zipCounter];


                    for (int genderCounter = 0; genderCounter < tallyBookData.GenderList.Length; genderCounter++)
                    {
                        TallyGender tallyGender = tallyBookData.GenderList[genderCounter];

                        for (int ethnicCounter = 0; ethnicCounter < tallyBookData.EthnicList.Length; ethnicCounter++)
                        {
                            TallyEthnic tallyEthnic = tallyBookData.EthnicList[ethnicCounter];

                            for (int ageCounter = 0; ageCounter < tallyBookData.AgeGroupList.Length; ageCounter++)
                            {
                                TallyAgeGroup ageGroup = tallyBookData.AgeGroupList[ageCounter];
                                double cellTotalAQH = 0;

                                for (int stationCounter = 0; stationCounter < tallyBookData.StationList.Length; stationCounter++)
                                {
                                    TallyStationData stationData = tallyBookData.StationList[stationCounter];
                                    columnIndex++;

                                    double writeAQH = 0;
                                    for (int cellDataCounter = 0; cellDataCounter < tallyZip.CellData.Length; cellDataCounter++)
                                    {
                                        TallyCellData tallyCellData = tallyZip.CellData[cellDataCounter];

                                        if (tallyCellData.Gender == tallyGender.GenderName)
                                        {
                                            if (tallyEthnic.EthnicName == tallyCellData.Ethnicity)
                                            {
                                                if (ageGroup.AgeRange == tallyCellData.AgeGroup)
                                                {
                                                    if (tallyCellData.StationID == stationData.StationID)
                                                    {
                                                        writeAQH = tallyCellData.AQH;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    writeAQH = Functions.RoundDownAt5(writeAQH, 2);
                                    cellTotalAQH += writeAQH;
                                }


                                //only if we want to write a row that has data
                                if (cellTotalAQH > 0)
                                {
                                    rowIndex++;
                                    columnIndex = 0;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, zipCounter);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, ageCounter);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, genderCounter);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, ethnicCounter);

                                    columnIndex++;
                                    cellTotalAQH = Functions.cmm_round(cellTotalAQH);
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.cmm_cint(cellTotalAQH));

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, tallyZip.Zipcode);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, ageGroup.AgeRange, "text");

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, tallyGender.GenderName);

                                    columnIndex++;
                                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, tallyEthnic.EthnicName);

                                    for (int stationCounter = 0; stationCounter < tallyBookData.StationList.Length; stationCounter++)
                                    {
                                        TallyStationData stationData = tallyBookData.StationList[stationCounter];
                                        columnIndex++;

                                        double writeAQH = 0;
                                        for (int cellDataCounter = 0; cellDataCounter < tallyZip.CellData.Length; cellDataCounter++)
                                        {
                                            TallyCellData tallyCellData = tallyZip.CellData[cellDataCounter];

                                            if (tallyCellData.Gender == tallyGender.GenderName)
                                            {
                                                if (tallyEthnic.EthnicName == tallyCellData.Ethnicity)
                                                {
                                                    if (ageGroup.AgeRange == tallyCellData.AgeGroup)
                                                    {
                                                        if (tallyCellData.StationID == stationData.StationID)
                                                        {
                                                            writeAQH = tallyCellData.AQH;
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                        writeAQH = Functions.RoundDownAt5(writeAQH, 2);


                                        if (writeAQH > 0)
                                        {
                                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, writeAQH);
                                        }
                                        else
                                        {
                                            int noAQH = 0;
                                            cmmExcelFile.WriteCellData(rowIndex, columnIndex, noAQH);

                                        }
                                    }


                                }
                            }
                        }
                    }

                }

                #endregion



                //save the file
                cmmExcelFile.Save();

                tallyBookData.ExportSuccessful = true;
                tallyBookData.ExportMessage = fileName;
            }
            catch (Exception ex)
            {

                tallyBookData.ExportSuccessful = false;
                tallyBookData.ExportMessage = ex.Message;

            }

        }
        public static string[] GetEstimateTypeList()
        {
            //string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");
            string[] estimateTypeList = Functions.Split("aqh,aqh_share,unrounded_aqh,unrounded_cume,unrounded_market_total_aqh");

            return estimateTypeList;
        }
        public static string GetZips(TallyService.reportingDataSet[] reportingDataSet, CMM.Tally.WebService webService)
        {

            string zipList = "";

            TallyService.geographyList geographyList = webService.TallyServer.getGeography(reportingDataSet);

            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(geographyList.GetType());

            string finalResult2 = "";
            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    serializer.Serialize(writer, geographyList);
                    finalResult2 = sww.ToString(); // Your XML
                }
            }

            for (int counter = 0; counter < geographyList.geographies.Length; counter++)
            {

                TallyService.geography geography = geographyList.geographies[counter];

                string tempZip = geography.zipString;

                if (!string.IsNullOrEmpty(zipList))
                {
                    zipList += ",";
                }

                zipList += tempZip;
            }

            return zipList;



        }
        /****************************************************************************************************/
        public static TallyZip[] GetZipList(TallyService.reportingDataSet[] reportingDataSetList, CMM.Tally.WebService webService)
        {
            //set variables
            string zipList = "";
            TallyZip[] tallyZipList = null;

            //connnect webservice and get geography list
            TallyService.geographyList geographyList = webService.TallyServer.getGeography(reportingDataSetList);

            //create a string list of all the zips (comman delimitted)
            for (int counter = 0; counter < geographyList.geographies.Length; counter++)
            {
                TallyService.geography geography1 = geographyList.geographies[counter];

                string tempZip = geography1.zipString;

                if (!string.IsNullOrEmpty(zipList))
                {
                    zipList += ",";
                }

                zipList += tempZip;
            }

            //remove duplicates from the list
            string uniqueList = Functions.RemoveDuplicates(zipList);

            //now create stsring array of all the zips from the string
            string[] uniqueListArray = Functions.Split(uniqueList);

            //now create an array to store the zips
            tallyZipList = new TallyZip[uniqueListArray.Length];
            for (int counter = 0; counter < uniqueListArray.Length; counter++)
            {
                string tempZip = uniqueListArray[counter];
                tallyZipList[counter] = new TallyZip();
                tallyZipList[counter].Zipcode = tempZip;
            }

            //now sort the zip list
            Array.Sort(tallyZipList, delegate (TallyZip x, TallyZip y) { return x.Zipcode.CompareTo(y.Zipcode); });

            //return the list
            return tallyZipList;

        }

        public static TallyService.attributeValueDescriptorList GetEthnicOptions(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.attributeValueDescriptorList attributeValueDescriptorList = webService.TallyServer.getAttributeValueDescriptorsByName(reportingDataSetList, "ethnic");

            //return the list
            return attributeValueDescriptorList;
        }
        /****************************************************************************************************/
        public static TallyService.dayPartDefinition[] GetDayPartDefinition()
        {
            TallyService.dayPartDefinition[] dayPartDefinitions = new TallyService.dayPartDefinition[1];
            dayPartDefinitions[0] = new TallyService.dayPartDefinition();
            dayPartDefinitions[0].startDayOfWeek = "MONDAY";
            dayPartDefinitions[0].endDayOfWeek = "SUNDAY";
            dayPartDefinitions[0].startQuarterHourOfDay = "0000";
            dayPartDefinitions[0].endQuarterHourOfDay = "2400";

            return dayPartDefinitions;

        }
        public static string GetStationTotals(TallyService.reportingDataSet reportingDataSet, string zipList, Tally.WebService webService)
        {

            string[] idList = Functions.Split(reportingDataSet.id.ToString());

            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
            estimateRequest.reportingDataSetIds = idList;


            estimateRequest.dayparts = GetDayPartDefinition();
            estimateRequest.estimateTypeCodes = GetEstimateTypeList();


            TallyService.requestFilter[] filterList = new TallyService.requestFilter[2];
            filterList[0] = new TallyService.requestFilter();
            filterList[0].operand = "in";
            filterList[0].attribute = "zip";
            filterList[0].value = zipList;

            filterList[1] = new TallyService.requestFilter();
            filterList[1].operand = "=";
            filterList[1].attribute = "metro_segment_of_audience";
            filterList[1].value = "true";

            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
            requestFilterSet.joinType = "AND";
            requestFilterSet.requestFilters = filterList;

            estimateRequest.filterSet = requestFilterSet;
            TallyService.estimateResult estimateResult = webService.TallyServer.getEstimate(estimateRequest);


            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());

            string finalResult = "";
            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    serializer.Serialize(writer, estimateResult);
                    finalResult = sww.ToString(); // Your XML
                }
            }

            double totalAQH = 0;

            for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
            {
                TallyService.stationEstimates stationEstimates = estimateResult.stationEstimates[counter];

                TallyService.estimate estimate = stationEstimates.estimates[0];

                double tempAQH = Functions.cmm_csng(estimate.value);  /* */
                totalAQH += tempAQH;
            }

            return finalResult;

        }
        public class TallyCellData
        {
            public int StationID = 0;
             public string Gender = "";
            public int AgeGroupID = 0;
            public string AgeGroup = "";
             public string Ethnicity = "";
            public double AQH = 0;

            public double Age1AQH = -2;
            public double Age2AQH = -2;
            public double Age3AQH = -2;
            public double Age4AQH = -2;

            public bool ValidRecord = false;

            public TallyCellData() { }

        }      
        public class TallyStationData
        {
            public int StationID = 0;
             public string StationCalls = "";

            public double TotalStationAQH = 0;
            public bool StartAgeOption1 = false;
            public bool StartAgeOption2 = false;
            public bool EndAgeOption1 = false;
            public bool EndAgeOption2 = false;

            public double TotalStationAQH1 = 0;
            public double TotalStationAQH2 = 0;
            public double TotalStationAQH3 = 0;
            public double TotalStationAQH4 = 0;

            public TallyStationData() { }


            public static string GenerateStringList1(TallyStationData[] tallyStationList)
            {
                string stationIDList = "";

                for (int stationCounter = 0; stationCounter < tallyStationList.Length; stationCounter++)
                {
                    TallyStationData talllyStation = tallyStationList[stationCounter];
                    int stationID = talllyStation.StationID;


                    if (!string.IsNullOrEmpty(stationIDList))
                    {
                        stationIDList += ",";
                    }
                    stationIDList += stationID.ToString(); ;


                }

                return stationIDList;
            }

            public TallyStationData DeepCopy()
            {
                TallyStationData stationData = (TallyStationData)this.MemberwiseClone();
                return stationData;
            }


           
            /*************************************************************************/
        }
        public class TallyAgeGroup
        {
            public int AgeGroupID = 0;
            public string AgeRange = "";

            public int StartAgeBase = 0;
             public string StartAgeBaseEstimate = "";

            public int StartAgeRemove = 0;
             public string StartAgeRemoveEstimate = "";

            public int EndAgeBase = 0;
             public string EndAgeBaseEstimate = "";

            public int EndAgeRemove = 0;
             public string EndAgeRemoveEstimate = "";


            public TallyStationData[] StationData = null;
            public bool ProcessStartAgeGroup = true;
            public bool ProcessEndAgeGroup = false;

            public TallyAgeGroup() { }



            public TallyService.requestFilter BuildRequestFilter(int optionType, ref bool processFilter)
            {
                TallyService.requestFilter requestFilter = new TallyService.requestFilter();
                switch (optionType)
                {
                    case 1:
                        requestFilter = new TallyService.requestFilter();
                        requestFilter.operand = "=";
                        requestFilter.attribute = this.StartAgeBaseEstimate;
                        requestFilter.value = this.StartAgeBase.ToString();

                        if (this.StartAgeBase == -1)
                        {
                            processFilter = false;
                        }
                        break;
                    case 2:
                        requestFilter = new TallyService.requestFilter();
                        requestFilter.operand = "=";
                        requestFilter.attribute = this.StartAgeRemoveEstimate;
                        requestFilter.value = this.StartAgeRemove.ToString();

                        if (this.StartAgeRemove == -1)
                        {
                            processFilter = false;
                        }
                        break;
                    case 3:
                        requestFilter = new TallyService.requestFilter();
                        requestFilter.operand = "=";
                        requestFilter.attribute = this.EndAgeBaseEstimate;
                        requestFilter.value = this.EndAgeBase.ToString();

                        if (this.EndAgeBase == -1)
                        {
                            processFilter = false;
                        }
                        break;
                    case 4:
                        requestFilter = new TallyService.requestFilter();
                        requestFilter.operand = "=";
                        requestFilter.attribute = this.EndAgeRemoveEstimate;
                        requestFilter.value = this.EndAgeRemove.ToString();

                        if (this.EndAgeRemove == -1)
                        {
                            processFilter = false;
                        }
                        break;
                }

                return requestFilter;


            }
            public static TallyAgeGroup[] CreateAgeGroups(TallyStationData[] tallyStationDataList)
            {
                TallyAgeGroup[] tallyAgeGroupList = new TallyAgeGroup[16];

                tallyAgeGroupList[0] = new TallyAgeGroup();
                tallyAgeGroupList[0].AgeGroupID = 0;
                tallyAgeGroupList[0].AgeRange = "6-11";
                tallyAgeGroupList[0].StartAgeBase = 6;
                tallyAgeGroupList[0].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[0].StartAgeRemove = 12;
                tallyAgeGroupList[0].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[0].EndAgeBase = 11;
                tallyAgeGroupList[0].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[0].EndAgeRemove = -1;
                tallyAgeGroupList[0].EndAgeRemoveEstimate = "";
                tallyAgeGroupList[0].SetupStations(tallyStationDataList);

                tallyAgeGroupList[1] = new TallyAgeGroup();
                tallyAgeGroupList[1].AgeGroupID = 1;
                tallyAgeGroupList[1].AgeRange = "12-17";
                tallyAgeGroupList[1].StartAgeBase = 12;
                tallyAgeGroupList[1].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[1].StartAgeRemove = 18;
                tallyAgeGroupList[1].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[1].EndAgeBase = 17;
                tallyAgeGroupList[1].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[1].EndAgeRemove = 11;
                tallyAgeGroupList[1].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[1].SetupStations(tallyStationDataList);

                tallyAgeGroupList[2] = new TallyAgeGroup();
                tallyAgeGroupList[2].AgeGroupID = 2;
                tallyAgeGroupList[2].AgeRange = "18-20";
                tallyAgeGroupList[2].StartAgeBase = 18;
                tallyAgeGroupList[2].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[2].StartAgeRemove = 21;
                tallyAgeGroupList[2].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[2].EndAgeBase = 20;
                tallyAgeGroupList[2].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[2].EndAgeRemove = 17;
                tallyAgeGroupList[2].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[2].SetupStations(tallyStationDataList);

                tallyAgeGroupList[3] = new TallyAgeGroup();
                tallyAgeGroupList[3].AgeGroupID = 3;
                tallyAgeGroupList[3].AgeRange = "21-24";
                tallyAgeGroupList[3].StartAgeBase = 21;
                tallyAgeGroupList[3].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[3].StartAgeRemove = 25;
                tallyAgeGroupList[3].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[3].EndAgeBase = 24;
                tallyAgeGroupList[3].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[3].EndAgeRemove = 20;
                tallyAgeGroupList[3].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[3].SetupStations(tallyStationDataList);

                tallyAgeGroupList[4] = new TallyAgeGroup();
                tallyAgeGroupList[4].AgeGroupID = 4;
                tallyAgeGroupList[4].AgeRange = "25-30";
                tallyAgeGroupList[4].StartAgeBase = 25;
                tallyAgeGroupList[4].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[4].StartAgeRemove = 31;
                tallyAgeGroupList[4].StartAgeRemoveEstimate = "nonstandard_start_age";
                tallyAgeGroupList[4].EndAgeBase = 30;
                tallyAgeGroupList[4].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[4].EndAgeRemove = 24;
                tallyAgeGroupList[4].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[4].SetupStations(tallyStationDataList);

                tallyAgeGroupList[5] = new TallyAgeGroup();
                tallyAgeGroupList[5].AgeGroupID = 5;
                tallyAgeGroupList[5].AgeRange = "31-34";
                tallyAgeGroupList[5].StartAgeBase = 31;
                tallyAgeGroupList[5].StartAgeBaseEstimate = "nonstandard_start_age";
                tallyAgeGroupList[5].StartAgeRemove = 35;
                tallyAgeGroupList[5].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[5].EndAgeBase = 34;
                tallyAgeGroupList[5].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[5].EndAgeRemove = 30;
                tallyAgeGroupList[5].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[5].SetupStations(tallyStationDataList);

                tallyAgeGroupList[6] = new TallyAgeGroup();
                tallyAgeGroupList[6].AgeGroupID = 6;
                tallyAgeGroupList[6].AgeRange = "35-40";
                tallyAgeGroupList[6].StartAgeBase = 35;
                tallyAgeGroupList[6].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[6].StartAgeRemove = 41;
                tallyAgeGroupList[6].StartAgeRemoveEstimate = "nonstandard_start_age";
                tallyAgeGroupList[6].EndAgeBase = 40;
                tallyAgeGroupList[6].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[6].EndAgeRemove = 34;
                tallyAgeGroupList[6].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[6].SetupStations(tallyStationDataList);

                tallyAgeGroupList[7] = new TallyAgeGroup();
                tallyAgeGroupList[7].AgeGroupID = 7;
                tallyAgeGroupList[7].AgeRange = "41-44";
                tallyAgeGroupList[7].StartAgeBase = 41;
                tallyAgeGroupList[7].StartAgeBaseEstimate = "nonstandard_start_age";
                tallyAgeGroupList[7].StartAgeRemove = 45;
                tallyAgeGroupList[7].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[7].EndAgeBase = 44;
                tallyAgeGroupList[7].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[7].EndAgeRemove = 40;
                tallyAgeGroupList[7].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[7].SetupStations(tallyStationDataList);

                tallyAgeGroupList[8] = new TallyAgeGroup();
                tallyAgeGroupList[8].AgeGroupID = 8;
                tallyAgeGroupList[8].AgeRange = "45-49";
                tallyAgeGroupList[8].StartAgeBase = 45;
                tallyAgeGroupList[8].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[8].StartAgeRemove = 50;
                tallyAgeGroupList[8].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[8].EndAgeBase = 49;
                tallyAgeGroupList[8].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[8].EndAgeRemove = 44;
                tallyAgeGroupList[8].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[8].SetupStations(tallyStationDataList);

                tallyAgeGroupList[9] = new TallyAgeGroup();
                tallyAgeGroupList[9].AgeGroupID = 9;
                tallyAgeGroupList[9].AgeRange = "50-50";
                tallyAgeGroupList[9].StartAgeBase = 50;
                tallyAgeGroupList[9].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[9].StartAgeRemove = 51;
                tallyAgeGroupList[9].StartAgeRemoveEstimate = "nonstandard_start_age";
                tallyAgeGroupList[9].EndAgeBase = 50;
                tallyAgeGroupList[9].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[9].EndAgeRemove = 49;
                tallyAgeGroupList[9].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[9].SetupStations(tallyStationDataList);

                tallyAgeGroupList[10] = new TallyAgeGroup();
                tallyAgeGroupList[10].AgeGroupID = 10;
                tallyAgeGroupList[10].AgeRange = "51-54";
                tallyAgeGroupList[10].StartAgeBase = 51;
                tallyAgeGroupList[10].StartAgeBaseEstimate = "nonstandard_start_age";
                tallyAgeGroupList[10].StartAgeRemove = 55;
                tallyAgeGroupList[10].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[10].EndAgeBase = 54;
                tallyAgeGroupList[10].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[10].EndAgeRemove = 50;
                tallyAgeGroupList[10].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[10].SetupStations(tallyStationDataList);

                tallyAgeGroupList[11] = new TallyAgeGroup();
                tallyAgeGroupList[11].AgeGroupID = 11;
                tallyAgeGroupList[11].AgeRange = "55-60";
                tallyAgeGroupList[11].StartAgeBase = 55;
                tallyAgeGroupList[11].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[11].StartAgeRemove = 61;
                tallyAgeGroupList[11].StartAgeRemoveEstimate = "nonstandard_start_age";
                tallyAgeGroupList[11].EndAgeBase = 60;
                tallyAgeGroupList[11].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[11].EndAgeRemove = 54;
                tallyAgeGroupList[11].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[11].SetupStations(tallyStationDataList);

                tallyAgeGroupList[12] = new TallyAgeGroup();
                tallyAgeGroupList[12].AgeGroupID = 12;
                tallyAgeGroupList[12].AgeRange = "61-64";
                tallyAgeGroupList[12].StartAgeBase = 61;
                tallyAgeGroupList[12].StartAgeBaseEstimate = "nonstandard_start_age";
                tallyAgeGroupList[12].StartAgeRemove = 65;
                tallyAgeGroupList[12].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[12].EndAgeBase = 64;
                tallyAgeGroupList[12].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[12].EndAgeRemove = 60;
                tallyAgeGroupList[12].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[12].SetupStations(tallyStationDataList);

                tallyAgeGroupList[13] = new TallyAgeGroup();
                tallyAgeGroupList[13].AgeGroupID = 13;
                tallyAgeGroupList[13].AgeRange = "65-70";
                tallyAgeGroupList[13].StartAgeBase = 65;
                tallyAgeGroupList[13].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[13].StartAgeRemove = 71;
                tallyAgeGroupList[13].StartAgeRemoveEstimate = "nonstandard_start_age";
                tallyAgeGroupList[13].EndAgeBase = 70;
                tallyAgeGroupList[13].EndAgeBaseEstimate = "nonstandard_end_age";
                tallyAgeGroupList[13].EndAgeRemove = 64;
                tallyAgeGroupList[13].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[13].SetupStations(tallyStationDataList);

                tallyAgeGroupList[14] = new TallyAgeGroup();
                tallyAgeGroupList[14].AgeGroupID = 14;
                tallyAgeGroupList[14].AgeRange = "71-74";
                tallyAgeGroupList[14].StartAgeBase = 71;
                tallyAgeGroupList[14].StartAgeBaseEstimate = "nonstandard_start_age";
                tallyAgeGroupList[14].StartAgeRemove = 75;
                tallyAgeGroupList[14].StartAgeRemoveEstimate = "start_age";
                tallyAgeGroupList[14].EndAgeBase = 74;
                tallyAgeGroupList[14].EndAgeBaseEstimate = "end_age";
                tallyAgeGroupList[14].EndAgeRemove = 70;
                tallyAgeGroupList[14].EndAgeRemoveEstimate = "nonstandard_end_age";
                tallyAgeGroupList[14].SetupStations(tallyStationDataList);

                tallyAgeGroupList[15] = new TallyAgeGroup();
                tallyAgeGroupList[15].AgeGroupID = 15;
                tallyAgeGroupList[15].AgeRange = "75+";
                tallyAgeGroupList[15].StartAgeBase = 75;
                tallyAgeGroupList[15].StartAgeBaseEstimate = "start_age";
                tallyAgeGroupList[15].StartAgeRemove = -1;
                tallyAgeGroupList[15].StartAgeRemoveEstimate = "";
                tallyAgeGroupList[15].EndAgeBase = -1;
                tallyAgeGroupList[15].EndAgeBaseEstimate = "";
                tallyAgeGroupList[15].EndAgeRemove = 74;
                tallyAgeGroupList[15].EndAgeRemoveEstimate = "end_age";
                tallyAgeGroupList[15].SetupStations(tallyStationDataList);

                return tallyAgeGroupList;
            }
            public void SetupStations(TallyStationData[] tallyStationList)
            {

                this.StationData = new TallyStationData[tallyStationList.Length];
                for (int counter = 0; counter < tallyStationList.Length; counter++)
                {
                    this.StationData[counter] = tallyStationList[counter].DeepCopy();
                }
            }
        }
        public class TallyZip
        {
            public string Zipcode = "";
            public double TotalAQH = 0;
            public double RemainingAQH = 0;
            public bool Processed = false;

            public TallyCellData[] CellData = null;
            public TallyStationData[] stationData = null;

            public TallyZip() { }

            public static string GenerateStringList(TallyZip[] tallyZipList, string excludeZip = "")
            {
                string zipList = "";

                for (int zipCounter = 0; zipCounter < tallyZipList.Length; zipCounter++)
                {
                    TallyZip tallyZip = tallyZipList[zipCounter];
                    string tempZip = tallyZip.Zipcode;

                    if ((string.IsNullOrEmpty(excludeZip)) || (excludeZip != tempZip))
                    {
                        if (!string.IsNullOrEmpty(zipList))
                        {
                            zipList += ",";
                        }
                        zipList += tempZip;
                    }

                }

                return zipList;
            }

            public static TallyZip[] ResetRemainingAQH(TallyZip[] tallyzipList)
            {

                for (int counter = 0; counter < tallyzipList.Length; counter++)
                {
                    TallyZip tallyZip = tallyzipList[counter];
                    tallyZip.RemainingAQH = tallyZip.TotalAQH;
                }

                return tallyzipList;
            }
        }
        public class TallyGender
        {
             public string GenderName = "";

            public TallyGender() { }


            public static TallyGender[] SetupGenderGroups()
            {
                TallyGender[] genderGroupList = new TallyGender[2];
                genderGroupList[0] = new TallyGender();
                genderGroupList[0].GenderName = "M";

                genderGroupList[1] = new TallyGender();
                genderGroupList[1].GenderName = "F";

                return genderGroupList;

            }
        }
        public class TallyEthnic
        {
             public string EthnicName = "";
             public string SortCode = "0";

            public TallyEthnic() { }


            public static void SetupEthnicGroups(Tally.BookData tallyBookData)
            {
                TallyEthnic[] ethnicGroupList = new TallyEthnic[tallyBookData.AttributeDescriptorList.attributeValueDescriptors.Length];

                for (int counter = 0; counter < tallyBookData.AttributeDescriptorList.attributeValueDescriptors.Length; counter++)
                {
                    TallyService.attributeValueDescriptor attributeValueDescriptor = tallyBookData.AttributeDescriptorList.attributeValueDescriptors[counter];

                    ethnicGroupList[counter] = new TallyEthnic();
                    ethnicGroupList[counter].EthnicName = attributeValueDescriptor.description;
                    ethnicGroupList[counter].SortCode = attributeValueDescriptor.sortSequence.ToString();

                }

                tallyBookData.EthnicList = ethnicGroupList;
            }
        }
    }
}
