using System;
using System.Data;
namespace CMM
{
    
    public class CalloutScreen
	{
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 6;
        /*************************************************************************/

        #region

        private int MasterTableID = 23;
        
        public int ScreenChangeLogID = 0;
        public int StationID = 0;
        public string ScreenDemo = "";
        public string ScreenRace = "";
        public string ScreenListening = "";
        public string ScreenOther = "";        
        public string ScreenChangeEffectiveDate = null;
        public int SampleSize = 0;
        public string ScreenMontage = "";
        public string ScreenMontageDate = null;
        public int ScopePercentage = 0;  //added 4.4.15
        public string DateAdded = null;
        public string AddedBy = "";

        public bool ImplemntationEmailSent = false;


        //non table field
        //   public string ProjectName = "";

        #endregion


        #region

        public CalloutScreen()
        {

        }
        public CalloutScreen(int uniqueID, string type = "station")
		{
            switch (type)
            {
                case "station":
                    int stationID = uniqueID;
                    LoadRecent(stationID);
                    break;
                case "screen":
                    int screenChangeLogID = uniqueID;
                    LoadByScreenID(screenChangeLogID);
                    break;
            }
		}

        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.ScreenChangeLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenChangeLogID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                this.ScreenOther = DatabaseConnect.DataRowField(row, "ScreenOther", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.ImplemntationEmailSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ImplemntationEmailSent", function));
                
             this.ScreenChangeEffectiveDate = DatabaseConnect.DataRowField(row, "ScreenChangeEffectiveDate", function);
            }
            catch (Exception ex)
            {

                Log log = new Log("CalloutScreen.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region

        public void LoadRecent(int stationID, bool checkCurrentCalllout = false)
		{
			DatabaseConnect data = new DatabaseConnect();
			DataTable dt = null;

            if (checkCurrentCalllout)
            {
                CMM.SalesOrder salesOrder = CMM.SalesOrder.CurrentCalloutSalesOrder(stationID);
                int currentYear = Functions.GetYear(Functions.Today());
                if (salesOrder.SalesOrderYear < currentYear)
                    {
                        return;
                    }
            }
            


			try
			{
                data.StoredProcedure = "ScreenChange_Processes";
				data.AddParam("@type", "screenchange-most-recent-information");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "Callout.LoadRecent");
								
				foreach(DataRow row in dt.Rows)
				{
					ScreenChangeLogID = Functions.cmm_cint(row["ScreenChangeLogID"]);
					StationID = Functions.cmm_cint(row["StationID"]);
					ScreenDemo = Functions.cmm_cstr(row["ScreenDemo"]);
					ScreenRace = Functions.cmm_cstr(row["ScreenRace"]);
					ScreenListening = Functions.cmm_cstr(row["ScreenListening"]);
                    this.ScreenOther = Functions.cmm_cstr(row["ScreenOther"]);
                    DateAdded = Functions.cmm_cstr(row["DateAdded"]);
					AddedBy = Functions.cmm_cstr(row["AddedBy"]);
                    ScreenChangeEffectiveDate = Functions.cmm_cstr(row["ScreenChangeEffectiveDate"]);
					SampleSize = Functions.cmm_cint(row["SampleSize"]);
					ScreenMontage = Functions.cmm_cstr(row["ScreenMontage"]);
					ScreenMontageDate = Functions.cmm_cstr(row["ScreenMontageDate"]);
                    ScopePercentage = Functions.cmm_cint(row["ScopePercentage"]);
                    SampleSize = Functions.cmm_cint(row["SampleSize"]);
                    this.ImplemntationEmailSent = Functions.cmm_cbool(row["ImplemntationEmailSent"]);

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

            if (this.ScreenChangeLogID == 0)
            {
                this.ScreenChangeLogID = CalloutScreen.Add(stationID);
            }
			return;
		
		}
        public void LoadByScreenID(int screenChangeLogID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-by-id");
                data.AddParam("@ScreenChangeLogID", screenChangeLogID);
                dt = data.GetData(true, "Callout.LoadByScreenID");

                foreach (DataRow row in dt.Rows)
                {
                    ScreenChangeLogID = Functions.cmm_cint(row["ScreenChangeLogID"]);
                    StationID = Functions.cmm_cint(row["StationID"]);
                    ScreenDemo = Functions.cmm_cstr(row["ScreenDemo"]);
                    ScreenRace = Functions.cmm_cstr(row["ScreenRace"]);
                    ScreenListening = Functions.cmm_cstr(row["ScreenListening"]);
                    ScreenOther  = Functions.cmm_cstr(row["ScreenOther"]);
                    DateAdded = Functions.cmm_cstr(row["DateAdded"]);
                    AddedBy = Functions.cmm_cstr(row["AddedBy"]);
                    ScreenChangeEffectiveDate = Functions.cmm_cstr(row["ScreenChangeEffectiveDate"]);
                    SampleSize = Functions.cmm_cint(row["SampleSize"]);
                    ScreenMontage = Functions.cmm_cstr(row["ScreenMontage"]);
                    ScreenMontageDate = Functions.cmm_cstr(row["ScreenMontageDate"]);
                    ScopePercentage = Functions.cmm_cint(row["ScopePercentage"]);
                    SampleSize = Functions.cmm_cint(row["SampleSize"]);

                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalloutScreen.LoadByScreenID", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
                dt.Dispose();
            }

            return;

        }
      
        public static void SendImplementationEmail(int stationID)
        {
            /*******************************************************************************/
            //This was requested by Elizabeth Falke
            //When a new callout project is processed, it will check to see ifthe station has
            //has a new Screen.  If it does it will send an email to email Subscription (181)
            //using the email verbiage of id (215)
            //DJR - 7.25.22
            /*******************************************************************************/

            /*******************************************************************************/
            //get the most recent screen for the station
            /*******************************************************************************/
            CalloutScreen calloutScreen = new CalloutScreen(stationID, "station");

            /*******************************************************************************/
            //Check if the email has been sent
            /*******************************************************************************/

            int dateDiff = 0;

            if (!string.IsNullOrEmpty(Functions.cmm_date(calloutScreen.ScreenChangeEffectiveDate)))
            {
                dateDiff = CMM.Functions.cmm_dateDiff(Functions.Today(), calloutScreen.ScreenChangeEffectiveDate);
            }

            if ((!calloutScreen.ImplemntationEmailSent) && (dateDiff >= 0))
            {
                /*******************************************************************************/
                //build the email and send to the Email Subscription
                /*******************************************************************************/
                CMM.Station cmmStation = new Station(stationID);

                CMM.Email email = new Email(Email.INTRANET, 215);
                email.EmailRequestID = 181;
                email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", cmmStation.StationName);
                email.Message = Functions.cmm_replace(email.Message, "[STATION]", cmmStation.StationName);

                string writeCalloutString = "";
                writeCalloutString += "<strong>Date Add:</strong><br> " + Functions.cmm_date(calloutScreen.DateAdded) + "<hr>";
                writeCalloutString += "<strong>Demo:</strong><br> " + Functions.cmm_text(calloutScreen.ScreenDemo) + "<hr>";
                writeCalloutString += "<strong>Race:</strong><br> " + Functions.cmm_text(calloutScreen.ScreenRace) + "<hr>";
                writeCalloutString += "<strong>Listening:</strong><br> " + Functions.cmm_text(calloutScreen.ScreenListening) + "<hr>";
                writeCalloutString += "<strong>Sample Size:</strong><br> " + Functions.cmm_text(calloutScreen.SampleSize) + "<hr>";
                writeCalloutString += "<strong>Scope %:</strong><br> " + Functions.cmm_text(calloutScreen.ScopePercentage) + "%<br>";
                email.Message = Functions.cmm_replace(email.Message, "[SCREEN]", writeCalloutString);
                email.Send();

                /*******************************************************************************/
                // Update the screen email has been sent
                /*******************************************************************************/
                calloutScreen.Update("ImplemntationEmailSent", 1);
            }
        }
        public static CalloutScreen[] List(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalloutScreen[] theList = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, "CalloutScreen.List");
                theList = new CalloutScreen[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    CalloutScreen temp = new CalloutScreen();
                    theList[counter] = new CalloutScreen();
                    temp.ScreenChangeLogID = Functions.cmm_cint(row["ScreenChangeLogID"]);
                    temp.StationID = Functions.cmm_cint(row["StationID"]);
                    temp.ScreenDemo = Functions.cmm_cstr(row["ScreenDemo"]);
                    temp.ScreenRace = Functions.cmm_cstr(row["ScreenRace"]);
                    temp.ScreenListening = Functions.cmm_cstr(row["ScreenListening"]);
                    temp.ScreenOther = Functions.cmm_cstr(row["ScreenOther"]);
                    temp.DateAdded = Functions.cmm_cstr(row["DateAdded"]);
                    temp.AddedBy = Functions.cmm_cstr(row["AddedBy"]);
                    temp.SampleSize = Functions.cmm_cint(row["SampleSize"]);
                    temp.ScreenMontage = Functions.cmm_cstr(row["ScreenMontage"]);
                    temp.ScreenMontageDate = Functions.cmm_cstr(row["ScreenMontageDate"]);
                    temp.ScopePercentage = Functions.cmm_cint(row["ScopePercentage"]);
                    
                    temp.SampleSize = Functions.cmm_cint(row["SampleSize"]);

                    theList[counter] = temp;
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
        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ScreenChangeLogID, fieldValue);
        }
        public static void Update(int screenChangeLogID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CalloutScreen temp = new CalloutScreen(screenChangeLogID);
            temp.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
          
        public static int Add(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int screenChangeLogID = 0;

            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-add");
                data.AddParam("@StationID", stationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                screenChangeLogID = data.NewID(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalloutScreen.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            //CalloutScreen.Update(screenChangeLogID, "ScreenDemo", "Initial Screen Setup", false);
            return screenChangeLogID;

        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.CalloutScreen previousScreen = new CMM.CalloutScreen(this.StationID);
            bool justEdit = Functions.cmm_cbool(Functions.FormData("EditOnly"));

            
            if (!justEdit)
            {
                try
                {
                    data.StoredProcedure = "ScreenChange_Processes";
                    data.AddParam("@type", "screenchange-add");
                    data.AddParam("@StationID", this.StationID);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.ScreenChangeLogID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    
                    Log log = new Log("CalloutScreen.Add", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                //now update the screen
                this.Update("ScreenChangeEffectiveDate", Functions.FormDataDate("ScreenChangeEffectiveDate"), false);
                this.Update("ScreenDemo", Functions.FormData("ScreenDemo"), false);
                this.Update("ScreenListening", Functions.FormData("ScreenListening"), false);
                this.Update("ScreenOther", Functions.FormData("ScreenOther"), false);
                this.Update("ScreenRace", Functions.FormData("ScreenRace"), false);
                this.Update("SampleSize", Functions.cmm_cint(Functions.FormData("SampleSize")), false);
                this.Update("ScreenMontageDate", Functions.FormDataDate("ScreenMontageDate"), false);
                this.Update("ScreenMontage", Functions.FormData("ScreenMontage"), false);
                this.Update("ScopePercentage", Functions.cmm_cint(Functions.FormData("ScopePercentage")), false);

                this.LoadRecent(this.StationID);

                //get the curent callout salesorder
                SalesOrder salesOrder = SalesOrder.CurrentCalloutSalesOrder(this.StationID);
               

                string salesOrderNotes = Functions.FormData("SalesOrderNotes");
                


                this.SendEmail(previousScreen, "", salesOrderNotes);
            }
            else
            {
                //now update the screen
                previousScreen.Update("ScreenChangeEffectiveDate", Functions.cmm_date(Functions.FormData("ScreenChangeEffectiveDate")), true);
                previousScreen.Update("ScreenDemo", Functions.FormData("ScreenDemo"), true);
                previousScreen.Update("ScreenListening", Functions.FormData("ScreenListening"), true);
                previousScreen.Update("ScreenOther", Functions.FormData("ScreenOther"), true);
                previousScreen.Update("ScreenRace", Functions.FormData("ScreenRace"), true);
                previousScreen.Update("SampleSize", Functions.cmm_cint(Functions.FormData("SampleSize")), true);
                previousScreen.Update("ScreenMontageDate", Functions.cmm_date(Functions.FormData("ScreenMontageDate")), true);
                previousScreen.Update("ScreenMontage", Functions.FormData("ScreenMontage"), true);
                previousScreen.Update("ScopePercentage", Functions.cmm_cint(Functions.FormData("ScopePercentage")), true);
            }
            
        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-remove");
                data.AddParam("@ScreenChangeLogID", this.ScreenChangeLogID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("CalloutScreen.Delete", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }
        public string JSON()
        {
            //this will write out the results of this class in a json Object
           return CMM.JSON.jsonWriteClass(this);

        }
        public void SendEmail(CMM.CalloutScreen previousScreen, string hourBankNotes, string salesOrderNotes)
        {
            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
            CMM.Station station = new CMM.Station(this.StationID);
            CMM.Market market = new CMM.Market(station.MarketID);

            email.Subject = "INTRANET REPORT - Callout Screen Change: " + station.StationName;
	        email.Message = "<strong>Callout Screen Change For:</strong> " + station.StationName + "<br>";
	        email.Message += "<strong>Changed By: </strong>" +  Functions.CurrentUser() + "<BR>";
	        email.Message += "<strong>Changed Date: </strong>" + Functions.Today() + "<BR>";
	        email.Message += "<strong>Market: </strong>" + market.MarketName + "<BR><br>";
	        email.Message += "The following screen change was made<BR><BR>";
            if (previousScreen.ScreenDemo != this.ScreenDemo)
            {
                email.Message += "<strong>Demo (Updated):</strong><br><strong><i> " + Functions.cmm_text(this.ScreenDemo) + "</i></strong><Br>";
            }
            else
            {
                email.Message += "<strong>Demo:</strong><br> " + Functions.cmm_text(this.ScreenDemo) + "<Br>";
            }

            if (previousScreen.ScreenRace != this.ScreenRace)
            {
                email.Message += "<strong>Race (Updated):</strong><br><strong><i> " + Functions.cmm_text(this.ScreenRace) + "</i></strong><Br>";
            }
            else
            {
                email.Message += "<strong>Race:</strong><br> " + Functions.cmm_text(this.ScreenRace) + "<Br>";

            }

            if (previousScreen.ScreenRace != this.ScreenListening)
            {
                email.Message += "<strong>Listening (Updated):</strong><br><strong><i> " + Functions.cmm_text(this.ScreenListening) + "<i></strong><br>";
            }
            else
            {
                email.Message += "<strong>Listening:</strong><br> " + Functions.cmm_text(this.ScreenListening) + "<br>";
            }

            if (previousScreen.ScreenOther != this.ScreenOther )
            {
                email.Message += "<strong>Other (Updated):</strong><br><strong><i> " + Functions.cmm_text(this.ScreenOther) + "<i></strong><br>";
            }
            else
            {
                email.Message += "<strong>Other:</strong><br> " + Functions.cmm_text(this.ScreenOther) + "<br>";
            }
            
            email.Message += "<strong>Sample Size:</strong><br> " + this.SampleSize + "<br>";
            email.Message += "<strong>Scope %:</strong><br> " + this.ScopePercentage + "%<br>";
            email.Message += "<br><br>";

            if (!string.IsNullOrEmpty(this.ScreenMontage))
            {
		        email.Message += "<strong>Montage:</strong><br> " + Functions.cmm_text(this.ScreenMontage) + "<br><Br>";
		        email.Message += "<strong>Montage Date:</strong><br> " + this.ScreenMontageDate + "<br><Br>";
            }

            if (!string.IsNullOrEmpty(salesOrderNotes))
            {
                email.Message += "<strong>Sales Order Notes:</strong><br> " + Functions.cmm_text(salesOrderNotes) + "<br><Br>";
            }

            try
            {
                email.Message += "<strong>Previous Screen</strong><BR>";
	            email.Message += "<strong>Demo:</strong><br> " + Functions.cmm_text(previousScreen.ScreenDemo) + "<br>";
	            email.Message += "<strong>Race:</strong><br> " + Functions.cmm_text(previousScreen.ScreenRace) + "<br>";
	            email.Message += "<strong>Listening:</strong><br> " + Functions.cmm_text(previousScreen.ScreenListening) + "<br>";
                email.Message += "<strong>Sample Size:</strong><br> " + Functions.cmm_text(previousScreen.SampleSize) + "<br>";
                email.Message += "<strong>Scope %:</strong><br> " + Functions.cmm_text(previousScreen.ScopePercentage) + "%<br>";
            }
            catch{}
            email.EmailRequestID = 128;
            email.Send();
        }

        public static string LastMontageDate(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string lastDate = "";
            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-last-montage-date");
                data.AddParam("@StationID", stationID);
                lastDate = Functions.cmm_date(data.GetField("MaxMontageDate", true, "LastMontageDate"));
            }
            catch (Exception ex)
            {
                Log log = new Log("CalloutScreen.LastMontageDate", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return lastDate;

        }       
        public static CalloutScreen[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CalloutScreen[] theList = null;
            int counter = 0;
            string localFunction = "CalloutScreen.AffectedByStation";
            try
            {
                data.StoredProcedure = "ScreenChange_Processes";
                data.AddParam("@type", "screenchange-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new CalloutScreen[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CalloutScreen();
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
        #endregion

        //****************************************************************************************************************
        //                                             ACCESS AND PERMISSIONS
        //****************************************************************************************************************
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CalloutScreen.CriticalMassMediaAppID);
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

            //if they have callout screen all access
            if (personnel.CalloutScreenHistoryAllAccess)
            {
                return true;
            }


            //if they have access to the app, then they don't get access
            if (personnel.CalloutScreenHistoryAccess)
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
            string localFunction = "CalloutScreen.FullStationList";

            int counter = 0;
            try
            {

                data.StoredProcedure = "CalloutCalendar_Processes";
                data.AddParam("@Type", "connect-screen-history-full-station-list");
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
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.CalloutScreenHistoryAllAccess);

            //return the list
            return filteredStationList;

        }
        #endregion

    } //class CalloutScreen



}	//namespcae CMM
