using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class MediabaseMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 352;
        /*************************************************************************/

        /*************************************************************************/
        public int MediabaseMarketID = 0;
        public string MediabaseMarketName = "";
        public int CMMMarketID = 0;
        public bool NewRecord = false;
        public bool CurrentRecord = true;
        public string DateAdded = "";
        public bool TrackAirplayLogs = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public MediabaseMarket()
        {
        }
        public MediabaseMarket(int mediabaseMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediabaseMarket(int)";
            try
            {

                data.StoredProcedure = "MediabaseMarket_Process";
                data.AddParam("@Type", "mediabase-market-information");
                data.AddParam("@MediabaseMarketID", mediabaseMarketID);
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
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediabaseMarket.LoadRecord(" + function + ")";
            try
            {
                this.MediabaseMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseMarketID", localFunction));
                this.MediabaseMarketName = DatabaseConnect.DataRowField(row, "MediabaseMarketName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));
                this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));
                this.CurrentRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentRecord", localFunction));
                this.TrackAirplayLogs = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TrackAirplayLogs", localFunction));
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
            CMM.Data.UpdateField(MediabaseMarket.MasterTableID, fieldName, this.MediabaseMarketID, fieldValue);
        }
        public static void Update(int mediabaseMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediabaseMarket mediabaseMarket = new MediabaseMarket(mediabaseMarketID);
            mediabaseMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MediabaseMarket_Process";
                data.AddParam("@Type", "mediabase-market-add");
                data.AddParam("@MediabaseMarketName", this.MediabaseMarketName);
                this.MediabaseMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.MediabaseMarketID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.MediabaseMarket(this.MediabaseMarketID, caption);
            }
            else
            {
                return CMM.Links.MediabaseMarket(this.MediabaseMarketID, this.MediabaseMarketName);
            }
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
                fieldID = AdminField.GetFieldID(CMM.MediabaseMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediabaseMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static MediabaseMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MediabaseMarket[] list = null;
            int counter = 0;
            string localFunction = "MediabaseMarket.List()";

            try
            {

                data.StoredProcedure = "MediabaseMarket_Process";
                data.AddParam("@Type", "mediabase-market-list");
                dt = data.GetData(true, localFunction);
                list = new MediabaseMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new MediabaseMarket();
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

        public static DropDownData[] DropDownList(MediabaseMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = MediabaseMarket.List();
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
                MediabaseMarket mediabaseMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = mediabaseMarket.MediabaseMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = mediabaseMarket.MediabaseMarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static void ResetRecords()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MediabaseMarket_Process";
                data.AddParam("@Type", "mediabase-market-reset-records");
                data.Execute();
            }
            finally
            {
                data.Dispose();
            }

        }
        public static MediabaseMarket FindByName(MediabaseMarket[] marketList, string marketName)
        {
            MediabaseMarket findMediabaseMarket = new MediabaseMarket();

            for (int counter = 0; counter < marketList.Length; counter++)
            {
                MediabaseMarket checkMarket = marketList[counter];
                if (checkMarket.MediabaseMarketName == marketName)
                {
                    return checkMarket;
                }
            }

            return findMediabaseMarket;
        }

        public static MediabaseMarket Find(MediabaseMarket[] marketList, int mediabaseMarketID)
        {
            MediabaseMarket market = new MediabaseMarket();
            market.MediabaseMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                MediabaseMarket checkMarket = marketList[marketCounter];
                if (checkMarket.MediabaseMarketID == mediabaseMarketID)
                {
                    return checkMarket;
                }
            }
            return market;
        }

        public static CMM.Market FindCMMMarket(CMM.Market[] marketList, int mediabaseMarketID)
        {
            CMM.Market cmmMarket = new CMM.Market();
            cmmMarket.MarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.Market checkMarket = marketList[marketCounter];
                if (checkMarket.MediabaseMarketID == mediabaseMarketID)
                {
                    return checkMarket;
                }
            }
            return cmmMarket;
        }

        /*************************************************************************/
    }
}
