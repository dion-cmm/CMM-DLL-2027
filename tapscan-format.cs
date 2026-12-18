using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TapScanFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 515;
        /*************************************************************************/

        /*************************************************************************/
        public int TapScanFormatID = 0;
        public string TapScanFormatName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public TapScanFormat()
        {
        }
        public TapScanFormat(int tapscanFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TapScanFormat(int)";
            try
            {

                data.StoredProcedure = "TapScanFormat_Process";
                data.AddParam("@Type", "tapscan-format-information");
                data.AddParam("@TapScanFormatID", tapscanFormatID);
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
            string localFunction = "TapScanFormat.LoadRecord(" + function + ")";
            try
            {
                this.TapScanFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TapScanFormatID", localFunction));
                this.TapScanFormatName = DatabaseConnect.DataRowField(row, "TapScanFormatName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(TapScanFormat.MasterTableID, fieldName, this.TapScanFormatID, fieldValue);
        }
        public static void Update(int tapscanFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TapScanFormat tapscanFormat = new TapScanFormat(tapscanFormatID);
            tapscanFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "TapScanFormat_Process";
                data.AddParam("@Type", "tapscan-format-add");
                data.AddParam("@TapScanFormatName", this.TapScanFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TapScanFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TapScanFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TapScanFormatID.ToString());
        }
        public static string Remove(int tapscanFormatID)
        {
            TapScanFormat tapscanFormat = new TapScanFormat(tapscanFormatID);
            return tapscanFormat.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TapScanFormat(this.TapScanFormatID, caption);
            }
            else
            {
                return CMM.Links.TapScanFormat(this.TapScanFormatID, this.TapScanFormatName);
            }
        }

        public static CMM.TapScanFormat Find(TapScanFormat[] formatList, int tapScanFormatID)
        {
            CMM.TapScanFormat format = new TapScanFormat();
            format.TapScanFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.TapScanFormat checkFormat = formatList[counter];
                if (checkFormat.TapScanFormatID == tapScanFormatID)
                {
                    return checkFormat;
                }
            }

            return format;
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
                fieldID = AdminField.GetFieldID(CMM.TapScanFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TapScanFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TapScanFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TapScanFormat[] list = null;
            int counter = 0;
            string localFunction = "TapScanFormat.List()";

            try
            {

                data.StoredProcedure = "TapScanFormat_Process";
                data.AddParam("@Type", "tapscan-format-list");
                dt = data.GetData(true, localFunction);
                list = new TapScanFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TapScanFormat();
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
                //*****************************************************
                
                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static DropDownData[] DropDownList(TapScanFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TapScanFormat.List();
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
                TapScanFormat tapscanFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = tapscanFormat.TapScanFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = tapscanFormat.TapScanFormatName;
                recordCounter++;
            }

            return dropDownList;

        }


        /*************************************************************************/
    }
}
