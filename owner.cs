using System;
using System.Data;
namespace CMM
{
    public class Owner
    {

        #region

        public const int MasterTableID = 7;


        public int OwnerID = 0;
        public string OwnerName = "";
        public string Address = "";
        public string City = "";
        public string State = "";
        public string Zip = "";
        public string Phone = "";
        public string Website = "";
        public string Email = "";
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;


        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //
        public bool ValidRecord = false;
        #endregion

        #region

        public Owner()
        {

        }
        public Owner(long ownerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-information");
                data.AddParam("@OwnerID", ownerID);
                dt = data.GetData(true, "Owner()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner()", Functions.WebsiteRootLocation());
                log.AddNote("OwnerID", ownerID);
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
        public Owner(string ownerName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-information-by-name");
                data.AddParam("@OwnerName", ownerName);
                dt = data.GetData(true, "Owner()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner()", Functions.WebsiteRootLocation());
                log.AddNote("ownerName", ownerName);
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
                this.OwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID"));
                this.OwnerName = DatabaseConnect.DataRowField(row, "OwnerName");
                this.Address = DatabaseConnect.DataRowField(row, "OwnerAddress");
                this.City = DatabaseConnect.DataRowField(row, "OwnerCity");
                this.State = DatabaseConnect.DataRowField(row, "OwnerState");
                this.Zip = DatabaseConnect.DataRowField(row, "OwnerZip");
                this.Phone = DatabaseConnect.DataRowField(row, "OwnerPhone");
                this.Website = DatabaseConnect.DataRowField(row, "OwnerWebsite");
                this.Email = DatabaseConnect.DataRowField(row, "OwnerEmail");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
            }
            catch (Exception ex)
            {
                Log log = new Log("Owner.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //get the previous value
            string previousValue = CMM.Data.GetData(Owner.MasterTableID, fieldName, this.OwnerID);

            //get the table ID
            CMM.AdminField adminField = new AdminField(Owner.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(Owner.MasterTableID, fieldName, this.OwnerID, fieldValue);

            //Process The Alerts
            if ((adminField.TrackChanges) && (trackChanges))
            {
                Alerts.Alert.ProcessAlerts(Globals.ALERT_PRODUCT_TYPE_OWNER, Globals.ALERT_TYPE_FIELD_CHANGE, 0, this.OwnerID, adminField.FieldID, fieldValue.ToString(), previousValue.ToString());
            }

        }
        public static string Update(int ownerID, string fieldName, object fieldValue)
        {
            Owner owner = new Owner(ownerID);
            owner.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add(bool sendEmail = true)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.OwnerName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the owner");
            }

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-add");
                data.AddParam("@OwnerName", this.OwnerName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.OwnerID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.OwnerID > 0)
            {
                if (sendEmail)
                {
                    CMM.Email email = new Email(CMM.Email.INTRANET, 0);
                    email.EmailRequestID = 5;

                    email.Subject = "Intranet Report - Owner Added: " + this.OwnerName;
                    email.Message += "<strong>" + this.OwnerName + "</strong> was added to the system.<br/><br/>";
                    email.Message += "<strong>Owner ID: </strong>" + this.OwnerID + "<br/>";
                    email.Message += "<strong>Added By: </strong>" + Functions.CurrentUser() + "<br/>";
                    email.Message += "<strong>Added Date: </strong>" + Functions.Today() + "<br/><br/>";
                    email.Message += "<strong>Link: </strong>" + this.Link(this.OwnerName);
                    email.Send();
                }

                return CMM.JSON.jsonWrite(true, this.OwnerID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Owner");
            }

        }
        public static string Remove(int ownerID)
        {
            CMM.Owner owner = new CMM.Owner(ownerID);
            return owner.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.OwnerID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this owner");
            }


            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-remove");
                data.AddParam("@OwnerID", this.OwnerID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);

                CMM.Email email = new Email(CMM.Email.INTRANET, 0);
                email.EmailRequestID = 5;

                email.Subject = "Intranet Report - Owner Removed: " + this.OwnerName;
                email.Message += "<strong>" + this.OwnerName + "</strong> was removed from the system.<br/><br/>";
                email.Message += "<strong>Owner ID: </strong>" + this.OwnerID + "<br/>";
                email.Message += "<strong>Removed By: </strong>" + Functions.CurrentUser() + "<br/>";
                email.Message += "<strong>Removed Date: </strong>" + Functions.Today() + "<br/><br/>";
                email.Send();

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
        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Owner(this.OwnerID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.Owner(this.OwnerID, this.OwnerName, true, newPage);
            }
        }

        public static DropDownData[] SearchDropDown(string searchText)
        {
            Owner[] ownerList = Search(searchText);
            DropDownData[] dropDownList = new CMM.DropDownData[ownerList.Length];

            for (int counter = 0; counter < ownerList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = ownerList[counter].OwnerID.ToString();
                dropDownList[counter].DropDownDescription = ownerList[counter].OwnerName;

            }

            return dropDownList;

        }

        public void CreateBlankOwner()
        {
            this.OwnerID = -1;
            this.OwnerName = "N/A";
        }

        public static Owner[] SetValidStatus(CMM.Owner[] ownerList, bool validStatus)
        {
            for (int counter = 0; counter < ownerList.Length; counter++)
            {
                CMM.Owner cmmOwner = ownerList[counter];
                cmmOwner.ValidRecord = validStatus;
            }

            return ownerList;
        }
        public static Owner[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Owner[] ownerList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Owner.Search");
                ownerList = new Owner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ownerList[counter] = new Owner();
                    ownerList[counter].LoadRecord(row);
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

            return ownerList;

        }
        public static Owner SearchAlternate(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Owner owner = new Owner();
           

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-search-alternate");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Owner.Search");
                foreach (DataRow row in dt.Rows)
                {
                    owner = new Owner();
                    owner.LoadRecord(row);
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

            return owner;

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
                fieldID = AdminField.GetFieldID(CMM.Owner.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.OwnerID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static Owner[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Owner[] ownerList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-list");
                dt = data.GetData(true, "Owner.Search");
                ownerList = new Owner[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    ownerList[counter] = new Owner();
                    ownerList[counter].LoadRecord(row);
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

            return ownerList;

        }
        public static Owner Find(Owner[] ownerList , int ownerID)
        {

            CMM.Owner owner = new Owner();

            CMM.Owner[] findOwnerList = Array.FindAll(ownerList, x => x.OwnerID == ownerID);
            if (findOwnerList.Length > 0)
            {
                return findOwnerList[0];
            }

            return owner;

        }

        public static Owner Find(Owner[] ownerList, string ownerName)
        {
            CMM.Owner findOwner = new Owner();

            for (int counter = 0; counter < ownerList.Length; counter++)
            {
                CMM.Owner checkOwner =  ownerList[counter];
                if (checkOwner.OwnerName == ownerName)
                {
                    findOwner = checkOwner;
                    break;
                }
            }

            if (findOwner.OwnerID == 0)
            {
                findOwner = Owner.SearchAlternate(ownerName);

            }


            return findOwner;

        }
        public static DropDownData[] DropDownList(Owner[] ownerList, string headerRow = "")
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (ownerList != null)
            {
                dropDownList = new CMM.DropDownData[ownerList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Select Owner --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < ownerList.Length; counter++)
                {
                    CMM.Owner owner = ownerList[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = owner.OwnerID.ToString();
                    dropDownList[recordCounter].DropDownDescription = owner.OwnerName;
                }
            }

            return dropDownList;
        }

        public static OwnerMarketList[] MarketList(int ownerID)
        {
            OwnerMarketList[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-market-list");
                data.AddParam("@OwnerID", ownerID);
                dt = data.GetData(true, "Owner.MarketList");
                theList = new OwnerMarketList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new OwnerMarketList();
                    theList[counter].LoadChildRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner.MarketList", Functions.WebsiteRootLocation());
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
        public static OwnerStationList[] StationList(int ownerID)
        {
            OwnerStationList[] theList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-station-list");
                data.AddParam("@OwnerID", ownerID);
                dt = data.GetData(true, "Owner.StationList");
                theList = new OwnerStationList[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new OwnerStationList();
                    theList[counter].LoadChildRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Owner.StationList", Functions.WebsiteRootLocation());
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


        private static int MarketCounter(int _ownerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int numMarkets = 0;

            try
            {

                data.StoredProcedure = "Owner_Processes";
                data.AddParam("@Type", "owner-market-count");
                data.AddParam("@OwnerID", _ownerID.ToString());
                numMarkets = Functions.cmm_cint(data.GetField("NumMarkets", true, "MarketCounter"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner.MarketCounter", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            return numMarkets;
        }
        private static int StationCounter(int _ownerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int numStations = 0;

            try
            {

                data.StoredProcedure = "Owner_Processes";
                data.AddParam("@Type", "owner-station-count");
                data.AddParam("@OwnerID", _ownerID.ToString());
                numStations = Functions.cmm_cint(data.GetField("NumStations", true, "Function: StationCounter"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Owner.StationCounter", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
            return numStations;
        }


        public static string Merge(int fromOwnerID, int toOwnerID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if (fromOwnerID == 0)
            {
                return JSON.jsonWrite(false, "Need to select the OWNER that you want to MERGE FROM");
            }

            if (toOwnerID == 0)
            {
                return JSON.jsonWrite(false, "Need to select the OWNER that you want to MERGE TO");
            }
            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-merge");
                data.AddParam("@OwnerID", fromOwnerID);
                data.AddParam("@ToOwnerID", toOwnerID);
                data.AddParam("@UserName", Functions.CurrentUser());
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

            Owner.Remove(fromOwnerID);

            return JSON.jsonWrite(true, toOwnerID.ToString());

        }

        public static Owner[] DuplicateOwnerList()
        {
            //DJR 9.16.18
            //this will get a list of all the duplicate owners

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Owner[] ownerList = new Owner[0];
            int counter = 0;
            string localFunction = "Owner.DuplicateOwnerList";
            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-duplicate-list");
                dt = data.GetData(true, localFunction);
                ownerList = new Owner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ownerList[counter] = new Owner();
                    ownerList[counter].LoadRecord(row);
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

            return ownerList;

        }
        public static Owner[] NoStationOwnerList()
        {
            //DJR 9.16.18
            //this will get a list of all the owners that have no station assigned to them

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Owner[] ownerList = new Owner[0];
            int counter = 0;
            string localFunction = "Owner.NoStationOwnerList";
            try
            {

                data.StoredProcedure = "Owner_Process";
                data.AddParam("@Type", "owner-nostation-list");
                dt = data.GetData(true, localFunction);
                ownerList = new Owner[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    ownerList[counter] = new Owner();
                    ownerList[counter].LoadRecord(row);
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

            return ownerList;

        }

        public class OwnerMarketList : Market
        {
            public int NumStations = 0;

            public OwnerMarketList() { }

            public void LoadChildRecord(DataRow row)
            {
                try
                {
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    this.NumStations = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumStations"));
                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("OwnerMarketList.LoadChildRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }
        public class OwnerStationList : Station
        {

            public OwnerStationList() { }

            public void LoadChildRecord(DataRow row)
            {
                try
                {
                    this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName");
                    this.Frequency = DatabaseConnect.DataRowField(row, "Station_Frequency");
                    this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                    this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID"));
                    this.Format = DatabaseConnect.DataRowField(row, "Format");
                }
                catch (Exception ex)
                {
                    //*****************************************************

                    //*****************************************************
                    Log log = new Log("OwnerStationList.LoadChildRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }
        }
        

        public class OwnerAlternateName
        {

            #region
            /*************************************************************************/
            public const int MasterTableID = 517;
            /*************************************************************************/

            public int OwnerAlternateNameID = 0;
            public int OwnerID = 0;
            public string AlternateName = "";
            public string DateAdded = "";
            public string AddedBy = "";

            /*************************************************************************/
            public bool ValidRecord = false;

            #endregion

            #region
            public OwnerAlternateName(int ownerAlternateNameID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "OwnerAlternateNameID(int)";

                try
                {
                    data.StoredProcedure = "OwnerAlternateName_Process";
                    data.AddParam("@Type", "owner-alternate-name-information");
                    data.AddParam("@OwnerAlternateNameID", ownerAlternateNameID);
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
                    log.AddNote("ownerAlternateNameID", ownerAlternateNameID);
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
            public OwnerAlternateName()
            {

            }
            #endregion

            #region
            public void LoadRecord(DataRow row, string function)
            {
                string localFunction = "OwnerAlternateName.LoadRecord(" + function + ")";

                try
                {
                    this.OwnerAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerAlternateNameID", localFunction));
                    this.OwnerID= Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID", localFunction));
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
                CMM.Data.UpdateField(OwnerAlternateName.MasterTableID, fieldName, this.OwnerAlternateNameID, fieldValue, trackChanges);
            }
            public static string Update(int ownerAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                OwnerAlternateName record = new OwnerAlternateName(ownerAlternateNameID);
                record.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public static void Remove(int ownerAlternateNameID)
            {
                OwnerAlternateName record = new OwnerAlternateName(ownerAlternateNameID);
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
                string localFunction = "OwnerAlternateName.Add()";

                if (this.OwnerID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "You need to select an owner");
                }

                if (String.IsNullOrEmpty(this.AlternateName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter an altername name");
                }

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "OwnerAlternateName_Process";
                    data.AddParam("@Type", "owner-alternate-name-add");
                    data.AddParam("@OwnerID", this.OwnerID);
                    data.AddParam("@AlternateName", this.AlternateName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.OwnerAlternateNameID = data.NewID(true);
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

                if (this.OwnerAlternateNameID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.OwnerAlternateNameID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");
                }


            }

            #endregion

            #region
            public static OwnerAlternateName[] List(int ownerID)
            {
                string localFunction = "OwnerAlternateName.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                OwnerAlternateName[] list = null;

                try
                {

                    data.StoredProcedure = "OwnerAlternateName_Process";
                    data.AddParam("@Type", "owner-alternate-name-list");
                    data.AddParam("@OwnerID", ownerID);
                    dt = data.GetData(true, localFunction);
                    list = new OwnerAlternateName[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[rowCounter] = new OwnerAlternateName();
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

    } //class Owner
}	//namespcae CMM