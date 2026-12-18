
using System;
using System.Data;

namespace CMM
{
    public class Zipcode
    {

        public string ZipCode = "";
        public int MarketID = 0;

        public Zipcode()
        { }

        public void LoadRecord(DataRow row, bool basicData = false, string additionalFields = "")
        {

            try
            {


                this.ZipCode = DatabaseConnect.DataRowField(row, "ZipCode");
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));


            }
            catch (Exception ex)
            {
                Log log = new Log("ZipCod.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************

        public static void AddList(int marketID, string zipCodeList)
        {
            string[] zipCodeArray = Functions.Split(zipCodeList, "line");
            bool foundZipCodes = false;

            for (int counter = 0; counter < zipCodeArray.Length; counter++)
            {
                string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                if (!string.IsNullOrEmpty(zipCode))
                {
                    foundZipCodes = true;
                    break;
                }
            }

            if (!foundZipCodes)
            {
                zipCodeArray = Functions.Split(zipCodeList, ";");                
            }

            for (int counter = 0; counter < zipCodeArray.Length; counter++)
            {
                string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                if (!string.IsNullOrEmpty(zipCode))
                {
                    Add(marketID, zipCode);
                }
            }

        }
        public static void Add(int marketID, string zipCode)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (marketID == 0)
            {
                return;
            }
            try
            {

                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "zipcode-add");
                data.AddParam("@Zipcode", zipCode);
                data.AddParam("@MarketID", marketID);
                data.Execute();
            }
            catch (Exception ex)
            {


            }
            finally
            {
                data.Dispose();
            }
        }


        public static void RemoveList(int marketID, string zipCodeList)
        {
            string[] zipCodeArray = null;
            bool foundZipCodes = false;

            if (!foundZipCodes)
            {
                zipCodeArray = Functions.Split(zipCodeList, ";");
                for (int counter = 0; counter < zipCodeArray.Length; counter++)
                {
                    string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                    if (zipCode.Length == 5)
                    {
                        foundZipCodes = true;
                    }                   
                }
            }

            if (!foundZipCodes)
            {
                zipCodeArray = Functions.Split(zipCodeList, ",");
                for (int counter = 0; counter < zipCodeArray.Length; counter++)
                {
                    string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                    if (zipCode.Length == 5)
                    {
                        foundZipCodes = true;
                    }
                }

            }

            if (!foundZipCodes)
            {
                zipCodeArray = Functions.Split(zipCodeList, "line");
                for (int counter = 0; counter < zipCodeArray.Length; counter++)
                {
                    string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                    if (zipCode.Length == 5)
                    {
                        foundZipCodes = true;
                    }
                }

            }

            for (int counter = 0; counter < zipCodeArray.Length; counter++)
            {
                string zipCode = Functions.cmm_cstr(zipCodeArray[counter]);
                if (!string.IsNullOrEmpty(zipCode))
                {
                    Remove(marketID, zipCode);
                }
            }

        }
        public static void Remove(int marketID, string zipCode)
        {
            string localFunction = "Zipcode.Remove()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "zipcode-remove");
                data.AddParam("@Zipcode", zipCode);
                data.AddParam("@MarketID", marketID);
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

        public static Zipcode[] ListByMarket(int marketiD)
        {
            Zipcode[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "zipcode-list-by-market");
                data.AddParam("@MarketID", marketiD);
                dt = data.GetData(true, "ZipCode.ListByMarket");
                theList = new Zipcode[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Zipcode();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station.ProjectList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            return theList;
        }

        public static Zipcode[] FullList()
        {
            Zipcode[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "zipcode-list-all");
                dt = data.GetData(true, "ZipCode.ListByMarket");
                theList = new Zipcode[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Zipcode();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Station.ProjectList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            return theList;
        }

        public static Market[] FindMarkets(CMM.Market[] cmmMarketList, Zipcode[] fullZipCodeList, string zipCode, int marketID)
        {
            //get list of markets for this zipcode
            Zipcode[] filteredZipcodeList = Array.FindAll(fullZipCodeList, x => x.ZipCode == zipCode);
            Market[] filteredMarketList = Array.FindAll(cmmMarketList, x => x.MarketID > 0);


            //reset all the markets
            for (int counter = 0; counter < filteredMarketList.Length; counter++)
            {
                CMM.Market cmmMarket= filteredMarketList[counter];
                cmmMarket.ValidRecord = false;

                for (int zipCounter = 0; zipCounter < filteredZipcodeList.Length; zipCounter++)
                {
                    Zipcode zipcode = filteredZipcodeList[zipCounter];
                    if (zipcode.MarketID == cmmMarket.MarketID)
                    {
                        cmmMarket.ValidRecord = true;
                    }
                }
            }

            filteredMarketList = Array.FindAll(filteredMarketList, x => x.ValidRecord);


            if (marketID > 0)
            {
                filteredMarketList = Array.FindAll(filteredMarketList, x => x.MarketID != marketID);
            }

            return filteredMarketList;

        }


        #region

        public static int GetMarketID(string zipCode, int projectID)
        {
            int marketID = 0;
            SurveyMarket[] surveyMarketList = SurveyMarket.List(projectID);

            if (surveyMarketList.Length > 0)
            {
                CMM.Zipcode[] zipCodeList = Zipcode.FullList();
                zipCodeList = Array.FindAll(zipCodeList, x => x.ZipCode == zipCode);

                for (int marketCounter = 0; marketCounter < surveyMarketList.Length; marketCounter++)
                {
                    //get the market
                    SurveyMarket surveyMarket = surveyMarketList[marketCounter];

                    for (int counter = 0; counter < zipCodeList.Length; counter++)
                    {
                        CMM.Zipcode checkZipcode = zipCodeList[counter];
                        if (checkZipcode.MarketID == surveyMarket.MarketID)
                        {
                            return surveyMarket.MarketID;
                        }
                    }
                }
            }

            ///otherwise get the market
            marketID = GetMarketID(zipCode);

            return marketID;
        }
        public static int GetMarketID(string _zipcode)
        {

            DatabaseConnect data = new DatabaseConnect();
            int _marketID = 0;

            try
            {
               
                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "zipcode-information");
                data.AddParam("@Zipcode", _zipcode);
                _marketID = Functions.cmm_cint(data.GetField("MarketID",true,"MarketID"));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CMM.Zipcode", Functions.WebsiteRootLocation());
                log.AddNote("Zipcode", _zipcode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return _marketID;
        }

        public static string DION_MarketName(string _zipcode)
        {
            int _marketID = GetMarketID(_zipcode);
            Market _market = new Market(_marketID);

            return _market.MarketName;
        }


        public static string CountyIDs(string _zipcode)
        {
            //*dion old name = Zipcode_CountyIDs

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt;

            string _countyIDs = "";
            int counter = 0;
            try
            {
               
                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "countyid-by-zip");
                data.AddParam("@Zipcode", Functions.cmm_left(_zipcode,5));
                dt = data.GetData(true, "Zip.CountIDs");

                foreach(DataRow row in dt.Rows)
                {
                    //increment the counter
                    counter++;

                    //if we are greater than the first one
                    //add a comma before we add the next county
                    if (counter > 1)
                    {
                        _countyIDs += ",";
                    }

                    _countyIDs += row["CountyID"];


                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CMM.CountyIDs", Functions.WebsiteRootLocation());
                log.AddNote("Zipcode", _zipcode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return _countyIDs;                         
        }

        public static string CountyNames(string _zipcode)
        {
            //*dion old name = Zipcode_CountyNames

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt;

            string _countyList = "";
            int counter = 0;
            try
            {
               
                data.StoredProcedure = "Zipcode_Process";
                data.AddParam("@Type", "countyname-by-zip");
                data.AddParam("@Zipcode", Functions.cmm_left(_zipcode, 5));
                dt = data.GetData(true, "Zip.CountryName");

                foreach (DataRow row in dt.Rows)
                {
                    //increment the counter
                    counter++;

                    //if we are greater than the first one
                    //add a comma before we add the next county
                    if (counter > 1)
                    {
                        _countyList += ",";
                    }

                    _countyList += row["County"];


                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CMM.CountyNames", Functions.WebsiteRootLocation());
                log.AddNote("Zipcode", _zipcode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return _countyList;
        }

        #endregion
    }
}
