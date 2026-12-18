using System;
using System.Data;
using System.Xml;
using System.IO;

namespace CMM
{
    //****************************************************************************************************************       
    //****************************************************************************************************************       
    public class CMMGSelectorServerStation
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 234;
        /*************************************************************************/

        /************************************************************************************************/
        private const int MasterTableID = 416;
        /************************************************************************************************/

        /************************************************************************************************/
        public int GSelectorServerDatabaseID = 0;
        public int GSelectorServerID = 0;
        public string GSelectorDatabaseName = "";
        public string GSelectorStationName = "";
        public string GSelectorServerName = "";
        public string GSelectorInstanceName = "";
        public string GSelectorCallLetters = "";
        public string GSelectorGUID = "";
        public int GSelectorStationID = 0;
        //dion_delete public int CMMStationID = 0;
        //dion_delete  public string MostRecentSongUpdate = "";
        public int NumSongAdded = 0;
        public string MostRecentScheduleLogDate = "";
        public string MostRecentLogDate = "";

        public bool HideDatabase = false;
        public bool PrimaryDatabase = false;
        //dion_delete public bool SchedulerDatabase = false;
        public bool DatabaseFound = false;
        public bool PullNewLog = false; //10.3.22
        public bool IsCustomDatabase = false;//8.825
        public string LastWebHookDate = ""; //4.8.26

        //non-db 
        public CMMGSelectorServer CMMGSelectorServer = null;

        //typical add/remove options
        public string DateAdded = "";
        public string DateRemoved = "";
        public string DateLastUpdated = "";

        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /************************************************************************************************/

        /************************************************************************************************/
        public CMMGSelectorServerStation() { }
        public CMMGSelectorServerStation(int gSelectorServerDatabaseID, bool validOnly = false)
        {
            string localFunction = "CMMGSelectorServerDatabase({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                if (validOnly)

                {
                    data.AddParam("@Type", "gselector-server-database-information-valid-only");
                }
                else
                {
                    data.AddParam("@Type", "gselector-server-database-information");
                }
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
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
        public CMMGSelectorServerStation(int gSelectorServerID, string gSelectorDatabaseName, string gSelectorName, string gSelectorCallLetters, string gSelectorGUID)
        {
            string localFunction = "CMMGSelectorServerDatabase({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            //this will look for a match where the record hasn't been DELETED.
            //it will still find it if it's hidden
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-database-information-by-server-station");
                data.AddParam("@GSelectorServerID", gSelectorServerID);
                data.AddParam("@GSelectorDatabaseName", gSelectorDatabaseName);
                data.AddParam("@GSelectorStationName", gSelectorName);
                data.AddParam("@GSelectorCallLetters", gSelectorCallLetters);
                data.AddParam("@GSelectorGUID", gSelectorGUID);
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
            string localFunction = "GSelectorServerDatabase.LoadRecord(" + function + ")";
            try
            {
                this.GSelectorServerDatabaseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerDatabaseID", localFunction));
                this.GSelectorServerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerID", localFunction));
                //dion_delete this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.GSelectorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorStationID", localFunction));
                this.GSelectorDatabaseName = DatabaseConnect.DataRowField(row, "GSelectorDatabaseName", localFunction);
                this.GSelectorStationName = DatabaseConnect.DataRowField(row, "GSelectorStationName", localFunction);
                this.GSelectorInstanceName = DatabaseConnect.DataRowField(row, "GSelectorInstanceName", localFunction);
                this.GSelectorServerName = DatabaseConnect.DataRowField(row, "GSelectorServerName", localFunction);
                this.GSelectorCallLetters = DatabaseConnect.DataRowField(row, "GSelectorCallLetters", localFunction);
                this.GSelectorGUID = DatabaseConnect.DataRowField(row, "GSelectorGUID", localFunction);
                //dion_delete this.MostRecentSongUpdate = DatabaseConnect.DataRowField(row, "MostRecentSongUpdate", localFunction);
                this.NumSongAdded = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumSongAdded", localFunction));
                this.MostRecentScheduleLogDate = DatabaseConnect.DataRowField(row, "MostRecentScheduleLogDate", localFunction);
                this.MostRecentLogDate = DatabaseConnect.DataRowField(row, "MostRecentLogDate", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.DateLastUpdated = DatabaseConnect.DataRowField(row, "DateLastUpdated", localFunction);
                this.HideDatabase = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideDatabase", localFunction));
                this.PrimaryDatabase = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PrimaryDatabase", localFunction));
                this.DatabaseFound = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DatabaseFound", localFunction));
                this.PullNewLog = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PullNewLog", localFunction));
                this.IsCustomDatabase = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsCustomDatabase", localFunction));
                this.LastWebHookDate = DatabaseConnect.DataRowField(row, "LastWebHookDate", localFunction);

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
            string localFunction = "GSelectorServerDatabase.Add()";

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-database-add");
                data.AddParam("@GSelectorServerID", this.GSelectorServerID);
                data.AddParam("@GSelectorDatabaseName", this.GSelectorDatabaseName);
                this.GSelectorServerDatabaseID = data.NewID(true);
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


            return JSON.jsonWrite(true, this.GSelectorServerDatabaseID.ToString());
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CMMGSelectorServerStation.MasterTableID, fieldName, this.GSelectorServerDatabaseID, fieldValue);
        }
        public static void Update(int gSelectorServerDatabaseID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID);
            gSelectorServerStation.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation(this.GSelectorServerDatabaseID);
            gSelectorServerStation.Update("DateRemoved", "getdate()");
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CMMGSelectorServerStation Find(CMM.CMMGSelectorServerStation[] databaseList, int gSelectorServerDatabaseID)
        {
            CMMGSelectorServerStation gSelectorServerStation = new CMMGSelectorServerStation();

            for (int counter = 0; counter < databaseList.Length; counter++)
            {
                CMMGSelectorServerStation findGSelectorServerStation = databaseList[counter];
                if (findGSelectorServerStation.GSelectorServerDatabaseID == gSelectorServerDatabaseID)
                {
                    return findGSelectorServerStation;
                }
            }

            return gSelectorServerStation;
        }



        public string GetFullName()
        {
            string serverText = "N/A";

            if (this.GSelectorServerDatabaseID > 0)
            {
                serverText = this.GSelectorStationName;
            }
            return serverText;
        }
        public static string GetFullName(int gSelectorServerStationID)
        {
            CMM.CMMGSelectorServerStation cMMGSelectorServerStation = new CMMGSelectorServerStation(gSelectorServerStationID);
            return cMMGSelectorServerStation.GetFullName();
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
                fieldID = AdminField.GetFieldID(CMM.CMMGSelectorServerStation.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GSelectorServerDatabaseID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /************************************************************************************/
        public static CMMGSelectorServerStation[] List(int gSelectorServerID)
        {
            string localFunction = "CMMGSelectorServerStation.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-database-list");
                data.AddParam("@GSelectorServerID", gSelectorServerID);
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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
        public static CMMGSelectorServerStation[] ListOfBadDatabases()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfBadDatabases";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-bad-primary-database-list");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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
        public static CMMGSelectorServerStation[] ListOfBadPrimaryDatabases()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfBadPrimaryDatabases";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-bad-primary-database-list");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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
        public static CMMGSelectorServerStation[] ListOfBadPastLogPullDates()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfBadPastLogPullDates";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];

            //8.9.25 - this will check to see if there are any databases that haven't been pulled in X amount of days
            int numDays = Functions.cmm_cint(GlobalSettings.GetValue(434));

            //if we don't wnant to do this then move on
            if (numDays < 0)
            {
                return theList;
            }

            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorStationServer_Process";
                data.AddParam("@Type", "gselector-server-station-past-pull-logs");
                data.AddParam("@NumDays", numDays);
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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
        public static Station[] ListOfDuplicateStationDatabases()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfDuplicateStationDatabases";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = new Station[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-duplicate-station");
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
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
            }

            return theList;
        }


        public static Station[] ConnectedStationsList(int gSelectorServerDatabaseID)
        {
            string localFunction = "CMMGSelectorServerStation.ConnectedStationsList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = new Station[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-database-connected-list");
                data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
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
            }

            return theList;
        }
        /************************************************************************************/
        public static CMMGSelectorServerStation[] Search(string searchTesxt)
        {
            string localFunction = "CMMGSelectorServerStation.Search";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-database-search");
                data.AddParam("@SearchText", searchTesxt);
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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


        public static Station[] ListOfBadLinkStations()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfBadLinkStations";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = new Station[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-database-bad-station-list");
                dt = data.GetData(true, localFunction);
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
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
            }

            return theList;
        }


        public static CMMGSelectorServerStation DION_DELETE_GetPrimaryDatabaseByStation(int stationID)
        {

            string localFunction = "GetPrimaryDatabaseByStation({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation();

            //this will look for a match where the record hasn't been DELETED.
            //it will still find it if it's hidden
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-database-primary-by-cmm-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    cmmGSelectorServerStation.LoadRecord(row, localFunction);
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

            return cmmGSelectorServerStation;
        }
        public static CMMGSelectorServerStation DION_GetSchedulerDatabaseByStation(int stationID)
        {
            string localFunction = "GetPrimaryDatabaseByStation({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation cmmGSelectorServerStation = new CMMGSelectorServerStation();

            //this will look for a match where the record hasn't been DELETED.
            //it will still find it if it's hidden
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-station-database-scheduler-by-cmm-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    cmmGSelectorServerStation.LoadRecord(row, localFunction);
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

            return cmmGSelectorServerStation;
        }


        public static CMMGSelectorServerStation[] ListOfPrimaryDatabases()
        {
            string localFunction = "CMMGSelectorServerStation.ListOfPrimaryDatabases";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-primary-station-databases");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
                    theList[counter].LoadRecord(row, localFunction);
                    theList[counter].CMMGSelectorServer = new CMMGSelectorServer();
                    theList[counter].CMMGSelectorServer.LoadRecord(row, localFunction);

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
        public static string NewAddedList()
        {
            string localFunction = "CMMGSelectorServerStation.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-new-databases");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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


            string writeList = "<strong>New Databases</strong><br>";

            if (theList.Length == 0)
            {
                writeList += "None<br>";
            }
            else
            {
                for (int databaseCounter = 0; databaseCounter < theList.Length; databaseCounter++)
                {
                    CMMGSelectorServerStation gSelectorServerStation = theList[databaseCounter];
                    writeList += gSelectorServerStation.GSelectorServerDatabaseID + " - " + gSelectorServerStation.GSelectorStationName + "<br>";

                }
            }
            return writeList;
        }
        public static CMMGSelectorServerStation[] ActiveServerStationList()
        {
            CMMGSelectorServerStation[] databaseList = List(0);
            databaseList = Array.FindAll(databaseList, x => x.HideDatabase == false);



            return databaseList;
        }
        public static CMMGSelectorServerStation[] ActiveCustomDatabaseList()
        {
            string localFunction = "CMMGSelectorServerDatabase.ActiveCustomDatabaseList";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-active-server-custom-station-list");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServerStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServerStation();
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



        public static DropDownData[] DION_DELETE_DropDownList(int gSelectorServerID = 0, CMMGSelectorServerStation[] gSelectorServerStationList = null)
        {
            int rowCounter = 0;

            if (gSelectorServerStationList == null)
            {
                gSelectorServerStationList = List(gSelectorServerID);
            }


            DropDownData[] dropDownList = new CMM.DropDownData[gSelectorServerStationList.Length];
            for (int counter = 0; counter < gSelectorServerStationList.Length; counter++)
            {
                string writeName = "";

                CMM.CMMGSelectorServerStation cMMGSelectorServerStation = gSelectorServerStationList[counter];


                if (cMMGSelectorServerStation.PrimaryDatabase)
                {
                    writeName = gSelectorServerStationList[counter].GSelectorStationName + " (PRIMARY ID: " + gSelectorServerStationList[counter].GSelectorServerDatabaseID + ")";
                }
                else
                {
                    writeName = gSelectorServerStationList[counter].GSelectorStationName + " (ID: " + gSelectorServerStationList[counter].GSelectorServerDatabaseID + ")";
                }

                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = gSelectorServerStationList[counter].GSelectorServerDatabaseID.ToString();
                dropDownList[rowCounter].DropDownDescription = writeName;
                rowCounter++;
            }

            return dropDownList;

        }
        public static DropDownData[] DION_DELETE_DropDownList(CMMGSelectorServerStation[] gSelectorServerStationList)
        {
            int rowCounter = 0;


            DropDownData[] dropDownList = new CMM.DropDownData[gSelectorServerStationList.Length];
            for (int counter = 0; counter < gSelectorServerStationList.Length; counter++)
            {
                string writeName = "";

                CMM.CMMGSelectorServerStation cMMGSelectorServerStation = gSelectorServerStationList[counter];


                if (cMMGSelectorServerStation.PrimaryDatabase)
                {
                    writeName = gSelectorServerStationList[counter].GSelectorStationName + " (PRIMARY ID: " + gSelectorServerStationList[counter].GSelectorServerDatabaseID + ")";
                }
                else
                {
                    writeName = gSelectorServerStationList[counter].GSelectorStationName + " (ID: " + gSelectorServerStationList[counter].GSelectorServerDatabaseID + ")";
                }
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = gSelectorServerStationList[counter].GSelectorServerDatabaseID.ToString();
                dropDownList[rowCounter].DropDownDescription = writeName;
                rowCounter++;
            }

            return dropDownList;

        }

        public static DropDownData[] DropDownList(CMMGSelectorServerStation[] serverList, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[serverList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[serverList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < serverList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = serverList[counter].GSelectorServerDatabaseID.ToString();

                string serverText = serverList[counter].GetFullName();

                dropDownList[recordCounter].DropDownDescription = serverText;

                recordCounter++;
            }

            return dropDownList;

        }
        public static DropDownData[] SearchDropDown(string searchText)
        {
            CMMGSelectorServerStation[] serverList = Search(searchText);
            DropDownData[] dropDownList = DropDownList(serverList, "-- NONE --");

            return dropDownList;

        }
        /************************************************************************************************/


        public class CleanUp
        {

            public static void RunCleanUp()
            {
                //5.4.25

                //get a list of Databases with bad records
                CMM.CMMGSelectorServerStation[] databaseList = GetDatabaseList();

                //loop through and remove records
                for (int counter = 0; counter < databaseList.Length; counter++)
                {
                    CMM.CMMGSelectorServerStation database = databaseList[counter];

                    Console.WriteLine("#" + counter + " of " + databaseList.Length + " | " + database.GSelectorStationName);

                    RemoveRecords(database.GSelectorServerDatabaseID);
                }

            }


            public static CMMGSelectorServerStation[] GetDatabaseList()
            {
                string localFunction = "CMMGSelectorServerStation.List";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMMGSelectorServerStation[] theList = new CMMGSelectorServerStation[0];
                int counter = 0;
                try
                {
                    data.StoredProcedure = "GSelectorServer_Process";
                    data.AddParam("@Type", "gselector-server-clean-up-list-of-bad-databases-with-logs");
                    dt = data.GetData(true, localFunction);
                    theList = new CMMGSelectorServerStation[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CMMGSelectorServerStation();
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

            public static void RemoveRecords(int gSelectorServerDatabaseID)
            {
                string localFunction = "RemoveRecords.List";

                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "GSelectorServer_Process";
                    data.AddParam("@Type", "gselector-server-clean-up-remove-logs-from-database");
                    data.AddParam("@GSelectorServerDatabaseID", gSelectorServerDatabaseID);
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




        }
        public class Excel
        {
            public Excel() { }

            public static CMM.FileDownloadLog CreateExcelFile(CMMGSelectorServerStation[] cmmGSelectorServerStationsList, int personnelID = 0)
            {
                if (personnelID == 0)
                {
                    personnelID = Functions.IntranetUserID();
                }
                CMM.Personnel personnel = new Personnel(personnelID);

                //setup excel
                string todayDate = Functions.Today();
                string folderPath = "";


                folderPath = Globals.ClientSaveAsPath() + personnel.PersonnelID + "\\";
                Functions.DirectoryCreate(folderPath);
                folderPath += "gselector\\";
                Functions.DirectoryCreate(folderPath);

                string excelFileName = "GSelector_Primary_Database_List_" + Functions.DateTimeStamp() + ".xlsx";
                string fullPath = folderPath + excelFileName;

                CMM.CMMExcel cmmExcel = new CMM.CMMExcel(fullPath, false);

                int rowIndex = 0;
                int columnIndex = -1;
                int worksheetCounter = -1;
                worksheetCounter++;

                cmmExcel.NewWorkSheet(worksheetCounter, "Primary Database");
                cmmExcel.FreezePane(1, 0);

                columnIndex = -1; //reset the column index
                rowIndex = -1; //reset the row index

                //header
                rowIndex++;
                #region
                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Server Name", "", 400);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Station Name", "", 325);

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Last Updated");

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Most Recent\nSong Update");

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "# Songs");

                columnIndex++;
                cmmExcel.WriteCellHeader(columnIndex, "Process\nSong List", "", 100);

                #endregion

                //the data loop through each summary recordy
                #region
                //let's loop through each day part
                for (int counter = 0; counter < cmmGSelectorServerStationsList.Length; counter++)
                {
                    CMM.CMMGSelectorServerStation cmmGSelectorServerStation = cmmGSelectorServerStationsList[counter];

                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmGSelectorServerStation.GSelectorServerName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmGSelectorServerStation.GSelectorStationName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(cmmGSelectorServerStation.DateLastUpdated), "date");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, cmmGSelectorServerStation.NumSongAdded, "number");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.cmm_date(cmmGSelectorServerStation.MostRecentScheduleLogDate), "date");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, CMM.Functions.CBoolToText(cmmGSelectorServerStation.PrimaryDatabase), "center");

                }
                #endregion


                cmmExcel.Save();

                //let's build the file download
                #region
                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnel.PersonnelID);

                downloadLog.CriticalMassMediaAppID = CMM.CMMGSelectorServerStation.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = excelFileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                downloadLog = new CMM.FileDownloadLog(downloadLog.PersonnelFileDownloadID);
                #endregion


                return downloadLog;
            }
        }
    }
}
