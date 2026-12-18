using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class MarketRegion
    {

        #region
        public const int MasterTableID = 631;


        public int MarketRegionID = 0;
        public string MarketRegionName = "";

        public string AddedBy = "";
        public string DateAdded = "";

        public string RemovedBy = "";
        public string DateRemoved = "";

        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region

        public MarketRegion()
        {

        }
        public MarketRegion(int marketRegionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MarketRegion()";

            try
            {
                data.StoredProcedure = "MarketRegion_Process";
                data.AddParam("@Type", "market-region-information");
                data.AddParam("@MarketRegionID", marketRegionID);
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
                log.AddNote("MarketRegionID", marketRegionID);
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

                this.MarketRegionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketRegionID"));
                this.MarketRegionName = DatabaseConnect.DataRowField(row, "MarketRegionName");

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MarketRegion.MasterTableID, fieldName, this.MarketRegionID, fieldValue, trackChanges);
        }
        public static string Update(int marketRegionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MarketRegion marketRegion = new MarketRegion(marketRegionID);
            marketRegion.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.MarketRegionName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Division");
            }

            try
            {

                data.StoredProcedure = "MarketRegion_Process";
                data.AddParam("@Type", "market-region-add");
                data.AddParam("@MarketRegionName", this.MarketRegionName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MarketRegionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MarketRegionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MarketRegionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Division");
            }

        }
        public static string Remove(int marketRegionID)
        {
            CMM.MarketRegion marketRegion  = new CMM.MarketRegion(marketRegionID);
            return marketRegion.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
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
                fieldID = AdminField.GetFieldID(CMM.MarketRegion.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MarketRegionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static MarketRegion[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MarketRegion[] theList = null;
            int counter = 0;
            string localFunction = "MarketRegion.List()";

            try
            {

                data.StoredProcedure = "MarketRegion_Process";
                data.AddParam("@Type", "market-region-list");
                dt = data.GetData(true, "MarketRegion.List");
                theList = new MarketRegion[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MarketRegion();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("MarketRegion.List", Functions.WebsiteRootLocation());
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

        public static DropDownData[] DropDownList(MarketRegion[] marketRegionList = null)
        {

            if (marketRegionList == null)
            {
                marketRegionList = MarketRegion.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[marketRegionList.Length];

            for (int counter = 0; counter < marketRegionList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = marketRegionList[counter].MarketRegionID.ToString();
                dropDownList[counter].DropDownDescription = marketRegionList[counter].MarketRegionName;
            }

            return dropDownList;

        }   
        
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.MarketRegion(this.MarketRegionID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.MarketRegion(this.MarketRegionID, this.MarketRegionName, showHref, newPage);
            }
        }

        #endregion

    }
}
