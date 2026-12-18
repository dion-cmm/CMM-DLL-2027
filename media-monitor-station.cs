using System;
using System.Data;

namespace CMM
{
    public class MediaMonitorStation
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 487;
        /*************************************************************************/

        public int MediaMonitorLogStationID = 0;
        public int MediaMonitorStationID = 0;
        public int MediaMonitorFormatID = 0;
        public int MediaMonitorMarketID = 0;
        public int StationID = 0;
        public string StationCalls = "";
        public string PPMStationCalls = "";
        public string AlternateStationCalls = "";
        public string DisplayStationAs = "";
        public string DateAdded = "";
        public string LastUpdated = "";
        public bool PPMStation = false;
        public int NumTriesWithNoLogs = 0;
        public bool TrackLogs = false;
        public bool ProcessedToday = false;
        public bool CurrentlyProcessing = false;
        public bool DontAutoUpdateFormat = false;
        public bool DontAutoUpdateMarket = false;

        //non-db
        //for meter report
        public double AvgPanelistsPercentage = 0;
        public CMM.Station CMMStationInformation = null;

        //tony report
        public bool iHeartMediaStation = false;

        /*************************************************************************/
        public bool ValidRecord = false;
        public bool MediaMonitorProcessed = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public MediaMonitorStation()
        {

        }
        public MediaMonitorStation(int mediaMonitorLogStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorStation(int)";

            try
            {
                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-information");
                data.AddParam("@MediaMonitorLogStationID", mediaMonitorLogStationID);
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
                log.AddNote("MediaMonitorStationID", MediaMonitorStationID);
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

        public static MediaMonitorStation GetByCMMStationID(int cmmStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorStation.GetByCMMStationID(int)";
            CMM.MediaMonitorStation mediaMonitorStation = new MediaMonitorStation();

            try
            {
                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-information-by-cmm-stationid");
                data.AddParam("@StationID", cmmStationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    mediaMonitorStation.LoadRecord(row, localFunction);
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

            return mediaMonitorStation;
        }
        public static MediaMonitorStation GetByStationID(int mediaMonitorStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorStation.GetByStationID(int)";
            CMM.MediaMonitorStation mediaMonitorStation = new MediaMonitorStation();
            
            try
            {
                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-information-by-stationid");
                data.AddParam("@MediaMonitorStationID", mediaMonitorStationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    mediaMonitorStation.LoadRecord(row, localFunction);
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

            return mediaMonitorStation;
        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediaMonitorStation.LoadRecord(" + function + ")";

            try
            {
                this.MediaMonitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorStationID", localFunction));
                this.MediaMonitorLogStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorLogStationID", localFunction));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", localFunction));
                this.MediaMonitorFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorFormatID", localFunction));
                this.MediaMonitorMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorMarketID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", localFunction);
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", localFunction);
                this.PPMStationCalls = DatabaseConnect.DataRowField(row, "PPMStationCalls", localFunction);
                this.AlternateStationCalls = DatabaseConnect.DataRowField(row, "AlternateStationCalls", localFunction);
                this.DisplayStationAs = DatabaseConnect.DataRowField(row, "DisplayStationAs", localFunction);
                this.PPMStation = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PPMStation", localFunction));
                this.TrackLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackLogs", localFunction));
                this.ProcessedToday = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProcessedToday", localFunction));
                this.CurrentlyProcessing = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentlyProcessing", localFunction));
                this.DontAutoUpdateFormat = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontAutoUpdateFormat", localFunction));
                this.DontAutoUpdateMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DontAutoUpdateMarket", localFunction));
                this.NumTriesWithNoLogs = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumTriesWithNoLogs", localFunction));

                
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
            CMM.Data.UpdateField(MediaMonitorStation.MasterTableID, fieldName, this.MediaMonitorLogStationID, fieldValue, trackChanges);
        }
        public static string Update(int mediaMonitorLogStationID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediaMonitorStation mediaMonitorStation = new MediaMonitorStation(mediaMonitorLogStationID);
            mediaMonitorStation.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int mediaMonitorLogStationID)
        {
            MediaMonitorStation mediaMonitorStation = new MediaMonitorStation(mediaMonitorLogStationID);
            return mediaMonitorStation.Remove();
        }
         public string Remove()
        {
          
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "MediaMonitorStation.Add()";
          
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-add");
                data.AddParam("@MediaMonitorStationID", this.MediaMonitorStationID);
                data.AddParam("@StationCalls", this.StationCalls);
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@MediaMonitorFormatID", this.MediaMonitorFormatID);
                data.AddParam("@MediaMonitorMarketID", this.MediaMonitorMarketID);
                this.MediaMonitorLogStationID = data.NewID(true);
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

            if (this.MediaMonitorStationID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MediaMonitorStationID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }
        #endregion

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
                fieldID = AdminField.GetFieldID(CMM.MediaMonitorStation.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediaMonitorLogStationID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        #region
        public static MediaMonitorStation[] List()
        {
            string localFunction = "MediaMonitorStation.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorStation[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-list");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorStation();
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

        public static MediaMonitorStation[] ListToProcess()
        {
            string localFunction = "MediaMonitorStation.ListToProcess()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorStation[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-list-to-process");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorStation();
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
        public static MediaMonitorStation[] ListToProcessByPPMGroup(int groupNumber)
        {
            string localFunction = "MediaMonitorStation.ListToProcessByPPMGroup()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediaMonitorStation[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-list-to-process-by-ppm-group");
                data.AddParam("@GroupNumber", groupNumber);
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediaMonitorStation();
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


        public static Station[] DION_DELETE_CMMListToProcess()
        {
            string localFunction = "MediaMonitorStation.CMMListToProcess()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Station[] list = null;

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-list-to-process");
                dt = data.GetData(true, localFunction);
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new Station();
                    list[rowCounter].LoadRecord(row);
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
        public static void ResetInProcess()
        {
            string localFunction = "MediaMonitorStation.ResetInProcess()";
            DatabaseConnect data = new DatabaseConnect();

            //first make sure that the APP is set to NOT RUNNING
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(180);
            cmmApp.Update("ProcessRunning", false);

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-reset-in-process-to-false");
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
        public static void ResetPPMStationToFalase()
        {
            string localFunction = "MediaMonitorStation.ResetPPMStationToFalase()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MediaMonitorStation_Process";
                data.AddParam("@Type", "media-monitor-station-reset-ppmstation-to-false");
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
        public static MediaMonitorStation Find(MediaMonitorStation[] mediaMonitorStationList, int mediaMonitorStationID, string stationCalls)
        {
            MediaMonitorStation findMediaMonitorStation = new MediaMonitorStation();

            for (int counter = 0; counter < mediaMonitorStationList.Length; counter++)
            {
                MediaMonitorStation mediaMonitorStation = mediaMonitorStationList[counter];
                if ((mediaMonitorStation.StationCalls == stationCalls) && (mediaMonitorStation.MediaMonitorStationID == mediaMonitorStationID))
                {
                    return mediaMonitorStation;
                }
            }

            return findMediaMonitorStation;

        }

        public static MediaMonitorStation Find(MediaMonitorStation[] mediaMonitorStationList, string stationCalls)
        {
            MediaMonitorStation findMediaMonitorStation = new MediaMonitorStation();

            for (int counter = 0; counter < mediaMonitorStationList.Length; counter++)
            {
                MediaMonitorStation mediaMonitorStation = mediaMonitorStationList[counter];
                if ((mediaMonitorStation.StationCalls == stationCalls))
                {
                    return mediaMonitorStation;
                }
            }

            return findMediaMonitorStation;

        }

        public static MediaMonitorStation Find(MediaMonitorStation[] mediaMonitorStationList, int mediaMonitorStationID)
        {
            MediaMonitorStation findMediaMonitorStation = new MediaMonitorStation();

            for (int counter = 0; counter < mediaMonitorStationList.Length; counter++)
            {
                MediaMonitorStation mediaMonitorStation = mediaMonitorStationList[counter];
                if ((mediaMonitorStation.MediaMonitorStationID == mediaMonitorStationID))
                {
                    return mediaMonitorStation;
                }
            }

            return findMediaMonitorStation;

        }

        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.MediaMonitorStation(this.MediaMonitorLogStationID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.MediaMonitorStation(this.MediaMonitorLogStationID, this.StationCalls, true, newPage);
            }
        }

        public string WriteStationName()
        {
            string writeStationName = "";

            if (string.IsNullOrEmpty(this.DisplayStationAs))
            {
                writeStationName = this.StationCalls;
            }
            else
            {
                writeStationName = this.DisplayStationAs;
            }

            return writeStationName;
        }


        #endregion
    }
}
