using System;
using System.Data;

namespace CMM
{
    //ResponseListSurveyQuestion

    public class Alerts
    {

        public class Alert
        {

            /************************************************************************************************/        
            public int AlertID = 0;
            public int AlertProductTypeID = 0;
            public int AlertTypeID = 0;
            public int ProjectTypeID = 0;
            public int UniqueID = 0;
            public string AlertMessage = "";
            public string AlertSubject = "";
             public string DateAdded = "";
            public string AddedBy = "";
            public int FieldID = 0;
            /************************************************************************************************/

            /************************************************************************************************/
            public Alert() { }
            public Alert(int alertID)
            {
                this.Load(alertID);
            }           
            private void Load(int alertID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-information");
                    data.AddParam("@AlertID", alertID);
                    dt = data.GetData(true, "Alerts.Alert()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Alerts.Alert()");
                        break;
                    }
                }
                catch (Exception ex)
                {
                  
                    Log log = new Log("Alerts.Alert()", Functions.WebsiteRootLocation());
                    log.AddNote("AlertID", alertID);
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
                try
                {
                    this.AlertID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertID", function));
                    this.AlertTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertTypeID", function));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                    this.AlertProductTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertProductTypeID", function));
                    this.UniqueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UniqueID", function));
                    this.AlertSubject = DatabaseConnect.DataRowField(row, "AlertSubject", function);
                    this.AlertMessage = DatabaseConnect.DataRowField(row, "AlertMessage", function);
                    this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded", function));
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.Alert.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public void Add()
            {

                DatabaseConnect data = new DatabaseConnect();
                
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-add-new");
                    data.AddParam("@AlertProductTypeID", this.AlertProductTypeID);
                    data.AddParam("@AlertTypeID", this.AlertTypeID);
                    data.AddParam("@ProjectTypeID", this.ProjectTypeID );
                    data.AddParam("@FieldID", this.FieldID );
                    data.AddParam("@UserName", this.AddedBy);
                    data.AddParam("@AlertMessage", this.AlertMessage);
                    data.AddParam("@AlertSubject", this.AlertSubject);
                    data.AddParam("@UniqueID", this.UniqueID);
                    this.AlertID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.Alert.Add", Functions.WebsiteRootLocation());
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
            public static void ProcessAlerts(int alertProductTypeID, int alertTypeID, int projectTypeID, int uniqueID, int fieldID = 0, string currentValue = "", string previousValue = "")
            {

                //first create alert
                Alert alert = new Alert();
                string alertMessage = "";
                string writeCurrentValue = "";
                string writePreviousValue = "";
                string alertSubject = "";

                CMM.SalesOrder salesOrder = null;
                CMM.Project project = null;
                CMM.ProjectType projectType = null;
                CMM.Station station = null;
                CMM.Market market = null;
                CMM.Format format = null;
                CMM.Personnel personnel = null;
                CMM.Owner owner = null;
                AdminField adminField = new AdminField();
                CMM.Email email = new Email(CMM.Email.INTRANET, 0);
                email.From = "no-reply@criticalmassmedia.com";
                //if we are dealing with a field then get the values
                if (fieldID > 0)
                {
                    //get the AdminField
                    adminField = new AdminField(fieldID);

                    //get the current and previous values
                    writePreviousValue = adminField.FormatData(previousValue, uniqueID);                   
                    writeCurrentValue = adminField.FormatData(currentValue, uniqueID);

                    //make sure whe have some values
                    if (string.IsNullOrEmpty(writePreviousValue))
                    {
                        writePreviousValue = "N/A";
                    }
                    if (string.IsNullOrEmpty(writeCurrentValue))
                    {
                        writeCurrentValue = "N/A";
                    }

                    //if there aren't any changes, then we are done
                    if (writePreviousValue == writeCurrentValue)
                    {
                        return;
                    }
                }
                          
                switch (alertTypeID)
                {
                    case Globals.ALERT_TYPE_FIELD_CHANGE:
                        #region
                       
                        alertMessage += "The following change was made<br/><br/>";
                        alertMessage += "<strong>Field: </strong>" + adminField.FieldLabel + "<br/>";
                        alertMessage += "<strong>Old Value: </strong>" + writePreviousValue + "<br/>";
                        alertMessage += "<strong>New Value: </strong>" + writeCurrentValue + "<br/>";
                        alertMessage += "<strong>Changed By: </strong>" + Functions.CurrentUser() + "<br/>";
                        alertMessage += "<strong>Changed Date: </strong>" + DateTime.Now + "<br/><br/>";
                        
                        //based on the product type
                        switch (alertProductTypeID)
                        {
                            case Globals.ALERT_PRODUCT_TYPE_PERSONNEL:
                                #region
                                email.EmailRequestID = 6;
                                email.Message = alertMessage;
                                personnel = new Personnel(uniqueID);
                                alertSubject = "Personnel Change for " + personnel.Name ;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_STATION:
                                #region
                                station = new Station(uniqueID);
                                market = new Market(station.MarketID);
                                format = new Format(station.FormatID);

                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";

                                email.EmailRequestID = 1; //Stations
                                email.Message = alertMessage;
                                personnel = new Personnel(uniqueID);
                                alertSubject = "Station Change for " + personnel.Name;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_OWNER:
                                #region
                                email.EmailRequestID = 5;
                                email.Message = alertMessage;
                                owner = new Owner(uniqueID);
                                alertSubject = "Owner Change for " + owner.OwnerName;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_MARKET:
                                #region
                                email.Message = alertMessage;
                                market = new Market(uniqueID);
                                alertSubject = "Market Change for " + market.MarketName;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_PROJECT:
                                #region
                                email.EmailRequestID = 100;
                                email.Message = alertMessage;
                                project = new Project(uniqueID);
                                salesOrder = new SalesOrder(project.SalesOrderID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new Market(station.MarketID);

                                alertMessage += "<strong>Sales Order: </strong>" + project.ProjectNameFull + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/><br/>";

                                alertSubject = "Project Change for " + market.MarketName;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_SALESORDER:
                                #region
                                email.EmailRequestID = 100;
                                email.Message = alertMessage;
                                salesOrder = new SalesOrder(uniqueID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new Market(station.MarketID);

                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/><br/>";

                                alertSubject = "Sales Order Change for " + salesOrder.SalesOrderName;
                                email.Subject = "MyAlert Report - " + alertSubject;
                                break;
                                #endregion
                        }
                        break;
                    #endregion                   
                    case Globals.ALERT_TYPE_CREATED:
                        #region
                        switch (alertProductTypeID)
                        {
                            #region
                            case Globals.ALERT_PRODUCT_TYPE_SALESORDER:
                                #region
                                salesOrder = new CMM.SalesOrder(uniqueID);
                                projectType = new CMM.ProjectType(salesOrder.ProjectTypeID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Sales Order Created: " + salesOrder.SalesOrderName;
                                alertSubject = "Sales Order Created:  " + salesOrder.SalesOrderName;

                                alertMessage += "New Sales Order Created<br/><br/>";
                                alertMessage += "<strong>Sales Order Name: </strong>" + salesOrder.SalesOrderName + "<br/>";
                                alertMessage += "<strong>Project Type: </strong>" + projectType.ProjectTypeName + "<br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_PERSONNEL:
                                #region
                                personnel = new CMM.Personnel(uniqueID);

                                email.Subject = "MyAlert Report - Personnel Added: " + personnel.Name;
                                alertSubject = "Personnel Created:  " + personnel.Name;
                                alertMessage += "New Personnel Added<br/><br/>";
                                alertMessage += "<strong>Name: </strong>" + personnel.Name + "<br/>";

                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_PROJECT:
                                #region
                                project = new CMM.Project(uniqueID);
                                salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                                projectType = new CMM.ProjectType(salesOrder.ProjectTypeID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Project Created: " + project.ProjectNameFull;
                                alertSubject = "Project Created:  " +  project.ProjectNameFull;

                                alertMessage += "New Project Created<br/><br/>";
                                alertMessage += "<strong>Project Name: </strong>" + project.ProjectNameFull + "<br/>";
                                alertMessage += "<strong>Sales Order Name: </strong>" + salesOrder.SalesOrderName + "<br/>";
                                alertMessage += "<strong>Project Type: </strong>" + projectType.ProjectTypeName + "<br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                break;
                                #endregion
                            case Globals.ALERT_PRODUCT_TYPE_STATION:
                                #region                  
                                station = new CMM.Station(uniqueID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Station Added: " + station.StationName;
                                alertSubject = "Station Added:  " + station.StationName;

                                alertMessage += "New Station Created<br/><br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_MARKET:
                                #region                  
                                market = new CMM.Market(uniqueID);

                                email.Subject = "MyAlert Report - Market Added: " + market.MarketName;
                                alertSubject = "Market Added:  " + market.MarketName;

                                alertMessage += "New Market Created<br/><br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_OWNER:
                                #region                  
                                owner = new CMM.Owner(uniqueID);

                                email.Subject = "MyAlert Report - Owner Added: " + owner.OwnerName;
                                alertSubject = "Owner Added:  " + owner.OwnerName;

                                alertMessage += "New Owner Created<br/><br/>";
                                alertMessage += "<strong>Owner: </strong>" + owner.OwnerName + "<br/>";

                                break;
                                #endregion

                                #endregion
                        }
                        alertMessage += "<strong>Added By: </strong>" + Functions.CurrentUser() + "<br/>";
                        alertMessage += "<strong>Added Date: </strong>" + DateTime.Now + "<br/><br/>";
                        email.Message = alertMessage;

                        break;
                    #endregion
                    case Globals.ALERT_TYPE_REMOVED:
                        #region
                        switch (alertProductTypeID)
                        {
                            case Globals.ALERT_PRODUCT_TYPE_SALESORDER:
                                #region
                                salesOrder = new CMM.SalesOrder(uniqueID);
                                projectType = new CMM.ProjectType(salesOrder.ProjectTypeID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Sales Order Removed: " + salesOrder.SalesOrderName;
                                alertSubject = "Sales Order Removed:  " + salesOrder.SalesOrderName;

                                alertMessage += "Sales Order Removed<br/><br/>";
                                alertMessage += "<strong>Sales Order Name: </strong>" + salesOrder.SalesOrderName + "<br/>";
                                alertMessage += "<strong>Project Type: </strong>" + projectType.ProjectTypeName + "<br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                #endregion
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_PERSONNEL:
                                #region
                                personnel = new CMM.Personnel (uniqueID);

                                email.Subject = "MyAlert Report - Personnel Removed: " + personnel.Name;
                                alertSubject = "Personnel Removed:  " + personnel.Name;

                                alertMessage += "Personnel Removed<br/><br/>";
                                alertMessage += "<strong>User Name: </strong>" + personnel.Name + "<br/>";
                                break;
                                #endregion
                            case Globals.ALERT_PRODUCT_TYPE_PROJECT:
                                #region
                                project = new CMM.Project(uniqueID);
                                salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                                projectType = new CMM.ProjectType(salesOrder.ProjectTypeID);
                                station = new CMM.Station(salesOrder.StationID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Project Removed: " + salesOrder.SalesOrderName + "(" + project.ProjectNameFull + ")";
                                alertSubject = "Project Removed:  " + salesOrder.SalesOrderName + "(" + project.ProjectNameFull + ")";

                                alertMessage += "Project Removed<br/><br/>";
                                alertMessage += "<strong>Sales Order: </strong>" + salesOrder.SalesOrderName + "<br/>";
                                alertMessage += "<strong>Project: </strong>" + project.ProjectNameFull + "<br/>";
                                alertMessage += "<strong>Project Type: </strong>" + projectType.ProjectTypeName + "<br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                break;
                                #endregion
                            case Globals.ALERT_PRODUCT_TYPE_STATION:
                                #region
                                station = new CMM.Station(uniqueID);
                                market = new CMM.Market(station.MarketID);
                                format = new CMM.Format(station.FormatID);

                                email.Subject = "MyAlert Report - Station Removed: " + station.StationName;
                                alertSubject = "Station Removed:  " + station.StationName;

                                alertMessage += "Station Removed<br/><br/>";
                                alertMessage += "<strong>Station: </strong>" + station.StationName + "<br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                                alertMessage += "<strong>Format: </strong>" + format.FormatName + "<br/>";
                                
                                break;
                            #endregion
                            case Globals.ALERT_PRODUCT_TYPE_MARKET:
                                #region                                
                                market = new CMM.Market(uniqueID);
                                email.Subject = "MyAlert Report - Market Removed: " + market.MarketName;
                                alertSubject = "Market Removed:  " + market.MarketName;

                                alertMessage += "Market Removed<br/><br/>";
                                alertMessage += "<strong>Market: </strong>" + market.MarketName + "<br/>";
                            
                                break;
                            #endregion

                            case Globals.ALERT_PRODUCT_TYPE_OWNER:
                                #region
                                owner = new CMM.Owner(uniqueID);

                                email.Subject = "MyAlert Report - Owner Removed: " + owner.OwnerName;
                                alertSubject = "Owner Removed:  " + owner.OwnerName;

                                alertMessage += "Owner Removed<br/><br/>";
                                alertMessage += "<strong>Owner: </strong>" + owner.OwnerName + "<br/>";

                                break;
                                #endregion

                        }
                        alertMessage += "<strong>Removed By: </strong>" + Functions.CurrentUser() + "<br/>";
                        alertMessage += "<strong>Removed Date: </strong>" + DateTime.Now + "<br/><br/>";
                        break;
                        #endregion
                }

                //let's add the alert to the system
                #region
                alert.AlertProductTypeID = alertProductTypeID;
                alert.AlertTypeID = alertTypeID;
                alert.ProjectTypeID = projectTypeID;
                alert.FieldID = adminField.FieldID ;
                alert.AlertMessage = alertMessage;
                alert.AlertSubject = alertSubject;
                alert.UniqueID = uniqueID;
                alert.AddedBy = Functions.CurrentUser();
                alert.Add();
                #endregion

                AlertUserSetting[] alerts = FindAlerts(alertProductTypeID, alertTypeID);
               
                //now let's find any user specific alerts for this action/field
                #region
                for (int counter = 0; counter < alerts.Length; counter++)
                {
                    AlertUserSetting currentAlert = alerts[counter];
                    bool processAlert = true;

                    if (currentAlert.ProjectTypeID > 0)
                    {
                        if (currentAlert.ProjectTypeID != projectTypeID)
                        {
                            processAlert = false;
                        }
                    }

                    if (currentAlert.FieldID > 0)
                    {
                        if (currentAlert.FieldID != adminField.FieldID)
                        {
                            processAlert = false;
                        }
                    }
                    
                    if (processAlert)
                    {
                        CMM.Personnel alertPersonnel = new CMM.Personnel(currentAlert.PersonnelID);

                        if (currentAlert.EmailAlert)
                        {
                            //send email    
                            email.EmailRequestID = 0;
                            email.To = alertPersonnel.Email;
                            email.Message = email.Subject + "<br><br>" + email.Message;
                            email.Send();
                        }

                        if (currentAlert.MyAlert)
                        {
                            //add to my alert
                            AddMyAlert(alert.AlertID, currentAlert.AlertUserSettingID);
                        }
                    }
                    
                }
                #endregion

            }
            public static AlertUserSetting[] FindAlerts(int alertProductTypeID, int alertTypeID)
            {
                DatabaseConnect data = new DatabaseConnect();
                AlertUserSetting[] theList = null;
                DataTable dt = null;
                int counter = 0;
              
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-find-alerts");
                    data.AddParam("@AlertProductTypeID", alertProductTypeID);
                    data.AddParam("@AlertTypeID", alertTypeID);
                    dt = data.GetData(true, "Alerts.Alert.FindAlerts");
                    theList = new AlertUserSetting[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new AlertUserSetting();
                        theList[counter].LoadRecord(row, "Alerts.Alert.FindAlerts");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.Alert.FindAlerts", Functions.WebsiteRootLocation());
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
            public static void AddMyAlert(int alertID, int alertUserSettingID)
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-add-myalert-log");
                    data.AddParam("@AlertID", alertID);
                    data.AddParam("@AlertUserSettingID", alertUserSettingID);
                    data.Execute();
                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.Alert.AddMyAlert", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
             public string MyAlertLink()
            {
                string alertOnClick = "";
                string alertButton = "";

                switch (this.AlertTypeID)
                {
                    case Globals.ALERT_TYPE_FIELD_CHANGE:
                    case Globals.ALERT_TYPE_CREATED:
                        switch (this.AlertProductTypeID)
                        {
                            case Globals.ALERT_PRODUCT_TYPE_PERSONNEL:
                                CMM.Personnel personnel = new CMM.Personnel(this.UniqueID);
                                alertOnClick = "personnelHomePage(" + this.UniqueID + ", '_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_PROJECT:
                                CMM.Project project = new CMM.Project(this.UniqueID);
                                alertOnClick = "salesOrderHomePage(0, " + this.UniqueID + ", '_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_SALESORDER:
                                CMM.SalesOrder salesOrder = new CMM.SalesOrder(this.UniqueID);
                                alertOnClick = "salesOrderHomePage(" + this.UniqueID + ", 0,'_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_MARKET:
                                CMM.Market market = new CMM.Market(this.UniqueID);
                                alertOnClick = "marketHomePage(" + this.UniqueID + ", '_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_OWNER:
                                CMM.Owner owner = new CMM.Owner(this.UniqueID);
                                alertOnClick = "ownerHomePage(" + this.UniqueID + ", '_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_STATION:
                                CMM.Station station = new CMM.Station(this.UniqueID);
                                alertOnClick = "stationHomePage(" + this.UniqueID + ", '_blank');";
                                break;
                            case Globals.ALERT_PRODUCT_TYPE_SURVEYQUESTION:
                                CMM.SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(this.UniqueID);
                                
                                break;
                        }
                        break;
                }

                if (!string.IsNullOrEmpty(alertOnClick))
                {
                    alertButton = "<button type\"button\" class=\"btn btn-cmm btn-sm\" onClick=\"" + alertOnClick + "\"> Go to Record</button>";
                }
                return alertButton;
            }
            /************************************************************************************************/

        }

        public class AlertType
        {

            #region
            // 
            //private string TableName = "AlertType";
            //private string UniqueFieldID = "AlertTypeID";

         
            public int AlertTypeID = 0;
            public string AlertTypeName = "";
            public AlertType() { }
            public AlertType(int alertTypeID)
            {
                this.Load(alertTypeID);
            }
            private void Load(int alertTypeID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-type-information");
                    data.AddParam("@AlertTypeID", alertTypeID);
                    dt = data.GetData(true, "Alerts.Load()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Alerts.Load()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.Load()", Functions.WebsiteRootLocation());
                    log.AddNote("AlertTypeID", alertTypeID);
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
                try
                {
                    this.AlertTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertTypeID", function));
                    this.AlertTypeName = DatabaseConnect.DataRowField(row, "AlertTypeName", function);

                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.AlertType.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            #endregion

            #region
            public void Add()
            { }
            public static AlertType[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AlertType[] theList = new AlertType[0];
                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-type-list");
                    dt = data.GetData(true, "AlertType.List");
                    theList = new AlertType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new AlertType();
                        theList[counter].LoadRecord(row, "AlertType.List");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    //*****************************************************
                    
                    //*****************************************************
                    Log log = new Log("AlertType.List", Functions.WebsiteRootLocation());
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
            public static DropDownData[] DropDownList()
            {


                AlertType[] theList = AlertType.List();
                int rowCounter = 0;

                DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = "0";
                dropDownList[rowCounter].DropDownDescription = "-- Choose One --";


                for (int counter = 0; counter < theList.Length; counter++)
                {
                    rowCounter++;
                    dropDownList[rowCounter] = new CMM.DropDownData();
                    dropDownList[rowCounter].DropDownValue = theList[counter].AlertTypeID.ToString();
                    dropDownList[rowCounter].DropDownDescription = theList[counter].AlertTypeName;                    
                }

                return dropDownList;

            }
            #endregion

        }

        public class AlertUserSetting
        {
            /************************************************************************************************/        
            public const int MasterTableID = 79;

            public int AlertUserSettingID = 0;
            public int PersonnelID = 0;
            public int AlertProductTypeID = 0;
            public int AlertTypeID = 0;
            public int ProjectTypeID = 0;
            public int FieldID = 0;
            public int UniqueID = 0;
            public bool TextAlert = false;
            public bool EmailAlert = false;
            public bool MyAlert = false;
            /************************************************************************************************/

            /************************************************************************************************/
            public AlertUserSetting() { }
            public AlertUserSetting(int alertUserSettingID)
            {
                this.Load(alertUserSettingID);
            }
            private void Load(int alertUserSettingID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-information");
                    data.AddParam("@AlertUserSettingID", alertUserSettingID);
                    dt = data.GetData(true, "Alerts.AlertUserSetting()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Alerts.AlertUserSetting()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertUserSetting()", Functions.WebsiteRootLocation());
                    log.AddNote("AlertUserSettingID", alertUserSettingID);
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
                try
                {
                    this.AlertUserSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertUserSettingID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.AlertTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertTypeID", function));
                    this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
                    this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                    this.TextAlert = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TextAlert", function));
                    this.EmailAlert = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EmailAlert", function));
                    this.MyAlert = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MyAlert", function));
                    this.UniqueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UniqueID", function));
                    this.AlertProductTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertProductTypeID", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.AlertUserSetting.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static int Add(int userID)
            {
                int alertUserSettingID = 0;

                
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-add");
                    data.AddParam("@UserID", userID);
                    alertUserSettingID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertsUserSetting.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return alertUserSettingID;
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(AlertUserSetting.MasterTableID, fieldName, this.AlertUserSettingID, fieldValue);
            }
            public static void Update(int alertUserSettingID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                AlertUserSetting alertUser =  new AlertUserSetting(alertUserSettingID);
                alertUser.Update(fieldName, fieldValue, trackChanges);
            }
            public static string AddProcess()
            {
                bool emailAlert = Functions.cmm_cbool(Functions.FormData("EmailAlert"));
                bool myAlert = Functions.cmm_cbool(Functions.FormData("MyAlert"));
                int fieldID = Functions.cmm_cint(Functions.FormData("FieldID"));
                int userID = Functions.cmm_cint(Functions.FormData("PersonnelID"));
                int uniqueID = Functions.cmm_cint(Functions.FormData("UniqueID"));
                int alertTypeID = Functions.cmm_cint(Functions.FormData("AlertTypeID"));
                int projectTypeID = Functions.cmm_cint(Functions.FormData("ProjectTypeID"));
                int alertProductTypeID = Functions.cmm_cint(Functions.FormData("AlertProductTypeID"));
                int alertUserSettingID = 0;
                AlertUserSetting alertUserSetting = new AlertUserSetting();


                if (alertProductTypeID == 0)
                {
                    return JSON.jsonWrite(false, "You need to select a Product Type");
                }

                if (alertTypeID == 0)
                {
                    return JSON.jsonWrite(false, "You need to select an Alert Type");
                }

                if ((!emailAlert) && (!myAlert))
                {
                    return JSON.jsonWrite(false, "You need to select some type of notification alert");
                }

                switch (alertTypeID)
                {
                    case Globals.ALERT_TYPE_CREATED:
                    case Globals.ALERT_TYPE_REMOVED:
                    case Globals.ALERT_TYPE_UPDATED: 
                        alertUserSettingID = Add(userID);
                        if (alertUserSettingID > 0)
                        {
                            alertUserSetting = new AlertUserSetting(alertUserSettingID);
                            alertUserSetting.Update("AlertTypeID", alertTypeID);
                            alertUserSetting.Update("AlertProductTypeID", alertProductTypeID);
                            alertUserSetting.Update("ProjectTypeID", projectTypeID);
                            alertUserSetting.Update("EmailAlert", CMM.Functions.CBoolToNumber(emailAlert));
                            alertUserSetting.Update("MyAlert", CMM.Functions.CBoolToNumber(myAlert));
                        }
                        break;                                       
                    case Globals.ALERT_TYPE_FIELD_CHANGE: //Field DAta Change                        
                        //need to havea  field
                        if (fieldID == 0)
                        {
                            return JSON.jsonWrite(false, "You need to select a field");
                        }
                       
                        AdminField adminField = new AdminField(fieldID);
                        alertUserSettingID = Add(userID);
                        if (alertUserSettingID > 0)
                        {
                            alertUserSetting = new AlertUserSetting(alertUserSettingID);
                            alertUserSetting.Update("AlertTypeID", alertTypeID);
                            alertUserSetting.Update("AlertProductTypeID", adminField.TableID);
                            alertUserSetting.Update("ProjectTypeID", projectTypeID);
                            alertUserSetting.Update("FieldID", fieldID);
                            alertUserSetting.Update("UniqueID", uniqueID);
                            alertUserSetting.Update("EmailAlert", CMM.Functions.CBoolToNumber(emailAlert));
                            alertUserSetting.Update("MyAlert", CMM.Functions.CBoolToNumber(myAlert));                            
                        }
                        break;
                }
                
                return JSON.jsonWrite(true, "Alert Has Been Added");

            }
            public static string Remove(int alertUserSettingID)
            {

                AlertUserSetting alertUserSetting = new AlertUserSetting(alertUserSettingID);
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-remove");
                    data.AddParam("@AlertUserSettingID", alertUserSettingID);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertsUserSetting.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return JSON.jsonWrite(true, alertUserSetting.PersonnelID.ToString());

            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static void DeleteRemoveAllByType(int userID, int alertTypeID, int projectTypeID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-remove-all-by-type");
                    data.AddParam("@UserID", userID);
                    data.AddParam("@AlertTypeID", alertTypeID);
                    data.AddParam("@ProjectTypeID", projectTypeID);
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertsUserSetting.DeleteByType()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }
            }
            public static AlertUserSetting[] ListByUser(int userID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                AlertUserSetting[] theList = new AlertUserSetting[0];
                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-list-by-user");
                    data.AddParam("@UserID", userID);
                    dt = data.GetData(true, "AlertUserSetting.ListByUser");
                    theList = new AlertUserSetting[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new AlertUserSetting();
                        theList[counter].LoadRecord(row, "AlertUserSetting.ListByUser");
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("AlertUserSetting.ListByUser", Functions.WebsiteRootLocation());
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
            public static bool FindSetting(AlertUserSetting[] settingList, int alertTypeID, int projectTypeID, int fieldID, int notifcationType)
            {
              

                for (int counter = 0; counter <settingList.Length; counter++)
                {
                    AlertUserSetting setting = settingList[counter];

                    if (setting.AlertTypeID == alertTypeID)
                    {
                        #region
                        if (setting.ProjectTypeID == projectTypeID)
                        {
                            if (((setting.EmailAlert) & (notifcationType == Globals.ALERT_NOTIFCATION_TYPE_EMAIL)) |
                                    ((setting.TextAlert) & (notifcationType == Globals.ALERT_NOTIFCATION_TYPE_TEXT)) |
                                    ((setting.MyAlert) & (notifcationType == Globals.ALERT_NOTIFCATION_TYPE_MYALERT)))
                            {
                                switch (alertTypeID)
                                {
                                    case Globals.ALERT_TYPE_FIELD_CHANGE:
                                        if ((fieldID > 0) & (setting.FieldID == fieldID))

                                        {
                                            return true;
                                        }
                                        break;
                                    default:
                                        return true;

                                }
                            }

                        }
                        #endregion
                    }

                }
                return false;

            }
            /************************************************************************************************/

        }

        public class AlertUserSettingLog
        {

            #region
        ///    
           // private string TableName = "AlertUserSettingLog";
           // private string UniqueFieldID = "AlertUserSettingLogID";

            public int AlertUserSettingLogID = 0;
            public int AlertUserSettingID = 0;
            public int AlertID = 0;
            public bool HideFromView = false;
             public string DateAdded = "";
             public string DateProcesed = "";
            #endregion

            #region
            public AlertUserSettingLog() { }
            public AlertUserSettingLog(int alertUserSettingLogID)
            {
                this.Load(alertUserSettingLogID);
            }
            #endregion


            #region
            private void Load(int alertUserSettingLogID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-user-setting-log-information");
                    data.AddParam("@AlertUserSettingLogID", alertUserSettingLogID);
                    dt = data.GetData(true, "Alerts.AlertUserSettingLog()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row, "Alerts.AlertUserSettingLog()");
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertUserSettingLog()", Functions.WebsiteRootLocation());
                    log.AddNote("AlertUserSettingLogID", alertUserSettingLogID);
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
                try
                {
                    this.AlertUserSettingLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertUserSettingLogID", function));
                    this.AlertUserSettingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertUserSettingID", function));
                    this.AlertID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AlertID", function));
                    this.HideFromView = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideFromView", function));
                    this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded", function));
                    this.DateProcesed = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateProcesed", function));

                }
                catch (Exception ex)
                {
                    Log log = new Log("Alerts.AlertUserSettingLog.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            #endregion

            #region
            public static string Hide(int alertUserSettingLogID)
            {

                DatabaseConnect data = new DatabaseConnect();
                try
                {
                    
                    data.StoredProcedure = "Alert_Process";
                    data.AddParam("@Type", "alert-alert-user-setting-log-hide");
                    data.AddParam("@AlertUserSettingLogID", alertUserSettingLogID);
                    data.Execute(true);
                }
                catch (Exception ex)
                {

                    Log log = new Log("Alerts.AlertsUserSetting.Hide()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                return JSON.jsonWrite(true, "success");

            }


            #endregion

        }

        public class AlertProductType
        {

           

            public int AlertProductTypeID = 0;
            public string AlertProductTypeName = "";


            public AlertProductType()
            {

            }

            public static string ProductTypeName(int alertProductTypeID)
            {
                switch (alertProductTypeID)
                {
                    case Globals.ALERT_PRODUCT_TYPE_MARKET:
                        return "Market";
                    case Globals.ALERT_PRODUCT_TYPE_OWNER:
                        return "Owner";
                    case Globals.ALERT_PRODUCT_TYPE_PERSONNEL:
                        return "Personnel";
                    case Globals.ALERT_PRODUCT_TYPE_PROJECT:
                        return "Project";
                    case Globals.ALERT_PRODUCT_TYPE_SALESORDER:
                        return "Sales Order";
                    case Globals.ALERT_PRODUCT_TYPE_STATION:
                        return "Station";
                    case Globals.ALERT_PRODUCT_TYPE_SURVEYQUESTION:
                        return "Survey Question";
                }

                return "ERROR!";
            }
            public static AdminTable[] List()
            {
                AdminTable[] tableList = AdminTable.List();
                tableList = Array.FindAll(tableList, x => x.AllowAlerts == true);
                return tableList;
            }

            public static DropDownData[] DropDown(AdminTable[] adminTableList = null)
            {
                if (adminTableList == null)
                {
                    adminTableList = List();
                }

                return AdminTable.DropDownList(adminTableList);
            }
        }
    }
}
