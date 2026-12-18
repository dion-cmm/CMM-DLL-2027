using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TritonFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 522;
        /*************************************************************************/

        /*************************************************************************/
        public int TritonFormatID = 0;
        public string TritonFormatName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public TritonFormat()
        {
        }
        public TritonFormat(int tritonFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TritonFormat(int)";
            try
            {

                data.StoredProcedure = "TritonFormat_Process";
                data.AddParam("@Type", "triton-format-information");
                data.AddParam("@TritonFormatID", tritonFormatID);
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
            string localFunction = "TritonFormat.LoadRecord(" + function + ")";
            try
            {
                this.TritonFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TritonFormatID", localFunction));
                this.TritonFormatName = DatabaseConnect.DataRowField(row, "TritonFormatName", localFunction);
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
            CMM.Data.UpdateField(TritonFormat.MasterTableID, fieldName, this.TritonFormatID, fieldValue);
        }
        public static void Update(int tritonFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TritonFormat tritonFormat = new TritonFormat(tritonFormatID);
            tritonFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "TritonFormat_Process";
                data.AddParam("@Type", "triton-format-add");
                data.AddParam("@TritonFormatName", this.TritonFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TritonFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TritonFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TritonFormatID.ToString());
        }
        public static string Remove(int tritonFormatID)
        {
            TritonFormat tritonFormat = new TritonFormat(tritonFormatID);
            return tritonFormat.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TritonFormat(this.TritonFormatID, caption);
            }
            else
            {
                return CMM.Links.TritonFormat(this.TritonFormatID, this.TritonFormatName);
            }

        }
        public static CMM.TritonFormat Find(TritonFormat[] formatList, int tritonFormatID)
        {
            CMM.TritonFormat format = new TritonFormat();
            format.TritonFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.TritonFormat checkFormat = formatList[counter];
                if (checkFormat.TritonFormatID == tritonFormatID)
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
                fieldID = AdminField.GetFieldID(CMM.TritonFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TritonFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************


        public static TritonFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TritonFormat[] list = null;
            int counter = 0;
            string localFunction = "TritonFormat.List()";

            try
            {

                data.StoredProcedure = "TritonFormat_Process";
                data.AddParam("@Type", "triton-format-list");
                dt = data.GetData(true, localFunction);
                list = new TritonFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TritonFormat();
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
        public static DropDownData[] DropDownList(TritonFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TritonFormat.List();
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
                TritonFormat tritonFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = tritonFormat.TritonFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = tritonFormat.TritonFormatName;
                recordCounter++;
            }

            return dropDownList;

        }


        /*************************************************************************/
    }
}
