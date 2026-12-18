using GrapeCity.Documents.DX.Direct3D11;
using Microsoft.Extensions.FileProviders;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using static CMM.TallyAudit;

namespace CMM
{

    public class Tally
    {
        public const int WEBSERVICE_LOCAL = 1;
        public const int WEBSERVICE_NETWORK = 2;
        public const int WEBSERVICE_CUSTOM = 3;

        //***************************************************************//
        // Check for new Files Process */
        //***************************************************************//
        public static string ServerArchiveFolder()
        {
            //srchive folder
            string dataFileFolder = GlobalSettings.GetValue(241); //Location of files
            string archiveFolder = dataFileFolder + "Archive/";
            Functions.DirectoryCreate(archiveFolder);
            return archiveFolder;
        }
        public static string BadFilesFolder()
        {
            //bad Files folder
            string dataFileFolder = GlobalSettings.GetValue(241); //Location of files
            string badFilesFoder = dataFileFolder + "_BadFiles/";
            Functions.DirectoryCreate(badFilesFoder);
            return badFilesFoder;

        }
        public static string TallyServerDataFileFolder()
        {
            //srchive folder
            string dataFileFolder = GlobalSettings.GetValue(243); //Location of files
            return dataFileFolder;
        }
        public static string[] GetListOfServerFiles()
        {
            //this will get a list of files on the server that have been newly added
            //so the system can add them to the system.
            string dataFileLocation = GlobalSettings.GetValue(241); //Location of files

            //get the files
            string[] fileList = Directory.GetFiles(dataFileLocation);

            return fileList;
        }

        //***************************************************************//
        //***************************************************************//
        public static void CheckForNewBooks(bool demoTesting = false)
        {

            string badFileLog = "";

            try
            {

                //****************************************************************************
                //Access application
                //****************************************************************************
                CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CMM.IHeartTrendReports.CriticalMassMediaAppID);

                //****************************************************************************
                //this function will check for any new books added to the server.
                //it will then move the the Apache Server
                //****************************************************************************
                string archiveFolder = ServerArchiveFolder();
                string tallyServerFolder = TallyServerDataFileFolder();
                string badFilesFolder = BadFilesFolder();
                CMM.NielsenMarket[] nielsenMarketList = null;

                //****************************************************************************
                //get a list of files on the server
                //****************************************************************************
                string[] fileList = GetListOfServerFiles();

                if (fileList.Length > 0)
                {
                    nielsenMarketList = CMM.NielsenMarket.List();
                }
                //****************************************************************************
                //loop through all the files and see which ones are not in the system yet
                //****************************************************************************
                for (int fileCounter = 0; fileCounter < fileList.Length; fileCounter++)
                {
                    bool fileExists = false;

                    CMM.TallyBook findTallyBook = new TallyBook();
                    string fileName = fileList[fileCounter];
                    FileInfo fileInfo = new FileInfo(fileName);

                    //see if we want to process the file
                    bool processFile = false;

                    //the file must have a .ZIP and PPM to start
                    if (fileInfo.Extension == ".zip")
                    {
                        if (Functions.cmm_left(fileInfo.Name, 3) == "PPM")
                        {
                            processFile = true;

                        }
                        if (Functions.cmm_left(fileInfo.Name, 3) == "DMC")
                        {
                            processFile = false;
                        }
                        if (Functions.cmm_left(fileInfo.Name, 3) == "DRY")
                        {
                            processFile = true;
                        }
                    }

                    long filesize = fileInfo.Length;

                    if (filesize < 1000)
                    {
                        processFile = false;

                        string parseFileName = Functions.UpperCase(fileInfo.Name);
                        parseFileName = Functions.cmm_replace(parseFileName, ".ZIP", "");
                        parseFileName = Functions.cmm_replace(parseFileName, "PPM", "");
                        parseFileName = Functions.cmm_replace(parseFileName, "DMC", "");
                        parseFileName = Functions.cmm_replace(parseFileName, "DRY", "");


                        string marketCode = "";

                        if (parseFileName.Length >= 4)
                        {
                            marketCode = Functions.cmm_left(parseFileName, 4);
                            marketCode = Functions.cmm_right(marketCode, 3);
                        }
                        CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, marketCode);

                        //remove file
                        string copyBadFileFolder = badFilesFolder + fileInfo.Name;
                        Functions.FileRemove(copyBadFileFolder);

                        //copy file
                        Functions.FileCopy(fileInfo.FullName, copyBadFileFolder, true);

                        badFileLog += nielsenMarket.NielsenMarketName + " | " + fileInfo.Name + "<br>";
                        processFile = false;
                    }
                    try
                    {
                        if (processFile)
                        {
                            //move the file to tally server
                            string tallyServerFullName = tallyServerFolder + fileInfo.Name;

                            //4.9.26 - If the file already exists, it's probably a revision
                            if (Functions.FileExists(tallyServerFullName))
                            {
                                CMM.TallyBook tallyBook = CMM.TallyBook.FindBookByFileName(fileInfo.Name);
                                tallyBook.Update("ExpandData", true);
                                tallyBook.Update("DataExpanded", false);
                                tallyBook.Update("DataExpanded", false);
                                tallyBook.Update("ExtractProcess", "");

                            }

                            Functions.FileCopy(fileName, tallyServerFullName, false);

                            if (Functions.FileExists(tallyServerFullName))
                            {
                                fileExists = true;
                            }
                        }
                    }
                    finally
                    {

                        if (fileExists)
                        {
                            //regardless if it's a valid file, archive the file
                            #region
                            //move file to archive folder
                            string archiveFileName = archiveFolder + fileInfo.Name;


                            //Move the folder to the archive folder
                            Functions.FileCopy(fileName, archiveFileName, true);
                            #endregion
                        }
                    }
                }

                //****************************************************************************
                //If Bad Files
                //****************************************************************************
                if (!string.IsNullOrEmpty(badFileLog))
                {
                    CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 369);
                    cmmEmail.EmailRequestID = 229;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[BAD_FILE_LOG]", badFileLog);
                    cmmEmail.Send();
                }

                //****************************************************************************
                //Clean Out Archive Folder
                //****************************************************************************
                CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(archiveFolder, 888); //888hr = 37d * 24h
                CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(badFilesFolder, 888); //888hr = 37d * 24h

                //****************************************************************************
                //after all the files have been processed, then see if we need to create
                //iheartTrend Reports
                //****************************************************************************
                CMM.Tally.ProcessNewBooks();

                //****************************************************************************
                //after all the files have been processed, then see if we need to create
                //iheartTrend Reports
                //****************************************************************************
                CMM.TallyBookData.ProcessData();

                //****************************************************************************
                //SECOND CHECK - build any reports that might need to be built (and then it will send as well)
                //****************************************************************************            
                CMM.IHeartTrendReports.BuildAllReports();
            }
            catch
            {

            }

        }

        public static bool ProcessNewBooks(int webserviceType = WEBSERVICE_NETWORK)
        {
            //get a connection to the webservice
            Tally.WebService webService = new WebService(webserviceType);

            //get a list of all books in the database
            TallyBook[] tallyBookList = TallyBook.List();

            //this will get a list of all the available books that are on the Tally Server
            CMM.Tally.BookData[] tallyBookDataList = CMM.Tally.GetListOfAvailableDataSets(webService);

            //load some things to speed things up
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            bool newBooksProcessed = false;
            //loop through each record in tally
            for (int tallyCounter = 0; tallyCounter < tallyBookDataList.Length; tallyCounter++)
            {
                Tally.BookData bookData = tallyBookDataList[tallyCounter];
                bool bookFound = false;

                //loop through each book in the database and see if we can find a match
                for (int bookCounter = 0; bookCounter < tallyBookList.Length; bookCounter++)
                {
                    TallyBook tallyBook = tallyBookList[bookCounter];

                    
                    //check for matched up IDs
                    if (tallyBook.ReportingDataSetID == bookData.TallyDataSet.id)
                    {
                        bookFound = true;
                        break;
                    }
                }

                //if the record wasn't found, then let's process it
                if (!bookFound)
                {
                    //add the book
                    TallyBook tallyBook = new TallyBook();
                    tallyBook.ReportingDataSetID = bookData.id;
                    tallyBook.Add();
                    if (tallyBook.TallyBookID > 0)
                    {
                        tallyBook.ProcessDataSet(bookData, webService, nielsenMarketList);
                        newBooksProcessed = true;
                    }
                }

            }


            return newBooksProcessed;

            
        }
        //***************************************************************//
        //***************************************************************//

        public static Tally.BookData[] GetListOfAvailableDataSets(Tally.WebService webService)
        {
            CMM.Tally.BookData[] tallyBookDataList = null;

            //DION_UnloadDataSets(webService);

            // load availble datasets
            TallyService.reportingDataSetList loadableDataSet = webService.TallyServer.getLoadableDataSets();

            //create an array for tally books and load them into array
            if (loadableDataSet.reportingDataSets == null)
            {
                return tallyBookDataList;
            }

            tallyBookDataList = new Tally.BookData[loadableDataSet.reportingDataSets.Length];
            for (int dataSetCounter = 0; dataSetCounter < loadableDataSet.reportingDataSets.Length; dataSetCounter++)
            {
                TallyService.reportingDataSet reportingDataSet = loadableDataSet.reportingDataSets[dataSetCounter];

                tallyBookDataList[dataSetCounter] = new Tally.BookData();
                tallyBookDataList[dataSetCounter].daysInReportPeriod = reportingDataSet.daysInReportPeriod;
                tallyBookDataList[dataSetCounter].fullSurveyName = reportingDataSet.fullSurveyName;
                tallyBookDataList[dataSetCounter].id = reportingDataSet.id;
                tallyBookDataList[dataSetCounter].marketCode = reportingDataSet.marketCode;
                tallyBookDataList[dataSetCounter].marketName = reportingDataSet.marketName;
                tallyBookDataList[dataSetCounter].reportPeriodEndDate = CMM.Functions.cmm_date(reportingDataSet.reportPeriodEndDate);
                tallyBookDataList[dataSetCounter].reportPeriodName = reportingDataSet.reportPeriodName;
                tallyBookDataList[dataSetCounter].reportPeriodStartDate = CMM.Functions.cmm_date(reportingDataSet.reportPeriodStartDate);
                tallyBookDataList[dataSetCounter].surveyCode = reportingDataSet.surveyCode;
                tallyBookDataList[dataSetCounter].surveyName = reportingDataSet.surveyName;
                tallyBookDataList[dataSetCounter].TallyDataSet = reportingDataSet;
                tallyBookDataList[dataSetCounter].ServiceCode = reportingDataSet.serviceCode;
            }

            //dion_UnloadDataSets(webService);

            return tallyBookDataList;
        }
        public static void DION_UnloadDataSets(Tally.WebService tallyWebService)
        {
            return;

            TallyService.reportingDataSetList reportingList = tallyWebService.TallyServer.getLoadedDataSets();
            if (reportingList.reportingDataSets != null)
            {
                for (int counter = 0; counter < reportingList.reportingDataSets.Length; counter++)
                {
                    TallyService.reportingDataSet reportingDataSet = reportingList.reportingDataSets[counter];

                    tallyWebService.TallyServer.unloadDataSet(reportingDataSet);
                }
            }
        }
        /****************************************************************************************************/
        public static TallyService.attributeDescriptorList GetAttributeDescriptorList(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.attributeDescriptorList attributeDescriptorList = webService.TallyServer.getAttributeDescriptors(reportingDataSetList);

            //return the list
            return attributeDescriptorList;
        }
        public static TallyService.attributeValueDescriptorList GetAttributeValueDescriptorList(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.attributeValueDescriptorList attributeValueDescriptorList = webService.TallyServer.getAttributeValueDescriptors(reportingDataSetList);

            //return the list
            return attributeValueDescriptorList;
        }
        public static TallyService.attributeValueDescriptorList GetAttributeValueDescriptorsByName(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService, string nameType)
        {
            //connnect webservice and get geography list
            TallyService.attributeValueDescriptorList attributeValueDescriptorList = webService.TallyServer.getAttributeValueDescriptorsByName(reportingDataSetList, nameType);

            //return the list
            return attributeValueDescriptorList;
        }
        public static TallyService.qualitativeMetaDataList GetQualitativeMetaDataList(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.qualitativeMetaDataList qualitativeMetaDataList = webService.TallyServer.getQualitativeValueDescriptors(reportingDataSetList);

            //return the list
            return qualitativeMetaDataList;
        }
        /****************************************************************************************************/

        /****************************************************************************************************/
        public static TallyService.geographyList GetGeographyList(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.geographyList geographyList = webService.TallyServer.getGeography(reportingDataSetList);

            //return the list
            return geographyList;
        }
        /****************************************************************************************************/

        /****************************************************************************************************/
        public static TallyService.countyGeographyList GetCountyGeography(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService)
        {
            //connnect webservice and get geography list
            TallyService.countyGeographyList countyGeographyList = webService.TallyServer.getCountyGeography(reportingDataSetList);

            //return the list
            return countyGeographyList;
        }
        /****************************************************************************************************/

        /****************************************************************************************************/
        /****************************************************************************************************/
        public class WebService
        {
            public CMM.TallyService.ArbitronTallyWebServiceImplService TallyServer = null;
            public int WebServiceType = WEBSERVICE_LOCAL;
            public int NumZips = 0;
            public bool SingleMarketProcessing = false;
             public string ExportLocation = "";
            public string AuditNamingConvention = "";

            public WebService(int webServiceType = WEBSERVICE_LOCAL, string customAddress = "")
            {
                this.WebServiceType = webServiceType;
                this.TallyServer = new CMM.TallyService.ArbitronTallyWebServiceImplService();

                switch (webServiceType)
                {
                    case WEBSERVICE_LOCAL:
                        this.TallyServer.Url = "http://127.0.0.1:8080/ArbitronTallyWebServices/tally?wsdl";
                        break;
                    case WEBSERVICE_NETWORK:
                        string urlValue = GlobalSettings.GetValue(242);
                        this.TallyServer.Url = urlValue;
                        break;
                    case WEBSERVICE_CUSTOM:
                        this.TallyServer.Url = customAddress;
                        break;
                }
            }

        }

        /****************************************************************************************************/
        /****************************************************************************************************/
        public class BookData
        {
            /*************************************************************************/
        public const int MasterTableID = 291;
            /*************************************************************************/

            /* these are Tally Field Names in the XML */
            public int daysInReportPeriod = 0;
            public string fullSurveyName = "";
            public string id = "";
             public string marketCode = "";
             public string marketName = "";
             public string reportPeriodEndDate = "";
             public string reportPeriodName = "";
             public string reportPeriodStartDate = "";
             public string surveyCode = "";
             public string surveyName = "";
             public string ServiceCode = "";

            public TallyService.reportingDataSet TallyDataSet = null;
            public TallyService.attributeValueDescriptorList AttributeDescriptorList = null;

            //variables used to store information
            public TallyAudit.TallyZip[] ZipList = null;
            public TallyAudit.TallyAgeGroup[] AgeGroupList = null;
            public TallyAudit.TallyStationData[] StationList = null;
            public TallyAudit.TallyGender[] GenderList = null;
            public TallyAudit.TallyEthnic[] EthnicList = null;

            //sore the dataset information
            public TallyService.reportingDataSet[] reportingDataSetList = null;

            //The Market AQH
            public double TotalMarketAQH = 0;

            //processing variables
            public TimeSpan ProcessDuration;
            public bool ProcessSuccessful = false;

            public bool ExportSuccessful = false;
             public string ExportMessage = "";

            //windows forms
           // public Label DesktopLabel = null;
            public bool DesktopProcess = false;

            public bool ProcessBook = true;

            public BookData() { }

            public string FullBookName()
            {
                string bookName = this.marketName + "-" + this.id;
                return bookName;
            }
            public void SetupZipCellData()
            {
                //need to compute how many cells we need.
                int totalStations = this.StationList.Length;
                int totalGenders = this.GenderList.Length;
                int totalEthnic = this.EthnicList.Length;
                int totalAgeGroups = this.AgeGroupList.Length;

                //compute how many data cells there are 
                int totalCellsPerZip = totalGenders * totalStations * totalEthnic * totalAgeGroups;
                //Functions.cmm_write("There is a total of " + Functions.cmm_number(totalCellsPerZip) + " cell(s) per zip", false, true);

                //for each zip we want to setup all possible data cells
                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                {
                    TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];
                    tallyZip.CellData = new TallyAudit.TallyCellData[totalCellsPerZip];

                    int cellCounter = 0;

                    for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                    {
                        TallyAudit.TallyStationData tallyStation = this.StationList[stationCounter];

                        for (int ageCounter = 0; ageCounter < this.AgeGroupList.Length; ageCounter++)
                        {
                            TallyAudit.TallyAgeGroup tallyAgeGroup = this.AgeGroupList[ageCounter];

                            for (int ethnicCounter = 0; ethnicCounter < this.EthnicList.Length; ethnicCounter++)
                            {
                                TallyAudit.TallyEthnic tallyEthnic = this.EthnicList[ethnicCounter];

                                for (int genderCounter = 0; genderCounter < this.GenderList.Length; genderCounter++)
                                {
                                    TallyAudit.TallyGender tallyGender = this.GenderList[genderCounter];

                                    //let's build the cell
                                    tallyZip.CellData[cellCounter] = new TallyAudit.TallyCellData();
                                    tallyZip.CellData[cellCounter].StationID = tallyStation.StationID;
                                    tallyZip.CellData[cellCounter].AgeGroupID = tallyAgeGroup.AgeGroupID;
                                    tallyZip.CellData[cellCounter].AgeGroup = tallyAgeGroup.AgeRange;
                                    tallyZip.CellData[cellCounter].Ethnicity = tallyEthnic.EthnicName;
                                    tallyZip.CellData[cellCounter].Gender = tallyGender.GenderName;
                                    cellCounter++;
                                }
                            }
                        }
                    }
                }
            }
            public static TallyAudit.TallyZip SetupZipCellDataIndividual(Tally.BookData tallyBookData)
            {
                //need to compute how many cells we need.
                int totalStations = tallyBookData.StationList.Length;
                int totalGenders = tallyBookData.GenderList.Length;
                int totalEthnic = tallyBookData.EthnicList.Length;
                int totalAgeGroups = tallyBookData.AgeGroupList.Length;
                TallyAudit.TallyZip tallyZip = new TallyAudit.TallyZip();

                //compute how many data cells there are 
                int totalCellsPerZip = totalGenders * totalStations * totalEthnic * totalAgeGroups;

                tallyZip.CellData = new TallyAudit.TallyCellData[totalCellsPerZip];
                int cellCounter = 0;

                for (int stationCounter = 0; stationCounter < tallyBookData.StationList.Length; stationCounter++)
                {
                    TallyAudit.TallyStationData tallyStation = tallyBookData.StationList[stationCounter];

                    for (int ageCounter = 0; ageCounter < tallyBookData.AgeGroupList.Length; ageCounter++)
                    {
                        TallyAudit.TallyAgeGroup tallyAgeGroup = tallyBookData.AgeGroupList[ageCounter];

                        for (int ethnicCounter = 0; ethnicCounter < tallyBookData.EthnicList.Length; ethnicCounter++)
                        {
                            TallyAudit.TallyEthnic tallyEthnic = tallyBookData.EthnicList[ethnicCounter];

                            for (int genderCounter = 0; genderCounter < tallyBookData.GenderList.Length; genderCounter++)
                            {
                                TallyAudit.TallyGender tallyGender = tallyBookData.GenderList[genderCounter];

                                //let's build the cell
                                tallyZip.CellData[cellCounter] = new TallyAudit.TallyCellData();
                                tallyZip.CellData[cellCounter].StationID = tallyStation.StationID;
                                tallyZip.CellData[cellCounter].AgeGroupID = tallyAgeGroup.AgeGroupID;
                                tallyZip.CellData[cellCounter].AgeGroup = tallyAgeGroup.AgeRange;
                                tallyZip.CellData[cellCounter].Ethnicity = tallyEthnic.EthnicName;
                                tallyZip.CellData[cellCounter].Gender = tallyGender.GenderName;
                                cellCounter++;
                            }
                        }
                    }
                }

                return tallyZip;
            }
            public void ComputeStationGrandTotals(bool debugXML = false)
            {
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();
                TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();

                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());
                estimateRequest.reportingDataSetIds = dateSetIDs;

                string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");
                estimateRequest.estimateTypeCodes = estimateTypeList;
                estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();


                TallyService.requestFilter[] filterList = new TallyService.requestFilter[2];
                string zipList = TallyAudit.TallyZip.GenerateStringList(this.ZipList);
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

                TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                //if we want to view the xml
                #region
                if (debugXML)
                {
                    System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                    string xmlResult = "";
                    using (var stringWriter = new StringWriter())
                    {
                        using (XmlWriter writer = XmlWriter.Create(stringWriter))
                        {
                            xmlSerializer.Serialize(writer, estimateResult);
                            xmlResult = stringWriter.ToString(); // Your XML
                        }
                    }
                }
                #endregion


                float grandTotalAQH = 0;
                for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                {
                    TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                    int stationID = stationEstimate.stationId;
                    float aqhValue = stationEstimate.estimates[0].value;
                    this.UpdateStationTotalAQH(stationID, aqhValue);
                    grandTotalAQH += aqhValue;
                }

                this.TotalMarketAQH = grandTotalAQH;
            }
            public void ComputeZipGrandTotals()
            {
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();
                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());


                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                {
                    TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];
                    string checkZip = tallyZip.Zipcode;

                    TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();

                    estimateRequest.reportingDataSetIds = dateSetIDs;

                    string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");
                    estimateRequest.estimateTypeCodes = estimateTypeList;
                    estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();


                    TallyService.requestFilter[] filterList = new TallyService.requestFilter[2];


                    string zipList = TallyAudit.TallyZip.GenerateStringList(this.ZipList, checkZip);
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





                    TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);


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

                    float grandTotalAQH = 0;
                    for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                    {
                        TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                        int stationID = stationEstimate.stationId;
                        float aqhValue = stationEstimate.estimates[0].value;
                        grandTotalAQH += aqhValue;
                    }

                    //now that we all the values except for that zip, we need to subtract from
                    double zipAQH = this.TotalMarketAQH - grandTotalAQH;
                    tallyZip.TotalAQH = zipAQH;
                    tallyZip.RemainingAQH = zipAQH;
                }



                //now sort them
                //now sort the zip list
                Array.Sort(this.ZipList, delegate (TallyAudit.TallyZip x, TallyAudit.TallyZip y) { return x.TotalAQH.CompareTo(y.TotalAQH); });

            }
            public static void XMLEstimateRequest(TallyService.estimateRequest estimateRequest, bool debugView = false)
            {
                string xmlResult = "";

                if (!debugView)
                {
                    return;
                }
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(estimateRequest.GetType());
                using (var stringWriter = new StringWriter())
                {
                    using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
                    {
                        xmlSerializer.Serialize(xmlWriter, estimateRequest);
                        xmlResult = stringWriter.ToString(); // Your XML
                      
                    }
                }


            }
            public static void XMLEstimateResult(TallyService.estimateResult estimateResult, bool debugView = false)
            {
                string xmlResult = "";

                if (!debugView)
                {
                    return;
                }

                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                using (var stringWriter = new StringWriter())
                {
                    using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
                    {
                        xmlSerializer.Serialize(xmlWriter, estimateResult);
                        xmlResult = stringWriter.ToString(); // Your XML
                      
                    }
                }
            }
            public void ComputeCellData()
            {
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();
                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());
                string completeZipList = TallyAudit.TallyZip.GenerateStringList(this.ZipList);
                string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");

                //process through all the age groups
                for (int ageCounter = 0; ageCounter < this.AgeGroupList.Length; ageCounter++)
                {
                    TallyAudit.TallyAgeGroup tallyAgeGroup = this.AgeGroupList[ageCounter];
                    bool startAgeOptionSuccess = true;
                    bool endAgeOptionSuccess = true;

                    /*loop through the first two start options*/
                    #region
                    for (int ageOptionCounter = 1; ageOptionCounter <= 2; ageOptionCounter++)
                    {
                        bool processFilter = true; //variable to decide if want to process

                     
                        /* build and estimate request for this age group*/
                        TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                        estimateRequest.reportingDataSetIds = dateSetIDs;
                        estimateRequest.estimateTypeCodes = estimateTypeList;
                        estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();

                        /* add to filters (metro and age range) */
                        TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];

                        agefilterList[0] = new TallyService.requestFilter();
                        agefilterList[0].operand = "=";
                        agefilterList[0].attribute = "metro_segment_of_audience";
                        agefilterList[0].value = "true";

                        //build the age filter and return if we want to process it
                        agefilterList[1] = tallyAgeGroup.BuildRequestFilter(ageOptionCounter, ref processFilter);
                        if (processFilter)
                        {
                            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
                            requestFilterSet.joinType = "AND";
                            requestFilterSet.requestFilters = agefilterList;
                            estimateRequest.filterSet = requestFilterSet;

                            //run the estimate
                            TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                            //if we want to view the XML result
                            XMLEstimateRequest(estimateRequest, false); //change to true to stop and view
                            XMLEstimateResult(estimateResult, false); //change to true to stop and view

                            //get total AQH Estimate for the whole market for this cell
                            //if there isn't one then it's not valid
                            double totalAQHEstimate = estimateResult.totalEstimates.estimates[0].value;
                            if (double.IsNaN(totalAQHEstimate))
                            {
                                //if it's not a valie value, then we don't want continue the process
                                startAgeOptionSuccess = false;
                            }
                            else
                            {
                                //otherwise, let's loop through the results and get station values
                                for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                {
                                    TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                    int stationID = stationEstimate.stationId;
                                    float stationAQHValue = stationEstimate.estimates[0].value;

                                    //this will update the station cell within this age group and give the station
                                    //the total AQH.  We will use this total to supbract the other subsets when loading
                                    //all zips (excluding one)
                                    this.UpdateStationCellTotalAQH(stationID, stationAQHValue, tallyAgeGroup.AgeGroupID, ageOptionCounter);
                                }
                            }
                        }

                    }

                    #endregion
                    /* if after running the first two options and both comeback as True 
                                        * then we want to make the age group to process */
                    if (startAgeOptionSuccess)
                    {
                        tallyAgeGroup.ProcessStartAgeGroup = true;

                        ComputeCellDataByGroup(tallyAgeGroup, true);

                    }
                    else
                    {


                        /* if we get to this point, then the start age groups didn't work.
                         * so we will need to try and do the ending age groups
                         * if we don't do the start age, let's try the end age */
                        #region
                        for (int ageOptionCounter = 3; ageOptionCounter <= 4; ageOptionCounter++)
                        {

                            //built the estimate request
                            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                            estimateRequest.reportingDataSetIds = dateSetIDs;
                            estimateRequest.estimateTypeCodes = estimateTypeList;
                            estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();


                            //build the age filter with two parts, the metro and age option
                            TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];
                            agefilterList[0] = new TallyService.requestFilter();
                            agefilterList[0].operand = "=";
                            agefilterList[0].attribute = "metro_segment_of_audience";
                            agefilterList[0].value = "true";

                            //build the second 
                            bool processFilter = true;
                            agefilterList[1] = tallyAgeGroup.BuildRequestFilter(ageOptionCounter, ref processFilter);

                            if (processFilter)
                            {
                                TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
                                requestFilterSet.joinType = "AND";
                                requestFilterSet.requestFilters = agefilterList;
                                estimateRequest.filterSet = requestFilterSet;

                                //tun the estimate
                                TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                                //view the XML
                                XMLEstimateRequest(estimateRequest, false); //change to true to stop and view debug
                                XMLEstimateResult(estimateResult, false);  //change to true to stop and view debug


                                double totalAQHEstimate = estimateResult.totalEstimates.estimates[0].value;
                                if (double.IsNaN(totalAQHEstimate))
                                {
                                    endAgeOptionSuccess = false;
                                }
                                else
                                {
                                    for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                    {
                                        TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                        int stationID = stationEstimate.stationId;
                                        float stationAQHValue = stationEstimate.estimates[0].value;
                                        //this will update the station cell within this age group and give the station
                                        //the total AQH.  We will use this total to supbract the other subsets when loading
                                        //all zips (excluding one)
                                        this.UpdateStationCellTotalAQH(stationID, stationAQHValue, tallyAgeGroup.AgeGroupID, ageOptionCounter);
                                    }
                                }
                            }


                        }


                        if (endAgeOptionSuccess)
                        {
                            tallyAgeGroup.ProcessEndAgeGroup = true;

                            ComputeCellDataByGroup(tallyAgeGroup, false);

                        }

                    }
                    #endregion


                }
            }

            public void ComputeCellDataAgeGroups()
            {
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();
                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());
                string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");

                for (int ageCounter = 0; ageCounter < this.AgeGroupList.Length; ageCounter++)
                {
                    TallyAudit.TallyAgeGroup tallyAgeGroup = this.AgeGroupList[ageCounter];
                    bool startAgeOptionSuccess = true;
                    bool endAgeOptionSuccess = true;

                    /*loop through the first two start options*/
                    #region
                    for (int ageOptionCounter = 1; ageOptionCounter <= 2; ageOptionCounter++)
                    {
                        bool processFilter = true; //variable to decide if want to process

                        /* build and estimate request for this age group*/
                        TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                        estimateRequest.reportingDataSetIds = dateSetIDs;
                        estimateRequest.estimateTypeCodes = estimateTypeList;
                        estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();

                        /* add to filters (metro and age range) */
                        TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];

                        agefilterList[0] = new TallyService.requestFilter();
                        agefilterList[0].operand = "=";
                        agefilterList[0].attribute = "metro_segment_of_audience";
                        agefilterList[0].value = "true";

                        //build the age filter and return if we want to process it
                        agefilterList[1] = tallyAgeGroup.BuildRequestFilter(ageOptionCounter, ref processFilter);
                        if (processFilter)
                        {
                            TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
                            requestFilterSet.joinType = "AND";
                            requestFilterSet.requestFilters = agefilterList;
                            estimateRequest.filterSet = requestFilterSet;

                            //run the estimate
                            TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                            //if we want to view the XML result
                            XMLEstimateRequest(estimateRequest, false); //change to true to stop and view
                            XMLEstimateResult(estimateResult, false); //change to true to stop and view

                            //get total AQH Estimate for the whole market for this cell
                            //if there isn't one then it's not valid
                            double totalAQHEstimate = estimateResult.totalEstimates.estimates[0].value;
                            if (double.IsNaN(totalAQHEstimate))
                            {
                                //if it's not a valie value, then we don't want continue the process
                                startAgeOptionSuccess = false;
                            }
                            else
                            {
                                //otherwise, let's loop through the results and get station values
                                for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                {
                                    TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                    int stationID = stationEstimate.stationId;
                                    float stationAQHValue = stationEstimate.estimates[0].value;

                                    //this will update the station cell within this age group and give the station
                                    //the total AQH.  We will use this total to supbract the other subsets when loading
                                    //all zips (excluding one)
                                    this.UpdateStationCellTotalAQH(stationID, stationAQHValue, tallyAgeGroup.AgeGroupID, ageOptionCounter);
                                }
                            }
                        }

                    }

                    #endregion

                    /* if after running the first two options and both comeback as True 
                                        * then we want to make the age group to process */
                    if (startAgeOptionSuccess)
                    {
                        tallyAgeGroup.ProcessStartAgeGroup = true;
                    }
                    else
                    {
                        /* if we get to this point, then the start age groups didn't work.
                         * so we will need to try and do the ending age groups
                         * if we don't do the start age, let's try the end age */
                        #region
                        for (int ageOptionCounter = 3; ageOptionCounter <= 4; ageOptionCounter++)
                        {
                            //built the estimate request
                            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                            estimateRequest.reportingDataSetIds = dateSetIDs;
                            estimateRequest.estimateTypeCodes = estimateTypeList;
                            estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();


                            //build the age filter with two parts, the metro and age option
                            TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];
                            agefilterList[0] = new TallyService.requestFilter();
                            agefilterList[0].operand = "=";
                            agefilterList[0].attribute = "metro_segment_of_audience";
                            agefilterList[0].value = "true";

                            //build the second 
                            bool processFilter = true;
                            agefilterList[1] = tallyAgeGroup.BuildRequestFilter(ageOptionCounter, ref processFilter);

                            if (processFilter)
                            {
                                TallyService.requestFilterSet requestFilterSet = new TallyService.requestFilterSet();
                                requestFilterSet.joinType = "AND";
                                requestFilterSet.requestFilters = agefilterList;
                                estimateRequest.filterSet = requestFilterSet;

                                //tun the estimate
                                TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                                //view the XML
                                XMLEstimateRequest(estimateRequest, false); //change to true to stop and view debug
                                XMLEstimateResult(estimateResult, false);  //change to true to stop and view debug


                                double totalAQHEstimate = estimateResult.totalEstimates.estimates[0].value;
                                if (double.IsNaN(totalAQHEstimate))
                                {
                                    endAgeOptionSuccess = false;
                                }
                                else
                                {
                                    for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                    {
                                        TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                        int stationID = stationEstimate.stationId;
                                        float stationAQHValue = stationEstimate.estimates[0].value;
                                        //this will update the station cell within this age group and give the station
                                        //the total AQH.  We will use this total to supbract the other subsets when loading
                                        //all zips (excluding one)
                                        this.UpdateStationCellTotalAQH(stationID, stationAQHValue, tallyAgeGroup.AgeGroupID, ageOptionCounter);
                                    }
                                }
                            }


                        }


                        if (endAgeOptionSuccess)
                        {
                            tallyAgeGroup.ProcessEndAgeGroup = true;
                        }

                    }
                    #endregion


                }
            }

            public void ComputeCellDataByGroup(TallyAudit.TallyAgeGroup tallyAgeGroup, bool startGroup = false)
            {
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();
                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());
                string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");

                int firstOptionCounter = 0;
                int secondOptionCounter = 0;

                if (startGroup)
                {
                    firstOptionCounter = 1;
                    secondOptionCounter = 2;
                }
                else
                {
                    firstOptionCounter = 3;
                    secondOptionCounter = 4;
                }
                for (int ageOptionCounter = firstOptionCounter; ageOptionCounter <= secondOptionCounter; ageOptionCounter++)
                {
                 
                    //reset zip AQH
                    this.ZipList = TallyAudit.TallyZip.ResetRemainingAQH(this.ZipList);

                    for (int genderCounter = 0; genderCounter < this.GenderList.Length; genderCounter++)
                    {
                        TallyAudit.TallyGender tallyGender = this.GenderList[genderCounter];
                        for (int ethnicCounter = 0; ethnicCounter < this.EthnicList.Length; ethnicCounter++)
                        {
                            TallyAudit.TallyEthnic tallyEthnic = this.EthnicList[ethnicCounter];


                            TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                            estimateRequest.reportingDataSetIds = dateSetIDs;

                            estimateRequest.estimateTypeCodes = estimateTypeList;
                            estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();


                            TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];

                            agefilterList[0] = new TallyService.requestFilter();
                            agefilterList[0].operand = "=";
                            agefilterList[0].attribute = "metro_segment_of_audience";
                            agefilterList[0].value = "true";

                            bool processFilter = true;

                            switch (ageOptionCounter)
                            {
                                case 1:
                                    agefilterList[1] = new TallyService.requestFilter();
                                    agefilterList[1].operand = "=";
                                    agefilterList[1].attribute = tallyAgeGroup.StartAgeBaseEstimate;
                                    agefilterList[1].value = tallyAgeGroup.StartAgeBase.ToString();

                                    if (tallyAgeGroup.StartAgeBase == -1)
                                    {
                                        processFilter = false;
                                    }
                                    break;
                                case 2:
                                    agefilterList[1] = new TallyService.requestFilter();
                                    agefilterList[1].operand = "=";
                                    agefilterList[1].attribute = tallyAgeGroup.StartAgeRemoveEstimate;
                                    agefilterList[1].value = tallyAgeGroup.StartAgeRemove.ToString();

                                    if (tallyAgeGroup.StartAgeRemove == -1)
                                    {
                                        processFilter = false;
                                    }
                                    break;
                                case 3:
                                    agefilterList[1] = new TallyService.requestFilter();
                                    agefilterList[1].operand = "=";
                                    agefilterList[1].attribute = tallyAgeGroup.EndAgeBaseEstimate;
                                    agefilterList[1].value = tallyAgeGroup.EndAgeBase.ToString();

                                    if (tallyAgeGroup.EndAgeBase == -1)
                                    {
                                        processFilter = false;
                                    }
                                    break;
                                case 4:
                                    agefilterList[1] = new TallyService.requestFilter();
                                    agefilterList[1].operand = "=";
                                    agefilterList[1].attribute = tallyAgeGroup.EndAgeRemoveEstimate;
                                    agefilterList[1].value = tallyAgeGroup.EndAgeRemove.ToString();

                                    if (tallyAgeGroup.EndAgeRemove == -1)
                                    {
                                        processFilter = false;
                                    }
                                    break;
                            }
                            if (processFilter)
                            {
                                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                                {
                                    TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];

                                    if (tallyZip.RemainingAQH > 0)

                                    {
                                        string zipListExclude = TallyAudit.TallyZip.GenerateStringList(this.ZipList, tallyZip.Zipcode);

                                        estimateRequest = new TallyService.estimateRequest();
                                        estimateRequest.reportingDataSetIds = dateSetIDs;
                                        estimateRequest.estimateTypeCodes = estimateTypeList;
                                        estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();

                                        TallyService.requestFilter[] filterListEthnic1 = new TallyService.requestFilter[3];
                                        #region
                                        filterListEthnic1[0] = new TallyService.requestFilter();
                                        filterListEthnic1[0].operand = "=";
                                        filterListEthnic1[0].attribute = "metro_segment_of_audience";
                                        filterListEthnic1[0].value = "true";

                                        filterListEthnic1[1] = agefilterList[1];

                                        filterListEthnic1[2] = new TallyService.requestFilter();
                                        filterListEthnic1[2].attribute = "ethnic";
                                        filterListEthnic1[2].operand = "in";
                                        #endregion

                                        #region
                                        TallyService.requestFilter[] filterListEthnic2 = new TallyService.requestFilter[3];
                                        filterListEthnic2[0] = new TallyService.requestFilter();
                                        filterListEthnic2[0].operand = "=";
                                        filterListEthnic2[0].attribute = "metro_segment_of_audience";
                                        filterListEthnic2[0].value = "true";

                                        filterListEthnic2[1] = agefilterList[1];

                                        filterListEthnic2[2] = new TallyService.requestFilter();
                                        filterListEthnic2[2].attribute = "ethnic";
                                        filterListEthnic2[2].operand = "in";

                                        switch (tallyEthnic.EthnicName)
                                        {
                                            case "Other":
                                                filterListEthnic1[2].value = "Black";
                                                filterListEthnic2[2].value = "Hispanic";
                                                break;
                                            case "Hispanic":
                                                filterListEthnic1[2].value = "Black";
                                                filterListEthnic2[2].value = "Other";
                                                break;
                                            case "Black":
                                                filterListEthnic1[2].value = "Other";
                                                filterListEthnic2[2].value = "Hispanic";
                                                break;
                                        }
                                        #endregion

                                        #region
                                        TallyService.requestFilter[] filterListEthnic3 = new TallyService.requestFilter[3];
                                        filterListEthnic3[0] = new TallyService.requestFilter();
                                        filterListEthnic3[0].operand = "=";
                                        filterListEthnic3[0].attribute = "metro_segment_of_audience";
                                        filterListEthnic3[0].value = "true";

                                        filterListEthnic3[1] = agefilterList[1];

                                        filterListEthnic3[2] = new TallyService.requestFilter();
                                        filterListEthnic3[2].attribute = "sex";
                                        filterListEthnic3[2].operand = "=";

                                        switch (tallyGender.GenderName)
                                        {
                                            case "M":
                                                filterListEthnic3[2].value = "F";
                                                break;
                                            case "F":
                                                filterListEthnic3[2].value = "M";
                                                break;
                                        }
                                        #endregion

                                        TallyService.requestFilter[] filterListEthnic4 = new TallyService.requestFilter[3];
                                        filterListEthnic4[0] = new TallyService.requestFilter();
                                        filterListEthnic4[0].operand = "=";
                                        filterListEthnic4[0].attribute = "metro_segment_of_audience";
                                        filterListEthnic4[0].value = "true";

                                        filterListEthnic4[1] = agefilterList[1];

                                        filterListEthnic4[2] = new TallyService.requestFilter();
                                        filterListEthnic4[2].attribute = "zip";
                                        filterListEthnic4[2].operand = "in";
                                        filterListEthnic4[2].value = zipListExclude;


                                        TallyService.requestFilterSet[] masterRequestFilterSets = new TallyService.requestFilterSet[4];

                                        int filterCounter = -1;

                                        //F - Other
                                        if (1 == 1)
                                        {
                                            filterCounter++;
                                            masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                            masterRequestFilterSets[filterCounter].joinType = "AND";
                                            masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic1;
                                        }

                                        //f - Hisp
                                        if (1 == 1)
                                        {
                                            filterCounter++;
                                            masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                            masterRequestFilterSets[filterCounter].joinType = "AND";
                                            masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic2;
                                        }

                                        //f - Black
                                        if (1 == 1)
                                        {
                                            filterCounter++;
                                            masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                            masterRequestFilterSets[filterCounter].joinType = "AND";
                                            masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic3;
                                        }

                                        //M - Other
                                        if (1 == 1)
                                        {
                                            filterCounter++;
                                            masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                            masterRequestFilterSets[filterCounter].joinType = "AND";
                                            masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic4;
                                        }

                                        TallyService.requestFilterSet mainRequestFilterSet = new TallyService.requestFilterSet();
                                        mainRequestFilterSet.joinType = "OR";
                                        mainRequestFilterSet.filterSets = masterRequestFilterSets;

                                        estimateRequest.filterSet = mainRequestFilterSet;
                                        TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);


                                        //tun the estimate

                                        /*****XML****/

                                        string finalResult1 = "";
                                        string finalResult = "";
                                        if (1 == 1)
                                        {
                                            System.Xml.Serialization.XmlSerializer serializer1 = new System.Xml.Serialization.XmlSerializer(estimateRequest.GetType());
                                            using (var sww = new StringWriter())
                                            {
                                                using (XmlWriter writer = XmlWriter.Create(sww))
                                                {
                                                    serializer1.Serialize(writer, estimateRequest);
                                                    finalResult1 = sww.ToString(); // Your XML
                                                }
                                            }

                                            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(estimateResult.GetType());
                                            using (var sww = new StringWriter())
                                            {
                                                using (XmlWriter writer = XmlWriter.Create(sww))
                                                {
                                                    serializer.Serialize(writer, estimateResult);
                                                    finalResult = sww.ToString(); // Your XML
                                                }
                                            }
                                        }

                                        for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                        {
                                            TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                            int stationID = stationEstimate.stationId;

                                            float aqhValue = stationEstimate.estimates[0].value;


                                            this.UpdateCellData(ageOptionCounter, tallyZip, tallyAgeGroup, tallyEthnic, tallyGender, stationID, aqhValue);
                                        }
                                    }
                                   
                                }
                            }

                        }
                    }
                }
            }
            public void ComputeCellDataIndividualZips()
            {
                //we are going to do 10 attemps at 100 zips a piece
                double dtotalTries = Functions.cmm_divide(this.ZipList.Length, 100);
                int totalTries = Functions.cmm_cint(Functions.RoundDownAt5(dtotalTries, 0) + 1);

                //let's loop through the tries
                for (int tryCounter = 1; tryCounter <= totalTries; tryCounter++)
                {

                    //let's see how many valid zips we have
                    int numberToProcess = 0;
                    for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                    {
                        TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];
                        if (!tallyZip.Processed)
                        {
                            numberToProcess++;
                        }
                    }

                    //if we have more than 100
                    if (numberToProcess > 100)
                    {
                        numberToProcess = 100;
                    }

                    Action[] actionsArray = new Action[numberToProcess];
                    int currentZipProcess = -1;

                    for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                    {
                        TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];
                        if (!tallyZip.Processed)
                        {
                            currentZipProcess++;
                            string zipCode = this.ZipList[zipCounter].Zipcode;
                            actionsArray[currentZipProcess] = () => ComputeCellDataByZip(zipCode);
                        }

                        if (currentZipProcess >= (numberToProcess - 1))
                        {
                            break;
                        }
                    }


                    if (currentZipProcess >= 0)
                    {
                        Parallel.Invoke(actionsArray);
                    }
                }



            }

            public void ComputeCellDataByZip(string zipCode)
            {

                TallyAudit.TallyZip tallyZip = new TallyAudit.TallyZip();
                tallyZip = SetupZipCellDataIndividual(this);
                tallyZip.stationData = this.StationList;

                string[] dateSetIDs = Functions.Split(this.TallyDataSet.id.ToString());
                string[] estimateTypeList = Functions.Split("unrounded_aqh,unrounded_market_total_aqh");
                string zipListExclude = TallyAudit.TallyZip.GenerateStringList(this.ZipList, zipCode);
                var webservice = new CMM.TallyService.ArbitronTallyWebServiceImplService();

                for (int ageGroupCounter = 0; ageGroupCounter < this.AgeGroupList.Length; ageGroupCounter++)
                {
                    TallyAudit.TallyAgeGroup tallyAgeGroup = this.AgeGroupList[ageGroupCounter];

                    int startOption = 0;
                    int endOption = 0;
                    bool processAgeGroup = false;
                    if (tallyAgeGroup.ProcessStartAgeGroup)
                    {
                        startOption = 1;
                        endOption = 2;
                        processAgeGroup = true;
                    }
                    else
                    {
                        if (tallyAgeGroup.ProcessEndAgeGroup)
                        {
                            startOption = 3;
                            endOption = 4;
                            processAgeGroup = true;
                        }
                    }

                    if (processAgeGroup)
                    {
                        for (int ethnicCounter = 0; ethnicCounter < this.EthnicList.Length; ethnicCounter++)
                        {
                            TallyAudit.TallyEthnic tallyEthnic = this.EthnicList[ethnicCounter];

                            for (int genderCounter = 0; genderCounter < this.GenderList.Length; genderCounter++)
                            {
                                TallyAudit.TallyGender tallyGender = this.GenderList[genderCounter];
                                for (int ageOptionCounter = startOption; ageOptionCounter <= endOption; ageOptionCounter++)
                                {
                                    //build the estimateRequest
                                    TallyService.estimateRequest estimateRequest = new TallyService.estimateRequest();
                                    estimateRequest.reportingDataSetIds = dateSetIDs;
                                    estimateRequest.estimateTypeCodes = estimateTypeList;
                                    estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();

                                    //build the age filter with metro and age
                                    TallyService.requestFilter[] agefilterList = new TallyService.requestFilter[2];
                                    agefilterList[0] = new TallyService.requestFilter();
                                    agefilterList[0].operand = "=";
                                    agefilterList[0].attribute = "metro_segment_of_audience";
                                    agefilterList[0].value = "true";

                                    bool processFilter = true;
                                    agefilterList[1] = tallyAgeGroup.BuildRequestFilter(ageOptionCounter, ref processFilter);


                                    estimateRequest = new TallyService.estimateRequest();
                                    estimateRequest.reportingDataSetIds = dateSetIDs;
                                    estimateRequest.estimateTypeCodes = estimateTypeList;
                                    estimateRequest.dayparts = TallyAudit.GetDayPartDefinition();

                                    //build the two ethnic options
                                    #region
                                    TallyService.requestFilter[] filterListEthnic1 = new TallyService.requestFilter[3];
                                    #region
                                    filterListEthnic1[0] = new TallyService.requestFilter();
                                    filterListEthnic1[0].operand = "=";
                                    filterListEthnic1[0].attribute = "metro_segment_of_audience";
                                    filterListEthnic1[0].value = "true";

                                    filterListEthnic1[1] = agefilterList[1];

                                    filterListEthnic1[2] = new TallyService.requestFilter();
                                    filterListEthnic1[2].attribute = "ethnic";
                                    filterListEthnic1[2].operand = "in";
                                    #endregion

                                    TallyService.requestFilter[] filterListEthnic2 = new TallyService.requestFilter[3];
                                    #region
                                    filterListEthnic2[0] = new TallyService.requestFilter();
                                    filterListEthnic2[0].operand = "=";
                                    filterListEthnic2[0].attribute = "metro_segment_of_audience";
                                    filterListEthnic2[0].value = "true";

                                    filterListEthnic2[1] = agefilterList[1];

                                    filterListEthnic2[2] = new TallyService.requestFilter();
                                    filterListEthnic2[2].attribute = "ethnic";
                                    filterListEthnic2[2].operand = "in";

                                    #endregion

                                    int ethnicOptionCounter = 0;
                                    for (int ethnicCounterFilter = 0; ethnicCounterFilter < this.EthnicList.Length; ethnicCounterFilter++)
                                    {
                                        TallyAudit.TallyEthnic filterEthnic = this.EthnicList[ethnicCounterFilter];

                                        if (filterEthnic.EthnicName != tallyEthnic.EthnicName)
                                        {
                                            ethnicOptionCounter++;

                                            switch (ethnicOptionCounter)
                                            {
                                                case 1:
                                                    filterListEthnic1[2].value = filterEthnic.EthnicName;
                                                    break;
                                                case 2:
                                                    filterListEthnic2[2].value = filterEthnic.EthnicName;
                                                    break;
                                            }
                                        }
                                    }

                                    #endregion

                                    ///build the gender option filter (the opposite of the gender we are working on
                                    #region
                                    TallyService.requestFilter[] filterListEthnic3 = new TallyService.requestFilter[3];
                                    filterListEthnic3[0] = new TallyService.requestFilter();
                                    filterListEthnic3[0].operand = "=";
                                    filterListEthnic3[0].attribute = "metro_segment_of_audience";
                                    filterListEthnic3[0].value = "true";

                                    filterListEthnic3[1] = agefilterList[1];

                                    filterListEthnic3[2] = new TallyService.requestFilter();
                                    filterListEthnic3[2].attribute = "sex";
                                    filterListEthnic3[2].operand = "=";

                                    switch (tallyGender.GenderName)
                                    {
                                        case "M":
                                            filterListEthnic3[2].value = "F";
                                            break;
                                        case "F":
                                            filterListEthnic3[2].value = "M";
                                            break;
                                    }
                                    #endregion

                                    //buidl the zipcod option filter (exculding the zip code we are working on
                                    #region
                                    TallyService.requestFilter[] filterListEthnic4 = new TallyService.requestFilter[3];
                                    filterListEthnic4[0] = new TallyService.requestFilter();
                                    filterListEthnic4[0].operand = "=";
                                    filterListEthnic4[0].attribute = "metro_segment_of_audience";
                                    filterListEthnic4[0].value = "true";

                                    filterListEthnic4[1] = agefilterList[1];

                                    filterListEthnic4[2] = new TallyService.requestFilter();
                                    filterListEthnic4[2].attribute = "zip";
                                    filterListEthnic4[2].operand = "in";
                                    filterListEthnic4[2].value = zipListExclude;
                                    #endregion

                                    //now put the filter sets togetyher
                                    TallyService.requestFilterSet[] masterRequestFilterSets = new TallyService.requestFilterSet[4];

                                    switch (this.EthnicList.Length)
                                    {
                                        case 2:
                                            masterRequestFilterSets = new TallyService.requestFilterSet[3];
                                            break;
                                        case 3:
                                            masterRequestFilterSets = new TallyService.requestFilterSet[4];
                                            break;
                                    }

                                    int filterCounter = -1;
                                    #region
                                    filterCounter++;
                                    masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                    masterRequestFilterSets[filterCounter].joinType = "AND";
                                    masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic1;

                                    //ethnic 1
                                    if (this.EthnicList.Length == 3)
                                    {
                                        filterCounter++;
                                        masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                        masterRequestFilterSets[filterCounter].joinType = "AND";
                                        masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic2; //second ethnic
                                    }

                                    filterCounter++;
                                    masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                    masterRequestFilterSets[filterCounter].joinType = "AND";
                                    masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic3;//sex


                                    filterCounter++;
                                    masterRequestFilterSets[filterCounter] = new TallyService.requestFilterSet();
                                    masterRequestFilterSets[filterCounter].joinType = "AND";
                                    masterRequestFilterSets[filterCounter].requestFilters = filterListEthnic4; //zip 

                                    #endregion

                                    //build the master filter set with an OR Join
                                    TallyService.requestFilterSet mainRequestFilterSet = new TallyService.requestFilterSet();
                                    mainRequestFilterSet.joinType = "OR";
                                    mainRequestFilterSet.filterSets = masterRequestFilterSets;

                                    //if we actually want to run this filter set
                                    if (processFilter)
                                    {
                                        //execute the filterset
                                        estimateRequest.filterSet = mainRequestFilterSet;
                                        TallyService.estimateResult estimateResult = webservice.getEstimate(estimateRequest);

                                        //view XML if we want
                                        XMLEstimateRequest(estimateRequest, false);
                                        XMLEstimateResult(estimateResult, false);

                                        //now loop through all the stations and update the data
                                        for (int counter = 0; counter < estimateResult.stationEstimates.Length; counter++)
                                        {
                                            TallyService.stationEstimates stationEstimate = estimateResult.stationEstimates[counter];
                                            int stationID = stationEstimate.stationId;

                                            float stationAQHValue = stationEstimate.estimates[0].value;
                                            //dion_delete this.UpdateCellData1(ageOptionCounter, tallyZip, tallyAgeGroup, tallyEthnic, tallyGender, stationID, stationAQHValue);
                                        }
                                    }
                                }
                            }
                        }
                    }


                }


                int totalCompleted = 0;
                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                {
                    TallyAudit.TallyZip tallyZipFind = this.ZipList[zipCounter];
                    if (tallyZipFind.Zipcode == zipCode)
                    {
                        tallyZipFind.Processed = true;
                        tallyZipFind.CellData = tallyZip.CellData;
                    }
                }

                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                {
                    TallyAudit.TallyZip tallyZipFind = this.ZipList[zipCounter];
                    if (tallyZipFind.Processed)
                    {
                        totalCompleted++;
                    }
                }

                double totalPercent = Functions.cmm_divide(totalCompleted, this.ZipList.Length);
                string writeMessage = this.FullBookName() + ": " + totalCompleted + " of " + this.ZipList.Length + " - " + Functions.cmm_percentage(totalPercent, 0);
              
            }


            public void UpdateStationTotalAQH(int stationID, float aqhValue)
            {

                for (int stationCounter = 0; stationCounter < this.StationList.Length; stationCounter++)
                {
                    TallyAudit.TallyStationData tallyStationData = this.StationList[stationCounter];
                    if (tallyStationData.StationID == stationID)
                    {
                        tallyStationData.TotalStationAQH = aqhValue;
                        break;
                    }
                }

            }

            public void UpdateStationCellTotalAQH(int stationID, float aqhValue, int ageGroupID, int ageCounter)
            {
                TallyAudit.TallyAgeGroup tallyAgeGroup = this.AgeGroupList[ageGroupID];

                for (int stationCounter = 0; stationCounter < tallyAgeGroup.StationData.Length; stationCounter++)
                {
                    TallyAudit.TallyStationData tallyStationData = tallyAgeGroup.StationData[stationCounter];
                    if (tallyStationData.StationID == stationID)
                    {
                        switch (ageCounter)
                        {
                            case 1:
                                tallyStationData.TotalStationAQH1 = aqhValue;
                                tallyStationData.StartAgeOption1 = true;
                                break;
                            case 2:
                                tallyStationData.TotalStationAQH2 = aqhValue;
                                tallyStationData.StartAgeOption2 = true;
                                break;
                            case 3:
                                tallyStationData.TotalStationAQH3 = aqhValue;
                                tallyStationData.EndAgeOption1 = true;
                                break;
                            case 4:
                                tallyStationData.TotalStationAQH4 = aqhValue;
                                tallyStationData.EndAgeOption2 = true;
                                break;

                        }
                        break;
                    }
                }

            }

            public void UpdateCellData(int optionValue, TallyAudit.TallyZip zipData, TallyAudit.TallyAgeGroup tallyAgeGroup, TallyAudit.TallyEthnic tallyEthnic, TallyAudit.TallyGender tallyGender, int stationnID, double aqhVAlue)
            {

                bool checkData = false;

                //find station cell 
                double totalStationCellSAQH = 0;


                for (int stationCounter = 0; stationCounter < tallyAgeGroup.StationData.Length; stationCounter++)
                {
                    TallyAudit.TallyStationData stationData = tallyAgeGroup.StationData[stationCounter];

                    if (stationData.StationID == stationnID)
                    {
                        switch (optionValue)
                        {
                            case 1:
                                totalStationCellSAQH = stationData.TotalStationAQH1;
                                break;
                            case 2:
                                totalStationCellSAQH = stationData.TotalStationAQH2;
                                break;
                            case 3:
                                totalStationCellSAQH = stationData.TotalStationAQH3;
                                break;
                            case 4:
                                totalStationCellSAQH = stationData.TotalStationAQH4;
                                break;
                        }
                        break;
                    }

                }

                for (int cellCounter = 0; cellCounter < zipData.CellData.Length; cellCounter++)
                {
                    TallyAudit.TallyCellData cellData = zipData.CellData[cellCounter];
                    checkData = false;

                    switch (optionValue)

                    {
                        case 1:
                            if (cellData.Age1AQH == -2)
                            {
                                checkData = true;

                            }
                            break;
                        case 2:
                            if (cellData.Age2AQH == -2)
                            {
                                checkData = true;

                            }
                            break;
                        case 3:
                            if (cellData.Age3AQH == -2)
                            {
                                checkData = true;

                            }
                            break;
                        case 4:
                            if (cellData.Age4AQH == -2)
                            {
                                checkData = true;

                            }
                            break;
                    }
                    //let's try and find it
                    //first check age

                    if (checkData)
                    {
                        if (cellData.AgeGroup == tallyAgeGroup.AgeRange)
                        {
                            if (cellData.Ethnicity == tallyEthnic.EthnicName)
                            {
                                if (cellData.Gender == tallyGender.GenderName)
                                {
                                    if (cellData.StationID == stationnID)
                                    {


                                        double adjustAQHValue = totalStationCellSAQH - aqhVAlue;
                                        //we found it
                                        switch (optionValue)
                                        {
                                            case 1:
                                                cellData.Age1AQH = adjustAQHValue;
                                                break;
                                            case 2:
                                                cellData.Age2AQH = adjustAQHValue;
                                                break;
                                            case 3:
                                                cellData.Age3AQH = adjustAQHValue;
                                                break;
                                            case 4:
                                                cellData.Age4AQH = adjustAQHValue;
                                                break;
                                        }

                                        zipData.RemainingAQH = zipData.RemainingAQH - adjustAQHValue;
                                        break;
                                    }
                                }
                            }

                        }
                    }



                }
            }

            public void UpdateCellDataFinal()
            {

                for (int zipCounter = 0; zipCounter < this.ZipList.Length; zipCounter++)
                {
                    TallyAudit.TallyZip tallyZip = this.ZipList[zipCounter];

                    for (int cellCounter = 0; cellCounter < tallyZip.CellData.Length; cellCounter++)
                    {
                        TallyAudit.TallyCellData cellData = tallyZip.CellData[cellCounter];


                        bool calculated = false;
                        TallyAudit.TallyAgeGroup ageGroup = this.AgeGroupList[cellData.AgeGroupID];

                        if ((cellData.Age1AQH != -2) && (cellData.Age2AQH != -2))
                        {
                            cellData.AQH = cellData.Age2AQH - cellData.Age1AQH;
                            cellData.AQH = Math.Abs(cellData.AQH);
                            calculated = true;
                        }

                        if (!calculated)
                        {
                            if ((cellData.Age1AQH != -2) && (ageGroup.StartAgeRemove == -1))
                            {
                                cellData.AQH = cellData.Age1AQH;
                                cellData.AQH = Math.Abs(cellData.AQH);
                                calculated = true;
                            }
                        }

                        if (!calculated)
                        {
                            if ((cellData.Age2AQH != -2) && (ageGroup.StartAgeBase == -1))
                            {
                                cellData.AQH = cellData.Age2AQH;
                                cellData.AQH = Math.Abs(cellData.AQH);
                                calculated = true;
                            }
                        }

                        if (!calculated)
                        {
                            if ((cellData.Age3AQH != -2) && (cellData.Age4AQH != -2))
                            {
                                cellData.AQH = cellData.Age4AQH - cellData.Age3AQH;
                                cellData.AQH = Math.Abs(cellData.AQH);
                                calculated = true;
                            }
                        }

                        if (!calculated)
                        {
                            if ((cellData.Age3AQH != -2) && (ageGroup.EndAgeRemove == -1))
                            {
                                cellData.AQH = cellData.Age3AQH;
                                cellData.AQH = Math.Abs(cellData.AQH);
                                calculated = true;
                            }
                        }


                        if (!calculated)
                        {
                            if ((cellData.Age4AQH != -2) && (ageGroup.EndAgeBase == -1))
                            {
                                cellData.AQH = cellData.Age4AQH;
                                cellData.AQH = Math.Abs(cellData.AQH);
                                calculated = true;
                            }
                        }


                    }
                }
            }
        }        


       
        public class Station
        {
            public int StationID = 0;
            public string StationCalls = "";
            public bool HomeToMetro = false;
            public bool QualifiedInMetro = false;

            public Station() { }

            public static void AuditAllMarketStationList()
            {
                CMM.Station[] cmmStationList = CMM.Station.CompleteList();
                CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.ListWithGroupOnly();
                CMM.NielsenCalendar nielsenCalendar = CMM.NielsenCalendar.GetLastFullBookNielsenCalendar();

                for (int counter = 0; counter < nielsenMarketList.Length; counter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];
                    GetStationList(nielsenMarket, cmmStationList, nielsenCalendar);
                }
            }

            public static void GetStationList(int nielsenMarketID, int nielsenCalenderID = 0)
            {
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
                CMM.Station[] cmmStationList = CMM.Station.CompleteList();
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(nielsenCalenderID);


                if (nielsenCalendar.NielsenCalendarID == 0)
                {
                    nielsenCalendar = CMM.NielsenCalendar.GetLastFullBookNielsenCalendar();
                }

                GetStationList(nielsenMarket, cmmStationList, nielsenCalendar);
            }
            public static void GetStationList(CMM.NielsenMarket nielsenMarket, CMM.Station[] cmmStationList, CMM.NielsenCalendar nielsenCalendar)
            {
                //***************************************************************************
                // SET UP SOME VARIABLES
                //***************************************************************************
                Tally.Station[] theList = null;
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                var webService = new CMM.Tally.WebService(Tally.WEBSERVICE_NETWORK);
                bool isCurrentCalendar = false;
               
                //***************************************************************************
                //8.13.26 - Check to see if it's the current full book
                //***************************************************************************
                #region
                CMM.NielsenCalendar fullNielsenCalendar = CMM.NielsenCalendar.GetMostRecentFullBook();
                if (fullNielsenCalendar.NielsenCalendarID == nielsenCalendar.NielsenCalendarID)
                {
                    isCurrentCalendar = true;
                }
                if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A)
                {
                    isCurrentCalendar = true;
                }
                if (nielsenMarket.NielsenPPMDiaryTypeID == CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S)
                {
                    isCurrentCalendar = true;
                }
                #endregion

                //***************************************************************************
                //load the book to work with
                //***************************************************************************
                CMM.TallyBook tallyBook = new TallyBook(nielsenMarket.NielsenMarketID, nielsenCalendar.BookMonth, nielsenCalendar.BookYear);

                //***************************************************************************
                //let's load the data set and initialize it into an array for other calls
                //***************************************************************************
                #region
                CMM.TallyService.reportingDataSet[] reportingDataSetList = new CMM.TallyService.reportingDataSet[1];

                //make sure the book needed is loaded
                reportingDataSetList[0] = new CMM.TallyService.reportingDataSet();
                reportingDataSetList[0].id = tallyBook.ReportingDataSetID;
                webService.TallyServer.loadDataSet(reportingDataSetList[0]);
                theList = GetStationList(reportingDataSetList, webService, true);
                webService.TallyServer.unloadDataSet(reportingDataSetList[0]);
                #endregion

                //***************************************************************************
                //8.13.26, filter out the market stations, and HomeToMetro only
                //***************************************************************************
                #region
                CMM.NielsenStation[] metroNielsenStationList = Array.FindAll(nielsenStationList, x => x.NielsenMarketID == nielsenMarket.NielsenMarketID);
                metroNielsenStationList = Array.FindAll(metroNielsenStationList, x => x.HomeToMetro);                
                for (int counter = 0; counter < metroNielsenStationList.Length; counter++)
                {
                    CMM.NielsenStation nielsenStation = metroNielsenStationList[counter];
                    nielsenStation.ValidRecord = false;

                }
                #endregion

                //***************************************************************************
                //Sort the list alpha
                //***************************************************************************
                theList = theList.OrderBy(t => t.StationCalls).ToArray();

                //***************************************************************************
                //Loop through the list
                //***************************************************************************
                for (int counter = 0; counter < theList.Length; counter++)
                {
                    //***************************************************************************
                    //some variables
                    //***************************************************************************
                    Tally.Station stationData = theList[counter];
                    string updateMessage = "";
                    bool auditStation = false;

                    /**********************************************************************************/
                    //try and find the station using the internal ID
                    /**********************************************************************************/
                    CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, stationData.StationID);

                    /**********************************************************************************/
                    //if we can't find the station, and it's HOME TO METRO
                    //then let's add it
                    /**********************************************************************************/
                    if ((nielsenStation.NielsenStationID == 0) && (stationData.HomeToMetro) && (stationData.StationID > 0))
                    {
                        //***************************************************************************
                        //Label as AN AUDIT
                        //***************************************************************************
                        auditStation = true;

                        CMM.NielsenStation addNielsenStation = new NielsenStation();
                        addNielsenStation.NielsenStationName = stationData.StationCalls;
                        addNielsenStation.InternalNielsenStationID = stationData.StationID;
                        addNielsenStation.Add();

                        //***************************************************************************
                        //try and find the CMM Station
                        //***************************************************************************
                        int findStationID = CMM.Station.FindStation(stationData.StationCalls);
                        if (findStationID > 0)
                        {
                            addNielsenStation.Update("CMMStationID", findStationID);
                        }

                        //***************************************************************************
                        //Create Added To System Log
                        //***************************************************************************
                        updateMessage += Functions.Today() + " Added To System";
                        addNielsenStation.Update("LastUpdatedFromTally", updateMessage);
                        addNielsenStation.Update("LastReferenced", "getdate()");

                        //***************************************************************************
                        //if it's HOME TO METRO, then update the Market and the HomeToMetro field
                        //but only if Dont' Change Home Metro Is False
                        //***************************************************************************
                        if ((stationData.HomeToMetro) && ( nielsenStation.DontChangeHomeToMetro==false))
                        {
                            addNielsenStation.Update("NielsenMarketID", nielsenMarket.NielsenMarketID);
                            addNielsenStation.Update("HomeToMetro", stationData.HomeToMetro);
                        }
                    }

                    /**********************************************************************************/
                    //if we found it, and it's HOME TO METRO
                    //let's check on some things
                    /**********************************************************************************/
                    if ((nielsenStation.NielsenStationID != 0) && (stationData.HomeToMetro))
                    {                       
                        /**********************************************************************************/
                        //update the last referenced date
                        /**********************************************************************************/
                        nielsenStation.Update("LastReferenced", "getdate()");
                        
                        /**********************************************************************************/
                        //if the station calls have changed, update the log
                        //8.13.26 - But only if it's the current Calendar
                        /**********************************************************************************/
                        if (isCurrentCalendar)
                        {
                            if (nielsenStation.NielsenStationName != stationData.StationCalls)
                            {
                                auditStation = true;

                                updateMessage += Functions.Today() + " - Updated from " + nielsenStation.NielsenStationName + " to " + stationData.StationCalls;

                                /**********************************************************************************/
                                //update the calls
                                /**********************************************************************************/
                                nielsenStation.NielsenStationName = stationData.StationCalls;
                                nielsenStation.Update("NielsenStationName", stationData.StationCalls);

                            }

                            /**********************************************************************************/
                            //now look to see if the station is matched to CMM Station properly
                            /**********************************************************************************/
                            CMM.Station cmmStation = CMM.Station.FindStation(cmmStationList, nielsenStation.CMMStationID);
                            if (cmmStation.StationName != stationData.StationCalls)
                            {
                                CMM.Station findStation = CMM.Station.FindStationExact_V2(stationData.StationCalls);
                                if (findStation.StationID != nielsenStation.CMMStationID)
                                {
                                    auditStation = true;
                                    updateMessage += Functions.Today() + " - Bad Station Link to CMM";

                                }
                            }

                            /**********************************************************************************/
                            //if we have some audits, then mark it
                            /**********************************************************************************/
                            if ((auditStation) && (!nielsenStation.AuditStationFound))
                            {
                                nielsenStation.Update("AuditStationFound", true);

                                if (!string.IsNullOrEmpty(nielsenStation.LastUpdatedFromTally))
                                {
                                    updateMessage += "<br>-----------------------------<br>";
                                    updateMessage += nielsenStation.LastUpdatedFromTally;
                                }
                            }

                            /**********************************************************************************/
                            //find the station in the Metro Station List, if it's a Home To Metro
                            /**********************************************************************************/
                            if (stationData.HomeToMetro)
                            {
                                if (nielsenStation.DontChangeHomeToMetro == false)
                                {
                                    nielsenStation.Update("HomeToMetro", true);
                                    nielsenStation.Update("NielsenMarketID", nielsenMarket.NielsenMarketID);
                                }

                                for (int stationCounter = 0; stationCounter < metroNielsenStationList.Length; stationCounter++)
                                {
                                    CMM.NielsenStation metroNielsenStation = metroNielsenStationList[stationCounter];
                                    if (metroNielsenStation.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                                    {
                                        metroNielsenStation.ValidRecord = true;
                                    }
                                }
                            }
                        }
                    }
                }


                //dionx?
                if ((isCurrentCalendar) && (1==2))
                {
                    metroNielsenStationList = Array.FindAll(metroNielsenStationList, x => x.ValidRecord==false);

                    for (int counter = 0; counter < metroNielsenStationList.Length; counter++)
                    {
                        CMM.NielsenStation metroNielsenStation = metroNielsenStationList[counter];

                        CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByInternalNielsenStationID(nielsenStationList, metroNielsenStation.InternalNielsenStationID);
                        if ((nielsenStation.NielsenStationID > 0) && (nielsenStation.DontChangeHomeToMetro==false))
                        {
                            nielsenStation.Update("HomeToMetro", false);
                        }
                    }
                }
                //***************************************************************************
                //Done
                //***************************************************************************
                return;
            }
            public static Tally.Station[] GetStationList(TallyService.reportingDataSet[] reportingDataSetList, Tally.WebService webService, bool debugXML = false)
            {

                Tally.Station[] tallyStationDataList = new Station[0];
                try
                {
                    //connect to webserive and get station list
                    TallyService.stationList stationList = webService.TallyServer.getStations(reportingDataSetList);
                    //if we want to view the xml generated
                    #region
                    string xmlResult = "";
                    if (1==1)
                    {
                        System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(stationList.GetType());

                        using (var stringWriter = new StringWriter())
                        {
                            using (XmlWriter writer = XmlWriter.Create(stringWriter))
                            {
                                xmlSerializer.Serialize(writer, stationList);
                                xmlResult = stringWriter.ToString(); // Your XML
                            }
                        }
                    }

                    #endregion
                    //setup an array to store the station list

                    if (stationList.stationsInList != null)
                    {
                        tallyStationDataList = new Tally.Station[stationList.stationsInList.Length];

                        //fill up the array
                        for (int stationCounter = 0; stationCounter < stationList.stationsInList.Length; stationCounter++)
                        {
                            TallyService.station tallyStation = stationList.stationsInList[stationCounter];

                            tallyStationDataList[stationCounter] = new Tally.Station();
                            tallyStationDataList[stationCounter].StationID = tallyStation.stationId;
                            tallyStationDataList[stationCounter].StationCalls = tallyStation.name;
                            tallyStationDataList[stationCounter].HomeToMetro = tallyStation.homeToMetro;

                        }
                    }
                }
                finally { }

                return tallyStationDataList;
            }

        }
    }
}
