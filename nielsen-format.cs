using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class NielsenFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 508;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenFormatID = 0;
        public string NielsenFormatName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public NielsenFormat()
        {
        }
        public NielsenFormat(int nielsenFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenFormat(int)";
            try
            {

                data.StoredProcedure = "NielsenFormat_Process";
                data.AddParam("@Type", "nielsen-format-information");
                data.AddParam("@NielsenFormatID", nielsenFormatID);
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
            string localFunction = "NielsenFormat.LoadRecord(" + function + ")";
            try
            {
                this.NielsenFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenFormatID", localFunction));
                this.NielsenFormatName = DatabaseConnect.DataRowField(row, "NielsenFormatName", localFunction);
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
            CMM.Data.UpdateField(NielsenFormat.MasterTableID, fieldName, this.NielsenFormatID, fieldValue);
        }
        public static void Update(int nielsenFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenFormat nielsenFormat = new NielsenFormat(nielsenFormatID);
            nielsenFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "NielsenFormat_Process";
                data.AddParam("@Type", "nielsen-format-add");
                data.AddParam("@NielsenFormatName", this.NielsenFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.NielsenFormatID.ToString());
        }
        public static string Remove(int nielsenFormatID)
        {
            NielsenFormat nielsenFormat = new NielsenFormat(nielsenFormatID);
            return nielsenFormat.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.NielsenFormat(this.NielsenFormatID, caption);
            }
            else
            {
                return CMM.Links.NielsenFormat(this.NielsenFormatID, this.NielsenFormatName);
            }
            
        }
        public static CMM.NielsenFormat Find(NielsenFormat[] formatList, int nielsenFormatID)
        {
            CMM.NielsenFormat format = new NielsenFormat();
            format.NielsenFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.NielsenFormat checkFormat = formatList[counter];
                if (checkFormat.NielsenFormatID == nielsenFormatID)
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
                fieldID = AdminField.GetFieldID(CMM.NielsenFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.NielsenFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static NielsenFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenFormat[] list = null;
            int counter = 0;
            string localFunction = "NielsenFormat.List()";

            try
            {

                data.StoredProcedure = "NielsenFormat_Process";
                data.AddParam("@Type", "nielsen-format-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenFormat();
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
        public static DropDownData[] DropDownList(NielsenFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = NielsenFormat.List();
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
                NielsenFormat nielsenFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = nielsenFormat.NielsenFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = nielsenFormat.NielsenFormatName;
                recordCounter++;
            }

            return dropDownList;

        }
       
     
        /*************************************************************************/
    }
}
