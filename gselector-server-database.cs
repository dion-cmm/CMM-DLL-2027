using System;
using System.Data;
using System.Xml;
using System.IO;


namespace CMM
{
    public class CMMGSelectorServer
    {

        /************************************************************************************************/
        public const int MasterTableID = 415;
        /************************************************************************************************/

        /************************************************************************************************/
        public int GSelectorServerID = 0;
        public string GSelectorServerName = "";
        public string GSelectorServerAddress = "";

        //typical add/remove options
        public string DateAdded = "";
        public string DateRemoved = "";
        public string LastUpdatedDate = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /************************************************************************************************/

        /************************************************************************************************/
        public CMMGSelectorServer() { }
        public CMMGSelectorServer(int gSelectorServerID)
        {
            string localFunction = "CMMGSelectorServer({)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-information");
                data.AddParam("@GSelectorServerID", gSelectorServerID);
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
            string localFunction = "GSelectorServer.LoadRecord(" + function + ")";
            try
            {
                this.GSelectorServerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GSelectorServerID", localFunction));
                this.GSelectorServerName = DatabaseConnect.DataRowField(row, "GSelectorServerName", localFunction);
                this.GSelectorServerAddress = DatabaseConnect.DataRowField(row, "GSelectorServerAddress", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.LastUpdatedDate = DatabaseConnect.DataRowField(row, "LastUpdatedDate", localFunction);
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
            string localFunction = "GSelectorServer.Add()";

            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-add");
                data.AddParam("@GSelectorServerName", this.GSelectorServerName);
                this.GSelectorServerID = data.NewID(true);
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

            if (this.GSelectorServerID > 0)
            {
                this.Update("GSelectorServerAddress", this.GSelectorServerAddress);
            }

            return JSON.jsonWrite(true, this.GSelectorServerID.ToString());
        }

        public static string Add(string gSelectorServerAddress)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "GSelectorServer.Add(string)";

            if (string.IsNullOrEmpty(gSelectorServerAddress))
            {
                return JSON.jsonWrite(false, "Need to Enter A Name");
            }

            CMM.CMMGSelectorServer newServer = new CMMGSelectorServer();
            newServer.GSelectorServerName = gSelectorServerAddress;
            newServer.GSelectorServerAddress = gSelectorServerAddress;

            newServer.Add();

            return JSON.jsonWrite(true, newServer.GSelectorServerID.ToString());

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string fieldLabel = fieldName;

            CMM.Data.UpdateField(CMMGSelectorServer.MasterTableID, fieldName, this.GSelectorServerID, fieldValue);
        }
        public static void Update(int gSelectorServerID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(gSelectorServerID);
            gSelectorServer.Update(fieldName, fieldValue, trackChanges);
        }
        public void Remove()
        {
            CMMGSelectorServer gSelectorServer = new CMMGSelectorServer(this.GSelectorServerID);
            gSelectorServer.Update("DateRemoved", "getdate()");
        }
        /************************************************************************************************/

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
                fieldID = AdminField.GetFieldID(CMM.CMMGSelectorServer.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.GSelectorServerID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /************************************************************************************************/
        public static CMMGSelectorServer[] List()
        {
            string localFunction = "GSelectorServer.List";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMMGSelectorServer[] theList = new CMMGSelectorServer[0];
            int counter = 0;
            try
            {
                data.StoredProcedure = "GSelectorServer_Process";
                data.AddParam("@Type", "gselector-server-list");
                dt = data.GetData(true, localFunction);
                theList = new CMMGSelectorServer[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CMMGSelectorServer();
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
        public static CMMGSelectorServer Find(CMM.CMMGSelectorServer[] serverList, int gSelectorServerID)
        {
            CMMGSelectorServer findServer = new CMMGSelectorServer();

            for (int counter = 0; counter < serverList.Length; counter++)
            {
                CMMGSelectorServer checkServer = serverList[counter];
                if (checkServer.GSelectorServerID == gSelectorServerID)
                {
                    return checkServer;
                }
            }

            return findServer;
        }
        public static CMMGSelectorServer Find(CMM.CMMGSelectorServer[] serverList, string serverAddress)
        {
            CMMGSelectorServer findServer = new CMMGSelectorServer();

            serverAddress = Functions.LowerCase(serverAddress);

            for (int counter = 0; counter < serverList.Length; counter++)
            {
                CMMGSelectorServer checkServer = serverList[counter];
                if (Functions.LowerCase(checkServer.GSelectorServerAddress) == serverAddress)
                {
                    return checkServer;
                }
            }

            return findServer;
        }

        public static DropDownData[] DropDownList(CMMGSelectorServer[] gSelectorServerList = null)
        {
            int rowCounter = 0;

            if (gSelectorServerList == null)
            {
                gSelectorServerList = List();
            }


            DropDownData[] dropDownList = new CMM.DropDownData[gSelectorServerList.Length];
            for (int counter = 0; counter < gSelectorServerList.Length; counter++)
            {
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = gSelectorServerList[counter].GSelectorServerID.ToString();
                dropDownList[rowCounter].DropDownDescription = gSelectorServerList[counter].GSelectorServerName;
                rowCounter++;
            }

            return dropDownList;

        }
        public CMMGSelectorServerStation[] DatabaseList()
        {
            CMMGSelectorServerStation[] gSelectorServerStationList = CMMGSelectorServerStation.List(this.GSelectorServerID);

            return gSelectorServerStationList;
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public int GetNumberOfStationsOnServer(CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationList)
        {
            cmmGSelectorServerStationList = Array.FindAll(cmmGSelectorServerStationList, x => x.GSelectorServerID == this.GSelectorServerID);
            return cmmGSelectorServerStationList.Length;
        }
        public int GetNumberOfStationsOnServer()
        {
            CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationList = CMMGSelectorServerStation.List(0);
            return this.GetNumberOfStationsOnServer(cmmGSelectorServerStationList);
        }

        public int GetNumberOfPrimarySationsOnServer(CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationList)
        {
            int numPrimary = 0;

            CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationFilteredList = Array.FindAll(cmmGSelectorServerStationList, x => x.GSelectorServerID == this.GSelectorServerID);

            for (int counter = 0; counter < cmmGSelectorServerStationFilteredList.Length; counter++)
            {
                CMM.CMMGSelectorServerStation cMMGSelectorServerStation = cmmGSelectorServerStationFilteredList[counter];
                if (cMMGSelectorServerStation.PrimaryDatabase)
                {
                    numPrimary++;
                }
            }

            return numPrimary;

        }
        public int DION_DELETE_GetNumberOfSchedulerSationsOnServer(CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationList)
        {
            int numPrimary = 0;

            CMM.CMMGSelectorServerStation[] cmmGSelectorServerStationFilteredList = Array.FindAll(cmmGSelectorServerStationList, x => x.GSelectorServerID == this.GSelectorServerID);

            for (int counter = 0; counter < cmmGSelectorServerStationFilteredList.Length; counter++)
            {
                CMM.CMMGSelectorServerStation cMMGSelectorServerStation = cmmGSelectorServerStationFilteredList[counter];
                
            }

            return numPrimary;

        }
        /************************************************************************************************/

        /************************************************************************************************/


        /************************************************************************************************/




    }

    
    
}
