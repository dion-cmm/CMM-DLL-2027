using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class TritonMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 521;
        /*************************************************************************/

        /*************************************************************************/
        public int TritonMarketID = 0;
        public string TritonMarketName = "";
        public int CMMMarketID = 0;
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
        public TritonMarket()
        {
        }
        public TritonMarket(int tritonMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TritonMarket(int)";
            try
            {

                data.StoredProcedure = "TritonMarket_Process";
                data.AddParam("@Type", "triton-market-information");
                data.AddParam("@TritonMarketID", tritonMarketID);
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
            string localFunction = "TritonMarket.LoadRecord(" + function + ")";
            try
            {
                this.TritonMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TritonMarketID", localFunction));
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID", localFunction));
                this.TritonMarketName = DatabaseConnect.DataRowField(row, "TritonMarketName", localFunction);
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
            CMM.Data.UpdateField(TritonMarket.MasterTableID, fieldName, this.TritonMarketID, fieldValue);
        }
        public static void Update(int tritonMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TritonMarket tritonMarket = new TritonMarket(tritonMarketID);
            tritonMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TritonMarket_Process";
                data.AddParam("@Type", "triton-market-add");
                data.AddParam("@TritonMarketName", this.TritonMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TritonMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TritonMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TritonMarketID.ToString());
        }
        public static string Remove(int tritonMarketID)
        {
            TritonMarket tritonMarket = new TritonMarket(tritonMarketID);
            return tritonMarket.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TritonMarket(this.TritonMarketID, caption);
            }
            else
            {
                return CMM.Links.TritonMarket(this.TritonMarketID, this.TritonMarketName);
            }

        }

        public static CMM.TritonMarket Find(TritonMarket[] marketList, int iHeartMediaMarketID)
        {
            CMM.TritonMarket market = new TritonMarket();
            market.TritonMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.TritonMarket checkMarket = marketList[marketCounter];
                if (checkMarket.TritonMarketID == iHeartMediaMarketID)
                {
                    return checkMarket;
                }
            }
            return market;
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
                fieldID = AdminField.GetFieldID(CMM.TritonMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TritonMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TritonMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TritonMarket[] list = null;
            int counter = 0;
            string localFunction = "TritonMarket.List()";

            try
            {

                data.StoredProcedure = "TritonMarket_Process";
                data.AddParam("@Type", "triton-market-list");
                dt = data.GetData(true, localFunction);
                list = new TritonMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TritonMarket();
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

        public static DropDownData[] DropDownList(TritonMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TritonMarket.List();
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
                TritonMarket tritonMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = tritonMarket.TritonMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = tritonMarket.TritonMarketName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
