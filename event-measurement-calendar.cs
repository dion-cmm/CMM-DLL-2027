using System;
using System.IO;
using System.Data;
using Microsoft.Graph.Models;

namespace CMM
{
    public class EventMeasurementCalendar
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 280;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 659;
        /************************************************************************************************/

        /*************************************************************************/
        public int EventMeasurementCalendarID = 0;
        public string EventName = "";
        public string EventDescription = "";
        public int SubmittedByID = 0;
        public string StartDate = "";
        public string EndDate = "";
        public int AlertNumDays = 0;
        public string DateAlertSent = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";


        //for filtering
        public bool ValidRecord = false;

        //for rendering 5.27.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /************************************************************************************************/
        public EventMeasurementCalendar() { }
        public EventMeasurementCalendar(int eventMeasurementCalendarID)
        {
            string localFunction = "EventMeasurementCalendar({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            try
            {
                data.StoredProcedure = "EventMeasurementCalendar_Process";
                data.AddParam("@Type", "event-measurement-calendar-information");
                data.AddParam("@EventMeasurementCalendarID", eventMeasurementCalendarID);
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
            string localFunction = "EventMeasurementCalendar.LoadRecord(" + function + ")";
            try
            {
                this.EventMeasurementCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EventMeasurementCalendarID", localFunction));
                this.EventName = DatabaseConnect.DataRowField(row, "EventName", localFunction);
                this.EventDescription = DatabaseConnect.DataRowField(row, "EventDescription", localFunction);
                this.SubmittedByID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SubmittedByID", localFunction));
                this.StartDate = DatabaseConnect.DataRowField(row, "StartDate", localFunction);
                this.EndDate = DatabaseConnect.DataRowField(row, "EndDate", localFunction);
                this.AlertNumDays = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertNumDays", localFunction));
                this.DateAlertSent = DatabaseConnect.DataRowField(row, "DateAlertSent", localFunction);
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
        /************************************************************************************************/

        /************************************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "EventMeasurementCalendar.Add()";

            if (string.IsNullOrEmpty(this.EventName))
            {
                return JSON.jsonWrite(false, "Please enter a name for the Event");
            }

            try
            {

                data.StoredProcedure = "EventMeasurementCalendar_Process";
                data.AddParam("@Type", "event-measurement-calendar-add");
                data.AddParam("@EventName", this.EventName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.EventMeasurementCalendarID = data.NewID(true);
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

            //if we got an ID, then let's update the rest of the stuff
            if (this.EventMeasurementCalendarID > 0)
            {
                this.Update("SubmittedByID", this.SubmittedByID);
                //      this.Update("EventDescription", this.EventDescription);
                //    this.Update("StartDate", this.StartDate);
                //  this.Update("EndDate", this.EndDate);
                //this.Update("AlertNumDays", this.AlertNumDays);

                //now add the default users
                EventMeasurementCalendar.Contact.AddDefaultContacts(this.EventMeasurementCalendarID);

                //retunr all good
                return JSON.jsonWrite(true, this.EventMeasurementCalendarID.ToString());
            }


            return JSON.jsonWrite(false, "There was a problem adding the Event");


        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(EventMeasurementCalendar.MasterTableID, fieldName, this.EventMeasurementCalendarID, fieldValue);
        }
        public static void Update(int eventMeasurementCalendarID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            EventMeasurementCalendar record = new EventMeasurementCalendar(eventMeasurementCalendarID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            string currentUser = Functions.CurrentUser();
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", currentUser);
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static EventMeasurementCalendar[] List(bool showPreviousEvents = false)
        {
            string localFunction = "EventMeasurementCalendar.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EventMeasurementCalendar[] theList = new EventMeasurementCalendar[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "EventMeasurementCalendar_Process";
                data.AddParam("@Type", "event-measurement-calendar-list");
                data.AddParam("@ShowPreviousEvents", Functions.CBoolToNumber(showPreviousEvents));
                dt = data.GetData(true, localFunction);
                theList = new EventMeasurementCalendar[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EventMeasurementCalendar();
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
                data.Dispose();
            }

            return theList;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static EventMeasurementCalendar[] GetAlertList()
        {
            string localFunction = "EventMeasurementCalendar.GetAlertList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            EventMeasurementCalendar[] theList = new EventMeasurementCalendar[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "EventMeasurementCalendar_Process";
                data.AddParam("@Type", "event-measurement-calendar-alert-list");
                dt = data.GetData(true, localFunction);
                theList = new EventMeasurementCalendar[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new EventMeasurementCalendar();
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
                data.Dispose();
            }

            return theList;

        }
        public static void SendAlerts()
        {
            CMM.EventMeasurementCalendar[] alertList = GetAlertList();

            for (int counter = 0; counter < alertList.Length; counter++)
            {
                CMM.EventMeasurementCalendar eventCalendar = alertList[counter];
                SendIndividualAlert(eventCalendar);
            }
        }

        public static void SendIndividualAlert(CMM.EventMeasurementCalendar eventCalendar)
        {
            //get a list of the contacts
            CMM.EventMeasurementCalendar.Contact[] contactList = CMM.EventMeasurementCalendar.Contact.List(eventCalendar.EventMeasurementCalendarID);

            //get who entered the event and use them as the FROM email
            #region
            CMM.Personnel submittedByPersonnel = new Personnel(eventCalendar.SubmittedByID);
            string emailFrom = submittedByPersonnel.Email;
            if (string.IsNullOrEmpty(emailFrom))
            {
                emailFrom = "cmm_reports@iheartmedia.com";
            }
            #endregion

            //build the email list
            #region
            string emailToList = "";
            for (int contactCounter = 0; contactCounter < contactList.Length; contactCounter++)
            {
                CMM.EventMeasurementCalendar.Contact eventContact = contactList[contactCounter];
                CMM.Personnel personnel = new Personnel(eventContact.PersonnelID);

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    emailToList += personnel.Email + ";";
                }
            }
            #endregion

            //build the date range
            #region
            string dateRange = "";
            string writeStartDate = "";
            string writeEndDate = "";

            if (!string.IsNullOrEmpty(eventCalendar.StartDate))
            {
                writeStartDate = Functions.WriteOutFullDate(eventCalendar.StartDate);
            }

            if (!string.IsNullOrEmpty(eventCalendar.EndDate))
            {
                writeEndDate = Functions.WriteOutFullDate(eventCalendar.EndDate);
            }

            if ((!string.IsNullOrEmpty(writeStartDate)) && (!string.IsNullOrEmpty(writeEndDate)))
            {
                dateRange = writeStartDate + " - " + writeEndDate;
            }
            else
            {
                dateRange = writeStartDate;
            }
            #endregion


            //build the email
            #region
            CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 367);
            cmmEmail.To = emailToList;
            cmmEmail.From = emailFrom;
            cmmEmail.Subject = CMM.Functions.cmm_replace(cmmEmail.Subject, "[EVENT_NAME]", eventCalendar.EventName);
            cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[EVENT_NAME]", eventCalendar.EventName);
            cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[ADDED_BY]", eventCalendar.AddedBy);
            cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[DESCRIPTION]", CMM.Functions.cmm_text(eventCalendar.EventDescription));
            cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[DATE_RANGE]", dateRange);
            cmmEmail.Send();
            #endregion

            //update the alert was sent
            eventCalendar.Update("DateAlertSent", "getdate()");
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
                fieldID = AdminField.GetFieldID(CMM.EventMeasurementCalendar.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.EventMeasurementCalendarID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion



        public class Contact
        {

            /************************************************************************************************/
            private const int MasterTableID = 660;
            /************************************************************************************************/

            /*************************************************************************/
            public int EventMeasurementCalendarContactID = 0;
            public int EventMeasurementCalendarID = 0;
            public int PersonnelID = 0;
            public string DateAdded = "";
            public string AddedBy = "";


            //for filtering
            public bool ValidRecord = false;

            //for rendering 5.27.26
            public CMM.FieldDataRendering FieldDataRendering = null;

            /*************************************************************************/

            /************************************************************************************************/
            public Contact() { }
            public Contact(int eventMeasurementCalendarContactID)
            {
                string localFunction = "EventMeasurementCalendar.Contact({)";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                try
                {
                    data.StoredProcedure = "EventMeasurementCalendarContact_Process";
                    data.AddParam("@Type", "event-measurement-calendar-contact-information");
                    data.AddParam("@EventMeasurementCalendarContactID", eventMeasurementCalendarContactID);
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
                string localFunction = "EventMeasurementCalendar.Contact.LoadRecord(" + function + ")";
                try
                {
                    this.EventMeasurementCalendarContactID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EventMeasurementCalendarContactID", localFunction));
                    this.EventMeasurementCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EventMeasurementCalendarID", localFunction));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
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
            /************************************************************************************************/

            /************************************************************************************************/
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "EventMeasurementCalendar.Contact.Add()";

                if (this.PersonnelID == 0)
                {
                    return JSON.jsonWrite(false, "Select A Contact");
                }

                try
                {

                    data.StoredProcedure = "EventMeasurementCalendarContact_Process";
                    data.AddParam("@Type", "event-measurement-calendar-calendar-add");
                    data.AddParam("@EventMeasurementCalendarID", this.EventMeasurementCalendarID);
                    data.AddParam("@PersonnelID", this.PersonnelID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.EventMeasurementCalendarID = data.NewID(true);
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

                return JSON.jsonWrite(false, "There was a problem adding the Contact");
            }

            public static string AddDefaultContacts(int eventMeasurementCalendarID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "EventMeasurementCalendar.Contact.AddDefaultContacts()";

                try
                {

                    data.StoredProcedure = "EventMeasurementCalendarContact_Process";
                    data.AddParam("@Type", "event-measurement-calendar-contact-add-default-list");
                    data.AddParam("@EventMeasurementCalendarID", eventMeasurementCalendarID);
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

                return JSON.jsonWrite(false, "There was a problem adding the Contact");
            }
            


            public static void Remove(int eventMeasurementCalendarContactID)
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "EventMeasurementCalendar.Contact.Add()";

                try
                {

                    data.StoredProcedure = "EventMeasurementCalendarContact_Process";
                    data.AddParam("@Type", "event-measurement-calendar-contact-remove");
                    data.AddParam("@EventMeasurementCalendarContactID", eventMeasurementCalendarContactID);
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
            /************************************************************************************************/

            /************************************************************************************************/
            public static EventMeasurementCalendar.Contact[] List(int eventMeasurementCalendarID)
            {
                string localFunction = "EventMeasurementCalendar.List";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                EventMeasurementCalendar.Contact[] theList = new EventMeasurementCalendar.Contact[0];
                int counter = 0;
                try
                {
                    data.StoredProcedure = "EventMeasurementCalendarContact_Process";
                    data.AddParam("@Type", "event-measurement-calendar-contact-list");
                    data.AddParam("@EventMeasurementCalendarID", eventMeasurementCalendarID);
                    dt = data.GetData(true, localFunction);
                    theList = new EventMeasurementCalendar.Contact[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new EventMeasurementCalendar.Contact();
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
                    data.Dispose();
                }

                return theList;
            }

            /************************************************************************************************/


        }
        //***************************************************************
        //***************************************************************
        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                if ((personnel.EventMeasurementCalendarAccess) || (personnel.CMMEmployee))
                {
                    return true;
                }
                return false;
            }
        }
    }
}
