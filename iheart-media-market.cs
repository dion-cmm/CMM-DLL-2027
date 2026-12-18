using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class IHeartMediaMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 509;
        /*************************************************************************/

        /*************************************************************************/
        public int IHeartMediaMarketID = 0;
        public string IHeartMediaMarketName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public IHeartMediaMarket()
        {
        }
        public IHeartMediaMarket(int iheartmediaMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartMediaMarket(int)";
            try
            {

                data.StoredProcedure = "IHeartMediaMarket_Process";
                data.AddParam("@Type", "iheartmedia-market-information");
                data.AddParam("@IHeartMediaMarketID", iheartmediaMarketID);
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
            string localFunction = "IHeartMediaMarket.LoadRecord(" + function + ")";
            try
            {
                this.IHeartMediaMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaMarketID", localFunction));
                this.IHeartMediaMarketName = DatabaseConnect.DataRowField(row, "IHeartMediaMarketName", localFunction);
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
            CMM.Data.UpdateField(IHeartMediaMarket.MasterTableID, fieldName, this.IHeartMediaMarketID, fieldValue);
        }
        public static void Update(int iheartmediaMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartMediaMarket iheartmediaMarket = new IHeartMediaMarket(iheartmediaMarketID);
            iheartmediaMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "IHeartMediaMarket_Process";
                data.AddParam("@Type", "iheartmedia-market-add");
                data.AddParam("@IHeartMediaMarketName", this.IHeartMediaMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.IHeartMediaMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.IHeartMediaMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.IHeartMediaMarketID.ToString());
        }
        public static string Remove(int iheartmediaMarketID)
        {
            IHeartMediaMarket iheartmediaMarket = new IHeartMediaMarket(iheartmediaMarketID);
            return iheartmediaMarket.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.IHeartMediaMarket(this.IHeartMediaMarketID, caption);
            }
            else
            {
                return CMM.Links.IHeartMediaMarket(this.IHeartMediaMarketID, this.IHeartMediaMarketName);
            }
            
        }

        public static CMM.IHeartMediaMarket Find(IHeartMediaMarket[] marketList, int iHeartMediaMarketID)
        {
            CMM.IHeartMediaMarket market = new IHeartMediaMarket();
            market.IHeartMediaMarketName = "N/A";

            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                CMM.IHeartMediaMarket checkMarket = marketList[marketCounter];
                if (checkMarket.IHeartMediaMarketID == iHeartMediaMarketID)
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
                fieldID = AdminField.GetFieldID(CMM.IHeartMediaMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.IHeartMediaMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static IHeartMediaMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartMediaMarket[] list = null;
            int counter = 0;
            string localFunction = "IHeartMediaMarket.List()";

            try
            {

                data.StoredProcedure = "IHeartMediaMarket_Process";
                data.AddParam("@Type", "iheartmedia-market-list");
                dt = data.GetData(true, localFunction);
                list = new IHeartMediaMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartMediaMarket();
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

        public static DropDownData[] DropDownList(IHeartMediaMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = IHeartMediaMarket.List();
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
                IHeartMediaMarket iheartmediaMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = iheartmediaMarket.IHeartMediaMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = iheartmediaMarket.IHeartMediaMarketName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
