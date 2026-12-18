using System;
using System.Data;

namespace CMM
{

    public class StaffSchedule
    {
        //****************************************************************************************************************
        //                                                   VARIABLES
        //****************************************************************************************************************
        #region
        public int PersonnelID = 0;
         public string Name = "";
         public string Notes = "";
        #endregion


        //****************************************************************************************************************
        //                                                    CONSTRUCTORS
        //**************************************************************************************************************** 
        #region
        public StaffSchedule()
        { }
        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region       
        private void LoadRecord(DataRow row)
        {
            //------------------------------------------------------------------------------------------------------------
            //This is a one stop function that pulls in a data row full of field information and returns 
            //the data
            //------------------------------------------------------------------------------------------------------------

            try
            {
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.Name = DatabaseConnect.DataRowField(row, "Name");
                this.Notes = DatabaseConnect.DataRowField(row, "Notes");
               
            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("StaffSchedule.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static StaffSchedule[] GetList()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            StaffSchedule[] list = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "CalendarOfEvents_Process";
                data.AddParam("@Type", "staffschedule-outofoffice");
                dt = data.GetData(true, "StaffSchedule.GetList");
                list = new StaffSchedule[dt.Rows.Count];
                
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new StaffSchedule();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("StaffSchedule.GetList", Functions.WebsiteRootLocation());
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

        public string FinalStaffNote()
        {

            string finalNote = "";

            if (!Functions.cmm_stringExists(this.Notes, "[TZ]"))
            {
                return this.Notes;
            }

            int timezoneLocation = Functions.FindStringLocation(this.Notes, "[TZ]");
            int endTimeZoneLocation = Functions.FindStringLocation(this.Notes, "[/TZ]");
            endTimeZoneLocation += 6;

            int charDifference = endTimeZoneLocation - timezoneLocation;

            string timeZoneString = Functions.cmm_cstr(Functions.cmm_mid(this.Notes, timezoneLocation, charDifference));

            string trimTimeZoneString = Functions.cmm_replace(timeZoneString, "[TZ]", "");
            trimTimeZoneString = Functions.cmm_replace(trimTimeZoneString, "[/TZ]", "");
            double timeZoneDifference = Functions.cmm_csng(trimTimeZoneString);
            int minutesDifferent = Functions.cmm_cint(timeZoneDifference * 60);

            string cincyTimeNow = Functions.Now();
            string cincyWriteTime = Functions.cmm_time(cincyTimeNow);
            string cinyDayOfWeek = Functions.GetDayOfWeekName(cincyTimeNow);

            string localTime = Functions.DateAdd(cincyTimeNow, "min", minutesDifferent);
            string localWriteTime = Functions.cmm_time(localTime);
            string localDayOfWeek = Functions.GetDayOfWeekName(localTime);

            string writeTimeLog = "Cincy (" + cincyWriteTime + ") MyTime (";

            if (cinyDayOfWeek != localDayOfWeek)
            {
                writeTimeLog += localDayOfWeek + " ";
            }
            writeTimeLog += localWriteTime;
            writeTimeLog += ")";


            finalNote = this.Notes;
            finalNote = Functions.cmm_replace(finalNote, timeZoneString, writeTimeLog);


            return finalNote;
        }
        #endregion

    }
}
