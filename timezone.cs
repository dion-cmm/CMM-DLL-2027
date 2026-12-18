using System;
using System.Data;
using System.Globalization;
namespace CMM
{
    public class TimeZone
    {

        #region           
        public int TimeZoneID = 0;
         public string TimeZoneName = "";
         public string TimeZoneAbbreviation = "";
        public int TimeZoneDifferenceEastern = 0;
       //dion_delete public int TimeZoneDifferenceEasternDaylightSavings = 0; //5.8.26


        public TimeZone() { }
        public TimeZone(string timeZoneAbbreviation)
        {
            string localFunction = "TimeZone()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "TimeZone_Process";
                data.AddParam("@Type", "timezone-information");
                data.AddParam("@TimeZoneAbbreviation", timeZoneAbbreviation);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public TimeZone(int timeZoneID)
        {
            string localFunction = "TimeZone()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "TimeZone_Process";
                data.AddParam("@Type", "timezone-information-by-id");
                data.AddParam("@TimeZoneID", timeZoneID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.TimeZoneDifferenceEastern = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeZoneDifferenceEastern"));

                this.TimeZoneAbbreviation = DatabaseConnect.DataRowField(row, "TimeZoneAbbreviation");
                this.TimeZoneName = DatabaseConnect.DataRowField(row, "TimeZoneName");
                this.TimeZoneID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimeZoneID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("TimeZone.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static TimeZone Find(TimeZone[] timeZoneList, int timeZoneID)
        {
            for (int counter = 0; counter < timeZoneList.Length; counter++)
            {
                CMM.TimeZone timeZone = timeZoneList[counter];
                if (timeZone.TimeZoneID == timeZoneID)
                {
                    return timeZone;
                }
            }

            CMM.TimeZone noTimeZone = new TimeZone();
            return noTimeZone;
        }
        public static TimeZone[] List()
        {
            string localFunction = "TimeZone.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TimeZone[] theList = new TimeZone[0];

            try
            {
               
                data.StoredProcedure = "TimeZone_Process";
                data.AddParam("@Type", "timezone-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new TimeZone[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new TimeZone();
                    theList[counter].LoadRecord(row);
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
        public static DropDownData[] DropDownList(TimeZone[] timeZoneList = null)
        {
            if (timeZoneList == null)
            {
                timeZoneList = List();
            }
            int rowCounter = 0;
            DropDownData[] dropDownList = new DropDownData[timeZoneList.Length + 1];

            dropDownList[rowCounter] = new DropDownData();
            dropDownList[rowCounter].DropDownValue = "";
            dropDownList[rowCounter].DropDownDescription = "-- Select Time Zone --";
            rowCounter++;

            for (int counter = 0; counter < timeZoneList.Length; counter++)
            {
                TimeZone timeZone = timeZoneList[counter];

                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = timeZone.TimeZoneID.ToString();
                dropDownList[rowCounter].DropDownDescription = timeZone.TimeZoneName;
                rowCounter++;
            }

            return dropDownList;

        }


        public static string GetCurrentTime(int cmmMarketID)
        {
            CMM.Market cmmMarket = new Market(cmmMarketID);
            return GetCurrentTime(cmmMarket);
        }
        public static string GetCurrentTime(CMM.Market cmmMarket)
        {
            DateTime dateTime = DateTime.Now;
            
            int hourDifference = GetHoursBehindBasedOnEastern(cmmMarket);

            dateTime = dateTime.AddHours(-hourDifference);

            return dateTime.ToString();
        }
        public static int GetHoursBehindBasedOnEastern(CMM.Market cmmMarket)
        {
            //5.8.26

            //get the TimeZone of the market
            CMM.TimeZone timeZone = new TimeZone(cmmMarket.TimeZoneID);

            //check if we are in daylight savings time
            bool isDayLightSavings = Functions.cmm_cbool(GlobalSettings.GetValue(471));

            //get the initial time zone difference
            int hourDiff = timeZone.TimeZoneDifferenceEastern;


            if ((isDayLightSavings) && (!cmmMarket.RecognizesDaylightSavings))
            {
                hourDiff++;
            }
           
            hourDiff = Functions.cmm_cint(Functions.AbsoluteNumber(hourDiff));

            return hourDiff;

        }
        #endregion
    }
}
