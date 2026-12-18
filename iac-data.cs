using CMM.TallyService;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office2019.Presentation;

using GrapeCity.DataVisualization.Chart;
using GrapeCity.Documents.DX;
using Microsoft.Graph.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class IACData
    {
        /*************************************************************************/
        public const int MasterTableID = 626;
        /*************************************************************************/

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 72; //same as PPM
        /*************************************************************************/

        /*************************************************************************/
        /* PUBLIC CONSTANTS FOR DATA TYPES
        /*************************************************************************/
        public const int IAC_DATA_TYPE_ORIGINAL = 1;
        public const int IAC_DATA_TYPE_NEW_DEMO = 2;
        public const int IAC_DATA_TYPE_RECONCILED = 3;
        /*************************************************************************/

        /*************************************************************************/
        /* DATABASE FIELDS
        /*************************************************************************/
        #region
        public int IACDataID = 0;
        public int NielsenCalendarID = 0;
        public int NielsenMarketID = 0;
        public int InternalNielsenStationID = 0;
        public string StationName = "";
        public int TallyDayPartStandardID = 0;
        public int Age = 0;

        public int Male_All_AQH_EstimateValue = 0;
        public int Male_All_AQH_DataType = 0;

        public int Male_Black_AQH_EstimateValue = 0;
        public int Male_Black_AQH_DataType = 0;

        public int Male_Hispanic_AQH_EstimateValue = 0;
        public int Male_Hispanic_AQH_DataType = 0;

        public int Male_Other_AQH_EstimateValue = 0;
        public int Male_Other_AQH_DataType = 0;

        public int Male_All_Persons_EstimateValue = 0;
        public int Male_All_Persons_DataType = 0;

        public int Male_Black_Persons_EstimateValue = 0;
        public int Male_Black_Persons_DataType = 0;

        public int Male_Hispanic_Persons_EstimateValue = 0;
        public int Male_Hispanic_Persons_DataType = 0;

        public int Male_Other_Persons_EstimateValue = 0;
        public int Male_Other_Persons_DataType = 0;

        public int Female_All_AQH_EstimateValue = 0;
        public int Female_All_AQH_DataType = 0;

        public int Female_Black_AQH_EstimateValue = 0;
        public int Female_Black_AQH_DataType = 0;

        public int Female_Hispanic_AQH_EstimateValue = 0;
        public int Female_Hispanic_AQH_DataType = 0;

        public int Female_Other_AQH_EstimateValue = 0;
        public int Female_Other_AQH_DataType = 0;

        public int Female_All_Persons_EstimateValue = 0;
        public int Female_All_Persons_DataType = 0;

        public int Female_Black_Persons_EstimateValue = 0;
        public int Female_Black_Persons_DataType = 0;

        public int Female_Hispanic_Persons_EstimateValue = 0;
        public int Female_Hispanic_Persons_DataType = 0;

        public int Female_Other_Persons_EstimateValue = 0;
        public int Female_Other_Persons_DataType = 0;


        public int ConvertedTallyDemoStandardID = 0;

        public int EstimateValue = 0;
        public int PreviousEstimateValue = 0;
        public int DataType = 0;


        //non DB fields
        public bool ValidRecord = false;
        public string TempEstimateValue = "";
        public int TallyEstimateDefinitionID = 0;
        public int TallyDemoStandardID = 0;

        #endregion

        public static IACData[] InitializeRecords(int numRecords)
        {
            IACData[] fileDataList = new IACData[numRecords];

            for (int counter = 0; counter < fileDataList.Length; counter++)
            {
                fileDataList[counter] = new IACData();
            }

            return fileDataList;
        }


        #region
        /*************************************************************************/
        public IACData(int iacDataID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IACData(int)";

            try
            {
                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-information");
                data.AddParam("@IACDataID", iacDataID);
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
                log.AddNote("IACDataID", iacDataID);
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
        public IACData()
        {

        }
        /*************************************************************************/
        #endregion

        #region
        /*************************************************************************/
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "IACData.LoadRecord(" + function + ")";

            try
            {

                this.IACDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACDataID", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID", localFunction));
                this.StationName = DatabaseConnect.DataRowField(row, "StationName", localFunction);
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.Age = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Age", localFunction));


                this.Male_All_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_All_AQH_EstimateValue", localFunction));
                this.Male_All_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_All_AQH_DataType", localFunction));
                
                this.Male_Black_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Black_AQH_EstimateValue", localFunction));
                this.Male_Black_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Black_AQH_DataType", localFunction));

                this.Male_Hispanic_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Hispanic_AQH_EstimateValue", localFunction));
                this.Male_Hispanic_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Hispanic_AQH_DataType", localFunction));

                this.Male_Other_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Other_AQH_EstimateValue", localFunction));
                this.Male_Other_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Other_AQH_DataType", localFunction));


                this.Male_All_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_All_Persons_EstimateValue", localFunction));
                this.Male_All_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_All_Persons_DataType", localFunction));

                this.Male_Black_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Black_Persons_EstimateValue", localFunction));
                this.Male_Black_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Black_Persons_DataType", localFunction));

                this.Male_Hispanic_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Hispanic_Persons_EstimateValue", localFunction));
                this.Male_Hispanic_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Hispanic_Persons_DataType", localFunction));

                this.Male_Other_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Other_Persons_EstimateValue", localFunction));
                this.Male_Other_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Male_Other_Persons_DataType", localFunction));


                this.Female_All_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_All_AQH_EstimateValue", localFunction));
                this.Female_All_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_All_AQH_DataType", localFunction));

                this.Female_Black_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Black_AQH_EstimateValue", localFunction));
                this.Female_Black_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Black_AQH_DataType", localFunction));

                this.Female_Hispanic_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Hispanic_AQH_EstimateValue", localFunction));
                this.Female_Hispanic_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Hispanic_AQH_DataType", localFunction));

                this.Female_Other_AQH_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Other_AQH_EstimateValue", localFunction));
                this.Female_Other_AQH_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Other_AQH_DataType", localFunction));


                this.Female_All_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_All_Persons_EstimateValue", localFunction));
                this.Female_All_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_All_Persons_DataType", localFunction));

                this.Female_Black_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Black_Persons_EstimateValue", localFunction));
                this.Female_Black_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Black_Persons_DataType", localFunction));

                this.Female_Hispanic_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Hispanic_Persons_EstimateValue", localFunction));
                this.Female_Hispanic_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Hispanic_Persons_DataType", localFunction));

                this.Female_Other_Persons_EstimateValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Other_Persons_EstimateValue", localFunction));
                this.Female_Other_Persons_DataType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Female_Other_Persons_DataType", localFunction));




            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        public static string GetData(int iacDataID, string fieldName)
        {
            string returnValue = Data.GetData(IACData.MasterTableID, fieldName, iacDataID);
            return returnValue;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACData.MasterTableID, fieldName, this.IACDataID, fieldValue, trackChanges);
        }
        public static string Update(int iacDataID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IACData record = new IACData(iacDataID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int nielsenStationID)
        {
        }        
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Add()
        {
            string localFunction = "IACData.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-add");
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                data.AddParam("@StationName", this.StationName);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@Age", this.Age);

                data.AddParam("@Male_All_AQH_DataType", this.Male_All_AQH_DataType);
                data.AddParam("@Male_All_AQH_EstimateValue", this.Male_All_AQH_EstimateValue);

                data.AddParam("@Male_Black_AQH_DataType", this.Male_Black_AQH_DataType);
                data.AddParam("@Male_Black_AQH_EstimateValue", this.Male_Black_AQH_EstimateValue);
               
                data.AddParam("@Male_Hispanic_AQH_DataType", this.Male_Hispanic_AQH_DataType);
                data.AddParam("@Male_Hispanic_AQH_EstimateValue", this.Male_Hispanic_AQH_EstimateValue);
                
                data.AddParam("@Male_Other_AQH_DataType", this.Male_Other_AQH_DataType);
                data.AddParam("@Male_Other_AQH_EstimateValue", this.Male_Other_AQH_EstimateValue);

                data.AddParam("@Male_All_Persons_DataType", this.Male_All_Persons_DataType);
                data.AddParam("@Male_All_Persons_EstimateValue", this.Male_All_Persons_EstimateValue);

                data.AddParam("@Male_Black_Persons_DataType", this.Male_Black_Persons_DataType);
                data.AddParam("@Male_Black_Persons_EstimateValue", this.Male_Black_Persons_EstimateValue);

                data.AddParam("@Male_Hispanic_Persons_DataType", this.Male_Hispanic_Persons_DataType);
                data.AddParam("@Male_Hispanic_Persons_EstimateValue", this.Male_Hispanic_Persons_EstimateValue);

                data.AddParam("@Male_Other_Persons_DataType", this.Male_Other_Persons_DataType);
                data.AddParam("@Male_Other_Persons_EstimateValue", this.Male_Other_Persons_EstimateValue);



                data.AddParam("@Female_All_AQH_DataType", this.Female_All_AQH_DataType);
                data.AddParam("@Female_All_AQH_EstimateValue", this.Female_All_AQH_EstimateValue);

                data.AddParam("@Female_Black_AQH_DataType", this.Female_Black_AQH_DataType);
                data.AddParam("@Female_Black_AQH_EstimateValue", this.Female_Black_AQH_EstimateValue);

                data.AddParam("@Female_Hispanic_AQH_DataType", this.Female_Hispanic_AQH_DataType);
                data.AddParam("@Female_Hispanic_AQH_EstimateValue", this.Female_Hispanic_AQH_EstimateValue);

                data.AddParam("@Female_Other_AQH_DataType", this.Female_Other_AQH_DataType);
                data.AddParam("@Female_Other_AQH_EstimateValue", this.Female_Other_AQH_EstimateValue);

                data.AddParam("@Female_All_Persons_DataType", this.Female_All_Persons_DataType);
                data.AddParam("@Female_All_Persons_EstimateValue", this.Female_All_Persons_EstimateValue);

                data.AddParam("@Female_Black_Persons_DataType", this.Female_Black_Persons_DataType);
                data.AddParam("@Female_Black_Persons_EstimateValue", this.Female_Black_Persons_EstimateValue);

                data.AddParam("@Female_Hispanic_Persons_DataType", this.Female_Hispanic_Persons_DataType);
                data.AddParam("@Female_Hispanic_Persons_EstimateValue", this.Female_Hispanic_Persons_EstimateValue);

                data.AddParam("@Female_Other_Persons_DataType", this.Female_Other_Persons_DataType);
                data.AddParam("@Female_Other_Persons_EstimateValue", this.Female_Other_Persons_EstimateValue);



                this.IACDataID = data.NewID(true);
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
        #endregion

     


        public static string CleanTempEstimateValue(string tempEstimateValue)
        {
            //remove carats
            tempEstimateValue = Functions.cmm_replace(tempEstimateValue, "^", "");

            return tempEstimateValue;
        }
        public static IACData[] ListByCalendarMarket(int nielsenCalendarID, int nielsenMarketID)
        {
            string localFunction = "IACData.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            IACData[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-list-by-calendar-market");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new IACData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new IACData();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static IACData[] ListByMarket(int nielsenMarketID)
        {
            string localFunction = "IACData.ListByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            IACData[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new IACData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new IACData();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static NielsenCalendar[] AvailableNielsenCalendarListByMarket(int nielsenMarketID)
        {
            string localFunction = "IACData.AvailableNielsenCalendarListByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenCalendar[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-calendar-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenCalendar();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static NielsenCalendar[] AvailableNielsenCalendarListByAllMarkets()
        {
            string localFunction = "IACData.AvailableNielsenCalendarListByAllMarkets()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenCalendar[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-calendar-list-by-all-markets");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenCalendar();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static NielsenStation[] NielsenStationListByMarketCalendar(int nielsenCalendarID , int nielsenMarketID)
        {
            string localFunction = "IACData.NielsenStationListByMarketCalendar()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-station-list-by-calendar-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static IACData Find(IACData[] iacDataList, int nielsenStationID, int gender, string ethnic, int age, int estimateID, int dayPartID)
        {
            IACData[] filteredList = Array.FindAll(iacDataList, x => x.InternalNielsenStationID == nielsenStationID);
            filteredList = Array.FindAll(filteredList, x => x.Age == age);
            filteredList = Array.FindAll(filteredList, x => x.TallyDayPartStandardID == dayPartID);

            if (filteredList.Length == 0)
            {
                IACData noData = new IACData();
                return noData;
            }

            if (filteredList.Length == 1)
            {
                
                
                return filteredList[0];
            }

            IACData tooMuchData = new IACData();
            return tooMuchData;

        }
        public int GetValue(int gender, string ethnic, int estimateID, ref int dataType)
        {
            int finalEstimateValue = 0;

            switch (gender)
            {
                case 1: //Male
                    #region                    
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Male_All_AQH_EstimateValue;
                                    dataType = this.Male_All_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Male_All_Persons_EstimateValue;
                                    dataType = this.Male_All_AQH_DataType;
                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Male_Black_AQH_EstimateValue;
                                    dataType = this.Male_Black_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Male_Black_Persons_EstimateValue;
                                    dataType = this.Male_Black_Persons_DataType;
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Male_Hispanic_AQH_EstimateValue;
                                    dataType = this.Male_Hispanic_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Male_Hispanic_Persons_EstimateValue;
                                    dataType = this.Male_Hispanic_Persons_DataType;
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Male_Other_AQH_EstimateValue;
                                    dataType = this.Male_Other_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Male_Other_Persons_EstimateValue;
                                    dataType = this.Male_Other_Persons_DataType;
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
                case 2: //Female
                    #region
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH Persons
                                    finalEstimateValue = this.Female_All_AQH_EstimateValue;
                                    dataType = this.Female_All_AQH_DataType;
                                    break;
                                case 8: //AVG DailyCume
                                    finalEstimateValue = this.Female_All_Persons_EstimateValue;
                                    dataType = this.Female_All_Persons_DataType;
                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Female_Black_AQH_EstimateValue;
                                    dataType = this.Female_Black_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Female_Black_Persons_EstimateValue;
                                    dataType = this.Female_Black_Persons_DataType;
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Female_Hispanic_AQH_EstimateValue;
                                    dataType = this.Female_Hispanic_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Female_Hispanic_Persons_EstimateValue;
                                    dataType = this.Female_Hispanic_Persons_DataType;
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    finalEstimateValue = this.Female_Other_AQH_EstimateValue;
                                    dataType = this.Female_Other_AQH_DataType;
                                    break;
                                case 8:
                                    finalEstimateValue = this.Female_Other_Persons_EstimateValue;
                                    dataType = this.Female_Other_Persons_DataType;
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
            }


            return finalEstimateValue;
        }
        public string GetEstimateFieldName(int gender, string ethnic, int estimateID, bool isPreviousData)
        {
            string fieldName = "";

            switch (gender)
            {
                case 1: //Male
                    #region                    
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_All_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_All_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_All_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_All_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Black_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Black_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Black_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Black_Persons_PreviousEstimateValu";
                                    }
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Hispanic_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Hispanic_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Hispanic_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Hispanic_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Other_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Other_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Male_Other_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Male_Other_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
                case 2: //Female
                    #region
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_All_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_All_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_All_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_All_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Black_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Black_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Black_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Black_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Hispanic_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Hispanic_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Hispanic_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Hispanic_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Other_AQH_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Other_AQH_PreviousEstimateValue";
                                    }
                                    break;
                                case 8:
                                    if (!isPreviousData)
                                    {
                                        fieldName = "Female_Other_Persons_EstimateValue";
                                    }
                                    else
                                    {
                                        fieldName = "Female_Other_Persons_PreviousEstimateValue";
                                    }
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
            }


            return fieldName;
        }
        public string GetDataTypeFieldName(int gender, string ethnic, int estimateID, bool isPreviousData)
        {
            string fieldName = "";

            switch (gender)
            {
                case 1: //Male
                    #region                    
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Male_All_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Male_All_Persons_DataType";

                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Male_Black_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Male_Black_Persons_DataType";
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Male_Hispanic_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Male_Hispanic_Persons_DataType";
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Male_Other_AQH_DataType";                                    
                                    break;
                                case 8:
                                    fieldName = "Male_Other_Persons_DataType";
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
                case 2: //Female
                    #region
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Female_All_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Female_All_Persons_DataType";
                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Female_Black_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Female_Black_Persons_DataType";
                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Female_Hispanic_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Female_Hispanic_Persons_DataType";
                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    fieldName = "Female_Other_AQH_DataType";
                                    break;
                                case 8:
                                    fieldName = "Female_Other_Persons_DataType";
                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
            }


            return fieldName;
        }
        public void SetValue(int estimateValue, int gender, string ethnic, int estimateID)
        {
            switch (gender)
            {
                case 1: //Male
                    #region                    
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Male_All_AQH_EstimateValue = estimateValue;
                                    break;
                                case 8:
                                    this.Male_All_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Male_Black_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Male_Black_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Male_Hispanic_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Male_Hispanic_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Male_Other_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Male_Other_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
                case 2: //Female
                    #region
                    switch (ethnic)
                    {
                        case "A":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Female_All_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Female_All_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "B":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Female_Black_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Female_Black_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "H":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Female_Hispanic_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Female_Hispanic_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                        case "O":
                            switch (estimateID)
                            {
                                case 2: //AQH
                                    this.Female_Other_AQH_EstimateValue = estimateValue;

                                    break;
                                case 8:
                                    this.Female_Other_Persons_EstimateValue = estimateValue;

                                    break;
                            }
                            break;
                    }
                    #endregion
                    break;
            }


        }

       
        //****************************************************************************
        // REMOVE DATA
        //****************************************************************************
        #region
        public static void RemoveOldData()
        {

            int numMonthsToKeep = CMM.Functions.cmm_cint(GlobalSettings.GetValue(470));

            //10.19.25 - We need to remove old data

            //get the current calendar
            CMM.NielsenCalendar currentCalendar = CMM.NielsenCalendar.GetCurrentNielsenCalendar();
            string currentWeekEndData = CMM.Functions.cmm_date(currentCalendar.WeekEndDate);


            //get a list of all the calendars
            CMM.NielsenCalendar[] nielsenCalendarList = GetAllAvailableCalendars();

            for (int calendarCounter = 0; calendarCounter < nielsenCalendarList.Length; calendarCounter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[calendarCounter];
                nielsenCalendar.ValidRecord = true;

                //let's see if we have weekly data, and if so, only keep the current months data
                if (nielsenCalendar.BookWeek != 99)
                {
                    //if we don't have the current month, then we want to remove this calendar
                    if (nielsenCalendar.BookMonth != currentCalendar.BookMonth)
                    {
                        nielsenCalendar.ValidRecord = false;

                    }
                }

                //now only look at full books
                if (nielsenCalendar.BookWeek == 99)
                {
                    string weekEndData = CMM.Functions.cmm_date(nielsenCalendar.WeekEndDate);

                    int dayDiff = Functions.cmm_dateDiff(currentWeekEndData, weekEndData, "month");

                    if (dayDiff >= numMonthsToKeep)
                    {
                        nielsenCalendar.ValidRecord = false;
                    }

                }
            }


            //remove the bad records
            nielsenCalendarList = Array.FindAll(nielsenCalendarList, x => x.ValidRecord == false);

            //now remove the data for that calendar
            for (int counter = 0; counter < nielsenCalendarList.Length; counter++)
            {
                CMM.NielsenCalendar nielsenCalendar = nielsenCalendarList[counter];

                //get how many blocks of data we want to process
                int numLoops = Functions.cmm_cint(Functions.cmm_divide(nielsenCalendar.NumRecords, 100000));
                numLoops++;

                for (int loopCounter = 1; loopCounter <= numLoops; loopCounter++)
                {
                    //remove data
                    RemoveDataByCalendar(nielsenCalendar.NielsenCalendarID);
                }
            }
        }

        public static void RemoveDataByCalendar(int nielsenCalendarID)
        {
            string localFunction = "IACData.RemoveDataByCalendar()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-remove-data-by-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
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
        public static NielsenCalendar[] GetAllAvailableCalendars()
        {
            //this will get a list of all calendars that are avaialable 
            //in the IAC Data
            //10.19.25

            string localFunction = "IACData.GetAllAvailableCalendars()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenCalendar[] list = null;

            try
            {

                data.StoredProcedure = "IACData_Process";
                data.AddParam("@Type", "iac-data-calendar-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenCalendar[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenCalendar();
                    list[rowCounter].LoadRecord(row, localFunction);
                    list[rowCounter].NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", localFunction));
                    rowCounter++;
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
        //****************************************************************************

        public class ReadFiles
        {
            //****************************************************************************
            // BEGIN THE WHOLE PROCESS
            //****************************************************************************            
            #region
            public static void ProcessFiles(CMM.CriticalMassMediaApp cmmProcessingApp = null, bool demoTest = false)
            {
                #region
                if (cmmProcessingApp == null)
                {
                    cmmProcessingApp = new CriticalMassMediaApp(CMM.IACData.CriticalMassMediaAppID);
                    cmmProcessingApp.UpdateLastAccessed();
                    cmmProcessingApp.TagStartingProcess();

                    //if we don't allow processing then abort
                    if (!cmmProcessingApp.AllowProcessing())
                    {
                        cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                        cmmProcessingApp.UpdateProcessingLog();
                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                        return;
                    }
                }
                #endregion

                ProcessOriginalFormatFiles(cmmProcessingApp, demoTest);
                ProcessNewDemoFormatFiles(cmmProcessingApp, demoTest);
                CMM.IACUserLevelData.RunProcesses(); //10.27.25


                //****************************************************************************
                // clean up folders - 7.8.26
                //****************************************************************************
                CleanUpFolders();

                //****************************************************************************
                //let's see if we want to do iAC Mashup - Auto Report  - 7.8.26
                //****************************************************************************
                CMM.IACMashup.CheckAutoBuild();

                //****************************************************************************
                // Finish Up
                //****************************************************************************
                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.UpdateProcessingLog(true, true);

            }
            #endregion

            //****************************************************************************
            // GET FOLDERS
            //****************************************************************************
            #region
            public static string GetDropFolderOriginalVersion()
            {
                // Process the list of files found in the directory. 
                string iacDropFolderPath = GlobalSettings.GetValue(120);
                return iacDropFolderPath;
            }
            public static string GetDropFolderNewDemos()
            {
                // Process the list of files found in the directory. 
                string iacDropFolderPath = GlobalSettings.GetValue(439);
                return iacDropFolderPath;
            }
            public static string GetInProcessFolder()
            {
                // Process the list of files found in the directory. 
                string iacInProcessFolder = Globals.PPMDataPathNewVersion();
                iacInProcessFolder += "_In_Process\\";
                Functions.DirectoryCreate(iacInProcessFolder);

                return iacInProcessFolder;
            }
            public static string GetProcessedFolder()
            {
                // Process the list of files found in the directory. 
                string iacProcessedFolder = Globals.PPMDataPathNewVersion();
                iacProcessedFolder += "_Processed\\";
                Functions.DirectoryCreate(iacProcessedFolder);

                return iacProcessedFolder;
            }
            public static string GetBadFilesFolder()
            {
                // Process the list of files found in the directory. 
                string iacBadFilesFolder = Globals.PPMDataPathNewVersion();
                iacBadFilesFolder += "_BadFiles\\";
                Functions.DirectoryCreate(iacBadFilesFolder);

                return iacBadFilesFolder;
            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // ORIGINAL FORMAT FOLDERS
            //****************************************************************************
            #region
            public static void ProcessOriginalFormatFiles(CMM.CriticalMassMediaApp cmmProcessingApp, bool testing)
            {
                string localFunction = "IACData.FileListOriginalFormat";
                string dropFolder = GetDropFolderOriginalVersion();
                string inProcessFolder = GetInProcessFolder();
                string processedFolder = GetProcessedFolder();
                int fileProcessingCounter = 0;

                try
                {
                    string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");

                    //****************************************************************************
                    //If there are no logs
                    //****************************************************************************
                    if (fileEntries.Length == 0)
                    {
                        cmmProcessingApp.CurrentProcessingMessage = "New Version - Original Format | No Files To Process";
                        cmmProcessingApp.UpdateProcessingLog(false, true);
                        return;
                    }

                    //****************************************************************************
                    //If Tghere are logs
                    //****************************************************************************
                    cmmProcessingApp.CurrentProcessingMessage = "New Version - Original Format | Process " + fileEntries.Length + " Reports";
                    cmmProcessingApp.UpdateProcessingLog(false, true);

                    //****************************************************************************
                    //Run the reports
                    //****************************************************************************
                    foreach (string fileName in fileEntries)
                    {
                        bool processFile = true;

                        //****************************************************************************
                        //Log Tracker
                        //****************************************************************************
                        fileProcessingCounter++;

                        //****************************************************************************
                        //if the file exists
                        //****************************************************************************
                        if (Functions.FileExists(fileName))
                        {
                            FileInfo fileInfo = new FileInfo(fileName);

                            //****************************************************************************
                            //as long as we dont' have a ~ to start (usually means temp file
                            //****************************************************************************
                            string checkFileName = fileInfo.Name;
                            if ((Functions.cmm_left(checkFileName, 1) == "~") || (Functions.cmm_left(checkFileName, 2) == "~$"))
                            {
                                processFile = false;
                            }
                            
                            if (processFile)
                            {
                                //****************************************************************************
                                //Log Tracker
                                //****************************************************************************
                                cmmProcessingApp.CurrentProcessingMessage = "-----Original Format | File " + fileProcessingCounter + " of " + fileEntries.Length + " | " + fileInfo.Name;
                                cmmProcessingApp.UpdateProcessingLog(false, true);

                                //****************************************************************************
                                //let's move the file
                                //****************************************************************************
                                string inProcessFullPath = inProcessFolder + fileInfo.Name;
                                Functions.FileCopy(fileName, inProcessFullPath, true);

                                //****************************************************************************
                                //now let's process the file

                                //****************************************************************************
                                int nielsenMarketID = 0;
                                bool processSuccessfull = ProcessOriginalFormatFile(inProcessFullPath, ref nielsenMarketID, testing);

                                //****************************************************************************
                                //if it was successful then move the file
                                //****************************************************************************
                                if (processSuccessfull)
                                {
                                    string fullProcessedFolderPath = processedFolder + nielsenMarketID + "\\";
                                    Functions.DirectoryCreate(fullProcessedFolderPath);

                                    fullProcessedFolderPath += fileInfo.Name;
                                    Functions.FileCopy(inProcessFullPath, fullProcessedFolderPath, true);

                                    cmmProcessingApp.CurrentProcessingMessage = "-----Original Format | Success | " + fileInfo.Name;
                                    cmmProcessingApp.UpdateProcessingLog(false, true);
                                }
                                else
                                {
                                    cmmProcessingApp.CurrentProcessingMessage = "-----Original Format | Failed | " + fileInfo.Name;
                                    cmmProcessingApp.UpdateProcessingLog(false, true);

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }

            }
            public static bool ProcessOriginalFormatFile(string fullFilePath, ref int nielsenMarketID, bool testing)
            {
                //****************************************************************************
                //SetupVarialbes
                //****************************************************************************
                #region
                string badFileMessage = "";

                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.IAC);

                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.ListByPPM();
                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.IACDemoList();
                IACData[] fileIACData = IACData.InitializeRecords(200000);
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();

                int estimateRow = -1;
                int estimateColumn = -1;
                int demoRow = -1;
                int startDemoColumn = -1;
                int outletColumn = -1;
                int fileDataIndex = -1;
                int maxColumns = 0;
                int dataRowStart = 0;
                string currentStation = "";

                #endregion

                try
                {
                    //****************************************************************************
                    //open up the file
                    //****************************************************************************
                    #region
                    CMMExcel cmmExcel = new CMM.CMMExcel();
                    cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);
                    #endregion

                    //****************************************************************************
                    //Do some error checking on the tabs
                    //****************************************************************************
                    #region
                    //make sure we have 3 tabs
                    if (cmmExcel.CMMWorkbook.Worksheets.Count != 3)
                    {
                        badFileMessage = "There aren't three tabs in this file";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }

                    //make sure we have a Target Summary file
                    if (Functions.UpperCase(cmmExcel.CMMWorkbook.Worksheets[2].Name) != "TARGET SUMMARY")
                    {
                        badFileMessage = "There is no TAB with the name <strong>Target Summary</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion
                    //****************************************************************************

                    //****************************************************************************
                    //set the current worksheet to #3 (2 on 0 index) - Target Summary
                    //****************************************************************************
                    cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[2];

                    //****************************************************************************
                    //let's try and figure out what market
                    //****************************************************************************
                    #region
                    string marketName = cmmExcel.GetCellData(3, 1);
                    CMM.Market cmmMarket = CMM.Market.Find(marketName);
                    nielsenMarketID = cmmMarket.NielsenMarketID;
                    if (cmmMarket.MarketID == 0)
                    {
                        badFileMessage = "Can't find CMM Market: <strong>" + marketName + "</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //let's get book (Nielsen Calendar)
                    //****************************************************************************
                    #region
                    string bookName = cmmExcel.GetCellData(4, 1);
                    CMM.NielsenCalendar nielsenCalendar = GetNielsenCalendar(bookName);
                    if (nielsenCalendar.NielsenCalendarID == 0)
                    {
                        badFileMessage = "Can't find Nielsen Calendar: <strong>" + bookName + "</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //let's get the Day Part
                    //****************************************************************************
                    #region
                    string dayPartName = cmmExcel.GetCellData(6, 1);
                    CMM.TallyDayPartStandard dayPart = CMM.TallyDayPartStandard.FindByPPMName(dayPartList, dayPartName);
                    if (dayPart.TallyDayPartStandardID == 0)
                    {
                        badFileMessage = "Can't find Day Part: <strong>" + dayPartName + "</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //let's find the ESTIMATE row (this is the header)
                    //****************************************************************************
                    #region
                    for (int rowCounter = 0; rowCounter < cmmExcel.CMMCurrentWorksheet.RowCount; rowCounter++)
                    {
                        for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
                        {
                            string cellData = cmmExcel.GetCellData(rowCounter, columnCounter);
                            if (cellData == "Estimate")
                            {
                                estimateRow = rowCounter;
                                estimateColumn = columnCounter;
                                break;
                            }
                        }
                        
                    }

                    if ((estimateRow < 0) || (estimateColumn < 0))
                    {
                        badFileMessage = "Can't find ESTIMATE Field";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //let's find the OUTLET COLUMN row (this is the header)
                    //****************************************************************************
                    #region
                    for (int rowCounter = 0; rowCounter < cmmExcel.CMMCurrentWorksheet.RowCount; rowCounter++)
                    {
                        for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
                        {
                            string cellData = cmmExcel.GetCellData(rowCounter, columnCounter);
                            if (cellData == "Outlet")
                            {
                                outletColumn = columnCounter;
                                break;
                            }
                        }

                    }
                    #endregion

                    //****************************************************************************
                    //let's get the demo row (1 after estimate)
                    //****************************************************************************
                    demoRow = estimateRow + 1;
                    startDemoColumn = estimateColumn + 1;
                    maxColumns = cmmExcel.CMMCurrentWorksheet.ColumnCount;
                    dataRowStart = estimateRow + 2;

                    //****************************************************************************
                    //loop through the data
                    //****************************************************************************
                    for (int rowIndex = (demoRow + 1); rowIndex < cmmExcel.CMMCurrentWorksheet.RowCount; rowIndex++)
                    {
                        //****************************************************************************
                        //Get the STATION NAME from the sheet
                        //****************************************************************************
                        #region
                        string stationName = cmmExcel.GetCellData(rowIndex, outletColumn);
                        if ((stationName == "Analysis Total") || (stationName == "Market Total"))
                        {
                            break;
                        }
                        if (string.IsNullOrEmpty(stationName))
                        {
                            stationName = currentStation;
                        }
                        
                        #endregion

                        //****************************************************************************
                        //find the Nielsen Station
                        //****************************************************************************
                        CMM.NielsenStation nielsenStation = CMM.NielsenStation.Find(nielsenStationList, stationName);

                        //****************************************************************************
                        //get estimate definition name
                        //ERROR if doesn't exists
                        //****************************************************************************
                        #region
                        string estimateName = cmmExcel.GetCellData(rowIndex, estimateColumn);
                        CMM.TallyEstimateDefinition tallyEstimateDefinition = CMM.TallyEstimateDefinition.FindByPPMName(estimateList, estimateName);
                        if (tallyEstimateDefinition.TallyEstimateDefinitionID == 0)
                        {
                            string badMessage = "Estimate Definition: " + estimateName + " - Not Found";
                            MoveBadFile(fullFilePath, badMessage);
                            break;
                        }
                        #endregion

                        //****************************************************************************
                        //Loop through each column
                        //****************************************************************************
                        for (int columnIndex = startDemoColumn; columnIndex < maxColumns; columnIndex++)
                        {
                            //****************************************************************************
                            //let's try and get the demo name
                            //when we don't have one, we have reached the last column
                            //if we have a bad one then we want to error out
                            //****************************************************************************
                            #region
                            string demoName = cmmExcel.GetCellData(demoRow, columnIndex);                            
                            //if we no longer have a demo name
                            if (string.IsNullOrEmpty(demoName))
                            {
                                break;
                            }

                            //make sure we have an ID
                            CMM.TallyDemoStandard tallyDemo = CMM.TallyDemoStandard.FindByPPMName(demoList, demoName);
                            if (tallyDemo.TallyDemoStandardID == 0)
                            {
                                string badMessage = "Demo: " + demoName + " - Not Found";
                                MoveBadFile(fullFilePath, badMessage);
                                break;
                            }
                            #endregion

                            //****************************************************************************
                            //let's get the estimate value, and clean it of any special characters
                            //****************************************************************************
                            string tempEstimateValue = cmmExcel.GetCellData(rowIndex, columnIndex);
                            tempEstimateValue = IACData.CleanTempEstimateValue(tempEstimateValue);

                            //****************************************************************************
                            //Let's setup a data array record, and fill it with data
                            //****************************************************************************
                            #region
                            fileDataIndex++;
                            fileIACData[fileDataIndex] = new IACData();
                            fileIACData[fileDataIndex].ValidRecord = true;
                            fileIACData[fileDataIndex].TallyEstimateDefinitionID = tallyEstimateDefinition.TallyEstimateDefinitionID;
                            fileIACData[fileDataIndex].TallyDayPartStandardID = dayPart.TallyDayPartStandardID;
                            fileIACData[fileDataIndex].TallyDemoStandardID = tallyDemo.TallyDemoStandardID;
                            fileIACData[fileDataIndex].StationName = stationName;
                            fileIACData[fileDataIndex].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                            fileIACData[fileDataIndex].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                            fileIACData[fileDataIndex].NielsenMarketID = cmmMarket.NielsenMarketID;
                            fileIACData[fileDataIndex].TempEstimateValue = tempEstimateValue;
                            #endregion

                        }

                        //****************************************************************************
                        //track the current station since the station is only shown every other row
                        //****************************************************************************
                        currentStation = stationName;
                    }

                    //****************************************************************************
                    //we have all the data, let's filter out the good records
                    //****************************************************************************
                    fileIACData = Array.FindAll(fileIACData, x => x.ValidRecord);

                    //****************************************************************************
                    //We have all the data, let's process it
                    //****************************************************************************
                    ProcessOriginalData(fileIACData, nielsenCalendar, cmmMarket);
                    
                }
                catch (Exception ex)
                {
                    badFileMessage = "Somethign Went Wrong: <strong>" + ex.Message + "</strong>";
                    MoveBadFile(fullFilePath, badFileMessage);
                    return false;
                }
                return true;
            }
            public static void ProcessOriginalData(IACData[] fileIACData, CMM.NielsenCalendar dataNielsenCalendar, CMM.Market cmmMarket)
            {
                //****************************************************************************
                //Set Up Variables
                //****************************************************************************
                #region
                CMM.NielsenCalendar previousNielsenCalendar = null;
                IACData[] previousCalendarDataList = null;
                #endregion

                //****************************************************************************
                //load the Nielsen Station list, initialize and find only the stations
                //that are in this report
                //****************************************************************************
                #region
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                nielsenStationList = CMM.NielsenStation.SetValidRecordStatus(nielsenStationList, false);

                //****************************************************************************
                //mark all the valid stations
                //****************************************************************************
                for (int counter = 0; counter < nielsenStationList.Length; counter++)
                {
                    CMM.NielsenStation nielsenStation = nielsenStationList[counter];
                    for (int dataCounter = 0; dataCounter < fileIACData.Length; dataCounter++)
                    {
                        IACData fileData = fileIACData[dataCounter];
                        if ((fileData.InternalNielsenStationID == nielsenStation.InternalNielsenStationID) && (fileData.InternalNielsenStationID > 0))
                        {
                            nielsenStation.ValidRecord = true;
                            break;
                        }
                    }
                }
                nielsenStationList = Array.FindAll(nielsenStationList, x => x.ValidRecord);
                #endregion

                //****************************************************************************
                //mark all the Standard Demos
                //****************************************************************************
                #region
                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.IACDemoList();
                demoList = CMM.TallyDemoStandard.SetValidRecordStatus(demoList, false);

                for (int counter = 0; counter < demoList.Length; counter++)
                {
                    CMM.TallyDemoStandard tallyDemo = demoList[counter];
                    for (int dataCounter = 0; dataCounter < fileIACData.Length; dataCounter++)
                    {
                        IACData fileData = fileIACData[dataCounter];
                        if (fileData.TallyDemoStandardID == tallyDemo.TallyDemoStandardID)                            
                        {
                            tallyDemo.ValidRecord = true;
                            break;
                        }
                    }
                }
                demoList = Array.FindAll(demoList, x => x.ValidRecord);
                #endregion

                //****************************************************************************
                //mark all the Standard Dayparts
                //****************************************************************************
                #region
                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.IAC);
                dayPartList = CMM.TallyDayPartStandard.SetValidRecordStatus(dayPartList, false);

                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard tallyDayPart = dayPartList[counter];
                    for (int dataCounter = 0; dataCounter < fileIACData.Length; dataCounter++)
                    {
                        IACData fileData = fileIACData[dataCounter];
                        if (fileData.TallyDayPartStandardID == tallyDayPart.TallyDayPartStandardID)
                        {
                            tallyDayPart.ValidRecord = true;
                            break;
                        }
                    }
                }
                dayPartList = Array.FindAll(dayPartList, x => x.ValidRecord);
                #endregion

                //****************************************************************************
                //mark all the Valid Estimate Definitions
                //****************************************************************************
                #region
                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                estimateList = CMM.TallyEstimateDefinition.SetValidRecordStatus(estimateList, false);

                for (int counter = 0; counter < estimateList.Length; counter++)
                {
                    CMM.TallyEstimateDefinition tallyEstimateDefinition = estimateList[counter];
                    for (int dataCounter = 0; dataCounter < fileIACData.Length; dataCounter++)
                    {
                        IACData fileData = fileIACData[dataCounter];
                        if (fileData.TallyEstimateDefinitionID == tallyEstimateDefinition.TallyEstimateDefinitionID)
                        {
                            tallyEstimateDefinition.ValidRecord = true;
                            break;
                        }
                    }
                }
                estimateList = Array.FindAll(estimateList, x => x.ValidRecord);
                #endregion

                //****************************************************************************
                //Let's figure out the last nielsen book and let's load the data
                //****************************************************************************
                previousNielsenCalendar = NielsenCalendar.GetPreviousCalendar(dataNielsenCalendar);
                previousCalendarDataList = IACData.ListByCalendarMarket(previousNielsenCalendar.NielsenCalendarID, cmmMarket.NielsenMarketID);

                //****************************************************************************
                //let's create the total number of Final IAC Data records
                //(# Dayparts) * (# Calendars) * (# Stations) * (# Demos)
                //****************************************************************************
                #region
                int totalFinalGroups = dayPartList.Length * nielsenStationList.Length * (100 - 11);

                //let's build those final groups
                IACData[] finalDataList = new IACData[totalFinalGroups];
                int finalDataIndex = -1;

                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    finalDataList[counter] = new IACData();
                    finalDataList[counter].ValidRecord = false;
                }
                #endregion

                finalDataIndex = -1;
                for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                {
                    CMM.TallyDayPartStandard tallyDayPart = dayPartList[dayPartCounter];

                    for (int ageCounter = 11; ageCounter <= 75; ageCounter++)
                    {
                        for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                        {
                            NielsenStation nielsenStation = nielsenStationList[stationCounter];

                            //now let's build it
                            finalDataIndex++;
                            finalDataList[finalDataIndex] = new IACData();
                            IACData iacData = finalDataList[finalDataIndex];
                            iacData.InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                            iacData.StationName = nielsenStation.NielsenStationName;

                            iacData.NielsenMarketID = cmmMarket.NielsenMarketID;
                            iacData.NielsenCalendarID = dataNielsenCalendar.NielsenCalendarID;
                            iacData.TallyDayPartStandardID = tallyDayPart.TallyDayPartStandardID;
                            iacData.Age = ageCounter;
                            
                            iacData.Female_All_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_All_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Black_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Black_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Hispanic_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Hispanic_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Other_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Female_Other_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;

                            iacData.Male_All_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_All_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Black_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Black_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Hispanic_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Hispanic_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Other_AQH_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;
                            iacData.Male_Other_Persons_DataType = IACData.IAC_DATA_TYPE_ORIGINAL;

                            iacData.ValidRecord = true;
                        }

                    }
                }
                //just in case....remove any invalid records
                finalDataList = Array.FindAll(finalDataList, x => x.ValidRecord);


                //loop through all the records and try and find the data
                for (int counter = 0; counter < finalDataList.Length; counter++)
                {
                    IACData finalIACData = finalDataList[counter];

                    if (Functions.GetModValue(counter, 100) == 0)
                    {
                        Console.WriteLine("Data: " + counter + " of " + finalDataList.Length);
                    }

                    for (int genderCounter = 1; genderCounter <= 2; genderCounter++)
                    {
                        int gender = genderCounter;

                        for (int ethnicCounter = 1; ethnicCounter <= 4; ethnicCounter++)
                        {
                            string ethnicValue = "";
                            switch (ethnicCounter)
                            {
                                case 1:
                                    ethnicValue = "A";
                                    break;
                                case 2:
                                    ethnicValue = "B";
                                    break;
                                case 3:
                                    ethnicValue = "H";
                                    break;
                                case 4:
                                    ethnicValue = "O";
                                    break;
                            }

                            for (int estimateCounter = 0; estimateCounter < estimateList.Length; estimateCounter++)
                            {
                                CMM.TallyEstimateDefinition tallyEstimateDefinition = estimateList[estimateCounter];


                                //let's try and get the data
                                int finalEstimateValue = GetFinalEstimateValue(fileIACData, demoList, finalIACData.TallyDemoStandardID, finalIACData.TallyDayPartStandardID, tallyEstimateDefinition.TallyEstimateDefinitionID, finalIACData.InternalNielsenStationID, ethnicValue, gender, finalIACData.Age);
                                

                                finalIACData.SetValue(finalEstimateValue, gender, ethnicValue, tallyEstimateDefinition.TallyEstimateDefinitionID);

                            }

                        }
                    }

                }


                //some variables for the very end tracker
                int nielsenCalenderID = 0;
                int nielsenMarketID = 0;
                int tallyDayPartStandardID = 0;

                //now let's add the data
                for (int dataCounter = 0; dataCounter < finalDataList.Length; dataCounter++)
                {
                    IACData iacData = finalDataList[dataCounter];

                    if (Functions.GetModValue(dataCounter, 1000) == 0)
                    {
                        Console.WriteLine("Adding Data: " + dataCounter + " of " + finalDataList.Length);
                    }
                   iacData.Add();

                    if (dataCounter == 0)
                    {
                        nielsenCalenderID = iacData.NielsenCalendarID;
                        nielsenMarketID = iacData.NielsenMarketID;
                        tallyDayPartStandardID = iacData.TallyDayPartStandardID;
                    }
                }

                CMM.IACMarketDataTracker[] trackerList = CMM.IACMarketDataTracker.List();
                CMM.IACMarketDataTracker currentTracker = CMM.IACMarketDataTracker.FindByMarketDaypart(trackerList, nielsenMarketID, tallyDayPartStandardID, nielsenCalenderID);
                currentTracker.Update("OriginalFormatProcessed", true);

            }
            public static int GetFinalEstimateValue(CMM.IACData[] fileDataList, CMM.TallyDemoStandard[] demoList, int tallyDemoStandardID, int tallyDayPartStandardID, int tallyEstimateDefinitionID, int internalNielsenStationID, string ethnicValue, int gender, int age)
            {
                //create filtered data
                IACData[] filteredDataList = Array.FindAll(fileDataList, x => x.NielsenCalendarID > 0);
                filteredDataList = Array.FindAll(filteredDataList, x => x.InternalNielsenStationID == internalNielsenStationID);
                filteredDataList = Array.FindAll(filteredDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                filteredDataList = Array.FindAll(filteredDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinitionID);

                //this get the tallyDemo of the current record, so we can filter out the rest of the demos
                TallyDemoStandard currentDemoStandard = CMM.TallyDemoStandard.Find(demoList, tallyDemoStandardID);

                TallyDemoStandard[] filteredDemoList = Array.FindAll(demoList, x => x.TallyDemoStandardID > 0);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACEthnic == ethnicValue);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACGender == gender);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge != x.IACHighAge);

                int oldYear = age;
                int youngYear = oldYear-1;
                string youngEstimateValue = "";
                string oldEstimateValue = "";

                
                TallyDemoStandard findYoungDemo = FindDemo(filteredDemoList, 6, youngYear);
                TallyDemoStandard findOldDemo = FindDemo(filteredDemoList, 6, oldYear);

                //if we don't havea  demo for either one
                if ((findYoungDemo.TallyDemoStandardID == 0) || (findOldDemo.TallyDemoStandardID == 0))
                {
                    return -1;
                }

                IACData[] filteredAgeData = null;

                filteredAgeData = Array.FindAll(filteredDataList, x => x.TallyDemoStandardID == findYoungDemo.TallyDemoStandardID);
                if (filteredAgeData.Length == 1)
                {
                    if (!Functions.cmm_isNumeric(filteredAgeData[0].TempEstimateValue))
                    {
                        return -1;
                    }

                    youngEstimateValue = filteredAgeData[0].TempEstimateValue;

                }

                if (findOldDemo.TallyDemoStandardID > 0)
                {

                    filteredAgeData = Array.FindAll(filteredDataList, x => x.TallyDemoStandardID == findOldDemo.TallyDemoStandardID);

                    if (filteredAgeData.Length == 1)
                    {
                        if (!Functions.cmm_isNumeric(filteredAgeData[0].TempEstimateValue))
                        {
                            return -1;
                        }

                        oldEstimateValue = filteredAgeData[0].TempEstimateValue;
                    }
                }

                if ((!string.IsNullOrEmpty(youngEstimateValue) && !string.IsNullOrEmpty(oldEstimateValue)))
                {
                    int youngFinalEstimate = Functions.cmm_cint(youngEstimateValue);
                    int oldFinalEstimate = Functions.cmm_cint(oldEstimateValue);

                    int finalEstimateValue = oldFinalEstimate - youngFinalEstimate;

                    return finalEstimateValue;
                }


                return 0;
            }
            public static int GetPreviousFinalEstimateValue(CMM.IACData[] fileDataList, CMM.TallyDemoStandard[] demoList, int tallyDemoStandardID, int tallyDayPartStandardID, int tallyEstimateDefinitionID, int internalNielsenStationID, string ethnic, int gender, int age)
            {
                int finalEstimateValue = 0;

                //create filtered data
                IACData[] filteredDataList = Array.FindAll(fileDataList, x => x.NielsenCalendarID > 0);
                filteredDataList = Array.FindAll(filteredDataList, x => x.InternalNielsenStationID == internalNielsenStationID);
                filteredDataList = Array.FindAll(filteredDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
                filteredDataList = Array.FindAll(filteredDataList, x => x.Age == age);

                //this get the tallyDemo of the current record, so we can filter out the rest of the demos
                TallyDemoStandard currentDemoStandard = CMM.TallyDemoStandard.Find(demoList, tallyDemoStandardID);

                TallyDemoStandard[] filteredDemoList = Array.FindAll(demoList, x => x.TallyDemoStandardID > 0);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACEthnic == ethnic);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACGender == gender);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge != x.IACHighAge);

                
                if (filteredDataList.Length == 1)
                {
                    int dataType = 0;
                    finalEstimateValue = filteredDataList[0].GetValue(gender, ethnic, tallyEstimateDefinitionID, ref dataType);
                }
                //return the value
                return finalEstimateValue;

            }
            public static TallyDemoStandard FindDemo(TallyDemoStandard[] demoList, int lowAge, int highAge)
            {
                CMM.TallyDemoStandard findDemo = new TallyDemoStandard();

                for (int counter = 0; counter < demoList.Length; counter++)
                {
                    CMM.TallyDemoStandard tallyDemo = demoList[counter];

                    if ((tallyDemo.IACLowAge == lowAge) && (tallyDemo.IACHighAge==highAge))
                    {
                        return tallyDemo;
                    }
                }

                //we didn't find it
                return findDemo;
            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // NEW DOM FORMAT FOLDERS
            //****************************************************************************
            #region
            public static void ProcessNewDemoFormatFiles(CMM.CriticalMassMediaApp cmmProcessingApp, bool testing)
            {
                string localFunction = "IACData.FileListNewDemoFormat";
                string dropFolder = GetDropFolderNewDemos();
                string inProcessFolder = GetInProcessFolder();
                string processedFolder = GetProcessedFolder();
                int fileProcessingCounter = 0;


                try
                {
                    string[] fileEntries = Directory.GetFiles(dropFolder, "*.xlsx");


                    //****************************************************************************
                    //if no files to process
                    //****************************************************************************
                    if (fileEntries.Length == 0)
                    {
                        cmmProcessingApp.CurrentProcessingMessage = "New Version - New Format | No Files To Process";
                        cmmProcessingApp.UpdateProcessingLog(false, true);
                        return;
                    }

                    //****************************************************************************
                    //if there are files to process
                    //****************************************************************************
                    cmmProcessingApp.CurrentProcessingMessage = "New Version - New Format | Process " + fileEntries.Length + " Reports";
                    cmmProcessingApp.UpdateProcessingLog(false, true);


                    foreach (string fileName in fileEntries)
                    {
                        bool processFile = true;
                        fileProcessingCounter++;

                        if (!string.IsNullOrEmpty(fileName))
                        {
                            FileInfo fileInfo = new FileInfo(fileName);
                            string checkFileName = fileInfo.Name;

                            //as long as we dont' have a ~ to start (usually means temp file
                            if (Functions.cmm_left(checkFileName, 1) == "~")
                            {
                                processFile = false;
                            }

                            if (processFile)
                            {
                                //****************************************************************************
                                //Log Tracker
                                //****************************************************************************
                                cmmProcessingApp.CurrentProcessingMessage = "-----New Format | File " + fileProcessingCounter + " of " + fileEntries.Length + " | " + fileInfo.Name;
                                cmmProcessingApp.UpdateProcessingLog(false, true);

                                //****************************************************************************
                                //let's move the file
                                //****************************************************************************
                                string inProcessFullPath = inProcessFolder + fileInfo.Name;
                                Functions.FileCopy(fileName, inProcessFullPath, true);

                                //****************************************************************************
                                //now let's process the file
                                //****************************************************************************
                                int nielsenMarketID = 0;
                                bool fileProcessed = ProcessNewDemoFormatFile(inProcessFullPath, ref nielsenMarketID, testing);
                                if (fileProcessed)
                                {
                                    string fullProcessedFolder = processedFolder + nielsenMarketID + "\\";
                                    Functions.DirectoryCreate(fullProcessedFolder);

                                    fullProcessedFolder +=fileInfo.Name;
                                    Functions.FileCopy(inProcessFullPath, fullProcessedFolder, true);

                                    cmmProcessingApp.CurrentProcessingMessage = "-----Success + | " + fileInfo.Name;
                                    cmmProcessingApp.UpdateProcessingLog(false, true);
                                }
                                else
                                {
                                    //let's move it back to the main folder
                                    //if it was moved to BAD then it won't move back
                                    Functions.FileCopy(inProcessFullPath, fileName, true);

                                    cmmProcessingApp.CurrentProcessingMessage = "-----Failed + | " + fileInfo.Name;
                                    cmmProcessingApp.UpdateProcessingLog(false, true);

                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                }

            }
            public static bool ProcessNewDemoFormatFile(string fullFilePath, ref int nielsenMarketID, bool testing)
            {
                string badFileMessage = "";
                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.IAC);
                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.ListByPPM();
                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.IACDemoList();
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                IACData[] fileIACData = IACData.InitializeRecords(2000000);

                int estimateRow = -1;
                int estimateColumn = -1;
                bool estimateColumnFound = false;

                int outletColumn = -1;
                bool outletColumnFound = false;

                int demoRow = -1;
                int startDemoColumn = -1;

                int fileDataIndex = -1;


                try
                {
                    //****************************************************************************
                    //open up the file
                    //****************************************************************************
                    CMMExcel cmmExcel = new CMM.CMMExcel();
                    cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);

                    //****************************************************************************
                    //Do some error checking on the tabs
                    //****************************************************************************
                    #region
                    //make sure we have 3 tabs
                    if (cmmExcel.CMMWorkbook.Worksheets.Count == 0)
                    {
                        badFileMessage = "There aren't any tabs in this file";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion
                    //****************************************************************************

                    //****************************************************************************
                    //set the current worksheet to #0
                    //****************************************************************************
                    cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[0];

                    //****************************************************************************
                    //let's try and figure out what market
                    //****************************************************************************
                    #region
                    string marketName = cmmExcel.GetCellData(3, 1);
                    CMM.Market cmmMarket = CMM.Market.Find(marketName);
                    nielsenMarketID = cmmMarket.NielsenMarketID;
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

                    if (cmmMarket.MarketID == 0)
                    {
                        badFileMessage = "Can't find CMM Market: <strong>" + marketName + "</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //let's get book (Nielsen Calendar)
                    //****************************************************************************
                    #region
                    string bookName = cmmExcel.GetCellData(4, 1);
                    CMM.NielsenCalendar nielsenCalendar = GetNielsenCalendar(bookName);
                    if (nielsenCalendar.NielsenCalendarID == 0)
                    {
                        badFileMessage = "Can't find Nielsen Calendar: <strong>" + bookName + "</strong>";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }
                    #endregion

                    //****************************************************************************
                    //see if all the preliminary data is processed
                    //****************************************************************************
                    bool processMarket = CMM.IACMarketDataTracker.ProcessMarketNewDemos(cmmMarket.NielsenMarketID, nielsenCalendar);
                    if (!processMarket)
                    {
                        return false;
                    }

                    //****************************************************************************
                    //let's loop through all TABS, each one is a seperate day part
                    //****************************************************************************
                    for (int tabCounter = 0; tabCounter < cmmExcel.CMMWorkbook.Worksheets.Count; tabCounter++)
                    {
                        cmmExcel.CMMCurrentWorksheet = cmmExcel.CMMWorkbook.Worksheets[tabCounter];

                        Console.WriteLine("Tab #" + (tabCounter + 1) + " of " + cmmExcel.CMMWorkbook.Worksheets.Count);

                        estimateRow = -1;
                        estimateColumn = -1;
                        estimateColumnFound = false;
                        outletColumn = -1;
                        outletColumnFound = false;

                        //****************************************************************************
                        //get daypart from the worksheet name
                        //****************************************************************************
                        string dayPartName = cmmExcel.CMMCurrentWorksheet.Name;
                        CMM.TallyDayPartStandard tallyDayPart = CMM.TallyDayPartStandard.FindByPPMName(dayPartList, dayPartName);
                        if (tallyDayPart.TallyDayPartStandardID == 0)
                        {
                            badFileMessage = "Can't find DAYPART: <strong>" + dayPartName + "</strong>";
                            MoveBadFile(fullFilePath, badFileMessage);
                            return false;

                        }
                        //****************************************************************************
                        //let's find the ESTIMATE row (this is the header)
                        //****************************************************************************
                        #region
                        
                        for (int rowCounter = 0; rowCounter < cmmExcel.CMMCurrentWorksheet.RowCount; rowCounter++)
                        {
                            for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
                            {
                                string cellData = Functions.cmm_cstr(cmmExcel.GetCellData(rowCounter, columnCounter));
                                if (cellData == "Estimate")
                                {
                                    estimateRow = rowCounter;
                                    estimateColumn = columnCounter;
                                    estimateColumnFound = true;
                                    break;
                                }
                            }
                            if (estimateColumnFound)
                            {
                                break;
                            }

                        }

                        if ((estimateRow < 0) || (estimateColumn < 0))
                        {
                            badFileMessage = "Can't find ESTIMATE Field";
                            MoveBadFile(fullFilePath, badFileMessage);
                            return false;
                        }
                        #endregion

                        //****************************************************************************
                        //let's find the OUTLET COLUMN row (this is the header)
                        //****************************************************************************
                        #region
                        for (int rowCounter = 0; rowCounter < cmmExcel.CMMCurrentWorksheet.RowCount; rowCounter++)
                        {
                            for (int columnCounter = 0; columnCounter < cmmExcel.CMMCurrentWorksheet.ColumnCount; columnCounter++)
                            {
                                string cellData = cmmExcel.GetCellData(rowCounter, columnCounter);
                                if (cellData == "Outlet")
                                {
                                    outletColumn = columnCounter;
                                    outletColumnFound = true;
                                    break;
                                }
                            }
                            if (outletColumnFound)
                            {
                                break;
                            }

                        }

                        if (outletColumn < 0)
                        {
                            badFileMessage = "Can't find OUTLET Field";
                            MoveBadFile(fullFilePath, badFileMessage);
                            return false;
                        }
                        #endregion

                        //****************************************************************************
                        //let's get the demo row, for the new format, same row as estimate
                        //****************************************************************************
                        demoRow = estimateRow;
                        startDemoColumn = estimateColumn + 1;


                        int maxColumns = cmmExcel.CMMCurrentWorksheet.ColumnCount;
                        int dataRowStart = estimateRow + 1;

                        //****************************************************************************
                        //loop through the data
                        //****************************************************************************
                        string currentStation = "";

                        for (int rowIndex = (demoRow + 1); rowIndex < cmmExcel.CMMCurrentWorksheet.RowCount; rowIndex++)
                        {
                            //get station information
                            #region
                            string stationName = Functions.cmm_cstr(cmmExcel.GetCellData(rowIndex, outletColumn));

                            if ((stationName == "Analysis Total") || (stationName == "Market Total"))
                            {
                                if (rowIndex > (demoRow + 10))
                                {
                                    break;
                                }
                            }
                            if (string.IsNullOrEmpty(stationName))
                            {
                                stationName = currentStation;
                            }
                            NielsenStation nielsenStation = CMM.NielsenStation.Find(nielsenStationList, stationName);
                            #endregion

                            if (nielsenStation.NielsenStationID > 0)
                            {
                                //get estimate
                                #region
                                string estimateName = cmmExcel.GetCellData(rowIndex, estimateColumn);

                                CMM.TallyEstimateDefinition tallyEstimateDefinition = CMM.TallyEstimateDefinition.FindByPPMName(estimateList, estimateName);
                                if (tallyEstimateDefinition.TallyEstimateDefinitionID == 0)
                                {
                                    badFileMessage = "Can't find ESTIMATE: " + estimateName;
                                    MoveBadFile(fullFilePath, badFileMessage);
                                    return false;
                                }
                                #endregion

                                for (int columnIndex = startDemoColumn; columnIndex < maxColumns; columnIndex++)
                                {
                                    string demoName = cmmExcel.GetCellData(demoRow, columnIndex);
                                    demoName = Functions.cmm_cstr(demoName);

                                    bool validDemo = true;
                                    if ((demoName == "Rank") || (demoName == "Rnk"))
                                    {
                                        validDemo = false;
                                    }


                                    if (string.IsNullOrEmpty(demoName))
                                    {
                                        break; //we are done
                                    }



                                    if (validDemo)
                                    {
                                        CMM.TallyDemoStandard tallyDemo = CMM.TallyDemoStandard.FindByPPMName(demoList, demoName);
                                        if (tallyDemo.TallyDemoStandardID == 0)
                                        {
                                            badFileMessage = "Can't find Demo: " + demoName;
                                            Console.WriteLine(badFileMessage);

                                            TallyDemoStandard addDemo = new TallyDemoStandard();
                                            addDemo.DemoStandardName = demoName + " (IAC)";

                                            addDemo.Add();
                                            addDemo.Update("PPMName", demoName);
                                            addDemo.Update("IACStandardDemo", 1);

                                            demoList = CMM.TallyDemoStandard.IACDemoList();

                                            MoveBadFile(fullFilePath, badFileMessage);
                                            return false;
                                        }

                                        string tempEstimateValue = cmmExcel.GetCellData(rowIndex, columnIndex);
                                        tempEstimateValue = IACData.CleanTempEstimateValue(tempEstimateValue);

                                        //****************************************************************************
                                        //Let's setup a data array record, and fill it with data
                                        //****************************************************************************
                                        #region
                                        fileDataIndex++;
                                        fileIACData[fileDataIndex] = new IACData();
                                        fileIACData[fileDataIndex].ValidRecord = true;
                                        fileIACData[fileDataIndex].TallyEstimateDefinitionID = tallyEstimateDefinition.TallyEstimateDefinitionID;
                                        fileIACData[fileDataIndex].TallyDayPartStandardID = tallyDayPart.TallyDayPartStandardID;
                                        fileIACData[fileDataIndex].TallyDemoStandardID = tallyDemo.TallyDemoStandardID;
                                        fileIACData[fileDataIndex].StationName = stationName;
                                        fileIACData[fileDataIndex].InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                        fileIACData[fileDataIndex].NielsenCalendarID = nielsenCalendar.NielsenCalendarID;
                                        fileIACData[fileDataIndex].NielsenMarketID = cmmMarket.NielsenMarketID;
                                        fileIACData[fileDataIndex].TempEstimateValue = tempEstimateValue;
                                        #endregion

                                    }



                                }
                            }

                            currentStation = stationName;
                        }

                    }

                    //****************************************************************************
                    //we have all the data, let's filter out the good records
                    //****************************************************************************
                    fileIACData = Array.FindAll(fileIACData, x => x.ValidRecord);

                    //****************************************************************************
                    //make sure we have data
                    //****************************************************************************
                    if (fileIACData.Length == 0)
                    {
                        badFileMessage = "There was no valid data in the file";
                        MoveBadFile(fullFilePath, badFileMessage);
                        return false;
                    }

                    //****************************************************************************
                    //We have all the data, let's process it
                    //****************************************************************************
                    ProcessNewFormatData(fileIACData, nielsenCalendar, cmmMarket);

                    return true;
                }
                catch (Exception ex)
                {
                    badFileMessage = "Error: <strong>" + ex.Message + "</strong>";
                    MoveBadFile(fullFilePath, badFileMessage);
                    return false;
                }
            }
            public static bool ProcessNewFormatData(IACData[] fileDataList, CMM.NielsenCalendar dataNielsenCalendar, CMM.Market cmmMarket)
            {
                //****************************************************************************
                //load all the valid options
                //****************************************************************************                
                CMM.TallyEstimateDefinition[] estimateList = GetValidTallyEstimateDefinitionList(fileDataList);
                CMM.TallyDayPartStandard[] dayPartList = GetValidTallyDayPartStandardList(fileDataList);
                dayPartList = Array.FindAll(dayPartList, x => x.IAC);
                CMM.IACData.Ethnic[] ethnicList = CMM.IACData.Ethnic.GetEthnicList();
                CMM.IACData.Gender[] genderList = CMM.IACData.Gender.GetGenderListMF();
                CMM.NielsenStation[] nielsenStationList = GetValidNielsenStationList(fileDataList);
                CMM.TallyDemoStandard[] tallyDemoList = CMM.TallyDemoStandard.IACDemoList();

                //****************************************************************************
                //Let's figure out the last nielsen book and let's load the data
                //****************************************************************************
                IACData[] originalDataList = IACData.ListByCalendarMarket(dataNielsenCalendar.NielsenCalendarID, cmmMarket.NielsenMarketID);

                //****************************************************************************
                //Remove the Change log Data
                //****************************************************************************
                CMM.IACDataChangeLog.RemoveDataByCalendar(dataNielsenCalendar.NielsenCalendarID, cmmMarket.NielsenMarketID);

                #region
                //****************************************************************************
                //Loop through all the ethnic options
                //****************************************************************************
                for (int ethnicCounter = 0; ethnicCounter < ethnicList.Length; ethnicCounter++)
                {
                    CMM.IACData.Ethnic ethnic = ethnicList[ethnicCounter];

                    //****************************************************************************
                    //Loop through all the Gender Options
                    //****************************************************************************
                    for (int genderCounter = 0; genderCounter < genderList.Length; genderCounter++)
                    {
                        CMM.IACData.Gender genderRecord = genderList[genderCounter];

                        //****************************************************************************
                        //based on the Ethnic and Gender, filter out the demo list to only get
                        //the ones we need
                        //****************************************************************************
                        TallyDemoStandard[] filteredDemoList = FilterOutTallyDemoStandardList(tallyDemoList, genderRecord.GenderValue, ethnic.EthnicValue, false);

                        //****************************************************************************
                        //loop through the estimates (AQH, PERSONS)
                        //****************************************************************************
                        for (int estimateCounter = 0; estimateCounter < estimateList.Length; estimateCounter++)
                        {
                            CMM.TallyEstimateDefinition tallyEstimateDefinition = estimateList[estimateCounter];

                            //****************************************************************************
                            //filter out the estimate to work with
                            //****************************************************************************
                            CMM.IACData[] filteredIACDataByEstimate = Array.FindAll(fileDataList, x => x.TallyEstimateDefinitionID == tallyEstimateDefinition.TallyEstimateDefinitionID);

                            //****************************************************************************
                            //loop through all the dayparts
                            //****************************************************************************
                            for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                            {
                                CMM.TallyDayPartStandard tallyDaypart = dayPartList[dayPartCounter];

                                //****************************************************************************
                                //filter out the day part data from within the Estimate Data
                                //****************************************************************************
                                CMM.IACData[] filteredIACDataByEstimateDayPart = Array.FindAll(filteredIACDataByEstimate, x => x.TallyDayPartStandardID == tallyDaypart.TallyDayPartStandardID);

                                //****************************************************************************
                                //Loop through each station
                                //****************************************************************************
                                for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
                                {
                                    CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];

                                    //****************************************************************************
                                    //filter out the station from the estimate/daypart filter
                                    //****************************************************************************
                                    CMM.IACData[] filteredIACDataByStation = Array.FindAll(filteredIACDataByEstimateDayPart, x => x.InternalNielsenStationID == nielsenStation.InternalNielsenStationID);

                                    //****************************************************************************
                                    //Loop through all the demos
                                    //****************************************************************************
                                    for (int demoCounter = 0; demoCounter < filteredDemoList.Length; demoCounter++)
                                    {
                                        //****************************************************************************
                                        //get the current demo
                                        //****************************************************************************
                                        CMM.TallyDemoStandard tallyDemo = filteredDemoList[demoCounter];

                                        //****************************************************************************
                                        // initialize some values, and get the age to work with and the next age higher
                                        //****************************************************************************
                                        int youngEstimateValue = -1;
                                        int oneYearOlderEstimateValue = -1;
                                        int age = tallyDemo.IACLowAge;
                                        int nextAge = age + 1;
                                      
                                        //****************************************************************************
                                        //need to find the demo that is a year older than the current demo
                                        //****************************************************************************
                                        TallyDemoStandard[] tallyOneYearOlderDemo = FilterOutTallyDemoStandardListByLowAge(filteredDemoList, nextAge, false);

                                        //****************************************************************************
                                        //if we found a demo we can continue, otherwise we are done with demos
                                        //****************************************************************************
                                        if (tallyOneYearOlderDemo.Length == 1)
                                        {
                                            //****************************************************************************
                                            //there shoudl only be one demo, so get it's information
                                            //****************************************************************************
                                            TallyDemoStandard oneYearOlderDemo = tallyOneYearOlderDemo[0];

                                            //****************************************************************************
                                            //try to get the data for that older record
                                            //****************************************************************************
                                            IACData[] oldFiltered = Array.FindAll(filteredIACDataByStation, x => x.TallyDemoStandardID == oneYearOlderDemo.TallyDemoStandardID);
                                            if (oldFiltered.Length == 1)
                                            {
                                                string tempOldValue = oldFiltered[0].TempEstimateValue;
                                                if (!Functions.cmm_isNumeric(tempOldValue))
                                                {
                                                    oneYearOlderEstimateValue = -1;
                                                }
                                                else
                                                {
                                                    oneYearOlderEstimateValue = Functions.cmm_cint(oldFiltered[0].TempEstimateValue);
                                                }
                                            }

                                            //****************************************************************************
                                            //find the young data
                                            //****************************************************************************
                                            IACData[] youngFiltered = Array.FindAll(filteredIACDataByStation, x => x.TallyDemoStandardID == tallyDemo.TallyDemoStandardID);
                                            if (youngFiltered.Length == 1)
                                            {
                                                string tempYoungValue = youngFiltered[0].TempEstimateValue;
                                                if (!Functions.cmm_isNumeric(tempYoungValue))
                                                {
                                                    youngEstimateValue = -1;
                                                }
                                                else
                                                {
                                                    youngEstimateValue = Functions.cmm_cint(youngFiltered[0].TempEstimateValue);
                                                }
                                            }

                                            //****************************************************************************
                                            //only if we found both the young and one year older estimate
                                            //do we continue
                                            //****************************************************************************
                                            if ((youngEstimateValue >= 0) && (oneYearOlderEstimateValue >= 0))
                                            {
                                                //****************************************************************************
                                                //let's compute the new adjust value from the file 
                                                //Example Male 63 Black (700) and Male 64 Black (500)
                                                //then the result would be 200 (essentially 200 more people in the 63+ group 
                                                //than the 64+ group
                                                //****************************************************************************
                                                int fileEstimateValue = youngEstimateValue - oneYearOlderEstimateValue;

                                                //****************************************************************************
                                                //now based on all the current settings (Station, age, gender, ethnic, etc)
                                                //get the record from the Original Processing format
                                                //****************************************************************************
                                                IACData originalRecord = IACData.Find(originalDataList, nielsenStation.InternalNielsenStationID, genderRecord.GenderValue, ethnic.EthnicValue, age, tallyEstimateDefinition.TallyEstimateDefinitionID, tallyDaypart.TallyDayPartStandardID);

                                                //****************************************************************************
                                                //Only if we found a record do we want to do something with it
                                                //****************************************************************************
                                                if (originalRecord.IACDataID > 0)
                                                {
                                                    //****************************************************************************
                                                    //because of the way the data is stored we need to build figure out the 
                                                    //field name to get the data from, so do that and return the value
                                                    //****************************************************************************
                                                    int dataType = 0;
                                                    int originalEstimateValue = originalRecord.GetValue(genderRecord.GenderValue, ethnic.EthnicValue, tallyEstimateDefinition.TallyEstimateDefinitionID, ref dataType);

                                                    //****************************************************************************
                                                    //Only process if the origianl estimate value != -1 (dionx?  why)
                                                    //****************************************************************************
                                                    if (originalEstimateValue != -1)
                                                    {
                                                        //****************************************************************************
                                                        //Only if the data from the Original is difference from the Secondary
                                                        //let's continue
                                                        //***************************************************************************
                                                        if (originalEstimateValue != fileEstimateValue)
                                                        {
                                                            //****************************************************************************
                                                            //want to compute the difference, and we only want to make a change
                                                            //if it's GREATER than the previous value
                                                            //***************************************************************************
                                                            int differenceValue = fileEstimateValue - originalEstimateValue;
                                                            int finalEstimateValue = -1;


                                                            //****************************************************************************
                                                            //figure out the final estimate value
                                                            //***************************************************************************
                                                            if (differenceValue != 0)
                                                            {

                                                                //****************************************************************************
                                                                //if the original value is 0, then we will take the new file value
                                                                //***************************************************************************
                                                                if (originalEstimateValue == 0)
                                                                {
                                                                    finalEstimateValue = fileEstimateValue;
                                                                }
                                                                else
                                                                {
                                                                    int computeType = 1; //1 = Average, 2=Greatest
                                                                    switch (computeType)
                                                                    {
                                                                        case 1: //average
                                                                            double tempCalulation = Functions.AbsoluteNumber(fileEstimateValue + originalEstimateValue);
                                                                            tempCalulation = Functions.cmm_divide(tempCalulation, 2);
                                                                            tempCalulation = Functions.RoundTo100(tempCalulation);
                                                                            finalEstimateValue = Functions.cmm_cint(tempCalulation);
                                                                            break;
                                                                        case 2: //largest
                                                                            if (fileEstimateValue > originalEstimateValue)
                                                                            {
                                                                                finalEstimateValue = fileEstimateValue;
                                                                            }
                                                                            else
                                                                            {
                                                                                finalEstimateValue = originalEstimateValue;
                                                                            }
                                                                            break;
                                                                    }

                                                                }


                                                                //****************************************************************************
                                                                //get the filed names to use to update the data
                                                                //***************************************************************************
                                                                string estimateFieldName = originalRecord.GetEstimateFieldName(genderRecord.GenderValue, ethnic.EthnicValue, tallyEstimateDefinition.TallyEstimateDefinitionID, false);
                                                                string dataTypeFieldName = originalRecord.GetDataTypeFieldName(genderRecord.GenderValue, ethnic.EthnicValue, tallyEstimateDefinition.TallyEstimateDefinitionID, false);

                                                                //****************************************************************************
                                                                //Update the new estimate amount and mark the DATA TYPE difference
                                                                //***************************************************************************
                                                                originalRecord.Update(estimateFieldName, finalEstimateValue);
                                                                originalRecord.Update(dataTypeFieldName, IACData.IAC_DATA_TYPE_NEW_DEMO);

                                                            }

                                                            //****************************************************************************
                                                            //track the change log
                                                            //***************************************************************************
                                                            #region
                                                            CMM.IACDataChangeLog addChangeLog = new IACDataChangeLog();
                                                            addChangeLog.IACDataID = originalRecord.IACDataID;
                                                            addChangeLog.NielsenMarketID = cmmMarket.NielsenMarketID;
                                                            addChangeLog.NielsenCalendarID = dataNielsenCalendar.NielsenCalendarID;
                                                            addChangeLog.InternalNielsenStationID = nielsenStation.InternalNielsenStationID;
                                                            addChangeLog.TallyEstimateDefinitionID = tallyEstimateDefinition.TallyEstimateDefinitionID;
                                                            addChangeLog.TallyDayPartStandardID = tallyDaypart.TallyDayPartStandardID;
                                                            addChangeLog.Age = age;
                                                            addChangeLog.Gender = genderRecord.GenderValue;
                                                            addChangeLog.Ethnicity = ethnic.EthnicValue;
                                                            addChangeLog.DataType = IAC_DATA_TYPE_NEW_DEMO;
                                                            addChangeLog.PreviousValue = originalEstimateValue;
                                                            addChangeLog.NewValue = finalEstimateValue;
                                                            addChangeLog.Add();
                                                            #endregion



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
                #endregion

                CMM.IACMarketDataTracker[] marketTrackerList = CMM.IACMarketDataTracker.List();
                for (int dayPartCounter = 0; dayPartCounter < dayPartList.Length; dayPartCounter++)
                {
                    CMM.TallyDayPartStandard dayPart = dayPartList[dayPartCounter];
                    CMM.IACMarketDataTracker tracker = CMM.IACMarketDataTracker.FindByMarketDaypart(marketTrackerList, cmmMarket.NielsenMarketID, dayPart.TallyDayPartStandardID, dataNielsenCalendar.NielsenCalendarID);
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(cmmMarket.NielsenMarketID);

                    tracker.Update("NewFormatProcessed", true);

                    //for weekly data - we don't do reconcile, so we will mark it as completed
                    if (dataNielsenCalendar.BookWeek != 99)
                    {
                        tracker.Update("ReconcileProcessed", true);
                    }

                    //****************************************************************************
                    //Need to see if we want to build new IAC Reports (Trends and Individuals)
                    //see if all the preliminary/secondard data is processed
                    //****************************************************************************                    
                    //for 6a-12a, trigger the IAC Builder - TEMPLATE
                    if (dayPart.TallyDayPartStandardID == 56)
                    {
                        nielsenMarket.Update("IACBuildReport", true);
                        if (dataNielsenCalendar.BookWeek == 99)
                        {
                            nielsenMarket.Update("SendIACMashup", true);
                        }
                    }
                    //trigger user IAC Reports
                    CMM.IACReport.TagReports(nielsenMarket.NielsenMarketID, tracker.TallyDayPartStandardID, 2); //AQH
                    CMM.IACReport.TagReports(nielsenMarket.NielsenMarketID, tracker.TallyDayPartStandardID, 8); //CUME
                }

                //****************************************************************************
                //Return the changes
                //****************************************************************************
                return true;

            }
            #endregion
            //****************************************************************************
           
            //****************************************************************************
            // Clean Up Folders - 7.8.26
            //****************************************************************************
            public static void CleanUpFolders()
            {
                int numHours = 840; //35 days * 24hrs

                string processedFolder = GetProcessedFolder();
                string badFilesFolder = GetBadFilesFolder();
                string inProcessFolder = GetInProcessFolder();

                CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(processedFolder, numHours);
                CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(badFilesFolder, numHours);
                CMM.Functions.CleanFilesFromFolderIncludingSubDirectories(inProcessFolder, numHours);

            }




            //****************************************************************************
            public static NielsenStation[] GetValidNielsenStationList(IACData[] dataList)
            {
                CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
                nielsenStationList = CMM.NielsenStation.SetValidRecordStatus(nielsenStationList, false);

                //****************************************************************************
                //mark all the valid stations
                //****************************************************************************
                for (int counter = 0; counter < nielsenStationList.Length; counter++)
                {
                    CMM.NielsenStation nielsenStation = nielsenStationList[counter];
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        IACData fileData = dataList[dataCounter];
                        if ((fileData.InternalNielsenStationID == nielsenStation.InternalNielsenStationID) && (fileData.InternalNielsenStationID > 0))
                        {
                            nielsenStation.ValidRecord = true;
                            break;
                        }
                    }
                }
                nielsenStationList = Array.FindAll(nielsenStationList, x => x.ValidRecord);

                return nielsenStationList;
            }
            public static TallyDemoStandard[] GetValidTallyDemoStandardList(IACData[] dataList)
            {
                CMM.TallyDemoStandard[] demoList = CMM.TallyDemoStandard.IACDemoList();
                demoList = CMM.TallyDemoStandard.SetValidRecordStatus(demoList, false);

                for (int counter = 0; counter < demoList.Length; counter++)
                {
                    CMM.TallyDemoStandard tallyDemo = demoList[counter];
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        IACData fileData = dataList[dataCounter];
                        if (fileData.TallyDemoStandardID == tallyDemo.TallyDemoStandardID)
                        {
                            tallyDemo.ValidRecord = true;
                            break;
                        }
                    }
                }
                demoList = Array.FindAll(demoList, x => x.ValidRecord);

                return demoList;

            }
            public static TallyDayPartStandard[] GetValidTallyDayPartStandardList(IACData[] dataList)
            {
                CMM.TallyDayPartStandard[] dayPartList = CMM.TallyDayPartStandard.List();
                dayPartList = Array.FindAll(dayPartList, x => x.IAC);
                dayPartList = CMM.TallyDayPartStandard.SetValidRecordStatus(dayPartList, false);

                for (int counter = 0; counter < dayPartList.Length; counter++)
                {
                    CMM.TallyDayPartStandard tallyDayPart = dayPartList[counter];
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        IACData fileData = dataList[dataCounter];
                        if (fileData.TallyDayPartStandardID == tallyDayPart.TallyDayPartStandardID)
                        {
                            tallyDayPart.ValidRecord = true;
                            break;
                        }
                    }
                }
                dayPartList = Array.FindAll(dayPartList, x => x.ValidRecord);

                return dayPartList;

            }
            public static TallyEstimateDefinition[] GetValidTallyEstimateDefinitionList(IACData[] dataList)
            {
                CMM.TallyEstimateDefinition[] estimateList = CMM.TallyEstimateDefinition.List();
                estimateList = CMM.TallyEstimateDefinition.SetValidRecordStatus(estimateList, false);

                for (int counter = 0; counter < estimateList.Length; counter++)
                {
                    CMM.TallyEstimateDefinition tallyEstimateDefinition = estimateList[counter];
                    for (int dataCounter = 0; dataCounter < dataList.Length; dataCounter++)
                    {
                        IACData fileData = dataList[dataCounter];
                        if (fileData.TallyEstimateDefinitionID == tallyEstimateDefinition.TallyEstimateDefinitionID)
                        {
                            tallyEstimateDefinition.ValidRecord = true;
                            break;
                        }
                    }
                }
                estimateList = Array.FindAll(estimateList, x => x.ValidRecord);

                return estimateList;

            }

            public static TallyDemoStandard[] FilterOutTallyDemoStandardList(CMM.TallyDemoStandard[] masterDemoList, int genderValue, string ethnicValue, bool sameAge)
            {
                TallyDemoStandard[] filteredDemoList = Array.FindAll(masterDemoList, x => x.IACGender == genderValue);
                filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACEthnic == ethnicValue);
                if (sameAge)
                {
                    filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge == x.IACHighAge);
                }
                else
                {
                    filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge != x.IACHighAge);
                }
                return filteredDemoList;
            }
            public static TallyDemoStandard[] FilterOutTallyDemoStandardListByLowAge(CMM.TallyDemoStandard[] masterDemoList, int age, bool sameAge)
            {
                TallyDemoStandard[] filteredDemoList = Array.FindAll(masterDemoList, x => x.IACLowAge == age);

                //we don't want the demos that have the same high low age
                if (sameAge)
                {
                    filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge == x.IACHighAge);
                }
                else
                {
                    filteredDemoList = Array.FindAll(filteredDemoList, x => x.IACLowAge != x.IACHighAge);
                }
                return filteredDemoList;
            }

            
            //****************************************************************************

            //****************************************************************************
            // Processed Options
            //****************************************************************************
            #region
            public static void MoveProcessedFile(string fileName)
            {
                string processedFolder = GetProcessedFolder();

                FileInfo fileInfo = new FileInfo(fileName);
                if (fileInfo.Exists)
                {
                    //build full path
                    string processFullPath = processedFolder + fileInfo.Name;

                    //move the file
                    Functions.FileCopy(fileName, processFullPath, true);
                }

            }
            #endregion
            //****************************************************************************

            //****************************************************************************
            // BAD FILE OPTIONS
            //****************************************************************************
            #region
            public static void MoveBadFile(string fileName, string badMessage)
            {
                string badFilesFolder = GetBadFilesFolder();

                FileInfo fileInfo = new FileInfo(fileName);
                if (fileInfo.Exists)
                {
                    //build full path
                    string badFileFullPath = badFilesFolder + fileInfo.Name;

                    //move the file
                    Functions.FileCopy(fileName, badFileFullPath, true);

                    //send bad email
                    SendFileFileEmail(fileInfo.Name, badMessage);
                }

            }
            public static void SendFileFileEmail(string fileName, string badMessage)
            {

                CMM.Email cmmEmail = new CMM.Email(CMM.Email.CONNECT, 348);
                cmmEmail.EmailRequestID = 223;

                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[FILE_NAME]", fileName);
                cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ERROR_MESSAGE]", badMessage);               
                cmmEmail.CriticalMassMediaAppID = CMM.IACData.CriticalMassMediaAppID;
                cmmEmail.Send();

            }
            #endregion
            //****************************************************************************



            //****************************************************************************
            // Find Calendar Options
            //****************************************************************************
            #region
            public static NielsenCalendar GetNielsenCalendar(string date)
            {

                int weekNum = 99;
                int year = 0;
                string stringMonth = "";
                string startDate = "";
                string endDate = "";

                //find the location of th dash
                int findWeek = Functions.FindStringLocation(date, "WEEK");

                if (findWeek > 0)
                {
                    weekNum = Functions.cmm_cint(Functions.cmm_mid(date, findWeek + 6, 1));
                    stringMonth = FindMonth(date);

                    int findDateRange = Functions.FindStringLocation(date, "Dates In");
                    string dateRange = Functions.cmm_cstr(Functions.cmm_right(date, date.Length - findDateRange));
                    dateRange = Functions.cmm_replace(dateRange, "Dates In", "");
                    dateRange = Functions.cmm_replace(dateRange, "(", "");
                    dateRange = Functions.cmm_replace(dateRange, ")", "");
                    dateRange = Functions.cmm_replace(dateRange, "to ", "");
                    string[] splitDateRange = Functions.Split(dateRange, " ");
                    startDate = Functions.cmm_cstr(splitDateRange[0]);
                    startDate = Functions.ParseDate(startDate, "mmddyyyy");

                    endDate = Functions.cmm_cstr(splitDateRange[1]);
                    endDate = Functions.ParseDate(endDate, "mmddyyyy");

                }
                else
                {
                    int findDash = Functions.FindStringLocation(date, "-");
                    if (findDash > 0)
                    {
                        string monthYear = Functions.cmm_cstr(Functions.cmm_left(date, findDash - 1));
                        string[] splitMonthYear = Functions.Split(monthYear, " ");
                        stringMonth = Functions.cmm_cstr(splitMonthYear[0]);
                        year = Functions.cmm_cint(Functions.cmm_cstr(splitMonthYear[1]));


                        string dateRange = Functions.cmm_cstr(Functions.cmm_right(date, (date.Length - findDash - 1)));
                        dateRange = Functions.cmm_replace(dateRange, "Dates In", "");
                        dateRange = Functions.cmm_replace(dateRange, "(", "");
                        dateRange = Functions.cmm_replace(dateRange, ")", "");
                        dateRange = Functions.cmm_replace(dateRange, "to ", "");
                        string[] splitDateRange = Functions.Split(dateRange, " ");
                        startDate = Functions.cmm_cstr(splitDateRange[0]);
                        startDate = Functions.ParseDate(startDate, "mmddyyyy");

                        endDate = Functions.cmm_cstr(splitDateRange[1]);
                        endDate = Functions.ParseDate(endDate, "mmddyyyy");

                    }
                }


                //dionx - need to checke dthi
                CMM.NielsenCalendar nielsenCalendar = new CMM.NielsenCalendar(startDate, endDate);
                return nielsenCalendar;
            }

            public static string FindMonth(string stringValue)
            {
                stringValue = Functions.LowerCase(stringValue);
                if (Functions.FindStringLocation(stringValue, "january") > 0)
                {
                    return "January";
                }

                if (Functions.FindStringLocation(stringValue, "february") > 0)
                {
                    return "February";
                }

                if (Functions.FindStringLocation(stringValue, "march") > 0)
                {
                    return "March";
                }

                if (Functions.FindStringLocation(stringValue, "april") > 0)
                {
                    return "April";
                }

                if (Functions.FindStringLocation(stringValue, "may") > 0)
                {
                    return "May";
                }

                if (Functions.FindStringLocation(stringValue, "june") > 0)
                {
                    return "June";
                }

                if (Functions.FindStringLocation(stringValue, "july") > 0)
                {
                    return "July";
                }

                if (Functions.FindStringLocation(stringValue, "august") > 0)
                {
                    return "August";
                }
                if (Functions.FindStringLocation(stringValue, "september") > 0)
                {
                    return "September";
                }
                if (Functions.FindStringLocation(stringValue, "october") > 0)
                {
                    return "October";
                }
                if (Functions.FindStringLocation(stringValue, "november") > 0)
                {
                    return "November";
                }
                if (Functions.FindStringLocation(stringValue, "december") > 0)
                {
                    return "December";
                }
                if (Functions.FindStringLocation(stringValue, "holiday") > 0)
                {
                    return "Holiday";
                }
                return "";
            }
            #endregion
            //****************************************************************************

        }

        public class Ethnic
        {
            public string EthnicValue = "";
            public string EthnicName = "";
            public bool ValidRecord = false;

            public Ethnic()
            {

            }

            public static Ethnic[] GetEthnicList()
            {
                Ethnic[] ethnicList = new Ethnic[4];

                ethnicList[0] = new Ethnic();
                ethnicList[0].EthnicValue = "A";
                ethnicList[0].EthnicName = "All";

                ethnicList[1] = new Ethnic();
                ethnicList[1].EthnicValue = "B";
                ethnicList[1].EthnicName = "Black";

                ethnicList[2] = new Ethnic();
                ethnicList[2].EthnicValue = "H";
                ethnicList[2].EthnicName = "Hispanic";

                ethnicList[3] = new Ethnic();
                ethnicList[3].EthnicValue = "O";
                ethnicList[3].EthnicName = "Other";

                return ethnicList;
            }
        }

        public class Gender
        {
            public int GenderValue = 0;
            public string GenderName = "";
            public string GenderAbbreviation = "";

            public Gender()
            {

            }

            public static Gender[] GetGenderListMF()
            {
                Gender[] genderList = new Gender[2];

                genderList[0] = new Gender();
                genderList[0].GenderValue = 1;
                genderList[0].GenderName = "Male";
                genderList[0].GenderAbbreviation = "M";

                genderList[1] = new Gender();
                genderList[1].GenderValue = 2;
                genderList[1].GenderName = "Female";
                genderList[1].GenderAbbreviation = "F";


                return genderList;
            }
            public static Gender[] GetGenderListFM()
            {
                Gender[] genderList = new Gender[2];

                genderList[0] = new Gender();
                genderList[0].GenderValue = 2;
                genderList[0].GenderName = "Female";
                genderList[0].GenderAbbreviation = "F";

                genderList[1] = new Gender();
                genderList[1].GenderValue = 1;
                genderList[1].GenderName = "Male";
                genderList[1].GenderAbbreviation = "M";


                return genderList;
            }

            public static Gender[] GetGenderListMaleOnly()
            {
                Gender[] genderList = new Gender[1];

                genderList[0] = new Gender();
                genderList[0].GenderValue = 1;
                genderList[0].GenderName = "Male";
                genderList[0].GenderAbbreviation = "M";

                return genderList;
            }

            public static Gender[] GetGenderListFemaleOnly()
            {
                Gender[] genderList = new Gender[1];

                genderList[0] = new Gender();
                genderList[0].GenderValue = 2;
                genderList[0].GenderName = "Female";
                genderList[0].GenderAbbreviation = "F";

                return genderList;
            }
        }



        //****************************************************************************
        //****************************************************************************
        public class ReportData
        {
            #region
            public int InternalNielsenStationID = 0;
            public bool isIHeartMediaStation = false;

            public int Female6Plus = 0;
            public int Female12Plus = 0;
            public int Female1217 = 0;
            public int Female1824 = 0;
            public int Female2534 = 0;
            public int Female3544 = 0;
            public int Female4554 = 0;
            public int Female1834 = 0;
            public int Female1849 = 0;
            public int Female2554 = 0;
            public int Female3564 = 0;

            public int Male6Plus = 0;
            public int Male12Plus = 0;
            public int Male1217 = 0;
            public int Male1824 = 0;
            public int Male2534 = 0;
            public int Male3544 = 0;
            public int Male4554 = 0;
            public int Male1834 = 0;
            public int Male1849 = 0;
            public int Male2554 = 0;
            public int Male3564 = 0;

            public int Persons6Plus = 0;
            public int Persons12Plus = 0;
            public int Persons1217 = 0;
            public int Persons1824 = 0;
            public int Persons2534 = 0;
            public int Persons3544 = 0;
            public int Persons4554 = 0;
            public int Persons1834 = 0;
            public int Persons1849 = 0;
            public int Persons2554 = 0;
            public int Persons3564 = 0;

            //peaks
            public string Female10yrPeakRange = "";
            public int Female10yrPeakValue = 0;
            public int Female10yrPeakLowAge = 0;
            public int Female10yrPeakHighAge = 0;
            public string Female10yrPercentOf6Plus = "";

            public string Female5yrPeakRange = "";
            public int Female5yrPeakValue = 0;
            public int Female5yrPeakLowAge = 0;
            public int Female5yrPeakHighAge = 0;
            public string Female5yrPercentOf6Plus = "";

            public string FemaleThresholdPercentPeakRange = "";
            public int FemaleThresholdPercentPeakValue = 0;
            public int FemaleThresholdPercentPeakLowAge = 0;
            public int FemaleThresholdPercentPeakHighAge = 0;
            public string FemaleThresholdPercentPercentOf6Plus = "";

            public string Male10yrPeakRange = "";
            public int Male10yrPeakValue = 0;
            public int Male10yrPeakLowAge = 0;
            public int Male10yrPeakHighAge = 0;
            public string Male10yrPercentOf6Plus = "";

            public string Male5yrPeakRange = "";
            public int Male5yrPeakValue = 0;
            public int Male5yrPeakLowAge = 0;
            public int Male5yrPeakHighAge = 0;
            public string Male5yrPercentOf6Plus = "";

            public string MaleThresholdPercentPeakRange = "";
            public int MaleThresholdPercentPeakValue = 0;
            public int MaleThresholdPercentPeakLowAge = 0;
            public int MaleThresholdPercentPeakHighAge = 0;
            public string MaleThresholdPercentPercentOf6Plus = "";

            public string Persons10yrPeakRange = "";
            public int Persons10yrPeakValue = 0;
            public int Persons10yrPeakLowAge = 0;
            public int Persons10yrPeakHighAge = 0;
            public string Persons10yrPercentOf6Plus = "";

            public string Persons5yrPeakRange = "";
            public int Persons5yrPeakValue = 0;
            public int Persons5yrPeakLowAge = 0;
            public int Persons5yrPeakHighAge = 0;
            public string Persons5yrPercentOf6Plus = "";

            public string PersonsThresholdPercentPeakRange = "";
            public int PersonsThresholdPercentPeakValue = 0;
            public int PersonsThresholdPercentPeakLowAge = 0;
            public int PersonsThresholdPercentPeakHighAge = 0;
            public string PersonThresholdPercentPercentOf6Plus = "";


            //these aren't computed.  these are populated, based on the gender we need
            public string Master10yrPeakRange = "";
            public int Master10yrPeakValue = 0;
            public int Master10yrPeakLowAge = 0;
            public int Master10yrPeakHighAge = 0;
            public string Master10yrPercentOf6Plus = "";

            public string Master5yrPeakRange = "";
            public int Master5yrPeakValue = 0;
            public int Master5yrPeakLowAge = 0;
            public int Master5yrPeakHighAge = 0;
            public string Master5yrPercentOf6Plus = "";

            public string MasterThresholdPercentPeakRange = "";
            public int MasterThresholdPercentPeakValue = 0;
            public int MasterThresholdPercentPeakLowAge = 0;
            public int MasterThresholdPercentPeakHighAge = 0;
            public string MasterThresholdPercentPercentOf6Plus = "";






            public string Female10yrSummary = "";
            public string Female5yrSummary = "";
            public string FemaleThresholdPercentSummary = "";

            public string Male10yrSummary = "";
            public string Male5yrSummary = "";
            public string MaleThresholdPercentSummary = "";

            public string Persons10yrSummary = "";
            public string Persons5yrSummary = "";
            public string PersonsThresholdPercentSummary = "";


            public string MaleFemale10yrSplit = "";
            public string MaleFemale5yrSplit = "";
            public string MaleFemaleThresholdPercentSplit = "";
            public string Persons6PlusSplit = "";

            public string Persons10yr1834CoreRange = "--";
            public string Persons10yr1849CoreRange = "--";
            public string Persons10yr2554CoreRange = "--";
            public string Persons10yr3564CoreRange = "--";

            public string Persons5yr1834CoreRange = "--";
            public string Persons5yr1849CoreRange = "--";
            public string Persons5yr2554CoreRange = "--";
            public string Persons5yr3564CoreRange = "--";


            public ReportAgeData[] AgeCellData = null;
            #endregion

            //****************************************************************************
            public void SetMasterData(int genderValue)
            {
                switch (genderValue)
                {
                    case 1: //male
                        #region
                        this.Master10yrPeakHighAge = this.Male10yrPeakHighAge;
                        this.Master10yrPeakLowAge = this.Male10yrPeakLowAge;
                        this.Master10yrPeakRange = this.Male10yrPeakRange;
                        this.Master10yrPeakValue = this.Male10yrPeakValue;
                        this.Master10yrPeakLowAge = this.Male10yrPeakLowAge;
                        this.Master10yrPeakHighAge = this.Male10yrPeakHighAge;
                        this.Master10yrPercentOf6Plus = this.Male10yrPercentOf6Plus;
                        
                        this.Master5yrPeakRange = this.Male5yrPeakRange;
                        this.Master5yrPeakValue = this.Male5yrPeakValue;
                        this.Master5yrPeakLowAge = this.Male5yrPeakLowAge;
                        this.Master5yrPeakHighAge = this.Male5yrPeakHighAge;
                        this.Master5yrPercentOf6Plus = this.Male5yrPercentOf6Plus;

                        this.MasterThresholdPercentPeakRange = this.MaleThresholdPercentPeakRange;
                        this.MasterThresholdPercentPeakValue = this.MaleThresholdPercentPeakValue;
                        this.MasterThresholdPercentPeakLowAge = this.MaleThresholdPercentPeakLowAge;
                        this.MasterThresholdPercentPeakHighAge = this.MaleThresholdPercentPeakHighAge;
                        this.MasterThresholdPercentPercentOf6Plus = this.MaleThresholdPercentPercentOf6Plus;
                        #endregion
                        break;
                    case 2: //female
                        #region
                        this.Master10yrPeakHighAge = this.Female10yrPeakHighAge;
                        this.Master10yrPeakLowAge = this.Female10yrPeakLowAge;
                        this.Master10yrPeakRange = this.Female10yrPeakRange;
                        this.Master10yrPeakValue = this.Female10yrPeakValue;
                        this.Master10yrPeakLowAge = this.Female10yrPeakLowAge;
                        this.Master10yrPeakHighAge = this.Female10yrPeakHighAge;
                        this.Master10yrPercentOf6Plus = this.Female10yrPercentOf6Plus;
                        
                        this.Master5yrPeakRange = this.Female5yrPeakRange;
                        this.Master5yrPeakValue = this.Female5yrPeakValue;
                        this.Master5yrPeakLowAge = this.Female5yrPeakLowAge;
                        this.Master5yrPeakHighAge = this.Female5yrPeakHighAge;
                        this.Master5yrPercentOf6Plus = this.Female5yrPercentOf6Plus;

                        this.MasterThresholdPercentPeakRange = this.FemaleThresholdPercentPeakRange;
                        this.MasterThresholdPercentPeakValue = this.FemaleThresholdPercentPeakValue;
                        this.MasterThresholdPercentPeakLowAge = this.FemaleThresholdPercentPeakLowAge;
                        this.MasterThresholdPercentPeakHighAge = this.FemaleThresholdPercentPeakHighAge;
                        this.MasterThresholdPercentPercentOf6Plus = this.FemaleThresholdPercentPercentOf6Plus;
                        #endregion
                        break;
                    case 3: //persons
                        #region
                        this.Master10yrPeakHighAge = this.Persons10yrPeakHighAge;
                        this.Master10yrPeakLowAge = this.Persons10yrPeakLowAge;
                        this.Master10yrPeakRange = this.Persons10yrPeakRange;
                        this.Master10yrPeakValue = this.Persons10yrPeakValue;
                        this.Master10yrPeakLowAge = this.Persons10yrPeakLowAge;
                        this.Master10yrPeakHighAge = this.Persons10yrPeakHighAge;
                        this.Master10yrPercentOf6Plus = this.Persons10yrPercentOf6Plus;

                        this.Master5yrPeakRange = this.Persons5yrPeakRange;
                        this.Master5yrPeakValue = this.Persons5yrPeakValue;
                        this.Master5yrPeakLowAge = this.Persons5yrPeakLowAge;
                        this.Master5yrPeakHighAge = this.Persons5yrPeakHighAge;
                        this.Master5yrPercentOf6Plus = this.Persons5yrPercentOf6Plus;

                        this.MasterThresholdPercentPeakRange = this.PersonsThresholdPercentPeakRange;
                        this.MasterThresholdPercentPeakValue = this.PersonsThresholdPercentPeakValue;
                        this.MasterThresholdPercentPeakLowAge = this.PersonsThresholdPercentPeakLowAge;
                        this.MasterThresholdPercentPeakHighAge = this.PersonsThresholdPercentPeakHighAge;
                        this.MasterThresholdPercentPercentOf6Plus = this.PersonThresholdPercentPercentOf6Plus;
                        #endregion
                        break;
                }
            }
            //****************************************************************************
            public class ReportAgeData
            {

                public int Age = 0;
                public int Gender = 0;
                public int CurrentEstimateValue = 0;
                public int PreviousEstimateValue = 0;
                public int DataType = 0;
                public ReportAgeData()
                {

                }

                public static ReportAgeData[] InitializeReportData(int lowAge, int highAge, CMM.IACData.Gender[] genderList)
                {
                    int totalAgeGroups = (highAge - lowAge) + 1;
                    totalAgeGroups = totalAgeGroups * genderList.Length;

                    int indexCounter = -1;
                    ReportAgeData[] ageDateList = new ReportAgeData[totalAgeGroups];
                    for (int genderCounter = 0; genderCounter < genderList.Length; genderCounter++)
                    {
                        CMM.IACData.Gender genderRecord = genderList[genderCounter];

                        for (int counter = lowAge; counter <= highAge; counter++)
                        {
                            indexCounter++;
                            ageDateList[indexCounter] = new ReportAgeData();
                            ageDateList[indexCounter].Age = counter;
                            ageDateList[indexCounter].Gender = genderRecord.GenderValue;
                        }
                    }

                    return ageDateList;
                }

                public static ReportAgeData FindRecord(ReportAgeData[] ageDataList, int ageValue, int genderValue)
                {
                    for (int reportCounter = 0; reportCounter < ageDataList.Length; reportCounter++)
                    {
                        CMM.IACData.ReportData.ReportAgeData reportAgeData = ageDataList[reportCounter];

                        if ((reportAgeData.Age == ageValue) && (reportAgeData.Gender == genderValue))
                        {
                            return reportAgeData;
                        }

                    }

                    CMM.IACData.ReportData.ReportAgeData noData = new ReportAgeData();

                    return noData;
                }
            }

            


            

        }


        public class Audit
        {
            public int NielsenCalendarID = 0;
            public int NielsenMarketID = 0;
            public int TallyDayPartStandardID = 0;
            public int NumRecords = 0;


            public Audit()
            {

            }

            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "IACData.LoadRecord(" + function + ")";

                try
                {

                    this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                    this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                    this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", localFunction));

                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
            public static NielsenCalendar[] NielsenCalendarAvailableList()
            {
                string localFunction = "IACData.NielsenCalendarAvailableList()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                NielsenCalendar[] list = null;

                try
                {

                    data.StoredProcedure = "IACData_Process";
                    data.AddParam("@Type", "iac-data-audit-calendar-list");
                    dt = data.GetData(true, localFunction);
                    list = new NielsenCalendar[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new NielsenCalendar();
                        list[rowCounter].LoadRecord(row, localFunction);
                        rowCounter++;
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


            public static IACData.Audit[] GetAuditData()
            {
                string localFunction = "IACData.AuditGetAuditData()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                IACData.Audit[] list = null;

                try
                {

                    data.StoredProcedure = "IACData_Process";
                    data.AddParam("@Type", "iac-data-audit-data-list");
                    dt = data.GetData(true, localFunction);
                    list = new IACData.Audit[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new IACData.Audit();
                        list[rowCounter].LoadRecord(row, localFunction);
                        rowCounter++;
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

            public static string GetMissingMarkets(CMM.NielsenMarket[] nielsenMarketList, CMM.IACData.Audit[] auditDataList, CMM.NielsenCalendar nielsenCalendar, int tallyDayPartStandardID)
            {
                string missingMarkets = "";

                //let's filter out the data
                CMM.IACData.Audit[] filterAuditDataList = Array.FindAll(auditDataList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);
                filterAuditDataList = Array.FindAll(filterAuditDataList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);

                CMM.NielsenMarket[] filterNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

                for (int counter = 0; counter < filterNielsenMarketList.Length; counter++)
                {
                    CMM.NielsenMarket nielsenMarket = filterNielsenMarketList[counter];
                    nielsenMarket.ValidRecord = false;

                    CMM.IACData.Audit[] filterMarketAuditDataList = Array.FindAll(filterAuditDataList, x => x.NielsenMarketID == nielsenMarket.NielsenMarketID);
                    if (filterMarketAuditDataList.Length > 0)
                    {
                        nielsenMarket.ValidRecord = true;
                    }

                    if (!nielsenMarket.ValidRecord)
                    {

                    }
                }

                filterNielsenMarketList = Array.FindAll(nielsenMarketList, x => x.ValidRecord == false);
                if (filterNielsenMarketList.Length > 0)
                {
                    CMM.Market[] cmmMarketList = CMM.Market.ListFromNielsenMarketList(filterNielsenMarketList);
                    
                    
                    for (int counter = 0; counter < cmmMarketList.Length; counter++)
                    {
                        CMM.Market cmmMarket = cmmMarketList[counter];
                        missingMarkets += cmmMarket.MarketName + "<br>";
                    }
                }

                return missingMarkets;



            }

        }

    }

}
