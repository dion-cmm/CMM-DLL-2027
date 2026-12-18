using System;
using System.Data;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

namespace CMM
{

    public class Mediabase
    {
        /*******************************************************************************************************/
        public const int DAYPART_DP1 = 1; //12am - 6am
        public const int DAYPART_DP2 = 2; //6am-10am
        public const int DAYPART_DP3 = 3; //10am-3pm
        public const int DAYPART_DP4 = 4; //3pm-7pm
        public const int DAYPART_DP5 = 5;
        public const int DAYPART_ALLDAY = 6;
        public const int DAYPART_6AM7PM = 7;
        public const int DAYPART_NONOVERNIGHT = 8;
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public Mediabase()
        {
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        /* List of DayPart Functions
        /*******************************************************************************************************/
        public static string DayPartName(int dayPartType)
        {
            string dayPartName = "";

            switch (dayPartType)
            {
                case Mediabase.DAYPART_ALLDAY:
                    dayPartName = "Mid-Mid";
                    break;
                case Mediabase.DAYPART_NONOVERNIGHT:
                    dayPartName = "6am-Mid";
                    break;
                case Mediabase.DAYPART_6AM7PM:
                    dayPartName = "6am-7pm";
                    break;
                case Mediabase.DAYPART_DP1:
                    dayPartName = "Mid-6am";
                    break;
                case Mediabase.DAYPART_DP2:
                    dayPartName = "6am-10am";
                    break;
                case Mediabase.DAYPART_DP3:
                    dayPartName = "10am-3pm";
                    break;
                case Mediabase.DAYPART_DP4:
                    dayPartName = "3pm-7pm";
                    break;
                case Mediabase.DAYPART_DP5:
                    dayPartName = "7pm-Mid";
                    break;
            }



            return dayPartName;
        }
        public static int ComputeDayPart(string mondte)
        {
            int dayPart = 0;

            try
            {
                //let's see if it's an actual date
                bool isDate = DateTime.TryParse(mondte, out DateTime time);

                if (!isDate)
                {
                    string[] splitData = Functions.Split(mondte, "T");
                    try
                    {
                        time = DateTime.ParseExact(splitData[1], "HH:mm:ss", CultureInfo.InvariantCulture);
                        isDate = true;
                    }
                    catch
                    {
                        isDate = false;
                    }

                }

                if (!isDate)
                {
                    return dayPart;
                }

                //check for daypart 1
                TimeSpan start = TimeSpan.Parse("0:00:00");
                TimeSpan end = TimeSpan.Parse("05:59:59");
                TimeSpan now = new TimeSpan(time.Hour, time.Minute, time.Second);
                if ((now > start) && (now < end))
                {
                    dayPart = 1;
                    return dayPart;
                }

                //day part 2
                start = TimeSpan.Parse("6:00:00");
                end = TimeSpan.Parse("09:59:59"); //10am               
                if ((now > start) && (now < end))
                {
                    dayPart = 2;
                    return dayPart;
                }

                //day part 3
                start = TimeSpan.Parse("10:00:00");
                end = TimeSpan.Parse("14:59:59"); //3pm              
                if ((now > start) && (now < end))
                {
                    dayPart = 3;
                    return dayPart;
                }

                //day part 4
                start = TimeSpan.Parse("15:00:00");
                end = TimeSpan.Parse("18:59:59"); //7pm              
                if ((now > start) && (now < end))
                {
                    dayPart = 4;
                    return dayPart;
                }

                //day part 5 (7pm=12_
                start = TimeSpan.Parse("19:00:00");
                end = TimeSpan.Parse("23:59:59"); //mid             
                if ((now > start) && (now < end))
                {
                    dayPart = 5;
                    return dayPart;
                }


            }
            finally
            {

            }



            return dayPart;

        }
        public static string ComputeDayTimeString(string mondte)
        {

            try
            {
                //let's see if it's an actual date
                bool isDate = DateTime.TryParse(mondte, out DateTime time);

                if (isDate)
                {
                    return time.ToString();
                }
            }
            finally
            {

            }



            return "";

        }
        public static int ComputeSpinsAll(int dp1, int dp2, int dp3, int dp4, int dp5)
        {
            if (dp1 < 0) { dp1 = 0; }
            if (dp2 < 0) { dp2 = 0; }
            if (dp3 < 0) { dp3 = 0; }
            if (dp4 < 0) { dp4 = 0; }
            if (dp5 < 0) { dp5 = 0; }

            int totalSpins = dp1 + dp2 + dp3 + dp4 + dp5;

            if (totalSpins < 0)
            {
                totalSpins = 0;
            }
            return totalSpins;
        }
        public static int ComputeSpins6aMid(int dp1, int dp2, int dp3, int dp4, int dp5)
        {
            if (dp1 < 0) { dp1 = 0; }
            if (dp2 < 0) { dp2 = 0; }
            if (dp3 < 0) { dp3 = 0; }
            if (dp4 < 0) { dp4 = 0; }
            if (dp5 < 0) { dp5 = 0; }

            int totalSpins = dp2 + dp3 + dp4 + dp5;
            if (totalSpins < 0)
            {
                totalSpins = 0;
            }
            return totalSpins;
        }
        public static int ComputeSpins6a7p(int dp1, int dp2, int dp3, int dp4, int dp5)
        {
            if (dp1 < 0) { dp1 = 0; }
            if (dp2 < 0) { dp2 = 0; }
            if (dp3 < 0) { dp3 = 0; }
            if (dp4 < 0) { dp4 = 0; }
            if (dp5 < 0) { dp5 = 0; }

            int totalSpins = dp2 + dp3 + dp4;
            if (totalSpins < 0)
            {
                totalSpins = 0;
            }
            return totalSpins;
        }
        public static int ComputeSpinsCustom(bool doDP1, int dp1, bool doDP2, int dp2, bool doDP3, int dp3, bool doDP4, int dp4, bool doDP5, int dp5)
        {
            if (!doDP1)
            {
                dp1 = 0;
            }

            if (!doDP2)
            {
                dp2 = 0;
            }

            if (!doDP3)
            {
                dp3 = 0;
            }

            if (!doDP4)
            {
                dp4 = 0;
            }

            if (!doDP5)
            {
                dp5 = 0;
            }

            int totalSpins = dp1 + dp2 + dp3 + dp4 + dp5;
            if (totalSpins < 0)
            {
                totalSpins = 0;
            }
            return totalSpins;
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static Format[] AvailableFormatList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Mediabase_Process";
                data.AddParam("@Type", "mediabase-available-format-list");
                dt = data.GetData(true, "AvailableFormatList");
                theList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("AvailableFormatList", Functions.WebsiteRootLocation());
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
        public static Market[] AvailableMarketList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Market[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Mediabase_Process";
                data.AddParam("@Type", "mediabase-available-market-list");
                dt = data.GetData(true, "AvailableMarketList");
                theList = new Market[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Market();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("AvailableMarketList", Functions.WebsiteRootLocation());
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
        /*******************************************************************************************************/

      

       


        
        /****************************************************************************************************/
        public class MediabaseFormat
        {
            /*************************************************************************/
            public const int MasterTableID = 351;
            /*************************************************************************/

            /*************************************************************************/
            public int MediabaseFormatID = 0;
            public string MediabaseFormatCode = "";
            public string MediabaseFormatName= "";
            public int CMMFormatID = 0;
            public bool NewRecord = false;
            public bool CurrentRecord = true;
            public string DateAdded = "";
            public bool AllowForCornerstoneReport = false;
            public bool ActualMediabaseFormat = false; //7855
            public bool TrackAirplayLogs = false;   //3.5.22 - 7996
            public bool ProcessRankData = false;
            public bool HasSpokeAnalysis = false;

            public bool ValidRecord = false;

            //for rendering 1.20.26
            public CMM.FieldDataRendering FieldDataRendering = null;

            /*************************************************************************/

            /*************************************************************************/
            public MediabaseFormat()
            {
            }
            public MediabaseFormat(int mediabaseFormatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MediabaseFormat(int)";
                try
                {

                    data.StoredProcedure = "MediabaseFormat_Process";
                    data.AddParam("@Type", "mediabase-format-information");
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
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
                string localFunction = "MediabaseFormat.LoadRecord(" + function + ")";
                try
                {
                    this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", localFunction));
                    this.MediabaseFormatCode = DatabaseConnect.DataRowField(row, "MediabaseFormatCode", localFunction);
                    this.MediabaseFormatName = DatabaseConnect.DataRowField(row, "MediabaseFormatName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID", localFunction));
                    this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));
                    this.CurrentRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentRecord", localFunction));
                    this.AllowForCornerstoneReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowForCornerstoneReport", localFunction));
                    this.ActualMediabaseFormat = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ActualMediabaseFormat", localFunction));
                    this.TrackAirplayLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackAirplayLogs", localFunction));
                    this.ProcessRankData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessRankData", localFunction));
                    this.HasSpokeAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasSpokeAnalysis", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MediabaseFormat.MasterTableID, fieldName, this.MediabaseFormatID, fieldValue);
            }
            public static void Update(int mediabaseFormatID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MediabaseFormat mediabaseFormat = new MediabaseFormat(mediabaseFormatID);
                mediabaseFormat.Update(fieldName, fieldValue, trackChanges);
            }
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                
                try
                {

                    data.StoredProcedure = "MediabaseFormat_Process";
                    data.AddParam("@Type", "mediabase-format-add");
                    data.AddParam("@MediabaseFormatCode", this.MediabaseFormatCode);
                    data.AddParam("@MediabaseFormatName", this.MediabaseFormatName);
                    this.MediabaseFormatID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, this.MediabaseFormatID.ToString());                
            }
            /*************************************************************************/

            public static MediabaseFormat[] ListFromStationList(Station[] stationList)
            {
                // List with duplicate elements.
                List<int> list = new List<int>();

                MediabaseFormat[] formatList = new MediabaseFormat[0];

                //make sure we only have those stations we want to show
                stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

                //loop through each station
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];

                    //add the format to the list
                    CMM.Mediabase.MediabaseStation mediabaseStation = new MediabaseStation(station.MediabaseStationID);
                    //dion - figure out how to make this easier

                    list.Add(mediabaseStation.MediabaseFormatID);
                }

                // no get the distinct list
                List<int> distinctList = list.Distinct().ToList();

                formatList = new MediabaseFormat[distinctList.Count];

                int formatCounter = 0;
                foreach (int mediabaseFormatID in distinctList)
                {
                    formatList[formatCounter] = new MediabaseFormat(mediabaseFormatID);
                    formatCounter++;
                }

                //sort by Survey Panel ID
                Array.Sort(formatList, delegate (MediabaseFormat x, MediabaseFormat y) { return x.MediabaseFormatName.CompareTo(y.MediabaseFormatName); });

                return formatList;

            }
            /*************************************************************************/
            public string Link(string caption = "")
            {
                if (!string.IsNullOrEmpty(caption))
                {
                    return CMM.Links.MediabaseFormat(this.MediabaseFormatID, caption);
                }
                else
                {
                    return CMM.Links.MediabaseFormat(this.MediabaseFormatID, this.MediabaseFormatName);
                }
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
                    fieldID = AdminField.GetFieldID(CMM.Mediabase.MediabaseFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediabaseFormatID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************
            public static MediabaseFormat[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseFormat[] list = null;
                int counter = 0;
                string localFunction = "MediabaseFormat.List()";

                try
                {

                    data.StoredProcedure = "MediabaseFormat_Process";
                    data.AddParam("@Type", "mediabase-format-list");
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseFormat[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseFormat();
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
            public static DropDownData[] DropDownList(MediabaseFormat[] list = null, string headerText = "")
            {
                DropDownData[] dropDownList = null;
                int recordCounter = 0;
                if (list == null)
                {
                    list = MediabaseFormat.List();
                }


                if (!string.IsNullOrEmpty(headerText))
                {
                     dropDownList = new DropDownData[list.Length + 1];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = "0";
                    dropDownList[recordCounter].DropDownDescription = headerText;
                    recordCounter++;
                }
                else
                {
                    dropDownList = new DropDownData[list.Length];
                }


                for (int counter = 0; counter < list.Length; counter++)
                {
                    MediabaseFormat mediabaseFormat = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = mediabaseFormat.MediabaseFormatID.ToString();
                    dropDownList[recordCounter].DropDownDescription = mediabaseFormat.MediabaseFormatName;
                    recordCounter++;
                }

                return dropDownList;

            }
            public static void ResetRecords()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "MediabaseFormat_Process";
                    data.AddParam("@Type", "mediabase-format-reset-records");
                    data.Execute();
                }                
                finally
                {
                    data.Dispose();
                }

            }
            public static MediabaseFormat FindByCode(MediabaseFormat[] formatList, string formatCode)
            {
                MediabaseFormat findMediabaseFormat = new MediabaseFormat();

                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    MediabaseFormat checkFormat = formatList[formatCounter];
                    if (checkFormat.MediabaseFormatCode == formatCode)
                    {
                        return checkFormat;
                    }
                }

                return findMediabaseFormat;
            }
            public static MediabaseFormat FindByName(MediabaseFormat[] formatList, string formatName)
            {
                MediabaseFormat findMediabaseFormat = new MediabaseFormat();

                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    MediabaseFormat checkFormat = formatList[formatCounter];
                    if (checkFormat.MediabaseFormatName == formatName)
                    {
                        return checkFormat;
                    }
                }

                return findMediabaseFormat;
            }
            public static MediabaseFormat FindByID(MediabaseFormat[] formatList, int mediabaseFormatID)
            {
                MediabaseFormat findMediabaseFormat = new MediabaseFormat();

                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    MediabaseFormat checkFormat = formatList[formatCounter];
                    if (checkFormat.MediabaseFormatID == mediabaseFormatID)
                    {
                        return checkFormat;
                    }
                }

                return findMediabaseFormat;
            }
            public static CMM.Station[] DION_DELETE_CMMStationList(int mediabaseFormatID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] theList = null;
                int counter = 0;
                string localFunction = "Mediabase.MediabaseFormat.CMMStationList";
                try
                {

                    data.StoredProcedure = "MediabaseFormat_Process";
                    data.AddParam("@Type", "cmm-station-list-by-mediabase-formatid");
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                    dt = data.GetData(true, "MediabaseFormat.CMMStationList");
                    theList = new Station[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new Station();
                        theList[counter].LoadRecord(row);
                        theList[counter].MediabaseFormatInformation.LoadRecord(row, localFunction);
                        theList[counter].MarketInformation.LoadRecord(row);
                        theList[counter].OwnerInformation.LoadRecord(row);
                        counter++;
                    }

                }
                catch (Exception ex)
                {

                    Log log = new Log("Format.StationList", Functions.WebsiteRootLocation());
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
            /*************************************************************************/
        }

        /****************************************************************************************************/
      

        /****************************************************************************************************/
        public class MediabaseStation
        {
            /*************************************************************************/
            public const int MasterTableID = 353;
            /*************************************************************************/

            /*************************************************************************/
            public int MediabaseStationID = 0;
            public string MediabaseStationName = "";
            public int MediabaseMarketID = 0;
            public int MediabaseFormatID = 0;
            public int MediabaseOwnerID = 0;
            public bool NewRecord = false;
            public bool CurrentRecord = true;
            public string DateAdded = "";
            public string LastUpdated = ""; //from the spins pull
            public bool CheckAirplayLogs = false;
            public bool OverrideCheckAirplayLogs = false;

            public bool ProcessFirstMonitoredRecords = false;
            public string LastSpinsToDate = "";
            public string LastSpinDate = "";
            public string LastManualSpinsToDate = "";
            public bool ManualProcessRunning = false;

            //
            public bool RecordProcessed = false;

            //for rendering 1.20.26
            public CMM.FieldDataRendering FieldDataRendering = null;

            /*************************************************************************/

            /*************************************************************************/
            public MediabaseStation()
            {
            }
            public MediabaseStation(int mediabaseStationID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MediabaseStation(int)";
                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-information");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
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
                string localFunction = "MediabaseStation.LoadRecord(" + function + ")";
                try
                {
                    this.MediabaseStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseStationID", localFunction));
                    this.MediabaseStationName = DatabaseConnect.DataRowField(row, "MediabaseStationName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.MediabaseFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseFormatID", localFunction));
                    this.MediabaseMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseMarketID", localFunction));
                    this.MediabaseOwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseOwnerID", localFunction));
                    this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));
                    this.CurrentRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentRecord", localFunction));
                    this.CheckAirplayLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CheckAirplayLogs", localFunction));
                    this.OverrideCheckAirplayLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OverrideCheckAirplayLogs", localFunction));
                    this.ProcessFirstMonitoredRecords = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessFirstMonitoredRecords", localFunction));
                    this.LastSpinsToDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastSpinsToDate", localFunction));
                    this.LastUpdated = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastUpdated", localFunction));
                    this.LastSpinDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastSpinDate", localFunction));
                    this.LastManualSpinsToDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastManualSpinsToDate", localFunction));
                    this.ManualProcessRunning = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ManualProcessRunning", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MediabaseStation.MasterTableID, fieldName, this.MediabaseStationID, fieldValue);
            }
            public static void Update(int mediabaseStationID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MediabaseStation mediabaseStation = new MediabaseStation(mediabaseStationID);
                mediabaseStation.Update(fieldName, fieldValue, trackChanges);
            }
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-add");
                    data.AddParam("@MediabaseStationName", this.MediabaseStationName);
                    this.MediabaseStationID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, this.MediabaseStationID.ToString());
            }
            /*************************************************************************/

            public static string TagBadAirplayLogDates(int mediabaseStationID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "MediabaseAirplayLogs_Process";
                    data.AddParam("@Type", "mediabase-airplaylogs-retag-bad-days");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                return CMM.JSON.jsonWrite(true, "Logs have been tagged");

            }
            /*************************************************************************/
            public static CMM.Station CMMSTationByMediabaseID(int mediabaseStationID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MediabaseStation(int)";
                CMM.Station cmmStation = new Station();

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "cmm-station-by-mediabase-station-id");
                    data.AddParam("@MediabaseStationID", mediabaseStationID);
                    dt = data.GetData(true, localFunction);

                    foreach (DataRow row in dt.Rows)
                    {
                        cmmStation.LoadRecord(row);
                        break;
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

                return cmmStation;
            }
            public string Link(string caption = "")
            {
                if (!string.IsNullOrEmpty(caption))
                {
                    return CMM.Links.MediabaseStation(this.MediabaseStationID, caption);
                }
                else
                {
                    return CMM.Links.MediabaseStation(this.MediabaseStationID, this.MediabaseStationName);
                }
            }

            public static CMM.Station[] CMMStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] list = null;
                int counter = 0;
                string localFunction = "CMM.Station.List()";

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-cmm-list");
                    dt = data.GetData(true, localFunction);
                    list = new CMM.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.Station();
                        list[counter].LoadRecord(row);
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
            public static CMM.Station FindCMMStation(CMM.Station[] cmmStationList, int mediabaseStationID)
            {
                CMM.Station cmmStation = new Station();

                for (int counter = 0; counter < cmmStationList.Length; counter++)
                {
                    CMM.Station checkCMMStation = cmmStationList[counter];

                    if (checkCMMStation.MediabaseStationID == mediabaseStationID)
                    {
                        return checkCMMStation;
                    }
                }
                return cmmStation;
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
                    fieldID = AdminField.GetFieldID(CMM.Mediabase.MediabaseStation.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediabaseStationID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************
            public static MediabaseStation[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseStation[] list = null;
                int counter = 0;
                string localFunction = "MediabaseStation.List()";

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-list");
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseStation[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseStation();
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
            public static MediabaseStation[] ListByMediabaseMarket(int mediabaseMarketID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseStation[] list = null;
                int counter = 0;
                string localFunction = "MediabaseStation.ListByMediabaseMarket()";

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-list-by-mediabase-market");
                    data.AddParam("@MediabaseMarketID", mediabaseMarketID);
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseStation[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseStation();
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
            public static MediabaseStation[] ListByMediabaseOwner(int mediabaseOwnerID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseStation[] list = null;
                int counter = 0;
                string localFunction = "MediabaseStation.ListByMediabaseOwner()";

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-list-by-mediabase-owner");
                    data.AddParam("@MediabaseOwnerID", mediabaseOwnerID);
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseStation[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseStation();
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
            public static MediabaseStation[] ListByMediabaseFormat(int mediabaseFormatID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseStation[] list = null;
                int counter = 0;
                string localFunction = "MediabaseStation.ListByMediabaseFormat()";

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-list-by-mediabase-format");
                    data.AddParam("@MediabaseFormatID", mediabaseFormatID);
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseStation[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseStation();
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
            public static DropDownData[] DropDownList(MediabaseStation[] list = null)
            {
                int recordCounter = 0;
                if (list == null)
                {
                    list = MediabaseStation.List();
                }

                DropDownData[] dropDownList = new DropDownData[list.Length];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    MediabaseStation mediabaseStation = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = mediabaseStation.MediabaseStationID.ToString();
                    dropDownList[recordCounter].DropDownDescription = mediabaseStation.MediabaseStationName;
                    recordCounter++;
                }

                return dropDownList;

            }
            public static void ResetRecords()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "MediabaseStation_Process";
                    data.AddParam("@Type", "mediabase-station-reset-records");
                    data.Execute();
                }
                finally
                {
                    data.Dispose();
                }

            }
            public static MediabaseStation Find(MediabaseStation[] stationList, string stationName)
            {
                MediabaseStation findStation = new MediabaseStation();

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    MediabaseStation checkStation = stationList[stationCounter];

                    if (Functions.LowerCase(Functions.cmm_cstr(checkStation.MediabaseStationName)) == Functions.LowerCase(stationName))
                    {
                        return checkStation;
                    }
                }

                return findStation;
            }

            public static MediabaseStation Find(MediabaseStation[] stationList, int mediabaseStationID)
            {
                MediabaseStation findStation = new MediabaseStation();

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    MediabaseStation checkStation = stationList[stationCounter];

                    if (checkStation.MediabaseStationID == mediabaseStationID)
                    {
                        return checkStation;
                    }
                    
                }

                return findStation;
            }


            public static CMM.MediabaseAirPlayLogs.DailySpinsDateRange[] GetDateList(int mediabaseStationID, int numMonths = -1)
            {
                if (numMonths <= 0)
                {
                    numMonths = CMM.Functions.cmm_cint(GlobalSettings.GetValue(255)); //num months to keep
                }
                string endDate = Functions.Today();
                endDate = Functions.DateAdd(endDate, "day", -1);

                string startDate = Functions.DateAdd(endDate, "month", -numMonths);


                CMM.MediabaseAirPlayLogs.DailySpinsDateRange[] dateList = CMM.MediabaseAirPlayLogs.DailySpinsDateRange.ValidateDateRangeMediabaseStation(mediabaseStationID, startDate, endDate, false);

                Array.Reverse(dateList);

                return dateList;
            }
        }

        /****************************************************************************************************/
        public class MediabaseOwner
        {
            /*************************************************************************/
            public const int MasterTableID = 357;
            /*************************************************************************/

            /*************************************************************************/
            public int MediabaseOwnerID = 0;
             public string MediabaseOwnerName = "";
            public int CMMOwnerID = 0;
            public bool NewRecord = false;
            public bool CurrentRecord = true;
             public string DateAdded = "";
            public string LastUpdated = "";

            //for rendering 1.20.26
            public CMM.FieldDataRendering FieldDataRendering = null;

            /*************************************************************************/

            /*************************************************************************/
            public MediabaseOwner()
            {
            }
            public MediabaseOwner(int mediabaseOwnerID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "MediabaseOwner(int)";
                try
                {

                    data.StoredProcedure = "MediabaseOwner_Process";
                    data.AddParam("@Type", "mediabase-owner-information");
                    data.AddParam("@MediabaseOwnerID", mediabaseOwnerID);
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
            private void LoadRecord(DataRow row, string function)
            {
                string localFunction = "MediabaseOwner.LoadRecord(" + function + ")";
                try
                {
                    this.MediabaseOwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseOwnerID", localFunction));
                    this.MediabaseOwnerName = DatabaseConnect.DataRowField(row, "MediabaseOwnerName", localFunction);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                    this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", localFunction);
                    this.CMMOwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMOwnerID", localFunction));
                    this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));
                    this.CurrentRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentRecord", localFunction));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /*************************************************************************/

            /*************************************************************************/
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(MediabaseOwner.MasterTableID, fieldName, this.MediabaseOwnerID, fieldValue);
            }
            public static void Update(int mediabaseOwnerID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                MediabaseOwner mediabaseOwner = new MediabaseOwner(mediabaseOwnerID);
                mediabaseOwner.Update(fieldName, fieldValue, trackChanges);
            }            
            /*************************************************************************/

            /*************************************************************************/
            public string Link(string caption = "")
            {
                if (!string.IsNullOrEmpty(caption))
                {
                    return CMM.Links.MediabaseOwner(this.MediabaseOwnerID, caption);
                }
                else
                {
                    return CMM.Links.MediabaseOwner(this.MediabaseOwnerID, this.MediabaseOwnerName);
                }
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
                    fieldID = AdminField.GetFieldID(CMM.Mediabase.MediabaseOwner.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
                string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediabaseOwnerID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return fieldValue;
            }
            #endregion
            //***************************************************************
            //***************************************************************
            public static MediabaseOwner[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                MediabaseOwner[] list = null;
                int counter = 0;
                string localFunction = "MediabaseOwner.List()";

                try
                {

                    data.StoredProcedure = "MediabaseOwner_Process";
                    data.AddParam("@Type", "mediabase-owner-list");
                    dt = data.GetData(true, localFunction);
                    list = new MediabaseOwner[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new MediabaseOwner();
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
            public static DropDownData[] DropDownList(MediabaseOwner[] list = null)
            {
                int recordCounter = 0;
                if (list == null)
                {
                    list = MediabaseOwner.List();
                }

                DropDownData[] dropDownList = new DropDownData[list.Length];

                for (int counter = 0; counter < list.Length; counter++)
                {
                    MediabaseOwner mediabaseOwner = list[counter];
                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = mediabaseOwner.MediabaseOwnerID.ToString();
                    dropDownList[recordCounter].DropDownDescription = mediabaseOwner.MediabaseOwnerName;
                    recordCounter++;
                }

                return dropDownList;

            }          
            /*************************************************************************/
        }
        /****************************************************************************************************/
        public class Processing
        {

            public static void ProcessFormats1()
            {
                //reset the current Format
                MediabaseFormat.ResetRecords();

                //get all the current
                MediabaseWebService.GetFormats[] webServiceFormatList = MediabaseWebService.GetFormats.Get();
                MediabaseFormat[] mediabaseFormatList = MediabaseFormat.List();

                for (int webServiceCounter = 0; webServiceCounter < webServiceFormatList.Length; webServiceCounter++)
                {
                    MediabaseWebService.GetFormats webServiceFormat = webServiceFormatList[webServiceCounter];
                    bool recordFound = false;

                    for (int formatCounter = 0; formatCounter < mediabaseFormatList.Length; formatCounter++)
                    {
                        MediabaseFormat mediabaseFormat = mediabaseFormatList[formatCounter];

                        if (mediabaseFormat.MediabaseFormatCode == webServiceFormat.FormatCode)
                        {
                            mediabaseFormat.Update("CurrentRecord", 1);
                            recordFound = true;
                            break;
                        }
                    }

                    //add the record
                    if (!recordFound)
                    {
                        MediabaseFormat mediabaseFormatAdd = new MediabaseFormat();
                        mediabaseFormatAdd.MediabaseFormatCode = webServiceFormat.FormatCode;
                        mediabaseFormatAdd.MediabaseFormatName = webServiceFormat.FormatName;
                        mediabaseFormatAdd.Add();
                    }
                }

            }
            public static void ProcessStations1()
            {
                //reset the current Station and Market
                MediabaseMarket.ResetRecords();
                MediabaseStation.ResetRecords();

                MediabaseFormat[] formatList = MediabaseFormat.List();
                MediabaseMarket[] marketList = MediabaseMarket.List();

                //get all the current
                MediabaseWebService.GetStations[] webServiceStationList = MediabaseWebService.GetStations.Get();
                MediabaseStation[] mediabaseStationList = MediabaseStation.List();

                for (int webServiceCounter = 0; webServiceCounter < webServiceStationList.Length; webServiceCounter++)
                {
                    MediabaseWebService.GetStations webServiceStation = webServiceStationList[webServiceCounter];
                    bool recordFound = false;

                    for (int stationCounter = 0; stationCounter < mediabaseStationList.Length; stationCounter++)
                    {
                        MediabaseStation mediabaseStation = mediabaseStationList[stationCounter];

                        if (mediabaseStation.MediabaseStationName == webServiceStation.StationName)
                        {
                            mediabaseStation.Update("CurrentRecord", 1);
                            recordFound = true;
                            break;
                        }
                    }

                    //add the record
                    if (!recordFound)
                    {
                        MediabaseStation mediabaseStationAdd = new MediabaseStation();
                        mediabaseStationAdd.MediabaseStationName = webServiceStation.StationName;
                        mediabaseStationAdd.Add();

                        MediabaseFormat findFormat = Mediabase.MediabaseFormat.FindByName(formatList, webServiceStation.FormatName);
                        mediabaseStationAdd.Update("MediabaseFormatID", findFormat.MediabaseFormatID);

                        MediabaseMarket findMarket = MediabaseMarket.FindByName(marketList, webServiceStation.MarketName);
                        if (findMarket.MediabaseMarketID == 0)
                        {
                            findMarket.MediabaseMarketName = webServiceStation.MarketName;
                            findMarket.Add();
                           marketList = MediabaseMarket.List();
                        }
                        mediabaseStationAdd.Update("MediabaseMarketID", findMarket.MediabaseMarketID);
                    }
                }

            }
            public static void ProcessMarkets1()
            {
                //reset the current Format
                MediabaseMarket.ResetRecords();

                //get all the current
                MediabaseWebService.GetFormats[] webServiceFormatList = MediabaseWebService.GetFormats.Get();
                MediabaseFormat[] mediabaseFormatList = MediabaseFormat.List();

                for (int webServiceCounter = 0; webServiceCounter < webServiceFormatList.Length; webServiceCounter++)
                {
                    MediabaseWebService.GetFormats webServiceFormat = webServiceFormatList[webServiceCounter];
                    bool recordFound = false;

                    for (int formatCounter = 0; formatCounter < mediabaseFormatList.Length; formatCounter++)
                    {
                        MediabaseFormat mediabaseFormat = mediabaseFormatList[formatCounter];

                        if (mediabaseFormat.MediabaseFormatCode == webServiceFormat.FormatCode)
                        {
                            mediabaseFormat.Update("CurrentRecord", 1);
                            recordFound = true;
                            break;
                        }
                    }

                    //add the record
                    if (!recordFound)
                    {
                        MediabaseFormat mediabaseFormatAdd = new MediabaseFormat();
                        mediabaseFormatAdd.MediabaseFormatCode = webServiceFormat.FormatCode;
                        mediabaseFormatAdd.MediabaseFormatName = webServiceFormat.FormatName;
                        mediabaseFormatAdd.Add();
                    }
                }

            }           
        }

        /****************************************************************************************************/
        public class FileDownload
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 70;
            /*************************************************************************/

            public static bool ProcessRunning()
            {
                //check to see if we aren't doing spins process
                bool spinsProcessRunning = Functions.cmm_cbool(GlobalSettings.GetValue(256));

                return spinsProcessRunning;

            }
            public static void DownloadMediabaseFiles(bool removeFiles = false)
            {
                //get the ftp settings
                string ftpSite = GlobalSettings.GetValue(52);
                string ftpLogin = GlobalSettings.GetValue(53);
                string ftpPassword = GlobalSettings.GetValue(54);

                string ftpAirplayLogLogin = GlobalSettings.GetValue(104);
                string ftpAirplayLogPassword = GlobalSettings.GetValue(327);

                //the download folder
                string sqlUploadFolder = CMM.Globals.SQLServerTempUploadLocation();

                //****************************************************************************
                //Variables
                //****************************************************************************
                DateTime startTime = DateTime.Now;
                DateTime endTime = DateTime.Now;
                string processStatus = "";
                string generalProcessLog = "";
                string storedProcedureMessage = "";
                string fileName = "";
                bool continueProcess = true;
                string errorProcessingMessage = "";
                string fullDownloadPath = "";
                double fileSize = 0;
                string serverFileName = "";
                JSONMessage message = new JSONMessage();
                string originalFileName = "";
                string copyFileName = "";

                string fileDownloadDate = Functions.Yesterday(); //File names are labeled with yesterdays date

                //****************************************************************************
                //Parse out the date parts
                //****************************************************************************
                #region
                string year = Functions.GetYear(fileDownloadDate).ToString();
                string month = Functions.cmm_leadingZeros(Functions.GetMonthNumber(fileDownloadDate), 2);
                string day = Functions.cmm_leadingZeros(Functions.GetDayOfMonth(fileDownloadDate), 2);
                #endregion

                //****************************************************************************
                //Turn on the Download Proces
                //****************************************************************************
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(FileDownload.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //if we don't allow processing then abort
                if ((!cmmProcessingApp.AllowProcessing()))
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return;
                }
                #endregion

                //****************************************************************************
                //get global setting to see if it's currently running
                //****************************************************************************
                GlobalSettings spinsProcessCurrentlyRunningGlobalSetting = new GlobalSettings(256);

                //****************************************************************************
                //See if the process already ran successful today.  If so, then abort
                //****************************************************************************
                #region
                GlobalSettings spinsProcessLastCompleteGlobalSetting = new GlobalSettings(106);
                if ((Functions.cmm_date(spinsProcessLastCompleteGlobalSetting.GlobalSettingValue)) == (Functions.cmm_date(Functions.Today())))
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Already Completed For Today";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    return;
                }
                #endregion

                //****************************************************************************
                //get a setting to the processing message to track what we are doing
                //****************************************************************************
                GlobalSettings spinsLogProcessMessageGlobalSetting = new GlobalSettings(257);

                //****************************************************************************
                //let's the get global variable to see if the files have already been download
                //****************************************************************************
                GlobalSettings filesDownloadedGlobalSetting = new GlobalSettings(296);
                bool filesAlreadyDownloaded = Functions.cmm_cbool(filesDownloadedGlobalSetting.GlobalSettingValue);

                //****************************************************************************
                //let's the get global variable of what step the stored procedure was on
                //****************************************************************************
                GlobalSettings storeProcedureStepGlobalSetting1 = new GlobalSettings(297);
                int storeProcedureStepGlobalSettingStepNumber1 = Functions.cmm_cint(storeProcedureStepGlobalSetting1.GlobalSettingValue);

                //****************************************************************************
                //Initialize the message
                //****************************************************************************
                storedProcedureMessage = DateTime.Now + ": Process Has Started<hr>";
                spinsLogProcessMessageGlobalSetting.Update("GlobalSettingValue", storedProcedureMessage);

                /*************************************************************************/
                //mark the process as RUNNING
                /*************************************************************************/
                spinsProcessCurrentlyRunningGlobalSetting.Update("GlobalSettingValue", 1);

                try
                {
                    /*************************************************************************/
                    //Initialize the GENERAL Log
                    /*************************************************************************/
                    generalProcessLog = CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>PROCESS STARTED<hr>";

                    /*************************************************************************/
                    //INITIALZE the App Log
                    /*************************************************************************/
                    cmmProcessingApp.CurrentProcessingMessage = "";
                    cmmProcessingApp.CurrentProcessingMessage += DateTime.Now + ": PROCESS STARTED<hr>";
                    cmmProcessingApp.UpdateProcessingLog();

                    /*************************************************************************/
                    //check if we want to download the files
                    /*************************************************************************/
                    if ((!filesAlreadyDownloaded) || (removeFiles))
                    {
                        /*************************************************************************/
                        //StatMkts.pipe - 1 of 9
                        /*************************************************************************/
                        #region
                        fileName = "StatMkts.pipe";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 1 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        /*************************************************************************/
                        //Try and download
                        /*************************************************************************/
                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < 2) || (removeFiles))
                        {
                            errorProcessingMessage = DownloadFile(sqlUploadFolder, ftpSite, ftpLogin, ftpPassword, fileName);
                            if (string.IsNullOrEmpty(errorProcessingMessage))
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  SUCCESS <BR>";
                                continueProcess = true;
                            }
                            else
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //Songs.pipe - 2 of 9
                        /*************************************************************************/
                        #region
                        fileName = "Songs.pipe";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 2 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        /*************************************************************************/
                        //Try and download
                        /*************************************************************************/
                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < 2) || (removeFiles))
                        {
                            errorProcessingMessage = DownloadFile(sqlUploadFolder, ftpSite, ftpLogin, ftpPassword, fileName);
                            if (string.IsNullOrEmpty(errorProcessingMessage))
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  SUCCESS <BR>";
                                continueProcess = true;
                            }
                            else
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //SongIDChanges.pipe - 3 of 9
                        /*************************************************************************/
                        #region
                        fileName = "SongIDChanges.pipe";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 3 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        /*************************************************************************/
                        //Try and download
                        /*************************************************************************/
                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < .5) || (removeFiles))
                        {
                            errorProcessingMessage = DownloadFile(sqlUploadFolder, ftpSite, ftpLogin, ftpPassword, fileName);
                            if (string.IsNullOrEmpty(errorProcessingMessage))
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  SUCCESS <BR>";
                                continueProcess = true;
                            }
                            else
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //CMM_StationSongHistoryWithMarket.csv - 4 of 9
                        /*************************************************************************/
                        #region
                        fileName = "CMM_StationSongHistoryWithMarket.csv";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 4 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        /*************************************************************************/
                        //Try and download
                        /*************************************************************************/
                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < 2) || (removeFiles))
                        {
                            errorProcessingMessage = DownloadFile(sqlUploadFolder, ftpSite, ftpLogin, ftpPassword, fileName);
                            if (string.IsNullOrEmpty(errorProcessingMessage))
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  SUCCESS <BR>";
                                continueProcess = true;
                            }
                            else
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //Airplay.pipe - 5 of 9
                        /*************************************************************************/
                        #region
                        fileName = "Airplay.pipe";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 5 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        //build the server name
                        serverFileName = "Airplay" + year + month + day + ".pipe";

                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < 2) || (removeFiles))
                        {


                            message = FTP.Downnload(ftpSite, serverFileName, fullDownloadPath, ftpAirplayLogLogin, ftpAirplayLogPassword);
                            if (!message.success)
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //NonCCAirplay.pipe - 6 of 9
                        /*************************************************************************/
                        #region
                        fileName = "NonCCAirplay.pipe";

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 6 of 9: Downloading File - " + fileName + "<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                        //build the server name
                        serverFileName = "NonCCAirplay" + year + month + day + ".pipe";

                        fullDownloadPath = sqlUploadFolder + fileName;
                        fileSize = Functions.FileSizeByKilobytes(fullDownloadPath);
                        if ((fileSize < 2) || (removeFiles))
                        {
                            message = FTP.Downnload(ftpSite, serverFileName, fullDownloadPath, ftpAirplayLogLogin, ftpAirplayLogPassword);
                            if (!message.success)
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>" + fileName + ": </strong>  FAILED: " + errorProcessingMessage + "<BR>";
                                continueProcess = false;
                            }
                        }
                        #endregion

                        /*************************************************************************/
                        //Mark files as downloaded
                        /*************************************************************************/
                        if (continueProcess)
                        {
                            /*************************************************************************/
                            //Update Stored Procedure Log
                            /*************************************************************************/
                            storedProcedureMessage += DateTime.Now + ": Files Downloaded<br>";
                            spinsLogProcessMessageGlobalSetting.Update("GlobalSettingValue", storedProcedureMessage);
                        }
                    }
                    else
                    {
                        /*************************************************************************/
                        //Update General Log
                        /*************************************************************************/
                        generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>Files Already Downloaded<BR>";

                        /*************************************************************************/
                        //Update Stored Procedure Log
                        /*************************************************************************/
                        storedProcedureMessage += DateTime.Now + ": Files Already Downloaded<br>";
                        spinsLogProcessMessageGlobalSetting.Update("GlobalSettingValue", storedProcedureMessage);

                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += DateTime.Now + ": Files Already Downloaded<br>";
                        cmmProcessingApp.UpdateProcessingLog();

                    }
                 

                    /*************************************************************************/
                    //if we are good to go, then run the Master Stored Procedure
                    /*************************************************************************/
                    if (continueProcess)
                    {
                        /*************************************************************************/
                        //Update The App Log
                        /*************************************************************************/
                        cmmProcessingApp.CurrentProcessingMessage += "Step 7 of 9: Run The SpinsImport_Process Stored Procedure";
                        cmmProcessingApp.UpdateProcessingLog();

                        storedProcedureMessage += DateTime.Now + ": STORED PROCEDURE STARTED<hr>";
                        spinsLogProcessMessageGlobalSetting.Update("GlobalSettingValue", storedProcedureMessage);

                        DatabaseConnect data = new DatabaseConnect();
                        try
                        {
                            data.StoredProcedure = "SpinsImport_Process";
                            data.AddParam("@GlobalSettingID", spinsLogProcessMessageGlobalSetting.GlobalSettingID);
                            data.AddParam("@StoredProcedureGlobalSettingID", storeProcedureStepGlobalSetting1.GlobalSettingID);
                            data.AddParam("@StoredProcedureStepNumber", storeProcedureStepGlobalSettingStepNumber1);
                            data.Execute(true);

                            /*************************************************************************/
                            //1.3.26 - Check to make sure we have the finished value of 999 (complete)
                            /*************************************************************************/
                            storeProcedureStepGlobalSetting1 = new GlobalSettings(storeProcedureStepGlobalSetting1.GlobalSettingID); ;
                            if (storeProcedureStepGlobalSetting1.GlobalSettingValue == "999")
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>SpinsImport_Process: </strong>  SUCCESS <BR>";
                                continueProcess = true;
                            }
                            else
                            {
                                generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>SpinsImport_Process: </strong>  FAILED - Step #" + storeProcedureStepGlobalSetting1.GlobalSettingValue + "< BR>";
                                continueProcess = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log log = new Log("SpinsImport_Process", Functions.WebsiteRootLocation());
                            log.AddNote("Error", ex.Message);
                            log.sendEmail = true;
                            log.ErrorLog();

                            generalProcessLog += CMM.Functions.cmm_datetime(DateTime.Now) + "&nbsp;&nbsp;<strong>SpinsImport_Process: </strong>  FAILED: " + ex.Message + "<BR>";
                            continueProcess = false;
                        }
                        finally
                        {
                            data.Dispose();
                        }
                    }

                    /*************************************************************************/
                    //Send out summary email
                    /*************************************************************************/
                    #region

                    /*************************************************************************/
                    //Reload the information so that we have the information that was updated during the Stored Procedure Proces
                    /*************************************************************************/
                    spinsLogProcessMessageGlobalSetting = new GlobalSettings(spinsLogProcessMessageGlobalSetting.GlobalSettingID);

                    if (continueProcess)
                    {
                        processStatus = "SUCCESS";
                    }
                    else
                    {
                        processStatus = "FAILED";
                    }

                    CMM.Email mediabaseEmail = new Email(Email.INTRANET, 172); //Daily Mediabase Spins Status
                    mediabaseEmail.EmailRequestID = 165;
                    mediabaseEmail.Subject = Functions.cmm_replace(mediabaseEmail.Subject, "[STATUS]", processStatus);
                    mediabaseEmail.Message = Functions.cmm_replace(mediabaseEmail.Message, "[STATUS]", processStatus);
                    mediabaseEmail.Message = Functions.cmm_replace(mediabaseEmail.Message, "[START_TIME]", CMM.Functions.cmm_datetime(startTime));
                    mediabaseEmail.Message = Functions.cmm_replace(mediabaseEmail.Message, "[END_TIME]", CMM.Functions.cmm_datetime(DateTime.Now));
                    mediabaseEmail.Message = Functions.cmm_replace(mediabaseEmail.Message, "[NOTES]", generalProcessLog);
                    mediabaseEmail.Message = Functions.cmm_replace(mediabaseEmail.Message, "[LOG_STATUS]", spinsLogProcessMessageGlobalSetting.GlobalSettingValue);
                    mediabaseEmail.Send();
                    #endregion

                    /*************************************************************************/
                    //Mark Spins as Complete
                    /*************************************************************************/
                    spinsLogProcessMessageGlobalSetting = new GlobalSettings(spinsLogProcessMessageGlobalSetting.GlobalSettingID);
                    spinsProcessCurrentlyRunningGlobalSetting.Update("GlobalSettingValue", 0);

                    /*************************************************************************/
                    //
                    /*************************************************************************/
                    if (continueProcess)
                    {
                        //****************************************************************************
                        //if we got here then the stored procedure process was compoleted, and 
                        //we don't need to track the files downloaded anymore
                        //****************************************************************************
                        filesDownloadedGlobalSetting.Update("GlobalSettingValue", 0);

                        //****************************************************************************
                        //update the stored procedure step number back to ZERO
                        //****************************************************************************
                        storeProcedureStepGlobalSetting1.Update("GlobalSettingValue", -1);

                        /*************************************************************************/
                        //turn the APP process off
                        /*************************************************************************/
                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.CurrentProcessingMessage = "Completed";
                        cmmProcessingApp.UpdateProcessingLog(true, true);

                        //****************************************************************************
                        //rename files
                        //****************************************************************************
                        #region

                        //statMkts.pipe
                        originalFileName = sqlUploadFolder + "StatMkts.pipe";
                        copyFileName = sqlUploadFolder + "_done_StatMkts.pipe";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        //Songs.pipe
                        originalFileName = sqlUploadFolder + "Songs.pipe";
                        copyFileName = sqlUploadFolder + "_done_Songs.pipe";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        //SongIDChanges.pipe
                        originalFileName = sqlUploadFolder + "SongIDChanges.pipe";
                        copyFileName = sqlUploadFolder + "_done_SongIDChanges.pipe";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        //CMM_StationSongHistoryWithMarket.csv
                        originalFileName = sqlUploadFolder + "CMM_StationSongHistoryWithMarket.csv";
                        copyFileName = sqlUploadFolder + "_done_CMM_StationSongHistoryWithMarket.csv";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        //Airplay.pipe
                        originalFileName = sqlUploadFolder + "Airplay.pipe";
                        copyFileName = sqlUploadFolder + "_done_Airplay.pipe";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        //NonCCAirplay.pipe
                        originalFileName = sqlUploadFolder + "NonCCAirplay.pipe";
                        copyFileName = sqlUploadFolder + "_done_NonCCAirplay.pipe";
                        Functions.FileRemove(copyFileName);
                        Functions.FileRename(originalFileName, copyFileName);

                        #endregion

                        /*************************************************************************/
                        //run analyst reports 1.10.26
                        /*************************************************************************/
                        CMM.SideBySideLog.API.ProcessReports();
                        CMM.ResearchMashup.ProcessReports();

                        /*************************************************************************/
                        //Run Secondary Processes
                        /*************************************************************************/
                        CMM.MediabaseAirPlayLogs.DuplicateRecords.Process();
                        CMM.MediabaseAirPlayLogs.MissingLogs.UpdateCountStatistics();

                        //****************************************************************************
                        //run the GRC process
                        //****************************************************************************
                        #region
                        cmmProcessingApp.CurrentProcessingMessage = "Step 8 of 9: Update GRC Processing";
                        cmmProcessingApp.UpdateProcessingLog();
                        string processDate = Functions.Today();
                        processDate = Functions.DateAdd(processDate, "d", -1);
                        CMM.Song.UpdateGRCProcess(processDate);

                        cmmProcessingApp.CurrentProcessingMessage = "Step 9 of 9: Update CRG Test Songs";
                        cmmProcessingApp.UpdateProcessingLog();
                        CMM.Song.UpdateGRCTestSong(); //this will update all the Test songs GRC codes that don't have one
                        #endregion

                    }
                    else
                    {
                        /*************************************************************************/
                        //turn the APP process off
                        /*************************************************************************/
                        cmmProcessingApp.TagFinishedProcess();
                        cmmProcessingApp.CurrentProcessingMessage = "FAILED";
                        cmmProcessingApp.UpdateProcessingLog(true, true);
                    }                    
                }   
                catch
                {
                    /*************************************************************************/
                    //turn the APP process off
                    /*************************************************************************/
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.CurrentProcessingMessage = "FAILED";
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                }
                
            }

            public static string DownloadFile(string sqlUploadFolder, string ftpSite, string ftpLogin, string ftpPassword, string fileName)
            {
                string downloadFilePath = "";
                JSONMessage jsonMessage = null;
                string errorMessage = "";

                for (int tryCounter = 1; tryCounter < 5; tryCounter++)
                {
                    try
                    {

                        downloadFilePath = sqlUploadFolder;
                        downloadFilePath += fileName;
                        jsonMessage = FTP.Downnload(ftpSite, fileName, downloadFilePath, ftpLogin, ftpPassword);
                        if (!jsonMessage.success)
                        {
                            errorMessage = jsonMessage.message;
                        }

                    }
                    catch (Exception ex)
                    {
                        errorMessage += ex.Message + "<br>";
                    }
                }

                return errorMessage;
            }
            public static string DownloadFileNewVersion(string sqlUploadFolder, string ftpSite, string ftpLogin, string ftpPassword, string fileName)
            {
                string downloadFilePath = "";
                JSONMessage jsonMessage = null;
                string errorMessage = "";

                for (int tryCounter = 1; tryCounter < 5; tryCounter++)
                {
                    try
                    {

                        downloadFilePath = sqlUploadFolder;
                        downloadFilePath += fileName;
                        jsonMessage = FTP.DownnloadNewVersion(ftpSite, fileName, downloadFilePath, ftpLogin, ftpPassword);
                        if (!jsonMessage.success)
                        {
                            errorMessage = jsonMessage.message;
                        }

                    }
                    catch (Exception ex)
                    {
                        errorMessage += ex.Message + "<br>";
                    }
                }

                return errorMessage;
            }
        }
        /****************************************************************************************************/
    }
}
