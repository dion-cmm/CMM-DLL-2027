

using System;
using System.Data;

namespace CMM
{
    public class NielsenStation
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 568;
        /*************************************************************************/
        public int NielsenStationID = 0;
        public string NielsenStationName = "";
        public int InternalNielsenStationID = 0;
        public int CMMStationID = 0;
        //  dion_delete  public int NielsenFormatID = 0;
        public int NielsenMarketID = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool RemoveFromAnalysis = false;
        public bool UseInWeeklyData = false; //2.12.25 - for daves pPM AT process
        public string LastReferenced = "";
        public string LastUpdatedFromTally = ""; //2.6.26
        public bool HideRecord = false; //2.6.26
        public bool HomeToMetro = false; //6.26.26
        public bool DontChangeHomeToMetro = false; //8.13.26

        //CMM Settings
        public CMM.Station CMMStation = null;
        public CMM.Owner CMMOwner = null;
        public CMM.Format CMMFormat = null;
        public CMM.Market CMMMarket = null;
     //   public int CMMMarketID = 0; //used for Tally Averaging

        public double StationBlackAQHPercent1849 = 0;
        public double StationHispanicAQHPercent1849 = 0;
        public double StationOtherAQHPercent1849 = 0;

        public string NielsenRatingsLastUpdated = "";

        public string SVPP = "";
        public string EVPP = "";
        public string ProgramDirector = "";
        public string DivisionPresident = "";

        public int ShowOrder = 0;

        public int SortOrder1 = 9999; //for iheartmedia
        public int SortOrder2 = 0; //alpha

        //this is used for updating the Format Analysis from the Tally Station Connect
        public int AnalysisFormatID = 0;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        //for auditing
        public bool AuditStationFound = false;

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public NielsenStation(int nielsenStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenStation(int)";

            try
            {
                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-information");
                data.AddParam("@NielsenStationID", nielsenStationID);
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
                log.AddNote("nielsenStationID", nielsenStationID);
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
        public NielsenStation()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NielsenStation.LoadRecord(" + function + ")";

            try
            {

                this.NielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationID", localFunction));
                this.NielsenStationName = DatabaseConnect.DataRowField(row, "NielsenStationName", localFunction);
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
             //dion_Delete   this.NielsenFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenFormatID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.RemoveFromAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RemoveFromAnalysis", localFunction));
                this.UseInWeeklyData = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseInWeeklyData", localFunction));
                this.HideRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideRecord", localFunction));
                this.HomeToMetro = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HomeToMetro", localFunction));
                this.DontChangeHomeToMetro = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontChangeHomeToMetro", localFunction));
                this.StationBlackAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationBlackAQHPercent1849"));
                this.StationHispanicAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationHispanicAQHPercent1849"));
                this.StationOtherAQHPercent1849 = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "StationOtherAQHPercent1849"));
                this.NielsenRatingsLastUpdated = DatabaseConnect.DataRowField(row, "NielsenRatingsLastUpdated", localFunction);
                this.AuditStationFound = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AuditStationFound"));
                this.LastReferenced = Functions.cmm_date(DatabaseConnect.DataRowField(row, "LastReferenced", localFunction));
                this.LastUpdatedFromTally = DatabaseConnect.DataRowField(row, "LastUpdatedFromTally", localFunction);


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
            CMM.Data.UpdateField(NielsenStation.MasterTableID, fieldName, this.NielsenStationID, fieldValue, trackChanges);
        }
        public static string Update(int nielsenStationID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenStation nielsenStation = new NielsenStation(nielsenStationID);
            nielsenStation.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string UpdateForm()
        {
            if (this.CMMStationID > 0)
            {
                this.Update("CMMStationID", this.CMMStationID);

            }
            else
            {
                CMM.NielsenStation newNielsenStation = new CMM.NielsenStation(this.NielsenStationID);
                if (newNielsenStation.CMMStationID > 0)
                {
                    CMM.Station.Update(newNielsenStation.CMMStationID, "AnalysisFormatID", this.AnalysisFormatID);
                }

            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int nielsenStationID)
        {
            NielsenStation nielsenStation = new NielsenStation(nielsenStationID);
            return nielsenStation.Remove();
        }
        public string Remove()
        {
            if (this.NielsenStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this station");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "NielsenStation.Add()";

            
            if (string.IsNullOrEmpty(this.NielsenStationName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the station");
            }

            switch (Functions.LowerCase(this.NielsenStationName))
            {
                case "market total":
                case "market":
                    return CMM.JSON.jsonWrite(false, "You need to enter a name for the station");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-add");
                data.AddParam("@NielsenStationName", this.NielsenStationName);
                data.AddParam("@InternalNielsenStationID", this.InternalNielsenStationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenStationID = data.NewID(true);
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

            if (this.NielsenStationID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.NielsenStationID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region

        public static NielsenStation[] ListByIHeartProgrammingType(int iHeartProgrammingTypeID)
        {
            string localFunction = "NielsenStation.ListByIHeartProgrammingType()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-by-iheart-programming-type");
                data.AddParam("@IHeartProgrammingTypeID", iHeartProgrammingTypeID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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
                fieldID = AdminField.GetFieldID(CMM.NielsenStation.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.NielsenStationID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static NielsenStation GetNielsenStationFromCMMStationID(int cmmStationID)
        {
            string localFunction = "NielsenStation.GetNielsenStationFromCMMStationID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation nielsenStation = new NielsenStation();


            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-by-cmm-station-id");
                data.AddParam("@CMMStationID", cmmStationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    nielsenStation.LoadRecord(row, localFunction);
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

            return nielsenStation;
        }

        public static NielsenStation[] List()
        {
            string localFunction = "NielsenStation.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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
        public static NielsenStation[] ListNonHidden()
        {
            NielsenStation[] nielsenStationList = List();
            nielsenStationList = Array.FindAll(nielsenStationList, x => x.HideRecord == false);

            return nielsenStationList;
        }

        public static String[] ListOfStationsNoID()
        {
            string localFunction = "NielsenStation.ListOfStationsNoID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            String[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-without-nielsen-stationid");
                dt = data.GetData(true, localFunction);
                list = new string[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = DatabaseConnect.DataRowField(row, "NielsenStationName", localFunction);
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


        public static void SendAuditEmail()
        {
            //***************************************************************
            // 2.8.26
            //***************************************************************

            //***************************************************************
            //Get list of all the stations, and filter out the ones that
            //have Audit
            //***************************************************************
            CMM.NielsenStation[] nielsenStationList = CMM.NielsenStation.List();
            nielsenStationList = Array.FindAll(nielsenStationList, x => x.AuditStationFound == true);

            //***************************************************************
            //If we don't have any stations, we don't need to do anything
            //***************************************************************
            if (nielsenStationList.Length == 0)
            {
                return;
            }

            //***************************************************************
            //let's loop through the stations and build a list
            //***************************************************************
            #region
            string auditMessage = "";

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                CMM.NielsenStation nielsenStation = nielsenStationList[counter];
                CMM.NielsenMarket nielsenMarket = new NielsenMarket(nielsenStation.NielsenMarketID);

                auditMessage += "<strong>" + nielsenStation.NielsenStationName + " (" + nielsenMarket.NielsenMarketName + ")</strong><br>";
                auditMessage += nielsenStation.LastUpdatedFromTally + "<hr>";
            }
            #endregion

            //***************************************************************
            //Send Email
            //***************************************************************
            #region
            CMM.Email cmmEmail = new Email(CMM.Email.INTRANET, 358);
            cmmEmail.EmailRequestID = 225;
            cmmEmail.Message = CMM.Functions.cmm_replace(cmmEmail.Message, "[TALLY_STATION_ISSUES]", auditMessage);
            cmmEmail.Send();

            #endregion

        }
        public static NielsenStation[] InitializeList(NielsenStation[] nielsenStationList)
        {
            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                nielsenStationList[counter] = new NielsenStation();
                nielsenStationList[counter].ValidRecord = false;
            }

            return nielsenStationList;
        }
        public static NielsenStation[] SetValidRecordStatus(NielsenStation[] nielsenStationList, bool validRecord)
        {
            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                nielsenStationList[counter].ValidRecord = validRecord;
            }

            return nielsenStationList;
        }
        public static NielsenStation[] Search(string searchText)
        {
            string localFunction = "NielsenStation.Search()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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

        public static NielsenStation[] ListByMarket(int cmmMarketID)
        {
            string localFunction = "NielsenStation.ListByMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-by-market");
                data.AddParam("@CMMMarketID", cmmMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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

        public static NielsenStation[] ListByNielsenMarket(int nielsenMarketID)
        {
            string localFunction = "NielsenStation.ListByTallyMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-by-nielsen-market"); //dion change to nielsen
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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

        public static NielsenStation[] ListNotLinkedToCMM()
        {
            string localFunction = "NielsenStation.ListNotLinkedToCMM()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-bad-cmmid");
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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
        public static void NielsenStationSendBadIDEmail()
        {
            string[] stationList = NielsenStation.ListOfStationsNoID();
            NielsenStation[] badLinkList = NielsenStation.ListNotLinkedToCMM();

            if( (stationList.Length == 0) && (badLinkList.Length == 0) )
            {
                return;
            }

            string writeStationList = "";
            for (int counter = 0; counter < stationList.Length; counter++)
            {
                string stationName = stationList[counter];

                writeStationList += stationName + "<br>";
            }

            if (string.IsNullOrEmpty(writeStationList))
            {
                writeStationList = "N/A";
            }

            string writeBadLinkList = "";
            for (int counter = 0; counter < badLinkList.Length; counter++)
            {
                CMM.NielsenStation nielsenStation = badLinkList[counter];

                writeBadLinkList += nielsenStation.NielsenStationName + "<br>";
            }


            if (string.IsNullOrEmpty(writeBadLinkList))
            {
                writeBadLinkList = "N/A";
            }
            CMM.Email email = new Email(Email.INTRANET, 311);
            email.EmailRequestID = 206;
            email.Message = Functions.cmm_replace(email.Message, "[STATION_LIST]", writeStationList);
            email.Message = Functions.cmm_replace(email.Message, "[BAD_CMM_LINK]", writeBadLinkList);
            email.Send();
        }


        public static NielsenStation[] ListUnlinkedStations()
        {
            string localFunction = "NielsenStation.ListUnlinkedStations()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenStation[] list = null;

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-list-unlinked");
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenStation();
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
        public static NielsenStation Find(NielsenStation[] nielsenStationList, string stationName)
        {
            NielsenStation findNielsenStation = new NielsenStation();

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                NielsenStation nielsenStation = nielsenStationList[counter];
                if (nielsenStation.NielsenStationName == stationName)
                {
                    return nielsenStation;
                }
            }


            //dion_delete
            //if we get here we didn't find the station, so let's add it
            //  findNielsenStation.StationName = stationName;
            //    findNielsenStation.NielsenStationID = nielsenStationID;
            //   findNielsenStation.Add();


            return findNielsenStation;

        }
        public static NielsenStation Find(NielsenStation[] nielsenStationList, int nielsenStationID)
        {
            NielsenStation findNielsenStation = new NielsenStation();

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                NielsenStation nielsenStation = nielsenStationList[counter];
                if (nielsenStation.NielsenStationID == nielsenStationID)
                {
                    return nielsenStation;
                }
            }
            return findNielsenStation;

        }
        public static NielsenStation DION_FindByNielsenID(NielsenStation[] nielsenStationList, int nielsenStationID)
        {
            NielsenStation findNielsenStation = new NielsenStation();

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                NielsenStation nielsenStation = nielsenStationList[counter];
                if (nielsenStation.NielsenStationID == nielsenStationID)
                {
                    return nielsenStation;
                }
            }


            return findNielsenStation;

        }

        public static NielsenStation FindByInternalNielsenStationID(NielsenStation[] nielsenStationList, int internalNielsenStationID)
        {
            NielsenStation findNielsenStation = new NielsenStation();

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                NielsenStation nielsenStation = nielsenStationList[counter];
                if (nielsenStation.InternalNielsenStationID == internalNielsenStationID)
                {
                    return nielsenStation;
                }
            }


            return findNielsenStation;

        }

        public static NielsenStation FindByCMMStationID(NielsenStation[] nielsenStationList, int cmmStationID)
        {
            NielsenStation findNielsenStation = new NielsenStation();

            for (int counter = 0; counter < nielsenStationList.Length; counter++)
            {
                NielsenStation nielsenStation = nielsenStationList[counter];
                if (nielsenStation.CMMStationID == cmmStationID)
                {
                    return nielsenStation;
                }
            }


            return findNielsenStation;

        }

        public static DropDownData[] DropDownList(NielsenStation[] nielsenStationList, string headerRow = "")
        {

            if (nielsenStationList == null)
            {
                nielsenStationList = NielsenStation.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[nielsenStationList.Length];
            int recordCounter = 0;

            if (nielsenStationList != null)
            {

                for (int counter = 0; counter < nielsenStationList.Length; counter++)
                {
                    CMM.NielsenStation nielsenStation = nielsenStationList[counter];
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = nielsenStation.NielsenStationID.ToString();
                    dropDownList[recordCounter].DropDownDescription = nielsenStation.NielsenStationName;
                    recordCounter++;
                }


                if (dropDownList.Length == 0)
                {
                    dropDownList = new CMM.DropDownData[1];
                    dropDownList[0] = new CMM.DropDownData();
                    dropDownList[0].DropDownValue = "0";
                    dropDownList[0].DropDownDescription = "-- None Found --";

                }
            }



            return dropDownList;
        }

        public static void ResetWeeklyProcessingValue()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-reset-weekly-processing");
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        }


        public static NielsenStation[] GetCompleteStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenStation[] list = null;
            int counter = 0;
            string localFunction = "TallyReport.GetCompleteStationList()";

            CMM.Format formatNone = new CMM.Format("N/A");
            if (formatNone.FormatID == 0)
            {
                formatNone = new CMM.Format("None");
            }

            CMM.Owner ownerNone = new CMM.Owner("N/A");
            if (ownerNone.OwnerID == 0)
            {
                ownerNone = new Owner("None");
            }

            try
            {
                data.StoredProcedure = "TallyReport_Process";
                data.AddParam("@Type", "tally-data-pull-report-complete-station-market-format-owner-list-v2");
                dt = data.GetData(true, localFunction);
                list = new NielsenStation[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenStation();
                    list[counter].LoadRecord(row, localFunction);

                    list[counter].CMMOwner = new Owner();
                    list[counter].CMMOwner.LoadRecord(row);
                    if (list[counter].CMMOwner.OwnerID == 0)
                    {
                        list[counter].CMMOwner = ownerNone;
                    }

                    list[counter].CMMFormat = new Format();
                    list[counter].CMMFormat.LoadRecord(row);

                    //if we don't have a formatID, then set it to the "None/NA"
                    if (list[counter].CMMFormat.FormatID == 0)
                    {
                        list[counter].CMMFormat = formatNone;
                    }

                    list[counter].CMMMarket = new Market();
                    list[counter].CMMMarket.LoadRecord(row);


                    list[counter].CMMStation = new CMM.Station();
                    list[counter].CMMStation.LoadRecord(row);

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


        public static NielsenStation[] ResetValidRecord(NielsenStation[] nielsenStationList, bool validType = false)
        {
            //initialize them
            for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
            {
                NielsenStation nielsenStation = nielsenStationList[stationCounter];
                nielsenStation.ValidRecord = validType;
            }

            return nielsenStationList;
        }
        public static NielsenStation[] TagValidStatus(NielsenStation[] nielsenStationList, int nielsenStationID, bool validRecord)
        {
            //initialize them
            for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
            {
                NielsenStation nielsenStation = nielsenStationList[stationCounter];
                if (nielsenStation.NielsenStationID == nielsenStationID)
                {
                    nielsenStation.ValidRecord = validRecord;
                    break;
                }
            }

            return nielsenStationList;
        }



        public static NielsenStation[] LoadCMMStationInformation(NielsenStation[] nielsenStationList)
        {

            //loop through the list and load the CMM Station information for each record
            for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
            {
                CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];

                //only load station information for those that have an ID
                if (nielsenStation.CMMStationID > 0)
                {
                    nielsenStation.CMMStation = new CMM.Station(nielsenStation.CMMStationID);

                }
                else
                {
                    nielsenStation.CMMStation = new CMM.Station();
                }

            }

            //return
            return nielsenStationList;
        }
        public static NielsenStation[] LoadCMMStationInformationFinal(TallyReportGroup tallyReportGroup, NielsenStation[] nielsenStationList, ref CMM.Market[] cmmMarketList, ref CMM.Owner[] cmmOwnerList, ref CMM.Format[] cmmFormatList)
        {
            int reportNielsenMarketID = tallyReportGroup.GetNielsenMarketID();

            //set the ValidRecord status to false for all of them 
            cmmFormatList = CMM.Format.SetValidStatus(cmmFormatList, false);
            cmmMarketList = CMM.Market.SetValidStatus(cmmMarketList, false);
            cmmOwnerList = CMM.Owner.SetValidStatus(cmmOwnerList, false);

            //loop through each station and mark valid format, market, owner list
            for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
            {
                CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];

                //only if we have a valid CMM Station ID
                if (nielsenStation.CMMStationID > 0)
                {
                    //if we don't have all the CMM Information, load it (shouldn't be an issue, but just in case)
                    if (nielsenStation.CMMStation == null)
                    {
                        nielsenStation.CMMStation = new Station(nielsenStation.CMMStationID);
                    }


                    //for the CMM Station, loop through all the markets and mark the Valid One
                    for (int marketCounter = 0; marketCounter < cmmMarketList.Length; marketCounter++)
                    {
                        CMM.Market cmmMarket = cmmMarketList[marketCounter];

                        if (cmmMarket.MarketID == nielsenStation.CMMStation.MarketID)
                        {
                            cmmMarket.ValidRecord = true;
                        }
                    }

                    //for the CMM Station, loop through all the formats and mark the Valid One
                    for (int formatCounter = 0; formatCounter < cmmFormatList.Length; formatCounter++)
                    {
                        CMM.Format cmmFormat = cmmFormatList[formatCounter];


                        if (cmmFormat.FormatID == nielsenStation.CMMStation.FormatID)
                        {
                            cmmFormat.ValidRecord = true;
                        }
                    }

                    //for the CMM Station, loop through all the owners and mark the Valid One
                    for (int ownerCounter = 0; ownerCounter < cmmOwnerList.Length; ownerCounter++)
                    {
                        CMM.Owner cmmOwner = cmmOwnerList[ownerCounter];
                        if (cmmOwner.OwnerID == nielsenStation.CMMStation.OwnerID)
                        {
                            cmmOwner.ValidRecord = true;
                        }
                    }


                }


            }

            //now that we have marked all the valid Formats/Owners/Markets
            //let's filter out the bad ones
            cmmFormatList = Array.FindAll(cmmFormatList, x => x.ValidRecord == true);
            cmmMarketList = Array.FindAll(cmmMarketList, x => x.ValidRecord == true);
            cmmOwnerList = Array.FindAll(cmmOwnerList, x => x.ValidRecord == true);

            for (int stationCounter = 0; stationCounter < nielsenStationList.Length; stationCounter++)
            {
                CMM.NielsenStation nielsenStation = nielsenStationList[stationCounter];

                if (nielsenStation.CMMStationID > 0)
                {

                    //load the OWNER Information, if there isn't one, then make it blank
                    #region
                    CMM.Owner cmmOwner = CMM.Owner.Find(cmmOwnerList, nielsenStation.CMMStation.OwnerID);
                    if (cmmOwner.OwnerID == 0)
                    {                        
                        cmmOwner.CreateBlankOwner();
                        nielsenStation.CMMStation.OwnerID = cmmOwner.OwnerID;
                    }
                    nielsenStation.CMMStation.OwnerInformation = cmmOwner;
                    nielsenStation.CMMOwner = cmmOwner;
                    #endregion

                    //if the OWNER is iHEART MEDIA, then load information
                    #region
                    if (cmmOwner.OwnerID == Globals.OWNER_IHEARTMEDIA)
                    {
                        string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(nielsenStation.CMMStation.StationID, nielsenStation.CMMStation.FormatID, nielsenStation.CMMStation.MarketID, "EVPP");
                        if (string.IsNullOrEmpty(stationEVPP))
                        {
                            stationEVPP = "N/A";
                        }

                        string stationSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(nielsenStation.CMMStation.StationID, nielsenStation.CMMStation.FormatID, nielsenStation.CMMStation.MarketID, "SVPP");
                        if (string.IsNullOrEmpty(stationSVPP))
                        {
                            stationSVPP = "N/A";
                        }

                        string stationProgramDirector = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(nielsenStation.CMMStation.StationID, nielsenStation.CMMStation.FormatID, nielsenStation.CMMStation.MarketID, "Program Director");
                        if (string.IsNullOrEmpty(stationProgramDirector))
                        {
                            stationProgramDirector = "N/A";
                        }

                        string marketDivisionPresident = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(nielsenStation.CMMStation.StationID, nielsenStation.CMMStation.FormatID, nielsenStation.CMMStation.MarketID, "Division President");
                        if (string.IsNullOrEmpty(marketDivisionPresident))
                        {
                            marketDivisionPresident = "N/A";
                        }


                        nielsenStation.EVPP = stationEVPP;
                        nielsenStation.SVPP = stationSVPP;
                        nielsenStation.ProgramDirector = stationProgramDirector;
                        nielsenStation.DivisionPresident = marketDivisionPresident;
                    }
                    else
                    {
                        nielsenStation.EVPP = "N/A";
                        nielsenStation.SVPP = "N/A";
                        nielsenStation.ProgramDirector = "N/A";
                        nielsenStation.DivisionPresident = "N/A";
                    }
                    #endregion

                    //load the FORMAT Information, if there isn't one, then make it blank
                    #region
                    CMM.Format cmmFormat = CMM.Format.Find(cmmFormatList, nielsenStation.CMMStation.FormatID);

                    if (cmmFormat.FormatID == 0)
                    {
                        cmmFormat.CreateBlankFormat();
                        nielsenStation.CMMStation.FormatID = cmmFormat.FormatID;
                    }
                    nielsenStation.CMMStation.FormatInformation = cmmFormat;
                    nielsenStation.CMMFormat = cmmFormat;
                    #endregion


                    //load the MARKET Information, if there isn't one, then make it blank
                    #region
                    CMM.Market cmmMarket = CMM.Market.Find(cmmMarketList, nielsenStation.CMMStation.MarketID);

                    //if their isn't a market, then it's probably a station that's out of market but in the data
                    //like a Dayton station in Cincinnati Data
                    if (cmmMarket.MarketID == 0)
                    {
                        for (int finalDataCounter = 0; finalDataCounter < tallyReportGroup.ReportData.FinalDataList.Length; finalDataCounter++)
                        {
                            CMM.TallyReportData.FinalData finalData = tallyReportGroup.ReportData.FinalDataList[finalDataCounter];
                            if (finalData.InternalNielsenStationID == nielsenStation.InternalNielsenStationID)
                            {
                                cmmMarket = CMM.Market.Find(cmmMarketList, finalData.CMMMarketID);
                                break;
                            }
                        }
                    }
                    nielsenStation.CMMStation.MarketInformation = cmmMarket;
                    nielsenStation.CMMMarket = cmmMarket;
                    nielsenStation.NielsenMarketID = cmmMarket.NielsenMarketID;
                    #endregion



                    


                }
                else
                {
                    nielsenStation.CMMStation = new CMM.Station();
                    nielsenStation.CMMMarket = new Market();
                    nielsenStation.CMMOwner = new Owner();
                    nielsenStation.CMMFormat = new Format();

                    nielsenStation.EVPP = "N/A";
                    nielsenStation.SVPP = "N/A";
                    nielsenStation.ProgramDirector = "N/A";
                    nielsenStation.DivisionPresident = "N/A";
                }

            }

            return nielsenStationList;
        }

        #endregion
    }
}
