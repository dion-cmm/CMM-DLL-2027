using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class MediaMonitorMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 531;
        /*************************************************************************/

        /*************************************************************************/
        public int MediaMonitorMarketID = 0;
        public string MediaMonitorMarketName = "";
        public bool PPMMarket = false;
        public string DateAdded = "";
        public string DateRemoved = "";
        public int CMMMarketID = 0;
        public int MediaMonitorPanelID = 0;
        public string MissingStationsInPanel = "";

        //
        public int MarketRank = 0;

        //db -  tracking
        public bool WeeklyPreliminaryDownloaded = false;
        public bool WeeklyReleaseDownloaded = false;
        public string WeeklyDownloadLastUpdated = "";

        public bool MediaMonitorReportBuilt = false;
        public bool MediaMonitorReportSent = false;
        public int MediaMonitorReportDownloadID = 0;

        public bool NielsenEarlyMonitorPredictorReportBuilt = false;
        public bool NielsenEarlyMonitorPredictorReportSent = false;
        public int NielsenEarlyMonitorPredictorDownloadID = 0;

        //dion_delete public string MediaMonitorReportFileName = "";
        //dion_delete public string NielsenEarlyMonitorPredictorFileName = "";

        //------
        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public MediaMonitorMarket()
        {
        }
        public MediaMonitorMarket(int mediaMonitorMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorMarket(int)";
            try
            {

                data.StoredProcedure = "MediaMonitorMarket_Process";
                data.AddParam("@Type", "media-monitor-market-information");
                data.AddParam("@MediaMonitorMarketID", mediaMonitorMarketID);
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
            string localFunction = "MediaMonitorMarket.LoadRecord(" + function + ")";
            try
            {
                this.MediaMonitorMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorMarketID", localFunction));
                this.MediaMonitorMarketName = DatabaseConnect.DataRowField(row, "MediaMonitorMarketName", localFunction);
                this.PPMMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PPMMarket", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));
                this.MediaMonitorPanelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorPanelID", localFunction));
                this.WeeklyPreliminaryDownloaded = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WeeklyPreliminaryDownloaded", localFunction));
                this.WeeklyReleaseDownloaded = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WeeklyReleaseDownloaded", localFunction));
                this.WeeklyDownloadLastUpdated = DatabaseConnect.DataRowField(row, "WeeklyDownloadLastUpdated", localFunction);

                this.MediaMonitorReportBuilt = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorReportBuilt", localFunction));
                this.MediaMonitorReportSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorReportSent", localFunction));
                this.MediaMonitorReportDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorReportDownloadID", localFunction));

                this.NielsenEarlyMonitorPredictorReportBuilt = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenEarlyMonitorPredictorReportBuilt", localFunction));
                this.NielsenEarlyMonitorPredictorReportSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NielsenEarlyMonitorPredictorReportSent", localFunction));
                this.NielsenEarlyMonitorPredictorDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenEarlyMonitorPredictorDownloadID", localFunction));
                this.MissingStationsInPanel = DatabaseConnect.DataRowField(row, "MissingStationsInPanel", localFunction);


            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MediaMonitorMarket.MasterTableID, fieldName, this.MediaMonitorMarketID, fieldValue);
        }
        public static void Update(int mediaMonitorMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediaMonitorMarket market = new MediaMonitorMarket(mediaMonitorMarketID);
            market.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
           
            try
            {
                data.StoredProcedure = "MediaMonitorMarket_Process";
                data.AddParam("@Type", "media-monitor-market-add");
                data.AddParam("@MediaMonitorMarketName", this.MediaMonitorMarketName);
                this.MediaMonitorMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.MediaMonitorMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, this.MediaMonitorMarketID.ToString());
        }
        public static string Remove(int mediaMonitorMarketID)
        {
            MediaMonitorMarket market = new MediaMonitorMarket(mediaMonitorMarketID);
            return market.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            return "";
        }

        public string MediaMonitorMeterDownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON, string linkCaption = "icon")
        {
            string link = "";
            int personnelID = Functions.ConnectUserID();
            if (this.MediaMonitorReportDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.MediaMonitorReportDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, linkCaption, personnelID);
            }

            return link;
        }
        public string EarlyPredictorDownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON, string linkCaption = "icon")
        {
            string link = "";
            int personnelID = Functions.ConnectUserID();

            if (this.NielsenEarlyMonitorPredictorDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.NielsenEarlyMonitorPredictorDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, linkCaption, personnelID);
            }

            return link;
        }
        public static CMM.MediaMonitorMarket Find(MediaMonitorMarket[] marketList, int mediaMonitorMarketID)
        {
            CMM.MediaMonitorMarket market = new MediaMonitorMarket();
            market.MediaMonitorMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.MediaMonitorMarket checkMarket = marketList[marketCounter];
                if (checkMarket.MediaMonitorMarketID == mediaMonitorMarketID)
                {
                    return checkMarket;
                }
            }
            return market;
        }
        public static CMM.MediaMonitorMarket Find(MediaMonitorMarket[] marketList, string marketName)
        {
            CMM.MediaMonitorMarket market = new MediaMonitorMarket();
            market.MediaMonitorMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.MediaMonitorMarket checkMarket = marketList[marketCounter];
                if (checkMarket.MediaMonitorMarketName == marketName)
                {
                    return checkMarket;
                }
            }
            return market;
        }
        public static CMM.MediaMonitorMarket FindByCMMMarketID(int cmmMarketID, MediaMonitorMarket[] marketList = null)
        {
            if (marketList == null)
            {
                marketList = MediaMonitorMarket.List();
            }

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                MediaMonitorMarket mediaMonitorMarket = marketList[marketCounter];
                if (mediaMonitorMarket.CMMMarketID == cmmMarketID)
                {
                    return mediaMonitorMarket;
                }
            }

            MediaMonitorMarket noMediaMonitorMarket = new MediaMonitorMarket();
            return noMediaMonitorMarket;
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
                fieldID = AdminField.GetFieldID(CMM.MediaMonitorMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediaMonitorMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static MediaMonitorMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MediaMonitorMarket[] list = null;
            int counter = 0;
            string localFunction = "MediaMonitorMarket.List()";

            try
            {

                data.StoredProcedure = "MediaMonitorMarket_Process";
                data.AddParam("@Type", "media-monitor-market-list");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new MediaMonitorMarket();
                    list[counter].LoadRecord(row, localFunction);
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

        public static DropDownData[] DropDownList(MediaMonitorMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = MediaMonitorMarket.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                MediaMonitorMarket MediaMonitorMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = MediaMonitorMarket.MediaMonitorMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = MediaMonitorMarket.MediaMonitorMarketName;
                recordCounter++;
            }

            return dropDownList;

        }
       
        /*************************************************************************/
    }

}
