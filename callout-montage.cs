using System;
using System.Data;
namespace CMM
{

    public class  CalloutMontage
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 5;
        /*************************************************************************/

        #region

        private const int MasterTableID = 284;

        public int MontageChangeLogID = 0;
        public int StationID = 0;
         public string Montage = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public bool AlertSent = false;
        public string AlertSentDate = "";
        #endregion


        #region

        public CalloutMontage()
        {

        }
        public CalloutMontage(int montageChangeLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Montage_Process";
                data.AddParam("@Type", "montage-information");
                data.AddParam("@MontageChangeLogID", montageChangeLogID);
                dt = data.GetData(true, "CalloutMontage.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("CalloutMontage.LoadData", Functions.WebsiteRootLocation());
               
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
        public void LoadRecord(DataRow row, string function = "")
        {
            try
            {
                this.MontageChangeLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MontageChangeLogID", "CalloutMontage"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", "CalloutMontage"));
                this.Montage = DatabaseConnect.DataRowField(row, "Montage", "CalloutMontage");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", "CalloutMontage");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", "CalloutMontage");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", "CalloutMontage");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", "CalloutMontage");
                this.AlertSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AlertSent", "CalloutMontage"));
                this.AlertSentDate = DatabaseConnect.DataRowField(row, "AlertSentDate", "CalloutMontage");

                if (string.IsNullOrEmpty(this.Montage))
                {
                    this.Montage = "Montage was removed";
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalloutMontage.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static CalloutMontage LoadRecent(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalloutMontage calloutMontage = new CalloutMontage();

            try
            {
                data.StoredProcedure = "Montage_Processes";
                data.AddParam("@type", "montage-most-recent-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "CalloutMontage.LoadRecent");

                foreach (DataRow row in dt.Rows)
                {
                    calloutMontage.LoadRecord(row, "LoadRecenter");

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("CalloutScreen.LoadRecent", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
                dt.Dispose();
            }

            return calloutMontage;

        }       
        public static CalloutMontage[] List(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalloutMontage[] theList = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "Montage_Processes";
                data.AddParam("@type", "montage-list-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "CalloutMontage.List");
                theList = new CalloutMontage[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {                   
                    theList[counter] = new CalloutMontage();
                    theList[counter].LoadRecord(row, "CalloutMontage.List");
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("CalloutScreen.List", Functions.WebsiteRootLocation());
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
    
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CalloutMontage.MasterTableID, fieldName, this.MontageChangeLogID, fieldValue);
        }
        public static void Update(int montageChangeLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CalloutMontage temp = new CalloutMontage(montageChangeLogID);
            temp.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++                    
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
        
            
            try
            {
                data.StoredProcedure = "Montage_Processes";
                data.AddParam("@type", "montage-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@Montage", this.Montage);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MontageChangeLogID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("CalloutMontage.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
            
        }
        public void Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ 


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ 

        #endregion

        public static CalloutMontage[] MontageAffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalloutMontage[] theList = null;
            int counter = 0;
            string localFunction = "CalloutMontage.MontageAffectedByStation";
            try
            {
                data.StoredProcedure = "Montage_Processes";
                data.AddParam("@type", "montage-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new CalloutMontage[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CalloutMontage();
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
                dt.Dispose();
            }

            return theList;
        }
        //****************************************************************************************************************
        //                                             ACCESS AND PERMISSIONS
        //****************************************************************************************************************
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CalloutMontage.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if ((personnel.GlobalAccess))
            {
                return true;
            }

            //if they have callout montage all access
            if (personnel.CalloutMontageHistoryAllAccess)
            {
                return true;
            }
            //if they have access to the app, then they don't get access
            if (personnel.CalloutMontageHistoryAccess)
            {
                return true;
            }

            return false;
        }
        public static Station[] FullStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            string localFunction = "CalloutMontage.FullStationList";

            int counter = 0;
            try
            {

                data.StoredProcedure = "CalloutCalendar_Processes";
                data.AddParam("@Type", "connect-montage-full-station-list");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.CalloutMontageHistoryAllAccess);

            //return the list
            return filteredStationList;

        }
        #endregion

        public class Alerts
        {
            /*************************************************************************/
            private const int CriticalMassMediaAppID = 65;
            /*************************************************************************/

            public static CalloutMontage[] MontageAlertList(int alertWeeks = 0, int alertReminderWeeks = 0)
            {
                if (alertWeeks == 0)
                {
                    alertWeeks = CMM.Functions.cmm_cint(GlobalSettings.GetValue(107));
                }

                //DJR 9.24.18
                if (alertReminderWeeks == 0)
                {
                    alertReminderWeeks = CMM.Functions.cmm_cint(GlobalSettings.GetValue(113));
                }

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CalloutMontage[] theList = null;
                int counter = 0;

                try
                {
                    data.StoredProcedure = "Montage_Processes";
                    data.AddParam("@type", "montage-alert-list");
                    data.AddParam("@AlertWeeks", alertWeeks);
                    data.AddParam("@AlertReminderWeeks", alertReminderWeeks);
                    dt = data.GetData(true, "CalloutMontage.MontageAlert");
                    theList = new CalloutMontage[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CalloutMontage();
                        theList[counter].LoadRecord(row, "CalloutMontage.List");
                        counter++;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("CalloutScreen.List", Functions.WebsiteRootLocation());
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
            public static string MontageAlert()
            {
                #region
                CMM.CriticalMassMediaApp cmmProcessingApp = new CriticalMassMediaApp(CalloutMontage.Alerts.CriticalMassMediaAppID);
                cmmProcessingApp.UpdateLastAccessed();
                cmmProcessingApp.TagStartingProcess();

                //if we don't allow processing then abort
                if (!cmmProcessingApp.AllowProcessing())
                {
                    cmmProcessingApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                    cmmProcessingApp.UpdateProcessingLog();
                    cmmProcessingApp.TagFinishedProcess();
                    cmmProcessingApp.UpdateProcessingLog(true, true);
                    return "";
                }
                #endregion

                CalloutMontage[] montageAlertList = MontageAlertList();

                for (int recordCounter = 0; recordCounter < montageAlertList.Length; recordCounter++)
                {
                    CalloutMontage montage = montageAlertList[recordCounter];
                    string emailToList = "";

                    //if alert hasn't been sent or the Alert sent date is not null, then resend, because it 
                    //should have passed the filter
                    if ((!montage.AlertSent) || (!string.IsNullOrEmpty(montage.AlertSentDate)))
                    {
                        Station station = new Station(montage.StationID);
                        if (station.HasMontage)
                        {
                            CMM.Personnel.PersonnelJobs[] personnelJobs = CMM.Personnel.PersonnelJobs.JobListByStation(montage.StationID);
                            for (int personnelCounter = 0; personnelCounter < personnelJobs.Length; personnelCounter++)
                            {
                                CMM.Personnel.PersonnelJobs personnelJob = personnelJobs[personnelCounter];
                                Personnel personnel = new Personnel(personnelJob.PersonnelID);
                                if (personnel.MontageAlertEmail)
                                {
                                    if (!string.IsNullOrEmpty(emailToList))
                                    {
                                        emailToList += ";";
                                    }

                                    emailToList += personnel.Email;
                                }
                            }

                            Email email = new Email(Email.CONNECT, 128);
                            email.EmailRequestID = 148;
                            email.To = emailToList;
                            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", station.StationName);
                            email.Message = Functions.cmm_replace(email.Message, "[STATION]", station.StationName);
                            email.Message = Functions.cmm_replace(email.Message, "[LAST_DATE]", CMM.Functions.cmm_date(montage.DateAdded));
                            email.Message = Functions.cmm_replace(email.Message, "[MONTAGE]", CMM.Functions.cmm_text(montage.Montage));
                            email.Send();
                            montage.Update("AlertSent", 1);
                            montage.Update("AlertSentDate", "getdate()");
                        }
                       
                    }
                }

                cmmProcessingApp.TagFinishedProcess();
                cmmProcessingApp.CurrentProcessingMessage = "Completed";
                cmmProcessingApp.UpdateProcessingLog(true, true);

                return "";
            }
          
        }
    } //class CalloutMontage



}	//namespcae CMM
