using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CMM
{
    public class Market
    {
        #region

        //****************************************************************************************************************       
        public const int MasterTableID = 5;
        //****************************************************************************************************************       

        public int MarketID = 0;
        public string MarketName = "";
        public int TimeZoneID = 0; //5.10.26
        public bool RecognizesDaylightSavings =  false;
        public string FocusGroupMarketName = "";
        public string Zipcode = "";
        public string DateAdded = null;
        public string AddedBy = "";
        public string SurveyMarketName = "";   //this is used by researchfm for sending out emails
        public bool HideInWorkFlow = false;
        public string WorkFlowMarketName = ""; //FID: 5599
        public int PPMReleaseDayOfWeek = 0; //7.11.11 -  8412
        public int MarketRegionID = 0;
        //Mediabase Value
        public int MediabaseMarketID = 0;

        //Nielsen values

        public int NielsenMarketID = 0; //FID: 5586



        public bool PullForTalentShowReport = false; //11.16.22  8655


        //Other
        public bool DownloadGSelectorCodingLogs = false; //fid:6878
        //for filtering
        public bool ShowMarket = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        public bool ValidRecord = false;
        #endregion

        #region
        public Market()
        {

        }
        public Market(long marketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-information");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, "Market.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Market.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("MarketID", marketID);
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
        #endregion

        #region

        public void LoadRecord(DataRow row)
        {
            try
            {
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.TimeZoneID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeZoneID"));
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                this.RecognizesDaylightSavings = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RecognizesDaylightSavings"));
                this.Zipcode = DatabaseConnect.DataRowField(row, "Zipcode");
                this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded"));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.SurveyMarketName = DatabaseConnect.DataRowField(row, "SurveyMarketName");
                this.HideInWorkFlow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideInWorkFlow"));
                this.WorkFlowMarketName = DatabaseConnect.DataRowField(row, "WorkFlowMarketName");

                this.PullForTalentShowReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PullForTalentShowReport"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));



                //nielsen data
                //dion_Delete  this.NielsenMarketRank = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketRank"));
                //dion_Delete     this.NielsenMarketName = DatabaseConnect.DataRowField(row, "NielsenMarketName");
                //dion_Delete      this.NielsenMarketCode = DatabaseConnect.DataRowField(row, "NielsenMarketCode");


                this.MarketRegionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketRegionID"));
                this.MediabaseMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseMarketID"));
                this.PPMReleaseDayOfWeek = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PPMReleaseDayOfWeek"));


                //dion_delete       this.MediabaseMarketName = DatabaseConnect.DataRowField(row, "MediabaseMarketName");

                this.DownloadGSelectorCodingLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DownloadGSelectorCodingLogs"));
                //Focus Group 
                this.FocusGroupMarketName = DatabaseConnect.DataRowField(row, "FocusGroupMarketName");
                if (string.IsNullOrEmpty(this.FocusGroupMarketName))
                {
                    this.FocusGroupMarketName = this.MarketName;
                }
            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("Market.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //get the previous value
            string previousValue = CMM.Data.GetData(Market.MasterTableID, fieldName, this.MarketID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(Market.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(Market.MasterTableID, fieldName, this.MarketID, fieldValue);

            //Process The Alerts
            if ((adminField.TrackChanges) && (trackChanges))
            {
                Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_MARKET, Globals.ALERT_TYPE_FIELD_CHANGE, 0, this.MarketID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }
        }
        public static string Update(int marketID, string fieldName, object fieldValue)
        {
            Market market = new Market(marketID);
            market.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.MarketName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the market");
            }

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-add");
                data.AddParam("@MarketName", this.MarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MarketID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MarketID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Market");
            }

        }
        public static string Remove(int marketID)
        {
            CMM.Market market = new CMM.Market(marketID);
            return market.Remove();
        }
        public string FocusGroupFullMarketName()
        {
            if (string.IsNullOrEmpty(this.FocusGroupMarketName))
            {
                this.FocusGroupMarketName = this.MarketName;
            }

            CMM.TimeZone timeZone = new TimeZone(this.TimeZoneID);
            return this.FocusGroupMarketName + " (" + timeZone.TimeZoneName + ")";

        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.MarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this market");
            }
            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-remove");
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static Market Find(string marketName)
        {

            Market[] marketList = Market.List();

            Market findMarket = new Market();

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                Market market = marketList[marketCounter];

                if (Functions.LowerCase(marketName) == Functions.LowerCase(market.MarketName))
                {
                    return market;
                }

            }


            MarketAlternateName[] alternaterMarketList = MarketAlternateName.List(0);
            for (int marketCounter = 0; marketCounter < alternaterMarketList.Length; marketCounter++)
            {
                MarketAlternateName marketAlternateName = alternaterMarketList[marketCounter];

                Console.WriteLine(Functions.LowerCase(marketAlternateName));
                if (Functions.LowerCase(marketAlternateName.AlternateName) == Functions.LowerCase(marketName))
                {
                    findMarket = new Market(marketAlternateName.MarketID);
                    return findMarket;
                }
            }
            return findMarket;
        }
        public static Market Find(Market[] marketList, int marketID)
        {
            CMM.Market market = new Market();
            market.MarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.Market checkMarket = marketList[marketCounter];
                if (checkMarket.MarketID == marketID)
                {
                    return checkMarket;
                }
            }
            return market;
        }
        public static Market Find(Market[] marketList, string marketName)
        {
            CMM.Market market = new Market();
            market.MarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.Market checkMarket = marketList[marketCounter];
                if (checkMarket.MarketName == marketName)
                {
                    return checkMarket;
                }
            }

            market = Market.SearchAlternate(marketName);

            return market;
        }

        public static Market FindByNielsenMarketID(Market[] marketList, int nielsenMarketID)
        {
            CMM.Market market = new Market();
            market.MarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.Market checkMarket = marketList[marketCounter];
                if (checkMarket.NielsenMarketID == nielsenMarketID)
                {
                    return checkMarket;
                }
            }
            return market;
        }
        public static Market FindByNielsenMarketCode(Market[] marketList, string nielsenMarketCode)
        {
            CMM.Market market = new Market();
            market.MarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.Market checkMarket = marketList[marketCounter];
                if (checkMarket.NielsenMarketID > 0)
                {
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(checkMarket.NielsenMarketID);

                    if (nielsenMarket.NielsenMarketCode == nielsenMarketCode)
                    {
                        return checkMarket;
                    }
                }
            }
            return market;
        }

        public static Station[] StationList(int marketID, bool basicData = true)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stations = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-station-list");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, "Market.StationList");
                stations = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stations[counter] = new Station();
                    stations[counter].LoadRecord(row, basicData, "OwnerName, Format");
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return stations;

        }

        public static Market[] SetValidStatus(CMM.Market[] cmmMarketList, bool validStatus)
        {
            for (int counter = 0; counter < cmmMarketList.Length; counter++)
            {
                CMM.Market cmmMarket = cmmMarketList[counter];
                cmmMarket.ValidRecord = validStatus;
            }

            return cmmMarketList;
        }
        public static Market[] ListFromStationList(Station[] stationList)
        {
            // List with duplicate elements.
            List<int> list = new List<int>();

            Market[] marketList = new Market[0];

            //make sure we only have those stations we want to show
            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            //loop through each station
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];

                //add the format to the list

                list.Add(station.MarketID);
            }

            // no get the distinct list
            List<int> distinctList = list.Distinct().ToList();

            marketList = new Market[distinctList.Count];

            int marketCounter = 0;
            foreach (int marketID in distinctList)
            {
                marketList[marketCounter] = new Market(marketID);
                marketCounter++;
            }

            //sort by Survey Panel ID
            Array.Sort(marketList, delegate (Market x, Market y) { return x.MarketName.CompareTo(y.MarketName); });

            return marketList;

        }

        public static Market[] ListFromNielsenMarketList(CMM.NielsenMarket[] nielsenMarketList)
        {
            CMM.Market[] cmmMarketList = Market.List();

            for (int cmmMarketCounter = 0; cmmMarketCounter < cmmMarketList.Length; cmmMarketCounter++)
            {
                CMM.Market cmmMarket = cmmMarketList[cmmMarketCounter];
                cmmMarket.ValidRecord = false;

                for (int nielsenCounter = 0; nielsenCounter < nielsenMarketList.Length; nielsenCounter++)
                {
                    CMM.NielsenMarket nielsenMarket = nielsenMarketList[nielsenCounter];

                    if (cmmMarket.NielsenMarketID == nielsenMarket.NielsenMarketID)
                    {
                        cmmMarket.ValidRecord = true;
                        break;
                    }
                }
            }

            //make sure we only have those stations we want to show
            cmmMarketList = Array.FindAll(cmmMarketList, x => x.ValidRecord == true);

            return cmmMarketList;

        }
        public static Station[] StationListByFrequency(int marketID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stations = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-station-list-by-frequency");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, "Market.StationListByFrequency");
                stations = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stations[counter] = new Station();

                    stations[counter].StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                    stations[counter].StationName = DatabaseConnect.DataRowField(row, "StationName");
                    stations[counter].Frequency = DatabaseConnect.DataRowField(row, "Station_Frequency");
                    stations[counter].Slogan = DatabaseConnect.DataRowField(row, "Station_Slogan");
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return stations;

        }
        public static Station[] StationListForTemplate(int marketID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] stations = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-station-list-for-template");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, "Market.StationListForTemplate");
                stations = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stations[counter] = new Station();
                    stations[counter].LoadRecord(row, false);

                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return stations;

        }
        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.Market.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static Market[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market[] markets = new Market[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-list");
                dt = data.GetData(true, "Market.List");
                markets = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    markets[counter] = new Market();
                    markets[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return markets;

        }
        public static Market[] ListWithProjects()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market[] markets = new Market[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-list-with-projects");
                dt = data.GetData(true, "Market.List");
                markets = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    markets[counter] = new Market();
                    markets[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return markets;

        }
        public static Market[] List(int projectTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market[] markets = new Market[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-list-by-projecttype");
                data.AddParam("@ProjectTypeID", projectTypeID);
                dt = data.GetData(true, "Market.List(projectTypeID)");
                markets = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    markets[counter] = new Market();
                    markets[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return markets;

        }
        public static Market Get(Market[] marketList, int marketID)
        {
            Market market = null;

            for (int counter = 0; counter < marketList.Length; counter++)
            {
                Market findMarket = marketList[counter];

                if (marketID == findMarket.MarketID)
                {
                    return findMarket;
                }
            }


            return market;
        }
        public static DropDownData[] DropDownList()
        {
            CMM.Market[] markets = Market.List();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[markets.Length];

            for (int counter = 0; counter < markets.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = markets[counter].MarketID.ToString();
                dropDownList[counter].DropDownDescription = markets[counter].MarketName;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownListSearch(string searchText, string headerText = "", int findMarketID = 0)
        {
            Market[] marketList = Market.Search(searchText);
            DropDownData[] dropDownlist = DropDownList(marketList, headerText);

            if (findMarketID == 0)
            {
                return dropDownlist;
            }

            bool foundMarketID = false;
            for (int counter = 0; counter < dropDownlist.Length; counter++)
            {
                DropDownData option = dropDownlist[counter];
                if (option.DropDownValue == findMarketID.ToString())
                {
                    foundMarketID = true;
                    break;
                }
            }

            //if the option is in the list return the list
            if (foundMarketID)
            {
                return dropDownlist;
            }

            int listCounter = 0;

            DropDownData[] dropDownlistNew = new DropDownData[dropDownlist.Length + 1];
            Market market = new Market(findMarketID);

            dropDownlistNew[listCounter] = new DropDownData();
            dropDownlistNew[listCounter].DropDownValue = market.MarketID.ToString();
            dropDownlistNew[listCounter].DropDownDescription = market.MarketName;
            listCounter++;

            for (int counter = 0; counter < dropDownlist.Length; counter++)
            {
                DropDownData dropDownData = dropDownlist[counter];

                dropDownlistNew[listCounter] = new DropDownData();
                dropDownlistNew[listCounter].DropDownValue = dropDownData.DropDownValue;
                dropDownlistNew[listCounter].DropDownDescription = dropDownData.DropDownDescription;
                listCounter++;
            }

            return dropDownlistNew;
        }
        public static DropDownData[] DropDownList(Market[] marketList = null, string headerText = "")
        {
            int recordCounter = 0;
            if (marketList == null)
            {
                marketList = Market.List();
            }

            CMM.DropDownData[] dropDownList = null;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new CMM.DropDownData[marketList.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[marketList.Length];
            }


            for (int counter = 0; counter < marketList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = marketList[counter].MarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = marketList[counter].MarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDownList(int projectTypeID)
        {
            CMM.Market[] markets = Market.List(projectTypeID);
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[markets.Length];

            for (int counter = 0; counter < markets.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = markets[counter].MarketID.ToString();
                dropDownList[counter].DropDownDescription = markets[counter].MarketName;
            }

            return dropDownList;

        }

        public string Link(string caption = "", bool newPage = false, bool showHref = true)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Market(this.MarketID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.Market(this.MarketID, this.MarketName, showHref, newPage);
            }
        }

        public static Market SearchAlternate(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market market = new Market();


            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-search-alternate");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Market.Search");
                foreach (DataRow row in dt.Rows)
                {
                    market = new Market();
                    market.LoadRecord(row);
                    break;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return market;

        }
        public static Market[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market[] marketList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Market.Search");
                marketList = new Market[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    marketList[counter] = new Market();
                    marketList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return marketList;

        }

        public Market.MarketProjects[] ProjectList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market.MarketProjects[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Market_Process";
                data.AddParam("@Type", "market-project-list");
                data.AddParam("@MarketID", this.MarketID);
                dt = data.GetData(true, "Market.ProjectList");
                theList = new Market.MarketProjects[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Market.MarketProjects();
                    theList[counter].LoadRecord(row);

                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return theList;
        }
        public class MarketJobs
        {

            public int PersonnelJobID = 0;
            //   public stringJobTitle = "";
            public int JobTitleID = 0;
            public int PersonnelID = 0;
            public string PersonnelName = "";
            public string PersonnelEmail = "";
            public string AddedBy = "";

            public MarketJobs() { }

            public void LoadRecord(DataRow row)
            {

                try
                {
                    this.PersonnelJobID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelJobID", "StationJobs.LoadData"));
                    //    this.JobTitle = DatabaseConnect.DataRowField(row, "JobTitle", "StationJobs.LoadData");
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "StationJobs.LoadData"));
                    this.JobTitleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "JobTitleID", "StationJobs.LoadData"));
                    this.PersonnelName = DatabaseConnect.DataRowField(row, "Name", "StationJobs.LoadData");
                    this.PersonnelEmail = DatabaseConnect.DataRowField(row, "Email", "StationJobs.LoadData");
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", "StationJobs.LoadData");

                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("MarketJobs.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }
        public class MarketProjects
        {

            public int SalesOrderID = 0;
            public string SalesOrderName = "";
            public string SalesOrderYear = "";
            public string ProjectType = "";

            public MarketProjects() { }

            public void LoadRecord(DataRow row)
            {

                try
                {

                    this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID", "MarketProjects.LoadData"));
                    this.SalesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "SalesOrderName.LoadData");
                    this.SalesOrderYear = DatabaseConnect.DataRowField(row, "SalesOrderYear", "MarketProjects.LoadData");
                    this.ProjectType = DatabaseConnect.DataRowField(row, "ProjectTypeName", "MarketProjects.LoadData");
                }
                catch (Exception ex)
                {
                    Log log = new Log("MarketProjects.LoadData", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }



        public class MarketAlternateName
        {

            #region
            /*************************************************************************/
            public const int MasterTableID = 519;
            /*************************************************************************/

            public int MarketAlternateNameID = 0;
            public int MarketID = 0;
            public string AlternateName = "";
            public string DateAdded = "";
            public string AddedBy = "";

            /*************************************************************************/
            public bool ValidRecord = false;

            #endregion

            #region
            public MarketAlternateName(int marketAlternateNameID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MarketAlternateName(int)";

                try
                {
                    data.StoredProcedure = "MarketAlternateName_Process";
                    data.AddParam("@Type", "market-alternate-name-information");
                    data.AddParam("@MarketAlternateNameID", marketAlternateNameID);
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
                    log.AddNote("marketAlternateNameID", marketAlternateNameID);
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
            public MarketAlternateName()
            {

            }
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "MarketAlternateName.LoadRecord(" + function + ")";

                try
                {
                    this.MarketAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketAlternateNameID", localFunction));
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));
                    this.AlternateName = DatabaseConnect.DataRowField(row, "AlternateName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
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
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MarketAlternateName.MasterTableID, fieldName, this.MarketAlternateNameID, fieldValue, trackChanges);
            }
            public static string Update(int marketAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MarketAlternateName record = new MarketAlternateName(marketAlternateNameID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static void Remove(int marketAlternateNameID)
            {
                MarketAlternateName record = new MarketAlternateName(marketAlternateNameID);
                record.Remove();
            }
            public void Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public string Add()
            {
                string localFunction = "StationCompetitor.Add()";

                if (this.MarketID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select a market");
                }

                if (String.IsNullOrEmpty(this.AlternateName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter an altername name");
                }

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "MarketAlternateName_Process";
                    data.AddParam("@Type", "market-alternate-name-add");
                    data.AddParam("@MarketID", this.MarketID);
                    data.AddParam("@AlternateName", this.AlternateName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.MarketAlternateNameID = data.NewID(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.MarketAlternateNameID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.MarketAlternateNameID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
                }


            }

            #endregion

            #region
            public static MarketAlternateName[] List(int marketID)
            {
                string localFunction = "MarketAlternateName.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                MarketAlternateName[] list = null;

                try
                {

                    data.StoredProcedure = "MarketAlternateName_Process";
                    data.AddParam("@Type", "market-alternate-name-list");
                    data.AddParam("@MarketID", marketID);
                    dt = data.GetData(true, localFunction);
                    list = new MarketAlternateName[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new MarketAlternateName();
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
            #endregion
        }
        #endregion



    } //class Market


}	//namespcae CMM