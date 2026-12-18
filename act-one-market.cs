using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class ActOneMarket
    {
        /*************************************************************************/
        public const int MasterTableID = 512;
        /*************************************************************************/

        /*************************************************************************/
        public int ActOneMarketID = 0;
        public string ActOneMarketName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public ActOneMarket()
        {
        }
        public ActOneMarket(int actoneMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ActOneMarket(int)";
            try
            {

                data.StoredProcedure = "ActOneMarket_Process";
                data.AddParam("@Type", "actone-market-information");
                data.AddParam("@ActOneMarketID", actoneMarketID);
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
            string localFunction = "ActOneMarket.LoadRecord(" + function + ")";
            try
            {
                this.ActOneMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActOneMarketID", localFunction));
                this.ActOneMarketName = DatabaseConnect.DataRowField(row, "ActOneMarketName", localFunction);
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
            CMM.Data.UpdateField(ActOneMarket.MasterTableID, fieldName, this.ActOneMarketID, fieldValue);
        }
        public static void Update(int actoneMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ActOneMarket actoneMarket = new ActOneMarket(actoneMarketID);
            actoneMarket.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "ActOneMarket_Process";
                data.AddParam("@Type", "actone-market-add");
                data.AddParam("@ActOneMarketName", this.ActOneMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ActOneMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.ActOneMarketID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.ActOneMarketID.ToString());
        }
        public static string Remove(int actoneMarketID)
        {
            ActOneMarket actoneMarket = new ActOneMarket(actoneMarketID);
            return actoneMarket.Remove();
        }
        /*************************************************************************/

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
                fieldID = AdminField.GetFieldID(ActOneMarket.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data and return
            //***************************************************************
            string renderedValue = RenderField(fieldID);

            return renderedValue;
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ActOneMarketID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }


        #endregion
        //***************************************************************
        //***************************************************************
        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.ActOneMarket(this.ActOneMarketID, caption);
            }
            else
            {
                return CMM.Links.ActOneMarket(this.ActOneMarketID, this.ActOneMarketName); ;
            }
            
        }

        public static ActOneMarket[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActOneMarket[] list = null;
            int counter = 0;
            string localFunction = "ActOneMarket.List()";

            try
            {

                data.StoredProcedure = "ActOneMarket_Process";
                data.AddParam("@Type", "actone-market-list");
                dt = data.GetData(true, localFunction);
                list = new ActOneMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ActOneMarket();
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

        public static DropDownData[] DropDownList(ActOneMarket[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = ActOneMarket.List();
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
                ActOneMarket actoneMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = actoneMarket.ActOneMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = actoneMarket.ActOneMarketName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }

}
