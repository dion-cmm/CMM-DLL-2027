using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class TapScanMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 514;
        /*************************************************************************/

        /*************************************************************************/
        public int TapScanMarketID = 0;
        public string TapScanMarketName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public TapScanMarket()
        {
        }
        public TapScanMarket(int tapscanMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TapScanMarket(int)";
            try
            {

                data.StoredProcedure = "TapScanMarket_Process";
                data.AddParam("@Type", "tapscan-market-information");
                data.AddParam("@TapScanMarketID", tapscanMarketID);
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
            string localFunction = "TapScanMarket.LoadRecord(" + function + ")";
            try
            {
                this.TapScanMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TapScanMarketID", localFunction));
                this.TapScanMarketName = DatabaseConnect.DataRowField(row, "TapScanMarketName", localFunction);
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TapScanMarket.MasterTableID, fieldName, this.TapScanMarketID, fieldValue);
        }
        public static void Update(int tapscanMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TapScanMarket tapscanMarket = new TapScanMarket(tapscanMarketID);
            tapscanMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TapScanMarket_Process";
                data.AddParam("@Type", "tapscan-market-add");
                data.AddParam("@TapScanMarketName", this.TapScanMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TapScanMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TapScanMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TapScanMarketID.ToString());
        }
        public static string Remove(int tapscanMarketID)
        {
            TapScanMarket tapscanMarket = new TapScanMarket(tapscanMarketID);
            return tapscanMarket.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TapScanMarket(this.TapScanMarketID, caption);
            }
            else
            {
                return CMM.Links.TapScanMarket(this.TapScanMarketID, this.TapScanMarketName);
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
                fieldID = AdminField.GetFieldID(CMM.TapScanMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TapScanMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TapScanMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TapScanMarket[] list = null;
            int counter = 0;
            string localFunction = "TapScanMarket.List()";

            try
            {

                data.StoredProcedure = "TapScanMarket_Process";
                data.AddParam("@Type", "tapscan-market-list");
                dt = data.GetData(true, localFunction);
                list = new TapScanMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TapScanMarket();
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

        public static DropDownData[] DropDownList(TapScanMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TapScanMarket.List();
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
                TapScanMarket tapscanMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = tapscanMarket.TapScanMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = tapscanMarket.TapScanMarketName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
