using System;
using System.Data;

namespace CMM
{
   
    public class CalendarOfEvents
    {
        public int ScheduleID = 0;
         public string StartDate = null;
         public string EndDate = null;
        public int PersonnelID = 0;
         public string PersonnelName = "";
         public string Notes = "";
        public int EventType = 0;
         public string DateRemoved = null;
         public string RemovedBy = "";
        
        //non db
        public int EventID = 0;
         public string EventNotes = "";
        public string Link = "";

        public CalendarOfEvents()
        {

        }
        public static void Remove(int scheduleID = 0)
            { 

                if (scheduleID == 0)
                {
                    scheduleID = Functions.cmm_cint(Functions.FormData("ScheduleID"));
                }

                DatabaseConnect data = new DatabaseConnect();
                int currentUserID = Functions.IntranetUserID();

                try
                {
                    
                    data.StoredProcedure = "CalendarOfEvents_Process";
                    data.AddParam("@Type", "calendarevent-remove");
                    data.AddParam("@ScheduleID", scheduleID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    data.Execute(true);
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("CalendarOfEvents.Remove", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
        public static void Add(string startDate = "", string endDate = "", string notes = "", int eventType = -1)
        {
            if (string.IsNullOrEmpty(startDate))
            {
                startDate = Functions.FormData("StartDate");
            }
            if (string.IsNullOrEmpty(endDate))
            {
                endDate = Functions.FormData("EndDate");
            }
            if (string.IsNullOrEmpty(notes))
            {
                notes = Functions.FormData("Notes");
            }
            if (eventType == -1)
            {
                eventType = Functions.cmm_cint(Functions.FormData("EventType"));
            }

            DatabaseConnect data = new DatabaseConnect();
            int currentUserID = Functions.IntranetUserID();

            try
            {
                
                data.StoredProcedure = "CalendarOfEvents_Process";
                data.AddParam("@Type", "calendarevent-add");
                data.AddParam("@PersonnelID", Functions.IntranetUserID());
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDate", endDate);
                data.AddParam("@Notes", notes);
                data.AddParam("@EventType", eventType);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalendarOfEvents.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public void LoadRecord(DataRow row, string additionalFields = "")
        {
            try
            {

                this.ScheduleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScheduleID", "CalendarOfEvents.LoadData"));
                this.StartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "ScheduleDate", "CalendarOfEvents.LoadData"));
                this.EndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "EndDate", "CalendarOfEvents.LoadData"));
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", "CalendarOfEvents.LoadData");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", "CalendarOfEvents.LoadData");


                if (!string.IsNullOrEmpty(Functions.cmm_cstr(this.EndDate)))
                {
                    TimeSpan time = new TimeSpan(23, 59, 0);
                    DateTime newDate = Convert.ToDateTime(Functions.cmm_date(this.EndDate));
                    this.EndDate = CMM.Functions.cmm_date(newDate.Add(time));
                }


                this.Notes = DatabaseConnect.DataRowField(row, "Notes", "Calendar.LoadData");
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", "CalendarOfEvents.LoadData"));
                this.EventType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EventType", "CalendarOfEvents.LoadData"));

                if (!string.IsNullOrEmpty(additionalFields))
                {
                    if (Functions.cmm_findValue(additionalFields, "Name"))
                    {
                        this.PersonnelName = DatabaseConnect.DataRowField(row, "Name", "Calendar.LoadData");
                    }
                }

            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("CalendarOfEvents.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void LoadFocusBlogData(DataRow row)
        {
            string salesOrderName = DatabaseConnect.DataRowField(row, "SalesOrderName", "CalendarOfEvents.LoadFocusBlogData");
            int numRooms = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStudies", "CalendarOfEvents.LoadFocusBlogData"));

            this.Notes = salesOrderName + " Rooms: " + numRooms;

            this.StartDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "InFieldDate", "CalendarOfEvents.LoadFocusBlogData"));
            this.EndDate = Functions.cmm_date(DatabaseConnect.DataRowField(row, "OutOfFieldDate", "CalendarOfEvents.LoadFocusBlogData"));

            if (!string.IsNullOrEmpty(Functions.cmm_cstr(this.EndDate)))
            {
                TimeSpan time = new TimeSpan(23, 59, 0);
                DateTime newDate = Convert.ToDateTime(Functions.cmm_date(this.EndDate));
                this.EndDate = CMM.Functions.cmm_date(newDate.Add(time));
            }           
        }
         public string CreateEvent()
        {
            string eventData = "";


            if ((!string.IsNullOrEmpty(this.StartDate)) && (!string.IsNullOrEmpty(this.EndDate)))
            {
                this.StartDate = Functions.cmm_dateYearFirst(this.StartDate);
                this.EndDate = Functions.cmm_dateYearFirst(this.EndDate);

                if (this.StartDate != this.EndDate)
                {
                    this.EndDate = Functions.DateAdd(this.EndDate, "d", 1);
                    this.EndDate = Functions.cmm_dateYearFirst(this.EndDate);
                }

                eventData = "{id:'" + this.EventID + "', title:'" + Functions.cmm_javascript(this.EventNotes) + "', start: '" + Functions.cmm_cstr(this.StartDate) + "', end: '" + Functions.cmm_cstr(this.EndDate) + "', allDay: true}";


            }

            return eventData;

        }

        public static CalendarOfEvents[] AffectedByPersonnel(int personnelID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            CalendarOfEvents[] theList = null;
            int counter = 0;
            string localFunction = "CalendarOfEvents.AffectedByPersonnel";
            try
            {
                data.StoredProcedure = "CalendarOfEvents_Process";
                data.AddParam("@type", "calendarevent-affected-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new CalendarOfEvents[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CalendarOfEvents();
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
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }
        public static CalendarOfEvents[] List(int eventType)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalendarOfEvents[] list = null;
            int counter = 0;
            int currentUserID = Functions.IntranetUserID();

            try
            {
                
                data.StoredProcedure = "CalendarOfEvents_Process";
                data.AddParam("@Type", "calendarevent-list");
                data.AddParam("@EventType", eventType);               
                dt = data.GetData(true, "CalendarOfEvents.List");
                list = new CalendarOfEvents[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CalendarOfEvents();
                    list[counter].LoadRecord(row, "Name");

                    if (eventType == 0)
                    {
                        if (currentUserID == list[counter].PersonnelID)
                        {
                            list[counter].Link = CMM.Links.Personnel(list[counter].PersonnelID, list[counter].PersonnelName);
                        }
                    }
                    counter++;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalendarOfEvents.List", Functions.WebsiteRootLocation());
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
        /*******************************************************************************************************************************************************/
        public class StaffSchedule
        {
            public CalendarOfEvents Event = null;

            public StaffSchedule()
            {

            }
            public StaffSchedule(int scheduleID)
            {

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                
                try
                {
                    
                    data.StoredProcedure = "CalendarOfEvents_Process";
                    data.AddParam("@Type", "staffschedule-information");
                    data.AddParam("@ScheduleID", scheduleID);
                    dt = data.GetData(true, "StaffSchedule");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.Event = new CalendarOfEvents();
                        this.Event.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("StaffSchedule.List", Functions.WebsiteRootLocation());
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
            public static string CreateEvents()
            {
                CMM.CalendarOfEvents[] events = CalendarOfEvents.List(0);
                string eventList = "";
                int currentUserID = Functions.IntranetUserID();

                for (int counter = 0; counter < events.Length; counter++)
                {
                    CMM.CalendarOfEvents current = events[counter];

                    if (!string.IsNullOrEmpty(eventList))
                    {
                        eventList += ",";
                    }

                    if (currentUserID == current.PersonnelID)
                    {
                        current.EventID = current.ScheduleID;
                    }
                    current.EventNotes = current.PersonnelName + ":  " + Functions.cmm_javascript(current.Notes);
                    eventList += current.CreateEvent();
                }

                return eventList;
            }
            public static string Download(int pageID)
            {
                CMM.CMM_CSVFile csvFile = new CMM.CMM_CSVFile();
                csvFile.Initialize(pageID);
                CMM.CalendarOfEvents[] events = CalendarOfEvents.List(0);

                csvFile.Append("Name");
                csvFile.Append("Start Date");
                csvFile.Append("End Date");
                csvFile.Append("Deleted Date");
                csvFile.Append("Deleted By");
                csvFile.Append("Notes", true);

                for (int counter = 0; counter < events.Length; counter++)
                {
                    CMM.CalendarOfEvents currentEvent = events[counter];

                    csvFile.Append(currentEvent.PersonnelName);
                    csvFile.Append(currentEvent.StartDate);
                    csvFile.Append(currentEvent.EndDate);
                    csvFile.Append(currentEvent.Notes, true);
                }

                return csvFile.FileName;

            }
            
        }
        public class CalloutExtraQuestion
        {
            public CalendarOfEvents Event = null;

            public CalloutExtraQuestion()
            {

            }           
            public static string CreateEvents()
            {
                CMM.CalendarOfEvents[] events = CalendarOfEvents.List(2);
                string eventList = "";
                int currentUserID = Functions.IntranetUserID();

                for (int counter = 0; counter < events.Length; counter++)
                {
                    CMM.CalendarOfEvents current = events[counter];

                    if (!string.IsNullOrEmpty(eventList))
                    {
                        eventList += ",";
                    }

                    if (currentUserID == current.PersonnelID)
                    {
                        current.EventID = current.ScheduleID;
                    }
                    current.EventNotes = current.PersonnelName + ":  " + Functions.cmm_javascript(current.Notes);
                    eventList += current.CreateEvent();
                }

                return eventList;
            }

        }
        public class FocusBlog
        {
            public FocusBlog()
            {

            }

            public static CalendarOfEvents[] FocusBlogList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalendarOfEvents[] list = null;
                int counter = 0;

                try
                {
                    
                    data.StoredProcedure = "CalendarOfEvents_Process";
                    data.AddParam("@Type", "focusblog-calendar-events");
                    dt = data.GetData(true, "FocusBlogList");
                    list = new CalendarOfEvents[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {

                        list[counter] = new CalendarOfEvents();
                        list[counter].LoadFocusBlogData(row); 
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("FocusBlogList", Functions.WebsiteRootLocation());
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
            public static string CreateEvents()
            {
                string eventList = "";
                int currentUserID = Functions.IntranetUserID();
                
                //get the focus blog sales order list
                CMM.CalendarOfEvents[] focusBlogSalesOrders = FocusBlog.FocusBlogList();

                //get the manual entries
                CMM.CalendarOfEvents[] events = CalendarOfEvents.List(1);

                //combine them
                CMM.CalendarOfEvents[] allEvents = new CMM.CalendarOfEvents[focusBlogSalesOrders.Length + events.Length];

                int counter = 0;

                for (int tempCounter = 0; tempCounter < focusBlogSalesOrders.Length; tempCounter++)
                {
                    allEvents[counter] = new CMM.CalendarOfEvents();
                    allEvents[counter] = focusBlogSalesOrders[tempCounter];
                    counter++;
                }

                for (int tempCounter = 0; tempCounter < events.Length; tempCounter++)
                {
                    allEvents[counter] = new CMM.CalendarOfEvents();
                    allEvents[counter] = events[tempCounter];
                    counter++;
                }

                for (int tempCounter = 0; tempCounter < allEvents.Length; tempCounter++)
                {
                    CMM.CalendarOfEvents current = allEvents[tempCounter];

                    

                    if (currentUserID == current.PersonnelID)
                    {
                        current.EventID = current.ScheduleID;
                    }

                    if (!string.IsNullOrEmpty(current.PersonnelName))
                    {
                        current.EventNotes = current.PersonnelName + ":  " + Functions.cmm_javascript(current.Notes);
                    }
                    else
                    {
                        current.EventNotes = Functions.cmm_javascript(current.Notes);

                    }

                    string writeEvent = current.CreateEvent();

                    if (!string.IsNullOrEmpty(writeEvent))
                    {
                        if (!string.IsNullOrEmpty(eventList))
                        {
                            eventList += ",";
                        }
                        eventList += writeEvent;

                    }
                }

                return eventList;
            }
        }

        public class JoinMe
        {
            public JoinMe()
            {

            }

            public static string CreateEvents()
            {
                CMM.CalendarOfEvents[] events = CalendarOfEvents.List(3);
                string eventList = "";
                int currentUserID = Functions.IntranetUserID();

                for (int counter = 0; counter < events.Length; counter++)
                {
                    CMM.CalendarOfEvents current = events[counter];

                    if (!string.IsNullOrEmpty(eventList))
                    {
                        eventList += ",";
                    }

                    if (currentUserID == current.PersonnelID)
                    {
                        current.EventID = current.ScheduleID;
                    }
                    current.EventNotes = current.PersonnelName + ":  " + Functions.cmm_javascript(current.Notes);
                    eventList += current.CreateEvent();
                }

                return eventList;
            }
        }
    }
}
