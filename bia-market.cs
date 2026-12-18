using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class BIAMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 513;
        /*************************************************************************/

        /*************************************************************************/
        public int BIAMarketID = 0;
        public string BIAMarketName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public BIAMarket()
        {
        }
        public BIAMarket(int biaMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "BIAMarket(int)";
            try
            {

                data.StoredProcedure = "BIAMarket_Process";
                data.AddParam("@Type", "bia-market-information");
                data.AddParam("@BIAMarketID", biaMarketID);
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
            string localFunction = "BIAMarket.LoadRecord(" + function + ")";
            try
            {
                this.BIAMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BIAMarketID", localFunction));
                this.BIAMarketName = DatabaseConnect.DataRowField(row, "BIAMarketName", localFunction);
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
            CMM.Data.UpdateField(BIAMarket.MasterTableID, fieldName, this.BIAMarketID, fieldValue);
        }
        public static void Update(int biaMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            BIAMarket biaMarket = new BIAMarket(biaMarketID);
            biaMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "BIAMarket_Process";
                data.AddParam("@Type", "bia-market-add");
                data.AddParam("@BIAMarketName", this.BIAMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.BIAMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.BIAMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.BIAMarketID.ToString());
        }
        public static string Remove(int biaMarketID)
        {
            BIAMarket biaMarket = new BIAMarket(biaMarketID);
            return biaMarket.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.BIAMarket(this.BIAMarketID, caption);
            }
            else
            {
                return CMM.Links.BIAMarket(this.BIAMarketID, this.BIAMarketName);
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
                fieldID = AdminField.GetFieldID(CMM.BIAMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.BIAMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static BIAMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            BIAMarket[] list = null;
            int counter = 0;
            string localFunction = "BIAMarket.List()";

            try
            {

                data.StoredProcedure = "BIAMarket_Process";
                data.AddParam("@Type", "bia-market-list");
                dt = data.GetData(true, localFunction);
                list = new BIAMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new BIAMarket();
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

        public static DropDownData[] DropDownList(BIAMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = BIAMarket.List();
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
                BIAMarket biaMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = biaMarket.BIAMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = biaMarket.BIAMarketName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
