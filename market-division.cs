using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class MarketDivision
    {

        #region
        public const int MasterTableID = 603;


        public int MarketDivisionID = 0;
        public string MarketDivisionName = "";

        public string AddedBy = "";
        public string DateAdded = "";

        public string RemovedBy = "";
        public string DateRemoved = "";

        public bool ValidRecord = false;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region

        public MarketDivision()
        {

        }
        public MarketDivision(int marketDivisionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MarketDivision()";

            try
            {
                data.StoredProcedure = "MarketDivision_Process";
                data.AddParam("@Type", "market-division-information");
                data.AddParam("@MarketDivisionID", marketDivisionID);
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
                log.AddNote("MarketDivisionID", marketDivisionID);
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

                this.MarketDivisionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketDivisionID"));
                this.MarketDivisionName = DatabaseConnect.DataRowField(row, "MarketDivisionName");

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
            CMM.Data.UpdateField(MarketDivision.MasterTableID, fieldName, this.MarketDivisionID, fieldValue, trackChanges);
        }
        public static string Update(int marketDivisionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MarketDivision marketDivision = new MarketDivision(marketDivisionID);
            marketDivision.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.MarketDivisionName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Division");
            }

            try
            {

                data.StoredProcedure = "MarketDivision_Process";
                data.AddParam("@Type", "market-division-add");
                data.AddParam("@MarketDivisionName", this.MarketDivisionName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MarketDivisionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MarketDivisionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MarketDivisionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Division");
            }

        }
        public static string Remove(int marketDivisionID)
        {
            CMM.MarketDivision marketDivision  = new CMM.MarketDivision(marketDivisionID);
            return marketDivision.Remove();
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
                fieldID = AdminField.GetFieldID(CMM.MarketDivision.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MarketDivisionID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static MarketDivision[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MarketDivision[] theList = null;
            int counter = 0;
            string localFunction = "MarketDivision.List()";

            try
            {

                data.StoredProcedure = "MarketDivision_Process";
                data.AddParam("@Type", "market-division-list");
                dt = data.GetData(true, "MarketDivision.List");
                theList = new MarketDivision[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MarketDivision();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("MarketDivision.List", Functions.WebsiteRootLocation());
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

        public static DropDownData[] DropDownList(MarketDivision[] marketDivisionList = null)
        {

            if (marketDivisionList == null)
            {
                marketDivisionList = MarketDivision.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[marketDivisionList.Length];

            for (int counter = 0; counter < marketDivisionList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = marketDivisionList[counter].MarketDivisionID.ToString();
                dropDownList[counter].DropDownDescription = marketDivisionList[counter].MarketDivisionName;
            }

            return dropDownList;

        }   
        
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.MarketDivision(this.MarketDivisionID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.MarketDivision(this.MarketDivisionID, this.MarketDivisionName, showHref, newPage);
            }
        }

        #endregion

    }
}
