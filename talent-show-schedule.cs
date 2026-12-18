using Amazon.S3.Model;
using CMM.TallyService;
using System;

using System.Data;
using System.IO;
using static CMM.TalentShowSchedule.XMLReport;

namespace CMM
{
    /****************************************************************************************************/
    public class TalentShowSchedule
    {
        /*************************************************************************/
        public const int MasterTableID = 538;
        /*************************************************************************/

        /*************************************************************************/
        public int TalentShowScheduleID = 0;
        public int TalentShowID = 0;
        public int StationID = 0;
        public int TalentShowDesignationID = 0;
        public string StartTime = "";
        public string EndTime = "";
        public int DayPartGeneralID = 0;
        public bool Monday = false;
        public bool Tuesday = false;
        public bool Wednesday = false;
        public bool Thursday = false;
        public bool Friday = false;
        public bool Saturday = false;
        public bool Sunday = false;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/

        /*************************************************************************/
        public TalentShowSchedule()
        {
        }
        public TalentShowSchedule(int talentShowScheduleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentShowSchedule(int)";
            try
            {

                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-information");
                data.AddParam("@TalentShowScheduleID", talentShowScheduleID);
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
            string localFunction = "TalentShowSchedule.LoadRecord(" + function + ")";
            try
            {
                this.TalentShowScheduleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentShowScheduleID", localFunction));
                this.TalentShowID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentShowID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.TalentShowDesignationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentShowDesignationID", localFunction));
                this.StartTime = DatabaseConnect.DataRowField(row, "StartTime", localFunction);
                this.EndTime = DatabaseConnect.DataRowField(row, "EndTime", localFunction);
                this.DayPartGeneralID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPartGeneralID", localFunction));
                this.Monday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Monday", localFunction));
                this.Tuesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Tuesday", localFunction));
                this.Wednesday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Wednesday", localFunction));
                this.Thursday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Thursday", localFunction));
                this.Friday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Friday", localFunction));
                this.Saturday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Saturday", localFunction));
                this.Sunday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Sunday", localFunction));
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TalentShowSchedule.MasterTableID, fieldName, this.TalentShowScheduleID, fieldValue);
        }
        public static void Update(int talentShowScheduleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TalentShowSchedule talentShowSchedule = new TalentShowSchedule(talentShowScheduleID);
            talentShowSchedule.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a station");
            }

            if (string.IsNullOrEmpty(this.StartTime))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a start time");
            }

            if (string.IsNullOrEmpty(this.StartTime))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a end time");
            }
            try
            {
                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-add");
                data.AddParam("@TalentShowID", this.TalentShowID);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TalentShowScheduleID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TalentShowScheduleID > 0)
            {
                this.Update("TalentShowDesignationID", this.TalentShowDesignationID);
                this.Update("StartTime", this.StartTime);
                this.Update("EndTime", this.EndTime);
                this.Update("Monday", this.Monday);
                this.Update("Tuesday", this.Tuesday);
                this.Update("Wednesday", this.Wednesday);
                this.Update("Thursday", this.Thursday);
                this.Update("Friday", this.Friday);
                this.Update("Saturday", this.Saturday);
                this.Update("Sunday", this.Sunday);
                return CMM.JSON.jsonWrite(true, this.TalentShowScheduleID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false,"There was a problem");
            }
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TalentShowScheduleID.ToString());
        }
        public static string Remove(int talentShowScheduleID)
        {
            TalentShowSchedule talentShowSchedule = new TalentShowSchedule(talentShowScheduleID);
            return talentShowSchedule.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static CMM.TalentShowSchedule Find(TalentShowSchedule[] talentShowScheduleIDList, int talentShowScheduleID)
        {
            CMM.TalentShowSchedule talentShowSchedule = new TalentShowSchedule();

            for (int counter = 0; counter < talentShowScheduleIDList.Length; counter++)
            {
                CMM.TalentShowSchedule checkTalentShowSchedule = talentShowScheduleIDList[counter];
                if (checkTalentShowSchedule.TalentShowScheduleID == talentShowScheduleID)
                {
                    return checkTalentShowSchedule;
                }
            }
            return talentShowSchedule;
        }
        public static TalentShowSchedule[] List(int talentShowID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShowSchedule[] list = null;
            int counter = 0;
            string localFunction = "TalentShowSchedule.List()";

            try
            {

                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-list");
                data.AddParam("@TalentShowID", talentShowID);
                dt = data.GetData(true, localFunction);
                list = new TalentShowSchedule[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShowSchedule();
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

        public static TalentShowSchedule[] ListByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShowSchedule[] list = null;
            int counter = 0;
            string localFunction = "TalentShowSchedule.ListByStation()";

            try
            {

                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                list = new TalentShowSchedule[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShowSchedule();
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


        public static Station[] StationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = null;
            int counter = 0;
            string localFunction = "TalentShowSchedule.StationList()";

            try
            {

                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-station-list");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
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
        public static TalentShowSchedule[] ListAll()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShowSchedule[] list = null;
            int counter = 0;
            string localFunction = "TalentShowSchedule.ListAll()";

            try
            {

                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-list-all");
                dt = data.GetData(true, localFunction);
                list = new TalentShowSchedule[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShowSchedule();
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
        public static bool CheckForOverlap(TalentShowSchedule mainSchedule, TalentShowSchedule[] fullyScheduleList)
        {
            bool hasOverlap = false;

            //fileter out by stations
            TalentShowSchedule[] stationScheduleList = Array.FindAll(fullyScheduleList, x => x.StationID == mainSchedule.StationID);
            stationScheduleList = Array.FindAll(fullyScheduleList, x => x.TalentShowScheduleID != mainSchedule.TalentShowScheduleID);

            int mainStartHour = Functions.cmm_cint(Functions.GetHour(mainSchedule.StartTime));
            int mainStartMinute = Functions.cmm_cint(Functions.TimeMinute(mainSchedule.StartTime));

            int mainEndtHour = Functions.cmm_cint(Functions.GetHour(mainSchedule.EndTime));
            int mainEndMinute = Functions.cmm_cint(Functions.TimeMinute(mainSchedule.EndTime));

            DateTime mainStartDateTime = new DateTime(2023, 1, 1, mainStartHour, mainStartMinute, 0);
            DateTime mainEndDateTime = new DateTime(2023, 1, 1, mainEndtHour, mainEndMinute, 0);


            for (int counter = 0; counter < stationScheduleList.Length; counter++)
            {
                TalentShowSchedule talentShowSchedule = stationScheduleList[counter];

                bool isTimeInvalid = false;

                int showStartHour = Functions.cmm_cint(Functions.GetHour(talentShowSchedule.StartTime));
                int showStartMinute = Functions.cmm_cint(Functions.TimeMinute(talentShowSchedule.StartTime));

                int showEndtHour = Functions.cmm_cint(Functions.GetHour(talentShowSchedule.EndTime));
                int showEndMinute = Functions.cmm_cint(Functions.TimeMinute(talentShowSchedule.EndTime));

                DateTime showStartDateTime = new DateTime(2023, 1, 1, showStartHour, showStartMinute, 0);
                DateTime showEndDateTime = new DateTime(2023, 1, 1, showEndtHour, showEndMinute, 0);

                //compare the start times
                int minuteDifference = Functions.cmm_dateDiff(mainStartDateTime.ToString(), showStartDateTime.ToString(),"m");
                if (minuteDifference == 0)
                {
                    isTimeInvalid = true;
                }

                //compare the end times
                minuteDifference = Functions.cmm_dateDiff(mainEndDateTime.ToString(), showEndDateTime.ToString(), "m");
                if (minuteDifference == 0)
                {
                    isTimeInvalid = true;
                }


        //        minuteDifference = Functions.cmm_dateDiff(mainStartDateTime.ToString(), showEndDateTime.ToString(), "m");

                if (isTimeInvalid)
                {
                    if ((mainSchedule.Monday) && (talentShowSchedule.Monday))
                    {
                        hasOverlap = true;
                    }

                    if ((mainSchedule.Tuesday) && (talentShowSchedule.Tuesday))
                    {
                        hasOverlap = true;
                    }

                    if ((mainSchedule.Wednesday) && (talentShowSchedule.Wednesday))
                    {
                        hasOverlap = true;
                    }

                    if ((mainSchedule.Thursday) && (talentShowSchedule.Thursday))
                    {
                        hasOverlap = true;
                    }


                    if ((mainSchedule.Friday) && (talentShowSchedule.Friday))
                    {
                        hasOverlap = true;
                    }

                    if ((mainSchedule.Saturday) && (talentShowSchedule.Saturday))
                    {
                        hasOverlap = true;
                    }
                    if ((mainSchedule.Sunday) && (talentShowSchedule.Sunday))
                    {
                        hasOverlap = true;
                    }

                }
               
            }

            return hasOverlap;
        }
        public static bool CheckForBadScheduleOrder(TalentShowSchedule previousSchedule, TalentShowSchedule currentSchedule)
        {
            bool validSchedulerOrder = true;

            if (previousSchedule.TalentShowScheduleID == 0)
            {
                return validSchedulerOrder;
            }
            int previousEndHour = Functions.cmm_cint(Functions.GetHour(previousSchedule.EndTime));
            int previousEndMinute = Functions.cmm_cint(Functions.TimeMinute(previousSchedule.EndTime));

            int currentStartHour = Functions.cmm_cint(Functions.GetHour(currentSchedule.StartTime));
            int currentStartMinute= Functions.cmm_cint(Functions.TimeMinute(currentSchedule.StartTime));

            DateTime previousEndDateTime = new DateTime(2023, 1, 1, previousEndHour, previousEndMinute, 0);
            DateTime currentStartDateTime = new DateTime(2023, 1, 1, currentStartHour, currentStartMinute, 0);

            int minuteDifference = Functions.cmm_dateDiff(previousEndDateTime.ToString(), currentStartDateTime.ToString(), "m");

            if (minuteDifference != 0)
            { 
                validSchedulerOrder = false; 
            }

            return validSchedulerOrder;

        }
        public static CMM.TritonDigitalLog.SummaryRecordsByHour[] LoadTritonDataAllDates(int stationID, string startDate, string endDate)
        {
            //this will load all the Reports
            string localFunction = "TalentShowSchedule.LoadTritonData";

            TritonDigitalLog.SummaryRecordsByHour[] logList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-triton-log");
                data.AddParam("@StationID", stationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                logList = new TritonDigitalLog.SummaryRecordsByHour[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new TritonDigitalLog.SummaryRecordsByHour();
                    logList[counter].LoadRecord(row);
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
                data.Dispose();
            }


            return logList;
        }
    
        public static CMM.TritonDigitalLog.SummaryRecordsByHour LoadTritonData(TalentShowSchedule talentShowSchedule, string startDate, string endDate)
        {
            //this will load all the Reports
            string localFunction = "TalentShowSchedule.LoadTritonData";

            TritonDigitalLog.SummaryRecordsByHour[] logList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-triton-log");
                data.AddParam("@StationID", talentShowSchedule.StationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                logList = new TritonDigitalLog.SummaryRecordsByHour[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new TritonDigitalLog.SummaryRecordsByHour();
                    logList[counter].LoadRecord(row);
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
                data.Dispose();
            }


            //now that we have the list we want to only get days of week that matter
            for (int recordCounter = 0; recordCounter < logList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = logList[recordCounter];
                //initialize 
                summaryRecord.ValidRecord = false; ;

                int dayOfWeek = Functions.GetDayOfWeekNumber(summaryRecord.LogDate);
                switch (dayOfWeek)
                {
                    case Globals.DAY_OF_WEEK_MONDAY:
                        if (talentShowSchedule.Monday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_TUESDAY:
                        if (talentShowSchedule.Tuesday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_WEDNESDAY:
                        if (talentShowSchedule.Wednesday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_THURSDAY:
                        if (talentShowSchedule.Thursday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_FRIDAY:
                        if (talentShowSchedule.Friday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_SATURDAY:
                        if (talentShowSchedule.Saturday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_SUNDAY:
                        if (talentShowSchedule.Sunday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;


                }


            }

            //keep the good ones
            logList = Array.FindAll(logList, x => x.ValidRecord);

            //now parse out day parts
            int startHourPart = Functions.GetHour(talentShowSchedule.StartTime);

            //get the end time and add 59 minutes (so if its at 10:00 it goes to 10:59, but still grabs 10 hour)
            //if 9:30 it will go to 10:29, and get the 10 hour
            string endTime = talentShowSchedule.EndTime;
            endTime = Functions.DateAdd(endTime, "mins", 59);
            int endHourPart = Functions.GetHour(endTime);

            //because end hour would be the start of the next hour, we subtract one hour
            //for example 6am - 10am = hour part 6 and 10, but they play time is 6, 7, 8, 9 (hour)
            endHourPart = endHourPart - 1;
            if (endHourPart == -1) //was midnight
            {
                endHourPart = 23;    //need to make it 11p
            }
            for (int recordCounter = 0; recordCounter < logList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = logList[recordCounter];
                //initialize 
                summaryRecord.ValidRecord = false; ;


                if ((summaryRecord.HourPart >= startHourPart) && (summaryRecord.HourPart <= endHourPart))
                {
                    summaryRecord.ValidRecord = true; ;

                }


            }

            //keep the good ones
            logList = Array.FindAll(logList, x => x.ValidRecord);



            TritonDigitalLog.SummaryRecordsByHour finalylSummaryRecord = new TritonDigitalLog.SummaryRecordsByHour();

            for (int recordCounter = 0; recordCounter < logList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = logList[recordCounter];

                finalylSummaryRecord.SumTLHValue += summaryRecord.SumTLHValue;
                finalylSummaryRecord.SumSSValue += summaryRecord.SumSSValue;
                finalylSummaryRecord.SumCumeValue += summaryRecord.SumCumeValue;
                finalylSummaryRecord.ValidRecord = true;
                finalylSummaryRecord.CMMStationID = summaryRecord.CMMStationID;
                finalylSummaryRecord.LogDate = "N/A";
            }
            return finalylSummaryRecord;
        }

        public static CMM.TritonDigitalLog.SummaryRecordsByHour[] LoadTritonData(int stationID, string startDate, string endDate)
        {
            //this will load all the Reports
            string localFunction = "TalentShowSchedule.LoadTritonData";

            TritonDigitalLog.SummaryRecordsByHour[] logList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "TalentShowSchedule_Process";
                data.AddParam("@Type", "talent-show-schedule-triton-log");
                data.AddParam("@StationID", stationID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                dt = data.GetData(true, localFunction);
                logList = new TritonDigitalLog.SummaryRecordsByHour[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    logList[counter] = new TritonDigitalLog.SummaryRecordsByHour();
                    logList[counter].LoadRecord(row);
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
                data.Dispose();
            }


            return logList;
        }

        public static CMM.TritonDigitalLog.SummaryRecordsByHour LoadTritonDataNew(TalentShowSchedule talentShowSchedule, CMM.TritonDigitalLog.SummaryRecordsByHour[] filteredSummaryLogList)
        {

            //now that we have the list we want to only get days of week that matter
            for (int recordCounter = 0; recordCounter < filteredSummaryLogList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = filteredSummaryLogList[recordCounter];
                //initialize 
                summaryRecord.ValidRecord = false; ;

                int dayOfWeek = Functions.GetDayOfWeekNumber(summaryRecord.LogDate);
                switch (dayOfWeek)
                {
                    case Globals.DAY_OF_WEEK_MONDAY:
                        if (talentShowSchedule.Monday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;
                    case Globals.DAY_OF_WEEK_TUESDAY:
                        if (talentShowSchedule.Tuesday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_WEDNESDAY:
                        if (talentShowSchedule.Wednesday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_THURSDAY:
                        if (talentShowSchedule.Thursday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_FRIDAY:
                        if (talentShowSchedule.Friday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_SATURDAY:
                        if (talentShowSchedule.Saturday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;

                    case Globals.DAY_OF_WEEK_SUNDAY:
                        if (talentShowSchedule.Sunday)
                        {
                            summaryRecord.ValidRecord = true;
                        }
                        break;


                }


            }

            //keep the good ones
            filteredSummaryLogList = Array.FindAll(filteredSummaryLogList, x => x.ValidRecord);

            //now parse out day parts
            int startHourPart = Functions.GetHour(talentShowSchedule.StartTime);

            //get the end time and add 59 minutes (so if its at 10:00 it goes to 10:59, but still grabs 10 hour)
            //if 9:30 it will go to 10:29, and get the 10 hour
            string endTime = talentShowSchedule.EndTime;
            endTime = Functions.DateAdd(endTime, "mins", 59);
            int endHourPart = Functions.GetHour(endTime);

            //because end hour would be the start of the next hour, we subtract one hour
            //for example 6am - 10am = hour part 6 and 10, but they play time is 6, 7, 8, 9 (hour)
            endHourPart = endHourPart - 1;
            if (endHourPart == -1) //was midnight
            {
                endHourPart = 23;    //need to make it 11p
            }
            for (int recordCounter = 0; recordCounter < filteredSummaryLogList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = filteredSummaryLogList[recordCounter];
                //initialize 
                summaryRecord.ValidRecord = false; ;


                if ((summaryRecord.HourPart >= startHourPart) && (summaryRecord.HourPart <= endHourPart))
                {
                    summaryRecord.ValidRecord = true; ;

                }


            }

            //keep the good ones
            filteredSummaryLogList = Array.FindAll(filteredSummaryLogList, x => x.ValidRecord);



            TritonDigitalLog.SummaryRecordsByHour finalylSummaryRecord = new TritonDigitalLog.SummaryRecordsByHour();

            for (int recordCounter = 0; recordCounter < filteredSummaryLogList.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = filteredSummaryLogList[recordCounter];

                finalylSummaryRecord.SumTLHValue += summaryRecord.SumTLHValue;
                finalylSummaryRecord.SumSSValue += summaryRecord.SumSSValue;
                finalylSummaryRecord.SumCumeValue += summaryRecord.SumCumeValue;
                finalylSummaryRecord.ValidRecord = true;
                finalylSummaryRecord.CMMStationID = summaryRecord.CMMStationID;
                finalylSummaryRecord.LogDate = "N/A";
            }
            return finalylSummaryRecord;
        }
        public static CMM.TritonDigitalLog.SummaryRecordsByHour[] FilterOutValidDates(CMM.TritonDigitalLog.SummaryRecordsByHour[] summaryLogList1, string startDate, string endDate)
        {

            //filter out the dates
            for (int recordCounter = 0; recordCounter < summaryLogList1.Length; recordCounter++)
            {
                TritonDigitalLog.SummaryRecordsByHour summaryRecord = summaryLogList1[recordCounter];
                summaryRecord.ValidRecord = false;

                int startDateDiff = Functions.cmm_dateDiff(summaryRecord.LogDate, startDate);
                int endDateDiff = Functions.cmm_dateDiff(endDate, summaryRecord.LogDate);

                if ((startDateDiff >= 0) && (endDateDiff >= 0))
                {
                    summaryRecord.ValidRecord = true;

                }
            }

            CMM.TritonDigitalLog.SummaryRecordsByHour[] filteredSummaryLogList = Array.FindAll(summaryLogList1, x => x.ValidRecord);

            return filteredSummaryLogList;

        }
     
        
        public static DropDownData[] DropDownList(TalentShowSchedule[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TalentShowSchedule.List(0);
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
                TalentShowSchedule talentShowScheduleID = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = talentShowScheduleID.TalentShowScheduleID.ToString();
                //dropDownList[recordCounter].DropDownDescription = talentShowScheduleID.TalentShowScheduleName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/


        public static TalentShowSchedule[] FilterByStation(TalentShowSchedule[] talentShowScheduleList, int stationID)
        {
            TalentShowSchedule[] stationFilterList = Array.FindAll(talentShowScheduleList, x => x.StationID == stationID);
            return stationFilterList;

        }
        public static bool ValidRecord()
        {
            return true;
        }

        public static CMM.Station[] ValidateRecords()
        {
            CMM.TalentShowSchedule[] talentShowScheduleList = CMM.TalentShowSchedule.ListAll();
            CMM.TalentShow[] talentShowList = CMM.TalentShow.List();
            CMM.Station[] stationList = CMM.TalentShowSchedule.StationList();

            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                CMM.Station cmmStation = stationList[stationCounter];
                cmmStation.ValidRecord = true;

                //filter out by station
                TalentShowSchedule[] stationFilterList = FilterByStation(talentShowScheduleList, cmmStation.StationID);

                for (int scheduleCounter = 0;  scheduleCounter < stationFilterList.Length; scheduleCounter++)
                {
                    TalentShowSchedule talentShowSchedule = stationFilterList[scheduleCounter];

                    bool hasOverlap = CMM.TalentShowSchedule.CheckForOverlap(talentShowSchedule, stationFilterList);

                    if (hasOverlap)
                    {
                        cmmStation.ValidRecord = false;
                    }
                }
            }

            //filter out the good records, to only leave the bad
            stationList = Array.FindAll(stationList, x => x.ValidRecord == false);

            return stationList;
        }
        public class XMLReport
        {
            /*************************************************************************/
            /*  SETUP VAIRABLES TO USE
            /*************************************************************************/
            public bool ProcessSuccess = true;
            public string ProcessMessage = "";

            public int TalentShowID = 0;
            public string TalentShowName = "";

            public string StartDate = "";
            public string EndDate = "";

            public int SumSSValue = 0;
            public double SumTLHValue = 0;
            public int SumCumeValue = 0;
           // public int SumMonthlyCUMEValue = 0;

            //list of schedules
            public CMM.TalentShowSchedule.XMLReport.TalentSchedule[] ScheduleLog = null;

            /*************************************************************************/
            public XMLReport() { }
            /*************************************************************************/

            public static string BuildReport(int talentShowID, string startDate, string endDate)
            {
                System.Xml.Serialization.XmlSerializer errorSerializer = null;

                //get reference to the report to build
                XMLReport xmlReport = new XMLReport();
                string errorXML = "";
                string finalXML = "";

                //make sure the dates are in date format
                startDate = Functions.cmm_date(startDate);
                endDate = Functions.cmm_date(endDate);
                CMM.Market[] marketList = CMM.Market.List();

                TalentShowSchedule[] scheduleLog = null;

                //get the show we are working with
                TalentShow talentShow = new TalentShow(talentShowID);

                /*************************************************************/
                /* Validate the data */
                /*************************************************************/
                #region
                //if show ID doesn't eixists
                #region
                if (talentShow.TalentShowID == 0)
                {
                    xmlReport.ProcessSuccess = false;
                    xmlReport.ProcessMessage = "Talent Show not found";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //get the list of schedule logs for the show 
                #region
                scheduleLog = TalentShowSchedule.List(talentShowID);

                if (scheduleLog.Length == 0)
                {
                    xmlReport.ProcessSuccess = false;
                    xmlReport.ProcessMessage = "No Schedule Found";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //make sure there is a valid start date
                #region
                if (string.IsNullOrEmpty(startDate))
                {
                    xmlReport.ProcessSuccess = false;
                    xmlReport.ProcessMessage = "Not a valid Start Date";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //make sure there is a valid end date
                #region
                if (string.IsNullOrEmpty(endDate))
                {
                    xmlReport.ProcessSuccess = false;
                    xmlReport.ProcessMessage = "Not a valid End Date";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion
                #endregion


                //if we got this far, setup the resset of the report
                xmlReport.ScheduleLog = new TalentSchedule[scheduleLog.Length];
                xmlReport.TalentShowID = talentShow.TalentShowID;
                xmlReport.TalentShowName = talentShow.TalentShowName;
                xmlReport.StartDate = startDate;
                xmlReport.EndDate = endDate;

                //loop through the schedule log and create a report version
                for (int counter = 0; counter < scheduleLog.Length; counter++)
                {
                    //get quick reference
                    CMM.TalentShowSchedule talentShowSchedule = scheduleLog[counter];

                    //initialze the Schedule Log for the show
                    xmlReport.ScheduleLog[counter] = new TalentSchedule();
                    xmlReport.ScheduleLog[counter].ValidRecord = true;

                    //get the station of the show
                    CMM.Station cmmStation = new CMM.Station(talentShowSchedule.StationID);
                    CMM.Market findMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                    CMM.NielsenMarket nielsenMarket = new NielsenMarket(findMarket.NielsenMarketID);

                    xmlReport.ScheduleLog[counter].StationID = talentShowSchedule.StationID;
                    xmlReport.ScheduleLog[counter].StationName = cmmStation.StationName;
                    xmlReport.ScheduleLog[counter].MarketRank = nielsenMarket.NielsenMarketRank;
                    xmlReport.ScheduleLog[counter].MarketName = findMarket.MarketName;

                    if (!findMarket.PullForTalentShowReport)
                    {
                        xmlReport.ScheduleLog[counter].ValidRecord = false;
                    }

                    //check to see if we want to do the station
                    xmlReport.ScheduleLog[counter].ValidRecord = cmmStation.PullForTalentShowReport;


                    ///get the show designation 
                    CMM.TalentShowDesignation talentShowDesignation = new TalentShowDesignation(talentShowSchedule.TalentShowDesignationID);
                    xmlReport.ScheduleLog[counter].TalentShowDesignation = talentShowDesignation.TalentShowDesignationName;

                    //include the start/end time
                    xmlReport.ScheduleLog[counter].StartTime = Functions.cmm_time(talentShowSchedule.StartTime);
                    xmlReport.ScheduleLog[counter].EndTime = Functions.cmm_time(talentShowSchedule.EndTime);

                    //and tage the DOW settings
                    xmlReport.ScheduleLog[counter].Monday = Functions.CBoolToText(talentShowSchedule.Monday);
                    xmlReport.ScheduleLog[counter].Tuesday = Functions.CBoolToText(talentShowSchedule.Tuesday);
                    xmlReport.ScheduleLog[counter].Wednesday = Functions.CBoolToText(talentShowSchedule.Wednesday);
                    xmlReport.ScheduleLog[counter].Thursday = Functions.CBoolToText(talentShowSchedule.Thursday);
                    xmlReport.ScheduleLog[counter].Friday = Functions.CBoolToText(talentShowSchedule.Friday);
                    xmlReport.ScheduleLog[counter].Saturday = Functions.CBoolToText(talentShowSchedule.Saturday);
                    xmlReport.ScheduleLog[counter].Sunday = Functions.CBoolToText(talentShowSchedule.Sunday);

                    //Get a list of all the data for the data range and sum up all the information
                    //returning summary of the data only
                    TritonDigitalLog.SummaryRecordsByHour summaryResult = LoadTritonData(talentShowSchedule, startDate, endDate);

                    //add the summary for that shcedule log
                    xmlReport.ScheduleLog[counter].SumSSValue = summaryResult.SumSSValue;
                    xmlReport.ScheduleLog[counter].SumTLHValue = summaryResult.SumTLHValue;
                    xmlReport.ScheduleLog[counter].SumCUMEValue = summaryResult.SumCumeValue;
                //    xmlReport.ScheduleLog[counter].SumMonthlyCUMEValue = summaryResult.SumMonthlyCUMEValue;

                    //add the summary to the GRAND TOTAL
                    xmlReport.SumSSValue += summaryResult.SumSSValue;
                    xmlReport.SumTLHValue += summaryResult.SumTLHValue;
                    xmlReport.SumCumeValue += summaryResult.SumCumeValue;
                   // xmlReport.SumMonthlyCUMEValue += summaryResult.SumMonthlyCUMEValue;

                }

                xmlReport.ScheduleLog = Array.FindAll(xmlReport.ScheduleLog, x => x.ValidRecord == true);

                //write out the data
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    xmlSerializer.Serialize(textWriter, xmlReport);
                    finalXML = textWriter.ToString();
                }

                //return the restuls
                return finalXML;

            }


            /*************************************************************************/
                /*************************************************************************/
                /*  SUB CLASS to handle each station schedule
                /*************************************************************************/
            public class TalentSchedule
            {
                public int StationID = 0;
                public string StationName = "";

                public int MarketRank = 0;
                public string MarketName = "";

                public string TalentShowDesignation;

                public string StartTime = "";
                public string EndTime = "";

                public string Monday = "";
                public string Tuesday = "";
                public string Wednesday = "";
                public string Thursday = "";
                public string Friday = "";
                public string Saturday = "";
                public string Sunday = "";

                public int SumSSValue = 0;
                public double SumTLHValue = 0;
                public int SumCUMEValue = 0;
              //  public int SumMonthlyCUMEValue = 0;


                public bool ValidRecord = false;

                /*************************************************************************/
                public TalentSchedule() { }
                /*************************************************************************/
            }
        }

        public class XMLReportStation
        {
            /*************************************************************************/
            /*  SETUP VAIRABLES TO USE
            /*************************************************************************/
            public bool ProcessSuccess = true;
            public string ProcessMessage = "";

            public int StationID = 0;
            public string StationName = "";

            public string StartDate = "";
            public string EndDate = "";

            public int SumSSValue = 0;
            public double SumTLHValue = 0;
            public double SumCumeValue = 0;

            //list of schedules
            public CMM.TalentShowSchedule.XMLReportStation.MonthYear[] MonthYearLog = null;

            /*************************************************************************/
            public XMLReportStation() { }
            /*************************************************************************/

            public static string BuildReport(int stationID, string startDate, string endDate)
            {
                System.Xml.Serialization.XmlSerializer errorSerializer = null;

                //get reference to the report to build
                XMLReportStation xmlReportStation = new XMLReportStation();
                string errorXML = "";
                string finalXML = "";

                //make sure the dates are in date format
                startDate = Functions.cmm_date(startDate);
                endDate = Functions.cmm_date(endDate);
              //  CMM.Market[] marketList = CMM.Market.List();
                CMM.TalentShow[] talentShowList = CMM.TalentShow.List();

                TalentShowSchedule[] scheduleLog = null;

                //get the show we are working with
                CMM.Station cmmStation = new Station(stationID);

                /*************************************************************/
                /* Validate the data */
                /*************************************************************/
                #region
                //if station doesn't exists
                #region
                if (cmmStation.StationID == 0)
                {
                    xmlReportStation.ProcessSuccess = false;
                    xmlReportStation.ProcessMessage = "Station not found";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReportStation.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReportStation);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //get the list of schedule logs for the show 
                #region
                scheduleLog = TalentShowSchedule.ListByStation(cmmStation.StationID);

                if (scheduleLog.Length == 0)
                {
                    xmlReportStation.ProcessSuccess = false;
                    xmlReportStation.ProcessMessage = "No Schedule Found";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReportStation.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReportStation);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //make sure there is a valid start date
                #region
                if (string.IsNullOrEmpty(startDate))
                {
                    xmlReportStation.ProcessSuccess = false;
                    xmlReportStation.ProcessMessage = "Not a valid Start Date";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReportStation.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReportStation);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion

                //make sure there is a valid end date
                #region
                if (string.IsNullOrEmpty(endDate))
                {
                    xmlReportStation.ProcessSuccess = false;
                    xmlReportStation.ProcessMessage = "Not a valid End Date";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReportStation.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReportStation);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;

                }
                #endregion
                #endregion

                //calculate how many months
                string startMonthDate = Functions.cmm_firstDayOfMonth(startDate);
                string lastMonthDate = Functions.cmm_lastDayOfMonth(endDate);

                //get the # of months
                int numMonths = Functions.cmm_dateDiff(lastMonthDate, startMonthDate, "month");
                numMonths++;

                //if we got this far, setup the resset of the report
                xmlReportStation.StationID = cmmStation.StationID;
                xmlReportStation.StationName = cmmStation.StationName;
                xmlReportStation.StartDate = startDate;
                xmlReportStation.EndDate = endDate;
                xmlReportStation.MonthYearLog = new MonthYear[numMonths];

                for (int monthCounter = 0; monthCounter < numMonths; monthCounter++)
                {

                    string newMonth = Functions.DateAdd(startDate, "month", monthCounter);
                    int monthNumber = Functions.GetMonthNumber(newMonth);
                    int monthYear = Functions.GetYear(newMonth);

                    xmlReportStation.MonthYearLog[monthCounter] = new MonthYear();

                    CMM.TalentShowSchedule.XMLReportStation.MonthYear monthYearLog = xmlReportStation.MonthYearLog[monthCounter];
                    monthYearLog.Month = monthNumber;
                    monthYearLog.Year = monthYear;
                    monthYearLog.ScheduleLog = new TalentSchedule[scheduleLog.Length];

                    string monthStartDate = Functions.cmm_firstDayOfMonth(newMonth);
                    string monthLastDate = Functions.cmm_lastDayOfMonth(newMonth);


                    TritonDigitalLog.SummaryRecordsByHour[] filteredMonthDataList = LoadTritonDataAllDates(cmmStation.StationID, monthStartDate, monthLastDate);

                    //loop through the schedule log and create a report version
                    for (int counter = 0; counter < scheduleLog.Length; counter++)
                    {
                        //get quick reference
                        CMM.TalentShowSchedule talentShowSchedule = scheduleLog[counter];
                        CMM.TalentShow talentShow = CMM.TalentShow.Find(talentShowList, talentShowSchedule.TalentShowID);

                        //initialze the Schedule Log for the show
                        monthYearLog.ScheduleLog[counter] = new XMLReportStation.TalentSchedule();
                        monthYearLog.ScheduleLog[counter].ValidRecord = true;

                        monthYearLog.ScheduleLog[counter].TalentShowID = talentShowSchedule.TalentShowID;
                        monthYearLog.ScheduleLog[counter].TalentShowName = talentShow.TalentShowName;


                        //include the start/end time
                        monthYearLog.ScheduleLog[counter].StartTime = Functions.cmm_time(talentShowSchedule.StartTime);
                        monthYearLog.ScheduleLog[counter].EndTime = Functions.cmm_time(talentShowSchedule.EndTime);

                        //and tage the DOW settings
                        monthYearLog.ScheduleLog[counter].Monday = Functions.CBoolToText(talentShowSchedule.Monday);
                        monthYearLog.ScheduleLog[counter].Tuesday = Functions.CBoolToText(talentShowSchedule.Tuesday);
                        monthYearLog.ScheduleLog[counter].Wednesday = Functions.CBoolToText(talentShowSchedule.Wednesday);
                        monthYearLog.ScheduleLog[counter].Thursday = Functions.CBoolToText(talentShowSchedule.Thursday);
                        monthYearLog.ScheduleLog[counter].Friday = Functions.CBoolToText(talentShowSchedule.Friday);
                        monthYearLog.ScheduleLog[counter].Saturday = Functions.CBoolToText(talentShowSchedule.Saturday);
                        monthYearLog.ScheduleLog[counter].Sunday = Functions.CBoolToText(talentShowSchedule.Sunday);

                        //Get a list of all the data for the data range and sum up all the information
                        //returning summary of the data only
                        TritonDigitalLog.SummaryRecordsByHour summaryResult = LoadTritonDataNew(talentShowSchedule, filteredMonthDataList);

                        //add the summary for that shcedule log
                        monthYearLog.ScheduleLog[counter].SumSSValue = summaryResult.SumSSValue;
                        monthYearLog.ScheduleLog[counter].SumTLHValue = summaryResult.SumTLHValue;
                    //    monthYearLog.ScheduleLog[counter].SumMonthlyCUMEValue = summaryResult.SumMonthlyCUMEValue;
                        monthYearLog.ScheduleLog[counter].SumCumeValue = summaryResult.SumCumeValue;

                        monthYearLog.ScheduleLog[counter].Month = monthNumber;
                        monthYearLog.ScheduleLog[counter].Year = monthYear;



                        //add the summary to the GRAND TOTAL
                        xmlReportStation.SumSSValue += summaryResult.SumSSValue;
                        xmlReportStation.SumTLHValue += summaryResult.SumTLHValue;
                        xmlReportStation.SumCumeValue += summaryResult.SumCumeValue;

                    }

                    // monthYearLog = Array.FindAll(monthYearLog, x => x. == true);
                }
                //write out the data
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(xmlReportStation.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    xmlSerializer.Serialize(textWriter, xmlReportStation);
                    finalXML = textWriter.ToString();
                }

                //return the restuls
                return finalXML;

            }


            /*************************************************************************/
            /*************************************************************************/
            /*  SUB CLASS to handle each station schedule
            /*************************************************************************/
            public class MonthYear
            {
                public int Year = 0;
                public int Month = 0;

                //list of schedules
                public CMM.TalentShowSchedule.XMLReportStation.TalentSchedule[] ScheduleLog = null;

                public bool ValidRecord = false;

                /*************************************************************************/
                public MonthYear() { }
                /*************************************************************************/
            }

            /*************************************************************************/
            /*************************************************************************/
            /*  SUB CLASS to handle each station schedule
            /*************************************************************************/
            public class TalentSchedule
            {
                public int TalentShowID = 0;
                public string TalentShowName = "";

                public string StartTime = "";
                public string EndTime = "";

                public string Monday = "";
                public string Tuesday = "";
                public string Wednesday = "";
                public string Thursday = "";
                public string Friday = "";
                public string Saturday = "";
                public string Sunday = "";

                public int SumSSValue = 0;
                public double SumTLHValue = 0;
                public int SumCumeValue = 0;
               // public int SumMonthlyCUMEValue = 0;

                public int Month = 0;
                public int Year = 0;

                public bool ValidRecord = false;

                /*************************************************************************/
                public TalentSchedule() { }
                /*************************************************************************/
            }
        }

        public class XMLStationList
        {
            /*************************************************************************/
            /*  SETUP VAIRABLES TO USE
            /*************************************************************************/
            public bool ProcessSuccess = true;
            public string ProcessMessage = "";

            public int StationID = 0;
            public string StationName = "";
            public string MarketName = "";
            public string FormatName = "";
            public string EVPP = "";


            /*************************************************************************/
            public XMLStationList() { }
            /*************************************************************************/

            public static string BuildReport()
            {
                System.Xml.Serialization.XmlSerializer errorSerializer = null;
                string finalXML = "";

                //get reference to the report to build
                XMLReportStation xmlReportStation = new XMLReportStation();

                CMM.Station[] stationList = StationList();
                CMM.Market[] marketList = CMM.Market.List();
                CMM.Format[] formatList = CMM.Format.List();


                CMM.TalentShowSchedule.XMLStationList[] xmlStationList = new CMM.TalentShowSchedule.XMLStationList[stationList.Length];

                int currentMarketID = 0;
                string evppName = "";
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    CMM.Station cmmStation = stationList[stationCounter];
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                    CMM.Format cmmFormat = CMM.Format.Find(formatList, cmmStation.FormatID);

                    if (currentMarketID != cmmMarket.MarketID)
                    {
                        evppName = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(cmmStation.StationID, cmmStation.FormatID, cmmStation.MarketID, "EVPP", "name");

                    }


                    xmlStationList[stationCounter] = new XMLStationList();

                    xmlStationList[stationCounter].StationID = cmmStation.StationID;
                    xmlStationList[stationCounter].StationName = cmmStation.StationName;
                    xmlStationList[stationCounter].MarketName = cmmMarket.MarketName;
                    xmlStationList[stationCounter].FormatName = cmmFormat.FormatName;
                    xmlStationList[stationCounter].EVPP = evppName;

                    currentMarketID = cmmMarket.MarketID;

                }
                //write out the data
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(xmlStationList.GetType());
                using (StringWriter textWriter = new StringWriter())
                {
                    xmlSerializer.Serialize(textWriter, xmlStationList);
                    finalXML = textWriter.ToString();
                }

                //return the restuls
                return finalXML;

            }

            public static CMM.Station[] StationList()
            {
                string localFunction = "TalentShowSchedule.XMLStationList.StationList";

                CMM.Station[] stationList = null;
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "TalentShowSchedule_Process";
                    data.AddParam("@Type", "talent-show-schedule-station-list");
                    dt = data.GetData(true, localFunction);
                    stationList = new CMM.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        stationList[counter] = new CMM.Station();
                        stationList[counter].LoadRecord(row);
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
                    data.Dispose();
                }


                return stationList;
            }


        }
    }

}
