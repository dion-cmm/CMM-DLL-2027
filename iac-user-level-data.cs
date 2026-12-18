using Microsoft.Graph.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class IACUserLevelData
    {

        //****************************************************************************
        #region
        public const int MasterTableID = 627;
        #endregion
        //****************************************************************************

        //****************************************************************************
        #region
        public int IACUserLevelDataID = 0;
        public int NielsenCalendarID = 0;
        public int TallyDaypartStandardID = 0;
        public int InternalNielsenStationID = 0;
        public string StationName = "";
        public int Age = 0;
        public int Gender = 0;
        public string Ethnicity = "";
        public int StationQH = 0;
        public int DaysToStation = 0;
        public int TotalQHs = 0;
        public double PPMV = 0;
        public int DaysToRadio = 0;
        public int UnroundedAQH = 0;
        public bool Competitor = false;
        public bool OutOfMetro = false;

        public bool ValidRecord = false;
        #endregion
        //****************************************************************************

        //****************************************************************************
        #region
        public IACUserLevelData()
        {

        }
        public IACUserLevelData(int iacUserLevelDataID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IACUserLevelData()";

            try
            {
                data.StoredProcedure = "IACUserLevelData_Process";
                data.AddParam("@Type", "iac-user-level-data-information");
                data.AddParam("@IACUserLevelDataID", iacUserLevelDataID);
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
                log.AddNote("IACUserLevelDataID", iacUserLevelDataID);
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
            try
            {
                this.IACUserLevelDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACUserLevelDataID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.TallyDaypartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDaypartStandardID"));
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID"));
                this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                this.Age = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Age"));
                this.Gender = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Gender"));
                this.Ethnicity =DatabaseConnect.DataRowField(row, "Ethnicity");
                this.StationQH = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationQH"));
                this.DaysToStation = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DaysToStation"));
                this.TotalQHs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalQHs"));
                this.PPMV = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "PPMV"));
                this.DaysToRadio = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DaysToRadio"));
                this.UnroundedAQH = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UnroundedAQH"));
                this.OutOfMetro = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OutOfMetro"));
                this.Competitor = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Competitor"));
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        //****************************************************************************

        //****************************************************************************
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACUserLevelData.MasterTableID, fieldName, this.IACUserLevelDataID, fieldValue, trackChanges);
        }
        public static string Update(int iacUserLevelDataID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IACUserLevelData record = new IACUserLevelData(iacUserLevelDataID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IACUserLevelData_Process";
                data.AddParam("@Type", "iac-user-level-data-add");
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                data.AddParam("@StationName", this.StationName);
                data.AddParam("@Gender", this.Gender);
                data.AddParam("@Ethnicity", this.Ethnicity);
                data.AddParam("@StationQH", this.StationQH);
                data.AddParam("@DaysToStation", this.DaysToStation);
                data.AddParam("@TotalQHs", this.TotalQHs);
                data.AddParam("@PPMV", this.PPMV);
                data.AddParam("@DaysToRadio", this.DaysToRadio);
                data.AddParam("@UnroundedAQH", this.UnroundedAQH);
                data.AddParam("@Age", this.Age);
                data.AddParam("@TallyDaypartStandardID", this.TallyDaypartStandardID);
                data.AddParam("@OutOfMetro", this.OutOfMetro);
                data.AddParam("@Competitor", this.Competitor);
                this.IACUserLevelDataID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.IACUserLevelDataID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.IACUserLevelDataID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding data");
            }

        }
        public static void RemoveData(int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IACUserLevelData_Process";
                data.AddParam("@Type", "iac-user-level-data-remove-data-by-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return;
            }
            finally
            {
                data.Dispose();
            }

        }
        #endregion
        //****************************************************************************

        public static void RunProcesses()
        {
            CMM.IACUserLevelData.ImportFile.ReadFile();
            CMM.IACUserLevelData.FinalizeData.ProcessFinalizeData();
        }

        //****************************************************************************
        public static IACUserLevelData[] List(int nielsenCalendarID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IACUserLevelData[] theList = null;
            int counter = 0;
            string localFunction = "IACUserLevelData.List()";

            try
            {

                data.StoredProcedure = "IACUserLevelData_Process";
                data.AddParam("@Type", "iac-user-level-data-list");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                dt = data.GetData(true, localFunction);
                theList = new IACUserLevelData[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new IACUserLevelData();
                    theList[counter].LoadRecord(row, localFunction);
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
            return theList;
        }
        public static IACUserLevelData[] ListByTallyDayPart(int tallyDayPartStandardID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IACUserLevelData[] theList = null;
            int counter = 0;
            string localFunction = "IACUserLevelData.List()";

            try
            {

                data.StoredProcedure = "IACUserLevelData_Process";
                data.AddParam("@Type", "iac-user-level-data-list-by-daypart");
                data.AddParam("@TallyDaypartStandardID", tallyDayPartStandardID);
                dt = data.GetData(true, localFunction);
                theList = new IACUserLevelData[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new IACUserLevelData();
                    theList[counter].LoadRecord(row, localFunction);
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
            return theList;
        }
        public static IACUserLevelData[] InitializeRecords(int numRecords)
        {
            CMM.IACUserLevelData[] dataRecords = new IACUserLevelData[numRecords];

            for (int counter = 0; counter < dataRecords.Length; counter++)
            {
                dataRecords[counter] = new IACUserLevelData();
                dataRecords[counter].ValidRecord = false;
            }

            return dataRecords;
        }
        public static void ProcessRecords(IACUserLevelData[] recordList)
        {
            //get the master station list and IAC Demo List
            CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();


            //loop through the records
            for (int counter = 0; counter < recordList.Length; counter++)
            {
                //get record
                CMM.IACUserLevelData record = recordList[counter];

                //find the station id
                CMM.NielsenStation nielsenStation = CMM.NielsenStation.Find(nielsenStationList, record.StationName);
                record.InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
            }
            
            for (int counter = 0; counter < recordList.Length; counter++)
            {
                //get record
                CMM.IACUserLevelData record = recordList[counter];
            
                //compute values
                record.ComputeUnroundedAQH();
            }

            //now that we have everything let's add them
            for (int counter = 0; counter < recordList.Length; counter++)
            {
                if (Functions.GetModValue(counter, 1000) == 0)
                {
                    Console.WriteLine((counter + 1) + " of " + recordList.Length);
                }

                CMM.IACUserLevelData record = recordList[counter];
                record.Add();

            }
        }

        public void ComputeUnroundedAQH()
        {
            //double value1 = this.StationQH * this.PPMV;
            //dionx - not needed because the file already is M-Sun 6a-12a
            //double value2 = Functions.cmm_divide(value1, 2016); //2016 is quarter hours in 4 week period 6a-Mid (18h * 4qh * 28d)

            this.UnroundedAQH = Functions.cmm_cint(Functions.RoundToInt(this.TotalQHs));

        }
        public static int ComputeRoundedValue(double totalValue)
        {
            double value1 = Functions.cmm_divide(totalValue, 100);

            //trim the fat
            int value2 = Functions.cmm_cint(Functions.cmm_round(value1));

            //multiple by 100 to get the rounded value
            int value3 = value2 * 100;


            return value3;

        }
        //****************************************************************************

        //****************************************************************************
        //****************************************************************************
        public class FinalizeData
        {
            //****************************************************************************
            //  This will take the processed data in the IACUserLevelData and update
            // the IAC Data.  It will check to see what markets need data updated, based
            //
            //****************************************************************************

            public static void ProcessFinalizeData()
            {
                ProcessFinalizeDataByDaypart(56);
                //ProcessFinalizeDataByDaypart(22);

            }
            public static void ProcessFinalizeDataByDaypart(int tallyDayPartStandardID)
            {
                //****************************************************************************
                //get the day part
                //****************************************************************************
                CMM.TallyDayPartStandard tallyDayPartStandard = new TallyDayPartStandard(tallyDayPartStandardID);
                Console.WriteLine("------ DAYPART: " + tallyDayPartStandard.DayPartStandardName + "------");

                //****************************************************************************
                //get the market tracker list to figure out what needs to be run
                //but we only want to do it for the main Day Part
                //****************************************************************************
                IACMarketDataTracker[] dataTrackerList = IACMarketDataTracker();
                dataTrackerList = Array.FindAll(dataTrackerList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                //****************************************************************************
                //if we don't have any, then we are done
                //****************************************************************************
                if (dataTrackerList.Length == 0)
                {
                    return;
                }

                //****************************************************************************
                //since we have some data to proces, let's load all the user level data
                //we'll filter from there
                //****************************************************************************
                CMM.IACUserLevelData[] userLevelDataList = CMM.IACUserLevelData.ListByTallyDayPart(tallyDayPartStandardID);

                //****************************************************************************
                //now loop through each piece of data tracker and process that data
                //****************************************************************************
                for (int dataTrackerCounter = 0; dataTrackerCounter < dataTrackerList.Length; dataTrackerCounter++)
                {                  
                    CMM.IACMarketDataTracker dataTracker = dataTrackerList[dataTrackerCounter];
                    CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(dataTracker.NielsenCalendarID);

                    CMM.IACUserLevelData[] filteredUserLevelDataCalendarList = Array.FindAll(userLevelDataList, x => x.NielsenCalendarID == dataTracker.NielsenCalendarID);

                    //dionx
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(dataTracker.NielsenMarketID);
                    Console.WriteLine("Data Tracker #" + (dataTrackerCounter + 1) + " of " + dataTrackerList.Length + "| " + nielsenMarket.NielsenMarketName);

                    //****************************************************************************
                    //process the data and mark that tracker as being update
                    //****************************************************************************
                    ProcessData(dataTracker, filteredUserLevelDataCalendarList, tallyDayPartStandardID);                    
                    dataTracker.Update("ReconcileProcessed", true);

                    //dionx-trigger IAC Creation for Market adn Tally Day Part
                    nielsenCalendar.Update("T50Reconciled", true);
                }


            }

            public static void ProcessData(CMM.IACMarketDataTracker dataTracker, CMM.IACUserLevelData[] userLevelDataList, int tallyDayPartStandardID)
            {
                //****************************************************************************
                //let's get the IAC Data for the Calendar/Market
                //****************************************************************************
                CMM.IACData[] iacMarketCalendarDataList = CMM.IACData.ListByCalendarMarket(dataTracker.NielsenCalendarID, dataTracker.NielsenMarketID);

                //****************************************************************************
                //filter out the day part
                //****************************************************************************
                iacMarketCalendarDataList = Array.FindAll(iacMarketCalendarDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                //****************************************************************************
                //loop through each individual record
                //eac individula record will have  a UNIQUE STation, Age (Ethnic and Gender, is in row data)
                //****************************************************************************
                for (int dataCounter = 0; dataCounter < iacMarketCalendarDataList.Length; dataCounter++)
                {
                    CMM.IACData iacData = iacMarketCalendarDataList[dataCounter];

                    //dionx
                    if (Functions.GetModValue(dataCounter, 250) == 0)
                    {
                        Console.WriteLine("-----Record: " + (dataCounter + 1) + " of " + iacMarketCalendarDataList.Length);
                    }

                    //****************************************************************************
                    //need to create a usable filter data list, from the master 
                    //user level data and filter out the Calendar ID
                    //in theory thhey count should be the same, but it's a way to not mess with
                    //the MASTER userLevelDataList
                    //****************************************************************************
                    CMM.IACUserLevelData[] filterUserLevelData = Array.FindAll(userLevelDataList, x => x.NielsenCalendarID == iacData.NielsenCalendarID);

                    //****************************************************************************
                    //filter out the user level data, first by station id, and then by age
                    //****************************************************************************
                    filterUserLevelData = Array.FindAll(filterUserLevelData, x => x.InternalNielsenStationID == iacData.InternalNielsenStationID);
                    filterUserLevelData = Array.FindAll(filterUserLevelData, x => x.Age == iacData.Age);

                    //****************************************************************************
                    //now that we have it filter out, let's process it
                    //****************************************************************************
                    ProcessFinalUserData(iacData, filterUserLevelData);
                }

            }


            public static void ProcessFinalUserData(CMM.IACData iacData, CMM.IACUserLevelData[] filterUserLevelData)
            {
                //****************************************************************************
                //if we have no user level data, then no sense in continuing on
                //****************************************************************************
                if (filterUserLevelData.Length == 0)
                {
                    return;
                }

                //****************************************************************************
                //if we have data, then we will do them all by Gender (1=Male, 2=Female)
                //and the 4 Ethnicities
                //****************************************************************************
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 1, "B");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 1, "H");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 1, "O");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 1, "A");

                //****************************************************************************
                //Now Females
                //****************************************************************************
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 2, "B");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 2, "H");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 2, "O");
                ProcessFinalUserDataByDemo(iacData, filterUserLevelData, 2, "A");

            }
            public static void ProcessFinalUserDataByDemo(CMM.IACData iacData, CMM.IACUserLevelData[] userLevelDataList, int gender, string ethnic)
            {

                //****************************************************************************
                //Need to get our database field names, so we can look up the previous value
                //and if we need to update the Data Type
                //****************************************************************************
                string columnName = BuildColumnName(gender, ethnic);
                string fieldNameEstimate = columnName + "_AQH_EstimateValue";
                string fieldNameDataType = columnName + "_AQH_DataType";

                //****************************************************************************
                //again, we willl create a usabale filter based on the current calendar
                //we are working on
                //****************************************************************************
                CMM.IACUserLevelData[] filterUserLevelData = Array.FindAll(userLevelDataList, x => x.NielsenCalendarID == iacData.NielsenCalendarID);

                //****************************************************************************
                //filter out the gender/ethnic
                //****************************************************************************
                filterUserLevelData = Array.FindAll(filterUserLevelData, x => x.Gender == gender);
                filterUserLevelData = Array.FindAll(filterUserLevelData, x => x.Ethnicity == ethnic);

                //****************************************************************************
                //if we have no usuable data, the we are done
                //****************************************************************************
                if (filterUserLevelData.Length == 0)
                {
                    return;
                }

                //****************************************************************************
                //now that we have data to work with, let's get initialize a value
                //and get the previous value
                //****************************************************************************
                int totalValue = 0;
                string tempPreviousData = CMM.IACData.GetData(iacData.IACDataID, fieldNameEstimate);
                int currentValue = Functions.cmm_cint(tempPreviousData);

                //****************************************************************************
                //for all the data left in the filter, let's sum up the values
                //****************************************************************************
                for (int counter = 0; counter < filterUserLevelData.Length; counter++)
                {
                    CMM.IACUserLevelData userLevelData = filterUserLevelData[counter];
                    totalValue += userLevelData.TotalQHs;
                }

                //****************************************************************************
                //get rounded results
                //****************************************************************************
                int roundedTotalValue = ComputeRoundedValue(totalValue);

                //****************************************************************************
                //Since this is the t50, if we have a value > 0 then we will update it
                //****************************************************************************
                if (roundedTotalValue <= 0)
                {                    
                    //UPDATE DATA
                    iacData.Update(fieldNameEstimate, roundedTotalValue);
                    iacData.Update(fieldNameDataType, CMM.IACData.IAC_DATA_TYPE_RECONCILED);

                    //****************************************************************************
                    //track the change log
                    //***************************************************************************
                    #region
                    CMM.IACDataChangeLog addChangeLog = new IACDataChangeLog();
                    addChangeLog.IACDataID = iacData.IACDataID;
                    addChangeLog.NielsenMarketID = iacData.NielsenMarketID;
                    addChangeLog.NielsenCalendarID = iacData.NielsenCalendarID;
                    addChangeLog.InternalNielsenStationID = iacData.InternalNielsenStationID;
                    addChangeLog.TallyEstimateDefinitionID = 2; //AQH
                    addChangeLog.TallyDayPartStandardID = iacData.TallyDayPartStandardID;
                    addChangeLog.Age = iacData.Age;
                    addChangeLog.Gender = gender;
                    addChangeLog.Ethnicity = ethnic;
                    addChangeLog.DataType = CMM.IACData.IAC_DATA_TYPE_RECONCILED;
                    addChangeLog.PreviousValue = currentValue;
                    addChangeLog.NewValue = roundedTotalValue;
                    addChangeLog.Add();
                    #endregion
                }
            }
            public static string BuildColumnName(int gender, string ethnic)
            {
                string columnName = "";
                string genderName = "";
                string ethnicName = "";

                switch (gender)
                {
                    case 1:
                        genderName = "Male";
                        break;
                    case 2:
                        genderName = "Female";
                        break;
                }

                switch (ethnic)
                {
                    case "A":
                        ethnicName = "All";
                        break;
                    case "B":
                        ethnicName = "Black";
                        break;
                    case "H":
                        ethnicName = "Hispanic";
                        break;
                    case "O":
                        ethnicName = "Other";
                        break;
                }

                columnName = genderName + "_" + ethnicName;
                return columnName;


            }
            
            public static CMM.IACMarketDataTracker[] IACMarketDataTracker()
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                IACMarketDataTracker[] theList = null;
                int counter = 0;
                string localFunction = "ProcessFinalizeData.GetDataToProcess()";

                try
                {

                    data.StoredProcedure = "IACMarketDataTracker_Process";
                    data.AddParam("@Type", "iac-market-data-tracker-list-available-reconcile-to-process");
                    dt = data.GetData(true, localFunction);
                    theList = new IACMarketDataTracker[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new IACMarketDataTracker();
                        theList[counter].LoadRecord(row, localFunction);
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
                return theList;
            }
        }

        //****************************************************************************
        //****************************************************************************
        public class ImportFile
        {

            //****************************************************************************
            //Get Folderes
            //****************************************************************************
            #region
            public static string GetDropFolder()
            {
                string dropFolder = GlobalSettings.GetValue(437);
                return dropFolder;
            }
            public static string GetProcessedFolder(string dropFolder)
            {
                string processedFolder = "";

                if (Functions.DirectoryExists(dropFolder))
                {
                    processedFolder = dropFolder + "_processed\\";
                    Functions.DirectoryCreate(processedFolder);
                }

                return processedFolder;
            }
            #endregion

            //****************************************************************************
            //Read File
            //****************************************************************************
            #region
            public static void ReadFile()
            {

                //initialize the records
                CMM.IACUserLevelData[] dataRecords = CMM.IACUserLevelData.InitializeRecords(500000);
                int recordCounter = -1;

                //get the folders
                string dropFolder = GetDropFolder();
                string processedFolder = GetProcessedFolder(dropFolder);

                //let's see if we have a file
                string fullFilePath = Functions.GetFileNameFromDirectory(dropFolder);

                //make sure we have a file name
                if (string.IsNullOrEmpty(fullFilePath))
                {
                    return;
                }

                //verify the file exists
                if (!Functions.FileExists(fullFilePath))
                {
                    return;
                }

                //open up reference to GrapeCity WorkBook and get the worksheet we want to work
                //and some other information
                CMMExcel cmmExcel = new CMM.CMMExcel();
                cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);


                //parse out the file name to get the month
                FileInfo fileInfo  = new FileInfo(fullFilePath);
                string tempFileName = Functions.UpperCase(fileInfo.Name);
                tempFileName = Functions.cmm_cstr(Functions.cmm_replace(tempFileName, ".XLSX", ""));
                tempFileName = Functions.cmm_cstr(Functions.cmm_replace(tempFileName, "T50", ""));

                string parseMonthYear = tempFileName;
                string tempYear = Functions.cmm_right(parseMonthYear, 2);
                parseMonthYear = Functions.cmm_replace(parseMonthYear, tempYear, "");
                string monthName = parseMonthYear;

                tempYear = "20" + tempYear;
                int year = Functions.cmm_cint(tempYear);

                int month = Functions.GetMonthNumber(monthName);

                //get the calendar
                CMM.NielsenCalendar nielsenCalendar = new NielsenCalendar(year, month, 99);

                //loop through tabs
                for (int sheetCounter = 0; sheetCounter < cmmExcel.CMMWorkbook.Worksheets.Count; sheetCounter++)
                {
                    cmmExcel.SetCurrentWorksheet(sheetCounter);
                    
                    string tabName = Functions.UpperCase(cmmExcel.CMMCurrentWorksheet.Name);
                    Console.WriteLine("tab: " + tabName);

                    //figure out the tab
                    string[] tabNameArray = Functions.Split(tabName, "_");
                    string dayPartType = Functions.UpperCase(tabNameArray[tabNameArray.Length - 1]);
                    bool isCompetitor = false;
                    bool isIHM = false;
                    bool isOOM = false; 
                    int tallyDayPartStandardID = 0;

                    switch (tabNameArray[0])
                    {
                        case "IHM":
                            isIHM = true;
                            if (tabNameArray[1] == "OOM")
                            {
                                isOOM = true;
                            }
                            break;
                        case "COMPETITORS":
                            isCompetitor = true;
                            break;
                    }

                    switch (dayPartType)
                    {
                        case "6A-7P":
                            tallyDayPartStandardID = 22;
                            break;
                        case "6A-MID":
                            tallyDayPartStandardID = 56;
                            break;
                        default:
                            tallyDayPartStandardID = 56;
                            break;
                    }

                    //start with 1 as we don't need the header row
                    for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.RowCount; rowIndex++)
                    {
                        string stationCalls = "";
                        string stationBand = "";
                        string stationName = "";
                        string gender = "";
                        string ethnicity = "";
                        int age = 0;
                        int stationQH = 0;
                        int daysToStation = 0;
                        int rank = 0;
                        int totalQHs = 0;
                        double ppmValue = 0;

                        //IHM
                        if (isIHM)
                        {
                            stationCalls = cmmExcel.GetCellData(rowIndex, 1);
                            stationBand = cmmExcel.GetCellData(rowIndex, 2);
                            age = CMM.Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 3));
                            gender = cmmExcel.GetCellData(rowIndex, 4);
                            ethnicity = cmmExcel.GetCellData(rowIndex, 5);
                            stationQH = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 6));
                            daysToStation = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 7));
                            rank = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 8));
                            totalQHs = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 9));
                            ppmValue = Functions.cmm_csng(cmmExcel.GetCellData(rowIndex, 10));
                        }

                        //Competitor
                        if (isCompetitor)
                        {
                            stationCalls = cmmExcel.GetCellData(rowIndex, 2);
                            stationBand = cmmExcel.GetCellData(rowIndex, 3);
                            age = CMM.Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 4));
                            gender = cmmExcel.GetCellData( rowIndex, 5);
                            ethnicity = cmmExcel.GetCellData(rowIndex, 6);
                            stationQH = Functions.cmm_cint(cmmExcel.GetCellData( rowIndex, 7));
                            daysToStation = Functions.cmm_cint(cmmExcel.GetCellData( rowIndex, 8));
                            rank = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 9));
                            totalQHs = Functions.cmm_cint(cmmExcel.GetCellData(rowIndex, 10));
                            ppmValue = Functions.cmm_csng(cmmExcel.GetCellData(rowIndex, 11));
                        }

                        //build the station name
                        stationName = stationCalls + "-" + stationBand;

                        //if we have no data, then we are done
                        if (string.IsNullOrEmpty(stationName))
                        {
                            break;
                        }

                        //build the array
                        #region
                        recordCounter++;
                        dataRecords[recordCounter] = new IACUserLevelData();
                        dataRecords[recordCounter].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                        dataRecords[recordCounter].ValidRecord = true;
                        dataRecords[recordCounter].StationName = stationName;
                        dataRecords[recordCounter].Ethnicity = ethnicity;

                        if (gender == "M")
                        {
                            dataRecords[recordCounter].Gender = 1;
                        }
                        if (gender == "F")
                        {
                            dataRecords[recordCounter].Gender = 2;
                        }

                        dataRecords[recordCounter].Age = age;
                        dataRecords[recordCounter].StationQH = stationQH;
                        dataRecords[recordCounter].TotalQHs = totalQHs;
                        dataRecords[recordCounter].DaysToStation = daysToStation;
                        dataRecords[recordCounter].PPMV = ppmValue;
                        dataRecords[recordCounter].TallyDaypartStandardID = tallyDayPartStandardID;
                        dataRecords[recordCounter].OutOfMetro = isOOM;
                        dataRecords[recordCounter].Competitor = isCompetitor;
                        #endregion


                    }


                }

                //now process the data
                dataRecords = Array.FindAll(dataRecords, x => x.ValidRecord);

                //move the file
                string fullProcessedFilePath = processedFolder + fileInfo.Name;
                Functions.FileCopy(fullFilePath, fullProcessedFilePath, true);

                //if we have records
                CMM.IACUserLevelData.RemoveData(nielsenCalendar.NielsenCalendarID);

                //let's process the data
                CMM.IACUserLevelData.ProcessRecords(dataRecords);

                return;
            }

            #endregion

        }


    }
}
